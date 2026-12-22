## The question {#question}

A company runs one large model on thousands of machines. When a new version is approved, every machine needs its file, hundreds of gigabytes of it, within minutes. The file starts out in one store. Get it onto every machine without flooding the network, prove each machine has exactly the right version, and be able to stop one region when it goes wrong.

{{figure: question}}

We'll follow one rollout. The company's assistant is called Curlew, and it runs in {{regions}}: Oslo, Lima, Osaka and Dallas. The store is in Oslo. On Tuesday at 14:00 Curlew 5 is approved, and every machine must move to it from Curlew 4.

Rosalind runs the rollout. We'll watch Lima, and mostly eight of its machines, A to H. For them we'll use a tiny file of four parts, so you can check every count by hand.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the model, and how does a machine hold it? | A model of {{params}} at 8 bits, so {{version_bytes}}. Each machine holds all of it in its accelerators, with no room there for a second version. Its local disk is {{disk_bytes}}. |
| How many machines, how are they laid out, and may all of them hold this model? | {{regions}}, {{region_machines}} in each, in racks of {{rack_machines}}. One store, in Oslo, holds every version. The fleet serves one model, and every machine in it holds the same one. |
| How fast are the links and the disks? | The link from the store into each region keeps {{link_bw}} for this. The store sends up to {{store_bw}}. A machine has {{nic_bw}} each way. Its disks write {{disk_bw}} and read {{read_bw}}. |
| Does the copy share the network with live traffic? | Yes, and users must not notice it. The copy may use up to {{copy_share}} of a machine's link, and live traffic always goes first. |
| How soon must every machine be on the new version, and may we copy it ahead of time? | Within {{target_min}} of its approval. The copy may not start before that, since a file that isn't approved can still change. |
| What does it take to change a machine, and to trust the change? | It answers nobody while it changes: {{finish_warm_s}} to finish the answers it has open and warm up on a few practice ones, plus the time to load. An answer still open after that moves to another machine. A region can spare a tenth of its machines at once. After a stage, watch for {{watch_min}}. |
| How often does a version come, and how different is it? | About {{versions_month}}. Some are trained again from the start, so every byte is new. In most, only a few layers were trained again, about {{changed_share}} of the bytes. Data between regions costs {{cross_price}}. Inside a region it is free. |
| Who decides that a version is good, or that we go back? | The model registry, the list of approved versions. It asks you for a version. You get it onto the machines, prove it's right, and move them to it in stages. |

A few words first. The model's **weights** are its learned numbers, one for each parameter, and the file is nothing but those. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory.

A rack is a cabinet of machines that share one network switch. A **chunk** is a part of the file that can be sent and checked by itself.

So we build four things:

- Get an approved version from the store onto every machine.
- Prove that a machine holds exactly the version it was asked for.
- Move machines to it in stages, and pause one region while the others go on.
- Go back to the version before.

How well? Within half an hour, every machine is on the new version. No link carries more than it must. One slow or broken machine doesn't hold up the rest, and a pause throws away nothing that was copied.

We leave out deciding whether a version is good enough to approve. We also leave out how one machine's download survives a dropped connection or a restart. An agent, a small program on each machine, does that. And we don't make the model server load faster.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{version_bytes}} for one version.** Every machine must receive this much. The rest of the question is how many times each link carries it.

**{{link_bw}} into a region.** This is the narrow way in. It can carry a copy or two quickly, never one for each machine.

{{figure: thin-link}}

**{{floor_s}} to write it.** One machine's disks need this long to take in a version. No way of spreading the file can be faster.

**{{swap_s}} to change.** A machine answers nobody for this long while it moves to the new version. So they can't all change at once.

**{{copy_room_min}} for the copy.** The machines must change in small groups, and we stop to watch how the new version does. Step 7 plans that, and it takes {{change_watch_min}} of the half hour. The copy gets what's left.

Every way of copying below is held against this number.

{{all-numbers}}

## Step 1: Let machines hand the file to each other {#pass-on}

In the simplest design, every machine reads Curlew 5 from the store. Then the link into Lima carries the same file {{region_machines}} times. That takes {{central_h}}.

{{figure: eight-filled@from-store}}

Take our eight machines and the file of four chunks. Say the link into Lima carries one chunk in a turn. Eight machines need 32 chunks, so the last one is filled after turn 32.

> Think first: The link into Lima can carry the file once or twice in good time, not a thousand times. Where do the other machines get it?

They get it from each other. This is **peer-to-peer distribution**: a machine that has the file sends it to one that doesn't.

Machine A reads the file from the store. A then hands it to B. Now two machines have it, and each hands it to one more. The number of filled machines doubles every round.

{{figure: eight-filled}}

The link into Lima carried four chunks, not 32, and all eight machines are filled after turn 16. At real size a round takes {{floor_s}}, the time one machine's disks need. All of Lima is done in {{one_by_one_min}}.

Someone has to say who hands to whom. A *coordinator* does, one small service in each region.

| Option | Verdict |
|---|---|
| Every machine reads from the store | Breaks: {{central_h}}, and sending each machine outside Oslo its own copy costs {{pull_bill}} |
| A bigger store | Breaks: the link into Lima is the narrow part, and it still carries every copy |
| A shared cache in each region, on {{cache_nodes}} | Breaks: the link carries one copy, but filling Lima from so few servers takes {{cache_min}}, longer than the whole rollout may |
| A shared cache in each region, on {{cache_fit}} | Works at a cost: fast enough, but every region must buy them, and they sit idle between rollouts |
| Machines hand the file to each other | Our pick: one copy on the link, for {{once_bill}}, and nothing to buy |

A cache here is a few servers that keep one copy near the machines that want it. It's a good answer for a small region.

The cost is that every serving machine now also sends. They depend on each other, and each now hands out the company's weights. So only this fleet's machines may connect, and each proves itself with a key of its own.

We're still too slow. {{one_by_one_min}} is well over the {{copy_room_min}} the copy has. In each round, a machine sends to just one other. Is that all its link can do?

## Step 2: Feed three machines at once {#how-many}

Handed to one machine at a time, the copy takes {{one_by_one_min}}, and it has {{copy_room_min}}. Yet most of every link sits idle. A machine takes the file in at {{disk_bw}}, as fast as its disks write. It may send {{send_bw}}.

> Think first: A has the whole file. How many machines should it feed at the same time?

Divide what one machine may send by what one can take in. {{send_bw}} over {{disk_bw}} is a little over three, so one machine can feed {{feeds}}, each at full speed. That number is the **fan-out**: how many others one machine feeds at the same time.

{{figure: three-lines}}

Fewer than three leaves the link idle. More than three splits it, so each machine is fed below the speed of its disks. A reads each chunk from its disk once and sends it to all three, so its disk isn't a limit.

Back to the eight machines, where one can send three chunks in a turn. A has the file after turn 4. It feeds B, C and D together, and they're done after turn 8. Those four then have plenty of room to feed the last four, done after turn 12.

| Option | Verdict |
|---|---|
| One at a time | Works at a cost: simple, but it takes 16 turns, and at real size it misses the time the copy has |
| Three at once | Our pick: 12 turns |
| Everyone who asks, all at once | Breaks: A's link is shared by seven, so it takes 14 turns. At real size, A alone would feed Lima for {{all_at_once_h}} |

The copy may take up to {{copy_share}} of a machine's link, which could slow down real users. So it travels in a low-priority class, and the network always sends live traffic first.

At real size the number of filled machines now grows four times over each round. Lima takes {{three_min}}, still over the {{copy_room_min}} it has. Look at B: it holds chunks of the file from turn 5, and sends nothing until turn 9.

## Step 3: Pass each chunk on as soon as it lands {#pass-chunks}

Lima takes {{three_min}}, and the copy has {{copy_room_min}}. But one machine can write the whole file in {{floor_s}}. The rest is waiting. In each round, machines wait for the complete file before they send any of it.

{{figure: when-ready@whole}}

> Think first: B has chunk 1 of four. What should it do with it?

Send it on at once.

So far a chunk was only a way to count. Now we really cut the file, into chunks of {{chunk_bytes}}, about {{chunks}} in all. A machine sends each chunk on as soon as it has it, while the next one is still arriving. This is **pipelining**: sending a chunk on as soon as it lands.

{{figure: when-ready}}

Now A feeds B, C and D. B feeds E, F and G, and C feeds H. A has chunk 1 after turn 1, C after turn 2, and H after turn 3. The other three chunks follow close behind, so H is done after turn 6, not 12.

Each machine now has one parent, the machine that feeds it, and up to three children, the machines it feeds. Drawn out, that's a tree with A at the top.

How far behind does the last machine run? One chunk takes {{chunk_hop_ms}} to receive and check. Step 4 makes our tree a little deeper, {{levels}} in all, so the last machine runs {{lag_s}} behind A. All of Lima is ready in {{tree_s}}.

That's within a second of what one machine's disks allow, so no other plan can do much better. It also leaves most of the {{copy_room_min}} for things to go wrong. Smaller chunks would only shorten a wait that is already half a second.

The cost is that every machine now waits on the ones above it for the whole copy, not just for one round. The coordinator has to keep the tree in good shape. And we drew this tree without looking at where the machines stand.

## Step 4: Enter each rack once {#racks}

Our tree wastes a network that live traffic needs. A to D share one rack, and E to H share another. Of the seven hand-overs in our tree, four go from one rack to the other.

{{figure: two-racks@any-order}}

Traffic between racks crosses the *spine*, the shared network that joins them. It carries only half of what all the machines could send together. In a big region nearly every hand-over would cross it, and they'd take {{spine_any_pct}} of it.

> Think first: A to D share a rack, and E to H another. Who should feed E, F, G and H?

One machine in each rack is fed from outside, and the rack does the rest. Such a plan is **rack-aware**: it knows which rack each machine is in, so the file enters each rack once.

{{figure: two-racks}}

Each rack has a first machine. It feeds one machine beside it, and the first machines of two other racks. The machine beside it feeds the other two.

So A feeds B, and E in the other rack. B feeds C and D. E feeds F, and F feeds G and H. One hand-over crosses, not four.

H is now done after turn 7, one turn later than before. In the real Lima, that extra depth costs a fraction of a second. In return, the spine carries {{spine_rack_pct}}, a quarter of what it did.

Could the store feed one machine in every rack instead? No. The link into Lima would then carry the file once for each rack, and there are hundreds.

The cost is that the coordinator must know which rack every machine is in, and the tree is a little deeper, {{levels}} from top to bottom. It also means that about half of Lima hangs below each rack that A feeds. What if the first machine of one of them is slow?

## Step 5: Move machines away from a slow one {#slow-machine}

E's disk is failing, and E runs at a quarter of its speed. It passes every health check, because it still answers. But F, G and H can't have a chunk before E does. So H finishes after turn 19, not 7.

{{figure: slow-e@waiting}}

> Think first: F, G and H all see their chunks arrive slowly. Which of them should change parent, and who decides?

A machine that is slow but not dead, so others wait for it, is a **straggler**. The trouble is finding which one it is. F, G and H are slow too, but only because they're waiting.

So let one place look at all of them: every machine reports each second how fast it is filling. The coordinator looks for a slow machine whose own parent is fine. That one is the cause, and the slow ones below it are only waiting.

A machine can also fill well and send badly. So when several machines fed by one parent are all slow, the parent is the cause, however healthy it looks.

Then the coordinator moves the cause's children, and nobody else. Every machine has a second parent from the start. It isn't below the first, and it has room for one more, as a machine at the bottom does. The slow machine keeps filling, but it feeds nobody for the rest of this rollout.

{{figure: slow-e}}

By the end of turn 5, E has one chunk where B has all four. The coordinator sees that A is fine and E is not. It moves F to D, which feeds nobody yet.

F gets a chunk a turn from turn 6, and is done after turn 9. G and H never move, and are done after turn 10. E itself is done after turn 17.

In the real Lima the coordinator compares speeds over {{detect_s}}, so the region is ready in about {{moved_s}}.

| Option | Verdict |
|---|---|
| Wait for it | Works at a cost: about {{behind_slow}} finish at its pace, after {{slow_min}}. That's nearly all of the {{copy_room_min}} the copy has, and a slower machine misses it |
| Each machine leaves its parent when it's fed slowly | Works at a cost: G and H leave too, though F is healthy. In a big region hundreds move at once. If each waits a random time first, fewer move together, but every move comes later |
| Any machine asks any other for any chunk | Works at a cost: one slow machine hardly matters. But chunks cross between racks at random again, and nobody can say when the last machine is done |
| The coordinator finds the cause, and moves only its children | Our pick |

A dead parent is simpler. It stops answering, so its children turn to their second parents by themselves.

The cost is a plan of second parents to keep, and a report from every machine each second. The copy is now fast, whatever one machine does. But are the bytes that reach H the ones the model team made?

## Step 6: Check every chunk before passing it on {#check}

A fault in B's memory changes a few bytes of chunk 3, just before B sends it. C and D take it. In a big region, so does everyone below them. The file has the right size and it loads, and the answers are quietly wrong.

{{figure: bad-chunk@at-the-end}}

> Think first: B passes on a damaged chunk 3. Where should it be caught, and what should C ask for?

Catch it at C, before C keeps it. For that, C has to know what chunk 3 should be.

The *publisher* is the program that puts a version in the store. It writes a list of the version's files, with a cryptographic hash of every chunk. A hash is a short fingerprint, and it changes if any byte does.

Then the publisher signs the list. Any machine can check the signature, but only the publisher has the key that makes it. That list is a **signed manifest**.

The manifest has a hash of its own, and we use that as the version's ID. So one ID stands for exactly these bytes. The registry approves that ID, and the machines are asked for it.

A machine checks three times:

1. Before it starts, it fetches the manifest, and checks its ID and its signature.
2. For each chunk, it works out the hash as the chunk lands. Only a chunk that matches is kept and passed on.
3. At the end, when every chunk on its disk has matched, it writes a *ready mark*, last of all.

The model server loads only a version with that mark. It checks each chunk once more as it reads it, in case one went bad on the disk.

{{figure: bad-chunk}}

So C works out the hash of chunk 3, and it doesn't match. C drops the chunk, asks its second parent, A, for that one alone, and reports B. D does the same. Two chunks are sent again, not eight, and nothing wrong goes further down.

After a second bad chunk from B, the coordinator moves C and D to A for good. B feeds nobody. It's also taken out of service for repair, because faulty memory would spoil its answers too.

| Option | Verdict |
|---|---|
| Trust the network's own checks | Breaks: they show the bytes didn't change on the way, but B sent wrong bytes, and those arrived perfectly |
| One hash for the whole file, checked at the end | Works at a cost: no wrong file is loaded. But C and D find out last, copy all four chunks again, and can't say who did it |
| A signed list, with a hash for each chunk | Our pick |

The cost is {{hash_cores}} busy on each machine during the copy, and twice as many while it loads, since disks read twice as fast as they write. And the publisher has a key to guard.

By 14:01, every machine in Lima but two holds exactly Curlew 5. E is catching up, and B is out for repair. That doesn't mean Curlew 5 is any good.

## Step 7: Copy everywhere, then switch in stages {#waves}

A machine can't hold two versions, so it answers nobody for {{swap_s}} while it changes. It finishes its open answers, loads the new version from its disk, and warms up. If all of Lima changes at 14:01, Lima answers nobody. And if Curlew 5 is bad, every user meets it.

> Think first: Every machine has Curlew 5 on its disk. When does each one start to serve it?

Split the two. Copying is safe to do everywhere at once, because a version on the disk changes nothing for users. Changing what a machine serves is the part that needs care, so we do that in stages.

First one rack changes. It's the **canary**: a small group that gets a change first, to meet trouble before the rest. Then a tenth of the region changes. Then the rest follow, a tenth at a time.

A *controller*, one service for all regions, sets these stages, and they're the same in every region. Each region's coordinator changes its own machines and watches them for {{watch_min}}. It watches after the rack, after the tenth, and once at the end.

What does it look at? It compares the machines on Curlew 5 with those still on Curlew 4 in the same region. They must answer as fast, with no more errors, and no more empty or broken answers. At the last watch nobody is on Curlew 4, so it compares with that morning's numbers instead.

A machine that has just changed is slower at first, because its caches of recent prompts are empty. So its speed in the first minute isn't counted.

{{figure: half-hour}}

Lima has its copy by 14:01. Its first rack is on Curlew 5 at 14:02, and is watched until 14:06. By 14:07 the next {{tenth}} have changed, and they're watched too.

The last nine groups follow with no wait between them. Each starts once the one before it answers again. The comparison keeps running all the while, and a bad result pauses the region at once.

With a last watch, the rollout takes {{rollout_min}}. That leaves {{slack_min}} of the half hour, enough for about two more changes.

Is one rack enough to judge by? It is for a version that can't load, or that crashes. A rare fault needs more answers to show.

Say Curlew 5 leaves {{rare_share}} of its answers empty. The rack gives {{rack_answers}} in one watch, so about {{rack_rare}}, and it may well give none. A tenth of the region gives {{tenth_answers}}, and about {{tenth_rare}}. That stands out if Curlew 4 hardly ever does it.

An answer that reads well and is wrong passes both checks. People have to find that, and it takes them longer than {{watch_min}}.

| Option | Verdict |
|---|---|
| Everything at once | Breaks: no region answers anyone while it loads, and a bad version reaches all users |
| One region after another | Breaks: a bad version stays in one region, which is worth having. But it takes {{by_region_h}} |
| Stages inside every region, all regions side by side | Our pick: it fits, and each region is judged on its own |

Our pick gives something up. If a fault shows only after the last watch, it's in all four regions by then.

The rollout doesn't wait for a region's last few machines, such as E. Up to {{late_ok}} may be late, and they catch up later.

The cost is that two versions answer side by side until the end. Each region needs a tenth of its machines to spare, so we don't start at the busiest hour.

And at 14:09, while the tenth is being watched, Lima's machines on Curlew 5 begin to answer slowly. The other regions are fine.

## Step 8: Pause one region, and delete nothing {#pause}

Lima must stop at 14:09, and Oslo, Osaka and Dallas must go on. Whatever Lima has copied and checked, it should still have when it starts again. Suppose a pause came during the copy, and cleared what had landed. All of it would be fetched again.

{{figure: chunks-held@cleared}}

The coordinator tells machines to pause or go on by sending them orders. An order can be held up on the way, so an old "go on" may arrive after a newer "pause".

> Think first: Lima has to stop now, and go on later. What does each machine keep, and how can it tell that an order is an old one?

A pause is a stored order, not a stopped program. The *rollout database* keeps one row for each region. The row holds the region's state, and an order number that goes up by one with each order.

When the comparison goes bad, Lima's coordinator writes the pause itself. Rosalind can write one too, through the controller. The write goes through only if nobody has changed the row since it was read, so two orders never share a number.

Machines finish the chunk or the change they're in, then start nothing new. Nothing is deleted, and each machine stays on the version it has loaded.

{{figure: chunks-held}}

Say the pause had come during the copy, after turn 4 of step 4's healthy run. The eight machines would hold 18 of their 32 chunks. Going on, they would fetch only the other 14.

It really came at 14:09, as order 7. Lima stays with {{on_new}} on Curlew 5 and {{rest_machines}} on Curlew 4.

The slow answers must stop too. So the coordinator takes the tenth it was watching out of service. A region can spare that many, and the other machines answer their users.

Rosalind finds an old setting on some of Lima's racks, one that Curlew 5 doesn't suit. The first rack didn't have it, which is why its watch passed.

The new setting suits both versions, so it goes on every rack that has the old one. Then order 8 says go on. The tenth serves again, and Lima watches it from the start. Nothing is copied.

An order can also get lost. So the reply to each machine's report repeats the current one, and a machine that missed it hears within a second or so. A machine that can't hear its coordinator starts no change.

{{figure: late-order@sent}}

Now the late order. Say Lima has to pause once more, with order 9, and one machine hears 9 before 8. The late "go on" must not undo the pause.

So a machine refuses any order with a number lower than the highest it has seen, and it keeps that number on its disk. A number used this way is a **fencing token**.

{{figure: late-order}}

The cost is that Lima runs two versions with no machines to spare until it goes on, and misses the half hour. By the evening Curlew 5 is everywhere. On Thursday, the registry wants Curlew 4 back.

## Step 9: Keep the last versions on the disk {#go-back}

On Thursday, people find that Curlew 5 gives wrong advice about refunds. All {{machines}} must return to Curlew 4. If we deleted it, they need a new copy, through the same store and links, at the worst moment.

{{figure: one-inside@serving}}

> Think first: The registry wants Curlew 4 back on every machine. Where does each one get it from?

From its own disk. We keep the last {{keep_versions}} on every machine, already checked, with their ready marks. A **rollback**, going back to a version that ran before, is then only a change of what each machine serves.

{{figure: one-inside}}

It runs a tenth of each region at a time, all regions together. There is no watching between, since we know how Curlew 4 behaves. Lima goes back in ten changes of {{swap_s}} each, so {{back_min}}, and the other regions do the same at the same time.

If the bad advice does serious harm, the registry may ask for larger groups. Going back is then faster, with fewer machines left to answer.

A region that pauses late needs this too. If more machines have changed than it can spare, they go back to the old version, a tenth at a time.

| Option | Verdict |
|---|---|
| Delete the old version, and copy it again if needed | Works at a cost: the copy itself adds only {{tree_s}}. But going back now needs the store and the links to be well |
| Keep the old version in the accelerators too | Breaks: there's no room there for a second version |
| Keep the last few on the disk | Our pick |

A chunk can go bad while it sits on a disk. So the agent on each machine reads the kept versions again, slowly, all the time. A bad chunk is fetched from a neighbour long before anyone needs it. The version that is serving and the one before it are never deleted.

The cost is disk. With a new version on its way, the kept ones and the new one take {{kept_bytes}}, {{disk_pct}} of the disk.

Next week Curlew 6 is approved. It's Curlew 5 with a small change, and we're about to copy all of it.

## Step 10: Move only the chunks that changed {#changed}

No link may carry more than it must. In Curlew 6 only a few layers were trained again, {{changed_bytes}} of Curlew 5's {{version_bytes}}. Yet we'd send all of it across every link, and keep it all again on every disk.

> Think first: Most of Curlew 6 is the same as Curlew 5. How does a machine know which chunks it already has?

Name each chunk by its hash, not by its place in a file. This is **content addressing**: the same bytes always have the same name, whichever version they came with. A machine reads Curlew 6's manifest, sees which names it already has, and asks only for the others. The publisher uploads only those too.

That only works if we cut in the right places.

{{figure: new-cuts@every-so-many}}

In our small file only chunk 1 was trained again, the table of words the model knows. It also grew by a few rows, which pushes along everything after it. Cut every so many bytes, the file now makes four chunks and a short fifth. All five hold different bytes from before, so all five move.

{{figure: new-cuts}}

The weights are many *tensors*, blocks of numbers, laid end to end. So each tensor starts a new chunk, and a long one is cut from its own start. Chunks are no longer all one size.

Now only the table's two chunks are new, a full one and a short one. The other three keep their names.

For the real Curlew 6, Lima is ready in {{changed_s}}. The link into each region carries {{changed_bytes}}, which costs {{changed_bill}} where a whole version costs {{once_bill}}.

The large saving came in step 1. What this saves is traffic and disk. If every version is a small change to the one before, the kept ones and a new one fit in {{kept_changed}}, not {{kept_bytes}}.

A file of the differences between two versions is small too. But it helps only a machine that has exactly Curlew 5, so each pair of versions needs its own.

The cost is care when deleting: a chunk may go only when no kept version lists it. And a version trained from the start shares nothing, so it still moves whole. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The eight machines went from 32 turns to 6. We gave one back to keep the copy off the network between racks.

{{figure: five-ways}}

First, Curlew 5 on an ordinary rollout, from its approval to every machine in Lima.

{{figure: flow-rollout}}

And the pause in Lima, which the other regions never notice.

{{figure: flow-pause}}

Three things are kept. The rest can be worked out again.

{{figure: kept-where}}

## In the interview {#interview}

Start from the link into one region, and count how many times it carries the file. That one sum rules out the store and leads you to the machines. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the file, the fleet, the links, the half hour, and how machines change |
| 13 | Steps 1 to 4: machines feed each other, three at once, chunk by chunk, by rack |
| 9 | Steps 5 and 6: a slow machine, a damaged chunk |
| 11 | Steps 7 and 8: stages, watching, pausing one region |
| 6 | Steps 9 and 10: going back, and moving only what changed |

Say early that copying and changing over are two separate things. Many people roll out both together.

Go deeper answers the pushes that usually follow.

What each level should show:

{{levels}}

## Recap {#recap}

We filled the same eight machines again and again, then changed them over with care.

1. A link that would carry a thousand copies: bring in one, and let machines hand it on.
2. Links mostly idle: feed three at once, from what one may send and what one can take in.
3. Machines waiting for whole files: pass each chunk on as it lands.
4. A shared network filled by the copy: enter each rack once.
5. One slow machine with many below it: find the cause, and move only its children.
6. A chunk damaged on the way: check each one against a signed list before passing it on.
7. A region that would go silent, or serve a bad version: copy everywhere, change in stages, and watch.
8. One region in trouble: a stored, numbered order to pause, with nothing deleted.
9. A bad version found late: go back from the machine's own disk.
10. A small change sent whole: name chunks by their hash, and move only new ones.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Why not let machines trade chunks freely {#swarm}

Many people's first answer is a **swarm**: machines trading chunks freely, each asking anyone who has one. Each machine asks for the rarest chunk first, so no chunk is ever held by just one of them for long.

It has real strengths. Nobody plans a tree, a slow machine hardly matters, and machines may come and go. It's the right choice when the senders can't be relied on, such as people's own computers.

Here it buys little, since our tree is already within a second of what the disks allow. In return, chunks would cross between racks at random, unless each machine is told to prefer its neighbours. And the last machine's finish is hard to predict, when our rollout waits for it.

### When the coordinator dies, or is only slow {#coordinator}

Chunks keep flowing when Lima's coordinator dies, because each machine knows both its parents. What stops is new plans and new changes. A spare takes over within seconds.

How does the spare know it may? The coordinator holds a **lease**, a right to act that runs out unless it's renewed, in the rollout database. When it runs out, the spare takes it, and with it a term number one higher. Every plan and every order carries that number.

The old coordinator may only have been slow, and still think it's in charge. So a coordinator checks its lease before it starts any change. And a spare tells every machine its new number before it changes any.

From then on they refuse the old one, and so does the database. A machine compares the term number first, then the order number.

The spare reads Lima's row before it does anything. If Lima is paused, it stays paused. If a stage was being watched, the watch starts again, which costs a few minutes.

The rollout database keeps copies in several regions, so losing one doesn't lose the orders. What if Lima can't reach it? Its coordinator can't renew the lease, so it starts no change, and Lima stands still. And if the controller is down, a region can still pause, since its coordinator writes that itself.

### When the first machine or a rack switch fails {#first-machine}

A can die too, and A is the only machine reading from the store. B and E lose their parent at once.

{{figure: a-is-gone}}

Every machine is below A, so B's second parent is the store itself. E's is B. B holds two chunks, asks the store for the other two, and feeds E.

Only what no living machine holds is fetched again. So chunk 3, which only A had, crosses the link twice.

When a rack's switch dies, its machines are cut off, and can't serve either. The racks it fed turn to their second parents, which are in other racks. The dead rack's machines count as late, and up to {{late_ok}} in a region may be. If it was the first rack to change, that stage fails, and the coordinator picks another rack and starts the stage again.

### Machines that were off, and a newer version {#late-machines}

A machine that starts up asks its coordinator which version the region is on. It fetches what it lacks from its neighbours, checks it, and only then serves. So a machine that slept through Tuesday never answers with Curlew 4 on Wednesday.

What if Curlew 6 is approved while Curlew 5 is still rolling out? The older rollout stops where it is. The newer one starts from its first rack, with watches of its own. The chunks they share are already on the disks.

### Faster links, bigger models, other chunk sizes {#faster}

Links twice as fast change little. Each machine could feed about six, but the disks still set the time. To gain, a machine would take chunks into memory, pass them on, and let the disk catch up. The ready mark must still wait for the disk.

A model twice as large takes twice as long to copy, and to load. The load hurts more, since it's paid at every one of the eleven changes.

Very small chunks make a long manifest and a great many requests. Very large ones share less between versions, and a bad one costs more to send again. At {{chunk_bytes}} neither matters much.

### Who may ask a machine for weights {#who-may-ask}

Every serving machine now hands out the company's most valuable file. So both ends of each connection prove who they are, with a key that the fleet issued. Knowing a chunk's hash is not permission, since manifests may leak.

In this fleet, every machine may hold the one model. If some may not, for example when two teams share machines, the coordinator gives out a signed pass that names one machine and one version. Every sender checks the pass and that the version lists the chunk. It answers a refused machine the same way whether or not it holds the chunk.

### What one rollout costs {#bill}

{{figure: where-it-goes}}

If every machine read from the store, one rollout would cost {{pull_bill}}. With one copy a region it's {{once_bill}}, and for a small change {{changed_bill}}. Even if every version were new throughout, that's {{month_bill}}.

What's left is time. While machines change they answer nobody, and across the fleet that's worth {{idle_bill}}. The machines are already paid for, so it's serving time lost, not a new charge.

To shorten it, a machine can read the next version into its main memory while it still answers with the old one. Copying it from there to the accelerators is much faster than reading a disk. It needs main memory for a whole second version.
