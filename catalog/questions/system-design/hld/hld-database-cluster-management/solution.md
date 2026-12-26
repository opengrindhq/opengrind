## The question {#question}

A cloud provider rents out databases. We build its control plane: the programs that create those databases, repair them, upgrade them and make them bigger. Customers run their shops and banks on them. So a healthy database must never go offline without warning.

{{figure: question}}

We'll follow one customer. Nila runs an online shop, and rents a database from us called Orders. It runs on three servers, A, B and C. A is the primary: the one server that takes the writes. The three together are called a cluster.

Here's one problem to keep in mind. On Tuesday at 02:14, A goes silent, as in {{fig:silent-server}}. Is A dead, or only cut off from us? And is it safe to put B in its place? Step 4 answers it.

{{figure: silent-server@silence}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many clusters, and how big? | {{clusters}}, each with three servers in three zones of one region. A large one holds {{orders_size}}. |
| May a crash lose a write that was already confirmed? | No, not when one server or one zone is lost. |
| Can we move a disk to another server? | No. The disks sit inside the servers, for speed. A dead machine takes its disk with it. |
| How long may writes stop when a primary dies? | Under a minute, at any hour, with nobody woken up. |
| And for planned work? | A pause of a few seconds, in a weekly hour the customer picks, with a week's notice. |
| If our control plane is down, what must still work? | Every database, including replacing a dead primary. Creating and upgrading can wait. |

> Know first: a **zone** is a data centre with its own power and network. A region has a few of them, close together. One zone can go dark while the others run.

So we're building five things:

- Create a cluster, and finish even if we crash halfway.
- Replace a dead primary, with never two taking writes, and always with a way back when more is lost.
- Upgrade or resize a cluster, with one short, announced pause.
- Roll an upgrade out to every cluster, pause it, and turn it back.
- Keep the databases running when parts of our control plane fail.

We're not building the database itself, copies in a second region, or billing.

## The numbers that matter {#numbers}

- We run {{servers}}. Nobody can watch them all, so a program must compare each one with what it should be.
- About {{failures_a_day}} die on a normal day. A dead server is an ordinary event, so replacing one has to be automatic.
- A new server takes about {{copy_hours}} to fill with a large customer's data. So a cluster has to be safe on two servers for that long, and a job must outlive the program that started it.

{{all-numbers}}

## Step 1: Create a cluster on request {#one-script}

Nila asks for a database for her shop. It must survive one machine dying.

> Think first: Nila wants a database that survives one machine dying. What's the least we have to set up?

One server with a nightly backup isn't enough: when it dies, the day's orders are gone. So she gets three servers, one in each zone. A is the primary. B and C are **replicas**: servers that copy each change from A, a moment later.

The simplest thing that works is an API with a script behind it. {{fig:create-steps}} shows what the script does.

{{figure: create-steps}}

Nila gets one address, and never the names of the servers. A proxy answers there: a small program that passes her queries on to the primary. A proxy can die too, so one runs in each zone, and the address leads to all three.

Could all three servers take writes? Then two of them could change the same order at the same moment, and nobody could say which change stands. One primary keeps one order of events.

If A dies now, her orders are safe on B and C. But nothing can be saved until one of them takes over. Step 3 gets there.

First, a smaller problem. The script takes minutes, in one process on our side. What if that process dies halfway?

## Step 2: Finish a job that stopped halfway {#half-done}

The script makes A and B, and then its machine restarts. Run it again, and it makes a second A and B.

> Think first: The script died after making A and B. How do we finish the job without making them twice?

Write down what Nila wants before doing anything. The API only saves this row in the store, a small database of our own, and answers "on its way":

```json
{"cluster": "orders", "servers": ["orders-a", "orders-b", "orders-c"],
 "size": "medium", "version": "16.3", "hour": "Sunday 03:00"}
```

A controller does the work. It's a program that runs in a loop. It reads the row, looks at what's really there, does the next missing thing, and looks again. This is **reconciliation**.

Each server runs an agent, a small program of ours. It reports how the server is doing, and does what the row asks of it.

{{figure: wanted-there}}

In {{fig:wanted-there}}, C is missing, so the controller asks the cloud for it. If the reply is lost, it asks again on its next turn. The name orders-c is fixed, and the cloud makes one server per name. So the second request finds the server that the first one made.

Saving a line after each step would work too. But each kind of job would need its own way to carry on, and none would notice a server that dies later.

The controller keeps no memory of the job. If it dies, a new one looks at the row and at the servers, and carries on. The cost is a loop that looks at every cluster again and again, and every action must be safe to do twice.

Now A dies. The loop sees two servers where it wants three, and makes a new, empty one. That's no help tonight: Orders has nobody to take its writes.

## Step 3: Replace a primary that died {#goes-silent}

About {{failures_a_day}} die on a normal day, and about a third of those are primaries. On Tuesday at 02:14 it's A, and Nila's shop can't save an order.

> Think first: It's 02:14 and A has died. How do we notice, and what do we do for Nila's shop?

Waking an engineer is too slow, and it would happen most days. Loading a backup on a new server takes {{copy_hours}}. But B and C already have the data. So make one of them the primary.

The agents tell us when. Each one reports every {{report_s}}. A short, regular "I'm alive" like this is a **heartbeat**.

After {{silence_s}} with nothing from A, the controller makes B the primary, tells C to copy from B, and points the proxies at B. Nila's address stays the same.

{{figure: silence-clock}}

A shorter wait means a quicker switch when A is dead, and more needless ones when a report is only lost.

But the controller never saw A die. It only stopped hearing from it.

## Step 4: Never run two primaries {#two-primaries}

Suppose A isn't dead. Only the link between A and our controller broke. Some proxies haven't heard of the change, so A still takes orders. B now takes orders too.

{{figure: silent-server@two-lists}}

In {{fig:silent-server}}, each saves its own order 121. One is a lamp and the other is a coat, and the two lists can't be put back together. That's worse than being down.

> Think first: A is silent, but it may only be cut off from us. How can B start with no risk that A is still taking orders?

Waiting longer doesn't help: A can be cut off for an hour and still take orders. Nor can we tell A to stop.

So let the three servers decide, and make being primary run out. A may take writes only while it holds a **lease**: a promise that lasts {{lease_s}} and must be renewed. It takes two of the three to give it, and A counts as one.

If A can reach neither B nor C, it can't renew. So it stops taking writes by itself, even though it's healthy. B and C wait a second longer than the lease before they promise it to anyone else, or take it themselves. So A has stopped before B starts.

{{figure: two-clocks}}

{{fig:two-clocks}} shows why that's safe. A counts from when it asked, and B from when it heard, which is later. So A's time is up first. The extra second is for clocks that don't run at quite the same speed.

What if B and C both want to lead? Each new primary gets the next number: A had 1, so the next is 2. To become number 2, a server needs two of the three votes.

Each server votes once per number, and saves its vote on disk before it answers. So there's never a second number 2.

If B and C each vote for themselves, neither wins. They try again with the next number, after a short, random wait.

A restart must not break a promise either. A server that restarts has forgotten when A's lease ends. So it waits a full lease and the extra second before it votes.

The proxies ask the agents who leads, and believe the highest number.

Could one shared store hold every lease? It works at a cost: when that store is down, all {{clusters}} stop taking writes. Three servers that decide for themselves need nobody else.

So our controller is out of it. It can lose touch with A, and nothing happens to Orders.

A primary can also be sick without being silent: its disk hangs, while its agent runs on. So the agent renews only while a small test write goes through. If the disk hangs, the lease runs out, and B takes over.

The cost: when a primary dies, writes stop for up to about {{failover_s}}. That's the lease, the extra second, the vote and the proxies hearing of it. We choose a short stop over two lists of orders.

B or C can win now. But they don't hold the same orders.

## Step 5: Keep every confirmed order {#which-copy}

A told two buyers "saved" for orders 119 and 120, and then it died. B has both orders. C is a moment behind, and stops at 118. If C becomes primary, two paid orders are gone.

{{figure: order-lists@lists}}

> Think first: B has every order up to 120 and C only up to 118. How do we make sure no confirmed order is lost, whoever wins?

The controller can't pick. Its reports are seconds old, so the server that looks ahead may not be.

Two rules do it, and they lock together.

1. **To confirm:** A says "saved" only when one other server has the order on its disk too. That's two of three.
2. **To win:** a server needs two of the three votes, as in step 4. And now a server votes only for one whose list is at least as good as its own.

With only three servers, any two groups of two share one. So whoever asks for votes, one of the two servers it needs has the last confirmed order, and won't vote for a list without it. A group big enough to overlap like this is a **quorum**.

Which list is better? Each order carries the number of the primary that took it. The list whose last order has the higher number is better, and if those are equal, the longer one. Tonight every order is from primary number 1, so the longer list wins.

{{figure: order-lists@vote}}

In {{fig:order-lists}}, C moves first. It only asks if it could win, which uses up no number and no vote, and B says no, because it has more. Then B asks, and gets C's vote. B is primary number 2.

And order 121? Only A had it, and A never confirmed it. The shop got no answer, so it can't know whether the order was saved. It sends it again with the same order id, and the database keeps one row per id.

If A was only stalled and wakes up, its next order needs B or C. Both refuse a primary whose number is lower than 2.

Waiting for both replicas would lose nothing either, but one slow or restarting replica would stop every write.

The cost: every write waits for a trip to another zone, about {{zone_trip}}. And with two servers gone, the last one can't confirm anything. Orders is close to that. It runs on B and C, and one more crash stops its writes.

## Step 6: Get back to three servers {#two-left}

Orders needs a third server. But a new one starts empty, and takes about {{copy_hours}} to fill.

> Think first: Orders is down to B and C. How do we bring in D without making things worse while it fills up?

The loop from step 2 asks B and C first. If they still hear A, only our own link to A is broken, and there's nothing to repair. Then it waits {{repair_wait}}. A machine that only restarted is back by then, with its data still on its disk.

After that, the controller makes D in A's zone. B is busy with the shop, so D loads from object storage instead, a cheap store for big files. A replica saves a backup there every night, and each change too, seconds after it's made. D takes only the last few changes from B.

{{figure: new-server@copying}}

D doesn't get a vote yet. With A still on the list, that would make four voters, and three of them must save each order. A is dead, so every write would wait for D. And D can't save a new order before it has the older ones, so writes would stop for hours.

Until it has caught up, D is a **learner**: it gets every change but has no vote, and no write waits for it.

Then D gets a vote, and after that, A loses its own.

{{figure: new-server@joined}}

What if B dies too, before D is ready? C alone can't confirm a write. {{fig:last-server}} shows three ways back, in the order to try them.

{{figure: last-server}}

1. **Wait.** If A or B restarts, its disk still holds its orders. Two servers can vote again, and nothing is lost.
2. **Start C alone.** If A and B are both gone for good, a person makes sure they stay off, and tells C to carry on by itself. C may lack the last orders.
3. **Rebuild.** If C is gone too, make a new cluster from the backup and the saved changes. Only the last seconds are missing.

The cost is storage: a backup every night, and every change since.

That was a crash. An upgrade makes us take down servers that are fine.

## Step 7: Upgrade and resize, one server at a time {#healthy-change}

Version 16.4 is out, and every server must restart to run it. Orders is healthy, on B, C and D. Restart all three together, and we cause the outage ourselves.

> Think first: All three servers must restart on the new version, and the shop is open. In what order, and what do you wait for?

Two servers are enough to take writes, so change one, wait until it's back and has caught up, then change the next. The controller writes in the row whose turn it is, and only that server's agent restarts its database.

Being back isn't enough. C still lacks the orders it missed, and with D down no write is confirmed until C has them.

{{figure: upgrade-walk}}

The replicas go first, C and then D. The primary, B, goes last. If B went first, its job would move to a server that must restart later, and the shop would pause twice.

B's turn starts with a **switchover**: a planned change of primary.

{{figure: planned-switch}}

This takes about {{switch_s}}, against {{failover_s}} for a crash, because no lease has to run out. If C can't win, B asks for the votes itself, with the next number, and the upgrade stops there.

It all happens on Sunday at 03:00, the hour Nila picked, and she was told a week before.

A resize is the same walk with new servers. Say Nila wants bigger ones for a sale. E, F and G fill up together, since a learner holds up no write. Then they swap in one at a time.

She asked for this one, so it runs at a time she picks, with no week's notice. Filling takes about {{copy_hours}}, so she should ask the day before the sale, not that morning.

{{figure: bigger-servers}}

The cost: while one server restarts, a crash of another stops writes until the first is back, a few minutes later. Our promise of under a minute holds only when the other two servers are healthy. A switchover cancels any long-running transaction. And a resize pays for three extra servers while they fill.

Each job checks that Orders is healthy before it starts. But Orders has more than one job.

## Step 8: Stop two jobs hitting one cluster {#two-jobs}

It's Sunday, 03:00. The upgrade sees three healthy servers, and restarts C. In the same second, the hardware team's job sees three healthy servers, and switches off the machine under D to change a part. B is alone, so it loses its lease, and Orders has no primary.

{{figure: same-second}}

> Think first: The upgrade and the hardware team both see a healthy cluster, and each takes one server. How do you stop that?

Checking again just before acting doesn't help: both can check in the same second.

Give each cluster a **disruption budget**: how many of its servers may be down on purpose at once. Ours is one. It's a slot in the Orders row, and a planned job must take the slot before it takes a server away.

```sql
-- one step: only one job can win
UPDATE clusters SET slot = 'upgrade'
WHERE name = 'orders' AND slot IS NULL;
```

{{figure: one-slot}}

Before each server it takes, the job also waits until all three are healthy and caught up. A job that takes a machine away for good, such as a resize, fills the new server first. It takes the slot only for the swap.

The slot is given back when all three servers are healthy again, never after a time limit. Say a lock ran out after ten minutes, and C took eleven to come back. The next job would take D down beside it. If the program running the job dies, the slot says which job it was, and the loop finishes it.

A repair never waits for the slot. It takes nothing away: it adds a server. Suppose C is restarting for the upgrade when B, the primary, dies for good.

1. Writes stop until C is back, a few minutes later. Then C and D choose a primary.
2. The upgrade keeps the slot, and waits for three healthy servers.
3. The loop makes a new server without asking for the slot. It fills up and joins.
4. The upgrade goes on, and then frees the slot.

If the repair had to wait for the slot, neither could ever finish.

The cost: planned jobs wait in line, and a stuck one holds up the rest.

One cluster is safe now. The same upgrade still has to reach {{clusters}}.

## Step 9: Upgrade the whole fleet in waves {#whole-fleet}

Version 16.4 has a fault that nobody saw in testing. It slows down 1 cluster in 100, badly. Upgrade all {{clusters}} this Sunday, and it hits {{fault_clusters}} at once.

> Think first: The new version may have a fault we haven't seen. How do we bring it to {{clusters}}, and what does "pause" do to a cluster that's halfway?

Go in waves. A rollout planner changes the wanted version in the rows, a group at a time, and the loop does the rest. The first group is the **canary**, a small one that gets the change before everyone else.

{{figure: fleet-waves}}

Each wave lasts a week, so that every customer's weekly hour comes round once. The canary is {{wave_one}}, our own among them. The next wave is {{wave_two}}, picked from every size and setting. Then come {{wave_three}}, and then the rest.

The planner compares each upgraded cluster with its own week before. We call it bad if its servers fail to start, or if its writes take twice as long for an hour while clusters not yet upgraded show no change.

In the first two waves, one bad cluster is enough: the rollout pauses by itself, and a person looks before it goes on. In the larger waves a few will look bad by chance. There it pauses when bad ones are twice as common among upgraded clusters as among the others.

Are two small waves enough? A fault that hits 1 cluster in 100 stays out of the first wave {{miss_one}} of the time. It stays out of both about {{miss_both}} of the time.

That assumes the waves look like the rest of the fleet, and that a bad cluster shows its slowdown within its week. A rarer fault can still slip through, so the pause stays ready to the end.

And if the pause comes while C is down? Stopping dead would leave Orders on two servers for days. So on a pause, the rollout takes no new slot, and the server in hand is brought back first.

{{figure: stopped-halfway}}

Orders then waits with three healthy servers on two versions, which must be able to work together. To turn back, the planner writes the old version in the rows, and the same walk runs again.

The cost is time: four weeks, with two versions running all that while. An urgent security fix gets shorter waves and shorter notice, at more risk.

All of this is done by one controller, on one machine.

## Step 10: Keep going when a controller dies {#controller-dies}

The controller's machine dies. Orders runs on. But nothing in the fleet is created, repaired or upgraded until somebody notices.

> Think first: One controller does everything, and its machine just died. How do we keep going, and what happens to the databases meanwhile?

Run three of everything we own, one in each zone. Of three controllers, one leads and does all the work. It holds a lease in the store, and when it goes silent, another takes over. This is **leader election**.

The new leader needs no handover. It reads the rows, looks at the servers, and carries on, as in step 2. The store that holds the rows is three copies too, and saves each change on two of them, by the rule Orders uses.

One leader has time enough for {{clusters}}, since most of them need nothing on most days. What if all three controllers are down, or two copies of the store?

{{figure: without-us}}

The databases don't notice. They grant their own leases, and the proxies ask the agents, not us. A customer who asks for a new cluster is told to try again later.

But the leader that went silent may not be dead. It may only be slow.

## Step 11: Refuse an old plan {#old-plan}

It's still Sunday. Controller 1 sees that Orders' upgrade is done, and is about to write "slot free". Then it stalls.

Controller 2 takes the lead, frees the slot, and gives it to the hardware team's job, which takes D down. Now Controller 1 wakes, and frees a slot that's in use. The next job could take a second server.

> Think first: The leading controller stalls, another takes over, and then the first wakes up with an old plan. What stops it doing harm?

Suppose it checks first that it still leads. It can stall between the check and the write. So the store has to refuse.

Give each row a version that goes up with every change, taking the slot included. A write says which version it was based on. If the row has moved on, the store refuses the write. This is a **conditional write**.

```sql
-- Controller 1 read version 40, before it stalled
UPDATE clusters SET slot = NULL, row_version = 41
WHERE name = 'orders' AND row_version = 40;
-- no row changed: somebody was here first, so read it again
```

{{figure: late-plan}}

In {{fig:late-plan}}, the row is at version 42 when Controller 1 wakes, so nothing changes.

That protects the row. But a controller also acts on the world, and a late call to the cloud has no version to check. So the leader writes each action in the row before it does it. That makes a late action harmless:

- **A restart.** An agent restarts its server only when the row says it's its turn. It ignores a row older than the last one it saw.
- **A new server.** No name is used twice. A late request finds the server that's there, or at worst makes an empty one that no cluster lists.
- **A delete.** The row marks a server first. A mark is never taken back, so a late delete removes only what was going anyway.
- **A change of voters.** The request carries the row version, and the three servers refuse an older one.

The cost is a write to the store before every action. That's cheap, since a row changes a few times a week.

So one controller can go, or one copy of the store. What if a third of everything goes at once?

## Step 12: Stay calm when a zone goes dark {#dark-zone}

One zone loses power, and {{servers_dark}} go silent. After the {{repair_wait}} of step 6, our loop wants to replace every one of them. We keep {{spare_servers}} spare.

{{figure: spares}}

> Think first: A whole zone goes dark, and a third of our servers fall silent at once. What should the control plane do?

Look at what has already happened without us. About {{primaries_dark}} lost their primary. Each one whose other two servers were healthy chose a new primary by itself, within about {{failover_s}}.

{{figure: three-zones}}

A few clusters were already short of a server, in the middle of a repair or an upgrade. Those have one left, so they stop taking writes until their second server or the zone is back.

For the rest, the two other zones hold two servers of every cluster, two copies of the store, and two controllers. This is **static stability**: the design gets through on what's already running, and needs nothing new to be made.

So repair can wait. The loop gets a brake: when more than {{brake_servers}} are silent at once, it starts no repairs, gives out no slots, and wakes a person. Only about {{failures_a_day}} die on a normal day. So many at once means a dark zone, or a broken link on our side, and mass repair is wrong for both.

Why not keep more spares? Enough for a zone would be {{servers_dark}} standing idle. Ours are for the {{failures_a_day}} that die on a normal day, for resizes, and for a lost rack of machines. Replacing a few at a time would use up the spares on a zone that may be back in an hour.

When the power is back, each server copies the changes it missed and carries on. No primary moves back, so nobody pauses again.

The cost: every cluster runs on two servers until then, and one more crash stops that cluster's writes. A spare can't bring them back, because a new server joins only when two voters save the change. That cluster waits for a server or the zone, or a person starts the last one alone, as in step 6.

If the zone will be dark for days, the person on call gives the spares to clusters that still have two servers.

## The final design {#final}

Here it is, all twelve steps together.

{{figure: map}}

Two flows run through it. The first is the night A dies.

{{figure: flow-dead-primary}}

The first four lines need nothing from our control plane. The second flow is Sunday's upgrade.

{{figure: flow-upgrade}}

Two places hold the truth. The store knows what's wanted. The three servers know who leads.

{{figure: orders-row}}

The row also says who the primary is, for people to read. That report may be old, so nothing acts on it.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, what a crash may lose, what must work without us |
| 6 | Steps 1 to 3: three servers, the row and the loop, a first failover |
| 12 | Steps 4 to 6: two primaries, confirmed orders, back to three servers |
| 12 | Steps 7 to 9: one server at a time, one job at a time, waves |
| 10 | Steps 10 to 12: the controllers, the old plan, the dark zone |

Say early which failures you design for: one server, or one zone. For anything worse, say what the way back is.

Expect a push on a case under Go deeper: two servers lost for good, a primary that's slow, an old primary that returns, or a version that can't be undone.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one cluster through its life, and fixed what broke.

1. A half-finished job: save what's wanted, and do the next missing thing.
2. A silent primary: the three servers decide, with a lease that runs out.
3. Confirmed orders: two of three to save, two of three to win.
4. A lost server: fill a new one before it gets a vote, and know the ways back.
5. Planned work: one server at a time, and one job at a time.
6. A bad version: waves, a pause that leaves every cluster healthy, and a way to turn back.
7. Our own failures: three controllers, and a store that refuses an old plan.
8. A dark zone: do nothing in a hurry.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When the last server has to start alone {#two-lost}

In step 6, C may be the last server left. Does it have every confirmed order? That depends on how the others died.

If A died on Tuesday and B hours later, C has them all. With A gone, an order was confirmed only when both B and C had it. But if A and B died in the same moment, C may be behind. In step 5 it stopped at 118, while 120 was confirmed.

So before C starts alone, a person makes sure of two things.

1. **A and B stay off.** The cloud powers them off and cuts them from the network, and we wait for its answer. If both came back, they could choose a primary of their own. Their disks are kept, since they may hold an order that C lacks.
2. **C gets what it lacks.** The saved changes in object storage may hold orders that C never got. They're loaded into C first.

Then C is a cluster of one. It takes writes, and new servers fill up from it.

No program makes this choice. It breaks the rule of two in three on purpose, and may give up confirmed orders. Nila may prefer to stay down for an hour, in case B can be saved.

### A primary that's sick, but not silent {#sick-primary}

Step 4's test write catches a disk that hangs, and a database that has stopped. If a few in a row take longer than two seconds, the agent lets the lease run out.

A disk that's only slow passes each test, and the shop crawls. So the agent also reports how long writes take. If only A stays much slower than usual, the controller plans a switchover. A needless one costs only a few seconds.

The other case is a broken path. A reaches B and C, so it keeps its lease, but the proxies can't reach A. The shop is down.

So a proxy that can't reach the primary tells the agents. If the proxies of two zones say so for ten seconds, B and C stop renewing A's lease. It runs out, and one of them wins the vote. When only one proxy can't reach A, nothing changes: the shop uses the other two.

### The old primary comes back {#old-primary-back}

A wakes after an hour, before D has filled up. So A stays, and the repair is dropped. But its list ends with an order 121 that nobody confirmed. B has its own 121, taken as primary number 2.

{{figure: old-list}}

A hears of number 2, and compares lists. It drops everything after the last order they share, and copies the rest from B. A's 121 was never confirmed, so no promise is broken. A primary's number is often called its **epoch**.

That's why a vote looks at the epoch before the length. Suppose B and C have confirmed the new 121, A is back with its old one, and B dies before A has copied anything.

A and C both end at 121. By length alone, C might vote for A, and a confirmed order would be lost. But C's last order has the higher epoch, so C says no, and A votes for C.

A new primary also starts by saving a marker under its own epoch, on two servers. Only then does it count its older orders as confirmed. Without the marker, an order from an earlier epoch could sit on two servers and still lose a later vote.

Two more cases. If D has taken A's place, A is no longer on the list, and the row marks it to be deleted. And a stalled primary could answer a read with old data. So it checks its lease before a read, too.

### Changing who votes, safely {#voters}

Why not swap A for D in one change? The servers don't all hear of it at once. For a moment, some follow the old list and some the new.

{{figure: two-groups}}

In {{fig:two-groups}}, A and B are two of the old list's three. C and D are two of the new list's three. The two groups share nobody, so each could choose a primary.

Adding one server is safe. The old list of three needs two votes, and the new list of four needs three. Any three of A, B, C and D share a server with any two of A, B and C. Removing one is safe in the same way.

The primary saves each change to the list as it saves an order, on enough servers. The next change waits for that. So voter changes stay one at a time, even when a repair and a resize meet.

### A server that never comes back from its upgrade {#stuck-upgrade}

C restarts on 16.4, and nothing more is heard. After {{restart_limit}}, the controller treats C as lost. For the server whose turn it is, that limit replaces the {{repair_wait}} of step 6, since a planned restart may be slow.

A repair makes a new server in C's place, on the old version, since the new one is now under suspicion. The upgrade of Orders is marked as failed. Once three servers are healthy, the slot is given back. In the first two waves, that one failure also pauses the whole rollout.

### An upgrade that can't be undone {#no-way-back}

A major version may change how the files on disk are written. Then two versions can't share a cluster, and there's no walking back.

So build a second cluster beside the first. It starts from a copy, and follows by **logical replication**: changes are copied as rows, not as disk blocks, so two versions can follow each other.

{{figure: side-by-side}}

Nila can test her shop against it for days. In her hour, the proxies hold new writes, the new cluster takes the last change, and the writes go there.

At the switch, turn the copying round, so the old cluster follows the new one. That keeps a way back for a few days. The cost is twice the servers for that time.

### Looking after the store {#store-care}

Agents send {{report_rate}}, and nearly all say "no change". So reports stay in the leading controller's memory, and only a change is saved. A new leader waits for a round of reports before it calls anyone silent. Otherwise it would try to repair the whole fleet.

The store isn't run by our own control plane. Otherwise we'd need the store to repair the store. It's a small, separate database, with its own people on call.

Restoring it from a backup is dangerous. Clusters made since then have no row, and a careless loop would delete servers that nobody seems to want.

So a missing row never means "delete". A delete needs a mark, and waits a few days before the data goes. After a restore, the brake stays on while the agents' reports fill in the missing rows.

The restored rows also have old versions, and the agents would ignore them. So before anything runs, give each row a version higher than any its agents have seen.

### Other ways {#other-ways}

**Cells.** For a much larger fleet, give each few thousand clusters a full control plane of their own, called a **cell**. A bad release of our own code then reaches one cell first.

**One storage layer.** Some databases keep their data in a shared storage service. A new server then needs no filling, so repairs take minutes. The hard part moves into that service.

**A lock service in each zone.** It could hold the leases, but then every cluster depends on it.
