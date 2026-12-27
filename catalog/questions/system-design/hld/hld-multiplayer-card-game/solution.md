## The question {#question}

Two to six people play cards on their phones, at a virtual table. They take turns, and everyone sees each card as it's played. Nobody may ever see another player's hand, and the game must finish even if someone quits. Design the backend.

{{figure: question}}

We'll follow one table, where Nadia, Ben, Vik and Omar play in that order. On your turn, match the top card's suit or number, or draw one card. If there's nothing to draw, pass. The first to run out of cards wins.

Here's one problem to keep in mind. It's turn 9, and Nadia draws the seven of hearts. Vik is curious, and he can read every message his own phone receives.

{{figure: one-draw@draw}}

What should the message to Vik's phone say? Step 2 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Which card game is it? | One with turns, a shared pile, a deck and private hands. Use a simple one, but keep the design open to others. |
| How long may a player think? | Up to {{turn_s}}. After that the table must move on. |
| What if someone quits, or loses their signal? | Quitting loses the game. A dropped player can come back until it ends. Either way, the others play on. |
| Must everyone see a card at the same moment? | Within about half a second is fine. |
| How do people get to a table? | They tap Play and sit with whoever is there, or join a friend's private table with a code. |

So we're building four things:

- a table where players take turns, and shared cards reach every phone in time;
- a view of it for each player, with no other hand in it, and no deck;
- games that reach their end, whoever leaves and whichever server dies;
- a way to open tables, fill them, record the result and clear them away.

We leave out playing for money, matching by skill, chat and tournaments.

## The numbers that matter {#numbers}

Two numbers shape the design. The first is an assumption to agree on. The second follows from it.

- {{peak_players}} play at the busiest hour, each with an open connection. That's more than one machine holds, so the tables are spread over many servers.
- They make {{moves_s}}. That's more saves than one database takes, so the saved tables are split too.

The load is modest. The hard parts are keeping secrets and finishing every game. Until step 8, one table is enough to think about.

{{all-numbers}}

## Step 1: Keep one true table on a server {#one-table}

Four people on four phones must see the same pile. Somebody has to shuffle, deal, and decide which moves count.

> Think first: Four phones, one deck. Where should the deck and the hands be kept?

| Option | Verdict |
|---|---|
| One player's phone runs the game for the others | Breaks: that phone holds the deck and every hand, and the game ends when its owner leaves |
| Every phone keeps a copy, and they tell each other | Breaks: any phone can claim a move that never happened |
| One server holds the table and decides | Our pick |

The server keeps the whole table in memory: the deck in order, every hand, the pile, and whose turn it is. It shuffles and deals.

A phone never changes the table. It sends what its player wants to do, "draw" or "play this card". The server checks that, changes the table, and tells all four phones. A game run this way is **server-authoritative**: the server holds the one true game, and phones only ask.

Phones could ask for news every second, but nearly every request would bring nothing new. Instead, each phone keeps a **WebSocket** open: a connection that stays open, so either side can send at any time.

For now, the server sends everyone the whole table, and the app draws other people's cards face down.

The cost is that every move makes a round trip before it counts. In a game where people think for seconds, nobody notices.

The app hides Nadia's cards on Vik's screen. But what did the message to his phone say?

## Step 2: Send each player only what they may see {#private-views}

Nadia draws the seven of hearts, and Vik's screen shows a face-down card. But the message his phone got holds the whole table. He opens it and reads: "Nadia: seven of hearts".

{{figure: one-draw@same-message}}

> Think first: Nadia draws a card. What should the message to Vik's phone say?

It should say that Nadia drew a card and now has four. What a phone must not show, it must not be sent.

So after each change, the server builds one **per-player view** for each seat: what that player may see, and nothing else. It holds their own cards, the top of the pile, and whose turn it is. For everyone else, and for the deck, it only holds a count.

{{figure: one-draw@own-view}}

One draw is now four messages, and only Nadia's names the card. Here is Vik's:

```json
{
  "last": "Nadia drew a card",
  "turn": 10,
  "to_move": "Ben",
  "top_of_pile": "four of clubs",
  "my_cards": ["king of spades", "two of hearts", "jack of clubs",
               "nine of diamonds", "five of spades"],
  "others": {"Nadia": 4, "Ben": 3, "Omar": 5},
  "deck": 28
}
```

How should the server build it?

| Option | Verdict |
|---|---|
| Send the others' cards encrypted, and each key when its card is played | Works at a cost: many keys to keep in step, to send something the phone has no use for yet |
| Copy the table and take the secrets out | Works at a cost: a field someone adds next month goes to every player until somebody remembers to remove it |
| Start from an empty view, and add what this seat may see | Our pick: a field nobody thought about stays home |

Every message about the table goes out through this one function, so there's one place to check. The cost is up to six different messages for each move, instead of one sent six times. Each is a few hundred bytes, so that's cheap.

Phones now learn only what they should. What they send can still be wrong, late, or sent twice.

## Step 3: Accept each move once, in turn {#turns}

Go back to Nadia's tap on Draw in turn 9. Her signal is weak and no answer comes, so her app opens a new connection and sends the tap again. Now two copies of one tap are on their way, and she wanted one card.

> Think first: Nadia's app sends the same tap twice, and the second copy lands on her next turn. How does the server know it's old?

Take the first case: both copies land together, and the server handles them on two threads. Each checks that it's Nadia's turn, and it is. Then each draws a card.

The fix is to never do two things to a table at once. Each table gets one queue, a line of waiting actions. One loop takes an action, finishes it, and only then takes the next. That makes the loop the table's **single writer**: the only thing that ever changes it.

The first copy draws a card and ends the turn. The second finds that it's Ben's turn, and does nothing.

Now the harder case. A connection keeps its own messages in order. But these two copies took two connections, and one can still be crawling along the old one. It lands in turn 13.

{{figure: late-tap@no-number}}

Turn 13 is Nadia's again, so the check passes, and she gets a card she never asked for. The server needs to know which turn the tap was made for. So every move, a draw or a play, names its turn.

{{figure: late-tap@turn-number}}

The loop checks each move three ways, in this order.

1. Does it name the current turn? The late copy says turn 9, so it stops here.
2. Is the sender the player whose turn it is? In turn 13, Vik's changed app tries to play a king. It stops here.
3. Do the rules allow it, with a card this player really holds? In turn 15, his own turn, Vik's app tries an ace of spades he was never dealt. It stops here.

A refused move changes nothing, and its sender gets their own view as it is now. That also covers a repeat whose first copy did land: the phone sees the card it asked for.

Sitting down and leaving go through the same queue, but they aren't moves. They have their own checks, and may come on anyone's turn.

The cost is that a table does one thing at a time. With a move every few seconds, its queue is nearly always empty.

Only Nadia can move the table on from turn 13. What if she never does?

## Step 4: Move on when a player doesn't act {#turn-timer}

The late copy was refused, so it's still turn 13. Now Nadia's train enters a tunnel. Ben, Vik and Omar look at a table that will never change.

> Think first: Nadia is in a tunnel and it's her turn. What should the table do?

It should wait a fair time, then move without her. Every turn gets a **turn deadline**, {{turn_s}} after it starts, kept as a time in the table itself.

The phones show a countdown, but only the server's clock counts. A phone in a tunnel can't say that its time is up, and a changed app never would.

When the deadline passes, the server puts a move for Nadia in the table's queue: draw one card, or pass if there's nothing to draw. It's an ordinary move, and it names turn 13.

Now say Nadia's signal flickers back at the last second. She taps to play the seven of hearts, just as the timer goes off.

{{figure: tap-and-timer}}

The queue decides, as {{fig:tap-and-timer}} shows. The timer's draw is first, so the table goes to turn 14. Nadia's tap still says turn 13, an old turn, and changes nothing. The seven stays in her hand, and nobody else hears that she tried to play it.

Had her tap been first, the timer's move would have been the old one. Either way, only one counts.

The cost is that a forced draw may be a poor move. And a player who's really gone costs the others {{turn_s}} in every round.

The table moved on without Nadia. Her phone still shows turn 13, as if it were hers.

## Step 5: Let a dropped player come back {#come-back}

In turn 15, Nadia's train leaves the tunnel. Her phone missed everything since turn 13, and the connection it had is gone.

> Think first: Nadia is back after missing some moves. What do we send her phone, and how do we know which seat is hers?

Start with the seat. It belongs to the player, not to the connection.

Silence alone doesn't mean a connection is gone: Nadia may just be thinking. So each end sends a ping, a tiny "still here", whenever it has been quiet for {{ping_s}}. An end that hears nothing at all for {{quiet_s}} gives the connection up. The server then marks Nadia as away, and keeps her seat and her cards.

When she's back, her phone opens a new connection and logs in. The server finds the seat from her login, never from a seat the message names. Otherwise Vik could "reconnect" as Nadia, and read her hand.

Then there's what to send.

| Option | Verdict |
|---|---|
| Every message she missed, in order | Works at a cost: the server keeps a list of messages for each seat, when only the table as it is now matters |
| Her whole view, once | Our pick |

{{figure: missed-views}}

One message with everything as it is now is a **snapshot**. In {{fig:missed-views}}, Nadia's says it's turn 15, Vik is to move, and she holds five cards. It's built by the same function as every other view, so it can't show more than a normal push.

Two details keep a returning phone right.

- Every change adds one to the table's version, and every view carries it. The phone drops any view older than the one it shows.
- The new view also settles any tap that never got an answer. If the tap counted, the view shows it. If it didn't, the player can tap again.

If Nadia logs in on a second phone, it takes the seat over, and the first one is closed.

The cost is that she sees the table as it is, not how it got there. So the view also carries the last few public moves, such as "Ben drew a card". Pings cost something too: up to {{pings_s}} each way at the busiest hour. But a server only notes the time, and saves nothing.

Nadia came back. Omar won't.

## Step 6: Finish the game when a player quits {#quit}

In turn 16, Omar presses Leave. With only the turn deadline, every round now has {{turn_s}} of waiting for a man who isn't coming back.

> Think first: Omar leaves for good, with cards in his hand. How do the others finish the game?

| Option | Verdict |
|---|---|
| End the game | Breaks: anyone about to lose can press Leave, and take the win from someone else |
| Put his cards in the deck and skip his seat | Works at a cost: fine for this game, but it changes the odds halfway, and some games need every seat |
| Let the server play his cards, seeing the whole table | Breaks: a player who knows every hand is now at the table |
| Give the seat to a bot that sees only that seat's view | Our pick |

A **bot** is a simple player run by the server. It gets the view for Omar's seat, the same one his phone got. Its moves go in the same queue, and name their turn.

{{figure: omar-seat}}

So the bot knows no more than Omar did. It moves after a second or two, not {{turn_s}}.

Omar pressed Leave. We agreed that quitting loses, so he can't take the seat back.

A player who only went quiet is different. After {{missed_turns}} missed in a row, a bot plays for them too, but the seat stays theirs. When they return, the bot stops.

That settles who wins if a bot empties its hand first. An away player still owns the seat, so they win. A seat that was left can't win: it drops out, and the rest play on.

If all but one have pressed Leave, the game ends and that one wins. If everyone who's left is away, the bots play to the end.

The cost is a bot for each kind of game, and a weak one changes the game for the others. To finish, legal moves are enough.

One table now plays to its end, whoever is there, as long as its server lives. But the four were already seated when we began.

## Step 7: Fill a table and deal the cards {#fill-table}

Go back to before the first card. Nadia and Ben sit at one table. Another has five people and one free seat. Vik and a stranger called Ines both tap Play at the same moment.

> Think first: One seat is left, and two people tap Play at the same moment. Who decides which of them gets it?

People without a table need a service of their own, a **lobby**. It keeps a list of open tables with their free seats. It picks one for each person who taps Play, or opens a new one. Its list may be a moment behind, so it can send two people to one seat.

{{figure: last-seat}}

That's fine, because the lobby only suggests. The table decides. It has its queue from the moment it's opened, and "sit" is an action like any other. In {{fig:last-seat}}, the queue takes Ines first, so Vik is told it's full, and the lobby sends him to Nadia's table.

A game starts when six people are seated, or {{start_wait_s}} after the second one sits. That start time is one more deadline in the table's queue, so nobody can sit down halfway through the deal. Then the server shuffles and deals five cards to each.

Someone who leaves before that just frees the seat. If only one person is left, the start time is called off.

What if Nadia taps Play twice? The lobby notes which table it sent each login to, so the second tap gets the same table.

The note says where she was sent, not that she has a seat. When a table turns someone away, as it did Vik, the lobby changes his note to the next table. When a player leaves, or the game ends, the note is cleared, so they can play again.

A friend's table is never on the open list, so no stranger is sent there. It's found by its code, and the friend who opened it presses Start.

The cost is that a waiting table takes up room before any game begins, and a join may need a second try.

So far, one server runs every table.

## Step 8: Spread the tables over many servers {#many-tables}

One server holds {{conn_per_server}} at most. At the busiest hour, {{peak_players}} each keep one open.

> Think first: One server can't hold everyone. What do we split by, and how does Nadia's phone find its table?

{{figure: player-load}}

Split by table, and never inside one.

| Option | Verdict |
|---|---|
| A load balancer, which spreads phones over the servers, picks any one for each | Breaks: Nadia and Ben land on different servers, and neither server has their table |
| Any server takes any move, with the tables in a cache they all share | Works at a cost: every move needs a lock or a version check, and views must be passed between servers |
| Each table whole on one server | Our pick |

So a table lives on one table server, with its queue, its timer, its bots and all its connections. Everything we've built still works unchanged.

Now a phone must find the right server. When the lobby opens a table, it picks the server with the most room. Then it writes a row in the **table directory**: this table, that server.

The lobby's note for each player moves there too: this login, that table. A phone that has lost everything can then ask where it was sitting. Each write to a note has a condition, checked in the same step.

- A new note is written only if that player has none.
- After a table says no, it's changed only if it still names that table.
- On Leave, or at the end, it's cleared only if it still names that table.

So two quick taps can't put one player at two tables, and clearing late can't lose a newer note.

The phone gets the server's address and a ticket, a short-lived signed note with the player and the table on it. It connects straight to that server and shows the ticket. The server checks the signature, and so knows the seat.

How many servers? We fill each to half its limit, so there's room for a dead server's players and a busy evening. That makes {{table_servers}}, with one spare. Each one also takes up to {{server_pings}} each way, which is light work.

The cost is that each server now matters to the people on it. If one dies, every hand and every deck in its memory dies too.

## Step 9: Save a move before anyone sees it {#save-first}

Nadia's table runs on Server A. If A dies, the table in its memory is gone. The obvious fix is to show each move at once, then save the table.

In turn 17, Nadia plays the seven of hearts. A shows it to everyone, and dies before the save. The saved copy still has the seven in her hand. Now everyone knows it's there.

{{figure: shown-then-lost@show-first}}

> Think first: Nadia plays her card. The server has to save the move and show it. Which comes first?

The save comes first. A card once seen can't be unseen.

| Option | Verdict |
|---|---|
| Show the move, and save the table every few seconds | Breaks: a crash takes back moves whose cards people have seen |
| Save the whole table before showing each move | Our pick |
| Save only the move in a list, and replay the list after a crash | Works at a cost: also right, and it keeps a history. But a table is only {{row_bytes}}, so saving it whole is simpler |

The table directory already has a row for each table. That row grows to hold the whole table: the deck in order, the hands, the pile, the turn and its deadline, and the version. It's the same database, but from now on we call it the table store.

For each action, the loop works out the new table, saves it, and waits. Only when the store confirms does it send the views.

{{figure: shown-then-lost@save-first}}

Here are the two bad moments again. If A dies before the save, nobody saw the card, and Nadia plays it again. If A dies after it, the card is on the pile, and everyone sees it there when they're back. The deck's order is saved too, so the next card is still the same one.

The store keeps three copies of each row, on three machines. Those three are a group. It confirms once two have it on disk: a **durable write**, one that survives losing a machine. That holds only if the store then continues from a copy that has every confirmed save.

Does it fit the half second we agreed? On a slow connection, a tap, its save and the push to the others take {{show_ms}}.

We make {{moves_s}}, and one store node takes about {{store_writes}}. So one group isn't enough. A move touches one row, so we split the tables over groups by table id. Filled to half, that takes {{store_groups}}.

The cost is a few milliseconds in every move. And if the store can't confirm, the table has to pause.

The table is safe in the store. But nobody is running it now. And a server we think is dead may not be.

## Step 10: Hand a table to another server {#take-over}

After A died, Server B took the table over. In turn 18, Ben taps the nine of hearts, and at that moment B freezes. Server C takes the table, and Ben changes his mind: he plays the three of hearts there. Then B wakes up, with the nine still in its queue.

> Think first: Server B went quiet, so Server C runs the table now. Then B wakes up and carries on. What stops it?

First, how do we know that B is gone? Each server holds a **lease** in the table store: a right to run its tables, which ends by itself. B renews it every second, and each renewal lasts {{lease_s}}. The lobby looks for leases that ran out, and shares that server's tables out over all the others.

C claims its share with one write to each table's row.

```sql
-- C takes the table over
UPDATE tables SET server = 'C', version = 41
WHERE table_id = :id AND server = 'B' AND version = 40;

-- every save, on any server
UPDATE tables SET contents = :new_table, version = :mine + 1
WHERE table_id = :id AND version = :mine;
```

{{figure: frozen-server}}

Follow the version in {{fig:frozen-server}}. C's claim takes it from 40 to 41, and Ben's three makes it 42. When B wakes, it tries to save the nine over version 40, and the store refuses. B showed nobody anything, because it saves first.

Refusing writes from a server that's been replaced is called **fencing**.

Couldn't B check its lease before each save? It can freeze between the check and the save. The store has to check, in the same step as the write.

Now follow Ben's phone. A frozen server closes nothing, so the phone can't wait for B to say goodbye. After {{quiet_s}} of silence, it asks the lobby where its table is, and asks again until it gets C's address. A whole server's phones do this at once, so before each try a phone waits a random moment, {{spread_s}} at most.

{{figure: freeze-to-play}}

From the freeze to the next move takes up to {{outage_s}}. C also gives turn 18 a new deadline, so nobody loses a turn to our fault.

B may not be frozen, only cut off from the store. Its phones still get pings from it, so they'd stay. So a server closes its own connections when its lease has run out and it can't save either.

The lobby now watches every server, so we run at least two. If they give one table to two servers, the claim lets only one win. A lobby that restarts rebuilds its list of open tables from the store.

The cost is that wait, with "reconnecting" on the screen. A shorter lease would be quicker, but a brief pause would then move tables.

Every game now ends. But nothing we've built ever removes a table.

## Step 11: Record the result and clear the table {#clear-up}

Nadia plays her last card in turn 33, and wins. The table is still there. So is one that a friend opened last night, with a code nobody used.

> Think first: Games finish, and some tables never start. How do we make sure no table stays forever?

We could remove a table when its last player leaves. But someone who's only away never leaves. Instead, give a table an end time in every state it can be in.

{{figure: table-life}}

- A waiting table that hasn't started in {{wait_limit}} is closed.
- A playing table has its turn deadline. So a healthy one saves something at least every {{turn_s}}, even if everyone is asleep. If nothing is saved for {{stuck_after}}, the table is broken, and has to move to another server.
- A finished table stays for {{keep_finished}}, so anyone who was away can see the result. Then it goes.

A limit on how long a record may stay is its **time to live**.

The save of Nadia's last card also marks the table finished and holds the result, all in one write. So there's never a finished game without its result.

Then the server copies the result to each player's history, a separate database keyed by player and table. Copying it twice writes the same row again, so it's safe to repeat. Last, it clears the note of each player here, as in step 8. A waiting table that closes does that too.

A table server closes its own tables on time, but a dead one can't. So a sweeper, a small job, looks in the store every minute for rows past their end time. It copies the result, clears the notes, and only then removes the row. Its delete checks the version, as in step 10, so a table that has just changed is left alone.

A game that has gone silent isn't removed. The sweeper tells the lobby, which gives it to another server, with the claim from step 10. The old server may still be sending pings, with just this one table stuck. So the lobby also tells it to close that table's connections, or the phones would never leave.

The cost is that a dead table stays until its time is up, and the limits are guesses to tune. After a store outage every table looks silent, so the sweeper waits {{stuck_after}} before it judges any.

## The final design {#final}

Here's the whole system. The queue, the timer, the views and the bot all run inside each table server. The map draws them apart, so you can see them work.

{{figure: map}}

Two flows run through it. The first is an ordinary move, Ben's in turn 22. Omar has left by then, so it reaches three phones, and his bot gets the fourth view.

{{figure: flow-play}}

The picture hides two things. If the store refuses the save in step 3, this server has been replaced. It shows nothing, drops the table, and closes its connections. And while the loop waits for the store, only this table waits. The server's other tables carry on.

The second is how Nadia got her first cards.

{{figure: flow-join}}

Here's what each part keeps.

{{figure: stores}}

What's only in memory can be rebuilt, or sent again by a phone.

## In the interview {#interview}

Spend your time on what's hard here: secrecy, turns and failures. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which game, how long a turn is, what quitting means |
| 8 | Steps 1 and 2: one table on a server, and a view for each seat |
| 12 | Steps 3 to 6: turns, deadlines, coming back, quitting |
| 7 | Steps 7 and 8: the lobby, and tables over many servers |
| 13 | Steps 9 to 11: save before showing, take over, clear up |

Follow one card from the deck to the pile, and ask at each point who may know it. Expect a push on one of these.

- A player reads everything their phone receives. What do they learn?
- A move is shown, and then the server dies. What now?
- Two servers think they run the same table. Who wins?
- Could a player work out the deck without being sent it?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one card, from a secret in the deck to a card everyone knows.

1. One server holds the table, and each seat gets its own view, built from empty.
2. One queue for each table, and every move names its turn.
3. Every turn has a deadline. A returning player gets one whole view.
4. A bot plays an empty seat, and sees only that seat's view.
5. The lobby suggests a table, and the table decides who sits.
6. Each table lives whole on one server, and a move is saved before anyone sees it.
7. A lease shows that a server is gone, and the version stops the old one.
8. Every table has an end time, and a sweeper finishes what dead servers left.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Shuffle so nobody can work out the deck {#fair-shuffle}

A program's shuffle starts from a number called a seed, and the same seed gives the same deck. Common shuffles start from a 32-bit number. That makes only {{seed_decks}}, far fewer than the ways to order a deck.

Vik knows how the shuffle works. He tries every seed on his own computer, and keeps the decks that would deal him his own five cards, in that order.

{{figure: decks-left}}

About {{decks_left}} fit. The first card turned over on the pile usually leaves just one: the real deck. Now he knows every hand, and every card to come, though our server never sent him any of it.

So shuffle with a **secure random source**, the part of the operating system that makes numbers nobody can guess. Take enough of it to reach any order. And never write the deck to a log.

### Smaller ways a card gets out {#small-leaks}

A view for each seat closes the front door. These are the side doors.

- **Refusals.** "You don't hold that card, Ben does" tells Vik too much. Every refusal says the same thing: not allowed, and here's your view.
- **Card ids.** If a hidden card carries an id that stays the same, players can follow it from the draw to the pile. Send only counts.
- **Timing.** A bot that answers faster when it can't play tells the table what it holds. So it waits a random moment either way.
- **Our own tools.** Leave cards out of server logs while a game is on. Show support staff a player's view, not the table.

One automatic test watches the front door. It plays thousands of random games, and checks that no message holds a card its seat may not see.

Views can't stop two players on a phone call. It helps to seat strangers at random, and to look for pairs who often meet and win together.

### When the table store can't save {#store-pause}

Sometimes a save gets no answer. After {{save_wait_s}} the server stops waiting. But the save may have landed, so it can't assume either way.

It sends the same save again, with the same condition on the version. If the store accepts it, the first one never landed. If the store refuses, the server reads the row. Either it finds its own save, and carries on, or it finds another server's name, and drops the table.

If saves keep failing, the table pauses. No move is shown, the phones say "paused", and the turn's deadline moves back by as long as that lasts.

Each group has three copies, and works while two of them are up. Losing a whole group pauses the tables in it. The notes of some players are in it too, so they can't join a new table until it's back.

The servers' leases must not be in that group. If they were, some servers couldn't renew, and we'd move their healthy tables for nothing. So the leases have a small group of their own, with five copies, which works while three are up.

If even that group is down, no server can renew. But they can still save, so they keep their connections, and the version still guards every table. The lobby can't read the leases, so it judges nobody. If a server really dies then, its tables wait.

If the whole store is down, every server looks cut off. They close their connections, and phones try again at growing random intervals.

When the leases are back, every lease looks expired, though no server has died. So the lobby waits one full lease before it judges any. The servers renew, and carry on with the tables they still hold.

### Update a server in the middle of a game {#update-server}

We want to put new code on Server A. If we just stopped it, step 10 would bring its tables back, but {{server_players}} would stare at "reconnecting".

Instead, the lobby stops sending it new tables, and it lets its games finish. That's **draining**. After a while, the games still going are handed over, between two moves.

{{figure: hand-over}}

A makes its last save, and gives the table to C. C claims it with the write from step 10, and there's no lease to wait out. A then tells the phones to ask the lobby again, each after a short random delay. The players see a blink.

New code must be able to read tables saved by the old code, since a table can move either way during an update.

### Let people watch a table {#watchers}

A watcher gets one more kind of view: the pile, the counts, and whose turn it is. It holds no hand at all, since a friend of Vik's can watch too.

This view is the same for every watcher, so it's built once. For a popular table, a few other servers pass it on, and a crowd costs the table almost nothing.

Fans will ask to see the hands. A delay of a few turns isn't enough, because a card can stay in a hand for the whole game. So show the hands only once the game is over.

### Put gateways in front {#gateways}

So far, phones connect straight to table servers. The other way is a **gateway**: a server that only holds connections and passes messages on. A phone talks to any gateway, which finds the table's server in the store.

Table servers can then restart without dropping a phone, and they aren't open to the internet. The price is one more hop, and more machines to run. Views must still be built on the table server, so a gateway never holds a whole table.

Gateways also help when players are on two continents. Each phone connects to one nearby, and the table sits where most of its players are. In a game with turns, a longer trip for one of them barely shows.

### A game that won't end {#never-ends}

The deck runs out. The top card of the pile stays, and the cards under it are shuffled into a new deck, with the same secure random source.

What if every other card is in somebody's hand? Then there's nothing to shuffle, and a player who can't match passes. If everyone passes in a row, nothing will ever change, so the game ends and the fewest cards win.

A game could still go round for very long. So we allow {{turn_cap}}, and then the fewest cards win. Even if every turn ran out of time, that's {{longest_h}}.

One more case is our own bug: a table whose data breaks every server that runs it. After it has gone silent on three, we close it with no winner, keep a copy, and send ourselves an alert.

### Settle an argument about a game {#move-history}

A player writes in: "I never played that card". The store holds only the latest table, so it can't answer.

To answer, save each move in the same write as the table: the turn, the seat, the action, and whether a player, the timer or a bot made it. When a game ends, copy its moves and its shuffled decks to cheap file storage. With those, we can replay the game exactly.

That file holds every hand. So decide who may read it, never while the game is on, and delete it after a few weeks.
