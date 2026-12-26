## The question {#question}

Priya's team runs Checkout, which takes payments for a shop. It comes as a container: a program packed with everything it needs, so it runs the same on any machine. The team wants four copies running at all times, enough for the busiest hour. And it never wants to think about machines.

Thousands of services want the same. Design the platform that runs them all.

{{figure: question}}

Here's one problem to keep in mind. {{fig:nine-machines}} shows nine machines in three zones, and Checkout's four copies. Encoder, another team's service, shrinks uploaded videos and takes every processor core it can get. So Checkout must never share a machine with it.

{{figure: nine-machines@power}}

At 3:20 one night, machine B2 loses power. Noticing takes {{lost_after_s}}, and a new copy takes {{start_s}} to start. For a minute, Checkout has three copies.

How can anyone promise it will never have fewer than four? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a team hand us, and what does it want back? | A container, how many copies must always run, what each needs, and what it can't sit next to. |
| Never below the promised number, whatever fails? | Whatever single thing fails, up to a whole zone. Two zones lost at once is outside the promise. |
| Do services keep data on their machine? | Most don't, and any copy can take any request. A few, such as databases, need exactly one copy of each part. |
| What makes two workloads conflict? | A team says so in its service's record. The rule is absolute, not a preference. |
| How big is it? | Thousands of services, in {{regions}}. A region is three data centers near each other, and we call each one a zone. |
| May services stop while the platform is upgraded? | No. It's upgraded often, in working hours, and product teams shouldn't notice. |

So the platform has four jobs:

- Let a team declare a service, its promised copies and its rules, and change them at any time.
- Choose a machine for every copy, and never beside something it conflicts with.
- Keep the promised copies running when a container, a machine or a whole zone is lost.
- Release new versions, and upgrade the machines and the platform itself, with every promise kept.

The promise covers one failure at a time, with the lost copies back in between. And containers keep running when the platform itself is down.

We're not building the containers, storing them, or moving users to another region when a whole region is lost.

## The numbers that matter {#numbers}

**{{repair_s}}** to replace a copy whose machine died. That's fast, but not instant. So a repair can't be what keeps the promise.

**{{zone_copies}}** run in one zone. If a zone goes, that's too many to start again at once, so somebody has to go first.

**{{machines}}** in all. If one platform runs every one of them, one bug in it reaches them all. And they can't be upgraded one after another.

{{all-numbers}}

## Step 1: Run four copies of Checkout {#run-copies}

Today, someone on Priya's team logs in to each machine and starts Checkout by hand. With thousands of services that change every day, that falls apart.

> Know first: a **container** is a program packed with everything it needs. A copy is one running container. Any of Checkout's four copies can take any request.

> Think first: Priya's team wants four copies of Checkout running on four machines. What's the least we can build?

Two parts are enough. A control server takes requests from the teams. And every machine runs a **node agent**: a small program that starts and stops containers there.

The team sends the control server one command.

```json
{"start": "checkout:v1", "on": ["A1", "B1", "C1", "B2"]}
```

The control server passes the command to the agents on those four machines. Each one downloads the container, starts it, and answers that it's running.

{{figure: nine-machines@night}}

{{fig:nine-machines}} shows where the copies are now. Nobody logged in anywhere.

Two things are still weak. The team picked the machines itself. And the command is carried out once, then forgotten.

## Step 2: Bring back a copy that crashed {#wanted-state}

At 3:00 the copy on B1 crashes. The command was to start four copies, and four were started. Now three are running, and nobody is awake to send another command.

> Think first: The start command was carried out, and then the copy crashed at 3:00. What should the platform keep, so that it comes back with nobody awake?

Keep what's wanted, not what was commanded. The team now saves a record instead of sending a command.

```json
{"service": "Checkout", "container": "checkout:v1", "copies": 4}
```

The control server keeps the record in a database. Beside it, the database holds one row for each copy, naming the machine it belongs on. Then two loops run over and over. Each compares what's wanted with what is, and fixes the difference.

- **The control server's loop** compares the record with the rows. When the team first saves Checkout, four are wanted and there are no rows. So it adds four.
- **Each agent's loop** compares the rows that name its machine with the containers running there. If a row has no container, it starts one. If a container has no row, it stops it.

{{figure: loop-pass}}

{{fig:loop-pass}} shows both just after the crash, which changed no row. The control server's loop wants four, counts four rows, and does nothing. B1's agent finds one row and nothing running, so it starts the copy again. Nobody had to report a crash.

This is a **reconciliation loop**: it compares what's wanted with what is, fixes the difference, and repeats.

Why not have the agent report the crash, and send the command again? One report lost while the server restarts, and the copy never comes back. A loop looks at the whole state on every pass, so a missed message only delays the fix to the next one. And a pass with nothing wrong does nothing, so running it twice is safe.

The control server counts rows, not running containers. So a copy that's slow to start never makes it add a fifth.

The cost is a short wait, since a fix comes on the next pass, seconds later. And some copies crash every time they start. So an agent waits longer after each crash, up to five minutes, and the team is told. Step 9 comes back to a copy that never recovers.

The control server's loop now adds the rows. But each row needs a machine, and until now a person chose it.

## Step 3: Choose a machine for each copy {#pick-machine}

Go back to when Checkout was first saved. Three copies have machines: A1, B1 and C1. The fourth needs two free cores, and it must never share a machine with Encoder. The emptiest machine is A3, and that's where Encoder runs.

> Think first: Checkout's fourth copy needs two cores, and it must not sit beside Encoder. Nine machines have different amounts of room. How do you pick?

A **scheduler** does this. It takes each row that has no machine and picks one, in two passes.

1. **Filter.** Cross out every machine that can't take the copy, because it's too full or a rule forbids it.
2. **Score.** Rank the machines that are left, and take the best. A machine without a Checkout copy comes first, then the one with the most free cores.

The team writes what the copy needs, and its rules, in the record.

```json
{"service": "Checkout", "copies": 4, "cores_each": 2, "never_beside": ["Encoder"]}
```

{{figure: choose}}

In {{fig:choose}}, C2 has one free core, so it's out. A3 has the most room of all, but Encoder is there, so it's out too. A1, B1 and C1 already have a copy, so they go last. Of the rest, B2 has the most room, so the fourth copy goes there.

Why not just give A3 a very low score? One day every other machine is full, and the lowest score still wins. A rule that must never break belongs in the filter.

The rule also has to be checked both ways. It's written on Checkout, and Encoder has no rules at all. So when Encoder is the one being placed, the scheduler must read the rules of everything already on the machine. Otherwise Encoder could land on B2, right beside Checkout.

A strict rule has a cost: a copy may have nowhere to go. Then it waits, and its team sees why: how many machines were too full, and how many a rule crossed out.

A rule can also be added later, when the two already share a machine. So the control server's loop checks placed copies against today's rules. It starts a replacement elsewhere, then stops the copy that breaks the rule. Until then the pair still shares, and the team sees that too.

B2 looks like a good choice, until 3:20.

## Step 4: Notice a machine that died {#dead-machine}

B2 loses power. Its agent was the one that would restart the copy, and it's gone too. The database still says the fourth copy runs on B2, so the control server's loop counts four rows and does nothing.

> Think first: B2 loses power, and its agent dies with it. The database still says a copy runs there. How does the control server find out?

A machine that loses power can't report anything. So silence has to mean something. Every agent sends the control server a **heartbeat** every {{heartbeat_s}}: a short message that says "I'm here, and this is what runs on me". When none has come for {{lost_after_s}}, by the control server's own clock, it marks the machine lost.

The rest is already built. A row on a lost machine no longer counts. So the loop from step 2 sees three of four, and adds a row. The scheduler gives it A2, the emptiest machine left with no Encoder and no Checkout.

{{figure: silence}}

Why wait for several missed heartbeats? One is often just a busy machine or a lost message. Calling it lost too soon starts every copy on a healthy machine again somewhere else, for nothing.

Lost isn't the same as dead, though. B2 may only be cut off, with its copy still running. When it comes back, there are five copies for a while, and the same loop stops one.

For Checkout, an extra copy does no harm. For a database that must have exactly one, it would, and Go deeper takes that up.

Now look at the bottom of {{fig:silence}}. Noticing takes {{lost_after_s}}, and starting takes {{start_s}}. For about {{repair_s}}, Checkout has three copies. We promised four.

## Step 5: Keep the promise during a repair {#spare-copies}

A repair takes about {{repair_s}}, and the promise says never. It gets worse. The copies are now on A1, A2, B1 and C1, so two are in Zone A. If that zone loses power, two copies are left.

> Think first: The repair takes about a minute, and Checkout may never have fewer than four copies. Even a whole zone may fail. What do you change?

No repair is fast enough for "never". So the promise has to be kept by copies that are already running. The team states the promise, four. The platform runs more, so that losing the biggest thing that can fail at once still leaves four.

That thing is a zone. Its machines share power and a network, so they can all fail together. Machines that fail together are a **failure domain**.

How many is enough? Whichever zone goes, the other two must hold four copies between them. So each zone needs two, and that makes six. {{fig:zones}} compares four, five and six copies.

{{figure: zones}}

Five would cover any one machine. But some zone then holds two, and losing it leaves three.

The scheduler's score changes to match: the zone with the fewest Checkout copies comes first. So copies five and six go to B3 and C3.

That answers the problem from the start. The repair was never going to keep the promise. The spares keep it, and the repair puts the spares back before the next failure.

The cost is half as many copies again, running all the time. And it covers one failure at a time. In the minute after a machine dies, Checkout has five copies, and losing a zone then can leave three.

## Step 6: Stay calm when a zone goes quiet {#quiet-zone}

At 3:40, every machine in Zone C goes silent. By the rule from step 4, all {{zone_copies}} in the zone go into the queue at once, to be started again in no order.

A region can start {{starts_a_second}}, so the queue takes {{zone_refill_min}}. A service with no spares left may wait all that time behind others that have some.

And it may all be waste. Zone C still has power. Only its link to the control server is cut, and its copies still answer users.

> Think first: Every machine in Zone C goes silent in the same second. What could have happened, and what should the loop do?

A cut link that leaves both sides running is a **network partition**. From the control server, it looks exactly like a dead zone. No amount of waiting tells them apart.

But we don't have to know. The spares keep the promise, so the loop can be careful about what it does on silence alone.

- The services with the fewest copies over their promise go first. We can't start copies any faster, but we can choose the order.
- If the zone is heard from again, the rest of the queue is dropped.
- If more than half of the region's machines are silent, it replaces nothing, and pages a person. More likely, the control server is the one cut off.

{{figure: quiet}}

The agents in Zone C keep running what they had. Losing the control server is never a reason to stop a container.

Now follow Checkout. The loop counts four copies of six, so it goes near the front. New copies start on B2, which has been repaired and is empty, and on A1.

Then the link comes back. Zone C's two copies were running all along, so now there are eight. The loop stops two in the fullest zones, on B2 and A1. It's two in each zone again.

If Zone C really is dead, the cost is time without spares. The last services in the queue wait about {{zone_refill_min}} for theirs. And the other two zones must keep room for all of them.

So far, one control server with one database decides everything. Its disk is next.

## Step 7: Lose a control server, keep the record {#safe-record}

At 4:10 the control server's disk dies. Every container keeps running. But the only list of what should run, and where, is gone. The next copy to die stays dead.

> Think first: The control server's disk dies, and with it the list of what should run where. How do we make sure the list survives?

Last night's backup won't do: the loops would carry out yesterday's wishes. A second server that gets each write a moment later isn't enough either, because it misses the last placements. Say the newest one put Checkout on B3. The second server thinks B3 is empty, and puts Encoder there.

So keep the record on three store servers, one in each zone. A write counts only once two of the three have it.

{{figure: majority}}

Why two? After any one server is lost, the two left still hold every write that counted. In {{fig:majority}}, Zone A's server is lost, and Zone B's still has the row for B3.

That number, two of three, is a **quorum**: how many servers must have a write before it counts. A protocol such as Raft keeps all three agreed on the writes' order.

The control server now holds nothing of its own. If it dies, another one reads the store and carries on.

But every write costs a trip to another zone, a few milliseconds. And with two of the three servers down, nothing can be written: no new placement, and no release. Running containers run on, and an agent still restarts one that crashes. But a lost machine's copies aren't replaced, so the spares have to hold.

The record is safe. But one control server still does all the work, so it needs stand-ins. And two of them could act at once.

## Step 8: Refuse a placement made on old facts {#stale-leader}

We run three control servers, one in each zone. One leads and does the work, scheduling included, and the others stand by. That brings a new way to break the rule.

The leader reads that B2 is empty, and picks it for a new Encoder copy. Then it freezes for two minutes. A standby takes over.

Meanwhile B1 dies, so the new leader puts a Checkout copy on B2. Now the old leader wakes up, and writes what it had decided: Encoder on B2.

> Think first: Two control servers both read B2 as empty. One puts Checkout there, and the other puts Encoder. What stops the second?

Start with how one server leads. It holds a **lease** in the store: a claim that runs out after {{leader_lease_s}} unless it's renewed. When it runs out, a standby takes it. A leader cut off from the other two zones can't renew, so it loses its claim too.

That makes two leaders rare, not impossible. A server can check its lease, freeze, and write after its time ran out.

So the store checks the write itself. Every record has a version: a number that goes up with each change. A placement says which versions it was decided on: the machine's, and those of the services whose rules it read.

The store compares them, and saves only if they still match. That is one atomic write: nothing else can happen between the check and the save.

{{figure: two-leaders@version}}

The old leader decided on version 7 of B2. The store has version 8, so it refuses. The current leader reads again and picks A3 for Encoder. This is **optimistic concurrency**: decide without a lock, and save only if nothing you read has changed.

A new rule is covered the same way. If Checkout's team adds one while Encoder is being placed beside it, Checkout's version has moved, and the placement is refused.

Would a lock on B2 do instead? If the lock never runs out, a frozen leader keeps B2 locked for good. If it does run out, the frozen leader can wake up later and write anyway.

Every other write a leader makes goes the same way: adding a row, marking a machine lost, stopping a copy. Each also carries its lease's number, which goes up with every new leader. So an old leader's write is refused even when no record has changed since.

The lease saves double work. The version keeps the rule.

A refused placement is done again, which costs a moment. And the record must be honest about leaving. A copy that's shutting down keeps its place on the machine until the agent says it has stopped. Otherwise Encoder could start beside it.

The accidents are covered. From here on, we take copies down ourselves.

## Step 9: Release a new version of Checkout {#new-version}

Priya's team ships a new version. Stopping six old copies and starting six new ones leaves none for {{start_s}}. And a copy that has started may still be loading, and answer nobody.

> Think first: Six copies run the old version, and four are promised. How do you move all six to the new one?

First, how do users reach a copy at all? Through a load balancer: a server that shares users' requests among the copies. It should send requests only to copies that can serve.

So each copy answers a **readiness check**, every few seconds: can you serve now? Only a copy that says yes counts towards the promise. The agent asks, and the load balancer asks too, so it stops sending to a dead copy within seconds.

The check also finds a copy that hangs: it still runs, but it never answers. After a minute of that, its agent restarts it. If three restarts don't help, its row is marked stuck, and no longer counts. So the loop adds a copy on another machine, just as it does for a lost one.

For the release, start one new copy, and wait until it's ready. Then stop an old copy in the same zone. Do that six times.

{{figure: release}}

The zone matters. If a new copy starts in Zone A and an old one stops in Zone C, losing Zone A would leave three.

A copy we stop leaves the load balancer's list first. Then it finishes the requests it already has, and only then stops. So a payment that's under way can finish.

| Option | Verdict |
|---|---|
| Stop two old copies at a time, since four still run | Breaks: a zone lost during the release can leave two |
| Start six new copies, then switch over | Works at a cost: quick to undo, but it needs room for twelve |
| Add one, wait until it's ready, then stop one in the same zone | Our pick |

Why add first, when two spares are already running? Those are for accidents, and an accident can come in the middle of a release.

For a few minutes both versions serve, so both must understand the same data. If a new copy never becomes ready, the release stops there, with the old copies still serving.

A version that's ready but gives wrong answers still gets through. So the team watches its errors, and going back is the same steps in reverse.

But the machines need upgrades too.

## Step 10: Upgrade the machines under it {#drain}

Machine A1 needs a new operating system. Checkout is in the middle of its next release, with a seventh copy, in Zone A.

The release sees one to spare there, and stops one. The upgrade sees the same spare, and stops the one on A1. Now Zone A has one copy, and losing Zone B would leave three.

{{figure: two-askers}}

> Think first: A release and a machine upgrade each want to stop one copy of Checkout, at the same moment. Each alone is safe. How do you keep them safe together?

Every planned stop asks one gate first: may I stop this copy? The gate counts the ready copies that would be left. It says yes only if losing any one zone would still leave four. A limit like this on planned stops is a **disruption budget**.

{{figure: one-gate}}

In {{fig:one-gate}}, the zones hold three, two and two. The release asks, and that would leave two in each: yes. The upgrade asks next, and that would leave one, two and two: wait.

The count and the stop are one atomic write on Checkout's record, checked by version as in step 8. Otherwise both would count seven, and both would stop one.

So how does A1 get its upgrade?

1. Close A1 to new copies, and mark its own copies as leaving.
2. The loop no longer counts those, so it starts others in Zone A.
3. When a replacement is ready, the gate says yes, and the old copy stops.
4. A1 is empty. It restarts, upgraded, and opens again.

{{figure: empty-machine}}

While a zone is really down, every answer is "wait". So planned work stops by itself.

One after another, a region's {{region_machines}} would take {{serial_upgrade_days}}.

So {{upgrade_batch}} go at once, all in the same zone. That's {{batch_share}} of the zone, few enough for its other machines to take in the copies.

A region then takes {{batch_upgrade_h}}, if the gate rarely says wait. We pause it at night, so that people are around when something goes wrong. That makes it about two working days.

A service that never has a copy to spare holds its machine back, until its team or a person decides.

One thing hasn't been upgraded yet: the platform itself.

## Step 11: Upgrade the platform itself {#cells}

The control server gets a new version most weeks. One day it has a bug: it miscounts copies, and stops the wrong ones. If one platform runs all {{machines}}, every region has that bug in the same minute.

> Think first: The platform's own new version has a bug. How do you ship it so the bug can't reach every region?

Give each region its own whole platform, with its own store, control servers and agents. Nothing is shared between them. One such platform is a **cell**. A new version goes to a test cell first, then to one region, then to the others one by one, with time in between to see how it does.

{{figure: regions}}

Why not go smaller, with one platform in each zone? Then nobody is left to spread a service over three zones, or to repair it when one goes.

Inside a cell, everything is replaced a piece at a time.

- **Control servers** go one by one, the leader last. A standby takes over within {{leader_lease_s}}.
- **Store servers** go one by one too, which leaves two of three.
- **Node agents** restart a few machines at a time. A container doesn't depend on its agent to keep running, so nothing on the machine stops.

So Checkout notices none of it. Containers need the platform only for the next change.

The cost is that a team states its promise for each region. A small tool can write the record to each cell in turn, but it holds nothing itself. A cell also can't borrow another's machines. And a bug the test cell misses can still hurt the first region it reaches, but only that one.

## The final design {#final}

Here's the whole system in one region.

{{figure: map}}

Three flows run through it. In the first, Checkout is declared.

{{figure: flow-declare}}

In the second, a whole zone is lost on an ordinary day.

{{figure: flow-zone}}

In the third, machine A1 is upgraded.

{{figure: flow-upgrade}}

Everything the loops need is in the store.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's promised, against which failures, and how absolute the rules are |
| 10 | Steps 1 to 3: the record, the loops, filter then score |
| 12 | Steps 4 to 6: heartbeats, spares across zones, a silent zone |
| 8 | Steps 7 and 8: the store, the leader, versions |
| 10 | Steps 9 to 11: releases, machine upgrades, the platform's own |

Say early that a repair can't keep the promise. Many candidates never notice the minute in the middle.

Expect a push on one of these. Each is answered under Go deeper.

- What if a copy is running, but hangs?
- What if there's no room for the replacements?
- A copy is shutting down. When may Encoder start on its machine?
- What about a service that must have exactly one copy?
- How does an agent hear of a change without asking all the time?
- Can one leader keep up with a whole region?
- What if the store loses its majority?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a start command, and let bigger and bigger things break. Each fix lives somewhere on the final map.

1. A crash: save what's wanted, and keep comparing.
2. A copy with no machine: filter, then score.
3. A dead machine: heartbeats, and silence that counts.
4. The minute of repair: spares in every zone.
5. A silent zone: neediest services first, or nothing at all when most zones are silent.
6. A dead disk: three store servers, and every write on two.
7. Two leaders: a version checked at the write.
8. Our own changes: count only copies that can serve, add before stopping, one gate for every planned stop, and one region at a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### How many spares? {#how-many}

The zones that are left must hold the whole promise. So divide the promise by the number of zones less one, and round up. That's how many copies each zone gets.

{{figure: spare-table}}

More zones make a promise cheaper, as {{fig:spare-table}} shows.

Surviving two lost zones out of three means each zone holds the whole promise. For Checkout, that's twelve copies.

If Zone C is away for hours, the spares come back as three in Zone A and three in Zone B. Losing a second zone would then leave three. In a long outage, the team can ask for four in each.

**Changing the number of copies with traffic.** Another loop reads how busy the copies are, and changes the number in the record. It never goes below the promise plus its spares.

### A copy that runs but can't serve {#stuck-copy}

Step 9 restarts a copy that hangs, and replaces it when that doesn't help. The cause decides what happens next.

**It's only slow.** "Not yet" is an answer. A copy that's loading, or waiting for its database, isn't restarted, and just gets no requests. After ten minutes of "not yet", it counts as stuck too.

**It's the machine.** Its disk may be full, say. The agent reports the stuck copy in its heartbeat, and the scheduler picks any other machine. The old copy is stopped once the new one is ready. A copy that keeps crashing goes the same way.

If several services get stuck on one machine, it's closed to new copies, and a person is told.

**It's the service.** If the replacement gets stuck as well, the machine wasn't the cause. So the loop replaces one stuck copy of a service at a time, and after a second one fails, it stops and tells the team. Otherwise a broken version, or a database that's down, would send copies round the whole region.

Until the replacement is ready, Checkout has five copies that serve. That's one failure already, so losing a zone then can leave three.

### When there is no room {#no-room}

If one zone of three is lost, the copies of all three must fit in the other two. So services with a promise may fill about {{zone_fill_max}} of a zone, and no more.

Batch work such as Encoder can use the rest, because it can wait. When Checkout needs a place and there's none, the scheduler stops a batch copy to make room. That's **preemption**.

{{figure: make-room}}

The rule still holds while this happens. If Checkout is to go where Encoder runs, every Encoder copy on that machine must stop first, not only enough of them to free two cores.

A copy can also take more than it asked for, so the agent gives each container a limit. One that wants more cores is slowed down. One that takes more memory is restarted. That keeps Encoder from starving its neighbours.

**Pack tightly, or spread out.** Our score picks the emptiest machine. Filling machines one by one needs fewer of them, but then a dead machine takes more copies with it. Batch work is often packed, and services spread.

### Never share a machine, to the last second {#last-second}

**A copy that's still stopping.** Checkout on B2 is told to stop, and finishes its last payments. Its row keeps its place on B2 until the agent says it's gone. A **grace period** limits this wait: a copy that hasn't stopped after 30 seconds is killed.

{{figure: shutting-down}}

**A lost machine.** We don't know what still runs on it. So it takes no new copies until its agent reports again, and says what's there.

**A machine that restarts.** Its agent reads its rows before it starts anything. If it can't reach the control server, it uses its own saved list. No lost machine is given new copies, so that list can't put two conflicting services together.

That list can bring back copies that were already replaced, and the loop stops the extra ones later. A service that must have one copy needs its lease as well, before it takes a write.

**A rule added later.** From that moment, no new placement breaks it. A pair that already shares is moved apart as in step 3, and shares until the replacement is ready. On a machine that's cut off, the move waits until its link is back.

As a last check, the agent gets the rules along with its rows. It refuses to start a container beside one it conflicts with, and reports it.

### A service that must have one copy {#only-one}

A database's main copy takes all the writes. Its data is on a disk reached over the network, so it outlives the machine. Then the machine goes silent. If a second main copy starts while the first is only cut off, both write to the same disk, and the data is ruined.

So the platform must not start a second until the first can't write any more.

{{figure: one-copy}}

The main copy holds a lease, as in step 8, and stops taking writes when it can't renew it. The control server waits until the lease has surely run out, and only then starts another.

A copy that froze won't stop itself. So each new main copy also gets a number, one higher than the last. It gives the disk that number before it reads or writes anything, and sends it with every write. The disk refuses any number lower than the highest it has seen.

That number is a **fencing token**.

The wait has a price: for about a minute, nobody can write to that database. A service with one copy can't be promised "never".

Upgrading its machine is a short outage too. The gate always says wait, because there is no copy to spare. So its team picks a quiet moment, and the old copy is stopped before the new one starts.

### How an agent hears of a change {#hear-changes}

An agent could ask for its rows every second. But nearly every answer would be "nothing new".

{{figure: watch}}

It's better to ask once and stay connected. The control server then sends each change as it's saved. If the connection breaks, the agent reads all its rows again and compares. It also does that every few minutes, in case it missed something.

The store isn't asked for any of this. Each control server keeps a copy of the records in memory, and answers from there. It can be a moment old. That's safe, because every write is checked against the store's own versions.

Heartbeats are kept apart. A region sends {{heartbeats_a_second}}, and each one saved to the store would be a write that two servers must have. So the leader keeps the time of each machine's last heartbeat in memory.

A new leader has none of those times, so it gives every machine a fresh {{lost_after_s}}. If B2 dies just as the leader does, it's noticed a little later than usual.

**One leader for a whole region.** That's enough here. It holds the records in memory, and looks at a service only when something about it has changed. Every few minutes it goes through them all, in case it missed something. The store sees only the changes, and even with a zone lost that's {{starts_a_second}} to start.

**Several schedulers at once.** In a region many times larger, two can share the work. The version check already refuses the second of two placements that clash.

### Three store servers or five? {#store-care}

Three store servers survive the loss of one. But if one is lost while another is being upgraded, nothing can be written until the upgrade ends.

{{figure: five-stores}}

Five servers survive two losses, so one can be upgraded while another fails. The cost is that every write needs three of them. Even then, one zone holds two of the five, so losing it during an upgrade still stops the writes for a while.

What if a majority of the disks is gone for good? Restoring a backup is dangerous, because the loops act on it. A service declared after the backup has no rows. So the agents would find its containers and stop them.

So start the restored store with the loops paused. The agents report what they run, and people fix the record to match. Only then do the loops go on. Checkout's copies run through all of it.

### Old and new versions side by side {#mixed-versions}

**Agents.** When an agent restarts, its containers keep running. The new agent lists what's there, compares it with its rows, and finds nothing to do.

**Agents older than the control server.** The control servers go first, and the agents follow over days. So a new control server must still understand the last version's agents.

**The store's format.** Changing how a record is written takes two releases. The first reads both formats, and still writes the old one. The second writes the new one. If it goes wrong, we can go back to the first, which reads everything.
