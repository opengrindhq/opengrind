## The question {#question}

Larkline is a logistics company. Its trucks and staff carry devices that send their position every few seconds. Dispatchers watch them on a big map, and managers look back at old routes. Design the system that takes the positions in, shows where every truck is now, notices one that goes quiet, and keeps every route for review.

{{figure: question}}

We'll follow one truck all the way. Mira drives for Larkline, and Tomas, a dispatcher, watches her on his board.

Here's one problem to keep in mind. We'll number Mira's positions as she goes, and call each one a point. At 9:00 she drives into the harbour tunnel. Her device has no signal, so it keeps points 41 to 100.

At 9:05:05 she comes out. The device sends point 101 first. Then it sends the backlog in one batch, newest first, down to 41.

{{figure: backlog@arrival}}

Once the last of them has landed, where does Tomas's board show her? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many devices, and how often? | About {{devices}}. While connected, each sends a position every {{ping_s}}. About {{active_share}} are connected at a time. |
| How old may the board be? | A few seconds. Work out what your design gives, and say whether it fits. |
| What does a device do with no signal? | It keeps its newest {{offline_min}} of positions. When signal returns, it sends its newest first, then the rest in one batch, newest first. |
| Can many come back at once? | After a depot outage, {{reconnect_share}} of the fleet can come back inside {{catchup_window_s}}. |
| Who watches? | About {{dispatchers}}, each with a board of about {{board_devices}}, refreshed every {{map_refresh_s}}. They pan and zoom. |
| What does silent mean? | No contact for {{silent_after_s}} is shown as stale. Gaps of minutes are normal. You decide when it's worth an alert. |
| What history do we keep? | Every position for {{hot_days}}, then one a minute, for {{retention_days}} in all. Review is by device and day. |

Done well, a late batch never moves a truck back, and a repeated batch adds nothing. A short gap is not an alert, and a broken pipeline is one alert, not thousands.

We're not building routing, arrival times, alerts for leaving an area, driver chat, device firmware, map drawing or billing.

## Step 1: Store every position and draw the newest {#one-table}

Tomas wants to see where Mira is now. A manager wants to replay her day later. Start with the simplest design that does both.

> Think first: What's the simplest way to show where Mira's truck is now, and replay her day later?

Mira's device sends each position to an ingest server, a server whose job is to take positions in. It inserts one row into a positions table: device, time, latitude and longitude. The time is the one the device wrote on the position when it took it.

{{figure: position-table}}

Every {{map_refresh_s}}, Tomas's board asks a map service, the server that answers boards, for the newest row of each truck on it. `DISTINCT ON` keeps one row per device: the first in the order asked for.

```sql
-- Tomas's board: the newest row of each truck on it
SELECT DISTINCT ON (device) device, time, lat, lon
FROM positions
WHERE device IN (:trucks_on_board)
ORDER BY device, time DESC;
```

A replay reads one device's rows for one day, in time order.

```sql
-- A manager replays Mira's Tuesday
SELECT time, lat, lon
FROM positions
WHERE device = 'Mira' AND time >= :tuesday AND time < :wednesday
ORDER BY time;
```

An index on device and time, a sorted list the database keeps beside the table, makes both reads quick. Positions are **time-series data**: values stamped with a time, and added in time order. Reads ask for the newest, or for a stretch of time.

Keeping only each truck's newest position would be smaller, but the replay would have nothing to read.

That's fine for a small fleet. But every refresh hunts the newest row of every truck on the board, in a table that only grows. At our size, those reads land on the store that holds every position.

## Step 2: Serve every board's refresh {#board-reads}

At our size, {{dispatchers}} watch boards, each refreshing every {{map_refresh_s}}. Each refresh asks for the newest row of every truck on that board.

> Think first: Boards need {{entry_reads}}. Should they come from the table that holds every position?

Work it out. That's {{map_reads}}, each with {{board_devices}}, so {{entry_reads}}.

One database reads about {{db_reads}}, each a lookup of one truck by its id. And this one also takes {{ingest_qps}} of new rows.

{{figure: read-load}}

| Option | Verdict |
|---|---|
| Copies of the table share the reads | Works at a cost: {{db_for_reads}}, each holding all of history, to answer from a few megabytes |
| A second table, one row per truck, replaced at each report | Works at a cost: small, but still {{db_for_reads}} of reads beside the writes |
| Each truck's newest position kept in memory | Our pick |

The board only ever wants one small thing per truck, so keep it apart. A **cache** is a fast store in memory that keeps answers ready, such as Redis. Ours holds one entry per truck, its newest position: {{cache_bytes}} for the whole fleet.

The ingest server now does two writes: it inserts the row and sets the truck's entry. The board reads entries, never the table. For now, a board shows a fixed team of trucks, read by their ids.

One cache node, one server running the cache, reads about {{cache_ops}}. We plan to use {{target_util}} of it, leaving room for a busy minute or a lost node.

So we run copies, each holding every entry. The main copy takes every write. The others serve the boards and replay those writes, so we size them on what's left after the busiest writes, from step 4. That's {{read_nodes}} in all, with a spare.

In return, each truck's newest position now lives in two places. And the board copies trail the main one by a moment, so one that takes over after a crash can miss the last few positions. The truck shows a few seconds back until its next report, {{ping_s}} later.

But dispatchers don't watch a fixed team. Tomas pans and zooms.

## Step 3: Show only the trucks in view {#zoom}

Tomas zooms into the harbour. The board must show whatever trucks are in view, and the cache knows trucks only by id.

> Think first: Tomas zooms into the harbour. How does the map service find the trucks in view without reading them all?

The plain way reads every entry and keeps the ones in view. That's all {{devices}} on every refresh: {{all_reads}}, against {{cache_ops}} for a node. Nearly all of that work is thrown away.

{{figure: viewport@fleet}}

So cut the map into fixed squares. Each square has a name, a **geohash**: a short code for a square of the map, where a longer code names a smaller square. A square a few kilometres across suits a city.

The cache now keeps two things. Each truck's entry names its square. And each square keeps the set of truck ids in it.

{{figure: viewport@squares}}

A refresh reads the few squares its view covers. Then it reads the entries of the trucks listed, all in one request to the cache.

When Mira drives into a new square, three things change: her entry, the new square's set and the old one's. The cache runs all three as one script, a short program it runs with nothing else in between. So a reader always finds her in exactly one square.

| Option | Verdict |
|---|---|
| Read every entry, keep the ones in view | Breaks: {{all_reads}}, for a small part of the fleet |
| Ask the table for rows inside the view | Breaks: it puts the boards back on the table step 2 moved them off |
| A tree of positions that splits crowded areas | Works at a cost: it reshapes as trucks move, at every report |
| Fixed squares, each listing its trucks | Our pick |

A board follows about {{board_devices}} trucks, but a view zoomed far out can hold the whole fleet. So past {{board_devices}} in view, the board draws a count per square instead of dots. The cache keeps those counts beside the sets.

Crossing an edge now costs two more writes, inside that script. A crowded depot makes one square large, so it can be cut finer there.

Every position is still written straight to two stores before Mira's device gets its answer. That's about to matter.

## Step 4: Take the flood after an outage {#reconnect-surge}

A depot's network fails for {{offline_min}}, then comes back. Every device there has a backlog, and they all send it at once.

> Think first: {{catchup_qps}} arrive after an outage. What should the ingest server do with them before it answers?

Work out the flood. {{reconnect_share}} of the fleet comes back inside {{catchup_window_s}}, each with up to {{buffered_pings}}.

That's {{catchup_qps}}, or {{surge_over_steady}} the steady {{ingest_qps}}.

Outages don't wait for quiet hours. At a shift start the rate is already twice the steady one, {{peak_ingest_qps}}. Together that's {{worst_qps}}, and one table writes about {{db_writes}}.

{{figure: surge}}

Today the ingest server answers only once both stores have the rows, so the table's pace sets every device's wait. A device that hears nothing in time sends the same batch again, and the flood grows.

{{figure: slow-store}}

| Option | Verdict |
|---|---|
| Keep writing both stores before answering | Breaks: the table can't take the surge, and resends make it worse |
| Answer first, write from memory after | Breaks: a server that crashes loses positions it already told the device were safe |
| A log in front, read by the stores at their own pace | Our pick |

So the ingest server stops writing the stores itself. It appends each batch to a **log**, such as Kafka. A log is a list of messages that only grows. Each reader works through it at its own pace, and can go back and read it again.

The log is split into partitions, slices that each keep their own order. Each batch carries its device id as a key, and the key picks the partition. So all of Mira's positions sit in one partition, in the order they arrived.

The ingest server answers once the log holds the batch on more than one machine. Only then does the device drop those positions from its buffer. If the server crashes first, the device still has them, and sends again.

Two readers take it from there. The latest updater, a job reading the log, keeps each truck's entry and squares in the cache. The history writer, a second reader, inserts the rows into the table. After the surge, the writer catches up in {{drain_min}}, and the board doesn't wait for it.

We size the ingest servers for a shift start and a surge together. One takes {{server_qps}}, and we plan to use {{target_util}}, so that's {{ingest_servers}}, one of them spare. Past that, a server answers "try later" with a wait. Each device adds a random spread to the wait and keeps buffering.

A log is one more thing to run, and the board now trails it. Follow one position to the screen.

{{figure: road-to-screen@poll}}

It waits up to {{ping_s}} to be sent. Then it spends about {{pipeline_s}} in the pipeline: the ingest server, the log and the updater. Then it waits up to {{map_refresh_s}} for the next refresh.

That's {{worst_lag_s}} at worst, and about half that for a typical position. The typical case fits "a few seconds". The worst case is a stretch, so we'd confirm it with Larkline.

Now Mira comes out of the harbour tunnel. Her backlog reaches the updater after her newest point.

## Step 5: Never move a truck back in time {#out-of-tunnel}

Here's the problem from the start. Mira leaves the tunnel at 9:05:05. Her device sends point 101, then 100 down to 41.

> Think first: Mira's device sends point 101, then 100 down to 41. What should the board show when the last one lands?

It should show 101, where she is. Step 1's query got this right, since it picked the newest row by time. The cache broke it: the updater sets each entry as the point arrives, so the last to arrive wins.

{{figure: backlog@newest}}

Applied in arrival order, Mira ends at point 41, where she entered the tunnel five minutes back. Her next report, {{ping_s}} later, would fix it. But if she loses signal again, or switches off at the depot, she stays there.

Picking the latest device time works only while the device's clock is right. A device that starts before its clock is set stamps the wrong day, and its truck jumps into the past or the future.

So the device numbers its own positions. Each one carries a **sequence number**, a count one higher than the last. It also carries a boot id, which goes up each time the device starts, since a restart sets the count back to one. A point is newer if its boot id is higher, or the same with a higher count.

The updater replaces an entry only if the point is newer. It can't read the entry, then write. After a restart, two updaters can briefly read the same partition, and a late write could undo a newer one. So the compare goes into step 3's script, which already runs as one step.

```text
-- runs inside the cache, as one step
if the point's (boot id, count) is above the entry's:
    replace the entry
    if the square changed: add the id to the new square, remove it from the old
else:
    change nothing
```

{{figure: three-arrivals}}

Mira's entry holds 40. Point 101 arrives and beats it, so it replaces it.

Point 100 arrives, and doesn't beat 101, so it's skipped. So is every point after it, and her entry ends at 101. Since only a newer point moves her, an old one never drags her back into a square she left.

Nothing is thrown away. The history writer stores all of the old points, so her replay still shows the tunnel.

All this asks of the device is a count and a boot id. A device reset that loses its boot id looks old until it is enrolled again, registered with us as if new.

At the tunnel mouth, there's a second problem. The answer to Mira's batch never reaches her.

## Step 6: Make a repeated batch harmless {#sent-twice}

At 9:05:05 the log stores Mira's batch. But the answer is lost under a bridge. After {{resend_after_s}} with no answer, her device sends the same batch again.

> Think first: The log stored Mira's batch, but her device never heard back and sent it again. What keeps her route from holding it twice?

The log takes it, and the history writer inserts it. The table now holds points 41 to 100 twice. A report of her time on the road counts the tunnel twice.

{{figure: resend@doubled}}

The device can't simply never send again, or a lost answer would lose the batch. Ingest servers could remember recent batches, but that memory is shared across servers and lost on restart.

And repeats come from a second place. The writer notes how far it has read in the log only every so often. After a restart, it reads on from that note, so it sees some batches twice.

So key each history row by device, boot id and count. Those three name one position, and a repeat carries the same ones.

{{figure: history-rows}}

The writer inserts a row only if its key isn't there yet, in one statement. In the table, the count is the column `seq`.

```sql
-- point 41 of Mira's batch; the second copy changes nothing
INSERT INTO positions (device, boot_id, seq, time, lat, lon)
VALUES ('Mira', 7, 41, '09:00:05', 51.4102, -0.2214)
ON CONFLICT (device, boot_id, seq) DO NOTHING;
```

A write like this is **idempotent**: done twice, it leaves things as done once. The second copy of Mira's batch adds nothing, whoever sent it.

{{figure: resend@keyed}}

The latest view needs nothing new. A repeat is never newer than the entry, so the updater's script skips it.

Each insert now checks its key first, one lookup in the index. Meanwhile the table still grows by {{history_bytes_day}}, and review wants {{retention_days}} of it.

## Step 7: Keep a year of routes {#route-review}

A manager replays Mira's Tuesday. Every position is kept for {{hot_days}}, then one a minute, for {{retention_days}} in all.

> Think first: A manager replays Mira's Tuesday, and history is kept for a year, at full detail for a month. How do we store it?

Keeping every position for the year would take {{full_year_bytes}}, for detail nobody reviews after a month. Keeping fewer points for old data is **downsampling**. Here it means one point a minute per truck after {{hot_days}}.

{{figure: history-size}}

The hard part is the thinning itself. Each old day holds {{points_day}}, and all but one a minute per truck must go. Deleting them one by one means {{deletes_night}} a night, while the store takes every new write.

| Option | Verdict |
|---|---|
| Thin positions as they arrive | Breaks: the month of full detail is gone |
| Delete the extra rows from each old day | Works at a cost: hundreds of millions of deletes a night, beside every new write |
| Write a thinned copy, then drop the full day | Our pick |

So shape the store around days. History moves to a time-series store, split by day, with each day sorted by device, boot id and count. The day comes from the point's own time, so a resent point lands in the same day. The key now has four parts: day, device, boot id and count.

A replay of one truck's day is now one range read, a single read of rows stored side by side. It's about {{route_bytes_day}}.

Each night, a job thins the day that turned {{hot_days}} old the night before. The extra day lets most late points land first.

The job writes one point a minute per truck into a thinned copy of the day, keyed by day, device and minute. Then it drops the whole full day at once, which is cheap. Days older than {{retention_days}} are dropped whole the same way.

{{figure: route-detail}}

A point can come even later: a truck parked for weeks may send an old backlog. If its day is already thinned, the writer puts it in the thinned copy under its minute. If that minute already has a point, the first one stays.

A year is now {{history_total}} instead of {{full_year_bytes}}.

What we give up is detail: a corner taken between two kept points is cut. And a wrong device clock can file a point under the wrong day, though never scramble the order within one.

Now it's 11:20, and Mira's device goes quiet. When does Tomas need to know?

## Step 8: Notice a truck that goes quiet {#gone-quiet}

At 11:20 Mira drives through a cutting, a road sunk below the land, with no signal for two minutes. Then she's back.

> Think first: Mira's device has said nothing for two minutes. What should Tomas see, and should anyone be alerted?

Gaps like hers are normal. A device has about {{gaps_per_device_day}} a day. Across the fleet that's {{stale_per_min}}. An alert at the first missed report would ring all day, and dispatchers would learn to ignore it.

So use two limits. After {{silent_after_s}} without contact, a truck is stale: the board draws it grey, and nobody is alerted. After {{lost_after_min}}, it's lost, and that raises one alert.

{{figure: quiet-minutes}}

Every position doubles as a **heartbeat**, a regular message that shows a device is still alive. So "quiet" means no contact, and last contact needs a clock. The device's clock can be wrong, as step 5 showed.

So we use one clock of our own. When the log stores a batch, it stamps the batch with its own time. Last contact is that stamp on the device's latest batch.

The updater writes last contact into the truck's entry with every batch, old points included, since an old point still proves the device is alive now. The write sits in the same script, and happens only if the new time is later. So two updaters can't move it backwards.

Then someone must find the lost trucks. A watcher is a small job, with a spare, that does this. It keeps every watched device in a list ordered by last contact, which Redis calls a sorted set. The same script updates that list with every batch.

Each second, the watcher reads from the oldest end. It stops at the first device that isn't lost yet, so it reads only the lost ones, plus one.

{{figure: watch-list}}

| Option | Verdict |
|---|---|
| Read every truck's last contact every few seconds | Works at a cost: fine at {{devices}}, but the work grows with the fleet |
| A timer per device, reset at every report | Works at a cost: a reset per report, and a restart forgets every timer |
| A list ordered by last contact | Our pick |

The watcher raises one alert per lost truck, then moves it to a lost list, so it isn't read again. Its next report brings it back. A driver signing off at the end of a shift takes the device off the list, so parked trucks don't alert every night.

A truck that is really lost alerts only after {{lost_after_min}}. Until then, Tomas sees it grey.

But what if our own side breaks, and every truck goes quiet at once?

## Step 9: Tell a quiet fleet from a broken pipeline {#all-quiet}

At 7:00 the link from the ingest servers to the log fails, for twenty minutes. Devices hear "try later" and keep buffering, but they hold only their newest {{offline_min}}. So every route will have a gap.

> Think first: Every connected truck goes quiet at 7:00. What should the watcher tell Tomas?

To the watcher, all {{active_devices}} connected trucks have gone quiet. Step 8 then raises that many alerts. The cause, our own pipeline, is in none of them.

Checking that the ingest servers are up wouldn't catch this: they're up, and the link behind them is down. So before blaming trucks, the watcher asks whether it's us, in two checks.

First, our own lag: how far the updater trails the log. The watcher checks each partition, since one stuck partition stalls only its own trucks. While a partition trails by over {{silent_after_s}}, the watcher marks none of its trucks lost, and raises a pipeline alert.

Lag alone misses this outage, though. The link is broken before the log, so the updater has nothing to read, and its lag stays at zero.

So second, how many went quiet together. Each second, the watcher takes the trucks that were in contact a minute ago, leaving out parked ones. It asks what share of them is stale now. On a normal day that's about {{stale_per_min}}, a tiny share.

If more than {{mass_silent_share}} of them went stale together, the problem is ours. At a busy hour that's {{mass_silent_devices}} or more. A share also works at night, when a fixed count would never be reached.

{{figure: outage}}

Then the watcher raises one pipeline alert, within a minute of the break, with the ingest rate and the log's lag. It holds back the alert for each truck. Tomas's board draws the trucks grey, under a banner that says positions are delayed.

That alert stays raised until most of the trucks that dropped are heard again. Otherwise it would clear a minute in. By then nobody was in contact a minute ago, so the share falls to zero, and every truck would alert at the lost limit.

{{figure: watcher-checks}}

Too many alerts lead to **alert fatigue**: people ignoring alerts because most don't matter. One alert that names the cause avoids it.

When the link returns, the whole connected fleet sends at once, more than step 4 planned for. "Try later" spreads it over about {{return_min}}. For each truck it held back, the watcher starts the quiet clock again from the recovery.

A smaller outage still slips through. A depot with a tenth of the fleet stays under the share, so its trucks are lost after {{lost_after_min}}, one by one. So the watcher groups the lost trucks by square: a depot is one alert listing its trucks.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is one position on a normal day, at 11:42, end to end.

{{figure: flow-report}}

The second is a refresh of Tomas's board.

{{figure: flow-board}}

The third is a manager's replay.

{{figure: flow-replay}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes, with most of it on the surge, the late batch, the repeat and the quiet truck.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the fleet, how fresh, what a device does offline, what silent means |
| 8 | Steps 1 to 3: one table, a cache for the boards, squares for the view |
| 10 | Step 4: the surge, and a log in front |
| 12 | Steps 5 and 6: the late batch and the repeated one |
| 10 | Steps 7 to 9: a year of history, a quiet truck, a broken pipeline |

Don't open with arithmetic. Give the fleet and the report rate, then do each sum when it decides something: the board's reads, the surge against one table, and a year of history.

Expect a push on one of these. Each is answered under Go deeper.

- Why poll the board, rather than push each change?
- A truck crosses a square's edge and the updater dies halfway. What does the board show?
- The cache restarts. What's lost?
- A device restarts, or its clock is a day out. What breaks?
- The surge is bigger than you planned. What does a device see?
- How does a device connect, and what does that cost its battery?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each number and each bad day break it. Each fix lives somewhere on the final map.

1. One table answered the board and the replay.
2. The boards' reads: a small cache of each truck's newest position.
3. A view that moves: squares on the map, each listing its trucks.
4. The flood after an outage: a log in front, read by an updater and a history writer.
5. A backlog newest first: an entry replaced only by a newer point.
6. A batch sent twice: a key on every history row.
7. A year of routes: days, thinned after a month by copy and drop.
8. A quiet truck: last contact, by our own clock. Stale soon, and lost much later.
9. A quiet fleet: our own lag and the share gone quiet, checked first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Push changes, or poll? {#push-or-poll}

The other way is to push: the map service sends each change to the board as it happens. It sends them over a **WebSocket**, a connection that stays open so a server can send changes.

{{figure: road-to-screen@push}}

Push saves the wait for the next refresh, at most {{map_refresh_s}}. It can't save the wait for the next report, up to {{ping_s}}. So the worst case drops from {{worst_lag_s}} to a few seconds, not to nothing.

It costs a connection per dispatcher, easy to hold for {{dispatchers}}, and a feed per square in view.

A truck moves every {{ping_s}}, so about {{changed_share}} of a board changes between refreshes anyway. Push would skip less than half of what polling sends. A full refresh carries up to {{board_bytes}}, so a poll can also ask only for what changed.

Pick push when the board must be tighter than a refresh, or when far more people watch. Polling faster barely helps: halving the refresh doubles the reads, and saves only half a refresh.

### A truck crosses a square's edge {#crossing}

When Mira crosses into a new square, three keys change: her entry, the new square and the old one. Say they were three separate writes, and the updater died just after the first.

{{figure: crossing}}

Her entry names the new square, but only the old one lists her, so a view over the new square misses her. The next updater gets the same point again, but it isn't newer, so the script skips it. She stays missing until she crosses another edge.

So one script does it all: the compare, the entry, the add and the remove. The cache runs it all or nothing. It can, because every copy holds every key; a cache split across nodes by key couldn't.

A crowded depot makes one square hold hundreds of trucks. Cut that square into the smaller squares of the next longer code.

### The latest view restarts {#restart}

The cache runs as {{read_nodes}}. One copy restarts empty. It copies every entry from the main copy, {{cache_bytes}} in all, and the map service reads only the other copies until it has caught up.

{{figure: restart}}

If the main copy dies, a board copy takes over, maybe lacking the last few writes. A truck's next report fixes its entry within {{ping_s}}. Each script's writes reach a copy together, so its squares still match its entries.

If every copy is lost, the log's positions alone can't rebuild it. The watch, lost and signed-off lists would be gone, and a truck quiet for long would never alert. So the cache saves a snapshot to disk every few minutes, lists included.

The updater loads the newest snapshot, then reads the log again from {{offline_min}} back, about {{replay_points}}. The script keeps the newest of each, so reading points twice is harmless. The watcher holds every alert until the rebuild is done.

### A device restarts {#reboot}

A device restarts mid-shift. Its count starts again at one, and its boot id goes up by one, so its first point is still newer than its last. The device keeps its boot id in storage that survives a restart.

A device reset to factory settings loses its boot id. Its points then look old, and the updater skips them. Enrolment gives it a boot id above the last one we stored.

A clock wrong by a day doesn't move the truck, since order comes from the count. But it files points under the wrong day. A point's own time can't reveal that, since a backlog's points are rightly old.

So each batch carries the time the device sent it. The ingest server compares that with the log's clock. It flags a device whose **clock skew**, how far its clock is from the true time, is over a minute. Points from a flagged device are filed under the log's date instead.

Why not order by satellite time? A device has it only with a fix, a position worked out from the satellites. Indoors or in a tunnel, it falls back to its own clock, so the count still decides order.

### More than we planned for {#refused}

Past the ingest servers' plan, a server answers "try later" with a wait. That's **backpressure**: a busy server telling senders to slow down instead of falling over. Each device adds **jitter**, a random spread, to the wait, so the retries don't all arrive together.

{{figure: refused}}

While it waits, a device keeps buffering, but only the newest {{offline_min}}. A longer outage drops the oldest points, and the replay draws a break in the line there.

The log keeps positions for {{queue_retention_h}}. If the history writer is down longer than that, positions leave the log before they're written. So alert on the writer's lag long before, at an hour.

### A parked truck reports less {#parked}

A parked truck doesn't move, so a position every {{ping_s}} says nothing new. Reporting every {{parked_min}} instead saves battery. It cuts the truck's positions from {{moving_per_hour}} an hour to {{parked_per_hour}}.

The device says it's parked when it slows down its reports. The updater keeps that in the entry, so the board waits {{parked_min}} plus a margin before drawing it grey.

How a device connects matters for battery too. A web request per batch first sets up a connection, a few round trips and kilobytes each time. So a moving device holds one connection open, with a light protocol for devices such as MQTT, and gets its answers on it. A parked truck opens one per report.

### A device reports only as itself {#identity}

Anyone who can send a position as Mira's device can move her on Tomas's board. So each device gets its own key when it is enrolled. The ingest server takes positions only for the device that key names, and refuses the rest.

A lost or stolen device has its key turned off. Its next batch is refused, and the watcher sees it go quiet like any other.

### Ten times the fleet, and a second region {#growth}

With ten times the devices come ten times the positions. The ingest servers, the log's partitions, the updater and the history writer all grow with the fleet. The cache stays small, at ten times {{cache_bytes}}.

The board's reads grow with the dispatchers, not the trucks. More dispatchers means more cache copies.

Crowded squares can be cut finer, or the squares replaced by a **quadtree**, a tree that splits a crowded square into four smaller ones.

A second region gets its own ingest servers, log and cache, close to its devices and boards. Its history writers write to the one history store, so a replay reads one place.
