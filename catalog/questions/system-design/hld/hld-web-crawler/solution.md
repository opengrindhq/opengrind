## The question {#question}

A search engine needs its own copy of the web. Design the crawler that makes it. It visits billions of pages, keeps them, and follows their links to new ones. It must be polite to every site, never fetch a page twice by accident, keep its copies fresh, and carry on when a machine dies.

{{figure: question}}

Here's one problem to keep in mind. Marlow Bakery's events page links to next month's page, and so does every month's page, for ever.

Each month is a new address with a few lines of its own, as {{fig:marlow-calendar}} shows. When does the crawler stop? Step 10 answers it.

{{figure: marlow-calendar@months}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many pages, and how fresh? | Keep about {{pages_kept}}, the most useful ones, each visited every {{revisit_days}} on average. Find about {{new_pages_day}} new ones. Dead and less useful pages drop out to make room. |
| What does polite mean here? | Obey each site's robots rules. One request at a time to an ordinary site, with a wait after each. A large fast site can take more, but must never feel us as a load. Slow down at once if a site asks. |
| What happens to a fetched page? | Another team builds the index from it. They want the latest version of every page, to hear when a page changes, and no pile of copies of one text. |
| Do we run the scripts in pages? | No. Only the HTML for now. |
| Can one page turn up under different addresses? | Often. Links are written many ways, and many sites copy each other's text. |
| Are there sites with no end? | Yes. Calendars, links that add a folder each time, shops with endless filters. |
| One region or several? | Start with one. |

A site's rules for crawlers live in **robots.txt**, a file at the top of the site. It says which pages crawlers may fetch, and sometimes how slowly.

We'll follow one small site throughout. Marlow Bakery has a home page, a menu, forty loaf pages and an events calendar, on one small server. Atlas News is the other kind: {{big_host_pages}} on fast servers, with a front page that changes all day.

We're not building the index, the table search uses to find pages by their words, or its ranking. Nor are we logging in, or running the scripts some pages use to draw themselves. Several regions, data centres in different parts of the world, come back in Go deeper, the extra sections at the end.

## Step 1: Fetch a page and follow its links {#one-loop}

Start with the simplest program that does the job, on one machine.

> Think first: What's the simplest program that downloads a page and finds the pages it links to?

A loop. Keep a queue of addresses to visit: a list where new ones join at the back and the next comes off the front. It starts with a list of known sites. This queue of addresses waiting to be fetched is the **frontier**.

Each time round, the loop takes the next address and downloads the page. It keeps the page in a page store, large files that are only ever added to. Then it pulls out the page's links, and puts each new one at the back of the queue. A set of seen addresses stops it adding one twice.

{{figure: loop}}

{{fig:loop}} follows Marlow's home page once round. Its links bring back the menu, the forty loaf pages and the events page, and all of them join the queue.

Following each link the moment it's found would keep the crawler deep inside Marlow while the other start sites wait. A queue takes them in turn.

That's fine for one small site. We were asked for billions of pages, each visited again every few days.

## Step 2: Fetch thousands of pages a second {#many-fetchers}

So work out the pace. We keep {{pages_kept}} and visit each one every {{revisit_days}}, which is {{revisits_day}}.

Add the {{new_pages_day}}, spread over the seconds in a day, and it comes to {{fetch_qps}}. The crawler sets its own pace, so that holds all day, with no busy hour.

> Think first: We need {{fetch_qps}}, and one machine fetches about {{node_fetches}}. What changes?

No single machine keeps up, so we run many fetchers: machines that only download pages, given their addresses by the frontier. With one spare, that's {{fetchers}}.

A fetch is mostly waiting: look up the site's server, connect, ask, wait, as {{fig:one-fetch}} shows.

{{figure: one-fetch}}

So each fetcher keeps {{open_per_fetcher}} open at once. A thread is one line of work the machine runs, and a thread per fetch means hundreds that mostly sleep. Instead, one thread starts every fetch and works on whichever answers next. That's **non-blocking I/O**: one thread, never stuck waiting on one fetch.

| Option | Verdict |
|---|---|
| One bigger machine | Breaks: far short of the pace, and the crawl stops when it dies |
| Many fetchers, a thread for every open fetch | Works at a cost: hundreds of threads that mostly wait |
| Many fetchers, one thread waiting on hundreds of fetches | Our pick |

The network keeps up too. A page is about {{page_bytes}}, so together the fetchers take in {{download_rate}} a second, which a few fast links carry.

Parsing, reading a page to pull out its links, moves to its own machines. Each page goes to the page store, and a notice goes on a fetch log. A log is a list of messages that only grows, which each reader works through at its own pace. Parsers read the notices, and put the links they find on a link log that the frontier reads.

A parser also tells the indexing team about each new page. And every fetch gets a time limit, so a slow site gives up its place.

Now any free fetcher takes the next address. And the next forty may all be Marlow's.

## Step 3: Ask each site one request at a time {#host-queues}

Marlow's home page brings forty loaf links, and they reach the head of the queue together. Every free fetcher takes one. Marlow's small server gets dozens of requests in the same second, as {{fig:forty-links}} shows.

{{figure: forty-links@burst}}

> Think first: How do we keep the fetchers busy without hitting Marlow's server forty times at once?

A fetcher could sleep between two requests to Marlow, but the other fetchers don't know, and still take Marlow's links. A pause after every fetch slows every site to protect one. A lock per site works at a cost: a network call before every fetch, and a lock lost with its holder blocks the site.

Instead, give each host its own queue. A host is the name at the start of an address, such as marlowbakery.example. Marlow's forty links go into Marlow's queue.

{{figure: forty-links@by-host}}

Hosts with waiting addresses stand in a line, ordered by the earliest time each may next be asked. A fetcher takes the host at the head, once its time has come. It gets a lease: the host is that fetcher's alone for a while, {{host_lease_s}} at most.

{{figure: host-line}}

The lease brings a small batch of Marlow's addresses, and Marlow's robots rules. The frontier keeps each host's rules and has them fetched again once a day, so it knows the slowest pace they ask for.

The fetcher asks for the menu, waits {{polite_gap_s}} after the answer, then asks for Rye Loaf, and so on. Before its lease runs short, it gives Marlow back with any addresses it had no time for. The frontier puts Marlow back in line, due one gap later. The frontier's clock decides, so the gap holds whichever fetcher comes next.

{{figure: marlow-requests}}

Asking each site slowly enough that it never feels us is **politeness**. Meanwhile other fetchers work on other hosts, so the frontier is a line of hosts, not of addresses.

Each host gives one answer every few seconds: the answer, then the gap. So to keep {{fetch_qps}} going, about {{active_hosts}} must be taking turns at once.

The price: state for every host in line, and the same slow pace for every host, however big.

## Step 4: Let a big fast site go faster {#host-pace}

That slow pace hurts most on a big site. Atlas News has {{big_host_pages}}, and its servers answer fast.

At one request at a time, with {{polite_gap_s}} after each, one visit of all of Atlas takes {{big_host_days_polite}}.

> Think first: Atlas would take years to visit once at the default pace. What would you change?

{{fig:atlas-days}} draws it to scale: years for one round, when each page should come round every {{revisit_days}}.

{{figure: atlas-days@polite}}

A fixed higher rate for big sites works, at a cost. On Atlas's busy day its servers slow down, and we'd become the load they can't take.

Our pick: each host's gap is its own, learned from its answers. It starts at {{polite_gap_s}}, or at the delay the robots rules ask for, a floor we never go under. It grows when answers get slow, and doubles at once on "too many requests" or "unavailable". Growing a wait like this, faster each time a site pushes back, is **backoff**.

{{figure: atlas-slows}}

When answers turn quick again, the gap shrinks back a little at a time. A large host that keeps answering fast earns a shorter gap than the default, and a bigger batch. The fetcher holding its lease opens a few connections, up to {{big_host_rate}}. Still one lease, so its pace is set in one place.

{{figure: atlas-days@fast}}

Atlas now takes {{big_host_days_fast}}.

That's longer than {{revisit_days}}, so Atlas's pages can't all meet the average. Step 9 picks which of them get the visits.

The cost: a site that slows down is visited less. And Atlas isn't the only thing we can't finish: we know far more addresses than we keep.

## Step 5: Fetch what matters first {#priority}

The crawler knows {{urls_known}}, most of them never fetched, and keeps only {{pages_kept}}.

At {{new_pages_day}}, fetching the rest would take {{backlog_days}}, and links keep coming. So the order decides what we hold.

> Think first: Two new addresses arrive together. One is linked from a thousand other sites, one from a single forum page. Which goes first, and what tells you?

{{figure: two-links}}

Taking addresses in the order they're found could put the forum page first. Instead, each address gets a score when it's found, and again when it falls due, its time to be fetched. The score counts the other domains that link to it, each one once. A site linking to itself a thousand times adds nothing, and nor does a page fetched again with the same links.

The score also weighs how much the host matters, how far the page sits from its home page, and whether the site's sitemap, its own list of pages, names it. Each row keeps short hashes of the domains linking to it, up to a cap. New links are merged into the rows in batches, not one disk write each.

One queue sorted by score fails. Its head would be a run of Atlas's pages, the burst of step 3 again.

Due addresses wait in a few lanes instead, one queue for each band of scores. A router takes from the lanes by weight: the top lane most often, the lowest still sometimes. It puts each address into its host's queue. Lanes by score that feed the host queues are **front queues**, and the host queues behind them are back queues.

{{figure: waiting-addresses}}

Only hosts in line have a queue in memory, of a few hundred addresses. When Atlas's queue is full, the rest stay in the address table until there's room. That table is on disk: a row for every known address, with its state and score. As dead and low scored pages drop out and new ones come in, the kept set stays near its size.

What we give up: order holds only roughly, and low lanes wait much longer, by design. And one frontier machine checks every link against every known address.

## Step 6: Share the frontier across machines {#split-by-domain}

Those links add up. Every page brings {{links_per_page}}, so the frontier gets {{link_qps}} to look up and record. Most point at addresses it already knows.

One frontier machine takes about {{frontier_rate}}. The rows, {{frontier_bytes}}, would fit on one machine's disks, but the lookups wouldn't. And if that one machine dies, the whole crawl stops.

{{figure: link-load}}

> Think first: How do we split the frontier so no two machines ever ask Marlow at once?

> Know first: a hash turns any text into a number that looks random. The same text always gives the same number, so a hash of a name can pick a machine, and names spread evenly.

Split by a hash of the whole address, and Marlow's forty pages land on every machine. Each keeps its own next time for Marlow, so several fetchers ask Marlow at once.

{{figure: marlow-spread@by-address}}

So split by domain. A domain is the name a site registers, such as marlowbakery.example. Its hosts are the names under it, such as shop.marlowbakery.example. A hash of the domain picks one of {{frontier_nodes}}.

That machine holds every host of the domain and every address of those hosts, and alone keeps their pace. A site's hosts often share servers, so the domain gets a limit too: a few requests at once across all its hosts. The domain is the **shard key**: the field that decides which machine, or shard, owns a row.

{{figure: marlow-spread@by-domain}}

The link log now has a part for each frontier machine. A parser puts each link in the part for the link's domain. A free fetcher asks the frontier machines in turn for a host that's due.

The catch: a huge domain makes its machine busier than the rest, which Go deeper comes back to. And each machine checks every link against the addresses it knows. Marlow's menu arrives under four spellings.

## Step 7: Know an address you've seen {#clean-urls}

Four links reach Marlow's menu, each written differently.

```text
marlowbakery.example/menu
MarlowBakery.example/menu#prices
marlowbakery.example/shop/../menu
marlowbakery.example/menu?session=kqzf
```

The seen check compares exact strings, so the menu is fetched four times.

> Think first: How many times do we fetch Marlow's menu, and how do we make it once?

{{figure: four-spellings@four}}

Clean each address by fixed rules before checking it. Lower-case the host. Drop the piece after a hash mark (#), which only points to a spot inside the page. Drop a default port, the numbered door a server listens on, when it's the usual one.

Resolve the dots in the path, the folders after the host, so shop/../menu is just menu. And drop parameters, the name=value pairs after a question mark, known to carry a session: a visitor's id, new on every visit.

A redirect, an answer saying the page lives at another address, makes its two addresses one. The fetcher doesn't follow it to another host. It sends the new address back as a link, to be queued under that host's own lease and rules. Cleaning every address to one standard form like this is **URL normalization**.

{{figure: four-spellings@cleaned}}

Then the check itself. Each frontier machine keeps a short hash of every cleaned address it owns, exactly, in memory. For all known addresses that's {{fp_set_bytes}}, so {{fp_per_node}} on each machine.

A Bloom filter would be smaller: a compact set that answers "maybe seen" or "never seen", and is sometimes wrong. Sized to be wrong {{bloom_fp}} of the time, it takes {{bloom_bytes}}.

But it calls that share of new addresses known. Among the new pages we'd fetch, {{bloom_lost}} never are, and nobody notices. Using it only to spare the disk fails too: most links are known, so most checks reach the disk anyway.

{{figure: seen-memory}}

Exact hashes cost memory on every frontier machine. And short hashes can clash: among all known addresses, about {{fp_collisions}} share a hash. One of each pair is never fetched, a loss small enough to accept.

Marlow's menu also lives at /print/menu, a printer version: a new address, with the same words.

## Step 8: Store a copied page once {#copied-pages}

Marlow's printer menu has the menu's words, plus one line asking you to print it. Its address is new, so step 7 lets it in. And about {{dup_share}} of fetched pages copy another page's text exactly.

> Think first: Marlow's printer menu differs from the menu by one line. How do we find that among billions of pages?

Comparing each new page with every kept page is billions of comparisons. So the parser hashes. First it strips the page to its main text, dropping the menus and footers a site repeats.

Then it looks the text's hash up in a content index beside the page store: a table from each text's hash to the pages that hold it. Look-up and insert are one atomic step, done whole or not at all, so two copies parsed at once can't both miss. A match at the page's own address is a revisit, not a copy.

The printer menu misses. One extra line changes the whole hash, as {{fig:printer-version}} shows.

{{figure: printer-version@hashes}}

So the parser also keeps a word summary. Each word votes on each bit of it, so pages with nearly the same words get nearly the same summary. A summary built by these votes is **SimHash**.

{{figure: word-summary}}

{{fig:word-summary}} works one with eight bits, for the menu's words: rye twice, seeded twice, bake once. Each word has its own eight-bit hash. For each bit, each word adds one if its bit is set and takes one away if not. Bits whose totals end above zero are set.

The printer version adds "printed", so each total moves by one, and here one bit of eight flips. With so few words, many totals sit near zero, where one vote tips them. On a real page of a few hundred words most sit far from zero, and a short extra line flips about one bit of {{simhash_bits}}.

{{figure: printer-version@summaries}}

Two pages whose summaries differ in at most {{max_distance}} are near copies. The printer menu is kept, marked with its main page, the menu. Its links still reach the frontier, at a low score.

The parser tells the indexing team which page is a copy, and of what. Marlow's loaf pages, once stripped, each keep their own words, so they aren't near copies.

This costs a content index beside the page store. And finding summaries within {{max_distance}} among billions takes a trick of its own, under Go deeper.

Pages change, too. Atlas's front page changes about every hour, Rye Loaf a few times a year.

## Step 9: Spend the day's revisits {#revisit}

Revisits are fixed at {{revisits_day}}. Atlas's front page changes at random moments, about once an hour. Visit it once a day, and our copy is fresh only until the next change, about an hour of each day. That's {{fresh_daily}} of the time, as {{fig:front-page-day}} shows.

{{figure: front-page-day}}

> Think first: Atlas's front page changes about every hour, Marlow's menu twice a year. Who gets the visits?

The same wait for every page works at a cost. Visits go to pages that never change, while busy pages stay stale.

Visiting each page as often as it changes sounds right, but isn't. Millions of pages change hourly. They'd eat the budget, and still be stale between visits.

So each page earns its visits. Its row keeps a guess at how often it changes, learned from past visits, as Go deeper shows. A scheduler on each frontier machine gives each page the wait that buys the most freshness per visit, weighted by how much the page matters. The rule for spending revisits is a **revisit policy**.

{{figure: rye-visits}}

{{fig:rye-visits}} follows Rye Loaf through a year. Each visit that finds no change stretches its wait, and a price change shortens it again. A page that changes far faster than we can visit gets fewer visits, since a visit to it buys little.

Atlas's front page matters a great deal, though, and a visit every hour is nothing beside {{revisits_day}}. So it gets them.

A fixed share of each day, the {{new_pages_day}} from step 2, stays for new pages.

A change must be a real one. The parser strips known noise, such as dates and adverts. Then it compares the exact text hash with the last one, which the content index keeps by address. Not the summary: Rye Loaf's new price leaves it the same, as {{fig:rye-price}} shows.

{{figure: rye-price}}

A revisit also sends the site our version's tag, a short label the site gave with the page that changes when the page does. Many sites answer "not modified" and send no page.

The results come back to the row. The fetcher reports "not modified" when it gives the host back, and the parser sends the new text hash to the address's frontier machine.

The catch: a page that wakes after months is noticed late. And each row keeps a short record of its visits.

Marlow's calendar is still open. Every month is a new address, and a new text.

## Step 10: Stop a site that never ends {#traps}

Back to the problem from the start. Every month of Marlow's calendar is a new address, so the seen check lets it in, and each has a few lines of its own.

> Think first: Marlow's calendar links to next month on every page. When does the crawler stop?

The near-copy check doesn't stop it. It marks the empty months, but their links still count, at a low score. A month with one event is new text. And dropping a near copy's links would cut real sites too.

A list of known trap patterns catches the calendars it knows, but never the next kind. A site that never ends like this is a **spider trap**.

So give every host a budget: how many address rows it may hold, fetched or not. A host of low importance gets {{host_budget}}, and one that many other sites link to gets more. The domain gets a budget too, across all its hosts.

{{figure: marlow-calendar@budget}}

The count is cheap, since one frontier machine owns the whole domain. A full host takes a new address only in place of its lowest scored row, and only if the new one scores higher. A row pushed out takes its seen hash with it, so if it comes back it must beat the lowest row again.

So a real new page on Marlow still gets in. No other site links to a new loaf page, or to next year's months. But the loaf page sits near the home page, and Marlow's sitemap names it. Each month sits one more click away, so the loaf page scores higher.

Cheap rules come first: refuse addresses that are very long, repeat a folder, or have too many folders in the path. And a host whose new pages are mostly near copies, like Marlow's empty months, has its budget cut, losing its lowest scored rows first.

{{figure: marlow-count}}

One risk remains: a large real site can hit its budget. So its budget grows with how many other domains link to it.

Everything so far lives on machines that can die. The frontier machine that owns Marlow's domain holds Marlow's rows, its queue, its budget and its seen hashes.

## Step 11: Lose a machine without losing the crawl {#failover}

At 10:05, the frontier machine that owns Marlow's domain loses power. It held a row for every address it owns, many found but not yet fetched. And a fetcher holds a lease on Marlow.

> Think first: The frontier machine that owns Marlow's domain loses power. What's lost, and who asks Marlow next?

The other parts are easier. The page store, content index, logs and coordinator keep copies on several machines. A dead fetcher's lease runs out, and its addresses are leased again. A dead parser's replacement reads on from its last mark.

The frontier is the hard one. The page store can't rebuild it, since addresses found but never fetched have no page there.

Give each frontier machine a standby, a second machine kept in step. Every change goes on a change log: a new row, a next time, a gap, a lease. The standby applies each as it comes.

The frontier marks its place in the link log only once the standby has the change, so a link the standby never got is read again. No address is lost. A give-back in the last moment may be, so a few pages are fetched again.

{{figure: power-loss@dies}}

Each frontier machine owns its domains under a lease of {{owner_lease_s}} from a coordinator, a small service, such as ZooKeeper, that hands out leases. Promoting the standby the moment the old machine goes quiet is wrong. A machine that only paused would wake and lease Marlow too.

The standby takes the domains only once the old lease has run out, and the old machine leases out hosts only while its own lease holds. Then the standby waits out one host lease, {{host_lease_s}}. After that, each host is due at its own next time from the log, and never sooner than a gap.

{{figure: power-loss@takes-over}}

A fetcher stops itself too. It sends a request only while its lease has longer left than one fetch can take, counting from before it asked. Marlow's server never sees our leases, so only we can stop our fetcher.

Every host lease carries a number that goes up each time the host is handed out. A new owner's numbers start higher, since they begin with its term: a count the coordinator raises at each takeover.

A fetcher that gives Marlow back with an old number is refused, so Marlow never stands in line twice. The change log turns away an old term too, so an old owner that wakes can't write.

A number like this, which lets the owner turn away stale work, is a **fencing token**.

{{figure: power-loss@late-fetcher}}

The cost: up to about {{takeover_s}} with no fetching for that machine's domains, while their links wait on the link log. A page in a stalled fetcher's batch may be fetched twice, which does no harm.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one host's batch.

{{figure: flow-fetch}}

1. Marlow's time comes. Its frontier machine leases Marlow to a free fetcher, with a lease number, a batch of addresses and their tags, and Marlow's robots rules.
2. The fetcher looks up Marlow's server. If the rules are a day old, it fetches them first, for the frontier to keep.
3. It asks for each page, waiting Marlow's gap after each answer, while its lease has time left. A revisit sends the page's tag.
4. Each page that came back goes to the page store, with a notice on the fetch log.
5. The fetcher gives Marlow back with its lease number, the answers, such as "not modified", and any addresses it didn't reach. Marlow goes back in line.

The second is one link, from a parsed page to a host's queue.

{{figure: flow-link}}

1. A parser reads the notice, strips the page to its main text, and checks its hash and word summary in the content index.
2. It tells the indexing team the page is new, changed, or a copy of which page. It sends the text hash to the page's frontier machine.
3. It cleans each link, and puts it on the link log, in the part for its domain.
4. That frontier machine looks up the link's short hash. A known address adds the linking domain to its row, if it's new there. A new address gets a row, if its host's budget allows.
5. The row gets a score and waits in its lane. When the router picks it, it joins its host's queue.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: politeness, the frontier's split, and copies. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many pages, how fresh, what polite means |
| 5 | Steps 1 and 2: the loop, and many fetchers |
| 15 | Steps 3 to 6: host queues, a pace per host, priority, the split by domain |
| 10 | Steps 7 to 9: addresses seen, copied pages, revisits |
| 10 | Steps 10 and 11: traps, and a machine dying |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something: the fetch rate, the hosts in turn, Atlas's month, the links a second.

Expect a push on one of these, each answered under Go deeper.

- A site sends one byte a second. What happens to your fetcher?
- How do you find near copies among billions of pages?
- How do you guess how often a page changes?
- Where do the pages live, and how big is that?
- Thousands of sites share one server. Is the host still the right unit?
- One domain is far bigger than the rest. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one loop on one machine, and let each number or site break it.

1. One loop: a frontier, a seen set and a page store.
2. Thousands of fetches a second: many fetchers, each waiting on hundreds, with parsers behind a log.
3. Forty links to one small site: a queue per host, and hosts leased in turn.
4. A huge fast site: a gap per host, learned from its answers.
5. More addresses than we can keep: a score, lanes, and a table on disk.
6. Too many links for one machine: the frontier split by domain.
7. Four spellings: clean addresses, and exact short hashes.
8. Copied text: a text hash, and a word summary for near copies.
9. A fixed number of revisits: each page earns its visits.
10. A site with no end: a budget of rows per host and domain.
11. A machine dying: a standby, leases that run out, and numbered host leases.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Slow sites and name lookups {#slow-sites}

A site can send one byte a second and never finish. So every fetch has three limits: a few seconds to connect, a few between pieces of the answer, and {{fetch_limit_s}} in all. A size cap of a few megabytes drops the rest. A fetch that hits a limit counts as a slow answer, so the host's gap grows.

Before it connects, a fetcher turns the host name into a server address through DNS, the internet's name system. A lookup can take longer than the fetch. So the fetcher looks a host up once per lease, and the batch shares one connection.

The crawler runs its own resolver, the server that answers lookups. The frontier knows when each host is due, so it has the resolver look it up early, as {{fig:lookups-ahead}} shows.

{{figure: lookups-ahead}}

### Finding near copies among billions {#near-lookup}

Near copies differ in at most {{max_distance}} summary bits, and checking billions one by one is far too slow. So cut each summary into {{blocks}}.

Bits that differ fall in at most three blocks, so at least half the blocks agree exactly, as {{fig:summary-blocks}} shows.

{{figure: summary-blocks}}

Keep one table for each way to choose half the blocks: {{near_tables}}. Each files every page under the bits of its chosen blocks, about {{key_bits}}. An entry holds the summary and the page's id, so a match names the page.

A new page looks itself up in every table and checks only what it finds, about {{near_candidates}} a lookup. The tables take {{near_bytes}}, spread across the content index's machines. Of two near copies, the one with more links from other sites is the main page.

### Learning how often a page changes {#change-rate}

Halve a page's wait when a visit finds a change, and grow it by half when a visit finds none. The wait settles near how often the page changes. The scheduler then weighs importance and what a visit buys, as step 9 said.

A page that sleeps for months and then wakes is found late, so every page has a longest wait. Sitemaps often say when each page last changed, and a news site's feed lists new articles within minutes.

### Where pages are kept {#page-store}

Each record in the page store holds the address, the fetch time, the server's answer and the page, compressed. An index maps each address to its latest record. The latest version of every kept page takes about {{latest_store}}, and the fetchers write about {{store_day}} a day.

In the background, the store rewrites its files, keeping each address's latest version. An exact copy becomes a pointer to the stored record it copies, which stays right when the main page changes. Older versions go to cheaper storage.

A notice to the indexing team may arrive twice, after a parser restarts. Each names the address and fetch time, so a repeat changes nothing.

### Many sites on one server {#shared-servers}

Thousands of small sites can share one server at a hosting company, so the crawler also limits requests per server address. Those hosts can be in different domains, on different frontier machines. A small shared store keeps a count per server address. A fetcher takes a slot before a batch, in one atomic step, so two can't both take the last one.

If a site's robots.txt is missing, everything is allowed. If the server errors or times out, we fetch nothing from that host, and try again later.

### Traps the rules don't know {#unknown-traps}

A shop's filters make endless addresses from one page. Fetch a page with and without a parameter, and compare text hashes. A parameter that changes nothing, a session's included, is dropped for that host from then on.

Some domains link to each other only to raise their scores. Count links by groups of domains that share an owner or a server, and a ring counts as one, as {{fig:ring-of-domains}} shows.

{{figure: ring-of-domains}}

Some domains answer every host name under them, so a link can invent endless hosts. The domain's budget catches it.

### A huge domain, and adding frontier machines {#hot-domain}

A huge domain can send its machine far more links than the rest. First compare its share with what one machine takes, {{frontier_rate}}. If it really outgrows a share, it gets a machine of its own, listed by name in the coordinator's table.

Some domains are platforms, where each blog or shop is its own host. One domain limit would starve thousands of separate sites. So these, also listed by name, get their limit and budget per host, and the limit per server address still protects their machines.

Adding a machine moves some domains to it. The new owner copies the rows and follows the change log like a standby, then takes over as a standby would.

### Several regions, and pages built by scripts {#other-ways}

With several regions, each crawls the hosts near it, and each domain still has one owner. Pages that show nothing until their scripts run go to a slower fleet that loads them in a browser with no screen, on a small budget of its own. A news crawl finds pages through feeds and sitemaps, in its own lane at the top.
