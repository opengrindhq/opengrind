## The question {#question}

Every service at a company reports numbers, such as requests served, errors, and how long each request took. A monitoring system collects those numbers, keeps them over time and draws them on dashboards. When something looks wrong, it pages the engineer on call: it rings their phone. Design it, for millions of numbers a second.

{{figure: question}}

We'll follow one company the whole way. Kestrel is an online shop. Its checkout service runs on 40 hosts, the machines that each run a copy of it. One of them is called Wren.

Noor is on call for checkout. At 14:00 on a Tuesday, a bad deploy makes checkout fail about one request in ten. We'll follow checkout's error count from Wren to Noor's phone.

Here's one problem to keep in mind. The monitor watches every service, its own parts included. Say the network fault that breaks checkout also cuts the monitor off from its own recent data.

Then no rule about checkout can run, and neither can a rule about the monitor's health. So who finds out? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much is measured? | About {{targets}}, each showing about {{series_per_target}}. Each number with its own set of labels, such as route and status, is one series. |
| How fresh, and how far back? | A new value every {{beat_s}}. Full detail for the last couple of weeks, coarser for a year or more. |
| What does a page promise? | A real problem pages its team within a few minutes. One problem pages once, not once per host. A short blip pages nobody. |
| Do teams write their own metrics, labels and rules? | Yes, about {{rules}} today. Some will add labels they shouldn't. |
| What if a host stops sending? | People need to know. A host that has lost its network must not look healthy. |
| And if the monitoring system itself fails? | Someone must still find out within a few minutes. That's for you to design. |
| Logs and traces too? | No, they're other systems. This one keeps numbers over time, and the alerts on them. |

So we build two halves. One keeps every service's numbers and draws a week-long panel in about a second. The other pages the right person, even when parts of the monitor fail.

Logs, traces and several regions are out. So is who answers a page: a paging service, a company that rings phones and keeps on-call schedules, owns that.

## Step 1: Collect the numbers and check the rules {#start-simple}

Every service's numbers must be kept over time. And a rule such as "checkout's errors above 2% on any host" must page someone.

> Think first: What's the least we could build that keeps the numbers and pages someone?

Each host sends its numbers every {{beat_s}} to a collector, a small service that takes them in. The collector writes one row per number into a database. A row holds the metric, which is the number's name, such as requests. It also holds the labels, tags such as service and host, then the time and the value.

```sql
-- Wren's checkout requests that failed, as of 13:50:00
INSERT INTO samples (metric, labels, time, value)
VALUES ('requests', 'service=checkout,host=Wren,status=error', '13:50:00', 3);
```

Most of these numbers are counters: a number that only goes up, such as requests served since the host started. To know the last minute, a query takes how much each counter grew.

{{figure: sample-rows}}

{{fig:sample-rows}} shows four rows from Wren. Two of them share every label: checkout, Wren, status ok. Rows like these are one **time series**: one metric with one set of label values, and its values over time. Each row is a sample, one value at one moment.

A job runs every minute. For each rule, it queries the last minute for each host. When the rule is true, it calls the paging service.

```sql
-- every minute: hosts where more than 2% of checkout's requests failed
SELECT host
FROM request_growth           -- how much each counter grew in the last minute
WHERE service = 'checkout'
GROUP BY host
HAVING SUM(CASE WHEN status = 'error' THEN grew ELSE 0 END) > 0.02 * SUM(grew);
```

Dashboards run the same kind of query over longer ranges, and draw the answers.

We keep rows, not one overwritten value per metric. A rule asks how much a counter grew in the last minute, and a panel draws a week, so both need history.

This works for a few services. Each sample costs a row, plus its index entries, the lookup lists a database keeps to find rows fast. And it trusts every host to speak up when something is wrong.

## Step 2: Notice a host that goes quiet {#silent-host}

That trust fails the first time a host can't speak. One morning at 11:00, Wren loses its network, and its numbers simply stop arriving. The rule over checkout's errors sees no errors from Wren, so it stays quiet.

> Think first: Wren stops sending at 11:00. Which rule notices, and how?

None does. A dead host and a quiet one send exactly the same thing: nothing. A rule can only page on numbers it has.

{{figure: wren-quiet@pushes}}

So the monitor asks instead of waiting to be told. A pool of scrapers, small servers that fetch numbers, reads the list of hosts from the service registry, the directory of what runs where. Each scraper asks its share of hosts for their numbers every {{beat_s}}. Asking a host for its numbers on that steady beat is a **scrape**.

A host that doesn't answer still gets a sample, in a series called up, set to 0. A host that answers gets up set to 1.

So silence becomes a number, and a rule can page on it: "up has been 0 for two minutes".

{{figure: wren-quiet@asked}}

| Option | Verdict |
|---|---|
| Keep pushing, and alert when a host's numbers stop | Works at a cost: the monitor must still know which hosts should exist, which is the scrapers' list anyway |
| An agent on each host that watches it | Breaks: it dies with its host, and says nothing |
| Scrapers ask every host on a beat | Our pick |

The scrapers write what they get to the same database as before. Across the fleet that's {{scrapes_s}}, a job for a handful of scrapers.

Some work can't be asked. A batch job, a program that runs for a minute and exits, is gone before any scraper comes. So it pushes its numbers to a push gateway, a small service that keeps what each job left, for the scrapers to ask. It also pushes the time it last succeeded, so a rule can page when that gets old.

The cost: the monitor now owns the beat and a list of every host. A dead scraper leaves its hosts unasked for about one beat, until the others take them over. Go deeper covers what their up series show meanwhile.

## Step 3: Take millions of samples a second {#millions-a-second}

Asking works. Now the size: {{targets}} each show {{series_per_target}}.

That's {{series}}, and each gets a sample every {{beat_s}}.

> Think first: We get {{samples_s}}, and a general database writes about {{db_writes}}, with its indexes. Where do the samples go?

{{fig:write-load}} draws the two to scale. No single database comes near.

{{figure: write-load@gap}}

| Option | Verdict |
|---|---|
| A bigger database | Breaks: none comes near {{samples_s}} with an index entry for each sample |
| Split the table over many databases | Works at a cost: every sample still pays for a row and its index entries, across a great many databases |
| Ingesters that keep recent samples in memory, and blocks in object storage | Our pick |

Instead, keep recent samples in memory, spread by series. Scrapers hand their samples to a distributor, a service that decides where each series lives. It hashes each series' name and labels: a fixed formula turns them into a number.

The number picks the ingesters that hold that series. An ingester is a server that takes samples in and keeps the recent ones in memory. Splitting data across machines by a key like this is **sharding**.

Each series goes to three ingesters, one in each zone. A zone is a separate building with its own power and network, so one fire or cut cable takes out one copy.

> Know first: a write counts once two of its three ingesters have it. So one slow or dead ingester never holds a write up, and any one can die without losing a sample.

An ingester holds its series' last two hours in memory. It also writes each sample to a log on disk, so a restart can read the two hours back. Every two hours, it writes a block, one file of those series, to object storage, which keeps big files cheaply for years. A compactor, a background job, merges the three copies of each block into one.

{{figure: recent-hours}}

Queriers, the servers that answer queries, read recent hours from the ingesters and older ones from the blocks. The rule job and the dashboards now ask the queriers. The collector and the database are gone.

One ingester takes {{ingester_samples}}, with room to spare. So one copy of every sample needs {{copy_ingesters}}.

Each zone holds one copy, plus a spare ingester ready for a dead one's series. That's {{zone_ingesters}} a zone, and {{ingesters}} in all.

{{figure: write-load@ingest}}

Then check memory. Each active series costs about {{series_mem}} on its ingester, apart from its samples. That pays for its labels, its place in the index and the buffers that gather its newest samples. So each ingester spends {{mem_per_ingester}} on its series before it holds a single sample.

Memory, not only samples a second, now limits the design. And each sample is still sixteen bytes, a time and a value, with two hours of them in memory.

## Step 4: Keep each sample small {#each-sample}

Those plain samples add up. Two hours of them on one ingester is {{head_plain}}.

Add its series, and that's {{plain_total}} of its {{ingester_mem}}. It fits, but only just, with no room for a busy day.

{{figure: ingester-memory@plain}}

Storage feels it too. One copy of a day as plain pairs is {{raw_day}}. Object storage would hold it, at a price. So packing is a trade, and the question is what it buys.

> Think first: Two samples of one series, fifteen seconds apart, are nearly the same. What could we keep instead of each in full?

Neighbouring samples of one series are alike. They come on a steady beat, and their values change little. So pack each series' samples into chunks, about two hours of one series stored together, and keep only what changed.

{{figure: four-samples@samples}}

{{fig:four-samples}} has four samples of Wren's request counter, from 13:50:00. For the times, the chunk keeps the first one whole, then the first gap, the seconds between two samples, once.

The next gap is the same, so it costs one bit. The last sample came a second late. Its gap differs by one, which costs a few bits. Keeping how each gap differs from the last is called delta-of-delta.

{{figure: four-samples@times}}

The values work much the same way. Each one is XORed with the one before: compared bit by bit, so only the bits that changed are kept. The last value equals the one before, so it costs one bit.

{{figure: four-samples@values}}

A script counted it. After the first sample, the other three take 55 bits, against 384 kept plain. Keeping how each value differs from the one before, instead of the value itself, is **delta encoding**.

Those three cost a little over two bytes each, because a short run still pays for its first gap. Over a whole two-hour chunk, most gaps repeat, so a sample averages about {{sample_bytes}}.

Now the ingester holds {{packed_total}}, with room to spare.

{{figure: ingester-memory@packed}}

Storage gains as well: a day packed is {{day_bytes}}.

Keeping full detail for {{raw_days}} takes {{raw_store}}.

{{figure: day-bytes@each-sample}}

The cost is small. To read one sample, the querier unpacks its chunk from the start, and a chunk holds only two hours. But a panel over a week still reads every sample in it.

## Step 5: Draw a week-long panel in a second {#week-panel}

That week of samples is where reads start to hurt. An engineer opens a week-long panel of latency for checkout and the services it calls. It reads {{dash_series}}, kept as buckets of latency, which we'll meet below.

> Think first: A panel draws {{panel_points}} across a week. Why read every sample?

At full detail, that week is {{week_raw_scan}}. One querier reads it in {{raw_scan_time}}.

Yet the panel draws only {{panel_points}} across its width, one every {{week_step}}. And during an incident, hundreds of engineers open panels like this one.

{{figure: week-reads@full}}

| Option | Verdict |
|---|---|
| Split the week by day across queriers | Works at a cost: each querier still reads a day, {{day_split_time}}, so the panel misses its second; and it takes seven queriers per panel while hundreds of engineers open panels |
| Cache finished panels | Works at a cost: it helps the second open, not the first, and an incident opens many different panels |
| Roll old points up, and read points by the panel's step | Our pick |

So keep fewer points for old data. The compactor rolls each series up: every five minutes of samples become one point. Keeping fewer, coarser points for old data is **downsampling**.

What goes in a five-minute point matters. An average can't be added up, as {{fig:five-minutes}} shows.

{{figure: five-minutes@averaged}}

Two averages over different counts don't combine. A percentile, such as the slowest 1% of requests, doesn't combine at all. So a point keeps sums and counts, which do add up.

{{figure: five-minutes@kept}}

Each point keeps the count, sum, min and max of its samples, and a counter's increase over the five minutes. Latency is kept as a histogram: counts of requests by how long they took. Each count covers one bucket, a range of times. Buckets add up, so a percentile over any range comes from the summed buckets.

A querier now reads the coarsest points that are still no wider than the panel's step. For our week, that's the five-minute points: {{week_rollup_scan}}, in {{rollup_scan_time}}.

{{figure: week-reads@rolled}}

Full detail is kept for {{raw_days}}, and five-minute points for over a year.

The cost: after {{raw_days}}, a question can only be answered five minutes at a time. And on disk, rolled-up points save only {{rollup_saving}} against full detail for the same days.

{{figure: day-bytes@week-panel}}

Kept for a year, the rollups take {{rollup_store}}, far more than the {{raw_store}} of full detail.

So rollups are for reading, and packing is for keeping. Every series still costs memory on the ingesters, and teams add labels freely.

## Step 6: Stop one label from filling memory {#new-label}

Theo, a developer on checkout, is chasing one customer's slow requests. He adds the customer's id as a label to checkout's latency histogram.

> Think first: One label turns {{base_series}} into {{exploded}}. What do the ingesters feel, and who should pay?

A metric's series are every mix of its labels' values. Today checkout's latency has a route, a status, a host and a bucket. With the customer, each mix of customer, route, status and host seen is a new series, times each bucket.

{{figure: customer-label}}

How many series a metric's labels make is its **cardinality**. Here it jumps from {{base_series}} to {{exploded}}.

With their copies, the ingesters would need {{mem_after}}. All of them together have {{fleet_mem}}.

{{figure: memory-fill@label}}

They'd run out of memory and fall over, for every team, during whatever incident comes next.

So each service gets a ceiling, a cap on its active series: {{service_series_limit}}. Each ingester allows a service its share, since the hash spreads a service's series evenly. That keeps the service close to its ceiling. Each ingester also caps its own total, in case many services fill up at once.

Over the ceiling, only new series are refused. Theo's label made every latency series new, so the old ones stop, and new ones are taken up to checkout's ceiling. Checkout's other metrics, requests and errors among them, keep flowing. Latency stays partial until Theo removes the label.

{{figure: memory-fill@ceiling}}

The team is told at once. Up series sit outside the ceiling, so a refusal never hides a dead host. Refusing the whole scrape instead would drop checkout's errors too, and its alerts would go dark.

The cost: one service can take at most {{capped_mem}}. And a service at its ceiling loses its new series until the team raises it, such as a new version's series during a deploy. Go deeper works through that case.

Storage is safe now, so turn to the rules. The minute job from step 1 pages on any blip, a spike that passes on its own.

## Step 7: Page on a problem, not a blip {#short-blip}

The minute job pages the moment the ratio crosses 2%, whether it lasts ten seconds or an hour. Yet a blip should page nobody.

> Think first: Checkout's errors on Wren cross 2% for forty seconds, then drop. Should Noor's phone ring?

No. That's a blip. So a rule must hold, staying true for a set time, before it pages.

Evaluators, the servers that run alert rules, run each rule every {{eval_s}}. Each run reads every host's error ratio over the last minute.

When checkout's ratio on a host first reads above 2%, its alert goes pending. It fires only if every evaluation for {{for_min}} agrees. One evaluation that doesn't agree sends it back to quiet.

An alert that reads true, but hasn't yet held long enough to fire, is in its **pending state**.

{{figure: blip@ratio}}

At 13:20, Wren's errors spike for forty seconds. The last minute holds the spike for a few evaluations, so the alert is pending for those, then quiet. Nobody is paged.

At 14:00 the deploy breaks checkout. The ratio is above 2% at every evaluation from then on.

The alert goes pending at 14:00:30, and fires at 14:05:30.

{{figure: blip@alert}}

A query that fails changes nothing. The alert neither resolves nor starts its hold again, so a real page survives a slow querier. Each evaluator counts its failed queries, and a run of them pages the monitoring team.

There are {{rules}}, too many for one machine. So rules are split into rule groups, such as checkout's, whose rules run together on one beat. The groups are shared out across many evaluators.

Evaluators read recent data through queriers of their own. So during an incident, busy dashboards can't slow the rules. Under strain, dashboards are shed first: their queries are refused or slowed, and the rules keep running.

Averaging the ratio over five minutes instead wouldn't help. A short, huge spike would still push the average over. And a steady breach would wait for the average to catch up.

The price is time. Every page comes at least {{for_min}} after the problem starts.

At worst, three more waits come before the hold. The sample waits up to {{beat_s}} to be taken, then {{ingest_lag_s}} until it can be read, then an evaluation beat.

{{figure: page-wait@short-blip}}

And the rule is written for each host.

## Step 8: Page once for one problem {#forty-hosts}

At 14:05:30, checkout's rule fires on each of its 40 hosts. So Noor gets a page from every one of them, for one bad deploy.

> Think first: One bad deploy fires the same rule on 40 hosts. How many pages should Noor get?

One. The paging service can't do this for us. The 40 alerts have different host labels, so to it they aren't repeats.

One shared id doesn't fix it. Give every alert an id of just the rule and service, and the paging service keeps only the first. Then the page names one host, and that host's resolve closes the page while the rest still fail.

{{figure: forty-pages@alerts}}

| Option | Verdict |
|---|---|
| Write every rule per service, never per host | Works at a cost: Noor loses which hosts are bad |
| Group alerts in a notifier | Our pick |

Put a notifier, a service that turns firing alerts into pages, between the evaluators and the paging service. It groups firing alerts by rule and service.

It waits {{group_wait_s}} for the rest of a group to arrive, then sends one page that lists the 40 hosts. Sending one page for many alerts that share a cause is **alert grouping**.

{{figure: forty-pages@grouped}}

The notifier routes by each alert's team label, so checkout's page goes to checkout's on-call, Noor. It reminds her while the alert fires, and tells her when it resolves. Noor's page goes out at 14:06:00.

Grouping adds another wait. The first page waits {{group_wait_s}} more, so at worst a page comes {{page_delay}} after the problem starts.

{{figure: page-wait@forty-hosts}}

Every page now passes through the notifier. And the evaluator running checkout's rules is one machine.

## Step 9: Keep paging when an evaluator dies {#evaluator-dies}

At 14:04, four minutes into the outage, the evaluator holding checkout's rule group dies. Its hold is {{hold_done_s}} in.

> Think first: The machine running checkout's rules dies at 14:04. When does Noor's page come?

Say a standby, a spare machine kept idle, waits to take over. The running evaluator holds a lease: a lock with an end time, which it keeps renewing. When renewals stop, the standby waits for the lease to run out, at 14:04:30. Then it takes the rule group.

{{figure: hold-restarts@dies}}

But the standby has no record of the hold. It starts the five minutes again, and fires at 14:09:30.

Noor's page comes {{failover_delay}} late, during the very outage.

{{figure: hold-restarts@standby}}

Restarting the evaluator quickly elsewhere has the same flaw: the hold starts from zero. If evaluators saved their holds, the standby could read them back. That's still up to {{standby_delay}} late at worst.

| Option | Verdict |
|---|---|
| A standby that takes over on a lease | Works at a cost: {{failover_delay}} late with no record of holds, up to {{standby_delay}} late if it reads them back |
| Two evaluators always running every rule group, merged by key | Our pick |

The fix: run every rule group on two evaluators at once, at the same moments. Both send their alerts to the notifier.

Each alert has a key, an id made from its rule and its labels. Both copies carry the same labels; an evaluator never adds one of its own, such as its name. So the two copies of checkout's alert on Wren share a key, and the notifier treats them as one. Treating copies of one thing as one, by a key they share, is **deduplication**.

{{figure: two-copies}}

If one evaluator dies at 14:04, the other's hold is already {{hold_done_s}} in. So the page comes on time.

{{figure: page-wait@evaluator-dies}}

We pay twice the rule queries, {{rule_qps}}. And the two can briefly disagree, when one evaluates while the newest sample is still on its way. One firing copy keeps the alert firing, and it resolves only when neither copy has refreshed it for several evaluations.

Every page now passes through one notifier. It can die too.

## Step 10: Keep paging when a notifier dies {#notifier-dies}

The notifier holding checkout's grouped alert dies at 14:05:50, ten seconds before it would send. Nobody pages Noor.

> Think first: Three notifiers get checkout's alert. How does exactly one page reach Noor, even if one notifier dies?

Run three notifiers, one in each zone. Both evaluators send every alert to all three. Now any one can die, and the question is which one sends.

| Option | Verdict |
|---|---|
| Three notifiers that all page | Works at a cost: every page leans on the paging service dropping repeats, and reminders and resolves come three times |
| One leading notifier and a standby | Works at a cost: a page waits for the lease to run out, as with the evaluators |
| Three notifiers taking turns over a shared log | Our pick |

The notifiers keep a shared log of the pages they've sent. Each keeps its own copy on disk, and they tell each other every new entry. A shared record of which pages have gone out is a **notification log**.

They take turns, in a fixed order. The first sends when its group wait ends. Each next one waits {{peer_wait_s}} more, and checks the log first. If the page is there, it stays quiet.

{{figure: notifier-turns@first-dies}}

A notifier sends, waits for the paging service's answer, and only then writes the log. Writing first would lose the page if it died between the two.

Each page carries a key made from its group, the rule and the service, not the host list. The paging service drops a repeat of a key it already has open. A reminder, a changed host list or a resolve goes as an update on that key.

{{figure: notifier-turns@turns}}

So at 14:06:15, the second notifier finds no entry, and sends. A little later, the third finds the entry, and stays quiet. Noor's phone rings once, {{peer_wait_s}} late.

A dead notifier delays a page, then, but never loses it. A notifier can die after sending and before writing the log, or the log can be slow to spread. Then a page goes twice, and the paging service drops the repeat.

The paging service can fail too. A notifier retries each page until the paging service acknowledges it. If sends keep failing, it alerts the monitoring team over a second channel, such as email.

Every part now has a spare. But what if they all fail together? Remember the problem from the start.

## Step 11: Find out when the monitor itself is down {#monitor-down}

Say one network fault breaks checkout. It also cuts the evaluators off from the ingesters. No rule runs, so none fires, not even one about the monitor.

> Think first: The monitor can't run its rules. Who finds out, and how?

An alert about the monitor's own health can't help. The parts that would notice, and page, are the parts that broke. A second monitor watching the first would say what broke, but it needs watching too.

So page on silence, from outside. Add one rule that should always be true: "up samples arrived in the last minute". Its alert fires through the whole path every {{heartbeat_s}}, and each firing is a beat. It needs the scrapers, the ingesters, the evaluators and the notifiers all working.

{{figure: quiet-pager@beat}}

This beat is the exception to step 7. An evaluator sends one only after a query succeeds and returns data. A notifier forwards only fresh ones, never from memory or on a repeat timer. So when the evaluators are cut off, the beats stop.

The notifiers send each beat to a small checker outside our machines and our network. When the beats stop for {{watchdog_detect}}, the checker pages the monitoring team. It uses the paging service and a text message of its own, so it doesn't depend on our paging route. An alert that is always firing, so its silence pages someone, is a **dead man's switch**.

{{figure: quiet-pager@broken}}

A break that stops the whole chain from scrapers to notifiers stops the beat, and that pages. The monitoring team, not Noor, gets this page. It tells them every alert is suspect until the monitor is back, and they tell teams like checkout to watch their own services by hand.

The beat has limits. It proves only that one rule's path works. A stuck rule group, or one scraper still sending up samples through a partial break, keeps it coming; Go deeper catches those. And it skips the paging service, which step 10's retries cover.

That's the problem from the start, answered, and the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one sample on a normal day, end to end.

{{figure: flow-scrape}}

1. A scraper asks Wren for its numbers on its beat, and stamps the samples with the time it asked.
2. It hands them to a distributor, which hashes each series to three ingesters, one in each zone.
3. Each ingester checks checkout's ceiling, writes the sample to its log and memory, and answers. Once two have it, the write is done.
4. Every two hours, each ingester packs its series' chunks into a block in object storage.
5. The compactor merges the three copies into one, and later rolls the block up into five-minute points.

The second is a bad deploy, then Noor's phone.

{{figure: flow-page}}

1. At 14:00, a deploy breaks checkout.
2. Both evaluators read checkout's error ratio above 2% through their own queriers, and the alert goes pending.
3. After {{for_min}} of true evaluations, both send it, with the same key, to all three notifiers.
4. The first notifier groups the hosts, waits {{group_wait_s}} and sends one page. Once the paging service answers, it writes the page to the shared log.
5. The other notifiers find it in the log when their turns come, and stay quiet. Noor's phone rings once.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: memory per series, rollups, and what happens when the alert path loses a part. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much, how fresh, what a page promises, and what if the monitor fails |
| 5 | Steps 1 and 2: rows and a rule job, then asking each host |
| 15 | Steps 3 to 6: ingesters, packing, rollups and the series ceiling |
| 15 | Steps 7 to 10: the hold, grouping, two evaluators and three notifiers |
| 5 | Step 11: the monitor watching itself |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something: samples against one database, memory per ingester, and samples read by one panel.

Expect a push on one of these. Each is answered under Go deeper.

- A scraper dies at peak. What do its hosts look like?
- An ingester dies. Is anything lost?
- How do you roll up a counter that restarts?
- A deploy hits the series ceiling. What do the rules see?
- The two evaluators disagree. What does the notifier do?
- How do the alerts keep working while everything is on fire?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a database and a minute job, and let each number and each failure break it. Each fix lives somewhere on the final map.

1. Rows and a rule job kept the numbers and paged.
2. A quiet host: scrapers ask every host, so silence is a number.
3. Millions of samples a second: ingesters hold recent hours in memory, by series.
4. Memory and storage: samples packed to about a byte or two each.
5. A slow week-long panel: old data kept as five-minute points that add up.
6. One bad label: a ceiling on each service's series.
7. A blip: a hold before an alert fires.
8. Forty pages: a notifier groups them into one.
9. A dead evaluator: two always running, merged by key.
10. A dead notifier: three taking turns over a shared log.
11. A dead monitor: a beat to a checker outside.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A scraper dies at peak {#scraper-lost}

Hosts are shared out among scrapers by a hash of each host's address. When a scraper dies, the others see it gone, and the hash shares its hosts among them.

For about one beat, nobody asks those hosts. Their up series get no new sample, so they don't read 0; they go stale, their newest sample just getting older. So a rule also pages when a host's up series has had no sample for a few beats.

{{figure: scraper-lost}}

A whole service can vanish from the registry, so no scraper asks it at all. Then it has no up series to read 0. A rule that fires when an expected series has no samples at all, an **absent alert**, catches that: "checkout has no up series".

The push gateway keeps each job's last values until new ones replace them, so a job that stops running looks frozen, not gone. That's why the rule on when it last succeeded matters.

### An ingester dies {#ingester-lost}

Every sample sits on three ingesters, and a write counts once two have it. Enough copies agreeing, here two of three, to count a write or a read is a **quorum**. So when one ingester dies, two copies of every sample remain.

A query for recent hours asks every ingester that holds the series, and merges their answers. One answer missing still leaves the others.

A restarted ingester reads its log back into memory before it takes new samples. It misses only the samples sent while it was down, and the blocks fill that gap: the compactor merges three copies, and two of them hold it.

Samples can also arrive late or out of order, such as from a scraper that paused. An ingester takes a sample a little older than its newest for that series, within a short window. Older than that, it's refused, and the scraper's own metrics count the refusals.

### Rolling up correctly {#rollup-math}

A counter restarts at 0 when its host restarts. Summed naively, the increase over that five minutes goes negative. So the rollup mends it: a drop means a restart, and the value after the drop counts as new growth.

Percentiles come from histogram buckets. To find the slowest 1% over a week, add each bucket's counts over the week, then find the bucket that holds the 99th percentile. The answer is only as fine as the buckets. So put the bucket edges near the limits you page on.

Some numbers matter at full detail for years, such as checkout's error ratio. A rule works it out each minute and writes it as its own series, a recorded series. It's one small series, so it's kept at full detail for the year, not rolled up.

### A deploy at the series ceiling {#at-the-ceiling}

Checkout is near its ceiling when a deploy starts new hosts. Each new host is a new set of series, and they're refused. The old hosts drain, and their series stop.

For a while, checkout's rules see fewer hosts than it has. The new ones' up series sit outside the ceiling, so they're watched. But their errors aren't, and a broken deploy could hide.

So give each metric a smaller ceiling of its own, inside the service's. One bad label then fills its own metric, not the service. Series that have stopped still count for a while, so leave room for two versions at once, and page the team when it's near.

### Zooming into an old hour {#zoom}

A panel over an hour from last month asks for points finer than five minutes. Full detail is gone after {{raw_days}}, so the querier shows the rolled-up points, and says so.

{{figure: zoom}}

Rolled up, that hour is a dozen points. At full detail, it was hundreds. For long ranges, the querier also splits the range by day across queriers, and caches each finished day. A finished day never changes, so it stays cached.

The other way round, a year-long panel at five-minute points would still take one querier {{year_rollup_time}}. So the compactor keeps an hourly level too, and long panels read that.

Query limits protect the queriers: a cap on samples read, series touched and time spent. A query over the cap is refused with a message that says why, rather than slowing every other one.

### When the two evaluators disagree {#flicker}

One evaluator runs while the newest sample is still on its way. It misses that sample, and for one evaluation it reads the alert false.

{{figure: flicker}}

The notifier keeps the alert firing while either copy refreshes it. It resolves only when neither has refreshed it for several evaluations. So a blip in one copy never sends Noor a false "resolved".

Each evaluator also writes its alerts' states back as a series. So a restarted evaluator reads where each hold had got to, and a person can graph when each alert fired.

### Keeping alerts working under strain {#under-strain}

During an incident, the alert path must come first.

Rules run on their own queriers, and those read only the ingesters' recent hours. Both pools still read the same ingesters, so the ingesters answer the rules first and limit what dashboards may read. Dashboards are shed first: a panel is refused or slowed while the rules keep running.

The alert path also avoids what it watches. It shouldn't need the company's sign-in service, its main network path or its shared database to send a page.

And a second, small monitor watches the first one's insides, such as how far behind each evaluator runs. It catches a stuck rule group, or a partial break, that the beat can't see.

### Other ways {#other-ways}

An **alert silence** is a rule a person sets to hold back pages, such as during maintenance. It matches alerts by label and ends at a set time, so it can't be forgotten.

**Inhibition** holds back alerts while a bigger alert that explains them fires. When a zone is down, a page for the zone holds back a page for every service in it.

Devices nobody can reach, such as phones and shop tills, can't be asked. They push their numbers to a gateway instead, and a missing device is found by its numbers stopping.

Some teams page on how fast they're using up their error budget, the share of requests they may fail each month. That pages early for a fast burn, and late for a slow one.

Several regions: run one monitor in each region, so a region's monitor survives its region's network. A global view asks every region's queriers, and each region's checker is outside it.
