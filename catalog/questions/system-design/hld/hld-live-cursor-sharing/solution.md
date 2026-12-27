## The question {#question}

Several people have the same page open, and each sees the others' pointers move. Design the part that carries a pointer from one screen to all the others.

{{figure: launch-plan}}

Asha points at the "Sign up" button so that Ben and Dev look at it. Ben is reading the budget. Dev's pointer rests by the timeline, and hasn't moved for minutes.

Nothing needs saving for later. But a person who opens the page late must still see where everyone is.

{{figure: question}}

Here's one thing to keep in mind. When Asha's mouse moves again, how much is her last position still worth? The whole design turns on the answer.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we also carry the edits to the document? | No. Another system saves and shares those. We only show where people are pointing. |
| Must every position arrive? | No. People need to see where a pointer is now. Skip as many old positions as you like. |
| How quickly should a move show up? | Within {{delay_goal}}, for people in the same part of the world. |
| How many people, and how crowded is a room? | {{rooms}} open at once. Most hold about four people. {{full_rooms}} are full, with {{full_room}} each. |
| If a laptop goes to sleep, how long may its pointer stay? | {{gone_after}} is fine. |
| May pointers freeze when a server fails? | Yes, for some seconds. The document itself must not depend on us. |

A **room** is everyone who has one document open. We're building three things for it:

- pointers that move on every screen in the room;
- a full picture for someone who joins late;
- a way to remove the pointer of anyone who leaves or vanishes.

One person's bad connection must never slow the others.

We're not building editing, comments or chat, or a history of where pointers went. An audience of thousands in one room is for Go deeper.

## The numbers that matter {#numbers}

Three numbers decide this design.

- One full room makes {{raw_room}}, if every move is passed on. That's why we can't simply pass every move on.
- One server takes about {{server_takes}}, in and out together. That's our assumption for small messages, and we measure every load against it.
- A move has {{delay_goal}} to reach another screen. That's how long we may hold a position back in order to send fewer messages.

{{all-numbers}}

## Step 1: Show Asha's pointer on Ben's screen {#one-server}

Asha moves her mouse to the button. Ben, on another laptop, should see her pointer move there.

> Think first: Asha moves her mouse. What's the simplest way to make her pointer move on Ben's screen?

Her browser has to tell a server, and the server has to tell Ben's browser. The second half is the hard one. A web server normally speaks only when it's asked.

| Option | Verdict |
|---|---|
| Ben's browser asks for positions, over and over | Works at a cost: a whole request for each look, most of them with nothing new, and a move waits for the next look |
| Save each position in the document's database, and let browsers read it | Works at a cost: a disk write for a position that's out of date a moment later |
| Keep a connection open, and let the server pass moves on | Our pick |

So each browser opens a connection to one server, and keeps it open. It's a **WebSocket**: a connection that stays open, so either side can send at any time.

We call it the room server. In its memory, it keeps the list of connections in each room. When Asha's browser sends her position, the server passes it to every other connection in her room. Nothing is written to disk.

A message is tiny:

```json
{"x": 170, "y": 80}
```

The server knows which connection it came from, so it adds whose pointer it is.

The cost is an open connection for every person, even one who is only reading. A quiet connection costs a server only a little memory, so one server holds tens of thousands. That isn't our problem yet.

Two people are easy. But a mouse reports many positions a second, and a room can hold fifty people.

## Step 2: Keep up with a fast mouse {#send-less}

A moving mouse reports {{mouse_rate}}. In a full room, each report comes in to the server once, and goes out to the 49 others. So it costs 50 messages.

Multiply it out: {{full_room}}, each making {{mouse_rate}}, at 50 messages for each one. That's {{raw_room}}, and one server takes about {{server_takes}}. A single room is already too much.

{{figure: room-sends@every-report}}

> Think first: One full room makes {{raw_room}}, and a server takes about {{server_takes}}. Which messages can we do without?

Most of the positions. Each one is worthless as soon as the next one exists.

So Asha's browser remembers only her newest position, and sends it at most {{send_rate}}. The positions in between are thrown away. Doing something at most so many times a second is called **throttling**.

It has to happen in the browser. If the server dropped the extra positions, every one of them would still cross the network first.

One detail is easy to get wrong. {{fig:mouse-stops}} shows Asha's mouse on its way to the button.

{{figure: mouse-stops}}

The mouse reports 100, 110, 120 and so on, and stops at 170. Her browser sends 100, 130 and 160, one every {{send_gap}}.

Suppose it sends only when a new move comes in. The mouse has stopped, so no move comes, and 170 is never sent. Ben sees her pointing just left of the button.

So when the {{send_gap}} are up, the browser checks for a position it hasn't sent yet, and sends it. The resting place is the one that matters most.

Why {{send_rate}}? A position now waits up to {{send_gap}} in the browser. Sending three times as often would cut that to a third, for three times the messages. Sending a quarter as often would make it wait {{delay_goal}}, which is all the time we have.

A full room now fits on a server, as {{fig:room-sends}} shows. But it still takes half of one, and each person who joins adds messages for everybody.

{{figure: room-sends@less-often}}

## Step 3: Fill the room {#one-frame}

A full room still makes {{slow_room}}. Two such rooms fill a server, and we expect {{full_rooms}} that full.

The trouble is the shape of the sum. Every person's moves go to every other person. So twice the people means four times the messages.

> Think first: Every person's moves go to every other person. How can the server send far fewer messages without dropping anyone's pointer?

| Option | Verdict |
|---|---|
| Send half as often | Works at a cost: pointers lag more, and a room half as big again wipes out the gain |
| Let the browsers send to each other directly | Works at a cost: every laptop uploads its own moves to everyone else, over home Wi-Fi |
| One message for the whole room | Our pick |

Stop passing moves on one by one. The server keeps a small table for each room, in memory. Each row says whose it is, and their newest position. A new position overwrites the old one.

There's a row for each open tab, because one person may have the page open twice.

{{send_rate}}, the server packs the rows that changed into one message, and sends the same message to everyone. We call that a frame. Each browser skips its own row. If nothing changed, nothing is sent.

{{figure: one-round}}

In {{fig:one-round}}, three people have all moved. Passed on one by one, that's three moves to two people each, so the server sends 6 messages. With frames it sends 3, one for each person.

With three people it hardly matters. In a full room, {{slow_room}} become {{frame_room}}.

{{figure: room-sends@one-frame}}

Keeping only the newest of several updates is called **coalescing**. It works here because of the fact we started from: an old position is worth nothing. It would be wrong for chat, where every message counts.

It has two costs. A position waits up to another {{send_gap}} for the next frame.

And the bytes don't shrink the way the messages do, because a frame holds a row for everyone who moved. So we keep the row small: {{row_bytes}}, packed as plain numbers instead of the text we wrote in step 1. It holds a short id and the position. Each person's name is sent only once, when they join.

In a full room, that makes a frame of {{frame_bytes}}. It crosses the network in one piece, a single packet. A far bigger room would feel it.

The server is fine now. But Ben's screen gets a new position only every {{send_gap}}, and in between, the pointer stands still.

## Step 4: Make the pointer move smoothly {#smooth-move}

Asha's pointer reaches Ben at 130, then at 160. His screen redraws several times in between, and each time the pointer hasn't moved. So he sees it hop.

> Think first: Ben's browser learns a new place for Asha's pointer every {{send_gap}}. How do we make it look like one smooth move?

| Option | Verdict |
|---|---|
| Send more often | Works at a cost: three times the messages, for points the browser can fill in closely enough |
| Guess where the pointer is heading | Works at a cost: no added wait, but it overshoots when she stops, then snaps back |
| Slide between the last two places | Our pick |

Let Ben's browser fill the gap. When 160 arrives, the browser slides the pointer from 130 to 160, and draws 140 and 150 on the way. The slide lasts as long as the usual gap between frames, which is {{send_gap}}.

Working out the points between two known ones is called **interpolation**. It costs no messages at all.

{{figure: slide}}

If the next frame is late, the pointer waits at the last place we know. It never guesses. People stop their pointer in order to point, and a guess is at its worst exactly then.

But the slide adds a wait. When 160 arrives, the pointer only sets off from 130, and gets there {{send_gap}} later. So let's add up the whole path, with the longest wait at each stop.

{{figure: delay}}

1. Asha's browser holds the position for up to {{send_gap}}.
2. It travels to the server, which takes {{one_way}} on a slow trip inside one region, a part of the world with its own servers.
3. The server holds it for the next frame, up to {{send_gap}} again.
4. The frame travels to Ben: another {{one_way}}.
5. The slide takes {{send_gap}} to finish.

That's {{delay_total}}, inside our {{delay_goal}}. The {{delay_left}} left over is for what the sum leaves out: the server's own work, and one redraw of Ben's screen.

So the budget is spent, and there's no room for another wait.

That's why we live with one small flaw. Asha's browser and the server each keep their own time, so now and then a frame just misses her newest position. Ben sees her pointer stall for a moment, then catch up. Holding a few frames back in his browser would hide that, but it's one more wait.

With these waits, people on different continents miss the target. "One person in Sydney, one in London", under Go deeper, says by how much.

Everyone who was here from the start now sees every pointer. But Chen has only just opened the page.

## Step 5: Show a late joiner where everyone is {#late-joiner}

Dev has been reading for ten minutes, his pointer resting by the timeline. Frames carry only the rows that changed. So Chen, who has just joined, would never see Dev at all.

> Think first: Chen joins late, and Dev hasn't touched his mouse for ten minutes. How does Chen see Dev's pointer?

| Option | Verdict |
|---|---|
| Wait for each person to move | Breaks: Dev is reading, so that may be never |
| Ask every browser to send its position again | Works at a cost: each arrival makes the whole room talk, and a meeting starts with everyone arriving at once |
| Keep every move, and play them back | Works at a cost: the list grows all day, and only the last entry for each person matters |
| Send the table | Our pick |

The server already holds the answer. Its table has everyone's newest position, moving or not.

So when Chen connects, the server first sends her the whole table. That's a **snapshot**: a full copy of how things stand at one moment. After it, she gets the same frames as everyone else.

{{figure: resting-pointer}}

Before any of that, Chen shows who she is. The document app, which signed her in, gives her browser a short-lived pass, a small signed note. It says that she's Chen, and that she may open this page. The server checks the pass when she connects.

Two things now happen for Chen: she's added to the room, and the table is copied for her. They must be one action, between two frames. Do them apart, and see it fail:

1. The server copies the table for Chen, with Dev at (210, 140).
2. Dev moves once, to (90, 40), and rests again. A frame goes out, but not to Chen.
3. Only now is Chen added to the room.

She has Dev in the wrong place, and no frame will correct it until he moves again. Done as one action, there's no gap for a move to fall into.

The cost is one extra message for each person who joins. It's as large as a frame in which everyone moved, plus their names.

The table also has a problem. It shows everyone who ever joined, and nothing takes out a person who has gone.

## Step 6: Remove people who vanish {#gone-quiet}

If Dev closes the page, his browser says goodbye, and the server takes out his row at once. But today he just shuts his laptop. It goes to sleep without closing the connection. To the server he still looks connected, and his pointer stays on every screen.

> Think first: Dev shuts his laptop, and no goodbye arrives. How does the server find out?

We can't go by the pointer. Someone who's reading keeps still for minutes, and is still in the room. And we can't wait for the connection to close. A sleeping laptop never closes it, and the operating system can take many minutes to give up on it.

So the server asks. Every {{ping_every}}, it sends each browser a tiny message, and the browser answers by itself. That's a **heartbeat**.

If the server hears nothing at all from Dev for {{gone_after}}, it closes his connection and removes his row. The next frame tells the room that he left.

{{figure: shut-laptop}}

Dev reading quietly still answers. Dev with his laptop shut doesn't. That's the whole difference.

Why {{gone_after}}? Three questions fit into it, with a moment left for the last answer to arrive. One answer held up on weak Wi-Fi shouldn't make a pointer blink out and back.

We send the question as an ordinary message. WebSockets have a check of their own, but the browser answers it without telling the page. Our page needs to notice when these messages stop. In step 9, that's how it learns that a server has died.

What if Dev comes back? Say he opens his laptop after five seconds, on a new connection, while the server still holds the old one. Each tab has an id of its own, and sends it when it connects. So the server gives Dev's row to the new connection.

A few seconds later, the old connection times out. The server checks whose row it is now, sees that it belongs to the new connection, and leaves it alone. Without that check, it would remove a Dev who is back.

The cost: someone who vanished stays on screen for up to {{gone_after}}. Waiting less would remove people whose Wi-Fi only stuttered.

Dev was gone. Ben is still here, on a train, and his connection is only slow.

## Step 7: Keep a slow connection up to date {#slow-viewer}

Ben's train Wi-Fi carries half the frames we make. The rest wait in line for him, in order. After one minute, Ben is watching the room as it was {{queue_behind}} ago.

{{figure: waiting-line@in-line}}

> Think first: Ben's connection carries half the frames we send. What should happen to the other half?

| Option | Verdict |
|---|---|
| Let the frames wait in line | Breaks: Ben falls further behind every second, and the line fills the memory of a server that others share |
| Slow the whole room to Ben's pace | Breaks: one bad connection would slow everybody, and we promised it wouldn't |
| Disconnect him | Works at a cost: he comes back on the same slow connection, and falls behind again |
| Stop at a few frames, then send the newest table | Our pick |

Never let frames line up. Each frame has a number. After every second frame, Ben's browser answers with the number of the newest one it has. Answering every frame would only double the answers.

So the server knows how many frames are still on their way to him. At {{unanswered_max}}, it stops sending to Ben, and saves nothing for him. When an answer comes back, it sends him the whole table as it is now, as if he had just joined.

{{figure: waiting-line@newest-only}}

His browser replaces everything it had with this snapshot. A pointer that isn't in it is dropped. That matters if Dev left during the skipped frames: otherwise his pointer would stay on Ben's screen for good.

Slowing the sender to what the receiver can take is called **backpressure**. Everybody else still gets every frame.

{{figure: behind}}

At most {{unanswered_max}} are on their way to Ben, so he's about {{capped_behind}} behind, and it doesn't grow.

A lower limit would bring him closer. But the limit must not touch a healthy connection, even one from far away.

On a connection that keeps up, {{unanswered_max}} go out in {{limit_time}}. The longest healthy trip we expect, from Sydney to London and back, takes {{far_round}}. So those answers arrive in good time.

The cost: Ben gets about half the frames. His browser stretches each slide to the gap that frames now come at, so pointers follow their real path less closely. And every browser now sends a tiny answer after every second frame.

One room now works, for everyone in it. We have thousands.

## Step 8: Run thousands of rooms at once {#many-rooms}

Take the worst moment, with everybody moving. Each person then makes {{per_person}}: positions and answers coming in, and frames going out. For {{people_online}}, that's {{all_load}}. One server takes about {{server_takes}}.

{{figure: two-servers@apart}}

> Think first: We need several servers. Asha connects to one and Ben to another. How does Ben see Asha's pointer?

The easiest answer is not to let it happen. Two rooms never need to know about each other, so give each room to exactly one server.

| Option | Verdict |
|---|---|
| Connect to any server, and pass moves between servers on a shared message bus | Works at a cost: every move makes two extra hops. And a server new to a room hasn't seen the pointers at rest, so late joiners need a shared store |
| Work out the server from the room's id, with a hash: a fixed sum that turns the id into a number, and the number picks from the list of servers | Works at a cost: nothing to look up, but while the list is changing, two people can work out different servers for one room |
| One server for each room, written in a directory: a small list of which server has which room | Our pick |

Splitting work over machines by a key is called **sharding**, and our key is the room. Each server holds its own share of the rooms, complete. Everything in the last seven steps keeps working, because a room's table and all its connections are still in one place.

{{figure: two-servers@together}}

Our room server is now room server 1, one of several. The directory writes down which server has which room. Once a second, each server tells the directory that it's alive, and how busy it is.

Chen's browser asks the directory first, then connects to the server it names. If nobody has the room open, the directory picks a server at random from the less busy half. It saves that choice only if there is none yet, in one action. So two people who arrive together get the same answer.

Why not simply the least busy server? What the directory knows can be a second old. Every room that opened in that second would land on the same server.

We need {{servers}}, each about half full at that worst moment. The spare half gives the others room to take over a lost server's rooms. No single room is a problem: a full one is {{room_share}} of a server.

The cost is one lookup for each join. And without the directory, nobody new can find a room, so it runs as three copies that agree on every change, and one can fail. A store such as etcd works this way. People who are already connected don't need it.

Each room now lives in the memory of exactly one server. That server can crash.

## Step 9: Survive a server crash {#server-dies}

Room server 1 loses power. Asha's room was only in its memory. Every pointer in the room freezes, and we saved nothing.

> Think first: The server holding Asha's room crashes, and nothing was saved. How does the room come back?

| Option | Verdict |
|---|---|
| Save every position to a database | Works at a cost: a store that takes every move in every room, to keep what the browsers already know |
| Keep a live copy of each room on a second server | Works at a cost: the room comes back sooner, for twice the work all day |
| Let the browsers fill a new table | Our pick |

We don't need a saved copy, because the people still have it. Each browser knows its own position.

A browser that has heard nothing for {{gone_after}} hides the pointers, and asks the directory again. The directory has had no sign of life from server 1 for {{dead_after}}, so it gives the room to server 2.

Fifty browsers may ask at once, and they must all get the same answer. So the directory replaces the entry only if it still names server 1, in one action. The first request changes it. The others find server 2 already there, and are sent to it.

Server 1 had about {{rooms_each}}, and they all need a new home within seconds. Here the random choice from step 8 matters again. The lost rooms spread over many servers, and each takes a few. Sent to the least busy one, they could overload it, and one crash would become two.

Each browser connects there, and sends its pass, its tab's id and its position, even if the mouse is still. The table fills up again, row by row.

{{figure: refill}}

Data like this, which the people it describes keep sending again, is called **soft state**. It needs no backup.

How long does it take? Time it from the crash.

1. A dead machine sends no goodbye. But the server's last message to a browser may already be {{ping_every}} old. So the first browsers reach {{gone_after}} of silence {{first_giveup}} after the crash.
2. By then the directory has already given up on server 1, so it doesn't send them back there.
3. The last browsers give up after {{gone_after}}. Each one waits a random moment first, up to {{reconnect_spread}}, so they don't all reach the directory at once.

So pointers are back within about {{back_by}}. The document can be edited the whole time.

If only the server's program crashes, and the machine stays up, its connections close at once, and browsers ask sooner. The directory may still name server 1 for a few seconds. A browser that gets no reply from the server it's sent to waits a second, then asks again.

The cost is that gap. And while the room fills up, a person may see three pointers, then twenty, then all of them. Someone who vanished during the crash never comes back, which is right.

## The final design {#final}

Here's the whole system. The box called "Room server" is room server 1, which holds the launch plan's room. Its room table and its silence check are drawn apart so you can see them. Every room server has its own.

{{figure: map}}

Two flows run through it. The first is one move.

{{figure: flow-move}}

The second is Chen opening the page.

{{figure: flow-join}}

Asha's position is really kept in one place, her own browser. Everything else is a copy that can be filled again, as {{fig:held-where}} shows.

{{figure: held-where}}

## In the interview {#interview}

Spend your time on the full room and on what goes wrong: people who vanish, a slow connection, a crash. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what may be lost, how fast, how crowded, what isn't ours |
| 12 | Steps 1 to 3: one server, sending less, one frame for the room |
| 6 | Step 4: smooth pointers, and the sum of the waits |
| 12 | Steps 5 to 7: late joiners, people who vanish, slow connections |
| 10 | Steps 8 and 9: many servers, and a crash |

Say early that an old position is worth nothing. Most of your later choices follow from it, and the interviewer can see why you may drop things.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- Why not send the pointers over UDP?
- Why not a shared message bus, such as Redis?
- What if a thousand people open one page?
- Two people are on different continents. What do they see?
- Can two servers end up with the same room?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people and one server. One fact did most of the work: a position is worthless once a newer one exists.

1. A fast mouse: the browser sends only the newest position, and always the last one.
2. A full room: one table, sent as one frame for each person.
3. Hops on the screen: slide between the last two places.
4. A late joiner: send the whole table, then frames.
5. A shut laptop: ask every few seconds, and stop waiting after {{gone_after}}.
6. A slow connection: stop at a few unanswered frames, then send the newest table.
7. Thousands of rooms: one server for each, written in a directory.
8. A crash: the browsers fill a new table.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Point at the same thing on every screen {#same-spot}

Ben has zoomed in, and scrolled down a little. If Asha's browser sent its place on her screen, Ben would see her pointing at something else.

So a position is measured on the page, not on the screen. Asha's browser sends (170, 80) on the page. Ben's browser works out where that is on his screen, with his own zoom and scroll.

{{figure: two-zooms}}

If the place is outside Ben's view, his browser shows a small arrow with Asha's name at the edge.

This works for a page with fixed places, like ours. In a text document, a line ends in a different place on a phone than on a laptop. So there, tie the pointer to the paragraph under it.

Tie a text caret, the blinking line where you type, to a character. A caret moves when someone types above it, so ask the editing system for its place.

### Would UDP be better? {#lost-packet}

A WebSocket runs on TCP, which delivers everything in order. If one packet is lost, TCP holds back the newer ones until the lost one has been sent again.

{{figure: held-back}}

That's **head-of-line blocking**: newer messages held back because an older one is missing. We'd gladly skip the lost frame, but TCP won't let us.

UDP doesn't wait. Browsers can send that way with a feature such as WebTransport. But then we have work to do:

- Each frame carries its number, and a browser ignores one older than it has.
- A lost frame may be the one with Asha's resting place. So each frame repeats the rows that changed in the last second.
- Joins, goodbyes and whole tables still need a connection that loses nothing.
- Some office networks block UDP, so the WebSocket has to stay as a second way in.

On a good connection, losses are rare and one costs a short freeze. So start with the WebSocket. Move when browsers often report freezes, as they may on mobile networks, which lose more packets.

### When a shared message bus is the better choice {#shared-bus}

Some systems already have servers that hold everyone's connection, chosen for other reasons. Chat works like that. Then two people in one room may sit on different servers, and a bus joins them.

The usual shape is **publish and subscribe**, often called pub/sub. Each room is a topic. Asha's server puts her moves on the topic, and every server with someone in that room gets a copy. Redis can do this.

{{figure: bus}}

Losing a message on the bus is mostly fine, because the next position replaces it. A last position isn't replaced, so each server repeats its people's positions every few seconds.

A server that has just joined the topic hasn't seen the pointers at rest. So positions also go to a shared store, where each one expires unless it's renewed.

The two extra hops take a few milliseconds inside one data center. They have to come out of the {{delay_left}} we had left. Our design has fewer parts, because it brings the people to the room.

### A thousand people in one room {#huge-room}

Frames keep the messages in hand: for {{huge_room}}, one server still copes. The bytes don't. If everyone moves, each frame holds a row for each of them. Each viewer then downloads {{huge_viewer}}, and the server sends {{big_room_bytes}}.

And nobody can follow a thousand pointers. So send each viewer only the pointers near the part of the page they're looking at, and at most {{near_max}}.

{{figure: near-view}}

That brings the server down to {{near_bytes}}. But the frame is no longer the same for everyone, so the server has to build one for each viewer. To make that cheap, it cuts the page into squares, and keeps a list of the pointers in each.

If even the connections are too many, put helper servers in front. The room server sends each helper one full copy of the room, and each helper builds the frames for its own viewers. That adds a hop.

People who only watch send no positions. In a talk with a thousand listeners, that's nearly everyone.

### One person in Sydney, one in London {#far-apart}

Take the sum from step 4, with the room on a server in London. From Asha in Sydney to Ben in London, one trip is long, and the total is {{far_delay}}.

{{figure: far-delay}}

No place for the server fixes that. The distance between them has to be crossed once, whatever we do. The pointers still move smoothly, only later.

Only our three waits can shrink. To reach {{delay_goal}}, each would have to be {{far_wait}} instead of {{send_gap}}. The mouse itself hardly reports that often. So we'd pass on nearly every move again, for more than three times the messages.

We can avoid the worse case. If Asha and Dev are both in Sydney and their room is in London, every move crosses the world twice, and takes {{far_both}}. So when a room opens, the directory picks a server in the region of the person who opens it. If most people turn out to be somewhere else, the room can move there.

If a room is often split between two regions, give it a server in each, linked to each other. Neighbours then see each other quickly, and only the far pointers are late.

### Two servers with the same room {#two-owners}

Server 1 can be cut off from the directory while its people are still connected to it. After {{dead_after}} with no sign of life, the directory calls it dead. Chen opens the page and is sent to server 2, while Asha, Ben and Dev are still on server 1.

{{figure: split-room}}

A server's claim on a room is a **lease**: it runs out unless the server keeps renewing it, and each sign of life renews it. When it runs out, the directory may name another server. It doesn't stop the old one.

For a system that saves things, two owners would be dangerous. Here nothing is saved, so nothing can be damaged. Chen doesn't see three pointers for a while, and they don't see hers.

So a server that can't reach the directory keeps serving the people it has. The other choice is worse: if the directory went down, every pointer everywhere would vanish.

To heal the split, each browser asks the directory again every {{recheck_every}}. If the answer has changed, it moves to the new server. That adds {{recheck_load}}, each a read from memory. A slightly old answer does no harm, so any of the directory's three copies can give it.

The directory itself can go down too. When it comes back, every server's last sign of life looks old. So it first waits longer than {{dead_after}}, to let the live servers report, and only then calls any of them dead. Otherwise it would split rooms that work.

A planned restart is easier. The server moves out a few rooms at a time. For each few, the directory names the new server, and the old one tells those browsers to move in the same step. Hand over every room first, and newcomers would be split from the people still waiting to be told.

### Who may join, and who sends too much {#who-may-join}

The pass from step 5 is signed by the document app, so the room server can check it without a call. It names the person, the document and when the pass runs out, a few minutes later.

The server takes the name from the pass, never from a message. Otherwise anyone could point as Asha.

Access can also be taken away while someone is connected. The browser has to bring a fresh pass before the old one runs out, and the document app refuses to give one. If a few minutes is too long, the document app tells the room server to drop the person now.

A broken or hostile browser may ignore the send limit. The server only keeps each tab's newest position, so extra messages change nothing for the others. But each one still costs work to read. If a tab keeps sending far more than {{send_rate}}, the server disconnects it.

Watch three things in production. How old positions are when browsers draw them, at the slowest one in a hundred. How often viewers are skipped. And how late frames leave each server, which is the first sign that it's too full.
