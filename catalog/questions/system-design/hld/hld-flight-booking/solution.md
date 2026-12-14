## The question {#question}

An airline sells seats on its own site. Travelers search routes and dates, pick a fare and seats, and pay for the seats and their bags.

Design the booking behind it. Search answers in seconds, and no seat is sold twice. The charge is exact to the cent. And a booking survives a payment that fails, is slow, or never answers.

{{figure: question}}

We'll follow one booking all the way. Ines books 14A and 14B on the Friday evening flight from Lisbon to Oslo, for herself and her sister. Theo wants 14A too, and whenever two things can happen at once, he's the second.

Here's one problem to keep in mind. Ines picks her seats at 19:00:00, and they're kept for her until 19:15:00. She presses pay at 19:14:40, and her bank takes 25 seconds to answer.

What should happen to 14A while her bank thinks? {{fig:late-pay}} shows those seconds, and step 7 answers it.

{{figure: late-pay@ask}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How big is the airline, and how far ahead can people book? | About {{flights_per_day}}, each with {{seats_per_flight}}, about {{load_factor}} full. Flights go on sale {{horizon_days}} ahead. |
| How many searches does each booking take? | About {{look_to_book}}. Travelers browse a lot and try other dates. |
| How fast must search be, and how fresh? | Results in about two seconds. Seats left may be a few seconds behind. The seat a traveler holds and the price they pay must be exact. |
| What does the payment system offer? | It can set money aside on a card, take it later, or release it. Each request carries a key, a label we choose, and a request sent again with the same key gets the first answer. We can ask what became of a key: approved, declined, pending or never seen. It answers within {{auth_timeout_s}}, sometimes with "pending". Releasing a key also stops a later approval of it. Card details never reach us. |
| What if a fare changes while someone is checking out? | You decide. The charge must equal the price the traveler saw, to the cent. |
| How long may a seat be kept while someone pays? | That's yours to decide. |
| What if a card is approved just as time runs out? | It happens, and you decide what the traveler gets. Nobody is ever charged for seats they don't get. |
| Connections, and several travelers? | Yes: direct flights and one-stop connections on our own network, for a few travelers at once. |

The payment system is the outside service that talks to banks; it never sees our seats. So we're building search with fares by class, holds on the seats a traveler picks, payment for every line of the price, and tickets by email.

How well: {{peak_search_qps}} at peak, the busiest hour, each answered in about two seconds. Search may trail by up to {{index_lag_s}}. A seat is sold once, whatever fails or retries, and the charge equals the price shown, in whole cents. Nobody is charged without a ticket.

Partner airlines, loyalty points, and changes and refunds are out of scope.

## Step 1: Search, hold and pay in one database {#one-database}

Start with the simplest system that lets travelers search, pick seats and pay.

> Think first: What's the simplest system that lets Ines search, hold two seats and pay?

One booking service, and one booking database with three tables. A table is a list of rows, one row per thing, each with the same fields.

Flights has a row per flight and date, with its fare in each fare class, a price level such as saver or flexible. Seats has a row per seat, with its state (free, held or sold) and the booking that holds it. Bookings has a row per booking, with its traveler and its state.

{{figure: seat-rows@rows}}

A search is a query over flights and fares: Ines asks for Lisbon to Oslo on Friday, and the database prices each fare class.

Paying can't come straight after picking. Ines needs minutes to type her card, and a seat sold to someone who never pays is lost. So picking makes a **seat hold**: the seat is kept for her booking for a short while, as she pays.

Here's the hold in SQL, the language we ask the database in. The service reads the seats first. If both are free, it then marks them held.

```sql
-- Ines holds 14A and 14B for booking KQXW
SELECT seat, state FROM seats
WHERE flight = 'LIS-OSL-FRI' AND seat IN ('14A', '14B');
-- the service sees both free, so it sends:
UPDATE seats SET state = 'held', booking = 'KQXW'
WHERE flight = 'LIS-OSL-FRI' AND seat IN ('14A', '14B');
```

Paying works out the price, charges her card through the payment system, marks the seats sold and emails her tickets.

That's fine for a small airline. But every search prices thousands of fares on the database that sells seats, and at our size search alone would swamp it.

## Step 2: Search without slowing the sale of seats {#busy-search}

Travelers search far more than they buy. At peak, they send {{peak_search_qps}}. One search prices {{lookups_per_search}}: hundreds of routes and dates, each with a few fares.

> Think first: At peak, searches need {{live_lookups}}. The booking database serves {{inventory_read_cap}}. Where does search read from?

Read live, search alone needs {{live_over_store}} what the database serves, as {{fig:load}} shows. One read can bring back several fares, but even at one read per route and date, search needs {{route_reads}}. And those reads land on the very rows that every hold must change.

{{figure: load}}

A cache is a fast store that keeps answers ready; a miss is a request it has no answer for. A read copy is a second database that copies every write and serves reads.

| Option | Verdict |
|---|---|
| Add read copies of the booking database | Works at a cost: dozens of full databases, each taking every seat write, only to answer browsing |
| Cache each search's result | Breaks: dates and party sizes vary widely, so many searches miss, and every miss is a full search on the database |
| A copy of the flights in memory on each search node, fed by changes | Our pick |

So search gets its own copy. There are {{flight_dates}} on sale, counting each date, and with their fares and seats left they take about {{index_bytes}}.

That fits in memory on one machine. So every search node, one of many servers that answer searches, holds the whole copy. A load balancer, which spreads requests across servers, sends each search to any node.

The copy hears about changes from the database itself. The booking database writes every commit, each change it saves for good, to its own log. A reader follows that log and puts each change on a queue, a list of messages read in order. Every search node applies them.

Reading a database's own log like this is **change data capture**.

{{figure: feeding-search}}

Each change carries its commit time, so a node knows its lag: how far behind it is. When nothing changes, the reader still sends the time every second, so a stalled reader shows up as lag too. A node more than {{index_lag_s}} behind stops taking searches until it catches up.

If every node falls behind at once, search keeps answering but marks its results as possibly out of date. Holds still decide.

The cost is that search can be wrong for a few seconds. In {{fig:stale}}, Ines holds 14A at 19:00:00, and Theo's search a second later still shows it free.

{{figure: stale}}

That's harmless, because search never decides anything. Theo's hold goes to the booking database, finds 14A held, and is refused. The hold is now the only judge, yet it still reads, then writes.

## Step 3: Give one seat to one traveler {#same-seat}

Ines and Theo press hold on 14A in the same millisecond. Both requests read 14A as free. Both write it held. Both are told it's theirs.

> Think first: Ines and Theo press hold on 14A in the same millisecond. Who gets it, and what decides?

{{figure: both-free}}

{{fig:both-free}} shows why. Each request reads before the other writes. That's a race: two requests whose result depends on which one goes first.

The fix is to make the check and the change one statement. The database runs it under the row's lock, a mark that makes any other write to that row wait its turn.

```sql
-- Ines's hold: change 14A and 14B only where they're free
UPDATE seats SET state = 'held', booking = 'KQXW'
WHERE flight = 'LIS-OSL-FRI' AND seat IN ('14A', '14B')
  AND state = 'free';
```

This is a **conditional update**: a write that changes a row only if a condition on it still holds, checked and changed in one step.

{{figure: one-wins}}

Theo's statement waits for Ines's to commit. Then it finds 14A held, and changes nothing, as {{fig:one-wins}} shows. The database reports rows changed: Ines got two, Theo none, so he's told the seat is gone.

A hold must be all its seats or none. It runs in a transaction, a group of writes that commit together or not at all. If Ines got 14A but not 14B, the service rolls the transaction back, undoing every write in it.

Two holds that lock the same seats in opposite orders could wait on each other for ever, a deadlock. The database spots it, aborts one, and the service retries it once.

| Option | Verdict |
|---|---|
| Read the seat, then write it held | Breaks: both requests read free before either writes |
| A lock per seat in a shared cache | Breaks: the cache isn't where the seat is sold. A failover, when a standby takes over, can lose Ines's lock while she pays |
| Lock the rows in a transaction, read them, then write | Works at a cost: correct, but the lock is held across round trips, each a message to the database and its answer back |
| One statement that changes only free seats | Our pick |

A sale also writes a fourth table, tickets, one row per seat sold. The database refuses a second ticket for the same seat on the same flight, so even a bug elsewhere can't sell 14A twice.

The rules for a free seat must now fit in one statement. And every hold is a write on one database, {{peak_hold_qps}} at peak. The airline's fare changes land there too, about {{fare_write_qps}} on average. One database still takes both with room to spare.

That leaves one problem. A traveler who holds seats and walks away keeps them for ever.

## Step 4: Give a seat back when nobody pays {#walk-away}

Ines holds 14A and 14B at 19:00:00. Then her phone rings, and she closes the tab.

> Think first: Ines holds 14A and closes the tab. How does the seat come back, and what if the job that frees seats is down?

A hold needs an end. Ours lasts {{hold_min}}, long enough to type a card and add a bag. That's its **TTL**, its time to live: how long a hold lasts before it ends by itself.

The obvious way is a job that frees ended holds every minute. That works, but while the job is down, unpaid seats stay stuck. An entry that expires in a cache is worse. The seat's truth would live in two places, and a cache that fails over loses entries.

Instead, write the end time on the seat's row. Then widen the rule for a free seat: nobody holds it, or its hold has ended.

```sql
-- Ines's hold, now with an end time
UPDATE seats SET state = 'held', booking = 'KQXW',
       held_until = now() + interval '15 minutes'
WHERE flight = 'LIS-OSL-FRI' AND seat IN ('14A', '14B')
  AND (state = 'free' OR (state = 'held' AND held_until <= now()));
```

{{figure: seat-rows@ends}}

At 19:15:00 exactly, the hold has ended and Ines's seats are free. The time `now()` is the database's own clock, so one clock judges every hold. Many booking servers' clocks would disagree by seconds.

A seat comes back the second its hold ends, and nothing has to run. In {{fig:lapse}}, Theo holds 14A at 19:15:01.

{{figure: lapse}}

A sweep, a small job that tidies up, still runs every minute. For held bookings past their end time, it sets the seats free and the booking released, so the seats-left counts in search catch up. It touches only bookings still held. If it stops, holds still end on time; search just shows those seats as taken a while longer.

The cost: a seat can sit unpaid for up to {{hold_min}}. At peak, at most {{open_holds}} are open, keeping {{held_seats}}. Spread over {{flight_dates}}, that's far less than one seat a flight, though a popular flight carries more than its share.

One thing is still worked out late: the price. Paying works it out again, from the fare as it is now.

## Step 5: Charge the price the traveler saw {#fare-moves}

Ines holds at 19:00:00 and sees her price. At 19:06 the fare rises from 189.50 to 209.00 euros a seat. She presses pay, the price is worked out again, and she's charged more than she agreed to.

> Think first: Ines's fare rises while she's paying. What does she pay, and who decides?

{{figure: fare-change}}

Fares change all the time. The airline's fare team rewrites each one in the booking database about {{fare_changes_each}}. So about {{change_in_hold}} of holds see their fare move before they end. That's {{price_moved_day}}, each one a hold where paying could charge a price never shown.

Charging the current fare, so the airline is never short, breaks her agreement. Locking the fare while anyone holds it is worse: one hold would stop the airline changing a fare for everyone.

Our pick is to fix the price when the seats are held. A pricing service is now the one place that works out a price. It reads the fares and returns every line: each fare, each tax, the seat fees, the bag.

The booking stores that price in the hold's own transaction, and paying charges exactly it. A price worked out once, then stored and charged as it is, is a **price quote**.

{{figure: price-lines@held}}

If the quote differs from the search result, which may be seconds behind, the page says so before she pays. A traveler who comes back after the hold ends gets a new quote.

The cost is small. On a rise, the airline carries the gap, never for longer than a hold. On a drop, the traveler pays the price she was shown.

The stored price must add up, though, and its lines and total can still disagree by a cent.

## Step 6: Make the lines add up to the cent {#one-cent}

Ines's page shows two tax lines of 14.21 euros, so 28.42 of tax. But the code that charges her taxes the total, gets 28.43, and charges her a cent more than her lines.

> Think first: The page shows two tax lines of 14.21. Where does the charge come from, so it can't be 28.43?

Work it in cents. Each fare is 18950 cents, taxed at 7.5%. That's 1421.25 cents a seat, rounded to 1421. Two lines make 2842.

Now tax the total of 37900 instead. That's 2842.5, which rounds up to 2843. {{fig:cents}} puts the two side by side.

{{figure: cents}}

Neither sum is wrong. They round in different places. So pick one place, and round only there.

The pricing service rounds each line once, where it makes the line. The total is the exact sum of the lines. Nothing downstream works out tax again, or rounds again, so the page and the card can't differ by a cent.

{{figure: price-lines@summed}}

Every amount is stored in **minor units**: money counted in its smallest unit, here cents, as whole numbers.

> Know first: floating point, a computer's usual numbers with a decimal point, can't hold most cents exactly. In it, 0.1 plus 0.2 is not quite 0.3, and the error grows as amounts add up.

What this costs: the pricing service owns every rounding rule, and a new tax is a new line there.

Paying takes time, though. Ines presses pay near the end of her hold, and her bank is slow.

## Step 7: Keep the seats while the bank answers {#slow-bank}

Back to the problem from the start. Ines presses pay at 19:14:40, twenty seconds before her hold ends, and her bank takes 25 seconds.

At 19:15:02 Theo holds 14A. At 19:15:05, Ines's card is charged for a seat that's now Theo's.

> Think first: Ines presses pay twenty seconds before her hold ends, and her bank takes 25. What stops Theo taking 14A?

{{figure: late-pay@theo}}

Making every hold longer won't help. Someone always presses pay near the end, however long the hold is. Extending the hold while the traveler is active works, but a traveler then keeps seats for as long as the tab is open.

Pressing pay should change the hold instead. One transaction works only while the hold is live, before its end time. It sets the seats' end time to {{pay_grace_min}} from now, and moves the booking from held to paying. Nobody can take the seats in that time, and the sweep leaves paying bookings alone.

```sql
-- Ines presses pay at 19:14:40, in one transaction
UPDATE seats SET held_until = now() + interval '5 minutes'
WHERE booking = 'KQXW' AND state = 'held' AND held_until > now();
-- both seats changed, so:
UPDATE bookings SET state = 'paying' WHERE id = 'KQXW' AND state = 'held';
```

{{figure: late-pay@kept}}

The payment system answers within {{auth_timeout_s}}: approved, declined or pending. So the paying time is far longer than its longest wait, with room to send the request again.

Approved, the booking moves from paying to sold. Declined, it moves back to held. The booking row kept the hold's own end time, 19:15:00, so the seats get it back, and the page asks for another card.

If that end time has passed, or she has used all {{pay_attempt_cap}}, a decline releases the booking instead. So declines can't keep seats for ever.

These moves make a **state machine**: a booking's states, and the only moves allowed between them. Each move is a conditional update on the booking's state, so a move that's no longer allowed changes nothing.

{{figure: booking-life@paying}}

The cost: a seat can now be kept a few minutes longer than a hold. And pressing pay after the hold ends is refused: Ines starts again, with a new hold and a new quote.

The bank now has time to answer. But the answer itself can go missing on its way back to us.

## Step 8: Make a retried payment one payment {#lost-reply}

The booking service asks the payment system to charge Ines. The charge goes through, but the reply is lost on the way back. The service sends the request again, and Ines is charged twice.

> Think first: The reply to Ines's payment is lost, and the service sends it again. How does that not charge her twice?

{{figure: double-charge@lost}}

Never retrying won't do: a lost reply would leave Ines not knowing whether she paid. Our own records can't help either, since they can't tell whether the first request reached the bank.

The answer is the key the payment system already takes. It remembers each key with its first answer, so a repeat gets that answer back, not a second charge. That's an **idempotency key**: a key sent with a request, so the same request sent twice is done once.

{{figure: double-charge@keyed}}

Ines's key is her booking id and the attempt number: KQXW, attempt one. The booking service writes the attempt number on the booking before it calls. If the service crashes mid-call, before any answer, the key can be built again and asked about. A new attempt, after a decline, gets a new number, so a new card is a new request.

The hold works the same way. Ines's app makes a random booking id, tied to her account, and keeps it until it hears back. The hold's transaction first inserts the booking row under that id. If the id is already there, the hold already ran, so the service returns the stored hold.

The cost: every key must outlive a crash. The app keeps the hold's id, and the booking row keeps the attempt number. A key the server made at random, then lost in a crash, couldn't be asked about again.

Some attempts never get an answer in time, though. The payment system says pending, or the booking service dies mid-call. Then the booking sits in paying.

## Step 9: Settle a payment that never answered {#no-answer}

Ines presses pay, and the payment system says pending: her bank hasn't decided. Then her paying time runs out. Nobody is waiting for the answer any more, and her seats are still kept for her booking.

> Think first: The payment system says pending, and the paying time runs out. What happens to the seats and the money?

It isn't rare. Of {{pay_attempts_day}}, about {{unknown_day}} still have no answer when the paying time ends.

{{figure: unanswered@day}}

Treating no answer as a decline breaks: the money may still be taken, for seats Theo now holds. Keeping the seats until an answer comes breaks too, since an answer may never come.

We need a settling job. Every few seconds, it finds the bookings still paying with no answer yet, and asks the payment system about each one by its key. Checking our records against the payment system's, and settling any that disagree, is **reconciliation**.

{{figure: settle}}

What the job does depends on the answer.

1. Approved: it runs the same sale as a normal payment, right away.
2. Declined: it makes the same move as a decline in step 7.
3. Pending, or a key never seen: it asks again a few seconds later. A key never seen may be a request still on its way. Once the paying time is up, it releases the booking, since the seats can't wait for ever.

The payment system can also call us when a bank decides. That call is a hint that makes the job ask at once. Calls get lost, so the job still asks.

Every move starts from paying, as a conditional update, so the job and the booking service can race on one booking safely. If the service's sale lands first, the job's release finds the booking sold and changes nothing. If the job lands first, the late sale finds it released.

{{figure: booking-life@settled}}

Ines's page says "confirming your payment", and an email tells her the outcome either way.

The late ones are the price. About {{late_day}} are approved only after the paying time. By then the job has released the booking, and the seats may be Theo's, as in {{fig:too-late}}. The money is taken anyway, so Ines gets a refund days later.

{{figure: too-late@late}}

That breaks a requirement. Ines was charged for seats she didn't get, and a refund doesn't undo that.

## Step 10: Take money only for seats that are sold {#late-approval}

A traveler must never be charged for seats they don't get. But Ines's bank said pending, then approved at 19:21:00. Theo took 14A at 19:20:10. She's been charged, for nothing.

> Think first: The approval lands after Theo has the seat. How do we make sure Ines is never charged?

The trouble is the order: we take the money first, and only then try to sell. Refunding when the seats are gone still charges her, and she waits days.

So take the money in two moves, which the payment system already offers. Setting money aside on a card first, and taking it later, is **authorize and capture**.

{{figure: money-order}}

1. Ines presses pay. The booking service asks the payment system to set the money aside, by key.
2. Approved. The sale sells the seats and writes the tickets, only while the booking is still paying and the seats are still its own.
3. Only after the sale is the money taken, by key.

If the seats are gone, nothing is taken. Whoever finds them gone, the booking service or the settling job, releases the booking. The same transaction marks it "money to release". Then it releases the money by key.

The settling job retries every marked booking until the payment system confirms. Releasing a key also stops a later approval of it, so Ines's approval at 19:21:00 comes to nothing.

{{figure: too-late@released}}

The order of those two releases matters. Release the money first, and a sale could slip in between and sell seats with no money behind them. Release the booking first, and any later sale finds it released. The mark makes sure the money follows, even if the job dies in between.

{{figure: booking-life@aside}}

Ines sees money set aside on her card, then freed: never a charge and a refund.

The price is two calls to the payment system per booking. And taking the money is now its own step, after the sale. That opens a new gap: the sale commits, and the server dies before it takes the money.

## Step 11: Finish the sale's work after a crash {#server-dies}

Ines's sale commits: her seats are sold and her tickets written. Then the booking service dies. Her money is never taken, and no email comes.

> Think first: The sale commits and the server dies before taking Ines's money. How does the money still get taken, once?

{{figure: crash@dies}}

Taking the money right after the commit loses it to a crash between the two. A message put on a queue after the commit is lost the same way.

Write the work with the sale, then. In the same transaction that sells the seats, write two job rows: take the money, and send the tickets. Jobs written in the same transaction as the change they follow, and sent on after it commits, make an **outbox**.

The jobs need no new queue. They leave on the same queue of committed changes that feeds search. Job workers, small servers that run these jobs, read them from there. If the sale commits, its jobs exist, whatever dies next.

{{figure: crash@kept}}

A queue can hand out a job twice, for instance when a worker dies halfway. Each job is keyed by its booking and its kind, take money or send tickets. A worker records it done once finished, so a job seen again after that is skipped.

A worker that dies before recording runs it again. Taking the money carries its own key, so it's taken once, as {{fig:duplicate}} shows. A second email is harmless.

{{figure: duplicate}}

The cost: money set aside waits until its job runs. A card keeps it set aside for days, so the job retries for days, then goes to a person. The tickets stay sold, and that's the final design.

## The final design {#final}

{{figure: map}}

Three flows run through it on a normal day. The first is Theo's search.

{{figure: flow-search}}

1. Theo's app sends the search to any search node.
2. The node prices the routes and dates from its own memory, connections included.
3. It returns the cheapest fare in each class, with the seats left.

The second is Ines's hold.

{{figure: flow-hold}}

1. Ines's app sends the hold, with a booking id it made.
2. The booking service asks the pricing service for the price.
3. It gets back every line in whole cents, and their sum.
4. In one transaction, one statement holds both seats where they're free, with an end time, all or none. The booking stores the price.
5. The page shows the price and when the hold ends.

The third is her payment, with a bank that answers in a second.

{{figure: flow-pay}}

1. Ines presses pay at 19:04.
2. One transaction moves the booking to paying, and sets the seats' end time {{pay_grace_min}} from now.
3. The booking service asks the payment system to set the money aside. The key is the booking and the attempt.
4. Approved. One transaction sells the seats, writes the tickets, confirms the booking and writes the two jobs.
5. The jobs leave on the queue of changes. One worker takes the money by key, and another emails the tickets.
6. The same changes reach every search node, so both seats show as sold.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: one seat and two travelers, the price, and payments that go wrong. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the size, how fresh search must be, what the payment system offers |
| 5 | Steps 1 and 2: one database, then search on its own copy |
| 10 | Steps 3 and 4: one statement per hold, and holds that end |
| 7 | Steps 5 and 6: the price fixed with the hold, in cents |
| 18 | Steps 7 to 11: paying, keys, settling, money set aside, jobs written with the sale |

Don't open with arithmetic. One sum decides the design: searches against what the database serves. Do it when you reach search.

Expect a push on one of these, each answered under Go deeper.

- How many search nodes, and what happens when one restarts?
- Does one database still hold when the airline grows?
- A trip on two flights: what if the second leg is gone?
- The database fails over. Can a sold seat be lost?
- How do you stop a cheap fare class selling too many seats, or sell more tickets than seats on purpose?
- A popular flight goes on sale, and bots hold seats. What now?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one database, and let each moment on Ines's way to her tickets break it. Each fix lives somewhere on the final map.

1. Search load: a copy in memory on every search node, fed by the database's log.
2. Two holds on one seat: one statement that changes only free seats.
3. A traveler who walks away: an end time on the seat, judged by the database's clock.
4. A fare that moves: the price fixed with the hold, in whole cents, with lines that add up.
5. A slow bank: pressing pay moves the booking to paying and keeps the seats.
6. A lost reply: a key made from the booking and the attempt.
7. No answer: a settling job that asks by key.
8. A late approval: money set aside, the seats sold, then the money taken.
9. A crash after the sale: jobs written in the sale's own transaction.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Sizing search, and a node that restarts {#search-fleet}

One search node answers {{search_node_qps}} at its limit. We plan to use {{target_util}} of it, to leave room for bursts. So the peak needs {{search_nodes}}, one of them spare.

Connections take the most work. A node joins two flights at a shared airport, with a workable layover between them, then prices the pair.

Changes can arrive twice, or out of order, after the log reader restarts. So each flight in the copy carries the version of its last change, and a node skips any change older than the one it holds. A repeat does no harm.

A restarted node doesn't start empty. It loads a recent snapshot of the copy, then reads the queue from the place the snapshot names. It takes searches only once it's within {{index_lag_s}} of the database.

{{figure: node-restart}}

### Splitting the booking database by flight {#split-by-flight}

One database takes the peak of {{peak_hold_qps}}, and the fare changes, with room to spare. So split it for other reasons: when the data outgrows one machine, or when one database's failure would stop every sale at once.

Split by flight. Each flight, its seats, its fares and the bookings that start on it live on one database. A hold on one flight still touches one database, and its statement doesn't change. Search doesn't notice: every database feeds the same queue.

### A trip on two flights {#two-flights}

Once flights live on different databases, a trip from Lisbon to Oslo through Amsterdam holds seats on two. One statement can't cover both.

So hold the legs one at a time, in a fixed order, with one booking id and one end time. If a later leg is refused, release the earlier ones, or let them end on their own, since they carry the same end time.

{{figure: two-legs}}

The sale can't simply go leg by leg. If leg two's seats were taken after leg one sold, Ines would hold half a trip. And leg two's database can't see whether the booking, on leg one's database, is still paying.

So the sale runs in two rounds. First, on each leg's database, a conditional update moves this booking's held seats to selling, a state no hold can take. If any leg refuses, the sale puts the others back, releases the booking, then releases the money.

Once every leg is selling, one conditional update on the booking records the decision: sold, only if still paying. Then each leg marks its seats sold. If a server dies midway, the settling job reads the decision on the booking and finishes every leg the same way.

### When a flight's database fails over {#failover}

A database keeps a replica, a copy kept up to date, ready to take over. If the replica is copied without waiting, a failover loses the last commits, and a sold seat could come back as free.

So the replica confirms each commit before the traveler is told. That costs a few milliseconds on every hold and sale, cheap at our rate.

After a failover, the new machine's clock judges every hold. Keep clocks in sync, and accept that a hold may end a second early or late.

### Fare classes and overbooking {#fare-limits}

A cheap fare class sells only so many seats. Two holds on its last cheap seat race like two holds on 14A, but on a count, not a row.

So the hold also locks the class's row for that flight. In the same transaction, it counts sold seats plus live holds in the class. If they've reached the limit, the hold gets the next class's price instead, and the page says so.

**Overbooking** sells a few more tickets than seats, because some travelers never fly. Then a ticket isn't tied to one seat when it's sold. The hold counts against the flight's limit instead, and seats are given out at check-in.

This changes the promise. Each seat still goes to one person, but tickets may outnumber seats.

### One flight on sale to thousands at once {#busy-flight}

A fare sale on one route sends thousands of holds at one flight's rows. Each waits for the locks ahead of it, and most find their seats gone.

A waiting line in front of that flight helps. It lets in about as many travelers as there are seats left, and tells the rest where they stand.

Bots that hold seats without paying get caps: a few live holds per account and per card. A client that holds far more than it buys is checked before its next hold.

### Prices in other currencies {#currencies}

The smallest unit differs by currency. Some have no unit below the whole, and some count three digits below it.

So each amount carries its currency, and the pricing service rounds each line by that currency's rule. Converting from one currency to another is a line of its own, rounded once.

### What breaks first, and what we watch {#what-breaks}

| What breaks | What the traveler sees | What we watch |
|---|---|---|
| Search falls behind | Seats shown that are gone, and more refused holds | Each node's lag, against {{index_lag_s}} |
| The payment system slows | "Confirming your payment" more often | Time to answer, and the share that's pending |
| The settling job falls behind | Seats kept in paying for longer | Bookings still paying past their time |
| Jobs to take money fail | Nothing yet, until money set aside runs out | Jobs not done after an hour |
