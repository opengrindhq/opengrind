## The question {#question}

Larkspur runs a fleet of servers. On each one, a small program called an agent measures CPU, memory and more, and sends a reading of each every few seconds. Noor is on call at Larkspur. Her dashboard charts those readings: one server's CPU over the last hour, and the average CPU of the web servers over the last year.

Design the database behind those charts. It takes in millions of readings a second, in bursts, and some of them late. It answers averages over an hour or a year, fast. And it shrinks or drops old data, so the disks don't fill up.

{{figure: question}}

Here's one problem to keep in mind. One Friday at 9:00, a web server called Kestrel loses its network. It keeps measuring, and holds on to its readings.

At 12:00 it comes back, and sends all three hours at once, as {{fig:kestrel-offline}} shows. Noor's chart of 9:00 to 12:00 should end up as if they had come on time. Step 9 answers it.

{{figure: kestrel-offline@question}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many servers, and how often do they report? | About {{servers}}, each with {{series_per_server}}, one reading of each every {{interval_s}}. Bursts reach {{burst_factor}} the average. |
| What do dashboards ask? | Averages, and min, max, sum and count, over many metrics at once, for ranges from an hour to a year. About {{query_qps}} at the busiest time, {{long_share}} of them over a year. |
| How long do we keep the data? | Raw readings {{raw_life_days}}. Coarser summaries for months and years: you decide how coarse, and how long. |
| How late can a reading be? | Usually within an hour. A few are later, from a server that lost its network. |
| Are readings ever changed? | Almost never. The only change is a late reading being added. |
| How fresh, and how safe? | Dashboards may be a few seconds behind. A reading we've said yes to is never lost. |

So we're building a store for readings. Each reading is a metric, such as CPU, with labels, such as which server, plus a time and a value.

From the first answer, {{avg_points_s}} arrive on average, and {{peak_points_s}} at a burst.

It must take a burst without falling behind. A year's chart should open without a wait, just like an hour's. Every point a chart draws is a true average, though an old range starts and ends on a whole five minutes or hour. And once we've said yes to a reading, telling its agent it's stored, we never lose it.

We're not building alerting rules, the grammar of a query language, or storage for logs and traces. Percentiles over long ranges come back in Go deeper.

## Step 1: Store readings and average a range {#one-table}

Start with Noor's first chart: Kestrel's average CPU, minute by minute, over the last hour.

> Think first: What's the simplest store that can draw Noor's chart of Kestrel's CPU for the last hour?

Keep a table in an ordinary database, with one row per reading. A row holds the series the reading belongs to, the time it was measured, and the value. A **time series**, or a series for short, is the readings of one thing over time, such as Kestrel's CPU. Each metric of each server is its own series.

```sql
CREATE TABLE readings (
  series TEXT,              -- such as 'kestrel.cpu'
  time   TIMESTAMP,         -- when the agent measured it
  value  DOUBLE PRECISION,
  PRIMARY KEY (series, time)
);
```

The table's key, the pair of columns that names a row, is series and time. The key is also an index: a sorted list that finds one series' rows in a range without reading the rest. Noor's chart is then one query.

```sql
-- Kestrel's CPU, one point a minute, over the last hour
SELECT date_trunc('minute', time) AS minute, AVG(value) AS cpu
FROM readings
WHERE series = 'kestrel.cpu'
  AND time >= now() - INTERVAL '1 hour'
GROUP BY minute
ORDER BY minute;
```

{{figure: reading-table}}

{{fig:reading-table}} shows a few rows, with Kestrel's memory and Wren, another web server, mixed in. The chart averages only Kestrel's CPU rows, six of them each minute. Keeping only each metric's latest value wouldn't do: a chart needs every reading in its range.

This works for a few hundred servers. But every reading is its own insert, with its own index update, and our fleet sends millions a second.

## Step 2: Take in millions of readings a second {#batch-append}

Every reading is still one insert into one table, and our fleet is large.

> Think first: One database takes about {{db_inserts}}. A burst brings {{peak_points_s}}. Is it the bytes or the writes that we run out of?

{{fig:write-load}} draws the two to scale. No one database comes near.

{{figure: write-load@gap}}

It isn't the bytes. Even at a burst, they come to {{ingest_wire}} a second, which a few disks write with ease.

It's the count of writes. A disk pays a fixed cost for every write it confirms, however small, because it must be sure the bytes are really stored. Pay that cost millions of times a second, and no disk keeps up.

Group commit, where many inserts share one disk write, doesn't save a database. Each row still pays for its own index update and bookkeeping.

| Option | Verdict |
|---|---|
| A bigger database | Breaks: none comes near {{peak_points_s}} inserts |
| Split the table over many databases | Works at a cost: about {{db_split}}, each still paying an insert and an index update per reading |
| Append each reading to a file as it comes | Breaks: still one confirmed disk write per reading |
| Join readings into batches, one append per batch | Our pick |

So pay the fixed cost once for many readings. Ingest nodes, the servers that take readings in, join the readings of many agents into one batch. Each node appends the whole batch to the end of a file, in one disk write. This is **batching**: joining many small writes into one, so the fixed cost is paid once.

{{figure: many-agents}}

A batch is written when it holds {{batch_points}}, or when it has waited {{batch_wait_ms}}, whichever comes first.

Which node takes which reading? We split the series into a fixed number of shards, slices that each live on one node. A hash of a series' name, a number worked out from the name, picks its shard. A small shard map says which node holds each shard.

Agents send their readings to routers, small servers that look up each series' shard and pass its readings to that node. So every reading of Kestrel's CPU reaches the same node. Once the batch is on disk, the node says yes through the router. An agent that hears nothing sends again.

One node takes {{node_points_per_s}}. We plan to run each at {{target_util}}, so a burst needs {{ingest_nodes_one}}, one of them spare. Together they write {{batches_s}}, which is easy for their disks.

Batching makes a reading wait up to {{batch_wait_ms}} for its batch, well inside the few seconds a dashboard may lag. The bigger price shows up on the read side. The file is in arrival order, every series mixed, so charting Kestrel's last hour means reading everything its node took in that hour.

## Step 3: Read one series without reading them all {#blocks}

Noor opens her hour chart. Kestrel's readings are scattered through {{log_hour_points}}: everything its node took in that hour.

> Think first: Kestrel's readings are mixed in with millions of others in arrival order. How do we make an hour of one series cheap to read?

{{figure: hour-on-disk@arrival}}

An index on the file would find Kestrel's readings, but they sit one per batch, so each costs its own read. Sorting the file now and then would rewrite everything, again and again.

Instead, keep the newest readings in memory too, grouped by series and in time order. This is the open **block**: a fixed stretch of time, stored series by series. Ours covers two hours, such as 8:00 to 10:00 (10:00 out). Each batch still goes to the file first, then into the open block.

When the two hours end, the node writes the block out as one file, series by series. A small index at the end of the file says where each series starts. A chart reads Kestrel's readings from the open block, or jumps straight to its run in a closed one.

{{figure: hour-on-disk@grouped}}

A block file is never edited once written, so readers never see half a change. A later step that needs a different file writes a new one in its place.

Grouping brings a bonus. Neighbours in a series now sit together, so they compress well, packing into far fewer bytes. Times step by ten seconds, and CPU changes little from one reading to the next.

{{figure: four-readings}}

{{fig:four-readings}} takes Kestrel's CPU from 9:00:00: 41, 42, 42 and 40. As sent, each reading is {{raw_bytes_per_point}}, a time and a value.

The block keeps the first time and value in full. Each later time is kept as the change in its gap, the time since the reading before, which is nearly always zero. Each value is kept as its change from the last one.

The figure writes those changes as plain numbers; the block stores them as bits, as Go deeper shows. A reading shrinks to about {{stored_bytes_per_point}}.

The cost is memory. Each node holds its open blocks, about {{head_per_node}}. And memory is gone when a node restarts.

## Step 4: Survive a restart without losing a reading {#replay}

Now say a node does restart. On an ordinary Tuesday at 9:00, Kestrel's node, the ingest node that holds its shard, restarts. Its open block, 8:00 to 9:00 so far, was only in memory. We said yes to every one of those readings.

> Think first: The node restarts at 9:00 with an empty memory. Where are the readings from 8:00 to 9:00?

They're still in the file from step 2. Every batch went there first, before the open block. So that file becomes the **write-ahead log**: a file every write goes to first, so a restart can replay it.

{{figure: node-restart@crash}}

The log can't grow for ever, so it's cut into segments, smaller files of a few minutes of arrivals each. A segment is deleted only once every reading in it is in a block file on disk. A restarted node replays every segment that's left, oldest first, and rebuilds its open block.

Walk it through. At 8:00 the node wrote the 6:00 to 8:00 block, and deleted the segments whose readings were all in it. At 9:00 it restarts. What's left is an hour of segments, and replaying them puts Kestrel's 8:00 to 9:00 back in the open block.

{{figure: node-restart@replay}}

A replay is safe to repeat. Say the node crashed after writing a block, but before deleting its segments. It skips the replayed readings the file already holds. And a reading with the same series and time as one held replaces it, so a batch sent twice counts once.

Writing blocks out more often wouldn't fix this. Small blocks compress worse, and a crash still loses the stretch since the last one.

The price is time. A restart replays up to a whole block of log: as long as {{replay_min}}, at the rate a node takes readings. Meanwhile the node takes no writes. Its agents hold their readings and send them again, and Noor's charts for that shard stop moving until it's back.

And the log sits on one disk. If that disk dies, the readings go with it.

## Step 5: Survive a lost machine {#copies}

Later that Tuesday, at 9:30, Kestrel's node loses its disk. Its log and its closed blocks were on it.

> Think first: Kestrel's node and its disk are gone. What has to be true already for its readings to survive?

They must already be on another machine. So each shard lives on {{replicas}} nodes, in different racks, the cabinets that share power and network, so one fault can't take two. Each is a **replica**: one of several copies of the same data, each on its own machine.

One replica is the shard's leader, the one that takes its batches. A small coordinator, a service on three machines of its own, names each shard's leader and keeps the shard map.

The routers send each shard's readings to its leader. The leader writes each batch to its log, and sends it to the other two, its followers. When should it say yes?

| Option | Verdict |
|---|---|
| Say yes after its own copy, and copy to the others later | Breaks: if the leader dies first, batches we said yes to are gone |
| Wait for all three copies | Works at a cost: one slow disk slows every write of its shard |
| Wait for the leader and one follower | Our pick |

{{figure: three-copies}}

So the leader says yes once one follower has the batch in its log too: two of three. {{fig:three-copies}} follows one batch. The slow follower's answer comes later, and nobody waits for it.

Each replica builds its own open block from its own log, and writes its own block files. They take the same batches in the same order, so their files hold the same readings.

Now say the leader dies. Each batch carries a number, one more than the last, and a follower takes batches only in order, with no gaps. So a follower's latest number says exactly what it holds.

The coordinator asks both followers, and makes the one further ahead the new leader. Every batch we said yes to reached at least one of them, so the new leader has them all. If a follower doesn't answer, the coordinator waits rather than guess, and the shard's writes pause.

A leader that went quiet may only be cut off, not dead. So each new leader gets a higher term, a number that goes up with every change of leader. Followers refuse batches from an older term, so the old leader can't gather a yes again.

Kestrel's dead disk leaves its shard on two copies. The coordinator adds a new replica, which copies the files and log from the leader, as Go deeper's "Adding nodes" shows. A shard down to one replica refuses writes, and agents hold their readings, so no yes rests on one copy.

The cost: every reading is now taken in {{replicas}} times, so a burst needs {{ingest_nodes}}. And losing two replicas of one shard at once still loses its newest batches, the ones only those two held.

## Step 6: Draw a year in a blink {#summaries}

Writes are safe. Now Noor opens her year chart: the average CPU of the web servers, {{series_per_query}}, Kestrel among them.

> Think first: A year's chart draws a few hundred points. What could we keep so it doesn't read {{raw_long_points}}?

Read raw, the chart takes in {{raw_long_points}}: a year of readings, one every ten seconds, for each series. About {{long_qps}} ask for a year.

One query node reads {{scan_rate}}, and at {{target_util}} that's {{long_nodes_raw}} just to read.

{{figure: year-cost@raw}}

Caching each chart's answer, keeping it ready for the next ask, helps only a refresh: the first load still reads a year. Yet the chart draws a few hundred points, each covering about a day. It never needs every reading.

So keep summaries. A background job, the compactor, runs on every replica. On the leader, it reads each closed block, and for each series and each five minutes writes the min, the max, the sum and the count. Each of these, one series over one stretch, is a bucket.

It does the same again for each hour. These buckets are a **rollup**: a summary of a stretch of readings. The leader sends its summary files to the followers, so they needn't build their own.

Why a sum and a count, and not just the average? {{fig:two-buckets}} takes two of Kestrel's five-minute buckets.

{{figure: two-buckets@averages}}

From 9:00 to 9:05 (9:05 out), the agent sent all 30 readings, averaging 40%. From 9:05 to 9:10 it was restarting, and sent only 10, averaging 90%. A ten-minute point that averages the two averages says 65%. But three readings in four were near 40%.

{{figure: two-buckets@sums}}

The sums are 1,200 and 900, and the counts 30 and 10. So the true average is 2,100 / 40 = 52.5%. Keep the sum and the count, never the average, and add before you divide. Min and max combine too: the smallest of the mins, and the largest of the maxes.

Now the reads, through a query service that takes each chart's question. A chart's step is the time between two of its points: a minute for the hour chart, a day for the year chart. The service picks the widest bucket that fits inside the step, as {{fig:chart-ranges}} shows. If that level has expired, it takes the finest one still kept.

{{figure: chart-ranges}}

The query service asks every shard that holds one of the series for its sums and counts, step by step. It adds them, and divides once. The newest few hours have no summaries yet, so there a shard adds up raw readings, which is cheap.

The year chart now reads {{hour_long_points}}: one for each hour of the year, for each series. All the year charts together need {{long_nodes_rolled}} to read them, not {{long_nodes_raw}}.

{{figure: year-cost@hourly}}

Counting values hides one cost: how many separate places a chart reads. With a summary file per day, a year chart makes {{day_file_reads}}, one per series per file. All the year charts make {{day_file_reads_s}}.

So five-minute buckets go in a file per day, but hourly ones in a file per month. A year chart then makes {{month_file_reads}}, and the newest files sit on fast disks or in memory.

Daily buckets would cut reads further, at the price of a fourth set of files. We skip them: hourly ones already fit the load, and serve any whole-hour step, such as a day in another time zone.

The summaries take space of their own. And raw readings are still kept for ever: two years of them, in {{replicas}}, is {{raw_two_years}}.

## Step 7: Keep two years without keeping everything {#tiers}

Raw readings kept as long as the hourly buckets would take {{raw_two_years}}.

> Think first: Two years of raw readings would take {{raw_two_years}}. What can we let go of, and how?

Not every level of detail is needed for as long. An incident needs the last few hours in full. Last quarter needs five-minute points, and last year needs hours. So each level gets its own **retention**: how long it's kept before it's deleted.

- Raw readings, for {{raw_life_days}}.
- Five-minute buckets, for {{rollup5_days}}.
- Hourly buckets, for {{rollup1h_days}}.

{{figure: lives}}

| Option | Verdict |
|---|---|
| Keep raw for ever | Breaks: {{raw_two_years}} for two years, and growing |
| Delete expired readings one by one | Breaks: a flood of small writes, and the space comes back only after a rewrite |
| A life per level, and delete whole files | Our pick |

Blocks make the last option cheap. A block covers a fixed two hours, so once its last reading passes its life, the whole file is deleted in one step. Summary files cover a fixed day or month, and go the same way. A block goes only once its summaries are built, so no bucket is lost with it.

{{figure: old-blocks}}

{{fig:storage}} compares the disk. Raw readings for their life take {{raw_store}}, five-minute buckets {{store5}}, and hourly buckets {{store1h}}. That's {{tier_total}} in all, beside {{raw_two_years}}.

{{figure: storage}}

The five-minute buckets outweigh the raw readings. They live far longer, and a bucket holds four numbers where a reading holds one.

The cost is detail. Past {{raw_life_days}}, the minute-by-minute readings are gone. A chart of an older range starts and ends on a bucket's edge, so one asked from 9:37 last month starts at 9:35. And a block goes when its newest reading expires, so its oldest may stay up to two hours past their life.

Summaries are built from closed blocks. What about a reading that arrives after its block has closed?

## Step 8: Take a reading up to an hour late {#late-window}

Back to that Friday, and to Wren. Wren's reading from 9:59:50 is held up by a network blip, and arrives at 10:59:40, nearly an hour after it was measured. The 8:00 to 10:00 block closed at 10:00.

> Think first: A reading belongs to a block that has already closed. Where does it go?

Readings that arrive in a different order from when they were measured are **out-of-order writes**. Each reading carries the time it was measured, so we always know which block it belongs to.

If its block is still open, it sorts into place. If not, it can't join the open block either: that one covers 10:00 to 12:00, the wrong file for a 9:59:50 reading.

Instead it goes to a small side block for the same two hours, 8:00 to 10:00. It's logged first, like any reading, so a restart doesn't lose it.

The real question is when to build the summaries. Built at 10:00, the moment the block closes, they'd miss a reading that came even forty seconds after the close.

So the compactor waits {{late_window_h}}. At 11:00, each replica merges the side block and the block into a new file, and drops the old pair. Then the leader builds the summaries.

{{figure: arrival-times@late-window}}

A reading at most an hour late was measured before 10:00, so it arrives before 11:00. It's in place before any summary is built, so no such reading ever changes one.

Keeping each block open in memory for another hour would work too, at a cost. Every node would hold half as much again, about {{head_late}}, and a restart would replay more.

What this choice costs is lag. The summaries for a stretch come up to {{summary_lag_h}} after it starts. Until then, a query reads raw readings for that stretch, which is cheap.

But Kestrel was offline from 9:00 to 12:00 that Friday. Its 9:00 readings arrive at 12:00, an hour after their summaries were built.

## Step 9: Take a reading hours late {#very-late}

Now the problem we set at the start. At 12:00, Kestrel sends three hours of readings at once.

> Think first: Kestrel's 9:00 reading arrives at 12:00, after the 9:00 summaries were built. What do we do with it?

First, sort the readings by the block they belong to. The 10:00 to 12:00 ones go to that block's side block, merged before its 13:00 build, as in step 8. But the 9:00 to 10:00 ones belong to the 8:00 to 10:00 block, whose summaries were built at 11:00.

{{figure: kestrel-offline@very-late}}

| Option | Verdict |
|---|---|
| Refuse it | Breaks: real readings lost, and Noor's chart shows a hole that never happened |
| Add it to the built bucket's sum and count | Breaks: a reading sent twice counts twice |
| Rewrite the old block in place | Works at a cost: a large compressed file rewritten on every replica, for a few readings |
| A side file, and rebuild the touched buckets | Our pick |

Take those 9:00 to 10:00 readings into a side block, like any late reading. On its next pass, a few minutes later, each replica's compactor writes it out as a side file, next to its block. Then the leader rebuilds what the readings touch. This is a **backfill**: writing old data in after the fact, and rebuilding what was built from it.

1. The compactor finds the five-minute buckets that these readings fall in. Here that's all twelve of Kestrel's buckets from 9:00 to 10:00.
2. It builds each one again from the block and its side files. Where two readings share a series and a time, the one written last wins: a side file's beats the block's, and a newer side file's beats an older one's.
3. It builds each touched hourly bucket again from its twelve five-minute ones.
4. Each rebuilt bucket overwrites the old one, found by its series and its start, and goes to the followers.

{{figure: late-hour}}

Queries read a block and its side files the same way, the last write winning. So the summaries agree with Noor's hour chart, a few minutes behind it.

The compactor rebuilds a bucket, never adding to the old sum. So a batch Kestrel's agent sends twice still counts once. And thousands of readings that land before one pass rebuild each bucket once, not once per reading.

{{figure: arrival-times@very-late}}

Until 12:00, Noor's chart shows a gap from 9:00, because no readings came. After the rebuild, it shows the truth.

A reading older than {{raw_life_days}} has no raw block left to rebuild from. It's refused, and each refusal is counted, so a stuck agent shows up on a dashboard.

The work stays small. About {{very_late_day}} arrive after their summaries are built. Each can touch a five-minute bucket and an hourly one, so rebuilds touch at most twice that many buckets a day, beside the {{buckets5_day}} the compactor builds anyway.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one batch on a normal day, end to end.

{{figure: flow-write}}

1. Kestrel's agent sends its newest readings, each with the time it was measured, to a router. The router passes Kestrel's CPU to the leader of its shard.
2. The leader joins them with other readings into a batch, writes it to its log, and sends it to its two followers.
3. Once one follower has it in its log, the leader says yes, and the router tells the agent.
4. Each replica adds the readings to its open block. Noor's hour chart can read them now.
5. At 10:00 each replica writes the block out, and deletes the log segments now fully in files.
6. At 11:00 each replica merges any side block in, and the leader builds the summaries and sends them on.

The second is Noor's year chart.

{{figure: flow-query}}

1. Noor opens the year chart of {{series_per_query}}.
2. The query service picks hourly buckets, the widest that fit inside the chart's step of a day.
3. It asks every shard that holds one of the series for sums and counts, step by step.
4. Each shard reads its hourly buckets, and raw readings for the newest stretch, which has no summary yet.
5. The query service adds the sums and counts in each step, and divides once.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the write rate, the summaries' averages, and late readings. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many servers, what charts ask, how long to keep data, how late a reading can be |
| 5 | Step 1: one table, and the number that breaks it |
| 15 | Steps 2 to 5: batches, blocks, the log, replicas |
| 10 | Steps 6 and 7: summaries with sums and counts, and a life for each level |
| 10 | Steps 8 and 9: late readings, and readings hours late |

Don't open with arithmetic. Give the readings a second, then do each sum when it decides something. Here, that's the writes against one database, a year chart's reads, and two years of raw readings.

Expect a push on one of these. Each is answered under Go deeper.

- How does a block get so small?
- What if a label makes a new series on every request?
- What if the disk can't keep up with block files?
- How do you add nodes without losing a write?
- Where would you keep old blocks more cheaply?
- What if the compactor falls behind?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each number break it. Each fix lives somewhere on the final map.

1. One table, one row per reading, drew Noor's hour chart.
2. Millions of readings a second: batches, one append each, on nodes split by shard.
3. A chart reading every series: two-hour blocks, grouped by series and compressed.
4. A restart: the batch file became a log, kept until its readings are in files.
5. A dead disk: three replicas, a yes after two, and a new leader chosen by its latest batch.
6. A year's chart: five-minute and hourly buckets of min, max, sum and count.
7. Two years of disk: a life for each level, and whole files deleted.
8. Late readings: side blocks, and summaries built an hour after a block closes.
9. Readings that come hours late: side files, and the touched buckets built again.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### How a block gets so small {#compression}

Step 3 shrank a reading from {{raw_bytes_per_point}} to about {{stored_bytes_per_point}}. Here's how, for times and for values.

Times first. Store the first time in full. After that, an agent's gaps are almost always the same ten seconds, so store only how each gap differs from the one before.

This is **delta-of-delta encoding**. When an agent keeps time, that difference is zero, a single bit.

Values next. Store the first value in full. For each next one, compare its bits with the last value's, and keep only where they differ.

The same value differs nowhere, so it takes a single bit too. A small change differs in a short run of bits in the middle, so store where the run starts and the run itself.

{{figure: compress-bits}}

This only works because step 3 groups a block by series. In arrival order, each reading's neighbour is some other series, with a different time and a value far away. Nothing would repeat, and nothing would shrink.

### Labels, series ids and too many series {#series-ids}

A reading names its series with a metric and labels, such as cpu with host kestrel. That's long to store with every reading, so each series gets a short id when first seen, and blocks store the id. Only the shard's leader sees a new series. It gives the id and logs it with the batch, so a replay gives the same one.

To find series by label, such as every web server's CPU, each block keeps an index from each label to the ids of the series that have it. A query takes the ids on all its labels' lists.

{{figure: series-index}}

The risk is **cardinality**: how many different series there are. A label like a request id makes a new series on every request.

Each adds an id, an index entry and a nearly empty run, and memory grows without end. So cap the new series each agent may make in an hour, and count the refusals, so the bad label shows on a dashboard.

### When blocks can't be written out {#stall}

Say the disk under a node turns slow, or fills. Its open blocks can't be written out, so their log segments can't be deleted either. Memory and the log both grow.

So the node pushes back: it slows its yes, and the routers slow theirs. Agents buffer readings, up to a fixed size, and retry after random waits, so they don't all return at once. This is **backpressure**: a busy server slowing its answers, so senders slow down too.

{{figure: stall}}

If memory reaches a cap, the node refuses writes. When it's a leader, the coordinator moves leadership to a healthy replica, and the shard goes on there. The stuck blocks are written out once the disk recovers. If an agent's buffer fills, it drops its oldest readings and counts the drops, so Noor's chart shows a gap and the count says why.

### Adding nodes {#adding-nodes}

Make many more shards than nodes, a few hundred or so, so a shard is small. Adding a node then means moving whole shards to it. This is **rebalancing**: moving shards between machines while they keep working.

To move a shard, the coordinator adds the new node as a fourth replica. The leader sends it every new batch, like any follower. Meanwhile it copies the closed block and summary files, and the log segments not yet in files. It counts toward a yes only once it holds all three, and then one old follower leaves the shard.

A replacement for a dead disk joins the same way, minus the leaving. A replica that merely restarts replays its own log while the other two keep taking writes, so the shard stays open through step 4's replay. Then it catches up from the leader, copying newer files too if the leader has deleted segments it missed.

{{figure: moving-shard}}

The shard takes writes the whole time, and every yes still has two copies behind it. A router with an old shard map is told the shard moved, and fetches the new map.

### Old blocks on object storage {#object-storage}

Block files older than a day or so are read far less. Move them to **object storage**, which is cheap storage for big files, slower to read than a local disk. It keeps its own copies, so we stop keeping three.

The nodes keep what's busy: the open blocks, the log, the newest block files, and each old block's small index. A query of an old range uses that index to fetch only the series it needs, so only its first read is slower. Summary files can move the same way.

### The compactor falls behind {#compactor-behind}

If the compactor can't keep up, summaries come late. Queries then read raw readings for longer stretches: still right, but slower, and they need more nodes.

Side files pile up too, and every read must merge them. So when a block has many, the compactor folds them into a new block file.

The compactor marks each block's summaries as built, in a small record. Retention deletes a block only once it's marked. So when the compactor falls behind, it costs disk, never data. Chart its lag, and give it more machines before the lag reaches the raw readings' life.

### A percentile over a year {#percentiles}

Min, max, sum and count can't give a percentile, such as the CPU that 99 readings in 100 stay under. A percentile needs to know how the readings spread out, and a sum forgets that.

So keep a small **histogram** in each bucket: counts of readings in fixed ranges of value. Two histograms add, range by range, just as sums do. A year's percentile is read from the summed histogram, within the width of one range.

### Other asks {#other-asks}

- To restart in seconds, a node saves a snapshot of its open blocks every few minutes, and replays only the log after it, not up to {{replay_min}}.
- To delete one series, write a tombstone, a small record that says to hide it. The compactor drops its readings when it next writes a block file.
- An agent whose clock runs ahead sends readings from the future. Refuse any more than a few minutes ahead, and count them.
- Cap the series one query may read, so no query reads for minutes.
- With servers in several regions, keep a store in each. A chart across regions adds their sums and counts, just as the query service does across shards.
