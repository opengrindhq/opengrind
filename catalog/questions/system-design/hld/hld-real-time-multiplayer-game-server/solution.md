## The question {#question}

Mia and Leo are on opposite teams in a fast shooter. Leo runs past a doorway. Mia fires, and on her screen it's a hit. On his own screen, Leo is already behind the wall.

{{figure: question}}

Who is right? Neither PC is broken. Every message between them takes time, so no two screens ever show the same moment.

Design the server that settles it. It must keep twenty players in one world, refuse cheats, and hide the delay. Then it must run thousands of such matches near their players, and keep a crash in one from touching the rest. Step 8 comes back to Mia's shot.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many players are in a match, and how many play at once? | Twenty, ten a side. {{peak_players}} at once at the evening peak, all over the world. |
| If two actions compete, does the first one pressed win, or the first one we receive? | The first one the server receives. A player's own clock can't be trusted. |
| How slow a connection must still play well? | Up to {{max_rtt}} for a message to go to the server and back. Past that, warn the player. |
| Who decides which twenty play together? | A matchmaker we already have. It groups them by skill, can use any delay times you give it, and hands you the names. |
| If a match crashes, must it carry on from the same second? | No. A match is played in rounds of about two minutes, and losing the current one is fine. Other matches must notice nothing. |

An "ms" is a thousandth of a second. A message's time to the server and back is the round trip.

So we're building four things:

- one world for each match, where impossible moves are refused;
- a way to put each match where every player's delay is low;
- screens that correct themselves without jumps in normal play;
- matches that crash alone.

We're not building the grouping by skill, voice chat, or a way to watch. A match of a hundred players comes back under Go deeper.

## The numbers that matter {#numbers}

Two numbers decide this design.

- Mia's round trip is {{mia_rtt}}. That's the delay every screen has to hide. We can't remove it, only shorten it with a nearer server.
- {{peak_matches}} run at the peak. That's too many for a machine each, so matches must share machines. Then one crash could reach many of them.

The table is for looking back. The steps explain its words.

{{all-numbers}}

## Step 1: Keep one world on a server {#one-world}

Suppose each PC runs its own copy of the game and tells the others what happened. Mia's PC says she hit Leo. Leo's PC says he was behind the wall. Neither is lying, and nothing settles it.

> Think first: Mia's PC says she hit Leo, and Leo's PC says she missed. Who decides?

One place has to decide, for everyone.

| Option | Verdict |
|---|---|
| Every PC decides its own hits and tells the others | Breaks: Mia's says hit and Leo's says miss |
| One player's PC is the server | Works at a cost: there are no servers to pay for, but that player has no delay, can cheat, and ends the match by leaving |
| A server we run holds the one world | Our pick |

So one server holds the match's **world state**: where every player is, their health and the score, at one moment. Each PC sends its player's position and shots. The server takes them in the order they arrive, decides every hit, and sends the world back to all twenty.

{{figure: arrivals}}

A PC now only draws what it's sent. In {{fig:arrivals}}, both screens end up with the same answer.

All of this stays in the server's memory. It changes many times a second, and it only matters while the match runs.

The cost is a server for every match, and every action now has to travel to it and back. There's also a hole: the server believes any position a PC sends.

## Step 2: Refuse impossible moves {#send-presses}

A changed copy of the game sends "I'm now 40 m away, inside the locked room". The server writes it down, because it has no idea how the player got there.

> Think first: A cheat's PC says "I'm now inside the locked room". How do we make that impossible to say?

We could refuse a position that's too far from the last one. But messages arrive late and in bunches, so an honest player can also look too far away. The limit has to be loose, and a cheat stays just under it.

Encrypting the messages doesn't help either. The changed game simply encrypts its lie.

So change what a PC is able to say. It sends what the player pressed, never where the player is.

```json
{"press": 7, "keys": ["forward"], "look": 92.5, "fire": false}
```

A press here means the keys held at one moment, sent many times a second and numbered in order. The server moves the player itself, with its own speed, walls and doors. One forward press moves someone 0.1 m at most, and never through a wall.

{{figure: claimed-move}}

Shots work the same way. The PC sends "fire, in this direction". The server checks that the gun has a bullet and is ready, then works out what it hit. No message says "I moved there" or "I hit him".

A server that works out the result itself, and never takes a player's word for it, is an **authoritative server**. Its cost is work: it now runs the movement and hit rules for all twenty players.

It stops impossible moves, not every cheat. A program that aims for you still sends possible presses. Go deeper comes back to those.

## Step 3: Move the world in even steps {#even-steps}

Mia's PC sends a press every {{tick_ms}}. A changed copy sends four in the same time. If each press moves its player as it arrives, the cheat runs four times as fast.

> Think first: One PC sends four times as many presses as the others. How do we stop it from running four times as fast?

We can't trust the time each PC writes on its presses, since a changed copy writes any time it likes. So the server uses its own clock.

It moves the whole world in fixed, numbered steps, {{tick_rate}}. Each step is a **tick**, and lasts {{tick_ms}}. A press is worth exactly one tick of movement.

1. Presses wait in a short queue for each player, in the order they arrived.
2. At each tick, the server takes at most one press from each player, and applies them in the order they arrived.
3. It sends everyone a **snapshot**: the whole world at that tick, with the tick's number.

Extra presses only fill the cheat's own queue. It holds {{queue_max}} and drops the rest. For an honest player we aim to keep just one waiting, so that a slightly late press doesn't leave a gap.

{{figure: press-line}}

{{fig:press-line}} shows three presses between two ticks. Tick 101 takes Leo's first, then Mia's. Leo's second waits for tick 102.

If Leo's first and Mia's were both shots that would kill, Leo's arrived first. So Mia is out, and her shot is never fired.

"When" now means the same for everyone: a tick number on the server's clock. The cost is a wait. A press waits up to {{tick_ms}} for its tick, and one tick more if another press is ahead of it. More ticks a second would cut that, for more computing and more messages.

The order has a small gap, too. Say one of Mia's presses is already waiting when her shot arrives. Leo's shot comes a moment later, with nothing ahead of it, and is taken a tick sooner. So "first received counts" holds only among the presses that one tick takes.

Keeping every honest queue at about one press makes that rare. And with at most {{queue_max}} in a queue, a press waits behind others for {{queue_slip}} at most. Go deeper shows what strict order would cost.

## Step 4: Skip an update that gets lost {#newest-only}

The server now sends every player a snapshot on every tick, and the internet loses some. Say snapshot 101 is lost on its way to Mia, with 102 right behind it.

> Think first: Snapshot 101 is lost on its way to Mia, and 102 is right behind it. Should we send 101 again?

The usual way to send data is TCP, which sends again whatever got lost and hands everything over in order. So it holds back 102 and all the later ones until 101 has been sent again. That takes at least another {{mia_rtt}}, and {{snapshots_due}} are due in that time. Her screen stops, waiting for old news.

| Option | Verdict |
|---|---|
| TCP: everything arrives, in order | Works at a cost: fine until a packet is lost, then the screen stops for at least a round trip |
| Send only what changed since the last one | Works at a cost: smaller, but one lost change breaks the next, so the server must track what each PC has |
| Send the whole world every tick, and never resend | Our pick |

We send snapshots over **UDP**, where each packet arrives on its own or not at all. A lost one is never sent again. The next is only {{tick_ms}} away, and it's newer.

{{figure: lost-update@newest}}

Mia's PC remembers the highest tick number it has seen, and ignores anything older. That works because each snapshot is the whole world, and not a change to the last one. It's small enough, too: {{snapshot_bytes}} for all twenty players, while one packet safely holds {{packet_limit}}.

Presses go the other way, and a lost one does matter. So each packet also repeats the last few presses, and the server skips the numbers it already has. The packet also names the newest snapshot her PC has.

The cost is that the numbering is ours to do. And a few things are said only once, such as a round's result, so they must arrive. Those stay in every snapshot until the PC names a snapshot that held them.

## Step 5: Move your own player at once {#own-moves}

Mia presses forward, and nothing on her screen moves. The press travels to the server, waits for a tick, and the snapshot travels back. Her player starts to move up to {{press_wait}} later, even with nothing else in her queue.

> Think first: Mia presses forward, and her player moves up to {{press_wait}} later. The server must still decide. What can her PC do?

That delay comes with every press, and feels like walking in mud. More ticks a second would only shorten the middle part. The trip there and back stays.

| Option | Verdict |
|---|---|
| Let her PC decide where she is | Breaks: that's step 2's cheat again |
| Show her PC's guess, and let the server decide | Our pick |

Her PC has the same movement code as the server. So it moves her the moment she presses, and sends the press too. This is **client-side prediction**: her PC shows her own move at once, as its guess at what the server will say.

The guess is nearly always right: same rules, same presses, same start. Her PC guesses only her own movement, never a hit. Whether Leo is out must come from the server.

{{figure: press-wait}}

The cost: Mia's own player now runs ahead of the newest snapshot, by about a round trip. And the game and the server must share the same movement code, or every guess is a little off.

## Step 6: Correct a wrong guess without a jump {#replay}

Mia has pressed forward 7 times and sees herself at 0.7 m. A snapshot arrives, and it says 0.3 m. If her PC jumps there, she's thrown back 0.4 m on every snapshot.

{{figure: own-steps@snap}}

> Think first: Mia sees herself at 0.7 m. The server's snapshot says 0.3 m, after press 3. She has pressed 7 times. Is her screen wrong?

No. The snapshot is only old. Four of her presses were still on their way when the server sent it.

So each snapshot tells Mia's PC which of her presses it already includes, and her PC keeps the ones since then. It starts from the server's position and plays those again, all in one go, before it draws.

From 0.3 m, presses 4, 5, 6 and 7 bring her to 0.7 m. That's where she already is. The guess was right, and nothing on her screen moves.

Now the other case. By the next snapshot she has pressed 8 times, and her screen says 0.8 m. But a blast has pushed her back 0.3 m, and only the server knew. It says: after press 4, you're at 0.1 m, and not 0.4 m.

{{figure: own-steps@slide}}

Press 4 is already in that answer, so her PC plays 5 to 8 again. In the lower half of the picture, they bring her from 0.1 m to 0.5 m. Her screen is 0.3 m wrong, and this time it's a real mistake.

Her PC takes 0.5 m as the true position at once. Only the picture takes its time: it slides over in {{slide_ms}}. That's short, but long enough not to look like a jump. Starting from the server's answer and playing the newer presses on top is called **server reconciliation**.

It costs her PC a little extra work on every snapshot, and her picture is slightly off during a slide. If her connection drops for several seconds, the gap is too large to slide over. Then her PC does jump.

This works for Mia because her PC has her presses. It doesn't have Leo's.

## Step 7: Show other players moving smoothly {#others-smooth}

Leo reaches Mia's screen as separate positions, one for each snapshot. They arrive unevenly, and some never do. Drawn as they arrive, he stops and jumps.

{{figure: leo-path@raw}}

> Think first: Mia's PC doesn't have Leo's presses, only positions that arrive unevenly. How can it draw him moving smoothly?

| Option | Verdict |
|---|---|
| Guess ahead: keep him moving the way he was going | Works at a cost: no extra delay, but each time he turns, he runs on and snaps back |
| Draw him slightly late, between two known positions | Our pick |

So Mia's PC draws Leo a little in the past, {{view_delay}} behind the newest snapshot it should have. That's {{view_ticks}}, so one lost snapshot still leaves a position on each side. By then it usually holds one position from before that moment and one from after. It draws him part of the way between the two.

{{figure: leo-path@between}}

In {{fig:leo-path}}, snapshot 101 never comes. Her PC goes straight from 100 to 102, and nobody sees a gap. This is **entity interpolation**: drawing other players between two positions they were really at, never guessing ahead.

The cost is that everyone else on her screen is older still. They're half her round trip behind the server, plus {{view_delay}}. That covers one lost snapshot. When several in a row are lost, Leo stands still, then slides to where he is.

So Mia's screen now shows two different times. She sees herself ahead of the server, and Leo behind it. And she aims at the Leo she sees.

## Step 8: Judge a shot by what the shooter saw {#fair-shots}

Back to the argument from the start. Mia aims at the middle of Leo and fires, and a perfect shot misses. By the time her shot reaches the server, the Leo she aimed at is at least {{shot_age}} old. His position took time to reach her, it was drawn late on purpose, and her shot took time to travel back.

> Think first: Mia aimed right at the Leo on her screen. By the time her shot arrives, he has moved {{leo_moved}}. Hit or miss?

Checked against where he is now, she misses: {{leo_moved}} is about the width of his body.

| Option | Verdict |
|---|---|
| Check the shot against where Leo is now | Works at a cost: simple, but every player must aim ahead of what they see, by their own delay |
| Believe Mia's PC when it says "hit" | Breaks: a changed copy always says hit |
| Look back to the moment Mia saw | Our pick |

The server keeps everyone's positions for the last few ticks. Mia's shot carries the moment she saw the others at. It's a tick and a part of one, such as 100.4, because Leo is often drawn between two ticks.

The server works out where Leo was at 100.4, between his positions at ticks 100 and 101, just as her PC did. It checks her shot against that position. Then it carries on from the present.

{{figure: shot-check@seen}}

So Mia hit Leo. Judging a shot by where the others were on the shooter's screen is **lag compensation**.

Nothing that already happened is undone. Only the check uses old positions, and a shot still takes its turn in the queue, as in step 3.

The server doesn't trust her moment blindly. From the newest snapshot her PC has named, it knows about which moments she could have seen. If her shot names another, the server uses the nearest of those. And it's never more than {{rewind_cap}} ago.

Why that far? Take a player right at our limit. Add up everything that makes their shot old:

- {{max_rtt}} for the round trip;
- {{view_delay}} of drawing the others late;
- up to {{tick_ms}} of waiting for a tick;
- {{queue_wait}} behind one press already in the queue.

That's {{oldest_shot}}, as {{fig:shot-age}} shows. What's left up to {{rewind_cap}} gives their PC time to draw a frame. Looking back further would only help players past the limit, and players who slow their own connection on purpose.

{{figure: shot-age}}

Leo pays for this. He can be hit when, on his own screen, he had just reached the wall. The slower Mia's connection, the more often it happens. That's why there's a limit.

All of this only hides delay. Past the limit, it stops working.

## Step 9: Place the match near its players {#near-players}

Mia and Leo's friend Zoe joins them from far away. Put the match in the wrong place, and she's past the limit before she presses a key. No trick on the screen fixes that.

> Think first: Mia, Leo and Zoe are friends in different places, and all three want to play together. Where do we put the match?

We run servers in several **regions**, groups of data centres in one part of the world. When the game starts, it sends a few small messages to each region and times them.

{{figure: region-pick}}

West has the lowest average for the three, 70 ms against Central's 77. But Zoe's round trip there is 160 ms, past the limit. East fails Mia the same way. In Central, nobody is slower than 110 ms, so all three can play.

| Option | Verdict |
|---|---|
| The region with the lowest average delay | Breaks: it picks West, and Zoe can't play |
| The lowest average, among regions within the limit | Works at a cost: better for most, but one player can sit just under the limit, and everyone they shoot at pays for it |
| The region whose slowest player is fastest | Our pick |

The second option is a fair answer too. We pick the third because of step 8: one slow player means more hits behind walls for everybody else. If the slowest players of two regions are about equally fast, the lower average decides.

The matchmaker passes on everyone's times with the twenty names. A small service we call the placer picks the region, and offers the match to a server there that's already running and empty.

Two placements could pick the same empty server at the same moment. So the server itself decides: it takes the first match it's offered, and refuses any other. A refused placer tries the next one.

All twenty players then get its address and a ticket, which proves they belong in this match. If a region is full, the placer takes the next best one within the limit.

The cost: Mia plays at {{mia_rtt}}, though West is four times nearer.

Friends may have no region within {{max_rtt}} for all of them. Then the placer says so, and they choose: play with a warning, or split up. For strangers it never comes up. The matchmaker only groups players who share a region within the limit.

## Step 10: Keep one crash from spreading {#own-process}

A region now runs thousands of matches, and they share machines. If one program runs all the matches on a machine, a bug in one of them stops them all.

A match needs {{tick_work}} of computing for each tick, and a tick comes every {{tick_ms}}. We plan each core, one of the processor's workers, to be half busy. So a core runs {{matches_per_core}}, and a machine with {{cores}} runs {{matches_per_machine}}.

> Think first: One machine has room for {{matches_per_machine}}. How do we run them so that a crash in one leaves the rest alone?

| Option | Verdict |
|---|---|
| One program runs all the matches | Breaks: one crash, or one match that eats the memory, throws out {{players_per_machine}} |
| One machine for each match | Works at a cost: nothing is shared, but we'd need a machine for each of {{peak_matches}}, all nearly idle |
| One process for each match, with limits | Our pick |

A process is a running program with memory that no other program can touch. If Mia's match crashes, the operating system cleans up that one process. The match next to it doesn't miss a tick.

{{figure: one-crash@apart}}

Threads inside one program wouldn't do. They share memory, so one crash still stops them all. Each process also gets a limit on memory and on computing time, so a match stuck in a loop slows nobody but itself.

And in the middle of a round, a match waits for nothing that others share: no common database, no common queue. How much stops working when one thing fails is called the **blast radius**. Here, it's one match.

A small program on each machine starts the processes and reports the ones that stop. We call it the watcher.

Each process costs some memory of its own. And a machine that fails still takes all its matches with it, so we don't pack them on ever larger machines.

The other matches are safe, then. But Mia's is gone, and its world was only in memory.

## Step 11: Bring the crashed match back {#next-round}

Mia's match crashes in round 8, with the score at 4 to 3. Twenty players look at a frozen screen, and nothing outside that process knows the score.

> Think first: Mia's match crashed in round 8, and its world was only in memory. What should we have saved, and when?

| Option | Verdict |
|---|---|
| Save the world on every tick | Works at a cost: {{world_writes}} at the peak, to save a round nobody asked us to save |
| Run a twin of each match on another machine | Works at a cost: twice the machines, and the press that crashed one can crash both |
| Save the score after each round, and replay the round | Our pick |

We were told that losing the current round is fine. So at the end of each round, the match saves only its score and its players. That's a **checkpoint**: a small saved copy of what matters, to start again from.

It goes to a small database in the region, the match store. At the peak, that's about {{round_writes}}. Play doesn't wait for it: if the store is slow, the match tries again.

The store keeps three copies on different machines, and a write counts only once two of them have it. So losing one machine loses no score.

When a match dies, the placer starts it again in another process in the same region. That process loads the last saved round, and round 8 starts over. Each start of a match has a number, kept in the store too. This one is start 2.

{{figure: crash}}

Who notices that a match is dead? There are three cases.

- It crashed. The watcher sees the process stop, and tells the placer.
- It's stuck. Its tick number stops rising. After {{dead_after}} of that, the watcher kills it and tells the placer.
- The whole machine is gone. Nobody there can report it, but the players' games notice. A game that gets no snapshot for {{dead_after}} asks the placer. When most of those who were still connected ask, the placer starts the match again.

If only Mia asks, the trouble is probably her own connection, so the placer gives her the same address. And {{dead_after}} is long enough that a short stall on the network isn't called a death.

One thing would still go wrong. The new match counts its ticks from the beginning, and Mia's PC ignores any tick lower than the highest it has seen.

That's what the start number is for. Every packet carries it. A game goes by the start number first and the tick second. Any packet from start 2 is newer than all of start 1, and a new start clears the kept presses too.

The number also stops an old match that was only frozen. Start 1 wakes up and tries to save "round 8 won". The match store takes a save only from the newest start, and checks that in the same step as the write. So start 1 is refused, and shuts down.

Mia and Leo lose the round they were in, and wait several seconds at a "reconnecting" screen. They keep the score of 4 to 3.

The placer also counts the crashes in the match store. After a second one it's probably the same bug, so the match ends and counts for no one. A lost machine doesn't count as a crash.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The press queues and the past positions are drawn as boxes of their own, but both are memory inside the match process.

Two flows run through it. The first starts a match.

{{figure: flow-start}}

The second is the one the question is about: one press and one shot.

{{figure: flow-shot}}

Nothing on that second path touches a disk or another service. {{fig:stores}} shows what each part holds.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: players in a match, players at once, whose action counts first, how slow a connection |
| 10 | Steps 1 to 4: one world, presses not positions, even steps, lost updates |
| 14 | Steps 5 to 8: her own moves, corrections, other players, the shot |
| 6 | Step 9: the region |
| 10 | Steps 10 and 11: one process for each match, and starting a round over |

Expect a push on one of these. Each is answered under Go deeper.

- A press comes too late for its tick. What does the server do?
- How do you stop a player from seeing through walls?
- What changes with a hundred players?
- The machine is only cut off, and still running. What now?
- How do you update the servers while people play?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one argument between two players, and fixed one thing at a time.

1. Two screens disagree: one server decides.
2. A PC can lie about where it is: it may only send presses.
3. More presses, more speed: one press for each tick.
4. A lost update: skip it, because the next one holds the whole world.
5. Slow keys: her PC moves her at once.
6. A wrong guess: start from the server's answer, and play the newer presses again.
7. Jerky opponents: draw them slightly late.
8. The shot: look back to the moment she saw.
9. A far friend: the region whose slowest player is fastest.
10. A crash: a process for each match, a saved score, and a start number.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a press is late or lost {#late-press}

Mia's PC sends a press every {{tick_ms}}, but they don't arrive that evenly. This unevenness is called **jitter**. One late press would leave a tick with none to use.

{{figure: press-queue}}

In {{fig:press-queue}}, press 3 comes just after the tick that needed it. With nothing kept waiting, that tick has no press. With one kept waiting, no tick goes without. The cost is one more tick of delay, and we counted it in step 8.

The picture leaves out what happens when even that isn't enough. Then the server repeats the keys she last held, but never a shot, and gives the repeat the missing press's number. Someone who was running keeps running.

When the real press turns up, its number is used, so it moves nobody. Otherwise she'd move twice. If it held a shot, the shot still counts: it's taken at the next tick, and judged by the moment it carries.

Her PC finds out the usual way, from the next snapshot. If the repeat was a bad guess, she slides a little. After a few repeats with nothing new, the server stops her, or a player whose cable was pulled would run into a wall forever.

Each snapshot also tells her PC how many presses are waiting. It sends a touch slower or faster to keep one there.

**Strict order for shots.** In step 3, a shot behind a waiting press could be passed by one that arrived later. If that's not acceptable, let shots skip the queue: each tick takes every shot that has arrived, in order. The cost is that Mia's shot may be fired from where she stood a press or two earlier.

### Cheats that send only possible presses {#unseen-cheats}

Step 2 stops impossible moves. Three kinds of cheat never make one.

**Seeing through walls.** A snapshot holds everyone's position, so a changed game can draw them all. To stop that, the server leaves out any opponent Mia can't see or hear.

{{figure: seen-only}}

It must send them slightly early, though. If Leo is about to come round a corner, his position has to arrive before he does, or he pops up out of nowhere.

**Aiming by program.** Every press is possible, just too good. The match keeps a record of its presses and shots, and a separate job looks at it afterwards: how fast someone turns onto a target, how often. A ban can wait until tomorrow.

**Slowing your own connection.** A player who delays their own packets sees older positions, and gets judged by them. The cap of {{rewind_cap}} limits this. Past it, their shots are judged at the cap, and a moving target isn't there.

There's one more, from outside the match: UDP packets are easy to forge, so someone could send presses in Mia's name. Her ticket therefore comes with a secret key, over an encrypted connection. Her game signs every packet with it, and the server drops the rest. The match store keeps the key with her ticket, so a match that's started again can still check her packets.

### A hundred players in one match {#hundred-players}

With {{big_match}}, a snapshot of everyone is {{big_snapshot}}. That no longer fits in one packet. Split over three, losing any one of them loses part of the world.

The total grows even faster. Five times the players each get a snapshot five times as large, so the match sends 25 times as much.

{{figure: snapshot-size}}

So send each player only what matters to them, and as often as it matters. That's **interest management**. The {{players}} nearest to her go into every snapshot, and the rest take turns, each once every {{far_every}}. That's {{big_sent}}, and it fits in a packet again.

Now a far player's next position comes only {{far_gap}} after the last. Drawn {{view_delay}} late, he would stop and jump every time. So her PC draws far players {{far_view}} late. The server knows which players it sent her as far ones, so for a shot at one of them it looks back that much further, up to {{far_cap}}.

The cost is that far players are hit behind walls a little more often, and one lost packet makes them pause.

We can also send only what changed since the newest snapshot her PC has named. A lost packet then breaks nothing, but the server must keep recent snapshots for each player.

### A player drops out and comes back {#rejoin}

Mia's internet drops for half a minute. The match plays on for the other nineteen.

After a few missing presses her character stops moving. It stays in the world, and can be hit. If it vanished, players would pull the cable whenever they were losing.

Her place is kept until the match ends. When her game reaches the server again, it shows the same ticket, and takes the same place. If her PC restarted, the game asks the placer which match she was in.

Then she needs one snapshot. Each holds the whole world, so there's no history to send.

### When a machine is cut off, not dead {#cut-off}

A machine goes quiet. Either it's dead, or only the network between it and the placer is. The placer can't tell, so it never acts on a machine's silence alone.

In the first half of {{fig:cut-off}}, the players still hear their match, so the right thing to do is nothing.

{{figure: cut-off}}

In the second half, the players have lost it too. Most of them ask, so the placer starts the match again. But the old one may still be running, with two or three players who can hear it.

So the old match watches its players. If more than half of them have named no new snapshot for {{stop_after}}, it stops itself.

Both rules count only the players who were still connected just before the silence. The watcher keeps the placer told how many. Otherwise a match that most had already left could never start again.

Their games ask only after {{dead_after}}, so the old one is gone before the new one starts. The last few players then hear silence too, and ask.

A frozen process can't even stop itself. That's what the start number is for. A number that rises with each new owner, so that an old owner can be refused, is also called a **fencing token**.

A simpler rule is tempting: a match stops when it can't reach the placer. But then a placer that's down for a minute would stop every match in the region.

### When a tick takes too long {#slow-tick}

Step 10 plans each core to be half busy. That's because {{tick_work}} is only a match's usual tick. One with twenty players shooting in one room can take several times that.

If a tick isn't done when the next one is due, all the match's players feel it, as slow motion or a stutter. Busy ticks in different matches rarely come at the same instant, and the spare half of a core absorbs most of them.

So watch how long ticks take, at the slowest one in a hundred and not only on average. When a machine's ticks get slow, the placer stops giving it new matches. The ones it has will finish, and the load falls.

Computing isn't the only limit. A full machine sends {{players_per_machine}} a snapshot each on every tick. That's {{machine_out}}, before packet headers. Check it against the network card, next to the cores.

### Running the fleet {#fleet}

At the peak we need {{machines}}, and some spares on top.

**Empty servers, ready.** Loading a map takes far longer than players will wait. So each region keeps empty processes running with the map loaded. Keep at least a machine's worth more than usual, so that one lost machine's matches can all start again at once.

**Updating.** We don't move a running match, so a machine is emptied first. It takes no new matches, and the old ones play to the end. This is called **draining**.

{{figure: emptying}}

A new version goes to a few machines first. If matches crash more often there, stop. The game and the server must also agree on the movement code, so the placer only puts players on servers of their own version.

**When a shared part is down.** If the placer is down, running matches play on, and only new and crashed ones have to wait. It runs as several copies, and a new copy learns from the watchers what runs where.

If one copy of the match store fails, the other two carry on. If all of it is down, matches play on and save later. But the start number is there, so no match can start, new or crashed. Its players wait at a "connecting" screen, and a crashed match also loses the rounds it couldn't save.

**Losing a region.** Its matches are lost, because their scores were stored there too. Copying every score to another region would fix that, but for a game we'd rather not pay for it.

### Other ways {#other-ways}

**Send only presses, and let every PC compute the same world.** This is **lockstep**. It suits strategy games with thousands of soldiers, where sending positions would be too much. But nobody can move until everyone's press has arrived, so the slowest player sets the pace.

**Guess the opponent's press, and go back when the guess was wrong.** This is **rollback**, and fighting games use it. Two players and a small world are quick to compute again. With twenty players, some guess is wrong on nearly every tick.
