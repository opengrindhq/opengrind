## The question {#question}

A market data feed streams live prices from stock exchanges to traders' screens. Each price comes in once, and goes out to everyone who watches that stock.

Prices pour in at the open and when news breaks. A trader who acts on a stale price can lose real money. Design the feed.

{{figure: question}}

Two facts about prices shape everything after. An exchange sends two kinds of update. A quote is the best price on offer right now, to buy or to sell. A trade is a deal that happened: 300 shares of ACME changed hands at 50.12.

A newer quote replaces the older one. Once ACME is offered at 50.15, nobody needs to know it was 50.10. A trade replaces nothing: lose one, and the last trade on a screen is wrong. {{fig:quote-trade}} shows both.

{{figure: quote-trade}}

Here's one problem to keep in mind. Mia trades at a small firm, and her screen shows ACME at 50.10, then at 50.15.

One update between them never reached her. How could her app tell, without asking anyone? Step 4 answers it.

{{figure: acme-arrivals@arrived}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many stocks, and how fast do updates come? | About {{instruments}}, and {{avg_msgs_s}} on an ordinary day. At the open, or when news breaks, it runs {{burst_factor}} that. |
| How many traders, and how much does each watch? | {{subscribers}} connected at once, each watching about {{instr_per_sub}}. |
| What order do we promise? | Order within each stock. Nothing across stocks. |
| How late may a price be? | Tens of milliseconds inside our system. |
| What if a trader is slow, or drops off? | The others are never held back. The slow one must still end up correct. |
| Where do the prices come from? | Several exchanges, each with its own format and its own numbering. A stock may trade on more than one. Each exchange can resend a short stretch of what it sent. |

The question says instruments. Most are stocks, so we'll say stocks.

So the feed turns each exchange's updates into one format, and sends each trader only their stocks, in order for each stock. A trader can notice a missing update and get it back. A slow trader holds back nobody, and a trade is never lost without the trader being told.

At the open, {{peak_msgs}} come in. A missing update must be found within a couple of seconds, and filled within seconds.

We're not building order placing or matching, who may see which feed, billing, or price history and charts.

## Step 1: Get prices from the exchanges to the traders {#one-server}

Traders want each update on their screen moments after the exchange sends it. Start with the simplest design that does that.

> Think first: What's the simplest way to get an exchange's price onto Mia's screen?

Each exchange sends updates in its own format. A collector, one small program per exchange, turns them into ours: stock, quote or trade, price, size. It hands each update to one server.

Every trader's app keeps one open connection to that server. The server pushes each update down every connection as it comes. Each app keeps the stocks its trader watches, and throws the rest away.

Push, rather than wait to be asked. If each app asked every second, a price could be a second old before Mia saw it, far past the tens of milliseconds we were given.

One message in and many copies out is **fan-out**. Here, every update fans out to every trader.

That's fine for a few traders on a quiet day. But each trader watches a small slice of the feed, and is sent all of it.

## Step 2: Send each trader only what they watch {#only-watched}

At the open, the whole feed runs at {{peak_msgs}}, and every app is sent all of it. Mia's own stocks make up {{sub_peak_msgs}} of that.

{{fig:sent-and-used}} draws both to scale. Her share is too thin to see.

{{figure: sent-and-used}}

> Think first: Mia watches a hundred of the stocks. Who should decide which updates reach her?

| Option | Verdict |
|---|---|
| Send everything, and let each app filter | Breaks: each trader is sent the whole burst, and keeps a sliver of it |
| A connection per stock, and Mia opens one for each stock she watches | Works at a cost: a hundred connections per trader, opened and closed as her list changes |
| Filter at the server, from a table of who watches what | Our pick |

When Mia's app connects, it says which stocks she watches. The server keeps a registry: a table from each stock to the connections that watch it. Each update is looked up there, and sent only to that stock's watchers.

{{figure: watch-table}}

This is **publish-subscribe**: the collectors publish each stock's updates, and the server sends them only to that stock's subscribers.

We pay a lookup per update. The registry is a hash table in the server's memory, a structure that finds a stock's entry in one step, so no trip to another machine.

Each update now goes only to the traders who watch it. But there are many of them.

## Step 3: Push tens of millions of updates a second {#many-gateways}

Many traders watch each stock. {{subscribers}} each watch {{instr_per_sub}}, out of {{instruments}}, so each stock has {{subs_per_instr}} on average, and each update in becomes about that many sent.

At the open, the server must send {{peak_deliveries}}. One server sends {{gateway_cap}} at most, and only by packing several updates for one trader into each network write. Bigger packs send more, but each update waits longer for its pack.

> Think first: What comes in at the open, and what goes out? Which one decides how many machines we need?

{{fig:in-out}} puts them side by side. What comes in is the small part. What goes out is many times bigger, and it sets the machine count.

{{figure: in-out}}

So split the sending over many gateways. A gateway is a server that holds some traders' connections, and the registry entries of those traders. We plan each one at {{target_util}} of what it can send, so a sharper burst still fits. That takes {{gateways}}, one of them spare.

Every gateway needs every update, since its traders watch stocks all over the feed. So the collectors write each update to a **log**, such as Kafka: an ordered list of messages that only grows. Each gateway reads it at its own pace, and sends each update to its own traders who watch that stock.

Collectors sending straight to every gateway would each need a connection to every gateway, and a restarted gateway couldn't read back what it missed. With a log, it picks up where it stopped.

But a restarted gateway still drops its traders' connections. They reconnect to live updates, and whatever went out meanwhile never reaches them.

## Step 4: Let a trader spot a missing update {#count-each}

That's how the question's problem happens. Mia's line drops for a moment at the open, and her app reconnects to ACME at 50.10, then 50.15. The trade between them went out while she was away, and nothing tells her.

An open connection never loses or reorders what it carries. Updates go missing around it: when a line breaks, a server restarts or hands over, or we drop some on purpose.

> Think first: Mia's app got 50.10, then 50.15. How could it tell, on its own, that something came between?

The prices can't tell her: any price can follow any other.

| Option | Verdict |
|---|---|
| The time the exchange stamped | Breaks: two ACME trades can carry the same stamp, and clocks differ between exchanges |
| The log's own position, one counter for the whole feed | Breaks: Mia sees jumps all the time, from stocks she doesn't watch |
| The exchanges' own numbers | Breaks: two exchanges' numbers can't be compared, and ACME may trade on both |
| A count per stock, from one machine | Our pick |

Give each stock its own count. A sequencer, one machine between the collectors and the log, gives each ACME update ACME's next number, from any exchange. That number is a **sequence number**, the update's place in its stock's order.

{{figure: acme-arrivals@counted}}

ACME's three updates got 41, 42 and 43. Mia's app keeps the last count it holds for ACME, and expects one more. It got 41, then 43, so 42 is missing, in ACME alone.

A counter for the whole feed might number the same three 1,007, 1,012 and 1,019, with other stocks in between. Then a jump of five or seven is normal, and says nothing, as {{fig:two-counters}} shows.

{{figure: two-counters}}

The order we promise is the order the sequencer gave, not any clock.

A count only covers what the sequencer saw, so nothing may vanish before it. A collector keeps each update until the sequencer confirms it, sends in the exchange's order, and after a break resends from the first unconfirmed one. The sequencer drops any exchange number at or below the last it counted from that exchange.

We give up order across stocks, which nobody asked for. And every update now passes one sequencer and one log, {{peak_msgs}} at the open. Mia can see a hole, but she can't fill it yet.

## Step 5: Take the burst at the open {#split-log}

That one log takes the whole open, {{peak_msgs}}. One part of a log takes {{partition_cap}} at most, and we plan each part for {{partition_usable}}, half its limit, to leave room for a sharper burst.

> Think first: One log can't take the open. How do we split it without breaking ACME's order?

So split the log into partitions, separate pieces of the log, each on its own machines. We need {{partitions}}. The question is which updates go where.

{{figure: split-ways@turns}}

Spread them in turn, and ACME's next two updates land on two partitions. A gateway reads each at its own pace, so it may read the later one first, and two sequencers would each number ACME.

A partition per exchange fails too. One exchange is far bigger than the rest. And ACME on two exchanges would get two owners.

Instead, ACME's name picks its partition: a hash of the name, a number worked out from it, picks one. ACME's name is the **partition key**, the field that decides where an update goes. All of ACME's updates sit in one partition, in order.

{{figure: split-ways@stocks}}

Each partition has one sequencer. It numbers that partition's stocks, and it's the only one that writes to it. A collector sends each sequencer its updates in the exchange's order, as before. A gateway reads each partition in order, so ACME's 42 always reaches it before 43.

The catch: a busy stock stays on one partition. ACME at its busiest sends {{hot_instr_peak}}, on top of its partition's planned share. That makes {{partition_with_hot}}: under the limit, but over the plan, as {{fig:partition-load}} shows.

{{figure: partition-load@acme}}

So each stock we know gets busy gets a partition of its own. Go deeper, at the end, moves a stock that gets busy without warning.

Every gateway still reads every partition, though, since its traders watch stocks all over the log.

## Step 6: Feed every gateway from one read of the log {#feed-gateways}

Since each of the {{gateways}} reads the whole log, {{ingest_bw}} at the open, the log sends {{log_read_bw}}. Its machines also copy each write to each other, which leaves them about {{log_send_cap}} for readers.

> Think first: Every gateway reads the whole log. How much does the log send, and how do we cut it?

{{figure: log-reads@every}}

| Option | Verdict |
|---|---|
| More copies of the log, to share the reading | Works at a cost: each copy stores every update and takes every write, only to serve reads |
| Let the network copy each update to every gateway | Works at a cost: only on a network that copies packets for us, and a copied packet can be lost |
| Relays that each read the log once and copy it on | Our pick |

A relay is a plain copier. It reads every partition once, and sends what it reads to a few gateways, in the same order. Each entry carries its place in the log.

One relay's link sends {{relay_send}}, so it feeds {{relay_fanout}}. The log now sends one copy per relay, not per gateway. With {{relays}}, one of them spare, that's {{relay_read_bw}}, well within what its machines send.

{{figure: log-reads@relays}}

A relay keeps nothing it must not lose. If one fails, its gateways go to another, and ask for what follows the last place each read.

That costs more machines, and one more hop, one more machine each update passes through, well under a millisecond. Each gateway still reads every update, {{peak_msgs}}. Checking one against the registry is cheap, and a gateway reads up to {{gateway_read_cap}}.

Back to Mia. She can see a hole now. She still can't fill it.

## Step 7: Fill the hole {#fill-hole}

Mia's app holds ACME 41 and gets 43. The trade between them is missing, and her screen shows the wrong last trade.

> Think first: Mia's app knows 42 is missing. Where does it get it from?

Not from the exchange. It doesn't know our counts, and thousands of traders would be asking it. Not from her gateway either. It would have to keep every update it sent to every trader, and a restarted gateway has none.

The log has 42, but a log is read by place, not by stock. Finding ACME 42 would mean scanning a partition.

So we add a replay service. It reads the log like a gateway does. It keeps the last {{replay_window_s}} in memory, indexed by stock and count, so it finds ACME 42 in one step.

{{figure: missed-range}}

1. Mia's app gets ACME 43 while it holds 41. It marks ACME as uncertain on her screen.
2. It asks the replay service for ACME 42 to 42.
3. The replay service finds 42 in its index, and sends it.
4. The app puts 42 in place, and clears the mark.

Live updates keep coming while she waits, so ACME's quotes stay current. But 42 could be a trade, or another exchange's quote, so the whole of ACME stays marked until it comes. Asking for a missed stretch by stock and count, and putting it in place, is a **gap fill**.

The replay service holds {{replay_bytes}}, spread over its machines by partition. An older hole can't be filled this way, as {{fig:kept-window}} shows. Step 9 comes back to it.

{{figure: kept-window@inside}}

If no answer comes within a second, the app asks again, waiting longer each time.

One case slips through. A hole shows only when the next update comes, so a lost last update before a quiet spell never shows.

## Step 8: Tell a quiet stock from a lost update {#last-update}

Mia also watches DUNE, a quiet stock. At 11:02 DUNE trades, count 57, then goes quiet for a long while.

Mia's line had died a moment before, and neither end noticed, as happens when a box along the way drops a line silently.

> Think first: DUNE's last trade before a quiet spell is lost. How does Mia ever find out?

Her screen still shows DUNE's trade before, count 56, and nothing moves. A quiet DUNE and a dead line look the same. And even once she reconnects, no DUNE update comes to show the hole.

Mia's app could ask the gateway for DUNE's latest count whenever DUNE goes quiet. That works, at a cost: a quiet stock looks just like a lost update, so every app would keep asking about every quiet stock.

Instead, every second, the gateway sends each trader a **heartbeat**. It's a short message with the latest count of every stock she watches, sent after the updates already on their way.

{{figure: lost-last}}

Now silence means something. If nothing comes for two seconds, not even a heartbeat, Mia's line is dead. Her app marks every stock stale on her screen, and reconnects.

On the new line, the first heartbeat says DUNE 57, while her app holds 56. That's a hole, and her app fills it like any other, seconds after the trade.

The heartbeat names every watched stock, not only those that moved. A heartbeat that named DUNE only at 11:02 might be the very one Mia missed.

The cost is up to {{instr_per_sub}} counts a second per trader, small next to the updates.

Two things still have no answer. Where does a trader start when she opens her app? And what about a hole older than the replay service keeps?

## Step 9: Start from the latest price {#start-price}

Holes are covered once Mia is running. But where does she start? She opens her app at 9:25, before the open. ACME last moved at count 38, a quote at 50.05, and its next update may not come for minutes.

> Think first: Mia opens her app at 9:25. What does she see first, and how does she know the next update follows it?

Waiting for ACME's next update leaves her screen blank, with no count to check the next one against. Replaying the day won't do either: the replay service keeps only {{replay_window_s}}, and she only needs the price now.

So a latest-state store keeps, for each stock, its quote from each exchange and its last trade, with the count they were taken at. It reads the log like a gateway does. One stock's state with its count is a **snapshot**.

{{figure: subscribe}}

1. Mia's app connects, and sends her list of stocks.
2. The gateway adds her to the registry, and holds her live updates for now.
3. It reads ACME's snapshot from the store, taken at count 38.
4. It sends her the snapshot, then releases the held updates above 38.

The order matters. Read the snapshot first and add her after, and an update between the two reaches neither.

The store can lag, though: it may not have read the newest updates yet. Say the snapshot is at 36, and the first held update is 39. Then 37 and 38 are a hole, and the replay service fills it.

A reconnect works the same way: the app checks each snapshot's count against the one it holds, and asks for what's between.

A hole older than the replay service keeps ends at the same store. The replay service fetches the stock's snapshot from it, sends that instead, and tells Mia which counts that stock lost.

{{figure: kept-window@outside}}

So a hole older than {{replay_window_s}} is filled with the latest price, not the updates in between. Mia knows which stocks and counts she missed, so nothing is lost silently.

Everything so far assumes Mia reads as fast as we send. Ravi doesn't.

## Step 10: Keep a slow trader from holding back the rest {#own-queue}

Ravi works at a branch office on a slow line. At the open, it takes half of what we send him. So far, a gateway writes each update to each watcher in turn, and waits for each line before it moves on.

> Think first: Ravi's line takes half of what we send him. What happens to Mia on the same gateway?

{{figure: one-loop@waiting}}

Every update now waits for Ravi's line before it reaches Mia, so everyone gets his speed.

| Option | Verdict |
|---|---|
| Wait for each trader before sending the next update | Breaks: one slow line slows everyone on the gateway |
| One shared queue per gateway | Breaks: Ravi's backlog sits in front of Mia's updates |
| A bounded queue for each connection | Our pick |

Give each connection its own queue on the gateway, with a size limit. The gateway puts each update in the queues of its watchers, and moves on. A writer, a small task for each connection, sends from that queue as fast as the line takes it.

{{figure: one-loop@apart}}

Ravi's queue grows, and Mia's doesn't notice. Heartbeats go through the same queue, so one never gets ahead of an update it counts. Ravi is a **slow consumer**: a reader that takes updates slower than they're sent.

He pays for it. At the open, he's sent {{sub_peak_msgs}}, and his line takes {{slow_drain}}. The rest waits, so his queue grows by {{slow_backlog_bytes}}.

His queue of {{buffer_bytes}} fills in {{slow_fill_s}}, as {{fig:ravi-queue}} shows.

{{figure: ravi-queue}}

Full, it holds {{full_lag_s}} of what his line takes, so his prices are that far behind. A bigger queue only fills later, with older prices.

Ravi no longer hurts anyone. But once his queue is full, it stays full, and each new update has nowhere to go. And a price seconds old can cost him real money.

## Step 11: Catch a slow trader up {#trim-queue}

Ravi's queue is full, and more keeps coming: his line takes {{slow_drain}}, and {{sub_peak_msgs}} come for him.

> Think first: Ravi's queue grows every second. Which updates can he do without, and which can't he?

Dropping whatever doesn't fit loses trades, and Ravi never knows. Cutting him off at once doesn't help either: he reconnects into the same open, and falls behind again.

Remember quotes and trades: a newer quote replaces an older one, and nothing replaces a trade. So once more waits in Ravi's queue than his line takes in a second, the gateway trims it. It keeps the latest quote of each stock on each exchange, and every trade. This is **conflation**.

{{figure: ravi-backlog}}

Ravi's queue holds three ACME updates from one exchange: quote 8,041, trade 8,042, and quote 8,043. The gateway drops the older quote, and keeps the rest.

Now the trade, 8,042, isn't one more than Ravi's last ACME count, 8,040. So each update enters a queue saying which count it follows, the one just before it. When a trim drops an update, the next kept one of that stock takes over what it followed.

So Ravi gets the trade, following 8,040, then the quote, following 8,042. His app checks "follows", not "one more", and sees no hole. An update lost before the queue still shows: the next one follows a count the app doesn't hold.

A trim also drops any heartbeat waiting in the queue, since its counts may name a quote just dropped. A fresh heartbeat goes in behind the kept updates, so Ravi's line never looks dead.

Does trimming keep up? Trades alone come to {{trade_rate}}, well under what Ravi's line takes. So a trim leaves his queue short, and he's never much more than a second behind. Each stock's quote still changes on his screen about {{quote_refresh}}.

{{figure: read-rates}}

A line slower than the trades alone can't be saved by trimming; take one at {{very_slow_drain}}. The gateway cuts it off, with a note saying why. The app reconnects with its last counts, and the missed trades come from the replay service. If it happens again, that trader must watch fewer stocks.

Ravi skips prices in between, never a trade. And every app now checks that an update follows the last count it holds.

Every part so far trusts one sequencer per partition. What happens when the machine numbering DUNE stops?

## Step 12: Replace a sequencer that stops {#new-owner}

At 14:10, DUNE's sequencer writes 58 to the log, then freezes before it tells the collector. A new sequencer takes over DUNE's partition. Then the old one wakes, sure it still owns the partition, and numbers the next trade 59. So does the new one, for a different trade.

> Think first: Two machines both think they own DUNE's partition. How do we make sure only one count 59 ever exists?

{{figure: two-owners@both}}

Who owns a partition is kept in a small coordination store, such as etcd. An owner holds a lease: a claim that runs out unless it's renewed. The frozen sequencer stopped renewing, so its lease ran out after {{lease_s}}.

Checking the lease before each write isn't enough. The old one can freeze between the check and the write.

So the log decides. Each new owner gets the next epoch from the coordination store, a number that only grows, and first writes it to the partition. From then on, the log refuses any write that carries an older one. An epoch used this way is a **fencing token**.

{{figure: two-owners@fenced}}

Next, the new owner needs every stock's last count. A quiet stock's last entry could be hours back in the log, but the latest-state store has it. So the new owner waits until the store has read to the log's end, then loads every stock's last count and each exchange's last number. Now it knows DUNE is at 58.

The collector never got an answer for 58, so it resends that trade. The new owner finds its exchange number already counted, and drops it. The old owner's 59 is refused, so only one 59 exists.

{{figure: two-owners@after}}

One more rule covers a failed log machine. A write counts once most copies of the partition hold it, and relays read only those. So an update can't reach Mia and then vanish.

What Mia sees: DUNE's partition pauses for {{lease_s}}, plus the moment the new owner takes to load its counts. But a stopped partition and a quiet one look alike. So each sequencer writes a tick, a tiny entry that says it's alive, every tenth of a second when it has nothing else to write.

The heartbeat now also says how long since anything, an update or a tick, was written to each partition. After a second of nothing, Mia's app marks that partition's stocks stale until updates return.

That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first follows one trade of ACME, end to end, on a normal day.

{{figure: flow-trade}}

1. An exchange sends a trade of ACME. Its collector turns it into our format, and keeps it until the sequencer confirms.
2. The collector sends it to the sequencer of ACME's partition, picked from ACME's name.
3. The sequencer gives it ACME's next count and its epoch, and writes it to the log.
4. The relays read the partition in order, and copy it to the gateways. The replay service and the latest-state store read it too.
5. Mia's gateway finds her in its registry, and puts the trade in her queue.
6. Her writer sends it, with the count it follows. Her app checks that it holds that count, and shows the trade.

The tens of milliseconds go to five hops: the collector, the sequencer, the log's copies, a relay and a gateway. Waiting for most copies of the log to hold the write is usually the longest.

The second is Mia opening her app.

{{figure: flow-subscribe}}

1. Mia's app connects to a gateway, and sends her list of stocks.
2. The gateway adds her to the registry, and holds her live updates.
3. It reads each stock's snapshot and its count from the latest-state store, and sends them.
4. It releases the held updates above each count.
5. Every second, a heartbeat tells her app each watched stock's latest count.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: sending to many, holes, and the slow trader. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many stocks and traders, quotes against trades, what order, how late |
| 8 | Steps 1 to 3: one server, sending only what's watched, many gateways behind a log |
| 12 | Steps 4 to 6: a count per stock, partitions by stock, relays |
| 10 | Steps 7 to 9: filling a hole, heartbeats, starting from the latest state |
| 7 | Steps 10 and 11: a queue per trader, and trimming quotes |
| 3 | Step 12: a sequencer that stops |

Don't open with arithmetic. Give the sizes, then do each sum where it decides something: what comes in against what goes out, what the log sends the gateways, and a slow trader's queue.

Expect a push on one of these. Each is answered under Go deeper.

- A network fault drops thousands of traders at once. What happens when they return?
- A stock nobody expected gets busy. What do you do?
- Why does each trader get a connection of their own?
- A trader says they need every quote. What changes?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server sending everything to everyone, and let each number or example break it.

1. Too much sent: the server sends each update only to those who watch it.
2. Too much for one server: gateways, fed by a log.
3. A missing update: a count per stock, from one sequencer, so a jump is a hole.
4. Too much for one log: partitions by stock, one sequencer each, and relays to feed the gateways.
5. Filling holes: a replay service, heartbeats for the last update, and a latest-state store to start from.
6. A slow trader: a queue per trader, trimmed to the latest quote and every trade.
7. A sequencer that stops: a lease, and an epoch the log checks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Many traders return at once {#many-return}

A network fault drops {{storm_subs}} at the open, for {{outage_s}}. Each missed about {{gap_bytes}} of updates. When the fault clears, they all reconnect at the same moment. Many clients doing the same thing at once is a **thundering herd**.

Together they want {{storm_bytes}} of replay. At its cap of {{replay_cap}}, the replay service takes {{storm_s}}.

{{figure: storm}}

So each app waits a short random time before it reconnects, which spreads the herd out. Small holes are served first, since a trader with one missing trade is nearly right. Live updates flow meanwhile, so current prices are right within moments.

### A stock that gets busy {#busy-stock}

Step 5 gave each stock we know gets busy a partition of its own. A stock nobody expected can still get busy, and two can land on one partition.

With that partition's share, the load is then {{two_hot_load}}, over its limit.

{{figure: partition-load@two}}

So we move one of them to a spare partition. The old sequencer stops taking its updates, and writes a last entry: this stock moved, after this count.

{{figure: move}}

Only then do the collectors send the stock to the new partition, whose sequencer starts from the next count and each exchange's last number. A gateway holds the stock's new updates until it has read the moved entry, since it reads partitions at its own pace. The replay service reads both, so the count runs on without a jump.

### Why not multicast to every trader? {#multicast}

**Multicast** sends one packet that the network copies to everyone who joined a group. Inside our own data center, it can replace the relays of step 6. A reader of the log sends each update once most copies hold it. The network's switches then copy it to every gateway; a switch is a box that passes packets along.

A multicast packet can be lost, and nobody resends it. A gateway then sees a hole in a stock's count, and fills it from the replay service, as a trader does.

It doesn't reach the traders, whose networks don't carry multicast. And each trader needs their own pace: Ravi's trimmed queue has no place in a shared stream. So each trader keeps one connection, with one queue behind it.

### Other things that fail {#other-failures}

An exchange's update never reaches the collector. The exchange's own numbers skip, so the collector holds what came after, and asks the exchange to resend that stretch.

A collector fails. A spare asks every sequencer for the last number it counted from that exchange, and asks the exchange to resend from the oldest. Each sequencer drops what it has already counted. If the exchange no longer holds that far back, the sequencer writes a note that those stocks lost updates, and traders are told, as in step 9.

A log machine fails. Each partition is copied on three machines, and a write counts once two hold it. One of the others takes over the partition, with nothing counted lost.

A gateway fails. Its traders reconnect to another, and check their counts against the snapshots, as in step 9.

The replay service or the latest-state store fails. Each runs a second copy that reads the log too; until one answers, a hole stays marked. A new replay machine reads the last {{replay_window_s}} of the log. The store saves its table now and then, with its place in the log, so a new copy loads that and reads on.

### A trader who needs every quote {#every-quote}

Some readers, such as a system that records the market, need every quote. They get a mode with no trimming: a bigger queue, and a cut-off when it fills, never a trim. When cut off, they catch up from the replay service at their own pace, apart from the live feed.

### Serving several regions {#regions}

Traders in another region want the same prices, close by. Each stock keeps one count everywhere: its sequencer stays put, and the log is copied to each region. Each region reads its local copy with its own relays and gateways, and its own replay service and latest-state store. If a region is cut off, its heartbeats show its partitions' ticks stopping, and its traders see stale stocks rather than wrong ones.

### Knowing the feed is right {#correct-not-up}

A feed can be up and still wrong. So run a checker that subscribes like any trader, on every gateway. It reports holes, how long each fill took, stale stocks, and how long an update takes from exchange to screen.

It also compares its screen with the latest-state store. A difference means an update was lost with no hole to show it.
