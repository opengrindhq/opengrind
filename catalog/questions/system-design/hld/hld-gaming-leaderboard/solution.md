## The question {#question}

A mobile racing game called Driftline wants a leaderboard. It ranks tens of millions of players by the points they earn in matches, for each day and each season, for the whole world and for each region.

A player sees the top players, their own rank and the players around them, within seconds of a match ending. Each result must count once, a score no one could have played must stay off the board, and a lost board must come back.

{{figure: question}}

We'll follow one player, Mira, who plays Driftline in Europe.

At 20:14 she finishes a ranked match worth 380 points. That takes her season total to 4,200.

Here's one problem to keep in mind. Mira sits near the middle of the season board, with about {{median_count}} above her, as {{fig:middle}} shows.

The top ten is easy to find. How do we tell Mira her rank in a few milliseconds? Step 2 answers it.

{{figure: middle@question}}

## What we're building {#scope}

Ask first. These answers shape everything after.

| You ask | They say |
|---|---|
| How many players, and how often do they play? | About {{season_players}} have a score this season. On a given day {{daily_players}} play, and each finishes about {{matches_per_day}}. |
| What does a player see? | The top {{top_k}}, their own rank, and the {{neighbours}} on each side. Most views are the screen right after a match, about {{opens_per_day}} a day for each player. |
| Is the score the best match, or points added up? | Points added up. Every match earns points, and the board ranks the total for the period. |
| Which boards are there? | A day board and a season board of {{season_days}}, each global and for the player's region. There are {{regions}}. The global day ends at midnight UTC, and each region's day at midnight in its one fixed time zone. |
| How fresh, and how exact? | A result should show within {{freshness_s}}. Ranks must be exact, because rewards at the end of a season go by rank. |
| What if two players have the same total? | We need a rule players accept as fair, the same everywhere a rank is shown. |
| Who decides a match's result? | Ranked matches run on our game servers. Some solo modes run on the phone. Cheating is a real problem. |
| Can a result be sent more than once? | Yes. Game servers retry when they hear nothing back, and players retry on bad networks. |

So we take match results and keep four kinds of board: day and season, global and regional. Each player sees the top, their own rank and their neighbours, exactly and within seconds.

At peak, {{results_peak}} arrive, and players open the board {{opens_peak}}.

We're not building matchmaking or paying out rewards. Friends' boards, tournaments and a board too big for one machine come back in Go deeper.

## Step 1: Rank players by their total {#one-table}

A player opens the board. They want the top players, and their own rank among everyone.

> Think first: What's the simplest way to show the top players and Mira's own rank?

Keep a table of totals, one row per player for the season. When a match ends, a score service adds its points to the player's row. Mira's match adds 380 to her row, so it reads 4,200.

Put an **index** on the total. An index is a copy of one column kept in sorted order. A query, our question to the database, can then read the totals in order without scanning the whole table.

Rank servers, the servers a phone asks when a player opens the board, run two queries.

```sql
-- the top list
SELECT player, season_total FROM totals
ORDER BY season_total DESC LIMIT 100;

-- Mira's rank: one more than the players above her
SELECT COUNT(*) + 1 FROM totals
WHERE season_total > 4200;
```

The first sorts by total, highest first, and keeps the first {{top_k}}. It reads the top of the index, which is cheap. The second counts the rows with a higher total than Mira's, then adds one for Mira herself.

Her neighbours are the rows just above and below hers. {{fig:rank-query}} shows eight players, and the rows Mira's rank counts.

{{figure: rank-query}}

Working out every rank in a nightly job would be simpler still. But then a match Mira plays at 20:14 changes nothing on her screen until the next day.

For a player near the top, the count walks a few rows. But Mira is in the middle.

## Step 2: Find a rank in the middle {#ranked-index}

Back to our problem. Mira has about {{median_count}} above her. The index keeps them in order, but a count still walks every one.

At a database's pace that takes {{count_s}}. And players open the board {{opens_peak}}.

> Think first: Mira has about {{median_count}} above her. How do we find her rank without counting them?

{{figure: middle@ranked-index}}

Storing each player's rank in a column doesn't help. When Mira climbs, every player she passes moves down one, as {{fig:climb}} shows. Near the middle, one match passes thousands of players, so it rewrites thousands of rows.

{{figure: climb}}

What we need is an index that knows counts. Picture the players in score order in a bottom lane. A few also sit in a middle lane, and fewer still in a top lane, so a search can skip ahead. Each link says how many players it passes, counting the one it lands on.

This is a **skip list** with counts: a sorted list with extra lanes of links that skip ahead. {{fig:walk}} shows one for eight players, A to F, then Mira, then G, in score order.

{{figure: walk}}

To rank Mira, start at the top lane and add up the links you take. The link from the start to C passes 3: A, B and C. C is still above Mira, so take it. The next top link, C to G, would go past Mira, so drop a lane.

C to E passes 2, D and E. E to Mira passes 2, F and Mira herself.

The hops add up to 7: six players above her, plus Mira. So she's seventh. Counting would have walked six rows here, and {{median_count}} on the real board.

The walk needs Mira's score to know when to stop, so the board also keeps a map from player to score. A rank is one lookup, then the walk, about {{index_steps}}. A new total moves one entry and changes the counts on the links it crosses.

Some stores offer exactly this as a sorted set, such as Redis's. It lives in memory, on its own server, which we'll call a node. The season board takes {{board_bytes}}, a small part of one node's {{node_memory}}.

| Option | Verdict |
|---|---|
| Store each player's rank in a column | Breaks: one climb rewrites the rank of everyone she passes |
| Keep a count of players at each total | Works at a cost: a rank is a sum of counts, which needs a tree of score ranges, each branch counting its players, kept in step with the totals table |
| An ordered index in memory whose links know how many they pass | Our pick |

So the board sits beside the database, on one node. For now, the score service adds a match's points to both, one after the other, and rank servers ask the board. The price is a second copy of the totals that must follow the database.

## Step 3: Serve the same top list to everyone {#top-list}

Every view also reads the top {{top_k}} from the board. That's {{top_rows}}, and every copy is the same list.

> Think first: Thousands of views a second each read the same top list. Where should it come from?

The board can take it. With the top list read on every view, it does {{board_ops}}, about {{board_share}} of a node.

That share counts requests, though. A top-list read sends {{top_k}}, where a rank read sends one number. So most of the board's work goes into sending the same list again, and fixing that is a trade, not a rescue.

The top list is the same for everyone, and it changes a few times a second at most. So each rank server reads it from the board once every {{top_refresh_s}}. It keeps that copy in a **cache**: a fast copy kept close by, so the same answer isn't fetched again.

A view takes the top list from the cache. It asks the board only for Mira's rank and the rows around her.

One rank server answers about {{view_rate}}. So the peak needs {{rank_servers}}, counting one spare.

Together they read {{cached_rows}} of top list from the board, as {{fig:top-load}} shows. That's for one board; later steps add more.

{{figure: top-load}}

Copies of the board would share the load too, but as more nodes all reading out one list.

{{fig:view}} shows where each part of Mira's page comes from. Names and pictures come from a profile cache, since the board holds only ids and scores.

{{figure: view}}

The top list can now be up to {{top_refresh_s}} old. So the page puts Mira's own row in at her fresh rank, and she never sees herself behind.

Two problems remain. The score service still writes the database, then the board. And a game server that hears nothing back sends the same result again.

## Step 4: Record a retried result once {#record-once}

Mira's match ends at 20:14. The game server sends her 380 points to the score service. The reply is lost, so the game server sends them again.

Her total goes from 3,820 to 4,580, not 4,200.

> Think first: The same result arrives twice. How does the database count it once?

{{figure: retry@sent-twice}}

Keep every result in a table of its own, keyed by its match and its player. The score service inserts the result and changes the totals in one transaction: a group of writes that all happen, or none do. The commit is the moment they're saved for good.

```sql
BEGIN;
INSERT INTO results (match_id, player, points, ended_at)
VALUES ('m-81f3', 'mira', 380, '20:14:00')
ON CONFLICT (match_id, player) DO NOTHING;
-- only when a row went in:
UPDATE totals SET season_total = season_total + 380
WHERE player = 'mira';
COMMIT;
```

The insert skips a row whose key is already there. So the second send changes nothing, and answers with Mira's current total, 4,200. The pair of match and player is an **idempotency key**: a key that names one piece of work, so doing it twice has the effect of doing it once.

{{figure: retry@recorded}}

The key decides in one step, inside the database. Checking for the row and then inserting would race: two sends at once both find nothing, and both insert. Remembering recent results in memory fails too, since a restart forgets them.

An answer is a promise, so the database copies each commit to a standby machine before it answers. If the main machine fails, the standby takes over holding every result we confirmed. Copying after the answer could lose the last few for good.

{{figure: tables}}

{{fig:tables}} shows the two tables. We pay a transaction per result, {{results_peak}} at peak, each waiting a moment for the standby. Every result is kept, {{stored_season}} over a season, which one database holds.

But the board is still written after the commit. If the score service crashes between the two, the retry finds the row and stops. The board never gets Mira's points.

## Step 5: Keep the board in step with the database {#board-from-log}

The score service commits Mira's result, then crashes before it reaches the board. The game server retries, finds the result recorded, and stops. The board never hears of it, as {{fig:crash}} shows.

> Think first: The service commits and crashes before touching the board. When does the board find out?

{{figure: crash}}

Retrying the board write doesn't help, since the crash takes the retry with it. Writing the board first is worse: a crash then leaves points on the board that were never recorded.

So the change for the board goes into the same transaction. Beside the result and the total, the transaction writes a row to an **outbox**: a table of changes saved with the data, for someone else to publish later.

A relay, a small worker of its own, reads each new outbox row. It publishes the change on a log, such as Kafka. A log is a list of messages that only grows, and each reader works through it at its own pace.

The log is split into parts by player. All of one player's changes go to the same part, so they stay in order. A board updater, another worker, reads the log and writes the board. {{fig:handoff}} walks one change through.

{{figure: handoff}}

The score service never touches the board now. It answers at the commit, with Mira's new total, and if anything later fails, the outbox row waits for the relay.

In exchange, the board lags a little, well inside {{freshness_s}}, as {{fig:freshness}} shows. Mira's screen doesn't wait for it.

The game server hands her new total to her phone with the match result, and her phone sends it with her first view. The rank server counts the scores above that total and adds one. So her rank is right before the board holds her.

Her neighbours are read around that total too, skipping her old row. A phone that sends a made-up total fools only its own screen.

{{figure: freshness}}

One gap is left. An updater that restarts after writing a change, before it marks the change done, gets that change again.

## Step 6: Make a repeated change harmless {#set-total}

The updater adds Mira's 380 points and restarts before it marks the change done. It's given the change again, adds 380 again, and the board shows 4,580.

> Think first: The same change reaches the updater twice. What must the board do?

This is **at-least-once delivery**: every message arrives, which means some arrive more than once. The board has to make a repeat harmless.

So each change carries the player's new total from the database, not the points. The updater sets that total on the board, and only if it's higher than what the board holds. A repeat sets the same value again.

{{figure: repeat}}

In {{fig:repeat}}, the board holds Mira at 3,820 and the change says 4,200. Adding the points twice gives 4,580. Setting the total twice gives 4,200.

Setting whatever comes isn't enough. The log keeps each player's changes in order, but an updater that restarts reads it again from its last saved place. It meets the older change that set 3,820 after the board already holds 4,200. In play a total only grows, so the lower one is dropped.

The compare and the set are one atomic step, one that no other write can come between. It's a small script that runs on the board's own store. Reading the score and then writing it from the updater would race with a second updater.

```text
set_higher(board, player, total):
  if board has no score for player, or total > its score:
    set player's score to total
```

Adding the points and remembering which changes were applied also works, at a cost: that memory must survive restarts and be written with the board in one step. Setting the total needs neither.

The catch is a total that can't go down. A voided match, one cancelled after it counted, needs its own path in Go deeper. And the board is now a copy the database can always produce again, which matters when it's lost.

## Step 7: Rebuild a lost board {#rebuild}

The node holding the board fails. Its **replica**, a copy of the board kept on a second node, takes over. But the replica was a moment behind, and Mira's last change never reached it.

> Think first: The board's node and its replica are both lost. What do we lose, and how do we get the board back?

The replica is copied without waiting, so a failover, the replica taking over, loses the last writes. Here, the new node still says 3,820. The fix is the log: the updater reads it again from a little before the failover, and sets the totals the replica missed.

{{figure: failover}}

Now say the node and its replica are both lost. The updater loads the season's totals from the database, setting each row on the board, while the log keeps delivering live changes. Neither waits for the other.

{{figure: reload}}

That's safe because both only set a higher total. In {{fig:reload}}, the load reads Mira's 3,820 just before her match commits.

The log's change to 4,200 lands first. The load's older total then arrives, is lower, and is dropped. Whichever comes first, the board ends on 4,200.

Saving the board to disk every few minutes, and reloading that, can speed a load but not replace one. It misses the minutes since the save, which only the database and the log hold.

The season board loads in about {{rebuild_s}}. Until then, ranks are wrong, since most players aren't back. A top list read from a half-loaded board would be wrong too.

So the updater marks the board as loading until the load ends. Meanwhile rank servers keep the top list they read before the loss, marked as a few minutes old. Mira sees it and her own total, with her rank shown as updating. Results are still recorded, since the database never stops.

## Step 8: Break a tie by who got there first {#ties}

Mira reaches 4,200 at 20:14. Theo, also in Europe, reaches the same total at 20:31.

The board puts equal scores in player id order, which has nothing to do with play. So Theo shows ahead.

> Think first: Mira and Theo both have 4,200. Who is ahead, and where does the board keep that?

{{figure: same-total@by-id}}

Whoever got to the total first should be ahead. But the board orders by one number per player, so the time has to go inside it.

A number is stored as bits, ones and zeros, and the high bits count for the most. So put the total in the high bits, and the seconds left in the season in the low bits. That's a **composite score**: one number that holds the total, then a tie-break.

```text
score = total * 2^b + seconds left in the season
b = the bits a season of seconds needs
```

Multiplying by two to the power b moves the total up, leaving b bits for the time. Mira got there earlier, with more seconds left, so her number is bigger. A higher total always wins, since the time never reaches the total's bits.

{{figure: same-total@packed}}

The number must fit the {{double_bits}} that a double holds exactly. A double is the kind of number a sorted set stores, and past that size it rounds.

The total needs {{total_bits}}, and b is {{time_bits}}. That's {{key_bits}} together, as {{fig:bits}} shows.

Milliseconds would need {{key_bits_ms}}, so close scores would round into each other. Two players who reach one total in the same second fall back to player id.

{{figure: bits}}

The time we pack is the moment their total last went up: the end of their latest match that added points. A match worth no points leaves it alone, so it can't cost a player their place, and the time never goes back.

The database keeps that time with each total, and each change carries the packed number, so a repeat or a rebuild packs the same one. The set script from Step 6 now compares packed numbers. Mira's phone gets the packed number too, for her first view.

Looking up each player's time after reading the board works too, at the price of a second lookup per row, and two orders that disagree.

## Step 9: Give each region its own board {#regions}

Mira wants to see where she stands in Europe. The players above her on the global board come from every region, so counting only Europeans walks past all {{median_count}}.

> Think first: Mira wants her rank among European players only. How does the board answer?

The links count every player they pass, whatever their region, so a filter can't use them. {{fig:europe}} shows our eight players with their regions.

{{figure: europe}}

Finding the two Europeans above Mira means walking all six players above her, and millions on the real board.

So each region gets its own board, beside the global one. A player's region is fixed for the season and kept on their totals row. Each change carries it, and the updater sets two boards: the global one and the player's region's.

Mira's rank in Europe is the same walk, on Europe's board. B, D, Mira and G are on it, and the walk finds her third.

If a player could change region mid-season, their total would have to move between boards. Fixing the region avoids that.

Every player now sits on two boards, so memory doubles, and each change makes two writes. Both still fit on one node.

## Step 10: Start a new board each day and season {#periods}

A match of Mira's ends at 23:59:40, Europe's time, and its result arrives at 00:00:05. Suppose Europe's day board is cleared at midnight. Her match lands on Tuesday's board, though she played it on Monday.

> Think first: The day ends while Mira's match is still being recorded. What happens to the board, and to her result?

{{figure: midnight}}

Clearing a board deletes millions of entries at once, which stalls the node. Setting every score to zero is as bad. Both still put Mira's late result on the wrong day.

So we never clear a board. Each board is named by its period and its scope, such as Europe's board for one day. That name is a **period key**.

```text
day:2026-03-03:europe
season:s14:global
```

The global day ends at midnight UTC and Europe's at midnight in Europe, so the two boards need a day total each. The transaction keeps three totals: the global day's, the region's day and the season's, each with its own time reached. Each change carries all three, so the updater sets {{boards_per_result}} for each result, as {{fig:boards}} shows.

{{figure: boards}}

A ranked result counts in the period its match ended in, by our game server's clock. A solo result counts when it first reaches us, a time kept with its key. The phone's clock is in the player's hands, so we never use it.

Midnight needs no work: setting a score on a missing board creates it, so the day's first result makes the new board.

The old board takes late results for {{late_min}} after midnight. Then a closer, a job that ends periods, marks the day closed in the database. Every result transaction checks that mark and leaves a closed day's total alone, so a later result counts in the season only.

The board may lag, so the closer works out the standings, the final ranks, from the database's totals and times. Then it drops the board, as {{fig:close}} shows.

{{figure: close@periods}}

A log read again could set a score on the dropped board and create it anew. So the store keeps a closed mark for each dropped board, longer than the log keeps changes, and the set script refuses a marked board.

More boards cost more. Writes reach {{write_ops}} between them, and each rank server keeps a top list for every open board.

All open boards take {{all_bytes}}, {{memory_share}} of one node's memory, so they still fit on one. A rebuild now loads every open board, {{rebuild_all_s}} in all.

So far, every result is taken at its word, so one that could not have been played would top every board.

## Step 11: Decide who reports a score {#signed-results}

Dax changes the app on his phone to send a ranked score ten times the best ever played.

> Think first: Dax's app sends a huge ranked score. What stops it reaching the board?

{{figure: sources}}

Taking the score the phone sends fails, since the phone is in the player's hands. A limit fails too, because Dax sends a score just under it. Signing results inside the app fails as well. A signature is a stamp made with a secret key, and here the key ships with the app, where anyone can pull it out.

So ask who actually knows the result. A ranked match runs on our game server, so the server sends the result, signed with a key that never leaves our machines. A design where the server decides what happened is called **server-authoritative**.

Solo modes run on the phone, so a solo match starts with a ticket from us. It holds a match id, the player, the game's build, a seed and an expiry, all signed.

The seed is a number that fixes the game's random parts, such as traffic on the track. The id and the seed come from a secure random source, one no one can predict, so Dax can't guess the next one.

The game is deterministic: the same build, seed and inputs always play out the same way. The phone sends back its inputs, every steer, brake and boost, and we keep them in a file store by match id.

The ticket's match id is the result's key, so a ticket counts once. A player holds only a few open tickets at a time, so Dax can't collect seeds and play only the luckiest.

A ticket lasts {{ticket_hours}}, so play offline for longer than that doesn't count on a board.

But nothing yet checks that a solo result's inputs give its points.

## Step 12: Hold a doubtful score for a check {#held-results}

Dax sends a ticketed solo result with made-up inputs and a huge score. Playing every solo match again would catch him, but it takes {{replay_all_cores}}, each core a processor playing one match at a time.

> Think first: A ticketed solo result could still be made up. Which results do we check, and how?

{{figure: replay-cost}}

Trusting results and cleaning up later fails too: a cheater sits at the top, seen by everyone, for hours.

Instead, run cheap checks on every result, and refuse the impossible straight away:

- a valid signature or ticket
- no more points than the mode gives
- a match length the mode allows
- a sane number of matches in the last hour

{{figure: checks}}

A solo result that is possible but odd, far above the player's usual or high enough to reach the top, is held. About {{flagged_pct}} of solo results are held, {{held_peak}}.

A held result is inserted with the status held. Totals and boards stay as they were, and the outbox asks for a check instead.

A match checker plays the match again, on the build its ticket names, from its seed and stored inputs. That's a **replay check**.

If the points match, one transaction releases the result. It flips it from held to counted, only if it's still held, adds its points and writes the board's change. If they don't match, the result is marked refused.

The checker needs {{replay_cores}} with every core busy, so we run several times that, or held results queue at peak.

Ranked results get only the cheap checks, since our own server ran the match. A replay can't catch a bot, whose inputs play a real match; Go deeper takes that up.

Counting a result now and voiding it later would be faster for honest players. But it sits at the top until then, and lowering a total needs its own path. So when an honest player has a great match, it waits a few minutes, and the screen says it's being checked.

Holding also changes the close. Ordinary results still stop counting in a day {{late_min}} after its midnight. But a released result counts in the day its match ended in, so the closer waits for that day's held results, at most {{held_wait_min}}. One released later counts in the season only.

{{figure: close@held-results}}

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one result on a normal evening, end to end.

{{figure: flow-result}}

1. Mira's ranked match ends at 20:14. The game server signs her 380 points and sends them with the match id.
2. The score service checks the signature and the limits. The result is possible and usual, so it counts.
3. One transaction inserts the result, raises her season total from 3,820 to 4,200 and both her day totals, and writes the change to the outbox.
4. The score service answers with her packed score, and the game server passes it to her phone. Her first view sends it, and the rank server counts the scores above it, plus one.
5. The relay publishes the change on the log, in Mira's order.
6. The updater sets her packed score on her day and season boards, global and Europe's, keeping the higher.

The second is Mira opening the season board.

{{figure: flow-view}}

1. Her rank server already holds the top list, read from the board under {{top_refresh_s}} ago.
2. It asks the board for Mira's rank, then for the rows around it.
3. Names and pictures come from a profile cache; the board holds only ids and scores.
4. The page shows the top list, with Mira's own row at her fresh rank.

After each midnight, the closer closes the finished day in the database, works out its standings there and drops its boards. Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the rank in the middle, recording once, and keeping the board in step. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the boards, how fresh, how exact, ties, who reports a score |
| 12 | Steps 1 to 3: a table, an index that counts, the top list |
| 13 | Steps 4 to 7: record once, the outbox, set the higher total, rebuild |
| 8 | Steps 8 to 10: ties, regions, days and seasons |
| 7 | Steps 11 and 12: who reports a score, and held results |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the count in the middle, the board's memory, the packed score's bits and the cost of replays.

Expect a push on one of these. Each is answered under Go deeper.

- What if the board outgrows one node?
- A cheater's matches are voided. How does a total go down?
- Does an open board move by itself?
- Can rank servers read from the replica?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a table of totals, and met each requirement in turn.

1. A rank in the middle: an index in memory whose links count the players they pass.
2. The same top list for everyone: a copy on each rank server.
3. A result sent twice: its key, in one transaction with the totals.
4. A crash after the commit: an outbox, a relay, a log and an updater.
5. A change delivered twice: set the total, keeping the higher.
6. A lost board: the log again, or a load from the database.
7. Equal totals: the time packed into the score.
8. Regions, days and seasons: a board for each, named by period and scope, and closed in the database.
9. Cheats: our servers report ranked scores, and we play a doubtful solo match again before it counts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When one board no longer fits {#one-board-too-big}

Say Driftline grows {{scale_up}}. All open boards would need {{big_bytes}}, against one node's {{node_memory}}.

Writes would reach {{big_writes}}, past what one node takes. So the boards must be split.

Split each board by player, over a few nodes. Each part counts the scores above Mira's, and the rank server adds the counts. For neighbours, each part returns its nearest rows on each side of her score, to be merged. The top list merges each part's top list.

{{figure: shards}}

One slow part now slows every view, so each ask has a short timeout, say 50 milliseconds. If a part misses it, the rank server uses that part's last count and marks Mira's rank as about.

Splitting by score range keeps a rank to one part, plus the counts above it. But players move between ranges as they climb, and the top range gets every top-list read.

Moving the day boards to a node of their own helps only for smaller growth. At this size, even the season boards need more than one node.

### A total that goes down {#total-goes-down}

Dax's matches are found out after they counted. His total must drop, which keeping the higher refuses.

So a correction is a change of its own kind. The score service lowers the total in the database and raises a version number kept with it. The change carries the version through the outbox and the log, in player order.

The updater keeps each player's version on the board, beside the score. The rule becomes: a higher version wins, even with a lower score. On the same version, the higher score wins, so ordinary changes behave as before.

{{figure: correction}}

An old change read from the log again carries an old version, so it's dropped, though its total is higher. A rebuild's load carries the version from the database, so it races safely too. A banned player taken off the board leaves their version behind as a marker, or a change read again would add them back.

### An open board that moves {#live-board}

Mira leaves the board open. Start by asking again every few seconds, since a view is cheap now: the top list is in memory, and a rank is a short walk.

Pushing over a connection that stays open comes later, when open screens are many. A push server sends the top list and Mira's rank when they change. Ranks below the top change all the time, so it pushes at most every few seconds.

### Reading ranks from a replica {#lagging-replica}

Rank servers could read from the replica, to spread the load. But the replica is a moment behind, so right after a match Mira could see her old, worse rank.

The first view after a match already sends the packed score her phone was given. It counts the scores above that number on whatever node it reaches, so her rank is right even there. Other views can read the replica, since a rank a second old is fine.

### The end of a season {#season-end}

A season ends at a fixed moment, with matches still running, so it gets a longer late window than a day.

Then the closer marks the season closed in the database, and works out its standings from the totals there. Rewards are paid from those standings after a review window. In that window, a cheat found late can still be voided, and the standings worked out again.

### A slow, careful cheat {#careful-cheat}

A careful cheater stays just under every limit and climbs a little each day, so no one result looks odd. Look across a player's history instead. A player whose scores climb faster than their hours of play explain is held more often.

Every result that would reach the top ranks is played again, whatever it looks like. Bots play real matches, so they're caught by how they play, not by their scores.

### Other boards {#other-boards}

A friends' board reads each friend's score from the season board and sorts the few hundred results. It needs no board of its own.

Joint ranks, where equal totals share a rank, count the unpacked totals strictly above, plus one. Far down the board, a share such as the top tenth reads better than an exact rank.

An all-time board never closes, and a tournament is a short board with its own period key. A best-match board keeps each player's best, which keeping the higher fits exactly.
