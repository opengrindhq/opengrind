## The question {#question}

A home-rental marketplace lets hosts list homes with prices and calendars. Guests search by place and dates, and book a stay. Two guests must never get the same night of the same home, and a host can block dates at any time. Design the booking, the search, the payment, the host's payout and the reviews.

{{figure: question}}

Here's one problem to keep in mind. Inés lets out Cliff Cottage, a small house by the sea. Ravi holds its Friday and Saturday nights, which keeps them his for {{hold_min}} while he pays.

He presses pay with ten seconds of his hold left. Count the seconds from that press. His card takes twenty-five seconds to answer: slow, but the payment system may take up to {{auth_timeout_s}}.

His hold ends at ten seconds, while the card is still deciding. At fifteen, Dana holds Saturday. At twenty-five, Ravi's card is approved, as {{fig:late-card}} shows.

What does Ravi pay, and what does he get? Step 6 answers it.

{{figure: late-card@question}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many homes and bookings are there? | About {{listings}}, and {{bookings_per_day}}, of {{nights_per_booking}} each on average. |
| How much do guests search? | About {{searches_per_booking}} for each stay booked, always by place and dates. |
| How far ahead can a guest book? Does the host approve each stay? | Up to {{calendar_days}} ahead. It's instant book: the guest holds the nights, pays, and the stay is confirmed. |
| Can hosts block dates? | At any time, from the app. Some also keep a calendar on another site, which we fetch every so often. |
| How out of date may a search be? | A few seconds. A booking never may. |
| What follows a stay? | The host is paid after check-in. Both sides can review for about two weeks after check-out. |
| What if a card is approved just as the hold runs out? | It happens. You decide what the guest gets, but they must never be charged for a stay they don't get. |

Two rules matter most. A night is never sold twice, whatever fails or is sent again, and a host's block never overlaps a guest's stay. And a guest is never charged for nights they don't get.

We're not building ranking, pricing models, messages, photos or maps. Nor disputes, refunds or taxes: the payment system is a service we use as it is.

## The numbers that matter {#numbers}

Three numbers shape the design.

Guests book {{bookings_per_day}}, and the busiest hour runs at {{peak_factor}} the average.

So bookings at peak come to {{peak_book_qps}}. It's a small load. Booking's problem is two people wanting one night, not speed.

Guests make {{searches_per_booking}} for every stay booked, so searches at peak come to {{peak_search_qps}}. That's hundreds of times booking, so search gets a store of its own.

The nights add up to {{night_rows}}, one per home for each day of the year ahead. That's many rows, but few bytes, so step 2 can afford a row for every one.

## Step 1: Let guests book a home's nights {#one-home}

A guest picks a home and two dates, and books the nights between them.

> Think first: What's the simplest way to book Friday and Saturday nights at Cliff Cottage, and to know they're free?

Keep two tables in one database, a program that stores tables and answers questions about them. The listings table has one row per home. The bookings table has one row per stay: its home, its guest, its check-in and its check-out.

{{figure: first-tables}}

A stay covers check-in up to, not including, check-out. Ravi comes on Friday and leaves on Sunday, so his stay is Friday and Saturday nights. A range like this, which holds its start but not its end, is a **half-open interval**.

Two stays clash when each one starts before the other ends. Ravi's Friday to Sunday and Dana's Saturday to Monday clash: both want Saturday. A guest's Sunday to Tuesday doesn't clash with Ravi. He leaves on Sunday morning, and their first night is Sunday.

{{figure: overlap}}

To book, the booking service, the program that takes the app's requests, asks whether any booking of the home clashes. If none does, it inserts the stay.

```sql
-- does anything clash with Friday to Sunday at Cliff Cottage?
SELECT count(*) FROM bookings
WHERE home = 'cliff-cottage'
  AND check_in  < '2027-06-06'   -- the other stay starts before ours ends
  AND check_out > '2027-06-04';  -- and ends after ours starts
-- nothing, so book it
INSERT INTO bookings (home, guest, check_in, check_out)
VALUES ('cliff-cottage', 'ravi', '2027-06-04', '2027-06-06');
```

A search runs the same test for every home in a town, and lists the ones with no clash.

You might keep each home's booked dates as a list on its row instead. But two writers who read the list at once each write back their own copy. The second overwrites the first, and one booking vanishes.

So every booking is a read, then a write, as two separate steps. That's fine while guests come one at a time. Two at once is another matter.

## Step 2: Never sell one night twice {#night-rows}

Ravi and Dana press book within a millisecond. Both reads find Saturday free. Both inserts succeed, and both are told Saturday is theirs.

{{figure: race@two-writes}}

> Think first: Ravi and Dana both want Saturday, at the same instant. What decides which of them gets it?

Wrapping both in one transaction doesn't help. A transaction is a group of statements, commands to the database, applied all together or not at all.

Most databases run by default at read committed. That's an isolation level, the setting for what one transaction sees of another. At that level, each transaction still reads Saturday free before the other writes.

| Option | Verdict |
|---|---|
| A lock key per home in a cache, a fast store in memory such as Redis | Breaks: the lock lives apart from the night, so a lost or expired one lets the second guest in |
| Lock the home's row, then check its stays in the service | Works at a cost: every writer must remember the lock, and a guest waits behind every writer of the home |
| A row only for each taken night, unique on home and night | Works at a cost: a night has a price, and soon other states, before anyone takes it |
| A ready row per night, taken by a statement that checks as it changes | Our pick |

So keep one row per night of each home: its state, free or sold, its price, and the booking that has it. The bookings table stays as the list of stays.

{{figure: night-table@taken}}

One transaction books a stay. First it locks the rows of the stay's nights, the earliest night first. No other writer can change them now. Then one statement changes them to sold, only where they are free.

```sql
BEGIN;
-- lock Ravi's nights, earliest first
SELECT night FROM nights
WHERE home = 'cliff-cottage' AND night >= '2027-06-04' AND night < '2027-06-06'
ORDER BY night
FOR UPDATE;
-- take them, only where free
UPDATE nights SET state = 'sold', booking = 'b-ravi'
WHERE home = 'cliff-cottage' AND night >= '2027-06-04' AND night < '2027-06-06'
  AND state = 'free';
-- two rows changed, two asked for: COMMIT. Fewer: ROLLBACK.
```

That update is a **conditional write**: a write that changes a row only if a condition still holds, checked as it writes. The service compares the rows changed with the nights asked for. If any is short, it rolls back, so a stay is booked whole or not at all.

Now replay the moment, as {{fig:race}} shows. Ravi's transaction locks Friday, then Saturday. Dana's asks for Saturday and waits.

When Ravi's commits, Dana's update finds Saturday sold and changes only Sunday. That's one row of two, so it rolls back, and Dana is told Saturday is taken.

{{figure: race@saturday-again}}

Why the earliest night first? Say one stay locked Saturday and then wanted Friday, while another held Friday and wanted Saturday. Each would wait for the other for ever. In date order, whoever gets the first shared night goes on.

Every night and booking of one home lives in one database, so one transaction covers a stay. The {{night_rows}} take {{night_bytes}}, counting their indexes, the lookup tables a database keeps to find rows fast.

One machine could hold that. We split anyway, so backups and recovery stay quick. Homes are spread over {{shards}}, each kept half full, with every home whole in one.

The split is for size, not speed: bookings come at {{peak_book_qps}}, which one database takes with ease. A daily job adds each home's row for the day a year ahead, at its usual price.

A guest who loses costs one statement that changes nothing. But the host edits the same calendar from another screen.

## Step 3: Let the host block nights at any time {#host-blocks}

Take another weekend, with every night free. Dana books Saturday and Sunday. At the same moment, Inés blocks Sunday from her phone.

> Think first: Inés blocks Sunday while Dana is booking it. How do we make sure only one of them wins?

Say host blocks lived in a table of their own. Dana's booking checks the blocks, and Inés's block checks the bookings. Each reads the other's table before either writes, so both are told yes, as {{fig:host-race}} shows.

{{figure: host-race@two-paths}}

Letting the host always win is no better. Dana was told she has Sunday, and she'd lose a stay she was promised.

So a block is the same transaction as a booking, ending in blocked instead of sold. Inés's app calls the listing service, where hosts edit their homes. It locks the nights in date order, and changes them to blocked, only where they are free.

Inés's transaction asks for Sunday's lock and waits. It's waiting on a **row lock**: a lock the database holds on one row until the transaction ends. When Dana's commits, Inés's statement checks Sunday again and finds it sold. It changes nothing, and Inés is told that Dana has Sunday.

{{figure: host-race@sunday-again}}

With one table and one statement for every writer, the database settles who gets each night. The cost: a host can't block a night a guest already has. The app shows who has it instead.

A sale is now final the moment it's made. But Ravi must pay first, and paying takes a while. Where do his nights wait meanwhile?

## Step 4: Keep the nights while the guest pays {#holds}

It's instant book. The guest holds the nights, pays, and only then is the stay confirmed. Ravi holds Friday and Saturday, then closes the tab.

> Think first: Ravi holds two nights and closes the tab. How do they come back, even if every worker is down?

His nights must come back to sale on their own once his hold lapses, that is, runs out.

| Option | Verdict |
|---|---|
| A timer per hold that frees the nights when it fires | Breaks: a restart loses the timers, and the nights stay held for ever |
| A cleanup job every minute that frees lapsed holds | Works at a cost: the nights stay held while the job is late or down |
| The end time in the row, checked by the statement that takes nights | Our pick |

A hold takes the nights with the same statement, ending in held. It also writes the hold's end, {{hold_min}} from now, into each row. And the statement that takes nights now treats a held night whose end has passed as free.

```sql
UPDATE nights
SET state = 'held', booking = 'b-ravi', held_until = now() + interval '10 minutes'
WHERE home = 'cliff-cottage' AND night >= '2027-06-04' AND night < '2027-06-06'
  AND (state = 'free' OR (state = 'held' AND held_until <= now()));
```

The time comes from `now()`, the database's own clock. Servers never pass in theirs: their clocks differ, and one running fast would free a hold early. One clock decides.

{{figure: night-states@holds}}

This is a **hold expiry**: the hold's end sits in the very rows it guards, so it lapses with nothing running. When Ravi's time is up, the next guest's statement finds his nights lapsed, and takes them.

{{figure: lapse}}

A sweeper, a small job that runs every minute, later sets lapsed holds back to free. Booking never waits for it. In {{fig:lapse}} it's down for a while, and Dana takes Saturday anyway.

The cost is nights out of sale while a guest decides. Some holds never end in a stay, so there are more holds than bookings. Each lasts {{hold_min}}, so about {{holds_open}} are open at once.

They keep {{held_nights}} out of sale, a tiny share of all nights.

Holds work. But phones lose replies, and a phone that loses one sends the hold again.

## Step 5: Make a resent hold safe {#retries}

Dana's hold succeeds, but her phone loses the reply and sends it again. The second statement finds Saturday and Sunday held, by Dana herself. So she is told her nights are taken.

{{figure: resend@no-key}}

> Think first: Dana's phone sends the same hold twice. What should the second one get?

Refusing it is wrong, since Dana holds the nights. Waiting longer in the app doesn't help: a lost reply looks the same however long it waits.

Instead, the app makes a fresh random key for each hold the guest asks for, and sends it with every try. The key is long and comes from a secure random source, one whose output can't be predicted. So nobody can guess another guest's.

The bookings table from step 1 now becomes the orders table. An order follows one stay from hold to payment. It keeps a status, such as holding or paying, the app's key, the hold's end and the price.

The table is unique on the key, so a second row with the same key is refused. Orders live in the home's database, beside its nights. A resend names the same home, so it reaches the same database, and the unique key catches it.

The order goes in first, in the same transaction as the hold. Were the nights taken first, a resend would find them held, change too few rows, and roll back before it reached the order.

```sql
BEGIN;
-- the order first, so a resend stops here
INSERT INTO orders (key, id, home, guest, check_in, check_out, status, held_until, price)
SELECT 'k-7f3a9c', 'b-dana', 'cliff-cottage', 'dana', '2027-06-05', '2027-06-07',
       'holding', now() + interval '10 minutes', sum(price)
FROM nights
WHERE home = 'cliff-cottage' AND night >= '2027-06-05' AND night < '2027-06-07'
ON CONFLICT (key) DO NOTHING;
-- nothing inserted: a resend, so answer with that order and stop
-- one row inserted: take the nights as in step 4, then COMMIT
```

A key like this is an **idempotency key**: the app sends it with every try, so a resent request is done once. A resent hold finds the order the first try made. It gets that order's state back: held until the same time, or lapsed if Dana waited too long.

{{figure: resend@with-key}}

One order, two nights, however many tries. It costs a column and a unique index, and keys are kept as long as their orders.

Now back to the problem from the start. Ravi presses pay with ten seconds left, and the card takes twenty-five.

## Step 6: Take money only for nights sold {#pay-after-sale}

Here's the problem again. Ravi's hold ends at ten seconds, and Dana holds Saturday at fifteen. Ravi's card is approved at twenty-five. Charge first, and Ravi has paid for a night that's Dana's.

> Think first: Ravi's card is approved after his hold has ended. What should he pay, and what should he get?

| Option | Verdict |
|---|---|
| Charge the card, then sell the nights | Breaks: when another guest wins, Ravi has paid for nothing and needs a refund |
| Sell the nights, then charge the card | Works at a cost: a declined card leaves sold nights to undo, and other guests were turned away meanwhile |
| Set money aside, sell, then take it, with the hold kept while paying | Our pick |

Longer holds only keep more nights out of sale, and a slow card can still outrun them.

Our pick starts at the pay button. Pressing it first switches the order's nights from held to paying, only if the hold is still live. Their end moves to {{pay_grace_min}} from now. A paying night lapses by its end time, like a held one.

Any answer from the payment system comes within {{auth_timeout_s}}. The paying time is {{grace_over_timeout}} that, so the answer arrives in time.

A declined card doesn't end the paying. The guest may try another card until the paying end passes. That end stays where the first press put it, so tries can't keep the nights for ever.

{{figure: night-states@pay-after-sale}}

Then the money and the nights move in three steps.

1. Set the money aside on the card. Nothing is taken yet.
2. Sell the nights: one statement changes them to sold, only where they are still paying for this order.
3. Take the money that was set aside. If the sale changed too few rows, release it instead.

Setting money aside this way is a **card authorization**. Taking it later is a capture, and giving it back is a release.

{{figure: pay-order}}

The sale checks who owns the nights, not the clock. So every statement that takes a night writes its new owner in `booking`, a host's block included. Freeing a night clears it.

```sql
BEGIN;
UPDATE nights SET state = 'sold'
WHERE home = 'cliff-cottage' AND night >= '2027-06-04' AND night < '2027-06-06'
  AND state = 'paying' AND booking = 'b-ravi';
-- two rows changed, two asked for: the order is sold too
UPDATE orders SET status = 'sold' WHERE id = 'b-ravi';
COMMIT;
-- fewer rows: ROLLBACK instead, then release the money
```

So even a little past the end, the sale goes through, unless the sweeper has freed the nights. If another guest took one, the sale changes too few rows, rolls back, and the money goes back to the card.

Now Ravi's case, in {{fig:late-card}}. He presses pay with ten seconds left, so his nights become paying, ending {{pay_grace_min}} from now. Dana's hold at fifteen seconds finds Saturday paying, not lapsed, and changes nothing.

At twenty-five, the card is approved and the money set aside. The sale changes two rows, two asked, so the money is taken.

{{figure: late-card@pay-after-sale}}

Ravi pays and gets his stay. Had he pressed pay after his hold lapsed, the switch to paying would change nothing. He'd be told at once, before any money moved.

Each call to the payment system carries a key: the order id and the call's kind, plus the try's number for an authorization. So a call sent twice is one payment, and a new card never gets the old card's decline back.

The order records each move as its status: paying, set aside, sold, then taken or released. The service can still crash between two moves. So a payment checker, a job that runs every minute, finishes what a crash left half done.

It takes only orders past their paying end, asks the payment system about each by its key, and finishes the moves. Go deeper follows a payment that stays pending.

In return, a paying hold keeps nights out of sale up to {{pay_grace_min}} longer. Ravi has his stay. But Inés is still unpaid, and nobody can review yet.

## Step 7: Pay the host and open reviews {#payout}

Inés is paid after Ravi checks in. Both can review for about two weeks after he leaves.

> Think first: The payout worker pays Inés, then crashes before marking the order. What stops a second payment?

A payout worker, a job that runs every few minutes, finds orders whose money was taken, past check-in, and not yet paid out. For each, it asks the payment system to pay the host, keyed by the order id and the word payout. Then it marks the order paid out.

Marking the order first, then paying, would be wrong. A crash between the two leaves Inés marked paid, and never paid.

So the worker pays first. If it crashes before marking the order, its next run pays again, with the same key. The payment system knows that key, so the second call is the same payment.

{{figure: payout}}

Work like this is **at-least-once**: it may run more than once, and it's safe because a repeat changes nothing. The same holds if two copies of the worker run at once.

Payment systems forget keys after a while. So before it retries a payout that's more than a little old, the worker asks by key whether it already went.

A paid-out order leaves the payout query before check-out, so reviews need a query of their own. The worker also finds orders past check-out with reviews not yet open, and opens them for about two weeks. Reviews live in a store of their own, apart from the calendar.

The cost is timing: a host is paid a few minutes after check-in, not to the second. The booking side is now whole. But search still reads the calendar store.

## Step 8: Answer searches away from the calendar store {#search-index}

Search arrives at {{peak_search_qps}}, against {{peak_book_qps}} for bookings. Each search checks every home in the area, for every night of the stay.

> Think first: Guests search hundreds of times for each stay they book. Should search read the calendar store?

An average search covers {{area_listings}}, and a stay has {{nights_per_booking}}. So a search reads thousands of night rows.

At peak, the store would read {{naive_reads}}, on the databases that decide bookings. {{fig:search-load}} draws the three to scale.

{{figure: search-load}}

There's a second problem. Homes are split over the databases by home, not by place. So every search would ask every one of the {{shards}}.

| Option | Verdict |
|---|---|
| Copies of the calendar store for search to read | Works at a cost: every search still asks every database and reads thousands of rows, so each database sees every search and needs many copies |
| Cache search results | Works at a cost: it helps little, since places, dates and filters combine endlessly and a search rarely repeats |
| A search index with a bitmap of free nights per home | Our pick |

Checking only the page of results against the store doesn't help either. Before there's a page, something has to find the free homes.

So search gets a store of its own. A search index is a separate store built for finding things. Ours holds every home with its place, its base price and a bitmap of free nights. The exact total comes from the calendar store once a guest picks a home.

That bitmap is an **availability bitmap**: one bit for each night of the year ahead, turned on while that night is free. A home's whole year fits in {{bitmap_bytes}}.

The index files each home under a square of the map, a map cell. A search takes the cells that cover the area, and the homes filed under them. Then it checks the stay's bits for each home, a quick test of a few bytes in memory.

{{figure: bitmap}}

In {{fig:bitmap}}, Dana wants Saturday and Sunday. Cliff Cottage's Saturday bit is clear, since Ravi has it, so it's left out. Harbour Flat has both bits set, so it's shown.

With each home's place, price and other details, the whole index is {{index_bytes}}. That fits in one machine's memory. So every search node, one machine of the search service, holds all of it.

We run each node at half of what it can answer, so a burst has room. We add one spare, so losing a node overloads nobody. That's {{search_replicas}} for the peak.

The index is a copy, so it lags: it runs a little behind the calendar store. That's fine, since the hold still checks the real rows. But how does the index learn of each hold, lapse and block, or a host's new price?

## Step 9: Keep search a few seconds behind {#feed-index}

Ravi's hold writes the calendar store. Then the booking service crashes before it tells the index. Cliff Cottage stays free in search for good, and every guest who tries it is refused.

{{figure: outbox@two-writes}}

> Think first: How does the index learn of Ravi's hold, even if the service crashes right after it?

| Option | Verdict |
|---|---|
| The service writes the store, then the index | Breaks: a crash between the two loses the index update for good |
| Rebuild the index from the store every few minutes | Works at a cost: search is minutes behind, and each rebuild reads every night |
| An outbox written with the change, relayed in order | Our pick |

Checking every result against the store would put search back on the store, the load step 8 just moved off it.

Our pick puts the note to search inside the change itself. Every change to a home's nights or its listing also writes a row to an outbox table, in the same transaction. If the change commits, so does its row; if it rolls back, neither is there.

The row carries what search needs: the home's whole bitmap of free nights, the date of its first night, its place and its base price. It also carries the home's version, a number on its listing row, raised by one in the same transaction. The daily job that adds a night writes a row too.

The sequence inside the transaction matters. It raises the version first, which locks the listing row. Only then does it read the nights and write the outbox row. Every writer keeps that sequence, so each change sees the one before, and a higher version is always newer.

So a home's writers now take turns on its listing row. Step 2 held that wait against locking the home's row. But a home gets only a few writes a day, so the wait is rare and short.

A relay, a small job, reads the outbox and puts each row on a queue, such as Kafka. A queue is a list of messages that readers work through in order. It's keyed by home: one home's rows all go to the same part of the queue, so they stay in order.

The relay deletes an outbox row only once the queue has it. If it dies in between, the row is simply sent again.

Every search node reads the whole queue, since each holds the whole index. It keeps a newer version over an older one. A row sent twice, or one that arrives late, changes nothing.

{{figure: outbox@sale-again}}

A table of changes written in the same transaction as the change, then relayed, is a **transactional outbox**.

The cost is a lag. A hold, a block or a new price shows in search within {{index_lag_s}}. A lapse waits for the sweeper first, so it can take about a minute.

At peak, holds, lapses and blocks change {{peak_changes_s}}. So in those few seconds, about {{stale_nights}} change, a tiny share of all nights.

{{figure: stale}}

A guest who holds one of those nights finds it gone, and goes straight back to search. That's {{fig:stale}}: Dana sees Cliff Cottage free for a moment, and her hold is refused.

If the relay stops, then search lags more and more, and more holds are refused. If the sweeper stops, lapsed nights look taken in search until it's back. Either way, nothing is sold wrong.

Every hold, sale and block of a home is written to one database. What if it fails?

## Step 10: Keep every hold when a database fails {#failover}

Each database has a primary, the copy that takes the writes, and replicas, copies that follow it. When the primary dies, a replica takes over.

Ravi's hold commits on the primary, and he is told. The primary dies before its replica has the change. The replica takes over without Ravi's hold, and Dana takes Saturday.

{{figure: failover@lost}}

> Think first: The primary dies just after telling Ravi he has the nights. What stops Dana from getting Saturday?

Copying to replicas in the background loses the last writes before a crash. Here, those are holds and sales that guests were already told about.

So a commit waits for one replica to confirm it has the change, before the guest is answered. Then the replica that takes over has every hold anyone was told about. This is **synchronous replication**: a commit that waits for a copy to have the change before it answers.

{{figure: failover@second-run}}

Other replicas may still lag, so only the confirmed one may take over. Before it does, the old primary is cut off from the network and its disks, so it can't take writes it would later lose.

Waiting for every replica would be safer still, but one slow or dead replica would stop every booking. One is enough.

What it costs: each commit waits a round trip to the replica and back, a millisecond or two, and holds its row locks that much longer. Bookings come at {{peak_book_qps}}, spread over every database, so the wait hardly shows.

If the confirming replica itself is down, writes wait until another replica is made the confirming one. Meanwhile holds and pays fail, and the app retries them with the same key. Search keeps working from its own index.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The first flow is a search.

{{figure: flow-search}}

1. Dana's app asks the search service for homes near the sea, Saturday to Monday.
2. A search node takes the map cells that cover the area, and the homes filed under them.
3. It keeps the homes whose bits are free for Saturday and Sunday, and returns a page.
4. The calendar store is never asked.

The second is a booking.

{{figure: flow-book}}

1. Dana's app sends a hold for Cliff Cottage, Saturday and Sunday, with a fresh key.
2. The booking service makes her order and holds both nights, only where free or lapsed, ending {{hold_min}} from now.
3. Two rows change, two asked. Once a replica has the change, Dana is told the nights are held.
4. The same transaction wrote an outbox row. The relay puts it on the queue, and search marks the nights taken.
5. Dana presses pay. The nights become paying, with {{pay_grace_min}} to finish.
6. The payment system sets the money aside, keyed by the order.
7. The calendar store sells both nights, only if they're still Dana's, and the money is taken.
8. After check-in, the payout worker pays Inés. After check-out, reviews open.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two people on one night, the money, and search. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: instant book, how fresh search must be, what follows a stay |
| 10 | Steps 1 to 3: the tables, night rows taken in one statement, host blocks |
| 15 | Steps 4 to 7: holds that end by time, keys, the money's order, payouts |
| 10 | Steps 8 and 9: the search index and how it learns of changes |
| 5 | Step 10 and a deep dive the interviewer picks |

Don't open with arithmetic. Do each sum where it decides something: search against booking, and the night rows.

Expect a push on one of these, each answered under Go deeper.

- A host's calendar on another site takes the same night. What happens?
- {{event_guests}} chase {{event_listings}} on a holiday weekend. What breaks?
- The card stays pending. What does the guest see?
- The relay stops at the evening peak. What do guests see?
- The index outgrows one machine. What now?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two tables, and let each person and each failure break them.

1. Two tables and a clash query: fine one guest at a time.
2. Two guests at once: a row per night, taken by a statement that checks as it changes.
3. A host's block: the same rows and statement, so one waits on the other's lock.
4. Paying takes time: a hold that ends by the time in its row.
5. A resent hold: a key from the app, unique on orders.
6. A late card: set the money aside, sell, then take it.
7. Payouts: a worker that's safe to repeat, keyed by the order.
8. Hundreds of searches per stay: an index of free-night bitmaps.
9. Keeping it current: an outbox in the same transaction.
10. A failed database: a commit waits for one replica.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Calendars kept on other sites {#outside-calendars}

About {{ical_share}} of homes also keep a calendar on another site. We pull it, fetching a fresh copy, every {{sync_interval_min}}.

Each pull blocks the nights booked elsewhere, night by night, through the same statement a host uses. Each such block records the site it came from. So a cancellation there frees only that site's blocks, never one the host made here.

It goes the other way too. We publish each home's taken nights as a calendar, and the other site pulls it.

{{figure: sync}}

Neither pull can prevent a clash. In {{fig:sync}}, Saturday is booked on the other site, then here, both between two pulls. The next pull finds both. Our sale stands, and the clash is flagged.

A person on our side then works it out with the host, and the guest hears from us at once. Pulling more often makes this rarer, never impossible.

### A holiday weekend in one city {#holiday}

On a holiday weekend, {{event_guests}} chase the homes of one city. That's {{guests_per_listing}} for each home.

{{figure: holiday}}

Each home lives whole in one database, so the rush spreads over many homes. A guest who loses costs one statement that changes nothing, then a fast "taken". Nothing is sold twice.

### A payment that stays pending {#pending}

Sometimes the payment system answers "pending": no decision yet. Or the booking service dies while waiting. The order stays in paying, and its nights lapse by their end time.

The payment checker takes only orders past their paying end. It asks about each, by the authorization's key, until the answer is final. Past a set limit, it cancels the authorization instead, so a late approval takes nothing.

With a final answer, it acts. If the money was set aside and the nights are still the order's, it sells them and takes the money. Otherwise it releases the money. The guest sees "confirming your payment" until then.

The service may also die after the sale and before taking the money. The order then shows sold, with the money set aside, and the checker takes it with the same capture key.

If the capture is refused for good, the checker frees the nights and tells the guest. Payouts look only at orders whose money was taken, so a host is never paid for money that never came.

### A ticket for each night sold {#second-guard}

A bug in the state rules could still sell a night twice. A second guard is cheap. Each sale also inserts one ticket row per night, in the same transaction, and the tickets table is unique on home and night.

A second sale of the same night then fails on the unique index.

### The relay stops at the evening peak {#relay-stops}

Say the relay stops for ten minutes at the evening peak. Holds and sales go on, since they never touch search. The outbox grows, and search shows the calendar as it was.

So more guests hold nights that are already gone, and they're told at once. When the relay comes back, it reads the outbox from where it stopped, in order. Repeats are dropped by version.

A lost search node is replaced by an empty one. It loads a recent copy of the index, reads the queue from the point that copy was made, and joins once it's caught up.

### A search index too big for one machine {#big-index}

If the index outgrew one machine, split it by area. A **geohash** is a short code for a square of the map, where nearby places share its first letters. Each search node holds some areas, and a busy city gets more nodes.

A search near an edge between areas asks both nodes, and merges their pages. A home's changes go to the nodes that hold its area.

### Serving several regions {#regions}

Each home's nights are decided in one region, the one nearest the home. Every region keeps a copy of the search index, so searches stay near the guest.

A far-away guest's hold travels to the home's region. That long round trip is fine for a hold. If a region fails over, its old primary is cut off first. That's **fencing**: it can't take writes after a copy takes over.

### Other pushes {#other-pushes}

A guest who cancels frees the nights through the same statement and outbox, and the refund is keyed by the order.

A host may change the price of held nights. The order recorded the price at the hold, so that price stands for this guest.

One guest is limited to a few open holds, so nobody keeps a town out of sale.

Old nights and orders move to cheaper storage once their stays are paid and reviewed.
