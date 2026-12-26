## The question {#question}

A team shares one large canvas during a meeting. They draw, type, colour and move things on it, all at the same moment. Everyone sees the others' hands move, and everyone must end up with the same picture. Design the system behind it.

We'll follow one sticky note. Nia and Omar plan a launch on a board called Launch plan, and the note says "Ship Friday". Places on the board are one number here: how far across the note is.

Here's a problem to keep in mind. Omar's train goes into a tunnel, and for ten minutes he works with no signal. He draws an arrow, turns the note blue and moves it to 900. Meanwhile Nia, at her desk, moves the same note to 300.

{{figure: question}}

When Omar comes out of the tunnel, where is the note? And what is left of his other work? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people share one board at once? | Usually about five. A large workshop has {{busy_people}} on one board. Across all boards, {{peak_people}} at peak. |
| How soon must others see a stroke? | While it's being drawn, not after. Within about {{target_ms}} of the pen moving. Your own pen never waits. |
| If two people change the same shape at once, what should happen? | Neither is blocked. If they changed different things about it, keep both. If they changed the same thing, one wins, and everyone sees the same one. |
| Can people keep working while disconnected? | Yes, for minutes or hours. When they return, their work joins the board by itself. |
| How large does a board get? | Most have a couple of thousand objects. The largest have {{big_objects}}. |
| Do we also build sign-in and sharing? | No. Assume a service that knows who may open which board. |

So people draw, type, move, colour and delete objects on one board, together. Someone who drops off comes back with what they missed, and keeps what they did.

We make two promises. A change the server has confirmed survives any one machine failing. And the first screen of the largest board shows within {{open_target_s}}.

We're not building comments, voting or timers, or a way to browse old versions. Photos are uploaded to file storage, and the board keeps a link.

## The numbers that matter {#numbers}

Four sizes decide the design. They're assumptions, so ask for real ones.

- **{{busy_people}} on one board.** One move must reach all of them, which decides how moves are sent.
- **{{target_ms}} to reach another screen.** That's how long we may gather moves before sending them.
- **{{peak_people}} at peak.** Boards must be shared out over many servers.
- **{{big_objects}} on the largest board.** A browser can't wait for all of them before it shows something.

{{all-numbers}}

## Step 1: Show a change on every screen {#share-changes}

Nia moves the note "Ship Friday" to 100. Omar has the same board open, and he must see it move.

> Think first: Nia moves one note on a board with thousands of objects. What should her browser send?

A board isn't a picture or one long text. It's a pile of small objects: notes, shapes, strokes. Each object has an id and a few properties, such as its place, its colour and its text.

Every browser keeps its own copy of the pile. One server keeps a copy too, in memory.

| Option | Verdict |
|---|---|
| Each browser saves the whole board, and the others load it again | Breaks: of two saves in the same second, the later erases the other person's changes |
| Each browser asks for changes every second | Breaks: a change can wait a full second, against {{target_ms}} |
| Send only the note that changed, over a live connection | Our pick |

Nia's own screen moves the note at once. Then her browser sends that one note as it now is, and nothing else, as {{fig:small-change}} shows.

{{figure: small-change}}

The server replaces its copy of the note and passes the note to every other browser. It can do that at any moment, because each browser holds a **WebSocket** to it: one connection that stays open, so either side can send without being asked.

Every few seconds the server also saves the whole board as a file in object storage: cheap storage for files, such as S3.

The cost is one open connection for each person, all the time. And so far we send only finished things, while a stroke takes seconds to draw.

## Step 2: Show a stroke while it is drawn {#show-previews}

Nia takes three seconds to draw an arrow to the note. If her browser sends it when she lifts the pen, Omar sees nothing for three seconds. Then a whole arrow jumps in.

{{figure: stroke-time@at-pen-up}}

> Think first: Nia's arrow takes three seconds to draw. What does her browser send during those three seconds, and what does the server keep?

It could send every new point, and the server could save them all. But that's dozens of saved changes a second from each hand, for places nobody will ever ask for.

So we split what we send in two:

- A **preview** goes out while the pen is down. It holds the newest points. The server passes it on and forgets it.
- An **edit** goes out once, when the pen lifts. It holds the finished arrow, and the server keeps it.

{{figure: stroke-time@as-drawn}}

A preview is an **ephemeral message**: one that's passed on to whoever is there, and never kept.

A drag works the same way: previews while the note moves, and one edit when it's dropped. A cursor is a preview that never becomes an edit.

The arrow is a new object, so it needs an id. Nia's browser picks a long random one, and nobody has to wait for the server to name it.

A lost preview does no harm. The next one replaces it, or the finished edit does. While the pen is down, her browser repeats the last one every second, even if her hand is still.

If Nia's laptop dies while she drags, no edit ever comes. After a few seconds of silence the other screens drop the preview, and the note goes back to where it was last kept.

The cost is two kinds of message, and a swap on every screen when the finished edit arrives. And a hand makes a lot of previews, all of which go to everybody.

## Step 3: Send one batch, not every move {#batch-moves}

In the workshop, {{movers}} move something at once, and each hand makes {{pointer_rate}}. Each move goes to all {{busy_people}} on the board.

Multiply the three, and that's {{raw_sends}}. One server sends about {{server_sends}}.

This is **fan-out**: how many messages one message turns into on its way to everyone who needs it.

{{figure: move-load@gap}}

> Think first: A workshop of {{busy_people}} has {{movers}} moving at once, and one server can't pass every move to everyone. What can we leave out?

Most of the moves. Only the newest place of a cursor or a dragged note matters.

| Option | Verdict |
|---|---|
| Each browser sends fewer moves, one every {{batch_ms}} | Breaks: each is still passed on alone, to everyone, and that's {{slower_sends}} |
| Send a move only to people looking at that part of the board | Works at a cost: it helps when people spread out, but in a workshop everyone looks at the same corner |
| One batch to each person every {{batch_ms}} | Our pick |

The server gathers moves for {{batch_ms}}. It keeps the newest place of each cursor and note, and all the new points of each stroke. Then it sends each person one batch.

{{figure: one-batch}}

The number of messages now depends on how many people are on the board, not on how much they move. It falls to {{batched_sends}}.

{{figure: move-load@batched}}

A batch does grow with the people moving. But a new place is only about {{move_bytes}}, so {{movers}} moving make a batch of about {{batch_bytes}}.

Browsers gather their own moves for {{batch_ms}} too, so the server receives fewer. Each screen glides a cursor from place to place, so it looks smooth.

Is it still quick enough? Follow one point on a slow connection.

Nia's browser gathers, and sends it to the server. The server gathers, and sends it to Omar, whose screen draws it. All five parts come to {{stroke_delay}}, inside the {{target_ms}} we promised.

{{figure: delay-budget}}

Gathering for twice as long would make it {{slow_batch_delay}}, and break the promise.

If one browser on a slow link can't keep up, the server skips its old previews and sends only the newest. It never skips an edit.

Previews now flow well. But the edits behind them can still collide.

## Step 4: Keep both changes to one note {#split-properties}

Nia drags the note from 100 to 400. At the same moment, Omar turns it red. Each browser sends the whole note, as in step 1. Nia's says "400, yellow", and Omar's says "100, red".

Omar's reaches the server last. The note turns red and jumps back to 100.

{{figure: note-record@whole}}

> Think first: Nia drags a note while Omar changes its colour. How can both changes survive?

The two changes don't clash. Sending the whole note made them clash, because Omar's message also carried an old place he never touched.

| Option | Verdict |
|---|---|
| Lock the note while someone holds it | Works at a cost: Omar can't even colour a note that Nia is dragging, and a sleeping laptop's lock must time out |
| The last whole note wins | Breaks: Nia's drag is lost to a change of colour |
| Combine property by property | Our pick |

So from now on, an edit names one property and its new value. Nia sends "place 400", and Omar sends "red". The note ends at 400 and red.

{{figure: note-record@by-property}}

For each property, **last write wins**: of two values for one thing, the later one is kept.

Some things only make sense together, and those stay one property. A real place is a pair: across and down. As two properties, two drags could mix, and the note would land where nobody put it.

The cost is that everyone now keeps track of each property, not only each note. And "the later one" isn't a rule yet. If both of them drag the note, which drag is later?

## Step 5: Pick the same winner on every screen {#stamp-edits}

The note is at 400, and both of them grab it. Nia drops it at 200, and Omar at 700.

Each screen shows its own drop first, then the other's as it arrives. So Nia's screen ends at 700 and Omar's at 200, and nothing will ever fix that.

{{figure: two-drops@as-sent}}

> Think first: Nia and Omar drop the same note in two places at the same moment. How do all screens pick the same place?

Every screen needs the same answer to "which is last?", whatever order the edits arrive in.

| Option | Verdict |
|---|---|
| The time on each laptop | Breaks: if Nia's clock is three minutes fast, any note she moves snaps back from everyone else for three minutes |
| Whatever reached the server last | Works at a cost: the server could decide, but a move made offline then wins just by arriving late, unless each edit also says what its maker had seen |
| A counter that rises with every edit seen | Our pick |

So each edit carries a stamp. A browser keeps a counter, which is always the highest stamp it has seen. A new edit takes the next number, plus the name of the person's session to break ties. No two sessions share a name, so every screen breaks a tie the same way.

A counter like this is a **Lamport clock**. Each property remembers the stamp of its value, and takes a new value only if the new stamp is higher. The server follows the same rule.

Here are the two drops again. Both people have seen stamp 41.

1. Nia's drop at 200 is stamped "42 Nia". Omar's at 700 is "42 Omar".
2. The numbers tie. Omar comes after Nia in the alphabet, so his stamp is the higher one.
3. Nia's screen gets 700 with a higher stamp, and takes it.
4. Omar's screen gets 200 with a lower stamp, and ignores it.

{{figure: two-drops@stamped}}

Both screens now say 700. If Nia drags the note back, she has seen 42, so her drop is 43. It wins everywhere.

What does a stamp buy? An edit always beats what its maker had seen. And its number never changes, so arriving late, or twice, wins it nothing.

It doesn't tell us which edit came first in time. When two edits were made without seeing each other, either may win, as long as every screen picks the same one.

The cost falls on Nia, who sees her note move away. One place must win, and her drop is what's lost. Every property also carries a stamp.

That settles two values. What if one of the changes is a delete?

## Step 6: Delete a note someone is changing {#hide-deleted}

Nia deletes the note just as Omar turns it green. Her screen has already removed it. Now it gets an edit to a note it doesn't have.

> Think first: Nia deletes the note just as Omar changes its colour. What should be left on the board, and in its data?

If her screen drops the edit, Omar's green is gone, even if Nia presses undo a moment later. If it accepts the edit, half a note appears: green, with no text and no place.

{{figure: hidden-note@removed}}

So mark the note, and don't remove it. "Deleted" becomes one more property, with a stamp of its own. Every screen hides a marked note. Underneath, its other properties still combine as before.

{{figure: hidden-note@marked}}

A marker kept in place of a deleted thing is a **tombstone**.

The delete and the green don't compete, because they're different properties. So a change of colour can't bring a deleted note back.

Then Nia presses undo. That's an edit that turns the marker off, with a new stamp. The note comes back at 700, and it's green.

{{figure: hidden-note@undone}}

The cost is that deleted notes stay in the board's data. A clean-up drops each one some weeks later, and "Clearing out deleted notes", under Go deeper, says how.

One property still loses work. The note's text is a single value, so of two people typing, one loses everything.

## Step 7: Let two people type in one note {#merge-text}

The note says "Ship Friday". Nia adds "on " before "Friday", while Omar adds " 5pm" at the end. The text has one stamp, so the higher stamp keeps its whole text, and the other person's words vanish.

{{figure: note-text@whole}}

> Think first: Two people type in the same note at the same moment. Why isn't "the higher stamp wins" good enough here?

For a place, one winner is right. For text, both people's words must stay.

Sending the position of each new letter isn't enough either. Omar's " 5pm" goes in at position 11, the end of the text he sees. On Nia's screen, 11 now falls inside "Friday".

| Option | Verdict |
|---|---|
| The last whole text wins | Breaks: one person's words vanish |
| One person types in a note at a time | Works at a cost: it's easy, and some boards do it, but the other person waits, and a sleeping laptop must lose its turn |
| Have the server shift each position past the edits it missed | Works at a cost: every pair of edit kinds needs its own rule, and a long offline queue must be shifted past all it missed |
| Give every letter an id | Our pick |

The third option is **operational transformation**, and many document editors use it. Our notes are short and our people go offline, so we take the fourth.

Treat the text as a list of letters, each with its own id: the stamp it was typed with. An edit says "put this letter after that one", by id and never by position.

{{figure: note-text@letters}}

Nia's first letter goes after the space, and each of her next letters goes after her last one. Omar's go after the "y". Neither moves the other, so every screen reads "Ship on Friday 5pm".

If both type after the same letter, the higher stamp goes first, on every screen. And a deleted letter is hidden, as a deleted note is, because a later edit may still name it.

Data that ends the same whatever order the edits arrive in is a **CRDT**, short for conflict-free replicated data type. Our stamped properties were already a simple one.

It costs space. Each letter's id takes more space than the letter, and deleted letters stay for a while. Notes are short, so the board can afford it. Both people's words survive, though the sentence they make may still read oddly.

Edits now combine in any order. But between saves, they live only in one server's memory.

## Step 8: Keep every edit through a crash {#keep-log}

Omar sees Nia's "on " appear. Then the server crashes, two seconds after its last save. It restarts from the file, and the word isn't there for anyone who opens the board.

{{figure: crash-gap@file-only}}

> Think first: The server crashes two seconds after its last save, and people have already seen newer edits. How do we keep them?

| Option | Verdict |
|---|---|
| Save the file more often | Breaks: a smaller gap still loses what Omar saw, and each save writes the whole board |
| Pass the edit on, then write it down | Breaks: a crash in between loses an edit people have seen |
| Write it to a log, then pass it on | Our pick |

A log is a list on disk that only grows at the end. Ours is copied to three machines, and an entry counts once two of them have it. So any one can fail: another still has every entry that counts, and the two left can take new ones. Each board's entries are numbered in order.

The server handles an edit in this order:

1. Add it to the log, and wait until it counts.
2. Apply it to the board in memory.
3. Confirm it to Nia, and put it in the next batch to everyone else.

A log that every change goes into before anyone acts on it is a **write-ahead log**.

The saved file stays. The log covers the gap between saves, so once a minute is now enough. The file also notes the last log number it includes.

After a crash, the server loads the file and reads only the entries after that number. Here the file includes everything up to 790, and Nia's "on " is entry 791.

{{figure: crash-gap@with-log}}

Previews skip the log. A drag is one entry, not hundreds.

An edit that was never confirmed is still in its maker's browser, which sends it again. If the log had it all along, the second copy has the same stamp and changes nothing.

If two of the log's machines are down, no entry counts. Edits wait in their makers' browsers, marked "not saved", and are sent again. Others see a stroke's preview, then lose it until the log is back.

The cost is a few milliseconds before others get an edit. The preview is already on their screens, so a drag looks no slower.

Now the server can restart. But a browser can go away too, and it won't know what it missed.

## Step 9: Bring Omar back from the tunnel {#rejoin}

This is the problem from the start. With no signal, Omar draws an arrow, turns the note blue and moves it to 900. Nia moves it to 300. Then his train comes out.

{{figure: tunnel@apart}}

> Think first: Omar comes out of the tunnel with ten minutes of edits, and Nia has changed the same note. What do his browser and the server send each other?

| Option | Verdict |
|---|---|
| Load the board again and drop his edits | Breaks: ten minutes of his work is gone |
| Replay every edit he missed | Works at a cost: on the busiest board that's {{missed_edits}}, most of them already replaced by newer ones |
| Send the current values that changed, and combine by stamp | Our pick |

Omar's browser kept two things. One is the last log number it saw, 812. The other is every edit the server hasn't confirmed, each with the stamp it was made with. They're saved on his laptop, so closing the lid loses nothing.

A log number is a **sequence number**: it goes up by one with each entry, so a reader can ask for what came after it. It isn't a stamp. The log numbers an edit when it arrives, and a browser stamps it when it's made.

To answer that, the server keeps one more thing beside each value and its stamp: the log number of its last change. Letters and delete markers have one too. So it can pick out what changed after 812.

When Omar left, he had seen stamp 60. Now the signal returns.

1. Omar's browser asks what changed after 812. The board is now at 870.
2. The server sends the current values. One of them is Nia's place, 300, stamped 118.
3. His browser sends its waiting edits: the arrow, stamped 61, the blue, 62, and his move to 900, 63.
4. Both sides combine by the usual rule. The server confirms, and passes on what's new.

{{figure: tunnel@together}}

Now go through the three, as {{fig:winners}} does. The arrow is new, so it's added. Nobody else changed the colour, so blue wins. For the place, 118 beats 63.

{{figure: winners}}

So the note is at 300 on every screen, and it's blue, with his arrow. The log number says what he missed. The stamps say who wins.

It would be wrong to give his edits new stamps as they arrive. His old move to 900 would then beat Nia's, which he never saw.

The same path helps a browser on a very slow link. If too many edits pile up for it, the server closes the connection, and the browser joins again.

Omar's move did lose, so his browser shows him which notes someone else has moved. And a stamp counts edits, not minutes. On a quiet board, his many edits could have beaten Nia's one, even if hers came later.

All of this works for the boards that fit on one server.

## Step 10: Give each board one server {#share-out-boards}

At peak, {{peak_people}} are on boards. Each of them may get a batch every {{batch_ms}}. A server that sends those, and keeps some room to spare, has room for {{server_people}}.

> Think first: {{peak_people}} are on boards, and one server has room for {{server_people}}. How do we share out the work?

Two boards never need each other. So split by board.

| Option | Verdict |
|---|---|
| Any server takes anyone, and servers pass changes to each other | Works at a cost: five people on a board can be on five servers, so nearly every move makes an extra trip |
| Split one board over several servers | Works at a cost: servers must swap every move for that board, and the busiest one needs only {{busy_share}} of a server |
| One server for each board, found through a directory | Our pick |

Everyone on a board connects to the same board server. A small directory remembers which server has which board. To open a board, a browser asks the board service. That service checks that the person may open it, and answers with the server's address. If no server has the board yet, the directory picks one with room.

Splitting work across machines by a key is **sharding**, and here the key is the board. We need {{board_servers}}.

{{figure: board-homes@shared-out}}

The log is split by board too. If each person makes one kept edit every {{edit_every_s}}, that's {{log_entries}}. We spread them over {{log_groups}}, each three machines.

Now a server dies. Each server holds its boards on a **lease**: a hold that runs out unless its holder keeps renewing it. After {{lease_s}} without a renewal, the directory gives its boards to other servers.

Each new server loads the board's file, then the log after it. The browsers find the new address, and rejoin just as Omar did.

{{figure: board-homes@server-dies}}

The old server may only have paused, and wake up still thinking it has the board. So its late writes are refused, both to the log and to the files. "A board server dies, or only pauses", under Go deeper, shows how.

The cost is a gap of up to about {{takeover_s}}: the lease, the loading and a short random wait. People keep drawing, but they don't see each other until their browsers rejoin.

The largest board still takes far too long to open.

## Step 11: Open a large board quickly {#open-by-view}

The largest board has {{big_objects}}, which come to {{big_board_bytes}}. On an ordinary connection, that takes {{full_open_s}} to download. We promised a first screen within {{open_target_s}}.

{{figure: open-time@whole}}

> Think first: The largest board takes {{full_open_s}} to download. What does Omar need before he can start?

Only the corner he's looking at.

| Option | Verdict |
|---|---|
| Send the whole board, squeezed smaller | Breaks: half the size still takes {{half_open_s}}. It would have to be more than {{shrink_needed}} smaller, and the browser would still have to draw it all |
| Send the first few thousand objects made | Breaks: the oldest objects may be nowhere near the corner he opened |
| Send the tiles in view, then the ones around them | Our pick |

Cut the board into squares called tiles. An object that crosses an edge is in every tile it touches. Finding things by where they are is the job of a **spatial index**, and tiles are a simple one.

{{figure: board-tiles@in-view}}

The saved file from step 8 becomes many. Each save writes every tile that changed as a new file. Then it writes one list, which names the file of every tile, and the last log number they all include. The new list replaces the old one in one step, so the tiles in a list always agree.

Now Omar opens the board.

1. His browser reads the list, and fetches the tiles under his view. That's about {{view_objects}}, and {{view_open_s}} to download.
2. It draws them. With the trips to set everything up, that's about {{view_ready_s}} after he clicked.
3. It asks the board server what changed in those tiles after the list's number.
4. The server sends the current values, and from then on it includes those tiles in his batches.
5. The tiles around his view follow as he moves.

{{figure: open-time@view}}

Asking what changed is step 9 again. Opening a board is coming back to it from a long way away.

Two details keep the picture right. Say a note moved from a tile Omar has to one he doesn't, just after the save. That counts as a change to both tiles, so his browser takes the note away. Otherwise it would stay at its old place. So each tile keeps a record of what left it, with the log number.

The other is a note that comes in from a tile he hasn't loaded. "Place 300" alone would give him half a note, as in step 6. So the server, which knows which tiles each browser has, sends that note whole.

A restarted server uses the same files. It loads every tile the list names, then the log after the list's number.

The cost shows when someone moves fast across a board: tiles are empty for a moment. And zoomed all the way out, every tile is in view. "Zoomed all the way out", under Go deeper, handles that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one stroke, from Nia's pen to Omar's screen.

{{figure: flow-stroke}}

The second is Omar opening a large board.

{{figure: flow-open}}

Here's what each part keeps. Everything a board server holds, except previews, can be built again from the log and the files.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two people changing one shape, and on coming back after a dropped connection. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: people on a board, how soon, what happens to clashes, working offline |
| 10 | Steps 1 to 3: send what changed, previews and edits, one batch each |
| 13 | Steps 4 to 7: properties, stamps, deletes, text |
| 9 | Steps 8 and 9: the log, and coming back from the tunnel |
| 8 | Steps 10 and 11: one server for each board, and tiles |

Bring one small example, such as two people and one note, and use it for every clash.

Say early that one server handles each board. Then say why you still stamp edits: people work offline, and the stamp remembers what they had seen.

Expect a push on one of these.

- You have a server. Why not let it order everything?
- Why not shift positions, as document editors do?
- One person undoes. Whose change goes away?
- A server pauses, then wakes up. What can it still break?
- What if a whole company watches one board?

The first two are answered in steps 5 and 7, and the others under Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one note, and fixed each thing that went wrong.

1. A stroke: previews while it's drawn, one edit when it's done.
2. A busy workshop: one batch to each person, not every move.
3. Two people, one note: an edit names one property, and the higher stamp wins.
4. A delete hides the note, and every letter of its text has an id.
5. A crash: the log first, then everyone else.
6. A tunnel: ask what changed after a number, and send what's waiting.
7. Millions of people: one server for each board.
8. A huge board: load the tiles in view.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Which note is on top? {#on-top}

Notes overlap, so they need an order from back to front. Number them 1, 2, 3, and slipping one in between means changing the number of every note above it.

Give each object an order key instead, a short text that sorts like a word. To slip a note between keys "b" and "c", give it "bm", as in {{fig:order-keys}}. A key like this, which always leaves room for another, is a **fractional index**. It's one property with one stamp, so it combines like any other.

{{figure: order-keys}}

If two people pick the same key, the notes' ids break the tie, the same way on every screen. Keys grow longer when many notes go into one gap, so now and then the server hands out fresh, short keys.

### Undo your own change, not the last one {#undo-yours}

When Nia presses undo, she means her own last change, even if Omar has made ten since. So each browser keeps a list of its own edits, with the old value of each.

An undo is a new edit, which sends the old value with a new stamp. But her browser first checks that the property still holds her stamp.

{{figure: undo-own}}

In the second row of {{fig:undo-own}}, Omar has moved the note since. So her browser leaves the note alone, and says that someone else has changed it. If his move is still on its way to her, her undo is made without seeing it. Then stamps decide, as for any two edits.

### Moving three hundred objects at once {#many-at-once}

Nia selects three hundred objects and drags them. Her browser sends the selection once, and then only how far it has moved, not three hundred new places. Each screen shifts the objects itself.

Every later preview depends on that selection. So the server never skips it, even for a slow browser. It keeps the selection until the drop, and sends it to anyone who joins halfway.

The drop is one edit that holds every object's new place. It's one log entry, applied whole, so nobody sees half of the group moved. Its places still combine one by one, each by its stamp.

An arrow tied to a note stores the note's id, not a place. When the note moves, every screen redraws the arrow, with no edit at all.

### A browser that sends a huge stamp {#false-stamps}

One broken or hostile browser could stamp an edit with a billion. With the largest number there is, nobody could ever change that property again.

The server can catch it. Nobody sees an edit before the server has stored it, so the server knows every stamp that anyone has seen. Each browser also sends its own edits in the order it made them. So an honest stamp is at most one above the highest the server knows.

The highest stamp may have been on a note that's since been cleaned out. So each save writes the board's highest stamp in the list of files, and a restarted server still knows it.

The server refuses anything higher. Omar's edits from the tunnel pass easily: they were 61 to 63, and the board was already at 118.

### A board server dies, or only pauses {#server-dies}

A server can stop for longer than its lease, then carry on as if nothing had happened. By then its boards have new servers. If both could write to the log, an edit might be confirmed to one person and never reach the others.

The log's numbers prevent it. Every write names the number it expects, and the log checks that the number is next and adds the entry in one step.

A new server starts by writing a takeover entry. If the last entry was 900, the takeover is 901.

{{figure: takeover}}

When the old server wakes, it also tries to write 901, and is refused. It drops the board and closes its connections. The edit it tried to write is still in its maker's browser, which sends it to the new server.

If the old server gets 901 in first, it's an ordinary entry. The new server reads it, and takes over with 902.

Saved files need the same care. The log drops entries once the files include them. If the old server then put back an older list, those edits would be gone.

So a list also names the takeover entry of the server that wrote it. A save replaces the list only if it's still the one this server last read or wrote, checked and replaced in one step. If it isn't, the server looks at the takeover number:

- If it's higher than its own, the server has been replaced. It drops the board.
- If it's lower, the old server saved late. The new one reads that list, and saves again over it.

The tile files themselves can't clash, because every save gives them new names. If the file storage can't check and replace in one step, the directory can hold the list's name and do it.

Each browser waits a random time before it rejoins, up to {{rejoin_wait_s}}, so they don't all arrive together. The directory is kept on three machines, as the log is.

### Clearing out deleted notes {#old-markers}

Deleted notes and letters can't stay forever. Thirty days after a delete, the server drops them when it next saves the tile. It drops old records of what left the tile, too.

The server remembers the log number of its last clean-up. A browser that comes back with an older number may still hold notes we've dropped, so it loads a fresh board, as in step 11.

Its waiting edits still combine by their stamps. If a note is gone, or a letter that the new text should follow, the browser offers the person's version as a new copy.

### Thousands of people on one board {#thousands-watching}

A company meeting may put far more people on a board than any workshop. At one batch every {{batch_ms}} to each person, {{full_server_people}} use up a whole server.

Most of them only watch. So put relays in between: servers that receive one copy of a batch and pass it on to many people.

{{figure: relays}}

The board server still orders and stores everything, but now it sends each batch only to the relays. People who only watch can get a batch twice a second, so they see things a little later. And nobody can follow thousands of cursors, so a screen shows only the ones near its own view.

### Zoomed all the way out {#zoomed-out}

Zoomed out, every tile is in view, and Omar would be back to downloading them all. But each note is then a few dots wide, and nobody can read or edit it.

So when the server saves a tile, a worker also draws a small picture of it. Four of those are joined into one for the next level out, and so on. The browser loads pictures for its zoom level, and the real objects only once they're large enough to edit.

{{figure: zoom-levels}}

A picture can be a minute old, so the browser draws the edits it receives on top. A few objects, such as a frame around everything, would be in hundreds of tiles. They go in a short list of their own, which every browser loads. And a very crowded tile is cut into four smaller ones.
