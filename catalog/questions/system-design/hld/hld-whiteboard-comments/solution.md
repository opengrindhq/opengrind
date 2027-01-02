## The question {#question}

A team plans on a shared whiteboard. They want to leave comments on it: click a spot, type a question, and let others reply. Design the system that keeps those comments.

{{figure: question}}

We'll follow one comment through its whole life. Priya, Lena and Kofi are planning a launch, and they have the same board open. Priya clicks a note that reads "Launch 5 May" and asks: "Is 5 May final?"

{{figure: board-scene}}

Noor, from Sales, isn't on the board. She's on a train, and doesn't know yet that she'll be needed.

Here's one problem to keep in mind. At one moment, Lena replies "Yes" and Kofi replies "Should we ask Sales first?". If Lena's "Yes" ends up under Kofi's question, it says something she never meant. Step 6 decides the order.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the whiteboard already do for us? | Another team runs it. It sends every move and edit to every open app. Every object has an id that never changes, and undo brings a deleted object back with the same id. |
| Who may comment? | Anyone who can open the board, even just to view it. Any of them can also resolve a question, which means closing it. |
| How many people look at one board at once? | Usually a handful. In a workshop, up to {{people_per_board}}. |
| How soon must a new comment show up for the others? | Within a second. |
| How soon must a mentioned person hear of it? | In their inbox within seconds. On their phone, a minute or two is fine. Don't nag them about what they've already read. |
| If someone replies to a resolved question, does it open again? | Yes. Nobody's reply should be hidden. |

So we're building four things:

- Pin a comment to a spot, and keep it at that spot of the object as the object moves.
- Reply to a comment, and resolve it.
- Show every comment, reply and resolve to everyone on the board, in the same order.
- Tell a person who is mentioned, wherever they are.

A comment the app shows as saved must never be lost, and neither must a mention in it.

We're not building the whiteboard itself, nor reactions, attachments and search. And we only notify people who are mentioned.

## The numbers that matter {#numbers}

Three numbers decide this design, all from our own assumptions.

- At the busiest moment, {{online_people}} have a board open. So their apps can't keep asking for news, and one server can't hold all their connections.
- Together they write {{comment_rate}}. That's about a third of what one database can save. Loading boards takes more, and Step 7 counts both.
- One board has {{people_per_board}} at most. That's small, so its comments can be saved one after another.

{{all-numbers}}

## Step 1: Save a comment on the board {#save-comment}

Priya clicks the note and asks "Is 5 May final?". Whoever opens the board next should see her question there.

> Think first: Priya clicks a spot and types a question. What's the least we must save so others find it there?

Start with one service and one database. Save where she clicked, and what she said.

A **thread** is a question pinned to a spot, with all its replies. It gets one row, with the board and the spot: x 560, y 325. Each thing said in it gets a row of its own.

```sql
INSERT INTO threads (id, board, x, y)
VALUES ('T1', 'Launch board', 560, 325);

INSERT INTO comments (thread, writer, words)
VALUES ('T1', 'Priya', 'Is 5 May final?');
```

{{figure: rows@reply}}

A reply adds a row, as {{fig:rows}} shows, and touches nobody else's. Opening a board loads its threads, and the app draws a small marker, a pin, at each spot.

| Option | Verdict |
|---|---|
| Keep comments inside the board's own file | Works at a cost: people who can only view would need to write to the file, and an older version of the board would bring back older comments |
| Keep a thread as one document, with a list of replies | Works at a cost: two people replying at once rewrite the same list |
| A row for each comment | Our pick |

For saving, one database is enough. People write {{comment_rate}}, and it takes about {{db_saves}}. We'll count the loads in Step 7.

The price is that our comments live in one system and the board's notes in another. Nothing tells the comments when a note changes. We saved a spot on the board. The note doesn't have to stay there.

## Step 2: Keep the pin on a note that moves {#follow-note}

Kofi drags the note to the other side of the board. Priya's pin stays at 560, 325. It now asks "Is 5 May final?" about empty space.

> Think first: Kofi drags the note away and then makes it bigger. What should a comment remember so that its pin stays at the same place on it?

Save what Priya pointed at, not where it was. Each object on the board has an id. So the thread keeps the note's id, and where on the note she clicked.

Priya clicked 160 across a note that's 200 wide, which is 0.8 of the way. And she clicked 25 down a note that's 100 tall, which is 0.25. We save those two fractions.

What a pin is tied to, here an object and a place on it, is called its **anchor**.

Now each app can work out the pin's place by itself. It already knows where the note is, because it's drawing it. After the drag, the note's corner is at 1000, 500:

- across: 1000 + 0.8 of 200 = 1160
- down: 500 + 0.25 of 100 = 525

{{figure: pin-follows@stretched}}

Then Kofi makes the note twice as wide and twice as tall. The same sum gives 1320, 550, the same place on the note. Had we saved the distance instead, "160 across, 25 down", the pin would now sit less than halfway across, as {{fig:pin-follows}} shows.

| Option | Verdict |
|---|---|
| Move the saved spot each time the note moves | Works at a cost: a drag is many small moves a second, each one a save for every pin on the note |
| Save the note's id and a distance from its corner | Works at a cost: it follows a move, but not a stretch |
| Save the note's id and two fractions of its size | Our pick |

So when the note moves, our service hears nothing and saves nothing. A click on empty space has no object under it, so that thread keeps a spot on the board.

Fractions suit things that stretch, such as a picture. For a note whose words wrap onto new lines, they're only close. Go deeper has a rule for other kinds of object.

And the pin now depends on an object that someone can delete.

## Step 3: Keep the thread when its note is deleted {#note-deleted}

Kofi deletes the note by mistake, and there's nothing left to pin to. Ten seconds later he presses undo.

> Think first: The note is deleted, and may come back. What should happen to the thread pinned to it?

Do nothing in the database. The thread still names the note's id, and each app looks for that id among the objects it's drawing.

If it isn't there, the app draws no pin. It lists the thread at the side of the board, under "Deleted objects". A comment whose object is gone is called an **orphaned comment**.

{{figure: delete-undo@listed}}

When Kofi presses undo, the note comes back with the same id. The app finds it, and the pin is back too.

{{figure: delete-undo@undo}}

Had we deleted the thread with the note, undo would bring back a note with no conversation. Had we left the pin in place, it would point at whatever lands there next.

To keep the list readable, a thread also saves the first few words of its note, from the day it was pinned.

This covers a race as well. If Kofi deletes the note while Priya is still typing, her comment is saved all the same, and goes straight to the list.

While a board loads, a note may still be on its way. So an app waits until all of it has loaded before it calls a note missing.

The cost: a thread whose note never returns stays listed until someone resolves it.

Now the pin is right on every screen that has loaded the comment. Lena opened the board before Priya wrote it.

## Step 4: Show a new comment to everyone {#live}

Lena has the same board open. She sees Priya's question only if she loads the board again. We promised it within a second.

> Think first: Lena already has the board open when Priya comments. How does it get to her screen within a second?

Her app could ask once a second. But if every app did, we'd get {{ask_rate}}, to carry {{comment_rate}}. Nearly every answer would be "nothing new".

{{figure: ask-or-send}}

So let the server speak first. When Lena opens the board, her app opens a **WebSocket**: a connection that stays open, so the server can send on it at any time. The service remembers which connections are on which board. After it saves Priya's comment, it sends it down each of them.

We could borrow the whiteboard's own connection, and open none. But then comments stop whenever its servers do.

Priya's own comment still goes in as an ordinary request, so her app gets a clear answer: saved, or an error.

The cost is a connection for everyone who has a board open, nearly all of them silent. A connection can also die without either side noticing. So both ends send a small "still here" every {{beat_s}}. After two missed in a row, the app opens a new one.

All of this works while everyone is connected to the same server.

## Step 5: Reach people on other servers {#many-servers}

They can't all be. {{online_people}} each hold a connection, and we plan for {{conn_per_server}} on one server. So Priya and Lena are usually on different ones.

> Think first: Priya is connected to one server and Lena to another. How does Priya's comment get to Lena?

First, split the work. Connection servers only hold connections, and an app may land on any of them. We need {{conn_servers}}. Each could hold twice what we plan for, so when one stops, the rest can take its people.

The comment service now only saves comments and loads boards. It runs as a few copies, the same program on several machines, so that one can stop.

Between the two goes **pub/sub**. It's a switchboard with channels: a message sent to a channel is passed to everyone who has joined it. Redis offers one, for example. We give each board a channel.

{{figure: one-channel}}

When Lena opens the board, her connection server joins that board's channel. The comment service sends Priya's comment to the channel once. Every server that has joined gets a copy, and passes it to its own people on that board. When the last of them leaves, the server leaves the channel.

| Option | Verdict |
|---|---|
| Send every comment to every connection server | Works at a cost: a server would cope with {{comment_rate}}, but it throws nearly all of them away |
| Put everyone on a board on the same server | Works at a cost: something must decide which server has which board, and move it when that server stops |
| A channel for each board | Our pick |

Pub/sub has a weakness. It passes a message on and forgets it, so an app that's away at that moment never gets it. Step 7 deals with that.

It has a second one too. Two messages sent by two copies of the service can arrive in either order. We'll settle the order first, because Lena and Kofi are about to reply.

## Step 6: Put replies in one order for everyone {#one-order}

Lena replies "Yes" just as Kofi replies "Should we ask Sales first?". Each app shows its own reply first. So Lena's and Kofi's screens now show different conversations.

{{figure: two-screens@by-arrival}}

On Lena's screen, her "Yes" answers the date. On Kofi's, it says yes to asking Sales.

> Think first: Lena and Kofi reply at the same moment, and each sees their own reply first. Who decides the order?

Number the changes. Each board gets a row with a counter. Here it stands at 41, which was Priya's question.

Saving a reply locks that row, which makes the next save wait. It takes the next number, writes the reply with it, and lets go. Lena's reply gets 42 and Kofi's gets 43. The two writes are one transaction: both happen, or neither does.

```sql
-- Lena's reply, in one transaction
UPDATE boards SET last = last + 1
WHERE id = 'Launch board' RETURNING last;   -- 42
INSERT INTO comments (board, thread, number, seen, writer, words)
VALUES ('Launch board', 'T1', 42, 41, 'Lena', 'Yes');
```

This is a **sequence number**: it goes up by one with each comment change on the board, and a save that fails uses none. Every app sorts a thread by it. So every screen shows the same conversation, whatever order the messages came in.

| Option | Verdict |
|---|---|
| Sort by the time on each person's computer | Breaks: a laptop that's three minutes slow puts its replies above the question they answer |
| Sort by the time a copy of the service saved it | Works at a cost: their clocks are close but not the same, so a reply can still land above the one it answers |
| The id the database gives each new row | Works at a cost: it's one order too. But all boards share it, so a board's ids have holes, and a later id can be saved before an earlier one. Step 7 would then miss replies |
| The next number from the board's own counter | Our pick |

But one order isn't always a good one. Had Kofi's reply been saved first, every screen would show Lena's "Yes" under his question. She never saw that question.

So each reply also carries `seen`, the last number its writer had in front of them. When another reply got in between, the app shows which comment this one was written under. Here's where we end up.

{{figure: two-screens@seen}}

Now the cost. Saves on one board go one at a time, and each holds the row for about {{turn_ms}}. If everyone in a workshop writes within one minute, that's {{busy_board_rate}}, and hardly anyone waits.

The bad case is a burst. The host says "now", and {{people_per_board}} save in the same instant. The last one waits {{burst_wait}} for its turn, before the rest of the way, so that burst misses our one-second promise. The comments still all arrive, and in order.

Your own reply shows at once in grey, until its number comes back.

Numbers fix the order of what arrives. They don't bring back what didn't.

## Step 7: Catch up after a lost connection {#catch-up}

Priya's wifi drops just after she asks. Lena's 42 and Kofi's 43 are sent while she's away, and pub/sub doesn't keep them. Her wifi returns, and her screen still shows no replies.

> Think first: Priya's wifi was gone for twenty seconds, and two replies came in. How does her app find out what it missed?

The same numbers show what's missing. Priya's app remembers the last one it has, 41. When it connects again, it says "I have up to 41", and the comment service reads back everything on this board above that. The answer is marked "complete up to 43", and her app moves to 43.

{{figure: gap}}

It works without a drop too. If an app holds 41 and gets 43, it waits a moment for 42, and then asks. A second copy of 41 is simply dropped.

| Option | Verdict |
|---|---|
| Load the whole board's comments again | Works at a cost: it's right, but it may load thousands of comments to find two new ones |
| Ask for everything since a time | Breaks: a save can take its time at 10:05:00 and finish at 10:05:01. Someone who asked in between may never get it |
| Ask for everything above my last number | Our pick |

The number is safe where a time isn't, because a save holds the board's row until it's finished. So nobody can see 43 before 42, and whoever has read up to 43 has everything below it. The service reads the counter and the comments at one moment, from the main database. A second copy of it may be a moment behind.

Opening a board is the same thing, starting from zero. The app joins first, and loads second. The load is marked "complete up to 43" too, and the app drops anything at or below 43 that also came live. If it loaded first, a reply saved between the two would be in neither.

One moment is hard on the database. A connection server stops, and its {{conn_per_server}} all come back at once. So an app whose own network is fine waits a random time first, up to {{reconnect_window}}. That spreads them out to {{storm_rate}}.

People who open a board, or come back to one, add {{open_rate}}. One database answers {{db_reads}}, so together that's {{reads_share}} of it.

Saving comments takes another {{saves_share}} of the same database. It would be {{db_share}} busy, with little room to spare.

So we split the boards over {{db_machines}}, each about {{each_share}} busy. A board, its counter and its comments stay together on one of them, so saving and catching up work as before.

While an app waits, it keeps what it has and says "Reconnecting". It can still send, but new comments reach it well past our second.

Priya now sees both replies. Kofi is right, they should ask Sales. But nobody from Sales has the board open.

## Step 8: Tell someone who isn't on the board {#mention}

Priya writes "@Noor, does 5 May work for Sales?". Noor is on a train with no board open, so there's no connection to send it on.

> Think first: Noor has no board open. What do we save with the comment, and how does she hear about it?

Send it to the person, not to the board. First we need to know which person. When Priya types "@No", her app offers people who can open this board, and she picks one.

{{figure: picked-person}}

The comment, number 44, keeps Noor's user id, the fixed id of her account, next to its words. Her name alone won't do: there can be two Noors, and people change their names.

After saving, the comment service hands each mentioned id to a new part, the notifier. The notifier does two things:

- It adds an entry to Noor's inbox, a list kept for each person across all boards.
- It asks the phone's maker to deliver a **push notification**, a small message that arrives even with the app closed. Or it sends an email.

An app can send us any id. So before saving, the comment service asks the whiteboard whether Noor may open this board. If she can't, Priya is told to share the board with her first. Otherwise the message would show Noor words she isn't allowed to see.

The whiteboard may be slow, or down. So we wait {{check_wait}} at most, and then save the comment anyway. The notifier must then get a yes before Noor hears anything.

The cost is that a mention now leaves through other companies' services, which can be slow or down. Priya's save must never wait for them. The notifier is told after she gets her "saved".

What if we stop in between?

## Step 9: Never lose a mention {#never-lost}

The comment service saves 44 and then crashes, before it tells anyone. Priya's question is in the database. Noor never hears of it, and Priya waits for an answer that won't come.

> Think first: The service crashes right after saving Priya's comment. How do we make sure Noor still hears about it?

Save the to-do with the comment. The transaction that writes 44 also writes two jobs: "show 44 on this board" and "tell Noor about 44". All three are saved, or none is. Jobs saved this way, in the same transaction as the change they belong to, are called an **outbox**.

```sql
-- in the same transaction as comment 44
INSERT INTO jobs (kind, comment, person)
VALUES ('show', 44, NULL), ('tell', 44, 'n318');
```

{{figure: crash}}

Each database gets a small worker, the relay. It looks for jobs many times a second, and passes each to pub/sub or to the notifier. It deletes a job only once the job has been taken. If the relay stops halfway, the job is still there, and it's done again.

| Option | Verdict |
|---|---|
| Tell the notifier first, then save | Breaks: if the save fails, Noor is called to a comment that doesn't exist |
| Save, and try again if telling the notifier fails | Breaks: the one that should try again is the one that crashed |
| Save the jobs together with the comment | Our pick |

So a job can be done twice, and that has to be harmless. It is. An app drops a number it already has. An inbox holds one entry for each person and comment, so a second one changes nothing.

The writer's end needs the same care. If Priya's wifi drops before "saved" gets back, her app sends the comment again. So the app gives each comment an id of its own, and the database refuses a second row with that id.

The screens now wait for the relay as well. Take every part of the way at its slow end, and add them up. That's {{live_path}}, inside the {{live_target}} we promised.

{{figure: way-to-screen}}

A mention that waits for the whiteboard adds {{check_wait}} at most, and still fits.

The jobs are few. Each look finds about {{jobs_each_look}} over both databases, and a relay deletes its own in one go.

The cost is a relay to run for each database, and a spare standing by. When a relay has been silent for {{takeover_s}}, the spare takes over. Until then comments are saved, but they reach the other screens late.

Push and email can still lose a message on the way. The inbox can't, so it's the one we rely on.

But her phone may now call her about something she has already read.

## Step 10: Don't call someone who has read it {#no-nagging}

Say Noor is at her desk instead. She opens the board and reads 44 within seconds. Her phone buzzes about it anyway, and then an email comes. After a week of this she turns it all off, and misses the next one.

> Think first: Noor may be reading the thread right now, or sitting on a train. How do we decide whether to call her phone?

Wait a little, then check if she has read it. The inbox entry is made at once, since it disturbs nobody. The phone message is due {{phone_wait}} later, and the email {{email_wait}} later.

To check, we need to know how far she has read. That's one number for each person and thread, her **last-read marker**. When Noor has this thread open on her screen, her app says "read up to 44". The marker only ever goes up.

Before each message goes out, the notifier looks at her marker. At 44 or more, nothing is sent. Below it, the message goes.

{{figure: read-or-not}}

| Option | Verdict |
|---|---|
| Send everything at once | Works at a cost: people who get called about what they're reading turn it all off |
| Send only if she has no board open | Breaks: a board left open on her desk counts as open, so on the train she hears nothing |
| Wait, then check what she has read | Our pick |

One email holds all her unread mentions. The waiting messages are rows with a due time, so they survive a restart.

Someone who really is away hears about it {{phone_wait}} later than they could.

The markers cost more than they look. An app sends one only when it has moved, and at most every {{mark_every}}. It still adds up to {{mark_rate}}, three times as many as the comments. That's all one database can take, so in with the comments they'd leave no room.

So the notifier keeps them in a store of its own, with the inboxes. Together those take up to {{people_saves}}, more than one database can. Each row is about one person, so we split them by person, over {{people_machines}}.

The markers can be a little careless, too: if one is lost, Noor's phone buzzes once too often.

In our story Noor is on the train. Her phone buzzes, and she opens the thread to answer.

## Step 11: Don't resolve over an unread reply {#resolve}

Noor replies "No, we need 12 May". At that same moment Priya resolves the thread. She still sees Lena's "Yes", and no answer from Sales. The thread leaves every screen, with Noor's answer inside it.

> Think first: Noor replies at the moment Priya resolves. How do we make sure Noor's answer isn't put away unread?

Say what you had seen. Priya's app doesn't send "resolve". It sends "resolve, I've read up to 44".

The save locks the board's row, as every save does. Then it compares 44 with the newest reply in this thread. Noor's reply was saved first, as 45. So the thread stays open, and Priya's app shows her 45 and asks again.

```sql
-- "resolve, I've read up to 44", in one transaction
SELECT last FROM boards
WHERE id = 'Launch board' FOR UPDATE;      -- locks the row
SELECT max(number) FROM comments
WHERE thread = 'T1';                       -- 45, above 44
-- so change nothing, and send back 45
```

Checking and resolving happen under one lock, so no reply slips in between. This is **optimistic concurrency**: nobody is held up in advance, and a change is refused if something newer exists.

{{figure: clash}}

{{fig:clash}} shows the other order as well. If Priya's resolve comes first, it becomes 45. Then Noor's reply is 46, and it opens the thread again. Either way, nobody's words are hidden.

Two simpler rules break. If whichever comes last wins, a late resolve hides an answer Priya never saw. If we stop replies during a resolve, Noor's answer, already written, is thrown back at her.

Only this thread counts. A new comment in another thread on the board takes a number too, but it doesn't stop Priya.

Priya reads Noor's answer and changes the note to 12 May. Then she resolves again, with 45. It's saved as 46 on the thread's row, so an app that was away finds it when it catches up.

The cost is that Priya sometimes has to click twice. And a reply of only "Thanks!" opens the thread again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three short flows run through it. First, a plain comment.

{{figure: flow-comment}}

Next, the mention.

{{figure: flow-mention}}

Last, Priya resolves the thread, now that she has read all of it.

{{figure: flow-resolve}}

One counter for each board settles four things: which reply comes first, what an app missed, what Noor has read, and whether Priya may resolve.

{{figure: one-number}}

And here's what each part keeps. Only a connection server's memory may be lost, since its apps connect again and say how far they got.

{{figure: stores}}

## In the interview {#interview}

The pin that follows its note, and the number that orders everything, are the heart of this question. Save time for both. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what the whiteboard already does, who may comment, how fast, what resolving means |
| 10 | Steps 1 to 3: two tables, an anchor made of an id and two fractions, a deleted note |
| 8 | Steps 4 and 5: an open connection, and a channel for each board |
| 12 | Steps 6, 7 and 11: one order, catching up, and a resolve that says what was read |
| 10 | Steps 8 to 10: the mention, the jobs saved with it, and when to stay quiet |

Don't start with the live updates. Show where a comment is saved, then move the note.

Expect a push on someone removed while they have the board open, a pin on a line, an edited reply, a very old board, or pub/sub going down. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one comment, and added a part each time it got stuck.

1. The note moved, or was deleted: save its id and two fractions, and let each app place the pin.
2. Others had the board open: an open connection, and a channel for each board.
3. Two replies at once, or a lost connection: number every change, and ask for what's above my last one.
4. Someone away: a job saved with the comment, an inbox, and a message only if they haven't read it.
5. A resolve over an unread reply: say what you had seen.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Who may see a comment {#who-may-see}

The whiteboard keeps the list of people who can open each board. We ask it when an app joins a board, and keep the answer for its loads and saves. The notifier asks once more just before a message goes out, since Noor may have been removed by then.

An open connection is the hard one. Someone removed from the board would keep getting comments on it. So the whiteboard tells us when it removes someone. Their connection server closes the connection, and we drop the answer we kept, so they can't save either.

That message can be lost. So every {{recheck_min}}, each connection server checks the people it holds again, and the kept answers are replaced. At worst, a removed person can read and write for that long.

Asked person by person, that's {{recheck_rate}}, on a system another team runs. So a server asks once for each board, about everyone it holds there, and spreads the boards over the {{recheck_min}}.

A mention may be saved before the whiteboard answers, and then the answer is no. Noor hears nothing, and Priya finds "Noor can't open this board" in her own inbox.

A phone message can't be taken back at all, and it shows on a locked screen. So it says who mentioned you and on which board, but not the comment's words.

### Pins on frames, lines, groups and text {#odd-anchors}

Two fractions suit things that stretch. Other objects need something else, and {{fig:anchor-kinds}} shows four.

{{figure: anchor-kinds}}

- **A frame** can be cut larger, and nothing inside it stretches. So save a distance from its corner.
- **A line** has no width to speak of. Save how far along it the click was, such as halfway.
- **A turned object** is measured along its own sides, and the pin turns with it.
- **A group** is rarely what someone meant. Pick the smallest object under the click.
- **Words in a text box** are a range, from one letter to another. It shifts as people type, so the whiteboard's editor has to keep it for us.

The thread saves which kind of anchor it has. A copied note gets a new id, so it starts with no comments.

### Editing or deleting a comment {#edit-delete}

Lena changes her "Yes" to "Yes, if Sales agrees". Only a comment's writer may change or delete it, and the service checks that.

The reply should keep its place in the thread. But other apps must hear about the change, and an app that was away must find it.

So a comment keeps two numbers: its place, and its last change. An edit takes the board's next number for the second one only.

{{figure: edited-row}}

Catching up now asks for every row whose last change is above my number. The thread is still sorted by place.

A row keeps only its last change. If Lena edits again, 47 becomes 48, and no row has 47 any more. So an app at 46 that gets 48 asks, as for any gap.

The answer holds one row, and is complete up to 48. The app moves to 48, and stops waiting for 47.

The check in step 11 uses the last change too. So if Lena turns her "Yes" into a "No", that also stops a resolve by someone who hasn't read it.

A deleted comment leaves an empty row, with a number for the change. If the row vanished, an app that was away would never learn to remove it.

An edit that adds a mention also adds a job to tell that person.

### A board with thousands of threads {#old-board}

A board used for years may have {{big_threads}}, most of them resolved. Sending every comment each time it opens is {{all_bytes}}.

So first send only the pins of open threads, each with its anchor and its first words: {{pins_bytes}}. Load a thread's comments when someone opens it, and resolved threads a page at a time.

{{figure: load-size}}

An app can also be far behind, such as one that wakes up after a month. Past {{catch_limit}}, the service doesn't send what was missed. It says "load the board again".

### When a part goes down {#outages}

| What stops | What people see | What we do |
|---|---|---|
| A connection server | "Reconnecting", and late comments | Its apps move to the others, each after a random wait |
| Pub/sub | Other screens stand still | The relay keeps those jobs, and sends them at a steady pace once it's back. Mentions still go out |
| The relay | The same, and mentions wait | The spare takes over after {{takeover_s}} |
| The notifier | Late mentions | The relay keeps the jobs until a copy takes them |
| The phone maker's service | No buzz | Try again, more slowly each time. The inbox has it meanwhile |
| The whiteboard | Pins stay put, but nobody new can open the board. New mentions wait | Keep to its last answer for people already there. Save mentions, and tell nobody yet |
| The comments' database | A new comment stays grey | A second copy takes over, and the app sends again with the same id |

**The database.** A save counts as done only when a second copy has it. So a saved comment is still there after the switch, with its number. We keep two such copies and wait for the quicker one, so one of them can be down.

**One server cut off from pub/sub.** The other servers get comment 44, and this one doesn't. Then the board goes quiet. No later number arrives, so nothing shows the hole.

{{figure: pubsub-back}}

So after it joins again, the server asks for the newest number of each of its boards, and passes it to its apps. An app that's behind asks for the rest. Apps also say their own last number with each "still here", and the server compares it with the last one it sent.

**Pub/sub back after a minute.** Now every server joins again, and very many apps are behind. If they all asked at once, the comments' databases would be the next to stop.

So the relay goes first. It sends what it kept, at most twice as fast as usual. The servers ask for their boards' numbers in batches, spread over a minute, when many gaps are already filled. And an app that's still behind waits a random time, up to {{reconnect_window}}, before it asks.

**A message sent twice.** The notifier runs as a few copies. A copy that takes a due message holds it for {{claim_s}}, and if it stops, another takes over. If it stopped right after sending, the phone buzzes twice.

### When the databases fill up {#split-boards}

We watch saves and reads together, since one machine does both. When they pass half of what it can do, we add a machine and move some boards to it.

A comment, its number and its jobs are all about one board, so they still save together.

Reads could also go to a second copy. A board's load from there is marked "complete up to 41", say, and the app asks the main database for anything newer.

Inboxes and read markers are split by person. So Noor's inbox is on a different machine from the comment, and one transaction can't easily cover both. That's why the notifier writes it, from a job.

We run these machines half full too, for headroom. That doesn't cover a failure, since the others don't hold a failed machine's people. So each has a second copy of its own, which takes over.

One busy board can't be split. If its turns were ever too slow, the service could save several waiting comments in one.

### Other ways {#other-ways}

**Comments inside the board's file.** Many whiteboards keep the drawing in a structure that merges everyone's edits without a server deciding, called a CRDT. Comments there would be live for free. But people who can only view would have to write to it, and a mention still needs a server.

**One server for each board.** It would hold everyone on that board, hand out the numbers in memory and need no pub/sub. But something must decide which server owns a board, and make sure two never do.

**Server-sent events** are a simpler connection that only goes from the server to the app. That's enough here, since comments go in as ordinary requests.
