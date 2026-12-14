## The question {#question}

Build a counter service. It keeps running totals, such as the likes on a post or the views on a video, for millions of people.

Counts go up and down thousands of times a second, and a popular post can get a sudden flood of likes. People expect a count that loads fast and is close to right. But a count that drops or doubles is a visible bug.

{{figure: question}}

We follow one like all the way through. Noor likes Kiko's photo of a fox. That evening the photo goes viral.

Here's one problem to keep in mind. Noor's like reaches the counter and is stored. The answer that says so is lost on the way back.

So the likes service sends her like again, as {{fig:lost-answer}} shows. How does the counter know it's the same like, and not a second one? Step 7 answers it.

{{figure: lost-answer@twice}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many changes, and how many reads? | {{avg_updates}} over a day and {{peak_updates}} at the evening peak. Every post shown shows its counts, so reads reach {{peak_reads}}. |
| How hot can one counter get? | A viral post can take {{viral_updates}} on its own, and be read {{viral_reads}}. |
| How exact must a count be? | Every accepted like counts exactly once in the end. A count that drops or doubles is a visible bug. |
| How fresh? | A few seconds behind is fine for everyone else. The person who liked must see their own like at once. |
| Who decides whether someone already likes a post? | A likes service keeps who likes what, in its own database. Views have no such list. |
| Can a caller send the same change twice? | Yes. A caller that gets no answer sends again, for up to {{retry_s}}. |
| Do counts go down? | Likes do, when someone unlikes. Views only go up. |
| One region or several? | Start with one, and say what you'd change for several. |

So we're building a service that takes a change, plus one or minus one, for a named counter, and says yes only once the change is safe. It returns one counter's total, or a page of posts' totals in one call. A change sent twice counts once, a restart loses nothing, and one viral post must not slow the rest.

We're not deciding who may like what: the likes service does that. Unique viewers, counts over a time range and trending lists come back as practice. So do seats, which must never go below zero.

## Step 1: Keep a running total for every post {#one-row}

Each post shows how many people like it. A like adds one, and an unlike takes one away. Start with the simplest design that does that.

> Think first: What's the simplest way to keep a like count for every post?

Keep a table in a database, with one row per counter. A counter is one number we keep, such as the fox photo's likes. Its row holds its id and its total.

{{figure: count-table}}

Count writers are plain servers that take changes from callers. Read servers answer reads. For now, any of them can take any request.

When Noor likes the fox photo, the likes service sends plus one to a count writer. The writer runs one statement.

```sql
-- Noor's like of the fox photo
UPDATE counters
SET total = total + 1
WHERE counter_id = 'fox-photo:likes';
```

The database adds the one inside the row, in a single step. A read server reads one row to answer a read. It's exact and simple.

The obvious version is wrong. A writer reads the count, adds one in its own memory, and writes the new count back. Noor and someone else like the photo at the same moment, as {{fig:row-race}} shows.

{{figure: row-race}}

Both read 41, both write 42, and one like is gone. The single statement avoids this. While it changes the row, the database holds a **row lock**: a hold on that one row, so the next change waits its turn.

That wait is the cost. Changes take the lock one after another, so one row takes about {{row_writes}}. Plenty for a quiet post. But that evening the fox photo goes viral.

## Step 2: Take a viral post's flood of likes {#add-up-first}

The fox photo now gets {{viral_updates}}. That's {{viral_over_row}} what its row takes, as {{fig:load}} shows.

{{figure: load@row}}

> Think first: The fox photo gets {{viral_updates}}, and its row takes {{row_writes}}. What now?

The line of changes waiting for the row grows every second, until callers give up waiting: their requests time out.

| Option | Verdict |
|---|---|
| A bigger database | Breaks: every change still waits for the one row's lock |
| Split the counter into many rows, each change writing one | Works at a cost: it needs more than {{rows_needed}} to keep up, and every read must add all of them |
| Add up in the writers' memory, and write once a second | Our pick |

Add up before writing. Each count writer keeps a running sum per counter in its memory. Once a second, it writes each sum to its row in one statement. This is **write batching**: adding many changes up in memory, then writing their sum once.

{{figure: batch}}

Now the fox photo's row sees one write a second from each of the {{writers}}, {{batched_row_writes}} in all. That stays the same however many likes arrive, so the lock is no longer the limit.

The catch is where a change lives for that second. A writer says yes, its answer that the change is safe, while the change sits only in its memory. A planned restart is fine: the writer stops taking changes, writes its sums, then exits.

A machine that dies is not. It loses up to {{lost_buffered}} it already said yes to: likes people were told had worked.

## Step 3: Keep every change the writer said yes to {#log-first}

At the evening peak, a writer's machine dies just before its write. It had said yes to {{lost_buffered}}, Noor's like among them. They were only in its memory, and now they're gone, as {{fig:writer-crash}} shows.

{{figure: writer-crash}}

> Think first: Where does Noor's like live between the writer's yes and the row?

| Option | Verdict |
|---|---|
| Write the sums more often, every tenth of a second | Breaks: a crash still loses whatever was said yes to since the last write |
| An in-memory store, such as Redis, written to the database behind | Works at a cost: it says yes before its copies have the change, so a failover, a copy taking over, loses the last writes |
| The store's own add-one command | Breaks: when an add times out, sending it again may add it twice |
| Insert each change as its own row before saying yes | Works at a cost: an insert for every change, {{peak_updates}}, and something must still add them up and remember how far it got |
| Append to a copied log, and add up in servers that read it | Our pick |

Write first, add up later. The writer appends each change to a **log**, such as Kafka. A log is a list that is only ever added to, kept on three machines. The writer says yes once two of the three have the change.

So losing one machine doesn't stop the log. If the machine taking appends dies, one that holds every change said yes to takes over.

{{figure: log-yes}}

The adding up moves out of the writer. The log is split into {{partitions}}. A partition is one slice of the log, read in order. A counter's changes go to the partition its id hashes to; a hash turns the id into a number, and that number picks the slice.

Servers we call aggregators read the log, one per partition. An aggregator keeps a second's sums for its partition, then writes them to the rows, as the writers did before.

Each partition gets about {{partition_peak}} at peak. That's half of what one takes, so there's room for bursts.

A crashed aggregator loses only sums it hadn't written. The changes are still in the log, so the next one reads them again. It may add some twice, though: it can write its sums, then crash before noting how far it read. Step 5 fixes that.

In exchange, we run a log, and counts lag about a second while an aggregator holds its sums. And every change to the fox photo lands on one partition, beside its share of every other counter.

## Step 4: Spread one counter over many partitions {#shard-rows}

The fox photo's partition takes its share of everything, plus the fox photo: {{hot_partition}}. That's {{hot_over_partition}} the most one partition takes.

{{figure: load@partition}}

The limit is the aggregator. It works through its partition in order, one change after another. So it falls behind, and every other counter on that partition falls behind with it.

> Think first: The fox photo's partition takes {{hot_over_partition}} what one partition can. How do we spread one counter?

| Option | Verdict |
|---|---|
| More partitions | Breaks: the fox photo still hashes to one of them |
| Give the fox photo a partition of its own | Breaks: one partition still takes only {{partition_rate}}, and we can't know ahead which post goes viral |
| Shard rows, each change written straight to its row | Works at a cost: it needs more than {{rows_needed}} to keep up, and a store write for every change |
| Shard rows on their own partitions, each added up by its aggregator | Our pick |

Split each counter into {{shards}}, whose sum is the total. Each change picks one shard. This is a **sharded counter**: one counter kept as several rows. For now, a change picks its shard at random.

Shard 0 goes to the counter's home partition, the one its id hashes to. Shard 1 goes to the next partition, and so on, wrapping round past the last.

{{figure: shard-layout}}

There are more partitions than shards, so one counter's shards never share a partition. Each of the fox photo's partitions now gets {{viral_per_shard}} more, which it takes easily.

{{figure: load@spread}}

Each aggregator adds up a second of its own shard, and writes once. The store, the database that holds the counts, keeps one counter's rows side by side. It sorts them by the counter's id, then the shard. So a read server reads them all in one call, and adds them up.

{{figure: rows@shard-rows}}

A row exists only once a change lands on it. So a quiet counter has a few rows, not {{shards}}. That's why we shard every counter: it costs a quiet one little, and nobody knows which post goes viral next.

Reads pay for it: they now add up to {{shards}} instead of one. And each shard needs room on a partition that carries everything else too, so one counter can take at most {{counter_max}}.

One thing is still open from step 3. A crashed aggregator reads changes again, and some may already be in the rows.

## Step 5: Restart an aggregator without counting twice {#restart}

An aggregator saves a read point every so often: how far through its partition it has got. A crash in the wrong place goes like this.

Shard 3 of the fox photo holds 40, up to event 200 of its partition. Say the next five events in that partition are all likes for this row. The aggregator adds events 201 to 203 and writes 43. Then it crashes, before it saves its read point.

> Think first: An aggregator writes its rows, then crashes before saving how far it read. What do the rows say after it restarts?

The next aggregator starts from the saved read point, 200. It adds 201 to 205 to the row's 43, and writes 48. The right total is 45, as {{fig:replay}} shows.

{{figure: replay@again}}

It doesn't help to save the read point first. A crash between the two then loses the changes the read point skipped.

Saving both in one transaction, a group of writes saved together or not at all, works at a cost. A second's rows sit on many store nodes, the machines that hold the store. Every second would need a transaction across them.

Instead, each row says how far it has got. An event's position in its partition is its **offset**. With each total, the aggregator writes the offset of the last event added into it, in the same write.

{{figure: rows@restart}}

A restarted aggregator reads a row the first time it touches it. It skips every event at or below the row's offset, and adds only the ones after it.

{{figure: replay@skip}}

The row says 43 at 203. So the new aggregator skips 201 to 203, adds 204 and 205, and writes 45 at 205.

The write is also refused unless the stored offset is lower. That guards against an aggregator that was only paused, not dead. It wakes up and writes 43 at 203, after the new one wrote 45 at 205, as {{fig:late-write}} shows.

{{figure: late-write}}

```sql
-- the new aggregator's write; refused if the row is already past 205
UPDATE shard_rows
SET total = 45, last_offset = 205
WHERE counter_id = 'fox-photo:likes' AND shard = 3
  AND last_offset < 205;
```

Two rules keep this honest. First, the store keeps each row on three machines, its copies. A row is written to most copies and read from most copies, so one lost or lagging machine can't undo a write.

Second, the read point is saved only after every row of that second is written. It's now only a hint about where to start; the rows decide what's in.

This costs a few bytes a row, and one read of each row after a restart. An aggregator keeps rows it touched recently in memory, so it doesn't read them every second.

From the writer's yes on, nothing is lost or doubled. But Noor's like starts earlier, in the likes service.

## Step 6: Never lose a like between two services {#outbox}

The likes service saves Noor's like in its database, then calls a count writer. It crashes in between.

{{figure: outbox@crash}}

> Think first: The likes service saves the like, then calls the counter. What if it crashes in between?

Her like is saved, and never counted. Calling the counter first is no better: a crash then counts a like that doesn't exist. Retrying doesn't help either, since the retries die with the process.

The fix is to make the two one write. In the same transaction as the like, the likes service writes the change into an outbox table. So the like and its change are saved together, or neither is.

{{figure: outbox@together}}

Right after the commit, when the transaction is saved, the likes service sends the entry to a writer itself. A sender job, a small program that runs all the time, sends any entry still waiting, again and again, until a writer says yes. Only then is the entry deleted. This is a **transactional outbox**: a table the change is saved to with the data, and sent from afterwards.

Both send only the oldest waiting entry for a person and post. So Noor's unlike can't overtake her like while the like is stuck.

Views are different. No database holds a list of them, so the app sends each view straight to a writer, and resends it if no answer comes.

The price is a send that may come twice. With no answer, the sender can't tell a lost change from a lost reply. That's the problem from the start.

## Step 7: Count a resent like once {#drop-repeats}

The writer stored Noor's like, its answer was lost, and the outbox sent it again. The log now holds her like twice.

> Think first: Noor's like is in the log twice. What tells the two copies apart from two real likes?

A resend must look the same, and a second like must not. So give every change an id, made by its caller from the change itself. For a like, that's the person, the post and the version of the like record. An unlike keeps the record, marks it, and raises its version.

So a like, an unlike and a like again are three ids, and a resend keeps its id. A view gets its id from one playback in the app.

{{figure: event-fields}}

The id is only half of it. The two copies must meet the same aggregator, or neither one knows about the other. So the shard now comes from a hash of the person and the post, not at random, and both copies land in front of the same aggregator.

{{figure: lost-answer@caught}}

That aggregator keeps the ids it has added for {{keep_s}}, and skips any it has seen. That's the {{retry_s}} a caller may resend, plus a minute to spare. The time is the log's own stamp on each change, so every aggregator, however late it reads, forgets the same ids.

An id like this is an **idempotency key**: an id the caller gives a change, so a second copy can be skipped.

| Option | Verdict |
|---|---|
| A log or stream processor that handles each message once | Breaks: it covers the log to the totals, and a resend is a second message from the caller |
| Make the id the person and the post | Breaks: a like, an unlike and a like again within {{retry_s}} drops the second like |
| The writer checks a list of ids before appending | Works at a cost: a store call for every change, and a crash between marking and appending loses the change |
| The aggregator drops ids it has seen | Our pick |

The window needs a matching rule at the sender. Before an entry's first send, the sender stamps the time on it in the likes database. It resends only within {{retry_s}} of that stamp.

After that, a resend could slip past the aggregator, so the sender sets the entry aside for good. The nightly check in step 10 repairs that count, then deletes the entry.

A send the writer refused is different. Nothing reached the log. If every send so far was refused, the sender clears the stamp, and the entry can go again at any time.

Memory pays: {{dedupe_bytes}} of ids across all aggregators. A restarted aggregator rebuilds its ids by reading the last {{keep_s}} of its partition again. That takes about {{restart_s}}, longer on a partition carrying a viral shard, before it adds anything. Writers still take changes meanwhile; the count just pauses.

Writes are now safe. Next come the reads, {{peak_reads}} at peak.

## Step 8: Serve a viral post's reads {#hot-reads}

The fox photo is read {{viral_reads}}. Its rows sit side by side on one store node, which serves {{node_ops}}. The reads are {{viral_over_node}} what that node takes.

{{figure: reads@node}}

> Think first: Everyone is reading the fox photo at once. Which machine answers?

Spreading reads over the store's three copies helps only threefold, and a lagging copy shows an older count. The usual first answer is a shared cache, a fast store that keeps answers ready, such as Redis. But the fox photo is one key on one cache node, which takes {{cache_ops}}. That's not enough either.

Copying that key to several cache nodes would work. We do the same one hop closer, and keep the answer on the read servers themselves. Each read server keeps every total it adds up for {{near_ttl_s}}. This is a **near cache**: answers kept for a moment in the memory of the server that serves them.

{{figure: read-servers}}

When many requests miss the same counter at once, the read server sends one store read, and the others wait for it. With {{read_servers}}, the fox photo now costs the store {{viral_store_reads}}.

{{figure: reads@held}}

Two read servers can hold totals of different ages. Refresh twice, and the count could step back by one.

So each total comes back with a version: the sum of its rows' offsets. Offsets only grow, and rows are read from most copies, so a later read never has a smaller version. The app keeps the highest version it has shown, and ignores an older answer. A real unlike still lowers the count, with a higher version.

Freshness pays. A count can be about {{lag_s}} behind: a second in the aggregator, and a second on the read server.

That's fine for everyone except one person. Noor taps like, and still sees the old count for a couple of seconds. To her, the like didn't work.

## Step 9: Let Noor see her own like at once {#own-like}

Noor taps like on a count of 41. For about {{lag_s}}, the page still reads 41.

> Think first: How does Noor see her own like the moment she taps, without the app guessing?

Adding one in the app for a few seconds is a guess. If an aggregator is restarting, that takes about {{restart_s}}. Her like vanishes, then comes back.

Instead, the app learns when her like is in. The writer's yes carries where the change landed: its shard, and its offset in the partition. The likes service waits up to {{send_wait_ms}} for that yes, and hands both to Noor's app.

Each read then returns, with the total, the offset of her shard's row. Once that offset reaches her like's, the total holds her like. This is **read-your-writes**: the person who made a change always sees it.

Until then, the app shows the larger of two numbers: the total, and the count she saw plus one. Not the total plus one. After a resend, the total may already hold her like, as {{fig:own-count}} shows.

{{figure: own-count@plus-one}}

Her first copy is added, so the total reads 42. But her yes came from the resend, so the app waits for the resend's offset. Her row hasn't reached it. The total plus one says 43: her like, twice.

{{figure: own-count@larger}}

The larger of the two says 42 all the way. An unlike is the mirror: the app shows the smaller of the total and the count she saw minus one.

A yes can come late, from the sender job. So whenever one arrives, the likes service saves its shard and offset on her like record. A page of posts carries them with the heart that shows she likes each one. So a reload, or her other phone, knows them too.

Until any yes has come, her like is still safe in the outbox. The app keeps showing her like, the larger of the two, until it gets an offset.

It costs a few bytes on each answer. Everyone else still sees a count a couple of seconds behind, as agreed.

## Step 10: Catch a count that drifts from the likes {#checker}

One evening, the three machines that hold one partition fail together. The likes on it that weren't yet added are gone. The fox photo now shows two fewer likes than the people who like it.

> Think first: The fox photo's count no longer matches the people who like it. How would you know, and what do you do?

No step so far catches this: each trusts what reached it. But the likes service still knows who likes what. It stays the truth; the counter only sums what it's sent.

Each night, a checker copies the likes database and counts the likes per post. When it takes the copy, it notes where each partition ends. This is **reconciliation**: comparing a count with the records it comes from, and fixing the gap.

{{figure: nightly-check@copy}}

It compares a post only when the comparison is fair. First, every like in the copy must be in the rows. So every aggregator must be past the noted ends, and no outbox entry from before the copy may still be waiting. One set aside in step 7 doesn't count as waiting.

Second, no like in the rows may be missing from the copy. A like made just after the copy could reach the rows before the ends are noted. So the post must have no like or unlike from a minute before the copy until its rows are read.

By night the flood is over, and the fox photo passes. The check finds it two short.

Setting the row to the right number would break things. The row's aggregator overwrites it at its next write. And a like still in flight, sent but not yet in the row, is counted twice.

{{figure: nightly-check@fix}}

So a gap goes in as an ordinary change, through a writer and the log. Its id is made from the counter and the copy's moment. No person made it, so its shard comes from a hash of that id.

Say the checker runs twice. If the second run comes before the correction is added, it sends the same id, and the aggregator drops it. If it comes after, the rows already hold the correction, so there's no gap. Nobody edits a row by hand.

All this costs a copy of the likes each night, and one count per changed counter. Views can't be checked this way, since nobody keeps a list of views. A lost partition costs some views for good, and the view count reads a little low.

One more cost: the partition rebuilt after the loss numbers its offsets from zero again. So every offset gets a layout number in front, raised whenever partitions are rebuilt. A total's version then compares its rows' layout numbers, summed, before their offsets. Go deeper shows how.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one like, on a normal day.

{{figure: flow-like}}

1. Noor taps like. The likes service saves her like and an outbox entry in one transaction.
2. It sends the change, with its id and a delta of one, to a count writer.
3. The writer works out the shard from Noor and the post, appends the change to that shard's partition, and says yes once two of its three machines have it.
4. The yes carries the shard and the offset. The likes service deletes the outbox entry and tells Noor's app it worked.
5. The partition's aggregator checks the id against the ones it has seen, and adds the change to its sum for shard 3.
6. At the end of the second, it writes the row's new total with its last offset. The write goes through because the offset is higher.

The second is a page of counts.

{{figure: flow-read}}

1. Noor's feed asks for the counts of the posts on screen in one call.
2. The read server answers the fox photo from a total it added up less than a second ago.
3. For a counter it doesn't hold, it reads the counter's shard rows in one store call, and adds them up.
4. Each total comes back with its version, and the offset of the row Noor's like went to.
5. The app shows the larger of the total and the count she saw plus one, until that offset reaches her like's.

Each night, the checker compares the likes with the counts. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the hot counter, and counting exactly once. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: rates, the hot counter, how exact, how fresh, who owns the likes |
| 5 | Step 1: one row, and why the add is one statement |
| 15 | Steps 2 to 4: add up first, the log, shard rows |
| 15 | Steps 5 to 7: restarts, the outbox, repeats |
| 5 | Steps 8 to 10: hot reads, her own like, the nightly check |

Don't open with arithmetic. Give the rates from the scope, then do each sum when it decides something. Here, that's the viral counter against one row, its partition against one partition, and its reads against one node.

Expect a push on one of these. Each is answered under Go deeper.

- How do you add partitions without breaking the offsets?
- Can a count ever go backwards?
- What if a partition refuses writes for a while?
- A live stream gets more views than all its shards take. What then?
- How many store nodes do you need?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, and let each number and each failure break it.

1. One row with an add in place: exact, until a viral post.
2. Too many changes for one row: add up in memory, write once a second.
3. A writer that dies with its sums: append to a copied log first.
4. Too much for one partition: shard rows on their own partitions.
5. A crash between rows and read point: keep each row's offset in the row.
6. A crash between two services: the outbox, saved with the like.
7. A resend: an id from the caller, and the same aggregator for both copies.
8. Too many reads: totals held a second on each read server.
9. Her own like: the row's offset, and the larger of two numbers.
10. A loss nothing catches: a nightly check against the likes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Adding partitions while counting {#more-partitions}

Adding partitions changes where a counter's shards go. A new partition counts its offsets from zero. So a row that said "up to offset 5,000 of partition 7" can't be compared with an offset in a new partition 7.

Put a layout number in front of every offset. A row then stores, say, layout one, offset 5,000. Any offset in layout two counts as higher than every offset in layout one.

{{figure: layout-change}}

The switch goes in order. Every writer starts sending to layout two. Once all of them have switched, the old partitions drain: their aggregators work through what's left, and write it.

Only then do the new aggregators write those rows. Each also loads the recent ids from the old partitions, so a resend that straddles the switch is still caught.

A rebuilt partition, as in step 10, gets a new layout number the same way.

### A count that goes backwards {#backwards}

Step 8 gave each total a version, built from its rows' offsets, and the app drops any answer older than that. That stops two read servers of different ages from stepping a count back.

A count could also dip if Noor's unlike were added before her like.

That can't happen here. Both carry Noor and the post, so both go to the same shard and the same partition, in order. And step 6's outbox sends only her oldest waiting entry for the post, so the unlike leaves after the like's yes.

Two different people may be added in either order. That's fine: each order gives a count that was true at some moment.

### Restoring the store from last night {#restore}

Say the store is lost, and restored from last night's backup. Every row is now behind. So before each backup, we note every partition's read point.

To restore, each aggregator starts from its partition's noted point, and loads the ids from {{keep_s}} before it. It skips every event at or below each row's offset, so nothing is added twice.

This is why the log keeps a week of changes. That's {{log_bytes}} with copies, which is cheap next to recounting from nothing.

### A partition that refuses writes {#partition-down}

Say one partition can't take appends for ten minutes. A writer that tries one gets a clear no. Nothing was stored, so a like whose sends were all refused can go again any time.

{{figure: outage}}

Noor's like waits in the outbox. She's told it worked, since it's saved, and her app shows her own like. The count catches up when the partition comes back. A like whose send went unanswered as the partition failed is set aside after {{retry_s}}, and waits for the nightly check.

A view has no outbox, so it waits in the app, which sends it again a little later. Only views whose shard sits on that partition wait, so the view count grows a little slower, then catches up.

### A counter past what its shards take {#past-ceiling}

One counter tops out at {{counter_max}}. A live stream's views can go past that.

For views only, the writers add up a tenth of a second of that counter before appending. One change of plus a few hundred replaces hundreds.

The writer answers each app only once the summed change is appended. So a writer that dies loses nothing: its apps get no answer, and send again.

But the sum carries no single view's id, so a resend after a lost answer counts twice. For a live stream's views, a rare extra view is accepted. Likes never do this.

### Checking a counter that is never quiet {#never-quiet}

The nightly check skips a post liked or unliked around the copy. A live stream's likes come every second, so it's never checked.

For those, compare anyway, and treat only a gap bigger than what can be in flight as real. That's the counter's rate times {{lag_s}}. Check twice, a minute apart, and act only if the same gap shows both times.

A gap smaller than that margin can't be told from likes on their way. It stays until the counter quietens, and the nightly check can compare it.

### Sizing the log and the store {#sizing}

The partitions are sized at half of what each takes, so a burst or one hot shard fits.

The store takes a write per changed row per second, plus every read that isn't held. If {{near_hit}} of reads hit a total a read server holds, that's {{store_nodes}}. With no totals held, it would be {{store_nodes_cold}}.

Held totals help only a counter read more than once a second on each read server. So the help goes to the few posts many people are looking at, which is where it's needed.

### Several regions {#regions}

Give each region its own writers, log and rows. A like is counted in the region that owns the person, so it's decided once.

{{figure: regions}}

A read adds up the rows of every region. Each region's rows come over a copy that may be a few seconds behind, which is inside what was asked. Noor's own like still works, since her region's offset decides it.
