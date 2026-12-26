## The question {#question}

A design team works on one shared canvas. The file is open on many screens, and everyone sees each change as it happens. Maya, a designer, has drawn a checkout page in a **frame**, a box on the canvas that holds one screen of a design.

She isn't sure about the buttons. So she asks the team "Round or Square buttons?", right beside the frame, and people tap an answer without leaving the file.

{{figure: question}}

Keep one tap in mind. Seven votes are in: Round 4, Square 3. Then Ben, on a train with a weak signal, taps Round. The right answer is now Round 5, Square 3, on every screen.

It sounds easy. But two people can tap at the same moment. A tap can arrive twice, or late. And Maya can delete the frame while Ben is still voting.

We'll start from the simplest poll, replay Ben's tap, and break it a new way each time.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What does the canvas already do for us? | One file server holds each open file. It puts every edit in order, saves it with a number that goes up by one, and sends it to everyone in the file over an open connection. If two people set the same thing, the last one wins. It also keeps a history, so a file can be put back as it was on Monday. |
| If a file is put back as it was on Monday, do the votes go back too? | No. The drawing goes back. A vote is something a person said, so it stays. |
| Who may ask, and who may vote? | Anyone who can edit the file may ask. Anyone signed in who can open it may vote, even if they can only view. |
| Can people change their vote? | Yes, until the poll is closed. The last choice they made counts. |
| How many people vote at once? | Up to {{people_per_file}} in a file. At the busiest moment, about {{live_files}} have a live poll. |
| How soon should a vote show up for everyone? | Within a second. |
| What if the frame is deleted? | Stop taking votes, but keep the ones we have. If the frame comes back, so does the poll. |

So the poll has four jobs:

- Ask a question about a frame, or about several objects, and vote on it from the canvas.
- Count each person once, whatever is sent twice, late or at the same moment.
- Show everyone in the file the same result, live.
- Keep the poll with its frame when the frame moves, is deleted or is restored.

And one promise: a vote the app shows as saved stays saved.

We're not building the canvas itself, and each vote is one choice. Voters without an account, secret votes and a company-wide poll come under Go deeper.

## The numbers that matter {#numbers}

This question is about getting the count right, so only two sizes matter.

A file has up to {{people_per_file}}. That's small. So we can count every vote again each time one arrives, and let the votes on one poll take turns.

We'll assume the worst: every live poll votes in the same minute. That's {{vote_rate}}. One database takes that, so we won't split anything over many machines.

{{all-numbers}}

## Step 1: Put the poll in the file {#in-the-file}

Maya wants her question next to her Checkout frame, and wants to see the votes come in.

> Think first: The canvas already syncs every edit. What's the simplest poll we could build on it?

Make the poll one more object in the file: a box with the question and two counters. An app that taps Round reads the counter, adds one, and sets the new value, like any other edit. The file server saves it and passes it on.

There's nothing new to run, and it's live at once. In a quiet room it's even right.

Now let two people tap at once. Round is at 4 when Ben and Ana both tap it, as {{fig:lost-vote}} shows.

{{figure: lost-vote}}

Ben's app read 4 and set 5. Ana's app also read 4, and also set 5. Six people voted Round, and the counter says 5.

When two people set the same value, the canvas keeps the later one. That rule is called **last writer wins**.

It suits a colour or a position, where only the latest value matters. For a counter, it throws a vote away.

## Step 2: Move the votes out of the file {#vote-rows}

Two votes went in, and the counter moved by one. A place that keeps only the last value can't count. So what should we keep instead?

> Think first: Two taps at the same moment must both count. Where should votes live, and in what shape?

Keep votes as rows, not as a counter. Each vote is its own row: this poll, this person, this choice. Two taps make two rows, so neither can replace the other. The result is a count of the rows.

```sql
-- Ben's vote
INSERT INTO votes (poll, person, choice) VALUES ('p-c4f', 'ben', 'Round');

-- the result
SELECT choice, COUNT(*) FROM votes WHERE poll = 'p-c4f' GROUP BY choice;
```

{{figure: vote-table@vote-rows}}

Where do the rows live? We have three options.

| Option | Verdict |
|---|---|
| Keep the counter in the file, and let the file server add one | Breaks: the file server adds one at a time, so no tap is lost. But a total can't say who chose what, so nobody can change their vote |
| Keep one entry for each voter in the file, such as "Ben: Round" | Works at a cost: votes go back in time with the file, and people who can only view need a way to write |
| One row for each vote, in a database of its own | Our pick |

The second option is a good one. Ben and Ana set different entries, so neither replaces the other. The counts are right, they're live, and there's nothing new to run. The canvas needs only one new rule, that a viewer may write their own entry.

If votes could follow the file, we'd stop here.

But in the file, votes are part of the drawing. If Maya puts the file back as it was on Monday, Monday's votes come back too, and today's are gone. We were told a vote stays.

So we add a small **poll service** with its own database. It takes each tap and adds the row. The rows are the **source of truth**: the one place every count is worked out from.

The poll itself is a row there too, with its question and, for now, the spot on the canvas where Maya put it. The apps draw it on top of the file.

One database is enough. At worst we need {{vote_rate}}, and one takes about {{db_votes}}.

This has costs. There's a service to run. Before it takes a vote, it asks the file server whether this person may open the file. That lets people vote who can only view.

There's also a second copy of the database, which takes over when the first one fails. A vote must be in both copies before we say "saved". If the second copied it later, the last few votes would vanish with the first.

Votes are also no longer live. They aren't edits to the file any more, so the canvas doesn't pass them on. Step 5 brings that back.

And there's a new way to be wrong. Every tap that arrives adds a row.

## Step 3: Count a tap once, however often it's sent {#one-row-each}

Ben taps Round on the train. The vote is saved, but the reply is lost in a tunnel. His app can't tell that from a vote that never arrived, so it sends the tap again. Now Ben has two rows, and Round goes from 4 to 6.

> Think first: Ben's app never hears back, so it sends the same vote again. How do we count him once?

| Option | Verdict |
|---|---|
| Look for Ben's row first, and add one only if there is none | Breaks: two copies arriving together both look, both find nothing, and both add a row |
| Give each tap an id, and skip ids already seen | Breaks: it stops the repeat, but a tap from Ben's laptop has a new id, so he votes twice |
| Let the database allow one row for each poll and person | Our pick |

A table can have a **key**: the value that must be different in every row. We make it the pair of poll and person. The first tap creates Ben's row. Any later one finds that row, and sets the choice in it.

```sql
-- the key: PRIMARY KEY (poll, person)
INSERT INTO votes (poll, person, choice) VALUES ('p-c4f', 'ben', 'Round')
ON CONFLICT (poll, person) DO UPDATE SET choice = 'Round';
```

{{figure: vote-table@one-row-each}}

The same tap sent ten times leaves one row that says Round. Something that's safe to do again like this is **idempotent**. So Ben's app may keep sending until it hears back, and it shows "saving" until then.

{{figure: lost-reply}}

The service takes the person from the sign-in, never from the message. So nobody can vote as somebody else.

Creating a poll works the same way. Maya's app makes the poll's id before it sends anything. If her "create" is sent twice, the second one finds that id already there, and she still has one poll.

The cost is that whatever arrives last is what the row says. That's right only when taps arrive in the order Ben made them.

## Step 4: Stop an old tap from undoing a new one {#newest-tap}

Ben taps Round, and it gets stuck on the train. He changes his mind and taps Square, which gets through. Then the stuck Round arrives. His screen says Square, and his row says Round.

> Think first: Ben's old tap arrives after his new one. How does the service know which to keep?

{{figure: late-tap@by-arrival}}

| Option | Verdict |
|---|---|
| Go by the time each tap was made | Works at a cost: a phone's clock and a laptop's can disagree, and then the older choice wins |
| Refuse any change after the first vote | Breaks: people were told they can change their vote |
| Number the taps, and keep the highest | Our pick |

So Ben's app numbers his taps. It sends "Round, tap 1", then "Square, tap 2". When it sends a tap again, it uses the old number. The row keeps the number of the tap it holds, and changes only for a higher one.

```sql
INSERT INTO votes (poll, person, choice, tap) VALUES ('p-c4f', 'ben', 'Square', 2)
ON CONFLICT (poll, person) DO UPDATE SET choice = 'Square', tap = 2
WHERE votes.tap < 2;
```

The check and the change are one statement, so no other tap can slip in between. This is a **conditional write**: the row changes only if the check passes. When the late Round comes in, 1 isn't above 2, and the row stays at Square.

{{figure: late-tap@newest-tap}}

The reply always says what the row holds now. An app that opens the file reads its row first, and counts on from there.

Ben may also have the file open on his laptop, and that can cost him a tap. The laptop was open before his phone sent two taps, so it still thinks he hasn't voted. He taps Round there, and it goes out as tap 1.

That tap is his newest choice, but 1 isn't above 2, so it's refused. The reply says "Square, tap 2", and the laptop shows that. His next tap there is tap 3, which wins.

Two devices can also both send a tap 2. The first one in is kept. That's why the reply says what the row holds, and not only "saved".

Taking a vote back works the same way. The row stays, with a new number and no choice in it. If we deleted the row, a late tap would bring the old vote back.

Ben's vote is now right in the database. But nobody else can see it.

## Step 5: Show every vote to everyone {#live-push}

Everyone in the file should see a vote within a second. Votes left the file in step 2, so the canvas no longer shows them.

> Think first: Ben's vote is saved. How does it reach everyone else in the file within a second?

Every app could ask for the result once a second. The other way is to push: send each new result out when it happens.

{{figure: ask-load}}

Start with the minute when everyone votes. A vote arrives nearly every second then, so asking is about as cheap as pushing. Across all the files, it's {{ask_rate}} against {{push_rate}}.

What decides it is the time after. Once people have voted, a poll goes quiet, and a quiet poll pushes nothing. But the apps would go on asking. We assume a poll stays open for {{poll_open}}, and {{fig:ask-load}} adds up one poll's messages: {{poll_asks}} against {{poll_pushes}}.

| Option | Verdict |
|---|---|
| Every app asks for the result once a second | Works at a cost: it goes on asking long after the voting stops |
| Every app opens a second connection, to the poll service | Works at a cost: a second set of open connections, for the same people in the same files |
| Send results through the file server | Our pick |

Everyone in the file already has an open connection to its file server. So use it. After saving a vote, the poll service tells that file server, and the file server passes the news to each person in the file.

{{figure: one-vote-out}}

One message going out to many people is called **fan-out**. Here one vote becomes up to {{people_per_file}} small messages, and the file servers carry them.

Taps still go straight to the poll service. The file server only carries results out.

The poll service must also find the right file server. The canvas keeps a list of which server holds which file, because every app needs it to connect. We read the same list.

What should the message say? "Round, plus one" looks like enough.

## Step 6: Send the whole result, never "plus one" {#whole-result}

Ana's wifi drops for a few seconds, and she misses "Round, plus one" for Ben. Her screen says 4 while everyone else's says 5. Every later "plus one" keeps her one behind.

> Think first: Ana's connection drops and she misses one message. What should messages say so that her count comes right again?

Sending "plus one" again doesn't help. If it did arrive the first time, Ana counts it twice.

Send the result itself: "Round 5, Square 3, version 21". The version is a number in the poll's row. After saving a vote, the poll service counts the rows, raises the version by one, and sends both. Ben's vote moves the poll from version 20 to version 21.

An app shows a result only if its version is higher than the one on screen. That one rule covers every case:

- The same result arrives twice: the second changes nothing.
- Version 21 arrives after version 22: it's dropped.
- A result goes missing: the next one mends it.

{{figure: missed-one}}

A message that says the whole of something, rather than what changed, is a **snapshot**. The file server keeps the newest one for each poll. So Ana gets the current result the moment she's back, and doesn't wait for the next vote.

Ben's tap number works the same way: of two messages, the higher number wins.

The cost is counting the poll's rows again for every vote. That's everyone who has ever voted on it, but for a team's file, a few hundred at most. The key keeps the rows side by side, so the count is quick.

Every screen now believes the highest version. So the count behind it had better be right.

## Step 7: Let votes on one poll take turns {#take-turns}

Ben and Ana vote Round at the same moment again. Both rows are saved, but each count runs before it can see the other's row. So version 21 says Round 5, and version 22 says Round 5 too. Six people voted Round.

> Think first: Ben and Ana each save a row and count at the same moment. Both count 5. How do we make the last result say 6?

{{figure: two-counts@at-once}}

> Know first: a **transaction** is a set of changes the database makes all together, or not at all. Until it ends, nobody else can see its changes.

That's why both counts miss a vote in {{fig:two-counts}}. When Ana's count runs, Ben's row is written, but his transaction hasn't ended.

So take a turn first, then count. The transaction begins by locking the poll's row. A **row lock** is a hold on one row: a second vote on the same poll waits until the first has finished.

```sql
BEGIN;
SELECT * FROM polls WHERE id = 'p-c4f' FOR UPDATE;   -- take the turn
-- write Ben's row, as in step 4
-- only if that changed his row:
UPDATE polls SET
  round   = (SELECT COUNT(*) FROM votes WHERE poll = 'p-c4f' AND choice = 'Round'),
  square  = (SELECT COUNT(*) FROM votes WHERE poll = 'p-c4f' AND choice = 'Square'),
  version = version + 1
WHERE id = 'p-c4f';
COMMIT;                                              -- let go
```

{{figure: two-counts@take-turns}}

Ben's vote saves Round 5 as version 21, and lets go. Then Ana's goes in, sees Ben's row, and saves Round 6 as version 22.

The order matters. If each vote counted first and locked after, both could still count 5. And each statement must see whatever was saved before that statement began. That's a common default, called read committed, but check your database.

If a tap changes nothing, because it's a repeat or an old one, there's no count, and the version stays as it is.

Is one at a time fast enough? One turn takes about {{turn_ms}}. That includes the wait for the second copy of the database, because the row stays locked until both copies have the vote.

If all {{people_per_file}} in a file tap in the same instant, the last voter waits {{turn_wait}}. That leaves most of the second for getting the result out. Votes on other polls don't wait at all.

One person, or a script, could still fill the queue by switching back and forth. So the service takes only a few taps from one person, say five in ten seconds. After that it tells the app to wait.

You could add one to a saved total instead. But a changed vote must then take one off and add one. A mistake there stays for good, while a fresh count corrects itself.

The cost comes with size. A company-wide poll would queue for far too long. Go deeper has a way round that.

The saved result is now right every time. Telling the file server is a separate step, and it can fail.

## Step 8: Never lose the last result {#last-result}

Ben is the last to vote. The poll service saves his vote, then crashes before it tells the file server. A missed result is mended by the next one, but there is no next one. Everyone in the file goes on seeing Round 4.

> Think first: The service saves the last vote, then crashes before telling anyone. How does the result still get out?

| Option | Verdict |
|---|---|
| Tell the file server first, then save | Breaks: if the save fails, everyone has seen a vote that doesn't exist |
| Every app also asks for the result every 10 seconds | Works at a cost: screens can be wrong for 10 seconds, and most requests hear nothing new |
| Save a note with the vote, and send from the notes | Our pick |

Ben's app may send the tap again. That doesn't help. His row already holds it, so nothing changes, and nothing is sent.

So save the news with the vote. The transaction that writes Ben's row also writes a short note: "this poll has a new result". Either both are saved, or neither is. This is a **transactional outbox**: messages wait in a table, saved together with the change they're about.

A small worker, the **relay**, looks for notes many times a second. It reads the notes, then the poll's newest result, and hands that to the file server. Once the file server has answered, it deletes the notes it read.

{{figure: crash-after-save}}

What if the relay stops halfway? The note is still there, and the next relay sends the result again. That's harmless, because it's a whole result with a version. So we run two relays, and it doesn't matter if both send the same one.

If the file server doesn't answer within {{relay_wait}}, the note stays. The relay looks up the server again, and retries.

In the busiest minute there's a note for each of {{vote_rate}}. So the relay sends to many files at once, and one slow server holds up only its own files. If a poll has several notes waiting, one send covers them all.

Each vote has its own note, and the relay deletes only the ones it read. So a vote saved in the meantime still gets its turn.

If nobody has the file open, the relay deletes the note without sending. That's safe because of the order a file server works in.

When it opens a file, it first puts itself on the canvas's list, and only then reads the polls. A vote saved before that read is in what it reads. For any later vote, the relay finds the server on the list.

The relay adds a short wait. {{fig:delay}} adds up the whole way for the unluckiest voter, the last of everyone tapping at once.

{{figure: delay}}

That's {{result_delay}}, inside our {{promise}}. It uses ordinary times that we assumed, on a good connection, with nothing broken. On a weak signal the way in takes longer, and just after a crash the result waits for the next relay or server.

Once saved, Ben's vote reaches every screen. But the canvas under the poll hasn't stood still.

## Step 9: Keep the poll on a frame that moves {#pin-by-id}

Maya drags Checkout to the other side of the canvas. The poll stays where it was, next to nothing.

> Think first: Maya drags Checkout across the canvas. What must the poll store so that it follows?

{{figure: pin-moves@at-a-spot}}

So point at the frame, not at a spot. Every object in the file has an id that never changes. So the poll's row keeps Checkout's id. The object a poll is tied to is its **anchor**.

{{figure: pin-moves@pin-by-id}}

Each app already knows where Checkout is, because it's drawing it. So it draws the poll beside it. Dragging Checkout changes nothing in the poll service.

| Option | Verdict |
|---|---|
| Update the poll's spot whenever the frame moves | Works at a cost: a drag is many small moves a second, each one a write, and the poll trails behind |
| Make the poll a part of the frame, in the file | Works at a cost: creating a poll then writes to the file and to our database, and a crash between the two leaves half a poll |
| Keep the frame's id in the poll's row | Our pick |

A name wouldn't do in place of the id. Two frames can both be called Checkout, and Maya can rename one.

A poll about several objects keeps all their ids, and sits beside the group. A copy of Checkout gets a new id, so it starts without a poll. Nobody voted on the copy.

The cost is that the poll now depends on an object that lives somewhere else. And that object can go.

## Step 10: Pause the poll when its frame is deleted {#frame-deleted}

Maya deletes Checkout while Ben's tap is on its way. Two seconds later she presses undo, and the frame is back.

> Think first: Maya deletes the frame, and may undo it. What happens to the poll, its votes, and a tap on its way?

| Option | Verdict |
|---|---|
| Delete the poll and its votes with the frame | Breaks: undo brings back the frame, and the votes are gone |
| Leave the poll open | Breaks: a tap on its way still counts, for something nobody can see |
| Pause it, keep the votes, and open it again if the frame returns | Our pick |

Hiding something so it can come back is a **soft delete**.

The file server is the one to say that the frame is gone, because it puts all edits in order. It also knows which objects have polls: the relay hands it each poll with its object ids. When the last of those objects goes, it tells the poll service "nothing left for this poll, as of edit 871".

That's the number the canvas gave the delete, and each later edit gets a higher one. The file server repeats the message until it gets an answer.

The pause locks the poll's row, just as a vote does. So each vote comes either before the pause or after it. A vote that has the lock then checks two things, in this order:

1. Does Ben's row already hold this tap, or a newer one? Then he's told what the row holds, even if the poll is paused. Perhaps his vote was saved, and only the reply was lost.
2. Is the poll paused? Then a new tap is refused, and his app says "Paused: Checkout was deleted".

Undo is a new edit, so the file server says "Checkout is there, as of edit 872". The poll opens again with all its votes. A refused tap isn't kept, so Ben taps again. That tap gets a new number, so a stray copy of the refused one can't replace it.

The two messages from the file server could also arrive the wrong way round.

{{figure: delete-undo}}

The poll's row keeps the highest edit number it has heard. In {{fig:delete-undo}}, 872 arrives first, so when 871 turns up it's dropped, and the poll stays open. After tap numbers and versions, it's the same rule a third time.

Pausing and reopening each raise the version and leave a note, so every screen hears about them the way it hears about votes.

A file server can also crash before it sends its message. So whenever one opens a file, or hears of a new poll, it checks that the poll's objects are there, and sends what it finds.

The cost is a small gap. The file and the poll are two systems, so the pause lands a moment after the delete, and a vote saved in that moment counts. Paused polls also stay stored until the file itself is deleted for good.

Putting the file back as it was on Monday works the same way. If Checkout didn't exist on Monday, its poll pauses, and the votes are still there if the frame returns.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The map leaves out one short question. Before each new poll or vote, the poll service asks the file server what this person may do.

Three flows run through it. The first is Maya's poll, from her question to everyone's screen.

{{figure: flow-create}}

The second is Ben's tap, on a day when nothing breaks.

{{figure: flow-vote}}

The third is Maya deleting the frame, then pressing undo.

{{figure: flow-delete}}

One idea did most of the work. Each message says what is true now, with a number that only goes up, as {{fig:one-rule}} lists.

{{figure: one-rule}}

And here's what each part keeps. Everything in the poll service's database survives a restart. What a file server or an app knows about a poll is only a copy, read again when the file is opened.

{{figure: stores}}

## In the interview {#interview}

This question is about wrong counts, so go there early. Here's one way to spend 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the canvas gives you, who votes, what happens to the votes when the file goes back |
| 9 | Steps 1 and 2: a poll in the file, then votes as rows |
| 9 | Steps 3 and 4: a tap sent twice, and a tap that comes late |
| 12 | Steps 5 to 8: getting the result to every screen, right and never lost |
| 9 | Steps 9 and 10: the frame moves, goes and comes back |

With so few people in a file, size decides very little, so say that and move on. Do two sums where they matter: one database against the votes, and one vote at a time against the second we promised.

Tell each problem as a small story with a wrong count.

Expect a push on one of these. The first is answered in step 2, and the others under Go deeper.

- Why not keep each person's vote in the file?
- What do people see when a part goes down?
- What if the whole company votes?
- Can you hide the result until someone has voted?
- What about people without an account?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a box in the file, and replayed one tap in every way it could break.

1. A counter in the file loses a vote when two people tap at once.
2. So votes are rows in a database of their own.
3. A tap sent twice: one row for each poll and person.
4. A tap that comes late: keep the one with the highest number.
5. Live results: pushed through the connection everyone already has.
6. A missed message: send the whole result, with a version.
7. Two counts at once: lock the poll's row, then count.
8. A crash after saving: a note saved with the vote, and a relay.
9. A frame that moves: keep its id, not its spot.
10. A frame that's deleted: pause, keep the votes, and keep the state with the highest edit number.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core is clear.

### Closing a poll for good {#closing}

Maya has her answer, and closes the poll. A close takes the same lock as a vote. So every vote is either in before the close or refused after it, and never half counted. The close raises the version and leaves a note, as a pause does, so every screen shows the final result.

{{figure: poll-states}}

A tap sent again after the close gets the two checks from step 10. If Ben's row already holds it, he's told what the row holds. A new tap gets "Closed", with the final result.

A closed result never changes. If the frame is deleted, the closed poll goes out of sight with it, and comes back with it, still closed. To ask again, Maya starts a new poll with a new id.

### When a part goes down {#outages}

If the poll service stops, taps get no reply. The apps show "saving", and the last result stays on every screen. They keep trying, with longer and longer random waits, so they don't all hit the service the moment it's back.

We run several copies of the service. None keeps anything in memory, so another one takes over. If all are down, the app says after a few seconds that it can't save the vote yet.

If a relay stops, votes are still saved, but screens don't change. The second relay is already running, so the wait is short. The notes hold everything that wasn't sent.

If the database stops, the second copy takes over, and it has every vote we called "saved". That can take half a minute. Until then votes wait as "saving", and the promise of a second is off.

If only the second copy fails, we stop taking votes until a new one has caught up. We promised that a saved vote stays saved. With a third copy, one failure wouldn't stop us.

If a file server stops, the canvas opens the file on another one. The apps connect again after a random wait, so they don't all arrive at once. The new server checks the frame and reads the polls, so everyone gets the newest result. Until it's up, nobody can say who may vote, so new taps wait as "saving".

That last part needs care, because Ben may be voting right then. Suppose the new server read the polls first, and put itself on the list after. Ben's vote lands in between. The relay finds nobody on the list, so it deletes the note. Everyone then sees the old result until the next vote.

So the server goes on the list first, as {{fig:opening}} shows.

{{figure: opening}}

Now there's no gap. A vote saved before the read is in what's read, and any later one finds the server on the list. If the relay's result arrives before the read is done, the versions sort it out.

A frame can also go while its poll is being created. Maya sends the new poll, and Leo deletes Checkout before it's saved. The file server knew of no poll there, so it said nothing. But when the relay brings it the new poll, it checks the poll's objects, finds none, and sends the pause.

### A poll for the whole company {#big-poll}

Now {{big_poll_people}} vote at once. They all open the same file from a link, so results still reach them through its file server. We assume it can hold that many. If the votes take turns, the last one waits {{big_poll_wait}}.

Only the count needs the turn, since no two people share a row. So take the count out of the vote. Each vote saves its row and a recount note, which says "count this poll again", and is done.

Recount notes have a table of their own, which the relay never reads. In a shared table, the relay could delete a note before its vote was counted.

Twice a second, a counting worker looks for polls with recount notes. For each poll, it does four things in one transaction:

1. Locks the poll's row.
2. Counts the votes, and saves the result as the next version.
3. Writes a note for the relay.
4. Deletes the recount notes it read.

If the worker crashes halfway, none of that happened, and a second worker picks up the notes. The lock keeps the two from counting one poll at the same time.

{{figure: big-poll}}

Saving this many votes takes the whole database for {{big_save}}. Then the last vote waits up to half a second more for a count, as {{fig:big-poll}} adds up. That misses our promise, and other polls' votes slow down with it. If that matters, give big polls their own database.

One count for many votes also saves on sending: two results a second, not one for each vote.

A pause or a close still needs a clean line between before and after. So each vote takes a shared hold on the poll's row, which any number of votes can have at once.

The worker, a pause and a close each need the row to themselves. They wait for the votes in progress to finish, and new votes should wait behind them. Check that in your database: in some, a steady stream of shared holds can keep the worker waiting. A close also counts one last time.

### Secret votes and hidden results {#secret-votes}

If votes are secret, send counts and never names. That's already true of our messages. But the rows still say who chose what, so limit who can open the database.

With only a vote or two in, a count can also give a person away, so show nothing until a few have voted.

Some teams want the result hidden until you've voted, so nobody follows the crowd. The app can't be the one to hide it, since numbers that reach Ana's app can be found there. So the file server sends her "7 votes so far", and the full result only once she's voted. It needs to know who has voted, so the relay sends that list too.

### Voters without an account {#guests}

Some people open the file from a link and have no account. There's no person to put in the key.

Give each guest a random id, kept in their browser, and use it as the person. Repeats and late taps then work as before. But a guest who clears the browser, or opens another one, gets a new id and a second vote. No rule in our database can see that.

So don't promise what we can't keep. Show guest votes apart, "Round 5, and 2 from guests", or let Maya choose whether guests may vote at all. If each vote must be one real person, ask people to sign in.

### Other ways {#other-ways}

The file server could count votes in memory. It already puts everything in order, so it could take the votes and send results at once. It's faster, and there's no lock. But if it crashes, votes it hadn't saved are gone.

Once it saves each vote before saying "saved", it needs the same key, tap number and history rule as our rows. It's a fair design if you own the file server's code.

Or each app could have its own counter. It adds only to its own number, and every screen adds up all the numbers. Two apps can then never overwrite each other, even offline. This is a simple CRDT, a value whose copies always merge.

But it counts taps and not people, so Ben's phone and laptop would count twice.
