## The question {#question}

A music app wants to know what its listeners do. Every play, tap and click is an event. For any event, such as a tap on Play, a team can ask how many there were in the last minute, the last hour and the last day. Design the service that counts them.

We'll follow Priya. The app is trying out a Tip button with a few listeners, and she watches how often they tap it. {{fig:question}} shows a little over a minute of it, one box for each ten seconds.

{{figure: question}}

In the last twenty seconds, two people tapped. Yet her count of the last minute went from 15 to 14, and then to 13. Keep that in mind: what made it fall, when no event told us to take anything away?

A plain counter only goes up. Here, whatever goes into a count must come out again, at the right moment, exactly once.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What exactly do we count? | Events by name, such as Play or Tip. There are about {{names}}. |
| Is "the last hour" the hour ending now, or since the clock struck? | The hour ending now. It keeps moving. The same for the minute and the day. |
| How far behind may an answer be? | A few seconds. Five at most on a normal day. |
| How exact? | Within 1%. Nobody is billed from these. But a count that drifts away from the truth and stays wrong is a bug. |
| Can a phone send the same event twice, or late? | Both. It resends when it gets no answer, and it holds events while it's offline. |
| Do we count how many different people tapped? | Not now. Only how many events there were. |

So the service must do three things:

- Take in events from every phone, and count each one once.
- Answer how many events of a name happened in the last minute, hour and day, in a few thousandths of a second.
- Put a late event in the second it happened, not the second it arrived.

Counting must go on when a server dies. Until that server is replaced, part of each count may be older, and the answer has to say so.

We're not breaking counts down by country or app version, or letting people choose a window, such as the last 17 minutes.

## The numbers that matter {#numbers}

These sizes are assumptions, so say them as assumptions.

About {{events_rate}} come in, steady all day. One server can receive and count about {{worker_rate}}, so many will have to share the counting.

Play alone is {{play_rate}}. That's already more than one server takes, so no name can belong to a single server.

Dashboards ask for {{reads_rate}}. But the counts only move once a second. So it will pay to do the adding up once a second, and not once a look.

{{all-numbers}}

## Step 1: Count the taps in the last hour {#count-rows}

Priya has no way yet to see how many people tap Tip. Start with the least that tells her.

> Think first: What's the simplest thing that can tell Priya how many taps there were in the last hour?

One server and one table. Each tap becomes a row: its name, and the time it happened. Nils, one of the listeners, taps at 10:05:21, and {{fig:six-buckets}} shows his tap among the others.

{{figure: six-buckets@taps}}

To answer Priya, count the rows:

```sql
SELECT COUNT(*) AS taps
FROM taps
WHERE name = 'Tip'
  AND happened_at >= NOW() - INTERVAL '1 hour';
```

This is a **sliding window**: a stretch of time that always ends now, so it keeps moving. And here is why the count fell. Ask again a little later, and the query reaches back to a later moment. The oldest taps are no longer in it, though nobody deleted them.

A single number that goes up with each tap couldn't do this. It can't tell the last hour from all time. Setting it back to zero every hour is no better: at 10:01 it would hold one minute of taps.

The cost is that every answer reads every row in its window again. For a trial with a few taps a minute, that's nothing. Play is another matter.

## Step 2: Count seconds, not taps {#time-buckets}

The same query for Play's last day reads {{play_day_rows}}. Yet a day is only {{day_seconds}} long. We're reading far more than we need to know.

> Think first: Counting Play's last day means reading {{play_day_rows}}. What could we keep instead of every tap?

Keep one count for each name and second. A tap adds 1 to the count of its second:

```sql
-- Nils's tap at 10:05:21
INSERT INTO buckets (name, second, n) VALUES ('Tip', '10:05:21', 1)
ON CONFLICT (name, second) DO UPDATE SET n = buckets.n + 1;
```

Each of these counts is a **time bucket**. Once a tap is in its bucket, we don't need its row to count it. Our pictures use buckets of ten seconds, to stay small. The real ones hold one second.

{{figure: six-buckets@sums}}

In {{fig:six-buckets}}, Nils's tap is one of the 4. A window is now the sum of its buckets: 3 + 1 + 4 + 0 + 2 + 5 is 15, the same as counting fifteen rows. And however many people tap, a day has the same number of buckets.

An index on name and time isn't enough. It finds the day's rows quickly, and then has to count every one.

We do lose something. A bucket forgets where inside its second each tap was. So a window can only start and end at the edge of a bucket. Whether that matters depends on how wide a bucket is.

## Step 3: Choose how wide a bucket is {#bucket-size}

Wider buckets are fewer, so try one for each minute. At 10:06:30, Priya asks for the last minute.

> Think first: With one-minute buckets, what would "the last minute" cover at 10:06:30?

Neither answer is a minute. The 10:06 bucket holds only 30 seconds. Add the 10:05 bucket, and we cover 90, as {{fig:edge}} shows.

{{figure: edge}}

So the last minute and the last hour need one-second buckets. We let each window end at a whole second. Then the minute is exactly 60 buckets and the hour exactly 3,600. They are only up to a second old.

The day can be coarser. With one-minute buckets, its old end may reach up to a minute too far back. If taps are spread evenly, that adds {{day_edge_share}} to the count, far inside the 1% we agreed.

| Option | Verdict |
|---|---|
| One-minute buckets for everything | Breaks: the last minute covers 30 seconds or 90 |
| One-second buckets for everything | Works at a cost: {{all_seconds_times}} as many buckets for each name, to make a day exact to the second when nobody asked |
| Seconds for an hour, minutes for a day | Our pick |

So each tap adds 1 to two buckets: its second's and its minute's. We keep the seconds for an hour, and the minutes for a day. A coarser count that's kept for longer is called a **rollup**.

One odd case stays. If a song came out in just that extra minute, the day's count is further off until the minute has gone.

A look now adds up {{buckets_kept}} at most, for all three answers. That's fine once. But dashboards ask again and again.

## Step 4: Add the newest, take out the oldest {#running-totals}

With {{reads_rate}}, each adding up those buckets, we'd read {{rows_read_rate}}. One database reads about {{db_row_reads}}.

> Think first: One second has passed. What is the least work that turns the old count of the last hour into the new one?

From one second to the next, a window barely changes. One bucket comes in, and one goes out. So keep a **running total** for each window. Every second, add the bucket that just finished, and take out the one that just left.

{{figure: total}}

{{fig:total}} does it for Priya's minute. Two taps come in and the 3 goes out: 14. Then nobody taps, and the 1 goes out: 13. Adding up the six buckets from the start gives 13 too.

Now a look reads one row, with the three totals of its name. A small job on our server moves the totals every second, for every name, also when nobody taps. That's how a count falls by itself. The day takes in a second at a time, and lets go of a minute at a time.

| Option | Verdict |
|---|---|
| Add copies of the database to share the reading | Works at a cost: {{db_copies}}, and every one of them must take in every tap as well |
| Add up every name once a second, and keep the answers | Breaks: {{names}} with {{buckets_kept}} each is even more rows a second than the looks read |
| Keep a running total for each window | Our pick |

Two things come with it. The buckets have to stay, or we wouldn't know how much to take out. And each total is built on the last one, so a total that goes wrong once stays wrong.

So hold on to one rule: *a total always equals the sum of the buckets its window covers*. Whenever something goes wrong from here on, we'll check it.

Reading is now one row. Writing isn't so lucky, because every tap still changes the database.

## Step 5: Move the buckets into memory {#in-memory}

Every event adds 1 to two buckets, and {{events_rate}} arrive. That's {{bucket_adds}}.

> Think first: Every event adds 1 to two buckets, and one database takes about {{db_writes}}. Where else could the buckets live?

Splitting the table would take {{write_dbs}}, all writing to disk for counts we mostly need for an hour.

Keep the buckets and the totals in our server's own memory instead. Adding 1 there costs almost nothing.

Memory is limited, so old buckets can't just pile up. Use a **ring buffer**: a fixed row of slots, used in turn. When we reach the end, we start again at the first slot.

{{figure: ring}}

{{fig:ring}} shows the last minute in seven slots. Six hold finished counts, and one is still filling. When that one is done:

1. Add its 2 to the total.
2. Take the 3 in the oldest slot out of the total.
3. Empty that slot, and let it fill with the taps of the next ten seconds.

The order matters. Empty the slot first, and we no longer know what to take out.

The real rings have a slot for each second of an hour and for each minute of a day, with a few spare. For all {{names}}, that's {{buckets_bytes}}, which fits in one server.

The catch is that a restart empties the memory. We'll live with that for now, and fix it in the last step. And though adding is cheap now, one server still has to receive every event.

## Step 6: Share a million events a second {#many-workers}

Reading an event off the network, checking it and adding it takes time. One server manages about {{worker_rate}}, and {{fig:event-load}} shows what arrives.

{{figure: event-load}}

> Think first: One server can count {{worker_rate}}, and {{events_rate}} arrive. If we split the events over many servers, how do we get one count for Tip?

Use many counting servers, which we'll call workers. Counts add up. If one worker saw 3 of Tip's last ten seconds and another saw 2, there were 5. So any worker may take any event.

{{figure: parts-add}}

Each worker keeps its own buckets and totals, for every name. Phones send events to intake servers, which hand each one to a worker. An intake server keeps no counts, so we run as many as the events need, and a few spare. If one dies, its phones send to another.

A read server answers Priya. It asks every worker for its part, and adds the parts up.

| Option | Verdict |
|---|---|
| Give each name its own worker | Breaks: Play alone is {{play_rate}}, twice what one worker counts |
| Add 1 to a shared store in memory, such as Redis | Works at a cost: two network writes an event, and something must still move the totals every second |
| Any worker takes any event, and the parts are added up | Our pick |

It takes {{least_workers}} just to keep up. But those would have no speed to spare, so after one pause they'd be late for good. So we run {{workers}}. Each takes {{worker_share}}, which leaves over a third of its speed for catching up.

Every worker now holds buckets for every name, which is {{workers}} times the memory. And every answer waits for all of them.

## Step 7: Work each answer out once a second {#publish}

A look now asks all {{workers}} workers, and waits for the slowest. Say each of them is slow {{slow_share}} of the time. A look has {{workers}} chances to meet a slow one, so about {{slow_looks}} of looks wait. And when one worker is dead, every look fails.

> Think first: Every look asks all {{workers}} workers and waits for the slowest. What can we do once, for everyone?

The totals move once a second, however many people look. So once a second, each worker sends its totals to one server, the publisher, marked with the second they end at. The publisher adds the {{workers}} parts that end at the same second. Then it writes one row for each name to a **cache**, a store that answers from memory.

{{figure: one-row}}

The read server reads Tip's row, and never asks a worker. Here's a whole answer:

```json
GET /counts?name=Tip

{ "name": "Tip", "minute": 15, "hour": 412, "day": 3860,
  "ends_at": "10:06:00", "older_parts": 0 }
```

This is a trade, not a rescue. The workers could have answered: each look needs only three numbers from each of them. And we now write more rows than anyone reads.

| | Ask the workers each time | Publish once a second |
|---|---|---|
| Work | {{reads_rate}} at every worker | {{publish_rows}} written, whoever looks |
| A slow worker | {{slow_looks}} of looks wait | no look waits |
| A dead worker | every look fails | its newest totals are used |
| How old | as old as the totals | up to a second older |

The extra work is steady and small. All the parts together are {{publish_bytes}}, which one publisher adds up easily. One cache server takes about {{cache_rate}}. So we publish.

If a worker's part for this second doesn't come within a second, the publisher doesn't wait. It uses the newest part it has from that worker, and counts it in `older_parts`. Priya's dashboard shows her the time the count ends at, and says that part of it is older.

Reading is done. Now back to the counting, and to what can go wrong on the way in.

## Step 8: Save each event before saying yes {#log}

Someone taps Tip. An intake server hands the tap to worker 3, and tells the phone yes, we have it. Then worker 3 stops.

> Think first: Worker 3 takes a tap, the phone is told yes, and worker 3 stops. Where is that tap now?

Nowhere. It was only in worker 3's memory, and the phone won't send it again. Saying yes only after the worker has counted it doesn't help, because the count is in the same memory.

So save the event first. Between intake and the workers, put a **log**, such as Kafka: a list on disk that only grows at its end, and keeps events after they're read. Ours has three copies on three machines. The phone gets its yes once two of them have the event.

{{figure: saved-first}}

In {{fig:saved-first}}, worker 3 stops after the yes, and a new worker reads the same tap. Step 13 shows how it finds its place.

The log is split into {{workers}} parts, called partitions. Each worker reads one partition, in order.

Saving each event as a row in a database would take {{event_dbs}}. A log does less. It never looks up or changes an old event. It writes many at a time to the end of a file, which is the cheapest way to use a disk.

It costs three writes and another read for each event. In return, a yes means the event is safe.

An event can go to any partition, and that's fine. It stops being fine when the same event comes twice.

## Step 9: Count a resent tap once {#resent-tap}

Nils's tap at 10:05:21 is saved, but our yes gets lost on the way back. His phone waits a little, and sends the tap again. One worker counts the first copy, and another counts the second. The bucket that should hold 4 says 5.

> Think first: Nils's phone sends the same tap twice. How does a worker know, when there are {{workers}} of them?

The phone gives each tap an id when it happens, and a resent tap keeps its id. A worker remembers the ids it has counted, and drops a tap whose id it knows. This is **deduplication**.

It only works if both copies reach the same worker. So how the partition is chosen now matters.

{{figure: copies}}

{{fig:copies}} tries three ways. By name, the copies meet, but so do all of Play's taps, {{play_rate}}, on a worker that counts half of that. Anywhere, the copies can part.

By the tap's id, both work out. The same id always gives the same partition. And Play spreads out by itself, because each of its taps has an id of its own.

Inside a worker, one thread takes the events one by one. It checks the id, remembers it and adds to the buckets before it looks at the next event. So two copies can't both look new.

This also covers our own servers. If intake isn't sure the log got an event, it writes the event again, with the same id.

The cost is a list of ids on every worker, one for each event it ever counted. We'll come back to it once we know how late a copy can be.

## Step 10: Put a late tap where it belongs {#late-tap}

At 10:05:42, Nils taps Tip as his train goes into a tunnel. His phone holds the tap, and it reaches us at 10:08:00.

> Think first: A tap from 10:05:42 reaches us at 10:08:00. Which of the three counts should go up?

{{fig:late-tap}} shows the trouble. By the time the tap comes, its second has left the last minute.

{{figure: late-tap}}

Count it in the second it happened, which the phone writes on it. That's its **event time**. Counting by arrival would show a burst of taps whenever a full train leaves a tunnel, though nobody tapped any faster.

Two things change, in one go:

1. Its buckets. The tap goes into 10:05:42's bucket, and into 10:05's.
2. The totals whose windows cover that second right now. Those are the hour and the day. The last minute now starts at 10:07:00, so it doesn't cover 10:05:42.

{{figure: late-totals}}

Check it with our rule. Say we changed the bucket from 2 to 3, and left the hour alone. An hour later, the bucket leaves, and the hour takes out 3, though it only put in 2. Its count is one too low from then on.

Adding 1 to all three is wrong too. The minute would count a tap from before it began, and would never take it out.

The price is that a count can go up after we've shown it. At 10:06:00 the last minute said 15, and with Nils's tap it was really 16. That answer has gone. Nobody can know about a tap in a tunnel.

Tunnels are rare. But every tap takes a moment to travel, and that touches every answer.

## Step 11: Wait a moment before closing a second {#watermark}

Phones send taps in small batches, to save battery. So a tap takes about {{trip_s}} to reach us, and about a second of taps is always on its way. The last minute misses them. It reads {{minute_low}} low on every dashboard, all day, and we agreed on 1%.

> Think first: It's 10:06:00. Is the second that just ended ready to be added to the totals?

Not yet. Let every window end {{wait_s}} ago. A tap still goes into its bucket the moment it comes. But the bucket joins the totals only {{wait_s}} after its second ended.

{{figure: newest-second}}

Why is that enough? We assume {{on_time_share}} of taps reach us within {{wait_s}}. Every tap in the window is now at least that old. So at most {{still_missing}} of them can still be missing, and those that come later are fixed by step 10.

The line between seconds that are done and seconds still filling is called a **watermark**. The worker's own clock must not move it. A worker that paused would wake up, and close seconds it hasn't read yet. Priya would see a drop that never happened.

So each intake server stamps its own time on every event it saves. A worker moves the line by the stamps it reads, not by its clock. If it falls behind, it shows an older minute, not a lower one. Each intake server also sends its time once a second, so the line moves when nobody taps.

Now add up how old an answer can be: {{wait_s}} of waiting, up to a second for the publisher to gather the parts, and a second until the next row. That's {{fresh_s}}. Saving the event and passing it along add a fraction of a second more. On a normal day that's still inside the five we agreed on.

Two questions are left over. How late can a tap be and still count? And how long must we remember ids?

## Step 12: Know when to forget an id {#forget-ids}

A day of ids takes {{ids_day_bytes}} on each worker, next to {{buckets_bytes}} of buckets. But forget an id too soon, and a copy that comes later counts again.

> Think first: If a worker forgets an id, a late copy counts twice. If it never forgets, its memory fills. When is it safe to forget?

Answer both questions with one rule. An event that reaches us more than {{cutoff_min}} after it happened isn't counted. That limit is the **allowed lateness**.

Now an id is needed only as long as a copy of its event could still be let in. That's {{cutoff_min}}, and we keep it a minute longer to be safe. After that, any copy is refused for being late, whether we know its id or not.

{{figure: late-copy}}

{{fig:late-copy}} follows Nils's tunnel tap. His train enters another tunnel before our yes reaches him, so his phone sends the tap again at 10:30:00. We forgot its id at about 10:17. But the copy is 24 minutes late, so it's refused, and nothing counts twice.

Both halves of the rule use the clock from step 11: the times stamped by the intake servers. A worker drops an id when the stamps it reads are far enough past the event's time. Its own clock has no say. So a worker that reads old events again decides just as it did the first time.

{{figure: id-memory}}

The ids now take {{ids_kept_bytes}} on each worker, as {{fig:id-memory}} shows. Why ten minutes? One minute would take less memory, but would refuse Nils's tunnel tap. An hour would catch more late taps, for over five times the memory.

We assume only {{very_late_share}} of events are later than {{cutoff_min}}. Workers count the ones they refuse, so we'd see that share grow. A refused tap isn't lost. The log keeps every event for a day, and a small job copies the log to files, which keep it after that.

Ids, buckets and totals are all in memory. So what happens when a worker dies?

## Step 13: Bring back a worker that died {#restart}

Worker 3 dies at 10:20. Its memory held a sixteenth of every count, and every id it had seen.

> Think first: Worker 3 dies, and a spare takes over its partition. What does the spare need to get every count right?

Starting empty would leave a sixteenth of the last day missing until a day has passed. Reading a whole day of the log again would work, but it takes about {{reread_hours}} to catch up.

So every {{checkpoint_s}}, each worker saves what changed in its memory to files on other machines. It saves its buckets, its totals, its ids and its place in the log, all together. That's a **checkpoint**.

{{figure: worker-dies}}

The spare loads the last checkpoint, and reads the log on from the place it names. Take a tap that worker 3 counted just after that checkpoint. It isn't in the saved buckets, and its id isn't in the saved ids. So the spare counts it, once, in its own second.

What if the place were saved a moment after the buckets, and the worker died in between? The spare would start from an older place, and count some events again. That's why all of it is one save.

The spare catches up because a worker reads faster than events arrive. In all, it takes about {{catch_up_s}}: to notice the silence, load, and work through what piled up.

Until then, the publisher keeps using worker 3's last totals. The spare's first totals are for older seconds than those, so the publisher ignores them until they're newer. A sixteenth of each count stands still, and the row says so. When traffic is steady, even that part is nearly right.

## The final design {#final}

Here's the whole system. Events run from the phones to the cache, and looks from Priya's dashboard to the same cache.

{{figure: map}}

First, one tap on a normal day.

{{figure: flow-tap}}

The phone's part ends at step 4. Everything after that can stop and start again, and the phone never knows.

Next, one second passing, and a look.

{{figure: flow-second}}

The two halves never wait for each other. A dashboard reads whatever row is there.

{{figure: stores}}

Only the log, the checkpoints and the event files are on disk. Everything else can be built again from them.

## In the interview {#interview}

The interviewer will push on how a count goes down, and on what late and repeated events do to it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which windows, how fresh, how exact, and whether events come late or twice |
| 10 | Steps 1 to 4: rows, buckets, their width, running totals |
| 10 | Steps 5 to 7: memory, many workers, one row a second |
| 15 | Steps 8 to 12: a saved event, a resent one, a late one, and when to forget |
| 5 | Step 13: a dead worker |

Draw six small buckets early, and keep them on the board. When the talk turns to late taps, change a 2 to a 3 and show which totals move.

Say when something is a trade. Publishing isn't forced by the numbers here. It buys steady looks, and you can name the price.

Expect a push on one of these. Each is answered under Go deeper.

- One intake server goes quiet. Does every count stop?
- A phone's clock is wrong by an hour. Where does its tap go?
- Worker 3 was only stuck. What happens when it wakes up?
- How do you add workers without counting anything twice?
- What if there are millions of names, or someone invents them?

What each level should show:

{{levels}}

## Recap {#recap}

We built one window on one server, then shared it out, and then tried to break it.

1. Too many rows: a count for each second, and for each minute of the day.
2. Too much adding: a running total, with the newest in and the oldest out.
3. Too many writes and events: rings in memory, on many workers whose parts add up.
4. Looks that wait: one row a name, once a second.
5. A lost tap: save it before saying yes.
6. A resent tap: its id picks the worker, and the worker knows the id.
7. A late tap: change its bucket, and the totals that still cover it.
8. A dead worker: counts, ids and place, saved together.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### How a worker knows a second is done {#second-done}

Many intake servers write to each partition, and their events arrive mixed. So a worker keeps the last time it has seen from each one, and goes by the oldest of them. In {{fig:oldest-time}}, two servers are past 10:06:04, but the third may still be sending events from 10:05:59.

{{figure: oldest-time}}

If that third server dies, it would hold every window still. So once its time is {{quiet_s}} behind the others, the worker leaves it out. Until then, counts run a few seconds later than usual. If it comes back, its events are late taps, as in step 10.

An old stamp could also let in a copy whose id is gone. So an intake server never saves an event whose stamp is more than a few seconds old. It gives no yes, and the phone sends the event again.

To choose the wait, measure how long events take to reach us. Pick the wait that {{on_time_share}} of them beat, and watch that share.

### Phones with the wrong time {#phone-clocks}

A phone whose clock is an hour slow would stamp its taps an hour ago, and we'd refuse them all. So the phone also writes down its clock at the moment it sends. The intake server compares that with its own time, and shifts every event in the batch by the gap. If a tap still seems to come from the future, it's moved to the time it arrived.

Two copies of a tap are sent at different moments, and each trip takes a different time. So their shifted times can differ by a second or two. That's why an id is kept a minute longer than the rule needs.

One case can still count twice. If someone sets the phone's clock between the two sends, the copy's time moves by that much. It could then look recent after its id is gone. That's rare enough to accept.

### An old worker that wakes up {#old-worker}

A silent worker may only be stuck. Each worker reports every second to a coordinator, such as ZooKeeper: a small service that keeps track of which worker has which partition. After {{detect_s}} of silence, the coordinator gives the partition to a spare. Later, worker 3 wakes up and carries on, and both now send totals for the same partition.

{{figure: old-worker}}

So each takeover gets a number, one higher than the last, and every message and checkpoint carries it. The publisher and the checkpoint files remember the highest number for each partition, and refuse anything lower. When worker 3 is refused, it knows it has been replaced, and it stops.

### When another part stops {#other-parts}

- **All of intake is down.** Phones keep their events and try again, each after a random wait, so they don't all come back at once. Priya's counts stand still, with their old end time. Afterwards the hour and the day fill in, except for taps more than {{cutoff_min}} late.
- **A machine of the log dies.** Two copies are left, which is all a yes needs. A new third copy is made in the background.
- **The publisher dies.** Two run all the time. They add the same parts and write the same rows, so either one will do. A row is never replaced by one for an earlier second, and the cache checks that as part of the write.
- **Many workers stop at once.** We cause this ourselves with each new version, so restart one partition at a time, and wait until it has caught up. After a power cut there's no choice, and they all load and catch up together. Rows stay marked as older for about {{catch_up_s}}, or longer if the files can't serve them all at full speed.
- **The cache is emptied.** It's full again a second later. Another cache server takes the looks meanwhile.

### Adding workers without counting twice {#more-workers}

With more partitions, the same id can give a different one. Nils's tap goes to worker 5, we add workers, and its copy goes to worker 21, which has never seen it.

So both copies must follow the same layout. The phone writes its own time for the tap at the start of the id. It may be wrong, but it's the same on both copies. Ids from before a set moment use the old layout, and ids from after it use the new one.

{{figure: new-layout}}

The buckets don't move at all. Counts add up wherever they are, so a new worker needs nothing from the others. It holds only what it counted itself.

Add workers well before they're full. Catching up after a restart uses only the room between what arrives and what a worker can read. When that room is half as big, catching up takes more than twice as long.

### Events more than ten minutes late {#very-late}

The live counts refuse them, but the event files have them. Each night, a job counts the day that ended a few hours ago from those files, in the second each event happened, with one copy of each id. Reports about finished days read that count, and it's exact for every event that has arrived by then.

Compare it with what the live counts said at midnight. The gap should be about {{very_late_share}}.

Drift is a different worry: a bug that breaks our rule, and leaves a total wrong for good. So each worker also goes through its names, a few at a time, and adds up their buckets from the start. If a sum and its total differ, it puts the total right and raises an alarm. Going round all {{names}} once a minute is light work in memory.

The sum must leave out the seconds that are still open. For the minute and the hour that's easy, as each second has its own bucket. But the day is made of minutes. Its newest bucket already holds taps from the open seconds, and the day's total doesn't.

So take the open seconds' buckets off the day's sum before comparing. Otherwise the check would add those taps to the total, and they'd be added again when their second closes.

### Sizing, and too many names {#sizing}

A spare has {{state_bytes}} to load, buckets and ids together. That takes {{load_s}}, after {{detect_s}} to notice the silence. Each save holds only what changed, so a background job keeps folding the saves into one full copy. Otherwise a spare would have to load a day of them.

By then {{missed_events}} are waiting, everything since the last checkpoint. The spare reads {{worker_rate}} while {{worker_share}} keep arriving. Only the difference eats into the pile, so that part takes {{drain_s}}.

The log is the big store. At {{event_bytes}} an event and {{log_copies}}, a day is {{log_day_bytes}}.

Names are the other risk. Every worker has buckets for every name, so memory grows with the names, and so do the publisher's rows. At {{many_names}}, it would be {{many_names_bytes}} on every worker. Three things keep that away:

- **A list of allowed names.** Teams register a name before they use it. Intake counts anything else under one name, Unknown, so nobody can fill our memory by inventing names.
- **Short lists for quiet names.** A name with ten taps a day doesn't need a slot for every second. Keep only the seconds that have a count, and switch to a ring when there are many.
- **Groups of workers.** If the real names outgrow one worker, split the names into groups, each with its own workers and its own publisher. Inside a group, the id still picks the worker.

### Other ways {#other-ways}

**A count that only grows.** Every second, save how many taps there have been since the start. Any window up to an hour is then one subtraction, as {{fig:growing-count}} shows. That's the way to offer "the last 17 minutes".

But a late tap must change every saved value since its second, which can be hundreds.

{{figure: growing-count}}

**A sorted set of times for each name.** Redis has one built in. It's exact to the moment, and fine for a quiet name. For Play it would hold every tap of the day.

**A stream processor.** This is ready-made software for working on events as they arrive, such as Flink. It keeps buckets, waits and saves checkpoints for you.

But its built-in sliding window, moved every second, puts each event in one window for each of the day's {{day_seconds}}. Build the day from buckets there too.

**Counting different people.** One person can tap in many seconds, so adding buckets counts them many times. Keep a HyperLogLog in each bucket instead, a small summary that estimates how many different people it has seen. Summaries can be joined but not taken out again, so each answer joins all the buckets of its window.
