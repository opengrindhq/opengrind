## The question {#question}

A website lets strangers race to type the same passage. Each player sees everyone's progress as a moving bar. When a race ends, each player gets a place, a speed and an accuracy, and the day's fastest players go on a board. Design what's behind it.

{{figure: question}}

We'll follow one race, race 52. Asha is in Pune, far from the server, and a message takes {{far_one_way}} each way. Ben lives in the server's city, and his takes {{near_one_way}}.

Asha types the passage in 50.00 seconds, and Ben in 50.10. {{fig:photo-finish}} shows their last keys, and when the server heard of them.

{{figure: photo-finish@arrived}}

Asha was faster, but the server hears from Ben first. Who won? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does a race wait until eight players have turned up? | No. Eight is the most. Nobody should wait long, so a smaller race is fine. |
| How exact must the bars be? | They're for excitement. About {{bar_goal}} behind is fine. The times and places must be right. |
| What happens when a player hits a wrong key? | The cursor stays where it is until they type the right one. The wrong key counts against accuracy. |
| What are the rankings? | The places in each race, and a board of today's fastest players by their best race. Everyone sees their own rank too. |
| Do players race people in their own country only? | No, anyone against anyone. One region of servers is fine to start. |
| Do players sign in? | Yes. The site already has accounts, so take that as given. |

So we form races of two to eight players, and start each one for everyone at the same moment. We show every bar moving, and record speed, accuracy and place correctly. And we keep today's rankings.

Living far from the server shouldn't cost anyone a place. Step 8 says how far we can keep that.

We're not building races between invited friends, or a way to write and choose passages. Matching players of similar speed is in Go deeper.

## The numbers that matter {#numbers}

Three numbers decide this design.

- {{peak_players}} are racing at the busiest time. One server could hold them all, but then one crash ends every race.
- Passing every key on to every screen would make {{site_key_messages}}. We assume one server takes about {{server_takes}}, in and out together.
- At the busiest time, there are {{finishes_per_s}}. One database can save that many results, but can't count every player's rank that often.

{{all-numbers}}

## Step 1: Show each other's progress {#one-server}

Start with one race and one server. Asha and Ben are typing the same passage, and each should see the other's bar move.

> Think first: Asha presses a key. What must happen before her letter turns green, and before Ben sees her bar move?

Her own browser has the passage. So it checks the key and colours the letter at once, without asking anyone. If each key had to wait for the server's answer, every letter would light up {{far_round}} late.

Then her browser sends the server her position: how many characters she has typed. The server passes it on to the browser of every player in the race.

{{figure: key-to-screens}}

How should the browsers and the server stay in touch?

| Option | Verdict |
|---|---|
| Each browser asks the server for news every second | Works at a cost: a request from every player each second, even when nothing moved, and bars that are up to a second older |
| Browsers send their positions straight to each other | Works at a cost: seven connections each, some blocked by home routers, and nobody neutral to judge the race |
| Each browser keeps one connection open to one server | Our pick |

A connection that stays open, so either side can send at any time, is a **WebSocket**. The server keeps the race in its memory: who is in it, and how many characters each has typed.

Typing happens in the browser, and only the bars cross the network. So a slow network can make a bar late, but it never makes typing feel slow.

The cost is an open connection for every player, and a race that lives only in one server's memory.

Asha and Ben are strangers, though. Something has to put them in the same race.

## Step 2: Fill a race from waiting players {#fill-race}

At four in the morning, eight strangers may never press Play.

> Think first: Players press Play one at a time. When do you close a race and start it?

Closing a race means nobody else can join it. Here are three rules.

| Option | Verdict |
|---|---|
| Wait for exactly eight | Breaks: in a quiet hour the eighth never comes, and seven people sit there |
| Start a race every ten seconds, with whoever is there | Works at a cost: at a busy time, eight people who are ready still wait for the clock |
| Start when it's full, or when the first in line has waited long enough | Our pick |

Putting waiting players together into a game is called **matchmaking**. One small program does it, which we call the matcher. It keeps a waiting line in memory, and a player who presses Play joins the end.

The matcher closes a race when eight are waiting. It also closes one when the first in line has waited {{fill_wait}} and at least one other player is there. It gives the race a number, picks a passage, and tells each player.

{{figure: line-to-race}}

In the busy hour in {{fig:line-to-race}}, Asha is sixth in line and Ben is the eighth. Race 52 closes the moment he joins. In the quiet hour, two players press Play seven seconds apart. When the first has waited ten seconds, they race each other.

The matcher handles joins one at a time. So two players can't both take the last seat: the second is looked at only after the first has it. The line holds each player once, so pressing Play in a second tab replaces the first.

When a waiting player closes the tab, their connection closes, and the matcher takes them out. Otherwise a race would start with a player who isn't there.

One matcher can serve the whole site. A player joins once a race, so that's {{joins_per_s}} at the busiest time. A program that works in memory takes {{matcher_takes}} or more.

The cost is that races are small in quiet hours. A player who is truly alone keeps waiting, and the page says so.

Race 52 has its eight players. They still have to start together.

## Step 3: Start everyone at the same moment {#same-start}

The server says "go". It reaches Ben after {{near_one_way}}, and Asha after {{far_one_way}}. So he has been typing for {{head_start}} when she starts.

> Think first: The server sends "go" to every player at once. Who starts first, and how would you fix it?

Ben does, only because he lives near the server. The time a message spends travelling is its **latency**. We can't remove it, and it changes from one message to the next.

| Option | Verdict |
|---|---|
| Send "go" to everyone at once | Breaks: each player starts when it happens to arrive |
| Send "go" earlier to the players who are far away | Works at a cost: it needs each message to take as long as the last one did, and one slow message spoils a start |
| Send a start time, a few seconds ahead | Our pick |

When a race forms, the server sends each browser the passage. It waits until everyone has it, but for {{load_wait}} at most.

Then it picks a start moment {{countdown}} ahead: 10:05:08 for race 52. That's far longer than a message normally takes, and it gives people time to get ready. It sends that time to everyone, and each browser counts down to it by itself.

{{figure: start-lines}}

In {{fig:start-lines}}, the start time still reaches Ben sooner than Asha. But both have it long before 10:05:08, so latency no longer matters.

This has costs. Everyone sits through a countdown. A browser that hears the start time too late begins late, with the race clock already running. And the passage arrives before the start, so a changed browser could show it early (Go deeper).

One hole is left. Each browser counts down on its own clock, and Asha's laptop runs two seconds fast.

## Step 4: Correct a clock that runs fast {#clock-gap}

Asha's laptop shows 10:05:08 when the server's clock shows 10:05:06. She would start two seconds before everyone else.

> Think first: Asha's laptop clock is two seconds fast. How can her browser find that out, 150 ms away from the server?

One clock decides, and it's the server's. So each browser has to learn its **clock offset**: how far its own clock is from the server's.

It could ask the server for the time and use the answer. But the answer is already old when it arrives, so Asha would start late by one trip.

So the browser times the question. It notes when it asked, and when the answer came. The server wrote its answer somewhere in between. If both trips take as long, that was exactly halfway, so the browser takes the middle.

{{figure: clock-check}}

Follow {{fig:clock-check}} on Asha's clock:

1. She asks at 10:05:03.000, and hears back at 10:05:03.300. The middle is 10:05:03.150.
2. The server's answer says 10:05:01.150. So her clock is 2.000 seconds ahead.
3. The race starts at 10:05:08 on the server's clock. On hers, that's 10:05:10.

The browser asks a few times while the passage loads, and trusts the quickest trip. The shorter the trip, the less room there is for error.

The cost is that the middle is a guess. It's exact only when the trip takes as long each way. At worst it's wrong by half the round trip, {{offset_worst}} for Asha. It's usually far less.

Asha and Ben finish only a tenth of a second apart. Could an error like that swap them? No. It shifts when Asha starts, not how long she types, and her time will count from her own start.

Now the race starts together. Everyone is typing, and every key goes to every screen.

## Step 5: Move the bars without flooding the race {#progress-ticks}

Each of eight players presses about five keys a second, and the server passes each one to eight screens. That's {{key_sends}} for one full race, to move eight bars. One server manages that.

But {{peak_players}} race at the busiest time. Counted in and out, their keys make {{site_key_messages}}, as {{fig:race-sends}} shows. One server takes about {{server_takes}}.

{{figure: race-sends}}

> Think first: Eight players, five keys a second, eight screens. How would you cut the messages without the bars looking wrong?

Sending one message on to many receivers is **fan-out**. We can cut it on both sides:

- On the way in, each browser sends twice a second: what its player has typed since last time.
- On the way out, the server sends one snapshot twice a second: every player's position in one message, the same for every screen.

{{figure: one-tick}}

The browser then slides each bar to its new place over the next half second, so it moves smoothly. In that time a typical player types two or three characters of {{passage_chars}}, about 1% of the bar.

| Option | Verdict |
|---|---|
| Pass on every key | Works at a cost: more than ten times the messages, for a bar that moves a third of a percent with each key |
| Send one snapshot of everyone, twice a second | Our pick: {{snapshot_sends}} for a full race |
| Send a snapshot every five seconds | Breaks: a bar would be further behind than the {{bar_goal}} we agreed |

The whole site now makes {{site_tick_messages}}.

A snapshot holds everyone's position, so a newer one replaces an older one. So if a slow player's last snapshot is still waiting to go out, the server doesn't add another behind it. It sends the newest once there is room.

The last key is an exception. It ends that player's race, so the browser sends it at once.

The cost is delay. {{fig:bar-delay}} adds it up between two players as far away as Asha.

{{figure: bar-delay}}

A bar can be {{bar_lag}} behind at worst, on a network that runs normally. That's inside what we agreed, and it changes nobody's result.

One race is cheap now. But thousands of races still share one server, and one crash ends them all.

## Step 6: Keep each race on one server {#race-home}

At the busiest time, {{peak_players}} are on one server. Each player now costs it two messages in and two out every second. By that count it could hold about {{server_fit}}, so it just about keeps up. But when it stops, every race on the site stops too.

We don't want more than {{server_players}} to lose their race at once. That's our own choice, and we reach that limit first.

> Think first: {{peak_players}} are racing and we want at most {{server_players}} on a server. How do you share them out?

Say we send each player to any server with room.

{{figure: race-homes@scattered}}

Now Asha and Ben are on different servers, and neither server can show both bars.

| Option | Verdict |
|---|---|
| One much bigger server | Works at a cost: it keeps up, but every restart ends every race on the site |
| Any player on any server, with the servers passing progress to each other | Works at a cost: an extra hop for every message, and no one server that can judge the race |
| All players of a race on one server | Our pick |

Players in race 52 only ever need to hear from each other. So races share nothing, and each one can live whole on one race server.

{{figure: race-homes@whole}}

The matcher decides which:

1. Every second, each race server tells the matcher that it's alive, and how many players it holds.
2. When race 52 closes, the matcher picks the server with the fewest players, and sends it the race. It adds these eight to its own count at once, so the next race may go elsewhere.
3. It gives each player that server's address and a ticket: a signed note that names the race and the player.
4. Each browser connects there, shows its ticket, and returns to that same server for the whole race.

Going back to the same server each time is called **session affinity**.

Four servers would hold everyone, with no room to spare. We run {{race_servers}}: one may fail while another is being updated. With one gone, the others carry about {{spare_load}} each.

If every server is full, the line waits, the page says so, and we add servers.

The cost comes when a race server dies: its races stop. But when snapshots stop, a browser can't tell a dead server from its own Wi-Fi dropping. So after {{quiet_after}} without one, it keeps doing two things:

- It tries the same race server. If that answers, the race goes on.
- It asks the matcher. While the server counts as alive, the matcher says to keep trying it.

After {{dead_after}} without a word from a race server, the matcher calls it dead. Only then does it put that server's players at the front of the line. We don't copy live races, because a minute's race is cheap to run again.

One server now sees everything in race 52. But it believes whatever a browser says.

## Step 7: Let the server work out the score {#server-scores}

Thirty seconds into a race, Kai's changed browser sends "position 300, accuracy 100%". He's really halfway through the passage, with a dozen wrong keys. People do type that fast, so the server can't tell that it's a lie.

> Think first: What should a browser send, so that the server can work out speed and accuracy without trusting it?

Refusing impossible speeds stops only the silliest lies. The finished text doesn't help either. It's always the passage, so every wrong key is gone and everyone scores 100%.

So send the keys, not the claim. Each half-second message now carries the keys typed, wrong ones included. The race server has the passage too, and plays the keys against it. It uses the browser's own rule: a right key moves the cursor, and a wrong one doesn't.

{{figure: replay-keys}}

In {{fig:replay-keys}}, the passage is just "cat". The s is wrong, so the cursor stays on a. Then a and t are right. Three right keys out of four is an accuracy of 75%.

Speed counts five characters as one word. Asha's passage is 60 words, typed in 50 seconds. That's {{asha_speed}}.

She pressed {{asha_keys}} for its {{passage_chars}}, so her accuracy is {{asha_accuracy}}.

Her browser still colours each letter at once. But only the server's count is shown to others and saved. A design where the server works out the result itself, and a browser's claim counts for nothing, is **server-authoritative**. For now, a player's time ends when the last key arrives.

This has two costs. A snapshot may be skipped, but a player's keys may not: miss one, and the count is wrong. And the server checks what was typed, not who typed it. A program that types the keys still gets through, and Go deeper comes back to it.

Position and accuracy are right now. The time isn't, which brings us back to the photo finish.

## Step 8: Time the finish fairly {#fair-finish}

Asha typed it in 50.00 seconds and Ben in 50.10. Her last key arrived at 50.15, and his at 50.11. By arrival, Ben wins.

> Think first: Asha typed it faster, but Ben's last key arrived first. Whose clock decides, and how do you stop a lie?

| Option | Verdict |
|---|---|
| Use the time the last key arrived | Breaks: the player nearest the server wins every close race |
| Use the browser's time as it is | Breaks: a changed browser can claim any time it likes |
| Take each player's usual delay off the arrival time | Works at a cost: delay changes from message to message, and a browser can fake a long one by answering slowly |
| Use the browser's time, within a limit set by the arrival | Our pick |

The browser times the keys. It stamps each one with the time since the start moment. It reads a **monotonic clock**, a timer that only counts forward. So if the laptop corrects its clock in the middle of the race, nothing changes.

The server sets the limits. It knows when the last key arrived. A true stamp is a little earlier than that, because the key took time to travel. So it has three rules for the last key's stamp:

- A stamp up to {{allowance}} before the arrival stands.
- An earlier one counts as {{allowance}} before the arrival.
- One that claims to be later than the arrival counts as the arrival.

{{figure: photo-finish@fair-finish}}

Asha's stamp is 0.15 seconds before its arrival, so it stands. Ben's stands too. Asha wins, by a tenth of a second.

{{figure: time-limit}}

{{fig:time-limit}} sets her beside Kai. His changed browser claims 45.00, but his last key arrives at 52.00. He gets 51.50.

The limit also tells us when a place is final. A key that arrives after 50.60 can't count as earlier than 50.10. So half a second after Ben's time, nobody can still beat him, and his place is settled. Two players with the same time share a place.

The limit has two costs. Moving the last stamp is still worth up to {{allowance}}, more than the gap between Asha and Ben. And distance stops mattering only for delays under {{allowance}}. That covers Asha easily.

But an honest player whose network stalls longer than that on the last key loses the rest of the stall. A smaller limit leaves a cheat less, and costs honest players more.

The limit stops only that one lie. The passage is already in Kai's browser, so he could type during the countdown. The server drops any key that arrives before the start moment. But he can hold those keys back, and send them as if he typed them later.

That's worth several seconds to him, and a program that types is worth even more. The server can't rule out either. Go deeper takes them up.

All this works while Asha is connected.

## Step 9: Bring back a player who drops out {#rejoin}

Play the race again with one change. In the middle, Asha's Wi-Fi drops for four seconds. The server has her keys up to number 120, and she has kept typing.

> Think first: Asha's Wi-Fi drops for four seconds mid-race and she keeps typing. What has to happen when it returns?

Pausing the race won't do. One person pulling the plug would stop seven others. And sending only her newest position isn't enough. The server counts keys, so it would miss the ones in between, and any mistakes in them.

So number the keys. Each one gets a **sequence number**: 1, 2, 3 and so on. Every snapshot says, for each player, the last key number the server has counted. So a browser always knows what has arrived, and it keeps every key after that.

{{figure: back-online}}

Asha types 24 more keys while she's offline. When the Wi-Fi returns, her browser gets through to the same race server and shows its ticket. The server answers "I have 120", and the browser sends 121 to 144. Each key still carries the time she typed it, and those times stand: step 8's limit is only for the last key.

If a key arrives twice, its number is already counted, so the server skips it.

The race never waits for her. Her bar stops on the other screens, then slides to catch up.

The race closes when everyone has finished, or {{race_limit}} after the start. That's enough for anyone who types {{limit_speed}} or faster. Whoever isn't done gets "did not finish".

So what did the drop cost Asha? Nothing, if three things hold:

- She doesn't reload the page. Her unsent keys and her timer live there.
- The race server is still running.
- She's back before the race closes.

A drop on her very last key does cost her, since the limit of {{allowance}} still holds. We accept that, because "my Wi-Fi dropped" is just what a cheat would say.

Race 52 has its times and places, but only in one server's memory.

## Step 10: Save each result exactly once {#save-once}

The race server saves Asha's result. The database stores it, but the reply gets lost on the way back. The server tries again, and now Asha has raced twice.

> Think first: The race server saves Asha's result and never hears back. Should it try again?

It has to, because sometimes the save really did fail.

| Option | Verdict |
|---|---|
| Save, and never try again | Breaks: when a save fails, the result is gone |
| Look for the row first, then add it | Breaks: two tries at once can both look, find nothing, and both add |
| One row for each race and player, enforced by the database | Our pick |

Give each result a name that can't change: the race and the player.

```sql
CREATE TABLE results (
  race INT, player TEXT, seconds NUMERIC, speed NUMERIC,
  accuracy NUMERIC, place INT, ended_at TIMESTAMP,
  saved_at TIMESTAMP DEFAULT now(), marked BOOLEAN DEFAULT false,
  PRIMARY KEY (race, player)
);

INSERT INTO results
VALUES (52, 'asha', 50.00, 72.0, 98.0, 1, '2026-11-10 10:05:58')
ON CONFLICT (race, player) DO NOTHING;
```

The primary key lets in only one row for each race and player. `DO NOTHING` leaves a row that's already there alone, so a second try is harmless. A write like that is **idempotent**: doing it twice is the same as doing it once.

{{figure: save-twice}}

The database fills in `saved_at` by itself, and step 11 uses it. `marked` is for results that look like cheating, under Go deeper.

This leans on a race number that is never used twice. A matcher that counts in memory would start again from 1 after a restart. So it now adds a row to a table of races when it closes one, and the database hands out the number. The row also says which race server holds the race.

A frozen server may wake up and save a race we've given up on. So the real save also checks the race's row, in one transaction with this insert (Go deeper).

The race server saves a result as soon as the place is final. It tries again until the database says yes. Only then does Asha's screen say "saved".

One database is enough. At the busiest time there are {{finishes_per_s}}, and it takes about {{db_writes}}. A queue in front would be one more part to run, for nothing.

A second copy, the standby, gets each row before the database says yes. Then a result that a screen called "saved" survives the loss of either machine.

The cost is a short gap. Until the save lands, the result is only in the race server's memory. If that server dies in the gap, the result is lost. But the screen never said "saved".

Every race is saved. Now Asha wants to know where she stands today.

## Step 11: Rank a player among everyone today {#day-ranks}

{{players_a_day}} race in a day. To find Asha's rank, the database counts everyone faster than her, and it does that at every finish.

> Think first: {{players_a_day}} raced today. After each race we show the player's rank. What's wrong with counting it in the database?

An index, a sorted list the database keeps beside a table, finds Asha's speed quickly. But the database still has to count the entries above her, one by one. For a middling player that's {{rows_middle}}.

With {{finishes_per_s}}, that adds up to {{rows_counted}}. We assume one database counts about {{db_counts}}.

| Option | Verdict |
|---|---|
| Count the faster players in the database each time | Breaks: several times more counting than one database does |
| Work out all the ranks once a minute | Works at a cost: fine for the top 100, but the rank Asha sees after her race can be a minute old |
| Keep the players in order, in memory | Our pick |

A **sorted set** keeps names and scores in memory, always in order. Redis, a store that keeps its data in memory, has one. The set has long and short jumps along the line, and each jump knows how many players it passes. Add up the jumps to Asha, and you have her rank.

{{figure: rank-lookup}}

In {{fig:rank-lookup}}, three jumps find her place. For a whole day's players it takes a few dozen. The set takes about {{set_bytes}}, so one machine holds it easily.

Once a result is saved, the race server adds Asha's speed to today's set and finds her rank:

```text
ZADD today GT 72.0 asha     keep the higher of the old and new speed
ZSCORE today asha           her best speed today
ZCOUNT today (72.0 +inf     how many players are faster than that
```

`GT` means the new speed only counts if it beats the old one. That's a single command, so it's safe to repeat too. The `(` means "more than", so players with the same speed share a rank. The site's web servers read the top 100 from the same set, for the board.

"Today" ends at midnight UTC on the server's clock, and each day has its own set. A race counts on the day it ended.

The database stays the truth. A race server may die after a save, before it adds the speed. So every minute, a small repair job adds saved results to the set again.

The job reads results by `saved_at`, and carries on from the last one it added. Reading by `ended_at` would miss a save that waited for a broken database and landed long after its race.

The job goes back one minute from its place, since a save still under way can show up behind newer ones.

The cost is a second place that holds speeds, and it can be behind the database. After a failed write, that's about a minute.

If the set is lost, it comes back empty, and the race servers go on adding speeds to it. Almost anyone would then rank near the top. So the repair job keeps two notes beside the set: its place, and a mark that says the day is complete. Both are lost with the set.

Then the job adds the whole day again, and puts the mark back at the end. Until it does, a result says "rank on its way", and the board says it's being rebuilt. Races and results carry on.

## The final design {#final}

The whole system:

{{figure: map}}

The box called "Race server" is the one that holds race 52. Every player's browser does what both browsers here do: it sends keys, and it shows bars. The map leaves out the message each race server sends the matcher every second, to say it's alive.

The first flow goes from Play to a moving bar.

{{figure: flow-start}}

The second goes from her last key to her rank.

{{figure: flow-finish}}

{{fig:stores}} shows what each part holds, and what happens if it's lost.

{{figure: stores}}

## In the interview {#interview}

Spend your time on fairness: the start, the score and the finish. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many in a race, how exact the bars, what the rankings are |
| 9 | Steps 1 and 2: one server, and the waiting line |
| 9 | Steps 3 and 4: the start time, and a clock that's wrong |
| 8 | Steps 5 and 6: fewer messages, and one server for each race |
| 14 | Steps 7 to 11: the score, the finish, a drop, saving and ranks |

Say early that a bar may be late or skipped, and a key may not.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- A race server freezes, and wakes up after its players have moved on. What can it still save?
- How wrong can the clock check be, and who does it hurt?
- What stops a program from typing the passage?
- Can a player read the passage before the start, or type it?
- What changes with servers on two continents?

Each level should show:

{{levels}}

## Recap {#recap}

Each part answers one problem that race 52 ran into.

1. Bars on every screen: one server, and an open connection from each browser.
2. Strangers: a waiting line that closes when it's full, or when someone has waited long enough.
3. Distance at the start: send a time, not "go".
4. A wrong clock: measure the gap by the middle of a trip.
5. Too many messages: send twice a second, everyone in one snapshot.
6. One crash that ends everything: several servers, each race whole on one.
7. False claims: send the keys, and let the server score them.
8. Distance at the finish: the browser's time, within a limit.
9. A dropped connection: numbered keys, and a server that says what it has.
10. A lost reply: one row for each race and player.
11. A rank among millions: keep the players in order.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### What dies, and what players see {#what-dies}

The message each race server sends every second is a **heartbeat**: a small message that only shows the sender is alive. After {{dead_after}} of silence, the matcher calls the server dead.

| What stops | What players see | How it comes back |
|---|---|---|
| A race server | "Reconnecting", and a few seconds later they're at the front of the line | The other servers take the new races |
| The matcher | Races under way carry on, but nobody can start a new one | It restarts with an empty line, and the waiting browsers join again. The table of races tells it which server holds each race |
| The database | Races carry on, and results say "saving". No new race starts, since none can get a number | The standby takes over, and the race servers' tries get through |
| The sorted set | Results come without a rank, and the board says it's being rebuilt | The repair job adds the whole day again, then marks it complete |

No race starts while the database is down, so at most one result for each player who was racing waits in memory.

A silent server may only be frozen. Its players have moved on, then it wakes up and saves the old race. {{fig:server-stops}} shows how we stop that.

{{figure: server-stops}}

The matcher marks that server's open races "void" in that table, and only then puts the players in line. A save is one transaction, a group of steps that all happen or none do. It locks the race's row, checks that it isn't void, and adds the result.

Marking a race void locks the same row, so one of the two comes first. If the save does, the result stands. If the mark does, the save is refused.

Sometimes only the server's messages to the matcher are lost, and its players are still racing when their race is marked void. The server finds out when a message gets through, or when a save is refused. Then it stops the race, and the players see "race cancelled" and go to the front of the line.

Before an update, the matcher stops sending races to a server. A few minutes later its last race has closed.

### How wrong can the clock check be? {#clock-error}

The middle of the trip is right only if both ways take as long. In {{fig:lopsided-trip}}, the way out takes 250 ms and the way back 50.

{{figure: lopsided-trip}}

The browser assumes the server answered 150 ms after it asked. It really answered after 250. So Asha starts 100 ms early.

The error can never be more than half the round trip. So the quickest try leaves the least room for it.

A start that's a little off doesn't change her typed time. It only moves the arrival against the stamp. If Asha starts {{offset_worst}} late, and her last key takes {{far_one_way}} to arrive, the gap is still well inside the {{allowance}} the server allows.

The browser doesn't check again during a race, because moving the start would change her time.

### Programs that type {#bots}

A program can read the passage and send perfect keys, with stamps that look right. No check of the keys against the passage will catch it. But the timing often gives it away:

- gaps between keys that are all the same, when a person's vary;
- no wrong keys, race after race;
- speeds that no one reaches, or a jump from 60 to 160 words a minute overnight.

Judge after the race, not during it. The race server saves a suspicious result with `marked` set, and doesn't add it to today's ranks. The repair job skips marked rows too. The player sees their result, with "being checked" in place of a rank.

For speeds near the top of the board, the race server saves the keys and stamps with the result, so that someone can look. If it's honest, they take the mark off and set `saved_at` to now. The repair job then picks it up.

Some honest typists really are that fast, so nobody is banned by a rule alone. And a careful program can copy human gaps. This makes cheating harder, and doesn't end it.

### Hiding the passage until the start {#read-ahead}

The passage has to arrive before the start, or Asha would see it later than Ben. If the page hides it during the countdown, a changed browser can still show it. That player gets {{countdown}} to read ahead, or to type ahead. There are two ways out.

- **Show it to everyone during the countdown.** Then there's nothing to gain by reading ahead. Typing ahead still gains: the page ignores keys until the start, but a changed browser can keep them.
- **Send it locked.** The code that unlocks it comes about a second before the start, so reading or typing ahead is worth a second at most. But a player whose code is delayed starts late.

We'd show it to everyone. Someone who can change their browser can also run a program that types, and locking the passage doesn't stop that.

### Racing people of similar speed {#similar-speed}

A beginner who races Asha always loses. So give each player a usual speed, such as the average of their last ten races, and match on it.

Each player starts with a narrow band of speeds they may race against. The band widens as they wait, and in the end it takes anyone.

{{figure: speed-bands}}

The matcher closes a race when it finds eight players whose bands include each other, or when the first in line has waited {{fill_wait}}. With hundreds of joins a second, a narrow band fills at once. In a quiet hour it falls back to the single line of step 2.

### Servers on more than one continent {#more-regions}

One region goes a long way here. Typing never waits for the network, and the finish is fair for any delay under {{allowance}}.

A second region helps where delays come close to that limit. Then put race servers in both regions, and keep one matcher. Each browser measures its trip to each region while it waits, and sends that to the matcher.

The matcher places a race near most of its players. It prefers players from one region, and after a few seconds takes anyone.

The results and the day's ranks stay in one place, so one board covers everyone.
