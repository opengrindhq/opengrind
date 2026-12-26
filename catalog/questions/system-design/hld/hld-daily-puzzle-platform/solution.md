## The question {#question}

A word game has one new puzzle a day. It goes live at the same moment for the whole world, and many people sit watching the countdown. They guess, they see how close they were, and they keep a streak. Design the backend.

{{figure: question}}

We'll follow one player, Maya. Puzzle 412 has five letters, and the clue "It makes its own food". Maya guesses TRAIN, then SLANT, then PLANT, which is the answer. On the way, her train enters a tunnel, she changes devices, and one night midnight passes in the middle of her game.

The game is tiny. What's hard is that so many people play it in the same few minutes, and each of them cares about every guess.

## What we're building {#scope}

Ask before you design. The answers shape everything.

| You ask | They say |
|---|---|
| What is the puzzle, exactly? | A clue and a hidden five-letter word. Six guesses. After each one, every letter turns green, yellow or grey. |
| One moment for the whole world, or each player's own midnight? | One moment, 00:00 UTC. The app shows a countdown. |
| A player moves from phone to laptop mid-game. What do they see? | The same game. A guess whose colours they saw is never lost. |
| What makes a streak? | Puzzles solved in a row. Miss or fail one, and it's back to zero. |
| How is the leaderboard ranked? | Fewest guesses first, and ties go to whoever solved it first. We show the top 100, and how many players needed one guess, two, and so on. |
| How fresh must the board be? | Some seconds behind is fine. The final board must be exact. |
| Does everyone have an account? | Assume yes. |

So the system does four things. It shows everyone the same puzzle, from 00:00 UTC and not before. It checks each guess and saves the game. And it keeps each player's streak, and shows the day's board.

It makes three promises. The puzzle is on the screen within about a second of 00:00. A guess gets its colours in well under a second, on any launch we planned for. And no guess is lost once its colours are shown, even if a machine dies.

We're not building guest play, a board of friends only, or the editors' own tools.

## The numbers that matter {#numbers}

Three numbers decide this design.

- **{{waiting_apps}} open and waiting at midnight.** They all want the puzzle in the same second, so we have to choose who hands it out.
- **{{peak_guesses}} in the first minutes.** Each one is saved, and no single database keeps up.
- **{{average_guesses}} over the whole day.** The launch is more than two hundred times that, as {{fig:day-curve}} shows. So a system sized for the average fails every night.

{{figure: day-curve}}

{{all-numbers}}

## Step 1: Give everyone the same puzzle {#same-puzzle}

Every player must get the same puzzle at the same moment, and nobody may get it early. Start with one server and one database.

> Think first: How does the app know which puzzle is today's?

Editors write puzzles days ahead. Each is one row: its number, when it goes live, the clue and the answer.

The app could look at the date on the phone. {{fig:two-dates}} shows why that fails. At one moment, it's already tomorrow in Tokyo and still today in Lima. And anyone can set their phone a day ahead and see tomorrow's puzzle.

{{figure: two-dates}}

So the server decides. When Maya's app asks for today's puzzle, the server looks at its own clock, in UTC, and finds the newest puzzle that has gone live. That's 412.

It sends back the number, the clue and the length of the word, but never the answer.

Nothing has to happen at midnight. A job that marks the next puzzle as today's could fail, or run late, and then the whole world waits. Here the clock moves on, and the server starts answering with the next row.

The cost is that our clock now matters. If it's a second off, the puzzle is a second early or late. So our servers keep their clocks in step with a time service, a machine whose only job is to give the right time.

Maya can now read the clue. But nothing can tell her whether TRAIN is a good guess.

## Step 2: Check a guess without leaking the answer {#check-guess}

Maya guesses TRAIN. Something that knows the answer has to colour the letters.

> Think first: The app could colour the letters itself, with no trip to the server. What would that cost us?

In {{fig:tiles}}, A is in the third place of both words, so it's green. T and N are in PLANT, but somewhere else, so they're yellow. R and I aren't in it, so they're grey. (A letter that appears twice needs a rule, and Go deeper has it.)

{{figure: tiles}}

To check in the app, the app must hold the answer. Then anyone can read PLANT in the download, and claim a one-guess win. Scrambling it doesn't help, since the app has to unscramble it to check a guess.

{{figure: answer-leak}}

| Option | Verdict |
|---|---|
| Send the answer, and let the app colour the letters | Works at a cost: almost no load, and it plays offline, but any score can be faked |
| Send the guess, and let the server colour the letters | Our pick: we have a leaderboard, so scores have to mean something |

This makes our game **server-authoritative**: what the server says happened is what happened, and the app only shows it.

A guess that isn't in the word list is turned away, and uses up nothing. The app checks its own copy of the list first, so this rarely needs a trip. The server checks again, because an app can be changed.

The cost is a trip to our server for every guess. With no connection, there are no colours. For a game with no leaderboard, checking in the app would be the better design.

One gap is left. The server colours the letters, then forgets. Only Maya's phone knows she has used a guess.

## Step 3: Carry on from another device {#save-game}

Maya has used one guess on her phone. She opens her laptop, and sees an empty board with six guesses left.

> Think first: Which comes first, saving the guess or showing its colours?

Keep the game on the server. Add a table with one row per player and puzzle, holding the words guessed so far. The words are enough, since the colours can always be worked out again from the words and the answer.

The server saves the guess first, and only then sends the colours.

| Option | Verdict |
|---|---|
| Save the game when it ends | Breaks: a half-played game is exactly what the laptop needs |
| Colour at once, and save a few seconds later | Breaks: a crash in between, and Maya has seen the colours of a guess we have no record of |
| Save, then colour | Our pick |

{{figure: two-screens}}

{{fig:two-screens}} shows both devices.

1. The phone sends TRAIN.
2. The server saves it in Maya's game.
3. The colours go back to the phone.
4. Later, the laptop asks for the game.
5. It gets TRAIN with its colours, and carries on from guess two.

So any guess whose colours Maya has seen is already in the database. The screen is only a copy of the game. Saving to the store first, before the copy shows anything, is called **write-through**.

Each guess now waits for a database write, which takes a few thousandths of a second. And if the database is down, nobody can guess. The next steps lower that risk.

This holds as long as each guess arrives once, from one device at a time.

## Step 4: Count each guess once {#one-guess-once}

Maya sends SLANT as her train enters a tunnel. The server saves it, but the reply is lost. Her phone sends SLANT again, and now she has used two guesses for one.

> Think first: Maya's phone sends SLANT, hears nothing, and sends it again. How do we use up only one guess?

Give every guess its place in the game: guess 2, SLANT. The database adds guess 2 only if the row holds exactly one word so far.

```sql
-- guess 2 of puzzle 412
UPDATE games
SET words = array_append(words, 'SLANT')   -- add it to the list
WHERE player = 'maya' AND puzzle = 412
  AND cardinality(words) = 1    -- the list holds one word
  AND state = 'playing';        -- not solved, not out of guesses
```

This is a **conditional write**: it happens only if the row still looks the way we expect. The check and the save are one statement, so nothing can slip in between. The guess that wins, or the sixth one, also sets the state to solved or failed, so nothing can be added after it.

If the write changes nothing, the server looks at the word already saved as guess 2. The same word means a repeat, as in {{fig:lost-reply}}. The server sends the same colours again, and only one guess is used.

{{figure: lost-reply}}

A different word means another device got there first. Say SLANT is still stuck on the phone. Maya opens her laptop, which shows only TRAIN, and types CHANT. Both devices send a guess 2.

{{figure: two-devices}}

In {{fig:two-devices}}, SLANT arrives first, finds one word, and is saved. CHANT finds two words, and changes nothing. The laptop gets the saved game back, with SLANT in it. Maya has used two guesses, not three.

The first guess has no row to update. It inserts one, and the table allows one row per player and puzzle. So two first guesses can't both get in.

Reading how many guesses are used, and then saving, would not be enough. Two requests can both read "one", and both save.

The cost: a screen that has fallen behind has its guess refused, and must catch up first. That's rare, and the refused guess isn't used up.

So one game is right, whatever the network does. A streak spans many games.

## Step 5: Keep a streak that can end in silence {#streak}

Omar has solved 12 puzzles in a row, up to 412. Then he forgets 413. No request arrives that day, so nothing tells us to end his streak.

> Think first: Omar doesn't open the app all day. What sets his streak back to zero?

Save two values for each player: the streak, and the last puzzle solved. When Maya solves 412, her last solved is 411, so her streak goes from 6 to 7. If there were a gap, it would start again at 1. A failed puzzle sets it to 0.

Nothing runs for a missed day. Instead, we judge the streak whenever we show it. If the last solved is today's puzzle or yesterday's, the streak stands. Otherwise it reads 0.

{{figure: streak-strip}}

{{fig:streak-strip}} shows the day of 414. Omar's row still says 12, last solved 412. But yesterday was 413, so the app shows 0. If he solves 414, his row becomes 1, last solved 414.

| Option | Verdict |
|---|---|
| At midnight, set the streak of everyone who missed to 0 | Works at a cost: a pass over every player's row, in the minute the next puzzle opens |
| Count back over old games each time | Works at a cost: a streak of 800 reads 800 rows to show one number |
| Save two values, and judge them when they're read | Our pick |

The winning guess and the new streak go in one **transaction**: a group of changes that all happen, or none do. So a crash can't save the win and lose the streak. And a repeat of the winning guess changes nothing, because that game is already over.

The cost is that the saved number can be out of date. Every place that shows a streak must apply the same rule, so we keep the rule in one function on the server.

That rule says "today" and "yesterday". At midnight, both change under a player who is still playing.

## Step 6: Let a late game finish {#past-midnight}

The next evening, Maya starts 413 at 23:55. At 00:03 she sends her third guess. The server's clock now says 414, so it checks her word against the wrong answer.

> Think first: Midnight passes while Maya is on her third guess. Which puzzle should that guess count for?

It counts for 413, the puzzle she's playing. The clock picks the puzzle only when a game starts. After that, every guess names its puzzle, and the server uses that one's answer.

Late games can't run for ever, or no board would ever be final. So each puzzle also gets a time when it closes: {{late_window}} after the next one goes live. A short time after a deadline when late work still counts is a **grace period**.

{{figure: across-midnight}}

Only a game that already has a guess may go on. Someone who opened 413 but hadn't guessed by midnight sends a first guess and is refused. The app says that 413 is over, and moves to 414. The refused guess isn't used up.

The streak rule has to change too. At 00:03, Maya's last solved is 412, and yesterday was 413. By the old rule, her streak reads 0 while she's still playing.

But yesterday's puzzle isn't over yet. So a streak now ends when a puzzle has *closed* unsolved. It stands if the last solved is the newest closed puzzle, or a later one.

In {{fig:across-midnight}} the newest closed is 412, and she solved it, so her streak still reads 7. She solves 413 at 00:04, and it's 8.

Now two puzzles are open for a while each night, and that sets a trap. Maya could solve 414 on her laptop before finishing 413 on her phone. The plain rule would see a gap, and start her again at 1.

So when games end out of order, the server counts back over her own games and saves the result. Go deeper follows one through.

The cost is a wait. Yesterday's board isn't final at midnight, but {{late_window}} and a minute later.

The game is now right for one player. Next, everybody arrives.

## Step 7: Hand out the puzzle in one second {#launch-second}

At 00:00, {{waiting_apps}} reach zero together, and all ask for puzzle 412. One of our servers answers {{server_rate}}.

> Think first: {{waiting_apps}} ask for the same puzzle in the same second. Who should answer them?

One server would need {{alone_s}}, and we promised about one. We could add servers. Meeting the promise takes {{second_servers}}, for one second a day. The whole rush after it will take only {{launch_servers}}.

But all these apps want the same small text. It was ready days ago, and it never changes. So make it a file, and let someone else hand out copies.

A **CDN** is a network of machines in many cities that keep copies of files close to people. Ours covers {{edge_locations}}.

{{figure: one-gets-through}}

At midnight, no city has the file yet. In {{fig:one-gets-through}}, the machine in one city lets a single request through to us, and holds the others until the answer comes. Then everyone in that city gets a copy. We see a few hundred requests in all.

The file is named by its number, `/puzzles/412`. A file called "today" could work, but only if every city drops its old copy exactly at midnight. One that's late hands out yesterday's puzzle. A numbered file needs no such trust, because what's in it never changes.

The app learns that number early. Whenever it opens, it asks our server what's next.

{{figure: countdown}}

An app opened at 23:58:30 hears "412, in 90 seconds". It counts the seconds itself, so the date on the phone doesn't matter. Then it asks the CDN for the file.

An app opened at 23:59:59 hears "in a second", and waits like the rest. One opened just after midnight hears "412, live now", and gets the streak and any saved game with it. Those late questions are real work for our servers, and step 8 counts them.

Our clock still decides. If anyone asks for the file early, the server answers "not yet", as in step 1. The CDN keeps that answer for one second only.

The launch second asks our database for the clue and nothing else. The streak on the screen came with the countdown. Signing in needs no lookup, because the app carries a signed token, a note saying who she is that any server can check by itself.

A waiting app doesn't ask for a saved game of 412 either, since nobody has one yet. Another device may play first. Then this one catches up at its own first guess, as in step 4.

There are three costs:

- Copies sit in hundreds of cities, so a live puzzle can't be quietly edited. A mistake needs a plan, and Go deeper has one.
- A city that has just heard "not yet" can be a second late. Its apps ask again after that second.
- If the CDN is down, apps ask our servers instead. Each waits a random time first, up to a minute, so they don't all come at once.

The puzzle is out. In the next minute the guesses come back, and those can't be answered from a copy.

## Step 8: Save every guess at launch {#split-by-player}

At launch, {{peak_guesses}} arrive. One server handles {{server_rate}}, and one database saves about {{db_writes}}. {{fig:write-load}} draws them to scale.

{{figure: write-load}}

> Think first: One database can't take {{peak_guesses}}. If we split it, what do we split by?

Servers are the easy half. They hold no games, so any server can take any request. A load balancer, a machine that shares requests out, stands in front of them.

But they get more than guesses. Only {{waiting_apps}} were waiting, and soon {{launch_players}} are playing. The rest open the app after midnight, and each asks us what's next.

If they come within a minute, that's {{late_opens}} on top of the guesses. It takes {{peak_servers}} to keep up with both.

The database is the hard half, because Maya's game has to live somewhere. Copies of the whole database, called replicas, wouldn't help. They only share out reads, and every guess is a write. So split the rows over many databases, each called a **shard**.

{{figure: split@by-puzzle}}

Splitting by puzzle fails at once. At launch everyone plays 412, so every guess lands on one shard, as {{fig:split}} shows.

Split by player instead. Hash the player's id, which turns it into a number that looks random, and let that number pick the shard. Now the guesses spread out evenly.

{{figure: split@by-player}}

All of Maya's games sit on one shard, and so does her streak. So the conditional write and the transaction still happen inside one database. The puzzles stay in a small database of their own.

Taking guesses into memory and writing them later won't do either, for the reason in step 3.

We use {{shards}}, twice what the peak needs. A busy shard then runs at half of what it can take. That leaves room for a shard with more than its share, for reading games when apps open, and for a bigger night than planned. No single player is ever heavy, at six guesses a day.

The cost is that no database sees all the players any more. Any question about everyone must now ask every shard.

And each shard is still one machine.

## Step 9: Keep every guess on two machines {#second-copy}

At 00:02, the disk in Maya's shard dies. The games of {{shard_players}} were on it, with colours they have already seen.

> Think first: A shard's disk dies two minutes after launch. What must already be true, so no guess is lost?

A backup from last night has none of tonight's guesses. So each shard gets a standby: a second machine, in another building, with the same rows.

{{figure: two-copies@both}}

The order is what counts in {{fig:two-copies}}.

1. The server sends Maya's guess to her shard.
2. The shard sends the same save to its standby, and waits until the standby has it.
3. Only then do the colours go out.

A save that counts only once a second machine has it is **synchronous replication**. Copying a moment later would be quicker. But a crash would then lose the last guesses, with their colours already shown.

{{figure: two-copies@takeover}}

When the shard goes silent for some seconds, its standby takes over. It has every guess whose colours anyone saw. For about {{takeover_s}}, Maya sees "Saving, trying again". Then her guess goes through.

There are two costs. Every guess waits a few thousandths of a second for a second machine, which our figure of {{db_writes}} already counts.

The other cost is a standby that dies. It would hold up every save on its shard. So after a few seconds the shard carries on alone, and someone is paged.

Now that shard has one copy until a new standby is filled, which can take an hour. The same is true after a takeover. If the last copy dies in that time, guesses people have seen are lost. A second standby for every shard would close the gap, at the price of a third machine each.

Every guess is safe now. The board needs all of them together, and they sit on many shards.

## Step 10: Build one board for everyone {#board}

Everyone who finishes looks at the board. It shows the top 100, and how many players needed one guess, two, and so on. The results sit on {{shards}}.

> Think first: Results are spread over {{shards}}. How does everyone see one board without asking every shard each time?

Asking every shard for each look would pile work on them just when they're busiest. But the board is like the puzzle: the same for everyone. So build it once, and hand out copies.

Every {{board_every}}, a board worker, a small program that runs by itself, asks each shard's standby for two small things. One is seven counts: solved in one guess, in two, up to six, or failed. The other is that shard's own best 100.

The worker adds up the counts, keeps the best 100 of all the lists, and saves one small file for the CDN to hand out.

Asking every part for its own small answer, then combining them, is **scatter-gather**. {{fig:board-merge}} shows it with two shards and a best two.

{{figure: board-merge}}

Can a top player be missed? Each player is on one shard only. So anyone in the overall best two is also in the best two of their own shard. The same holds for 100.

Ten from each wouldn't be enough. If the best 100 players were mostly on one shard, we'd miss them.

The app works out Maya's own line from the counts: "You needed 3. Most players needed more."

| Option | Verdict |
|---|---|
| Ask every shard at each look | Breaks: the most work, at the busiest time |
| A sorted set, a list kept in order in memory, updated at each finish (Redis, a store in memory, has one) | Works at a cost: a live board and an exact rank. But one update lost on the way leaves it wrong, and if it dies, it's rebuilt from the shards. We were told seconds behind is fine |
| Recount from the shards every few seconds | Our pick: each count starts from the saved games, so a mistake can't build up |

The count is cheap. By the end of a day, a shard holds at most {{results_per_shard}} for a puzzle. An index is a list the database keeps in order.

Ours orders finished games by puzzle, by guesses, and by when our server saved them. The best 100 are the first 100 entries, and counting the rest takes a fraction of a second. If a standby is down, the worker asks its shard.

The final board must be exact. Every save carries a deadline, ten seconds after its guess arrived, and a shard refuses it after that. So a minute after 412 closes, every last save is done or refused.

The worker then counts once more, this time from the shards themselves, since a standby can be a moment behind in showing what it holds. It waits for a shard that doesn't answer. The result goes in a file of its own, and never changes again.

The cost is age. The board is up to {{board_every}} old, plus the few seconds the CDN keeps a copy, and it says what time it's from.

The worker holds a claim on the job, and must keep renewing it. If it dies or hangs, the claim runs out after {{claim_s}}, and a second worker takes over. If the first one wakes up, it may save an old board over a newer one, but only until the next count. It never touches a final board that's already there.

Everything now works at launch size. But we need launch size for only a few minutes a day.

## Step 11: Be ready before midnight {#ready-early}

Over the day we average {{average_guesses}}. The launch brings {{peak_guesses}}, and gets there within about a minute.

> Think first: Our servers can add themselves when load rises. Why isn't that enough at midnight?

A new server takes about {{start_minutes}} to start. So servers that wait for the load arrive after the worst is over. Asking for them sooner doesn't help either, since at 23:59 there's hardly any load to notice.

{{figure: warm-up@by-load}}

But this spike is on the calendar. So add servers by the clock, which is called **scheduled scaling**.

{{figure: warm-up@by-clock}}

At 23:30, a scheduler brings up {{launch_servers}}. That's the {{peak_servers}} the peak needs, and half as many again. They're spread over three buildings, so the rest still keep up if one building goes dark.

Each one loads the next puzzle with its answer, and opens its connections to the shards. Only then does it get traffic.

What if the scheduler itself fails? At 23:50, a separate check counts the servers that are ready, and compares the puzzle each one loaded with the database. It pages someone if servers are short, or if a server's puzzle is missing or wrong. Ten minutes is enough to start servers by hand.

By 02:00, most servers are gone.

There are two costs. Tomorrow's answer sits on every server for the last half hour, so access to them is locked down. And the shards can't come and go like this, because moving players between databases takes hours. They stay at launch size all day, mostly idle.

This plan rests on a guess of how many will come.

## Step 12: Bend when too many come {#overload}

One night a TV show mentions the puzzle, and twice as many players come. They send {{surprise_requests}}, guesses and opens together. Our servers take {{launch_capacity}}.

> Think first: Twice as many players come as we planned for. What should the servers do with the guesses they can't take?

Letting the extra guesses wait in line makes things worse, as {{fig:too-many}} shows. An app that hears nothing for five seconds sends its guess again. So the servers work through guesses nobody is waiting for, and the load grows.

{{figure: too-many@storm}}

Turn away what we can't do, at once. That is **load shedding**. Each server works on a fixed number of requests at a time. Past that, it answers "busy" straight away, which costs almost nothing.

{{figure: too-many@turned-away}}

The app keeps the word on the screen, and says "Busy, trying again". It sends the same guess after a random wait, which grows each time. If every app waited the same time, they'd all come back together. And sending again is safe, because step 4 counts each guess once.

The load can't grow without end, because a player has only one guess in the air. Someone told to wait isn't making new ones. With twice the players, while the opens keep coming, each guess waits roughly {{surprise_wait}} more. That's if our servers stay full, and if saying "busy" costs nothing.

So "well under a second" is broken that night, and we say so. Adding servers shortens the wait. But all of them together must let through fewer than the {{shards_max}} that the shards can save, or the shards drown instead. So each server also has a limit for guesses alone, its share of that total.

The cost falls on the players who wait. Ties go to whoever solved first, so a wait can cost a place on the board. Nobody loses a guess, a game or a streak.

## The final design {#final}

Here is the whole system. Everything on it is either the same for everyone, and copied, or belongs to one player, and split.

{{figure: map@ready-early}}

Three flows run through it. The first is a puzzle, from the editor to midnight.

{{figure: flow-publish}}

The second is one guess, end to end.

{{figure: flow-guess}}

The third is the board.

{{figure: flow-board}}

Here is what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Get the game right for one player, then open the doors. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: one moment or many, devices, streaks, the board |
| 8 | Steps 1 to 3: the clock, the check, the saved game |
| 10 | Steps 4 to 6: repeats, streaks, midnight |
| 12 | Steps 7 to 9: the launch second, shards, standbys |
| 10 | Steps 10 to 12: the board, being ready, too many players |

Don't start with the launch, though it's tempting. Turning players away is only safe once a guess can be sent twice.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- Why not keep the leaderboard in a sorted set in memory?
- A shard dies at midnight. What does Maya see?
- Your own system is down for an hour. What happens to streaks?
- The whole region goes down. What's lost?
- The puzzle has a mistake in it, and it's live.
- How would you stop people cheating the board?

What each level should show:

{{levels}}

## Recap {#recap}

We made the game right for one player, then opened the doors.

1. One puzzle for everyone: our clock picks it, and the answer never leaves.
2. One game on any device: save the guess, then show its colours.
3. Repeats and two devices: each guess names its place, and is added once.
4. Streaks: two saved values, judged when they're read, by the newest closed puzzle.
5. The launch second: one numbered file, copied by a CDN.
6. The guesses: servers behind a load balancer, shards by player, and a standby for each.
7. The board: counted again every few seconds, from small answers.
8. The spike: servers by the clock, and "busy" when even that isn't enough.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Colouring a repeated letter {#repeated-letters}

Maya guesses ALLOT, and the answer is PLANT. The guess has two Ls and the answer has one. Only one of them may get a colour.

{{figure: repeated-letters}}

Go over the word twice. First mark the greens: the L in second place, and the T. Cross those letters off the answer, which leaves P, A and N.

Then go over the other letters. Each turns yellow only if the answer still has one left, and uses it up. A does. The second L doesn't, so it's grey, and so is O.

### Solving two puzzles out of order {#two-open}

It's 00:10, and 413 and 414 are both open. Maya's streak is 7, last solved 412. She solves 414 on her laptop, then 413 on her phone.

| She solves | The server counts back | Saved |
|---|---|---|
| 414 | 414 is solved, 413 isn't | streak 1, last solved 414 |
| 413 | 414, 413, 412 and the six before it are solved | streak 9, last solved 414 |

The server counts back in two cases: the puzzle just finished isn't the one right after the last solved, or she has already finished a newer one. It starts from the newest puzzle she has finished, and stops at the first one she didn't solve. All her games are on one shard, so this is one short read inside the same transaction.

The last solved keeps the higher number, so it never moves backwards. A failed game counts too. If she fails 414 and then solves 413, the count starts at 414, and her streak is 0.

Between the two solves, her streak reads 1. So the app adds a line: "413 is still open until 01:00. Finish it to keep your streak." If she doesn't, 1 is the right answer.

### A shard dies at midnight {#shard-dies}

Someone has to decide that a shard is dead. A small watcher does, running as three machines that vote, so it survives losing one. Each shard tells it "still here" every second.

After about ten seconds of silence, the watcher makes the standby the new shard. It gives it a higher turn number, which goes up by one each time the shard changes hands, and tells the game servers. With the time to switch over, that's about {{takeover_s}}.

{{figure: shard-dies}}

The old machine may only have been cut off, and it may wake up believing it's still in charge. It can't do harm. To save anything it needs its standby's answer, and the standby refuses a lower turn. Refusing writes from a machine that has been replaced is called **fencing**.

When a standby dies, step 9 lets the shard carry on alone. It must ask the watcher first, which notes that this standby is out of date. Otherwise the watcher could later put an old copy in charge.

Meanwhile, the {{shard_players}} on that shard wait. But their guesses could fill up every server, and then everyone waits. So each server lets only a few guesses wait for any one shard, and answers "busy" to the rest.

### When the outage is ours {#our-outage}

We're down from 23:00 to 02:00. Players who left 413 for the evening can't play it, and their streaks are about to end through no fault of theirs.

A streak ends when a puzzle closes unsolved, and closing is a time in the puzzle's row. So move it. Editors set 413 to close a day later, and allow new games of it until then.

Nobody's streak changes, because 413 hasn't closed. Its final board simply waits.

If 413 has already closed when we notice, open it again, and save a new final board when it closes. That beats repairing streaks afterwards, when we'd have to guess who meant to play.

The worst case is the whole region. We run in one region, a group of buildings near each other, so the wait for a standby is short. A player on the far side of the world still gets colours in a few tenths of a second.

A copy in a second region runs a few seconds behind. If ours will be back soon, we wait, and nothing is lost. If not, a person moves us over. That loses the last few seconds of guesses, some with their colours already shown.

### A puzzle with a mistake {#bad-puzzle}

A second editor solves every puzzle, and a puzzle is frozen the day before it goes live.

If a typo in the clue gets through, the fixed clue goes out under a new file name, such as `/puzzles/412-b`. The server tells an app the current name whenever the app opens or sends a guess.

A wrong answer is harder. Some players have already won or lost by it. Changing it now would make colours they've seen untrue. So the answer stays.

Instead, editors mark 412 as called off, and the servers pick that up within seconds. From then on, the streak rule steps over 412. A solve still adds one, but failing it or never playing it ends nothing, tonight or later in the day.

Some players had already failed it, and their saved streak is 0. Once the rush is over, a job counts back over their games and puts it right. There's no board for that day.

### Cheating the board {#cheating}

The answer never leaves our servers before a game ends. But a person can open two accounts, learn the answer with one, and win in one guess with the other. No check on a guess can see that.

What the server can see is a pattern: many one-guess wins from one account, a win two seconds after launch, or many accounts on one connection. It holds those results off the top 100, and a person looks at the odd cases. Streaks need no such care, because only their owner sees them.

### A friends' board, and an exact rank {#friends}

A friends' board is a few dozen players. Read each friend's result by key when the board is opened. The reads spread over the shards, and no worker is needed.

"You're number 48,211" is harder, and it's what a sorted set gives directly. Without one, have each shard also count finishes by guesses and by minute, a small table.

Ahead of Maya is everyone with fewer guesses, or with the same guesses in an earlier minute. The rank is right to within the players of her own minute.

### Other ways {#other-ways}

**Midnight in each time zone** gives a much flatter spike, since the world arrives over a day. But the answer travels. Players in Tokyo post it hours before Lima wakes up.

**A stream of results** sends each finish to a counter that keeps running totals. It's fresher than recounting, but a lost or repeated finish makes the totals wrong. Change to it when a recount no longer fits in {{board_every}}.

**One key-value store** can take the place of our own shards. It splits by key for you, and most of them offer conditional writes. Check that a game and a streak can change together in one transaction.
