## The question {#question}

Design the service that stores who follows whom in a large social product. Other features ask it questions all day: does Priya follow Nova, who follows Nova, how many follow her. People follow and unfollow, and a follow must never silently disappear. The service must keep working when some of its parts fail.

{{figure: question}}

Meet the cast. Priya is an ordinary account. Nova is a singer, the most followed account in the product.

Omar is Priya's friend, and they follow each other. We'll trace one follow, Priya's of Nova, through every step.

Here's one problem to keep in mind. Priya follows Nova, and a second later she unfollows. Parts of the system retry, so three changes reach Nova's side in this order: follow, unfollow, and the follow again.

Is Priya in Nova's followers? Step 6 answers it.

{{figure: priya-changes@arrivals}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many accounts, and how many does each follow? | About {{users}}, and each follows about {{avg_follows}} on average. |
| How often do connections change, and how often is the graph read? | About {{follow_changes_day}}. About {{dau}} are active a day, and each causes about {{reads_per_user}}. |
| Which questions must it answer? | Does A follow B, who A follows, who follows B, both counts, and who A's friends are. Lists come a page at a time. |
| How big does one account get? | The biggest has {{top_followers}}. In a viral moment, one account gains {{hot_follow_peak}}. |
| How stale may an answer be? | A count or a follower list may be several seconds behind. A person sees their own follow at once. A follow never silently disappears. |
| Is a friend different from a follow? | No. A follow points one way. Two people are friends when each follows the other. |
| Can a change arrive late, or twice? | Yes. Parts of the system retry, and a later change can overtake an earlier one. |
| How deep do people read a list? | Some scroll very far into a famous account's followers, so a page can start millions in. |

So we're building a store of follows with five questions on top. Once it says "done" to a follow, the follow is never lost.

It must answer {{peak_read_qps}} at peak, the busiest evening hour. A check is one lookup, and a page is one short read, however deep. A dead machine may hurt only its own accounts, for seconds, and one famous account may slow nobody else.

We're not building recommendations, feeds, search, spam detection or profiles. Blocking comes back under Go deeper. Follows that need approval, and newest-first lists, come back as variants for practice.

## The numbers that matter {#numbers}

Five numbers decide this design. Each one is worked out where it decides something.

| Number | Where it comes from | What it decides |
|---|---|---|
| {{total_bytes}} | {{edges}}, each stored twice so it can be found from either end | The follows are far bigger than one machine, so they're spread over many. Storage sets how many. |
| {{read_write_ratio}} | reads for each follow or unfollow | Reads outnumber changes by far. Reads get a fast path of their own, and writes can afford a careful one. |
| {{peak_write_qps}} | follows and unfollows at the evening peak | Changes are few, so a backlog after an outage drains in minutes. |
| {{top_followers}} | Nova's followers | Counting one account's followers on demand is far too slow, so counts are stored. |
| {{hot_follow_peak}} | Nova's follows when she goes viral | One stored count can't take them, so her count is split. |

## Step 1: Answer every question with one table {#one-table}

Other features ask five questions: does A follow B, whom does A follow, who follows B, what are the two counts, and who are A's friends. Start with the simplest design that answers them all.

> Think first: What's the simplest store that answers all five questions?

A graph server is a server that takes every question from apps and other features. For now, it runs each one on one database. The database keeps one table of pairs: a follower and a followee. Each row is an edge: one follow, from one account to another.

```sql
CREATE TABLE follows (
  follower BIGINT,
  followee BIGINT,
  PRIMARY KEY (follower, followee)
);
CREATE INDEX by_followee ON follows (followee, follower);
```

The table is kept sorted by its key, follower first. So "does Priya follow Nova" is one lookup by key. And "whom does Priya follow" reads her rows, which sit together.

"Who follows Nova" is harder. Her followers' rows are spread through the whole table. So we add an **index**: a second copy of the keys, sorted the other way, by followee. Now Nova's followers sit together too, as {{fig:pairs-table}} shows.

{{figure: pairs-table}}

```sql
-- Does Priya follow Nova? One lookup by key.
SELECT 1 FROM follows WHERE follower = :priya AND followee = :nova;

-- Who follows Nova? A short read of the index.
SELECT follower FROM follows WHERE followee = :nova
ORDER BY follower LIMIT 50;

-- Priya's friends: people she follows who follow her back.
SELECT a.followee FROM follows a
JOIN follows b ON b.follower = a.followee AND b.followee = a.follower
WHERE a.follower = :priya;

-- Nova's follower count.
SELECT COUNT(*) FROM follows WHERE followee = :nova;
```

A graph database would work too, but every question here is one hop, which a table answers well. A list of followees inside each profile fails the third question: "who follows Nova" would read every profile.

The index costs a second copy of every edge. And a count reads every row it counts, which for Nova is a lot of rows. We come back to that. First, the table at our size is far bigger than one machine.

## Step 2: Spread the edges over many machines {#many-machines}

There are {{edges}}. The table and its index keep each one twice, at a few dozen bytes a row: {{total_bytes}}. One machine holds {{shard_bytes}}.

{{figure: size}}

> Think first: The edges take {{total_bytes}}, and one machine holds {{shard_bytes}}. How do we split them, and how does a request find Priya's rows?

Split the table into slices, each a database on its own machine. Each slice is a **shard**. We fill each to {{shard_fill}}, so it has room to grow. That takes {{primaries}}.

A row goes to the shard of its follower. So all of Priya's rows sit together, and her shard keeps its own index on followee. The question is how to pick a shard for Priya.

> Know first: a hash turns an id into a number that looks random, and gives the same number for the same id every time. Ids that sit close together get numbers far apart.

| Option | Verdict |
|---|---|
| Split by ranges of account ids | Works at a cost: new accounts all land in the newest range, so its shard takes more than its share of signups and their first follows |
| Hash each account straight onto a shard | Works at a cost: adding a shard changes where most accounts live, so most rows move |
| Hash each account into one of many fixed pieces, and map pieces to shards | Our pick |

We hash each account's id into one of {{logical_shards}} fixed pieces, numbered buckets that never change. A small map says which shard holds each piece. Every graph server keeps a copy of the map. The router, the lookup a graph server does before each query, reads it to find Priya's shard.

{{figure: pieces}}

Adding a shard later moves whole pieces, and no account changes piece. Go deeper shows how.

The cost: a map to keep right on every graph server. And "who follows Nova" now asks every shard, because her followers live wherever they hash.

{{figure: lookup@every-shard}}

Before fixing that, there's a plainer problem. Each shard is one machine. When it dies, its accounts can't follow anyone or be read.

## Step 3: Keep working when a machine dies {#machine-dies}

A shard's machine dies at the evening peak. Its accounts must keep working. And a follow that was already answered "done" must not be lost.

> Think first: A shard's machine dies mid-evening. What keeps its accounts working, and what keeps a follow already answered?

Keep each shard on {{replicas}}, the same data on different machines, each a **replica**. That's {{nodes}} in all. One copy, the leader, takes every write, and the others copy it in order. The question is when to tell Priya her follow is done.

| Option | Verdict |
|---|---|
| Copy to the others after answering | Breaks: the leader dies with the last follows on it, after people were told they were done |
| Wait for every copy before answering | Works at a cost: one slow copy stalls every follow on the shard |
| Wait for the leader and one other copy | Our pick |

So a follow is answered once two of the three copies have it. If the leader is silent for {{leader_timeout_s}}, the other copies hold a vote, and a copy backed by two of the three becomes leader. A copy votes only for one at least as up to date as itself.

Any two copies out of three share at least one. So among the two that elect a leader, one holds every answered follow, and it won't vote for a copy that lacks one.

The old leader may only have been slow, not dead. So each leader gets a term number, a count of elections that goes up by one each time. Copies refuse writes from an older term, so the old leader can't take follows once it's back.

{{figure: failover}}

Reads may go to any copy, though a copy may be a moment behind. For a few seconds after Priya changes something, her app marks her reads, and those go to the leader. So she sees her own follow at once, and only other people may see a copy's lag.

What we pay is a few seconds of failed follows. Priya's app shows a spinner and tries again. That retry is safe: the pair is the key, so writing it twice changes nothing.

But "who follows Nova" still asks every shard.

## Step 4: Find who follows Nova with one read {#who-follows-nova}

A fan opens Nova's followers. Her followers' rows sit on whichever shard each follower hashes to. So one page of her followers asks all {{primaries}}.

> Think first: Nova's followers are spread over every shard. How do we make "who follows Nova" one read?

The fix is to move the index. Each shard already keeps a second copy of its edges, sorted by followee. Put that copy on the followee's shard instead.

Now each account has two lists. The out-list, on Priya's shard, says whom Priya follows. The in-list, on Nova's shard, says who follows Nova.

Each list is sorted by the other account's id. Two sorted lists for each account, one each way, are an **adjacency list**.

{{figure: lookup@two-lists}}

Every question now reads one shard, as {{fig:both-sides}} shows.

{{figure: both-sides}}

| Question | Where it's read |
|---|---|
| Does Priya follow Nova? | Priya's out-list, on her shard |
| Whom does Priya follow? | Priya's out-list |
| Who follows Nova? | Nova's in-list, on her shard |
| Are Priya and Omar friends? | Priya's out-list for Omar, and Omar's out-list for Priya |
| Who are Priya's friends? | Her out-list and in-list, walked together |
| The counts | Her out-list and in-list, counted for now |

A check always reads the follower's out-list; step 5 shows why. For Priya's friends, walk her two sorted lists side by side, and keep each id in both.

Storage stays {{total_bytes}}, since the index was already a second copy. What changes is the write. A follow now writes two shards: Priya's out-list on hers, and Nova's in-list on Nova's.

## Step 5: Never lose the second half of a follow {#half-follow}

Priya taps follow. The graph server writes her side, then dies before writing Nova's.

{{figure: half-write}}

Priya sees she follows Nova, but Nova's list never shows her. Nothing remembers that Nova's side was owed.

> Think first: Priya's side is written and the server dies before Nova's. What could remember that Nova's side is owed?

> Know first: a transaction is a set of writes that land together or not at all. It commits when they have all landed, and only then is it kept.

| Option | Verdict |
|---|---|
| Write one side, then the other, and retry on failure | Breaks: if the server dies between them, nobody is left to retry |
| One transaction over both shards | Works at a cost: every follow waits on two shards, and a dead shard blocks every follow into its accounts |
| Put the follow on a queue, and answer at once | Breaks: a queue that drops messages in an outage loses a follow already answered |
| Write the follow to a lasting log first, and apply both sides from it | Works at a cost: Priya can't see her follow until it's applied, and a log outage stops every follow |
| One side, plus a note of what's owed, in one transaction | Our pick |

One transaction on Priya's shard writes two rows: her out-edge, and a change row. A change row is a note that Nova's side is still owed. Priya is answered once that transaction commits. A table of changes still owed, written with the data, is an **outbox**.

A relay, a small process on each shard, reads committed change rows and sends them to a log, such as Kafka. A log is a list of messages that only grows, and each reader works through it at its own pace. Ours is split by piece, so one piece's changes stay in order.

The relay deletes a change row only once the log confirms it. The log keeps each change for {{retention_h}}. An applier, a worker that reads the log, writes the in-edge on Nova's shard. It moves its place in the log once that write commits.

{{figure: follow-path}}

Each split of the log carries changes for many shards. If Nova's shard is down, one stuck change shouldn't hold up the rest. So the applier puts her change on a retry log, moves on once that log confirms, and a retry worker applies it when her shard is back.

So at every moment, the change is held somewhere: in the change row, the log or the retry log. If the relay dies, the row waits. If the applier dies, the log waits.

This is why a check reads the follower's out-list: it's written in the request itself, so it's never behind. Nova's in-list is usually a few seconds behind.

Now take the worst case we plan for. The appliers stop for {{outage_min}} at the evening peak, and about {{backlog_events}} wait on the log.

Together the appliers apply {{applier_rate}}. So they clear the backlog in about {{drain_s}}, while new changes keep coming.

{{figure: applier-down}}

Meanwhile follows still work, and Priya sees hers at once. Only answers read from in-lists lag, such as Nova's followers, Priya's friends and every follower count. Even if Nova goes viral at the same moment, adding {{hot_follow_peak}}, the appliers still clear more than arrives.

One thing is left. A relay whose confirm was lost sends the change again. An applier that restarts reads part of the log again. So Nova's side can get a change twice, or after a newer one.

## Step 6: Apply changes that come late or twice {#swapped-changes}

Here's the problem from the start. Priya follows Nova, then unfollows. The relay sends the follow, and the log's confirm is lost.

The relay sends the unfollow, which is confirmed. Then it tries the follow again. So the follow reaches Nova's side, then the unfollow, then the follow once more.

> Think first: Nova's side gets the follow, the unfollow, then the follow again. How does it end with Priya out?

Applied as they arrive, the last one wins, and Priya ends up in Nova's followers after she unfollowed. Comparing timestamps doesn't help either. Two servers' clocks disagree, so a later change can carry an earlier time.

So each change carries a number. Each piece keeps a sequence, a counter on its shard, and every change from that piece takes the next number in the same transaction. Every change to Priya's follow of Nova starts on Priya's piece, so one counter orders them all.

{{figure: priya-changes@outcome}}

Nova's side stores the number of the last change applied to each row. The applier writes a change only if its number is newer, and the compare and the write are one transaction on Nova's shard.

An unfollow doesn't delete the row. It marks the row gone, with its number. A row like that is a **tombstone**: it says the edge is gone, so a late follow has something to be older than. Priya's out-row is marked gone too, in the same transaction as the unfollow's change row.

{{figure: nova-row}}

Walk it through. The follow is 41, and the unfollow is 42. Nova's side stores 41, live, then 42, gone.

The resent follow is 41, which isn't newer than 42, so it's ignored, and Priya stays out. Had the unfollow deleted the row, the resent follow would find nothing, and write Priya back in.

Checks, pages and counts skip tombstones. A cleanup job clears them once they're a week old. That's far longer than the log keeps a change, {{retention_h}}.

But a change can also wait in a change row or on the retry log. So the job holds off while any change older than the tombstone is still waiting anywhere.

One more retry comes from the app. If Priya's follow request times out, her app sends it again, maybe after her unfollow. The server would give it a new number, and she'd follow again.

So the app sends a request id with each request. Priya's shard checks and stores it in the out-edge's own transaction, keeps it for a day, and answers a repeat with the first answer.

Writes are safe now, at the cost of some space for tombstones. Next come the reads, which are {{read_write_ratio}} as many as the changes.

## Step 7: Take the repeated reads off the shards {#busy-reads}

At peak, {{peak_read_qps}} arrive. Every copy of every shard together takes {{node_cap_total}} at the load we plan for, half of each machine's limit. So reads alone are {{no_cache_over}} that.

Flat out, the copies would take {{node_cap_raw}}. That's above the peak, but it leaves nothing for a burst or a dead machine.

{{figure: read-load@peak}}

> Think first: Reads at peak are {{no_cache_over}} what all our copies take at the planned load. Most of them repeat. What do we add?

A feature asks whether Priya follows Nova many times a minute. A profile shows the same counts to everyone who opens it.

| Option | Verdict |
|---|---|
| Add more copies of each shard | Works at a cost: {{copies_needed}} of each, so {{extra_nodes}} more, each holding a whole shard on disk |
| A store in memory that keeps recent answers | Our pick |

A **cache** is a fast store in memory that keeps answers ready, such as Redis. The graph server reads it first, and goes to a copy only on a miss, an answer the cache doesn't hold.

How many reads repeat is a guess, so we plan on the cache answering all but {{cache_miss}}. Then the shards run at {{store_util}} of the planned load. They'd take misses up to {{miss_limit}} before passing it, so a wrong guess still leaves room.

{{figure: read-load}}

The cache is cheaper, too. Reads, not memory, set its size: at half of {{cache_read_cap}} each, the peak needs {{cache_servers}}. That's against {{extra_nodes}} more copies.

The answers alone would fit in {{cache_mem_servers}}. And the cache answers from memory, in well under a millisecond.

It keeps three kinds of answer. A check keeps its edge's number: "Priya follows Nova: yes, 41". A count keeps its value, and a list keeps its first page.

A cached check must never go back to an old answer. When Priya follows, the graph server writes "yes, 41" into the cache; an unfollow writes "no, 42". Deleting the entry instead would race with a reader, as {{fig:stale-fill}} shows.

{{figure: stale-fill}}

A miss had read a copy just behind, and got "no". If its fill, the answer it writes back into the cache, landed after Priya's follow, it would bring the old "no" back.

So every cache write lands only if its number is newer than the one cached. The compare and the write are one step on the cache, a short script. A "no" from a missing row has number zero, the lowest.

A graph server can still die after the commit, before its cache write. So the applier also writes each change's answer and number into the cache, before it moves its place in the log. Both writes are newer-only, so neither undoes the other. Every check also expires after an hour, which matters only if the log is down too.

Counts and first pages have no number, so they just expire after {{count_ttl_s}}. Others may see one a few seconds old. Priya won't: for a few seconds after she changes something, her reads still go to her leader, as in step 3.

If one cache server dies, only its slice of answers misses, and the shards absorb it. If the whole cache dies, the shards can't take the peak at the planned load. Graph servers then drop list pages and counts first, and keep answering checks.

One problem remains. When a count misses, it's still a COUNT over rows, and for Nova that's every one of her followers.

## Step 8: Show Nova's follower count without counting {#nova-count}

Nova has {{top_followers}}. At {{scan_rows_s}}, counting them on a miss takes {{count_scan_s}}. And her count misses every few seconds.

{{figure: count-cost@scan}}

> Think first: Counting Nova's followers takes {{count_scan_s}}. What do we keep instead?

Keep each count as a row, and change it as the edges change. A count stored and kept up to date like this is a **denormalized count**.

Priya's following count lives on her shard. It moves in the same transaction as her out-edge. Nova's follower count lives on her shard, and moves in the applier's transaction with the in-edge.

{{figure: count-cost}}

It moves only when the edge really changes: from missing or gone to live adds one, and from live to gone takes one away. So the resent follow from step 6, which changes nothing, adds nothing. Adding one whenever a change arrives would count that resend twice.

Caching a scanned count isn't enough: every miss still takes {{count_scan_s}}, and a cold cache, one just restarted and empty, does it for every famous account at once.

That leaves one row updated per follow of Nova. It's fine, until she goes viral.

## Step 9: Take thousands of follows a second on one count {#viral-follows}

Nova releases a song and goes viral: {{hot_follow_peak}}, all on one count row. Each update locks the row until a copy confirms it, a couple of milliseconds, and the next update waits for the lock. So the row takes {{row_update_cap}}, {{single_row_over}} too few.

{{figure: follow-rate@rates}}

> Think first: Nova's count row takes {{row_update_cap}}, and {{hot_follow_peak}} arrive. What do we change?

| Option | Verdict |
|---|---|
| A bigger machine for Nova's shard | Breaks: the limit is one row's lock, not the machine |
| Update the count outside the in-edge's transaction | Breaks: a crash between them leaves the count wrong until a recount finds it |
| Sum a second of Nova's follows in each applier, and write once | Works at a cost: her follows reach every applier, so her row still takes one write per applier each second, and that grows as appliers are added |
| Split the count into parts | Our pick |

Split Nova's follower count into {{stripes}}, each a row of its own, so each runs at half its limit. A count split into parts that take writes side by side, and are added up when read, is a **sharded counter**. The applier adds each follow to one part, picked at random, in the same transaction as the in-edge.

{{figure: count-parts}}

Each part is a row keyed by the account and a part number. A read adds up whatever parts exist. Ordinary accounts keep one part. When follows of an account climb past what its parts take, the applier adds more rows, and reads pick them up.

{{figure: follow-rate}}

The in-edges themselves are new rows, one per follow. New rows don't wait on each other's locks, so Nova's leader takes them all.

The cost: a read of the count is now several rows. And a huge crowd reads Nova's count at once.

## Step 10: Serve one count to a huge crowd {#crowd-reads}

Nova's count is read {{count_read_rate}}. It's one entry in the cache, so one cache server gets every read.

That server takes {{cache_read_cap}} flat out, and we plan for half. So it gets {{hot_over_cache}} its planned load. One key that gets far more traffic than one machine takes is a **hot key**.

{{figure: count-reads@rates}}

There's a second problem. Every {{count_ttl_s}}, the cached count expires. Every read that arrives before the refill, the one read that loads it again, lands misses too. All of those misses reach Nova's shard together, and each adds up her {{stripes}}.

> Think first: Nova's count is read {{count_read_rate}}. Where do all those reads land, and how do we spread them?

| Option | Verdict |
|---|---|
| Keep the count longer in the cache | Breaks: the misses come less often, but one cache server still takes every read |
| Let one refill through at a time | Works at a cost: it stops the burst on the shard, and one cache server still takes every read |
| Copy the count onto several cache servers | Works at a cost: reads spread out, but every refill must write all the copies |
| Keep a copy of busy counts in each graph server's memory | Our pick |

Each graph server keeps the counts it reads most in its own memory, for {{count_ttl_s}}. Then each of the {{app_servers}} asks the cache about Nova's count once in that time.

So her cache server sees about {{hot_refill}}, however big the crowd gets.

{{figure: local-copy}}

We keep the single refill too. When the cached count expires, the cache lets one refill through to the shard, and the others wait a moment for it. So her shard sees one read each time the entry expires.

{{figure: count-reads}}

We pay in freshness. A count may sit {{count_ttl_s}} in the cache, then as long again in a graph server. So it can be up to {{count_stale_s}} old, and older by however far the appliers are behind. Two servers may differ for a moment, which we agreed counts may do.

## Step 11: Page deep into Nova's followers {#deep-page}

A fan asks for the next page of Nova's followers, after {{deep_offset}}. The simple way skips that many rows with OFFSET, then reads a page.

```sql
SELECT follower FROM in_list WHERE followee = :nova AND state = 'live'
ORDER BY follower LIMIT 50 OFFSET :skip;
```

At {{scan_rows_s}}, skipping takes {{deep_page_s}}. And every page deeper costs more, since it passes over every row before it.

{{figure: paging@skip}}

> Think first: A fan wants followers after {{deep_offset}}. How does the shard find them without passing over the rest?

Start each page after the last id the fan saw. Nova's in-list is sorted by follower id, so the shard jumps straight to that id. Each page then hands back its last id, and the app sends it to get the next page. Paging this way is **cursor paging**: each page starts after the last item seen, not after a count of rows.

```sql
SELECT follower FROM in_list WHERE followee = :nova AND state = 'live'
  AND follower > :last_seen
ORDER BY follower LIMIT 50;
```

{{figure: paging}}

A page is now one short read at any depth, and it skips tombstones as it goes. New follows don't shift the pages already read. Nova's whole in-list is {{top_in_bytes}}, which one shard holds easily.

In return, nobody can jump to page nine thousand. And pages come in id order, not newest first. That's a variant for practice.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a normal follow, end to end.

{{figure: flow-follow}}

1. Priya's app asks a graph server to record that Priya follows Nova, with a request id. The router finds the shard that holds Priya's piece.
2. One transaction on that shard's leader checks the request id is new and stores it. It writes the out-edge, a change row with the piece's next number, and one more on Priya's following count.
3. Once one other copy has it too, the graph server writes "yes" with its number into the cache, and answers Priya.
4. The relay sends the change row to the log, and deletes it once the log confirms.
5. An applier reads the change from the log.
6. The number is newer than any on Nova's side, so in one transaction the applier writes the in-edge and adds one to a part of her count. Then it writes the answer into the cache, newer-only.

The second is a check that another feature asks.

{{figure: flow-check}}

1. A feature asks whether Omar follows Priya.
2. The graph server reads the cache, and on a hit answers at once.
3. On a miss, the router finds Omar's shard, and a copy reads one row of his out-list.
4. The answer goes into the cache with its number, and lands only if nothing newer is there.
5. The graph server answers the feature.

The third is a fan opening Nova's followers.

{{figure: flow-page}}

1. A fan's app asks for Nova's followers after the last id it was shown.
2. The graph server has Nova's count in its own memory, and uses it.
3. The router finds Nova's shard, and a copy reads the next page of her in-list after that id, skipping tombstones.
4. The copy returns the page and its last id.
5. The graph server answers with the page, the count, and the id to start after next time.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the two sides of a follow, and the famous account.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the five questions, how stale, how big the biggest account is |
| 10 | Steps 1 to 3: one table, shards, copies |
| 15 | Steps 4 to 6: both lists, the change row and log, numbers and tombstones |
| 10 | Steps 7 to 10: the cache, stored counts, the viral count, the crowd |
| 5 | Step 11, and what breaks first |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's storage against one machine, reads against the copies, and Nova's follows against one row.

Expect a push on one of these. Each is answered under Go deeper.

- The two sides drift apart. How would you notice, and fix it?
- How do you add a shard while follows keep arriving?
- Nova's in-list is too busy for one shard. What then?
- An account with millions of followers is deleted. What happens?
- Which of the people I follow also follow Nova?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each requirement and number break it. Each fix lives somewhere on the final map.

1. One table and an index answered every question on one machine.
2. Too much data: shards, found through fixed pieces and a map.
3. A dead machine: copies, a leader, and a follow answered once two copies have it.
4. "Who follows Nova" on every shard: each edge kept under both accounts.
5. A half-written follow: a change row in the same commit, then a relay, a log and an applier.
6. Changes late or twice: a number per change, and tombstones.
7. Repeated reads: a cache whose entries carry numbers.
8. Counting too slow: counts stored as rows.
9. A viral account: its count split into parts.
10. A crowd on one count: a copy in each graph server.
11. Deep pages: start after the last id seen.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the two sides disagree {#two-sides-disagree}

Every follow lives twice, and step 6 makes the in-list right in the end. But a bug, a lost disk or a restored backup can still leave the two sides apart. So a repair job runs all the time, one piece at a time.

It reads a piece's out-edges with their numbers, and the matching in-edges on the other shards. Where an in-edge is missing or older, it writes the out-edge's state, with the same newer-only rule the applier uses. So it can run while follows keep landing. Comparing two copies of the same facts and fixing where they differ is **reconciliation**.

It walks the in-lists too, since an out-row may already be cleaned away. A live in-edge with no live out-edge behind it is removed the normal way: an unfollow on the follower's piece, with a new number.

{{figure: repair}}

Counts drift too, so the job recounts each account's parts now and then. It counts the in-list at one moment, and corrects the parts by the difference in one transaction.

If the log ever loses data, the out-lists are the truth. Every in-list can be rebuilt from them, a piece at a time.

A shard restored from a backup needs one more step. Its sequences go back to the backup's numbers, so new changes would look older than ones already applied. So before it takes writes, each piece's sequence is moved past the highest number its changes left on the in-lists.

### Adding a shard while follows arrive {#adding-a-shard}

A new shard takes whole pieces from the others. One piece moves at a time. The new shard copies the piece while the old one keeps taking writes, then catches up on the writes made since.

{{figure: piece-move}}

Then comes a short pause. The old shard stops writing that piece for well under a second, the last writes reach the new shard, and the map gets a new version. A graph server or applier with an old map sends a read or a write to the old shard. The old shard refuses it and names the new version, so the sender reads the map again and retries.

The piece's change rows and its sequence move with it. So the next change on the new shard takes the next number, and nothing older can win.

### Splitting a huge follower list {#huge-list}

Nova's in-list fits one shard. But her reads and new follows might one day be too much for one leader and its copies.

Then split her in-list into pieces of its own, by a hash of the follower's id, each on a different shard. Each piece holds its own count parts. A page asks every piece for its next few ids after the last one seen, and merges them in id order. Only a handful of accounts ever need this, so the router keeps a short list of them.

### Deleting an account with a huge following {#delete-account}

An account with millions of followers is deleted. Its profile hides it at once. Every graph server keeps the set of deleted accounts whose edges aren't gone yet, and filters them out of checks and pages.

The edges go later. A background job walks the account's in-list and out-list in batches. Each batch goes through the usual path, as unfollows with change rows, numbers and tombstones.

So it's slow and safe, and other people's follows never wait on it. Counts come down as the batches land.

### Which people I follow also follow Nova {#common-follows}

Priya's profile of Nova says "Omar and two others you follow follow her". That's Priya's out-list against Nova's in-list.

Both are sorted by id, so walking them side by side finds the ids in both. But Nova's in-list is huge. So instead, take each id in Priya's out-list, a few hundred, and look it up in Nova's in-list, one lookup each. The short list leads, and the long one is only probed.

### Blocking and privacy rules {#blocking}

Blocks live in a store of their own. A block isn't an edge but a rule, checked while reading: a page is filtered against the reader's blocks, so changing a rule rewrites no edges. A page that comes back short after filtering reads a little more to fill it.

### Several regions {#regions}

Each account has a home region, which holds its out-list, change rows and sequence, and takes its writes. The log carries changes to other regions, whose appliers keep copies there for reads. Priya reads her own follows at home, so she sees them at once; others far away see them seconds later.

### What breaks first, and what we watch {#breaks-first}

| Watch | It means | Do |
|---|---|---|
| How far the appliers are behind the log | Nova's lists and counts are stale | Add appliers, or find the stuck one |
| The busiest count rows | An account is going viral | Give its count more parts |
| Cache hits after a restart | Reads pour onto the shards | Warm the cache before it takes traffic |
| Leader changes on a shard | A machine is failing | Replace it before the next one goes |
| Repairs the reconciliation job makes | The two sides drift | Find the bug before it grows |
