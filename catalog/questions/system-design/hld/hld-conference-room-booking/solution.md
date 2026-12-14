## The question {#question}

People in an office book meeting rooms from their laptops, and from a wall screen outside each room. A booking should show at once, and two people must never hold one room at the same time. Design the booking system: how a room's free times are shown, how a booking is made, cancelled and moved, and what happens when two people press Book at once.

{{figure: question}}

Here's one problem to keep in mind. Fern is a meeting room. On Tuesday, Maya asks for Fern from 10:00 to 11:00, on her laptop.

At the same moment, Kofi taps his badge on Fern's wall screen and asks for 9:30 to 10:30. Both see Fern free. Who gets it, and what does the other one see? Step 3 answers it.

{{figure: overlap@asks}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many rooms and people, and which hours? | About {{rooms}}, and {{employees}} who may book. A room can be booked {{bookable_hours}} a day, in half-hour slots. Each building has one time zone, and no booking crosses midnight. |
| How full are the rooms, and how long is a booking? | About {{booked_share}} of slots are taken on a working day. A booking is usually {{slots_per_booking}} in a row, in one room. |
| Does a booking need approval? | No. First come, first served, and it shows at once. |
| Can a booking change? | Only its owner can cancel it or move it, to a new time in the same room or another. |
| Where do people see and book rooms? | On laptops, where they're signed in, and on each room's wall screen. At a screen, a person taps their badge, and the employee directory, the company's list of staff, says whose it is. |
| How up to date must a room's day be? | A booking should show on the room's screen, and on any laptop showing that day, within a second or two. A screen that's behind must never cause a double booking. |
| What if someone clicks Book twice, or the network retries? | It must still be one booking. |
| Do people hear about their bookings? | The owner gets a mail after every booking, move and cancel. A mail may come a little late, but it must not be lost. |

So people see when a room is free. They book half hours in a row, then move or cancel them, with a mail each time. A slot is one half hour of one room, and no slot is ever held twice, whatever fails or is retried.

We're not building recurring bookings, equipment or catering, finding a room for a group, or sign-in.

## The numbers that matter {#numbers}

The numbers here are small, and that's the point.

Each room has {{slots_per_room_day}} a day. With {{booked_share}} of them taken, at {{slots_per_booking}} a booking, that's {{bookings_day}} a working day.

Add the moves and cancels, and squeeze the day into its busiest moments, at the top of each hour. That gives {{peak_write_qps}}.

Reads come from two places. People look at free times a few times a day. And each wall screen asks for its room's day, say every {{screen_refresh_s}}, which alone is {{screen_reads}}. Together they make {{peak_read_qps}} at the busiest moment.

A database usually runs on a main machine, which takes the writes, with copies of it on other machines. One copy takes about {{read_capacity}}, with room to spare. {{fig:load}} draws the three to scale.

{{figure: load@numbers}}

So one database holds everything. We need no cache in front of it, a fast store that keeps recent answers. We need no queue, a line of work waiting its turn, and no shards, which split a database over many machines.

Load isn't what's hard here. Two people reaching for one half hour is. The screens make most of the reads, and step 7 comes back to them.

## Step 1: Show a room's free times {#free-times}

Maya opens Fern's Tuesday on her laptop. She wants to see when it's free.

> Think first: Maya opens Fern's Tuesday. What do we store, and how do the free times come out of it?

Store the bookings, and nothing else. A booking server is the program that answers laptops and screens. It keeps one table in a database, with one row per booking: an id, the owner, the room, a start and an end.

{{figure: bookings-table}}

Free times are never stored. To show Fern's Tuesday, the server reads that day's rows for Fern, and returns the gaps between them. A day holds {{slots_per_room_day}} at most, so the read is tiny.

Fern's Tuesday holds Ravi's stand-up, 9:00 to 9:30, and Ines's review, 12:00 to 13:30. So the server returns three gaps: before, between and after them. {{fig:gaps}} draws them.

{{figure: gaps}}

Look at the end of the stand-up. It ends at 9:30, yet 9:30 is free. A booking holds its start but not its end.

A stretch like that is a **half-open interval**: start in, end out. So one meeting can end just as the next begins, with no clash.

A stored list of free times, updated on every booking, would hold the same fact in a second place, and the two can disagree. Worked out on each read, free times always match the bookings. The cost is a small sum on each read, nothing at this size.

Maya can now see that 10:00 to 11:00 is free. She can't book it yet.

## Step 2: Book a free slot {#first-booking}

Maya presses Book for Fern, 10:00 to 11:00.

> Think first: Maya presses Book. What is the least the server must do to give her the room?

First, one server isn't enough: if it fails, nobody can book. So we run two booking servers behind a load balancer, a box that hands each request to any server that's up. A server keeps nothing of its own between requests, so either can answer anything.

Maya's laptop says who she is, since she's signed in. At a wall screen, a person taps their badge, and the server asks the employee directory whose badge it is.

Then the server does the obvious thing. It reads Fern's Tuesday, checks that 10:00 to 11:00 overlaps no booking, and inserts Maya's row. It answers yes, and her laptop draws the time as hers.

```sql
-- is anything in the way of 10:00 to 11:00?
SELECT id FROM bookings
WHERE room = 'Fern' AND starts < 'Tue 11:00' AND ends > 'Tue 10:00';
-- nothing, so:
INSERT INTO bookings (owner, room, starts, ends)
VALUES ('Maya', 'Fern', 'Tue 10:00', 'Tue 11:00');
```

The overlap test uses "less than", not "up to", because ends are out. A booking that ends at 10:00 doesn't count.

For one person at a time, that's all a booking needs. But look at the gap between the read and the insert. Another request can read Fern's day inside that gap, see the same free time, and insert too.

{{figure: two-presses}}

That's the problem from the start. Kofi presses Book for 9:30 to 10:30 at the same moment, and the load balancer sends him to the other server. Both servers read Fern's day as free. Both insert, and both say yes, as {{fig:two-presses}} shows.

This is a **race condition**: two requests touch the same thing at once, and the result depends on which goes first. Here, neither read could see the other's insert.

Reading again just before the insert doesn't fix it. The gap gets shorter, but it's still there. And the laptop can't simply offer only free times: it drew Fern's day a minute ago, and someone may have booked since.

## Step 3: Stop two people taking one slot {#same-moment}

Maya and Kofi both got yes, from two servers, and Fern is double booked at 10:00.

> Think first: Maya and Kofi both see 10:00 free, on two servers, at the same moment. What can refuse the second one for sure?

Something must see both requests. The two servers share only one thing, the database, so the database must decide. A lock is a mark that lets one request through at a time, and a shared cache is a fast store many servers use.

| Option | Verdict |
|---|---|
| A lock in the server's memory, or in a shared cache | Breaks: the other server can't see a lock in memory, and a cache lock can run out while its holder is paused |
| A rule that no two bookings share a room and start | Breaks: Maya starts at 10:00 and Kofi at 9:30, so the rule sees no clash |
| Lock Fern's row in the database, then read and insert | Works at a cost: every path that writes must remember the lock |
| The database's strictest setting, serializable isolation, which runs requests as if one at a time | Works at a cost: the loser must retry, and nothing in the tables says what's forbidden |
| A row per slot, keyed on room and start | Our pick |

Our pick starts from the slots. Fern's day is made of half hours. So with each booking, we also write one slot row for each half hour it takes. A slot row holds the room, the slot's start, and the booking it belongs to.

{{figure: overlap@one-slot}}

Maya's booking writes two slot rows, Fern 10:00 and 10:30. Kofi's writes 9:30 and 10:00. They share one, marked in {{fig:overlap}}.

Now put a **unique constraint** on the slot rows' room and start: a rule in the database that no two rows share those values. Whichever 10:00 row reaches the database first wins. Here that's Maya's, so Kofi's is refused, on whichever server he lands.

```sql
CREATE TABLE slots (
  room       text,
  slot_start timestamp,
  booking_id bigint,
  UNIQUE (room, slot_start)   -- no two rows share a room and a start
);
```

Slot rows turn every overlap into two rows with the same room and start, even when the bookings start at different times.

So we no longer read first. We insert, and treat a refusal as "taken". Kofi is sent Fern's day as it is now, and his screen redraws. For now, each insert is saved on its own, the moment it runs.

The key only works if every booking lands on whole slots. So the server, and a check in the database, accept only times on the hour or half hour. A booking from 9:45 would otherwise write a 9:45 row, and slip past Maya's 10:00.

{{figure: slot-inserts}}

Free times now come from the slot rows: Fern's Tuesday is free wherever it has no row. The cost is small: a refused insert is wasted work, and a meeting shorter than half an hour still takes a whole slot.

{{figure: slots-table}}

But look at Kofi in {{fig:slots-table}}. His 9:30 row was saved before his 10:00 row was refused. He now holds half a meeting.

## Step 4: Book every slot or none {#two-slots}

Kofi asked for an hour. He holds only 9:30, which he never wanted alone, and nobody else can book it.

> Think first: Kofi's first slot went in and his second was refused. What should the database hold afterwards?

Nothing of Kofi's. A booking holds every slot it asked for, or none.

Deleting the rows that went in, after the refusal, isn't safe. If the server dies before it deletes, the half booking stays. Meanwhile someone else may be refused 9:30.

So write a booking in one **transaction**: a group of writes the database saves all together, or not at all. To commit is to save for good, and only then does anyone else see the rows.

{{figure: kofi-rows}}

When Kofi's 10:00 row is refused, the whole transaction is undone. His booking row and his 9:30 row go with it. If his server dies halfway, the database undoes it too. {{fig:kofi-rows}} shows his rows both ways.

In SQL, BEGIN opens a transaction. COMMIT saves it, and ROLLBACK undoes it.

```sql
BEGIN;
INSERT INTO bookings (owner, room, starts, ends) VALUES ('Kofi', 'Fern', ...);
INSERT INTO slots VALUES ('Fern', 'Tue 09:30', ...);
INSERT INTO slots VALUES ('Fern', 'Tue 10:00', ...);   -- refused
ROLLBACK;                                              -- nothing of Kofi's is kept
```

One more rule: rows go in the order of their slots, earliest first. Otherwise two bookings could each hold a row the other needs, and both would wait for ever.

Here's the rule at work. Maya's transaction inserts 10:00 and hasn't committed yet. Kofi's inserts 9:30, then reaches 10:00 and waits, since the database can't yet tell whether Maya's row will stay.

{{figure: wait-order}}

Maya commits, Kofi's 10:00 is refused, and his transaction is undone. Since both go in one order, whoever reaches the shared slot second simply waits.

It costs little. A booking holds its rows until it commits, and even a whole day is {{slots_per_room_day}}, so that's quick.

Maya's booking went through. But her Wi-Fi drops the answer on its way back.

## Step 5: Make one click one booking {#double-click}

Maya's booking commits. But the answer is lost on the way back, and her laptop sends the same request again.

> Think first: Maya's booking went in, but her laptop never heard. It sends the request again. What should it get back?

Follow the retry in {{fig:lost-reply}}. It reaches a server, which inserts Maya's slots again. Her own 10:00 row refuses them. So she's told Fern is taken, books Birch, the room next door, and now holds two rooms.

{{figure: lost-reply}}

The retry should get back the booking the first try made. The server just has to know it's the same request.

| Option | Verdict |
|---|---|
| Grey out the button after one press | Breaks: the network retries on its own, long after the button |
| Check whether Maya already holds Fern at that time | Breaks: a read then a write again, so two retries both see nothing yet |
| A tag that stays the same on a retry, unique with the owner | Our pick |

When Maya opens the booking form, her laptop makes a request tag, a long random string. Every click and every retry from that form sends the same tag. Changing the room or the time makes a new one. The tag is an **idempotency key**: a tag a client sends with a request, the same on every retry, so the server acts once.

The booking row stores the tag, with a unique constraint on owner and tag. And the booking row goes in first, before any slot. A retry's insert meets the tag, so the server stops, reads the booking that tag made, and returns it.

The tag must come first. If slots went first, the retry would meet Maya's own 10:00 slot, and the server couldn't tell it from Kofi's clash.

{{figure: attempt}}

Two retries can land on two servers at once. They meet on the tag row too: one waits for the other to commit, then finds the booking. If the first try was refused and undone, its tag went with it, so the retry simply tries again.

The cost is one more column and key on each booking. The tag lives as long as its booking, so nothing grows on its own.

Maya now holds Fern from 10:00 to 11:00. She wants to move the meeting to the afternoon.

## Step 6: Move or cancel without losing the room {#move}

Maya moves her meeting to the afternoon, 14:00 to 15:00. But Kofi already holds 14:30 to 15:30. Whatever happens, she mustn't end up with nothing.

> Think first: Maya moves her meeting to a time that turns out to be taken. What should she hold afterwards?

| Option | Verdict |
|---|---|
| Cancel, then book the new time | Breaks: Lena, a colleague, takes 10:00 in between, 14:30 is refused, and Maya has neither |
| Book the new time, then cancel the old | Breaks: a move to 10:30 is refused by Maya's own 10:30 slot, and a server that dies in between leaves her two meetings |
| One transaction, checked against the booking's version | Our pick |

{{figure: move-case}}

Do the whole move in one transaction. It first updates the booking row to the new time. Then it deletes the slot rows of the old time, and inserts the new ones in slot order. Kofi's 14:30 refuses a new row, so all of it is undone.

Maya keeps her morning, and sees the afternoon as it is now. {{fig:move-case}} shows both ways. Old rows go first, so a move onto part of its own time never refuses itself.

Deleting first has one catch. A move can get stuck against another booking, each waiting on a row the other holds. The database undoes one, and the server runs it again. Go deeper walks through a case.

Later, Maya tries again from Fern's screen, and moves the meeting to 16:00 to 17:00. At that same moment, her laptop, still open on an old page, sends a move to 17:00 to 18:00. Each move deletes the old rows and inserts its own. She ends up holding both times, and her booking names only one.

That's two changes to one booking at once. So each booking carries a version number. The update that opens every change matches only where the id, the owner and the version all agree, and adds one to the version. If no row matches, the change stops there, and its whole transaction is undone.

```sql
UPDATE bookings
SET starts = 'Tue 16:00', ends = 'Tue 17:00', version = version + 1
WHERE id = :id AND owner = 'Maya' AND version = 1;
-- no row changed? Someone changed it first: refuse, and send it as it is now
```

This is **optimistic locking**: a version number on a row, checked on every change, so a change made from an old copy is refused. Nobody holds a lock while a person decides.

{{figure: two-changes}}

The screen gets there first and raises the version. The laptop's update finds the version moved on, so it's refused and shown the meeting where it is now. Naming the owner in the same test means only Maya can change her booking.

A move can also work while its answer is lost. The retry carries the old version, so the check refuses it. The server then reads the booking, and if it already shows the time asked for, it answers yes.

A cancel works the same way. In one transaction, it marks the booking cancelled and deletes its slot rows. It keeps the booking row and its tag, so a late retry of the first Book finds the tag and books nothing. A second Cancel finds the booking already cancelled, and says so.

The cost: a move holds both the old rows and the new until it commits. If the new time is taken, or the booking changed meanwhile, Maya sees the latest and picks again.

Fern's wall screen should show each of these changes within a second or two. So far it only learns of them when it next asks.

## Step 7: Show a booking on the wall screen at once {#wall-screens}

A booking should show on Fern's screen, and on any laptop showing Fern's Tuesday, within a second or two.

> Think first: Fern's screen must show Maya's booking within a second or two. How does it find out?

The simplest way is polling: each screen asks for its day every so often. Every {{screen_refresh_s}} is cheap, but a booking can take that long to show. Every {{fast_poll_s}} looks instant, and that's {{poll_fast_qps}} from the screens.

{{figure: load@polling}}

That's {{fast_poll_load}} of the {{read_capacity}} one copy takes, as {{fig:load}} shows, nearly all of it to say nothing changed.

| Option | Verdict |
|---|---|
| Poll every {{screen_refresh_s}} | Breaks: cheap, but a booking can take that long to show |
| Poll every {{fast_poll_s}} | Works at a cost: it fits, but spends {{fast_poll_load}} of a copy on "nothing changed", and leaves little room to grow |
| Tell the screen when its room changes, and refresh slowly too | Our pick |

Fast polling would work. Telling the screen gives back half a copy, and shows a booking sooner. So a push server holds one open connection to each wall screen, and to each laptop showing a room's day. This is **server push**: the server tells a client that something changed, over a connection the client keeps open.

After a booking commits, the booking server sends the push server a short note: Fern, Tuesday changed. The push server passes it to every screen and laptop showing Fern's Tuesday. Each one fetches the day again, from the main database. {{fig:screen-note}} follows the note.

{{figure: screen-note}}

The note carries no booking, only which day changed. So a late or repeated note does no harm: the fetch always gets the day as it is.

Notes can still go missing. So each screen also refreshes every {{safety_refresh_min}} on its own, which costs almost nothing. If the push server is down, bookings carry on, and screens are up to {{safety_refresh_min}} behind.

A screen that's behind is never a danger. Say Fern's screen missed the note for Maya's booking, and still draws 10:00 free. Kofi presses Book on it. His insert meets Maya's 10:00 row and is refused, and the screen gets Fern's real day.

{{figure: stale-screen}}

So a stale screen can cause a refused booking, never a double one, because the database decides.

One gap is left. The note goes out after the commit. If the booking server dies between the two, the note is lost, and Fern's screen waits for its slow refresh. Maya's mail, next, has the same gap.

## Step 8: Mail the owner after every change {#mail}

Maya gets a mail for every booking, move and cancel. A mail sender that's down mustn't stop anyone booking. No mail may be lost, and every change must reach the push server.

> Think first: Maya's booking commits, then the server dies before it sends anything. How do her mail and Fern's screen still hear?

{{figure: server-stops}}

| Option | Verdict |
|---|---|
| Send the mail inside the booking request | Breaks: if the mail sender is down, the booking waits or fails |
| Send the mail and the note after the commit | Breaks: a server that dies in between loses both, and Maya never hears |
| A change row in the booking's own transaction, read by a relay | Our pick |

Write the change down with the booking. In the same transaction, the server inserts a change row. It holds a change id, the kind of change, the booking id, the owner, and the old and new room and times.

{{figure: change-rows}}

If the booking commits, so does its change. If it's undone, so is the change. So every change row is a change that happened, and every change that happened has a row.

This is a **transactional outbox**: a table of changes written in the same transaction as the data, and sent on by a separate reader.

That reader is the relay, a small worker. A few times a second, it asks for every change row not yet marked sent. An index on those rows, a sorted list the database keeps, makes the ask cheap.

The relay puts each row on a change feed, then marks it sent. A feed is a log of messages that readers work through at their own pace, such as Kafka.

{{figure: change-path}}

If the relay restarts, it reads the unsent rows again. So a change may go out twice, but never zero times. Changes to different bookings can go out in any order. Each names its booking and its old and new times, so it stands alone.

Two readers take the feed. The push server sends a note to each room a change touches: a move from Fern to Birch tells both. This replaces the note the booking server sent in step 7. And a notifier, a worker that turns changes into mails, mails the owner.

{{figure: mail-once}}

The notifier keeps the id of each change it has mailed, and skips a repeat, as {{fig:mail-once}} shows. If it dies after mailing but before keeping the id, that one mail goes twice. That's rare, and the mail sender can drop it too, since the notifier passes it the change id.

If the mail sender is down, the notifier waits and retries, and bookings carry on. If the feed stops, changes wait in the table, and screens fall back to their slow refresh. Sent rows are deleted after a few days, so the table stays small.

We pay with a table, a relay and a feed to run. Mails and notes come a moment after the commit, not with it.

The database is now the one place a booking lives. If its main machine fails, does Maya's booking survive?

## Step 9: Keep bookings when the database fails {#main-copy}

The database's main machine takes every write. It keeps a copy on another machine, filled in the background, as most databases do by default. Maya is told Fern is hers. A moment later, the main machine fails, before the copy got her booking.

> Think first: Maya was told yes, and the main database machine failed a moment later. What must already be true for her booking to survive?

The copy takes over without her 10:00 row. Kofi books 10:00 at the screen, and Fern is double booked, as {{fig:machine-fails}} shows.

{{figure: machine-fails}}

| Option | Verdict |
|---|---|
| Copy in the background | Breaks: the last bookings before a failure are lost, and their slots can be sold again |
| Wait for a copy before answering | Our pick |

So a commit waits until a copy has the booking, before Maya is told yes. That's **synchronous replication**: a commit that waits until a copy of the database has it. The copy that takes over already holds her 10:00 row, and refuses Kofi.

We keep two copies and wait for either, so one copy down doesn't stop bookings.

The switch to a copy is a failover. Every booking anyone was told about is on at least one copy, so we compare both, and the one furthest ahead takes over. If one can't be reached, we wait for it. Bookings pause, but none is lost.

The old main is cut off first, so it can't take a write if it wakes up. The other copy then follows the new main.

If the main fails after the commit but before the answer, Maya's laptop can't know which. It retries with the same tag, and either finds her booking or books it now.

Reads all go to the main, so a fetch after a note always sees the booking.

The cost: each commit waits for one round trip to a copy. At {{peak_write_qps}}, that's nothing. If both copies are down, the main stops taking bookings rather than risk them, while people can still see their days.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one booking on a normal day: Lena books Birch, from 11:00 to 12:00.

{{figure: flow-book}}

1. Lena opens the booking form for Birch, and her laptop makes a request tag. She presses Book, and the tag goes with the request.
2. The load balancer passes it to either booking server.
3. In one transaction, the server inserts the booking row with Lena and her tag, then the slot rows 11:00 and 11:30 in order, then a change row.
4. The commit waits until a copy has it.
5. The server answers Lena with her booking, and her laptop draws it.

The second is that change reaching Birch's screen and Lena's mail.

{{figure: flow-change}}

1. The relay reads the new change row and puts it on the change feed.
2. The push server tells Birch's screen that Birch's Tuesday changed.
3. Birch's screen fetches its day, and draws 11:00 to 12:00 as taken.
4. The notifier mails Lena, and records the change id it sent.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the clash, not on load. The numbers take a minute: writes and reads are small, so one database will do. Then let the simple design fail in front of the interviewer, and fix it.

| Minutes | What to cover |
|---|---|
| 5 | Scope: hours and slots, who may change a booking, how up to date |
| 5 | Steps 1 and 2: free times as gaps, a first booking |
| 12 | Steps 3 and 4: the slot key, and all or none |
| 10 | Steps 5 and 6: retries, moves and cancels |
| 10 | Steps 7 and 8: screens and mail |
| 5 | Step 9: a failover |

Say what the loser sees each time: Kofi gets Fern's day as it is now, never a silent failure.

Expect a push on one of these. Each is answered under Go deeper.

- Two owners swap times at the same moment. What happens?
- The push server restarts. What do the screens do?
- How do you store times, and what does a clock change do?
- What if the directory is down?
- What if one database stops being enough?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table and one person, then let a second person break each step.

1. Free times are the gaps between bookings, worked out on each read.
2. Reading, then inserting, leaves a gap, so two people both get yes.
3. A slot row per half hour, unique on room and start, lets the database refuse the second.
4. One transaction per booking, rows in slot order: every slot or none.
5. A request tag, stored first, lets a retry find its booking.
6. Moves and cancels run in one transaction, checked against a version.
7. A push server tells screens and laptops, and a slow refresh catches what it misses.
8. A change row in the booking's transaction feeds the screens and the mail.
9. A commit waits for a copy, so a failover keeps every booking.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Two owners swap times {#swap}

Slot order keeps two new bookings from waiting on each other. A move deletes before it inserts, so it can still get caught, and a swap shows it plainly. Maya holds Fern at 16:00, Kofi holds 14:30, and both press Move at once to swap.

{{figure: swap}}

Each move deletes its own old rows. Then Maya's inserts 14:30 and waits for Kofi's delete to commit, while Kofi's inserts 16:00 and waits for Maya's.

That's a **deadlock**: two writes, each waiting for a row the other holds, so neither can go on.

The database spots the loop and undoes one, say Kofi's. His 14:30 row comes back, so Maya's insert is refused. The server runs Kofi's move again, and 16:00 is still Maya's, so that fails as well. Both keep their old times.

A move racing a new booking is caught the same way, and the same retry settles it. A true swap needs one owner to free a time first, or one transaction that changes both bookings, which our owner-only rule doesn't allow.

### The push server restarts {#reconnect}

When the push server restarts, every screen loses its connection at once. Each reconnects and fetches its day, in case it missed a note. That's {{rooms}} asking in one moment: {{reconnect_reads}}, against the {{read_capacity}} one copy takes.

{{figure: reconnect}}

So each screen waits a random time before it fetches, spread over {{screen_refresh_s}}. That's {{screen_reads}}, as {{fig:reconnect}} shows: the same as slow polling. A screen that's back but hasn't fetched yet is a little behind, which is safe.

Run the push server on several machines, each holding some of the connections. Every machine reads the whole feed. Losing one machine sends only its screens back, and they spread their fetches the same way.

### Time zones and clock changes {#clock-change}

Store every time in UTC: one clock with no time zone and no clock changes. Each building has one zone. A screen or laptop turns UTC into the building's time only to draw a day.

Take Harbour. Its offset, how far its clocks run ahead of UTC, is an hour in winter and two in summer.

In March, Maya books a Tuesday in April at 9:00. Turned into UTC with March's offset, it shows an hour late in April. Turned with the offset of the booking's own date, it shows at 9:00. {{fig:clock-change}} sets the two side by side.

{{figure: clock-change}}

Clocks change at night, outside the bookable hours. So a bookable day never loses or repeats an hour. Storing the building's local time would also work here, and it survives a change to the zone's rules. What goes wrong is converting with today's offset.

### When the directory is down {#directory-down}

The directory only checks badges, and gives owners' mail addresses. A laptop booking carries on, since the sign-in already names the person. A badge tap at a screen gets a clear error with nothing written, and the screen asks the person to book on a laptop. The notifier waits for an address, and sends the mail late rather than never.

### When one database is not enough {#grow}

The data stays small: every slot row for the years we keep comes to {{storage_total}}.

Say rooms and people grow {{grow_factor}}. Even with screens asking every {{screen_refresh_s}}, the busiest moment is {{grow_read_qps}} and {{grow_write_qps}}. One database still holds that.

The first strain is the restart from above: every screen comes back at once, now {{grow_reconnect_reads}}. So spread the fetches over {{safety_refresh_min}}, the lag a screen already accepts when the push server is down. That's {{grow_spread_reads}}.

Only then do reads move to a copy. A laptop that reads a day a moment old is fine, since the insert still meets the main's key. Fetches after a note stay on the main.

Writes can then split by building. Two rooms never share a slot, so each building's rooms can live on their own database, with the key and the transactions unchanged.

A move between two buildings on different databases is the one thing that gets harder. It books the new time first. That transaction also writes a change row asking to cancel the old booking, and a worker retries the cancel until it lands. For a moment, Maya holds both.

### Other ways {#other-ways}

Some databases can refuse overlapping time ranges directly, such as PostgreSQL, a common open-source database, with its exclusion constraints. One row per booking, and the database checks that no two of a room's ranges overlap. It saves the slot rows, but ties the design to that database's feature.

Ten-minute slots work the same way, with three times the rows. That's still small.

Recurring bookings send each date through the same transaction. Either every date is booked or none is, or each date is booked on its own and the clashes are listed for the owner.
