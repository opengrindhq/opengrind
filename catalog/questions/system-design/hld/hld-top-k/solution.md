## The question {#question}

A video app has a trending page. It shows the 100 most-watched videos of the last minute, hour and day, and each list moves every minute. Reports also want each finished day's exact top 100. Design the counting behind both.

{{figure: question}}

Here's one problem to keep in mind. Two machines each count half of the views, and each lists its top two, as {{fig:merge}} shows. From these two lists, can you tell which video has the most views in total? Step 5 answers it.

{{figure: merge@lists}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which windows? | The last minute, hour and day, each moving every minute. And each finished day, exact, for reports. |
| How fresh? | Within seconds of each minute ending is fine. |
| How exact? | The right videos, with counts within about 1% near the bottom of the list. Reports want the day exact. |
| Whose midnight ends a day? | UTC. Other time zones can come later. |
| Someone watches a video twice. Is that two views? | Yes. But one view that a phone sends twice counts once. |

So we're building two things. The live lists: the top 100 of the last minute, hour and day, each moving every minute. And the exact list: each finished day's top 100, midnight to midnight, for reports.

At peak, {{peak_views}} arrive, and the trending page gets {{page_loads}}.

We're not building lists per country, "fastest rising" instead of "most watched", or a way to spot fake views.

## Step 1: Show the top 100 for any window {#one-table}

The page shows the 100 most-watched videos of the last minute, hour and day. Start with the simplest design that does that.

> Think first: What's the simplest way to show the 100 most-watched videos of the last hour?

Keep a table with one row per video per minute. Each view adds one to its row. Asha watches a video called Bluefin at 10:05, so Bluefin's row for that minute goes up by one.

```sql
-- Asha's view of Bluefin at 10:05
INSERT INTO views (video, minute, n) VALUES ('Bluefin', '10:05', 1)
ON CONFLICT (video, minute) DO UPDATE SET n = views.n + 1;
```

To show the last hour, the page adds up each video's last 60 minutes, and sorts.

```sql
-- the last hour, at 10:06
SELECT video, SUM(n) AS views
FROM views
WHERE minute BETWEEN '09:06' AND '10:05'
GROUP BY video
ORDER BY views DESC
LIMIT 100;
```

{{figure: minute-table}}

The last hour is a **sliding window**: a stretch of time that moves forward every minute. At 10:06 it gains the minute that just ended, and loses the one from an hour ago, as {{fig:window-slide}} shows. Rows per minute let the page add up any window. One running count per video couldn't: it can't tell the last hour from all time.

{{figure: window-slide@one-table}}

That's fine for a small app. But each page load adds up and sorts every row in its window, and a day holds billions of rows. At our size, one table can't take every view, and no page load can sort a day. Before fixing that, the reports need their own answer.

## Step 2: Keep each finished day's exact ranking {#daily-ranking}

Each morning, reports want the exact top 100 of the day before, midnight to midnight.

> Think first: Every morning, finance wants the exact top 100 for the day before. What's the least we can add?

The live list for the day won't do. It covers the last 24 hours, and slides. So at nine in the morning, it runs from nine yesterday to nine today, as {{fig:two-days}} shows. A report needs midnight to midnight.

{{figure: two-days@daily-ranking}}

So at midnight, a job runs the same query over the day that just ended, and saves its top 100. Reports read the saved list. A day like this, fixed and never overlapping the next, is a **tumbling window**.

It costs one query a night. And from here on there are two answers: a live one that moves every minute, and an exact one that doesn't.

## Step 3: Serve thousands of page loads a second {#rank-once}

The trending page gets {{page_loads}}. With one table, each load runs the whole query again.

> Think first: Thousands of people open the page every second. Do we need to rank for each of them?

No. The lists only change once a minute, so rank once a minute.

When a minute ends, a ranker runs each window's query. It saves the three answers in a **cache**: a fast store that keeps answers ready, such as Redis. A page load reads the cache and never sorts.

The ranker is a small job on its own machine, with a spare. It swaps in all three new lists at once, so a page never sees a half-written one.

{{figure: rank-timeline}}

{{fig:rank-timeline}} shows one minute of page loads, before and after. Copies of the database wouldn't help. Each copy would still add up and sort billions of rows for every load. Everyone sees the same three small lists, so a CDN, which keeps copies on servers near each reader, can serve them too.

The cost is freshness. A list changes once a minute, seconds after the minute ends, and that's what was asked for.

Two problems remain. Every view is still a write to one table. And the ranker still adds up a whole day of rows every minute.

## Step 4: Count millions of views a second {#count-in-memory}

Start with the writes. Every view still adds one to a row of one table.

> Think first: One database takes about {{db_writes}}. We get {{peak_views}}. What now?

{{fig:write-load}} draws the two to scale. No single database comes near.

{{figure: write-load}}

Here are three ways out.

| Option | Verdict |
|---|---|
| Split the table over {{db_shards}} | Works at a cost: a disk write per view, for a count we need for one minute |
| A Redis sorted set, adding one per view | Works at a cost: a network write per view, and the hour and the day still need adding up from minutes |
| Count in memory, fed by a log | Our pick |

Ingest servers take the views from phones and put each one on a **log**, such as Kafka. A log is a list of messages that only grows. Each reader works through it at its own pace, and can go back and read it again.

Servers we call aggregators read the log. Each one keeps a hash map in memory, from video to count, for the minute that's open. One aggregator takes about {{aggregator_rate}}, so we run enough of them for the peak, plus one spare. For now, any aggregator may get any view.

The table is gone, so the midnight job needs the views from somewhere else. The ingest servers also save every view to files in object storage, such as S3: cheap storage for big files. They file each view under the day it happened. The midnight job reads yesterday's files.

The log does two jobs. It soaks up bursts, so an aggregator can fall behind without losing views. And if an aggregator crashes, its counts in memory are gone, but the log still holds the views. The restarted aggregator reads them again.

Each aggregator now ends the minute with its own counts. Turning them into one top 100 is the problem from the start.

## Step 5: Combine the aggregators' top lists {#split-by-item}

At the end of each minute, each aggregator sends its top 100 to the ranker. The ranker keeps the best 100 of all their lists.

> Think first: Each aggregator saw a random share of the views. Can the ranker just keep the best 100 of their top lists?

No, and the problem from the start shows why. Here are the two machines from the question, as two aggregators that each keep their top two.

{{figure: merge@totals}}

C is third on both, so neither list has it. But its total, 81, is the biggest of all. Merging the two lists gives D and A, while the true top two are C and D. Longer lists make a miss rarer, but never impossible.

The fix is to split views by video, not at random. The ingest server hashes the video's id to pick a partition of the log: a slice that one aggregator reads. So every view of Bluefin reaches the same aggregator. The video's id is the **partition key**, the field that decides where each view goes.

{{figure: merge@by-video}}

Now each video's count is whole on one aggregator. A video in the overall top 100 must be in its own aggregator's top 100. If it weren't, a hundred videos on that aggregator alone would beat it.

So the ranker takes every aggregator's list, and keeps the best 100. The merge is exact, give or take a tie for last place.

The cost: one very popular video lands on one aggregator. Step 9 comes back to that. And only the minute is ranked so far. The hour and the day must slide every minute too.

## Step 6: Slide the hour and the day {#slide}

The hour and the day must slide too. Every minute, each gains the minute that just ended, and loses its oldest.

> Think first: Every minute, the hour gains the newest minute and loses its oldest. What does each aggregator have to keep?

Keep every closed minute's counts, and build each window from them. Picture the hour as a ring of slots, one per minute. When 10:05 closes, the aggregator adds its counts to the hour's running totals, and takes out 9:05's, as {{fig:window-slide}} shows.

{{figure: window-slide@slide}}

The day works the same way, with 1,440 minutes. That many minutes won't fit in memory, so they go on disk. Only the day's running totals stay in memory.

| Option | Verdict |
|---|---|
| Keep only each minute's top 100, and add those up | Breaks: a video that's 101st in every minute is never counted, and can lead the day |
| A stream processor's sliding window, such as Flink's | Works at a cost: a day that slides every minute puts each view in 1,440 windows |
| Keep every minute's counts, add the new and take out the old | Our pick |

The day must now be ranked every minute, from hundreds of millions of totals on each aggregator. Sorting them all each minute is slow, and nearly all of that work is thrown away.

> Know first: a **min-heap** keeps the best 100 so far, with the smallest of them on top. A new count gets in only if it beats that smallest one, and then pushes it out. So one pass over the counts finds the top 100.

{{figure: heap}}

In {{fig:heap}}, an aggregator keeps its top two. E and D fill the heap first. Then A pushes out E, the smallest, and B pushes out D. C can't beat B, the new smallest, so it's turned away.

This works, and every count is exact. {{fig:day-memory}} shows what it holds on each aggregator: {{day_disk_bytes}} of minutes on disk, and {{day_map_bytes}} of day totals in memory.

{{figure: day-memory@slide}}

Most of that memory counts videos watched a few times, which will never rank. And it grows with every new video.

## Step 7: Shrink the day's counts {#sketch}

Exact counting works, at a cost that grows with every new video. But the live lists don't need exact counts. We agreed on 1% near the bottom, and reports already get the exact day from the midnight job.

> Think first: Exact counts cost a lot of disk and memory on every aggregator, for counts that only need to be within 1%. What could we give up?

Give up a little exactness, for a size that never grows. A **Count-Min Sketch** is a small grid of cells that estimates any video's count, and never reads too low.

It has a few rows of cells, and each row has its own hash. A view of Bluefin adds 1 to one cell in every row. To read Bluefin's count, take the smallest of its cells.

{{figure: sketch-grid}}

{{fig:sketch-grid}} has three rows of four cells, and three videos: Bluefin, Koi and Minnow.

Two of Bluefin's cells are shared with Minnow, so they read high. Its third cell holds only Bluefin's views, so the smallest of its cells is its true count. Minnow shares a cell in every row, so even its smallest cell reads high.

So a cell can read high, but never low, and the smallest cell has the least extra. The extra comes from other videos' views, so it hurts small videos most. Even the last video on the top 100 has millions of views, so there it hardly shows.

Sketches also fit the windows from step 6. A sketch's size is fixed, however many videos it sees. And two sketches add or subtract cell by cell. So the ring stays, with a sketch in each slot instead of a map.

{{figure: window-slide@sketch}}

When a minute closes, the aggregator folds its exact map into a sketch and drops the map. The hour's and the day's totals are now sums of sketches. A day of minute sketches takes {{ring_bytes}} on each aggregator, all in memory, as {{fig:day-memory}} shows.

{{figure: day-memory@sketch}}

The cost is a small error. For videos near the bottom of the top 100, fewer than one count in a hundred reads more than {{cms_bound_share}} too high. Each video still lives on one aggregator, so the merge adds no error of its own.

Exact counting is still a fine answer in an interview. Say which you'd pick, and why: the sketch trades a little accuracy for a size that never grows. Sizing the sketch, under Go deeper, shows where its error comes from.

One thing is lost, though. A sketch holds counts, not names.

## Step 8: Know which videos to rank {#candidates}

The day's sketch can tell you Bluefin's count, if you ask about Bluefin. It can't tell you that Bluefin exists.

> Think first: The sketch can tell you Bluefin's count, but not that Bluefin exists. Where do the names come from?

They come from the minutes. Before a closing minute's map is dropped, the aggregator keeps the names of that minute's top {{candidates}}.

To rank the day, it asks the day's sketch about every name on the day's minute lists, and keeps the best 100 with a heap. The hour works the same way, with its 60 lists.

{{figure: candidates}}

Those lists are enough. Take a video that never made a minute's top {{candidates}}. Then every minute, that many others on its aggregator had at least as many views as it did.

So over the day, it gets at most a two-thousandth of its aggregator's views. That's {{missed_share}} of what the last video on the list gets, so it can't make the list. Go deeper works through the numbers.

The names on these lists are the day's **heavy hitters**: the few videos that take a big share of the views. Each minute, ranking the day asks the sketch about a few million names. The sketch is only a few megabytes, so it stays in the processor's cache, and that's well under a second of work.

Asking about every video there is would mean billions of lookups every minute. Keeping the name of every video seen today would bring back the memory that step 7 gave up.

One problem is left from step 5. Every view of a video still goes to one aggregator.

## Step 9: Survive a viral video {#hot-video}

Bluefin goes viral, and takes a big share of all views. Every one of them goes to Bluefin's aggregator.

> Think first: Bluefin goes viral, {{viral_rate}}, all on one aggregator. What do we do?

{{fig:viral}} puts Bluefin's {{viral_rate}} beside the {{aggregator_rate}} that one aggregator takes. Bluefin is a **hot key**: one key that sends its machine more than it can take.

{{figure: viral}}

Adding aggregators won't help. Bluefin still lands on one. We could split Bluefin's views across aggregators. But then no aggregator holds its whole count, and the merge would have to add the parts back.

So add up before sending. Each ingest server sums its views per video for one second, then sends one message per video. On one ingest server, a second of Bluefin is thousands of views. They travel as one message: Bluefin, and its count.

{{figure: presum}}

However viral Bluefin gets, its aggregator now gets one message a second from each ingest server. This helps every popular video at once, so several hot videos on one aggregator are fine too.

It costs a little delay: a view waits up to a second before it counts. And an ingest server now holds a second of views in memory. It answers a phone only once that second's views are safe in the files, and its sums are in the log. If it crashes first, the phone sends the views again.

## Step 10: Count each view in the minute it happened {#late-views}

A view can wait much longer than a second. Our ingest servers in one region go down for twenty minutes. Phones there keep playing videos, and hold on to their views. When the region comes back, all those views arrive at once.

> Think first: Asha's view of Bluefin at 10:05 reaches us at 10:20. Which minute should it count in?

It should count in 10:05, the minute it happened. Counted when they arrive, that region's views would vanish during the outage, then spike when it ends, though nobody watched any differently. {{fig:late-view}} shows Asha's view on two clocks.

{{figure: late-view}}

So each view counts by its **event time**, when it happened, not when it arrived.

The phone stamps each view with its own clock. Phone clocks can be wrong, so the phone also stamps the moment it sends. The ingest server shifts the batch by the gap between that stamp and its own clock. A phone whose clock runs three minutes fast still lands in the right minute.

Each ingest server now adds up each second by video and by minute. When the region comes back, Bluefin's views of 10:05 travel apart from its views of 10:20. On a normal day, that's still one message per video a second.

Next, an aggregator has to decide when a minute is done. If it waited twenty minutes, every list would be twenty minutes old. So each minute gets a short wait before its first list, then a longer stretch for corrections. Its map stays until that stretch ends.

1. The aggregator waits {{grace_s}} after 10:05 ends, then closes it. It folds the map into a sketch, adds it to the sums, keeps the names, and sends its lists.
2. For {{lateness_min}} after the minute ends, a late view of it still goes into its map, its sketch, and the hour's and the day's sums. If a list or the names change, the aggregator sends them again.
3. Then it drops the minute's map. Any view of 10:05 that arrives later misses the live lists.

{{figure: lateness@late-views}}

A late view goes into the sums as well as into its minute's sketch. So when 10:05 later leaves the hour, the subtraction takes out exactly what went in.

Only {{very_late_share}} of views arrive later than {{lateness_min}}, well inside what we agreed. Asha's view, which waited out the outage, is one of those.

The cost is memory, since an aggregator keeps the map of every minute still open. And until the corrections come, the first list for a minute misses its late views.

That leaves two things for the reports: the views that missed the live lists, and a batch that a phone sends twice.

## Step 11: Make yesterday exact {#recount}

The live day missed Asha's view, which came too late. And at 10:20, her phone sent its batch, lost the reply, and sent it again. So the files hold her views twice.

> Think first: The live day missed views more than {{lateness_min}} late, and a resent batch sits twice in the files. How do we get yesterday exact?

Saving the live day at midnight won't do. It misses those views, and it's only within 1%. Making the live lists exact would bring back the cost that step 7 gave up, and still miss them.

Instead, the midnight job becomes a recount. It waits until {{recount_cutoff}} after midnight, so late views have time to arrive. Then it reads the day's files, counts each view in the minute it happened, and keeps one copy of each view id. The app gives every view an id when it happens, and a resent view keeps its id.

```sql
-- at 6:00, yesterday's exact top 100
SELECT video, COUNT(DISTINCT view_id) AS views
FROM view_files
WHERE day = :yesterday   -- midnight to midnight UTC, by when each view happened
GROUP BY video
ORDER BY views DESC
LIMIT 100;
```

It's the query from step 1, now over files, by event time, with each view counted once. A batch job such as Spark runs it across many workers.

{{figure: two-days@recount}}

So there are two paths. The live path is fast and nearly right, and the recount is slow and exact. A fast path that's nearly right, beside a slow one that is exact, is a **lambda architecture**.

{{figure: lateness@recount}}

Asha's view now counts in yesterday's exact list, once. A resent view that reaches the live lists still counts twice there, but resends are rare, well inside our 1%. The cost is time: the exact day comes in the morning, not at midnight. And "exact" means exact over the views that arrived by then.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one view on a normal day, end to end.

{{figure: flow-view}}

1. A phone stamps a view of Bluefin with the time and an id, and sends it to an ingest server.
2. The ingest server fixes the time by the phone's clock, and writes the view to the files for the day it happened.
3. It adds the view to this second's sum for Bluefin and 10:05, the minute it happened.
4. At the end of the second, it sends that sum to Bluefin's partition of the log, and answers the phone.
5. Bluefin's aggregator adds the sum to its map for 10:05.

The second is a minute closing, then a page load.

{{figure: flow-close}}

1. Each aggregator waits {{grace_s}} after 10:05 ends, then closes it.
2. It folds the minute into a sketch, adds it to the hour's and the day's sums, and takes out the minutes that leave.
3. It keeps the names of the minute's top {{candidates}}.
4. For each window, it asks that window's sum about the names on its lists. It keeps the best 100, and sends them to the ranker.
5. The ranker merges the aggregators' lists for each window, and writes the answers to the cache.
6. A page load reads the hour's list from the cache.

Each morning, the recount reads yesterday's files and saves the day's exact top 100. Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: counting across machines, sliding windows, and the sketch. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the windows, how fresh, how exact, whose midnight |
| 5 | Steps 1 to 3: one table, a saved day, a cached ranking |
| 15 | Steps 4 to 6: counting in memory, split by video, sliding windows |
| 15 | Steps 7 to 9: the sketch, the names, the viral video |
| 5 | Steps 10 and 11: late views and the recount |

Don't open with arithmetic. Give the two sizes from the scope, then do each sum when it decides something. Here, that's the views against one database, the day's memory, and the sketch's error.

Expect a push on one of these. Each is answered under Go deeper.

- How big is the sketch, and how wrong can it be?
- Why can't the minute lists miss a top video?
- When is a minute done, if one ingest server goes quiet?
- An aggregator restarts mid-minute. What's lost?
- How do you add an aggregator?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each number break it. Each fix lives somewhere on the final map.

1. One table answered any window, and a midnight job saved each day.
2. Page loads: rank once a minute, into a cache.
3. Millions of views a second: count in memory, behind a log.
4. Top lists that can't be merged: split the views by video.
5. Windows that slide: add each new minute, and take out the old.
6. Too much to hold: a sketch per minute, plus each minute's top names.
7. A viral video: add up each second at the ingest servers.
8. Late and repeated views: event time, a short wait, corrections, and an exact recount.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Sizing the sketch {#sizing}

A sketch's width is how many cells each row has, and its depth is how many rows it has. The width sets its error, and the depth sets how sure you can be.

Each row has {{cms_width}}. On an average aggregator, {{shard_day_views}} a day spread over a row's cells. So a video's cell holds, on average, the aggregator's views divided by the width, besides its own.

Other videos' views in a video's cell are more than twice that average at most half the time. So in one row, a video's extra stays under about {{cms_bound}} at least half the time.

Each of the {{cms_depth}} has its own hash, so the rows miss on their own. So the chance that all of them are over is at most a half for each row, multiplied together: {{cms_fail}}. That's where "fewer than one in a hundred" comes from.

Against the last video on the list, with {{kth_count}} a day, that extra is {{cms_bound_share}}. The typical extra is much smaller, since the smallest of a video's cells is usually far below the bound.

A viral video on the same aggregator barely changes this. Its views sit in one cell a row, and another video almost never shares that cell in every row.

A minute's cells can be small: a cell of {{cell_bytes}} holds up to {{cell_limit}}. The day's sums can't use cells that small.

At {{viral_rate}}, Bluefin would fill a cell that size in {{wrap_hours}}, and its count would wrap back to zero.

So the sums use cells of {{sum_cell_bytes}}, which never fill.

{{figure: sketch-error}}

Check the sketch every morning. Compare the live day's top 100, as it stood at midnight, with the recount's. The gap is the sketch's error, plus the views that came too late or twice. It's measured rather than assumed, and it tells you when to widen the sketch.

### Why the minute lists never miss a top video {#no-miss}

Step 8 gave the short version. Here it is in full.

Take a video on one aggregator, in a minute where it isn't in the top {{candidates}}. Each of those top videos had at least as many views as it did. Together, they had at most all of the aggregator's views that minute. So our video had at most a two-thousandth of them.

Now suppose the video is on no minute's list all day. Then that holds in every minute, so it gets at most a two-thousandth of the aggregator's day: {{missed_max}}.

The last video on the day's list gets {{kth_count}}. So a video on no minute's list can't make it.

The same argument covers the hour, with the hour's views in place of the day's. It holds for any window, as long as the names come from every minute in it.

### When is a minute done? {#minute-done}

Step 10 closes a minute {{grace_s}} after it ends. That assumes every ingest server is still sending. If one goes quiet, its views for that minute may still be on the way.

So once a second, each ingest server puts a **watermark** in every partition. It's a mark that says every view it received before that time has been sent. An aggregator closes 10:05 once every ingest server's mark is past the end of it. A view a phone held longer is late, and step 10's corrections take it.

A quiet ingest server would hold every minute open. So an aggregator stops waiting for a server whose marks have stopped for a few seconds. If that server's views come later, they count as corrections.

{{figure: watermark}}

Phone clocks are the other risk. The ingest server fixes them by the send stamp, as in step 10. A view stamped more than a day ago, or in the future, can't be fixed, so it's dropped.

### An aggregator restarts mid-minute {#restart}

An aggregator keeps everything in memory, so a restart loses it all. To recover, it saves a **checkpoint** after each minute closes. A checkpoint holds its open minutes, its sketches, its sums and its name lists, with the place in the log it had reached. The checkpoint goes to object storage, beside the files.

{{figure: restart}}

A restarted aggregator loads its last checkpoint, then reads the log from the place the checkpoint names. Every view after that place is counted once, and none before it is counted again.

Most of the state doesn't change between checkpoints. The ring of sketches is the biggest part, at {{ring_bytes}}, but only its last few minutes change: the newest, and those still taking late views. So each checkpoint writes those minutes, the sums, the open maps and the name lists.

### Adding an aggregator {#add-aggregator}

Views are split by partition, not by aggregator. So give the log more partitions than aggregators, say ten for each, and give each partition its own sketches and name lists. Each partition sees a tenth of its aggregator's views. So its sketches can be a tenth as wide and its name lists a tenth as long, with the same error and memory.

Adding an aggregator then moves some partitions to it. That's **rebalancing**.

A partition moves on a minute boundary. Its old aggregator saves the partition's sketches, its sums, its name lists and its open maps. The new one loads them, and reads on from the same place in the log.

{{figure: add-aggregator}}

Each video still lives on one aggregator, so the merge stays exact.

### Other ways {#other-ways}

**Space-Saving** keeps a fixed list of slots, with names, and holds the biggest items of a stream in one pass. It suits a window that only grows. A sliding window has to forget the minute that leaves, and Space-Saving can't subtract. One summary per minute would work, but then the day means merging 1,440 summaries every minute.

A stream processor such as Flink can run the aggregators. Its built-in sliding windows put each view in every window it belongs to, so build the day from minute pieces there too.

Sampling counts one view in a hundred. For the day, it's close enough near the bottom of the list. For the minute, it leaves too few views per video to rank within 1%.

Trending, meaning fastest rising, compares each video's last hour with its usual hour. The same counts feed it.

A top 100 per country keeps sketches and name lists per country, on the same aggregators. Small countries need small sketches.
