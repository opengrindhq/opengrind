## The question {#question}

Fernhill sells through channels: its web shop, its apps, and marketplace feeds from other shops that pass orders on. Build the back-office service, the part customers never see, that moves each placed order through payment, packing, shipping and delivery. An order takes its steps in order, and never skips one. Staff search orders, and change many at once.

{{figure: question}}

Here's one problem to keep in mind. Rosa orders a rug. She pays, and the warehouse packs it. Then the carrier, the delivery company, says it can't deliver to her address, and it never will, as {{fig:rug}} shows.

{{figure: rug@refused}}

What should Rosa end up with, and in what order do we get her there? The payment service, the warehouse and the carrier aren't ours. We come back to her in Step 6, once we know how to undo a step.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many orders, and from where? | {{orders_per_day}}, from the web shop, the apps and marketplace feeds. A sale peaks at {{peak_factor}}. |
| Do channels send an order more than once? | Yes, after a timeout, for up to {{retry_horizon_days}}. About {{retry_share}} of what reaches us is a repeat. |
| Which steps does an order take? | Placed, paid, packed, shipped, delivered. It may be cancelled until it ships, then refunded if it was paid. No step is skipped, and none goes back. |
| Who takes the money, packs and ships? | Outside services we call. Payment may answer pending: not decided yet. The warehouse and carriers call us back with news, which can repeat or come late. |
| What if a later step fails after the money is taken? | The customer must not be left paying for an order that will never ship. You decide how. |
| What do staff do? | Search by customer, step, channel and date, and edit many orders at once. A big edit is {{bulk_orders}}. |
| How up to date must that be? | Search may be a few seconds behind. One order's own page must be right. |
| How long are orders kept? | {{retention_years}}, ready to open. |

So intake takes each order once, however often a channel sends it. The workflow moves it through its steps in order, whatever arrives when. A step that can never succeed undoes the earlier ones, and staff get search and bulk edits.

At a sale's peak, {{peak_orders_s}} arrive. No resend may make a second order, no customer may be charged twice, and a bulk edit must never slow a customer's order. The storefront, cart, prices and stock are someone else's, and returns, split parcels and regions come later.

## The numbers that matter {#numbers}

Three numbers change what we build. The rest come up where they decide something.

- {{dup_per_day}}: the {{retry_share}} of each day's orders that come again. A resend is an everyday event, so intake must make it land once.
- {{transitions_peak}} at a sale's peak, since every order is written {{events_per_order}} over its life. That's far more than one database takes, so the store, the database that holds our orders, gets split.
- {{online_bytes}}: {{retention_years}} of orders and their history. Size, more than writes, sets how many pieces the store is split into.

## Step 1: Take an order and track its step {#one-table}

Start with the least that takes an order and follows it to delivery.

> Think first: An order arrives from the Fernhill app. What's the least we need to take it and follow it to delivery?

Keep one table, orders, with a row per order and a column for its step. Rosa orders a reading lamp in the Fernhill app. The app sends it to intake, our service that takes orders in. Intake saves a row at placed, and answers with our order id.

```sql
CREATE TABLE orders (
  order_id  text PRIMARY KEY,  -- ours, made by intake
  channel   text,              -- where it came from
  customer  text,
  step      text,              -- placed, paid, packed, ...
  items     jsonb,             -- the lines, as JSON
  address   text
);
```

{{figure: orders-table}}

Packing and shipping take hours or days, and the app can't wait that long. So intake answers at once, and puts a message on a queue, a list of work waiting to be picked up. The workflow reads it: workers, servers that each take one message at a time and do that order's next step.

A worker asks the payment service to charge Rosa. On yes, it sets the step to paid and asks the warehouse to pack. The warehouse calls us back when the lamp is packed. A **callback** is a call an outside service makes back to us when it has news.

```sql
-- the warehouse calls back: the lamp is packed (:id is its order id)
UPDATE orders SET step = 'packed' WHERE order_id = :id;
```

Our callback handler sets the step, then queues a message so a worker asks the carrier to collect. The carrier calls back shipped, then delivered. {{fig:steps-path}} shows the path.

{{figure: steps-path@one-table}}

For one order on a quiet day, this works. But each hand-off between machines can go wrong in an ordinary way: an answer is lost, a server dies, a report comes late. The first to bite is the app, waiting for our answer.

## Step 2: Accept a resent order once {#resend}

Every channel gives each order an id of its own. The Fernhill app calls Rosa's lamp order Wren.

Intake saves Wren, but its answer is lost on the way. The app times out, and sends Wren again. Intake saves a second order, and Rosa is charged for two lamps, as {{fig:three-sends}} shows. It isn't rare: {{dup_per_day}} reach us.

{{figure: three-sends@twice}}

> Think first: The app sends Wren twice, a few milliseconds apart, to two intake servers. What decides that only one order is made?

Comparing contents won't do, since Rosa may really buy two lamps a minute apart. Only the channel knows which sends are one order, and its id tells us. The last option below uses a transaction: a group of writes the store saves all together, or not at all.

| Option | Verdict |
|---|---|
| Look for an order with this channel and id, and insert one if none is found | Breaks: two copies that arrive together both find nothing, and both insert |
| Keep the channel ids in a fast store of their own, and check it first | Works at a cost: two stores that can disagree, the key saved and the order lost |
| The channel's id, unique, written in the same transaction as the order | Our pick |

{{fig:two-servers}} shows the first option failing. A read then a write is two steps, and the other copy fits between them.

{{figure: two-servers}}

So the store itself must refuse the second copy. We add a table called submission keys. It holds one row per channel and channel's id, and that pair is its primary key. Used this way, the channel's id is an **idempotency key**: an id sent with a request, so the same request sent twice is done once.

```sql
CREATE TABLE submission_keys (
  channel     text,
  channel_id  text,         -- 'Wren'
  order_id    text,
  body_hash   text,         -- a fingerprint of the order
  created_at  timestamptz,  -- by the store's clock
  PRIMARY KEY (channel, channel_id)
);
```

Intake writes the key row and the order in one transaction. The second copy waits on the key until the first is saved, then fails to insert it. Intake reads the order the key points to, and answers with the same order id.

{{figure: three-sends@once}}

The key row also keeps a fingerprint: a hash of the order's contents. A hash turns any text into a short number, the same every time. If the app sent Wren a third time with two lamps, the fingerprints would differ, and intake refuses it as a conflict.

A channel retries for up to {{retry_horizon_days}}. We keep each key {{key_ttl_days}}, then a nightly job deletes it, as {{fig:key-memory}} shows.

{{figure: key-memory}}

We pay with a key table holding a row per order, and an insert that fails on every repeat. A resend after {{key_ttl_days}} makes a new order, so a channel that retries longer must tell us.

Wren is in once. Now news about it starts arriving, from three services, in any order.

## Step 3: Keep the step right when news is late {#late-news}

Wren is at paid. Four reports arrive, in this order: the warehouse's packed, the carrier's shipped, the carrier's shipped again, and a second copy of packed, delayed on the way.

> Think first: Wren is shipped, and a late packed report arrives. What should it be able to change?

So far, each callback sets the step. Follow Wren in {{fig:late-reports}}: the late packed sets it back from shipped to packed, and the carrier is asked to collect a second time.

{{figure: late-reports@free}}

Trusting the newest time won't work, since the warehouse and the carrier keep separate clocks. Keeping only the reports, and replaying them for every read, works at a cost: each read walks the whole history.

Instead, write down which step may follow which. Placed to paid, paid to packed, packed to shipped, shipped to delivered. Cancelled may follow placed, paid or packed, never once the parcel has left. That list is a **state machine**: the steps a thing can be at, and which step may follow which.

{{figure: steps-path@moves}}

A callback no longer sets the step. It asks the store for one move, from the step before to the step reported, and the row changes only if the order is still at the step before. The check and the write are one SQL statement, so nothing fits between them.

```sql
-- the warehouse reports packed
UPDATE orders SET step = 'packed'
WHERE order_id = :id AND step = 'paid';
-- one row changed: the move happened
-- no row: read the order to see why
```

{{fig:guarded-move}} shows what each outcome means.

{{figure: guarded-move}}

- One changed row: the move happened, and we answer ok.
- No row, and the order is already past that step: a repeat, or late. We answer ok anyway, so the sender stops retrying.
- No row, and the report is ahead of the order, such as shipped before packed: we answer not yet, and the sender tries again later.

Each move also writes a history row in the same transaction: the order, the new step, and when, by the store's clock.

Now replay the four. Packed needs Wren at paid, and moves it. Shipped needs packed, and moves it on. Shipped again needs packed, but Wren is at shipped, so nothing changes, and the late packed changes nothing either.

{{figure: late-reports@guarded}}

Wren ends at shipped, and the carrier is asked once. The price is a list of moves that must be right. And a sender told not yet may give up, which Step 7 catches.

The store now decides every move. But the workflow still learns of a move from a message sent after saving, and a server can die between the two.

## Step 4: Tell the workflow about every change {#outbox}

Intake saves Wren, and dies before putting its message on the queue. Wren sits at placed for ever: nobody asks for the money, and nothing ships. The callback handler has the same gap.

{{figure: lost-change@crash}}

> Think first: Intake saves Wren and dies before sending its message. How do we make sure the workflow always hears of a change?

Retrying the send doesn't help, because the server that would retry is the one that died. Sending first and saving after is worse: Rosa could be charged for an order never saved.

| Option | Verdict |
|---|---|
| Save, then send | Breaks: a crash in between leaves a saved order nobody hears about |
| One transaction across the database and the queue | Works at a cost: few queues can take part in one, and a slow queue holds up every write |
| Save the message with the change, and send it after | Our pick |

The message goes into the store instead, as a row in an outbox table, in the same transaction as the change. Intake and the callback handler both do this, and neither sends anything itself. This is a **transactional outbox**: a table where a change's message is saved with the change, and sent after.

{{figure: lost-change@outbox}}

A relay, a small process beside the store, reads unsent outbox rows. It puts each on a log of order changes, such as Kafka, and only then marks the row sent.

A log is a list of messages that only grows, and each reader works through it at its own pace. It replaces the queue, which hands a message to one reader and forgets it. A log keeps it, so more than one reader can follow every change.

The log is split by order id into slices, so one worker reads all of one order's changes in order. Each change also raises a version number on the order's row, which the outbox row carries, so a reader can tell newer from older.

{{figure: relay}}

The cost shows in {{fig:relay}}. The relay can put a row on the log, then die before marking it sent, and send it again when it comes back. And while the relay is down, changes wait: Rosa sees placed for longer, then everything catches up.

A repeat is harmless to the store, since it moves nothing. But the worker that reads it again also calls the carrier again, and the carrier isn't ours.

## Step 5: Charge once when a call repeats {#call-once}

Payment shows the same gap. A worker reads Wren's placed change and asks the payment service to charge Rosa. Payment says yes. Then the worker dies before moving Wren to paid, so the change comes again, and the next worker charges her a second time.

{{figure: double-charge@twice}}

> Think first: A worker charges Rosa and dies before writing it down. The message comes again. How does the next worker not charge her twice?

Writing "charged" before the call doesn't help: the worker can die in between, and nobody charges her. Nor can the log hand over each message exactly once, because a sender that dies after sending can't know whether the send landed.

So messages come with **at-least-once delivery**: every message arrives, and some arrive more than once. Every call to an outside service must therefore be safe to repeat.

Each call carries a key: the order id and the action, such as Wren's id with charge. The payment service, the warehouse and the carrier must each accept that key, and act on it only once. A repeat starts nothing new. It gets that request's answer as it stands now: pending until decided, then yes or no.

{{figure: double-charge@once}}

It's intake's idea again, on the other side of the call. The action is in the key because a refund needs a key of its own. Reusing the charge's key, payment would hand back the charge's answer and refund nothing.

Payment may also answer pending. If the worker waited, every order behind Wren in its slice of the log would wait too.

Instead it saves a next try time on Wren's row, say ten seconds on, and moves to its next message. A timer job runs every few seconds, finds orders whose time has come, and writes a try-again row to each one's outbox. The next worker asks payment again by the same key.

{{figure: pending}}

In return, each outside service must accept a key, or at least keep a reference we send, so we can look it up before calling again. And a pending payment waits a few seconds more for the timer.

A repeat is now harmless. But some failures aren't blips, and no retry will fix them.

## Step 6: Give the money back when a step fails {#undo}

Back to the problem from the start. Rosa's rug is paid for and packed, and the carrier can never deliver to her address. Orders like hers are common: {{reversals_day}} need an earlier step undone.

> Think first: Rosa's rug is paid for and packed, and the carrier can't deliver it. What should she end up with, and in what order do we get there?

Rosa should end with her money back, and the rug back on a shelf.

| Option | Verdict |
|---|---|
| Charge, pack and ship in one transaction, undone together if any part fails | Breaks: the services aren't ours, take hours, and can't take part in our transaction |
| Retry the failed step until it works | Breaks: an address the carrier can't reach never works, and Rosa stays charged |
| Cancel first, then undo each step done, last first | Our pick |

Every step gets an undo: unpack for packed, refund for paid. A failure that may clear, such as a timeout, is retried with a growing wait, through the next try time, up to a limit. A no that won't clear means the order will never ship.

Then the worker moves the order from packed to cancelled, by the same guarded update. The decision is saved before anything is undone, so no forward move can follow it. Refunding first would let a crash leave the order moving on, with the money gone.

{{figure: steps-path@exits}}

Next it undoes the steps, last first. The warehouse unpacks, keyed with the order id and unpack, then payment refunds, keyed with refund. When the money is back, the order moves from cancelled to refunded.

{{figure: undo-chain}}

A chain of steps, each with an undo that runs if a later step can never succeed, is a **saga**.

One race is left: a request still out at the cancel. If the charge had answered pending, a refund now finds nothing, and the charge may land later. So the undo first settles it: payment is asked to void the charge by its key, or the undo waits for the final answer.

Only then is what went through refunded. An unreported pack is settled the same way before any unpack. And a success that arrives after the cancel starts its own undo.

The race runs the other way as well: an old message or a due next try may ask for a charge after the cancel. So a worker records each request in the history before calling, in a transaction that checks the order is still at the step it expects. No row, no call.

The cost: every step needs an undo, written and tested. A failing undo is retried with a growing wait, then parked for a person with its history. Rosa sees cancelled, then refunded, as {{fig:rug}} shows.

{{figure: rug@undone}}

A no is handled. Silence isn't.

## Step 7: Notice an order that hears nothing {#stuck}

Wren is shipped. The carrier delivers it, but its delivered callback is lost. Nothing failed on our side, so nothing retries, and Wren says shipped for ever.

> Think first: The carrier delivered Wren, and its callback was lost. How does Wren ever reach delivered?

The carrier won't call again, since it thinks it told us. Asking about every open order, all the time, works at a cost: millions of calls about orders that are fine.

The history says when each order entered its step, by the store's clock. So the timer job, which already wakes orders whose next try is due, also looks for orders that have sat at a step longer than usual. Shipped usually becomes delivered within a week, so after a week Wren is due a check.

Every few minutes, the job finds orders past their step's limit, whoever was to move them. That catches a lost callback, a sender that gave up on not yet, and a refund that never came. For each, it asks the service in charge, here the carrier.

{{figure: stuck-job}}

The carrier says delivered, and that answer goes through the same guarded update as a callback. If the real callback comes too, only one of them moves Wren. Checking our records against an outside service's like this is **reconciliation**.

If the parcel is still on its way, the job saves a next check time, say a day on. A slow parcel is then asked about daily, not every few minutes.

The catch: an order can sit at a step until the job's next run, and outside services get a steady trickle of questions.

Every part so far runs on one database. A sale brings far more writes than one can take.

## Step 8: Split the store for a sale {#shard}

A sale brings {{peak_orders_s}}, and each order is written {{events_per_order}} over its life.

So at peak the store takes {{transitions_peak}}.

One database takes at most {{shard_writes}}. We plan to run it at half that, {{plan_per_shard}}, so a burst has room.

> Think first: We get {{transitions_peak}} at peak, and one database takes {{plan_per_shard}}. We split the store. By what?

{{figure: write-load@gap}}

No database of the size we assume closes that gap. So we split the store into shards, each a database of its own holding part of the orders. This is **sharding**. Each order keeps its key row, history and outbox rows on its shard, so one transaction still covers them.

The hard part is which shard. Intake picks it before it knows whether a send is a repeat, yet both copies of Wren must meet on one key row.

| Option | Verdict |
|---|---|
| Shard by a new order id that intake makes | Breaks: two copies of Wren get two new ids, land on two shards, and both insert |
| Shard by date | Breaks: every write of the day lands on today's shard |
| Hash the channel and its id to a fixed set of buckets, and carry the bucket in our order id | Our pick |

{{figure: two-shards@new-id}}

So intake hashes the channel and the channel's id to one of {{buckets}}, a count that never changes. A small bucket map, a table of which shard holds each bucket, routes every order, and intake puts the bucket into the order id it makes.

Both copies of Wren land in one bucket and meet on one key row, as {{fig:two-shards}} shows. A callback finds the shard from the bucket in the order id. Adding a shard means moving whole buckets to it, so a resend still meets its first copy.

{{figure: two-shards@channel-id}}

Hashing straight to a shard number, the remainder after dividing by the shard count, would break that: add a shard, and most ids land somewhere new. Hashing by customer would make copies meet too, but a marketplace order may arrive without our customer id.

The writes need {{shards_needed}}, counting one more as room to grow. The bytes need more.

Keeping {{retention_years}} of orders and history takes {{online_bytes}}.

One shard should hold at most {{shard_bytes}}.

So the bytes need {{storage_shards}}, again with one to grow into. Size sets the count, as {{fig:shard-count}} shows.

At peak, each shard then takes only {{peak_per_shard}}.

{{figure: shard-count}}

{{figure: write-load@shards}}

Each shard keeps a replica: a copy on another machine that takes over if the shard's machine dies. Every write reaches the replica before the shard answers, a few milliseconds more. A replica copied later would lose the last writes when it took over, and a lost paid is money.

The cost: a search across all orders touches every shard. Tomas, on Fernhill's support team, wants every order at packed from yesterday, and those sit on every shard.

## Step 9: Let staff search every order {#search}

Tomas searches by customer, step, channel and date. Staff run about {{search_qps}} in all.

> Think first: Tomas wants every order at packed from yesterday, and they sit on every shard. Where does his search read?

Each shard could answer its part. That needs a database index on every shard for each filter, a sorted list that finds rows by one column, and each one slows the shard's writes.

| Option | Verdict |
|---|---|
| Send each search to every shard, and merge the answers | Works at a cost: {{search_qps}} is light, but each filter's database index slows every shard's writes, and each search waits for the slowest shard |
| A search index fed from the log of changes | Our pick |

Our pick is a **search index**: a separate copy of each order, shaped so searches by any field are fast, such as Elasticsearch. An index builder reads the same log of changes the workflow reads, and updates the copy.

A change can reach the builder twice, or after a newer one. So the builder keeps a change only if its version is higher than the one it holds, and an old shipped never overwrites delivered.

The copy runs a few seconds behind the store, as {{fig:search-lag}} shows. A search may show Wren at packed a moment after it ships. One order's page reads the store by its id, so Tomas checks it before he promises Rosa anything.

{{figure: search-lag}}

Search costs one more store to run, and a builder that falls behind makes search staler, though never the order page.

Now Tomas wants to change {{bulk_orders}} of them at once, in a sale.

## Step 10: Edit tens of thousands of orders at once {#bulk-edit}

A marketplace feed sent us {{bulk_orders}} with a wrong price, and Fernhill cancels them all. The sale is still running on the same shards.

> Think first: Tomas cancels {{bulk_orders}} in the middle of a sale. What do you protect, and how?

| Option | Verdict |
|---|---|
| One transaction for every order | Breaks: it holds locks across every shard, and one failure undoes the lot |
| Write straight to the store, skipping the workflow | Breaks: a shipped order gets cancelled, and no refund runs |
| Batches, as fast as the shards take them | Works at a cost: done in {{bulk_full_s}}, but every shard is at its limit while customers buy |
| Batches under a share of capacity | Our pick |

A bulk edit job takes the order ids from the search index, and shows Tomas the count to confirm before it writes.

It edits in small batches, each order through the same guarded update as a single cancel. So the job can do nothing a single edit may not, and an order that shipped since the index was read is skipped and listed.

An order at packed may already be in the carrier's van, its shipped report not yet here. So where a collect was asked, the job first asks the carrier to call it off, and cancels only once the carrier confirms. If the parcel has gone, the order moves to shipped instead, and joins Tomas's list.

{{figure: bulk-batches}}

The job uses at most {{bulk_share}} of the shards' planned capacity: {{bulk_budget}} across them. It slows further when live writes rise. Holding a job below a set pace like this is **throttling**.

Each cancel writes {{writes_per_edit}}: the order's row, a history row and an outbox row. So the edit takes {{bulk_s}}.

Full speed would take {{bulk_full_s}}, with the shard at its limit, as {{fig:bulk-load}} shows.

{{figure: bulk-load}}

Either way the store is done in seconds, and the refunds are the real limit. Each cancel starts its undos, so that's {{bulk_cancels_s}}, each asking for a refund. Payment takes {{refund_rate}} from us, far above a normal sale's peak, as {{fig:refund-pace}} shows.

{{figure: refund-pace}}

Every change still goes on the log of changes, but the relay now also copies each cancel to an undo log. Undo workers read it, and from now on they do every undo. Bulk cancels get a lane of their own, paced at {{bulk_refund_rate}}, and their refunds take {{bulk_undo_s}}.

Single cancels, like Rosa's rug, get a separate lane and the rest of payment's limit, so they never queue behind the bulk ones. Payment limits charges apart from refunds, so a customer's charge never waits either.

The last refund lands well after the last cancel. A cancelled order can't move back, so a wrong filter must be caught at the count. The job records each finished batch, so a restart carries on.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Rosa's lamp, placed.

{{figure: flow-place}}

1. The Fernhill app sends Wren to intake, with Rosa's lamp and address.
2. Intake hashes the channel, here the app, and Wren to a bucket, and makes an order id that carries it.
3. In one transaction, it writes the order at placed, the key row for Wren, a history row and an outbox row.
4. It answers the app with the order id. A resend of Wren would get the same id back.
5. The relay puts the outbox row on the log of changes, then marks it sent.
6. The index builder copies the new order into the search index.

The second is the lamp, paid and packed.

{{figure: flow-move}}

1. A worker reads Wren's placed change from the log.
2. It asks the payment service to charge Rosa, with the order id and charge as the key.
3. On yes, it moves Wren from placed to paid by a guarded update, with a history row and an outbox row.
4. A worker reads the paid change, and asks the warehouse to pack, with the order id and pack as the key.
5. The warehouse calls back packed. The guarded update moves Wren from paid to packed.
6. A repeat of that callback finds Wren already packed, changes nothing, and is answered ok.

The third is Rosa's rug, undone.

{{figure: flow-undo}}

1. The carrier says it can't deliver the rug to Rosa's address.
2. The worker moves the rug's order from packed to cancelled by a guarded update, with an outbox row.
3. The relay puts the cancel on the log of changes, and copies it to the undo log. An undo worker reads it.
4. It asks the warehouse to unpack, with the order id and unpack as the key.
5. It asks payment to refund Rosa, with the order id and refund as the key.
6. The reply is lost, so it asks again by the same key, and gets that refund's answer.
7. It moves the order from cancelled to refunded.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Expect pushes on a resent order, a late report, and undoing a paid order. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: channels, the steps, who calls back, what staff do |
| 5 | Steps 1 and 2: one table, and a resent order landing once |
| 15 | Steps 3 to 5: allowed moves, the outbox, keyed calls |
| 10 | Steps 6 and 7: undoing a paid order, and orders that go quiet |
| 10 | Steps 8 to 10: shards, search, bulk edits |

Don't open with arithmetic. Do each sum where it decides something: writes, bytes and refunds.

The usual follow-ups, such as reused ids, a crash mid-refund or a forgetful payment service, are answered under Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each everyday failure break it. Each fix lives somewhere on the final map.

1. A lost answer: the channel's id as a key, saved with the order.
2. Late news: allowed moves, each a guarded update.
3. A crash between saving and telling: an outbox, sent by a relay.
4. A repeated call: a key of order id and action on every call.
5. A step that can never succeed: cancel, settle what's still out, then undo last first.
6. Silence: a timer job that finds quiet orders and asks.
7. A sale's writes and bytes: shards by bucket, the bucket in the order id.
8. Staff: a search index fed from the log, and throttled bulk edits with paced refunds.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A channel that reuses its ids {#id-reuse}

Some marketplaces start their order ids again every few days. We keep keys {{key_ttl_days}}, so a reused id can arrive while the first one's key is still kept.

{{figure: id-reuse}}

A reused Wren with a different body fails the fingerprint, and is refused as a conflict. One with the same body, say another single lamp, matches, gets the old order id back, and is lost. Once the key is gone, a reused Wren makes a new order, which is right.

For such a channel, the key must include the channel's own date. Keys are small: all of them together come to {{key_store}}, spread over the shards.

### A crash halfway through an undo {#undo-crash}

The worker asks payment for Rosa's refund, then dies before hearing back. The cancel is still unread in the log, so the next worker gets it.

{{figure: undo-crash}}

It reads the history, where each request was written before its call: refund asked, no answer. It asks again by the same key, payment does the refund once, and Rosa is refunded once, not twice or never.

An undo that keeps failing goes to a **dead-letter queue**: a place where work that keeps failing is parked for a person. Support fixes the cause, and sends it back to the undo log.

Some shops avoid most refunds. They hold the money at order time and take it only at shipping, so a cancel just releases the hold.

### Two writers on one order {#two-writers}

Tomas edits Rosa's address while a worker moves the lamp from paid to packed. Editing the address doesn't change the step, so the guarded update doesn't protect it.

Each change raises the row's version. So every write reads the version, and updates only if it hasn't changed:

```sql
UPDATE orders SET address = :new, version = version + 1
WHERE order_id = :id AND version = :read;
```

No row means someone changed the order in between, so the writer reads again and retries. This is **optimistic locking**: an update that only goes through if the row's version is still the one read.

Once the lamp is packed its label is printed, and once a collect is asked the carrier has the address. From then on, the warehouse or carrier must accept the change, or the edit is refused.

### Stopping a bulk edit with the wrong filter {#wrong-filter}

The count is the first guard. If Tomas sees {{bulk_orders}} where he expected a few hundred, he stops before anything is written.

Once it runs, the job checks for a stop between batches. Orders already cancelled stay cancelled, and the job's record lets support contact those customers. So the count matters more than the stop button.

### What breaks first as load grows {#what-breaks}

{{figure: breaks}}

First to fill is the shard with the most bytes. We add a shard and move buckets to it one at a time: each is copied, then its writes pause briefly while the map changes.

The log gets more slices than workers from the start, since one worker reads each slice. A slow outside service shows as next tries piling up, so we slow our calls to stay under its limit.

If a shard's machine dies, its replica takes over within seconds, and channels resend safely meanwhile. If the replica is down too, that shard's writes stall, since each waits for its copy. We'd rather stall than lose a paid.

### An outside service that forgets keys {#forgotten-keys}

A payment service may keep keys for only a day. A retry after a long outage could then be charged as new, and the service can't look up a key it forgot.

The fix: every call also carries our order id and action as the payment's reference, which payment keeps on its record. After a long gap, a worker looks that reference up at payment first, and calls only if nothing is found. Where a service can't search, a person checks first.

### Moving finished orders out of the live shards {#archive}

Most of the {{online_bytes}} are orders long delivered. They're read rarely, and never change once the time to return them has passed.

A nightly job can move them to cheaper storage, leaving a short pointer behind, so the live shards need far fewer machines.

### Returns, split shipments and regions {#variants}

A return is a second path of steps: asked, collected, received, refunded, with its own undos and the same guarded moves. A delivery that fails after shipped can't be cancelled, so it becomes a return, then a refund.

A split shipment gives each parcel its own steps, and the order is delivered when every parcel is.

For several regions, each order is owned by the region it was placed in. Its bucket and its shard live there, and other regions read a copy.
