## The question {#question}

A social network wants search over its posts. People type words or hashtags, and get back the posts that hold them, ranked for them. Results must include posts from the last few seconds, respect each viewer's privacy, and come back fast, even when a world event brings a flood of posts. Design the search service.

{{figure: question}}

We'll follow one post the whole way. During a solar eclipse, Maya posts "Watching the #eclipse from the pier" at 10:05:00. Leo follows her, and searches "#eclipse" at 10:05:03. Her post should be there, near the top.

Here's one problem to keep in mind. At 10:20, Maya deletes that post. By 10:21, no one may see it.

Yet its id sits in a list for every word in it, on every machine that holds a copy. How does it vanish, from data built to be read, not changed? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many posts, kept how long, and how many searches? | About {{posts_per_day}}, kept searchable for {{retention_years}}, and about {{searches_per_day}}. The busiest hour is {{peak_factor}} the average. |
| What do people search for? | Words and hashtags in posts, and other people. A hashtag is just another word. Finding people is a separate, much smaller index, covered at the end. |
| How fresh must results be? | A post should be found within a few seconds. Under heavy load a late post beats a lost one, but the system should say how late it is. |
| What does privacy mean here? | Some posts are public, some for followers only. People block and mute others. A post that's deleted or made private must disappear within a minute. |
| Does every viewer see the same order? | No. The match, how recent, and likes count. So do whether the viewer follows the author, and the viewer's language. |
| Do bursts happen? | Yes. A world event can bring {{burst_factor}} the usual posts for several minutes. Rarely, as at an eclipse's totality, {{stress_factor}} for {{stress_s}}. |

So we're building four things.

Find the posts that hold the searched words, across everything kept. Find each new post within seconds of its writing. Rank the results for the person searching. And never show a post that person may not see.

It should also hold up. A page of results comes back within {{page_budget_ms}}. In a burst, fresh results may lag and say so, but posting never fails and no post is lost.

We're not building typeahead, the words suggested as you type. Nor spelling fixes, image search, ads, trending topics, or search over private messages.

## The numbers that matter {#numbers}

Four numbers drive this design. Each comes back in the step it decides.

- The index is what we build ahead of time to find posts by word. In all it's {{index_bytes}}: {{total_posts}} kept, at {{bytes_per_post}} each. That's far more than one machine holds.
- Posts arrive at {{write_qps}} on an average day, more than one machine can index.
- In a large burst, that's {{burst_qps}}. The burst, not the size, sets how many machines the recent posts need.
- Searches peak at {{peak_search_qps}} in the busiest hour. That sets how many copies of each machine answer them.

## Step 1: Find the posts that hold a word {#one-machine}

Leo types "#eclipse". He wants the posts that hold it, newest and best first. Start with the simplest design that does that.

> Think first: Leo searches "#eclipse". How do we find the posts that hold it without reading every post?

Reading every post won't do. That's {{total_posts}} kept, for every search. Instead, we work out the answer ahead of time, one word at a time.

For every word or hashtag, keep the list of ids of the posts that hold it, newest first. That's an **inverted index**: a list of posts for each word, the other way round from a post's list of words.

Take three small posts: Maya's post A at 10:05, Leo's post B at 10:04, and Ravi's post C at 10:06. B says "The pier is closed today", and C says "#eclipse tonight". Little words like "the" are left out.

{{figure: three-posts}}

```text
#eclipse   C, A
pier       A, B
watching   A
closed     B
today      B
tonight    C
```

A search for "#eclipse" reads one list and gets C, then A. A search for "#eclipse pier" walks both lists from the top, together, and keeps the posts in both: A. Newest first means a search can stop as soon as it has enough.

Beside the lists, keep a row per post with what ranking needs: its author, its time, its audience and its likes. Each post takes {{bytes_per_post}} of index: its entries in the word lists, and its row. One machine can hold all this, the way a database's text search does.

Adding a post means adding its id to one list per word in it. Reading is fast. But changing an id already in a list is slow.

The lists are packed: ids squeezed end to end in as few bytes as possible, with no gaps to edit. Hold on to that.

At our size, one machine won't do. The whole index is {{index_bytes}}, and posts arrive at {{write_qps}}.

## Step 2: Split the index over many machines {#split-posts}

One machine holds about {{shard_mem}} of index in memory, and adds at most {{shard_write_cap}}. We have {{index_bytes}}, and {{write_qps}} even on an average day. Both break.

> Think first: The index has to be split. What decides which machine a post's ids go to?

Each piece of a split is a **shard**: one machine's part of the data. There are three ways to cut it. {{fig:split}} follows post A's three words through each.

{{figure: split}}

Split by word, and each word's list lives on one shard. A search for one word then asks one shard.

But a common word such as "today" sits in {{common_word_pct}} of posts. Over every post kept, its list alone is {{common_list_bytes}}, as {{fig:common-word}} shows. None of our machines holds that in memory.

{{figure: common-word}}

Splitting just the big lists over several machines doesn't save it: searches for common words ask many machines again.

And a post is still a write per word. Post A becomes three writes, to three machines, and a usual post is twenty. In a large burst that's {{term_write_msgs}}. And every search for a trending tag, one everyone is posting and searching right now, lands on the one shard that holds it.

Split by time, and each hour has its own shard. Old shards go quiet, but every new post lands on the newest shard. That's {{write_qps}} on one machine, already more than it adds.

So split by a hash of the post id. A hash turns the id into a number, spread evenly, and that number picks the shard. The whole post, every word in it, lands on one shard: one write per post. Every shard takes the same share of the writes, however busy a word is.

| Option | Verdict |
|---|---|
| Split by word | Breaks: a common word's list outgrows a machine, and a post is a write per word |
| Split by time | Breaks: every new post lands on the newest shard |
| Split by a hash of the post id | Our pick |

The cost is reads. Any shard may hold a match, so every search asks every shard and merges their answers. And so every shard takes every search: {{peak_search_qps}} in the busiest hour.

> Know first: a replica is a copy of a shard on another machine. Copies share the searches, and if one fails, the others answer. One copy answers at most {{shard_read_cap}}, and indexing runs on cores of its own, so a copy adds posts at its full rate while it answers. We plan to use {{target_util}} of any limit, and keep one copy spare.

So each shard runs as {{hot_replicas}}, and every copy adds every post of its shard. Held all in memory, the index is {{all_mem_shards}}, each in {{hot_replicas}}: {{all_mem_machines}}.

## Step 3: Keep the recent days close {#recent-first}

That's {{all_mem_machines}} in memory, nearly all full of old posts. Yet {{recent_share}} of searches are answered in full by the last week alone.

> Think first: Most searches want this week's posts. Why ask a shard of three-year-old posts for every one of them?

Split by age first, then by post. The last {{hot_days}} stay in memory, split by a hash of the post id. That's the **hot tier**: the recent part of the data, on fast machines, because most reads want it.

How many hot shards? Memory alone needs {{hot_shards_mem}}.

But a large burst brings {{burst_qps}}, and at our planned load a shard adds {{planned_write}}. That needs {{hot_shards_write}}, as {{fig:how-many-shards}} shows.

{{figure: how-many-shards}}

So the write rate sets the count, not the memory. Memory-sized shards would survive a burst, but at {{mem_sized_load}} of what they can add. That leaves no room to fall behind and catch up, or to grow.

We run {{hot_shards}}, each in {{hot_replicas}}: {{hot_nodes}}.

Older posts move to disk, a week at a time: {{cold_shards}}. Splitting by time is fine here, since no new posts arrive in an old week. Each week is still split by post id over shards of its own, and copied for the searches that reach it. In the busiest hour, up to {{old_search_qps}} reach the newest week.

{{figure: old-and-new}}

A search asks every hot shard. Only if recent posts don't fill a page does it read the older weeks, newest first.

Each week keeps a small summary in memory of the words it holds, so a search skips weeks without the word. It reads several weeks at once, and stops when the page is full. If time runs out first, it sends a partial page. {{fig:old-and-new}} shows that order.

In exchange, a search for something old is slower, since it reads from disk. A much-liked old post never shows if this week's posts fill the page. And each day, the oldest day in memory moves to disk. Go deeper shows how.

Even so, a search asks {{hot_shards}} at once, and waits for the slowest.

## Step 4: Answer fast when one shard is slow {#slow-shard}

Each shard misses its deadline {{slow_shard_pct}} of the time, say from a pause or a busy disk. That's rare for one shard. But a search waits for all {{hot_shards}}.

> Think first: Each shard misses its deadline one time in a hundred. How often is a search held up, and what should it do?

If shards are slow independently, a search meets at least one slow shard {{slow_query_pct}} of the time. Each shard asked adds another chance, as {{fig:one-late}} shows.

{{figure: one-late}}

The slowest answers of a service are its **tail latency**. Asking many shards turns one shard's rare tail into the search's common case. Faster machines make each slow answer rarer, but every search still asks every hot shard.

So give each shard a deadline of {{shard_deadline_ms}}, inside the page's {{page_budget_ms}}. The query service, the servers that take each search, merges what came back by then. If a shard is missing, it marks the page partial.

{{figure: slow-answer}}

| Option | Verdict |
|---|---|
| Wait for every shard | Breaks: {{slow_query_pct}} of searches wait on a slow shard |
| A deadline, and a partial page | Our pick |

A missing shard isn't a missing topic. Shards hold posts picked at random by hash, so it takes away a random one of {{hot_shards}} shares of the matches, across every topic.

That's the trade: a partial page misses one shard's matches. Leo might not see Maya's post until he searches again. Go deeper shows how a second copy cuts that.

Now every hot shard's best answers come back in time. Which of them make Leo's page?

## Step 5: Rank the results for this viewer {#one-page}

Leo follows Maya. Her post should rank above a stranger's with the same words. Ravi doesn't follow her, so he may see another order.

> Think first: Every hot shard sends its best matches. How do we pick Leo's page without ranking thousands of posts for him?

Ranking for Leo needs Leo: whom he follows, and his language. That's costly per post. So we rank in two stages.

First, each shard scores its own matches cheaply, by how well they match, how recent they are, and their likes. Likes sit in each post's row. Unlike a packed list, a row has a fixed size, so its like count can be overwritten where it sits. A stream of like events does that every few seconds.

Each shard sends back its best {{top_k}}. From all {{hot_shards}}, that's {{merged_candidates}}.

The query service keeps the best {{rerank_pool}} by the cheap score, and ranks only those for Leo.

But think about Maya's post. At #eclipse rates, her shard has thousands of matches from the last minutes. Hers is three seconds old with no likes, so the cheap score rarely puts it in her shard's best {{top_k}}. Following her would never get a say.

So the query service first reads whom Leo follows from the follow graph, the store of who follows whom. It sends up to {{follow_cap}} of them with the search. If he follows more, it sends the ones he interacts with most, and the rest rank as strangers.

Each shard also sends its best {{followed_k}} by those authors. They join the pool, so Leo's ranking sees {{rerank_size}}.

{{figure: page-from-shards}}

This is **two-stage ranking**: a cheap score on many, then a costly one on the few best. We count its cost in cores, the processors inside a machine, kept busy through the busiest hour.

| Option | Verdict |
|---|---|
| Rank every returned post for Leo | Works at a cost: {{rerank_all_cores}} in the busiest hour, mostly for posts that never make the page |
| Each shard's best by the cheap score only | Breaks: a followed author's new post rarely makes the cut |
| A cheap score, plus followed authors, then Leo's ranking on the few | Our pick |

Ranking {{rerank_size}} for every search costs {{rerank_cores}} in the busiest hour. And a stranger's post that its shard ranked low is never ranked for Leo, even if he'd have liked it.

The index only finds what was added to it. How does Maya's post get in within seconds?

## Step 6: Find a post seconds after it's written {#new-posts}

Maya posts at 10:05:00. Leo searches at 10:05:03, and her post should be there.

> Think first: Leo searches three seconds after Maya posts. What has to happen in those three seconds, and what can Maya not wait for?

Maya can't wait for the index. Adding her post to every copy of its shard before answering her means waiting on the slowest of {{hot_replicas}}. And if one copy is down, posting fails.

So the post service saves Maya's post in the post store, the database that keeps every post and has the final word on it. Then it appends the post to a **log**, such as Kafka. A log is a list of messages that only grows. Each reader works through it at its own pace, and can go back and read it again.

The log is split the same way as the hot tier, so each shard has its part. The log keeps copies of its own, and confirms an append only once they hold it. Otherwise a failed log machine could lose a post Maya was told was saved.

Then the post service marks the post sent, and answers Maya. She's done.

{{figure: maya-posts}}

Each copy of her shard reads its part of the log. It adds her post to a segment: a small, fresh piece of the index, in memory, beside the big packed lists. Every {{refresh_s}}, the shard makes its segment searchable.

{{figure: every-second}}

| Option | Verdict |
|---|---|
| Add the post to every copy before answering Maya | Breaks: posting waits on the slowest copy, and fails when one is down |
| Rebuild the index every minute | Breaks: Leo waits up to a minute |
| Save, append to a log, answer; index from the log | Our pick |

A post added twice is harmless. Its id is its key, the value the index files it under, so a copy that reads it again keeps one. In the background, segments are merged into the bigger packed lists.

What it costs: Maya's post is findable within about {{refresh_s}} of her answer, not at once. And saving and appending are two writes. Go deeper shows how a crash between them loses nothing.

What happens when posts come faster than the shards can add them?

## Step 7: Keep posting up in a burst {#big-burst}

A large burst, {{burst_qps}}, fits the shards we sized.

But totality runs from 10:08 to 10:18. For those ten minutes, the rate reaches {{stress_qps}}. Every hot shard together adds {{write_capacity}}.

> Think first: At totality, posts arrive faster than every hot shard together can add them. What happens to the extra?

{{figure: eclipse-rates}}

Throwing posts away is out. Their authors were told they were saved. Adding more copies of each shard doesn't help either: every copy adds every post, so copies add searches, not writes.

Adding shards during the burst is too slow. New shards start empty, but each needs {{hot_replicas}} started, and the log must be split again. That takes longer than ten minutes. Sizing the hot tier for totality works, at a price: {{stress_shards}}, every day of the year, for ten minutes that come rarely.

So let the log hold what the shards can't take yet. Posting never waits for the index, so Maya and everyone else still post. Only the post store and the log must keep up, so they're sized for {{stress_qps}}.

The shards fall behind, and catch up once the rate drops. How far behind a reader is from the newest message in the log is its **consumer lag**. Each shard copy reports its own. A search says how fresh its results are.

{{figure: totality}}

| Option | Verdict |
|---|---|
| Drop posts the shards can't take | Breaks: people lose posts they were told were saved |
| Add shards during the burst | Breaks: new shards take longer than the burst to start |
| Size the hot tier for totality | Works at a cost: {{stress_shards}}, all year |
| Let the log hold them, and report the lag | Our pick |

We pay in freshness. At 10:18, {{backlog_posts}} are waiting, and the newest post is found {{lag_end_s}} late. Nothing is lost.

For an event known ahead, such as an eclipse, we add shards the day before, and split the log into more parts to match. New posts go to them. Old posts stay put, since every search asks every shard anyway.

Search is now fast, fresh and ranked. But it shows Ravi posts he may not see.

## Step 8: Show each viewer only what they may see {#who-may-see}

At 10:07, Maya posts again, for followers only. Ravi doesn't follow her, and searches "#eclipse". The index holds words, not viewers. So it returns her post to him.

> Think first: The index holds no viewer. How do we keep Maya's followers-only post from Ravi?

Leaving followers-only posts out of the index won't do: Leo follows Maya and must find them. Storing in the index the list of viewers who may see each post won't do either. Follows and blocks change any second, and every change would rewrite packed lists.

So check at search time, after ranking. Each post's row keeps its audience: public, or followers only.

Since step 5, every search reads the searcher's follows from the follow graph. For Ravi, that first call now also brings back whom he blocks and mutes, and who blocks him. The query service drops posts by those authors.

Then it takes the top {{check_candidates}} of the ranked list, and sends their authors to the follow graph in a second call. The first call held at most {{follow_cap}} follows, so it can't settle them all.

Does Ravi follow each author? Is each account still open, or has it gone private or been deleted? The query service drops what fails.

{{figure: leo-and-ravi}}

In {{fig:leo-and-ravi}}, Leo's page has Maya's followers-only post near the top, and Ravi's doesn't. Blocks and mutes cover public posts too, so every author is checked.

Why {{check_candidates}}, for a page of {{page_size}}? About {{protected_share}} of posts are for followers only, so some checked posts get dropped. On average, the ones that stay visible fill a page {{visible_margin}} over. This is **over-fetching**: asking for more than a page needs, so the filter after it leaves enough.

{{figure: short-page}}

If a page still comes up short, which is rare, the query service asks the shards for more.

| Option | Verdict |
|---|---|
| Store in the index who may see each post | Breaks: follows and blocks change any second |
| Check every match | Works at a cost: thousands of checks for a page of {{page_size}} |
| Check the top few after ranking, fetching extra | Our pick |

The cost is a second call to the follow graph per search. If it's slow, the page still drops the blocks and mutes from the first call. It leaves followers-only posts out rather than show them unchecked, so Leo might miss Maya's post for a moment.

Remember the problem from the start. Maya deletes her pier post at 10:20.

## Step 9: Make a deleted post vanish within a minute {#deleted-posts}

Maya's pier post sits in three lists, on every copy of her shard. By 10:21, no one may see it.

> Think first: Maya's post id sits in packed lists on every copy of her shard. How does it vanish within a minute?

Taking the id out of every list, on every copy, fights the design. The lists are packed, and an older shard on disk is rebuilt only in bulk. The minute would be missed.

Reading the post store for every checked post would catch it. But that's {{store_checks}} in the busiest hour, to catch {{deletes_per_day}}.

So leave the lists alone. The post service marks the post gone in the post store. It appends the change to a changes log, kept for days.

Every query server reads the changes log from its own place, and keeps the changed posts in memory. That's a **deny list**: a short list of items to drop at read time, until the data itself is cleaned. The check from step 8 drops a deleted post on it.

{{figure: maya-deletes}}

A post made followers-only goes on the list with its new audience. The check treats it like any followers-only post: Leo still sees it, and Ravi doesn't. The shards read the changes log too, and write the new audience into the post's row, as they do with likes.

The list is small. About {{deletes_per_day}} change, and the list keeps about {{deny_days}} of them: {{deny_list_bytes}} on each query server.

The index is cleaned later, when it's rebuilt anyway. The day moving to disk is built from the shard's own lists and rows, new audiences and all, leaving deleted posts out. Each older week is rewritten from its current rows once a week, dropping deleted posts. An entry leaves the list only once the rewrite that drops its post is confirmed.

| Option | Verdict |
|---|---|
| Take the id out of every list, on every copy | Breaks: the lists are packed, and older shards rebuild only in bulk |
| Read the post store for every checked post | Works at a cost: {{store_checks}} in the busiest hour |
| A list of changed posts, checked at search time | Our pick |

The catch: a deleted post shows for as long as a query server lags the changes log, which is seconds. We alarm well before a minute, and a server too far behind stops taking searches. A query server that restarts loads a saved copy of its list. Then it reads the changes it missed, before it takes searches.

That answers the problem from the start. Maya's post vanishes in seconds, though the index holds it for days.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Leo's search, on a normal day.

{{figure: flow-search}}

1. Leo's search reaches a query server.
2. It reads from the follow graph the accounts Leo follows, up to {{follow_cap}}, and his blocks and mutes.
3. It sends "#eclipse" and those accounts to every hot shard, each with a deadline of {{shard_deadline_ms}}.
4. Each shard walks its list newest first, scores matches cheaply, and sends back its best {{top_k}} and its best {{followed_k}} by authors Leo follows.
5. The query server merges them, keeps the best {{rerank_pool}} and the followed matches, and reranks those for Leo.
6. It drops posts on its list of changed posts. Then it checks the authors of the top {{check_candidates}} with the follow graph.
7. It cuts a page of {{page_size}}, marked partial if a shard missed its deadline.
8. If recent posts don't fill the page, it reads the older weeks that hold the word, newest first, and stops when the page is full.

The second is Maya posting.

{{figure: flow-post}}

1. The post service saves Maya's post in the post store.
2. It appends the post to her shard's part of the log, marks it sent, and answers Maya.
3. Each copy of her shard reads the post from the log, and adds it to its in-memory segment.
4. Within {{refresh_s}}, the segment is searchable.

The third is Maya deleting it.

{{figure: flow-delete}}

1. The post service marks the post gone in the post store.
2. It appends the change to the changes log.
3. Every query server adds the post id to its list of changed posts, within seconds.
4. Searches drop the post from then on.
5. Later, the post leaves the index when its day moves to disk, or when its older week is rewritten. Once that's confirmed, the entry leaves the list.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the split, the slow shard, and freshness in a burst. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's searched, how fresh, privacy, bursts |
| 5 | Step 1: the index on one machine |
| 15 | Steps 2 to 4: the split, the hot tier, the deadline |
| 10 | Steps 5 to 7: ranking, new posts, the burst |
| 10 | Steps 8 and 9: privacy and deletes |

Don't open with arithmetic. Give the sizes from the scope. Then do each sum when it decides something: the index against one machine, the hot shards for a burst, and the slow searches.

Expect a push on one of these. Each is answered under Go deeper.

- A shard copy is slow. Can you do better than a partial page?
- A shard copy crashes in the middle of a burst. What does it lose?
- Everyone searches the trending tag. How does one shard stay fast?
- How does the oldest day leave memory without a gap?
- The service crashes between saving a post and the log. Is the post lost?
- How does the next page work, while new posts keep arriving?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one index on one machine, and let each number or need break it. Each fix lives somewhere on the final map.

1. A list of posts for each word finds matches without reading every post.
2. Too big for one machine: shards, split by a hash of the post id, each in copies.
3. Too many machines: the last week in memory, older weeks on disk.
4. One slow shard: a deadline, and a partial page.
5. Ranking for Leo: a cheap score on every shard, his ranking on the few best, with his follows sent along.
6. Fresh posts: save, append to a log, answer; shards index from the log every second.
7. A burst past what shards add: the log holds the rest, and searches report the lag.
8. Privacy: check the top posts after ranking, fetching more than a page.
9. Deletes: a list of changed posts on every query server, until the index drops them.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Asking a second copy {#slow-copy}

Step 4 cut a slow shard from the page. Often another copy has its answer.

When a copy hasn't answered after most of the deadline, the query service sends the same request to a second copy of that shard. It takes whichever answers first. That's a **hedged request**.

{{figure: slow-copy}}

The second request is extra load, so cap it at a few searches in a hundred. In an overload, when many copies are slow, hedging stops, or every search would double its work when there's least to spare.

A copy that keeps missing deadlines is taken out, and the others share its searches. It comes back after a run of answers in time.

### A shard copy comes back {#copy-returns}

A copy of Maya's shard crashes mid-burst. Its lists were in memory, so they're gone.

Every few minutes, each copy saves a **snapshot**: its lists and rows, with its place in the log. Snapshots go to object storage, which keeps big files cheaply.

{{figure: copy-returns}}

Back up, the copy loads its last snapshot, then reads the log from the place the snapshot names. A post it sees twice is kept once, by its id.

Mid-burst, every copy is behind, so it doesn't wait for a lag of seconds. It takes searches again once it's level with the other copies. Meanwhile they answer for it.

### A trending tag on every shard {#long-list}

At the eclipse, #eclipse is in a big share of new posts. Hashing by post id spreads them evenly, so the tag's list is long on every shard, not one.

Each shard walks its list newest first, and scores as it goes. It stops after a fixed number of matches, or when its time is nearly up. That's **early termination**.

{{figure: long-list}}

So a search for the hottest tag costs each shard about the same as any other search. The price is the posts never read. A much-liked older post past the stop is missed. So is a followed author's: the best {{followed_k}} by followed authors come only from the stretch walked.

### Moving a day to disk {#oldest-day}

Each night, the oldest day in memory moves to an older week on disk. A job builds that day's lists from the hot shard's own lists and rows. Those hold every audience change, and the job leaves deleted posts out.

{{figure: oldest-day}}

The order matters. Disk starts serving the day before memory lets go of it, so no post is ever in neither tier.

For a while, a post may come back from both. The query service drops the repeats by post id.

### A crash between saving and the log {#saved-and-sent}

Step 6 saves a post, then appends it to the log. If the post service crashes between the two, the post is saved but never indexed.

So the save writes a second row in the same transaction: a mark that says "still to send". This is a **transactional outbox**. Once the append succeeds, the post service marks the row sent.

A relay, a small background job, finds rows still unmarked after a few seconds and appends them. A post may then reach the log twice. That's harmless, since shards keep one per id.

Deletes reach the changes log the same way, so a delete is never lost either.

### The next page {#next-page}

Leo scrolls while new posts keep arriving. If page two reran the search from the top, the new posts would push page one's posts down onto it, and he'd see repeats.

So page one comes with a **cursor**, a marker that says where the page ended. A shard can't filter by Leo's score: the query server computed it, and likes keep moving it. So the query server keeps Leo's ranked ids for a few minutes, and the cursor points into them.

Page two reads on from there, and checks those posts again, so a post deleted between pages is gone. If the kept ids have expired, the search reruns on posts from before Leo's first search, and drops the ids the cursor says were shown.

### Finding people {#people}

Searching for people uses a separate index of names and handles, one row per account, not per post. It's small enough to sit whole on one shard, in many copies.

It matches by prefix as Leo types, and ranks by follows in common and by how well known each account is. Blocks apply here too, so the same check runs.

### Other ways {#other-ways}

Several regions each keep their own hot tier, fed from the same log. A delete counts as done only once every region's query servers have it.

At totality, searches flood too, but copies are sized only for the busiest hour, {{peak_factor}} the average. So for a known event we add copies ahead. A cache, a fast store of ready answers, holds popular searches such as "#eclipse" for a few seconds; the viewer's check still runs on every page. Hedging stops, and pages go out partial rather than late.

Some products want results in exact time order, with no ranking. Then each shard returns its newest matches, and the merge is by time. Steps 2 to 4 stay the same.
