## The question {#question}

Design a stock exchange. Brokers, the firms that trade for their clients, send buy and sell orders for listed stocks. The exchange matches them by price, then by arrival, and tells both sides about every trade.

Everyone sees the same trades in the same order. A trade the exchange has confirmed can never vanish or happen twice, even when a machine fails mid-day. And market data, the public stream of trades and prices, must reach thousands of firms fairly.

{{figure: question}}

We'll follow one order through the whole story. Maya, a trader at Wren Capital, buys 300 shares of Alder at up to 101.00. Alder is the busiest stock on the exchange.

Here's one problem to keep in mind. The exchange tells Maya her buy is filled. A moment later, the machine that matched it dies, as {{fig:maya-filled}} shows. When it's back, does her trade exist, and exactly once?

{{figure: maya-filled@crash}}

Steps 6 and 7 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What load should we plan for? | About {{messages_per_day}} a day, orders, cancels and replaces together, over {{trading_seconds}} of trading. Peaks are {{peak_factor}} the average, at the open and the close. |
| How many stocks, and how uneven are they? | {{symbols}}. The busiest one takes about {{hot_share}} of all traffic. |
| Speed or correctness? | Correctness first. Speed means small, steady delays, judged by the slowest orders, not the average. |
| Which order types? | Limit and market orders, for the day or immediate-or-cancel, plus cancel and replace. No stops, icebergs or auctions. |
| What does fair mean here? | Orders are handled strictly in the order the exchange received them. And every subscriber gets the same market data at the same moment. |
| Can a broker resend an order? | Yes, after its connection drops, with the same client order id. A resend must never enter the book twice. |
| Who else needs the trades? | Clearing, run by another team, gets every trade and must never miss one. A regulator may ask us to replay any day exactly, years later. |
| One site or two? | A primary site and a recovery site. |

A **limit order** names a size and the worst price you'll accept, such as 300 at up to 101.00. A replace changes the size or price of an order that's still waiting. Clearing settles each trade between the two firms once the exchange is done with it. That's another team's job, but it must hear about every trade.

So we're building an exchange that does six things:

- Takes limit and market orders, cancels and replaces, from brokers.
- Matches by best price, then earliest arrival, and reports every fill to both sides and every trade to clearing.
- Gives every message one strict order, so any day replays to the same trades.
- Loses and repeats no confirmed order or trade when any one machine fails.
- Refuses an order over its firm's limit, or far from the market, before it can trade.
- Sends market data to every subscriber at the same moment, and lets one that misses some catch up alone.

At peak, the market sends {{peak_qps}}, and the busiest stock takes {{hot_share}} of it. Matching should take microseconds, and stay steady at peak. And {{subscribers}} read the market data.

We're not building listing, clearing, settlement or options. Stop orders, which wait for a trigger price, and icebergs, which hide their size, are out too.

## Step 1: Match a buy against the book {#the-book}

The exchange must match by best price, then earliest arrival. Before we draw any machine, let's see what matching means.

> Think first: Maya wants 300 Alder at up to 101.00. Alder's sells are 100 at 100.50, then Kestrel's 200 and Osprey's 200 at 101.00, then 700 at 101.50. What does she get?

Each stock has an **order book**: the orders waiting to trade. Buys wait highest price first, and sells lowest price first. At one price, orders wait in a queue, earliest first.

A new buy takes the cheapest sells, one after another, until it reaches its limit. Whatever is left of it waits in the book.

{{figure: book@book}}

{{fig:book}} shows Alder's book when Maya's buy arrives. Two sellers, Kestrel and Osprey, each offer 200 at 101.00. Kestrel's sell came first, so it leads that queue.

Maya first takes the 100 at 100.50. She still wants 200, and 101.00 is within her limit. Kestrel is first there, so she takes all 200 of Kestrel's.

{{figure: book@fill}}

That's two trades, and the exchange reports each one to Maya and to the seller. Osprey's 200 waits. Nobody touches 101.50, which is above her limit.

Price comes first, then time. An order at a better price always fills before an earlier one at a worse price. At one price, the earliest order fills first and whole, so Maya doesn't split her 200 between Kestrel and Osprey.

> Know first: two other kinds of order change only the last line. A market order has no limit and takes whatever is there. An immediate-or-cancel order drops whatever doesn't fill at once, instead of waiting in the book.

Now a home for the book. The simplest is a database table, with one row per waiting order. Brokers connect to a gateway, a server that holds each broker's connection and passes its orders on.

A matching service runs each order as one transaction: a group of changes the database makes all together or not at all. Nothing counts until the transaction commits, which saves it. Before then, a lock keeps the rows it read for that one transaction.

```sql
-- Maya's buy: 300 Alder at up to 101.00
BEGIN;
SELECT id, price, size FROM sells
WHERE stock = 'Alder' AND price <= 101.00
ORDER BY price, arrived
FOR UPDATE;            -- lock the rows this buy may take
-- fill against them in that order, write the trades,
-- then shrink or delete the rows it took
COMMIT;
```

The lock matters, since two buys must never take the same sell. Each buy locks the best rows until it commits, as {{fig:book-table}} shows.

{{figure: book-table}}

That works for a few orders a second. But every order on Alder locks the same few rows, the best prices. How many orders does one stock get?

## Step 2: Keep up with the busiest stock {#book-in-memory}

At peak, the whole market sends {{peak_qps}}. That sounds like a job for many machines working on one problem.

> Think first: The market peaks at {{peak_qps}}. Does one book have to handle all of that?

No. Books share nothing. An order for Alder only ever matches against Alder's book. So the load that counts is one stock's, and Alder, the busiest, gets {{hot_symbol_qps}}.

Every one of those orders locks the same best-price rows, which makes them hot rows. Each order waits for the one before it to commit. So a database takes only about {{db_row_rate}} on one hot row. {{fig:load}} draws the market, Alder and that one row to scale.

{{figure: load@stock}}

| Option | Verdict |
|---|---|
| Split the table over many databases | Breaks: every Alder order still locks the same rows on one of them |
| A bigger database | Breaks: the limit is locks on the same few rows, not the machine's size |
| A distributed database, spread over many machines | Breaks: one book is still one set of hot rows, and each lock now waits on the network |
| Hold the book in memory, in a matching engine | Our pick |

A **matching engine** is a program that holds the books in memory and turns orders into trades. There's no lock on disk and no network call. A book is a few structures in one process's memory.

Each side of the book is a sorted list of price levels. A price level is one price and the queue of orders waiting at it, earliest first. Beside them sits a map from order id to order, as {{fig:book-memory}} shows.

{{figure: book-memory}}

The map is for cancels and replaces. A cancel names an order id, and the map finds that order at once, with no walk along the queue.

A replace that raises the size or moves the price goes to the back of its queue, so nobody jumps ahead by editing. One that only lowers the size keeps its place.

One engine holds a group of stocks. It runs several threads, lines of work that run side by side inside one program. For now, any thread may take any order.

The cost: the book lives in memory, so a crash loses it. Step 5 comes back to that. First, orders reach the engine through many gateways. When two arrive almost together, which came first?

## Step 3: Decide which order came first {#one-sequence}

Kestrel and Osprey each send a sell of 200 Alder at 101.00, a microsecond apart. Kestrel's reaches gateway A, and Osprey's reaches gateway B just after. Each gateway stamps the time on what it receives, by its own clock.

> Think first: The two sells reach two gateways a microsecond apart, and the gateways' clocks disagree. Who decides which is first?

Gateway B's clock runs a few microseconds behind. So Osprey's sell, which arrived second, carries the earlier stamp, as {{fig:two-gateways}} shows. By the stamps, Osprey leads the queue, and Maya fills against the wrong seller.

{{figure: two-gateways@clocks}}

Better clocks don't fix it. Even with perfect stamps, the engine could never know that an order with an earlier stamp isn't still on its way. It would have to wait, with no way to know how long.

So no clock decides. Every message passes through one **sequencer**: a single process that gives each message the next number. The number is the order. Kestrel's sell reaches it first and gets the lower number, so Kestrel leads the queue at 101.00.

{{figure: two-gateways@numbered}}

"Received" now means reaching the sequencer. A gateway on a faster path would win, so every gateway gets a path of the same length. The sequencer also stamps the time on each message, so nothing later reads a clock of its own.

| Option | Verdict |
|---|---|
| Order by each gateway's clock | Breaks: the clocks disagree by more than the gap between two orders |
| Synchronise the clocks closely | Breaks: even a perfect stamp can't say that no earlier order is still coming |
| Use the broker's own time on the order | Breaks: a firm could stamp its orders early and jump the queue |
| One sequencer numbers every message | Our pick |

What this costs: all {{peak_qps}} now pass through one process. It does very little for each message, a number and a time, so one sequencer numbers {{sequencer_capacity}}. That leaves room to spare: {{sequencer_headroom}} the peak.

The messages now have one order. But inside the engine, any thread may still take any order.

## Step 4: Make every run give the same trades {#one-thread}

A regulator may ask us to replay any day, years later, and expects the same trades. Our engine runs many threads, with a lock on each price level.

> Think first: How many threads should match one book, and what does your answer buy you?

Run one morning twice, with the same numbered messages. One thread handles Kestrel's sell, and another handles Osprey's. Whichever grabs the lock on 101.00 first goes first in the queue.

In run one, that's Kestrel. In run two, it's Osprey, so Maya fills against a different seller, as {{fig:two-runs}} shows. Thread timing decides who trades. And at the peak, threads wait on each other's locks, so delays jump.

{{figure: two-runs@locks}}

So give each group of stocks one thread. It reads its stocks' messages in number order, and matches with no locks. It reads no clock, since the sequencer's time is on each message. And it makes no disk or network call while it matches.

Trade ids come from the number of the message that caused them. Maya's buy is message 812, so its trades are 812-1 and 812-2.

{{figure: two-runs@single}}

Now what comes out depends only on what went in. The same numbered messages give the same books and the same trade ids, every time. That's **determinism**: the same input in the same order always gives the same output and the same state.

Is one thread enough? One thread sustains {{engine_capacity}}, {{hot_headroom}} what Alder needs at peak. We keep each thread at most {{target_util}} busy, so a burst never waits long. Then {{engine_threads}} carry the whole market's peak.

{{figure: load@thread}}

The trade-off: a stock can never use more than one core, the part of a processor that runs one thread at a time. A stock that outgrows its share gets a thread of its own, never a split book. Split Alder's book in two, and each half has its own earliest order at 101.00, so "first" means nothing.

Everything still lives in memory. What do we keep, so the books survive a restart?

## Step 5: Keep every numbered message {#journal}

At 11:00, the engine process restarts. Every book in memory is gone, with Osprey's waiting sell and the 700 at 101.50.

> Think first: The engine restarts at 11:00. What must we have kept to get every book back exactly?

Saving the books every few minutes loses everything since the last save. Writing each change of a book to a database puts a disk write inside the matching thread, the one place nothing may wait.

Keep the input instead. The sequencer writes each numbered message to a journal, a file it only ever adds to at the end. It writes the message there before the engine may read it.

The journal sits on the sequencer's machine, and the engine runs on a machine of its own. One engine thread reads the journal over the network into a queue in memory. The matching thread reads only that queue.

The journal is the truth, and the books are worked out from it. Since the engine always gives the same result, a restart replays the journal from the day's first message, and every book comes back exactly. That's **event sourcing**: keeping every input in order as the truth, and working the state out from it.

Replaying the whole day gets slow by the afternoon. So a second process, on another machine, reads the same journal and keeps its own copy of the books. Every {{snapshot_s}}, it saves a snapshot: a copy of the books, marked with the last number it includes. The matching thread never stops for it.

{{figure: replay@saved}}

A restart loads the last snapshot, then replays the journal from the next number on, as {{fig:replay}} shows. A thread replays at its full {{engine_capacity}}, {{replay_speedup}} what the market feeds it at peak. But new messages keep arriving during the replay. So it catches up in at most about {{replay_s}}.

{{figure: replay@rebuilt}}

Snapshots only speed up a restart. They are never the truth.

The journal costs {{log_per_day}} a day, at {{message_bytes}} a message, and we keep every day for years. The sequencer writes it in small batches, so the disk never saves one message alone.

Two problems remain. About {{replay_s}} with Alder's book shut is a long time in a fast market. And if the engine's whole machine dies, there's nothing to restart.

## Step 6: Take over when an engine dies {#standby}

This is the problem from the start. The engine matches Maya's buy, sends her "filled", and sends her trades to clearing. Then its machine dies. Maya's report arrived, but clearing's never did.

> Think first: The engine told Maya "filled" and died before clearing heard. How does another take over with her trade neither lost nor doubled?

Restoring the last snapshot won't do. Maya's trades since then would vanish, though she was told "filled". A backup that copies every change of state is slow if the thread waits for each copy. If it doesn't wait, the backup loses the last changes.

Look at what we already have. The snapshot maker reads the same journal and holds the same books, a few messages behind. Make it a standby engine, ready to take over. It applies every message just as the engine does, but stays silent.

Two copies that apply the same inputs in the same order hold the same state. That's **state machine replication**. Nothing has to be copied at the moment of death, because the standby already has it.

A monitor watches the engine's heartbeat, a small "I'm alive" signal it sends many times a second. After {{engine_silence_ms}} of silence, the monitor declares the engine dead. It writes the switch into the journal as a numbered message, so everyone agrees when it happened.

{{figure: takeover}}

The standby reads the journal to the end. It makes trades 812-1 and 812-2 with the very same ids, because it runs the same messages through the same code. It keeps the day's outputs, to send any of them again.

A receiver is anyone the engine sends to, such as clearing or a gateway. Each keeps the last id it holds from this engine group. Ids only grow, so holding 812-2 means holding 812-1 too.

On a takeover, each receiver tells the standby that id. Clearing holds 809-1, since messages 810 and 811 made no trades here. So the standby sends it 812-1 and 812-2.

Wren's gateway already holds 812-2, so it gets nothing new. If a copy ever arrives twice, its id gives it away, and the receiver drops it.

{{figure: maya-filled@standby}}

A standby that numbered its trades with a counter of its own would break this. Its ids would differ from the old ones, and clearing couldn't tell a repeat from a new trade.

Once it has taken over, the group has no standby and no snapshot maker. So a new second engine starts from the last snapshot, catches up on the journal, and takes both jobs.

The cost: a second engine for every group, doing the same work. And every receiver keeps the last id it holds from each group.

Maya's trade survived because message 812 was on the journal's disk. But that disk sits on one machine.

## Step 7: Confirm only what can't be lost {#majority}

Message 812 reaches the journal's disk, and Maya is told "filled". Then the sequencer's machine dies, disk and all, before any other copy exists.

> Think first: When exactly is it safe to tell Maya "filled"?

Now Maya holds a "filled" for a trade nobody else has. The standby never saw 812, so it can't make her trades. Sending copies a moment later, without waiting, doesn't help. The machine can die in that moment, and the last messages die with it.

So keep {{replicas}} of the journal, and call each copy a replica. One sits on the sequencer's own disk, and the others each on a machine of their own. A replica answers only once the message is safely on its disk, on drives that survive a power cut.

A message counts as confirmed once a majority, {{majority}}, hold it. Only then may the engine act on it, so only then may anyone be told.

{{figure: three-copies@write}}

In {{fig:three-copies}}, the third copy is slow, so the sequencer and the second copy make the majority. Waiting for every copy would let one slow machine stall the whole market. A majority never waits for the slowest.

Why is a majority enough? Any two majorities of {{replicas}} share at least one machine. So when the sequencer's machine dies, any majority that's left still has a copy of 812.

{{figure: three-copies@lost}}

A majority like this is a **quorum**: any two quorums share at least one copy.

What we pay: a round trip, out to a replica and back, before any message counts. Inside one building, disk write included, that's tens of microseconds on every message. So the sequencer sends messages to the replicas in batches.

The sequencer is still one process. If it dies, who numbers the next message? And what if it was only paused?

## Step 8: Stop a paused sequencer from writing {#fencing}

The sequencer's machine freezes for five seconds. The replicas give up on it and pick a new sequencer, which numbers message 900. Then the old one wakes, still sure it leads, and writes its own 900.

> Think first: The old sequencer was only paused, and wakes up believing it still leads. What stops it writing?

Now there are two messages numbered 900, and no single order. A heartbeat check before each write doesn't help. The old sequencer could freeze between the check and the write.

The replicas must refuse it. Every sequencer holds a term, a number that only grows: each new sequencer gets the next one. Any replica can take over as sequencer.

After {{takeover_s}} of silence, a replica becomes a candidate. It asks the others to vote for it, with the next term, and wins with a majority, its own vote included. Each replica votes once per term. It votes only for a journal whose last message has a newer term than its own, or the same term and is at least as long.

Every confirmed message sits on a majority, and the winner's votes came from a majority. Those two share a machine, and that machine voted only for a journal at least as complete as its own. So the winner has every confirmed message, and numbers on from the last.

Each append, a message added to the end of the journal, carries its term. A replica refuses any term lower than the highest it has seen. In {{fig:paused-sequencer}}, the new sequencer holds term 8 and the old one term 7, so the old one's 900 is refused.

{{figure: paused-sequencer}}

Refusing writes from an old leader, by a number that only grows, is **fencing**. The old sequencer learns of term 8 from the refusal and steps down.

A message the old one got onto too few replicas was never confirmed, so nobody acted on it. It isn't gone yet, though: a replica holding it could still win a vote. So the new sequencer first writes a message of its own term. Once that is confirmed, anything missing from the journal is lost for good, and its broker resends it.

A sequencer cut off with a minority, fewer than half the replicas, can never confirm anything. So it can't take orders, and the market can't fork in two.

Engines need no term. An old engine that wakes acts only on confirmed messages, so its outputs match the new one's, id for id, and receivers drop the repeats.

Two things are given up. During a network split, the side with fewer replicas can't trade, by design. And a takeover pauses the market for about {{takeover_s}}.

The trading path is safe now. But nothing yet stops Wren from buying more than it can pay for.

## Step 9: Check a firm's limits without slowing matching {#risk}

Each firm has a limit on what it has at stake: the value of its open orders and its trades today. And an order priced far from the market is refused, since it's nearly always a typing slip. A refused order must never reach the book.

> Think first: Where do you check Wren's limit, so the engine never waits for it?

Check inside the matching thread, against a risk store, and one slow answer freezes every book on that thread. Check after the trade, and the bad trade has already happened.

So check before the sequencer, in memory. That's **pre-trade risk**: checks on an order against its firm's limits before it can trade. Every Wren order goes from the gateway to one risk process for Wren. Its counters, the running totals of what Wren has at stake, have one writer, so two checks can never race.

{{figure: risk-place}}

An accepted order reserves its value: that much is set aside against Wren's limit. It reserves at the worst price it could fill at, and risk stamps that price on the order. The engine never fills past it, even if the market moves.

A buy's worst price is its limit. A sell can fill above its limit, and a market buy has none, so both reserve at the top of the price band, a range around the last trade. A market sell gets the band's bottom as its floor. Risk reads the band, and every fill and cancel, from the engine's outputs.

Wren's limit is 1,000,000, and 900,000 is at stake. A new order for 150,000 would make 1,050,000, so it's refused at once, as {{fig:firm-limit}} shows. It takes no number, and the engine never sees it.

{{figure: firm-limit}}

Maya's buy reserved 30,300: 300 at her limit, 101.00.

It filled for 30,250 in all, since 100 of it filled at 100.50. So the last 50 goes back to Wren.

A replace reserves its new value before it gives back the old. So the counters only ever err toward refusing: a reservation is made before the engine sees an order, and given back only after the engine says what happened.

Every risk process runs on the same hardware, an equal distance from the sequencer, so a firm's own flood delays only its own orders. Risk also stops resends, by client order id, as Go deeper shows. If a risk process dies, a new one rebuilds from the journal and the engine's outputs.

One lag remains: a firm's limit can trail a fill by a moment, always toward refusing too much.

Each trade must now reach every firm watching the market.

## Step 10: Send every trade to everyone at once {#market-data}

Every firm wants Maya's trades, and every change to Alder's book, the moment they happen. Fair means they all hear at the same moment.

> Think first: {{subscribers}} want Maya's trades at the same moment. How do they get them?

The obvious way is a connection to each firm, sent in a loop. Each order message changes a book, so the market sends about one public message for each order message, {{peak_qps}} at peak. A copy for each of {{subscribers}} would be {{unicast_qps}}. And the firm first in the loop would always hear first.

{{figure: fanout}}

A message broker, a service that takes messages in and hands out copies, adds a hop of delay. And it still hands each firm its copy at a different time.

So send each message once, and let the network copy it. That's **multicast**: one packet, a unit of data on the wire, sent to a group address. The network's switches, the boxes that join cables, copy it to every subscriber. The sender's work no longer grows with the audience, as {{fig:fanout}} shows, and nobody is first in a loop.

A publisher turns one engine group's outputs into public messages. Each group gets its own channel, a stream of public messages numbered one after another. Each message also carries its journal number, so anyone can put all the channels back in one order. A standby publisher builds the same numbers from the same outputs, ready to take over.

{{figure: two-feeds}}

Copies only land together if the paths are equal. So every subscriber's cable from the exchange's switch is the same length, and copies land as near the same moment as the switch and equal cables allow. The publisher sends on two separate networks, feed A and feed B, and a subscriber keeps the first copy of each number.

Maya's own report leaves the engine together with the public message. They take different paths, so we don't promise which arrives first.

The catch: multicast doesn't resend. A packet lost on both feeds is simply missing.

## Step 11: Catch up after a missed message {#gaps}

In the opening burst, a subscriber gets 101, 102, then 104 on Alder's channel. Message 103 was lost on both feeds.

> Think first: A subscriber sees 102, then 104. What does it do, and does the feed slow down for it?

The jump in numbers is a gap: it shows something is missing. Ignoring 103 isn't an option, since the subscriber's copy of Alder's book would now be wrong. And the publisher can't resend it on the feed, or every firm would wait for one firm's loss.

{{figure: gap@missing}}

So the subscriber holds 104, and asks a separate service for 103. Sending a missed numbered message again, on request, is **retransmission**.

The retransmission service builds the same numbered messages as the publisher, from the engine's outputs. It gets them over a connection that resends what's lost. After a break, it asks again from the last id it holds. We run two of them, and each answers from its own copy of the day, so the feed never waits.

{{figure: gap@filled}}

One gap hides: a lost last message on a quiet channel has nothing after it. So a quiet channel sends its last number every second.

After a long gap, asking message by message is slow. So the service also keeps each book, and every few seconds sends a snapshot of it, marked with the last number it includes. A subscriber that fell far behind loads a snapshot and rejoins the feed from that number.

The cost falls on the one that missed. A subscriber that falls behind only hurts itself, and catching up costs it a little time.

## The final design {#final}

Here's the whole exchange.

{{figure: map}}

Two flows run through it. The first is Maya's buy, end to end.

{{figure: flow-order}}

1. Wren's session sends Maya's buy of 300 Alder at up to 101.00, with its client order id, to a gateway.
2. The gateway hands it to Wren's risk process, which reserves its value against Wren's limit.
3. The sequencer gives it number 812 and the current term, and appends it to the journal.
4. A majority of the replicas hold 812. Only now may anyone act on it.
5. The thread for Alder's group reads 812, and fills 100 at 100.50 and Kestrel's 200 at 101.00: trades 812-1 and 812-2.
6. Reports go to Wren and both sellers, the trades go to clearing, and risk settles Wren's reservation.
7. The standby engine reads 812 a moment later, and makes the same two trades.

The second is her trades reaching every firm.

{{figure: flow-feed}}

1. The publisher turns trades 812-1 and 812-2 into public messages, and numbers them in Alder's channel.
2. It sends each once on feed A and once on feed B, to every firm at once.
3. Each subscriber keeps the first copy of each number, and updates its copy of Alder's book.
4. The retransmission service builds the same messages, and keeps them for the day.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: one order for every message, one thread, and surviving each failure. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: order types, what fair means, resends, clearing, replays |
| 7 | Steps 1 and 2: the book, and why one stock's rate decides |
| 10 | Steps 3 and 4: the sequencer, and one thread |
| 15 | Steps 5 to 8: the journal, the standby, the majority and the term |
| 8 | Steps 9 to 11: risk, market data and gaps |

Don't open with arithmetic. Give the market's peak, then do each sum where it decides something: Alder against a database row, one thread against Alder, and a copy for each firm against one send.

Expect a push on a network split, losing the whole site, a cancel racing a fill, a resent order, a stock that outgrows its thread, or a replay years later. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let a number or a failure break each design in turn. Each fix lives somewhere on the final map.

1. A book: best price first, then earliest at each price.
2. One stock's rate, not the market's, decides: each book in memory, in an engine.
3. Clocks can't say who was first: one sequencer numbers every message.
4. Locks make runs differ: one thread per group, so the same input gives the same trades.
5. A restart: a journal of every message, and snapshots made beside it.
6. A dead engine: a standby that replays the same journal, and ids that let receivers drop repeats.
7. A dead disk: confirm only once a majority of copies hold a message.
8. A paused sequencer: a term on every append, and a vote by majority.
9. A firm's limit: checked before the sequencer, in one process per firm.
10. Thousands of firms: each message sent once, on two feeds, numbered, with a service that fills gaps.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A network split {#split}

A switch fails, and the old sequencer can now reach only its own copy, as {{fig:split}} shows. The other two copies can still reach each other.

{{figure: split}}

The old side can't reach a majority, so nothing it writes is confirmed. Its gateways tell their brokers the market is unavailable, rather than holding orders. Brokers resend once their gateways reach the other side.

The bigger side waits {{takeover_s}}, votes in a new sequencer with the next term, and trades on. When the cut heals, the old one sees the higher term and steps down. Whatever only it wrote was never confirmed, and is dropped from its journal.

Two sides that each believe they lead is **split brain**. The majority rule makes it harmless here, since only one side can ever confirm.

### Losing the whole primary site {#site-loss}

The recovery site is far away. Waiting for it on every message would add milliseconds to every order. So the journal and snapshots are shipped to it without waiting.

That makes this the one exception to "a confirmed trade never vanishes". If the whole primary site is lost, its last moments of messages may never have reached the recovery site. The exchange halts trading, and the recovery site replays to the last message it has and announces that number.

The recovery site then starts a new term, far past the old numbers, so no new trade can reuse an old id. Clearing voids every trade above the announced number. Firms check their own records against it, and resend what they still want. It's rare and announced, and it's the price of not waiting.

### A cancel and a fill at the same time {#cancel-race}

Kestrel sends a cancel of its sell just as Maya's buy arrives. Both reach the sequencer at once, as {{fig:cancel-race}} shows. Maya's buy gets 812, and the cancel gets 813.

{{figure: cancel-race}}

The engine applies 812 first, which fills Kestrel's 200. The cancel then finds nothing left, and Kestrel hears "too late: filled". Had the cancel got the lower number, Maya would have filled against Osprey instead.

Either way, both sides see the same answer, and so does every replay. The number decides, not the clock.

### A broker resends an order {#resend}

Wren's connection drops just after it sends Maya's buy, and it never hears back. It resends the buy with the same client order id. Each session's ids only grow, and the risk process keeps the highest it has seen.

If risk saw the first copy, the resend's id is at or below that highest. So it gets the first order's status back, and reserves nothing. If the first copy never reached risk, the resend is new, and goes through.

The hard case: the first copy passed risk, but the sequencer died before a majority held it. That order may still turn up, if a replica holding it wins the vote. So risk waits for the new sequencer's first message of its own term.

Once that is confirmed and risk has read up to it, an order not in the journal is lost for good, and risk passes the resend under the same reservation. One that is there gets its status back.

Ids only grow so that risk keeps one number per session, not every id ever used. A resend that has the effect of one send is **idempotency**: doing a request twice has the same effect as doing it once.

### A stock busier than one thread {#hot-stock}

If Alder's rate nears what one thread takes, give Alder a thread of its own, on its own core. Then make that thread faster. Keep the book in arrays laid out for the processor's cache, read messages in batches, and create no new objects while matching.

Cap each firm's message rate at the gateway, too, so one firm's flood can't fill the queue for everyone. If Alder outgrows even a fast thread of its own, the gateway rejects the excess, or the stock is halted.

What we never do is split Alder's book. Two halves would each have their own "first" at 101.00.

### When one sequencer is not enough {#many-sequencers}

One sequencer has {{sequencer_headroom}} the peak today. If the market grows past that, run a sequencer and a journal for each group of stocks, each with its own replicas.

Each group still has one strict order, and that's all matching needs, since books share nothing. What's given up is one order across all stocks. An audit asking whether an Alder order came before another stock's must now compare two clocks, the very thing step 3 refused to trust. So most exchanges keep one sequence as long as it fits.

### Replaying a day years later {#replay-years}

A replay feeds a day's journal to an engine, and checks that it gets the same trades. A newer engine might fill differently, so keep each day's engine version beside its journal, and replay with it.

Every rule that changes matching enters as a numbered message too: an opening auction, a new price band, a **trading halt**, a pause in trading one stock. Then a replay pauses at the same number. Anything the engine reads must be in the journal, or the replay can drift.

A refused order never reaches the journal, yet a regulator may ask about it. So risk logs each refusal in its own log, kept as long as the journal.

### Fair paths in and out {#fair-paths}

On the way in, "received" means reaching the sequencer. So the path from every gateway to it is the same length, and no firm can buy a shorter one. Every risk process runs on the same hardware, an equal distance from the sequencer. A firm's own flood delays only its own orders.

On the way out, the feeds reach firms on the exchange's own network, each by a cable of the same length. A firm that can't take multicast, say from a far office, gets a relay over an ordinary connection. It's slower by design, and that's said up front: fair means equal for everyone on the same kind of link.
