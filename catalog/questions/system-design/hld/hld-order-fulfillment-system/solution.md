## The question {#question}

Ines orders a tent and a stove from Larkfield, a big outdoor shop. She taps once. Behind that tap, someone has to set both items aside, charge her card, pack a box and get it onto a van. Design the back-end that does this for every order.

{{figure: question}}

Any of the four can fail after the others have done their part. If her card is charged and nothing gets packed, who notices? We'll follow her order from the tap to the van, and fix each place it gets stuck.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Does placing an order mean the stock is the shopper's? | No. It means we have the order. We confirm it once the stock is reserved and the card is good. |
| How soon must we confirm? | Within seconds on a normal day. In a sale, within the hour is fine. |
| Who runs the warehouses and the carriers? | The warehouses are ours, a dozen of them, each with its own system. Card payments and carriers are outside companies. |
| May one order ship in two boxes? | Yes, when no warehouse has everything. One box is cheaper, so prefer it. |
| How big is a sale? | A normal day is {{day_orders}}. A sale brings {{sale_rate}} for ten minutes. |
| Until when can a shopper cancel? | Until the box has its **shipping label**, the sticker a carrier sells us that lets a box onto its van. |

So the system must:

- take each order through stock, payment, packing and shipping, once;
- never promise one unit to two orders;
- finish every order, or undo it fully, whatever fails on the way;
- choose the warehouse and the carrier for each order;
- show shoppers and staff where any order is;
- take a sale's orders, and lose none we said we received.

We're not building the product pages, the cart, the buying of new stock, or returns after delivery.

## The numbers that matter {#numbers}

Two limits outside our servers shape this design. One is the card provider. A sale brings {{sale_rate}}, and the provider takes {{pay_rate}} from us. So orders have to wait somewhere, which is step 9.

The other is people. Ten minutes of that sale leave {{sale_orders}}. At full stretch, the packers have room for {{spare_boxes}} a day beyond the normal orders. Step 10 decides who waits.

We assume one box for each order, and that no order in the sale fails. Holds get nearly all the provider's calls, since boxes are packed far more slowly.

{{all-numbers}}

## Step 1: Take one order from the tap to the van {#calls-in-a-row}

Ines has ordered an Alder tent and a Pebble stove. Something has to get them packed and onto a van.

> Think first: What calls does it take to get Ines's tent and stove onto a van, and in what order?

Start with one program, the order service. It saves her order in a database and tells her "we have your order". Then it makes four calls, one after another, as {{fig:calls-in-a-row}} shows.

{{figure: calls-in-a-row}}

The stock service sets both items aside for her. That's called reserving them. The card provider charges 180.00. The warehouse, West, packs a box. Then a carrier sells us the label, and nothing leaves without one.

For now there is one warehouse and one carrier. Stock and card come first, because they are quick and can say no. If West packed first, it might pack a stove already promised to someone else.

Three of these calls take about a second. Packing takes hours, because a person walks to the shelves. So the program has to stay up for hours. And only its memory knows how far Ines's order has got.

## Step 2: Remember where every order is {#save-progress}

The server restarts while West is packing. The stove is reserved and the card is charged, but nothing remembers to buy the label. The box sits at West, and no van is coming.

> Think first: The server restarts while West is packing. What must be written down for another server to carry on?

Two things: what comes next, and when to look again. Put both on the order's own row in the database, as its next step and its due time.

Then let a group of identical programs, the workers, run one small loop. Take an order that is due, make its next call, and save the result and the next step. Together they are the **orchestrator**: one part that knows an order's steps and makes each call in turn.

{{figure: order-row}}

Read {{fig:order-row}} from the top. To claim the order, a worker moves its due time {{claim_s}} on, so no other worker picks it up meanwhile. If that worker dies, the order comes due again, and another carries on.

No worker waits for the packing. West takes the job at once, and the due time becomes when we expect news. When West reports the box packed, the order service saves that and makes the order due now. If no report comes, the order comes due anyway, and a worker asks West.

A claim is one statement in the database:

```sql
-- take one due order, and hold it for a minute
UPDATE orders
SET due = now() + interval '60 seconds', version = version + 1
WHERE id = (SELECT id FROM orders WHERE due <= now()
            ORDER BY due LIMIT 1 FOR UPDATE SKIP LOCKED)
RETURNING *;
```

`FOR UPDATE` keeps the row it finds for this worker alone. `SKIP LOCKED` passes over a row that another worker is claiming.

A worker may only have been slow, not dead, and wake up after its claim has ended. That's what the version is for. It goes up with each change, and a save counts only if the version is still the one that worker read. A late save changes nothing.

| Option | Verdict |
|---|---|
| Start the order again from the first call | Breaks: it reserves everything twice and charges the card twice |
| Each service tells the next one, with no one in charge | Works at a cost: no one place knows where an order is, and each service has to know what comes next |
| One orchestrator, working from the order's row | Our pick |

It costs several small writes for every step. The workers keep nothing of their own, so any of them can take any order.

One gap is left. A worker can die after its call and before its save.

## Step 3: Ask twice without doing it twice {#ask-twice}

A worker charges Ines 180.00 and dies before saving that. A minute later her order comes due, and a second worker charges her again. She has now paid 360.00.

{{figure: charged-twice}}

> Think first: A worker charged Ines's card and died before saving it. The next worker can't tell. How can it safely ask again?

Give every call a name of its own: the order, the step and the try number. This is an **idempotency key**, and most card providers accept one. A service that sees a key again does nothing new, and gives the first answer back.

{{figure: same-key}}

The key is worked out from the row, so any worker sends the same one. In {{fig:same-key}} the second worker asks again, and Ines has paid once.

The same rule covers silence. If a call gets no reply in {{call_s}}, it may have worked or not. So we ask again with the same key, since a new one could charge her twice. The try number goes up only after a clear no, when nothing was done and we want a fresh try.

Two quick fixes don't work.

- Save "charged" before the call. But a worker that dies in between leaves an order we ship and nobody paid for.
- Look first to see if she was charged. But the first call may still be on its way. We look, find nothing, ask again, and both land.

Our own front door needs the rule too. Ines may tap twice, or her phone may resend. So the checkout makes the order's id, and the database allows one row for each id. A repeat gets the first answer: "we have your order".

The carrier is the exception, because many carriers take no key. There we do look first, but later. Every label request carries our order's id. Before the call, the worker saves "buying a label", with a due time several minutes on, past the carrier's own limit for a request.

So if that worker dies, nobody looks until the lost call can no longer land. Then the next worker searches the carrier's labels for that id, and buys one only if there is none.

If a spare turns up anyway, we cancel it, and no box has moved. With a card, the spare would be Ines's money, so we never take that risk there.

The cost is that each service has to remember its keys for longer than we keep asking. A key it forgot would look new.

One order can now ask again safely. Two different orders can still want the same stove.

## Step 4: Sell the last stove once {#last-stove}

West has one stove. Ines's order and Omar's order arrive together. Both read "1 left", and both reserve it, as in {{fig:reads-first}}.

{{figure: reads-first}}

> Think first: West has one stove left. Ines's and Omar's orders reach it together. How does exactly one get it?

The trouble is the gap between reading and writing. So close it: check and change in one statement. The stock service keeps a row for each item at each warehouse, with how many are on hand and how many of those are reserved.

> Know first: a database **locks** a row while a statement changes it. A second statement on that row waits its turn, then sees the new value.

```sql
UPDATE stock
SET reserved = reserved + 1
WHERE item = 'Pebble stove' AND warehouse = 'West'
  AND on_hand - reserved >= 1;
```

This is a **conditional update**: it changes the row only if the check still holds. Ines's statement changes one row, so the stove is hers. Omar's waits for the lock, finds none free, and changes nothing. He is told the stove is sold out, and his card was never touched.

{{figure: one-statement}}

The tent and the stove are taken in one transaction, a group of changes the database makes all together or not at all. The key from step 3 is saved in it too, so a repeated call reserves nothing more. And every order takes its rows in the same sequence. Otherwise two orders could each hold a row the other needs, and both would be stuck.

When West reports that the box has left, on hand and reserved both drop by one. That report carries a key too, so a repeat changes nothing. If we only lowered a count then, every order placed during the hours of packing would still see the stove as free.

The cost is that orders for one item at one warehouse take turns. A turn is a few milliseconds, so only a very popular item notices. Go deeper has that case.

The stove is now set aside for Ines. If her order fails later, somebody has to give it back.

## Step 5: Undo an order that can't finish {#undo}

Suppose Ines's card is declined. Her order stops there. The last stove is still set aside, for nobody, after Omar was told it had gone.

> Think first: Ines's card is declined after the stove was reserved. No transaction covers both. What do we do?

No single database covers all four parties, so we give every step an undo of its own: release for reserve, refund for charge, unpack for pack.

{{figure: steps-and-undos@undo}}

To undo an order, run the undos of the steps already done, newest first. A chain of steps like this, each with its undo, is called a **saga**. For Ines there is one step to undo: we release the tent and the stove, and both are back on sale in seconds.

Her row says "undoing", and its next step is the next undo. The same workers, claims and keys drive it, so a restart doesn't stop an undo either. Once undoing, an order never goes forward again.

First, though, decide whether it has failed at all.

| What came back | What we do |
|---|---|
| No reply, or "busy, try later" | Ask again with the same key, after a wait that grows each time |
| A clear no, such as a declined card | Start the undo |

| Option | Verdict |
|---|---|
| One transaction across all four parties | Breaks: the outside companies don't offer one, and nobody can hold a lock through hours of packing |
| A nightly job that clears up failed orders | Works at a cost: the last stove is off sale until morning |
| An undo for every step, run by the same workers | Our pick |

The cost is that every step is written twice, forwards and back. For a while, others see a stove that looks sold and then isn't. And an undo can fail too. We keep trying it for {{give_up_hours}}, then a person takes over.

Undoing works now, but some undos hurt.

## Step 6: Put the steps that are hard to undo last {#money-last}

Suppose her card is fine, and we charge 180.00. Next morning, the packer finds the stove is cracked, and it was the last one. The undo for a charge is a refund, and Ines waits days for her own money.

> Think first: A refund takes days. How do we change the order of the steps so we rarely need one?

Split the charge in two. First comes the **authorization**: the bank sets 180.00 aside, and no money moves. We'll call that holding the money. Later we take it.

If the order fails in between, we let go of the hold, and there is nothing to refund.

{{figure: card-days@both}}

So hold the money before packing, and take it once the box is packed. Buy the label only after the money is in. If we charged after the van had left, a refused card would cost us the goods.

{{figure: steps-and-undos@money-last}}

{{fig:steps-and-undos}} shows the new order of the steps. The ones that are easy to undo come first. The label is the point of no return, because the box can leave at any moment after it. From there we only go forward. A shopper who changes her mind sends the goods back.

It costs two calls to the provider for each order. A hold also runs out, after about {{hold_days}}. If it has, we ask for a new one before taking the money. If the bank refuses, we unpack the box.

For now, one cracked stove still undoes the whole order. Step 8 does better. First, Larkfield has more than one warehouse.

## Step 7: Choose who packs each order {#choose-warehouse}

West has a tent and the last stove. East is nearer to Ines, and has tents but no stove. Someone has to choose, for every order.

> Think first: West has both items. East is nearer but has no stove. Which warehouse should pack Ines's order, and how do we decide for every order?

Add a planner. For each order it lists the ways to send it: which warehouse packs each box, which carrier takes it, and what that costs. It drops the plans that would arrive too late, and takes the cheapest of the rest. This is **order routing**.

{{figure: plans@first-plan}}

{{fig:plans}} shows Ines's two plans. One box from West, sent by the carrier Swift, costs 9.00. Two boxes, the stove from West and the tent from East, cost 12.00. Both arrive in time, so she gets one box from West, though East is nearer.

| Option | Verdict |
|---|---|
| Always the nearest warehouse | Breaks: East is nearest, and has no stove |
| The nearest warehouse for each item | Works at a cost: two boxes where one would do |
| Cost every plan that arrives in time, take the cheapest | Our pick |

The planner reads stock counts that are a few seconds old. That's safe, because a plan is only a suggestion, and the conditional update from step 4 still decides. If West says no, the planner chooses again without West. So planning comes before reserving.

A plan can hold two boxes, and two warehouses rarely finish at the same moment. So the plan is saved as one row for each box, beside the order's row. The order's row still drives the plan, the reservation and the hold on the money. After that, each box's row has its own next step and due time, and drives its own packing, payment and label.

The box's number also goes into the key of its calls, and onto its label request. Without it, the second box's label would look like a repeat of the first. And each box takes its own share of the money held, once that box is packed.

The cost: now and then an order plans twice. And each is planned alone, so it may use a tent that a later order needed more.

The plan trusts the records, though. The records can be wrong about the shelf.

## Step 8: Carry on when the shelf is empty {#empty-shelf}

The records say West has a tent, reserved for Ines. The packer finds none on the shelf. Maybe it was stolen or put back in the wrong place.

{{figure: record-and-shelf}}

> Think first: The packer finds no tent on West's shelf, though our records say there is one. What should happen to Ines's order?

This is a **short pick**: the shelf holds fewer units than the records say. No update in a database can prevent it. We could undo the whole order, but East has tents, and Ines would lose the last stove as well. So go back only as far as the plan, and only for the tent.

1. West reports the tent missing. The stock service ends that reservation, and stops selling West's tents until someone counts the shelf.
2. Box 1 keeps the stove, and carries on at West.
3. The planner runs again for the tent alone, without West. It adds box 2, from East, with a row of its own.
4. Box 2's first step is to reserve a tent at East. From there it goes on like any other box.

{{figure: plans@second-plan}}

The money stays held throughout. Box 1 takes its 60.00 when it's packed, and box 2 takes 120.00. Go deeper has the case of a provider that won't split a hold.

If no warehouse has a tent, we drop it, tell Ines, and let go of its 120.00. She still gets her stove.

It costs 12.00 to send two boxes, not 9.00, and the tent may come a day later. West's other tents stay off sale until the count.

The order survives an empty shelf. Next come thousands of orders a second.

## Step 9: Take orders faster than we can check cards {#sale-orders}

Larkfield runs a sale. It brings {{sale_rate}}, and the card provider takes {{pay_rate}} from us. Three orders in four have to wait.

> Think first: Orders arrive at {{sale_rate}} and the card provider takes {{pay_rate}}. What do we do with the rest?

Let them wait where they already are, as rows. Taking an order is one insert, so we can say "we have your order" at the sale's full speed. That promise has to survive a dead disk. So each database keeps a standby, a second machine with a full copy, and the standby has the row before we answer.

{{figure: waiting-orders}}

The waiting line grows while the rush lasts, then drains at the provider's speed. Orders are taken oldest first, and the last one is confirmed after about {{sale_wait}}. That's inside the hour we agreed. Letting a burst wait, so a slower part can work steadily, is **load leveling**.

Next, give each step its own group of workers, with its own top speed.

{{figure: step-speeds}}

The money workers share out the provider's limit, and never go past it, however many rows are due. If the provider slows down, only its own step backs up. Reserving goes on, so shoppers hear "sold out" within seconds, for all but the most popular items.

| Option | Verdict |
|---|---|
| Add workers until the orders keep up | Breaks: the provider refuses whatever goes past its limit |
| Turn shoppers away past the limit | Works at a cost: most of the sale's orders are refused, though we could confirm them within the hour |
| A separate queue in front of each step | Works at a cost: an order is then in two places, a row and a message, that can disagree |
| Let orders wait as rows, and work each step at its own speed | Our pick |

One thing does have to grow: the order store. Each order that arrives needs four small writes to be reserved, at {{sale_rate}}. Each one that reaches the card provider needs two more, at {{pay_rate}}. That adds up to {{store_writes}}, and one database takes {{db_writes}}.

{{figure: store-load}}

So we split the orders over {{shards}}, by order id. Two would just do, at {{two_db_writes}} each, but that is nearly full, and four leave headroom. An order's boxes live beside it in the same database, so one transaction can still change both. The checkout's id decides the database too, so a double tap still finds its first row.

The cost lands on the shopper. Her page says "received", not "confirmed", until the money is held. If the card is declined, she hears up to half an hour later.

The orders are all confirmed within the hour. Now every one of them is waiting for a packer.

## Step 10: Give the packers work at their own pace {#packers-pace}

The sale left {{sale_orders}}. The packers have room for {{spare_boxes}} a day beyond the normal orders. That's about {{sale_pack_days}} of packing, and no server makes a packer faster.

> Think first: The sale is over and {{sale_orders}} need packing. We can't add packers by tonight. What can the software decide?

It can decide what is packed first. If the oldest order is packed first, someone who orders a lamp just after the sale waits behind all of it. So every day of packing keeps room for a normal day's {{day_orders}}. Sale boxes get only the places left over, as {{fig:packing-days}} shows.

{{figure: packing-days}}

When a box is confirmed, it takes a place, and that gives it a ship-by date. A normal order ships tomorrow, even just after the sale. A sale box gets the first day with a sale place left. The shopper sees the date before we take any money.

The stock service counts places as it counts stoves: one row for each warehouse and day, and a conditional update, with a key, takes one. The checkout marks which orders came from the sale.

A place needs an undo too, or cancelled boxes would use up tomorrow. If a box is cancelled or moves to another warehouse before it's packed, we give its place back, by the key that took it. A new box, such as Ines's box 2, takes a place at its own warehouse.

Then, don't send West everything at once. We keep the jobs in our own store. A release job sends each warehouse only the next {{release_hours}} of work, earliest date first. When boxes are reported packed, it sends more.

{{figure: next-jobs}}

Several copies of the job run, and one at a time claims a warehouse, as a worker claims an order. If it dies, another may send a box again. The send is keyed by order and box, so West packs it once.

This is **backpressure**: the busy part sets the pace, and the rest waits upstream. West could sort a long list itself. But then every cancel and new plan would have to be called back. While a job waits with us, each is one change to a row.

If normal orders don't fill their places, the next sale boxes go out sooner. The planner now looks at places too, so a buried warehouse gets fewer orders.

Can the money wait that long? The last sale box is packed after about {{sale_pack_days}}, and a card hold lasts {{hold_days}}, so yes. A sale nearly two and a half times as big would outlast its holds.

{{figure: card-days@limit}}

The cost: a warehouse we can't reach has only {{release_hours}} of work in hand, and then its packers stand idle.

More than a million boxes are now waiting, on purpose. Which of them are waiting because something is wrong?

## Step 11: See every order at a glance {#every-order}

Ines asks where her box is. Dev, on the operations team, asks which orders are stuck, out of a million rows spread over several databases.

> Think first: Dev wants every late box at West, out of a million waiting orders. Where should that question go?

These are two different reads. Ines asks about one order. Its id says which database holds it, so her page reads those rows directly, and is always current.

Dev asks across all of them. Asking each service won't do, since often nobody is working on a stuck order. Searching every order database would slow the orders themselves.

So every change to an order also writes a line of history, in the same transaction. A database keeps its own log of changes, in the order they became final. For each database, a feed job reads the new lines from that log and copies them to a search store.

That store is shaped for Dev's questions: by step, by warehouse, by age. A copy like this is a **read model**.

A due time that has passed doesn't show what is stuck. Every claim and every retry moves the due time forward, so an order that fails all day always looks fresh. So the row also keeps "in this step since", which only a new step changes.

{{figure: board}}

For each step, the board shows how many wait, how long the oldest has been there, and that step's limit. In {{fig:board}}, the long line for the money step is healthy, because its limit is the hour we agreed. So are the million boxes waiting for their packing day. The three waiting for a label are the problem.

A second list shows boxes past their ship-by date. Dev gets an alert when the oldest order in a step passes the limit, never because a count is big. When she presses "try again" or "send to a person", the change goes to the order store through the order service. The copy is only for reading.

The board is a few seconds behind, and says so. If a feed job stops, it picks up from its last place in the log, and orders carry on without it. A line copied twice changes nothing, because it carries the row's version.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Ines's order, from the tap to confirmed.

{{figure: flow-confirm}}

The second is her box, from confirmed to the van. The tent and the stove are both where the records say.

{{figure: flow-ship}}

The third is an order that has to be undone. Suppose Ines cancels before the box has its label.

{{figure: flow-undo}}

And here's what each store keeps. The first three tables sit together, in the database the order's id picks. The next three are the stock service's.

{{figure: stores}}

## In the interview {#interview}

Spend your time where an order can break: a lost reply, the last unit, the undo, and the sale. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "placed" promises, who runs what, two boxes, the sale |
| 8 | Steps 1 and 2: four calls, then the row with its next step |
| 12 | Steps 3 to 6: keys, the last stove, undos, and money last |
| 7 | Steps 7 and 8: choosing a warehouse, and the empty shelf |
| 10 | Steps 9 and 10: the sale's orders, then the packers |
| 3 | Step 11: what staff watch |

Expect a push on one of these. Each is answered under Go deeper.

- Why not one transaction for the whole order?
- How do you undo a step that never answered?
- What if the shopper cancels while the label is being bought?
- A carrier goes down for an hour. What happens to packed boxes?
- How do you know stock, money and orders still agree?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one order, and fixed each place it got stuck.

1. A restart: keep the next step and a due time on the order's row.
2. A lost reply: ask again with the same key.
3. Two orders for one stove: check and reserve in one statement.
4. A failure halfway: an undo for each step, newest first.
5. A slow refund: hold the money early, take it late.
6. Several warehouses: the cheapest plan in time, and a row for each box.
7. An empty shelf: plan again for the missing item only.
8. A sale: orders wait as rows, and packing jobs wait with us.
9. A crowd of orders: watch how long the oldest has been in its step.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Could one transaction do it? {#one-transaction}

Partly. If stock and orders shared one database, planning and reserving could be one transaction. That helps only those two steps, and ties every sale order to the stock rows that the rest of the shop reads.

The usual way to cover several stores is a **two-phase commit**. Every party first promises it can finish, holding its locks, and then all finish together. The card provider and the carriers don't offer that. And a lock held through packing would keep the stove's row busy for hours.

Services that react to each other's events, with no orchestrator, suit two or three steps. With more, nobody can point at where an order stands.

A ready-made workflow engine, such as Temporal, can run our loop. The keys and undos are still ours to design.

### Undoing a step that never answered {#settle-first}

A reserve gets no reply, and meanwhile Ines cancels. Is there anything to release? We can't know, so we settle the question first.

For the card, ask again with the same key until there is an answer. If the money turns out to be held, let go of it. If the provider stays silent, a hold we never take ends by itself after about {{hold_days}}.

For stock, the release names the key of the reserve it undoes. If that reserve hasn't arrived, the stock service notes its key as released. When the slow reserve lands, it is turned away.

{{figure: late-reserve}}

Keys don't last forever. Say the provider remembers one for {{key_hours}}. After that, a repeat would count as a new charge. So we stop asking after {{give_up_hours}}, and a person looks the payment up.

A carrier that takes no key is settled by searching, and the wait is what makes that safe. We give up on a call after {{call_s}}, but the carrier may still finish it. A claim of {{claim_s}} would end too soon as well.

That's why the save before the call records when it started, and sets the due time past the carrier's own limit. Then we search by our order's id and the box's number. The nightly check below catches any label that turns up even later.

### A cancel while the box is being packed {#cancel-race}

Ines cancels at the moment a worker is about to buy the label. Both want to change the same row, and only one may win.

So a worker first saves "buying a label" on the box's row, and only then makes the call. The cancel saves "undoing" on the same row. Both saves check the version, so they can't both count.

{{figure: cancel-race}}

In {{fig:cancel-race}} the cancel wins, so no label is bought, and the undo asks West to unpack. Had the label won, Ines would see "too late to cancel, you can return it".

A claim or a retry moves the version too. So a refused cancel reads the row again and tries once more, unless the row says "buying a label".

And a buy can fail. After a clear no, or a search that finds no label, the box goes back to "needs a label" and can be cancelled again. So can a box that waits for a carrier nobody is calling.

Until West answers, her page says "cancelling". If West reports the box packed after we asked it to stop, the order doesn't restart. The report only tells us there is a box to unpack.

An order with two boxes can be cancelled halfway. A box that has its label goes out, the other is undone, and Ines pays for what ships.

### Charging for two boxes {#two-boxes}

Box 1 is packed today and takes 60.00 of the 180.00 held. Box 2 takes 120.00 when East has packed it. Many providers allow several takes from one hold.

Some allow one, and drop the rest. Then box 1 takes its 60.00, and we ask for a new hold of 120.00 straight away, before East packs. If the bank refuses it, we undo box 2 and tell Ines.

A box that can never ship lets go of its share. The order is finished when each of its boxes has either left or been undone. Ines's page shows a line for each box.

### A carrier stops answering {#carrier-down}

Swift goes down in the afternoon. Each label call now waits {{call_s}} and fails, and packed boxes pile up at the door.

So keep a **circuit breaker** for each carrier: a switch that stops calls to a failing service. After a run of failures, nobody calls Swift. Every few minutes one trial call goes through. When one works, calls start again.

{{figure: carrier-switch}}

Meanwhile, most packed boxes can go by Harrow, for a little more. A box that only Swift can take waits, and its shopper gets a new date.

Some failed calls may have sold us a label after all. When Swift is back, we search it for the boxes we moved, and cancel any spares. The boxes that waited go oldest first, at the usual speed, so Swift isn't flooded.

### One item, hundreds of orders a second {#one-item}

Suppose {{popular_share}} of a sale's orders want one cooler. That's {{popular_rate}}. If one warehouse holds it, they all want one row.

A reservation holds that row for about {{row_ms}}, so it takes {{row_rate}}, and the line for the cooler grows. Worse, workers waiting on its lock can't serve anything else.

First, give popular items their own workers, so other orders keep moving. The shop knows which items a sale is about.

Then reserve for many orders at once. One worker takes up to {{batch_orders}} that want the cooler and nothing else, oldest first. In one transaction, it checks each in turn, adds all their units in one change, and saves each order's key. That holds the row for about {{batch_ms}}, so the row now takes {{batch_rate}}.

An order for a cooler and a stove is still reserved by itself, between two batches. It takes both or neither, in the usual sequence of rows. We assume few sale orders are like that.

{{figure: batch-reserve}}

There are {{popular_units}}, so they last about {{popular_sellout}}. Most orders for the cooler come later. So the stock service remembers "sold out" for a few seconds, and answers without touching the row. A release clears that mark.

### When a database fails {#store-fails}

One of the {{shards}} order databases dies in the sale. A quarter of the orders live there. Split over two, it would be half.

Its standby takes over, with every order we said we received, because each save waited for the standby. The old machine is cut off first, so two machines never both accept saves.

But now nothing stands behind the new one. So each database really keeps two standbys, and a save waits for either. The one that is further ahead takes over. With two of the three down, that database takes no saves until one is back.

For half a minute or so, those orders pause. A shopper whose new order belongs there sees "still sending". Her phone resends it with the same id, so it's saved once.

Due times come from the database's own clock, never a worker's. Afterwards, thousands of rows are due together. The number of workers doesn't change, so that's a line and not a flood.

The stock database gets the same standbys. One that lagged behind would forget the last reservations, and sell those units twice. While it switches over, orders still arrive, and wait as rows to be reserved. One database is enough: a sale brings it {{stock_writes}}, against the {{db_writes}} it takes.

### Proving that stock, money and orders agree {#nightly-check}

Keys and undos keep an order right, as long as the code has no bugs and people make no slips. So every night a job compares each party's records with ours.

| What it finds | What happens |
|---|---|
| A reservation or a packing place, and its box is cancelled | The job releases it |
| A reservation, and its box has left | The job records it as shipped, so both counts drop |
| Money held, and no live order | The job lets it go |
| Money taken, and no box shipped or on its way | A person looks, first thing |
| A box shipped, and no money taken | A person looks |
| A label, and no box using it | The job cancels it |

It skips anything that changed in the last hour. The job's fixes use the same calls and keys as any undo. If the count of one kind doubles overnight, look for a bug.
