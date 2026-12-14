## The question {#question}

People like and watch videos, posts and articles in an app. Each item's page shows how many likes and views it has. Design the service that counts them, for millions of items. A viral item can gain a million likes in an hour, and a total shown must never go backwards.

{{figure: question}}

We'll follow one viewer and one item all the way. Noor likes Ines's video, Paper Boats, on her phone, then changes her mind on her laptop. She watches it twice, and her phone sends one view report twice.

Here's one problem to keep in mind. Paper Boats's page shows 12,400 likes, as {{fig:bot-likes}} shows. Then moderation finds that 2,000 came from a bot farm, a batch of fake accounts run together.

Those likes must come out of the count, and the public number may never fall. What should the page show? Step 9 answers it.

{{figure: bot-likes@shown}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What is a like? Can it be taken back? | One per signed-in person per item. They can unlike, and like again. |
| What is a view? | A playback that the player service says qualifies. Watching again counts again. A report sent twice for one playback counts once. |
| Who decides a like is fake? | A moderation service marks bot accounts. Spotting them isn't ours, but we take their likes out of the count. |
| If fake likes come out, may the public number drop? | No. It never goes backwards. Ines's creator dashboard shows the valid count, with fake likes out. |
| How fresh must the numbers be? | Noor sees her own like at once. The public total may trail by a few seconds. |
| Once we've told Noor her like is saved, may we lose it? | Never. |

So the counter records likes, which can be taken back, and views, one per playback. It shows each item's two totals, with repeats and fake likes taken out.

It has to keep up with {{views_day}}, {{likes_day}} and {{reads_day}}. One viral item may get {{viral_likes_hour}}, and a burst of {{stress_views}}.

A like or a view gets its answer within {{write_deadline_ms}}, and a page's lookup within {{read_deadline_ms}}. In normal running, public totals catch up within {{fresh_s}}. A total held up after likes come out waits longer, as step 9 explains.

We're not building bot spotting or the player service. Unique viewers, rankings and creator payments are out too. One region, a group of data centers in one part of the world, takes the writes. Others read copies.

## The numbers that matter {#numbers}

Four numbers decide this design. Each comes back in the step it decides.

- At peak, the busiest second of the day, likes, unlikes and views come to {{peak_events}}. That's five times the day's average, and it sets how many machines write and count.
- Pages look up totals {{peak_reads}} at peak. So a page must read one ready total, and never add anything up.
- The viral hour is {{viral_like_rate}} on one item. That's under a third of what one database row takes, so on its own it breaks nothing.
- The burst on one item is {{stress_views}}. No single row, and no single machine, takes that.

## Step 1: Show a like count and a view count {#one-row}

Every item's page shows its likes and views. Start with the least that does that.

> Think first: What's the least we can build that shows a like count and a view count on every page?

Keep a table in a database, with one row per item, holding its like count and its view count. Apps send each like and view to our API servers, the servers that take requests from apps. When Noor likes Paper Boats, an API server runs one update.

```sql
-- Noor likes Paper Boats
UPDATE items SET likes = likes + 1 WHERE item_id = 'paper-boats';
-- someone watches it
UPDATE items SET views = views + 1 WHERE item_id = 'paper-boats';
```

The page reads the row. {{fig:item-row}} shows the table, and Noor's like landing in it.

{{figure: item-row}}

The database does the add as one step. It locks the row, so no other write can touch it, adds one and lets go. So two likes at once both count. If the server read the count and wrote it back, two servers would both read 41 and both write 42.

Counting a table of likes on every page load also works, until a viral page counts a million rows each time.

The row costs almost nothing: one write per action, one read per page. But it counts requests, not likes. Noor's phone sends a like, loses the reply, and sends it again. The count goes up twice.

## Step 2: Count each person's like once {#like-state}

Here are Noor's like requests on Paper Boats, in the order they arrive. At 10:00 her phone sends a like, loses the reply, and sends it again. At 10:01 she unlikes on her laptop. At 10:02 one more retry from the phone finally arrives.

> Think first: Noor's phone resends a like whose reply it lost, and she unlikes on her laptop. How do we count her once?

Adding one per like and taking one per unlike counts 2, as {{fig:like-requests}} shows. She has no like at all.

{{figure: like-requests@plus-one}}

Ignoring a second like from the same person doesn't fix it. After an unlike she may like again, and that one must count.

A like isn't something to add up; it's a state. Noor either likes Paper Boats or she doesn't. So keep a row per person and item, on or off.

The item's count moves only when that row flips, in the same transaction as the flip. A transaction is a group of writes that the database saves all together, or not at all.

That catches the resend, since the row is already on. But the late retry turns the row back on after her unlike. Now the count says 1, and she unliked last.

{{figure: like-requests@second-count}}

So the row also keeps a revision, a number that goes up on every change. A request says the state it wants and the revision it saw.

- If the row is already in that state, nothing changes, and the answer is "done".
- If the request saw the latest revision, the row flips, the revision goes up, and the count moves.
- If it saw an older revision and the state differs, it's refused, and the app shows Noor the current state.

Noor's very first like finds no row, so the server first adds one, off at revision 0.

```sql
-- the late retry: "on, saw revision 0"
UPDATE likes SET liked = true, revision = revision + 1
WHERE person_id = 'noor' AND item_id = 'paper-boats'
  AND revision = 0 AND liked = false;
-- no row matches: it's at revision 2, so the request is refused.
-- when a row does flip, the same transaction moves the count:
UPDATE items SET likes = likes + 1 WHERE item_id = 'paper-boats';
```

Walk her four requests through it. "On, saw 0" turns the row on at revision 1 and adds one, and its resend is "done". "Off, saw 1" turns it off at revision 2 and takes one away. The late "on, saw 0" is refused.

{{figure: like-requests@third-count}}

The count is back where it started. A request that can arrive twice and still leave things as if it came once is **idempotent**: safe to repeat.

The other common answer gives each request an id and drops repeats. A retry reuses its id, so it's caught. But a different tap, made before her unlike and delivered after it, has its own id and turns her like back on.

Noor's own heart is read from her row, so she sees her like at once.

The price is a row per person and item, kept even when off, so a late request still meets its revision. And views don't fit this: a view has no state, and Noor may watch twice.

## Step 3: Count a view once per playback {#view-ticket}

Noor watches Paper Boats at 9:00. The report times out, and her phone sends it again. At 20:00 she watches it again. That's two views.

> Think first: Noor's phone sends one view report twice, then she watches again. Which reports count?

Adding one per report says three. A row per person and item, as for likes, says one, which counts viewers, not views. {{fig:playbacks}} shows both.

{{figure: playbacks@per-person}}

We need something that names one playback. A random id from the app won't do, since anyone can send as many made-up ids as they like.

So the player service, which plays the video and decides that a playback qualifies, gives each playback a ticket. A ticket holds an id, the item and an expiry time.

It's signed: stamped with a code made from a secret key, a value only the player service and our servers hold. Changing the ticket breaks the code, so no one can forge one. Noor's phone sends the ticket with its view report.

We keep a receipt for each ticket, in a table where a ticket id may appear only once. The first report writes the receipt and adds one, in one transaction. A second report of the same ticket finds the receipt, and adds nothing.

{{figure: playbacks@signed-reports}}

The ticket id is an **idempotency key**: an id a request carries, so that a repeat of it can be spotted and ignored.

Receipts can't pile up forever. A ticket lives {{ticket_days}}, so we keep receipts {{receipt_days}}, then drop them. A report on an expired ticket is refused, judged by our server's clock, not the phone's, so none can come back for a dropped receipt.

That bounds the storage at {{receipt_storage}}, with three copies. Keeping every ticket id forever would grow without end.

A ticket proves that a playback happened once, not that a person watched. That stays the player service's call.

Each view still adds one to its item's row, with its receipt. That's fine for most items, but not for one everyone watches at once.

## Step 4: Answer before the total moves {#count-later}

Paper Boats goes viral. Start with the likes: {{viral_likes_hour}} is {{viral_like_rate}}.

One row takes about {{row_rate}}, since each add holds its lock for about a millisecond. So the viral hour's likes fit one row.

The views don't. In its burst, Paper Boats gets {{stress_views}}, as {{fig:row-load}} shows. Every view's transaction queues for the same row's lock. The line grows by tens of thousands each second, and Noor waits far past {{write_deadline_ms}}.

{{figure: row-load}}

> Think first: One row takes about {{row_rate}}, and Paper Boats gets {{stress_views}}. What changes?

A bigger machine changes nothing: the limit is one row's lock. Adding up views in the API server's memory and answering at once is fast. But a server that restarts loses views we told Noor were saved.

Splitting each item's total over many counter rows does work. Give Paper Boats a few counter rows on every database, and add to one with each receipt. Each view counts once, with nothing new to build. But every view still waits on a lock, and every page adds the rows up.

We take the total out of the request instead. The request's transaction writes only the like row, or the receipt, and answers. The total is counted a few seconds later.

For that, each saved action becomes an event: a short message saying what happened, such as "Noor's like on Paper Boats turned on". The API server puts each event on a **log**, such as Kafka, a widely used one. A log is a list of messages that only grows. Each reader works through it at its own pace, and can read it again.

The log is cut into partitions, slices that are each read in order by one machine. For now, an event goes to the partition its item picks, so all of Paper Boats's events land in one.

Counting workers read the partitions. A worker adds up a second of events per item in memory, then writes each total once a second to a counting store, a database of totals. Pages read their totals there.

{{figure: one-second}}

However many views Paper Boats gets, its total now takes one write a second. That beats the split rows: no busy row to lock, events that can be read again to fix a total, and counting that grows and fails apart from requests. The price is two new problems.

The like rows and receipts still take writes: {{burst_events}} at peak, with a burst. One database takes about {{db_writes}}. So we split the rows over shards, separate databases that each hold a share. The next step counts them.

A like row goes to the shard its person picks, so all of Noor's likes sit together. A receipt goes to the one its ticket id picks. Picking means a hash, a function that turns an id into a number naming a shard. Paper Boats's burst lands a little on every shard.

A machine can die just after it answers. So a write counts as saved only once a second machine holds a copy, in the database, the log and the counting store alike. Go deeper says what it costs.

Counting later costs freshness: the public total trails each action by a few seconds, though Noor's heart doesn't. And every event of Paper Boats reaches one worker, which step 7 takes up.

First, a gap. An action is now two writes, to two systems, and a crash between them loses the count.

## Step 5: Never lose a saved like {#outbox}

Noor's like row is saved. Then the API server dies, before it puts the event on the log. Her heart is filled, but Paper Boats's count never moves, as {{fig:lost-like}} shows.

{{figure: lost-like@crash}}

> Think first: The server saves Noor's like, then dies before logging the event. What makes sure it's counted?

Writing to the log first has the opposite gap: the save can fail after the event is out, so a refused like gets counted. Retrying the log write doesn't help either. A server that has died retries nothing.

So write the event into the database too, in an outbox table, in the same transaction as the like row. It sits on the same shard as the like row or the receipt. Either both are saved, or neither is.

A relay, a small worker beside each shard, reads the outbox rows not yet sent. It sends each one to the log, then marks it sent.

{{figure: lost-like@second-run}}

This is a **transactional outbox**: a table the event is written to in the same transaction as the change, and sent on from there.

If the relay dies between the send and the mark, it sends the row again on restart. So an event can reach the log twice, but never zero times. Sent rows are cleared after a day.

It costs writes. Each action now takes {{writes_per_action}}: its own row, the outbox row, marking it sent, and clearing it. At peak with a burst, at half load, that's {{db_shards}}.

If the log is down, the outbox grows. Likes and views are still saved and answered, and public totals stand still until the log is back.

That leaves repeats. The relay can send an event twice. And a counting worker can add a batch, die before it notes how far it read, and read the batch again.

## Step 6: Count each event once after a crash {#apply-once}

A counting worker adds a batch to the totals, then dies before saving its position, how far it has read in the log. Its replacement starts from the old position and adds the batch twice.

{{figure: reread@twice}}

Further along the log, the relay resent Noor's view event, so that counts twice too.

> Think first: A worker adds a batch, then dies before saving its place. What does its replacement do?

Saving the position after the totals leaves the same gap. Saving the totals and the position in one transaction fixes the replacement.

It doesn't fix the relay's resend. A saved position only says how far a worker got. The resend lands later in the log, past that point, so to the worker it looks new.

So the worker also records what it applied, the events it has already added. In one transaction on the counting store, it adds its batch to the totals, records what it applied, and saves its position.

- A view is recorded by its ticket id. A view whose ticket id is already recorded adds nothing.
- A like is recorded as its person and item's latest revision, and whether it's counted. An event no newer adds nothing. A newer one adds the difference: one up, one down, or nothing.

{{figure: reread@third-run}}

The like rule also keeps order: when an older event comes late, it can't undo a newer one. Like states are kept for good, as the like rows are.

The save succeeds only if the saved position is still the one the worker started from. A worker that stalls and wakes after its replacement took over finds the position moved, and its save fails.

Each event may arrive more than once, yet it changes the count **exactly once**: once in effect, however often it's delivered. Dropping repeats only at the API wouldn't do, since the relay and the workers make repeats of their own.

The price is storage and writes. Applied view ids are kept {{id_days}}, twice the log's life, for a reason Go deeper gives. That's {{applied_storage}}.

One counting-store shard takes about {{store_rows}} in batches, so the peak with a burst needs {{counting_shards}}, at half load.

That leaves step 4's problem: every event of Paper Boats still goes to one worker.

## Step 7: Spread one viral item over many workers {#lanes}

The log is split by item. So all of Paper Boats's {{stress_views}} go to one partition and one worker. One worker takes about {{worker_rate}}.

{{figure: one-worker@one}}

> Think first: Every event of Paper Boats goes to one worker, {{hot_worker_ratio}} what it takes. How do we spread it without losing the check for repeats?

Adding workers doesn't help: Paper Boats still lands on one. Adding views up at the API servers would shrink the stream. But a sum carries no ticket ids, so a resent report would count again.

The check for repeats needs one thing: every copy of an event meets the same worker. It doesn't need an item's events together. So split the log by the event's own id: the ticket id for a view, the person and item for a like.

The field that picks an event's partition is its **partition key**. A resend has the same key, so it lands where its first copy did. But Paper Boats's events now spread over every partition.

{{figure: split-events}}

Each partition keeps its own subtotal for each item it sees, called a lane. Its worker writes the lane once a second, in the same transaction as before. Paper Boats's total is the sum of its lanes.

Everything one partition keeps sits on one shard of the counting store: its lanes, applied ids, like states and position. So the save stays one transaction.

Now size it. At peak, with a burst, events come to {{burst_events}}.

We run {{partitions}}, each with its own worker. Each carries about {{partition_load}}, half of what it takes.

{{figure: one-worker@spread}}

What this costs: a busy item has up to one lane per partition, and its total is a sum. No page should do that sum.

## Step 8: Serve one total to every page {#publish}

Pages look up totals {{peak_reads}} at peak, each inside {{read_deadline_ms}}.

Each lookup would add up every lane of its item: up to {{partitions}} reads for one number.

> Think first: {{peak_reads}} lookups, and each total is a sum of lanes. What does a page read?

Add the lanes once, not once per page. A publisher is a worker that adds up lanes; one owns each item, picked by its item id. When a counting worker saves, the same transaction puts each item it changed on a changed list. Once a second, each publisher reads the list for its items.

For each listed item, the publisher adds up the lanes and saves one record: its totals and a version, a number that goes up by one each time. Then it copies the record to a **cache**: a fast in-memory store that keeps ready answers, so they aren't worked out again.

{{figure: records@sum}}

Each list entry carries a change number that every save bumps. The publisher removes an entry only if that number hasn't moved, so a save that lands mid-publish waits for the next round. The list is saved rows, so it survives a publisher restart.

Pages read records through read servers, which keep each one for a second. A miss, a record they don't hold, goes to the cache, then to the saved record. If the cache is lost, each read server lets one lookup per item refill it while the rest wait.

Order matters. A slow write of an older record can reach the cache after a newer one, and the number would go backwards. So the saved record and the cache each take a record only if its version is newer, checked and written as one step.

{{figure: records@late-write}}

Read servers can still differ by a second. So the app keeps the highest version it has seen for each item on screen, and a refresh never shows Noor a lower number. A new device may still see an older copy.

Freshness pays for this. A public total trails its action by up to {{fresh_s}}: a second each in the worker, the publisher and a read server, with room to spare.

One read server takes about {{read_node_qps}}, so {{read_servers}} cover the peak at half load.

Now the problem from the start returns. Moderation marks a bot farm's likes on Paper Boats, and taking them out makes the total fall.

## Step 9: Remove fake likes without going backwards {#never-backwards}

Paper Boats shows 12,400 likes, and new likes have slowed to a trickle. Moderation finds that 2,000 came from a bot farm. The real count is lower, and the public number must never fall.

{{figure: bot-likes@shown}}

> Think first: Paper Boats shows 12,400, and 2,000 likes are fake. The public number may never fall. What does it show?

First, how a fake like comes out. Moderation's mark is a flag saying an account is a bot. A like row keeps the person's on or off apart from that mark, and counts only when it's on and unmarked.

Moderation first lists the bot accounts, so their new likes are written already marked. Then it sweeps their existing rows, one shard per account, since rows are split by person. The other order would miss a like made mid-sweep.

Each row is marked in the same kind of transaction as a like: the revision goes up, and an event goes into the outbox. Counting sees the like stop counting, and takes one off. If moderation got one wrong, unmarking is just another row change.

So the count with fake likes out falls to 10,400, and showing it breaks the rule. Never taking fake likes out leaves Ines's count wrong for good. Adding every removed like back on keeps it moving, but too high forever.

Keep two numbers instead, each with one name and one job. The publisher saves both in the record.

| Number | What it is | Where it shows |
|---|---|---|
| Valid total | what counting says, fake likes out; it can fall | Ines's dashboard |
| Shown total | the larger of the last shown total and the valid total | the item's page |

{{figure: bot-likes@both}}

The shown total is a **high-water mark**: the highest value shown so far, which the shown number never drops below. Here it stays at 12,400, while the valid total is 10,400.

The cost is real. While the shown total sits above the valid one, the public number stands still. Even a busy item waits for 2,000 new likes before it moves, and Noor's like doesn't change it.

An ordinary unlike is held the same way: the page stays, and the dashboard drops by one. So whenever the valid total is below the shown one, the public total trails by more than {{fresh_s}}. "Never backwards" and "exact" can't both hold, so we say which number is which.

Removal fixes the likes moderation names. A bug in counting itself is another matter.

## Step 10: Fix a wrong total while likes keep coming {#rebuild}

A counting release has a bug. From 9:10 it adds each view of Paper Boats twice. We ship a fix at 10:00, but the total is still too high, and new views keep coming.

> Think first: A bug counted an hour of views twice, and views keep coming. How do we get the right total?

Scanning the receipts and like rows, then overwriting the total, goes wrong. Actions land while the scan runs, so totals change under it, and some get counted twice or lost. Receipts only go back {{receipt_days}}, too. Subtracting a guess has nothing to check it against.

The log still holds every event, for {{log_days}}. So count them again, from counting's state just before the bug. The counting store keeps a full copy taken each day, and a history of every change since. From those it can rebuild its state at any moment, positions included.

1. Rebuild counting's state as it was at 9:00 into a shadow copy: a second set of workers and lanes that no page reads.
2. Run the fixed code over every partition of the log, from the positions saved at 9:00. It reads fast, since it's only catching up.
3. When it catches up, compare the two at the same log position. Unaffected items match. Paper Boats is lower, by the views the bug doubled.
4. Hand over one partition at a time. Stop the live worker at a position, let the shadow reach it, and make the shadow's state the live one. The old worker is shut out as in step 6.

{{figure: bug-hour}}

Running saved events through the counting code again, from a known starting point, is a **replay**.

Why the same log position? The live counters keep moving. Compared at different places, the two would differ by whatever arrived in between, and the bug would hide in that gap.

Paper Boats's next record takes the next version, so caches accept it. Step 9's rule now applies to views: the shown view total holds its high, and real views have to catch up with it. Ines's dashboard is right at once.

The cost is the store's history and the log, both kept {{log_days}}. A bug found later can't be replayed; it gets a correction entered by hand, with its reason noted.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Noor liking Paper Boats. Her row and its event are saved together, and the relay, a worker and a publisher carry it to the record.

{{figure: flow-like}}

The second is Noor watching, then someone loading the page. The read never waits on counting.

{{figure: flow-view}}

Here's what each part keeps, and for how long.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what a like and a view are, counting each once across crashes, and the viral item. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a like and a view are, fake likes, never backwards, how fresh |
| 5 | Steps 1 to 3: the row, like states with revisions, view tickets |
| 15 | Steps 4 to 6: counting later, the outbox, counting each event once |
| 10 | Steps 7 and 8: lanes for the viral item, one cached record per item |
| 10 | Steps 9 and 10: two totals, and rebuilding a wrong one |

Do each sum where it decides something: the viral hour against one row, the burst against one row and one worker, and the reads.

Expect a push on one of these. Go deeper answers each.

- Most items get a few views a day. Do they need lanes?
- A feed shows twenty items. How does Noor see her own hearts?
- A database machine dies just after it answers. Is the like lost?
- Counting stops for an hour. What do pages show?
- When can counting forget a view's id?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, and let each retry, crash and number break it.

1. A like is a state: a row per person and item, with a revision a request must have seen.
2. A view is a playback: a signed ticket, and a receipt per ticket.
3. A burst on one row: save the action, log an event, count later in batches.
4. A crash between two systems: an outbox row in the same transaction, and a relay.
5. Repeats after crashes: totals, what was applied and the position, saved together.
6. One item on one worker: split the log by event id, a lane per partition.
7. Many reads: one versioned record per item, cached, never older than what's held.
8. Fake likes: a valid total, and a shown total that never falls.
9. A counting bug: rebuild the old state in a shadow, replay the log, compare, hand over.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Fewer lanes for quiet items {#hot-cold}

Split by event id, even a quiet item gets a lane on every partition one of its events reached, and its publisher reads them all. Most items are quiet, so most of that reading is waste.

So split a quiet item's views by its item id, and only a busy one's by ticket id. Likes never switch. A like's state lives on the partition its person and item pick. Sent elsewhere, an unlike would meet no state, subtract nothing, and leave the like counted for good.

When a worker sees an item pass a set rate, it lists the item as busy from a moment a few seconds ahead. Each event carries the time its outbox row was written. The relay sends a view by item id if it was made before that moment, and by ticket id after.

{{figure: busy-item}}

A resend is the same outbox row, with the same time, so it still meets its first copy. The old lane stays, summed with the new ones. Going back to quiet works the same way.

A relay must learn each moment before it arrives, or a resend could take the other key and miss its first copy. So a relay that hasn't reloaded the busy list within the last second stops sending until it has.

Adding partitions moves keys too. Before new partitions take events, the applied ids and like states their keys now pick are copied over, and relays switch at a set moment.

### Your own hearts on a feed {#own-heart}

A feed shows about twenty items, each with Noor's own heart. Like rows are split by person, so one query on her shard reads all twenty. It runs on a copy, which may trail by a second, so the app keeps her latest taps on top.

The number beside her heart is the public total, which trails her like. So when she likes, the app adds one to the number it shows. It never subtracts; after an unlike it keeps what it shows.

When a newer record arrives, the app shows the larger of its own number and the record's. So her tap moves the count, and the number never drops. The added one is a guess, until a record that counts her like replaces it.

### A database machine dies {#machine-dies}

Each shard has one machine that takes writes, and copies on others. Say it answers Noor, then dies before copying her like. A copy takes over without it, and a like we called saved is gone.

The fix is **synchronous replication**: a write is copied to a second machine before the first one answers. It adds a millisecond or two, well inside {{write_deadline_ms}}. With three copies, one can be down and writes still find a second.

The log works the same way: the relay marks a row sent only once two copies hold the event. So does the counting store. A copy that took over without the last saves would hand out lower totals under versions caches already hold, and pages would freeze.

### Counting stops for an hour {#stall}

Say a bad release stops the counting workers for an hour. Likes and views are still saved and answered, since requests never wait for counting. Events pile up in the log, which keeps them {{log_days}}.

{{figure: stall}}

Pages keep showing the last records, each with the time it was saved, so the app can show a total's age.

When counting comes back, workers read at their full rate, twice the peak load. An hour behind at peak takes about an hour to clear, much less at a quiet time. Totals jump forward, never back.

### When counting may forget a view id {#forget}

Counting keeps applied view ids for {{id_days}}, not the ticket's life of {{ticket_days}}. How old a ticket is doesn't limit when its event can return.

A relay paused for days sends old rows late. A replay reads old events again. A database restored from a backup, a copy taken earlier, may hold outbox rows marked unsent that were sent.

So a relay that finds an unsent row older than the log's life stops and raises an alert. Every copy of an event then enters the log within {{log_days}} of its making, and stays one more log life. Ids kept twice as long outlive every copy.

### A like and an unlike out of order {#order}

Revisions keep order at both ends. At the source, a request that saw an old revision is refused. In counting, an event no newer than the last applied revision adds nothing.

A moderation mark can race Noor's own unlike on one row. The database runs one transaction, then the other, and each bumps the revision and sends an event. Both land on one partition, keyed by her person and item. Even if they arrive swapped, the worker applies the newer and skips the older.

### Other ways {#other-ways}

A public number allowed to fall is the simplest: show the valid total, and accept the odd drop.

A floor kept only within one visit lets the app hold the highest number it has shown. It stops drops on a refresh, but not across devices.

Unique viewers need a different count. An approximate one, such as HyperLogLog, keeps a small summary per item that estimates how many different people watched, within a percent or two.

Likes taken in several regions need each person's like row to have one home region, so the revision check holds. Each region counts its own events, and an item's total adds the regions' lanes.
