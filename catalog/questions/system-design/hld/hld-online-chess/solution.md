## The question {#question}

Two players in different countries play a timed game of chess online. Each move must reach the other player at once, the clocks must be fair, and every result must be recorded once. Design the service behind it.

{{figure: question}}

We'll follow one game all the way through. Mei in Osaka and Rafael in Lisbon both press Play for a ten-minute game. They're paired, and Mei plays white.

Here's one problem to keep in mind. Mei moves at 10:00:00 with 7:40 left on her clock, and Rafael's clock starts at 8:05.

At 10:00:01, the server running their game dies. Another server has the game at 10:00:07. What should each clock show then? Steps 6 and 7 answer it.

{{figure: clock-restart@setup}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many games, and how long is one? | {{daily_games}} finish on an ordinary day. A game takes about {{avg_game_min}} of wall time, with about {{moves_per_game}} by both sides together. |
| Which time controls? | One for the design: {{base_min}} on each side's clock. Others only change the numbers. |
| Who decides the clocks and the result? | The service, never a player's app. A slow line must neither lose nor gain time unfairly. A round trip, a message there and its answer back, can take {{rtt_ms}}. |
| Can the same move reach us twice? | Yes. Apps send again when a reply is lost, and a player may have two tabs open. |
| What if a player's connection drops? | Their clock keeps running. They get a short time to come back, then they lose for leaving. |
| How do we pair players? | By rating and time control. A search starts narrow and widens the longer it waits. |
| Can people watch? | Yes, read only. A featured game can have {{watchers_featured}} watching. |
| What is kept? | Finished games, for {{retention_years}}, for review. A rating changes once per game. |

So we're building four things. We pair two players, and play each game with every move applied once and in order. We run both clocks on our side, and record each result once, with both ratings.

We leave out chat, accounts, tournaments, catching cheats, and engines, the programs that play chess. The rules come from a library.

## The numbers that matter {#numbers}

Three numbers shape the design. They come from {{daily_games}}, about {{avg_game_min}} each, and a peak of {{peak_factor}} the day's average.

- At peak, {{peak_live}} are in play at once. That's far more than one server runs, so games are spread over many servers.
- Each player keeps a socket open, an open connection between app and server. That's {{connections}}, more than one machine holds.
- Moves arrive at {{peak_moves_s}}. That's more writes than one database confirms, so the store is split too.

With spares and copies, that's around a hundred machines at most. The load is modest. The hard parts are order, clocks and results.

## Step 1: Send a move to the other player {#first-move}

Mei plays her first move, a pawn. Rafael must see it at once. Start with the simplest design that does that.

> Think first: Mei moves. What's the simplest way for Rafael to see it at once?

Rafael's app could ask the server every second for new moves. That works, at a cost. A move shows up to a second late, and every waiting app sends a request a second for nothing.

Instead, each app keeps a **WebSocket** open to one game server. It's a connection that stays open both ways, so the server can push a move the moment it lands.

{{figure: one-move}}

{{fig:one-move}} follows Mei's pawn.

1. Mei's app sends the move over her socket.
2. The server checks it with a chess library. Is it Mei's turn, and is the move legal?
3. It saves the game's row in a database, with the position and whose turn it is.
4. Only then does it answer Mei, and push the move to Rafael.

The server takes one game's moves one at a time, so two moves never mix. And it saves before it answers. Had it answered first and then crashed, Mei would see her move accepted, and it would be gone.

That's fine for a club. But one server holds every socket and every game, and at our size neither fits.

## Step 2: Run every game on one server of many {#many-games}

At peak, {{peak_live}} are in play, and one game server runs at most {{games_per_server}}. {{fig:live-load}} draws both to scale, with the sockets beside them.

{{figure: live-load}}

> Think first: Once we add servers, who takes Mei's next move?

The simplest idea is that any server takes any move. It reads the game's row, checks the move, and writes the row back.

Now say Mei has two tabs open, and each sends a move to a different server.

{{figure: two-servers}}

Both read that it's Mei's turn, and both moves are legal, so both are written.

| Option | Verdict |
|---|---|
| Any server, reading the row and then writing it | Breaks: two tabs on two servers both write a move for one turn |
| Any server, but the write goes through only if the row hasn't changed since the read | Works at a cost: every move reads the row over the network, and nothing holds the game to end it on time |
| One owner for each game | Our pick |

So each live game gets one owner. Mei's game lives on Server A, in memory, and only Server A accepts its moves. One place decides their order, and it can watch the clocks. A machine that alone accepts the writes for some data is a **single writer**.

A game directory, a small table of game id and server, records who owns each game.

The sockets move onto gateways, servers that hold sockets and pass messages on. A gateway looks the game up in the directory, and forwards Mei's move to Server A. It also registers Mei with Server A, so the owner knows which gateway reaches her. Together, the gateways hold {{connections}}.

The store is split too. At {{peak_moves_s}}, writes outrun one database. So we split it by game id into shards, separate databases that each hold some of the games.

Each group of like machines is a tier. We run every tier at half its limit, the most one machine takes, plus a spare. That's {{game_servers}}, {{gateways}} and {{log_shards}}.

The catch: a game is only as alive as its server. Step 6 comes back to that. First, someone has to create the game.

## Step 3: Pair two players of similar rating {#pairing}

Mei presses Play. Her rating, a number that rises when she wins and falls when she loses, is 1500. She should meet someone close to it, and soon.

> Think first: Mei waits at 1500. How long should she wait for a close match, and what if none comes?

A matcher, one for each time control, keeps the waiting players in memory, sorted by rating. Each search starts with a narrow **rating window**: the range of ratings it will accept. Every few seconds it waits, the window widens.

{{figure: waiting-line}}

In {{fig:waiting-line}}, Mei waits at 1500 and Rafael at 1540. Each window starts at 25 points either side, and widens by 25 every four seconds. After four seconds, each window holds the other, and they're paired.

A fixed window would fail the strongest players, who might never find a match. A widening one trades evenness for time.

Once they're paired, the matcher picks a game server with room. It first writes the game's own row in the store: the players, their colours and the time control. Only then does it write the directory and tell both apps.

One matcher is enough. Searches arrive at {{search_rate}}, and each waits about {{avg_wait_s}}. So about {{match_pool}} wait at once, which one machine holds easily.

A second search from Mei replaces her first. If the matcher dies, a spare takes over and the apps search again. If a paired player never moves, the game is called off, and no rating changes.

Mei and Rafael are now playing on Server A. But the line between Mei's phone and Server A is not reliable.

## Step 4: Apply each move once, in order {#lost-reply}

Twelve moves are played. Mei plays her knight, and Server A accepts it as move 13. But her connection stalls. Neither the reply nor Rafael's answer, his queen at move 14, reaches her.

Her app gives up and puts the knight back, so Mei plays her bishop instead. When the line returns, the bishop arrives after Rafael's queen. It's legal there, so it's played as move 15, on a board Mei never saw.

{{figure: reply-lost@unnumbered}}

> Think first: How can Server A tell Mei's bishop, meant for the same turn, from a new move?

Dropping a move that matches one already played won't do, since the same move can be legal twice. An id on each request catches the knight sent twice, but the bishop is a new request.

What the bishop lacks is its place in the game. So every move carries its move number, counted from one across both sides. Mei plays white, so her moves are the odd ones. A number that gives each message its place in order is a **sequence number**.

The owner accepts a move only if its number is the next one.

- Mei's knight arrives as 13. That's next, so it's played.
- Her app sends the knight again as 13. Same move, same number, so it gets the same answer.
- Her bishop arrives as 13. That number is taken, so it's refused, with moves 13 and 14 attached. Mei sees Rafael's queen.

{{figure: reply-lost@numbered}}

A second tab is no different. The move that arrives second is refused.

The game's row becomes a log, one row per move. A row's key, the values that pick it out, is the game and the move number. So the store itself refuses a second move at one number.

```sql
-- Server A appends Mei's knight
INSERT INTO moves (game, move, played)
VALUES ('mei-rafael', 13, 'knight');
-- (game, move) is the key, so a second row for move 13 is refused
```

{{figure: move-rows@lost-reply}}

One more rule. Each shard keeps {{log_copies}} of every row, on separate machines, and a write counts once two hold it. So one machine can fail without losing an answered move. A copy made later, in the background, would lose the last few.

The price is a few milliseconds a move, waiting for that second copy. And while a shard replaces a failed machine, writes pause for a few seconds; apps show "reconnecting" and send again.

Each accepted move also stops one clock and starts the other. Whose clock is that?

## Step 5: Keep the clock fair on a slow line {#slow-line}

Rafael's round trip is {{rtt_ms}}. Each of his moves spends part of that on the wire before Server A sees it.

> Think first: Whose clock counts, and what is Rafael charged for each move?

| Option | Verdict |
|---|---|
| Each app runs its own clock and reports it | Breaks: any player can slow a clock, or lie about it |
| The server charges from sending Mei's move to Rafael's answer arriving | Works at a cost: Rafael loses {{lag_full_s}} of his {{base_min}} a game, for a line he can't fix |
| The server's clock, forgiving measured lag up to a cap | Our pick |

The server runs both clocks, by its own clock. When it accepts a move, the mover's clock stops and the other one starts.

{{figure: clock-charge}}

{{fig:clock-charge}} follows one of Rafael's moves. Charged the whole trip every move, he'd lose {{lag_full_s}} a game, enough to decide a close finish.

So the server measures each player's delay from pings: small messages the app answers every few seconds. It takes that delay off the time it charges, up to a cap of {{lag_credit_ms}} a move. That's **lag compensation**. Rafael now loses {{lag_charged_s}} a game, not {{lag_full_s}}.

The owner's timer ends a game only once the mover's time is gone plus the credit, so a move sent just in time still counts.

The cap matters because a cheat could fake slow pings. It bounds what that buys: {{lag_credit_ms}} a move, about {{lag_gain_s}} over an average game. Go deeper shows how a faked delay gives itself away.

So a cheat still gains a little, and the cap is a judgement, tuned from measured round trips.

Both clocks now live in Server A's memory, as counters. What if Server A dies?

## Step 6: Hand a game over when its server dies {#server-dies}

Server A dies one second after Mei's move. Mei and Rafael wait, and so do the thousands of other games on it.

> Think first: Server A dies. How does Mei's game find a new home, and what does the new home need?

A hot copy, a second server applying every move as it happens, doubles memory and traffic. The log already holds every move, so we rebuild instead.

First, someone must notice that Server A is dead, and only one server may take each game. So a server owns its games on a **lease**: ownership for {{lease_s}} at a time, renewed every second while it's healthy. A dead server stops renewing, and its lease ends by itself.

The directory checks every second for leases that ran out. When Server A's does, it hands each of A's games to a server with room. Mei's goes to Server B.

{{figure: takeover}}

Server B reads the matcher's row and every move from the log. It replays the moves through the chess library, and has the position back. Nothing answered is lost, since each answered move sits on two machines.

The sockets stay on the gateways. Each looks the game up again, and registers its players with Server B. Mei's app resends any move that got no answer, and its number makes that safe.

A replay takes seconds. Each server runs about {{live_per_server}} at peak. A live game is half played on average, about {{moves_so_far}}, so a dead server's games hold about {{replay_moves}}.

Spread over the other servers, each takes about {{per_survivor}}, read in parallel from many shards.

The directory now decides every hand-over, so it keeps copies on several machines, and a write counts once most hold it. If it's down anyway, gateways keep using the owners they know; only new games and hand-overs wait.

When a server dies, its games pause for up to a lease, plus the replay. And the clocks were counters in Server A's memory, so they died with it.

## Step 7: Keep the clocks right through a restart {#restart}

Here's the problem from the start. Mei moved at 10:00:00 with 7:40 left, and Rafael had 8:05. Server A died at 10:00:01, and Server B has the game at 10:00:07.

> Think first: Server B has the game at 10:00:07. What does each clock show, and where did those numbers come from?

{{figure: clock-restart@counter}}

A counter in memory is simply gone, so Server B could only reset or freeze the clocks. Saving the counters every second costs a write a second per game, and is still a second off.

Instead, keep each clock as a time, not a count. Each move's row stores the time the mover has left, which can't change while their clock is stopped. It also stores the **deadline**: the moment the side to move runs out.

A game server's clock can be a little off, so it never reads the time of day for a deadline. The log store writes its own time into each row as it saves it, and the deadline counts from there. Mei's move 25 is stored with her 7:40 left, and Rafael's deadline, 10:08:05.

From 10:00:01 the game had no owner, and that outage isn't Rafael's to pay for. So Server B moves the deadline on by it. That's from A's last renewal, at 10:00:01, to when B is ready after its replay, at 10:00:07. The directory timed both, on its own clock.

The deadline moves on six seconds, to 10:08:11. So at 10:00:07, Rafael has 8:04, since only the one second before the crash came off. Mei still has 7:40.

{{figure: clock-restart@stored}}

The new deadline must not live only in B's memory. So the matcher's row becomes the game's head row, the row that holds its current state. It keeps the next move number, the deadline, and whether the game is over.

B writes 10:08:11 there, and only then sets its timer. From now on, every append checks the head row and updates it, in the same write.

If B dies too, mid-replay, the directory still holds 10:00:01. It keeps that time until a new owner says its deadline is written, so the next owner counts from there.

{{figure: move-rows@restart}}

When the deadline plus the lag credit passes, the owner appends "out of time", and the head row marks the game over. That's an event, not a move. It takes no move number, so the odd numbers stay Mei's, and the owner gives events numbers of their own.

A log shard's pause counts like an outage too. The owner ends no game on time during it, and moves the deadline on by the pause.

In return, every append also touches the head row, and up to a second before A's death is forgiven.

Server A was dead. What if it was only frozen, and wakes up still thinking it owns the game?

## Step 8: Stop a frozen server from writing {#frozen-server}

The game goes on, on Server B. Late in the game, Rafael has eight seconds left. Then Server B freezes for ten seconds, say while it cleans up its memory.

Its lease runs out. Server C takes the game, and moves Rafael's deadline on by the frozen time, as in step 7.

Then Server B wakes. In its memory, Rafael's deadline has passed. So it appends "Rafael is out of time", a moment before Rafael's real move reaches Server C.

{{figure: wake-up@race}}

> Think first: Server B wakes after ten seconds and still thinks it owns the game. What stops its write?

Telling B to stop once its lease runs out won't do. A frozen server can't see time pass, so it wakes believing its lease is good. Or it checks, then freezes again before writing. A shorter lease fails too, since a freeze can outlast any lease.

Nor does the head row stop it. B's "out of time" lands first and marks the game over, so Rafael's real move is refused.

Instead, each hand-over raises a number for the game: the owner's epoch. Server A held the game at epoch 1, written in the matcher's row, and Server B at epoch 2.

Server C claims the game with a conditional write in the directory, one that goes through only if a value is still what it read. Raise the epoch to 3 only if it still reads 2, so two servers can't both claim it. Then C writes epoch 3 in the head row, and only then reads the log.

Every append now carries the writer's epoch. The log shard checks it against the head row in one transaction, a group of writes that all happen or none do.

```sql
-- Server B wakes and appends "out of time" under epoch 2
BEGIN;
UPDATE heads SET over = 'Rafael out of time'
WHERE game = 'mei-rafael' AND epoch = 2 AND over IS NULL;
-- the head row says epoch 3, so no row changes;
-- B checks for one changed row, or rolls back
-- and never inserts its event row
ROLLBACK;
```

B's append is refused, so it learns it lost the game, and drops it. Rafael's move reaches Server C under epoch 3, and is played.

{{figure: wake-up@refused}}

A number that rises with each new owner, which the store checks so an old owner's writes are refused, is a **fencing token**.

{{figure: move-rows@frozen-server}}

Each append checks one more number. A move B took but never wrote is refused too, and the app resends it to Server C.

A server that freezes is one case. A player whose signal drops is another.

## Step 9: Handle a player whose line drops {#signal-lost}

Mid-turn, Rafael's phone loses its signal on a train.

> Think first: Rafael's signal drops mid-turn. What does his clock do, and when does the game end?

| Option | Verdict |
|---|---|
| Stop his clock until he's back | Breaks: a losing player could pull the cable and pause the game as long as they like |
| End the game when the line drops | Breaks: a tunnel loses a game |
| Keep his clock running, with time to come back | Our pick |

His gateway notices the pings stop, and tells the owner, Server C. Rafael's clock keeps running, as if he were thinking.

He also gets a **grace period** of {{abandon_s}} to come back. That covers a train tunnel, or an app that restarts. A longer grace would only keep Mei waiting.

{{figure: away-clock}}

When his app reconnects, to any gateway, it says the last move number it has. It gets the moves since, and the stored deadline, so his clock is right at once.

If the grace ends first, the owner appends "abandoned", and Mei wins. If his clock runs out first, it's "out of time", away or not. Mei wins that too, unless she has too few pieces left to ever mate, which makes it a draw.

The grace timer lives in the owner's memory. After a takeover, the new owner starts a fresh grace for any player no gateway has registered. That favours the away player, by at most one grace.

Rafael loses only the time that passed, and Mei may wait up to {{abandon_s}} for a game that's over.

Sooner or later the game ends, by mate, resignation, time or abandonment. Now a result must be written.

## Step 10: Record the result and the ratings once {#game-over}

Mei mates Rafael at move 73. Now the result is stored, both ratings change, and the game is archived.

Say Server C, the owner now, writes them in turn, and dies after the result.

{{figure: half-written}}

> Think first: Mei mates Rafael, and Server C dies right after. How do the result and both ratings get recorded once?

| Option | Verdict |
|---|---|
| The owner writes the result, the ratings and the archive, one after another | Breaks: a crash in between leaves a result with no rating change |
| Each part a separate call, with retries | Breaks: a retry after a lost reply changes a rating twice |
| The result in the log, a queue, and one transaction keyed by game | Our pick |

First, the result goes into the log in the same append as the final move, so the two can't be split.

Then the owner puts the game id on a result queue, a list of jobs that keeps each one until a worker says it's done. The owner takes the game out of the directory only once the queue confirms. So if Server C dies right after the append, a new owner takes the game, finds the result on replay, and queues it again.

A result writer takes the job. If the game is already in the results table, the job was done, and it stops. Otherwise it files the game in object storage, a cheap store for big files, under the game's id.

Then, in one database transaction, it inserts the result and changes both ratings. The game id is the result's **idempotency key**, an id that marks the job as done: the results table keeps each game id once.

```sql
BEGIN;
INSERT INTO results (game, white, black, winner, ended_at)
VALUES ('mei-rafael', 'Mei', 'Rafael', 'Mei', now());
-- a second insert for 'mei-rafael' fails here, so nothing below runs
SELECT player, rating FROM ratings
WHERE player IN ('Mei', 'Rafael') ORDER BY player FOR UPDATE;
-- the writer works out both changes from the two ratings it read
UPDATE ratings SET rating = :mei_new WHERE player = 'Mei';
UPDATE ratings SET rating = :rafael_new WHERE player = 'Rafael';
COMMIT;
```

BEGIN and COMMIT mark the transaction's ends. `FOR UPDATE` locks both rating rows until the commit, so no other game changes them in between.

{{figure: result-twice}}

When the queue hands the job over twice, the second insert finds the game's row, and the writer tells the queue it's done. Both ratings change once.

The owner never runs the transaction itself, since a crash before it would leave nobody to retry. The queue also keeps the ratings database off every move's path.

{{figure: move-rows@game-over}}

At peak, {{rating_writes_s}} end, and one database takes that rate. Its size is another matter: kept for {{retention_years}}, results come to {{result_rows}}.

So the ratings database keeps ratings and only recent results, split by day, and drops a day once it's old. Recent means long enough to catch a repeated job. After each commit, the writer copies the result to a history store split by player. Mei's past games come from her rows there, then from the archive by id.

Ratings lag a second or so, so a search right after a game may use the old one. The archive grows to {{bytes_kept}} over the years kept.

Mei and Rafael start a rematch. The site features it on its home page, the first page visitors see, and a crowd arrives.

## Step 11: Let a crowd watch one game {#crowd}

{{watchers_featured}} want to watch the rematch, and one machine holds {{conn_per_gateway}}. {{fig:watch-load}} draws them to scale.

{{figure: watch-load}}

> Think first: How do moves reach the crowd without slowing Mei and Rafael?

| Option | Verdict |
|---|---|
| The owner sends every move to every watcher | Breaks: each move becomes {{watchers_featured}} sends, on the machine Mei and Rafael wait on |
| Watchers join the players' gateways, and the owner sends one copy to each gateway | Works at a cost: the crowd shares machines with the players, and a surge lands where every move waits |
| Watchers read the move log | Breaks: every move waits on the log, and the crowd would slow it |
| A relay with copies | Our pick |

So watchers get their own tier. The owner sends one copy of each move to a relay. The relay passes it on to relay copies, each holding a share of the watchers' sockets. Sending one message on to many receivers is **fan-out**.

{{figure: relay}}

At half their limit, plus a spare, the crowd needs {{relay_copies}}. The gateways stay sized for players only.

Watchers may be a moment behind, and one who falls behind gets the current position, not a backlog. If a relay copy dies, its watchers reconnect to the others after a random wait, so they don't all arrive at once.

That's one more tier to run, and the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one ordinary move.

{{figure: flow-move}}

1. Mei's app sends her numbered move to her gateway.
2. The gateway finds the owner in the directory, and forwards it.
3. The owner checks the number, the turn and the move, and works out both clocks.
4. It appends the move, the clocks and the deadline to the log, under its epoch.
5. The log confirms, once two machines hold it.
6. The owner answers Mei, pushes the move to Rafael, and sends one copy to the relay.

The second is a whole game.

{{figure: flow-game}}

1. Mei and Rafael press Play, and the matcher pairs them.
2. It picks a server, writes the game's row in the log, then the directory.
3. Moves flow as above, until Mei mates Rafael.
4. The owner appends the final move with the result, and queues the game id.
5. The result writer files the game in the archive.
6. In one transaction, it inserts the result and changes both ratings, then copies the result to the history store.
7. Mei's next search uses her new rating.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the push comes: one owner per game, numbered moves, the clocks, and a result written once. The sums only show the load is modest.

| Minutes | What to cover |
|---|---|
| 5 | Scope: time controls, who decides the clock, repeats, drops, watchers |
| 7 | Numbers, then steps 1 to 3 |
| 10 | Steps 4 and 5 |
| 13 | Steps 6 to 8 |
| 10 | Steps 9 to 11 |

Expect a push on one of these, each answered under Go deeper.

- A gateway fails.
- Two game servers disagree on the time.
- Someone abuses the lag credit.
- Two of Mei's games end at once.
- Mei and Rafael are on two continents.

What each level should show:

{{levels}}

## Recap {#recap}

We broke one game at each moment a real game breaks.

1. A socket per player; save, then answer.
2. One owner per game, a directory, gateways, a split store.
3. One matcher per time control, with a widening window.
4. Numbered moves, in a log that refuses a taken number.
5. The server's clock, with a capped lag credit.
6. Leases, and a replay from the log.
7. A stored deadline, moved on by our outage.
8. An epoch the log checks on every append.
9. A running clock, with a short grace.
10. The result with the last move, then a queue and one transaction.
11. A relay tier, so watchers never touch the game.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A gateway fails {#gateway-down}

A gateway holds about {{gateway_players}} at peak, and all of them drop at once. Each gateway sends the owners a heartbeat, a short "still here", every second. When it stops, the owners count its players as away.

Each app waits a random time before it reconnects, spread over {{reconnect_window_s}}. That's about {{reconnect_rate}}, which the other gateways absorb easily.

{{figure: gateway-down}}

Each app says the last move number it has, and gets the moves since and the deadline. One that misses the grace is treated like Rafael in step 9.

### When server clocks disagree {#clock-agreement}

A duration, such as how long Rafael thought, is measured on the steady clock of one game server, a clock that only counts forward. A time of day comes from a store: the log store's sets each deadline, and the directory's times leases and hand-overs. So the gap we forgive in step 7 is timed on one clock.

A game server's own clock still sets its local timer. A gap of a few milliseconds ends a game that much early or late, far inside the lag credit.

"Out of time" is appended like any other row: fenced, and refused if a real move got there first.

### Abusing the lag credit {#lag-abuse}

A cheat on a fast line could answer pings late, and look slow. They'd collect the full credit every move: {{lag_credit_ms}} a move, about {{lag_gain_s}} over an average game.

The owner logs the forgiven lag per player and move. An honest slow line is steady, and matches how long moves take to arrive. A faked one disagrees, or grows only on long thinks. Such accounts are flagged for review.

### Two of one player's games end together {#same-player}

Mei plays two quick games, and both end in the same second. Each transaction locks both players' rating rows before it reads them. So the second writer waits, then reads Mei's rating after the first change, and no change is lost. Both lock in order of player id, so two writers never wait on each other forever.

### Players on two continents {#two-continents}

Mei is in Osaka and Rafael in Lisbon. Wherever the game runs, one of them is far away.

{{figure: two-continents}}

Running it near one player gives the other a long round trip, which the lag credit partly covers. A matcher that prefers close pairs, by region as well as rating, keeps most games on one continent.

Each region runs its own game servers, gateways and log shards, and a game stays in one region. Ratings stay in one place, and results reach it through the queue.

### Holding watchers back {#watcher-delay}

A watcher could feed an engine's moves to a friend who's playing. So watchers of rated games see moves a few seconds behind. The relay holds that delay.

### What gives way first {#breaks-first}

- A game server or gateway: watch its games or sockets, and add machines. New games go to the emptiest server.
- The directory: gateways keep each owner they look up, and ask again only when a send is refused or gets no answer.
- The matcher: one machine per time control. If a pool outgrows it, split by region.
- The log: watch each shard's writes, and add shards for new games. A game's rows leave the log a few days after its result commits. A job that comes back later finds the result first, so it never archives an empty log.
- The result queue: watch its backlog, and add writers. Ratings lag, but nothing is lost.
- The relay: add copies before a featured game starts.

### Resigning, draws and tournaments {#more-formats}

A resignation is an event, like "out of time". It takes no move number, only the event number the owner gives it. It's fenced like any append, and carries the result.

A draw offer and its answer are events too. The game is drawn only when the other side accepts, and a move played instead declines it.

A tournament creates its games on a schedule, in place of the matcher. They run on the same game servers, and their results take the same queue.
