## The question {#question}

A hotel group wants a booking system. Travelers search a city's hotels for their dates, see what's free and what the stay costs, and reserve a room. Hotels set their own prices and how many rooms they sell. Two guests must never get the last room, and search must stay fast on a holiday weekend.

{{figure: question}}

Here's one problem to keep in mind. The Alder Hotel in Porto has two Garden Suites. Mia has Monday and Tuesday nights, and Leo has Wednesday and Thursday.

Nora asks for all four nights, Monday to Thursday. {{fig:suites}} shows the three stays. Is there room for Nora? Step 2 answers it.

{{figure: suites@question}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does a guest pick a room, or a kind of room? | A kind, such as a Deluxe King, on one of a few price plans. The front desk gives out room numbers when guests arrive. |
| How big is the group? | About {{hotels}}, with about {{rooms_per_hotel}} each. Nights go on sale a year ahead. |
| How long can checkout take? | Up to {{checkout_min}}. After that the room may go to someone else. |
| How do guests pay? | Most plans keep a card as a guarantee, paid at the hotel. A cheaper prepaid plan is paid at once and can't be refunded. |
| Can guests change or cancel? | Yes, on plans that allow it. A guest changing dates must not lose the nights they already had. |
| Do guests always come? | No. About {{noshow}} of a big room kind's guests cancel on the day or never come. Some hotels want to sell more rooms than they have on busy nights. They choose how many, and we must never sell one more. |
| How busy does it get? | About {{look_to_book}} for each reservation, and a holiday weekend runs at {{peak_factor}} the daily average. Search may be a few seconds behind. A reservation is never confirmed past the hotel's limit. |
| How often do prices change? | All day. Each hotel's pricing tool reprices the coming months, and a change can land while a guest is checking out. |

So we build search, booking that keeps the room while the guest pays, cancels and moves, and the hotels' side that sets rooms and prices. It must keep four promises:

- No night sells more rooms than the hotel allowed.
- A stay is taken for every night or for none.
- A guest pays the price they were shown.
- Search answers fast at {{searches_peak}}, at most a few seconds behind.

We leave out the front desk's software and wedding blocks. Loyalty points, reviews and the payment service itself are out too. We run in one region; Go deeper says what changes for more.

## Step 1: Book a room for a run of nights {#room-calendar}

A guest picks a hotel and dates, and gets a room for every night of the stay. Start with the simplest design that does that.

> Think first: What's the simplest way to record which rooms are free, and to book three nights?

Model the building. Each room gets a calendar: one row per room per night, free or taken. Hotels add their rooms through the extranet, the hotel's own screens for managing what it sells.

```sql
-- one row for each room on each night, a year ahead
CREATE TABLE room_nights (
  hotel   text,
  room    text,   -- '412'
  kind    text,   -- 'Deluxe King'
  night   date,
  booking text,   -- empty while the room is free
  PRIMARY KEY (hotel, room, night)
);
```

Priya wants a Deluxe King at the Alder for Friday, Saturday and Sunday nights. The booking service, the server that takes bookings, looks for one Deluxe King free all three nights. It marks that room's three rows with her booking.

```sql
-- a Deluxe King free all three nights
SELECT room FROM room_nights
WHERE hotel = 'Alder' AND kind = 'Deluxe King' AND booking IS NULL
  AND night IN ('2027-06-11', '2027-06-12', '2027-06-13')
GROUP BY room
HAVING COUNT(*) = 3
LIMIT 1;
```

{{figure: suites@rooms}}

What a hotel has to sell, night by night, is its **inventory**. Here the inventory is a calendar per room, and each stay gets its room the moment it books.

You could keep only the reservations instead, and add up the stays covering each night when asked. That works, though every booking then sums every stay that overlaps it.

Now remember Nora. Each night, one Garden Suite is free. Yet no single suite is free all four nights.

## Step 2: Count rooms of each kind, night by night {#count-by-type}

Here's how the suites got that way. Mia booked Monday and Tuesday, and got Suite A. Ana then booked Suite A for Wednesday and Thursday, so Leo, booking those nights, got Suite B. Then Ana cancelled, freeing Suite A on those nights.

{{fig:suites}} shows the result. No suite is free all four nights, so the calendars turn Nora away.

> Think first: Nora fits on every night but not in any one suite. What should one row count?

Count, don't assign. Guests don't choose a door; they choose a kind of room. And the front desk gives out room numbers on arrival, from the rooms empty that night.

So keep one row per hotel, kind of room and night, in a table called `inventory`. Total is how many rooms of that kind there are, and booked is how many stays have that night. A stay fits when booked is under total on every one of its nights.

{{figure: inventory-row@count-by-type}}

We'll call that kind of room a **room type** from here on. A room a guest must have, such as an accessible one, is a room type of its own.

In counts, the Garden Suites have a total of two, and booked is one on each night. Every night has room, so Nora books.

{{figure: suites@desk}}

On Monday the desk gives Mia Suite A and Nora Suite B. On Wednesday Leo arrives, and Suite A is empty again, so he gets it. When no night has more stays than rooms, the stays always fit into rooms like this.

| Option | Verdict |
|---|---|
| A calendar per room | Breaks: Nora is turned away with a suite free every night |
| Move stays between suites when a new one doesn't fit | Works at a cost: each booking rewrites other guests' rows |
| A count per room type and night | Our pick |

Prices sit beside the counts. Each room type has a rate row per price plan and night: a price, and a version number that goes up whenever it changes. The hotel's pricing tool, software that sets prices by demand, writes them.

What we give up is a room number at booking. A guest who wants room 412 asks the desk, which does its best on arrival.

Counting also changes what can go wrong. Priya and Tom both want Saturday's last Deluxe King, at the same moment.

## Step 3: Never sell the last room twice {#last-room}

The Alder has {{type_rooms}} Deluxe Kings. On Saturday, booked is 119. Priya and Tom ask for Saturday within a millisecond.

> Think first: Two guests read Saturday's count at the same moment and both see one room left. What stops both getting it?

{{figure: two-requests@read-then-write}}

Say the booking service reads the count, checks it, then writes it. Priya's request reads 119 and sees one left. Tom's reads 119 too, before Priya's write lands.

Both write 120, and both are told yes. Speed doesn't save it: both reads can always land before either write.

So check and change in one statement on the database. Add one to booked, only where booked is still under total.

```sql
UPDATE inventory
SET booked = booked + 1
WHERE hotel = 'Alder' AND type = 'Deluxe King' AND night = '2027-06-12'
  AND booked < total;
-- one row changed: Saturday is yours
-- no row changed: Saturday is full
```

The database locks a row while it changes it: no other statement may change that row until this one is done. Priya's statement goes first and makes booked 120. Tom's waits for her lock, then checks again on the new count. It changes nothing, and Tom is told Saturday is full.

{{figure: two-requests@one-statement}}

A write that changes a row only if a condition is still true, checked and changed in one step, is a **conditional update**.

| Option | Verdict |
|---|---|
| Read the count, check it, then write it | Breaks: both requests read the last room before either writes |
| Read the row with a lock (`SELECT ... FOR UPDATE`), then write | Works at a cost: the lock stays on across a round trip |
| A version number on each row, and retry on a clash | Works at a cost: two round trips and a retry loop |
| A counter in a cache, a fast store in memory | Breaks: the count lives in two places, and a crash between writes leaves them disagreeing |
| Lock the whole hotel while booking | Works at a cost: every booking waits, even on nights nobody shares |
| One statement that checks and changes | Our pick |

Requests for one night now wait their turn for its row, a small price. But Priya's stay is three rows, and taking them one by one can leave her with part of a stay.

## Step 4: Take every night of a stay, or none {#whole-stay}

Say Tom's request took Saturday first. Priya's takes Friday, then finds Saturday full. She now has Friday alone, which she doesn't want.

> Think first: Priya's stay is three rows. How do you take all three, or none, while Tom wants two of them?

Giving Friday back is a second write. It can fail too, and until it runs, Friday is off sale for nothing.

So take a stay in one **transaction**: a group of changes the database makes all together, or not at all. It runs the last step's statement once for each night, in date order. A relational database gives us transactions, locks on single rows and unique columns, so booking lives in one.

```sql
BEGIN;
-- Friday, then Saturday, then Sunday, each:
UPDATE inventory SET booked = booked + 1
WHERE hotel = 'Alder' AND type = 'Deluxe King' AND night = :night
  AND booked < total;
-- no row changed: ROLLBACK, and tell the guest which night is full
COMMIT;
```

Each statement keeps its row locked until the transaction ends. If one changes no row, that night is full, and `ROLLBACK` undoes the whole transaction. If every night changed, `COMMIT` takes all three at once.

Here's Priya and Tom again, with one Deluxe King left on Saturday. {{fig:shared-saturday}} steps through it.

1. Priya's transaction takes Friday, then Saturday, and keeps both rows locked.
2. Tom's starts with Saturday, and waits for Priya's row.
3. Priya's takes Sunday, and commits.
4. Tom's statement runs, finds Saturday full, and his transaction is undone.

{{figure: shared-saturday@night-by-night}}

{{figure: shared-saturday@one-transaction}}

Nobody ends up with part of a stay. Tom never held Sunday, because his transaction was undone as a whole.

Waiting is the price. Bookings on one night go one at a time. A booking keeps a row for about {{row_lock_ms}}, so one row takes about {{row_rate}}.

The busiest night we expect, next to a festival, sees about {{busy_night_rate}}. So the waiting never shows, and no line is needed in front of the database. {{fig:row-wait}} draws the two to scale.

{{figure: row-wait}}

One thing is still missing. Priya has to type her card, which takes minutes. Is Saturday hers meanwhile?

## Step 5: Keep the room while the guest pays {#hold}

Checkout takes up to {{checkout_min}}. Priya must not lose Saturday while she types her card. And many guests walk away halfway through.

> Think first: Checkout takes minutes. When should Saturday become Priya's, and what if she never finishes?

Taking the room only when she pays won't do: she types her card, then hears Saturday is gone. Taking it for good when checkout starts fails too. Every guest who walks away keeps rooms off sale for ever.

So take the room for a while. A **hold** is rooms kept for one guest until a set time.

The stay's transaction now adds one to a third number, held. It also writes a booking row, state held, naming the hotel, room type and nights. Its end time is {{checkout_min}} later by the database's clock, so servers' clocks never disagree.

```sql
BEGIN;
INSERT INTO bookings (id, guest, hotel, type, first_night, last_night, state, ends_at)
VALUES ('b-9041', 'Priya', 'Alder', 'Deluxe King', '2027-06-11', '2027-06-13',
        'held', now() + interval '10 minutes');
-- Friday, then Saturday, then Sunday, each:
UPDATE inventory SET held = held + 1
WHERE hotel = 'Alder' AND type = 'Deluxe King' AND night = :night
  AND held + booked < total;
COMMIT;
```

Now a night has room while held and booked, added together, are under total.

{{figure: inventory-row@hold}}

Paying is where it gets subtle. The payment service is a separate system, and it can be slow. So a hold moves through a few states, as {{fig:booking-life}} shows.

{{figure: booking-life@hold}}

1. Priya presses pay. Her hold turns from held to paying, and its end time moves {{pay_min}} later.
2. The booking service asks the payment service to keep her card. It sends the hold's id, so both systems name this payment the same way. Each call waits {{pay_timeout_s}} at most.
3. On a yes, one transaction moves each night from held to booked, and the booking to confirmed, if it's still paying.
4. If the card is declined, the hold goes back to held, keeping its first end time, and Priya can try another card.

A sweeper, a small job that runs every {{sweep_s}}, gives back holds past their end time. A held one goes at once. Its state turns to lapsed, meaning it ran out, and its nights lose one held each, in one transaction.

A paying one needs care, since money may be on its way. So the sweeper first asks the payment service to cancel the payment under that hold's id. The payment service remembers the cancel and refuses any later charge for that id. If the money already went through, it says so, and the sweeper confirms the hold instead.

Either way, Priya never pays for a room she doesn't have. If no answer comes back, the hold stays paying, Priya sees "confirming", and the sweeper asks again on its next run.

Here it is on the clock. Priya's hold starts at 10:00 and ends at 10:10.

She presses pay at 10:06, and it turns to paying until 10:12 at most. Her card is kept, and her three nights move to booked.

{{figure: lapse}}

Had she come back at 10:11, the sweeper would have given the nights back at 10:10. Her pay would find the hold lapsed, and no card would be asked for.

Each state change checks the state it expects, as a conditional update on the booking row. So a late pay and the sweeper can't both win: whichever comes second finds the state changed, and does nothing.

The trade: a hold nobody confirms keeps its nights off sale until it lapses. A script could hold every room that way. So the hold's transaction also adds to a count of the guest's live holds, only while it's under a small cap.

Now Priya is on a train. Her phone sends the hold, the reply is lost in a tunnel, and the app sends it again.

## Step 6: Answer a request sent twice once {#retry}

The first request worked: Priya's hold took Saturday. But the app never saw the reply, so it sent the hold again. That one worked too. Now Priya holds two Saturdays, and Tom is told the hotel is full.

> Think first: The app never saw the reply to Priya's hold, so it sends it again. How does the second one do nothing?

{{figure: lost-reply@twice}}

The app can't simply stop retrying: Priya doesn't know whether she has a room, so she'd press again anyway. Nor can the server look for a matching hold before inserting. That's a read then a write again, and a guest may really want two rooms.

So the app names each action. It makes a fresh request key for each one, and sends the same key on every retry. A key the client sends so a repeat is answered once is an **idempotency key**; our request key is one.

The hold's transaction inserts the booking row with its key first, before it touches any count. The key column is unique, so the database refuses a second row with the same key.

```sql
ALTER TABLE bookings ADD COLUMN request_key text UNIQUE;
-- a repeat fails on the key, so its transaction rolls back
-- and the service answers with the booking that has that key
```

A repeat fails before any count changes. Its transaction rolls back, and the service answers with the first hold.

{{figure: lost-reply@once}}

Pay and cancel need no key of their own: each checks the booking's state first, so a repeat finds it changed. The payment uses the hold's id as its key, so a payment retried after a timeout is still one payment. A move leaves the state alone, so the next step gives it a guard of its own.

Every booking row now keeps its key. A key reused for a different request gets the first answer, so the app makes a fresh one per action.

Guests also cancel, and move their dates. How do nights go back without anyone losing a room?

## Step 7: Give nights back when plans change {#cancel-move}

Priya moves her stay a night later: Saturday, Sunday and Monday instead of Friday, Saturday and Sunday. The weekend is sold out.

> Think first: Priya wants Saturday, Sunday and Monday nights instead of Friday, Saturday and Sunday, and the weekend is full. How does she never end up with nothing?

Cancelling, then booking again, leaves a gap. For a moment her Saturday and Sunday are on sale, and Tom takes Saturday. Booking first, then cancelling, fails too: her Saturday and Sunday count twice, so the new stay finds them full.

{{figure: move@gap}}

So nothing is let go outside the transaction that takes what replaces it. A move is one transaction. It gives back Friday, takes Monday, and leaves Saturday and Sunday alone. If Monday is full, the whole move is undone, and Priya keeps the stay she had.

{{figure: move@one-step}}

A move sent twice needs a guard, since the booking is confirmed before and after. So the booking row keeps a version number. The move first updates the booking only where the version is still the one the app saw, and reads the current nights from that row. A repeat finds the version changed, and does nothing.

One risk remains: one transaction now both gives back and takes. At the same moment, Omar moves his stay from Monday night to Friday night. Say each move gives back first.

1. Priya's move gives back Friday, and locks Friday's row.
2. Omar's move gives back Monday, and locks Monday's row.
3. Priya's wants Monday, so it waits for Omar.
4. Omar's wants Friday, so it waits for Priya.

{{figure: crossing@give-back-first}}

Each waits on the other, for ever. Two transactions each waiting for a row the other has locked is a **deadlock**. The database spots the circle and kills one, which must retry.

The cure is an order. Every transaction takes its rows in one order: by night, then by room type, giving back or taking as each comes. Both moves now start at Friday, and Omar's waits there until Priya's commits. No circle can form.

{{figure: crossing@date-order}}

A cancel is one transaction too. It turns the booking from confirmed to cancelled, and takes one off booked on each night, in date order. It acts only while the booking is confirmed, so a cancel pressed twice gives the rooms back once.

{{figure: booking-life@cancel-move}}

| Option | Verdict |
|---|---|
| Cancel the old stay, then book the new one | Breaks: for a moment Saturday and Sunday are on sale |
| One transaction that gives back first, then takes | Works at a cost: two crossing moves can lock each other, and one is killed and retried |
| One transaction, its nights in date order | Our pick |

Money follows the plan: a refund where allowed, or one night charged for a late cancel. The cancel's transaction marks that money as owed on the booking row. A job sends it to the payment service, keyed by booking id, and retries until it's done.

Rooms come back when guests cancel ahead. But some guests cancel on the day, or never come, and their rooms sit empty.

## Step 8: Sell past the rooms, by the hotel's number {#overbook}

The Alder's {{type_rooms}} Deluxe Kings are sold to the last room on a busy Saturday. About {{noshow}} of those guests cancel on the day or never come.

So about {{exp_empty}} sit empty, every such night.

> Think first: A tenth of the Deluxe Kings' guests never come. What should the hotel be allowed to do, and what must the system still promise?

The hotel wants to sell a few more Deluxe Kings than it has. Selling more rooms than there are, because some guests never come, is **overbooking**. It isn't a bug here: the hotel asked for it. Our job is to sell exactly as many as it chose, never one more.

{{figure: arrivals@sold-to-size}}

How many more? The number who come swings from night to night, by about {{show_sd}} either way on a typical night. Call that typical swing one spread; almost every night lands within two.

So the hotel keeps two spreads of rooms unsold as headroom, a margin in case more guests come. Take that from the {{exp_empty}} that sit empty, and {{extra}} are left to sell.

The hotel sets a sell limit of {{sell_limit}}. {{fig:arrivals}} shows the guests who come, on most nights, before and after.

{{figure: arrivals@sold-past}}

Some nights more guests come than there are rooms. Then the desk walks a guest: it books them a room nearby, at the Alder's cost. If each guest misses on their own, that happens on about {{walk_chance}} of such nights, one in {{walk_nights}}. A cancelled flight that moves many guests at once breaks that sum, so the hotel lowers its limit when it sees one coming.

In the system, the row gains a fourth number, the sell limit, set by the hotel per type and night. It may be above total. Every earlier check now asks whether held plus booked is under the sell limit. It's still one conditional update, so the limit is exact.

{{figure: inventory-row@overbook}}

| Option | Verdict |
|---|---|
| Never sell past total | Works at a cost: about {{exp_empty}} empty on every full night |
| Sell a fixed share past total, everywhere | Breaks: a small type has too few guests to average out, so the same share walks guests far more often |
| A sell limit the hotel sets per type and night, in the same check | Our pick |

On rare nights a guest is walked. The extranet shows expected arrivals against rooms, so the hotel can lower the limit as the night nears.

All of this runs on one database, and booking's writes fit easily. Search reads far more.

## Step 9: Answer searches without the booking database {#search-copy}

At the peak, booking writes {{inv_writes}}: a hold, a confirm, a lapse or a cancel, on each of a stay's nights. The pricing tools add about {{rate_writes}}, in batches of many rows per transaction. One database takes both. Search is another matter.

> Think first: Search reads thousands of counts for each one booking writes. Should it read the same database?

A holiday weekend brings {{searches_peak}}. A search of Porto reads one count per room type per night, for each hotel. That's {{cells_per_search}} in one search.

In all, that's {{cell_reads}}, against the {{db_row_reads}} one database serves. {{fig:load}} draws them to scale.

{{figure: load}}

Read copies, extra copies of the database that serve only reads, would take about {{read_copies}}. Each is a full database to run, and each is still behind. A cache of search results, answers kept in memory, barely helps. Cities, dates and guest counts rarely repeat, so most searches miss.

So give search its own copy, in memory. For every room type and night of the year, each search server keeps the rooms left and the prices. Beside them sit each hotel's city, and how many guests each type sleeps. It all takes {{index_bytes}}, so every search server holds the whole thing.

{{figure: search-grid}}

A search for Porto, Friday to Monday, for two guests, finds Porto's hotels, skips types too small, and reads three nights for each. A type is shown when every night has rooms left, priced at the sum of its nights.

The copy must follow every change to counts and prices. The booking service can't send each change after it commits: a crash between the two loses the change for good.

Instead, a small reader follows the database's change log, its own record of every committed change, in order. The reader passes each change on to the search servers; that feed is the change stream. A change enters it once it commits, never before. Reading a database's log of committed changes and passing each on is **change data capture**.

The copy runs about {{lag_s}} behind the database. That's safe, because booking never trusts it: the hold's conditional update on the database is the only judge. Here's the race, in {{fig:stale}}.

{{figure: stale}}

At 10:00:00 Priya's hold takes Saturday's last Deluxe King. A second later Tom searches, and the copy still shows one. He picks it, and his hold runs on the database.

The hold finds Saturday full and says so, offering the Alder's Superior Twin instead. A second later, search stops showing the Deluxe King.

So search can show a room for a second or two after it went, and the hold refuses it. Or it can hide a room just freed, which costs a sale for a moment.

Search shows prices from its copy too. The hotel changes them all day, even while a guest pays.

## Step 10: Charge the price the guest saw {#price}

Priya's search showed 450 for three nights at 150 each, and she holds the stay.

Three minutes later, while she types her card, the Alder's pricing tool raises Saturday to 190. She pays three minutes after that.

> Think first: The price changed while Priya typed her card. Which price does she pay, and where does it live?

If the booking service looks up the price when she pays, she's charged 490 for a stay shown at 450. Pointing the reservation at the rate rows is worse: every change to a rate row would change what past guests owe.

{{figure: reprice@current}}

So copy the price. In the same transaction that takes the rooms, the hold copies each night's price, with its version, into its own rows. The hold charges that price, and the reservation keeps it for good.

{{figure: reprice@copied}}

Keeping a copy of data where it's used, instead of pointing at the original, is **denormalization**. Here it's the point: the copy is a promise, and the rate rows can change all they like.

{{figure: booking-row@price}}

One more check closes the gap before the hold. The app sends the total it showed, and the hold compares it with the real one. If they differ, the guest sees the new total before typing a card.

Freezing prices during checkout wouldn't work. Some guest is always checking out at a big hotel, so its prices would never change.

The catch: a price cut after the hold isn't applied. A move keeps the kept nights' prices, and takes today's for new ones. A guest who wants the cut cancels, if the plan allows, and books again.

That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

One part is new. A notifier reads confirmed stays from the change stream, emails the guest, and sends the reservation to the hotel's front desk. It runs after the commit, so a slow email never holds a row.

Two flows run through it. The first is Priya's stay, on a normal day, end to end.

{{figure: flow-book}}

The second is a hold nobody confirms.

{{figure: flow-lapse}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two guests on one room, a stay of several nights, and the hold during payment. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: kind of room or door, checkout time, payment, no-shows, how fresh search must be |
| 10 | Steps 1 to 4: counts per type and night, one statement, one transaction |
| 12 | Steps 5 to 7: the hold and payment, retries, cancels and moves |
| 10 | Steps 8 and 9: the sell limit, and search's own copy |
| 8 | Step 10 and pushes from Go deeper: the price, a failover, a festival |

Don't open with arithmetic; this question is about correctness more than size. Two sums decide something: one night's row against the busiest night, and search's reads against one database.

What each level should show:

{{levels}}

## Recap {#recap}

We started from a hotel's rooms, and let two guests reach for the same one in every way they can. Each fix lives somewhere on the final map.

1. Rooms given out on arrival: count per room type and night, not per door.
2. Two guests on the last room: one conditional update.
3. A stay across nights: one transaction, all or nothing.
4. Minutes to pay: a hold with an end time, a sweeper, and a payment that can't disagree with either.
5. A request sent twice: a request key, inserted first.
6. A change of dates: one transaction, rows in one order.
7. Guests who never come: a sell limit the hotel sets, checked exactly.
8. Search's reads: a copy in memory, fed by the database's change log.
9. A price that moves: copied into the hold.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Three stays chained across a weekend {#chain}

Three stays come in at once, each wanting two nights: Friday and Saturday, Saturday and Sunday, and Sunday and Monday. One Deluxe King is left each night.

{{figure: chain}}

Each takes its first night, then reaches for its second. The first waits for Saturday, which the second holds. The second waits for Sunday, which the third holds. The third reaches for Monday, which nobody holds.

So the third commits first. The second then finds Sunday full and is undone, which frees Saturday, and the first takes it. Two of the three get their stays.

No circle can form, because every transaction asks only for later rows, so the chain ends at one that waits on nobody. Who wins depends on timing, not fairness. A fair order would need a queue, which step 4's numbers say we don't need.

### A festival weekend {#busy-night}

A festival fills one city's hotels in minutes. One row's pace is still {{busy_headroom}} the busiest night's, as step 4 showed.

That holds because each transaction keeps a night's row for only {{row_lock_ms}}. No payment call or email runs inside it. If a booking server dies mid-transaction, the database undoes it after {{tx_timeout_s}} of silence, and its rows unlock.

The bigger cost is holds nobody finishes. At the peak, {{live_holds}} are open at once, and those never confirmed keep about {{abandoned_live}} off sale. On a festival night with few rooms left, that's the difference between full and not full.

A hotel can shorten its holds on such nights. And the cap on each guest's live holds stops a script from holding a whole hotel: past it, a new hold is refused until an old one ends.

### Keeping search's copy right {#copy-right}

At the peak, about {{stale_cells}} in search are behind the database at any moment. That's fine if each catches up. It's wrong only if a change is lost or applied out of order.

{{figure: catch-up}}

The change log has one order for the whole database, but no number per hotel. Numbering inside each booking's transaction would make a hotel's bookings wait on one counter, the hotel lock step 3 turned down.

So the reader numbers each hotel's changes as it publishes them. Each change carries the new rooms left and price, not a step up or down. A search server applies a hotel's changes in number order. On a gap, it reloads that hotel from a fresh snapshot, then reads on.

A search server that starts loads a snapshot of every count and price, taken at a known place in the log, then reads on from there. After the reader restarts or the database fails over, numbering starts again, so every server reloads. A checksum per hotel, compared every few minutes with the database, catches anything else.

If the stream stops for ten minutes, search shows ten-minute-old counts. Holds still run on the database, so nobody gets a room that's gone. Guests just see some refusals, and miss some freed rooms. When it comes back, each server reads on from where it stopped.

### How far past the rooms to sell {#sizing-limit}

Sold to the limit, about {{exp_shows_over}} Deluxe King guests come on average. Even a night two spreads busier brings about {{busy_shows_over}}, still under the rooms there are.

Guests are walked on few nights, about {{exp_walks}} a night on average.

The extra rooms win back about {{recovered}} on such a night, and the walks cost about {{walk_bill}}. Money alone would sell more: the next few rooms still earn more than the walks they add. Two spreads is a cautious service choice, not the most profitable one. Walks stay rare, and a walked guest is often a guest lost.

A small type is different. A type of {{small_rooms}} leaves about {{small_empty}} empty on a full night, but two spreads of headroom is {{small_headroom}}. So the rule sells none past its rooms.

Even one extra would walk a guest whenever all of them come, about {{small_walk_chance}} of full nights, against {{walk_chance}} for the Deluxe Kings. {{fig:small-type}} puts the two side by side.

{{figure: small-type}}

Prepaid plans change the sum. A prepaid guest who doesn't come has still paid, so the extra rooms are worked out from refundable guests only. Same-day cancels count as no-shows, since the room rarely sells that late.

### When the rooms themselves change {#rooms-change}

A pipe bursts and two Deluxe Kings are out of order. One extranet write lowers total and the sell limit by two, so new holds stop at once. If booked is now over total, the hotel is oversold by accident, and the desk walks guests or upgrades them.

Some rooms sell as two types, such as a two-bed room sold as a Twin or a Double. Separate counts alone would strand them, so a third row counts the pair. Twins stay within the plain Twins plus the shared rooms, and both types together within all of them. One transaction checks both rows, in a fixed order.

A guest who extends books the extra night the usual way. If it fits by count, the desk keeps them in their room.

### A price typed wrong {#wrong-price}

A hotel types 15 instead of 150 for a Saturday. Two hundred holds copy the wrong price before anyone notices, and each made a promise at that price.

What happens next is the hotel's policy; most honor small mistakes and cancel plainly wrong ones, with an apology. The system makes it rare. The extranet asks the hotel to confirm any change of more than half the price, and shows how many holds it would touch.

### A database machine fails {#failover}

The booking database runs on one machine, with a copy on a second. Say the copy is updated after each commit. Then a failover loses the last commits, and a hold Priya was told she has may be gone.

{{figure: failover}}

So each commit waits for the copy to have it too, which is **synchronous replication**. It adds a millisecond or two per commit, and a failover loses no commit a guest was told about. Holds in flight get no answer; the app retries with the same request key, so the new machine finds the hold or makes it once.

While the copy is down, commits can't finish, so holds wait or fail until it's back or replaced. And before the copy takes over, the old machine is fenced off from writes, so two machines never both accept holds.

One database is enough for our writes. If it weren't, we'd split by hotel, which is **sharding**. Every transaction stays inside one hotel, and search's copy reads every machine's change log. For two regions, each hotel gets a home region where its counts live; guests search a copy near them, and holds go home.

### Groups, upgrades and other sellers {#groups-channels}

A wedding takes twenty rooms for a weekend: a long hold of many rooms, with its own end date.

An upgrade, such as a Deluxe King guest moved to an empty suite, is the desk's choice on arrival. It changes no count we sold.

Other agencies selling the Alder's rooms call the same hold and confirm, with their own request keys. They sell from the same counts, so no seller can sell a room another already sold.
