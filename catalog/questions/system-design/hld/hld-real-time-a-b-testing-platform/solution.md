## The question {#question}

Tamarind is an online shop. Dana's team is trying a one-tap pay button on the cart page. Half of the shoppers who open their cart see the old page, and half see the new button. Design the system that counts what each half does, and shows it live.

The test started on Monday at midnight. It's now Tuesday, 16:00, and {{fig:question}} is what Dana sees.

{{figure: question}}

Suppose every number on this page is correct. Should she ship the button? Keep that in mind. The first eight steps make the numbers correct, and step 9 answers the question.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we also decide who sees which version? | No. A flag library in every app does that, and records each time a shopper is shown one. We take what the apps send. |
| What counts as a result? | One main metric, named before the start. Here it's the share of cart visitors who order within an hour of first seeing the page. The page also shows money spent per shopper. |
| How small a change matters? | A rise of {{min_lift}}: from {{base_conv}} today to 8.15%. The test can run for {{max_days}} at most. |
| How soon must the page show it? | Within minutes of being known. An order "within an hour" can't be judged before the hour is over. |
| May a team stop as soon as the page looks good? | They'll look all day, and they'll want to. Make that safe. |
| If our counting falls behind, may the shop slow down? | Never. Results may be late, but the page must say so. |

So we're building three things: a way to collect events without slowing the shop, live results for each variant, and a verdict. The verdict says whether to keep running, stop, or call a winner. A change that does nothing may be called a winner at most one time in twenty, however often the team looks.

A variant is one of the versions being compared: here, old or new. We're not placing shoppers in variants, or building a tool for exploring raw data.

## The numbers that matter {#numbers}

The shop has {{shoppers_day}} a day, and each sends about {{events_each}}: pages opened, buttons shown, orders placed. That's {{day_events}} a day.

- **The rate.** The evening peak is {{peak_factor}} the average, so {{event_peak}} arrive. Many machines must count, and we have to choose which events go to which machine.
- **The pile.** The biggest of our {{experiments}} holds {{big_share}} of all events. In {{max_days}}, that's {{refresh_events}}. Its page can't read them all again on each refresh.
- **The wait.** The usual way of testing needs {{days_needed}} of shoppers to find Dana's {{min_lift}}. The page updates every minute, so people will look long before the end.

{{all-numbers}}

## Step 1: Show how each version is doing {#one-query}

Dana wants to know whether more cart visitors order when they get the one-tap button. Start with the simplest design that can tell her.

> Think first: What do we need to record, and ask of it, to compare the two pages?

Follow one shopper, Rui. He first sees the button on Tuesday at 9:12. He orders for 20 euros at 9:20, and for 30 more at 10:02. His hour ends at 10:12, as {{fig:rui-hour}} shows.

{{figure: rui-hour@one-query}}

Keep one table of events. The app adds a row when Rui is shown the button, with his variant and the time. That record is an **exposure**. The app adds another row for each order.

Now a query can find each shopper's first exposure, and look for an order in the hour after it.

```sql
-- shoppers, and those who ordered, in each variant
SELECT f.variant,
       COUNT(*) AS shoppers,
       SUM(CASE WHEN EXISTS (
         SELECT 1 FROM events o
         WHERE o.shopper = f.shopper AND o.kind = 'order'
           AND o.at BETWEEN f.first_at AND f.first_at + INTERVAL '1 hour'
       ) THEN 1 ELSE 0 END) AS ordered
FROM (SELECT shopper, variant, MIN(at) AS first_at
      FROM events
      WHERE kind = 'exposure' AND experiment = 'one-tap-pay'
      GROUP BY shopper, variant) f
GROUP BY f.variant;
```

Exposures matter as much as orders. If we recorded only orders, we couldn't say how many people had the chance to order. And every time here is when something happened. Rui's first order counts at 9:20, even if its row arrives later.

The query runs each time the page opens, over all the experiment's events. That's fine for a small shop. The first real problem is somewhere else: the app writes each row itself, and waits for the table to answer.

## Step 2: Never make the shop wait {#background}

On Tuesday evening the events table stalls for half a minute. Every cart page is waiting for its row to be written, so every cart stalls too.

> Think first: The events table stalls for half a minute at the evening peak. What should the cart page do?

It should open, and never know. The app notes the event in memory and carries on. In the background, its library sends a batch every {{send_s}}.

The batch goes to a collector: a small server that only adds events to a **log**, such as Kafka. A log is a list of events that only grows. Each reader works through it at its own pace, and it's kept for a day.

{{figure: stall}}

The table now fills from the log. If the table stalls, the log grows, and the shop never notices.

| Option | Verdict |
|---|---|
| Write to the table and wait, with a short timeout | Breaks: each stall still slows every cart page by the timeout, and then loses the event |
| Send in the background, straight to the table | Works at a cost: a long stall fills every app's memory, and events are lost |
| Send in the background, to a log | Our pick |

The app keeps a batch until a collector says it's in the log. If no collector answers, the app keeps a fixed number of events and drops the oldest beyond that. It counts what it dropped, so the page can show it.

We also copy the log to files in object storage, which is cheap storage for big files. Anything we need to count again later can come from there.

The cost is small. An event reaches us up to {{send_s}} late, and an app that crashes loses its last batch. One problem is left: Dana's results page still goes through every event on every refresh.

## Step 3: Stop reading everything again {#running-counts}

On its last day, the biggest experiment's page reads two weeks of events: {{refresh_events}}. One machine reads about {{scan_rate}}. At one refresh a minute, that one page keeps {{refresh_machines}} busy.

> Think first: Each refresh of the biggest page reads {{refresh_events}}, nearly all of them the same as a minute ago. What could we do instead?

{{fig:refresh-read}} compares what a refresh reads with what's new. The second bar is too small to see.

{{figure: refresh-read}}

So read each event once. Workers read the log as it grows, and add each event to a few running sums. Handling each event once, as it arrives, is **stream processing**. Every few seconds, a worker sends its changes to a small results database, and the page reads a handful of rows from there.

| Option | Verdict |
|---|---|
| Query again on every refresh | Works at a cost: {{refresh_machines}} for one page, nearly all re-reading old events |
| Run the query once an hour and keep the answer | Works at a cost: many teams do this, but a harmful change goes unseen until the next run |
| Add each event to running sums, once | Our pick |

At peak, {{event_peak}} arrive, and one worker takes about {{worker_rate}}. We keep workers {{target_load}} busy at most, so we run {{workers}}. Together they serve every experiment, not one page.

For now, the sums are rough: exposures and orders, per variant. The app writes the variant on every event, so any worker can take any event and know which sum to raise. Nobody checks each shopper's own hour, as the query in step 1 did. The next step brings that back.

Nothing queries the events table now, so it goes. The price is that a sum answers only the question it was built for. A new metric has to be counted again from the files.

## Step 4: Count people, not orders {#per-user}

Rui orders at 9:20 and again at 10:02. Our sums say two orders. Dana's question is how many people ordered, and he is one person.

> Think first: Rui orders twice within his hour. What should the sums say about him, and what must a worker know to get there?

Take four shoppers with the new button. Mei spends 20 euros, Rui spends 20 and then 30, and Sol and Ana spend nothing.

{{figure: two-orders@orders}}

Three orders for four shoppers would make the share 75%. But only two of the four ordered, so the true share is 50%. With more orders per person, new could win without one more person ordering.

So a worker keeps a record for each shopper in each experiment: the variant, the first exposure, and the total so far. What a worker remembers between events is its **state**.

When Rui's second order comes, the worker finds his record and checks that the order is inside his hour. Then it corrects the sums by the difference: take his 20 out, put 50 in. The number of people who ordered doesn't move.

{{figure: two-orders@people}}

Now both metrics are about people. The share is people who ordered, divided by people. Money per shopper is the total spent, divided by the same people.

| Option | Verdict |
|---|---|
| Count every order, and divide by the shoppers | Breaks: one person who orders twice looks like two |
| An approximate count of different shoppers, such as HyperLogLog | Breaks: it's off by about 1% on each side, and the rise we look for is only 2% of today's share |
| Remember each shopper's total, and correct the sums | Our pick |

The cost is memory. Rui may come back to his cart on Friday, and must not join twice, so his record stays as long as the experiment runs. Two weeks bring {{shoppers_two_weeks}}, each in about {{per_shopper}}. At {{record_bytes}} a record, that's {{state_total}}.

And any worker may still get any event. Rui's second order can reach a worker that has never heard of him.

## Step 5: Send each shopper to one worker {#split-by-user}

Worker one gets Rui's first order, and worker two gets his second. Each believes he's a new shopper. So the sums hold two people, who spent 20 and 30.

> Think first: Which worker should get Rui's second order, and how does the collector know?

The one that has his record. The log is cut into slices called partitions, and one worker reads each. The field that decides an event's slice is the **partition key**. We make it the shopper's id: the collector turns the id into a number with a hash, and that number picks the partition.

{{figure: three-splits}}

Splitting by experiment is tempting: each result would sit in one place. But the biggest experiment brings {{hot_events}}, and one worker takes {{worker_rate}}. Adding workers doesn't help, because all of those events still go to one.

{{figure: hot-worker}}

| Option | Verdict |
|---|---|
| Split by experiment | Breaks: the biggest one swamps its worker |
| Any worker, with every record in one shared store | Works at a cost: a read and a write over the network for each event, and two workers can change Rui at once |
| Split by shopper | Our pick |

Each worker keeps its records on its own disk, with the busy ones in memory. So an event needs no trip over the network. And a person is on exactly one worker, so the workers' sums simply add up. The app no longer has to write the variant on an order: Rui's record has it, for every experiment he's in.

This also takes care of repeats. An app that gets no reply sends its batch again, so the same order can arrive twice. Each event has an id, and Rui's record keeps the ids it has counted. Every copy reaches the same worker, which skips an id it has seen.

The cost: each worker now holds {{state_per_worker}} that no other machine has. What if one stops?

## Step 6: Survive a worker that stops {#restart}

Rui's worker sends "take 20 out, put 50 in" to the results database. Then it stops, before noting how far it had read. Its replacement reads the order again, and makes the same change twice.

> Think first: A worker changes the sums, then stops before noting its place in the log. What does its replacement do, and what do the sums say?

{{fig:replay}} shows one partition. Every event has a position, and Rui's second order is at 520.

{{figure: replay@twice}}

Noting the place first is no better. If the worker stops in between, the change is never made. So save the place with the sums.

A worker sends its changes in batches, each marked with the last position it covers. The results database applies the batch and saves that position in one transaction: both happen, or neither does. If a batch arrives again, its position is already covered, and the database refuses it.

The records need saving too. Once a minute, right after a batch is saved, the worker copies what changed in its records to object storage, with their position. That copy is a **checkpoint**.

The log service notices when a worker has been silent for {{dead_s}}, and gives its partitions to a spare. Here's what the spare does with this one:

1. It loads the checkpoint, which stands at 500, with Rui at 20 euros.
2. It asks the results database for the saved position: 530.
3. It reads from 501. At 520 it makes Rui's record 50, and sends nothing.
4. From 531 on, it sends changes again.

{{figure: replay@place}}

The order matters: the batch first, then the checkpoint. A checkpoint at 600, with the sums only at 530, would lose the changes from 531 to 600. The spare would never read them.

The cost is a pause. The spare first loads {{state_per_worker}}, which takes about {{load_min}}, and those shoppers' results stand still until it has caught up. Results are late, and nothing is wrong.

## Step 7: Give every shopper the same hour {#full-hour}

The new button makes people order sooner: after {{new_delay}} on average, not {{old_delay}}. Suppose that's all it does. Three hours in, new looks {{early_gap}} ahead. The rise we look for is only {{min_lift}}.

> Think first: New's shoppers order after {{new_delay}}, old's after {{old_delay}}, and the same share order in the end. What does Dana's page say three hours in?

Say 100 shoppers join each variant at 9:00. In both, 8 will order within the hour. {{fig:sooner}} shows how those orders come in.

{{figure: sooner}}

At 9:20 the page says new 7%, old 2%. At 10:00 it says 8% and 8%. Only the second is a result.

New shoppers keep joining all day, so there are always some in this unfair stretch. New's orders run 20 minutes ahead of old's. Three hours in, that's a ninth of the time so far, and a ninth of {{base_conv}} is the {{early_gap}}. Waiting a few days shrinks the gap, but on day two it's still about half of the rise we look for.

A shopper who joined five minutes ago and hasn't ordered isn't a "no". They aren't finished. So nobody enters the sums until their hour is over.

The worker keeps Rui's total to itself until 10:12. If both his orders are in by then, it adds him once: one person who ordered, 50 euros.

{{figure: rui-hour@full-hour}}

The fixed time each shopper gets is the **conversion window**. The team sets it in the plan before the experiment starts.

Now the sums hold only finished shoppers, and each of them had the same time to order. The cost is delay, since the result trails by the length of the window. The page can say how many shoppers are still inside their hour, but not how they're doing.

One thing is left. What if it's 10:12, Rui's hour is over, and his second order hasn't reached us yet?

## Step 8: Wait for events still on their way {#late-orders}

That's what happened. Rui paid at 10:02, inside his hour. Then his train entered a tunnel, before the app had sent the event. It arrives at 10:13.

If his hour closed at 10:12, 30 euros are missing. Had it been his only order, he would count as someone who didn't order.

> Think first: Rui's hour ends at 10:12, and his 10:02 order arrives at 10:13. When should the worker close his hour?

A little later than 10:12. For each partition, the worker notes the time of the newest event it has read. It takes everything up to {{wait_min}} before that as complete. This moving line is a **watermark**.

Rui's hour closes when the watermark passes 10:12. That's at about 10:14, and his order is in.

{{figure: rui-hour@late-orders}}

The watermark follows the events' own times, not the worker's clock. That will matter in step 11. Phone clocks can be wrong, so the collector corrects each batch by its own clock, and lets no event be later than now. So a phone whose clock is a day ahead can't close every open hour.

| Option | Verdict |
|---|---|
| Close at 10:12 sharp | Breaks: orders from the end of every hour are always still on their way |
| Wait a day for every phone | Works at a cost: very complete, but a harmful change runs for a day unseen |
| Wait {{wait_min}}, then correct | Our pick |

Apps send every {{send_s}}, so {{wait_min}} covers nearly all of them. The rest are phones that lost their signal, for minutes or for a day. A longer wait would hold up every result for those few.

They still count. When an order comes after its shopper has closed, the worker uses the correction from step 4: take the old total out, put the new one in. So a closed result can still move a little.

Each batch now carries the partition's watermark too. The page shows the one that is furthest behind, as "complete up to 10:12".

In all, a shopper shows up {{result_lag}} after joining: the hour, the wait, and the page's next refresh. Every count is right now, and we can say up to when.

## Step 9: Let the team look whenever they like {#every-look}

It's Tuesday, 16:00. Every number on Dana's page is correct, and it's green. The usual test promises one false alarm in twenty, but only if it's read once. Dana's page is read all day.

> Think first: The usual test is wrong one time in twenty when it's read once. Dana reads it every hour. How often will it name a winner when the button does nothing?

> Know first: the usual test asks how often luck alone would give a lead this big, if the two pages were really the same. Less than one time in twenty, and it says "winner".

The lead always wanders, even when nothing changed. Each look is one more chance to catch it on a lucky high. We simulated it: read every hour for two weeks, the usual test names a winner in {{peek_hourly}} of experiments that changed nothing. The winner is as often the old page as the new.

{{figure: looks@usual}}

The first hour's shoppers have all finished by 02:00 on Monday, so Tuesday at 16:00 is the 39th hourly look. By then, {{peek_day_two}} of do-nothing changes have already named a winner, one page or the other. So Dana's green badge says very little.

| Option | Verdict |
|---|---|
| The usual test, live on the page | Breaks: {{peek_hourly}} of do-nothing changes get a winner, not one in twenty |
| The usual test, read once at the end | Works at a cost: honest, and needs the fewest shoppers, but the page must stay hidden while harm runs on |
| A few looks fixed in advance, with a stricter line at each | Works at a cost: sound, and common for weekly reviews, but nothing may be decided between two looks |
| A test that holds at every look | Our pick |

A test made to be read at any time is a **sequential test**. A new part, the analyser, reads the sums every minute and works out a score. The score says how much better the counts fit a real change than no change at all. By "a real change" it means one of about the size the team planned for, {{min_lift}}, written down before the start.

The score starts at 1. If nothing changed, the chance that it ever reaches 20, at any look, is at most one in twenty. So 20 is the line, and looking again adds no false alarms. In our simulation, {{seq_false}} of do-nothing changes crossed it.

{{figure: looks@any-look}}

On Tuesday, each variant has 97,500 finished shoppers, old at 8.00% and new at 8.25%. The score is about 2, far from 20.

{{figure: score}}

The same sums give a range for the true lead that holds at every look. It's wider than the usual one, as {{fig:day-two}} shows: from 0.17 points behind to 0.67 ahead. That includes no change at all.

{{figure: day-two}}

So the answer to the opening question is no. Don't ship yet: keep running.

The cost is more shoppers. The usual test needs {{needed_per_variant}} in each variant, or {{days_needed}} of traffic.

Ours may need up to {{seq_cost}} that, which is all {{max_days}}. Then it finds a rise of the planned size {{seq_power}} of the time. A bigger change shows sooner.

## Step 10: Stop harm now, and make a win wait {#stop-rule}

Suppose another change really gains twice the planned size. In our simulation, its score typically crosses the line after {{win_cross}}. That's a Wednesday, and no weekend shopper has been counted yet.

> Think first: The score may cross on day three, for a win or for harm. Should both stop the experiment there and then?

No. They get different rules, and both are fixed in the plan before the start.

- Harm stops the experiment at the first look that shows it. The score climbs for a lead either way, so harm is a score past the line with new behind.
- A win counts only after {{min_days}}, once every weekday is in. Then a person decides whether to ship.
- With neither, the experiment ends after {{max_days}}, and the page gives the range.

{{figure: decide}}

| Option | Verdict |
|---|---|
| Stop at the first crossing, either way | Works at a cost: the test's promise holds, but the result is about three weekdays' shoppers only |
| Let everything run for {{max_days}} | Breaks: a page that fails payments stays up for two weeks |
| Harm at once, a win only after {{min_days}} | Our pick |

The main metric isn't the only thing a change can hurt. So the plan also names a few **guardrail metrics**, numbers that must not get worse, such as failed payments. Each has its own short window.

Say another team's button breaks payments. The share of shoppers with a failed payment in their first {{guard_window}} goes from 0.5% to 2%. At Dana's traffic, the guardrail stops it after about {{guard_stop}}. Most of that is waiting for enough shoppers to be sure.

To stop it, the analyser tells the flag platform to put everyone back on the old page. It does that by itself, at any hour of the day.

And Dana's button? On day 14, old has 8.02% and new 8.03%. The score is under 1.

The range runs from 0.12 points behind to 0.14 ahead, so a rise of {{min_lift}} is ruled out, at the same one-in-twenty risk. The button makes people order sooner. If it also makes more of them order, the rise is too small for Dana to want. That's a result too.

A true win now waits up to a week. And each guardrail is one more test that can raise a false alarm. So the guardrails share one allowance of one in twenty, and each gets a stricter line than 20.

## Step 11: Stay honest when counting falls behind {#fall-behind}

At the evening peak, a bad deploy stops every worker from 20:05 to 20:35. {{backlog}} pile up in the log. At 20:30 the page still shows the numbers of 20:03, looking as fresh as ever.

> Think first: The workers stop at 20:05 and come back at 20:35. What do the shop, the page and the verdicts do in between?

The shop does nothing different. Its apps still send in the background, and the log still takes every batch.

The page says how old it is. The watermark from step 8 already knows, because it stopped at 20:03. So the page says "complete up to 20:03, 27 minutes behind". And the analyser makes no new verdict until the watermark moves.

{{figure: behind-page}}

When the workers return, they read on from their saved place. Hours close by the events' times, so nobody is closed before their orders in the pile are read. A worker using the clock on the wall would close half an hour of shoppers at 20:35, and count them as people who didn't order.

| Option | Verdict |
|---|---|
| Skip to the newest events | Breaks: half an hour of orders vanish, and those shoppers look like people who didn't order |
| Slow the shop until we catch up | Breaks: the shop must never notice us |
| Say how far behind, hold verdicts, catch up from the log | Our pick |

How fast do they catch up? The {{workers}} are at most {{target_load}} busy at peak, so they can take another {{spare}}. That clears the pile in {{catchup}} at most, even if the peak goes on.

{{figure: catch-up}}

With workers sized to just fit the peak, the pile would wait for the night. How far the workers are behind the end of the log is the **consumer lag**. We watch it, and it wakes an engineer when it keeps growing.

The cost is two fifths of the workers' capacity, idle even at peak. And while the workers are stopped, no guardrail built on their sums can stop anything. "New breaks payments", under Go deeper, closes that gap.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one shopper, Mei, on a normal day.

{{figure: flow-shopper}}

The second is one look, which the analyser takes every minute for each experiment.

{{figure: flow-look}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: people instead of events, late orders, and looking early. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's given, the main metric, how small a change, what may be late |
| 8 | Steps 1 to 3: one query, a log, running sums |
| 12 | Steps 4 to 6: a record per shopper, the split, a worker that stops |
| 8 | Steps 7 and 8: a full hour for everyone, and late orders |
| 12 | Steps 9 to 11: any look, the stop rules, falling behind |

Don't spend long on how shoppers are placed in variants. The question gives you that. If you aren't sure of the statistics, say what goes wrong when people peek, and what the test must promise. That matters more than a formula.

Expect a push on one of these. Each is answered under Go deeper.

- An order arrives before the exposure it followed. What happens?
- A paused worker wakes up after it was replaced. Can it do harm?
- New starts failing payments while the workers are down. How long until it's stopped?
- One variant has more shoppers than planned. Do you trust the result?
- How do you know the live numbers are right?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one query, and found one way at a time that the page was slow or wrong.

1. The shop waited for us: events go in the background, to a log.
2. Each refresh read everything again: workers add each event to running sums, once.
3. Orders aren't people: a record per shopper, all on one worker.
4. A stopped worker counted twice: the place in the log is saved with the sums.
5. Unfinished shoppers tilted the page: everyone gets a full hour, plus a short wait for late events.
6. Right numbers still fooled us: a test that holds at every look, harm at once, a win after a full week.
7. Counting fell behind: the page says how old it is, and makes no verdict.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Events out of order, repeated, or too many {#wrong-order}

Mei's exposure and her order can come from two different apps, so the order may arrive first. The worker holds the order in her record for one hour of event time.

If an exposure from before the order arrives, the order counts. If none does, it's dropped and counted as unmatched. When unmatched orders climb, some app has stopped sending exposures.

{{figure: wrong-order}}

A record can't keep event ids forever. It keeps them for a day, which covers an app that tries again. An event older than a day isn't added live. It waits for the nightly count, below.

The watermark needs events to move. At night a partition may go quiet, and hold back the whole page. So each collector writes a clock tick to every partition each second. Ticks sit in the log like any event, so a replay closes every hour at the same place.

A bot can send a million events a day under one id, all to one worker. The collector caps the events it takes from one shopper a minute, and marks the id. Marked shoppers leave every variant alike.

### A worker that wakes up after it was replaced {#paused-worker}

A worker can pause without dying, for a long memory clean-up or a frozen disk. After {{dead_s}} a spare takes over. Then the old worker wakes up, with a batch in its hands.

So each time a partition changes hands, its owner gets a higher number: a **fencing token**. Every batch carries it. The transaction that applies a batch also checks the token, and refuses one older than the newest it has seen.

{{figure: paused-worker}}

Checkpoints need the same care. Each is written under its owner's number, and a spare loads the one with the highest.

### New breaks payments on day five, or while we are down {#sudden-harm}

A guardrail built on sums since day one is slow to see harm that starts today. After four good days, an hour of broken payments is about 2,500 shoppers among 240,000. It takes hours to show.

And if the workers are down, it doesn't show at all. So errors get a path of their own: partitions and a few small workers that count only errors, per variant, over the last few minutes. These workers have no shopper records. So the flag library still writes the shopper's variants on every error, failed payments included.

{{figure: error-path}}

It's a coarse alarm. It counts errors, not people, so one shopper who retries ten times looks like ten. So it goes off only when new has far more errors than old, for several minutes in a row.

Say new starts failing payments at 20:20, with the workers down. The first bad minute is counted by 20:22. The jump holds for three minutes, and at about 20:25 the alarm tells the flag platform to stop.

Apps pick up the change within a minute. The page still says "complete up to 20:03", and adds "stopped for errors".

### When the two groups are not comparable {#unfair-groups}

The plan says half and half. If new has 49,000 shoppers and old 51,000, that's not luck. Perhaps new crashes on some phones before it sends anything, so old keeps shoppers that new has lost. This is a **sample ratio mismatch**, and no result from those groups can be trusted.

The analyser checks group sizes at every look, with the same kind of test, and a mismatch holds every verdict.

Lateness can be uneven too. Say new's app holds its batches for a few minutes longer than the wait. At first, new's orders are missing and old's aren't, so new looks harmful.

{{figure: late-shares}}

So the workers count late events per variant. A clear gap holds every verdict, the stop for harm included, until the shares match again. The error alarm above stays on, because a big jump in errors is worth a false stop.

### Counting again from the files {#count-again}

How do we know the live numbers are right? Each night, a batch job counts each closed day again from the event files, with the same metric definitions. It compares them with the live sums for shoppers who joined that day.

{{figure: nightly}}

A small gap is explained by events that came more than a day late, and the job adds those in. A bigger one is a bug, and wakes an engineer. Now and then we also run old against old. It should call a winner at most one time in twenty.

The files also help when plans change. A metric added on day five can be counted from day one. But the team picked it after seeing results, so the page never calls a win on it. And if the workers are down for longer than the log's one day, they catch up from the files.

### How the score is worked out {#score-sums}

The score needs three things: the lead, the planned rise, and the noise. The noise is how far the lead moves by luck alone. It comes from the **variance**, how much one person differs from the next, divided by the number of people.

{{figure: score-parts}}

```text
v     = noise squared, p = planned rise squared
score = sqrt(v / (v + p)) * exp(lead squared * p / (2 * v * (v + p)))
      = 0.64 * exp(1.21) = 2.1 on Tuesday
```

The score behaves like money in a fair game. It starts at 1, and if nothing changed, its average stays 1. If more than one player in twenty reached 20, the average would be above 1. So at most one in twenty does.

For a share, two counts give the variance. For money spent, the database keeps a third sum: each person's total, squared. Squares are added per person, never per order.

For our four shoppers, that's 2,500 for Rui and 400 for Mei. By order it would be 400, 900 and 400, which adds up to 1,700, not 2,900. People would seem to differ less than they do, and a lucky lead would look real.

Some practical points:

- One cart of 50,000 euros can swamp a day, so the plan caps each person's total.
- The formula can't be trusted on a handful of cases. So there's no score before the two variants have ten orders between them, or ten failed payments for that guardrail.
- A planned size that's far off costs time, never the promise.
- Five guardrails that share one in twenty get one in a hundred each, so their line is 100.

### How big was the win, and what if it ran on? {#after-the-end}

A test that stops early tends to stop on a lucky high. So the lead on that day is usually more than the true one. Report the range, not the lead.

To learn what lasts, keep a small share of shoppers on the old page for some weeks after launch. That group is a **holdback**. Its gap to everyone else shows whether the gain stays once the button is no longer new.

On day 14, Dana asks for two more weeks. With this test that's safe, because its promise holds whenever she stops. But a change a tenth the size needs about a hundred times the shoppers. That's years of cart visitors, for a rise nobody would notice.

### Other ways, and other kinds of experiment {#other-ways}

- **Fewer shoppers.** Compare each shopper with how they behaved before the test. What their past predicts is noise, and taking it out narrows the range.
- **Only those who could notice.** If the change is deep in the page, count only shoppers who reached it, marked the same way in both variants.
- **Ratios,** such as money per order. People still are the unit, so keep both totals per person, and work out the noise from the pair.
- **Three or more variants.** Compare each with old. They share the one in twenty, so each needs more shoppers.
- **Shoppers who affect each other,** as in a marketplace where one buyer takes another's item. Split by city or by week. There are far fewer units, so ranges are wide.
- **One person on two devices.** Use the account as the id once they sign in, or they count as two.
- **A query every few minutes** in a warehouse, a large database for analysis. At a hundredth of our traffic, it's the better choice: far fewer parts, and new metrics are free.
