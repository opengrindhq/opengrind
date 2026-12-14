## The question {#question}

A chain of shops and warehouses needs to know how many units of each product it holds, where they sit, and what's on the way. Stock moves when goods arrive or sell, move between places, come back or get damaged.

Design how each change is recorded, and how a count is read quickly. Say how more stock is ordered when it runs low, and how a mismatch found by counting a shelf is corrected.

{{figure: question}}

We'll follow one company, Fernway, and one product: the Ember kettle at its Dockside shop. Maya sells kettles at the till. Ravi counts the shelves.

Here's one problem to keep in mind. The kettle count says 5. But one kettle broke in the stockroom and nobody recorded it, so the shelf holds 4.

Ravi starts counting and sees 4. While he types it in, Maya sells a kettle, and the shelf holds 3. What should the count say once Ravi sends his 4? Step 11 answers it.

{{figure: ravi-counts@example}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many products and places? | About {{products}}, across {{locations}}. A place stocks about {{stocked_share}} of them. |
| How many stock changes, and how many reads? | About {{movements_per_day}}: sales, arrivals, transfers, returns and damage. Counts are read about {{read_write_ratio}} as often as they change. |
| Can a count go below zero? | No. A change that would take it below zero is refused, or flagged for a person. |
| How fresh must a count be? | Seconds old is fine on a screen. A decision to sell, pick or ship must be exact. |
| Do tills send a change again when they hear nothing back? | Yes. And a till can be offline for a while, then send what it kept. |
| Who counts the stock, and when? | Staff count each shelf about {{counts_per_year}} a year, while the shop keeps trading. |
| How does ordering more work? | When on hand plus what's on the way falls to a set level, we raise one order line. Sending it to the supplier is a service we call. |
| How long is history kept? | {{retention_years}}, for audits. |

So we're building one record of every stock change, and a count on top that reads fast and never goes below zero. A change counts once, even when sent twice, and none is lost when a database fails.

We're not building pricing, picking routes, demand forecasts or supplier contracts. Batches with expiry dates, and holding stock until it's picked, come back as practice variants.

## The numbers that matter {#numbers}

Three numbers shape this design.

Stock changes come to {{movements_per_day}}. The busiest hour runs at {{peak_factor}} the average, so the peak is {{peak_write_qps}}.

One primary database, the machine that takes the writes, commits about {{primary_txn}} of this size. The peak uses {{db_load_share}} of it. So one database holds every change, and the hard part is keeping each count right.

Counts are read {{read_write_ratio}} as often as they change, which makes {{peak_read_qps}} at peak. Reads get a path of their own in step 8.

There are {{stock_rows}}, one per product a place stocks. That's small enough for one database, and for memory.

## Step 1: Keep a count for each product at each place {#one-count}

Fernway needs to know how many Ember kettles Dockside holds. Start with the simplest design that does that.

> Think first: What's the simplest way to know how many kettles Dockside holds?

Keep a table with one row per product per place, and a number. A product as a shop stocks it is a **SKU**, short for stock keeping unit. So each row is one SKU at one place.

```sql
CREATE TABLE stock (
  product TEXT, place TEXT, on_hand INT,
  PRIMARY KEY (product, place)
);

-- Maya sells a kettle at Dockside
UPDATE stock SET on_hand = on_hand - 1
WHERE product = 'ember-kettle' AND place = 'dockside';
```

Tills, the shop's checkouts, and handhelds, the scanners staff carry, send each change to a stock service. That's the one program that writes this table.

An arrival adds to the number. A sale, damage or a transfer out takes from it. Reading a count is reading one row, and {{stock_rows}} fit on one database with room to spare.

Counting every shelf each night wouldn't do: by lunchtime the number is half a day old.

But nothing says why a number is what it is. Ravi counts the kettle shelf and finds 4 where the count says 5.

{{figure: kettle-gap}}

Was a sale lost, or sent twice? Did a kettle break? The table holds only the result, so it can't say.

## Step 2: Say why every count changed {#history}

To explain Ravi's missing kettle, we need every change that led to the result.

> Think first: What must the store keep so a count can be explained a month from now?

Record every change as a movement: a row with the product, the place, the kind of change, the units in or out, when it happened and who sent it. A movement is an arrival, a sale, a return, damage or a transfer.

Rows are only ever added, never edited. An edit would wipe out the trail we're keeping, so a mistake is fixed by a new row that undoes it. A record like this is a **ledger**.

Each movement also gets the next position on its product and place: 1, 2, 3 and on, in the order the database writes them. A position lets a count say exactly which movements it includes. A count is the sum of its movements, so every count can be explained.

{{figure: kettle-history}}

Dockside's kettle shelf was empty before position 38. Then came an arrival of 6, a sale, a return and a sale: 5 in all.

So Ravi's 4 means one kettle left with no row, and we can look for which kind is missing.

A transfer is two movements. When kettles leave the North warehouse for Dockside, a transfer out is written at North. A transfer in is written at Dockside when someone scans them in. Until then they're on the way: units that have left one place and not yet reached the next.

A log file beside the count table wouldn't do, since nothing ties a line to the number it changed. So we drop the count table, and work each count out from the history.

The cost is a row for every change, kept {{retention_years}}. And reading a count now means adding up its rows.

## Step 3: Read a count without adding up its history {#count-row}

Every read now adds up a product's history. That's a lot of rows.

> Think first: Reads far outnumber changes. How do you read a count without adding up its history?

Each count gets {{moves_per_row_day}} on average: {{movements_per_day}} spread over {{stock_rows}}. Over 365 days a year for {{retention_years}}, that's about {{rows_per_sum}} behind each count.

At {{peak_read_qps}}, adding them up on every read comes to {{sum_rows_s}}. {{fig:read-load}} draws that against one row a read.

{{figure: read-load}}

So bring back a count row for each product at each place, beside the history. Change both in one **transaction**: a group of writes the database applies all together, or not at all. A sale takes one from the count, inserts its movement, then commits, which makes both writes final at once.

```sql
BEGIN;
UPDATE stock
SET on_hand = on_hand - 1, last_position = last_position + 1
WHERE product = 'ember-kettle' AND place = 'dockside'
RETURNING last_position;                  -- 42
INSERT INTO movements (product, place, kind, units, position, at)
VALUES ('ember-kettle', 'dockside', 'sale', -1, 42, now());
COMMIT;
```

The count row keeps the position of the last movement it includes, and hands out the next one. The time comes from the database's clock. A read is one row again.

The row keeps on the way too. A transfer out at North raises Dockside's on the way in the same transaction, and the transfer in lowers it. If fewer kettles arrive than left, the shortfall waits for a person.

| Option | Verdict |
|---|---|
| Add up the history on every read | Breaks: {{sum_rows_s}} at peak |
| Save each count once a night, and add up only the rows since | Works at a cost: a busy product still adds up many rows a read, and a job must run every night |
| Write the movement, then change the count in a second step | Breaks: a crash between the two leaves them apart for good |
| Write the movement, and let a worker update the count later | Works at a cost: the count is always behind, and nothing refuses a sale when it's made |
| Change both in one transaction | Our pick |

{{fig:two-writes}} shows the crash that two separate writes can't survive.

{{figure: two-writes}}

We now keep two records of one fact, so every change must go through the stock service, which writes both. And a race is left: two orders for the last kettle.

## Step 4: Never sell a unit that isn't there {#last-unit}

Dockside holds one kettle. Lena and Omar order it online at the same moment. Each order reads the count, sees 1, and writes 0. Two kettles are sold, and one is on the shelf.

> Think first: Two orders for the last kettle arrive at the same moment. How do you make sure only one gets it?

{{figure: last-kettle}}

Make the check and the change one statement: take one from the count only where the count is at least one.

```sql
UPDATE stock
SET on_hand = on_hand - 1, last_position = last_position + 1
WHERE product = 'ember-kettle' AND place = 'dockside'
  AND on_hand >= 1
RETURNING last_position;     -- no row back: sold out
```

The database takes a **row lock** while the statement runs: a hold on that one row, so the next change to it waits its turn. Lena's order gets there first. Omar's waits, then finds 0 and changes nothing. No row comes back, so the service rolls back his transaction, movement and all.

He sees "sold out" before he pays. We'll call this the guarded change. The lock is held until commit, and an order for several products locks its rows by product, so two orders never wait on each other forever.

Letting the count go below zero and fixing it later breaks our rule: Omar would pay for a kettle nobody has.

A till is different. When Maya scans a kettle the count says isn't there, the kettle is in the customer's hand, so the sale is real. The same transaction writes the sale and a "found" movement of one. The count stays at 0, and the shelf is flagged for a count.

For now, an online order takes its unit off the count when it's placed.

Orders for one row now take turns. Next, the shop's network loses a reply.

## Step 5: Count a resent sale once {#resend}

Maya's till never hears back about a sale, so it sends it again. Both reach the service, and the count drops by two for one kettle. This isn't rare: about {{retry_pct}} of movements are sent twice, {{dup_per_day}}.

> Think first: Maya's till sends the same sale twice because a reply was lost. What makes the second one harmless?

{{figure: lost-reply}}

The till makes a key for each movement it sends: its own id, an install number and a counter. The install number goes up each time the till is set up afresh, so a counter that starts over never repeats an old key. A key like this, made by the sender so a repeat can be spotted, is an **idempotency key**.

The till makes it, not the server. The server sees two requests and can't tell they're one sale. Only the sender knows a send is a repeat.

The history keeps the key, with a unique index on it: a rule that refuses a second row with the same key. On any refusal, the service rolls back and looks the key up. If the key is there, the till gets the first result.

That lookup matters on the last kettle. Say Maya's first send took it. Her resend finds the count at 0, so the guarded change refuses it before the insert runs. With the lookup, her till hears "sold", not "sold out".

Looking for a similar sale in the last minute wouldn't do: two real sales a minute apart look the same.

Keys aren't free: the history stores one per movement, and a till must keep its counter across restarts. Next comes a worse failure: the database itself dies just after Maya's sale commits.

## Step 6: Lose no sale when the database fails {#standby}

The database commits Maya's sale and answers her till. Then it dies.

Its replica, a copy of the database on another machine, was a moment behind and never got the sale. The copy takes over. Now the history no longer explains the shelf, and the sale's key is gone too.

> Think first: The primary dies right after Maya's sale commits. What must be true for the sale to survive?

{{figure: failover}}

The copy in {{fig:failover}} is updated after each commit, so failover loses the last moment of sales. A nightly backup would lose a day.

So keep a standby, a replica kept ready to take over, and make each commit wait until it has the change. A commit that waits for a copy on another machine is **synchronous replication**. When the primary fails, the standby already holds every committed movement and its key. Maya's till sends again, and gets the first result.

Run two standbys, and let a commit wait for whichever answers first. That way one slow standby can't hold up writes.

But then only one of them may hold the last commit. So on failover we hear from both, and promote the one furthest ahead. If one is also down, writes wait rather than risk a loss. The old primary is fenced off, cut away from the storage and the network, so it can't take a write if it wakes up.

Writes pause for the seconds a takeover takes. Lena's order spins, then goes through or asks her to try again; tills keep their sales and send them after.

Waiting for a standby adds a few milliseconds to each commit. A count row stays locked about {{lock_ms}} per movement, that wait included, which caps how many movements one row can take.

## Step 7: Survive a promo on one product {#promo}

The kettle goes on promo at the North warehouse, and online orders reach {{hot_rate}}. One count row, locked {{lock_ms}} a movement, takes {{row_limit}}. The promo is {{hot_over_row}} that.

> Think first: One row takes {{row_limit}}. The kettle promo brings {{hot_rate}}. What now?

{{figure: promo-rate}}

That count is a **hot row**: one row that gets more changes than its lock lets through. Adding servers won't help, because every order still waits on the same lock. Dropping the standby wait would shorten the lock, but a failover would lose promo sales again.

| Option | Verdict |
|---|---|
| Add servers | Breaks: every order still waits on one lock |
| Hold the orders and apply them in batches | Works at a cost: a buyer waits for the batch to learn whether a kettle is there |
| Split the count into parts | Our pick |

So split that one count into parts: rows whose sum is the count. We plan each row at half of the {{row_limit}} it takes, to leave room for bursts. At {{hot_rate}}, that needs {{hot_slots}}.

{{figure: kettle-parts}}

A server picks a part at random. If that part is empty, it tries the next before it refuses. An exact read sums the parts. A big order locks several parts, in order.

Each part keeps its own positions, and each movement names its part. As parts run low, a small job evens them out with a pair of movements in one transaction. On the way stays on the first part. Only counts known to be busy are split.

Splitting has a price: an exact read reads every part, and the last few kettles sell a little slower. Reads, meanwhile, still all go to the database.

## Step 8: Serve counts to every screen {#display}

Shop screens, the website and the apps read {{peak_read_qps}} at peak. One database could serve that, but every read would share the primary with the sales. A screen only needs a count seconds old.

> Think first: Reads outnumber changes {{read_write_ratio}}. Which reads can be a little old, and which can't?

Split reads by what they decide. A screen that shows a count reads a **cache**: a fast store in memory that keeps answers ready. It holds one entry per count row or part, fed by every change the database commits; step 9 shows how. A decision to sell, pick or ship reads the database, where step 4's guarded change runs.

{{figure: two-reads}}

The whole cache fits in {{cache_bytes}}: {{stock_rows}} at {{cache_entry_bytes}} each. One cache node, a machine of its own, serves about {{cache_node_qps}}. Run at half that, a single node carries the peak. We run {{cache_nodes}}, so one can fail.

| Option | Verdict |
|---|---|
| Read the database every time | Works at a cost: exact, but screens share the primary with sales |
| Read copies of the database | Works at a cost: as far behind as a cache, at the price of whole databases |
| A cache for screens, the database for decisions | Our pick |

The price is a screen up to {{cache_lag_s}} behind. On the promo count, that's {{stale_units}} that may show as there and already be gone. So a buyer can see "in stock" and hear "sold out" at checkout.

{{figure: behind}}

That's why a shipment never reads the cache.

One question is left: how does each committed change reach the cache, once, and never one that rolled back?

## Step 9: Pass every committed change on {#change-feed}

The service commits Maya's sale, then crashes before it tells the cache. Dockside's screens show 5 kettles until the next sale.

> Think first: The service commits a sale and crashes before it tells anyone. How does the change still get out?

{{figure: lost-change}}

Telling the cache after the commit loses the change in a crash. Telling it first shows sales that then roll back. Instead, write the change into an **outbox** table, in the same transaction as the movement. A change that commits always has its outbox row, and one that rolls back never does.

A relay, a small program of its own, reads that table in order. It sends each change on a feed, such as Kafka, then marks it sent. A feed is a list of messages that only grows, and each reader works through it at its own pace.

The relay may send a change twice, if it crashes before marking it. So each change carries its part, the new count and its position, and the cache keeps it only if that position is newer.

{{figure: late-change}}

Say the cache holds the kettle at position 42, and a resent change for 41 arrives late. 41 is older, so the cache ignores it.

| Option | Verdict |
|---|---|
| Send to the feed, then commit | Breaks: a sale that rolls back shows on every screen |
| Commit, then send to the feed | Breaks: a crash between them loses the change |
| Read the database's own change log | Works at a cost: every reader is tied to that log's format, and a stalled reader makes the primary keep its log |
| An outbox in the same transaction | Our pick |

This adds one row per movement, and a relay to run. Sent rows are deleted after a day, so the table stays small. If the relay stalls, screens show old counts, while sales still decide on the database.

Next, stock runs low. Who orders more, and only once?

## Step 10: Order more when stock runs low, once {#reorder}

Dockside orders kettles from Kiln, its supplier, when stock runs low. That level is the **reorder point**: the stock, counting what's on the way, at which we order more. For the kettle at Dockside it's 3.

Say Dockside holds 4 kettles, with none on the way. Maya's sale takes it to 3, and three more sales come before Kiln answers. A watcher that orders at every low count orders four times.

> Think first: The kettle count falls to the reorder point, and more sales follow before Kiln answers. How many orders go out?

{{figure: low-stock}}

So decide inside the movement. Any movement that lowers on hand checks on hand plus on the way against the point, in its own transaction. That's a sale, damage, a transfer out or an adjustment. At or below the point, the movement inserts an order line, or does nothing if one is already open.

```sql
-- runs only when on hand + on the way is at or below the point;
-- Maya's sale left it at 3
INSERT INTO order_lines (product, place, units, status)
VALUES ('ember-kettle', 'dockside', 12, 'open')
ON CONFLICT DO NOTHING          -- one open line per product and place
RETURNING units;                -- a row back: add 12 to on_the_way
```

A unique index allows one open line per product per place. `ON CONFLICT DO NOTHING` tells the database to skip the insert when that index refuses it. The movement adds the line's units to on the way only if it inserted.

Maya's sale opens a line for 12, so on hand plus on the way becomes 15, and the next three sales open nothing.

The movement also writes the new line to the outbox. A reorder worker reads it from the feed and sends it to the supplier service, keyed by the line's id. If the worker crashes and sends again, Kiln sees the same key and makes no second order.

A nightly job that looks for low counts would be a day late, and would order again the next night if nothing had come.

Kiln's delivery arrives as a movement that names its line. It closes the line, adds what came to on hand, takes the whole line off on the way, and runs the check again. So if Kiln sends 10 of 12 and stock is still low, the check orders more.

If Kiln never delivers, the open line would block every later order. So a line past its due date goes to a person, who cancels it and takes its units off on the way. A shipment that turns up after that is a plain arrival, and we keep the extra stock.

One catch is the split count. A sale on one part reads the other parts without locking them. Two sales on different parts may each miss the other's sale and see one unit too many, so the line can open late. The next movement opens it, and a small job rechecks split counts.

That leaves the problem from the start: Ravi counting while Maya sells.

## Step 11: Correct a count while the shop trades {#shelf-count}

Counting one shelf at a time, all year round, while the shop trades, is a **cycle count**.

Ravi starts on the kettle shelf when the count says 5, at position 41. He sees 4. Then Maya sells one, at position 42, and the count drops to 4. The shelf now holds 3.

> Think first: Ravi counts the shelf while Maya sells a kettle. What do you do with the number he sends?

If Ravi's 4 becomes the count, nothing changes, since the count already says 4. But the shelf holds 3, so Maya's sale has been undone.

{{figure: ravi-counts@overwrite}}

This happens often enough to matter. A count takes about {{count_min}}, and a row gets {{moves_per_row_day}}. So a movement lands in {{overlap_share}} of counts: {{overlap_counts_day}}, against {{mismatches_day}} that find a real gap.

{{figure: count-overlap}}

So compare Ravi's number with the count as it stood when he began. When he starts, the service opens a count session, a record of this one count. It saves the row's count and position in one read: 5, at 41. His handheld later sends only his number.

The gap is his number less the saved count. He found 4 against 5, so the shelf is one short.

A sale landed during his count, and Go deeper shows how that can fake a gap. So the handheld asks Ravi to look once more. The shelf is still one short of the count, so the gap stands.

It's written as an adjustment: a movement of its own, keyed by the session, through the same path as a sale. It lands at 43 and takes the count from 4 to 3, the shelf's real number. Maya's sale stays.

{{figure: ravi-counts@gap}}

A gap past a set size, or one that would take the count below zero, waits for a person to approve it.

{{figure: count-session}}

This holds because a movement takes its position only after it has locked the row. The saved count includes every movement up to 41, and every later one lands after it. A split count saves each part's count and position.

| Option | Verdict |
|---|---|
| Set the count to what Ravi found | Breaks: it undoes every movement made during the count |
| Edit the old movements to match | Breaks: the history stops explaining anything |
| Freeze the shelf while it's counted | Works at a cost: sales and deliveries are turned away during every count |
| Apply the gap against the count saved at the start | Our pick |

Sessions add a row per count, and some counts need a second look. And a kettle ordered online but not yet picked still sits on the shelf. So the handheld tells Ravi to leave ordered kettles out, and a gap upward waits for a person.

Adjustments fix the shelves someone counted. What proves the rest still match their history?

## Step 12: Prove the counts still match the history {#nightly-check}

A bug in one code path could change a count without its movement, and nobody would see it until a shelf count.

> Think first: How do you know every count row still equals the sum of its history?

Adding up all of history every night won't fit. A year alone takes {{replay_year_h}} to replay, more than a night.

So keep a **snapshot**: every count as it stood at one moment, with the position each had reached. Each night an audit job takes the last good snapshot and adds the day's movements. It compares each count row or part at the position it last included. A sale during the audit raises no false alarm, since each row is compared at its own position.

It checks on the way too, against open order lines and transfers not yet scanned in.

{{figure: night-check}}

In {{fig:night-check}}, the kettle's snapshot says 5 at position 41. Two movements today take it to 3 at 43, and its count row agrees.

Take a second product, Dockside's mugs. The snapshot says 10 at position 7, and no mug has moved since. But the mug's count row says 9, so a bug changed it.

The fix runs in one transaction: lock the row, add the history up to its last position, then write. The lock stops a sale from landing between the sum and the write. The history is the truth, so the row goes back to 10, flagged so someone finds the bug.

A snapshot is saved only after an audit passes.

{{figure: replay-time}}

A day of history replays in {{replay_day_s}}, so the check fits easily in a night.

History older than {{online_days}} moves to cheap storage, so the primary keeps about {{ledger_online_bytes}}.

All this costs a snapshot a night and a job to run. Nothing is left open: this is the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The first flow is one sale on a normal day.

{{figure: flow-sale}}

The second is a shortage, then a delivery.

{{figure: flow-reorder}}

The third is a shelf count.

{{figure: flow-count}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

This round is about moments that break a count, not about volume. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: below zero, how fresh, repeats, shelf counts |
| 5 | The numbers: one database holds the volume |
| 10 | Steps 1 to 4: a count, its history, one transaction, the last unit |
| 10 | Steps 5 to 7: repeats, failover, the promo count |
| 10 | Steps 8 to 10: screens, passing changes on, reordering once |
| 5 | Steps 11 and 12: the shelf count and the nightly check |

Don't open with arithmetic. Give the peak against one database, then do each sum where it decides something.

Expect a push past the core: an offline till, a reused key, a cache restart, or outgrowing one database. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one count per product per place, and let one moment at a time break it.

1. A count nobody could explain: a history of movements, and a count kept beside it in one transaction.
2. Two orders for the last kettle: the check and the change in one statement.
3. A resent sale: a key the till makes, refused the second time.
4. A failed database: each commit waits for a standby.
5. A promo on one product: the count split into parts.
6. Screens: a cache, fed from an outbox, kept by position.
7. Low stock: one order line, opened in the movement that crosses the point.
8. A shelf count while the shop sells: the gap against the count saved when counting began.
9. A bug nobody sees: a nightly check against the history.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A till offline for an hour {#offline-till}

A till that loses the network keeps selling. It keeps each sale with its key, in order. When it's back, it sends them all. Each goes through in its own transaction, and a repeat is answered by its key, so each sale lands once.

{{figure: offline-burst}}

A kept sale may find too few kettles left, since online orders took them meanwhile. The kettle left with a customer, so the sale stands, with a "found" movement as in step 4. The till's clock is kept as data; the order is still the database's positions.

### A key sent with a different sale {#key-reuse}

A till that loses its counter may send an old key with a new sale. The lookup in step 5 would answer it as a repeat, and the new sale would be lost.

So the history also keeps a hash of each movement's body: a short fingerprint of its product, place, kind, units and the till's sale time. Two real kettle sales differ by their time. The till keeps that time with the kept sale, so a true resend hashes the same.

A repeat whose hash differs isn't a repeat. It's refused as a conflict and flagged for a person, never answered with the first result.

### A sale recorded after the count began {#late-sale}

A shopper takes a kettle before Ravi reaches the shelf, and pays after he started. Ravi doesn't see it, and the sale lands after his saved position. So it's taken off twice: once in his gap, once as a sale.

Shelves are counted only {{counts_per_year}} a year, so the next count is months away. That's why such a gap gets a second look before it's written.

An offline till is worse, since its earlier sale may reach us after the gap is written. So a gap waits for a recount while a till at that shop is unheard from. And a sale that arrives late, timed before an earlier count, flags the shelf.

Each count row allows one open session at a time. A session still open at the end of a shift expires, so it can't block the row. A split count saves every part's count and position at the start, and the gap uses their sum.

### A cache node restarts, or the feed stalls {#cache-trouble}

A restarted cache node comes back empty, and the spare carries the screens meanwhile.

{{figure: cache-restart}}

The node loads every count and its position from the database, then reads the feed from a little before that moment. Older changes are ignored by position. Misses that reach the database are capped, so an empty cache can't flood the primary.

If the feed stalls, screens show old counts and reorders go out late, but nothing is oversold. Alarm when the oldest unsent change in the outbox passes a few seconds.

### Keeping years of history {#years}

The primary keeps about {{online_days}} of history, {{ledger_online_bytes}}. Older months move to cheap storage, in files by month and place, with the night's snapshot beside them.

A rebuild that reaches back past the primary's months reads cheap storage, so it's slow and planned.

### Holding stock for an order until it is picked {#held-stock}

In the core design, an online order takes its kettle off the count when placed, but the kettle stays on the shelf until it's picked.

Instead, split the count into free and held. An order moves a unit from free to held, with the same guarded change on free. A pick takes it off held and off on hand. A cancelled or unpaid order moves it back to free.

The reorder check uses free plus on the way. A shelf count compares with on hand, held units included, since they're still on the shelf.

### Growing past one database {#outgrow}

The primary at peak runs at {{db_load_share}} of what it commits. When the business grows past that, split the store by place, since a movement touches one place.

{{figure: by-place}}

A transfer between places on two databases can't be one transaction. The sender's database writes the transfer out and, in its outbox, an on-the-way notice with a shared reference. A job retries the notice until the destination records it once, by that reference. The transfer in is written only when someone scans the kettles in.

### What gives way first {#breaks-first}

{{figure: breaks}}

The primary gives way first as the business grows. One promo count gives way first on a busy day. Watch lock waits on the busiest counts, and the age of the oldest unsent change in the outbox.
