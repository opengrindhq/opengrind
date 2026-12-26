## The question {#question}

A cloud operator owns hundreds of thousands of servers, disks and network devices, in buildings across the world. For each one it must know where it is, what it's for, and who pays if it breaks. Design the system that keeps that record, from the day a device arrives to the day it leaves.

{{figure: question}}

We'll follow one machine through its whole life. Server 4417 arrives in Dublin on a truck. Lena, a technician, puts it in rack B12, and it joins the photo store, the service that keeps users' photos. It breaks, it's moved by mistake, it grows old, and it leaves.

Keep one thing in mind. The record and the building are two separate things. When Lena moves a server and scans nothing, nothing in our system changes.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many devices, and at how many sites? | About {{devices}} at {{sites}}. Of those, {{servers}} are servers. Most of the rest are disks inside them. |
| Do we track every cable and screw? | No. Track what holds data, carries a warranty or costs real money. |
| Who knows whether a server is safe to switch off? | The team whose service runs on it. Their service can be asked to stop using a server, and says when it has. |
| How do technicians work? | With a handheld that scans barcodes. Signal is poor in some rooms. |
| Can a disk that held customer data leave the building? | Only once it's wiped or destroyed, with proof for that very disk. |
| How long do we keep records of old hardware? | For good. Auditors ask years later. |

So the system must do five things:

- Register new hardware on arrival, and notice what didn't arrive.
- Say where any device is, what it's for, and when its warranty ends.
- Repair a device without leaving its service short.
- Find out when the record and the building disagree, and fix it.
- Let no disk leave with data on it, and account for every device bought.

A planned repair never takes a service below what it needs at its evening peak. A wrong place shows up within hours on a running server or switch. On one that's switched off or on a shelf, it shows up within a month.

We're not choosing what hardware to buy, or moving a service's work between servers: the service does that when we ask. And we're not watching for faults. A monitoring system tells us when a part fails.

## The numbers that matter {#numbers}

Take the worst minute. Every technician at every site is scanning, and every server and switch sends its hourly report at once. That comes to {{peak_writes}}. One database takes about {{db_writes}}.

So one database holds everything, with room to spare. No step here adds a part for speed. Every part is there to keep the record true.

{{all-numbers}}

## Step 1: Give each device a number and a row {#tag-row}

Lena opens a box and finds a grey server. There are thousands exactly like it. When it breaks, someone must know which one it is, and who pays for the repair.

> Think first: Lena unpacks a server that looks like thousands of others. What do we stick on it, and what do we save?

Stick on a barcode with a number of our own, 4417. That's an **asset tag**: a sticker whose number leads to the device's row in our table.

{{figure: tag-row}}

The sticker in {{fig:tag-row}} holds only the number. The rack and the role will change, and a sticker that shows them is wrong until somebody walks over to replace it. So everything that can change is in the row.

```sql
-- one row per device
INSERT INTO devices (tag, maker, serial, model, place, role, warranty_end)
VALUES (4417, 'Norvik', 'SN-7731', 'storage server', 'dock, Dublin', NULL, '2027-03-04')
-- this maker and serial already has a row? Then add nothing.
ON CONFLICT (maker, serial) DO NOTHING;
```

The role is what the server is for, such as "photo store". It's empty for now.

The maker's serial number alone won't do as our number, since two makers can use the same one. Maker and serial number together are unique, so registering a device twice finds the row that's already there.

A disk is too small for our sticker. It keeps its maker's barcode, and the table finds its row by maker and serial number. In this story we call a disk by the last two digits of its serial number, such as disk 88.

The handheld talks to one program of ours, the asset service. It checks each change, then saves it in the database. That's the whole system so far.

The cost is that a number means nothing without the table, and a row is only as true as its last change. And we have a row for every box somebody scans. Nothing tells us about a box that never came.

## Step 2: Notice the box that never arrived {#receive}

We ordered 40 servers, and 39 are in the truck. Lena scans 39 boxes and gets 39 rows. Everything looks fine, and we pay for 40.

> Think first: We ordered 40 servers and the truck holds 39. How does our system notice?

A box that never came makes no scan. So something must exist before the scan, for its absence to show.

| Option | Verdict |
|---|---|
| Make a row when a box is scanned | Breaks: a missing box makes no row, so nothing shows it's missing |
| Count the boxes against the order | Works at a cost: it shows that one is missing, but not which, and it misses a swapped box |
| Make the rows from the supplier's list, and scan against them | Our pick |

Before the truck comes, the supplier sends a list of every serial number it shipped. That list is called an **advance shipping notice**. We check it against the order, then save a row for each device on it.

Each row gets a state, a word for where the device is in its life. These start as "expected". They have a serial number, and no number of ours yet. The order gives them their warranty dates.

At the dock, Lena sticks on a tag and scans it together with the server's serial number. That fills in our number, and changes the row from expected to received.

{{figure: dock-list}}

When she closes the delivery in {{fig:dock-list}}, one row is still expected. We tell the supplier that day which one, and don't pay for it.

A box that's on no list still gets a row, but in the state "on hold", and nobody may install it until the order is sorted out.

The list also names the disks inside each server, which nobody unscrews at the dock. They're received with their server, and its tests check them in step 5.

The cost is that we lean on the supplier's list. When it's missing or wrong, we count against the order, and scan each serial number by hand.

Server 4417 is received. It's on the dock, about to be rolled away to one of thousands of slots.

## Step 3: Record what holds each thing {#place}

Lena rolls 4417 to rack B12. Its 12 disks go with it. The record must now say where all 13 things are.

> Think first: Server 4417 goes into rack B12 with 12 disks inside it. What do we save, so that moving it later is easy?

| Option | Verdict |
|---|---|
| Type the place as text | Breaks: one person writes B12, another writes B-12, and a search finds half |
| Write the rack on every row, disks included | Works at a cost: moving one server means changing 13 rows, and a missed one is now wrong |
| Save what holds it, with two scans | Our pick |

Save a thing's place as the one thing that holds it. Racks, slots, shelves and carts get barcodes, numbers and rows too.

Lena scans 4417, then the label of slot 20. 4417's place is now the number of slot 20's row. Disk 88's place is "in 4417", so it needs no scan of its own.

{{figure: holders}}

To find disk 88, walk up the rows in {{fig:holders}}: server 4417, slot 20, rack B12, Dublin. Places that sit inside each other like this are a **location hierarchy**. Move the server to another rack, and one row changes. Its disks come along.

A cart is a holder too, so a server on its way still has a place.

A slot holds one server, and the table enforces that. Say the record already has another server in slot 20. The handheld tells Lena which one. If she says it's gone, its place becomes "to be found", and someone gets a task to look for it.

The cost is two scans for every move, and it only works if people do them. And each scan overwrites the place that was there before.

## Step 4: Keep every change, not only the latest {#history}

Next morning, Omar puts server 4471 into rack D07. Its sticker is scratched, so he types the number, and types 4417. Now the record says 4417 is in D07. Its true place has been overwritten.

> Think first: Omar's typing mistake put 4417 in the wrong rack. How do we find out where it really was?

Nobody can correct the row by hand, since nobody knows the right place. A second column for the previous place covers one mistake. After two, the true place is gone again.

So save every change as a new line, in a history table that we only add to. A line says which device, what changed, who did it, when, and whether it was scanned or typed. Lena and Omar each sign in to their handheld, so the line knows who. The device's row stays, as the quick answer.

> Know first: a **transaction** is a group of writes that the database treats as one. Either all of them are saved, or none.

```sql
-- Lena scans 4417 into slot 20: the line and the row, together
-- 9020 is the number of that slot's own row
BEGIN;
INSERT INTO history (tag, what, new_value, who, how, at)
VALUES (4417, 'place', '9020', 'Lena', 'scanned', now());
UPDATE devices SET place = 9020 WHERE tag = 4417;
COMMIT;
```

{{figure: row-and-log}}

Now anyone can read the lines in {{fig:row-and-log}}, where the place is looked up and shown in words. The typed one is the one to doubt. Someone walks over, finds 4417 in B12, and scans it. That adds a third line, which puts the row right.

An old line is never edited or removed. The database enforces that: the account our programs use may add lines to that table and read them, and nothing else.

If a row is ever in doubt, we can work it out again from its lines. Treating the lines as the truth, and the row as what they add up to, is called **event sourcing**. From here on, every change goes this way: place, role, state and warranty.

It costs two writes for each change, and a table that only grows. A device changes a few times a year, so the table stays small.

We know where 4417 is, and how it got there. Nothing says whether it's ready for work.

## Step 5: Give a server a role only when it's ready {#ready}

The photo store is short of servers. It sees 4417 in a rack and starts using it. But nobody has tested it, and one of its 12 disks was knocked loose in the truck.

> Think first: Server 4417 is in its slot, and the photo store wants it now. What must be true first, and who checks?

Give each device a state, and list the moves that are allowed. A list of states with the only moves allowed between them is a **state machine**.

{{figure: life@ready}}

Lena's scan into slot 20 made 4417 racked. In {{fig:life}}, racked becomes ready only when the tests pass. 4417 starts a small test program over the network. It must find all 12 disks that the supplier listed.

Here it finds 11. So 4417 stays racked and gets a repair ticket, a row that follows one repair to its end. Someone pushes the loose disk in, the tests pass, and 4417 is ready.

Only a ready server may go live, which means in use. The same move sets its role.

```sql
-- the photo store asks for 4417
UPDATE devices SET state = 'live', role = 'photo store'
WHERE tag = 4417 AND state = 'ready';
-- 1 row changed: it's yours. 0 rows: somebody else has it.
```

The check and the change are one step. Two services may ask for 4417 at the same moment. If each first read the state, then saved its role, both could read "ready" and both would take it.

Here, the database runs one update first, and the second finds nothing to change. Only the one that changed the row adds a line.

The states guard the place too. A scan that would move a live server to another slot is refused. So Omar's typing mistake can't happen to a server in use. To move one on purpose, take it out of service first.

A live server that stops serving moves to broken.

The cost: the list of moves must cover odd cases, or people will work around it.

4417 is live, and holds users' photos. Two years later, one of its disks fails.

## Step 6: Empty a server before anyone touches it {#drain}

Disk 88 has failed. 4417 is still live, serving photos from its other 11 disks. But the disks sit under the lid, so to change one, Lena must switch the whole server off.

> Think first: Disk 88 has failed, and Lena is ready to switch 4417 off. What must happen before she does?

| Option | Verdict |
|---|---|
| Pull it at 3 in the morning | Breaks: quiet isn't empty. An upload going to it still fails, and it may hold the last good copy of a photo |
| Copy everything off it first | Works at a cost: 11 full disks take about {{copy_days}} to copy, for a repair of {{repair_min}} |
| Ask its service to stop using it, and wait for "empty" | Our pick |

Monitoring reports the failed disk, and a ticket opens. There's one open ticket per server, so a repeated alert joins the one that's there. A repair worker, a program of ours, moves the ticket along a step at a time. It saves each step, so after a restart it carries on from there.

Several copies of the worker run. A step is saved only if the ticket is still at the step before, so two copies can't both move it on. If one hangs, another takes its ticket after {{worker_idle}}, and the late save changes nothing.

The worker asks the photo store to stop using 4417. The photo store sends its reads and uploads elsewhere. It checks that every photo on 4417 has enough copies on other servers, then answers "empty".

Moving the work off a server so that it can be switched off is a **drain**. Now 4417 is safe to pull.

{{figure: life@drain}}

Lena takes the ticket on her handheld at the door, where there's signal. That marks 4417 out for repair. In the rack, 4417 and its neighbour look the same, so she scans the server's own sticker. The slot's label only says what should be there.

{{figure: pull-light}}

In {{fig:pull-light}}, the handheld is green only for the server on its ticket. That check needs no signal.

She scans disk 88 into a locked bin, and the new disk into 4417. Then 4417 takes the tests from step 5 again, and is ready. The worker tells the photo store to use it again, and it's live. Until it's told, the photo store leaves 4417 alone, even if it's switched on.

4417 keeps its role all this time, so no other service may take it while it's ready. The update from step 5 gets one more condition: the role is empty, or it's the role of the service that asks.

The ticket also shows disk 88's own warranty. It's still covered, so the maker pays for the new one.

The cost is that we wait for another team's service. If it hasn't answered within {{drain_limit}}, the ticket calls that team. It never goes ahead without the answer: silence can mean that 4417 is still in use, or that the photo store is already in trouble.

This makes one repair safe. It says nothing about ten at once.

## Step 7: Limit how many are out at once {#budget}

The maker recalls a power part. It's in all 12 of the photo store's servers in Dublin, and that group needs 9 at its evening peak. Each repair looks safe by itself. Twelve together switch the photo store off.

> Think first: All 12 servers in the group need a new part, and 9 must be running every evening. How do we schedule the repairs?

A group is the servers that one service runs at one site. Give the group a limit. It needs 9, and we keep 1 more for a surprise. So 10 must stay live. A planned repair may take a live server out only if 10 are still live without it.

A limit on how many servers planned work may take out is a **disruption budget**. The photo store's team sets the 9.

{{figure: group-of-12}}

{{fig:group-of-12}} works it through. Server 4409 is already broken, so 11 are live.

- 4417 asks. 10 would be left, so it gets a turn. Its disk and its power part are changed in one visit.
- 4425 asks. 9 would be left, so it waits.
- Then 4430 breaks by itself. Now 9 are live, and the evening peak still fits. That's what the extra one was for.

No live server is taken out again until 11 are live. But 4409 and 4430 need no turn. They serve nobody, so repairing them can only help.

They still go through "being emptied", with no count, and wait for the photo store's "empty". Their disks may hold the last good copy of a photo.

The check must hold when two tickets ask at the same moment. If both count 11 live, both start. So the worker counts and decides in one transaction, before it asks for 4417 to be emptied.

```sql
BEGIN;
-- lock the group's row: 10 must stay live
SELECT must_stay_live FROM groups
WHERE id = 'photos-dublin' FOR UPDATE;
-- count the live ones: 11
SELECT count(*) FROM devices
WHERE grp = 'photos-dublin' AND state = 'live';
-- 11 less this one is 10, so it may go
UPDATE devices SET state = 'being emptied'
WHERE tag = 4417 AND state = 'live';
-- and its line in the history
COMMIT;
```

`FOR UPDATE` locks the group's row: a second transaction that wants it must wait until the first is done. So the second ticket counts 10, and stays in the queue. We count the rows each time, so there's no separate counter that could drift.

4417 counts again when it's live, not when Lena closes the ticket. A new server counts from the day it goes live, so a replacement can join before the old one leaves.

The cost is time: a recall takes many turns, not one afternoon. And a repair that gets stuck keeps its turn, because its server really is missing. If we handed the turn on after a day, the next repair would take the group below 10. So a person is told about any ticket open longer than {{repair_late}}.

Lena trusts the record to send her to the right slot. So far, nothing checks that it's right.

## Step 8: Let running servers say where they are {#self-report}

Rack B12 loses power. Omar pulls out 4417 and its neighbour 4420 to reach a cable, and puts them back the wrong way round. He scans nothing. Both rows are now wrong, and no program of ours has run.

> Think first: Omar swapped two servers and scanned neither. What else could tell us where they are?

Telling people to always scan doesn't fix it. The one time somebody forgets, nothing shows it. We need a second witness, and the servers can be it.

Each rack has a switch, the box that joins its servers to the network. Its cables stay in the rack: the one from port 21 goes to slot 21.

Every hour, each running server reports its serial number and its disks' serial numbers. It also reports what it's plugged into: the switch's serial number, and the port. The switch reports itself the same way.

Every rack has a port 21, so the port alone isn't enough. The switch's own row says which rack it's in, and the port says which slot.

{{figure: two-slots}}

In {{fig:two-slots}}, 4417 reports the switch in B12 and port 21. That's slot 21, and its row says slot 20. A checker, another program of ours, compares each report with the row. If two reports in a row disagree, it opens a task: go and scan slots 20 and 21.

Lena's scan fixes both rows, and adds the lines. A check task like this may correct the place of a live server, which an ordinary scan may not. Here, someone was sent to look, and scans what's really there.

Comparing two records of the same thing, and settling where they differ, is called **reconciliation**.

Why send a person, and not just change the row? The report knows the cable, not the slot, and cables get swapped too. One swapped cable would move a server on paper that never moved. The report says that something is wrong, not what.

We keep only each device's latest report, with a count of how many in a row have disagreed. A year brings about {{reports_year}}, against {{changes_year}}. So reports stay out of the history. Servers that are out for repair are skipped.

The cost is a blind spot. If Omar moved the cables along with the servers, both reports match the old rows, and we miss the swap. The sticker scan in step 6 still catches it before anyone pulls the wrong server.

And a device that's switched off reports nothing.

## Step 9: Count what sends no report {#count}

The record says spare server 4502 is on Shelf 3 in the Dublin storeroom. It's switched off. Someone took it weeks ago, and nothing has noticed.

> Think first: Spare server 4502 is switched off, so it sends no reports. How do we find out it's gone?

No alarm will come, since this server never reported. Someone has to go and look.

| Option | Verdict |
|---|---|
| Count everything once a year | Works at a cost: a server taken in January is noticed in December, when nobody remembers it |
| A radio tag on each device, and readers at the doors | Works at a cost: it sees things leave without a scan, but metal racks block some reads, so shelves still need counting |
| Count a few places every day | Our pick |

Each day, the service lists a few places where nothing is reporting. Those are the shelves and carts, and the rack slots with a broken server, a switched-off one, or none. Every such place comes up once a month. Counting a few places a day until each has had its turn is a **cycle count**.

Lena scans the label of Shelf 3, then everything on it. The handheld doesn't show her what should be there. If it did, she could tick 4502 without looking for it.

{{figure: shelf-count}}

When she finishes, the service compares, as in {{fig:shelf-count}}. Server 4511 is extra, so its place is fixed at once.

Server 4502 is missing, which opens a search. It starts with the last person in its history. Often the missing thing turns up as the extra thing on another shelf.

If it isn't found within {{search_days}}, its state becomes "missing", and finance is told. A device can go missing from any state, even on a truck. The row stays. If anyone ever scans 4502 again, it goes back to received, and is tested before it's used.

Is that too much work? About {{quiet_devices}} need one. With {{count_each}} for each, walking included, that's about {{count_hours}} a month at each site. So we can check every one, and needn't pick a sample.

The cost is people's time, and up to a month before we notice. A round also can't see the disks under a switched-off server's lid. Those are checked when it next starts, or when it's wiped.

The record now stays close to the building. After five years, 4417 has to leave it.

## Step 10: Let no disk leave with data on it {#wipe}

Server 4417 is retired. A wiping program runs on it, finds 11 disks, erases them all and reports success. But the record says 12. Disk 93 is dead, so the program never saw it, and it still holds photos.

> Think first: The wiping program says every disk it found in 4417 is erased. Can the server leave?

No. The list of disks to wipe must come from the record, not from what the program finds.

| Option | Verdict |
|---|---|
| Wipe the server, and mark the server as wiped | Breaks: a dead disk is skipped, and nothing says so |
| Encrypt every disk, and destroy its key, the secret that makes it readable | Works at a cost: it's fast and covers dead disks, but only if every disk was encrypted from day one and no copy of its key is left |
| Shred every disk | Works at a cost: safe, but a healthy disk could have been used again or sold |
| Wipe and check each disk on the record's list, and shred what fails | Our pick |

First, a new server goes live in the group, to replace 4417. Then 4417 takes its turn and is emptied, as for a repair, and its state becomes "retired".

While it's still in its slot, the program gives each disk its own erase command. That command also reaches the parts of a disk that programs can't see, which writing over the data would miss. The program checks that the disk reports success, and reads some of it back. Then it adds a line for that serial number: how, when, and whether it passed.

{{figure: disk-check}}

4417 may leave only when every disk the record puts in it has a passed line. In {{fig:disk-check}}, disk 93 has none, so 4417 is held.

Lena takes disk 93 out and scans it into the locked bin. It goes to the shredder, and two people scan it in. Disk 88 went the same way three years ago.

A disk that the program finds, and the record doesn't have, holds the server too. Making sure that data can't be read from a disk again, with proof, is called **data sanitization**.

Switches hold passwords and settings, so a switch is reset and checked, and gets its own line. At the door, every device is scanned once more. The light is green only if its row says it may leave.

The cost is time. A big hard disk takes about {{wipe_hours}} to erase, and 4417 keeps its slot until it's done. One dead disk holds up a whole server.

4417 is clean, and on a pallet by the door. Once it's on the truck, we can't scan it.

## Step 11: Account for every device we bought {#account}

A truck takes 30 old servers to the recycler. The recycler says it received 29. Years later, an auditor asks where each of the 40 we ordered went.

> Think first: Thirty servers left on a truck, and the recycler says 29 came. How do we know which one is missing?

Do step 2 in reverse. This time, we make the list.

1. Lena scans each server onto the truck. The driver signs for the list, and each row becomes "handed over". It isn't gone yet.
2. The recycler sends back the serial numbers it received. Only those rows become "gone".
3. The one left over is chased by its serial number, while the driver still remembers the trip.

If no list comes within {{confirm_days}}, a person is told to ask for it. An unbroken record of who had a thing at each moment is a **chain of custody**.

{{figure: life@account}}

Every device ends in one of a few named ways: recycled, sold, returned to its maker, shredded or missing. Each has its paper attached. We never delete a row.

{{figure: books}}

So the sum always works: everything we received is still here, on its way out, or ended in one of those ways. {{fig:books}} shows it for our order: 30, 6, 1 and 2 make the 39 that arrived. The recycler confirmed 29, so one is still handed over, and is being chased. The 40th never came, and we never paid for it.

The cost is keeping rows and papers for good. At a few changes a year for each device, that's cheap.

## The final design {#final}

Here's the whole system. All the tables are in one database, and the outside parties sit at its edges.

{{figure: map}}

Three flows run through it. The first brings a new server in.

{{figure: flow-in}}

The second replaces a disk.

{{figure: flow-repair}}

The third lets an old server go. This time it's the neighbour, 4420, whose disks all still work.

{{figure: flow-out}}

Here's what each table stores.

{{figure: stores}}

## In the interview {#interview}

Say early that one database takes the load. Then spend your time on the two hard parts: repairs that don't hurt a service, and a record that stays true.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's tracked, who says a server is safe to switch off, what may leave |
| 10 | Steps 1 to 4: a row, the supplier's list, places, the history |
| 5 | Step 5: states, and one update that hands a server over |
| 11 | Steps 6 and 7: emptying a server, and the limit for a group |
| 8 | Steps 8 and 9: reports, and rounds for what sends none |
| 6 | Steps 10 and 11: wiping, and the books |

Expect a push on one of these. Each is answered under Go deeper.

- Lena has no signal in the room. What can she still do?
- A replaced disk held data, and its maker wants it back. What now?
- The part to repair is the rack's switch. Who has to agree?
- A report and a scan disagree. Which one wins?
- The database fails in the middle of a repair. What happens?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one server, and added a part each time the record couldn't answer a question.

1. Which one is it? A sticker with a number, and a row.
2. What never came? Rows made from the supplier's list.
3. Where is it? The one thing that holds it.
4. How do we know? A line for every change.
5. Can it be used? States, and only the moves we allow.
6. Can it be switched off? Its service says when it's empty.
7. How many at once? A limit for each group, checked under a lock.
8. Is the record right? Running servers report, and people check the rest.
9. Can it leave? A passed line for every disk on record, and a list the other side confirms.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A handheld without signal {#no-signal}

Some rooms have no signal, and Lena still moves things there. So the handheld saves each scan on itself first, with an id and the time. It sends them when signal is back, and shows her how many are waiting.

{{figure: late-scan}}

A reply can get lost, as in {{fig:late-scan}}. The handheld then sends the scan again. The history allows each scan id once, so the second copy changes nothing.

A late scan can also arrive after a newer one. Say Lena scanned 4417 at 10:00 without signal, and Omar moved it at 10:30. Her scan arrives at 11:00.

The service orders them by when each was made. Her line goes into the history, and the row keeps Omar's place.

The handheld's clock may be wrong. So it also stamps the moment it sends, and the service shifts the scan by the gap to its own clock.

One thing is never decided without signal: whether a server may be pulled. A copy of the answer could be an hour old, so Lena takes the ticket at the door. From then on 4417 is out for repair, and nobody else can take the ticket or put the server back to work. All that's left to check at the rack is the number on the sticker.

### Warranty claims and replaced parts {#warranty}

A server and its disks can have different warranties. So a ticket looks at the row of the part that failed.

{{figure: warranty-dates}}

In {{fig:warranty-dates}}, server 4417 is covered for three years and its disks for five. Disk 88 fails after two, and the maker sends disk 51. Under these terms, a replacement gets what was left of the old part's warranty, not five new years. So disk 51's row ends on the same day as disk 88's.

A job lists the warranties that end in the next month, so nobody claims a week too late.

Makers usually want a failed part back. But disk 88 is full of photos, and too broken to wipe. So settle that when buying. Pay for terms that let us keep failed disks, shred them, and send the maker the proof.

### Repairing a rack's switch {#switch-repair}

One switch joins every server in rack B12 to the network. Take it out, and they all go offline together. So its repair needs room in every group with a server in that rack.

{{figure: switch-reach}}

The repair worker decides it in one transaction. It locks the row of every group in the rack, always in the same order. That way, two such repairs can't each hold a lock the other needs.

For each group, it checks that enough would stay live without its servers in B12. Either every group has room, and all these servers are taken out together, or nothing changes.

In {{fig:switch-reach}}, search has 4 servers in B12 and can spare 1. So this switch can never be repaired without help from the search team. The real fix comes earlier: when a server goes live, don't let one rack hold more of a group than the group can spare. Or put two switches in each rack, and pay for twice as many.

### When two witnesses disagree {#who-is-right}

A report says one thing and the row says another. Here's what the checker does with each case.

- **The report is older than the last scan.** Ignore it. Both get their time from the service's clock, so they can be compared.
- **A whole rack goes quiet.** That's its switch or its power, not twenty thefts. Open one ticket for the rack.
- **One server goes quiet for a day.** Its slot joins the next day's round, and someone looks.
- **A known port reports a serial number we've never seen.** Often it's an old server with a new main board, which came with a number of its own. The disks inside give it away. A person confirms, and the new number is added to the old row.

### If the database fails {#database-fails}

Our database going down doesn't stop the photo store. Servers keep serving without us. What stops is change: no new repair starts, and nothing leaves the building.

What we can't afford is to lose a write that we already answered. If "disk 93 shredded" is lost, so is the proof. If "4417 is being emptied" is lost, a second server could take the same turn.

So each write is also saved on a **standby**, a second copy of the database that takes over when the first fails. We answer only after the standby has the write.

The standby is in another site, so each write waits for a trip there and back. For a scan, nobody notices. Keep two standbys, and wait for either one, so that a dead standby doesn't stop every write. In a failover, the one with the latest writes takes over.

The old database may be cut off, and still running. So before the switch, both standbys stop accepting its writes. From then on it can't answer any. If only one standby can be reached, a person decides, since the other may hold newer writes.

During a failover, Lena can finish a repair she has started, and her scans wait on the handheld. She can't take a new ticket. The repair worker picks up each ticket at its saved step. Asking the photo store twice to stop using 4417 does no harm.

An administrator could still change the history by hand. So each night, the day's lines also go to storage where files can't be changed or deleted.

### Other ways {#other-ways}

**A database per site.** Each site could then work while cut off from the others. But hardware moves between sites, and one device could end up with two rows, or none. With load this small, one database is simpler.

**Moving a server between sites.** Treat it as steps 11 and 2, back to back. One site hands over a list, and the other receives against it. Wipe the disks first, as if the server were leaving for good.

**Disks that come out at the front.** Many servers let you change a disk while they run. The photo store then has to stop using only that one disk, and the group loses no server.

