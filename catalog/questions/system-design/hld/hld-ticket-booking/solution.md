## The question {#question}

A service sells seats for concerts and sports matches. A fan picks seats on a seat map, pays, and gets tickets. The same seat must never go to two people. Design the booking behind it, from one fan's click to a crowd of millions at one opening.

{{figure: question}}

Keep one problem in mind. Row 12 of the Saturday show at Harbour Stadium has four free seats, A to D.

At 10:00:00, Mira and Jonah both click seat A. Who gets it, and what is each of them told? Step 2 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many tickets, and how big is the biggest sale? | About {{daily_tickets}} on an ordinary day, over many small events. The biggest are stadiums of {{venue_seats}}, and about {{fans_at_open}} turn up around the opening. |
| Do fans pick exact seats? | Yes, from a seat map. They can also ask for the best seats left in a section. |
| How long may a buyer take to pay? | Long enough to type in a card, but not so long that seats sit idle. You decide. |
| How do we take money? | We have a payment system. It can set money aside on a card, take it later or release it. A retried request with the same key is safe. It answers within {{auth_timeout_s}}, or says pending. |
| Is there a limit for each buyer, and are there scripts? | {{max_per_buyer}} for each event. Resellers run scripts over thousands of accounts, and the venues want fans to get the seats. |
| How does the buyer learn the result? | On the page at once, and by email with the tickets. |
| Do we know which sales will be big? | Usually. The venue's team marks them, and now and then one surprises us. |
| When do fans arrive for a big sale? | The event page is up well before the opening, and most fans arrive in the half hour before it. |

So we're building a service that keeps the seats a buyer picks for a few minutes, frees them if nobody pays, and turns paid seats into tickets. How well it must work:

- Never twice. A seat goes to one buyer at most, whatever fails or retries.
- No charge without a seat. Money is taken only for seats that are sold.
- Seats nobody pays for come back on time, even if a worker has died.
- A crowd for one event slows its own line, not the site.
- Speed and scripts don't decide who gets in.

We're not building event search, prices that change during a sale, resale between fans, refunds, or scanning tickets at the gate.

## The numbers that matter {#numbers}

Three numbers decide the shape of this design.

An ordinary day sells {{daily_tickets}}, a few to each buyer, so about {{normal_orders}}. One database takes thousands of changes a second, so that's tiny.

So steps 1 to 7 use one database, and worry only about two buyers at once.

The biggest sale is different. About {{fans_at_open}} come for {{venue_seats}}.

That's {{fans_per_seat}}. Most fans won't get a seat whatever we build, so saying no quickly and fairly is part of the job.

And they all come at once. If each of them reloads every couple of seconds, the requests reach {{rush_over_store}} what one event's database can take. Step 8 starts from that number.

## Step 1: Hold a seat while the buyer pays {#first-hold}

Mira picks 12A and 12B. She needs a few minutes to type in her card, and nobody may take those seats meanwhile.

> Think first: What's the simplest way to keep 12A for Mira while she types in her card?

Keep a **seat hold**: seats kept for one buyer for a few minutes, while they pay. Start with the plainest one.

One database, the seat store, holds every seat of an event, a row per seat. Each row says whether the seat is free, held or sold, and which order holds it. An order is one buyer's attempt to buy, with its own row. The booking service, a set of servers that keep nothing themselves, does the work.

> Know first: a transaction is a group of changes that all happen or none do. They take effect together when it commits. Mira's hold writes her order and both seat rows in one transaction, so nobody ever sees an order without its seats.

Because all of an event's rows share one database, one transaction can change seats and an order together. {{fig:seat-rows}} shows the tables.

{{figure: seat-rows@first-hold}}

To hold, the booking service reads 12A, sees it free, and writes it held for Mira's order.

```sql
-- Mira holds 12A: read, then write
SELECT state FROM seats WHERE event_id = 'harbour-sat' AND seat = '12A';
-- the service sees 'free', then:
UPDATE seats SET state = 'held', order_id = 'mira-order'
WHERE event_id = 'harbour-sat' AND seat = '12A';
```

To pay, it charges her card, then writes the seats sold and makes a ticket for each. Charging before the hold would be worse: the seat could go while she types.

You could keep the hold as a lock in a shared cache instead, a fast store in memory that every server reaches. But then two places decide a seat, the cache and the database. Step 2 shows why the database alone should.

The cost is in the hold: a read, then a write, with time between them. What if Jonah's read lands in that gap?

## Step 2: Let only one buyer take a seat {#one-statement}

Here's the problem from the start. At 10:00:00, Mira's and Jonah's requests both read the seat. Both see it free, and both write it held. Both are told it's theirs.

> Think first: Mira and Jonah ask for 12A at the same moment. Where must the check and the change happen so only one wins?

{{figure: two-clicks@read-then-write}}

{{fig:two-clicks}} lays the two requests on one timeline. Reading again just before the write shrinks the gap, but never closes it. The check and the change must be one step, done by the database.

Make them one statement. It sets the seats held for this order, but only where they are still free.

```sql
-- Mira's hold for 12A and 12B, one statement
UPDATE seats SET state = 'held', order_id = 'mira-order'
WHERE event_id = 'harbour-sat' AND seat IN ('12A', '12B')
  AND state = 'free';
-- the database answers how many rows it changed
```

The database locks each row it changes. A row lock makes a second transaction wait for that row until the first one ends. So Jonah's statement waits for Mira's. Then it checks the row again as Mira committed it, finds it held, and changes nothing.

{{figure: two-clicks@one-statement}}

This is a **conditional update**: one statement that changes a row only if it still matches a condition, checked under the row's lock.

So Mira gets 12A, and is told so. Jonah's statement changed no rows, so he's told 12A is taken, and picks again.

A hold of two seats must get both or neither. The service compares the rows changed with the seats asked for. One short, it rolls the transaction back.

{{figure: row-twelve}}

In {{fig:row-twelve}}, Mira asks for seats A and B of row 12, and Jonah for B and C, in the same millisecond. Mira's statement changes both her rows. Jonah's changes only C, one short of two. So his transaction rolls back, C is free again, and he's told B is taken.

Every later write to a seat has the same shape. A sale or a release changes a seat only while its row still names this order.

Two holds that share seats can each lock one row and wait for the other for ever. The database spots this deadlock, stops one, and the service retries it.

| Option | Verdict |
|---|---|
| A lock key per seat in a shared cache, such as Redis | Breaks: the cache copies each write to a spare a moment later. If it dies and the spare takes over, a lock can vanish and the seat go to a second buyer |
| Lock the row, decide in the service, then write | Works at a cost: the lock is held for a trip to the service and back, so one slow server stalls every buyer behind it |
| One statement that changes only free seats | Our pick |

Two things are left to pay for. A losing buyer still costs a transaction, and every rule about a seat must fit in that one statement. The next step adds a rule.

## Step 3: Free the seats nobody pays for {#hold-ends}

Mira holds 12A and 12B, then closes her tab. The rows say held, for her order, for ever. Jonah never gets them.

> Think first: Mira closes her tab while holding two seats. How do they come back, even if every worker is down?

Give the hold an end time. Write it into each row as the database's own clock reads now, plus {{hold_min}}. This is a **time to live**: an end time kept with a record, after which it no longer counts.

Then change the rule that takes seats. A seat counts as free if it is free, or if it isn't sold and its end time has passed.

```sql
-- the hold, with an end time from the database's clock
UPDATE seats
SET state = 'held', order_id = 'mira-order',
    ends_at = now() + interval '10 minutes'
WHERE event_id = 'harbour-sat' AND seat IN ('12A', '12B')
  AND (state = 'free' OR (state <> 'sold' AND ends_at < now()));
```

{{figure: seat-rows@hold-ends}}

So a hold ends the moment its end time passes, and no worker has to act. Only the database's clock decides, so a server whose clock runs fast can't end a hold early. {{fig:seat-life}} shows the seat's life so far.

{{figure: seat-life@hold-ends}}

A sweeper, a small background job, still runs every few seconds. It marks lapsed rows free and releases their orders, by the database's clock. It only tidies. If it stops, seats can still be taken, as {{fig:tab-closed}} shows.

{{figure: tab-closed}}

| Option | Verdict |
|---|---|
| A timer for each hold that frees the seats when it fires | Breaks: the machine holding the timers restarts, and its holds keep their seats for ever |
| A sweeper that finds old holds and frees them | Works at a cost: while it's stopped or behind, every lapsed seat stays held |
| The end time in the row, part of the rule that takes seats | Our pick |

The catch: a seat nobody pays for sits held for {{hold_min}}. And while the sweeper is behind, a row can say held when its hold is over, so anything that reads a seat's state must read its end time too.

Holds end on their own now. But a hold travels over the network, and messages there get lost.

## Step 4: Make a resent request safe {#resend}

Mira's phone sends her hold for 12A and 12B. The database takes it, but the reply is lost in a tunnel. The app sends it again, and is told both seats are taken: by her own first hold.

> Think first: Mira's hold went through but its reply was lost. Her app sends it again. What should she get back?

{{figure: lost-reply@no-key}}

Never retrying leaves Mira unsure whether she holds seats. Treating the same buyer and seats as a repeat fails too: a fan who asks twice for "the two best seats left" may really want two orders.

So the app says which requests are the same. It makes a request key before it sends, and sends the same key with every retry. This is an **idempotency key**: a key the client sends with a request, so a resent copy is done only once.

The order row keeps the key, and the key is unique for the event. A repeat finds the order the first request made, and returns it.

{{figure: lost-reply@with-key}}

The order and its key are written in the same transaction as the hold. So a key is never saved without its seats, or seats without their key. A key lives as long as its order.

{{figure: seat-rows@resend}}

The cost is small. A unique index makes the database refuse a second order with the same key, and each hold does one lookup.

Holds are safe to resend now. Next, Mira pays, with seconds to spare.

## Step 5: Keep the seats while the card is checked {#paying}

Mira presses pay 10 seconds before her hold ends, and her card is slow.

It takes 25 seconds to be approved. By then her hold has lapsed, and Jonah has taken 12A.

> Think first: Mira presses pay with 10 seconds left, and her card takes 25. What should happen to her seats meanwhile?

When her card is approved, the sale checks each row, as step 2 says it must. It finds Jonah's order on 12A and rolls back. Mira has paid for seats she doesn't have, as {{fig:late-card}} shows.

{{figure: late-card@hold-only}}

A longer hold doesn't fix this. However long it is, a payment started near its end can outlast it.

Instead, pressing pay changes the hold. One statement turns the seats to paying, and moves their end time to now plus {{pay_grace_min}}. It does that only while the hold is still live. The order turns to paying in the same transaction.

```sql
UPDATE seats SET state = 'paying', ends_at = now() + interval '3 minutes'
WHERE event_id = 'harbour-sat' AND order_id = 'mira-order'
  AND state = 'held' AND ends_at > now();
```

The paying time is {{grace_over_timeout}} the longest the payment system takes, {{auth_timeout_s}}. So an answer, or pending, arrives well inside it. Nobody can take the seats while the card is checked.

{{figure: late-card@paying}}

The rule from step 3 still decides. A paying seat whose end time has passed is free to take, so a dead server can't keep seats for ever. And the sale now needs both: the seats still paying for this order, and the end time not yet passed, on the database's clock.

{{figure: seat-life@paying}}

If Mira presses pay after her hold has ended, the statement changes nothing, and she's told to pick again. A second press of pay changes nothing either, and returns the order's state.

Little is lost: seats can stay out of reach up to {{pay_grace_min}} after pay is pressed.

But we still charge the card in full, then sell. If the server dies between the two, Mira pays for nothing.

## Step 6: Take money only for sold seats {#charge-after}

A booking server charges Mira's card, then dies before the sale commits. Her paying time runs out, and 12A and 12B go back. She has paid for nothing.

> Think first: The card is approved, but the sale could still fail. In what order should money and seats move?

The payment system can do more than charge. It offers **authorize and capture**: setting money aside on a card first, and taking it only later.

{{figure: mira-pays}}

1. The transaction that turns the seats to paying also saves an attempt number on the order, counting her tries at paying, before any call.
2. The booking service asks the payment system to set the money aside. The call's key is the order id and the attempt, so a retry can't set money aside twice.
3. If the card is declined, the order goes back to held for {{retry_min}}, with the attempt plus one, and the page asks for another card. After {{max_attempts}}, the order is released and its seats go back.
4. If the money is set aside, one transaction sells. It turns the order from paying to confirmed, and the seats from paying to sold, only while they're still paying for this order before the end time. It writes the tickets too.
5. If every seat changed, the service takes the money with the same key, and marks the order money taken.
6. If fewer rows changed, the service rolls back and reads the order. An earlier try may have sold it and lost only its reply; then the service takes the money. Only an order that isn't confirmed gets its money released.

Tickets are unique on the event and the seat. That's a second guard: even a bug can't sell one seat twice.

{{figure: seat-rows@charge-after}}

A server can still die at any line. So a payment checker runs every few seconds to settle what a dead server left.

- An order still paying after its end time can't be sold any more. The checker first turns it from paying to released, only while it still says paying. Once that commits, it looks the order up in the payment system by key and releases any money set aside.
- A confirmed order without money taken gets its money taken. The key makes that safe to repeat.

The order row is the fence between the sale and the checker. Both change it only while it says paying, and its lock makes one wait for the other. Whichever commits first wins, and the other changes nothing. So a sale begun just before the end time never has its money released under it.

The sweeper from step 3 now skips paying orders, since they involve money. They're the checker's.

{{figure: seat-life@charge-after}}

| Option | Verdict |
|---|---|
| Charge in full, then sell | Works at a cost: a crash or a lost seat between the two means a refund |
| Sell first, then charge | Breaks: a declined card leaves a sold seat nobody paid for |
| Set money aside, sell, then take it | Our pick |

What it costs: three calls to the payment system instead of one. And while an answer is pending, Mira's page says still confirming.

Mira has her tickets now. She needs to hear it, by email too, and exactly once.

## Step 7: Tell the buyer what happened {#tell-buyer}

Mira should see the outcome on the page at once, and get her tickets by email. If the booking service emails after the sale commits, and dies in between, the email is lost. If it emails first, the sale might never commit.

> Think first: The sale commits, then the server dies. How does Mira still get her email, and only once?

A queue, a list of messages waiting for a worker, doesn't close the gap. A crash between the commit and putting the email on the queue still loses it.

So the sale writes the news in its own transaction. Every change to seats, a hold, paying, a release or a sale, adds a change row. It names the seats, their new state and end time, and the order. It commits with the seats, or not at all.

This is an **outbox**: a table of changes written in the same transaction as the data, which a relay then sends on.

{{figure: sale-commits}}

The relay is a small worker. It picks up change rows it hasn't handed on yet, hands each one on, then flags it as done, so a change that committed is never lost. It goes by the flag, not the last row number it saw: a row with a lower number can commit after a higher one.

After a crash, the relay may hand a row on twice. So the notifier, the worker that sends emails, keeps a list of orders it has emailed and skips a repeat. It acts on sales only. Later steps use the other change rows.

A crash just after sending, before the list is written, can still send one twice. That's rare, and better than none.

Mira's page doesn't wait for the email. It asks for her order's state: held, paying, confirmed or released.

| Option | Verdict |
|---|---|
| Email from the booking service after the commit | Breaks: a crash between the commit and the email loses it |
| Write the change in the same transaction, and a relay sends it | Our pick |

The trade: the email can come a few seconds after the page says confirmed.

One buyer is safe now. Then the biggest sale of the year opens.

## Step 8: Hold the crowd in a line {#line}

At the opening, {{fans_at_open}} want the event, and each one reloads every {{refresh_s}}.

That's {{rush_rps}}. Every reload reads the event's seats from its one database, which takes {{store_txn}}.

> Think first: {{rush_rps}} arrive at the opening, and the event's database takes {{store_txn}}. What do we put in front?

{{figure: crowd-load@rush}}

The rush is {{rush_over_store}} what the database takes, as {{fig:crowd-load}} shows. Adding booking servers doesn't help: they all end at the same rows.

So put a line in front, and let in only what the database can take. This is a **waiting room**: a line in front of a busy sale that lets fans in at the rate the system can take.

The venue's team turns the line on for a big event. Days before, the event gets a database of its own, so its crowd can't slow other events.

{{figure: fans-waiting}}

Fans join before the opening, and each gets a place in the line. For now, places go by arrival. The line keeps a mark, the last place it has let in, and moves it up each second. A fan whose place the mark has passed gets a pass, a note from us that lets them shop.

How fast does the mark rise? We plan to use {{target_util}} of the database, which leaves room for retries and the workers.

We assume a shopper's visit costs {{txn_per_shopper}} that do something: a hold, pay, the sale, recording the money taken. We assume {{losing_attempts}} more, holds that lose to another buyer.

So letting in {{admit_rate}} keeps the database at plan.

The pass is signed: our servers add a code made with a secret key, so nobody can forge or change it. It names one account and one event, and lapses after {{shop_min}}. The booking service checks the code, with no lookup.

A pass may also try only {{pass_holds}}, so no shopper costs more than the plan.

The line writes the mark into one small file each second. The edge serves it: servers near the fans that keep copies of small files, a CDN. Fans checking every {{poll_s}} make {{status_reads}}, and none reaches our servers.

{{figure: crowd-load@let-in}}

| Option | Verdict |
|---|---|
| Add booking servers | Breaks: they all end at the same rows of one database |
| Refuse requests over a limit | Breaks: random refusals reward whoever retries hardest, scripts most of all |
| A line in front, letting in what the database can take | Our pick |

What we give up: fans wait, most of them for nothing, and one event sells no faster than its database.

And the shoppers let in still reload their seat maps, from the seat store.

## Step 9: Show free seats without asking the store {#seat-map}

A minute after the opening, {{minute_in}} shoppers are inside.

Each seat map reloads every {{map_refresh_s}}, which makes {{map_reads}}.

> Think first: Every shopper inside reloads the seat map every few seconds. Where should the map come from?

{{figure: crowd-load@maps}}

Step 8's plan counted only holds, payments and sales. These map reads come on top, and their count alone nearly fills the database.

Each one is also a query over every seat, {{venue_seats}}. Together they would read {{map_rows}}, the same rows that holds must lock and change.

But a map doesn't need the rows. It needs one fact per seat: free or not. Store that fact as a **bitmap**: one bit for each item, here one bit a seat, set when the seat is free. The whole stadium is {{map_bytes}}.

{{figure: one-row}}

A map builder makes it from the change rows of step 7. It keeps each seat's last state and end time in memory. A seat whose end time has passed counts as free, by the same rule as the hold. Every second, the builder writes a new map, and the edge serves it.

The seat store never sees a map read. When the builder restarts, it reads the seats table once, then follows the change rows from there.

A map a few seconds old is fine, because the map never decides: the hold does. A fan who picks a seat taken a moment ago is told so at once, and picks again.

| Option | Verdict |
|---|---|
| Read the map from the seat store | Breaks: map reads go through the rows holds need, far more work than the database takes |
| Run the map query once a second, and let the edge serve the result | Works at a cost: one read of {{venue_seats}} a second on the seat store, which the change rows avoid |
| Read it from copies of the seat store | Works at a cost: each copy still reads every seat for every map, so it takes many copies |
| Push every change to every open page | Works at a cost: a connection held open per fan, and each change sent to every page |
| A small file of bits, rebuilt every second at the edge | Our pick |

In return, the map a fan sees can be a few seconds old: up to a second in the builder, then up to {{map_refresh_s}} until the page reloads. Some picks lose.

Meanwhile the mark keeps rising. Soon every seat is held, and fans still come in.

## Step 10: Keep selling once every seat is held {#all-held}

An order holds {{seats_per_order}} on average. Only {{hold_share}} of shoppers let in hold seats at all.

So {{first_wave}} are enough to take every seat. The last of them is let in about {{held_out_s}} after the opening.

A few minutes later, once they've picked, every seat is held.

> Think first: Every seat is held soon after the opening, but many won't be paid for. What do you tell the fans still waiting?

More shoppers now only lose, and their losing holds load the database. But saying sold out is wrong too. {{abandon_pct}} of holds end unpaid, and the fans who wanted those seats would have gone home.

So the mark follows what's free. The line reads the change rows, as the map builder does, and knows how many seats are free. It also knows how many shoppers are inside without a hold yet.

It pauses when the seats left, less what those shoppers are likely to take, reach zero. It resumes as holds lapse. Waiting fans are told that held seats may come back.

{{figure: sale-day}}

About {{back_seats}} come back, starting a little over {{hold_min}} after the opening.

They're enough for about {{second_wave}} more shoppers. Some of their holds lapse too, so smaller waves follow.

Paying seats can come back as well, when a card fails for the last time or a paying time runs out. So the line stays paused while any seat is paying. Once every seat is sold, nothing can come back, and the rest are told plainly: about {{told_no}}.

There's a price. Fans wait longer before they hear no, and the line depends on the change rows arriving. With stale counts, it would keep letting fans in.

So the relay also sends a heartbeat, a small message each second that says it's alive. If change rows and heartbeats both stop, the line pauses itself.

Who gets a place near the front, though? By arrival, scripts do.

## Step 11: Keep the line fair against scripts {#fair-line}

A reseller's scripts run {{bot_accounts}}. They all join in the first millisecond the line opens.

By arrival, they're let in within {{bot_fifo_s}}, and each buys {{max_per_buyer}}.

That's {{bot_fifo_share}} of the stadium.

> Think first: A reseller's scripts all join at the first millisecond. Where are they in your line?

{{figure: reseller@arrival}}

A challenge at checkout slows scripts a little, but they keep their places at the front.

So take the head start away. Each fan who joins before the opening gets a signed entry. It holds a number drawn from a secure random source, one built so nobody can guess or repeat its numbers.

At the opening, the line puts the entries in order of their numbers. Fans who join later get numbers above the draw's range, in order of arrival, so they come after. Arriving early gets you into the draw, not a better place.

The mark is now a drawn number, the highest let in so far. Each second, the line moves it past the next {{admit_rate}} entries. A fan's page compares its own number with the mark in the file, still with no lookup.

{{figure: reseller@chance}}

Each account now has about {{admitted_share}} chance of the first wave. So the reseller expects about {{bot_random_seats}}, not a third of the stadium.

To win more, resellers need more accounts. So accounts are made costly: one entry per account, a verified phone, and a pass bound to its account. The limit of {{max_per_buyer}} counts by account, by card and by address.

| Option | Verdict |
|---|---|
| By arrival | Breaks: scripts arrive first |
| Block scripts by their speed | Works at a cost: scripts slow down to look human |
| Draw places by chance before the opening, and limit each account | Our pick |

Two costs remain. Fans who came early feel cheated, and resellers buy more accounts, so the limits by card and address matter.

## The final design {#final}

This is the whole system.

{{figure: map}}

Two flows run through it. The first is Mira's ordinary purchase, from her click to her tickets.

{{figure: flow-buy}}

The second is a fan joining the line for the big sale.

{{figure: flow-line}}

And this is what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two buyers and one seat, the money, and the crowd. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the biggest sale, how long to pay, the payment system, scripts |
| 10 | Steps 1 to 3: the seats table, one statement, holds that end by their own time |
| 12 | Steps 4 to 7: retries, paying, money set aside, the change rows |
| 13 | Steps 8 to 10: the line, the seat map, the pause |
| 5 | Step 11: fairness against scripts |

Don't open with arithmetic. Say the ordinary day is small, then do the opening's sum when the crowd comes up. That sum, against one event's database, is what earns the line.

Expect a push on one of these, each answered under Go deeper.

- How do you pick the best seats left in a section, when thousands ask at once?
- The seat store fails mid-sale. What's lost?
- How do you keep a buyer under the limit?
- A card is approved after the paying time. What happens?
- A sale nobody marked as big gets a crowd. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two buyers and one seat, and broke the hold one way after another. Then the crowd came, and its numbers led.

1. One statement checks and changes a seat, so only one buyer wins.
2. An end time in the row frees a seat nobody pays for, by the database's clock.
3. A request key makes a resent hold safe.
4. Paying keeps the seats while the card is checked.
5. Money is set aside, the seats are sold, and only then is money taken.
6. Change rows in the same transaction tell the buyer, and feed the map and the line.
7. A line lets in what one event's database can take, and pauses when nothing is free.
8. Seat maps come from the change rows, at the edge.
9. A draw before the opening takes the scripts' head start away.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Thousands want the front rows {#front-rows}

"The best two seats left in section A" names no seats, and thousands ask it at once. If every request picks the same two seats, all but one lose.

So the search looks for a run of free seats in one row, starting from the best rows. It runs inside the hold's transaction and locks the run it picks. It passes over rows another hold has locked, with **SKIP LOCKED**: a way for a query to pass over rows another transaction has locked, instead of waiting.

{{figure: front-rows}}

Two shoppers asking at once get two different runs. The chosen seats still go through the conditional update, so none is taken twice.

### The seat store fails mid-sale {#store-fails}

The seat store keeps a copy. If the copy were updated a moment later, a failover would lose the last holds, and two buyers could hold one seat.

So the store uses **synchronous replication**: a commit waits until a copy has the change, so a failover loses nothing. A fan is told held only once the copy has the hold.

{{figure: store-fails}}

End times live in the rows, so they survive the failover. While the copy takes over, statements fail for a few seconds. The booking service retries them with their request keys, and the line slows the mark, so fans wait instead of failing.

The line's entries and mark are copied the same way. If the line restarts, it reads them back. A mark a moment stale only pauses letting fans in; nobody loses a place.

### Keeping each buyer under the limit {#buyer-limit}

Counting a buyer's seats with a query, then holding, is a read then a write again. Two holds from one buyer could both pass.

So keep a count row per buyer and event. The hold's transaction adds its seats to the count, only while the count stays within {{max_per_buyer}}. A lapse writes nothing, so the hold first clears the buyer's own lapsed holds, in the same transaction. Limits by card and address are checked the same way at the sale.

A pass has a budget too. The booking service counts holds per pass in a shared cache, and refuses holds past {{pass_holds}}, the one that wins plus the losing ones the plan allows. If the cache loses a count, a shopper gets a few spare tries, nothing worse. Paying needs no pass, since it acts on an order the shopper already holds.

### When payments slow down {#rate-recovers}

When payments slow, shoppers take longer to pay. Paying seats pile up, retries and order checks crowd the database, and sales fall.

So the line watches the database's measured load, not only the plan, and trims the rate when it passes the plan. That's **backpressure**: slowing what comes in when what's behind it slows down.

{{figure: slow-payments}}

The mark stops where it stood, so nobody loses a place. When the load falls, the rate climbs back in steps. Unused passes lapse after {{shop_min}}, so they don't pile up behind the trim.

### An approval after the paying time {#pending-late}

The payment system can say pending, then approve after Mira's paying time has ended. By then the sale can't commit, and her seats may be someone else's.

The payment checker sees her order still paying past its end time. It turns the order to released, then cancels the set-aside money by her key, so a late approval is released when it lands. It frees seats only while they're still paying for her order, so it never touches a new buyer's hold. Her page says her seats were released and nothing was taken.

Taking the money can also fail after a sale. The checker retries it by key. If the payment system finally refuses, the tickets are voided, the seats freed, and Mira is told.

### A sale nobody marked as big {#surprise-sale}

Sometimes a crowd comes for an event on a shared database. So the booking service counts each event's requests a second. Past a threshold, the line switches on for that event by itself.

Fans already holding seats keep going, and new visitors join the line. The threshold is set well below the shared database's limit, so it carries the first minute. Other events on it may slow for that minute. The event moves to its own database after the sale, not during it.

### A venue too big for one database {#bigger-venue}

Some events have more seats, or more buyers a second, than one database takes. Then split the event by section. That's **sharding**: splitting one set of data over several databases by a key.

A hold stays inside one section, so it's still one statement in one transaction. Standing areas with no seat numbers sell by count instead: one row holds how many are left, and a conditional update takes some while enough remain.

### Other ways {#other-ways}

**Optimistic locking**, writing only if a row's version hasn't changed since it was read, works too. It's a conditional update with one more column, and a loser retries.

The conditional update relies on the waiting statement checking the row again once the lock frees. Databases do that at read committed, a common isolation level, the setting for how much of other transactions' work one can see.

Locks held from a service across the network stall every buyer when a server pauses. And a lock with an end time can end while its owner still thinks it holds it.

Holds kept only in a cache are fast, but the cache then decides seats, and a failover can lose a hold.

A line by arrival, with challenges for scripts, is simpler than a draw. It suits sales where scripts aren't a worry.
