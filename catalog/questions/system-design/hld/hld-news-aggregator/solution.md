## The question {#question}

A news app collects articles from thousands of publishers, all day. It shows each reader a front page of their own, where several outlets reporting one event make one story. New stories reach pages within minutes.

When a publisher edits or removes an article, the page changes too. Design the system behind it.

{{figure: question}}

Here's one problem to keep in mind. A quake hits the town of Tarvo early one morning. Two outlets report it seconds apart, each in its own words, as {{fig:outlets}} shows.

Noor, a reader who follows science, should see one story about the quake, not two. How does the system know the two articles belong together? Step 3 answers half of it, and step 4 the rest.

{{figure: outlets@posts}}

## What we're building {#scope}

Ask before you design. These answers shape the rest.

| You ask | They say |
|---|---|
| How many publishers, and how much do they post? | About {{publishers}}, of which {{big_publishers}} post all day. Together they post about {{articles_per_day}}. |
| How fresh must a story be? | On a reader's page within a few minutes. For a busy publisher, within about {{fresh_target_min}} of posting. |
| How many readers? | {{dau}}, each opening the front page about {{loads_per_reader}}. |
| Do we host the article text? | No. Keep a title, a snippet (the first line or two), an image link and the text we need for grouping. The reader clicks through to the publisher. |
| What makes a front page personal? | The reader's interests, plus how big and how fresh a story is. A reader who isn't signed in gets a shared page. |
| What if a publisher edits or removes an article? | A removed article stops showing within about a quarter of an hour of us being told, and soon after we notice when nobody tells us. A publisher may also ask us to take one down. |
| Which languages? | Many. Stories are grouped within one language only. |

So we're building four things: collecting articles all day, showing one event as one story, ranking each reader's page, and following edits and removals.

Two of them come with limits. A busy publisher's post must be on pages within about {{fresh_target_min}}: that's its budget, the time a post has to reach readers. A removal must show within a quarter of an hour of us being told. And we must never overload a publisher.

We leave out paywalls, comments, search, alerts and ads. Nor do we translate, or learn what readers like from their clicks. Each reader comes with an interest vector, a list of numbers that describes what they read, and we only read it.

## The numbers that matter {#numbers}

Two sizes shape the design. Everything we ask of publishers, looking for new articles, fetching them and checking old ones again, comes to about {{crawl_qps}}. That's the small side, and a modest group of crawler servers takes it.

Reading is far bigger. In the busiest hour of the evening, the peak, readers make {{peak_read_qps}}. So the page load is where the cost lives, and where most of the design goes. Every other sum comes where it decides something.

## Step 1: Collect articles and show the newest {#first-page}

Readers open a front page and see what publishers just posted. Start with the simplest design that does that.

> Think first: What's the simplest thing that gets publishers' new articles onto a page?

Nearly every publisher keeps a **feed**: a short file at a fixed address that lists its newest articles, each with a link, a title and a time. A crawler, a program that fetches pages from the web, wakes on one timer every few minutes. It reads each publisher's feed, and fetches every link it hasn't seen.

Each new article becomes a row in an articles table: its address, title, snippet and time. The address is unique, so a link seen twice is still one row. The insert below simply does nothing the second time.

```sql
-- the crawler, for each new link in Harbour Post's feed
INSERT INTO articles (address, publisher, title, snippet, posted)
VALUES (:address, 'Harbour Post', :title, :snippet, :posted)
ON CONFLICT (address) DO NOTHING;
```

{{figure: articles-table}}

The front page is one query, a request to that table for the most recent articles first. A feed service, the server that answers every page load, runs it.

```sql
-- Noor opens the front page
SELECT title, snippet, address, publisher
FROM articles
ORDER BY posted DESC
LIMIT :page_size;
```

We don't wait for publishers to tell us when they post. Many never send word, and a lost message is never noticed. So we go and look.

{{figure: newest-page}}

This works for a handful of publishers. {{fig:newest-page}} shows what it does with the quake: two rows, from two outlets, about one event. And one timer can't suit every publisher. Harbour Post posts every few minutes, and Ridge Weekly posts twice a week.

## Step 2: Decide how often to check each publisher {#how-often}

One timer for everyone has to pick one interval, and either choice hurts someone.

> Think first: Harbour Post posts all day and Ridge Weekly twice a week. Should both be checked the same way?

Harbour Post needs checking often. Its post should be on pages within {{fresh_target_min}}, and the check is only the first wait. Grouping the post and building pages come after it.

Ridge Weekly needs almost nothing. {{fig:two-publishers}} shows a quarter of an hour of both.

{{figure: two-publishers}}

| Option | Verdict |
|---|---|
| Check all {{publishers}} every minute | Works at a cost: {{poll_flat_qps}}, nearly all finding nothing |
| Check everyone every {{small_poll_min}} | Works at a cost: Harbour Post's news is up to that late, half its budget, before the later waits |
| An interval per publisher, set by how often it posts | Our pick |

Neither breaks. But checking everyone every minute sends several times the requests we need, and publishers pay for them too.

So each publisher gets its own interval, set from how often it posted over the last day. It stays between a short bound of {{big_poll_min}} and a long one of {{small_poll_min}}. Harbour Post stays at the short bound, and Ridge Weekly sits at the long one. This is **adaptive polling**: checking each source at a pace that follows how often it changes.

The last day matters. A rule that waited longer after every empty check would push Harbour Post out to the long bound. It often goes a few minutes without a post.

A scheduler, a small service that keeps the next check time for each publisher, hands out the ones that are due. It also caps the requests to each publisher, so we stay polite however many crawlers run. A check asks for the feed only if it changed, so a quiet feed costs one short "not changed" answer.

Some publishers ping us, sending a short message when they post. A ping only moves that publisher's next check earlier. It never replaces the checks, since a lost ping would lose a post.

{{figure: checks-a-second}}

{{fig:checks-a-second}} draws the two to scale. Our pick checks the {{big_publishers}} that post all day every minute, and the rest at the long bound: {{poll_qps}} in all.

In return, a quiet publisher that suddenly posts is noticed up to {{small_poll_min}} late. Ridge Weekly's quake report is one of those. And the page still shows the two quake reports as two unrelated rows.

## Step 3: Show one event as one story {#same-event}

Now the problem from the start. "Quake shakes Tarvo" and "Tremor rattles Tarvo valley" are one event, and Noor sees two rows.

> Think first: Two outlets report one quake in their own words. How do we know they belong together?

{{figure: three-matches}}

{{fig:three-matches}} tries three ways. Matching titles fails at once: outlets word them differently, and these two share one word.

A near-duplicate hash is a short fingerprint that comes out the same for nearly the same text. It catches a wire story, one a news agency writes for many outlets to print word for word. It misses two outlets writing their own. What the two articles share is their meaning.

So a model, a program trained on a great deal of text, turns each article into an **embedding**. That's a list of numbers where articles about the same thing sit close together, in any words. Two articles are alike when their embeddings are near each other, like two points on a map.

A story keeps the average of its articles' embeddings: one point that stands for the story. A new article looks for the nearest open story. If that story is close enough, the article joins it. If not, the article opens a new story.

{{figure: story-points}}

In {{fig:story-points}}, the open stories in English are "Ferry strike" and "Cup final". Harbour Post's quake article lands far from both, so it opens "Tarvo quake". Ridge Weekly's comes next, lands close to it, and joins.

We compare with the average, not the newest article. Each article can drift a little from the one before: a quake, then aid for Tarvo, then a concert to raise money. Compared only with the newest, each one is close enough, and the whole chain ends up as one story. The average moves slowly, so that's less likely, though not impossible.

A story stays open to new articles for {{open_days}}, so about {{open_clusters}} are open at once.

With one average each, that's {{cluster_bytes}}, which fits in memory.

> Know first: a nearest-neighbour index keeps many points and finds the ones closest to a new point quickly, without comparing it with every point it holds.

The open stories sit in one shared index of that kind, kept in memory. Grouping workers take new articles from the crawlers, embed them, search the index and write the story. For now, any worker may take any article.

{{figure: outlets@story}}

The model is the price: running it on every article is the slow part. And one closeness threshold, the distance under which an article joins, has to be tuned by trial.

Too loose, and Noor sees two events as one story. Too tight, and one event splits in two.

## Step 4: Handle two articles about one event at once {#two-at-once}

Step 3 filed one article at a time. Real articles arrive together. Both publishers' checks happen to fall at 6:16, so one worker takes Harbour Post's quake article, and another takes Ridge Weekly's, a few milliseconds apart.

> Think first: Two quake articles reach two workers a few milliseconds apart. What does each one see?

Each searches the index, and each finds nothing close, since neither quake story exists yet. So each opens one, and Noor sees the quake twice.

This is a race: two workers act on the same data at once, and the result depends on timing. {{fig:two-workers}} shows it. Both searches finish before either write.

{{figure: two-workers@race}}

| Option | Verdict |
|---|---|
| Make the search faster | Breaks: the gap is between the search and the write, and both workers still fall in it |
| Lock the language in the story store for each article | Works at a cost: one writer at a time anyway, plus a lock over the network per article |
| One consumer per language, fed by a queue | Our pick |

A lock is a mark that lets one worker in at a time. A unique key, a value the store allows only once, can't help either: an event has no exact key, only closeness. Merging duplicate stories later works, but Noor sees the quake twice until the merge runs.

So we let one worker write a language's stories. That's a **single writer**: one worker owns a set of data, so no two can race on it. Here is how articles reach it.

1. Crawlers put each new article on an article queue: a list of messages that waits for workers. Our queues keep messages for a few days.
2. Many embedding workers take from it. Making embeddings is the slow part, and it shares nothing, so any worker can take any article.
3. Each worker also works out the article's language and writes it on the article row. It puts the article and its embedding on a second queue, the language queue, split into one part per language.
4. One consumer per language, a worker that reads its part in order, takes one article at a time. It holds that language's open stories in memory, searches them, and writes the story row.

{{figure: article-path}}

Now the English consumer takes the two quake articles in turn. The second finds the story the first one opened.

{{figure: two-workers}}

One consumer is fast enough. The busiest language, half of all articles, gets {{lang_peak_qps}} at peak. Filing an article, the search and the story write, takes so little that this keeps its consumer busy {{cluster_busy}} of the time.

The heavy part, making embeddings, runs in parallel on {{embed_workers}}, for every language together.

A consumer commits its place, saving how far it has read, only after the story row is written. If it crashes, the queue hands the next consumer everything after that place, so some articles come again.

Each message carries the article's text hash and fetch time. The consumer skips one with the same hash or an older fetch, and lets a newer one replace the old version. On a restart, it rebuilds its open stories from the story store.

What it costs: a language is grouped only as fast as one consumer goes. If it stops, that language's new articles wait in the queue. Go deeper says how another takes over without two writing at once.

## Step 5: Rank a page for each reader {#personal}

The page now shows stories, newest first, the same for everyone. But Noor follows science, so their page should put the Tarvo quake above the Cup final.

> Think first: What does the ranker need to put the quake at the top of Noor's page?

Noor's interest vector is an embedding of what they read, kept in a profile store. It's the same kind of list as a story's average, so closeness works the same way.

A ranker scores stories for Noor. Each story gets three parts: how close it is to Noor's interests, how big it is, meaning how many outlets report it, and how fresh it is. They add up to a score, and the best come first.

{{figure: noor-scores}}

In {{fig:noor-scores}}, the quake is close to Noor's interests, fairly big and very fresh, so it leads. A reader who follows sport gets the Cup final first, from the same three stories.

The ranker doesn't score every story. Most open stories are old or tiny, and would never make a page. So each language has a pool: its {{candidate_pool}} biggest and freshest stories. That's the **candidate pool**, the short list a ranker scores for a page.

Every minute, each ranker loads every language's pool into memory: {{languages}}, {{pools_bytes}} in all. One pool for every language wouldn't do. The big languages would fill it, and a reader of a small one would find nothing.

A reader who isn't signed in gets a shared page for their language, ranked by size and freshness alone. It's ranked once a minute, for everyone.

For now, the ranker runs on every page load. At the evening peak, that's a rank for each of {{peak_read_qps}}.

## Step 6: Afford a ranked page at the evening peak {#keep-pages}

Step 5 ranks on every load. Ranking takes processor time, and the evening peak brings the most loads.

> Think first: At peak, {{peak_read_qps}}. How often do we rank Noor's page?

One core, a single processor in a server, ranks about {{rank_per_s}}. We plan to run each group of servers at {{target_util}} of what it can do, to leave room for bursts, short spikes of traffic.

So ranking every load at the peak takes {{every_load_cores}}.

{{figure: ranking-cores@two-ways}}

| Option | Verdict |
|---|---|
| Rank on every load | Works at a cost: {{every_load_cores}}, and Noor's second load a minute later is ranked again for the same answer |
| Rank every reader ahead, every few minutes | Works at a cost: {{ahead_cores}}, nearly all for readers who aren't there |
| Rank on a miss, and keep the page for minutes | Our pick |

So we rank only when a reader has no page kept. The ranker returns the best {{feed_entries}} for Noor, and a page cache, a fast store that keeps answers ready, holds them for {{feed_ttl_min}}. A load that finds nothing kept is a miss. That keep time is the page's **TTL**, its time to live: how long a kept copy lasts before it's thrown away.

{{figure: noor-twice}}

Loads come in short bursts. Noor opens the page, reads an article, and comes back a minute later, as {{fig:noor-twice}} shows. The second load finds the kept page.

So only {{cache_miss_pct}} of loads need a rank, {{miss_qps}} in all.

At that rate, {{ranker_cores}} have room to spare.

{{figure: ranking-cores@on-miss}}

When the cache misses and the rankers are full, a reader gets the shared page until theirs is ranked. They see a good page for a moment, just not their own.

The kept page adds the last wait to a new post's path. {{fig:post-to-page}} lays the waits end to end: the check, the grouping, the next pool load, then the kept page.

{{figure: post-to-page}}

Say the consumer keeps up with its queue, and the story is big and fresh enough to make its language's pool. Then a busy publisher's post can be on any page in at most {{fresh_big_min}}, inside its budget. A quiet one's takes up to {{fresh_quiet_min}}, and we say so. Keeping pages for an hour would save more ranking, but busy publishers' news would miss their budget.

We accept a page up to {{feed_ttl_min}} old. And Noor's kept page lists the Tarvo story. What if an article in it is pulled?

## Step 7: Notice an article that changed or went away {#look-again}

At 11:00, Ridge Weekly quietly deletes its quake article, which had the strength wrong. Nobody tells us. We fetched it once at 6:16 and never looked again.

> Think first: Ridge Weekly deletes its article at 11:00 and tells nobody. How and when do we find out?

We look again. Each article is rechecked a few times over its life: an hour, six hours, a day and a week after it was posted. Most edits and removals come early, so the rechecks come close together at first.

An article in a pool story is rechecked every {{pool_recheck_min}} as well. Pages are ranked from the pools, so nearly every article a page can show is checked that often.

{{figure: article-life}}

A recheck asks for the page only if it changed. We keep a hash of each article's text, a short fingerprint that changes when the text does. A changed hash sends the article back through the article queue, with a newer fetch time, to update its embedding, story and title.

A missing page needs more care. Only a "not found" or "gone" answer counts, and only when a second check a minute later agrees. A page that now sends us to the home page, or comes back nearly empty, gets the same second check.

An error or a timeout is tried again later. Otherwise one outage at Ridge Weekly would remove every article it has.

A confirmed removal becomes a gone event: a message that says this article is gone. It needs no embedding, so it goes straight to the language queue the article row names.

The consumer marks the article removed and updates its story. The story row keeps each live article's embedding and the count, so the consumer can take this one out of the average.

{{figure: pulled-article}}

Removed is a state, never a deleted row. The row stays, with a mark that says removed, and the mark is final. That's a **tombstone**: a mark that something was removed, kept so that nothing brings it back.

A deleted row could come back, from a late recheck of an old copy or a replay after a crash. Both now find the mark and stop.

Order matters too. Say an edit was fetched just before the removal, and is still with the embedding workers when the gone event reaches the consumer. The edit arrives second, finds the mark, and the article stays removed.

Rechecks add {{recheck_qps}} to our requests, more than the checks for new articles. They share each publisher's cap, and the cap wins: at a busy publisher, the most-shown articles go first, and the rest wait longer than {{pool_recheck_min}}.

An article on no page goes up to six days between its last two rechecks. After the last one, a week on, only a ping or a takedown finds a removal.

The story row has changed now. But Noor's kept page, and millions of others, still list the Tarvo story.

## Step 8: Keep a pulled article off pages already built {#pulled-story}

The Tarvo story is the day's top story. It sits on nearly every kept page, and each still shows Ridge Weekly's pulled article.

> Think first: The Tarvo story is on nearly every kept page. How do we keep Ridge Weekly's pulled article off them?

| Option | Verdict |
|---|---|
| Delete every kept page that lists the story | Breaks: nearly the whole cache empties at once, and the rankers get {{cold_over}} the load they were bought for |
| Let kept pages run out | Works at a cost: the article shows up to {{feed_ttl_min}} longer, inside the quarter hour, and an edited title waits as long |
| Keep ids, and read the story rows on every load | Our pick |

Throwing away kept copies when what they hold changes is **cache invalidation**. Here it backfires. The Tarvo story is on nearly every page, so nearly every reader misses at once.

{{fig:ranking-cores}} shows that load beside the rankers we bought. About half the readers would get the shared page until the cache refills.

{{figure: ranking-cores@cleared}}

Letting pages run out meets the quarter hour. But for a modest price, a removal can show within seconds, and so can an edit, such as Ridge Weekly fixing the quake's strength.

So a kept page holds story ids only, never their text. On every load, the feed service reads the story rows for the ids it shows. A story row holds the story's title and its live articles. The shared page for signed-out readers is kept as ids too, so it reads the same rows.

{{figure: noor-kept-page}}

A story with every article removed is skipped, and the gap is filled from the spares. A kept page holds {{feed_entries}}, and shows only {{page_size}}. In {{fig:noor-kept-page}}, one of Noor's stories loses its only article, so the next one moves up.

Reading rows costs {{story_row_reads}} at peak. Nearly all hit a small cache on each feed server. That works because pages draw on only a few thousand pool stories a language. Each feed server keeps a row for {{row_cache_s}}, so an edit or a removal shows within that time.

One wait is left. The gone event still waits its turn in the language queue. What if the queue is stuck?

## Step 9: Honour a takedown while the queue is behind {#takedown}

At 19:00, Harbour Post sends a takedown for one of its Tarvo articles: a request to remove it now. The English consumer is down after a bad release, and may stay down for an hour. So the gone event could wait an hour, far past the quarter hour.

> Think first: A takedown arrives while the English consumer is down. How is it gone within the quarter hour?

{{figure: takedown-wait@wait}}

Putting the takedown through the queue like any gone event waits for the consumer. Letting it edit the story row directly makes two writers on one story again: the takedown and the consumer.

So the takedown writes somewhere else. A small removed list sits in the story store, holding only article addresses. A takedown service takes these requests. It writes the article's address to the removed list at once, then puts a gone event on the language queue.

Each feed server reloads the removed list every {{row_cache_s}}, and hides listed articles on every page, shared or personal. The consumer applies the gone event when it's back, and the story row catches up.

{{figure: takedown-wait@list}}

The list stays small. An address leaves it once the consumer has applied its gone event and the row caches have run out. The tombstone on the article row stays for good.

A recheck that confirms an article gone does the same. It writes the removed list, then queues its gone event, so a quiet removal never waits on a stuck queue either.

Anyone can send us a request, so a takedown must prove who sent it. It's a **signed request**: it carries a code made with a secret key that only the publisher and we know. We check that code, the signature, and that the article's address belongs to that publisher.

Without a valid signature, a request only brings the next recheck forward. No stranger can remove an article.

If the story store itself is down, the feed servers keep showing the rows and list they last read. New removals wait until it's back, the one case that can stretch the quarter hour.

The trade is a second small thing each feed server reads. Who writes what stays clear. The takedown service and a confirmed recheck write the removed list, and only the consumer writes stories.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Harbour Post's quake article, from its feed to its story.

{{figure: flow-article}}

The second is Noor opening the front page, on a miss.

{{figure: flow-page}}

The third is Ridge Weekly's article going away.

{{figure: flow-removal}}

A signed takedown writes the removed list and the gone event the same way. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: grouping one event, two workers at once, and the cost of ranking at peak. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: publishers, freshness, readers, removals |
| 8 | Steps 1 and 2: a crawler and a table, then each publisher at its own pace |
| 12 | Steps 3 and 4: grouping by meaning, and one writer per language |
| 12 | Steps 5 and 6: ranking for each reader, and keeping pages |
| 8 | Steps 7 to 9: rechecks, pages already built, takedowns |

Don't open with arithmetic. Give the two sizes, then do each sum where it decides something. Here, that's the checks a second, one consumer's load, and the ranker cores.

Expect a push on one of these. Each is answered under Go deeper.

- A language's consumer stops. What happens to its articles?
- Two stories turn out to be one event. What now?
- One wire story is printed by fifty outlets. Is it a big story?
- A big story breaks. Does a kept page hide it?
- A language grows too big for one consumer.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a crawler, a table and a newest-first page, and met each job in turn. Each fix lives somewhere on the final map.

1. Collecting: a crawler reads each publisher's feed into one table.
2. Publishers differ: each is checked at its own pace.
3. One event, many outlets: embeddings, and the nearest open story.
4. Two articles at once: one consumer per language, behind a queue.
5. A page of one's own: a ranker scores each language's pool against the reader's interests.
6. Page loads at peak: rank on a miss, and keep the page for minutes.
7. Edits and removals: rechecks, and a removed mark that is final.
8. Pages already built: ids only, with story rows read on every load.
9. A stuck queue: a removed list that takedowns and confirmed rechecks write at once.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a language's consumer stops {#owner-stops}

A consumer can stop, or stall: a long pause, then it wakes and carries on. If a new one has taken over by then, two write one language, and the race of step 4 is back.

So owning a language is a **lease**: the right to own it for a few seconds, which the owner keeps renewing. A lease store, a small store kept for this, grants it. Each new lease of a language carries a number one higher than the last.

The story store checks that number on every write, and refuses one lower than the highest it has seen. When the old owner wakes, its writes are refused, and it stops.

{{figure: consumer-stops}}

The new owner first writes its lease number to the story store, so the old owner is shut out from that moment. Then it rebuilds the open stories and reads the queue from the last saved place. An article written but never committed comes again, with the same hash and fetch time, and is skipped.

Catching up is quick. The embeddings are already made and wait in the language queue, so only filing is left. An hour of the busiest language at peak takes the consumer about {{catchup_min}} to clear, on top of the new articles.

In that time, its new stories reach pages late. Removals still go by the removed list.

### Two stories that turn out to be one {#stories-drift}

Sometimes a story opens before its event is clear. "Blast at Tarvo mine" and "Tarvo quake" turn out to be one event, and their averages drift together. After each join, the consumer checks whether the story now sits close to another. If so, it merges them itself, so the merge can't race with a join.

{{figure: two-stories}}

The smaller story's row now points to the bigger one. A kept page that lists the old id follows the pointer when the feed service reads the row, so no kept page needs changing. A page that lists both ids shows the story once.

### The same wire story, printed many times {#wire-copies}

A news agency writes one story, and fifty outlets print it word for word. All fifty join one story, which then looks huge. We find such copies with **SimHash**: a fingerprint where nearly the same texts get nearly the same fingerprint. Copies whose fingerprints differ in only a few places fold into one article, shown once, with the outlets that carried it.

A story's size counts distinct reports. All copies of one wire story count once, and so does one publisher. So neither fifty reprints nor one outlet's ten updates can make a story big.

### Breaking news faster than a kept page {#breaking-news}

A kept page can hide a big new story for up to {{feed_ttl_min}}. For a story that grows very fast, such as the Tarvo quake in its first minutes, each language keeps a short breaking list. Its consumer adds a story when outlets pile onto it within minutes.

The feed service reads the breaking list on every load, like the removed list, and puts a breaking story near the top of a kept page that lacks it.

### The page cache empties at peak {#cold-cache}

A restart of the page cache in the evening sends every load to the rankers: {{cold_over}} what they were bought for. Each ranker takes what it can and turns the rest away at once. A turned-away load gets the shared page for its language, which the feed service keeps ready.

Each ranked page goes into the cache, so misses fall reader by reader. Within one keep time, every reader who came back has their own page again.

### Pings, two addresses and a crawler crash {#collecting}

A publisher's list of every page on its site is a hint, like a ping. It moves a check earlier, and never replaces one.

One article often has several addresses, with tracking bits added or a mobile version. Most pages name a canonical address, the one the publisher calls the real one. We store the article under that, so two links join one row.

A crawler can crash after fetching a page and before queueing it. The scheduler marks a link done only once its article is on the queue, so another crawler fetches it again, into the same row.

When a publisher answers "too many requests", its cap halves, then grows back slowly.

### A language outgrows one consumer {#big-language}

If English grew far bigger, one consumer couldn't keep up. Split it by topic: a quick classifier sends each article to sport, politics, science and so on, each part with its own consumer and open stories.

The classifier can split one event, too: a quake that stops a match may open a story in science and one in sport. Readers see both until a matcher, a small job that looks for close pairs, sends a merge message to each owner.

One owner adds the other's articles to its story. Then the other writes a pointer to it, so each writes only its own stories.

### A better embedding model {#new-model}

Old and new embeddings can't be compared, so a new set of open stories is built beside the old one. Embedding workers re-embed recent articles from the text the article store keeps, onto a new language queue. A second consumer per language files them.

Readers' interest vectors are in the old model too. So pages switch only once the profile store holds new-model vectors as well. The old story rows stay until every kept page that lists them has run out.
