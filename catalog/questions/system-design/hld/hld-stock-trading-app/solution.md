## The question {#question}

A brokerage wants an app where people buy and sell shares from phones and browsers. Orders must reach the exchange in the order they were placed, at a price the customer can see. Nobody may spend money or shares they don't have. Prices must stay live without flooding phones, and regulators want a full trail.

{{figure: question}}

We'll follow one customer the whole way. Nadia has $2,000 in her account. Just after the market opens, she buys 100 shares of Kestrel, a made-up company, at no more than $15 each.

Here's one problem to keep in mind. Her order fills, or trades, 60 shares, then 25. So $225 of the $1,500 set aside for it is still waiting.

Then she cancels the rest, as {{fig:nadia-fills}} shows. How much cash comes back, and when? Step 8 answers it.

{{figure: nadia-fills@asked}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many orders, and how bursty? | About {{orders_per_day}}, nearly all inside the trading day. The open is {{peak_factor}} the average. |
| Which orders do we take? | **Market orders**, which trade now at the best price on offer, and **limit orders**, which name the worst price you'll take. Buy and sell, whole shares, and a customer may cancel. No margin, options or short selling. |
| What does "in the order received" mean? | One customer's orders reach the exchange in the order she placed them. The exchange decides between customers. |
| Who matches buyers with sellers? | One outside exchange. We reach it over sessions: connections that number every message. One session takes about {{exchange_session_s}}. |
| How exact must money be? | Exact to the cent, always. Nobody spends cash or sells shares they don't have, even with two orders sent at once. |
| How live must prices be? | About {{viewers}} watch at peak, {{watched}} each. A price a second old is fine. Never flood a phone. |
| What do regulators need? | Every order, fill and balance change, kept {{retention_years}}, and any balance rebuilt from it. |

So we build an order path that checks and sends in turn, books that stay exact, a price path to a million screens, and a trail. Sign-up, deposits, withdrawals, charts and tax reports are out. One exchange does the matching; Go deeper sketches doing it ourselves.

## Step 1: Follow an order to the exchange and back {#whole-trade}

Before we design anything, let's see what happens to Nadia's order.

> Think first: Nadia's order for 100 shares at up to $15 reaches the exchange. What can come back, and when?

We are a broker: we keep customers' cash and shares, and pass their orders on. The exchange is where buyers meet sellers.

For each symbol, the exchange keeps an **order book**: a list of the buy and sell orders still waiting, best price first. Buyers are sorted from the highest price down, and sellers from the lowest up. A trade happens when the top buyer and the top seller agree on a price.

> Know first: Nadia's is a limit order at $15, so it may wait. A market order trades at once, at a price you don't fix.

{{figure: order-book}}

In {{fig:order-book}}, nobody sells Kestrel at $15 when Nadia's order arrives. The cheapest seller wants more, so her order waits. Later one seller takes 60 shares at her price, then another takes 25.

The exchange tells us three kinds of thing about one order, as {{fig:exchange-replies}} shows. First, it has the order, or it rejects it. Then fills: shares traded, at a price, each with the exchange's own id for that trade. Last, the order is done: all filled, cancelled, or expired when the market closes.

{{figure: exchange-replies}}

A cancel only stops the shares still waiting, and one that arrives after the last fill is refused.

So the exchange answers when it likes, in pieces, sometimes hours later. Our part is the rest: make sure Nadia can pay, send her order, and keep her books right as answers come back.

## Step 2: Check the cash, then send the order {#check-and-send}

The first rule is the plainest one. Nobody spends cash or sells shares they don't have.

> Think first: What's the least we can build that stops Nadia buying more than $2,000 of shares?

Keep three tables, each a set of rows, in one database. Accounts keep each customer's cash, and positions the shares each one owns. Orders keep each order with its account, so a reply finds its customer.

{{figure: check-sql}}

An order service, a server that takes orders from the app, reads Nadia's cash. If it covers the order, it writes the order row, sends the order, and tells her what the exchange said. A sell checks her shares the same way.

```sql
-- Nadia's buy: does her cash cover 100 at $15?
SELECT cash FROM accounts WHERE account = 'nadia';   -- 2000, so send it

-- later, a fill of 60 at $15
UPDATE accounts  SET cash = cash - 900 WHERE account = 'nadia';
UPDATE positions SET shares = shares + 60
WHERE account = 'nadia' AND symbol = 'Kestrel';
```

When a fill comes back, two statements, commands to the database, take its cost from her cash and add the shares. That works for one order at a time. But her Kestrel order may wait an hour, and all that time her $2,000 still looks free.

## Step 3: Hold the cash while an order waits {#hold-cash}

While Kestrel waits, Nadia buys 40 shares of Larch, another made-up company, at $25. The check reads her whole $2,000, so Larch fits. If both orders fill, she spends $500 she never had.

> Think first: Nadia's Kestrel order waits in the book, and she places a second buy. What should the check see?

It should see $1,500 already promised. So set the cash aside when the order is accepted, not when it fills. That set-aside is a **hold**: cash or shares kept for an order that is still open.

The account now keeps two numbers: cash, and cash held for open orders. Free cash is the difference, and every check reads it. In {{fig:two-orders}}, Kestrel holds $1,500, so $500 is free. Larch needs $1,000, so it's refused, with a reason she can read.

{{figure: two-orders@hold}}

A fill takes its cost out of the hold and the cash together. When the order is done, whatever is left of the hold goes back, as {{fig:one-hold}} shows. A sell holds shares the same way, so she can't sell the same shares twice.

{{figure: one-hold@hold-cash}}

A market buy has no price to hold against. So we hold the last price plus a collar, a small margin of {{collar_pct}}, and send it capped there. It fills what it can at once; the rest is cancelled, and its hold comes back. A market sell gets a floor instead: the last price minus the collar.

The last price comes from step 11's price path, with its age. If it's more than {{price_max_age_s}} old, we refuse market orders, saying why, and still take limit orders.

The cost is one more write per order, and a market buy holds a little more than it will spend. One gap is left: the check and the hold are two statements, a read and then a write.

## Step 4: Stop two taps spending the same cash {#one-statement}

Now Nadia buys Kestrel on her phone and Larch on her laptop, in the same instant. A load balancer, which spreads requests over our servers, sends them to two different order servers.

> Think first: Two of Nadia's orders reach two servers in the same instant. What stops both seeing $2,000 free?

Each server reads $2,000 free, and each writes its hold. Now she has more held than she owns, as {{fig:two-taps}} shows.

{{figure: two-taps@read-then-write}}

This is a race: two requests read the same value, and each acts as if it were alone. Three database words help here. A row is one record, such as Nadia's account. A transaction is a group of statements that take effect together or not at all, and a lock on a row makes other writers wait.

| Option | Verdict |
|---|---|
| Read free cash, then write the hold | Breaks: both servers read before either writes |
| Lock the account in the order service's memory | Breaks: the lock lives on one server, and the laptop's request reached another |
| Lock the account's row, read, then write, in one transaction | Works at a cost: right, but the lock stays on while the service reads, decides and writes, over several trips |
| A lock service shared by all servers | Works at a cost: a network call to lock, and a lock held by a dead server stalls the account |
| One conditional statement on the account's row | Our pick |

A **conditional update** is a write that changes a row only if a condition on that row holds. The check and the write are one step. The order service sends one statement: add this hold only if free cash covers it.

```sql
UPDATE accounts
SET held = held + 1500
WHERE account = 'nadia' AND cash - held >= 1500;
-- one row changed: accepted. No row changed: refused.
```

The database locks the row for that one statement. So the second order waits, then sees $500 free, and changes nothing. The service reads how many rows changed: one means accepted, none means refused.

{{figure: two-taps@one-statement}}

In return, one account's orders queue on one row, and no one can tap fast enough to notice. But the service still calls the exchange while Nadia waits, and that brings its own trouble.

## Step 5: Accept now, send to the exchange in turn {#log-then-send}

So far, each order server sends on its own session and waits. Watch what that does at the open.

> Think first: Nadia's order and her cancel are taken by two servers. What makes the exchange see them in that order?

{{orders_per_day}} over the {{trading_s}} of a trading day, times {{peak_factor}} at the open, is {{peak_orders_s}}. With {{cancel_share}} of orders getting a cancel, that's {{order_msgs_s}} to the exchange.

One session takes {{exchange_session_s}}, as {{fig:open-load}} shows, so orders must leave over several.

{{figure: open-load}}

Now take Nadia's order. Its server's session is busy, so the order queues there. She cancels from her laptop. Another server sends the cancel on an idle session, and it arrives first, for an order the exchange hasn't seen, as {{fig:cancel-overtakes}} shows.

{{figure: cancel-overtakes}}

There's a second problem. A server that holds the cash, then dies before sending, leaves cash held for an order that never leaves.

So accept in our database, and send later, in order. One transaction writes the order row, holds the cash, and writes a to-send row carrying Nadia's next sequence number, kept on her account row. Then we answer: accepted.

```sql
BEGIN;
INSERT INTO orders  (id, account, symbol, side, shares, limit_price, status)
VALUES ('nk-4f7a', 'nadia', 'Kestrel', 'buy', 100, 15, 'accepted');
UPDATE accounts SET held = held + 1500, next_seq = next_seq + 1
WHERE account = 'nadia' AND cash - held >= 1500
RETURNING next_seq;     -- 7; no row: mark the order refused, commit, stop
INSERT INTO to_send (account, seq, kind, order_id)
VALUES ('nadia', 7, 'new', 'nk-4f7a');
COMMIT;
```

A refused order keeps its row, marked refused, for step 9. Her account row stays locked until the commit, which is brief, since nothing inside calls the exchange.

A relay is a small job that copies to-send rows, in sequence, to a **log**. A log, such as Kafka, is a list of messages that only grows. It's split into partitions, and each partition keeps its order. We split it by account, so all of Nadia's rows land in one partition.

A router is a server that owns one session and reads a set of partitions. Each partition has one owner at a time. The router sends each row in sequence, under the session's cap: the most messages a second it takes. A cancel is a to-send row too, so it travels behind the order it names.

{{figure: accept-path}}

In {{fig:accept-path}}, Nadia's order gets her sequence number 7 and her cancel 8. They land in one partition, and its router sends 7, then 8, on one session.

Reports come back on the session. The router writes each one to a second log, the report log, again split by account, in the session's order. A fill processor reads each partition and books the reports, moving cash and shares to match. So the router never waits on our database.

What we give up: accepted no longer means the exchange has it. Nadia's screen says accepted, then working, meaning live at the exchange; at the open, a queued order waits its turn first. Using {{exchange_util}} of each session, the open needs {{exchange_sessions}}, one a spare.

## Step 6: Resend an order without buying twice {#same-id}

If the relay restarts, it may copy a row twice. The opposite happens too: the router sends Nadia's order, and nothing comes back. The order may be lost, or only the exchange's reply. Her phone has the same problem: it sent buy, and the answer never came.

> Think first: The router sent Nadia's order and heard nothing for {{ack_wait_s}}. What does it send next?

Sending once and waiting fails, since a lost order looks like a waiting one, for hours. Marking it failed is no better: it may be working, and fill, while Nadia thinks it failed. Resending as a new order fails too, as {{fig:lost-reply}} shows. If only the reply was lost, the exchange has two orders of 100, and Nadia buys 200 shares with only $1,500 held.

{{figure: lost-reply@new-id}}

So the resend must carry the same id. Nadia's app makes the order's id, and every hop keeps it. The orders table is unique on that id, and step 5's insert now skips an id it already has. If her phone retries, nothing goes in, and the service returns the order's stored status without checking again.

The router sends the same id to the exchange. It's the **client order id**: the id we give an order, which travels with it so a resend is seen as the same order. We assume the exchange refuses an id it has already seen that day, on any session.

{{figure: lost-reply@same-id}}

On a live session, both sides number every message, so a lost one leaves a gap. Whoever sees a gap asks for the missing number before taking any later one. So a lost order is resent in its place, and her cancel still can't overtake it. A lost reply comes back the same way.

A session can also die with orders unanswered. If it doesn't answer a test message within {{ack_wait_s}}, the spare session takes its partitions. It holds back each account's later rows, asks the status of each unanswered order, oldest first, and resends only those the exchange doesn't know.

Our bet is that the exchange refuses a repeated id all day. And repeats run the other way too: the exchange can send us one fill twice.

## Step 7: Book each fill exactly once {#book-fills}

A session drops and comes back, and the exchange replays, or sends again, its last messages. So Nadia's first fill, 60 at $15, arrives twice. Booked twice, it takes more than her whole hold.

> Think first: The same fill report arrives twice. What stops it moving the cash again?

Each fill carries an **execution id**: the exchange's own id for one fill. One order can have many real fills, so the order id can't tell a repeat from a new fill. The execution id can.

So book a fill in one transaction on Nadia's account. Insert the fill row, unique on the execution id. Take its cost from the hold and the cash, and add the shares. A repeat finds the id taken, and changes nothing.

```sql
BEGIN;
INSERT INTO fills (exec_id, order_id, shares, price)
VALUES ('E-501', 'nk-4f7a', 60, 15)
ON CONFLICT (exec_id) DO NOTHING;   -- a repeat inserts nothing
-- only if a row went in:
UPDATE accounts  SET cash = cash - 900, held = held - 900 WHERE account = 'nadia';
UPDATE positions SET shares = shares + 60
WHERE account = 'nadia' AND symbol = 'Kestrel';
COMMIT;
```

{{fig:fill-twice}} shows the fills table as fill one, fill two and the replay arrive.

{{figure: fill-twice}}

The exchange delivers each report at least once; the unique id books it once. Each partial fill, a fill of part of the order, is its own row. Remembering the last fill in memory wouldn't do, since a restart forgets it.

{{fig:nadia-fills}} follows Nadia's balances, fill by fill.

- Fill one, 60 at $15: hold $600, cash $1,100, 60 shares.
- Fill two, 25 at $15: hold $225, cash $725, 85 shares.
- The replay of fill one inserts nothing, so nothing moves.

{{figure: nadia-fills@book-fills}}

A sell books the other way round, with shares leaving the hold and cash coming in. Our choice is that a sale's cash is free to spend once its fill is booked, though the trade settles a day or so later.

One fill processor reads each partition of the report log, in order, so Nadia's reports are booked in the exchange's order. The price is a unique index on fills, a rule that no two rows share an execution id.

## Step 8: Cancel an order that is still filling {#cancel}

Booking in order matters most for a cancel. Here's the problem from the start: Nadia cancels with 85 filled and $225 held.

> Think first: Nadia cancels with 85 filled. How much of the hold goes back, and when?

It looks like $225, now. But while her cancel travels, a seller takes 10 more shares, as {{fig:cancel-crossing}} shows. That fill would be paid with cash she already got back.

{{figure: cancel-crossing}}

So a cancel is a request, not a fact. It goes through the log behind the order, and the hold stays. The exchange answers with what it did: a fill of 10, then done, with 5 cancelled.

The fill and the done message travel the same path: numbered by the session, written to Nadia's partition in that order, booked in turn by one processor. The done also says how many shares filled in all, and nothing is released until the booked fills add up to it.

So the fill is booked first. It takes $150, leaving $75 held, $575 cash and 95 shares.

{{figure: nadia-fills@cancel}}

The release comes only with the done message, in the transaction that marks the order done. It returns what's left of the hold, and free cash is now $575.

{{figure: one-hold@cancel}}

So the answer to the problem: $75 comes back, and only once the exchange says the last 5 are cancelled. A rejected or expired order releases the same way. A refused cancel releases nothing, since the order is still filling, or done.

Marking the order cancelled when the cancel is sent fails as well: her screen would show 15 cancelled while she owns 95.

The catch: Nadia's cash comes back only when the exchange confirms, and her screen says "cancel requested" until then. Her balance row, the account row with her cash and hold, is right now. But it's one number, overwritten again and again, and nothing says how it got there.

## Step 9: Rebuild any balance for a regulator {#ledger}

A regulator asks why Nadia's cash reads $575. The account row says $575, and nothing else.

> Think first: A regulator asks how Nadia's cash came to be $575. What must we have kept?

A nightly copy of the account row says what the balance was, not why. So every change becomes a row of its own. A **ledger** is a table of every change to a balance, only ever added to, never edited.

The hold, each fill and the release write entries. The balance row stays as their running total, written in the same transaction. So a balance is still one read, and the entries rebuild it.

```sql
-- fill E-501 writes, in its own transaction
INSERT INTO entries (account, cause, item, amount) VALUES
  ('nadia', 'E-501', 'cash',    -900),
  ('nadia', 'E-501', 'held',    -900),
  ('nadia', 'E-501', 'Kestrel',   60);

-- rebuild any balance
SELECT item, SUM(amount) FROM entries
WHERE account = 'nadia' GROUP BY item;
```

{{fig:nadia-entries}} lists Nadia's entries: her starting cash, the hold, three fills and the release. Cash sums to $575, and the hold to nothing. That's the regulator's answer.

{{figure: nadia-entries}}

Writing the entries later, from the log, would let a crash leave the balance and its entries disagreeing. In one transaction, they can't.

The trail also needs what never moved a balance. A refused order or a cancel request leaves no entry. So every request is kept as a row, refused ones too, and both logs keep every message to and from the exchange.

Each entry and request row is stamped by its shard's own clock, so one clock orders an account's history. A market order's row also keeps the price Nadia was shown.

All of it is copied to write-once storage, which can't be changed or deleted until its time is up. It's kept {{retention_years}}: tens of terabytes, cheap to keep.

The cost is several rows for each order and fill. A mistake is fixed by a new entry, never an edit, so the ledger only grows, and at the open those rows come fast.

## Step 10: Spread the accounts over many databases {#split-by-account}

Each order writes {{ledger_rows_per_order}} besides its fills: the order, its to-send row, and the hold and release entries. Each fill writes {{ledger_rows_per_fill}}, the fill and its three entries, and an order has {{fills_per_order}} on average.

At the open's {{peak_orders_s}}, that's {{ledger_rows_s}}.

> Think first: Our account database must write {{ledger_rows_s}} at the open. How do we split it so each transaction stays on one database?

One database writes about {{ledger_shard_s}}, as {{fig:ledger-load}} shows. We don't count on one machine doing {{ledger_rows_s}}. And copies of one database, called replicas, only share reads, while every row here is a write.

{{figure: ledger-load}}

So split the data. **Sharding** is splitting data over many databases by a key, so each holds a part. Which key?

Split by symbol, and Kestrel's orders sit on one database and Larch's on another. But Nadia's cash backs both, as {{fig:accounts-spread}} shows. One hold would span two databases, and the conditional update of step 4 works only on one row in one database.

{{figure: accounts-spread@by-symbol}}

Split by account instead. Everything of Nadia's sits on one shard: her balance row and orders, and her to-send rows, fills and entries. So every transaction so far stays on one database, unchanged.

{{figure: accounts-spread@by-account}}

Her log partitions follow the same key. Each order we send names her account in a field the exchange repeats on every report, so a report finds its shard. Each shard runs its own relay.

One account sends a few orders a second, far below a shard, and a rate limit on each account keeps it so. Running each shard at {{store_util}}, we need {{ledger_shards}}; the room left covers the few rows a cancel adds.

Each shard has a copy on another machine. A commit, the moment a transaction's writes become final, returns only once the copy has them. So if a shard's machine dies, the copy takes over, a failover, and no fill is lost.

Two costs remain. A question across accounts, such as who holds Kestrel, would read every shard, so it goes to the archive. And during a failover, that shard's orders get "try again", never let through unchecked. The money path is done; prices still have to reach the phones.

## Step 11: Show live prices without flooding phones {#prices}

Prices come from a feed of ticks: every trade, and every quote, an offer to buy or sell at a price. The feed sends {{feed_msgs_s}} at peak, over {{symbols}}.

> Think first: Kestrel's price changes many times a second, and hundreds watch it. What should Nadia's phone get?

{{viewers}} watch {{watched}} each, so a symbol has {{subs_per_symbol}} on average. Sending every tick to every watcher is {{naive_out_s}}, as {{fig:push-load}} shows. No phone can show that, and a slow one falls behind for good.

{{figure: push-load}}

A phone only needs the newest price, so keep only that for each symbol. That's **conflation**: keeping only the newest value, so a slow reader skips the stale ones.

A conflator overwrites Kestrel's slot, its one place in memory, with every tick. Price gateways hold the phones' open connections. Each gateway reads the newest prices of the symbols its phones watch.

{{figure: newest-price}}

Once a second, a gateway sends each phone one message: the newest price of each symbol it watches, with its age. A phone that hasn't taken its last message is skipped that second. So out of a train tunnel, Nadia's phone gets the newest price, never a backlog.

| Option | Verdict |
|---|---|
| Push every tick | Breaks: {{naive_out_s}}, and a slow phone falls behind for good |
| Let the app ask every second | Works at a cost: a request per phone each second, changed or not, each costlier than a push on an open connection |
| Keep the newest, push once a second | Our pick |

The same connection carries Nadia's order news. After each booking, the fill processor tells her gateway: working, a fill, done. A phone that was away reads its orders from its shard when it reconnects.

Prices take their own path. The order service only reads a newest price for a market order's collar, so a burst of ticks can't slow an order. A price on screen is a hint: her order fills at the exchange's price, within her limit.

That's {{throttled_out_s}} out. One gateway sends about {{gateway_s}}, and we run each at {{gateway_util}}. So we need {{gateways}}, one a spare. In exchange, some ticks are never shown, and a price can be a second old, with its age on the screen.

## The final design {#final}

Here's the whole system. The money path takes orders, holds cash and sends in turn; the price path below keeps the newest prices and pushes them once a second.

{{figure: map}}

Three flows run through it: Nadia placing an order, the exchange's answers coming back until the order is done, and a price reaching her phone.

{{figure: flow-order}}

{{figure: flow-fill}}

{{figure: flow-price}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the hold, the race, ordering and repeats. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: which orders, how exact, how live, what regulators need |
| 5 | Steps 1 and 2: how an order trades, and a first check |
| 12 | Steps 3 and 4: the hold, and two orders at once |
| 12 | Steps 5 to 8: sending in turn, resends, repeated fills, a cancel crossing a fill |
| 8 | Steps 9 and 10: the ledger, and splitting by account |
| 3 | Step 11: prices |

Don't open with arithmetic. Give the sizes, then do each sum where it decides something: the open against one session, the rows against one database, every tick against one message a second.

Expect a push on one of these. Each is answered under Go deeper.

- A session drops. What do you resend, and how do you know?
- How do you know your books match the exchange's?
- A shard's machine dies. What does Nadia see?
- What happens in the first second of the open?
- A price gateway dies. What happens to its phones?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one order, and let each thing it met change the design.

1. An order waits on the exchange, and comes back in pieces.
2. Spending what you don't have: check the cash, then send.
3. A second order while the first waits: hold the cash.
4. Two taps at once: the check and the hold in one statement.
5. A cancel overtaking its order: accept in the database, send in turn through a log.
6. A lost reply: resend with the same id.
7. A repeated fill: book it once, by its execution id.
8. A cancel crossing a fill: release only when the exchange says done.
9. A regulator's question: a ledger, and every request kept.
10. Too many rows for one database: split by account.
11. Too many ticks for a phone: keep the newest, push once a second.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When an exchange session drops {#session-drop}

Both sides number every message on a session, so a gap is easy to spot. In {{fig:session-drop}}, report 43 comes right after 41. The router holds 43, asks the exchange to resend from 42, then writes 42 and 43 in order. A done booked ahead of a missing fill would release cash that fill needs.

{{figure: session-drop}}

The router writes a report to the report log before it counts that number as seen, so after a restart it asks for a replay from the last number saved. Step 7 books the repeats once.

If a session dies for good, the spare takes its partitions. The status of open orders alone would miss fills, and whole orders that finished, on the dead session. So the spare first asks for the day's executions and every order's state, and books fills by execution id before any done. A done carries the total filled, and the release waits until booked fills match it.

Only then does the spare resend the orders the exchange doesn't know, with the same ids, from the oldest. Each account's later rows wait until then. After a stall at the open, that can be {{unknown_orders}} at once, so resends are paced under each session's cap.

A router can die too. A new router takes its partitions from the last row marked sent, and its logon makes the exchange cut off the old one. So a router that only paused can't keep sending.

### Checking our books against the exchange {#books-check}

Every evening, the exchange sends its list of the day's executions and order states. We compare it with our fills and orders, id by id.

{{figure: books-check}}

A difference is a break. Here, the exchange has a fill we never booked. Comparing order states also catches a hold stuck on an order the exchange has closed.

A person on the operations team finds each break's cause. A missed fill is booked through step 7's transaction, by its execution id, so a later replay inserts nothing. Any other fix is a new entry naming the break.

### A ledger shard fails {#shard-down}

The copy is written before a commit returns, so when the shard's machine dies, the copy has every committed row.

{{figure: shard-down}}

For the few seconds it takes over, the order service refuses that shard's new orders, and Nadia sees "try again". The fill processor waits; its reports stay in the report log and are booked once the copy is up.

A copy written after the commit would be faster, but a failover would lose the last fills, which are real money.

### The opening burst {#the-open}

Orders placed before the bell are accepted, held and kept in the order log. At the bell the routers send them, paced under each session's cap; each shows accepted until the exchange answers.

Prices jump at the open, so the collar matters most then. A market buy capped at the last price plus {{collar_pct}}, about {{extra_hold}} on an average order, may not fill. It's cancelled and its hold comes back, which beats filling far above what Nadia saw.

### A price gateway fails {#gateway-down}

When a gateway dies, its phones reconnect to the others. So they don't all arrive at once, each waits a random moment first.

{{figure: gateway-down}}

A reconnected phone gets the newest prices, never what it missed. An old price shows greyed, with its age.

The conflator has a standby reading the same feed. If the conflator dies, the standby takes over, and meanwhile phones see their prices age. A symbol everyone watches is no harder than a quiet one: its slot is one value.

### If we matched orders ourselves {#matching}

We'd keep each symbol's order book in memory and match by price, then time: the best price first, the earliest at that price. One thread per symbol needs no locks. Every input goes on a numbered log first, and a crash is repaired by replaying it.

### Other ways {#other-ways}

**Double-entry bookkeeping** writes every movement of money twice, out of one account and into another, so the books always balance and a mistake stands out.

A stricter broker keeps settled and unsettled cash apart, and checks only settled cash. A separate risk service can check orders in memory before the ledger books them: faster, but two places must agree on free cash. An account built from events alone sums them on every read; our balance row gives the same trail cheaper.

Writing the to-send row in the change's transaction is the **outbox pattern**, the usual answer when a write and a message must both happen. For prices, polling or server-sent events, a one-way stream to the browser, would work too. Our two-way connection also carries order news.
