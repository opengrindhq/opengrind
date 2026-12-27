## The question {#question}

A shop keeps every order in one large database, and that database is nearly full. A new one is ready. We have to move all the orders across while people keep buying. No order may be lost, saved twice or charged twice.

{{figure: question}}

We'll follow one customer. Asha buys a lamp, order 7001. It's made to order, so it stays open for weeks. It's placed, then paid, and then she changes the delivery address.

Keep one problem in mind: what if the order changes while we are copying it?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What are the two databases? | The old one is one large relational database. The new one spreads its data over many machines. Both can change one customer's rows in a single transaction. |
| May the shop close for the move? | No. A customer may wait a few seconds, once. Nobody should see a closed shop. |
| Do orders change after they're placed? | Yes, a few times each: paid, shipped, cancelled, a new address. |
| Are orders ever deleted? | Rarely, when a customer asks us to erase their data. An erased order must not come back. |
| Can we read the old database's change log? | Yes. |
| Who takes the payments? | An outside payment provider. We send a key with each charge, and it won't charge twice for the same key. |

A **transaction** is a set of changes that all happen, or none do.

So the move has to do four things:

- Every order ends up in the new database once, with its latest state.
- The shop takes orders the whole time, and nobody is charged twice.
- We can show that the two copies match before we rely on the new one.
- Reads and writes move in steps, and each step can be undone.

We're not choosing the new database, or redesigning what an order is. Stock, payments and customer accounts have databases of their own, and stay where they are.

## The numbers that matter {#numbers}

Two numbers decide something here.

The first is the size. The shop has {{data_size}} of orders, and one full copy takes {{copy_hours}}, even at full speed. So we can't close the shop and copy. The copy has to run while orders change.

The second comes when writes switch to the new database. One group of customers waits while its last changes travel. If that takes {{switch_limit}} at the evening peak, about {{held_group}} pile up. The app can hold that many and try again, so we don't need a queue.

{{all-numbers}}

## Step 1: Close the shop and copy everything {#close-the-shop}

Every order must reach the new database once, with its latest state. Forget about staying open for a moment.

> Think first: What's the simplest move you would trust completely?

Stop taking orders. Copy every order across, and keep its id. The new database holds one row for each order id, so copying a row twice still leaves one order. Then compare the two copies, point the shop at the new database, and open the doors.

{{figure: closed-doors}}

This is correct, and it's worth seeing why. Closing the doors gives us four things for free:

1. Nothing changes during the copy, so the copy is complete.
2. The two copies stand still, so comparing them is fair.
3. Only one database takes orders at any time.
4. Until we reopen, we can go back to the old one.

The cost is **downtime**: the time a service is closed to the people who use it. Every later step opens the doors a little more, and has to earn one of these four back.

So how long would the doors be shut?

## Step 2: Copy while the shop stays open {#copy-while-open}

Copying {{data_size}} at full speed takes {{copy_hours}}. Comparing the copies reads it all again. We may not close for even one of those hours.

> Think first: The shop has to stay open. How do we copy this much without slowing it down?

Leave the shop on the old database, and copy behind it. A copy job reads the orders in small batches, by order id. After each batch, it saves the last id it copied. If the job stops, it starts again from there.

{{figure: batches@copied}}

It reads from the **standby**, the spare copy that the old database already keeps in step with itself. The shop doesn't read there, so the copy doesn't slow it down. But the standby has to stay up to date in case it's needed, so the job runs at a quarter of full speed.

| Option | Verdict |
|---|---|
| Read every order in one long query | Breaks: a failure near the end starts it all again |
| Copy at full speed at night, and pause by day | Works at a cost: it competes with every other night job, and someone has to watch it |
| Small batches, all day, at a quarter of full speed | Our pick |

Copying data that already exists, in the background, is a **backfill**. Ours takes {{backfill_days}}, four times as long as at full speed.

And orders change during those days. Each batch is as old as the moment it was read, so the finished copy never matches the old database at any single moment. We have lost the first of our four things.

## Step 3: Send each change to both databases {#write-both}

The copy read order 7001 while it said "placed". Then Asha paid. The old database says "paid". The new one still says "placed", and the copy has moved on, as {{fig:batches}} shows.

{{figure: batches@changed}}

> Think first: Asha pays after her order was copied. How does the new database find out?

The simplest answer is to save every change twice. When the shop saves an order, it writes to the old database, then to the new one. This is a **dual write**.

Start it before the first batch is read. Then every change is either in a batch or sent across. Each write carries the whole order, so it works even if the copy hasn't reached that order yet.

The old database stays in charge. That means its answer counts whenever the two disagree.

Could we skip this, and copy the changed orders again at the end? Each pass leaves a smaller gap, but never none, so the last pass needs the shop closed. And an erased order leaves no row to find.

A dual write has two costs. Every save waits for two databases. And every program that writes orders has to be changed.

It also hides a problem. Two writes to two databases are two separate events. What if only one of them happens?

## Step 4: Take the changes from the old database's log {#follow-the-log}

A server saves "paid" in the old database, and crashes before the second write. Asha has paid. The new database says "placed", and no error is left behind.

{{figure: half-written}}

Trying again doesn't help, because the plan to try again was in the memory of the server that died. Writing to the new database first doesn't help either. Then a crash leaves a payment that the database in charge has never heard of.

It can go wrong without a crash too. Ben cancels order 6990 just as his payment lands. Two servers handle the two changes, and their writes cross.

{{figure: crossed}}

> Think first: The server dies between its two writes. How could the new database still learn that Asha paid?

It could learn from the old database itself. A database writes every change to its own log, in one order, so that it can recover from a crash. So let the shop write once, to the old database only. A copier reads that log, and repeats each change in the new database once its transaction has finished.

{{figure: old-log}}

If a change is in the old database, it's in the log, whoever made it. There is one write, and one order of events. Each entry holds the whole row, so it works even for an order the copy hasn't reached. Reading a database's log to repeat its changes elsewhere is **change data capture**, or CDC.

Each entry has a position, a number that only goes up. The copier starts before the first batch is read, as the dual write did. It saves the last position it has done, so after a restart it reads on from there.

One copier can't be allowed to fall behind, so several workers share the log. We split the customers into {{groups}}. A hash turns the customer's id into a number, and the number picks the group. One worker takes all of a group's changes, so a customer's changes stay in order.

| Option | Verdict |
|---|---|
| One transaction across both databases | Works at a cost: if the new one stops, the shop stops |
| Save the change in a table beside the order, in the same transaction, and send it from there | Works at a cost: if each program has to fill the table itself, one forgotten script leaves a silent gap |
| Read the old database's own log | Our pick |

The cost is a small delay: the new database is always a moment behind, usually well under a second. And if the copier stops, the log must be kept until it returns.

Now the copy job and the copier both write to the same rows, each at its own pace. Which one wins?

## Step 5: Let the newer version win {#newer-wins}

Look at order 7001 again. The copy job reads it as "placed", and is slow to write its batch. Asha pays, and the copier writes "paid". Then the batch lands, and writes "placed" over it.

{{figure: race@late-batch}}

> Think first: A late batch is about to write "placed" over "paid". How can the new database tell which is newer?

Give every row in the new database a version: the log position it reflects. A change from the log brings its own position. The copy job notes the standby's position first, then reads its batch, and stamps every row with that position. So each row holds every change up to its stamp, at least.

The new database takes a write only if its version is higher than the row's. The check and the write are one statement, so nothing can slip between them:

```sql
-- the late batch, read after the job noted position 501
-- EXCLUDED is the row we are trying to write; orders is the row already there
INSERT INTO orders (id, state, version) VALUES (7001, 'placed', 501)
ON CONFLICT (id) DO UPDATE
SET state = EXCLUDED.state, version = EXCLUDED.version
WHERE EXCLUDED.version > orders.version;
```

This is a **conditional write**: it happens only if a check on the row passes.

{{figure: race@versions}}

In {{fig:race}}, "paid" gets there first, as version 502. The batch brings 501, which isn't higher, so it's refused. In the other order, 501 goes in and 502 replaces it. Both ways end at "paid".

The same rule covers a change that is sent twice. It also covers an old worker that wakes up late.

Comparing server clocks would not work, because clocks differ by more than the gap between two changes. Skipping any order that is already there almost works. But the same late batch holds Ben's order 6990, and Ben has since asked us to erase his data. His order is no longer there, so a skip rule would put it back.

So an erased order leaves a small marker with its position, 503. The late batch brings 501, and is refused.

{{figure: erased}}

The cost is one extra number on each row, and markers that we keep until the move is over.

On paper, the two copies now end up the same. But a bug in our own copier wouldn't show up on paper.

## Step 6: Prove that the two copies match {#compare-copies}

We have to show that the copies match before we rely on the new one. Start with four orders.

{{figure: ranges@counts}}

> Think first: Both databases hold the same number of orders. Are we done checking?

No. There are four orders on each side, but order 7003 totals 45 in the old database and 50 in the new one. The copier dropped a discount.

A sample won't do either. If a sample holds one order in a hundred, it misses a single bad one 99 times in 100. So a checker compares every order.

It doesn't have to compare field by field. It turns a range of orders into one short code, a **checksum**, that changes when any field does. Both sides are put in the same form first, since the new database lays out an order a little differently.

{{figure: ranges@checksums}}

Equal checksums mean the range is done. In {{fig:ranges}}, the second half differs. So the checker splits that half again, until it finds order 7003.

But the data is still moving. A difference may only be a change on its way.

So the checker reads the old side, and then notes the log position. It reads the new side once that has passed the same position. By then, everything it saw on the old side has arrived.

The new side may even be a little ahead, so the checker looks at each suspect again. Only a difference that stays is a real one.

{{figure: recheck}}

When it finds one, fix the bug in the copier first. Then copy the damaged orders again, under the same version rule.

A full comparison reads everything again, so it takes about as long as the copy did. After that, the checker keeps running over new and changed orders until the move is over.

The rows match. But the new database hasn't served a single page yet.

## Step 7: Try the new database on real pages {#shadow-reads}

Asha's "My orders" page takes four seconds on the new database. A query there has no **index**, a sorted list that lets a database find rows without reading them all. Every row is right, so comparing rows could never show this.

> Think first: The rows match. How do you find out whether the new database can serve the shop, before customers depend on it?

Ask the new database, and don't use the answer. The shop answers from the old database, as before. In the background, it sends the same read to the new one, and compares the answers and the time they took.

{{figure: shadow}}

This is a **shadow read**. Asha never waits for it, and never sees it. Start with a small share of the reads, and grow to all of them. By then the new database carries the shop's full reads, and no customer depends on it yet.

A test with made-up orders is still worth running first. But it misses the odd queries that real pages send.

The answers can differ for a moment, because the new database is slightly behind. So the shop looks again at each difference, as the checker does.

The cost is that every read is done twice for a while. Background reads have a time limit, and we drop them when the new database is slow. They never hold up a page.

It looks ready. Now somebody has to see a page from it.

## Step 8: Move reads one group at a time {#move-reads}

If we send every read to the new database at once, any mistake we missed reaches every customer in the same minute.

> Think first: Every background read looks good. How do you let real customers read from the new database, and still limit a mistake?

We already have {{groups}} of customers, from step 4. Use them as a dial. Send the reads of one group to the new database, then ten groups, then all.

{{figure: read-dial}}

Giving a change to a few users first is a **canary release**. To go back, turn the dial back. The old database is still in charge, and has every order.

Why groups, and not a random share of the reads? The two copies are a moment apart. With a random share, one page can flip between them on each reload. A customer's group never changes, so all her reads go to one place.

Groups give us one more thing. The new database spreads its data over many machines, and we have it keep each group whole on one of them. A group is {{group_size}}, which one machine holds easily. How far the copier has got for that group is saved beside the orders.

{{figure: group-home}}

So the new database can change a group's orders, and what it knows about the group, in one transaction. Steps 9 and 10 lean on this.

The cost is time. The move takes days longer, and the app looks up the customer's group before each read.

The new database is still a moment behind. Who would notice?

## Step 9: Show Asha her own change {#own-changes}

Asha would. Her group, 42, now reads from the new database. She changes the lamp's delivery address, and the page reloads.

The old database saved her change at position 730. The new one has only reached 728. She sees the old address, and thinks it failed.

> Think first: Asha saves a new address, reloads, and sees the old one. What should the app check before it reads?

When the app saves a change, the old database gives back its log position. The app keeps 730 with Asha's session, the small record that keeps her signed in. Before her next read, it asks the new database how far group 42 has got.

{{figure: own-change}}

If the new database has reached 730, the app reads there. If not, it reads from the old one, which always has her change. Seeing your own latest change is called **read-your-writes**.

| Option | Verdict |
|---|---|
| Wait a second, then read the new database | Breaks: the copier can be further behind than that, just when it's busy |
| Read from the old database for five minutes after any change | Works at a cost: five minutes is a guess, and wrong when the copier is ten minutes behind |
| Remember the position, and check it | Our pick |

One more rule. A read that decides a write, such as "can this order still be cancelled?", always goes to the database in charge.

A slow copier now sends customers with a recent change back to the old database, so it needs room for them. And if Asha opens the shop on a second device, that device has no saved position. It reads the new database, and its page is as old as the copier is behind.

The old database still takes every write. The next step is the one that can lose an order.

## Step 10: Switch writes with one database in charge {#one-in-charge}

The simple way is to flip a setting: "send writes to the new database". But the shop's servers don't all see a new setting at the same moment. One saves Asha's payment in the old database, while another saves her cancellation in the new one.

{{figure: two-truths}}

Now there are two answers, and no rule can say which one Asha meant. Pausing for ten seconds in between doesn't fix it. If the copier is eleven seconds behind, the new database opens without the last orders.

> Think first: App servers learn about the switch at slightly different times. How do you make sure only one database takes Asha's writes?

Let the databases decide, not the servers. Each one holds a small table that says which groups it's in charge of. Every order write checks that table in its own transaction, and is refused if the answer is no. So a server with an old setting can do no harm.

Making the database refuse a writer that acts on old news is called **fencing**.

That rule is for the shop and for any script. The copy job and the copier have to write into the new database before it's in charge, so they get the opposite rule. A database takes copied rows for a group only while it's *not* in charge of that group. The versions from step 5 still decide which copied row wins.

Now switch group 42. A small program, the switch tool, tells the old database to mark the group as closed.

Each order write holds a shared lock on the group's row. Many writes can hold it at once, but the mark needs the row alone. So the mark waits for the writes already under way, and every later write is refused.

The mark is a change like any other. So it goes into the old log, behind the group's last order.

{{figure: handover}}

The copier works through the log in order. When it reaches the mark, the new database already has everything before it. In one transaction, the new database saves its place and takes charge of group 42.

Between those two moments, neither database takes the group's writes. There may be none in charge, but never two. The app holds those writes, and tries them again.

We start only when the copier is less than a second behind, and the checker has no open difference. So a switch normally takes about a second. We allow {{switch_limit}}, and about {{held_group}} wait in that time.

If it isn't done by then, we call it off. "A switch that gets stuck", under Go deeper, says how to do that safely.

Why one group at a time? The new database has never taken a customer's own write. If that goes badly, it hurts one customer in a hundred, and only that group goes back.

One thing has to be ready before the first switch. Both databases will now save new orders, so neither may count its own order ids. The ids come from one place outside them.

Asha pressed Buy just before the switch, and never got an answer. Her phone is about to try again.

## Step 11: Survive a retry across the switch {#same-order-again}

Asha buys a desk. The old database saves it as order 7950, and the reply is lost. Then group 42 switches.

Her phone sends the order again, and this time it reaches the new database. Does she get two desks, and two charges?

> Think first: Asha's first try was saved in the old database, and her retry reaches the new one. How does the new one know it's the same order?

The order id can't tell it. The reply was lost, so the phone never learned that id, and the app gives the retry a new one.

So the phone makes an id of its own. Each press of Buy gets a request id, and a retry sends the same one. The id is saved on the order's row, and a database allows it only once for each customer. An id that makes a repeat harmless is an **idempotency key**.

{{figure: retry}}

It's a column like any other, so the copier carried it over with order 7950, ahead of the mark. The new database took charge only after that. So when the retry arrives, the new database finds request k3, and answers with order 7950.

The charge is guarded the same way. The app sends the order's id to the payment provider as the key. If the charge for order 7950 is sent twice, the provider returns the first one.

And the copier can't cause a repeat. It only writes rows. It never places an order, charges a card or sends an email.

The cost is a request id on every order, with an index for it in both databases.

Group 42 now lives in the new database. What if that turns out to be a mistake?

## Step 12: Keep the way back open {#way-back}

Three days later, the new database starts to slow down each evening. We want to go back. But the old one stopped at the switch. It has none of the group's last three days, not even that Asha's desk was shipped.

{{figure: back@stranded}}

> Think first: Group 42 has been on the new database for three days, and we want to go back. What must already be in place?

The changes must already be there. From the moment a group switches, a second copier, the reverse copier, reads the new database's log and repeats the changes in the old one. This is **reverse replication**.

The old database isn't in charge now, so it accepts these copied rows. It stays a moment behind, and ready.

{{figure: back@copied-back}}

Going back is the same switch in the other direction. Close group 42 in the new database, let the mark travel, and the old one takes charge. Nothing is lost, because the new database is still running to send its last changes.

The group's reads go back too, with the dial from step 8. Slow pages are why we're leaving.

Two details keep the copies straight.

First, each group is copied one way only, away from the database in charge. Once the new database has accepted group 42's mark, the first copier skips that group, and the reverse copier starts from there. After a switch back, the first copier starts again from where the old database took charge. So a change never goes round in circles.

Second, the two databases have two logs, and a position in one means nothing in the other. So a version now has two parts: a switch number, then a position. Each switch of a group adds one to its number, and a higher number always wins. The old database keeps versions for the rows copied back, in a small table of its own.

The checker keeps comparing the whole time. When every group has moved, and a full month-end has gone well, stop the reverse copier. Keep a last backup, and turn the old database off.

That backup needs an end date. A customer may ask us to erase her data after it was made, and the backup still holds it. So keep a list of the erased order ids, and erase them again after any restore.

The cost is two databases for weeks. And until the old one is off, an order can hold only what both can store, so new features have to wait.

Turning the old database off is the one step that can't be undone. So it's a decision, with a date and a name on it.

## The final design {#final}

Here is the system in the middle of the move, with some groups on each side.

{{figure: map}}

Two flows run through it. The first moves group 42.

{{figure: flow-switch}}

The second is an ordinary order after the switch.

{{figure: flow-order}}

And here is the whole move, a row for each stage. Every row but the last has a way back that loses no order.

{{figure: phases}}

## In the interview {#interview}

Spend your time on the changes during the copy and on the write switch. That's where orders get lost. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: may the shop close, do orders change, who takes payments |
| 5 | Steps 1 and 2: the closed move, and the copy behind an open shop |
| 12 | Steps 3 to 5: changes during the copy, the log, and versions |
| 8 | Steps 6 to 9: the checks, and moving reads |
| 15 | Steps 10 to 12: the write switch, retries, and the way back |

Start from the closed shop. It takes a minute, and gives you a list to check the rest against: complete, compared, one in charge, a way back.

Expect a push on one of these. Each is answered under Go deeper.

- A switch gets stuck halfway. What do you do?
- The copier crashes, or the old database dies and its standby takes over.
- What if the new database is gone, and not only slow?
- Which other programs use the old database?
- Why not use the database's own replication?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a closed shop, and opened the doors a little at a time.

1. The copy runs in small batches, behind an open shop.
2. Changes come from the old database's log, so no crash can hide one.
3. Versions decide which write is newer, in whatever order they arrive.
4. A checker compares every order, and looks twice.
5. Reads are tried in the background, then moved group by group.
6. Writes switch when a mark in the log says that everything before it has arrived.
7. Request ids make a retry safe on either side.
8. Changes are copied back, so we can return until the old database is off.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A switch that gets stuck {#stuck-switch}

Group 42 is closed in the old database, and then the copier dies. Customers are waiting. Reopening the old database straight away is unsafe. A copier may come back, deliver the mark, and put the new database in charge too.

So use the switch numbers from step 12, and say this switch is number 1. To call it off, first record number 2 in the new database, on group 42's row. From then on it refuses the mark, which carries number 1. Only then reopen the old database, with number 2.

{{figure: call-off}}

The group's new orders now go into the old log again. So the copier must not skip the group just because it has read the mark. It skips only when the new database accepts the mark. This one is refused, so it goes on copying group 42.

If the new database had already taken charge, the call-off is refused. The switch worked, and we tell the app.

If the new database can't be reached, we can't know which it is. So we don't reopen. We turn the group's reads back to the old database, which holds every order up to the close.

Asha can look at those orders, but a change gets "please try again" until the new database answers. If it never does, see "The new database fails after the switch".

### The copier crashes, hangs or falls behind {#copier-trouble}

A copier that restarts reads on from its saved place. It may repeat its last few changes, and the version rule refuses them.

A worker can also hang. Each one sends a heartbeat, a small "still here" message, every few seconds. When none has come for 30 seconds, another worker takes over its groups. If the first one wakes up later, its writes carry old versions, and are refused too.

A copier that stops for days is worse. The old database must keep its log until the copier has read it, and the log can fill its disk. So we move the log's entries, as they appear, to a store of their own that keeps a week.

Whatever moves them can stop as well, so an alarm rings when it falls behind. If the copier is down for longer than a week, start again with a fresh copy.

The reverse copier needs an alarm too. If it stops, the shop looks fine, but the way back is getting older by the minute. The new database keeps its log until the reverse copier has read it. No other group switches until it has caught up.

The old database can fail in the middle of the move, and its standby takes over. This is a **failover**.

The standby may lack the last few entries. If the copier had already applied those, the new database would hold changes that never happened. The standby would then give the same positions to different changes, and the version rule would refuse them. So the copier applies an entry only once the standby has it.

Those last few orders are lost, even though the shop had confirmed them. That risk was there before the move. To remove it, the old database can wait for the standby before it answers, and then every save is a little slower.

After a failover, check that the standby's log still reaches back to the copier's saved place. If part of it is missing, run the copy job again. The checker then finds any order that was erased in the gap.

### A charge caught by the switch {#charge-in-flight}

A server charges Asha's card, and waits for the payment provider. Group 42 closes while it waits, and the charge goes through.

The server tries to save "paid" in the old database, and is refused. It tries again after the switch, in the new one, which already has order 7950 as "placed". It saves "paid" there.

If that server dies instead, the card is charged and no database knows it. So a job runs every few minutes against the database in charge. It looks for orders that have waited too long for a payment, and asks the provider what happened to each order's key. Providers keep keys for a limited time, often a day, so the job runs well inside that.

### New order numbers while both take orders {#order-numbers}

With some groups on each side, both databases save new orders. If each kept its own counter, both could hand out 7951. Copying one order across would then overwrite the other.

{{figure: two-counters}}

So the ids come from one place, outside both. It hands out numbers in blocks of a thousand, and each server of the shop uses up its own block. A server that restarts drops the rest of its block. That leaves gaps, and gaps are harmless.

Start it well above the old counter, and before the first group switches. That way, it has served every new order for days before it matters.

### Everyone else who uses the old database {#other-programs}

The shop is rarely the only program with a password. There are reports, a warehouse tool, and a script that somebody runs each month. List the old database's own connections for a full month to find them all.

A forgotten writer is the danger. So the in-charge check lives inside the old database, as a rule that runs on every order write. A script that has never heard of the move is refused, like everyone else. Only the copiers get the opposite rule, and they sign in with an account that nothing else uses.

Reports over all customers can read either copy, since both hold every order, a moment behind for some groups. Emails and warehouse messages are sent by the app when it saves an order. A copied row never sends one.

### The new database fails after the switch {#new-dies}

A planned way back loses nothing, because the new database is there to send its last changes. If it's gone, its last moment of changes may never have been copied back.

So the first answer is the new database's own spare copies. Each machine keeps two, in other buildings, and doesn't answer a write until one of them has it.

Going back to the old database without those last changes is a choice for a person, not a script. And "can't be reached" doesn't mean "stopped": some servers may still be saving orders there. So first shut the new database down for certain, or cut the shop and the reverse copier off from it. Only then reopen the old one, with a higher switch number.

Customers can buy again. But whatever the reverse copier hadn't carried yet is missing. The payment provider's list of charges shows which paid orders to repair by hand. It doesn't show a cancellation or a new address, so those are lost unless the new database's disks can be read later.

If the new database comes back, give it the higher number before anyone connects. Then it knows that it's no longer in charge.

### When the checker finds a real difference {#real-difference}

Stop the dial where it is. Then find the cause before you repair anything, because the bug that broke one order is still running.

To repair, copy the damaged orders again with the current log position as their version. A plain overwrite could undo a change that arrived in the meantime.

The checker must not share the copier's code for changing an order's layout. If both make the same mistake, the checksums agree and the order is still wrong. For the same reason, keep a second check that works in another way. Compare each day's number of orders and total sales on the two sides.

### Other ways to move {#other-ways}

**The database's own replication.** When both databases are the same kind, the old one may be able to feed the new one directly. Take that if you can. You still need the checker, the switch and the way back.

**Dual writes with a repair job.** The shop writes twice, and the checker repairs whatever a crash left behind. It's a fair choice when nobody can read the log. Until the repair runs, some orders are wrong.

**A table of changes.** Each write also saves a row in a table beside the order, in the same transaction, and the copier reads that table. A rule inside the database can fill it, so that no script is missed. Every save then does one more write.

**Move each customer on first use.** Copy a customer's orders when she next opens the shop. There's no big copy, but customers who never return still have to be moved at the end.

**One switch for everybody.** It's simpler, and fine for a small shop. One mistake then reaches all of its customers.
