## The question {#question}

A company buys space for its ad on web pages, and pays a little each time the ad is shown. Each showing is an impression. We'll call it a view.

Browsers tell us about views, from every page that carries our ads. We turn their requests into a report for each hour, and later into a bill. The network loses messages, so a browser that gets no answer sends its request again.

{{figure: question}}

Juniper Bikes runs a campaign called Autumn Ride. {{fig:four-requests}} shows four requests for its ad.

Three come from Lena, who is reading the news on a train, and one from Omar. One of Lena's is a repeat of another, and one is a real second view. How many views does Juniper owe us for, and how could we tell? Steps 2 and 3 answer it.

{{figure: four-requests@requests}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| When has an ad been shown? | When at least half of it has been on screen for a full second. Sending it to the page isn't enough. |
| One person sees the same ad twice. Is that two views? | Yes, if we chose the ad twice. Each time we choose an ad for a place on a page, it can count once at most. |
| Which hour does a view belong to? | The hour we chose the ad, on our clock, in UTC. Browsers' clocks can be wrong. |
| How late can a view come in? | Up to {{accept_hours}} after its hour ends. We don't bill for anything later. |
| How fresh are reports, and when is a bill final? | Reports within five minutes. Bills can wait hours, or a day when something is down. A bill that's been sent never changes. |
| What if part of the system is down? | Keep taking views. Reports may fall behind, and must say so. Bills may be late, never wrong. |

So the system records each view once, though browsers send some of them again. It shows each campaign's views by the hour, and bills from them. And it keeps taking views while a machine, or a whole region, is down.

We're not choosing ads or setting prices. We leave out clicks, counting different people, faked views, and stopping an ad when its budget is spent. Go deeper touches on the last three.

## The numbers that matter {#numbers}

We assume {{impressions_day}}, for {{campaigns}}. Four numbers that follow decide the design.

- **{{peak_impressions}} at peak.** That's far more than one database can write, so taking views in and counting them must be split.
- **{{one_percent_day}} a day.** That's what counting 1% wrong costs, at {{price}} for a thousand views. So we count exactly, and never estimate.
- **{{ids_day}} of memory a day.** That's what it takes to remember which views we've seen. It fills all our machines within days, so we must forget, safely.
- **{{partial_writes}}.** That's what the database would take if every part of every count were written each minute. So the parts are added up first.

{{all-numbers}}

## Step 1: Count an ad when it's seen {#count-row}

Juniper pays for ads that people saw. Our ad server, the machine that picks ads for pages, only knows what it sent.

> Think first: Juniper pays only for ads that people saw. Who can tell us an ad was seen, and what do we do when they tell us?

Lena's page carries the Autumn Ride ad twice, once at the top and once further down, as {{fig:on-screen}} shows. Both were sent together, but the lower one is off the screen until she scrolls. Many readers never do.

{{figure: on-screen}}

So the browser has to tell us. Each ad comes with a few lines of script, called a tag. When half the ad has been on screen for a second, the tag sends us one small request.

It goes to our **collector**, a server that takes in views. The collector adds one to a row in a database: Autumn Ride, 10:00. The hour is the one we chose the ad in.

```sql
-- one request for Autumn Ride, for an ad chosen between 10:00 and 11:00
INSERT INTO counts (campaign, hour, n) VALUES ('Autumn Ride', '10:00', 1)
ON CONFLICT (campaign, hour) DO UPDATE SET n = counts.n + 1;
```

The database adds in place, in one statement. So two views that arrive together both count. A report reads the rows, and a bill adds them up.

This would do for a small site. But the row counts requests, and one request isn't always one view.

## Step 2: Tell a retry from a second view {#view-id}

Lena's train loses its signal for a moment. Her first request reached us, but our answer didn't reach her, so her browser sent it again. Thirty seconds later she saw the lower ad.

> Think first: Lena's browser sends one view twice, then a real second view. How can we tell the repeat from the real one?

We now have three requests from one person for one ad. Nothing in them says which is the repeat. A rule such as "one per person in a minute" drops Lena's second view, which Juniper should pay for. And never sending again would lose any view whose first request is lost.

So we put something in the request that does tell them apart. When the ad server chooses an ad for a place on a page, it makes a new id for that one showing. The id goes out with the ad, and the tag sends it back with every try. A signature goes with it, to show that we made it.

```json
{"id": "P", "campaign": "Autumn Ride", "chosen": "10:58:02", "signature": "…"}
```

Call Lena's first view P, her second view Q, and Omar's view R. A real id is a long random number, not one letter. P and its retry carry the same id. Q was chosen separately, so it has its own.

{{figure: four-requests@view-id}}

Now the ids say it: four requests, three views. An id like this, the same on every try, is an **idempotency key**.

Who should make it?

| Who makes it | Verdict |
|---|---|
| The collector, for each request | Breaks: P and its retry are two requests, so they'd get two ids |
| The browser | Works at a cost: it catches retries, but anyone can make up ids and run up Juniper's bill |
| The ad server, when it chooses the ad | Our pick |

What the ad server signs is the id, the campaign and the time. A signature is a short code that only someone with our secret key can make. The collector has that key, so it can check a request without looking anything up. Nobody can invent an id, or move a view to another campaign.

The cost is a few dozen bytes on every request. And one chosen ad counts once at most, even if Lena scrolls past it five times.

We can now see that a request is a repeat. The counter still adds one for it.

## Step 3: Count a set of ids, not requests {#id-set}

The obvious fix is to look P up, and add one if it's new. But both tries of P can arrive at the same moment. Both look, both find nothing, and both add one.

> Think first: Both tries of P carry the same id. How do we make sure P counts once, even if they arrive at the same moment?

Noting the id first doesn't help either. Say we note P, and the machine stops before it adds one. The retry finds P already noted, and is skipped. P is never counted.

So stop adding. Keep the ids themselves in a **set**: a collection that holds each thing once. There's one set for each campaign and hour, and the count is how many ids are in it.

Run the four requests through. P goes in, and P again changes nothing. Then Q goes in, then R. The set's size is 3, which is what Juniper owes for.

{{figure: counter-and-set}}

Now send all four again, as {{fig:counter-and-set}} does. The counter goes from 4 to 8. The set is still P, Q and R, in whatever order they come. An action like this, where doing it twice leaves the same result as doing it once, is **idempotent**.

In a database, the set is a table with the id as its unique key. The check and the insert are one atomic statement: they happen together, and nothing can get in between.

```sql
INSERT INTO views (campaign, hour, id) VALUES ('Autumn Ride', '10:00', 'P')
ON CONFLICT (id) DO NOTHING;

SELECT COUNT(*) FROM views
WHERE campaign = 'Autumn Ride' AND hour = '10:00';   -- 3
```

The hour comes from the signed time in the request. So every copy of P goes to the same set, whenever it arrives.

From now on, sending a view again is always safe, as long as its set is still there. The rest of the design leans on that.

The cost is space. We used to store one number for the hour, and now we store an id for every view. And one table still takes every view, with a browser waiting on each.

## Step 4: Take in views faster than a database can {#log}

At peak, {{peak_impressions}} arrive. One database writes about {{db_writes}}, as {{fig:intake-rate}} shows to scale.

> Think first: At peak we get {{peak_impressions}}, and one database writes about {{db_writes}}. What now?

{{figure: intake-rate}}

No bigger database closes that gap.

| Option | Verdict |
|---|---|
| Split the table of ids over many databases | Works at a cost: it takes {{db_split}} at full load, and a slow one keeps browsers waiting |
| Save requests to files, and count the ids once an hour | Works at a cost: it's exact and cheap, but reports are an hour old, not five minutes |
| Put the views on a log, and count behind it | Our pick |

Split taking a view in from counting it. The collector checks the signature, then adds the view to the end of a **log**, such as Kafka: a list on disk that only grows. Many views go in one write, so it's cheap. We'll call ours the counting log.

No single machine holds this log. It's cut into pieces, spread over many machines, and each piece has a copy on three of them. Once two of the three have the view, the collector says yes, and the tag stops sending.

Behind the log, a counting worker reads the views in order and puts their ids in sets. The sets now live in its memory, not in a table, since a database write for each view is what we can't afford. Once a minute, the worker writes each campaign's count to a small count table, which reports read.

If counting is slow, or stopped, views still go in and wait their turn. The cost is that "yes" now means "saved", not "counted". So the log must never lose a view we said yes to, since no browser will send it again. That's why the collector waits for two copies.

One worker can't read the whole log fast enough, though. With many, which one gets P?

## Step 5: Share the counting between workers {#split-by-id}

One worker takes {{worker_rate}}, against {{peak_impressions}} at peak. So many must share the views. But a repeat is only caught if both copies of P reach the same set.

> Think first: Many workers must share the views. How do we decide which worker gets P?

Send each view to whichever worker is free, and the two copies of P can land on two workers. Each finds P new, and counts it.

{{figure: where-copies-go}}

The log is already in pieces, called partitions. We cut it into {{partitions}}, and let the id pick the one a view goes to. A **hash** turns an id into a number, the same one every time, and that number picks the partition. One worker reads each partition.

So both copies of P go to partition 17, and meet in the same set, as {{fig:where-copies-go}} shows. The field that decides where a view goes, here its id, is the **partition key**.

| Split by | Verdict |
|---|---|
| Any free worker | Breaks: P's two copies reach two workers, and each counts it |
| The campaign | Breaks: the copies meet, but the biggest campaign brings {{big_campaign}}, more than one worker takes |
| The view's id | Our pick: copies meet, and a big campaign spreads over every worker |

Each view lives in one partition only. So the parts of Autumn Ride's set never overlap, and their sizes simply add up.

We plan for workers to run at half speed at peak. That takes {{workers}}, and leaves room for a lost machine and for catching up.

The cost: every campaign's count is now in pieces. For now, each partition writes its own row to the count table, and a report adds the rows up. Step 8 does better.

A nearer problem comes first. Every worker keeps every id it has ever seen.

## Step 6: Forget ids without counting a view twice {#id-expiry}

Each day brings {{ids_day}} of ids, and all the workers together hold {{fleet_memory}}. They'd be full in {{fill_days}}, so some ids must go.

> Think first: We can't keep every id for ever. When is it safe to forget Q?

Lena saw the lower ad, Q, just as her train went into a tunnel. We got the request, but our answer was lost, and she locked her phone. When she unlocks it at 11:40, her browser sends Q again. If we remember ids for only ten minutes, Q counts twice.

Could we keep an estimate instead? A HyperLogLog is a tiny summary that estimates how many different ids it has seen. At its usual size it's about 1% off, and 1% is {{one_percent_day}} a day.

So don't guess how late a copy can come. Decide it:

1. A collector takes views for the 10:00 hour until 15:00 by its own clock. That's {{accept_hours}} after the hour ends. Later ones are turned away.
2. It stamps each view with the time it came in. If the log doesn't answer within {{give_up_s}}, it gives up on that view and says no.
3. The worker reads those stamps in the log. Once they're a few minutes past 15:00, it drops the whole 10:00 set.
4. From then on, it never counts a view for 10:00 again. One that still turns up is set aside in a file, for us to look at.

{{figure: late-copy}}

Q's copy at 11:40 finds Q still in the set. The time we keep ids for is the **deduplication window**.

Rule 4 makes this certain. A slow collector or a wrong clock could still let a copy through late, but nothing counts once its set is gone. The few minutes of waiting only keep that file nearly empty.

{{figure: memory-and-ids}}

At peak, the sets still open take {{ids_per_worker}} on each worker, out of {{worker_memory}}. {{fig:memory-and-ids}} shows it for all of them together. The rest is for a day when an hour has to stay open longer.

The cost is a view we refuse. Lena could leave a page open overnight, scroll in the morning, and we wouldn't bill for it. We count what we turn away, so we'd notice if it grew.

## Step 7: Restart a worker without losing the count {#checkpoint}

The worker that holds P and Q stops. Its sets were in memory, and they're gone. The log still has the views, but one worker needs about {{reread_min}} to read the open hours again, even on an average day. Reports are due within five minutes.

> Think first: A worker stops, and its sets are gone. How does another one carry on with the right count?

Saving only the totals isn't enough. Without the ids, the next copy of Q would count as new. So the ids, the totals and the place in the log have to be saved together.

Once a minute, for each partition, the worker saves one small file to object storage, such as S3: cheap storage for files, kept on many machines. {{fig:minute-file}} shows what's in it. A file appears whole or not at all, so its three parts always agree. A saved copy like this, with its place in the log, is a **checkpoint**.

{{figure: minute-file@checkpoint}}

It holds only the ids that are new since the last file, so it stays small. Its totals cover the open hours, and any hour whose set was just dropped.

{{figure: worker-stops}}

A coordinator, a small service that tracks which worker has which partition, notices a silent worker after {{notice_s}}. It gives the partitions to others. The coordinator itself runs as a few copies that agree on who has what. While it's away, workers keep the partitions they have.

A new owner loads the open hours' files, finds the furthest place any of them saved, and reads the log on from there. The first worker had read some of those views too, as {{fig:worker-stops}} shows. That's fine: what it knew of them is gone, and an id that's already in a set changes nothing.

What if the old worker was only slow, and wakes up? Both workers read the same partition in the same order. So at the same place in the log, they hold the same sets and the same totals.

The old one's file is correct, only behind. But it may be the newest file, and if we took it for that, the count would drop. So go by the furthest place, never by the time a file was written. A row in the count table keeps its place too, and changes only for one that's further.

The cost is a file for each partition every minute. And while a partition changes hands, for up to {{recover_min}}, its part of each count stands still. Reports read a little low, then catch up.

Now each file has a piece of every campaign's count, and Juniper wants one number.

## Step 8: Add up one number for each campaign {#rollup}

Every campaign is spread over all {{partitions}}. If each part went to the database every minute, that could be {{partial_writes}}. One database takes {{db_writes}}.

> Think first: Autumn Ride's count is spread over {{partitions}}. How does Juniper's report get one number?

Add up before writing. Once a minute, a job takes the furthest file of each partition, and adds the parts by campaign and hour. Then it writes one row for each campaign: Autumn Ride, 10:00, 3 views. A small table of totals like this, added up from many parts, is a **rollup**.

{{figure: parts-to-total}}

The job writes only the rows whose total has changed, mostly the current hour's. A row for each campaign is about {{rollup_writes}}, which one database can do.

The job writes the whole total, never "add 2". So if it stops halfway, we run it again, and get the same rows.

| Option | Verdict |
|---|---|
| Each partition writes its own part | Breaks: too many writes, for counts nobody reads one by one |
| Workers send "add 2" to one row | Breaks: fewer writes, but a restarted worker sends it again |
| A job adds up the files once a minute | Our pick |

Two runs of the job could overlap. A slow one could finish last, and put an older total back. So each run has a number, and a row changes only if the new run's number is higher than the one in the row. The check and the write are one atomic statement.

A partition that's behind still gives its last file. So a count can be low for a while, but never double. Reports must say how fresh they are, so after the totals the job writes one more row, shared by all of them: the "as of" time. It's how far the partition furthest behind has read.

A minute for the file and a minute for the job make a report about {{report_age_min}} old. If a worker stops, add up to {{recover_min}} more. That's still inside five.

All of this runs in one region: one group of data centers. What if it goes down?

## Step 9: Keep taking views while a region is down {#regions}

The network around our West region is failing. At 10:59, Omar's browser sends R there and gets no answer. If he closes the page now, R may be gone for good.

> Think first: Omar's browser gets no answer from West. The page may close in seconds. What should it do?

So let any region take any view. We have {{regions}}: East, West and South. Each has its own collectors and its own log, the intake log. The ad comes with the addresses of two regions.

If the tag hears nothing for {{try_next_s}}, it sends the same view to the other region. If the page is closing, there's no time to wait, so it sends to both at once. Moving to another place when the first one stops answering is **failover**.

{{figure: two-regions}}

R is now in two logs, so the regions can't each count their own. Both would count R. Instead, all views come together in one counting log. It has to be somewhere, and we put it in East.

| Option | Verdict |
|---|---|
| Each region counts its own views, and we add the counts | Breaks: R is in two regions' sets, so it counts twice |
| Workers read every region's log themselves | Works at a cost: two workers can read the regions in a different mix, so we can't tell whose total is further |
| Every region copies its views into one counting log | Our pick |

A forwarder in each region copies its intake log into the counting log, partition by partition, in order. If the link to East is down, it waits, and later carries on where it stopped. West's copy of R may arrive hours after East's, as in {{fig:two-regions}}. They have the same id, so they meet in one set and count once.

A cut-off region creates a new problem for reports. West's link to East goes down at 10:59. East and South carry on, so every partition looks up to date, while West's views are missing.

So every {{mark_every_s}}, each forwarder also puts a mark in every partition, such as "West, copied up to 11:02". Workers save the latest marks in the minute's file. When West is cut off, its marks stop. The "as of" time is now the oldest mark, over all regions and partitions. That adds only seconds to a report's age.

{{figure: as-of}}

At noon, Juniper's report says "as of 10:58", and names West as the region that isn't in yet, as in {{fig:as-of}}.

With one region down, the other two must carry the whole peak. So each is built for half of it, {{region_peak}}.

If East itself is down, nothing is counted. Reports come from a copy of the count table in South, with their last "as of" time. The other regions' logs hold the views until East is back.

A log keeps {{log_days}} of views, and never deletes one that hasn't been copied yet. If a region is cut off for longer, its disks fill up, and then it must refuse views. So an alarm goes off well before that.

This costs half as much intake again as the peak needs. And some views can still be lost. One is lost if no region hears of it before the page closes. A region destroyed for good takes what it hadn't copied out: seconds of views on a normal day, hours of them if it was cut off first.

Step 6 drops a set by its views' stamps, and that's no longer safe. West also said yes to T, a view by Noor from the same hour, and T is stuck behind the broken link. By the time it arrives, East's stamps are long past 15:00. The worker would have dropped the 10:00 set, and set T aside.

## Step 10: Close an hour before billing it {#close-hour}

Collectors stop taking views for 10:00 at 15:00, so the clock says we're done. But West said yes to T, and its link stays down until 17:30. Bill now, and Juniper pays for 3 views, not 4.

> Think first: No view for 10:00 is accepted after 15:00. Can we send the bill at 15:01?

No. A longer wait won't do either, since a link can stay down longer than any we pick. So wait for word from each region, not for the clock.

At 15:05, {{line_min}} after the last views, each region writes a line at the end of every partition of its intake log: "10:00 is over". One of its collectors has this job, and another takes over if it stops. Writing the line twice does no harm.

The forwarder copies in order. So when West's line reaches East, all of West's views for 10:00 are ahead of it. A mark like this, which says nothing earlier is still to come, is a **watermark**.

{{figure: three-lines}}

{{fig:three-lines}} follows partition 203, where R and T belong. East's and South's lines arrive at 15:05. At 17:30 West's link returns, and brings R, then T, then West's line. R is already in the set, and T is new, so Autumn Ride goes from 3 to 4.

A partition closes 10:00 only when it has all three lines. This replaces step 6's rule about stamps. Its worker marks the totals as final, and drops the sets.

A view for 10:00 may still come behind its region's line. Collectors give up after {{give_up_s}}, so it's nearly always a copy, or it never got a yes. But a wrong clock, or a collector that froze at the wrong moment, could hold up a real one.

So it's set aside, as before, and then checked. We look for its id among the saved ids, and among the views set aside before it. If we never counted it, it goes on a later bill as an adjustment, a line that corrects an earlier bill. For that, we keep the saved ids for {{saved_days}} after an hour closes.

The lines must survive a restart too. So the minute's file now also holds the lines seen so far, and an hour's final totals until its row is closed.

{{figure: minute-file@close-hour}}

When all {{partitions}} are final, the job writes Autumn Ride's count for 10:00 one last time, marked as closed. A closed row never changes, and billing reads closed rows only.

While we wait, the sets stay in memory. A day of ids adds {{wait_ids}} to each worker, which fits beside the open hours.

The cost is that one cut-off region holds up every bill. After a day, a person may close the hour without West. That's a line too, "10:00 is closed, without West", added to every partition of the counting log. Because it's in the log, a slow or restarted worker closes the hour at the same place as any other.

When West's views for 10:00 do come, they're set aside and checked in the same way. So for an hour like this, we keep the saved ids until West's own line is in, however long that takes.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Lena's view P, up to the yes.

{{figure: flow-view}}

The second takes P from the region's log to Juniper's report, within about {{report_age_min}}.

{{figure: flow-count}}

The third happens once for each hour.

{{figure: flow-bill}}

{{fig:stores}} lists what each part keeps. Only the count table is kept for good.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: how a repeat is recognised, which machine catches it, and when an hour can be billed. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as shown, how late, how fresh, what a bill may do |
| 10 | Steps 1 to 3: the browser's request, the id, the set |
| 12 | Steps 4 to 6: the log, splitting by id, forgetting ids |
| 8 | Steps 7 and 8: a worker that stops, one number for each campaign |
| 10 | Steps 9 and 10: a region down, closing an hour |

Do each sum when it decides something, not at the start.

Expect a push on one of these. Each has an answer above or under Go deeper.

- Why not count unique ids with an estimate?
- What if the biggest campaign is a tenth of all views?
- How do you know the bill is right, if the counting code has a bug?
- The region that does the counting is destroyed. What now?

What each level should show:

{{levels}}

## Recap {#recap}

One idea did most of the work: count a set of ids, not requests. The rest keeps that set right when something is too big, or breaks.

1. The browser says an ad was seen. The ad server gives each showing a signed id.
2. A repeat has the same id, so it changes nothing in the set.
3. Too many views for a database: save them on a log, and count behind it.
4. Too many for one worker: split by the view's id, so copies still meet.
5. Too many ids to keep: refuse late views, then drop the set, and never count for it again.
6. A worker stops: load its saved ids and place, and read on.
7. Counts in pieces: one job writes whole totals.
8. A region is down: send to another, and bring all views to one log.
9. The bill: wait for every region to say the hour is over.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Check a bill with a second count {#second-count}

The design handles restarts and repeats. It can't handle a bug. If the worker's code reads the hour wrongly, every part of the count is wrong in the same way, and nothing in it will notice.

So count each closed hour a second time, in another way.

Each region also saves its intake log to raw files, one record for each view. A separate job, written by other people, reads an hour's raw files once every region's line is in them. It counts the different ids for each campaign, up to those lines. So a view we set aside is in neither count.

{{figure: two-counts}}

If the two counts agree, the bill goes out. If they don't, that campaign's bill waits for a person.

An hour closed without West is billed before West's raw files can be read. Its second count comes when West is back, and must equal the bill and its adjustments together.

The raw files grow by {{raw_day}} a day. We keep them for {{raw_days}}, so an advertiser's question about last month can still be answered.

Both counts start from the collectors, so a view the collectors refused by mistake is missing from both. So watch how many they refuse.

### Where "exactly once" starts {#where-once-starts}

Our promise starts when a collector says yes. Before that, a view can be lost.

If a view gets no answer, the tag keeps it in the browser's own storage and tries again later. That's how Q came back at 11:40. If the first try had never reached us, and Lena hadn't come back before 15:00, Q would be lost.

A closing page is the hardest case. A browser can send one last request after the page is gone, but nobody hears the answer. So the tag sends to two regions, and hopes.

Advertisers often count too, with a script of their own, and their requests get lost at other times than ours. So agree on a normal gap, and look for a bug when it grows.

### If the counting region is gone for good {#move-counting}

East does the counting. If it's only cut off, we wait. If it's destroyed, counting has to move.

So South always holds copies of East's minute files, its count table and its intake log. They're copied a few seconds behind, so East's last seconds of views are lost with it.

{{figure: move-east}}

To move, a person starts a new, empty counting log in South. Its places start again from zero, so by place alone, every new file would lose to East's old ones. So each move also gets a higher owner number, which goes on every file and row. We compare the owner number first, and the place or run number after it.

Workers in South load the ids and end lines from all the copied files, but they read the new log from its beginning. Each forwarder then goes back to its region's oldest mark in those files, and sends again from there. Everything before that mark is already in the sets. What comes twice does no harm, and the end lines come again too, behind the views they close.

South does the same with its copy of East's intake log. Behind the last view, it adds a line to every partition: "East has finished, for every hour". Without that line, each later hour would wait for East, and no bill would ever go out. After it, an hour closes on West's and South's lines, and "as of" goes by their marks.

East might not be destroyed after all, and its job could wake up and write old totals. In East's own table they do no harm, since reports and billing now read South's. And South's table refuses a write with a lower owner number than the last one it took.

### After an outage: the rush back {#catch-up}

When collectors come back, every browser that was waiting sends at once.

So the tag waits a little longer after each failed try, by a random amount, and stops after a few. The rest wait in the browser's storage for the next page.

Counting has its own backlog. {{fig:backlog}} shows an hour's stop at peak. Workers run at half speed, so new views take one half and old ones the other. The backlog takes about as long to clear as the stop lasted.

{{figure: backlog}}

Adding workers speeds this up, since each can take over whole partitions. Changing the number of partitions is harder: P's copy could go to a different partition than P, and they'd never meet. So a new number starts with a new hour. Every copy of a view carries the same signed time, so every copy uses the same number.

### Made-up views and bots {#fake-views}

The signature stops someone from inventing an id, or using P for another campaign. It doesn't stop a program that loads real pages, and so gets real ids.

Spotting those is another system's job, and by then the bill may be sent. So the count stays as it is, and the fakes go on the next bill as a credit, listed by id. Never drop a suspicious view quietly: if the check is wrong, nobody can find out what's missing.

### More kinds of report {#more-reports}

**Counts by site or country.** A view is still one view, so the sets don't change. The totals grow. Counting by site as well means a total for every pair of campaign and site. So agree on a few splits, and answer the rest from the raw files.

**How many different people.** Here a HyperLogLog is the right tool. Nobody is billed for it, so 1% off is fine.

**Stopping an ad when its budget is spent.** Our counts are about {{report_age_min}} old, so an ad would run a little over. The system that picks ads should stop early, by about what a campaign spends in that time.

### Keeping the ids for less {#smaller-ids}

Could the ids be shorter? If two different views got the same id, one would vanish from the bill. An id is {{id_bytes}} of random bits, so that won't happen in practice.

With four bytes it would. They have only about 4 billion values, and a view is lost when its value is already in its set.

The biggest campaign's busiest hour has {{big_hour}}, in a set for each of {{partitions}}. In that hour alone, we'd lose about {{four_lost}}.

Eight bytes is a fair trade. That campaign would lose about one view in {{eight_hours}}. So a worker can keep eight bytes of each id in memory, and the full id in the files.

If an hour must stay open for several days, memory runs out. Then move its set to the worker's own disk, with a **Bloom filter** in front: a small table that says an id is surely new, or perhaps seen before. "Surely new" needs no disk read. "Perhaps" is checked on disk, so a wrong guess costs a read, never a view.

### Other ways {#other-ways}

**Files, counted once an hour.** Save each view to a file, and count the hour's different ids with one query. If reports can wait an hour, this is the best answer: it's exact, and there's far less to run.

**A stream processor,** such as Flink. It reads a log, keeps sets for us, and saves them together with its place, which replaces much of step 7. But its promise covers only its own state. What it writes to the count table must still be a whole total, or a restart adds twice.

**One shared store of ids,** such as Redis, where each id is deleted after a few hours. Every worker asks it "is P new?" before adding one. That's a network call for each view. And if one of its machines fails before copying its last ids, a repeat of those can count twice.
