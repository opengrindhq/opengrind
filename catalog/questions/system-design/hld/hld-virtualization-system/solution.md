## The question {#question}

A hosting provider rents out virtual machines. A virtual machine is made by software, but to its owner it's a whole computer. Many of them share one physical server. Design the system that decides which server each one runs on, moves them while they run, and brings them back when a server dies.

{{figure: question}}

Here's one problem to keep in mind. At 3:10 one night, a server called Host 2 goes silent. It was running shop-db, a customer's machine. It may be dead, or it may only have lost its cable to us.

{{figure: two-owners@silent}}

Should we start shop-db on another server? What goes wrong if we do, and Host 2 was alive all along? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a customer get? | A virtual machine of the size they pick: cores, memory, a disk and a network address. |
| Do strangers share a server? | Yes. Assume one of them may be trying to read another's data. |
| A server dies. What does "no machine lost" mean? | It starts again within about two minutes, with its disk as it was. What was only in memory may be gone, as after a power cut. |
| And when we move a machine on purpose? | It may pause for less than a second. Its open connections survive. |
| Our own servers are down. What must keep working? | Every machine already running. Creating a new one can wait a few minutes. |
| Do we build the disk storage too? | No. Assume there is a storage service, and say what you need from it. |

A physical server that runs customers' machines is called a host. There are {{hosts}} in one region, running {{machines}}.

Our own servers are the **control plane**. They decide what runs where, and the hosts do the running.

We're not building the inside of the storage service, private networks for customers, billing or the web console.

We'll follow one machine through its life. Maya runs a small shop, and asks for shop-db, with 4 cores and {{vm_mem_gb}} of memory. We add a part each time shop-db gets stuck without it.

## The numbers that matter {#numbers}

- **{{records_bytes}}** holds the record of every machine. That fits in one small database, so we don't need to split the records over many.
- **{{stop_copy_s}}** is how long it takes to copy shop-db's memory to another host. That's far over a second, so we can't freeze it while we copy.
- **{{rack_machines}}** stop at once when a rack loses power. A rack is a cabinet of hosts that share power and a network switch. They all need somewhere to go.

{{all-numbers}}

## Step 1: Share one server between strangers {#share-host}

Maya needs 4 cores. Our servers have 64, so giving her a whole one would leave it nearly idle. She has to share it with Leo, whom she has never met, and neither may read the other's data.

> Think first: Maya and Leo share one server, and Leo may be hostile. What stops him reading her memory?

| Option | Verdict |
|---|---|
| A server for each customer | Works at a cost: the safest, but most of each server sits idle, and the customer pays for it |
| Containers, which share one operating system | Works at a cost: light and quick to start, but one bug in the shared part can open the data of every customer on that host |
| A virtual machine for each customer | Our pick |

A **hypervisor**, such as KVM, is the program that splits a host into virtual machines. Each machine gets its own cores, its own memory and its own operating system.

Memory is cut into small pieces called pages, 4 KB each. For each machine, the hypervisor keeps a table that leads from the page it asks for to a real page on the host. The processor looks in that table on every access.

{{figure: page-tables}}

In {{fig:page-tables}}, both machines ask for their own page 5. Maya's leads to real page 41, and Leo's to real page 88. No number Leo can ask for leads to Maya's page, because his table has no such row.

Disks work the same way: a machine sees only its own blocks. We also never promise the same memory twice, and we wipe a page before another machine gets it.

The cost is a little speed, and a whole operating system in every machine. The hypervisor can have a bug too, which would open that one host. It's a much smaller program than an operating system, so that's rarer, and we patch it fast.

This is one server, set up by hand. We have thousands, and Maya wants a button.

## Step 2: Create a machine with one click {#save-first}

Maya clicks Create. Our server tells Host 2 to start shop-db, then crashes before it writes anything down. shop-db is running, and we don't know it exists.

> Think first: Maya clicks Create. A server of ours has to start shop-db and remember it. It can crash at any point. What does it do first?

| Option | Verdict |
|---|---|
| Start the machine, then write it down | Breaks: a crash in between leaves a machine nobody knows about |
| Write it down, then send the host one command | Breaks: a lost command leaves a record of a machine that never starts |
| Write it down, and let the host keep comparing | Our pick |

So we save first. An API server, which takes customers' requests, writes a record in a database: shop-db, its size, its host, "should be running". Then it answers Maya: "starting". The record is the **desired state**: what should be running, as opposed to what is.

On every host runs a small program of ours, the agent. Every {{report_s}} it tells an API server what is running there, and gets back the list of what should be. It starts whatever is missing.

{{figure: crash-after-save}}

{{fig:crash-after-save}} shows the same crash again. Now another API server answers the next report, and that finishes the job. A machine that crashes by itself comes back the same way: the list says it should be running, and it isn't.

The agent stops a machine only if the record says to stop it, or says it belongs to another host. A machine with no record at all keeps running, and the agent reports it to us. The mistake might be in our records.

If Maya's browser loses the reply, it sends Create again. Each request carries an id, so the second one finds the machine that the first one made.

The cost is that Maya hears "starting" and not "running", and our view of the hosts is a few seconds old.

For now, any host with room will do. That wastes space in a way that's easy to miss.

## Step 3: Pick a host with enough room {#pick-host}

Suppose we spread the load, and put shop-db on Host 1, the emptiest. The next customer wants 16 cores and 64 GB. The three hosts have more than that free between them, but no single one can take it.

> Think first: shop-db needs 4 cores and {{vm_mem_gb}}, and fits on all three hosts. Which one should it get?

{{figure: free-room@emptiest}}

Filling hosts with machines of different sizes is called **bin packing**. The program of ours that picks a host is the scheduler. It works in two passes.

1. Drop every host that can't take the machine: too few cores, too little memory, or not healthy.
2. Score the rest by what would be left over, and take the host left with the least. This rule is called best fit.

Cores and memory both count, each as a share of a whole host, which has 64 cores and 256 GB. Memory with no cores beside it is no use to anyone.

| shop-db goes on | Left over there | As shares of a whole host |
|---|---|---|
| Host 1 | 12 cores, 48 GB | 19% + 19% |
| Host 2 | 2 cores, 4 GB | 3% + 2% |
| Host 3 | 2 cores, 32 GB | 3% + 13% |

Host 2 wins. The next customer then fills Host 1's gap exactly.

{{figure: free-room@tightest}}

The cost is full hosts. Neighbours compete more, and a host that fails takes more machines with it. The rule is also a guess, since it can't see the next request.

One thing is still loose. The scheduler looks at a host's free room, and then takes it. Two requests can look at the same moment.

## Step 4: Two requests, one gap {#take-room}

Priya asks for 2 cores and 8 GB at the same moment as Maya. Two copies of the scheduler both read that Host 2 has 20 GB free, and both choose it. Together they need 24 GB.

> Think first: Two schedulers both see 20 GB free on Host 2, and together they want 24 GB. How do we stop both taking it?

Looking again just before writing doesn't help: both can look, and then both can write. Checking and taking have to be one step.

```sql
BEGIN;
UPDATE hosts
SET free_cores = free_cores - 4, free_gb = free_gb - 16
WHERE name = 'Host 2' AND state = 'up'
  AND free_cores >= 4 AND free_gb >= 16;
-- no row changed? roll back, and pick another host
INSERT INTO machines (name, request_id, cores, gb, host, should_be)
VALUES ('shop-db', 'r-5120', 4, 16, 'Host 2', 'running');
COMMIT;
```

Everything between `BEGIN` and `COMMIT` is one transaction: all of it happens, or none of it does. The `UPDATE` is a **conditional write**: it happens only if its condition still holds. The database runs the two one after the other, so the second one sees what the first one took.

The `request_id` must be unique. If two copies of Maya's request arrive together, the second `INSERT` fails, and the room it took is given back.

{{figure: same-gap}}

Priya's finds 4 GB left, changes nothing, and her scheduler picks again. She gets Host 3.

Locking every host while choosing would be correct too, but then each Create waits for the one before it. Running only one scheduler works until it's replaced: for a moment, the old one and the new one may both run.

When does room come back? Not when Maya clicks Delete, but when the agent reports the machine gone. A dead host reports nothing. So its room stays taken, and it gets no new machines, until it returns and tells us what it's running.

If no host has room, we save nothing, and tell Maya at once: "no room for that size right now".

The cost is a second try for whoever loses, and more of those when the fleet is nearly full.

Everything now rests on that one database, on one server.

## Step 5: Keep the record when a server dies {#agree}

The database's server dies a moment after it saved shop-db. Its standby, a second copy kept ready, was a second behind. It takes over without shop-db, sees free room on Host 2, and sells it again.

> Think first: The database's server dies just after saving shop-db's record. How do we make sure the next one knows about shop-db?

{{figure: three-copies@standby}}

Copying "a moment later" is the trouble. So keep three copies, in three separate buildings, and don't believe a write until two of them have it on disk.

One copy leads and takes all the writes. If it dies, the other two elect a new leader, which needs two votes. A copy never votes for one that has missed a write it has itself. This is **consensus**, and Raft is a common way to do it.

{{figure: three-copies@agree}}

In {{fig:three-copies}}, the first and second copies had shop-db when Maya got her answer. The first dies. The third is behind, so the second won't vote for it. The second wins, and shop-db is there.

| Option | Verdict |
|---|---|
| A standby that copies a moment later | Breaks: the last writes vanish when it takes over |
| Wait for all three copies | Works at a cost: nothing is forgotten, but one dead copy stops every write |
| Wait for two of the three | Our pick |

Is one group of three enough? All the records come to {{records_bytes}}, and only changes are written. At the busiest that's {{creates_s}}, which is little for a database.

The agents ask for far more, {{list_reads}}, but those never touch the database. Each API server keeps a copy of the records in memory and answers from that.

That copy may be a few seconds old. So every list carries a version, and an agent ignores one older than the last it acted on.

What if two copies are lost? Then no write can finish, so we can't create, delete or move anything. Worse, a machine whose host dies can't be started elsewhere until two copies are back, since that's a write too.

But everything running keeps running, because an agent that hears nothing from us changes nothing. Step 10 has the one exception: a machine caught in the last moment of a move.

The cost is a few milliseconds on every write, for the trip to a second building. And after a leader dies, writes stop for a few seconds while a new one is elected.

So we'll always know that shop-db should exist. But its disk is inside Host 2.

## Step 6: Take the disk off the host {#disk-away}

shop-db's disk sits on a drive inside Host 2. If Host 2 burns, Maya's orders burn with it. We promised that no machine is lost.

> Think first: If Host 2 dies, Maya's orders must survive. Where should shop-db's disk live?

{{figure: disk-place@inside}}

Put it somewhere else. In **block storage**, a machine's disk is a volume held by other servers. To shop-db it looks like a local drive, but each write goes over the network.

The storage service keeps three copies of every block, a small piece of the disk, in three racks. It says "saved" once two of them have it, like the database in step 5.

{{figure: disk-place@away}}

Any host can now open shop-db's volume. What Host 2 still holds is only the running machine: its memory, and what its cores were doing.

| Option | Verdict |
|---|---|
| Back up each disk every night | Breaks: a failure at noon loses the morning's orders |
| Mirror each disk to one partner host | Works at a cost: the machine can then only move to its partner, which must have room that day |
| A storage service that any host can reach | Our pick |

Each volume is encrypted with its own key, and only the host that runs the machine gets that key. When Maya deletes shop-db, we destroy the key. Whoever gets those drives next can't read her orders.

The cost is speed: a trip over the network is slower than a drive in the host. Customers who need more can also have a local drive, which dies with the host.

But when Host 2 dies, nobody notices, and nothing starts shop-db again.

## Step 7: Notice a dead host, and start again {#notice}

At 3:10, Host 2 loses power. Its machines' disks are safe, and shop-db is off. Maya is asleep, and so are we.

> Think first: Host 2 loses power at 3:10. How do we find out, and what happens to shop-db?

Each agent now also sends a **heartbeat**: a short message, every {{report_s}}, that only says "I'm alive". It goes to a health checker, which remembers when it last heard from each host. After {{dead_after_s}} of silence, the checker marks the host down in the database.

The scheduler keeps looking there for machines whose host is down. It places each one again, as for Create, and changes the record only if it still names the dead host. So if one scheduler dies halfway, another finds the rest, and no machine is placed twice.

Leo's machine goes one way, and shop-db goes to Host 3. The agent there finds it in its next list, opens the same volume and boots it. It keeps its name, and we point its network address at Host 3.

{{figure: silence}}

Why {{dead_after_s}}? That's six missed in a row, and a dropped message or a short network fault is over sooner. Then shop-db has to be placed, appear in Host 3's next list, wait for what step 8 adds, and boot. All of it takes {{recover_s}}, and we promised about two minutes.

That's for one host. When a whole rack fails, we start {{start_rate}}, so that they don't all read their disks at once. The last one is back after {{rack_recover_s}}, just inside the promise.

Who watches the checker? It remembers heartbeats only in memory, so two checkers that disagree would be dangerous. One that the heartbeats stopped reaching would call every healthy host dead.

So only one is active at a time. It holds a lease in the database, a claim that runs out unless it's renewed, and only its holder may mark a host down. If it dies, a standby takes the lease, and then listens for the full {{dead_after_s}} before it calls anyone dead.

The cost is what was only in memory. To shop-db this was a power cut, and its database has to recover from its own disk. A shorter wait would bring it back sooner, and would also restart healthy machines after every network hiccup.

And we took a silent host for a dead one.

## Step 8: Never let two copies write {#one-owner}

Take the same silence, with another cause. Only Host 2's cable to us broke. Its link to storage still works, so shop-db is still running there, and still writing. Now Host 3 starts it too.

> Think first: Host 2 is silent, but it may still be running shop-db. What must we do before Host 3 starts it?

{{figure: two-owners@both-write}}

Two machines write over each other, and Maya's disk is ruined. We can't ask Host 2 to stop, because we can't reach it. And no wait proves that it's dead.

| Option | Verdict |
|---|---|
| Wait longer before starting it elsewhere | Breaks: a cut cable can last all day |
| Have a cut-off host stop its own machines | Works at a cost: an outage of our control plane would then stop every customer's machine |
| Turn off Host 2's power from outside | Works at a cost: certain when it answers, but the same fault often cuts that off too |
| Refuse the old owner at the storage | Our pick |

So make Host 2 harmless instead. Each machine's record gets an owner number, which goes up every time the machine gets a new host. Every read and write to the volume carries it. A number used like this is called a **fencing token**.

{{figure: two-owners@numbered}}

1. The write that places shop-db on Host 3 also raises its number, from 1 to 2.
2. Host 3 opens the volume with number 2. Storage saves that on two of the three copies, and from then on refuses anything lower. It keeps one number for a large group of blocks, so this is quick.
3. Storage settles any write that only one copy took: it finishes it or drops it, before Host 3 reads a thing.
4. Only then does Host 3 start shop-db. If storage can't confirm, it doesn't start.

Why are two copies enough? Say the first and the second now refuse number 1. Only the third could still take a write from Host 2, and a write counts only when two take it. So no write from Host 2 can ever finish.

The cost is that storage checks a number on every read and write. And only the disk is protected. Until we reach Host 2, the old copy goes on running, and can still act over the network: it might send an email it had in memory. A customer may also still reach it for a few seconds, until the new address has spread.

When the cable is mended, Host 2's agent gets its list. The record says shop-db belongs to Host 3, so the agent stops the old copy.

Failures are handled. But most hosts are emptied on purpose, for a patch or a repair, and a restart is a poor way to do that.

## Step 9: Move a machine while it runs {#copy-running}

Weeks later, Host 3 needs a security patch and a restart. shop-db has to leave first, and keep its memory this time. Freezing it for the whole copy would take {{stop_copy_s}}.

> Think first: shop-db has {{vm_mem_gb}} of memory, and it's being changed all the time. How do we get it to Host 2 with almost no pause?

Copy it while it runs. The disk stays where it is, so only the memory has to move. This is **live migration**.

Round one sends all of the memory to Host 2, which has been repaired, while shop-db keeps working. Meanwhile shop-db changes some pages, and the hypervisor marks each one. Round two sends only the marked pages. That takes less time, so fewer change during it, and each round is smaller than the last.

{{figure: copy-rounds}}

In {{fig:copy-rounds}}, the network copies {{copy_gb_s}}, and shop-db changes a tenth of that. So each round leaves a tenth of the one before. After three rounds {{left_three}} is left. Now freeze shop-db and send that, in {{last_copy_ms}}.

| Option | Verdict |
|---|---|
| Start it there at once, and fetch pages as it asks for them | Works at a cost: a short pause, but its memory is then split over two hosts, and losing either one crashes it |
| Copy in rounds while it runs | Our pick |

A move worker runs this. First it takes room on Host 2, with step 4's conditional write, and saves in the record that shop-db is moving there. So Host 2's agent expects the copy, and knows not to start it. shop-db may be using instructions that only newer processors have, so the scheduler skips hosts without them.

The cost is that shop-db takes room on two hosts until the move ends, and some memory is sent more than once. And the rounds shrink only if the machine changes memory more slowly than we copy it.

shop-db is now frozen on Host 3, and a full copy sits on Host 2. Which one may run?

## Step 10: Switch hosts in one moment {#hand-over}

Host 2 says "I have it all", and the message is lost. Suppose Host 3 gives up and wakes shop-db, while Host 2 starts it too. Now it runs twice. If each waits for the other, it doesn't run at all.

> Think first: shop-db is frozen on Host 3, and Host 2 has a full copy. Messages can be lost. Who decides which one runs?

Let one write decide, as {{fig:switch}} shows. Since step 8, shop-db is on Host 3 with owner number 2.

{{figure: switch}}

1. Host 3 freezes shop-db, and waits until every disk write it has sent is confirmed. A write still on its way would be refused later.
2. The last pages go to Host 2, with what each core was doing.
3. Host 2 says it has everything. It doesn't start shop-db.
4. The move worker changes the record: the host is Host 2 and the number is 3, but only if the number is still 2 and the move is still on.
5. The worker tells Host 2 that shop-db is its own.
6. It opens the volume with 3, so storage now refuses 2 and 1.
7. It wakes shop-db, and the address leads to Host 2.

The fourth is the **commit point**. Before it, shop-db belongs to Host 3. After it, to Host 2, whatever gets lost next.

{{figure: whose-machine}}

Giving up is a write to the same record: "move cancelled", only if the move hasn't happened. So the two can't both succeed. Host 3 asks for it after {{give_up_ms}} of silence. It wakes shop-db only once that write is saved, never because it got tired of waiting.

Now break it at each point.

- If Host 2 dies before it says "I have it all", Host 3 waits, cancels, and wakes shop-db after about {{cancel_ms}} in all.
- If it dies just after, the write still goes through, and shop-db belongs to a dead host. Steps 7 and 8 bring it back from its disk, with a higher number.
- If the move worker dies before the write, Host 3 cancels on its own.
- If the worker dies just after the write, Host 3's cancel is refused. So Host 3 knows the move happened, and tells Host 2. shop-db wakes there after about {{refused_ms}}.
- If Host 3 is marked down in the middle, that raises the number, so the move's own write fails.

Why a number, and not only the host's name? shop-db was on Host 2 once before, with number 1. Anything left over from then is still refused.

The whole pause is about {{pause_ms}}: the last disk writes, the last pages, the record, the volume, and waking up. Open connections live in shop-db's memory, so they survive. The other side sends again whatever got no answer.

The cost is that a frozen machine depends on our database. If the leader dies in the middle, neither write can be saved until a new one is elected. Then shop-db is frozen for a few seconds, and we miss our promise.

If two copies are lost at that moment, it stays frozen until writes work again. This is the one case where an outage of ours stops a running machine. So the worker starts no move while the database is unhealthy, and since each freeze is so short, few machines can be caught.

And if Host 3 loses its cable to us before Host 2 has everything, it can't cancel either. Then steps 7 and 8 start shop-db again from its disk, and its memory is lost.

We can empty one host safely. There are {{hosts}}, and all of them need patches.

## Step 11: Patch every host, a batch at a time {#drain}

Emptying, patching and testing one host takes about {{host_patch_min}}. One at a time, the whole fleet would take {{patch_serial_days}}. That's far too long to leave a security hole open.

> Think first: One host takes over an hour to empty, patch and test, and there are thousands. How do we patch them all, and who goes first?

A repair worker does {{patch_batch}} at a time, and the fleet is done in {{patch_days}}.

To **drain** a host is to send it no new machines and move away the ones it has, one at a time, as in the last two steps. A machine with a local drive needs that copied too, which can take hours, or a restart at a time its owner picks.

Once the host is empty, the worker marks it as patching, then patches it, restarts it and tests it. It will be silent for minutes, so the health checker ignores hosts with that mark. One that doesn't come back goes to repair, and has no machines to lose.

{{figure: next-in-line}}

A patched host comes back empty, so it can take the next one's machines, as in {{fig:next-in-line}}.

Hosts that show faults go first. A host can send every heartbeat on time and still be failing. So its agent also reports errors in its memory, its drives and its network, and how slow storage is.

A host where those are rising is emptied while it still works. Each of its machines pauses for a moment, instead of going down with it.

And a patch can be bad. So the first host is patched alone, then ten, then full batches. If patched hosts do worse than the others, the worker stops and calls a person.

The cost is a short pause for every machine we host, in each round of patches. And a larger batch is quicker, but fills more of the network and needs more empty hosts.

Even this batch needs {{patch_batch}} standing empty, to move machines to. But step 3's packing rule fills every host it can, and leaves none.

## Step 12: Keep empty hosts for a lost rack {#spare-room}

A rack of {{rack_hosts}} loses power, and {{rack_machines}} need a new host now. Best fit has packed every other host tight.

> Think first: A whole rack loses power, and its machines all need a host. Our packing rule filled the others. What should we have done?

Hold back {{spare_hosts}}, kept empty, that Create can't use. That's one rack's worth, plus the batch being patched.

A rack is a **failure domain**: a group of things that fail together. So spread the empty hosts out, at most one to a rack. One empty rack would be a poor choice, since it might be the one that loses power.

{{figure: spares}}

Will the lost machines fit? Every host is the same size, so one empty host can always take a lost host's machines. They fitted together before. So when a rack is lost, the scheduler moves each host's machines together, onto one empty host.

A little room on every host sounds simpler, but a large machine wouldn't fit in any of it.

Patching and failures share the same empty hosts, and patching gives way. When a rack fails, no new host is drained until the spare room is back. A patch can wait a day, and a stopped machine can't.

The cost is {{spare_share}} of the fleet earning nothing. And if two racks fail at once, some machines may not fit. Those stay down, with their disks safe, until we find room. Past two racks, nothing restarts until a person has checked that the fault isn't our own network.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Maya's Create.

{{figure: flow-create}}

Second, a host getting its patch.

{{figure: flow-patch}}

{{fig:stores}} shows what each part keeps, and what a failure can lose.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: a silent host, and the last moment of a move. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "no machine lost" means, how long a move may pause, what survives our own outage |
| 10 | Steps 1 to 4: isolation, save first, pick a host, take the room |
| 15 | Steps 5 to 8: three copies, the disk off the host, a dead host, and one that only looks dead |
| 10 | Steps 9 and 10: copy while it runs, then one write |
| 5 | Steps 11 and 12: patches and spare hosts |

Say early that a silent host may still be running. Many candidates restart its machines and move on, and miss the hardest part.

Expect a push on one of these. Each is answered under Go deeper.

- What if a machine changes its memory faster than you can copy it?
- Your records and the hosts disagree. Who is right?
- Hundreds of hosts go silent at once. Do you restart everything?
- Can one customer still slow down, or spy on, another?

What each level should show:

{{levels}}

## Recap {#recap}

1. Strangers on one server: a hypervisor, and a page table for each machine.
2. A crash halfway through Create: save first, and let the host keep comparing.
3. Wasted gaps: the host left with the least.
4. Two requests for one gap: take it only if it's still there.
5. A lost record: three copies, and two must have every write.
6. A lost disk: storage that any host can reach.
7. A dead host: missed heartbeats, then start again elsewhere.
8. A host that only looks dead: an owner number that storage checks.
9. A planned move: copy in rounds while it runs.
10. Two possible owners: one write decides.
11. A fleet to patch: a batch at a time, and the failing ones first.
12. A lost rack: empty hosts, at most one to a rack.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A machine that changes too fast to copy {#fast-writer}

Step 9 needs each round to be smaller than the last. A busy database may change its memory nearly as fast as we copy it. Then the rounds barely shrink.

{{figure: fast-writer}}

So the move worker sets a limit on rounds. When it's reached, there are three ways on.

- **Slow the machine down** a little at a time, so it changes less. Its owner notices, but the move ends.
- **Start it on the new host and fetch the rest**, called **post-copy**. The pause is short, but until the last page arrives, losing either host crashes the machine.
- **Give up and ask.** Cancel the move, and let the customer pick a time for a restart.

We slow it first, then ask. Post-copy is for a host that is about to fail anyway.

### When the record and the host disagree {#disagree}

Each report can show three kinds of mismatch.

- **The record says run, and nothing runs.** The agent starts it.
- **A machine runs here, and the record says another host.** The agent stops it, then reports it gone, and its room comes back.
- **A machine runs, and there's no record.** The agent leaves it alone and reports it. A person looks, because it might be a customer's only copy of something.

An old list is the risk. An API server that lags may still name this host for a machine that has moved away. So before it starts any machine, the agent has the database's leader confirm the host and the number. Starts are rare, so that's cheap.

If something slips past, storage still refuses the lower number.

### How the address follows the machine {#address}

Each host keeps a map from a machine's address to the host it runs on. When shop-db moves, every host that talks to it needs the new entry, and they don't all get it at once.

{{figure: address-moves}}

For a few seconds, the old host passes messages on to the new one, and tells the sender where shop-db went. If the old host is dead, those messages are lost until the sender's map is updated.

### Hundreds of hosts go silent at once {#all-silent}

One silent host has probably failed. So has one silent rack. But if most hosts go silent together, the likely fault is our own network.

{{figure: all-silent}}

Restarting everything would then be the real disaster. Owner numbers would shut out machines that were working fine. So the checker has a limit of {{silent_limit}}, which is two racks.

It counts before it marks anyone down. Every host that has missed more than one heartbeat counts, and so does every host it marked down in the last few minutes. Hosts being patched don't. Past the limit it marks nobody, and calls a person.

A second view helps that person decide. Storage knows which hosts are still writing. A host that we can't hear, but that storage can, is alive.

### What a neighbour can still do {#neighbours}

Page tables stop Leo reading Maya's memory. Two things get past them.

**Hints.** Two machines on one core share its caches, its small fast memory. By timing his own reads, Leo can guess at what Maya's machine is doing. So two customers never run on the same core at the same time.

**Noise.** A **noisy neighbour** uses so much of the host that the others slow down. Each machine has a limit on its disk and network use, and the agent reports who hits it.

Do we sell cores twice? Not for a machine like shop-db: its cores are its own. A cheaper kind can share cores and take turns, if we say so when we sell it.

Short of cores, machines slow down. Short of memory, they crash, so we never sell memory twice.

### Keep one customer's machines apart {#apart}

Maya later runs two web servers, so that one can fail. If both sit in one rack, one power cut takes both.

So she can ask for **anti-affinity**: keep these on different racks. The scheduler's first pass then drops every host in the other one's rack, when it first places a machine and when it places it again after a failure. It costs some packing, since the tightest host may be ruled out.

### More than one control plane {#more-regions}

One database holds our records easily, so size isn't the reason to split it. But a bad release, or two lost copies, stops every Create and every restart in the region.

So a larger provider cuts the region into cells of a few thousand hosts, each with its own database, scheduler and spares. A new release reaches one cell first. A thin layer in front remembers which cell each machine is in. The cost is room in one cell that another can't use.

### Other ways {#other-ways}

**Keep the memory too.** A second copy of a machine can run on another host, updated many times a second. Then even a sudden failure loses nothing that customers saw. It costs double the memory and some speed, so it's for the few who pay.

**Keep disks on the host.** They're faster, and there's no storage service. But a move must then copy the disk as well, which can take hours, and a dead host takes its disks with it.
