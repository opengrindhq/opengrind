## The question {#question}

A food delivery app links customers, restaurants and couriers in one big city. At 19:40 Nora orders a noodle bowl from Saffron House. The kitchen cooks it, and a courier carries it to her door while she watches when it will arrive. Design how orders meet couriers, how that time stays current, and how money stays exact.

{{figure: question}}

A courier carries one order at a time, and must never be given two. Nobody may be charged for food that didn't arrive, or charged twice.

Here's one problem to keep in mind. In the dinner rush, the busiest stretch of the evening, Nora's order and Omar's order from Bento Bar need a courier in the same second.

Theo and Ivy are free, and {{fig:two-orders}} shows each one's trip to each kitchen. Who should go where? Step 4 answers it.

{{figure: two-orders@case}}

## What we're building {#scope}

| You ask | They say |
|---|---|
| How many orders, and when? | About {{orders_per_day}} in one big city. {{dinner_share}} fall in a dinner window of {{dinner_window_h}}, and the busiest minutes run at {{burst_factor}} the window's average. |
| How many couriers, and how do we hear from them? | About {{couriers_online}} online at the peak, the busiest time. Each courier's app sends where it is every {{ping_s}}. A courier carries one order at a time. |
| Who decides when a courier sets off? | We do. A kitchen takes about {{prep_min}}, and a courier needs about {{pickup_travel_min}} to get there. |
| How do we time a trip? | A routing service, an outside service that times a trip by road. We use it as it is, {{routing_qps}} at most. |
| How do we take money? | A card provider, the company that runs card payments for us. It can set money aside, take it later, release it, and say what became of a hold. A key makes a repeated call safe. Card details never reach us. |
| What does the customer see? | An arrival time that stays current, and the courier as a dot on a map. |
| What goes wrong? | A courier drops out after accepting on about {{reassign_pct}} of orders. An order can fail to arrive, a refund can be partial, and the card provider sometimes doesn't answer. |

So we take an order and tell the restaurant. We match each order to a nearby courier who reaches the kitchen as the food is ready, and never give a courier two. We keep the arrival time current. And we take money only for food that arrived, refund exactly, and never charge twice.

In the busiest minutes, {{burst_rps}} arrive. A courier's place should be at most a few seconds old, and routing has its limit.

We're not building restaurant search, menus and prices, courier pay and ratings, one courier carrying several orders, or other cities.

## Step 1: Take an order and tell the kitchen {#take-order}

Nora taps Place. The order must reach Saffron House once, and be kept.

> Think first: The signal drops just after Nora taps Place, and the app sends the order again. How many orders does Saffron House get?

Start simple. Nora's app sends the order to an order service, the program that takes orders in. It keeps nothing itself, so many copies of it run behind a load balancer, a box that spreads requests across them.

It writes the order to the order store, the database that holds every order, and in the same transaction an event: what happened, and when. A transaction is a group of writes that land together or not at all, so the order and its history never disagree.

{{figure: order-row}}

```sql
-- Nora's order, at 19:40
-- BEGIN and COMMIT wrap one transaction; now() is the store's clock
BEGIN;
INSERT INTO orders (id, key, customer, restaurant, state)
VALUES ('N7', 'K4Q', 'Nora', 'Saffron House', 'placed');
INSERT INTO order_events (order_id, event, at) VALUES ('N7', 'placed', now());
COMMIT;
```

Now the dropped signal. The reply is lost, so the app sends the order again, and Saffron House could cook two bowls.

So the phone makes a key for the order before it sends it, and sends the same key every time. The key column is unique, so a second order with that key finds the first, as {{fig:retried-tap}} shows. A key that makes a repeated request count once is an **idempotency key**.

{{figure: retried-tap}}

Refusing a second order from Nora to Saffron House within a minute wouldn't do. Nora may really want two bowls. And two copies arriving at the same moment would each find no earlier order, so both get in.

Saffron House's tablet keeps a connection open to the order service, so a new order arrives at once. If that connection drops, the tablet asks again for every open order it hasn't confirmed. The kitchen accepts, and says how long the food will take.

The cost is one write for each order, {{burst_rps}} at the busiest, which one store takes easily. It copies every write to a second machine before answering, so losing a machine loses no order.

Nobody carries the food yet.

## Step 2: Find the free couriers near a kitchen {#courier-index}

Saffron House's order needs a courier, and the free ones closest to the kitchen are the ones to ask.

> Think first: Couriers move all the time. Where do we keep where they are, and how do we find the ones near Saffron House?

Each courier's app sends where it is every {{ping_s}}. Across the city, that's {{ping_rate}}.

| Option | Verdict |
|---|---|
| Ask every courier's phone where it is | Breaks: a call to every courier online, for every order |
| Write each place to the order store, and search by distance | Works at a cost: a write to disk for every update, for a place that's out of date in seconds |
| Keep places in memory, by grid cell | Our pick |

We keep each courier's newest place in memory, with whether they're free. The city is cut into small square cells, and each cell lists the couriers in it. An index that finds things by where they are is a **geospatial index**.

{{figure: nearby-couriers}}

To find couriers near Saffron House, we look in its cell and the eight cells around it, as {{fig:nearby-couriers}} shows. If too few there are free, we widen to the next ring of cells.

A courier whose updates stop drops out after a few missed ones. All {{couriers_online}} take {{index_bytes}}, so one machine holds the whole city, with a spare fed the same updates.

The cost: memory is lost on a restart. A restarted index is empty until each courier's next update, {{ping_s}} later, so matching pauses that long. It learns who is free from the order store, which also keeps a row for each courier, as step 4 shows.

Now, when should a courier set off? Sent now, Theo waits at Saffron House long before the food is ready.

## Step 3: Send the courier as the food is nearly ready {#send-late}

Saffron House accepts Nora's order at 19:41, and says the bowl takes {{prep_min}}. Theo, a courier nearby, is a short trip away.

> Think first: Saffron House needs {{prep_min}} and Theo needs {{pickup_travel_min}} to get there. When should Theo set off?

Sent at once, Theo arrives at 19:46 and waits at the door until 19:56, as {{fig:kitchen-wait}} shows. Ten minutes at one door sounds small, but not across the city.

{{figure: kitchen-wait}}

A courier sent at once is busy from the kitchen's accept to the door: the prep time, the handover of the bag, and the trip to the customer. At the dinner average, that keeps {{busy_early}} busy, nearly all of the {{couriers_online}} online.

So wait. When the kitchen accepts, the order's state, the stage it's at, becomes waiting.

Its row gets a start time: the prep time, less a typical trip to the kitchen, {{pickup_travel_min}}. We also take off the {{offer_timeout_s}} a courier has to answer, so even a slow yes arrives in time. That's {{dispatch_delay_min}} after the kitchen accepts.

An order is due once its start time has passed. A new part, the matcher, gives orders couriers, and it takes only due orders. Theo sets off at 19:51 and reaches Saffron House as the food is ready. Sending a courier to reach the kitchen just as the food is ready is **just-in-time dispatch**.

Now a courier is busy only for the trips and the handover. At the dinner average, {{busy_jit}} are busy, as {{fig:busy-couriers}} shows, and the city has room.

{{figure: busy-couriers}}

Waiting until the food is ready goes too far. The bowl would sit for the whole trip, and arrive cold.

The cost: we trust the kitchen's prep time. A slow kitchen keeps the courier waiting, and a fast one keeps the food waiting. And the busiest minutes must stay short. If they lasted a whole trip, {{busy_burst}} would be busy, more than are online.

In the rush, many orders become due in the same second. Who gets which courier?

## Step 4: Decide a rush of orders together {#decide-together}

This is the problem from the start: two orders due at once, and two free couriers.

> Think first: Nora's and Omar's orders are due in the same second, and Theo and Ivy are free. Should each order get its nearest courier?

Try nearest first, one order at a time. Nora's order is handled first, and takes Ivy, 2 minutes from Saffron House. That leaves Omar's order with Theo, 11 minutes from Bento Bar: 13 minutes of travel in all.

Decided together, Theo goes to Saffron House, 5 minutes away, and Ivy to Bento Bar, 3. That's 8 in all, as {{fig:two-orders}} shows.

{{figure: two-orders@together}}

So nearest first works, but at a price. The first order takes what suits it, and the next one pays.

Instead, the matcher works in short rounds, as {{fig:rush-round}} shows. Every {{match_window_s}}, it takes all the orders now due, and asks the index for couriers near each kitchen.

The store keeps a row for each courier, saying free, offered or taken. The matcher reads those rows to keep only the free couriers. Then the routing service times the trips of the nearest {{route_candidates}} for each order.

{{figure: rush-round}}

Last, the matcher solves one assignment for the whole round: the pairing of orders and couriers with the least travel in total. Deciding all the orders due in a short round together is **batched matching**.

| Option | Verdict |
|---|---|
| The nearest free courier, as each order comes due | Works at a cost: the first order takes what suits it, 13 minutes against 8 |
| Time every free courier in the city for every order | Works at a cost: far more routes than routing gives, nearly all for couriers too far to win |
| A round every few seconds, a few timed couriers each, one assignment | Our pick |

A busy round holds {{batch_orders}}. Timing them asks routing for {{match_routes}}.

That's well inside the {{routing_usable}} we plan to use, half of what routing takes.

Then the matcher writes each offer. Theo's row says offered, and Nora's order says offered, in one transaction.

The matcher hands the offer to the index, which pushes it down the connection Theo's app keeps open for its updates. Theo accepts, so both rows say taken. The index hears of every change to a courier's row, so the next round skips Theo.

The cost: an order waits half of {{match_window_s}} on average for its round. That wait hides inside the kitchen's time.

Least travel in total has one more cost: a far-off order could lose round after round. So each round counts an order's trips as shorter by how long it has waited, and an old order wins in the end. If no free courier is near an order, it stays due.

One matcher now decides the whole city's dinner. What if it stops?

## Step 5: Keep matching when the matcher stops {#spare-matcher}

At 19:50 the matcher's machine stops. At 19:50:45 Nora's order comes due, and nobody offers it a courier. Nor anyone else's in the city.

> Think first: The matcher stops in the middle of dinner. How does matching go on, and what does the new matcher need to know?

Restarting it works, but the whole city waits while a machine comes back. Look instead at what the matcher holds. Due orders are rows in the store, and so are offers, so it keeps nothing the store doesn't have. Had it kept due orders only in memory, they'd go with the machine.

So a spare matcher runs beside it. The matcher sends it a heartbeat every second, a short "still here" message. After {{takeover_s}} with no heartbeat, the spare takes over, as {{fig:takeover}} shows. A spare taking over when the machine it watches stops is **failover**.

{{figure: takeover}}

The spare reads the due orders and open offers from the store, and runs the next round.

The cost: orders due at that moment wait about {{takeover_s}} more. A round decided but not yet written is decided again, which does no harm.

But a missing heartbeat doesn't prove the matcher is gone. A matcher that only froze, for a long pause, wakes up and writes the offers it had decided. Now two matchers can offer Theo at the same moment.

## Step 6: Offer each courier to one order at a time {#one-offer}

The old matcher wakes, and offers Theo to Omar's order. In the same second, the spare offers Theo to Nora's.

> Think first: Two matchers pick Theo in the same second. What decides which one wins?

Each matcher did what step 4 does: read Theo's row, saw free, and wrote offered. Both reads came before either write, as {{fig:two-matchers}} shows, so Theo now holds two offers. This is a race: two writers, and the outcome hangs on their timing.

{{figure: two-matchers}}

Each matcher remembering whom it offered doesn't help, since neither sees the other's memory. A lock on Theo, a mark that keeps others out, fails the same way if it lives in one matcher.

So the check and the change must be one step, in the one place both matchers share: the store. An offer becomes one conditional update. It changes Theo's row from free to offered, only if it still says free. One step that changes a value only if it still holds what you expect is a **compare-and-set**.

```sql
-- the spare offers Theo to Nora's order
BEGIN;
UPDATE couriers SET state = 'offered', order_id = 'N7'
WHERE id = 'theo' AND state = 'free';
UPDATE orders SET state = 'offered'
WHERE id = 'N7' AND state = 'waiting';
COMMIT;   -- ROLLBACK instead, undoing both, if either changed no row
```

{{figure: couriers-table@one-offer}}

The spare's update finds Theo free, and changes the row. The old matcher's finds offered and changes nothing, so its whole transaction rolls back, and no order is left half offered. That matcher tries its next best courier, or the order waits a round.

The index's "free" is only a hint, a copy a moment behind the store. The store decides.

Now Theo's phone is in a pocket. The offer sits unanswered, and Theo stays offered for good.

## Step 7: Let an unanswered offer run out {#offer-ends}

Theo never sees the offer. Nora's order waits on it, and Theo can't be offered anything else.

> Think first: An offer to Theo gets no answer. How does Theo become free again, and who decides when?

Waiting for Theo could take forever. Having the matcher free him after a while fails too: a matcher that stopped never does, and two matchers' clocks disagree.

So each offer gets an id and an end, {{offer_timeout_s}} after it's made. The store stamps the end with its own clock, never a matcher's. A hold on something that ends by itself unless it's used is a **lease**. Each offer is a lease on Theo.

{{figure: couriers-table@offer-ends}}

Accept, decline, picked up and delivered all name the offer's id. Each changes Theo's row and the order's row in one transaction, and only while that offer is still the order's.

- An accept counts only before the end, by the store's clock. Then both rows say taken.
- A decline frees Theo at once. The order notes Theo, so it never offers him the same order again.
- An ignored offer is the hard one. No answer ever comes, so nothing happens by itself.

So "due" grows. An order is due when it's waiting past its start time, or offered past its end. The round that finds a lapsed offer notes Theo on the order, as a decline does. After a few in a row, we stop offering him work until he answers.

The offer's update now treats a lapsed offer as free, on both rows, so the order row keeps the offer's id and end too. Here `:offer_time` is the {{offer_timeout_s}}.

```sql
BEGIN;
UPDATE couriers
SET state = 'offered', order_id = 'N7', offer_id = 'F31', ends = now() + :offer_time
WHERE id = 'theo'
  AND (state = 'free' OR (state = 'offered' AND ends <= now()));
UPDATE orders
SET state = 'offered', offer_id = 'F31', ends = now() + :offer_time
WHERE id = 'N7'
  AND (state = 'waiting' OR (state = 'offered' AND ends <= now()));
COMMIT;   -- ROLLBACK instead, if either changed no row
```

Here's a late answer. Theo accepts at 19:51:01, one second after the end, as {{fig:offer-clock}} shows. His accept names an offer that has lapsed, so it changes nothing, and his app says the offer ran out.

Nora's order is due again, and the round at 19:51:05 offers it to Ivy. Still only one courier holds it.

{{figure: offer-clock}}

If the push gets lost, Theo still sees the offer. The index keeps it, and the reply to his next location update carries it.

Delivery frees the courier in the same transaction that marks the order delivered, so a courier is never free while carrying food.

The cost: only {{accept_pct}} of offers are accepted, so an order takes {{offers_per_order}} on average.

Open offers hold only a small share of the {{couriers_online}} couriers at once.

Back to the normal evening: Theo accepts in time and sets off. Nora watches the map. When will the food arrive?

## Step 8: Keep Nora's arrival time current {#eta}

Theo is on his way, and Nora's app checks her arrival time every {{track_poll_s}}.

> Think first: Nora watches the arrival time. When should it be worked out again?

First, what is it? Nora's bowl reaches her at the later of two moments, the food ready and Theo at the kitchen, plus the handover and Theo's trip to her door. Before a courier is chosen, typical trips for that distance and hour stand in.

This is the order's **ETA**, its estimated time of arrival. For Nora, it's 20:09.

The trips come from the routing service. A trip has two legs, Theo to the kitchen and the kitchen to Nora, and a route is the road for one leg.

Routing again whenever Theo's place changes asks for {{ping_routes}} at the dinner average, one for each courier on the move every few seconds. Routing takes {{routing_qps}} at most, as {{fig:routing-load}} shows.

{{figure: routing-load}}

| Option | Verdict |
|---|---|
| Route again on every location update | Breaks: nearly twice what routing can take, at the dinner average |
| Route again on a fixed refresh, and nothing else | Works at a cost: the time freezes between refreshes, and a kitchen's delay waits for the next one |
| Move along the route, and route again on a refresh or a trigger | Our pick |

So an ETA service holds each order's time in memory, and the index passes it the updates of each courier carrying an order.

The service routes each leg once. Between routes, it moves Theo along that route by how far he has come, with no call. It routes again on a refresh, every {{eta_refresh_s}}, or on a trigger: at once if Theo leaves the route, as {{fig:each-update}} shows.

{{figure: each-update}}

A late kitchen needs no route at all. Saffron House says the bowl will be five minutes late, so the ready time moves to 20:01. Nora's time moves to 20:14 at once, as {{fig:late-kitchen}} shows. If no courier has been offered yet, the start time moves too, so the courier isn't sent early.

{{figure: late-kitchen}}

At the dinner average, refreshes ask for {{eta_routes}}, inside the plan.

At worst, every courier online is on the move. Then refreshes and matching would ask for {{routing_load_busy}}, past the {{routing_usable}} we plan to use. So in that rush the refresh stretches to {{stretched_refresh_s}}.

That fills our planned half, so new legs and off-route calls come out of the unused half.

Across the city, tracking checks come to {{track_reads}}. The ETA service answers each from memory, never from routing. Each answer also carries Theo's newest place, which the service has from the index: the dot on Nora's map.

The cost: between routes, the time is a guess along the road, refreshed less often in the rush. If routing stops, the time falls back to a straight line, and Nora's app marks it rough.

Theo hands Nora the bowl. Now the money.

## Step 9: Take the money only after the food arrives {#hold-then-capture}

So far, nothing takes Nora's money. The simplest way is to charge her card when she places the order.

> Think first: When should Nora's card be charged, and what happens if the bowl never arrives?

Charged at placing, every order that never arrives needs a refund: {{undelivered_day}}, each after a charge for food that never came. Charging on delivery, with nothing set aside, fails the other way: a card can be declined after the food is eaten.

| Option | Verdict |
|---|---|
| Charge in full at placing, refund if it fails | Breaks: a charge for food that never came, and a refund for every failed order |
| Charge on delivery, with nothing set aside | Breaks: a card can be declined after the food is eaten |
| Hold at placing, capture after delivery | Our pick |

So at placing, the card provider sets Nora's money aside. That's an **authorization**: a hold on the card that takes nothing. Later, a capture takes the money that was held. Or a release ends the hold, and nothing is taken.

A payment service makes these calls, keyed by the order, as step 1's key was. Nora's order waits until the hold is approved, so Saffron House sees an order only once it's held. A declined card tells Nora, and nothing is cooked.

{{figure: money-life}}

After the delivered event, the payment service captures. If the order fails instead, the hold is released, and no money ever moved, as {{fig:money-life}} shows.

Who says an order failed? The order service does.

Every few seconds it sweeps the store for orders past a limit. A kitchen hasn't accepted in five minutes, or no courier has taken the order fifteen minutes after it came due. A courier can also report the food lost.

The order service marks the order failed with a conditional update on its state, so a late "delivered" can't undo it. From then on, the hold must be released.

A hold lasts {{auth_days}}, {{auth_cover}} an order's whole life, so it never runs out before delivery.

The cost: two calls to the provider for each order, not one. And Nora waits a moment for the hold before the kitchen hears.

Then Nora's bowl arrives cold, and Saffron House gives half back. Where is that written, and how does a refund request sent twice stay one refund?

## Step 10: Write every money movement down for good {#money-record}

Saffron House gives Nora half her money back.

> Think first: Saffron House gives Nora half back. What do we write, and what stops a repeated request from refunding twice?

The easy way is to change the payment row from the full price to half. Then nobody can see what was taken, and a repeated request changes it again.

So money goes in a **ledger**: a record where rows are only added, never changed. Each movement of money is double entry: its rows add up to zero, as money leaves one account and reaches others.

Nora's bowl cost 24. The capture wrote three rows: Nora minus 24, Saffron House plus 20, and plus 4 for us, the app's own account.

The half refund adds three new rows, as {{fig:entries}} shows. Nora gets plus 12, Saffron House minus 10, and us minus 2.

{{figure: entries}}

The first rows stay as they were. A month later, Nora's account still adds up: 12 paid.

Now the repeat. A refund gets its key where it's asked for: the support tool makes one when an agent presses Refund, and sends it with every try. A key made when the request reaches us wouldn't do, since a request sent twice would get two keys.

The ledger is unique on the order, the movement and the account, and a refund's movement is named by its key. So a repeated request writes nothing.

We also refuse refunds that add up to more than was taken. Each order has a money row with what was captured and refunded so far, and one conditional update on it goes in the same transaction.

That transaction writes one more row: a note that the refund is still to be sent to the provider, with the same key. Step 11 shows who sends it.

```sql
-- the half refund, with the key the support tool made
BEGIN;
UPDATE order_money SET refunded = refunded + 12
WHERE order_id = 'N7' AND refunded + 12 <= captured;
INSERT INTO ledger (order_id, movement, account, amount) VALUES
  ('N7', 'refund R9D', 'Nora', 12),
  ('N7', 'refund R9D', 'Saffron House', -10),
  ('N7', 'refund R9D', 'us', -2);
INSERT INTO owed (order_id, movement) VALUES ('N7', 'refund R9D');
COMMIT;   -- ROLLBACK instead, if the update changed no row or a row is refused
```

A refund's rows record what we owe Nora, from the moment it's agreed. A capture's rows say the money was already taken. So the payment service writes those, and raises `captured`, only once the provider says the money moved.

The cost: rows are never deleted. But they're written once and read by order, so one store holds years of them.

The capture is owed once Theo marks the bowl delivered. What if the order service's machine stops right after writing delivered, before it calls the payment service?

## Step 11: Keep the capture through a crash {#owed-step}

Theo marks the bowl delivered. The order service writes the delivered event, and its machine stops before it calls the payment service.

> Think first: The order service writes delivered, then its machine stops before calling the payment service. How does the capture still happen?

Nothing else knows a capture is owed. Nora's money stays held until the hold runs out, and is never taken, as {{fig:after-delivery}} shows.

Calling the payment service first, then writing delivered, fails the other way: a crash between them takes money for an order still on its way.

So a call that is owed becomes a row. The order service writes the delivered event and a "capture owed" row in one transaction, so both land or neither does. A row like that, saying a call is owed and written with the change that owes it, is an **outbox**.

{{figure: after-delivery}}

A relay, a small job beside the order service, reads the owed rows. It asks the payment service to capture, keyed by the order and the movement. Once the capture's rows are in the ledger, the relay marks the owed row done.

A crash anywhere leaves the owed row, and the relay sends it again with the same key.

Every money call works this way. Step 10's refund already wrote its owed row, and a failed order writes "release owed" with its failed state. The order itself is written with "hold owed", so a crash at placing can't leave Nora's order waiting on a hold nobody asked for.

The cost: the capture comes a moment after delivery, not inside it. And since the relay may send a call twice, every call it makes must carry a key.

Then the relay's capture call goes out, and gets no reply. Did Nora's money move?

## Step 12: Find out what a silent payment call did {#no-answer}

Capture calls that get no answer come to {{unknown_day}}. Each time, the money may have moved, or not.

> Think first: The capture for Nora's bowl times out with no reply. What do you know about the money, and what happens next?

Nothing, yet. The provider may have taken the money and lost the reply, or never got the call. {{fig:no-reply}} shows a resend with a new key, then with the same key.

{{figure: no-reply}}

| Option | Verdict |
|---|---|
| Send the capture again with a new key, or none | Breaks: if the first one worked, Nora pays twice |
| Give up and mark the capture failed | Breaks: if it worked, the ledger says Nora paid nothing |
| Send again with the same key, and ask about the hold after a long silence | Our pick |

So when a call gets no reply in {{capture_timeout_s}}, the payment service sends it again with the same key. The provider sees the key and answers with the first call's result, so the money moves once. A repeat that arrives while the first is still running is told to wait.

Between tries, the waits double: a second, then two, then four. Waits that double each time are **exponential backoff**, and they keep a struggling provider from drowning in repeats.

A provider keeps a key only for a limited time, and after that a repeat looks new. So after a long silence, the payment service asks what happened to the hold, by the hold's id, which doesn't expire. A hold can be captured once, so it captures only if nothing was taken. Whatever it hears goes in the ledger.

A hold that gets no reply at placing goes the same way. Meanwhile, Nora's app says it's checking her card.

The cost: a silent provider delays the capture, but never doubles it. One still silent after an hour of tries sends the order to a person, and Nora is never charged twice.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Nora's order on a normal evening, from the tap to the door.

{{figure: flow-order}}

The second is her money, after the bowl arrives. The relay sends the owed capture, and the payment service writes the rows once the provider answers.

{{figure: flow-money}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: when to send couriers, the rush, one courier for one order, and money that moves once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: orders and their peak, the couriers, who sends them, the card provider |
| 5 | Steps 1 and 2: the order and its key, and the courier index |
| 15 | Steps 3 to 7: sending late, rounds, a spare, one offer, offers that end |
| 5 | Step 8: the arrival time against routing |
| 15 | Steps 9 to 12: hold and capture, the ledger, owed calls, a silent call |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the busy couriers two ways, the routes against routing, and the orders that fail.

Expect a push on one of these. Each is answered under Go deeper.

- A courier drops out after accepting. What does Nora see?
- The rush outruns the couriers. What do you do?
- A picked-up call arrives after delivered. What happens?
- Why split the city into zones, and what about a courier on the edge?
- Routing stops in the middle of dinner. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Nora's order from the tap to the money, and added a part wherever it got stuck. Each fix lives somewhere on the final map.

1. The order: one row and its events, with a key made on the phone.
2. Finding couriers: places in memory, by grid cell.
3. Couriers waiting in doorways: send each one to arrive as the food is ready.
4. Two orders and two couriers: decide each round together.
5. A matcher that stops: a spare that reads the store.
6. Two matchers and one courier: one conditional update.
7. An offer nobody answers: an end on the store's clock.
8. The arrival time: move along the route, and route again only when needed.
9. A charge for food that never came: hold, then capture.
10. A refund sent twice: rows only added, with a key from the requester.
11. A crash after delivered: an owed row and a relay.
12. A silent call: the same key again, and ask about the hold after a long silence.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A courier drops out, or the food never arrives {#courier-drops}

About {{reassign_pct}} of orders lose their courier after accepting. We notice in two ways: the app says so, or its updates stop. A few missed updates take a courier out of the index quickly. Freeing the order waits for about two minutes of silence, since a lift or a tunnel can hide a phone for a while.

Then the order service frees the order with a conditional update, and it's due again at once. Nora's app shows a new courier and a later time. The old courier's row is freed too. If their app comes back and sends picked up or delivered, the call names an offer that's no longer the order's, and changes nothing.

A drop after pickup is worse, since the food left with the courier. The kitchen remakes it and the order goes back to due, or the order fails and the hold is released. Either way, Nora pays at most once.

Nora may cancel, too. Before the kitchen starts cooking, the hold is released. After that, she pays what the policy says, by capturing part of the hold. A courier already on the way is freed with the same conditional update, naming his offer.

An order marked delivered that Nora says never came goes to a person. Theo's place when he marked it is on record. A short code that Nora's app shows, which Theo types at the door, stops most of these. A full refund is new rows, like the half refund.

### Too few couriers in the rush {#short-of-couriers}

Step 3 showed that if the busiest minutes lasted a whole trip, more couriers would be busy than are online. To keep a share of couriers free for the next order, the city needs about {{couriers_needed}} online at the dinner average.

When orders still outrun couriers, three things help. Oldest orders go first, as step 4 already counts an old order's trips as shorter. Nora sees an honest time at placing, from how many orders are waiting near her. And when one part of the city falls far behind, we pause its busiest restaurants, or new orders there, rather than take orders we can't carry.

### An event that arrives late {#late-events}

Theo's app sends picked up, loses the signal, and sends it again after delivered. Every change to an order is a conditional update on its state and its offer, as {{fig:late-event}} shows.

Picked up changes an order only if it's taken. Delivered changes one only if it's picked up or taken. Both also need the call's offer id to be the order's current one, so a replaced courier can't set off a capture. A late or repeated event finds the state past it, and changes nothing.

{{figure: late-event}}

### Zones, and couriers near an edge {#zones}

One matcher handles the whole city's rush. A busy round holds {{batch_orders}}, and an assignment that size takes well under a second. So zones aren't for capacity. They're for a stop that hurts one zone rather than the whole city, and for a city that grows.

Split the city into zones, each with its own matcher and spare, as {{fig:zones}} shows. Theo, near an edge, is seen by both. Both may pick him in one second, and step 6's conditional update decides, just as it does for two matchers in one zone.

{{figure: zones}}

### The courier index restarts {#index-restart}

A restarted index comes back empty, as {{fig:index-restart}} shows. Matching pauses rather than offering from an empty map, which would send every order to the few couriers who had reported.

Within {{ping_s}}, every courier online has sent an update, and the index reads who is free from the store. Then matching starts again. A spare index fed the same updates cuts even that pause.

{{figure: index-restart}}

### Routing stops in the middle of dinner {#routing-down}

The ETA service falls back to a straight-line distance at a typical speed, and marks the time rough. Nora's app says it's only an estimate. The matcher ranks couriers by straight-line distance too.

When routing returns, every moving order needs a new route. Asking for them all at once would swamp it. So the ETA service routes them again over one refresh, {{eta_refresh_s}}, oldest first, as {{fig:routing-down}} shows.

{{figure: routing-down}}

The same spread brings back an ETA service that restarts. It keeps only memory, so a new one reads the open orders from the store and routes them again over one refresh. Until then, Nora's app shows the last time it had.

### Keys that expire, and holds that run out {#keys-and-holds}

A provider keeps a key for a limited time. A retry inside that time is safe. A retry after it would look new, which is why step 12 asks about the hold, by its id, after a long silence. A hold can be captured once, so even a late repeat can't take the money twice.

A hold lasts {{auth_days}}. An order that outlives its hold, such as one stuck with a person, needs a fresh hold or a person's decision. It's never captured twice.

### Other ways {#other-ways}

One courier can carry two orders from nearby kitchens. Then the assignment chooses pairs of orders and a route for each courier, so a round grows. The same conditional update still protects the courier.

Orders can be scheduled for later. The start time comes from the chosen delivery time, and the hold is made closer to it.

Several cities each keep their own index, matchers and order store. No courier belongs to two cities.

Offers can favour couriers already heading that way, such as one finishing a delivery near Saffron House. The assignment counts their trip from where they'll be.
