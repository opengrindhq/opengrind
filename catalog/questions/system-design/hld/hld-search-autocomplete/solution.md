## The question {#question}

As a person types in a search box, it suggests ways to finish the query. Design the service behind it, for a huge set of popular searches in many languages.

Suggestions must appear within a fraction of a second of each key. They must reflect what people search this week, not last year. Nothing offensive or personal may ever show.

We'll follow one person all the way. Noor lives in the UK and searches in English. On a Saturday morning she types "car boot sale", one letter at a time.

{{figure: question}}

Here's one problem to keep in mind. On Monday at 9:00, a reviewer called Tomas removes a suggestion that names a private person caught up in a news story. How soon can we promise that nobody, anywhere, still sees it? The last step answers it, once we know every place a copy can hide.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much traffic is there? | About {{searches_day}} across every language. A search is about {{query_chars}}. How many requests that makes is yours to work out. |
| How fast must suggestions appear? | Within {{target_ms}} of the last key, counting any wait before the page asks. |
| How fresh must they be? | What became popular this week should be there by the next day or so. When something big happens, people expect it within minutes. |
| Are suggestions personal? | The list is the same for everyone in a language and region. A person may see their own recent searches, but nothing one person typed may ever be shown to someone else. |
| What must never be suggested? | Anything offensive, anything that reveals personal details such as a phone number or a home address, and anything a reviewer removes. A removal must reach everyone within a few minutes. |
| How many suggestions, and in which languages? | Up to eight, best first. Many languages and scripts, often typed without accents. |
| What do the search logs hold? | Every search, with its time, language and region, and a hashed id for the person. |
| How many different queries are there? | About {{week_queries}} in a week. Most are typed once, by one person. |

A few words before we start. A language and region together is a **market**: UK English is one, US English another. The page is the search box's own code, running in the person's browser or app.

A hash turns any text into a short code, the same code every time for the same text. The logs' hash is keyed with a secret, so nobody can hash every id and match the codes back to people.

So we're building five things:

- Show up to eight completions of what is typed, best first, for the person's market.
- Rank by recent searches, so this week counts more than last year.
- Show a query that starts rising within minutes.
- Never suggest anything offensive or personal, or a query only a few people typed.
- Remove a suggestion everywhere, within minutes, when asked.

The busiest hour has twice the day's average traffic. If the service is down, the search box must still work, just without suggestions.

We're not building spelling correction, the search results themselves, ads, or lists tailored to who is typing. Completing a word in the middle of a query is left as a variant to practise on your own.

## Step 1: Suggest what starts with the typed letters {#match-and-sort}

Noor types "ca". The box should show the eight most-searched queries that start with "ca". Start with the simplest design that does that.

> Think first: What's the simplest way to show the eight most-searched queries that start with ca?

The letters typed so far are a **prefix**: the start of some query. Keep a table of popular queries, one row per query per market, with how many times it was searched. Put an index on the text: a copy of that column kept in letter order, pointing back to the rows, as a dictionary keeps its words.

{{figure: query-table}}

Every query that starts with "ca" then sits in one stretch of that index. The service finds the stretch, sorts it by searches, and keeps eight. In SQL, the language most databases speak, that reads:

```sql
-- Noor has typed "ca"
SELECT query
FROM queries
WHERE market = 'UK English'
  AND query >= 'ca' AND query < 'cb'   -- every query that starts with "ca"
ORDER BY searches DESC
LIMIT 8;
```

The range takes "ca" and everything after it, up to but not including "cb". `ORDER BY` puts the most searched first, and `LIMIT` keeps eight. Matching the letters anywhere in a query would be worse: it reads the whole table on every key, and suggests "pecan pie" for "ca".

It works on a laptop, and it's a fine first answer. Now count the work. For a long prefix such as "car boot", the stretch is a handful of rows. For "c" in the largest market, it is {{c_queries}}, found and sorted for one keystroke.

And the short prefixes are the common ones. Every search starts with one letter, then two. The prefixes typed most are exactly the ones with the most matches.

## Step 2: Keep each prefix's best list ready {#ready-lists}

{{c_queries}} start with "c" in the largest market, and "c" is typed constantly. Sorting that many rows for one keystroke, over and over, is far too much work.

> Think first: A million queries start with c. How can the list for c cost one read?

The answer for "c" is the same for everyone in the market, and it changes slowly. So do the ranking once, before anyone types, and keep each prefix's answer ready.

> Know first: a **trie** is a tree of prefixes. Each letter typed moves one level down, so the node for "car" sits under "ca", which sits under "c". A query ends at the node spelled by its last letter.

Take six queries in the UK English market, with their searches in the week to Friday. {{fig:letter-tree}} puts them in a trie.

{{figure: letter-tree@tree}}

At each node, keep the best few queries anywhere below it, three here to keep it small. Each node's list is the best of its children's lists and of the query that ends at the node itself. So the lists fill from the bottom up, and no node looks further than one level down.

{{figure: letter-tree@lists}}

"c" keeps cinema times, cake recipe and cat food. "ca" keeps cake recipe, cat food and car boot sale. Cinema times doesn't start with "ca", so it stops at "c". Cards, the smallest, only reaches the list for "car", where fewer queries compete.

Serving never walks this tree. A request names one prefix and wants that prefix's list, nothing else. So the tree is stored flat: a table from market and prefix to its list, as {{fig:flat-lists}} shows.

{{figure: flat-lists@rows}}

A lookup is now one read of one row, and it costs the same for "c" as for "car boot". Each list holds {{top_k}}, against eight shown, so one or two can drop out later and the box still fills. The lists hold query ids, small numbers that stand for each query's text. Step 6 comes back to why.

| Option | Verdict |
|---|---|
| Walk the trie to "c", then gather the best queries below it | Breaks: reaching "c" is quick, but gathering visits everything under it |
| A cache of answers for common prefixes: a fast store that keeps answers ready | Works at a cost: the first request, and every one after a copy expires, still sorts a million rows |
| A ready list at every prefix, made before anyone types | Our pick |

The cost is memory: a list for every prefix of every query. And a list made ahead is only as fresh as the moment it was made. Who makes the lists, from what, and how often?

## Step 3: Make the lists from a day of searches {#daily-build}

Suggestions should reflect what people search, and the counts are in the search logs.

> Think first: The lists are made ahead. Who makes them, from what, and when?

A **batch job** makes them: a job that runs on a schedule over a big pile of data, rather than as each item arrives. Ours runs once a day, after midnight, and takes about {{build_h}}. We call it the build. {{fig:build-day}} shows what it does.

{{figure: build-day@daily-build}}

1. It reads the day's logs, and only that day.
2. It folds each query's text: it rewrites it into one plain form, the same way serving will fold what is typed. Capitals and extra spaces go, and so do accents, in languages that treat them as marks rather than letters. "Car Boot  Sale" and "car boot sale" become one query. Folding is only for matching: the build keeps each query's most common spelling to show.
3. It counts each query, adds the day's counts to yesterday's totals, and writes the result as a new version of the totals. A run that dies halfway starts again from yesterday's version, so no day counts twice.
4. It fills every prefix's list from the totals, bottom up, as in step 2.
5. It writes the lists as a numbered build, a complete set of lists, to a build store.

The logs are large, so the build runs on many machines, each counting its own slice first. Only one row per query then crosses the network.

Each serving machine, or node, loads the new build into spare memory beside the old one. When it has the whole of it, it switches at once. So it never answers from half of two builds. The old build stays in the store, to switch back to if the new one is wrong.

Why not update the lists as each search happens? Every search would write into every prefix of its query, on machines made for reads, before anything had checked it.

The price is freshness. A query that first appears just after midnight waits a day for the next build, then the build itself: up to {{base_delay_h}}. And while a node loads a build, it holds two copies.

There's a quieter problem. A running total remembers every search ever made. Car boot sale took off this week; cake recipe has been searched for years.

## Step 4: Let this week outrank last year {#fade}

Look at "ca". Cake recipe has been searched 800 times a day for three years.

Car boot sale is new. It had 100 searches on Tuesday and climbed every day, to 2,000 on Friday. Saturday morning's lists come from the build that ran just after midnight, so Friday is the last day they count.

{{figure: two-queries@counts}}

> Think first: Cake recipe has years of searches; car boot sale took off this week. Which should show first, and what score gets that?

Running totals put cake recipe at 876,000 and car boot sale at 3,700. Cake recipe shows first, though car boot sale is plainly what people want this weekend. Even at car boot sale's best day, it would take over a year to close the gap.

What we want is a score that fades. Each night, the build multiplies every query's score by a fixed weight under one, then adds the day's count. Old searches shrink a little every night and never vanish in a step. This is **time decay**: a score where older searches count for less, fading by the same share every day.

We pick the weight so a search counts half as much after {{half_life_days}}. That span is the half-life. Each day back then weighs about seven tenths of the day after it. A search from a week ago counts {{week_weight}} of one today, and one from last year counts nothing.

{{figure: two-queries@fading}}

Cake recipe's steady years settle near 2,731. Car boot sale's four days come to about 3,084. So car boot sale shows first under "ca", which is what Noor wants. The build still reads one day of logs a night, since yesterday's score holds everything older.

{{figure: build-day@fade}}

| Option | Verdict |
|---|---|
| Count for all time | Breaks: old favourites never leave |
| Count the last seven days | Breaks here: six days ago counts as much as today, so cake recipe's 5,600 still beat car boot sale's 3,700, and a query drops off a cliff on day eight |
| A score that halves every {{half_life_days}} | Our pick |

A score that fades below one search is dropped, so the store doesn't keep every query ever typed. The cost is one more setting to choose, and a burst lingers a few days as it fades. That's usually right: people keep searching after news.

But anything typed often enough can now rank, whoever typed it.

## Step 5: Never suggest one person's search {#privacy-floor}

One person types a neighbour's name and street, forty times this week. Nothing else starts with those letters, so it tops that prefix's list. Now anyone who types the name sees the street.

> Think first: One person types a neighbour's name and street forty times. What stops it from being suggested to everyone?

A minimum number of searches won't do: one person can type it forty times. What matters is how many different people typed it. We set a floor: a query is kept only if at least {{min_users}} typed it in the last week, each counted once by the hashed id in the logs.

This is **k-anonymity**: showing something only when at least a set number of different people share it. Here, the set number is the floor.

The trap is in how a week's people are counted. Daily counts of people can't be added up, because the same person on two days would count twice. Take a query typed by thirty people every day this week.

{{figure: same-thirty@days}}

The daily counts add up to two hundred and ten either way. If it's the same thirty each day, only thirty different people typed it, and it must fail. If it's a new thirty each day, two hundred and ten did, and it passes.

{{figure: same-thirty@different}}

So the build keeps, for each query and each day, the set of hashed ids that typed it. A set stops growing at the floor, since a full set already passes. To judge a query, the build joins its last seven sets into one, keeping each id once, and counts it. The pass or fail is exact, however many days a person searched.

The ids guard the score as well. Past the floor, one program typing a query all day could still push it to the top. So the day's count that feeds the score counts each person once per query.

Earlier pieces change too. The store of totals keeps each query's fading score and last seven sets, and each build machine sends its slice's ids, not only a count. A query's row is dropped only once its score is under one and no set is left.

{{figure: build-day@privacy-floor}}

The floor keeps about {{kept_queries}} of the {{week_queries}} seen in a week. In exchange, a rare but harmless query never becomes a suggestion. And the build keeps a week of sets for every query seen, since a query under the floor today may pass it tomorrow. Most queries are typed by one person, so most sets hold one id.

That still leaves {{kept_queries}}, each with a list at every one of its prefixes.

## Step 6: Fit the lists in memory twice {#shard}

Each kept query adds about eight new prefixes, so there are {{prefixes}} with a list.

The lists take {{prefix_bytes}}, and the text of every query {{text_bytes}}.

> Think first: The lists don't fit one node, and the next build has to load beside them. What now?

A serving node has {{node_ram}}. It can give one build only half of that, {{table_budget}}, since the next build loads beside it. {{fig:memory-fit}} draws these to scale.

{{figure: memory-fit@sizes}}

First, keep each row small. A list holds ten query ids, not ten texts. Each query's text is stored once, in a text table from id to text. Then cut the lists into pieces, each held by its own nodes.

Each piece is a **shard**: one slice of the data, held by its own machines. The question is how to cut.

{{figure: three-cuts}}

| Option | Verdict |
|---|---|
| By first letter | Breaks: "s" is many times "x", and every script splits differently |
| By market | Works at a cost: markets are very uneven, so the shards are too, and a big market outgrows its shard anyway |
| A bigger node | Works at a cost: it fits today, but the lists grow with every language added |
| By a hash of market and prefix | Our pick |

So hash the market and prefix together, and let the hash pick the shard. A hash spreads prefixes evenly, so the shards come out the same size. Neighbours such as "ca" and "car" may land on different shards, and that costs nothing: each lookup reads one row and never needs the next prefix's.

Each shard keeps the whole text table, so it turns its own lists into words. We need {{shards}}. Each fits in half a node, as {{fig:memory-fit}} shows.

{{figure: memory-fit@shard}}

One catch: a hash evens out sizes, not load. The row for "c" is one row on one shard, asked for far more than most. And every shard repeats the text table. How many requests reach these shards?

## Step 7: Send fewer requests than keystrokes {#pause}

A request on every key is {{key_rps}} in the busiest hour. We could add shard copies for that, so nothing breaks yet. But look at what the work buys.

> Think first: Noor types c, a and r in a quick burst, then a space and b. How many requests should that send?

{{figure: noor-types@keys}}

With a request on every key, Noor's five keys send five requests. In a quick burst, each list is on screen for a blink before the next key replaces it, so nobody reads it. Only the lists for "car" and "car b" stay long enough to matter.

{{figure: noor-types@every-key}}

So the page waits for a short pause in typing, {{pause_ms}}, before it asks. Each key restarts the wait. This is **debounce**: waiting for a short pause in typing before asking. A quick burst sends nothing until it stops.

{{figure: noor-types@pause}}

Noor's five keys now send two requests, for "car" and "car b". While she types the space, the page filters the list it already has for "car", so the box never goes blank. On a slow network a reply can arrive late, so the page shows it only if the box still starts with its prefix.

A slow typist still sends a request for nearly every key; a quick one sends a few per search. We take the average across everyone as about {{requests_per_search}}.

So {{pause_saved}} of keys send nothing, and the busiest hour now has {{peak_rps}}.

{{figure: requests-by-layer@pause}}

It's a trade, not a fix. Every list now waits {{pause_ms}} before it is even asked for, a large part of the {{target_ms}}. A shorter pause sends more requests; a longer one makes every list later.

{{peak_rps}} still reach serving, and each one makes the full trip to a region, a group of data centres holding a whole copy of the lists.

## Step 8: Share one list among everyone typing it {#shared-copies}

Serving every request takes {{fleet_no_cache}}: every shard copied in each region, with enough copies for the busiest hour and a spare. It fits. But everyone typing "ca" in UK English this minute gets the same answer, fetched again each time.

> Think first: Two people type ca a second apart. Does the second need to reach serving at all?

No, as long as the request carries nothing personal. It names only the market and the prefix: no cookie, no account, no id. Then any copy of the answer can serve anyone.

So keep copies in two places. The page keeps every list it got, for {{browser_ttl_s}}, so backing up a letter is instant.

And an **edge cache** holds copies close to people. Edge caches are servers spread near where people live, and they keep copies of answers for a few minutes. Ours keep each list for {{edge_ttl_min}}.

When an edge has the copy, that's a hit, and it answers at once. When it hasn't, that's a miss, and it passes the request on to a region.

Noor's own recent searches never leave her device. The page mixes the ones that match into the shared list. So the list stays personal on screen, and shared on the wire.

{{figure: requests-by-layer@shared-copies}}

We assume the page answers {{browser_share}} of requests from its own copies, and the edges answer {{edge_share}} of the rest.

That leaves {{origin_rps}} reaching serving, which now needs {{fleet}}. Below that is a floor no cache removes: every shard needs a node and a spare in every region.

Copies help speed too. On an edge miss, a list shows {{key_to_list_ms}} after the last key: the pause, the trip to the edge, on to a region, and the lookup. A hit comes sooner. {{fig:time-budget}} lays both against the target.

{{figure: time-budget}}

| Option | Verdict |
|---|---|
| No copies | Works at a cost: {{fleet_no_cache}}, and every list a full trip |
| Send the person's id to tailor the list | Breaks: no two requests match, so no copy can answer any |
| Copies in the page and at the edge, shared by everyone | Our pick |

Every copy, though, is a place an old list lives, up to {{edge_ttl_min}} at an edge and {{browser_ttl_s}} in a page. Remember that for the last step. And the lists themselves are up to a day old. Something big at noon won't show until tomorrow.

## Step 9: Show a rising query within minutes {#rising}

At noon on Saturday, a band called Kestrel announces a tour. Thousands start typing "kestrel tour". Tonight's build won't finish until two the next morning.

> Think first: Kestrel announces a tour at noon. When would your design first suggest kestrel tour?

{{figure: kestrel-noon}}

A faster build can't fix this, since one takes {{build_h}}. So leave the daily build alone, and add a small list of what is rising now. Queries searched far more than usual right now are **trending queries**. A rising counter finds them.

1. Every search reaches the counter as it happens, split by query, so all of one query's searches reach the same worker.
2. For each query, the worker keeps a count and a set of hashed ids for each minute, each set capped at the floor. It adds up the last {{trend_window_min}} of counts, and joins those minutes' sets to count people, as the build joins seven days.
3. A query's usual rate is how often it is searched at that hour on that weekday. The build works it out from past weeks. A query never seen before gets a small minimum, so kestrel tour can rise from nothing.
4. A query is rising at {{trend_ratio}} its usual rate, typed by at least {{min_users}} within those ten minutes.
5. Every {{trend_step_min}}, the counter publishes a few thousand rising queries for each market.

{{figure: last-ten-minutes@seen}}

Comparing with a query's own usual rate is the point. Weather is searched far more than kestrel tour, but at its usual rate, so it isn't rising. A private name jumps to many times its usual rate, but too few people typed it.

{{figure: last-ten-minutes@verdict}}

Serving adds the rising list as it answers. Matching rising queries take up to two of the eight places, fastest rising first. They don't compete on score: ten minutes of counts and a fading score aren't on one scale. A rising query that is already in the daily list keeps its place there, so it never shows twice.

| Option | Verdict |
|---|---|
| Build more often | Breaks: a build takes {{build_h}}, and redoes the whole table to add a few queries |
| Update the lists on every search | Breaks, for step 3's reasons: writes on read machines, and nothing checks a search first |
| A rising list, added when a request is answered | Our pick |

This adds a second path to run and watch, and the copies still slow it, since a page or edge may hold an older list. Kestrel tour reaches every matching list within {{trend_delay_min}} of crossing the bar. If the counter stops, serving drops the rising list after a few minutes and serves the daily lists alone: older, never wrong.

A rising query has had no review. And the news that rises fastest is often news that should never be suggested.

## Step 10: Keep offensive and personal queries out {#rules}

Nothing offensive, and nothing that reveals a phone number, an email or a home address, may ever show in the box.

> Think first: Where do you stop each kind of bad suggestion, and why before ranking?

Filter in the build, before ranking. Then nothing dropped takes a place in a list, and each list stays full.

- Detectors drop anything shaped like a phone number, an email, an id number or a street address.
- A classifier for each language, a model trained to label text, drops the offensive.
- A **denylist** catches what the classifier misses: a list of terms never to suggest, kept per language.

Take five candidates under "ma", each with how many people typed it this week.

{{figure: five-candidates}}

Manchester weather passes. A private name typed by four people fails the floor. A name with a street fails the address detector, and an insult fails the classifier. A name in the news passes every rule, for now.

{{figure: build-day@rules}}

The same rules run on every rising query before it is published. Reviewers can't read thousands a minute, so they see the most-shown first, and a rising query that looks like a person's name waits for one.

A word list alone can't see a phone number or a street. And filtering only when serving would leave a hole each time something is dropped.

Rules miss some, and catch some harmless queries. A name in the news passes every rule until a person decides otherwise. When a reviewer does, the build won't drop it until tomorrow, and copies sit in serving, at the edges and in pages.

## Step 11: Remove a suggestion everywhere in minutes {#removal}

Back to the problem from the start. At 9:00 on Monday, Tomas removes a suggestion that names a private person. The next build is tonight. Copies of lists holding it sit in the shards, at the edges and in open pages.

> Think first: Tomas removes a suggestion at 9:00. Where is every copy of it, and when is each gone?

{{figure: every-copy@copies}}

The removal goes on a removal list, kept by reviewers. It can name one query, a term or a person's name, and it covers every query that holds it. Every build applies it, or tonight's build would bring the suggestion straight back. Then it has to reach each copy, in order.

1. Serving first. Each region pulls the removal list every {{removal_pull_s}} and checks every answer against it, so a removed suggestion is dropped on the way out. A region that misses two pulls in a row, {{stale_limit_s}}, stops serving, and the edges send its traffic elsewhere. So within that time, no serving region shows it.
2. The edges next. Every reply carries a tag for each suggestion in it: a hash of market and text, the same in every build. With tags, an edge finds every copy holding the suggestion without knowing which prefixes it sat under.
3. The pages last. Nobody can reach a copy in someone's open page. That is why a page keeps a list for only {{browser_ttl_s}}.

The edges purge only after every serving region confirms it holds the new list. Purging earlier lets an edge refill from a region that hasn't pulled it, and keep that copy for {{edge_ttl_min}}.

The purge goes out twice, the second once the first is done, to catch a reply that was already on its way. Each takes up to {{purge_s}}.

Removing copies of an answer that is no longer right, wherever they are kept, is **cache invalidation**. Here it runs in that order: the source, then the edges, then the pages run out.

{{figure: every-copy@gone}}

So the answer to the problem: a page that fetched the list just before the second purge keeps it until its copy expires. The suggestion is gone everywhere within {{removal_min}}.

Each list keeps {{top_k}} against eight shown, so two removals in one list still leave it full. A third leaves a gap until tonight's build.

Nothing is left open. That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Noor typing, on a normal day.

{{figure: flow-keystroke}}

1. Noor types car and pauses. The page has no list for car, so it asks the nearest edge for the UK English list for car.
2. The edge has no copy, so it asks the suggest service in the nearest region.
3. The service folds the prefix the way the build did and reads one row from the shard that holds it.
4. It gives up to two places to rising queries that start with car, and drops anything on the removal list.
5. It returns the best eight with their tags and how long they may be kept. The edge keeps a copy, and so does the page.
6. The page shows the list if the box still starts with car, and mixes in Noor's own recent searches.

The second is a night's build.

{{figure: flow-build}}

1. After midnight the build reads the day's logs, folds each query's text, and each machine counts its own slice.
2. It updates each query's fading score, its sets of people, and its usual rate for each hour.
3. It drops queries under the floor and any the rules catch.
4. It drops anything on the removal list, so a removed suggestion never comes back.
5. It fills every prefix's list from its children's, and compares the result with the last build.
6. It writes the new build to the store, under the next number.
7. Each shard loads its part beside the old one and switches, one region at a time.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the ready lists, how they're built and ranked, and how a change reaches every copy. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: traffic, speed, freshness, what must never show |
| 8 | Steps 1 and 2: the table, then a ready list at every prefix |
| 10 | Steps 3 to 5: the daily build, a score that fades, the floor |
| 10 | Steps 6 to 8: shards, the pause, copies at the page and edge |
| 12 | Steps 9 to 11: rising queries, the rules, a removal |

Don't open with arithmetic. Give the traffic from the scope, then do each sum when it decides something. Here, that's the matches for "c", the memory against one node, and the requests left after each layer.

Expect a push on one of these. Each is answered under Go deeper.

- Does every prefix need a row?
- A list holds ids. What happens when a build switches?
- The row for "c" lives on one shard. Is it a problem?
- A region goes down at the evening peak. What happens?
- A bad build gets out. How do you get back?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a table and a sorted range, and let each pressure change it. Each fix lives somewhere on the final map.

1. Too many matches for a short prefix: a ready list at every prefix, stored flat.
2. Where lists come from: a nightly build from the logs, loaded beside the old one and switched whole.
3. Last year crowding out this week: a score that fades.
4. One person's search: a floor of different people, counted exactly over a week.
5. Too much for one node: shards by a hash of market and prefix.
6. Too many requests: a pause before asking, and shared copies in the page and at the edge.
7. Something big at noon: a rising list beside the daily one.
8. Bad and removed suggestions: rules before ranking, and a removal list that reaches every copy in order.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Lists that hold everything below them {#complete-lists}

Most long prefixes have only a few queries below them. Once a prefix's list holds every query below it, longer prefixes need no row of their own. The build marks that row as complete and writes nothing further down. The page then filters that list as more letters come, without asking.

{{figure: complete-list@complete}}

This cuts the rows a lot, since the long tail of prefixes is most of them. A pasted query, typed all at once, may have no row of its own. Serving then looks for its longest prefix that does have one, by halving: try the middle length, and go longer or shorter by whether a row is there. A query of twenty letters needs about five tries.

{{figure: complete-list@pasted}}

### Small ids, stable tags and the switch {#ids-and-builds}

A list holds query ids the build gives out, numbered fresh each night. Id 42 means cake recipe in one build and something else in the next. So a build's lists and its text table always load and switch together, as one unit, and every row carries its build number.

Since each build is made whole, the next one can even be cut into a different number of shards, with nothing moved while serving.

{{figure: two-builds}}

Anything that must outlive a build uses a stable tag instead: a hash of market and folded text, the same every night. The tags on cached replies use it, and so does a removal of one query. A copy at an edge from yesterday's build is still found by today's purge. A removal that names a term or a person purges the tag of every kept query that holds it.

### Many languages and scripts {#languages}

Folding must be the same at build time and when serving, or "Café" and "cafe" become two queries. So one shared piece of code does both, with rules set per language. It lowers the case and squeezes spaces everywhere. It drops accents only where a language treats them as marks: in some languages an accented letter is a letter of its own.

Folding is only for matching. The box shows each query as people most often spell it, with its capitals and accents.

Some languages are typed as sounds, which the keyboard then turns into characters. The build also files each query under its sound spelling, at the cost of more rows. Scripts written without spaces need the build to split queries into words before folding, so a middle word can still be matched later.

### A busy prefix and an empty edge {#hot-prefix}

The row for "c" is one row on one shard, asked for more than any other. But almost nobody reaches it. Its list is the same for everyone, so every edge holds a copy almost all the time, and refills it about once every {{edge_ttl_min}}. Serving sees a trickle for "c".

The risk is an edge that restarts empty. Many people near it type "ca" in the same moment, and each one misses. So the edge holds every request for the same prefix behind one. That's **request coalescing**: holding many identical requests behind one, so the source answers once.

{{figure: empty-edge}}

If every edge failed at once, all {{edge_rps}} leaving the pages would reach serving. That's more than the {{fleet_capacity}} our nodes answer together. Serving turns away what it can't take, and those boxes show no suggestions until the edges are back.

### A region goes down at the evening peak {#region-down}

Each region holds every shard, so any region can answer any request. When one goes down, the edges send its misses to the others.

On a normal evening each region takes {{region_load}}. With one down, each of the others takes {{region_load_down}}. That's just under the {{region_capacity}} a region serves without its spares.

{{figure: region-load}}

Misses travel farther, though. On a miss there are only {{slack_ms}} to spare inside the target, so lists that miss the edge arrive a little late. Edge hits don't change. If serving can't answer at all, the page shows no suggestions and the search box works as a plain box.

### A bad build, and feeds that stop {#bad-build}

Before writing, the build compares itself with the last one. It checks the number of rows, the lists of the most common prefixes, and a sample run back through the rules. A build that fails is never written, and the shards keep serving yesterday's. Its new totals are set aside too, and the fixed build reruns from the last good version.

{{figure: build-goes-wrong}}

If a bad build got out anyway, each node loads the one before and switches back, a region at a time. Then the edges are purged, and the pages' copies run out.

If the rising counter stops, serving keeps its last rising list for a few minutes, then drops it and serves the daily lists alone. A region that can't reach the removal list keeps checking against its last copy for up to {{stale_limit_s}}. Then it takes itself out of service, as step 11 says. A node never starts without a removal list.

If the removal list's store itself is down for longer than that, every region stops, and the box shows no suggestions until it's back. We accept that: an empty box beats a removed name.

### Many accounts pushing one query {#gaming}

The floor counts people, and each person counts once a day toward a query's score. So pushing a query takes many accounts. The build caps what one network, one range of devices or a batch of new accounts can add to a query. A burst from a narrow group waits for review rather than rising.

Suggestions can also feed themselves. A query shown in the box gets picked, which counts as a search, which keeps it in the box. So a search made by picking a suggestion counts for less than a typed one, and the build watches for queries searched mostly by picking.

### Other ways {#other-ways}

Typos can be fixed from what people searched next: if many who typed "resturant" then searched "restaurant", suggest the second. Completing a word in the middle of a query needs a second index, from each word to the queries holding it.

A personal part, such as a person's interests, can be fetched beside the shared list, never inside it, so the shared list stays cacheable. At this size the build can read a sample of the logs, as long as the floor still counts people from the full logs. A new market with few logs can borrow lists from a nearby one until its own counts pass the floor.
