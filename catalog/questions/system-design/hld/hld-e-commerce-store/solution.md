## The question {#question}

A retailer wants an online store. Shoppers browse millions of products, search, fill a cart and pay by card. A charge must be exact to the cent, and an order must never be billed twice or shipped unpaid. Design the store, and say how it stays fast in a sale and recovers when a step fails.

{{figure: question}}

Here's one problem to keep in mind. Mira presses Pay for a pair of Trailhead boots. Our call to the payment provider gets no reply for {{pay_timeout_s}}, and her page shows a spinner, then an error.

{{fig:mira-wait}} shows her wait. Was she charged? Should she press Pay again? Step 9 answers it.

{{figure: mira-wait@spinner}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many orders, products and views? | About {{orders_per_day}}, with {{items_per_order}} in a basket, over {{products}}. Each order comes with about {{views_per_order}}. An ordinary peak, the busiest hour, is {{peak_factor}} the average. |
| Is there a sale rush? | Yes. One hot item has {{flash_stock}}, and {{flash_buyers}} want it in the first minute. |
| How do we take payment? | A payment provider takes a card token from the page, so card numbers never reach us. It can set money aside on a card, take it later, or release it. |
| Can we repeat a call to the provider safely? | Each call carries a key from us, a label that names the call. A repeat of a key gets the first answer. We can look a key up. A release sent for a key it hasn't seen makes it refuse that key later. |
| Can a payment call end without an answer? | Yes. About {{unknown_pct}} of calls time out, and then we don't know whether money was set aside. The provider may approve after we stop waiting. |
| How fresh must search be? | A few seconds, for price and stock. Checkout checks the exact price and stock again. |
| Does a cart keep stock for the shopper? | No. Stock is kept only once checkout starts, and only for a while. |
| How reliable is the queue to the warehouse? | It never loses a message. It can deliver one twice, and not always in order. |

Setting money aside first and taking it later is called **authorize and capture**. We'll say "set aside" and "take", and "void" for the release.

So we're building a catalog with pages and search, a cart per shopper, and a checkout. Checkout must never sell one unit twice, charge twice, or ship an unpaid order. Every order must end in a state we can name, whatever fails.

It must hold {{view_qps_peak}} and {{peak_order_qps}} at an ordinary peak, and a sale's first minute. Pages and search should stay up while checkout is slow or down.

We're not building returns or refunds. We also leave out sellers and tax, and carriers and fraud checks.

## The numbers that matter {#numbers}

Five numbers decide this design. Each step shows its sum when it needs it.

| Number | What it decides |
|---|---|
| {{view_qps_peak}} | Browsing is the heavy load, about {{view_over_db}} what we plan for one database. It moves off the checkout database. |
| {{search_qps}} | Search needs its own index and its own machines, sized for the peak. |
| {{peak_order_qps}} | Checkout is light. One database takes it, so stock, orders and events live together and change together. |
| {{unknown_per_day}} | A payment with no answer happens all day, so something must settle it without a person. |
| {{flash_rate}} | The sale sends one stock row far more than it takes, so the hot item's units must be spread. |

The views come from {{orders_per_day}}, each with about {{views_per_order}}.

A peak is {{peak_factor}} the average, and a third of the views are searches.

The sale's rate is {{flash_buyers}} in its first minute.

## Step 1: Take an order in one place {#one-service}

Shoppers open pages, fill a cart and pay, and the warehouse ships what they paid for. Start with the simplest store that does that.

> Think first: What's the simplest store that lets Mira find boots, add them to a cart and pay?

One store service, over one database, with a table each for products, carts, stock and orders.

```sql
CREATE TABLE products (id BIGINT PRIMARY KEY, name TEXT, price_cents BIGINT);
CREATE TABLE carts    (shopper BIGINT, product BIGINT, count INT,
                       PRIMARY KEY (shopper, product));
CREATE TABLE stock    (product BIGINT PRIMARY KEY, units INT);
CREATE TABLE orders   (id BIGINT PRIMARY KEY, shopper BIGINT, total_cents BIGINT);
CREATE TABLE order_lines (order_id BIGINT, product BIGINT, count INT, price_cents BIGINT);
```

Prices are whole cents. A decimal like 0.10 has no exact form in binary, so sums of dollars drift by a cent. Sums of whole cents never do.

A cart is a list of products and counts, and it keeps no stock. Shoppers fill carts and leave them all day, so stock kept there would vanish.

Checkout does four things in a row, as {{fig:first-checkout}} shows. It reads the units left, charges the card, saves the order, and calls the warehouse.

{{figure: first-checkout}}

The save is one **transaction**: a group of writes to one database that all happen or none do. The order, its lines and one pair fewer go in together, so a crash never leaves half an order.

That's enough for a small shop. But every page view, search and checkout lands on the one database. Checkout is light; browsing is not.

## Step 2: Keep page views off the database {#page-views}

Mira is one of many. At peak, {{view_qps_peak}} reach the store, and today each one lands on that database.

> Think first: {{view_qps_peak}} reach the store at peak. Which of them need the checkout database?

| One database | |
|---|---|
| Takes, when each query is small | {{db_query_rate}} |
| The share of any limit we plan to use | {{target_util}} |
| So we plan to send it | {{db_plan}} |

We never plan to run a machine at its limit. A database near its limit slows sharply, so we keep the rest for spikes and for covering a failed machine.

Browsing alone is about twice our plan for one database, before a single cart change or checkout.

{{figure: browse-load@load}}

One way out is read replicas: copies of the database that follow it a moment behind and answer reads.

| Option | Verdict |
|---|---|
| A bigger database | Breaks: browsing is about twice our plan, and a slow page still slows checkout |
| Read replicas for everything | Works at a cost: about three copies, each building the same page for every view |
| Copies of pages near the shopper, with one read replica behind them | Our pick |

A product page is the same for every shopper. So we keep copies of it on a **CDN**: servers near the shopper that keep copies of pages and answer from them. A view the CDN has no copy for is a miss.

| Page views at peak | |
|---|---|
| Page views, leaving out searches | {{page_qps}} |
| The share the CDN answers, our assumption | {{cdn_hit}} |
| The misses that reach the store | {{origin_view_qps}} |

That share is an assumption. It rests on most views going to popular pages, which stay in the CDN, while a page few people open often misses.

A miss goes to the store, which reads the read replica. So pages never touch the database checkout writes to.

{{figure: browse-load@cdn}}

A page keeps its copy for some minutes. When a price or stock changes, we tell the CDN to drop that page once the replica has the change. The next view then fetches it fresh.

Mira may still see a price that changed a moment ago. Checkout reads the exact price before it asks for money, so a stale page never decides a sale.

Searches are the other third of the views. No two shoppers type quite the same words, so the CDN can't keep their answers.

## Step 3: Give search its own index {#search-apart}

That leaves search.

> Think first: Shoppers send {{search_qps}}, each a few words to match over {{products}}. Where should a search run?

A text match on the products table reads every product. The database's own text index, a word list it keeps for one column, is faster. But each search still reads many rows, on the database checkout writes to.

So search gets an **inverted index**: for each word, a list of the products that hold it. A search for "trail boots" reads two short lists and keeps the products on both, as {{fig:search-words}} shows.

{{figure: search-words}}

The index runs on its own machines, sized for the peak with a spare.

| Search machines | |
|---|---|
| One answers at most | {{search_node_qps}} |
| The share we plan to use | {{target_util}} |
| Machines for the peak, with one spare | {{search_nodes}} |

{{figure: browse-load@search}}

An index feeder keeps it fresh. Every few seconds, it reads the products that changed from the read replica, and updates their words, price and stock. So a result can be a few seconds old, and checkout reads the exact price and stock again, as it does for a page.

Browsing now stays up while checkout is slow or down. Checkout itself hasn't yet met two shoppers at once.

## Step 4: Sell the last pair once {#last-unit}

One pair of Trailhead boots is left. Mira and Theo press buy in the same millisecond.

> Think first: Mira and Theo both press buy on the last pair in the same millisecond. Walk through what each request reads and writes.

Each checkout reads the units left, sees one, and writes zero. Both reads come before either write, so both are told yes. {{fig:last-pair}} shows the run.

{{figure: last-pair@reads}}

A lock taken by the service around the read and the write would work. But it's held across a network round trip, and a server that dies holding it stalls everyone behind it.

Instead, make the check and the change one statement. A **conditional update** is a write that happens only if a condition on the row still holds, checked in the same statement.

```sql
-- Mira's checkout takes one pair of Trailhead boots
UPDATE stock SET units = units - 1
WHERE product = :boots AND units >= 1;
-- one row changed: the pair is hers; no row changed: sold out
```

The database runs the statement under the row's own lock. Mira's statement changes one row, and units become zero. Theo's waits for the row, finds zero, and changes nothing. His checkout stops with "sold out".

{{figure: last-pair@statement}}

An order of several products takes all its lines in one transaction. It visits the rows in product order, so two orders never wait on each other in a circle. A line that changes no row rolls back the whole order, so Mira never gets two of her three things.

Every buyer of one product now waits on that product's row. At {{peak_order_qps}}, spread over many products, that wait is nothing. A sale will be another matter.

## Step 5: Write the order before the money {#order-first}

Checkout still charges the card before it saves the order. Suppose the provider charges Mira's card, and the server dies before the save.

> Think first: The provider charged Mira's card, then the server died. What should our database say, and what has to be written first for that?

{{figure: server-dies}}

She is charged, and nothing in our database says she bought anything. Retrying the checkout won't help: the server that would retry is the one that died. And one transaction can't cover the charge, since the provider isn't in our database.

So save the order first, as PENDING, in the same transaction that takes the unit. Only then call the provider.

The order now moves one way through named states, as {{fig:order-life}} shows. PENDING means a unit is held and money isn't settled. APPROVED means the provider said yes. CONFIRMED means the money is taken, and CANCELLED that the unit went back.

{{figure: order-life@states}}

A fixed set of states, and the moves allowed between them, is a **state machine**. Each move is one conditional update on the order's state and its version, a number that rises with every change.

```sql
-- :seen is the version this writer read
UPDATE orders SET state = 'APPROVED', version = version + 1
WHERE id = :order AND state = 'PENDING' AND version = :seen;
```

A writer holding an old version changes nothing, so two writers can't both move one order. A crash now always leaves a row that says how far the order got.

That costs one write before the money. And an order can now sit in PENDING with nobody left to move it.

## Step 6: Give back stock nobody pays for {#hold-ends}

The server saves Mira's PENDING order, with her pair, and dies before the payment call. Nothing will ever approve or cancel that order.

> Think first: Mira's pair is kept for an order nobody will ever finish. What gives it back, and when?

Without an end, the pair is kept for ever, and each crash loses a little stock. So the unit is held, not taken for good.

A **reservation** holds units for one checkout until an end time, and gives them back if nobody pays. Here it's a hold row, written in the same transaction as the order.

```sql
INSERT INTO holds (order_id, product, units, ends_at)
VALUES (:order, :boots, 1, now() + :hold);   -- now() is the database's clock
```

The hold names the order, the units and an end time {{hold_min}} away. The database's clock sets it, so two servers with wrong clocks never disagree. {{fig:unit-life}} shows the ways out.

{{figure: unit-life}}

A declined card cancels the order and puts its units back at once. For the rest, a cleanup job runs every {{check_every_s}}. It finds holds past their end whose order is still PENDING.

It cancels each such order on its version, and adds the units back, in one transaction. It never touches an APPROVED order.

A hold must outlast the payment call, {{pay_timeout_s}}, so the units are still ours when the answer comes. In exchange, a lapsed hold keeps its units unsold until its end.

But look at what cleanup can now do. The provider charged Mira, then the server died before writing APPROVED. Cleanup cancels her lapsed order, and she's charged for boots she won't get.

## Step 7: Take the money only for sold stock {#set-aside}

A refund would fix Mira's case. It shows a charge and a credit on her statement, days apart.

> Think first: A checkout can stop after the provider approves. How do we make sure money only moves for stock we sold?

{{figure: mira-card}}

| Option | Verdict |
|---|---|
| Charge, and refund if the order fails | Works at a cost: Mira sees money leave and come back days later, and every refund is another chance to get it wrong |
| Charge after the unit is sold | Breaks: a declined card leaves a sold unit with no money |
| Set the money aside, sell, then take | Our pick |

Ask the provider to set the money aside, not to take it. Set-aside money stays on Mira's card, but she can't spend it. When the approval comes in, one transaction moves the order to APPROVED and marks the held unit sold. The money is taken last.

{{figure: checkout-steps}}

A chain of steps, each with an undo that runs if a later step fails, is a **saga**. Here, a cancel frees the hold, and a void releases the set-aside with nothing ever charged.

A server that hits an error before APPROVED voids its set-aside, then cancels. Its move to APPROVED can also change no row. Then it reads the order again, and voids only if the order is CANCELLED, because cleanup got there first.

From APPROVED on, nothing is undone. The unit is sold, so the order only goes forward.

{{figure: order-life@money}}

We pay with two calls to the provider instead of one, and a third only when we undo. Set-aside money lapses after some days, so the take must follow soon.

Two gaps remain. Cleanup should void a lapsed order's set-aside before it cancels, but it can't point the provider at it: only the dead server knew that call. So for now that money lapses on its own, days later. And a double click asks for everything twice.

## Step 8: Make a repeated request count once {#retry-safe}

Mira double-clicks Pay. Two requests arrive, and each makes an order, takes a pair and sets money aside.

> Think first: Mira's click is sent twice, and a reply from the provider is lost. What stops a second order and a second set-aside?

The provider has the same problem. It approves Mira's set-aside, and the reply is lost on the way back. To us, that looks like no answer, so we retry, and that call is a second set-aside.

{{figure: lost-reply@twice}}

Checking first isn't enough on its own. Two requests can both look for an order before either inserts one, and both see nothing.

So Mira's page makes her order's id before she presses Pay, and sends it with every try. Say the id is QXJ. The orders table uses it as its primary key, a column no two rows may share.

```sql
INSERT INTO orders (id, shopper, state, version, total_cents)
VALUES ('QXJ', :mira, 'PENDING', 1, :total);
-- a second insert of QXJ fails, and its whole transaction rolls back
```

Checkout first looks the id up, and returns the order if it exists. That answers a retry that comes later. For two clicks at once, the insert is the guard, so it comes first in the transaction, before any stock is taken.

For the second click, the insert waits for the first one, then fails, and its transaction rolls back. The server answers with the first order's state. Had the stock come first, the second click could find the last pair gone and tell Mira "sold out" for boots she'd just bought.

The payments table is keyed by the same id, as {{fig:money-tables}} shows.

{{figure: money-tables}}

The page keeps the id with the cart, so a reload sends the same one. It makes a new id when the cart changes, or after the order is CANCELLED.

Each call to the provider carries an **idempotency key**: a key sent with a request, so a repeat of the request counts once. It's the order's id and the call's name: one for the set-aside, one for the take, one for the void. A single key for every call wouldn't do, since the take would get the set-aside's answer back and never take the money.

{{figure: lost-reply@with-key}}

Now the retry after a lost reply gets the first approval back. And cleanup can name a crashed server's set-aside by the order's id alone, so it voids before it cancels.

The id must be made on the page. Made on our server, a retry from the page would reach a server that makes a new one.

A retry is now safe. But Mira's call has had no answer for {{pay_timeout_s}}, and we don't know what happened.

## Step 9: Settle a payment nobody answered {#no-answer}

Back to the problem from the start. Mira's call times out after {{pay_timeout_s}}. Ten seconds later, the provider approves.

> Think first: Mira's call times out. Do we cancel her order, retry, or something else?

Treating the timeout as a failure is the usual mistake. {{fig:mira-wait}} shows it: we cancel at the timeout, and the approval lands on an order that no longer exists.

{{figure: mira-wait@cancelled}}

About {{unknown_per_day}} end this way, so it needs a job, not a person. A timeout is not a failure: the outcome is unknown, so the order stays PENDING. Mira's page asks after her order by its id, and says we're confirming her payment.

The cleanup job becomes a reconciler. Asking the other side what really happened, and making our records match, is **reconciliation**. Every {{check_every_s}}, the reconciler finds orders PENDING past the payment wait, and asks the provider about each by its set-aside key.

{{figure: stuck-orders}}

1. Approved: it moves the order to APPROVED on its version, takes the money by the take key, and confirms.
2. Declined: it cancels the order and frees the hold.
3. Nothing yet: the call may still be on its way, so it asks again next pass.
4. Still nothing {{settle_min}} after the order: it gives up, as below.

Giving up takes care, since an approval can still land, or another copy of the job can hear it first. So the reconciler first moves the order from PENDING to a new state, CANCELLING, on its version. Nothing can approve the order after that.

Then it voids the set-aside by its key. From then on, the provider refuses any set-aside under that key. If one already landed, the void releases it.

Only once the provider confirms the void does the reconciler cancel the order and free the hold, even if that's past the hold's end. A CANCELLING order without that answer is tried again next pass. Every void goes this way from here on.

Here's Mira's order, second by second.

- 10:00:00: it's PENDING, and the set-aside goes out with her key.
- 10:00:30: our wait ends. The outcome is unknown.
- 10:00:40: the provider approves.
- 10:01:00: the reconciler asks by her key and hears "approved". It moves the order to APPROVED, takes the money, and confirms.

Had a pass asked at 10:00:35, it would have heard "nothing yet", and asked again.

{{figure: mira-wait@settled}}

So, was Mira charged? Once, and only for boots she gets. Should she press Pay again? It's harmless: her order's id finds the same order.

The hold of {{hold_min}} outlasts the deadline and one more pass, as {{fig:hold-time}} shows. And a unit goes back only after the provider confirms the void. So Mira's pair is never sold to someone else while her money might still be taken.

{{figure: hold-time}}

The reconciler also finishes orders left APPROVED but not CONFIRMED: it takes the money by the take key, and confirms. It finds only a handful of orders a pass, so one small job with a spare does it. Two copies can meet one order, and the version lets only the first move it.

{{figure: order-life@unknown}}

Mira's order is CONFIRMED. Now the warehouse must hear about it, and the server can die right after the commit.

## Step 10: Tell the warehouse about every paid order {#tell-warehouse}

The server commits Mira's order as CONFIRMED, then dies before it sends the message to the warehouse. Her boots are paid for, and nobody ships them.

> Think first: The server dies between saving Mira's paid order and telling the warehouse. Who ever finds out about her order?

Two writes in two systems can't be ordered safely. {{fig:two-writes}} shows both orders, each with a crash between.

{{figure: two-writes}}

| Option | Verdict |
|---|---|
| Save the order, then publish | Breaks: a crash between them loses the message |
| Publish, then save the order | Breaks: a crash between them ships an order that was never saved |
| One commit across the database and the queue | Works at a cost: locks held across a network, stalled when either side is slow, and many queues take no part |
| An event row in the order's transaction, sent by a relay | Our pick |

Every change of an order's state writes an event row, a record that the change happened, in the same transaction. Both exist, or neither does. That's a **transactional outbox**. Its messages are rows written with the change, and a relay sends them later.

```sql
BEGIN;
UPDATE orders SET state = 'CONFIRMED', version = 3
WHERE id = 'QXJ' AND state = 'APPROVED' AND version = 2;
INSERT INTO events (id, order_id, kind, version)
VALUES (:event_id, 'QXJ', 'CONFIRMED', 3);
COMMIT;
```

The relay is a small job. It reads the unsent rows, publishes them to the queue, then marks them sent, as {{fig:order-events}} shows. A crash now only delays the message: the row waits until the relay sends it.

{{figure: order-events}}

A relay that dies after publishing but before marking sends a row again. And the queue may deliver out of order. So the warehouse guards itself, as {{fig:twice-late}} shows.

{{figure: twice-late}}

- It keeps the event ids it has handled, and drops a repeat.
- It ignores an event older than the version it has for that order.
- It refuses a second shipment for one order.

The queue is split into parts by order id, so all of one order's events pass through one part to one reader, mostly in order. Sent rows are deleted after a day, so the table stays small.

What we give up is speed. If the relay is down, events pile up, and it clears them when it's back. Orders still confirm meanwhile, and shipping is late by up to the outage plus the catch-up.

| At peak | |
|---|---|
| Events written, three for each order | {{events_rate}} |
| Waiting after a relay outage of {{relay_outage_min}} | {{backlog}} |
| Time to clear them, at {{relay_rate}} | {{catchup_s}} |

{{figure: relay-outage}}

Every step now survives a crash. One number is left: the sale.

## Step 11: Survive the first minute of a sale {#hot-item}

The Comet console goes on sale. Every attempt to buy it ends at its one stock row.

> Think first: {{flash_rate}} try for the Comet console, and its row takes {{hot_row_rate}}. What do we do?

{{figure: sale-load@row}}

| If the console keeps one row | |
|---|---|
| Attempts against what the row takes | {{flash_over_row}} |
| Time for the row to sell every unit | {{sellout_s}} |
| Attempts waiting when the row sells out | {{row_backlog}} |

Selling out in seconds doesn't save us. Until the row sells out, every attempt it can't take joins the line. Those waiting hold every database connection, and every other checkout stalls.

Adding checkout servers is no help: they all end at the same row. A count in a cache is fast, but a failover, a copy taking over from a failed machine, can lose it. Then we sell units we don't have. A waiting line in front of checkout works, though shoppers wait in line for units mostly gone.

Instead, spread the console's units over several rows, each with its own count. That's a **sharded counter**: one count kept as several smaller counts on separate rows, so writes spread out.

```sql
UPDATE stock_rows SET units = units - 1
WHERE product = :console AND row_no = :random_row AND units >= 1;
```

An attempt picks a row at random and runs the same conditional update. If that row is empty, it tries another. {{buckets}} keep each row under our planned share of what it takes.

| The sale | |
|---|---|
| Rows | {{buckets}} |
| Units each to start | {{bucket_units}}, and the {{bucket_extra}} left over go one each to the first rows |
| Attempts the rows take at our planned share | {{rows_capacity}} |
| Stock attempts and orders on the database, one write each | {{sale_db_load}}, under the {{db_plan}} we plan for |
| Each order's other writes, and cart changes | {{other_writes}}, inside the {{db_room}} left |
| How long a sold-out mark lasts | {{mark_s}} |
| Shoppers told no in the first minute | {{told_no}} |
| Held units that come back: declined cards and payments never completed | {{back_units}} |

The database as a whole has room, if not much. It was only ever the one row.

{{figure: console-rows@split}}

Each checkout server remembers the rows that came back empty, and skips them. When every row is empty, it sets a sold-out mark in a shared cache, a fast store kept in memory. Until the mark ends, it answers "sold out" from the mark, so the shoppers still arriving cost the rows nothing. Then it forgets its empty rows and looks again.

A shopper who won and presses again still gets their order. Checkout looks the id up before it reads the mark.

{{figure: console-rows@sold-out}}

If the cache is down, attempts go to the rows, which the database takes. A hold now names its row, so a unit that comes back goes where it came from. A declined card's unit comes back at once, an unanswered payment's after about {{settle_min}}.

{{figure: sale-load@rows}}

The cost: the total is no longer one number, so the page says "a few left", not a count. And a shopper told "sold out" may see the console return.

## The final design {#final}

Here's the whole store.

{{figure: map}}

Three flows run through it. The first is Mira browsing.

{{figure: flow-browse}}

1. Mira opens the Trailhead boots page. The CDN has a copy and answers.
2. On a miss, the CDN asks the store, and keeps the copy it gets back.
3. The store reads the product from the read replica.
4. Her search for boots goes to the search index, a few seconds behind the database.
5. Her cart change goes to the cart table, and keeps no stock.

The second is Mira checking out, on a normal day.

{{figure: flow-checkout}}

1. Mira's page makes her order's id and sends it with the cart, a card token and the total it showed.
2. Checkout returns the order if its id exists. Otherwise it reads the exact prices, and stops with the new total if they differ.
3. In one transaction, it saves the order as PENDING with its event, takes a unit, and writes a hold with its end time.
4. It asks the provider to set the money aside, with the order's set-aside key.
5. On approval, one transaction moves the order to APPROVED, marks the unit sold, and writes its event.
6. It takes the money with the take key.
7. It moves the order to CONFIRMED, with its event.
8. Mira's page shows her order confirmed.

The third is the warehouse hearing, and the reconciler sweeping up.

{{figure: flow-ship}}

1. The relay reads the unsent event rows.
2. It publishes them to the queue, split by order id.
3. It marks them sent.
4. The warehouse reads Mira's CONFIRMED event, checks its id against those it has handled, and ships.
5. The reconciler, every {{check_every_s}}, settles orders left PENDING, CANCELLING or APPROVED past the wait.

Here's what each part keeps.

{{figure: stores}}

One database holds the store for now. Orders kept for {{retention_years}} come to {{order_storage}}, more than one database should hold. Old orders move to cheaper storage, and Go deeper splits the rest.

## In the interview {#interview}

Spend your time where the interviewer will push: the last unit, the payment that can fail anywhere, and the sale. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the load, the sale, how the provider works, whether a cart keeps stock |
| 7 | Steps 1 to 3: one service, pages on a CDN, search on its own index |
| 8 | Steps 4 to 6: the last unit, the order first, holds that end |
| 15 | Steps 7 to 9: set aside then take, keys, and the payment with no answer |
| 10 | Steps 10 and 11: the warehouse, and the sale |

Don't open with arithmetic. Give the load and the sale from the scope, then do each sum when it decides something: views against one database, searches against one machine, the sale against one row.

Name every state an order can be in, and say what each failure leaves behind. Interviewers listen for "what if the server dies here?" answered before they ask it.

Expect a push on one of these. Each is answered under Go deeper.

- The provider is down. What does Mira see?
- Why not let the provider call you back?
- The take fails after the unit is sold. Now what?
- Bots buy all the consoles. How do you stop them?
- One database won't hold {{retention_years}} of orders. How do you split?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one service and one database, and broke checkout one seam at a time. Each fix lives somewhere on the final map.

1. Browsing: pages from a CDN and a read replica, search from its own index.
2. The last unit: the check and the change in one statement.
3. A crash after the charge: the order saved first, with named states.
4. Stock nobody pays for: holds that end, and a job that frees them.
5. Money for a failed order: set it aside, sell, and take it last.
6. Repeats: an id from the page, and a key on every provider call.
7. No answer: a reconciler that asks until a deadline, then voids before it cancels.
8. The warehouse: an event row in the order's transaction, and a relay.
9. The sale: the hot item's units over many rows, and a sold-out mark.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The payment provider is down for an hour {#provider-down}

Every set-aside call now times out. Without care, each checkout waits {{pay_timeout_s}}, holds a connection, and leaves one more unknown order for the reconciler.

So the store wraps its set-aside calls in a **circuit breaker**. It's a switch that stops calls to a failing service for a while, then lets a few through to test it. It opens when, over ten seconds, half the calls fail or time out.

{{figure: provider-down}}

While it's open, checkout turns Mira away before it saves an order or takes a hold. She sees "payments are down, please try again in a few minutes", and her cart stays as it was. No stock sits waiting, and nothing needs a void.

Calls sent before the breaker opened stay PENDING, and the reconciler keeps asking about them, more slowly. After thirty seconds, the breaker lets one checkout in ten through as a test, and closes if those work. Pages and search never noticed.

### Let the provider call us back {#callbacks}

The provider can call us when a payment settles. That's a **webhook**: a call the provider makes to us when something changes. It settles Mira's order seconds after the approval, not at the next pass.

A callback can arrive twice, late, or never. So it runs the same move as the reconciler: a conditional update on the order's state and version. A repeat changes no row, and a late one finds the order already moved.

The reconciler stays, for the callbacks that never come. With both, most orders are settled within seconds, and the rest within a pass.

Check that a callback really comes from the provider: it signs each one with a secret we share, and we refuse any without a good signature.

### Taking and matching the money {#take-fails}

A take can fail after the unit is sold. If it got no answer, the reconciler repeats it by the same take key, and a repeat counts once. If the provider refused it, say because the set-aside lapsed, a repeat would only be refused again, so a person is called.

Set-aside money lasts some days, depending on the card. While a person looks, the order stays APPROVED and the unit stays sold: Mira did buy it.

Each night, a job matches our payments against the provider's report, order by order, to the cent. Every approval should have a take, every take an order, every void a cancelled order. A mismatch goes to a person, which catches a bug, or a call that worked when we thought it failed.

### Limits and bots in the sale {#sale-bots}

A bot can try for the console thousands of times a second. The rows keep counts right, but not fair.

Limit each shopper to one console. In the transaction that takes the unit, insert a row of the shopper and the product, with a unique key on the pair. A second order for the console fails that insert and rolls back, and a cancel deletes the row so the shopper can try again.

Put a rate limit in front of checkout, per shopper and per address, so one bot can't fill the line. It sits before the rows, so blocked attempts cost the database nothing. Checks for bots, such as a challenge on the sale page, belong there too.

### Splitting the orders {#split-orders}

Orders kept for {{retention_years}} come to {{order_storage}}. Move orders older than a year to cheap storage, where a shopper can still read them.

When live orders outgrow one database, split them by order id. Each order's lines, payments and events go on the same part, so one order's transaction stays on one database. The relay runs once per part.

Stock and its holds are split by product, apart from orders. Now taking a unit and saving the order are two databases, so no single transaction covers both.

Take the unit first, with a hold naming the order id, unique per order and product, so a double click can't take two. Then save the order. If the save fails, cleanup finds a hold with no order and frees it. Marking the unit sold also crosses databases now: the APPROVED move writes an event, and the stock side marks the hold sold when it reads it.

### The stock database fails over {#stock-failover}

A database's copy usually follows it a moment behind. If the database fails, the copy takes over without the last sales, and sells those units again.

For stock and orders, use **synchronous replication**: a copy that confirms each write before the writer hears yes. Mira hears yes only after the copy has her sale.

{{figure: stock-failover}}

The cost is a few milliseconds on each write, which checkout can afford at {{peak_order_qps}}. The read replica for pages can stay a moment behind.

### Several regions {#regions}

A region is a group of data centers in one part of the world. Pages and search run near the shopper in every region, from CDN copies and a local index.

Each product's stock has one home region, and so does each shopper's orders. A checkout goes to the home of the stock, so the last pair is still sold once. Events carry ids and versions, so they can cross regions late and twice, and the warehouse still ships once.

### Other ways {#other-ways}

A waiting line in front of checkout lets in only as many shoppers as there are units. It's fairer for the hottest sales, at the cost of a wait page.

A **two-phase commit**, where every side first promises it can commit and then all commit together, could cover the order and the queue. It holds locks across the network, and many queues take no part.

**Change data capture** reads the database's own log of changes, instead of writing event rows. It needs no relay table, but its events are row changes, not the order's story.

A store built for counters can hold hot stock in memory. It must copy each sale before saying yes, or a failover sells units twice.
