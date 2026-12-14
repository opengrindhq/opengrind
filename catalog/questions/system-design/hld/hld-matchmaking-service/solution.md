## The question {#question}

Players open a game and press Play. Each one joins a queue for a game mode, such as Ranked. Design the service that groups them into matches of ten, close in skill and from the same region.

A player can leave at any time. Each one must hear how their wait ended: a match, a cancel or a timeout. Nobody waits for ever.

{{figure: question}}

Here's one problem to keep in mind. Noor is waiting for a Ranked match.

At the very instant the service puts her in a match, she presses Leave. {{fig:leave-moment}} shows the two arriving together. Is she cancelled, matched, or both? Step 6 answers it.

{{figure: leave-moment@arrive}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many players wait at the peak, and for how long? | About {{peak_waiters}} in the busiest hour, and a player waits {{mean_wait_s}} on average. |
| How many players make a match? | {{match_size}}, as two teams. Parties are out of scope. |
| Is there a limit to the wait? | Yes, {{max_wait_s}} at most. After that the player is told no match was found. |
| How fair must a match be? | Close in rating, closer in a busy hour. A player in a quiet hour should still get a match where one is possible. |
| Can a player leave? | At any time, even at the moment a match forms. That has to resolve cleanly. |
| How does a player learn the outcome? | Within about a second. An app that reconnects can ask for its state. |
| Can a player be in two queues, or two matches? | No. One place in the queue and one match at most. A player's region is fixed by their account. |
| What if the worker that ends stale waits is down? | A player must still never wait past the limit. |

So we're building three things. A queue that takes players in and lets them out. A search that groups ten close players. And a way to tell each player how their wait ended.

Treat the peak figure as the worst case we size for: a launch-day rush, or matchers just back from an outage, with players piled up. On a healthy evening far fewer are waiting, since players with common ratings match within seconds.

We're not building parties, ready checks, the choice of a game server, rating updates, cheat spotting, or failover of a whole region.

## Step 1: Put a player in a match {#one-queue}

Noor plays Ranked in Europe, rated 1,480. She presses Play. Start with the simplest design that finds her nine others.

> Think first: Noor joins Ranked in Europe. What is the least we need to find her nine players?

A queue service, a program on our servers, takes joins and leaves from the app. It keeps one table, entries, in the store, our database. There's one row per player.

A row holds the player's mode, region and rating, the state of their wait, and when they joined. It also holds an entry id, a fresh name for each wait, which the join returns to the app.

Our server looks up the rating itself. The app never sends it, or anyone could claim to be weaker than they are.

{{figure: entry-table}}

When Noor joins, the service looks for waiting players of Ranked in Europe close to her rating. Close means inside her **rating window**: the range of ratings around her that counts as a fair match. It starts at {{initial_window}} each way. For Noor, that's 1,380 to 1,580, both ends in.

```sql
-- the waiting players near Noor, oldest first, leaving out Noor herself
SELECT entry_id, player FROM entries
WHERE mode = 'Ranked' AND region = 'Europe' AND state = 'waiting'
  AND rating BETWEEN 1380 AND 1580
  AND player <> 'Noor'
ORDER BY joined_at
LIMIT 9;
```

The table has an index on mode, region and rating: a sorted list the store keeps beside the table. So the store reads only the rows near her rating, never every player waiting.

{{fig:entry-table}} shows the rows it reads. Lena and Omar are close enough. Kai and Pia are too far, and Sol plays another mode.

If nine are there, the service marks all ten matched, and gives each a match id: the name of their match. A match holds {{match_size}}, which the game splits into two teams. If not, Noor's row says waiting, and her app asks for her state every second. A leave marks her row cancelled.

Why one row per player? A player who presses Play twice, or whose app sends the join again, gets the same row back. Nobody holds two places in the queue. For now, one queue server does all this, one join at a time.

What about a message queue per mode, read in order? It hands out the oldest player, not the closest in rating, so it can't find Noor's nine.

This works while players arrive often. But only a join searches. A waiting player is matched only when a newcomer completes a set of ten around them. What about an hour when nobody new comes?

## Step 2: Find a match in a quiet hour {#widen}

At 4:00 in the morning, Theo, rated at the very top, joins Ranked in Europe.

> Think first: In a quiet hour nobody sits within {{initial_window}} of Theo. What should change as he waits?

{{fig:band-counts}} counts the players waiting in one rating band, {{band_points}} wide, for one mode and region. In the busiest hour a middle band is crowded. At night the crowd shrinks, and the top band is the thinnest of all.

{{figure: band-counts}}

A quiet hour has {{offpeak_share}} of the peak's players. The top band holds {{top_band_share}} of those, spread over {{modes}} and {{regions}}. So Theo's band holds {{quiet_top_band}} on average, less than one player.

Nine players within {{initial_window}} of him are rarely waiting at once. With a fixed window, he will likely wait the whole limit and hear that no match was found.

One fix is a wider window for everyone. That works, at a cost: every match at the peak gets less even, to help a few players at night.

Instead, let the window grow as a player waits. It starts at {{initial_window}} and grows by {{widen_step}} every {{widen_every_s}}. It stops at a cap of {{max_window}}, which it reaches after {{cap_reached_s}}. This is an **expanding window**: a rating window that grows the longer a player waits.

Here's a small case. To draw it, shrink a match to four players.

Theo, rated 1,980, joins at 4:00:00. At 4:00:20, Ivo (1,820), Bea (1,800) and Rex (1,790) join. With a fixed window, nobody is close enough to Theo, as {{fig:theo-window}} shows. And Ivo's three can't find a fourth.

{{figure: theo-window@fixed}}

With a growing window, Theo's reaches 175 at 4:00:30. That takes in Ivo, 160 away, but not Bea or Rex, 180 and 190 away.

At 4:00:40 it reaches 200, and all three fit. The match forms at 4:00:40.

{{figure: theo-window@grows}}

Now time alone can make a match, with nobody joining. A search on each join can't find it, because at 4:00 nobody may join for minutes. So a matcher, a worker program that only searches, takes over. A join just writes its entry.

That leaves the queue service holding nothing of its own, since every entry lives in the store. So we run several queue servers behind a load balancer, which spreads requests over them. One dying no longer stops joins.

The matcher runs on a tick, a fixed beat of {{tick_s}}. Each tick it reads the waiting players. It tries each one as the anchor, the player a match is built around, oldest first.

If nine others fit inside the anchor's window, they're a match. If not, the pass moves on to the next oldest. One player who can't be filled never holds up the players behind.

Waiting time is measured by the store's clock. The matcher asks the store for the time with each read, so two matchers never disagree on how long Theo has waited.

The anchor's window decides, so a match is built around whoever waited longest. In the small case, that's Theo. Ivo's own window at 4:00:40 is only 150, and Theo is 160 away. So Ivo lands with someone outside his own window.

That's the price: a match made late is less even. The anchor's window reaches both ways, so two players in one match can be up to {{max_spread}} apart.

A stricter rule says every player's window must take every other player. It's fairer, but it matches less often, so it would keep Theo waiting longer.

Even at the cap, Theo may find nobody. Something has to end his wait.

## Step 3: End every wait on time {#deadline}

No player may wait past {{max_wait_s}}, even when the worker that ends waits is down. The next night, Theo queues at 4:00 again, and nobody near him joins.

> Think first: The worker that ends waits is down. What still stops Theo waiting past {{max_wait_s}}?

| Option | Verdict |
|---|---|
| A timer for each entry | Breaks: a timer lives in one process, one running program. A restart loses every timer it held, and those players wait for ever |
| A sweeper alone, a worker that ends old entries every few seconds | Works at a cost: while it's down, entries stay past their time, and the matcher still puts them in matches |
| The deadline in the entry, and a sweeper to tidy | Our pick |

When the queue service writes an entry, it also writes when the wait ends: the deadline, {{max_wait_s}} after the join, by the store's clock. Every reader treats an entry past its deadline as over, whatever its state says.

The matcher skips it. A state check, the app asking for its state, answers "timed out". Theo's app still asks every second, so it hears at its next check. This is **lazy expiry**: an entry counts as over once its deadline passes, whether or not anything has marked it.

A sweeper still runs every few seconds. It marks entries past their deadline as expired, but only those still waiting, so a row a matcher has just taken stays matched. {{fig:entry-life}} shows the three ways out of waiting.

{{figure: entry-life@endings}}

So a wait ends whether the sweeper runs or not. {{fig:sweeper-down}} follows Theo's night.

The sweeper stops at 4:01:00, for {{sweeper_outage_s}}. Theo's deadline passes at 4:02:00, and his app's next check, a second later, says "timed out". The sweeper marks his row when it comes back.

{{figure: sweeper-down}}

At the peak, {{timeout_rate}} time out. A sweeper down for {{sweeper_outage_s}} leaves {{stuck_entries}} past their deadline. None of them is matched, and every one of those players hears "timed out" on time. What we lose is tidiness: the rows stay until the sweeper is back, and each pass skips them.

That leaves the matcher. One matcher reads every waiting player on every tick. At the peak, can one machine keep up?

## Step 4: Share the search between matchers {#buckets}

At the peak, a pass that looks at every waiting player each tick looks at {{scan_per_s}}.

Looking at a player means reading their row once a tick. The matcher sorts the rows by rating in memory. Each anchor then finds its window in that sorted list with a binary search, which halves the list at each try. So the work grows with the number waiting, not with every pair of them.

> Think first: One matcher looks at {{scan_rate}}. The pass needs {{scan_per_s}}. How do we split the work?

{{fig:scan-load}} draws the two to scale.

{{figure: scan-load@gap}}

| Option | Verdict |
|---|---|
| One faster matcher | Works at a cost: it must grow with the crowd, and one machine dying stops every match |
| Each matcher takes a random share of the players | Breaks: Noor's nine closest players are spread over every matcher, and none sees enough of them |
| Any matcher reads any player | Breaks: every matcher reads the whole crowd, and they keep picking the same players |
| A bucket per mode and region, with one owner | Our pick |

Noor is only ever matched with players of Ranked in Europe, so split the crowd along that line. A **bucket** is the players one matcher owns: one mode in one region. Each bucket has one owner, a matcher, which reads only that bucket.

{{figure: bucket-grid}}

{{fig:bucket-grid}} shows a corner of the grid. The whole of it has {{modes}} by {{regions}}, and one matcher can own several buckets.

Why not narrower, with a bucket per rating band too? Because the window grows. Theo's window crosses band edges, and a match across two bands would need two matchers to agree.

A small coordinator, such as ZooKeeper, hands out the buckets and watches the matchers. Each matcher sends it a heartbeat, a short "still here" message, every second. Buckets differ in size, so it hands them out by load, not by count. If a matcher's heartbeats stop for five seconds, the coordinator gives its buckets to another.

We plan each matcher at half its rate, {{matcher_plan}}. So the peak needs {{matchers_total}}, one of them a spare. If every mode draws alike, the busiest bucket, Ranked in Europe, takes {{hot_bucket_scan}}, well inside one matcher. Go deeper covers a mode that draws far more.

{{figure: scan-load@bucket}}

The trade: a matcher that dies loses its buckets only after five seconds, and its players wait that long.

And a matcher that was only slow, not dead, wakes up still sure it owns its bucket.

## Step 5: Never put a player in two matches {#claim}

Matcher A owns Ranked in Europe. It reads the bucket at 20:14:06, a second after Noor joins. Then it stalls, say while its runtime pauses to clean up memory, and its heartbeats go quiet. Five seconds later, the coordinator gives the bucket to Matcher B.

Matcher B picks Noor for a match at 20:14:12. Then Matcher A wakes, and finishes its pass with what it read: Noor is waiting. {{fig:two-matchers}} shows the two.

{{figure: two-matchers@pause}}

> Think first: Two matchers both read Noor as waiting. Where is it decided which one gets her?

Say each matcher reads its ten players, then marks them matched. Both read Noor as waiting before either marks her. Both write "matched", and Noor is in two matches. That's a race: two actions on one row, where the outcome depends on which lands first.

The coordinator can't stop it alone, because Matcher A doesn't know it lost its bucket. A lock per player in a shared cache, a fast store in memory beside the database, won't do either. When a cache machine fails and a copy takes over, a lock can vanish. The store holds the truth, so the store must decide.

> Know first: a transaction is a group of writes the store applies all together or not at all. It locks the rows it touches, so other writers to them wait. COMMIT makes it final, and ROLLBACK undoes it.

So a matcher takes all ten entries in one transaction, naming each by its entry id:

```sql
BEGIN;
-- lock the ten rows in entry id order, keeping only those still free;
-- now() is the store's clock when the transaction began
SELECT entry_id FROM entries
WHERE entry_id IN (:ten_entries)
  AND state = 'waiting' AND deadline > now() + interval '1 second'
ORDER BY entry_id
FOR UPDATE;
-- ten rows back: take them. Fewer: ROLLBACK, build another set.
UPDATE entries SET state = 'matched', match_id = :match
WHERE entry_id IN (:ten_entries);
INSERT INTO matches (match_id, team_one, team_two)
VALUES (:match, :team_one, :team_two);
COMMIT;
```

The check and the change happen inside one transaction, while the rows are locked. Nothing can change a row between them. This is a **compare-and-set**: change a value only if it still holds what you expect, in one step.

Why entry ids, not players? While Matcher A is paused, Noor could leave Ranked and join Casual, in the same row. A claim by player would drag her into Ranked. Her new wait has a new entry id, so the old claim can't reach it.

Why the extra second? `now()` is when the transaction began, not when it commits. Without the margin, a claim begun just before Noor's deadline could commit after her app heard "timed out".

{{figure: two-matchers@both-claim}}

Matcher B's claim commits first. Matcher A's late claim locks its ten rows and finds Noor already matched, as {{fig:ten-rows}} shows. It holds nine rows, not ten. So it rolls back, and its other nine stay waiting for the next tick.

{{figure: ten-rows}}

Why lock in entry id order? Two claims that share entries then lock them in the same order, so neither waits on the other in a circle. If two still lock in a cycle, the store stops one, and that matcher retries.

Before it writes, the matcher splits the ten into two teams of five with close total ratings. The match row keeps both teams. The sweeper follows the claim's rule: it expires an entry only if it is still waiting, in one statement.

Losing a race is cheap. The matcher wastes a transaction, and its nine players wait one more tick. But two matchers aren't the only ones who can act on Noor's row. She can too.

## Step 6: Leave at the moment a match forms {#leave-race}

This is the problem from the start. At 20:14:12, Noor presses Leave, at the instant Matcher B's claim takes her. Players leave at {{cancel_rate}} at the peak, so some leaves will land as a match forms.

> Think first: Noor's leave and Matcher B's claim reach the store together. What is she told?

A leave that always answers "cancelled" and deletes the entry breaks. If the claim took her first, she's cancelled and in a match. Locking the whole bucket while a matcher works breaks the other way. Every join and leave for Ranked in Europe waits for a whole pass.

So make a leave the same kind of write as a claim. It names the entry by the entry id her join returned. It marks the entry cancelled only if it is still waiting and not past its deadline.

```sql
UPDATE entries SET state = 'cancelled'
WHERE entry_id = :entry AND state = 'waiting' AND deadline > now();
```

The store locks a row while a write changes it, so the leave and the claim go one after the other. {{fig:leave-moment}} shows both orders.

{{figure: leave-moment@leave-first}}

If the leave goes first, Noor's row says cancelled. Matcher B's claim finds nine rows, rolls back, and builds another set. Noor is told she left.

{{figure: leave-moment@match-first}}

If the claim goes first, the leave changes nothing. The queue service then reads the entry, and answers with it as it is: matched, with the match id. Noor is told she's in a match.

No order makes her both. Every way out starts from waiting, and checks it's still waiting, as {{fig:entry-life}} shows.

{{figure: entry-life@checked}}

The entry id earns its place here too. Noor's next join gets a new id, so a leave meant for an old wait changes nothing in her new one. A leave sent after her deadline changes nothing either. It can't turn a "timed out" she has already heard into "cancelled".

What if she presses Leave twice, or her app retries after a lost reply? The second leave changes nothing, and gets the same answer as the first. That's **idempotency**: sending the same request twice has the same effect as sending it once.

One thing we give up: a player who presses Leave a moment too late is in a match anyway, and is told so plainly.

Every outcome is now decided in the store, and each app asks every second to hear it. Is that the best way to tell her?

## Step 7: Tell each player at once {#push}

Asking every second meets "about a second". But at the peak, it costs {{poll_reads}} on the store, nearly all answering "still waiting". And each answer comes up to a second late.

> Think first: Matcher B has written Noor's match. How does her phone hear it without asking every second?

Push it instead. Each app keeps a **long-lived connection**: a connection it keeps open, so the server can send to it at any time, such as a WebSocket. It connects to one of a set of connection nodes, servers that hold these open connections. A load balancer picks the node.

When a matcher ends an entry, it sends an outcome event to a log, such as Kafka. An event is a short message saying what happened. The queue service does the same for a leave, and the sweeper for a timeout. A log is a list of messages that only grows, and each reader works through it at its own pace.

A notifier, a worker that delivers outcomes, reads the log. To push Noor's event, it must know which node holds her connection. A hash of her player id, a number worked out from the id to pick a node, won't tell it. The load balancer picked her node, and nodes come and go.

So when an app connects, its node writes a row in a small registry: player to node. The row expires unless the node refreshes it, so a dead node's rows vanish.

{{fig:push-path}} follows Noor's outcome from the matcher to her phone.

{{figure: push-path}}

Each node holds {{conn_per_node}}. We plan them at half that, plus a spare, so the peak needs {{gateway_total}}.

A push can still go missing. Its node may die, or the registry may name a node she has just left. So the app keeps a slow backstop: it asks for its state every {{backstop_every_s}}. At the peak that's {{backstop_reads}}, a small part of asking every second.

If its connection drops, the app reconnects and asks at once. At its deadline it asks every second until the wait has ended, since its own clock may run early.

{{figure: lost-push}}

All this adds moving parts. And a node that dies sends all its players to reconnect at once, so each app first waits a short, random time.

One gap remains. The matcher sends the event after the store commits. What if it dies between the two?

## Step 8: Never lose the news of a match {#outbox}

Matcher B commits Noor's match, then crashes before sending the event. Her match starts, and she is never told. Her app still shows "searching" until its next backstop check, up to {{backstop_every_s}} later.

{{figure: crash-gap@crash}}

> Think first: Matcher B commits, then dies before it sends the event. What makes sure Noor still hears?

| Option | Verdict |
|---|---|
| Send the event first, then commit | Breaks: if the claim then rolls back, ten players hear of a match that isn't |
| Commit, then send, with retries | Breaks: a crash between the two loses the retries too |
| Let the backstop check find it | Works at a cost: every player of that match hears seconds late, past "about a second" |
| The outcome in the same transaction, sent by a relay | Our pick |

Add an outbox table to the store. The claim writes one outcome row per player, in the same transaction as the match. Either both happen or neither does. This is a **transactional outbox**: events written as rows in the same transaction as the change, and sent later.

A relay, a small worker, reads new outbox rows every {{relay_every_ms}}. It sends each one to the log and marks it sent. If the relay dies, a spare takes over and reads the rows not yet marked. The sweeper and the queue service write their outcome rows the same way.

{{figure: crash-gap@relay}}

A relay that dies after sending a row, but before marking it, sends that row again, perhaps more than once. So each event carries its row's id. The log is split by player id, so every copy of Noor's event reaches the same notifier. It drops an id it has already pushed, and so does her app.

Sent rows are deleted after a day, and old match rows move to an archive, so neither table grows for ever. Entries can't grow: there's one row per player.

The bill: two more writes for every outcome, the row and its mark. There's a relay to run, and a push comes a moment later than before.

So every join now causes four writes: its entry, later its ending, an outbox row and that row's mark. At the peak, can one store take that?

## Step 9: Split the store by region {#split-store}

At the peak, {{peak_waiters}} are waiting, and each stays {{mean_wait_s}} on average. Divide the one by the other: {{join_rate}} arrive.

Each join causes {{writes_per_join}}, so the store takes {{store_write_rate}}. One store node, one machine, takes {{store_cap}}. The matchers' reads come on top, {{row_reads}}. A read is cheaper than a write, and Go deeper takes most of them off the store.

> Think first: The store must take {{store_write_rate}}. How do we split it without breaking the one-transaction claim?

{{figure: region-load@one}}

Copies won't help. A copy, a second machine holding the same data, can share the reads, but it still takes every write. Splitting entries by a hash of the player id breaks the claim instead. A match's ten players land on different nodes, and one transaction can't take them.

So split by region. Each region's data is a **partition**: one slice of the data, kept on its own node. A match never crosses regions. So a claim's ten entries, its match row and its outbox rows all sit on one node, and one transaction still covers them.

A player's region is fixed by their account. So Noor's one row always lives on Europe's node, and one place in the queue still means one row. Each region's node keeps its own deadlines by its own clock, and has its own relay.

{{figure: region-load@split}}

Regions aren't equal. The busiest, Europe, sits at {{hot_region_util}} of one node at the peak, above the half we plan for. So Europe's node is the biggest we run, and the first thing to watch. Go deeper says how to split it further.

What it costs: if a region's node fails, matching in that region stops until a copy takes over. That copy must hold every match a player was told about. So a write is answered only once a copy has it, and Go deeper explains why.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal evening: Noor joins and is matched.

{{figure: flow-match}}

1. The next evening, Noor's app sends a join for Ranked in Europe to the queue service.
2. The queue service writes her entry on Europe's store node, with her rating and a deadline from the store's clock, and answers "waiting".
3. On the next tick, the matcher that owns Ranked in Europe reads the bucket, and tries each player as the anchor, oldest first.
4. It finds nine players within Noor's window, and takes all ten in one transaction, with the match row and ten outbox rows.
5. The relay reads the new outbox rows, sends the ten outcomes to the log, and marks them sent.
6. The notifier finds Noor's connection node in the registry, and pushes her outcome there.
7. The node sends it down her open connection, and her app shows the match.

The second is a wait that runs out.

{{figure: flow-timeout}}

1. On a night when nobody near him joins, Theo's entry gets a deadline {{max_wait_s}} after he joins.
2. Each tick his window grows, and each tick the matcher finds nobody.
3. At his deadline, matchers skip his entry, and a state check says "timed out".
4. The sweeper marks it expired, and writes an outbox row in the same transaction.
5. The relay sends the outbox row to the log, and the notifier picks it up.
6. Theo's connection node pushes it, and Theo is told no match was found.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the quiet hour, the claim, and a leave against a match. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the sizes, the wait limit, leaving, how players hear |
| 8 | Steps 1 and 2: one table, then a window that grows |
| 8 | Steps 3 and 4: deadlines, then buckets |
| 12 | Steps 5 and 6: the claim, and a leave against a match |
| 12 | Steps 7 to 9: push, the outbox, and the split store |

Don't open with arithmetic. Give the two sizes from the scope, then do each sum where it decides something. Here, that's the players looked at each tick against one matcher, and the writes against one store node.

Expect a push on one of these. Each is answered under Go deeper.

- A phone sends its join twice. Does the player hold two places?
- The match needs a game server first. What changes in the claim?
- Europe's store node dies just after a match. Is the match lost?
- Why not keep the waiting players in memory, sorted by rating?
- Whose clock decides that a wait is over?
- Top players still time out at night. What would you try?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each requirement and number break it. Each fix lives somewhere on the final map.

1. One table and an index found a match whenever a newcomer completed one.
2. Quiet hours: a window that grows with waiting, and a matcher on a tick.
3. Waits that must end: a deadline in the entry, which every reader obeys.
4. Too many players for one matcher: a bucket per mode and region, with one owner.
5. Two matchers, one player: a claim in one transaction that takes only waiting entries.
6. A leave against a match: the same rule, so the store puts the two in order.
7. Telling players: a long-lived connection, a log, and a registry of nodes.
8. A crash between commit and send: the outcome in the same transaction, sent by a relay.
9. Too many writes for one node: the store split by region.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A join sent twice {#join-twice}

Noor's app sends a join, the reply is lost, and the app sends it again. One row per player already stops a second place. The second join finds her waiting row, and gets it back.

But the retry can arrive late. Say her first join matched her within a second. The retry must not start a wait she never asked for.

So each join carries a key the app makes, a random id for this press of Play, and the entry keeps it. A join whose key matches answers with that entry as it is, even if it has ended.

A join with a new key starts a new wait, with a new entry id. It may do so only once the last wait was cancelled or expired, or the game has reported her match over. "Matched" alone isn't enough, since she's still playing.

Until then a new join is refused with her current state. To switch to Casual while she waits, her app leaves Ranked first.

### When a match needs a game server first {#server-first}

Our claim is one quick transaction, and the match is final once it commits. Some games must first find a free game server, which takes seconds. A transaction can't stay open that long holding ten row locks.

So the claim becomes two steps. First, the matcher marks the ten entries claimed, with its claim id and a time limit, in one transaction. A hold like this, which runs out unless it's confirmed, is a **lease**. Then the matcher asks for a server.

When it has one, it confirms. It marks the ten matched, only where they still hold its claim id and the time hasn't run out. All ten, or none.

{{figure: slow-matcher}}

If the matcher dies while holding players, their claims run out. Every reader then treats a lapsed claim as waiting: the next pass, a leave and the sweeper. If the matcher was only slow, its confirm comes after the limit, so the store refuses it, as {{fig:slow-matcher}} shows. Set the limit above a normal server search, yet short enough that players barely notice a failed one.

A leave cancels a claimed entry too. The confirm then finds nine, and releases the other nine to waiting. The deadline still counts: a claimed entry past its deadline is never confirmed, and the sweeper expires it once its claim lapses.

### A store node fails {#store-fails}

Each region's node has two copies on other machines, called replicas. How the copies are kept up to date decides what a failure loses.

Say a copy is updated after the node answers. Matcher B's claim commits, and ten players are told they're matched. Then the node dies before any copy has the claim. A copy takes over with all ten still waiting, and the next pass could put Noor in a second match.

So the node answers only once a copy has the write too. That's **synchronous replication**: a write is answered only once the copy has it. It costs one trip to a copy per write, but nothing a player was told is ever lost, as {{fig:failover}} shows.

With two copies, the node waits for whichever answers first, so one slow copy doesn't stall every write.

{{figure: failover}}

Before a copy takes over, the old node is fenced: cut off so it can take no more writes. Otherwise a node that was only slow could come back and accept a claim the new one never sees.

While the copy takes over, matching in that region stops, and joins and leaves get an error and retry. A deadline that passes in the gap is still a deadline. Once the copy is up, those entries read as over.

### Keep the waiting players in memory {#pool-in-memory}

Why not keep the waiting players in memory, kept sorted by rating? It's the commonest push here, and it's about reads. Each tick, every matcher reads its whole bucket from the store. That's {{row_reads}} at the peak, {{hot_region_reads}} on Europe's node alone.

So a matcher can keep its bucket in memory, sorted by rating. It loads the bucket once. After that, each tick reads only the rows changed since the last one, through an index on when a row last changed. That's the joins and endings, a small part of the whole.

The memory is only a copy, and it can be stale. That's safe: the claim still checks every row in the store, so a stale player costs a rolled-back claim, never a second match. A matcher that restarts, or takes over a bucket, rebuilds it with one full read. The store stays the truth.

### Whose clock ends a wait {#clocks}

Every deadline and every waiting time comes from one clock, the store node's. The queue service writes the deadline as the store's `now()` plus the limit, never a time from its own clock. A claim compares with the store's `now()` too.

So a matcher whose own clock runs a few seconds fast changes nothing. The app shows a countdown from its own clock, but that's only for show, and the store's answer wins.

If the store's clock jumps, all of a region's deadlines move with it. A jump forward ends waits early, and a jump back stretches them. So the store's clock is corrected in small steps, never in jumps.

### Still too thin {#still-thin}

Theo, at the very top, may find nobody even at the cap. Here are ways to help, in the order to try them.

- Set the cap from data. Look at how far apart matched players were, and how many timed out, by hour and by band.
- Merge neighbouring regions for the top bands at night. A top player in Europe may accept a server nearby, with a little more delay.
- Tell players the likely wait before they join, from the last hour's waits in their band. A player told "about four minutes" is less likely to leave.

### Parties and ready checks {#parties}

A party of three joins as one entry, with its three players and an average rating. A claim then needs entries whose sizes add up to five on each team, which makes the search harder.

A ready check asks each player to accept before the match is final. A claim then makes a proposal, with its own short deadline, such as ten seconds.

If all ten accept, it becomes a match. If one declines, or the time runs out, the other nine go back to waiting, and the one who didn't accept is out. It's the lease from above, with players confirming instead of a game server.

### What breaks first {#breaks-first}

The busiest region's node comes first. At {{hot_region_util}} of a node at the peak, it has the least room, and it's already the biggest we run. Watch how long its writes take.

When it fills, split Europe by mode, a node per mode. Then a small row per player, on a node of its own, keeps each player to one place in the queue. A join takes that row first, and an ending frees it.

{{figure: breaks}}

Next is a matcher whose passes take longer than a tick. Modes needn't draw alike. If Ranked holds {{hot_mode_share}} of Europe's players, its bucket takes {{hot_mode_bucket}}, past the {{matcher_plan}} we plan for.

Split a hot bucket by rating range. Each matcher anchors only its own range, but reads {{max_window}} past each edge, so a grown window still sees across. Two matchers may then want one player near an edge, and the claim settles it.

Then come thin hours, which show up as timeouts climbing at night. A lost connection node and a stopped sweeper are the mildest: players reconnect or hear "timed out" on time, and nothing waits on the sweeper.
