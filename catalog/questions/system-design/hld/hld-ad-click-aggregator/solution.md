## The question {#question}

Advertisers pay for each click on their ads. Build the system that counts those clicks per campaign per hour, so advertisers can watch their counts and get billed. Clicks come in huge numbers, and in bursts during big sales. A click counted twice, or lost, is money charged wrongly.

{{figure: question}}

We'll follow one click the whole way. Mira clicks an ad for Fernway's Spring Sale campaign at 10:59:30. The ad server, the server that shows the ad and takes the click, accepts it and sends it on to be counted. The message arrives, but the answer back is lost, as {{fig:resend}} shows.

{{figure: resend@reply-lost}}

Here's the problem to keep in mind. The ad server never heard back. Did Mira's click count, and should it send the click again?

Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as one click? | A click the ad server accepted. A browser request that never reached the ad server isn't counted. Spotting fake clicks is another team's job. |
| Which time decides the hour? | When the ad server accepted the click, in UTC, the one world clock. |
| How late can a click arrive? | An hour's clicks can come in for two days after the hour ends. Later than that, a click needs a reviewed adjustment. |
| When is an hour's count final? | Once those two days have passed. A bill that's been sent never changes. |
| How fresh must the dashboard be? | Within a minute is fine. The dashboard may lag; the bill may not be wrong. |
| Where does it run? | Counting runs in one region, a group of data centers in one area. Ad servers sit in many places, near people. Losing one machine must never lose an accepted click. |

So we need hourly counts per campaign, with each click in the hour it happened. Bills must be exact: every accepted click counts once. And dashboards must never slow the counting.

The ad servers accept {{clicks_day}}, and {{peak_clicks}} at the peak of a sale. One campaign can take {{hot_campaign_clicks}} of that.

We're not building fraud checks, counting in several regions, or counting ad views and sales.

## The numbers that matter {#numbers}

Five numbers shape this design. Each one comes back in the step it decides.

| Number | What it decides |
|---|---|
| {{peak_clicks}} at peak | Far more than one database writes, so clicks wait in line before they're counted. |
| {{seen_per_worker}} of ids for clicks already counted, on each counting server | Far more than a server's memory, so the ids live on its disk. |
| {{late_hours}} for late clicks | How long an hour stays open, so when a bill can go out. |
| {{hot_campaign_clicks}} for one campaign | More than one server counts, so a campaign is split. |
| {{dashboard_scan}} read by dashboards | Work the count databases would do beside their writes, so a store built for sums earns its cost. |

## Step 1: Count each campaign's clicks by the hour {#count-row}

Advertisers want clicks per campaign per hour. Bills come from the same counts. Start with the simplest design that does both.

> Think first: What's the simplest way to show Fernway its clicks per campaign per hour?

Keep a table with one row per campaign per hour. When the ad server accepts a click, it adds one to that row. Mira's click at 10:59:30 adds one to Spring Sale's row for 10:00.

```sql
-- Mira's click on Spring Sale at 10:59:30
INSERT INTO clicks (campaign, hour, n) VALUES ('Spring Sale', '10:00', 1)
ON CONFLICT (campaign, hour) DO UPDATE SET n = clicks.n + 1;
```

The statement makes the row if it's new, and otherwise adds one to it. The add happens inside the database, so two clicks at the same moment can't both read 3 and both write 4. A read, then a separate write, would lose one of them.

{{figure: count-table}}

Fernway's dashboard reads its rows. A bill adds up a month of an advertiser's rows, from March 1 (in) to April 1 (out).

A count kept ready per group, like this, is a **rollup**. We could instead save every click, and count when the dashboard opens. That works, at a cost: every load counts a day of clicks again, where a rollup reads one row per hour.

Take Spring Sale's hour from 10:00 (in) to 11:00 (out). Four clicks come, called K1, K2, K3 and Mira's, the last at 10:59:30. The row reads 4, and so does the bill.

That's fine for a small ad network. But every click is now a database write, and the ad server waits for it before it sends Mira on to Fernway's site.

## Step 2: Take a sale's burst of clicks {#log}

A big sale brings {{peak_clicks}}. One database takes about {{db_writes}}.

> Think first: At peak we get {{peak_clicks}}, and one database writes about {{db_writes}}. What now?

{{fig:burst}} draws the two to scale. No single database comes near.

{{figure: burst}}

Here are three ways out.

| Option | Verdict |
|---|---|
| Split the count table over {{db_split}} | Works at a cost: every click still waits on a database write, so a slow database in a sale slows the ads |
| Add up in the ad server's memory, and write every second | Breaks: an ad server that stops loses clicks it had already accepted |
| Put the clicks in a line, and count behind it | Our pick |

The ad server sends each click to a collector, a server whose only job is to take clicks in. The collector appends it to a **log**, such as Kafka. A log is a list of messages that only grows. Each reader works through it at its own pace, and can go back and read it again.

An append is fast and cheap, so the log takes a burst that no database would. The ad server now waits only for the append.

The log is cut into partitions, slices that one reader works through in order. A click's campaign picks its partition. So every Spring Sale click lands in the same partition, and one counting server holds Spring Sale's whole count. We make many more partitions than readers, so each reader takes several.

Those counting servers are the workers. Each reads its partitions and adds up counts per campaign and hour, in memory. Every {{flush_s}}, it adds each batch, the clicks since its last write, to its row, as "add 7". Then it saves its place in the log: how far it has read.

One worker takes about {{worker_rate}}. We run each at half that, so a burst has room, and the peak needs {{workers}}.

The count table now takes a write per row that changed, not per click. In a busy {{flush_s}}, about {{busy_campaigns}} get a click, so the table takes {{row_writes}}.

We run its databases at half too, and split it over {{count_dbs}} by campaign. No click waits on them.

The price is a delay: counts run seconds behind the clicks.

A worse gap hides here. A worker can stop between adding a batch and saving its place. Another worker then takes over, starts from the saved place, and adds that batch twice. Saving the place first would lose the batch instead; step 4 comes back to this.

There's a nearer problem, though. The ad server sends Mira's click to a collector, and the answer can be lost.

## Step 3: Send a click again without counting it twice {#click-id}

This is the problem from the start. Mira's click reached the log, but the collector's answer was lost. The ad server can't tell "never arrived" from "arrived, answer lost".

> Think first: The reply to Mira's click never came. Should the ad server send it again?

It must. If the click never arrived and we don't send it, Fernway is never billed for it. But if it did arrive, sending it again puts it in the log twice.

| Option | Verdict |
|---|---|
| Don't send again | Breaks: a click that never arrived is never billed |
| The collector gives each click an id | Breaks: the two copies of Mira's click get two ids, and both count |
| The ad server gives the id, sends until confirmed, and the worker drops repeats | Our pick |

So the id has to exist before the first send. When the ad server accepts Mira's click, it gives the click an id. It saves the click in its outbox: a list of clicks not yet confirmed.

The outbox lives on the ad server's disk, with a copy on a second machine nearby. A click counts as accepted only once both hold it. So losing one machine never loses an accepted click.

If the second machine is down, the ad server pairs with another before it accepts more clicks. If the ad server dies, the second machine sends its clicks.

Mira's redirect to Fernway's site waits about a millisecond for that copy. It no longer waits for the append: the outbox sends in the background.

{{figure: outbox}}

The ad server sends the click, and sends it again with the same id until the collector says yes. The collector says yes only once the log holds the click on three machines. So no accepted click is ever lost. But the log can hold one twice, as {{fig:resend}} shows.

{{figure: resend@same-id}}

The repeat is caught where the count is kept. Both copies of Mira's click have the same campaign, so they land in the same partition and reach the same worker. The worker keeps the ids it has seen. The first copy counts; the second finds its id and changes nothing.

An id like this, kept on every resend so a repeat can be spotted, is an **idempotency key**. It has to come from the ad server. Only the ad server knows the two sends are one click.

How long must a worker keep ids? A copy can arrive up to {{late_hours}} after its hour, so ids are kept {{seen_days}}.

That many days of clicks, at {{id_bytes}} an id, is {{seen_bytes}}. Split over the workers, it's {{seen_per_worker}} on each.

A worker has {{worker_memory}} of memory, so the ids live on its disk. They go in a key-value store such as RocksDB, which finds a value by its key, here the click id.

{{figure: worker-store@click-id}}

Three shortcuts fail. Ids in memory don't fit, and a restart forgets them. A shared id store costs a network call per click. A Bloom filter, a small structure that can wrongly say "seen", would on its own drop clicks Fernway owes for.

Our bill for this is a disk lookup for every click, and a millisecond on each redirect. One gap is left. A worker now writes three things: the id, the count and its place in the log. They happen at different times.

## Step 4: Survive a worker that stops mid-count {#one-write}

Say Spring Sale's worker adds Mira's click to the count, and writes the count out. Then it stops, before it saves her id and its place. Its replacement reads Mira's click again, finds no id, and counts it twice.

{{figure: stops-midway@three-writes}}

> Think first: A worker writes Mira's count, then stops before saving anything else. What does its replacement do?

Any order of the three writes has a gap. Save the id first, and stopping before the count loses Mira's click. Save the count first, and stopping before the id counts it twice.

| Option | Verdict |
|---|---|
| A log that hands each message to a worker only once | Breaks: a worker that stops after counting but before saving its place still reads the click again |
| Save the id first, then the count | Breaks: stopping between them loses Mira's click |
| One transaction for ids, counts and place | Our pick |

So keep all three in one store on the worker, and change them together. The worker's store saves a batch of writes in one transaction: all of it lands, or none does. Each batch holds the new ids, the new open counts and the new place in the log.

{{figure: stops-midway@one-write}}

Now a replacement finds the three agreeing. If Mira's id is saved, so is her count and the place after her click. If not, none of them is.

There's one more loss to plan for. A stopped worker's disk may be gone with it, ids and all.

So the store is copied to object storage, such as S3: cheap storage for big files. At {{seen_per_worker}}, it's too big to copy whole each time. But the store writes its data in files it never changes afterwards.

So every {{checkpoint_s}}, the worker copies only the files that are new since its last copy. Those files, with the place they had reached, are a **checkpoint**.

Each worker has a standby, a spare machine that keeps loading those files as they arrive. When a worker stops, its standby replaces it, with no big load to wait for, and reads the log from the checkpoint's place.

Its ids, counts and place are all from the same moment. So every click after that place counts once, and none before it counts again.

{{figure: worker-store@one-write}}

The count table changes too. A worker now sends each count as a total, with its place in the log as a version, a number that tells newer from older.

It reads like "Spring Sale, 10:00, 1,204, as of place 88,412". The table keeps a total only if its version is newer than the one it has.

So sending a total twice is harmless. And a replacement's older totals never replace the newer ones the stopped worker sent. An "add 3" sent again would add again.

The cost is a spare machine per worker, and time. A standby takes over after up to {{pause_s}}, then replays up to {{checkpoint_s}} of clicks. New clicks keep coming meanwhile.

A worker at half load, taking half what it could, clears that pile as fast as it built up. So it's back up to date within {{lag_min}}, and the dashboard shows how far behind it is. A stopped worker that wakes up late must be kept from writing; Go deeper shows how.

Mira's click is now counted once. But in which hour?

## Step 5: Count each click in the hour it happened {#event-time}

Mira clicked at 10:59:30. Then her ad server lost its link to the collectors, and her click waited in the outbox. It reached the log at 11:20, in the next hour.

{{figure: late-click}}

> Think first: Mira clicked at 10:59:30, and her click reached us at 11:20. Which hour should it count in?

It should count in 10:00, the hour it happened. Counted by arrival, Spring Sale's 10:00 reads 3 and its 11:00 reads 1, though nobody clicked at 11:00.

Worse, a click late on the last day of a month would land on next month's bill.

So the ad server stamps the time it accepted the click. Every resend carries the same stamp, and the worker counts the click in the stamp's hour. When a click happened, rather than when it arrived, is its **event time**.

The worker's own clock won't do. A replacement replaying clicks would put them all in the replay's hour.

The collector adds its own arrival time, and checks the stamp. An ad server with a wrong clock could stamp a click in the future. So a click stamped more than {{clock_skew_min}} after its arrival is set aside.

The collector appends such a click to a separate review log, then says yes. It never reaches a count.

Mira's click now counts in the hour she clicked. Spring Sale's 10:00 reads 4 again, and its 11:00 is empty.

A click for any of the last {{late_hours}} may still come. So a worker keeps an open count, one for an hour that still takes clicks, for each of those hours. It adds a late click to the right one.

{{figure: hour-bands@event-time}}

What we pay is more open counts on every worker. And an hour's number can change for two days. The dashboard shows such an hour as still counting. But a bill can't wait on a number that keeps changing.

## Step 6: Close an hour before billing it {#seal-hour}

A bill, once sent, never changes. But a click for 10:00 may arrive until two days after the hour ends.

> Think first: A click for 10:00 can come for two days, and a sent bill can't change. When does 10:00 stop changing?

| Option | Verdict |
|---|---|
| Close when the clock reaches 11:00 | Breaks: Mira's click arrives at 11:20 and is lost |
| Each worker closes when its own clock passes the deadline | Breaks: a click appended just before the deadline but read just after is left out, and a replay might include it; the total depends on how fast the worker ran |
| A marker in every partition, and seal when all have reported | Our pick |

The hour from 10:00 closes {{late_hours}} after it ends. Clocks on many workers would disagree about that moment.

So only one clock picks the moment: the close job's. At the deadline, the job appends a close marker for the hour to every partition. From then on, the marker's place in each partition decides, not any clock.

{{figure: close-marker@markers}}

A click for 10:00 before the marker counts. One after it doesn't. A click that arrives right at the deadline is on the bill if the collector appended it before the marker.

Each worker reads its partitions in order. When it reaches the marker, it freezes its 10:00 counts, and reports them to the close job. A marker like this, saying that no more clicks for an hour will count, is a **watermark**.

When every partition has reported, the close job writes each campaign's 10:00 total once, as sealed. The bill reads only sealed totals.

The close job saves its progress as it goes. A job that stops and restarts may append a second marker to a partition. Only the first marker for an hour in each partition counts; later ones are ignored.

If one partition stalls, the whole hour waits. We never close around it, since its clicks would be missing from a total that can't change.

{{figure: close-marker@stalled}}

A click for 10:00 that arrives after the marker goes to review. A fix becomes a separate adjustment on a later bill, never an edit to a sent one. A resend of a click already counted finds its id and changes nothing, since ids are kept {{seen_days}}.

{{figure: hour-bands@seal-hour}}

The trade: Fernway's bill for 10:00 waits two days. The dashboard has the number long before, marked as still counting.

There's still one problem from step 2. Every Spring Sale click goes to one partition, and one worker.

## Step 7: Survive one campaign's big sale {#hot-campaign}

On sale day, Spring Sale becomes the biggest campaign there is. It gets {{hot_campaign_clicks}}, and every one goes to one partition and one worker.

> Think first: Spring Sale gets {{hot_campaign_clicks}}, and one worker handles about {{worker_rate}}. What do we do?

That's {{hot_over}} what one worker takes, as {{fig:hot-load}} shows. Spring Sale is a **hot key**: one key, here a campaign, that sends its machine more than it can take.

{{figure: hot-load}}

| Option | Verdict |
|---|---|
| Add workers | Breaks: one partition is read by one worker, so Spring Sale still lands on one |
| Spread each click to a random partition | Breaks: the two copies of Mira's click reach two workers, and both count it |
| Stripes picked from the click id | Our pick |

So we split Spring Sale into {{stripes}}, slices of its clicks that different workers count. Only campaigns too big for one worker get stripes. They go on a list before the sale, and every ad server gets the list. Every other campaign stays in one piece.

When the ad server makes the id for a Spring Sale click, it also picks a stripe from it. It hashes the id, turning it into a number, and takes that number's remainder by the count of stripes. It saves the stripe in the outbox with the click, so a resend keeps it.

{{figure: stripes}}

Recall that a partition is a slice of the log that one worker reads. Each Spring Sale stripe gets a partition of its own, and those partitions go to different workers. A plain hash might put two on one worker, so we place them on purpose. Spring Sale's clicks now spread over {{stripes}} workers.

Both copies of Mira's click have one id, so they still meet at one worker. Its ids still catch the repeat.

Close markers still go into every partition. Counts are now kept per campaign, stripe and hour. An hour's total is the sum of its stripes' sealed counts.

Is that enough? Each stripe of Spring Sale gets {{stripe_clicks}} at the peak, resends included. A worker holds one Spring Sale stripe, plus its share of every other campaign. That's {{busiest_worker}}, under the {{worker_rate}} it can take.

That share of other campaigns already fills a good part of each worker. So {{min_stripes}} would only just fit. With {{stripes}}, each stripe is a small part of a worker's load, and a bigger sale still fits.

Rows are the cost. Spring Sale now has up to {{stripes}} rows an hour instead of one, and readers have to add them up. Only a few listed campaigns are split, so the count table's {{row_writes}} barely move.

## Step 8: Show advertisers their counts {#dashboards}

Fernway opens a dashboard of its {{dashboard_campaigns}} for the last day. Each has a row an hour, and Spring Sale has one per stripe. So one load adds up to {{dashboard_rows}}.

> Think first: Fernway opens a dashboard of all its campaigns for the last day. Where does that read come from?

Across all advertisers, dashboards load {{dashboard_qps}}. That's {{dashboard_scan}} to add up.

One database adds up about {{db_scan}}, so that's the work of {{dashboard_dbs}}. Our {{count_dbs}} could share it beside their writes, so nothing forces a change here. This step is a trade.

A view of last month reads a month of hours, though. And a burst of loads would compete with the workers' writes.

| Option | Verdict |
|---|---|
| Read the workers' own stores | Breaks: a busy dashboard competes with counting on the same machines |
| More copies of the count databases | Works at a cost: every copy still takes every write, and adds up row by row |
| A separate read store | Our pick, as a trade |

So workers send their totals to a read store built for adding up, and it replaces the count databases. A **column store** keeps the values of each column together on disk. A sum of clicks reads only the clicks, so it adds up millions of rows a second. ClickHouse is one.

A column store can't cheaply refuse an older write, as step 4's table did. So it keeps every total as a row with its version. A reader takes the newest version of each row before adding, and old versions are merged away later.

Dashboards read only there, never the workers' stores. Counting never waits on a dashboard.

The read store holds two tables. One holds open counts by stripe, from the workers. The other holds the close job's sealed totals, one row per campaign and hour.

A reader must never add an hour's sealed total to its stripes. So the store keeps one "sealed up to" hour. For each hour up to it, a reader takes the sealed row. For each hour after it, the reader adds the stripes.

{{figure: dashboard-rows}}

The last day is still open, so a view of it always reads stripes. A view of last month reads one sealed row per hour for almost all of it.

Each row says whether it's still counting or sealed. The dashboard shows which, and how far behind the workers it is.

We give up a few seconds of freshness, and run a new kind of store. In return, dashboards never slow the writes, and even a month loads quickly.

The bill is a different matter. A sealed total is only as right as the workers. One bug, and Fernway pays for the wrong count.

## Step 9: Check each bill against the kept clicks {#recount}

A bill is money. A bug in a worker, or a lost store copy, and Fernway pays for the wrong count. Nothing so far would catch it.

> Think first: The close job sealed Spring Sale's 10:00 total. How do we know it's right before Fernway pays it?

Count the hour a second way, from the clicks themselves, and compare.

A copier reads the log beside the workers, and writes every click to files in object storage. It files each click under the hour of its stamp, with its partition and its place there.

Before a sealed hour goes on a bill, a batch job checks that the copier has passed every marker for that hour. Then it recounts the hour from its files. It keeps the clicks that came before the first marker in their partition, and the first copy of each id.

```sql
-- Spring Sale's 10:00, recounted after it seals
WITH m AS (
  SELECT partition, MIN(place) AS place FROM close_markers
  WHERE hour = '10:00' GROUP BY partition
)
SELECT f.campaign, COUNT(DISTINCT f.click_id) AS clicks
FROM click_files f
JOIN m ON m.partition = f.partition
WHERE f.hour = '10:00' AND f.place < m.place
GROUP BY f.campaign;
```

{{figure: recount-check}}

The same total, and the bill goes out. A different total, and the bill waits while a person looks. A fix is a new revision of the hour, never an edit to a sent bill. Counting twice, by two ways, and comparing before money moves is **reconciliation**.

Why not recount from the workers' stores? They're the thing being checked. The files come straight from the log, through code that only copies.

The files start at the log, so one more check covers the hop before it. Each ad server reports how many clicks it accepted each hour. The batch job compares that with the distinct ids in the files. A click that never reached the log holds the bill too.

The files are kept {{raw_days}}, so a disputed bill can be recounted. That costs {{raw_bytes}}, in cheap storage. The recount also reads every click a second time, a few hours after each hour seals.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one click on a normal day, end to end.

{{figure: flow-click}}

1. Mira clicks Fernway's Spring Sale ad at 10:59:30. The ad server gives the click an id and a stripe, stamps the time, and saves it in its outbox, on two machines.
2. It sends the click to a collector.
3. The collector checks the stamp, adds its arrival time, and appends the click to Spring Sale's partition for that stripe.
4. Once three machines hold it, the collector says yes, and the ad server drops the click from its outbox.
5. The stripe's worker finds the id is new. In one transaction it saves the id, adds one to the stripe's 10:00 count, and saves its place.
6. Every few seconds, the worker sends its open counts, as versioned totals, to the read store. Fernway's dashboard shows 10:00 as still counting.
7. The copier writes the click to the files for 10:00.

The second is an hour closing, then a bill.

{{figure: flow-bill}}

1. {{late_hours}} after 11:00, the close job appends a close marker for 10:00 to every partition.
2. Each worker reads the marker, freezes its 10:00 counts and reports them.
3. When every partition has reported, the close job writes each campaign's 10:00 total once, sealed.
4. The recount reads 10:00's files, keeps the first copy of each id, and compares.
5. The totals match, so Fernway's bill takes Spring Sale's sealed total.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: resends and repeats, a worker that stops, and when an hour is final. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a click is, whose time, how late, when final |
| 5 | Steps 1 and 2: the count table, then a log in front of it |
| 15 | Steps 3 and 4: ids from the ad server, and one transaction on the worker |
| 10 | Steps 5 and 6: the click's own time, and sealing an hour |
| 10 | Steps 7 to 9: stripes, the read store and the recount |

Don't open with arithmetic. Give the peak, then do each sum where it decides something. Here, that's the peak against one database, the ids a worker keeps against its memory, and the hot campaign against one worker.

Expect a push on one of these. Each is answered under Go deeper.

- A worker you replaced wakes up and writes. What stops it?
- A sale is bigger than you planned for. What gives?
- A click arrives after its hour is sealed. What happens to the bill?
- Why not a Bloom filter for the seen ids?
- How would this run in several regions?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Mira's click, and let each hop break once. Each fix lives somewhere on the final map.

1. A row per campaign per hour answers the dashboard and the bill.
2. A sale's burst: a log in front, and workers that count behind it.
3. A lost answer: the ad server's id, an outbox, and repeats dropped by id.
4. A worker that stops: ids, counts and place in one transaction, copied out, with versioned totals.
5. A late click: the ad server's stamp decides the hour.
6. A fixed bill: the close job marks the end of each hour in every partition, then seals it.
7. A hot campaign: stripes picked from the click id.
8. Busy dashboards: a column store of their own.
9. A wrong total: a recount from the files before money moves.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A worker that wakes up after it was replaced {#old-worker}

A worker can freeze, not stop: a long pause, or a cut network link. Its replacement starts and counts. Then the old one wakes up, still sure it owns its partitions, and sends totals.

Each time a worker takes over a partition, it gets an owner number one higher than the last. Every total it sends carries that number, ahead of its place. The close job refuses a report whose owner number is lower than one it has seen. The read store can't refuse a row, so a reader takes the highest owner number, then the highest place, for each row.

So late totals from the old worker are skipped, and the close job's refusal tells it it was replaced. Its copies to object storage carry the number too, and a takeover loads only the newest owner's files.

{{figure: old-worker}}

An owner number like this is a **fencing token**. The log does the same for its own readers: a reader that lost its partition can't save a place for it.

### When counting falls behind {#falling-behind}

Step 4 worked out a worker at half load. The busiest worker, with a Spring Sale stripe, takes {{busiest_worker}}.

After a stop, its standby waits up to {{pause_s}}, then replays up to {{checkpoint_s}} of clicks. It catches up only with the room it has left over, so it's current within {{hot_lag_min}}. Its counts on the dashboard hold still meanwhile, and say how old they are.

A sale bigger than the plan is harder.

Say the log can't take appends fast enough. Then a collector would pile up clicks it can't append. So it says "try later" instead of yes. The ad server keeps the click in its outbox, and sends it again a little later.

{{figure: try-later}}

A busy part telling the one before it to slow down, instead of dropping work, is **backpressure**. Mira still reaches Fernway's site, since her redirect never waits on the collector.

The dashboard lags, and says so. Bills stay right, since every accepted click is in an outbox until the log holds it.

For the next sale, we add workers. We made many more partitions than workers at the start, so a new worker takes whole partitions, each with its store.

Adding partitions is riskier: a resend could reach a worker without its id. So the count of partitions, or a campaign's stripes, changes only from a later stamp hour. Every copy of a click then goes where its first copy went.

### A click after its hour is sealed {#after-seal}

An ad server cut off for more than two days sends its clicks late. A click for a sealed hour finds the marker already passed. The worker doesn't count it. It goes to a review queue, with its id, stamp and arrival time.

Review first looks the id up in the click files. The click may be a resend of one already billed, whose id has since expired from the worker. If it's new and real, it becomes an adjustment: a separate line on Fernway's next bill, "three clicks from March 2 at 10:00". The sent bill never changes.

A click found fake after its bill went out works the same way, as a credit on the next bill. The fraud team flags it by id; we never edit a sealed hour.

### How long to keep ids and clicks {#keep-and-expire}

Ids are kept {{seen_days}}, a day more than the late window. A resend for an open hour always finds its id. One that comes later finds its hour sealed, and goes to review, which checks the files. Files are kept {{raw_days}}, far longer, because a bill can be disputed long after.

An id window under two days saves disk. But a resend could then reach an open hour after its id expired, and count twice. A Bloom filter alone saves more, but its false "seen" loses a new click. Either way Fernway's bill is wrong, so we pay for the disk.

A filter in front of the disk store is safe, though. Its "not seen" is always true, so the worker skips the disk read. Its "seen" gets checked on disk.

While a bill is disputed, its hour's files are held past their {{raw_days}}. If a recount finds a file missing, the bill waits; the recount never guesses.

### Where exact starts {#trust}

Exact begins at the ad server. A browser request that never reached it left no record, so nobody can count it. Clicks the ad server accepted are the ones we promise.

Mira might click twice in a second. Those are two accepted clicks, with two ids. Whether both are billable is a rule for the fraud team, applied before the ad server accepts.

Someone might also copy a click link and replay it. So the ad server signs each link with a time, and refuses an old or used one.

Ad server clocks are watched. Each collector compares stamps with its own arrival time, and alerts when one ad server drifts, well before its clicks hit the {{clock_skew_min}} limit.

### Counting in several regions {#regions}

With counting in several regions, each region runs this whole design for the clicks its ad servers send. Ids come from the ad server, so they're unique everywhere. Each region seals its own hours, and checks them against its own files.

An ad server sends to one region, unless that region is lost; then its outbox sends to another. A click sent to both is counted in both, since each region keeps its own ids. So the bill comes from a recount over every region's files that keeps one copy of each id. Until then, live totals summed over regions can count such a click twice.

### Minutes, ads and time zones {#breakdowns}

Counts per ad, or per minute, come from the same workers. Each just keeps more open rows: a row per ad, or per minute, beside the row per campaign. Minutes cost the most, sixty times the rows, so keep them for the last day only.

An advertiser in another time zone wants its own midnight. Their day is 24 UTC hours, added up. A zone off by half an hour needs half-hour counts, so some ad networks keep those too.

### Other ways {#other-ways}

A stream processor, such as Flink, can run the workers. Its **exactly-once processing** saves its state and its place in the log together, as step 4 does. It still needs the ad server's ids, since it can't tell a resent click from a new one.

Some designs split the work in two. First, one set of workers drops repeats by id, and writes clean clicks to a second log. Then other workers count them. It's simpler to reason about, but adds a log and a hop.

Billing from a batch job alone is exact too. But advertisers want counts within a minute, so we'd run the live path anyway. The recount gives us both.
