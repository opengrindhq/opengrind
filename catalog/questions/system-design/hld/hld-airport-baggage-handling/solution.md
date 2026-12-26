## The question {#question}

You hand over a suitcase at the airport, and it rolls away on a belt. Hours later it should come out at another airport. In between, scanners read its tag at each place it passes. Design the system that says where each bag is, keeps it off the wrong aircraft, and notices when it goes missing.

{{figure: question}}

We'll follow three bags for one flight. Mina, Priya and Theo each check in a bag for Flight 412 to Oslo. It leaves from Pier B at 11:00, and its doors close at 10:40. {{fig:bag-path}} shows the way Mina's bag should go.

{{figure: bag-path@places}}

Here's one problem to keep in mind: Theo changes his mind at the gate, and doesn't fly. When the doors close, our record says every loaded bag has its passenger on board. Could Theo's bag still be in the aircraft? Step 10 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many bags, and how many scans for each? | About {{bags_per_hour}} in the busiest hour. Each is scanned about {{scans_per_bag}} on its way through. |
| Do we steer the belts? | No. The belts have their own controls. They may ask us which flight a bag is for. |
| Who knows which passengers are on a flight? | The airline's system. It tells us when a passenger is taken off, and sends the full list when asked. |
| May a bag fly without its passenger? | Not if the passenger stayed behind. A bag that we delayed may follow later, after an extra security check. |
| When should staff hear that a bag is missing? | Within minutes, while there's still time to find it. |
| If our system is down, does the flight wait? | Loading must go on. But the aircraft doesn't leave until its bags are matched to its passengers. |

So the system must do six things:

- register each bag at check-in, with its passenger and flight;
- say where any bag was last seen, and when;
- let a bag be loaded only on its own flight;
- tell staff about a missing or mismatched bag;
- keep tracking when a scanner loses its link;
- tell the next airport which bags are coming.

We're not steering the belts, paying passengers for lost bags, or doing the security screening. We only store whether a bag was cleared.

## The numbers that matter {#numbers}

Two numbers decide the shape of this design. Every scan in the busiest hour, written twice, comes to {{peak_writes}}. One database takes about {{db_writes}}.

So one database holds everything, with room to spare. No step here splits data, or adds a part for speed. Every part is there to keep the record true.

That's the hard part. A scan says where a bag was seen, not where it is. A bag that falls off a belt sends nothing. And one wrong yes at the aircraft puts a bag in the hold whose passenger stayed behind.

{{all-numbers}}

## Step 1: Give the bag a number at check-in {#register-bag}

Mina hands over a black suitcase. There are hundreds like it. Anyone who picks it up later must learn whose it is, and where it goes.

> Think first: Mina hands over a black suitcase. What do we put on it, and what do we save?

The check-in desk prints a paper tag with a number, as a barcode. Then it saves one row in a table: bag 4821, passenger Mina, Flight 412.

{{figure: tag-row}}

Everything else is looked up by that number. A bag's number is often called its **license plate**. Like a car's, it means nothing by itself, and points to a record that does.

The tag also shows the flight in print, for people to read. But the row decides.

Suppose the barcode held the flight, and Mina is moved to a later one. The bag would still say 412, and it's already on a belt. With a number, we change the row, and nobody has to find the suitcase.

The desk saves the row before the bag goes onto the belt. If its request is sent twice, the second one finds the row already there and changes nothing.

```sql
INSERT INTO bags (tag, passenger, flight, state)
VALUES (4821, 'Mina', 412, 'registered')
ON CONFLICT (tag) DO NOTHING;
```

The cost: a scanner that can't reach the table can read the tag, and still not know the flight. Step 9 comes back to that. And so far we know whose bag it is, but not where it is.

## Step 2: Update where the bag was last seen {#last-seen}

Mina asks at the desk where her bag is. The row has no place in it. But scanners stand at fixed places: check-in, screening, which is the security check, and each pier, the arm of the building where aircraft park.

> Think first: The scanner at Screening reads tag 4821 at 9:40. What should the row say after that?

When a bag passes, the scanner sends the number, the place and the time. The server, our program that all the devices talk to, writes the place and time into the bag's row.

```sql
UPDATE bags
SET last_place = 'Screening', last_read = '9:40'
WHERE tag = 4821;
```

{{figure: bag-path@seen}}

Look at the bag in {{fig:bag-path}}. It has left Screening, and no scanner has read it since.

So the row says "last seen at Screening, 9:40". It never says "is at Screening". A worker who walks to Screening a minute later won't find it.

This is the bag's **last known location**: the last place that saw it, and when. Staff screens show it in those words, always with the time.

Would a radio tracker in every bag do better? It needs a device and a battery for each bag. Indoors it gives a rough position, when the next belt is a few metres away. Scanners at the right places are enough.

The cost is that a place is only as fresh as the last scan. More scanners shorten the gaps, and each one costs money. There's a second problem: each scan overwrites the one before.

## Step 3: Keep every scan, not only the last {#scan-log}

A tag is torn, so a worker types its number, and gets one digit wrong. Now bag 5530 shows Pier D, where it has never been. Its true place, from a minute before, has been overwritten.

> Think first: A mistyped scan put bag 5530 at Pier D. How do staff find out where it really was before that?

Nobody can correct the row by hand, because the old place is gone. So keep every scan. Each one becomes a new line in a log, a table we only add to. The bag's row stays, as a quick answer to "where is it?".

{{figure: row-and-log}}

In {{fig:row-and-log}}, staff open bag 5530 and see the whole story: Screening, then Pier D, typed by hand. They look near Screening, and find it at Pier A. A mistake is fixed by adding a line, never by changing an old one.

| Option | Verdict |
|---|---|
| Keep only the last place | Breaks: one wrong scan wipes out the last true place |
| Keep the last two or three places | Works at a cost: it covers one mistake, but not where a bag went over an hour |
| Keep every scan in a log, and the last place in the row | Our pick |

The server saves the line and updates the row in one transaction: either both happen, or neither does. So the row and the log always agree. The log holds decisions too, such as "cleared by screening", because staff also ask who let a bag through.

Keeping everything that happened, and working out today's answer from it, is called **event sourcing**.

It costs two writes for each scan, and a log that only grows. A year of it is about {{log_year_bytes}}, so we keep it all on the one database. Now we can say where a bag has been. Nothing yet stops it from going into the wrong aircraft.

## Step 4: Load a bag only on its own flight {#load-check}

A bag may go into the hold, the space under the cabin, only if three things are true. It's on its own flight, security has cleared it, and its passenger is still flying.

At 10:20 Theo is taken off Flight 412, and at 10:22 a loader picks up his bag.

> Think first: At 10:20 Theo is taken off the flight. At 10:22 a loader scans his bag. What must be true for a green light, and who checks it?

The scan at loading is a question, not just a sighting. The loader scans each bag into a container, a metal box that is rolled into the hold. The handheld scanner asks the server, and shows green or red.

{{figure: load-light}}

The handheld has a signal here, so all three bags in {{fig:load-light}} get a fresh answer. Mina's is green. Theo's is red. The third bag is for Flight 90, on the wrong belt, and the screen says where to send it.

To answer, the server gives each bag a state. A **state machine** is a short list of states, and the only moves allowed between them.

{{figure: bag-states@stopped}}

A bag becomes cleared only from registered, and loaded only from cleared. When the airline takes Theo off, his bag moves to stopped. If screening's "cleared" arrives after that, the bag stays stopped. The row only notes it, in a column of its own.

What if Theo changes his mind again? Only the airline can undo a stop, by putting him back on the flight. Then that column says where his bag returns to: cleared or registered. A bag that's still in its container goes back to loaded.

What if Theo is taken off at the very moment his bag is scanned? If the server reads the row first and saves the load as a second step, Theo can be taken off between the two. So the check and the move are one update. It locks the row: nothing else can change it until the update is done.

```sql
UPDATE bags
SET state = 'loaded', container = 12,
    last_place = 'Container 12', last_read = '10:22'
WHERE tag = 7350 AND flight = 412 AND state = 'cleared';
-- one row changed: green
-- no row changed: red, unless it's already loaded here
```

A load is a scan like any other, so it sets the last place and its time too. If a loader scans the same bag twice, the second update changes nothing. The server then finds the bag already in this container, and answers green again.

And of the two events, a load and a removal, one now goes first, and the second sees what it did.

{{figure: load-race}}

If the load went first, the removal finds a loaded bag and moves it to "take out". Staff see that, with the container it's in. They take the bag out and scan it, which moves it to stopped, and off the container's list.

Staff can hear about a mismatch before the aircraft, too. When a pier's scanner reads a bag whose flight leaves from another pier, the bag goes on the staff's list as "wrong pier".

The cost is that every bag waits for an answer. And a bag whose "cleared" hasn't reached us gets red, even if screening passed it. We choose to be wrong on that side. This catches a wrong bag that somebody scans, but a bag that nobody scans raises no light at all.

## Step 5: Notice a bag that nobody scans {#overdue}

Priya's bag, 2096, was seen at Screening at 9:15. It fell off the belt on the way to Pier B. No scan comes, so nothing in our system runs.

> Think first: Priya's bag fell off a belt. No scanner will ever report it. How do we find out before the flight leaves?

Look for the scan that didn't come. Each scan also writes a "due by" time into the bag's row. From Screening, a bag should reach its pier within {{leg_limit}}, so Priya's is due by 9:30.

A small job, a program that runs every minute, lists the rows whose time has passed.

```sql
SELECT tag, last_place, last_read
FROM bags
WHERE due_by < now()
  AND state IN ('registered', 'cleared');
```

The last line skips loaded bags, which have arrived, and stopped ones, which mustn't fly.

{{figure: due-by}}

A minute later, as {{fig:due-by}} shows, Priya's bag is on the staff's list: "last seen Screening 9:15, never reached Pier B". That tells them which stretch of belt to walk. A time by which something should have happened, after which we act, is a **timeout**.

At the pier, bags wait for their container. So each flight has a load-by time, fifteen minutes before it closes: 10:25 for Flight 412. A scan at the pier sets the bag's due-by time to that.

Any of the flight's bags not in a container by then is listed, whatever its last scan. That still leaves time to look. A new scan of the bag takes it off the list. Waiting for Priya to report it in Oslo would mean starting hours late.

The cost is choosing the limit. Too short, and slow bags are listed as missing until staff stop reading the list. Too long, and the flight has gone. So each stretch of belt gets its own limit, set from how long its slow bags take.

The system now tracks, checks and flags, while every link works. But the due-by time takes silence to mean a missing bag. At 9:45, the scanner at Pier B loses its link.

## Step 6: Keep the scans while the link is down {#offline-scans}

Pier B's link drops from 9:45 to 10:15. The scanner still reads tags. Mina's bag passes at 9:50, the send fails, and the scan is gone.

> Think first: Pier B's link is down for half an hour, and bags keep passing. What should happen to their scans?

Put a small computer with a disk beside each scanner. We'll call it a scanner box. It writes each scan to its own disk first, then sends it. It deletes the scan only when the server says it's saved.

While the link is down, scans pile up on the disk. At 10:15, the box sends them, oldest first. Saving a message where it was made, and sending it until the other side has it, is called **store and forward**.

| Option | Verdict |
|---|---|
| Try again a few times, then give up | Breaks: half an hour of bags is lost |
| A second network link to each scanner | Works at a cost: outages get rarer, but both links can fail, or the server can restart |
| Save on the box first, and send until it's confirmed | Our pick |

A reply can get lost too. Then the box can't tell whether its scan was saved, so it sends it again. {{fig:box-disk}} follows Mina's scan through that.

{{figure: box-disk}}

Each scan carries the box's name and a running number, such as "Pier B, 731". The log refuses a second line with the same box and number, and the server just says "saved" again. So a scan sent twice is one line.

The box keeps that running number on its disk, so a restart carries on from it. A replacement box, or one with a new disk, gets a new name. Otherwise it would start again at 1, and the log would take its new scans for old ones. The handhelds keep their scans the same way.

The cost: staff see an old place until the scans arrive. And if the box itself breaks before it has sent them, they're lost, and the bag's next scan is what we have.

Now the link is back, and half an hour of old scans arrives at once.

## Step 7: Don't let a late scan move a bag backwards {#late-scan}

Mina's bag was loaded into Container 12 at 10:05. At 10:15, Pier B's scan from 9:50 arrives. The row now says Pier B, and a loader goes to look for a bag that's already in the container.

> Think first: At 10:15 a scan arrives that was read at 9:50. The row already shows 10:05. What do we do with it?

{{fig:two-clocks}} shows the same three scans, by when they arrived and by when they were read.

{{figure: two-clocks}}

The second order is the true one. When a scan was read is its **event time**, as opposed to when it reached us. The box stamps each scan with it, using its own clock.

The server adds every scan to the log. But it changes the row's place only if the new scan was read later than the one the row already shows.

```sql
-- Pier B's scan of 9:50, arriving at 10:15
UPDATE bags
SET last_place = 'Pier B', last_read = '9:50', due_by = '10:25'
WHERE tag = 4821 AND last_read < '9:50';
-- the row says 10:05, so nothing changes
```

The check and the change are one update, so two scans of the same bag can't slip past each other. The 9:50 scan still goes into the log, in its true place between Screening and Container 12. If we threw it away, the history would have a hole at Pier B, just where someone may need to look.

That condition guards the place, its time and the due-by time, and nothing else. "Cleared" is a decision, not a place. If a late "cleared" were dropped, the bag would stay red at the aircraft.

So decisions always go through the state rules from step 4, however late they come. A late scan of a place is old news, but a late decision still holds, unless screening has made a newer one.

The cost is that we now trust the boxes' clocks. They set them from our server, and a second off does no harm when places are minutes apart.

The place is right again at 10:15. But for half an hour, silence from Pier B looked like missing bags.

## Step 8: Tell a lost bag from a silent scanner {#silent-scanner}

While Pier B is cut off, every bag that should pass it goes past its due-by time. That's about {{outage_flags}} in half an hour, and perhaps {{real_flags}} of those is really lost. Priya's bag is somewhere on the same list.

{{figure: flag-flood}}

> Think first: The missing-bag list is full of bags for Pier B, whose scanner is cut off. How do we keep the list worth reading?

Making every limit an hour would hide the flood. But then Priya's bag is listed at 10:15 instead of 9:30. Turning off the list during an outage leaves every other pier unwatched.

Instead, ask whether the scanner could have told us. Each box sends "I'm here" every few seconds, bags or no bags. That small message is called a **heartbeat**. The server keeps a row for each box, with the time it was last heard.

After {{silent_after}} without one, the server marks Pier B silent, and tells staff once. That's one flag for the box, not one for each bag.

{{figure: silent-pier}}

A bag due at a silent place isn't called missing. Its row says "last seen Screening 9:40, Pier B can't report". What about bags that fell due in those {{silent_after}}, before the box was marked? They were flagged, and those flags are now folded into the box's one flag.

Priya's bag was due before the box went quiet, so its flag stays.

When the link returns, the box sends its stored scans, then "that's all". Only then does Pier B count again. Any bag still past its time is listed.

The cost: a bag lost near a silent scanner is noticed later. The flight's load-by time still lists it, at 10:25 for Flight 412. Until the box is back, staff can stand at the pier with a handheld.

The fixed scanners are covered. But a loader's handheld must answer green or red, and it can lose its signal too.

## Step 9: Keep loading when the handheld has no signal {#offline-load}

At 10:15, a loader steps behind the aircraft with his handheld, and the signal goes. The flight leaves at 11:00. He can't stop loading, and he can't ask the server.

> Think first: The handheld has no signal, and the next bag is in the loader's hands. Green or red?

| Option | Verdict |
|---|---|
| No answer means red | Breaks: loading stops for a lost signal, and bags miss their flight |
| No answer means green | Breaks: a bag for another flight goes in unchecked |
| Answer from a copy of the flight's list, and check again later | Our pick |

When the loader signs on to Flight 412, the handheld copies the flight's bag list. The copy holds each number, and whether that bag is cleared or stopped. While there's a signal, it's kept up to date.

For each bag, the handheld asks the server first. After {{ask_wait}} without an answer, it uses its copy, and shows how old the copy is. A number that isn't on the copy gets red. So a wrong green can come only from a change made after the copy.

A simpler way of working that keeps going when a part is down, and says so, is a **degraded mode**.

{{figure: old-copy}}

{{fig:old-copy}} shows how it can go wrong. Theo is taken off at 10:20, but the copy is older than that. So at 10:22 it shows green for his bag. In step 4, with a signal, the same scan was red.

The handheld stores what it did: the bag, the container, the time and the green light. It sends that when the signal returns, and the server checks again. It never refuses the report, because the bag is in the container either way. Refusing it would make the record wrong.

If the rules of step 4 allow the load, the bag becomes loaded. If they don't, the bag is in there anyway, so it becomes "take out". {{fig:bag-states}} adds that move, "loaded anyway".

{{figure: bag-states}}

That's what happens to bag 7350, which was stopped. The same goes for a bag that was never cleared, or one for another flight. As in step 7, the place changes only if the report's scan is the newest. And if the bag was scanned out after that load, the report only goes into the log.

Until the signal returns, the staff's list says so beside the flight: "a handheld hasn't reported since 10:15". So bags it has loaded aren't taken for missing ones.

The cost is a green light that can be out of date. Right now, Theo's bag is in Container 12. The scan that says so is still on the handheld, and the server believes the bag isn't loaded.

## Step 10: Match bags and passengers before the doors shut {#close-flight}

It's 10:40. By the server's record, every loaded bag has its passenger on board. This is the problem from the start. Theo's bag is in Container 12, and the only scan of it is on a handheld that hasn't reported.

> Think first: The server's record looks clean at 10:40. What could still be wrong in the hold, and how would we find out?

Don't close on what the server has heard. Close when three lists agree: the bags in the containers, the bags the server has in them, and the passengers on board. Comparing records of the same thing, and settling every difference, is called **reconciliation**.

{{figure: three-lists}}

The first list is on paper. Each tag has a stub that peels off. As a bag goes in, the loader sticks its stub on the container's sheet, which needs no signal.

Someone counts the stubs, and types the number into any handheld with a signal. In {{fig:three-lists}}, Container 12 has 2 stubs, and the server knows of only one bag. So the flight can't close.

The second list is the server's. It's whole only when every handheld signed on to the flight has sent its scans and signed off. A signed-off handheld loads nothing more. So the loader walks back into signal, the scan of 7350 arrives, and both lists say 2.

What if a handheld is broken? It's handed in, and the stubs on its containers' sheets are scanned again with another one.

The third list is the airline's. The late scan already marked Theo's bag "take out", because we knew he was off. But a "taken off" message can get lost. So the server asks for everyone on board, and compares.

Mina has bag 4821. Nobody has 7350, so staff take it out, scan it out and pull its stub. Priya has no bag loaded, so she's told now, not in Oslo.

Then the server marks the flight closed. A passenger could leave while it's still comparing. So the flight's row keeps a count of changes, and every load and every passenger change adds one.

The close goes through only if that count hasn't moved since the match began. Say it was 57 then. One more load makes it 58, and the close below changes no row.

```sql
UPDATE flights SET state = 'closed'
WHERE flight = 412 AND state = 'open' AND changes = 57;
-- no row changed: something moved, so match again
```

A load now adds to that count in its own transaction, and only while the flight is open. So once it's closed, every load gets red. If the airline doesn't answer, the flight stays open, and the screen says what it's waiting for.

Two late messages can open a closed flight: "taken off", and a report of a load made before the close, from a broken handheld that comes back. Neither is refused. The flight is matched again, and if it has already left, staff and Oslo are told.

It costs a few minutes, and a stub for every bag. And a count has a blind spot. If one bag went in without a scan, and one scanned bag was left out, the count still matches. Only checking the stubs' numbers one by one catches that.

A bag with neither a scan nor a stub leaves no trace at all, short of emptying the container.

The flight can leave. Oslo has never heard of any of these bags.

## Step 11: Tell the next airport what to expect {#next-airport}

Flight 412 lands in Oslo at 12:30, and Mina walks to the carousel. If her bag weren't on it, Oslo wouldn't know until she said so.

> Think first: How can Oslo know that a bag is missing before its passenger does?

When the flight closes, send Oslo the list of bags we loaded. Priya's and Theo's aren't on it, so Oslo won't look for them. Oslo saves a row for each bag on the list, with a due-by time that starts when the flight lands. A bag that isn't scanned there in time is flagged, just as in step 5.

The list must go out if the flight closed. Suppose the server marks the flight closed, then restarts before it sends. The flight is closed, and the list never goes.

So we save "closed" and "list to send" in one transaction. A small job, the sender, looks for lists that nobody has confirmed. It sends each one until Oslo does. A table of messages to send, saved together with the change they tell about, is an **outbox**.

{{figure: oslo-list}}

Sending a list twice does no harm. It carries the flight, the date and a version, so Oslo sees that it already has it. If our flight is opened and closed again, the new list has a higher version, and replaces the old one.

Could Oslo just read our database? Then every airport would depend on every other one being up, and on its tables never changing.

The cost is two records of the same bag, one at each airport. Each is right about its own scans, and they agree only once the messages have arrived.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The last stage adds the standbys: copies of the database that are ready to take over. We also run two copies of the server itself. It keeps nothing in memory that matters, so either one can answer.

Two flows run through it. The first is Mina's bag on a day when every link works.

{{figure: flow-bag}}

The second is the flight closing.

{{figure: flow-close}}

At Oslo, a scan at the carousel ends the bag's journey. Here's what we store.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the load check, the scan that never comes, and the lost link. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who knows the passengers, what may fly, what happens when we're down |
| 8 | Steps 1 to 3: the tag, the last place, the log |
| 12 | Steps 4 and 5: the load check, and overdue bags |
| 12 | Steps 6 to 9: scans kept, scans in order, silent scanners, loading with no signal |
| 8 | Steps 10 and 11: closing the flight, and telling the next airport |

Do the one sum early, and say what it means: this load fits on one database. A candidate who splits data here is solving a problem the question doesn't have. Then spend the time on what goes wrong.

Expect a push on one of these. Each is answered under Go deeper.

- The database stops while a flight is loading. What now?
- A bag has two flights, and the first one is late.
- How do you pick the time limits?
- A scanner is on, but reads nothing.
- Staff find a bag with no tag.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one bag with every link working, then cut the links and fixed what broke.

1. A number on the tag, and a row that says whose it is.
2. A last place with its time, and a log of every scan.
3. A state for each bag, checked and changed in one update at loading.
4. A due-by time, so a missing scan is noticed.
5. A lost link: scans saved on the box, numbered, and ordered by when they were read.
6. A silent scanner: one flag for the box, not one for each bag.
7. No signal at the aircraft: a copy to answer from, checked again later.
8. The close: stubs, scans and passengers must agree.
9. The next airport: its list is saved with the close.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The database stops {#server-down}

A box deletes its scan when we say "saved". So that word must survive the loss of one machine. We keep two standby databases, in other buildings, and copy each write to one of them before we answer. Waiting for that copy is **synchronous replication**.

{{figure: standby}}

With two standbys, one can be down and writes still go on. If the main database stops, a standby that has every saved write takes over, usually within a minute. A small group of three watchers decides by vote, so two databases never both believe they're the main one. The old one is refused if it comes back.

Meanwhile, boxes store their scans and handhelds use their copies. Staff screens show the last places they had, marked with their age. After the switch every box looks silent, so the overdue job waits {{silent_after}} before it judges anyone.

If we're down at 10:40, the flight closes on paper. Someone reads the stubs on each sheet against a passenger list printed at the gate. It's slow, but it needs nothing from us.

### Two flights, or a later one {#connections}

Many bags change aircraft. A bag from Lyon to Oslo may come through us, so its row holds two flights, in order. Lyon sends us its list, as in step 11, so we know the bag before it lands.

A scanner at arrivals reads it. That finishes the first flight, and the bag starts again for the second. If it must be screened here, it starts as registered, and if Lyon's screening counts, as cleared. Then it faces the same load check as any other bag.

If the first flight is late, we don't wait for a flag. When the new landing time comes in, we compare it with the time bags must be loaded for the second flight. Bags that could just make it go on a list for staff to fetch by hand. For the rest, the airline picks a later flight, and we change the row.

A passenger moved to another flight is the same change. The row gets the new flight, and the tag stays as it is. If the bag is already loaded for the old one, it becomes "take out", and the row notes why. This passenger is still flying, so once the bag is scanned out it goes back to cleared, not to stopped.

Priya's bag is found behind a belt at 11:20, after her flight has left. Staff put it through an extra security check, and mark it "may fly without its passenger". The load check and the match both accept that mark. It leaves on the 14:00 flight, and Oslo hears of it, so she can be told.

### One scan moves forty bags {#containers}

Once a bag is in a container, nobody scans it again. The container has its own tag, and its own scans. A bag inside takes its place from the container, so its row says only "inside Container 12".

{{figure: container-move}}

At the hold door, the same check runs on the container. Is it for this flight? Is any bag inside marked "take out"? If so it gets red, and stays out until that bag is found.

### How long is too long? {#leg-limits}

Take one stretch of belt and look at last month's scans. The average time says nothing useful, because it's the slow bags that raise false flags. So look at how long all but the slowest few take.

Say {{slow_short}} of bags need more than ten minutes to reach a pier, and {{slow_chosen}} need more than fifteen. {{fig:limit-choice}} turns those shares into false flags a day, for the whole airport.

{{figure: limit-choice}}

With our limit it's {{flags_chosen}}, or about one an hour at each pier, and most clear themselves at the next scan. A longer limit would save most of those. But every truly lost bag would then be found five minutes later.

Some bags are checked in hours early, and wait in a store. Their next scan isn't due until the store lets them out. So a scan into the store sets the due-by time from the flight, not from the belt.

### A scanner that is on, but wrong {#gaps}

A scanner with a dirty lens still sends "I'm here", and reads nothing. The box can't tell. But the bags give it away: many were seen before this place, none at it, and many after it. When a pier's share of missed reads jumps, flag the scanner.

A box that lost power has no scans from the time it was off, because it read nothing. When it's back, it sends whatever it had saved before that, then "that's all". We keep the gap marked, from the last time it spoke to the time it came back. Bags due in that gap are judged by their next scan or their flight's load-by time.

Clocks go wrong too. Boxes ask our server for the time every few minutes. Each box's running number keeps its own scans in order, whatever its clock says. A scan stamped in the future is logged and flagged, but doesn't touch the row, or every true scan after it would look old.

### A bag with no readable tag {#no-tag}

If the scanner can't read a tag, the belt sends the bag to a person, who types the number or prints a new tag. If the tag is gone, we have a bag with no number, and somewhere a number with no bag.

So match them. Start from the bags past their time, keep those last seen just before this place, then compare the size and colour noted at check-in.

{{figure: narrow-down}}

That usually leaves a few, and staff open the likeliest one to check. The bag gets a new tag that points to the same row. It's screened again, because nobody can say where it has been.

### What the belt needs from us {#steer-belt}

At a junction, a bag passes from the reader to the arm that pushes it in a second or two. If the belt asked us each time, a slow answer would send bags the wrong way.

{{figure: belt-copy}}

So the belt's controls keep their own copy of two small tables: bag to flight, and flight to pier. We send changes as they happen. When Flight 412 moves to another pier, one row changes, not hundreds of bags. A bag the belt doesn't know goes to a person.

### Other ways, and more airports {#other-ways}

**Radio tags** can be read without a clear view of the label, so fewer reads are missed. They cost more for each bag, and need new readers. Nothing else here changes: a read is still a scan.

A message queue, a buffer between the boxes and the server, would absorb bursts. But the boxes already hold their scans until we take them, and our load is small. For hundreds of airports on one shared system, a queue and splitting the data by airport begin to pay.

One shared system also ends the need to send lists between airports. In return, a single fault stops them all. Most airports keep their own, and send messages.

Tag numbers come round again, because an airline has only so many. So the real key of a row, the field that finds it, is the number together with the day.
