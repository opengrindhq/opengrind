## The question {#question}

An institute has thousands of machines in one hall, wired together. Each machine is called a node. Mira simulates a hurricane on {{run_nodes}} at once, for about three days. The nodes work in step, and each needs its neighbours' results several times a second.

Other scientists want nodes too, for small jobs and large ones. Design the system that runs all of their jobs.

{{figure: question}}

Here's one problem to keep in mind. Mira's program saves its state as it goes. Each time, every node writes one file into a new folder. Then one node dies, and everything stops.

The disk now holds the two folders in {{fig:half-folder}}. Each has 500 files. Which one would you restart from, and how sure are you? Step 9 answers it.

{{figure: half-folder@from-outside}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the cluster, and how big is one job? | {{nodes}}, all alike. Jobs take from one node to more than a thousand. A typical large one takes {{run_nodes}} for three days. |
| Do jobs share a node? | No. A job gets whole nodes, and has them to itself until it ends. |
| Can a job run on fewer nodes than it asked for? | No. Its model is cut into exactly that many pieces. |
| Do people know how long a job will run? | Roughly. Every job states a time limit, and is stopped when it gets there. |
| Can the programs save their own state? | The long ones can, when asked. You decide when, where, and which copy to trust. |
| What does a project get? | A budget of node-hours for the year. One node held for one hour is one node-hour. It must not overspend. |
| What must never happen? | Two jobs on one node. And someone publishing from half a result. |

So the system has five jobs:

- Take a job that says how many nodes it needs, its time limit and its project. Start it only when every node is there.
- Let the nodes of one job swap data quickly while it runs.
- Bring a job back after a node fails, a few hours behind at most.
- Mark a result finished only when all of it is there, and let another job wait for that.
- Track what each project uses, and stop it at its budget.

About {{jobs_per_day}} are sent in. Most are small.

We're not building the simulations themselves, jobs that grow or shrink while they run, or machines rented from a cloud.

## The numbers that matter {#numbers}

**{{one_node_years}}** is how long Mira's run would take on a single node. So one job must run on hundreds of nodes at once.

**{{run_fail_pct}}** is the chance that her run loses a node before it ends. So recovery isn't a rare case to add later. It's part of the main design.

**{{save_min}}** is what it costs to save her whole run once. While it saves, it stands still. That decides how often it can.

{{all-numbers}}

## Step 1: Cut one simulation across many nodes {#split}

On one node, Mira's hurricane would take {{one_node_years}}. Its model wouldn't fit in that node's memory either.

> Think first: The storm is cut into tiles, one on each node. What must a node have before it can work out the next step?

Cut the map of the storm into tiles, and give each of the {{run_nodes}} one tile. Every tile is a grid of small cells, each with its own wind, heat and rain. All the tiles move forward together, one small step of time after another.

But the weather in a cell depends on the cells around it. At a tile's edge, some of those are on another node. {{fig:edge-cells}} shows it with eight cells on two nodes.

{{figure: edge-cells}}

Each cell becomes the average of itself and its neighbours.

Node 1's last cell holds a 2. The cell to its left holds a 2, and the one to its right holds an 8. So it becomes (2 + 2 + 8) / 3, which is 4. But that 8 is on Node 2, and has to be sent over first.

So at every step, each node sends its edge cells to its neighbours and takes theirs. This is a **halo exchange**. A node can't finish its step until its neighbours' edges are in.

In {{fig:lockstep}}, Node 3 is slow once. Nodes 2 and 4 wait for it. A step later, Node 1 waits too, though it never talks to Node 3.

{{figure: lockstep}}

So the whole run is as slow as its slowest node. And if one node stops, its neighbours wait, then theirs, until all of them do. That shapes every step from here.

For now, Mira has a list of nodes and a script that starts her program on each one. Ravi, who simulates fusion, has a list too.

## Step 2: Write down who holds each node {#record}

Nodes 1 to 300 are on both lists. Both scripts start there. On those nodes, two programs share one machine, so each runs at half speed. And every other tile waits for them.

> Think first: Mira and Ravi landed on the same nodes. Who should hand out nodes, and what do they have to write down?

So nobody starts a program by hand any more. Mira sends a job instead: her program, how many nodes it needs, a time limit, and the project that pays.

```json
{"program": "storm", "nodes": 500, "limit_hours": 84, "project": "Storm"}
```

She expects about three days, and states a limit of {{limit_h}} to be safe.

A job service checks that she belongs to the project. It saves the job in a database, the job store, where the job waits in line. The store also has a row for each node, saying which job holds it.

Then one program, the controller, hands out nodes. It reads the line and the free nodes, and writes a grant: this job, on these nodes. On every node runs a **node agent**, a small program of ours. It starts only what the store grants to its node, and it stops a job that reaches its limit.

A node is free again only when its agent has confirmed that the program is gone.

{{figure: first-grant}}

| Option | Verdict |
|---|---|
| The controller keeps the free nodes in its own memory | Breaks: after a restart it has forgotten every grant, and hands out nodes in use |
| Each free node takes the next job from the line | Breaks: a node can only take a job for itself, and Mira's needs 500 nodes to take the same one |
| One store holds the grants, and one controller writes them | Our pick |

One controller is enough: {{jobs_per_day}} is one every few seconds. And because it sees every node, it can plan for all of them.

The cost: no new job starts while the controller or the store is down, so a second controller stands by. Jobs already running need neither, and carry on.

For now, the line is strict: first come, first served, and nobody passes. A one-node job starts on the first free node. Mira's needs {{run_nodes}}, and they don't come free together.

## Step 3: Grant a job all its nodes or none {#whole}

Before the real thing, Mira tries her program on a small cluster of eight nodes. Her test run, M, needs six. Ravi's test run, R, needs six too. Nodes come free one by one, and each run takes what it can.

> Think first: Two jobs need six nodes each, and nodes come free one by one. What may a job hold while it waits?

{{fig:two-jobs}} shows where that ends. M holds four nodes and R holds four. Neither can start, and neither lets go. This is a deadlock: each holds what the other is waiting for.

{{figure: two-jobs}}

Giving the nodes back after an hour doesn't help. Both start taking again, and the hour is wasted. Nor does starting on four. The missing tiles never send their edges, so the four stop at the first step.

So a job never holds part of what it needs. The controller gives it nothing until enough nodes are free for all of it. Then it grants them in one transaction, a write that changes all of the job's rows or none.

```sql
-- inside one transaction: grant M its six nodes
UPDATE nodes SET held_by = 'M'
WHERE id IN (1, 2, 3, 4, 5, 6) AND held_by IS NULL;
```

If six rows changed, the controller commits. If fewer did, it rolls the write back, and M holds nothing.

Starting every piece of a job together, or none of them, is **gang scheduling**. If one node then fails to start its piece within a few minutes, the whole grant is taken back the same way.

This also changes the line. M now holds nothing while it waits. Under the strict rule of step 2, any free nodes would stand idle until there are six. So we drop that rule: a later job that fits may start while the first one waits.

That keeps nodes busy, but it opens a hole. Every time a few nodes come free, a small job takes them. Six at the same moment may never come.

## Step 4: Give the large job a start time {#reserve}

M is first in line. Job A leaves nodes 1 to 3 at hour 2, and a four-hour job takes them. Job B leaves nodes 4 to 6 at hour 5, and another job takes those. M is passed every time.

> Think first: M is first in line and small jobs keep taking the free nodes. How do we make sure it starts, and can we say when?

{{figure: hours@passed}}

A higher priority won't help. M is already first. What it lacks is six free nodes at one moment.

But every running job is stopped at its time limit. So the controller knows the latest hour each node will be free. A's limit ends at hour 2, B's at hour 5, and the last two nodes are free from hour 9. The first hour with six free nodes is hour 5.

So it promises nodes 1 to 6 to M from hour 5. This is a **reservation**. No other job may hold those nodes at that hour. Only the first job in line gets one, and Mira sees her start time at once.

{{figure: hours@promised}}

| Option | Verdict |
|---|---|
| Let any job that fits pass M | Breaks: smaller jobs keep arriving, so M can be passed for ever |
| Go back to letting nobody pass | Works at a cost: M starts, but every node that comes free stands empty until then, even ones M won't use |
| Stop smaller jobs to make room | Works at a cost: M starts now, and the stopped jobs lose their work. Keep it for a real emergency |
| Promise M certain nodes from a certain hour | Our pick |

The controller works the time out again whenever a job ends early, and M's start moves forward. A node that breaks can still push it back.

The cost is the dashed box in the picture. Nodes 1 to 3 come free at hour 2, and stand empty until hour 5.

## Step 5: Run short jobs in the gap {#fill}

That gap is three nodes for three hours. It wastes 9 node-hours for one start, while short jobs wait in line.

> Think first: Three nodes are empty until hour 5. Which waiting jobs may use them?

Any job that will be gone by hour 5. This is **backfill**, and the controller makes one check. The hour a job would start, plus its time limit, must not go past the promised hour.

Three jobs are waiting at hour 2:

- P needs two nodes for three hours. It ends at hour 5, so it goes in.
- S needs one node for two hours. It ends at hour 4, so it goes in too.
- Q needs one node for four hours. It would end at hour 6, so it waits.

{{figure: hours@filled}}

P uses 6 of the gap's 9 node-hours and S uses 2, so only 1 is wasted. And M still starts at hour 5.

Why not let in Q, if jobs like it usually finish early? The one time it runs long, six nodes stand waiting for it. A stated limit is different: the node agent stops the job at that hour, whatever happens. So the check rests on something we enforce.

The cost: it's only as good as the limits people state. Most state too much, to be safe, so jobs that would have fitted are turned away. And the gap can cost M an early start. If B ends at hour 4, P still holds two of M's nodes until hour 5.

Hour 5 comes, and M starts whole. A week later, Mira's full run waits in the real line and starts the same way, on {{run_nodes}}. Now they have to talk.

## Step 6: Swap edges faster than we compute {#network}

Working out one step takes a node {{compute_ms}}. Swapping its edges over an ordinary network takes {{swap_slow_ms}}. More than half of the run would go on waiting.

> Think first: A step takes {{compute_ms}} to work out and {{swap_slow_ms}} to swap. What would you change?

More nodes won't fix it. Cut a tile in half, and there's half the work, but its edges shrink by only a quarter.

Swapping every tenth step won't either. A cell ten away can matter by then, so each strip must be ten cells deep. That's ten times the data, a tenth as often.

A good program works out the middle of its tile while the edges travel. That hides a short swap. Here the swap takes longer than the whole step, so the node still waits.

So we need a faster network, and there are two gains to make. The first is the link. A network built for this carries twenty times as much, and the same swap takes {{swap_fast_ms}}.

{{figure: step-time}}

That counts only the wire. The second gain is the copying. On an ordinary network, the operating system also copies each message on both sides. At the new speed, that would keep processors busy that should be simulating.

With **RDMA**, remote direct memory access, the network card does the move by itself. It takes the edge cells from one node's memory and puts them straight into the neighbour's.

{{figure: two-paths}}

Edges go straight from neighbour to neighbour. They never pass through the controller or a shared disk, where every node would queue at every step. When the controller has a choice, it picks nodes close together on this network.

The cost: this network is a large part of the cluster's price. And a program must set aside the memory it shares before it starts.

Every node now leans on its neighbours, several times a second. So what happens when one goes?

## Step 7: Notice a dead node and restart the run {#notice}

One node fails about once in {{node_life}}. But among {{run_nodes}}, one fails every {{run_gap_h}}, so the chance that a three-day run loses one is {{run_fail_pct}}. At hour 42, counted from its start, Mira's run loses Node 317.

> Think first: Node 317 dies at hour 42. What do the other 499 nodes do, and who tells them to stop?

They don't crash. They wait for edges that will never come. From outside, they look busy.

So every node agent sends the controller a **heartbeat**, a short "still here", every {{beat}}. After {{lost_after}} without one, the controller calls the node lost.

{{figure: silent-node}}

Can a new node just take its place, while the rest carry on? No. The tile, as it was at hour 42, was only in Node 317's memory. So a new node has nothing to go on from, and all the pieces have to go back to a moment they share.

Each start of a job is an attempt, and has a number. The controller ends attempt 1 and starts attempt 2:

1. It tells the other 499 agents to stop their pieces, and each one confirms. One that hasn't confirmed within a minute counts as lost too, and a second spare takes its place.
2. One transaction closes attempt 1, and grants attempt 2 the same 499 nodes and a node we kept empty, Node 3995.
3. The agents start the program again. The spare takes Node 317's tile.

That node was a spare. We keep {{spares}}. In the whole cluster a node fails every {{fleet_gap_h}}, and it's away for about {{repair_h}}. So {{broken_now}} are broken at a time on average, and a bad day still finds a spare.

If none is left, the job lets go of everything. It goes to the front of the line, after any job that already has a promised start, and Mira sees why it waits.

There's one time limit over all of a job's attempts, counted in hours it holds its nodes. So a restart never keeps nodes longer than planned, and every promised start stays true.

The cost: a node cut off for a minute counts as dead, so a healthy run is sometimes restarted. And Mira's own program may be what crashes the nodes. After three attempts that get no further, the controller gives up and tells her.

Node 317 may not even be dead. It may be cut off, and still running attempt 1. So it gets no new work until it has been restarted, which ends any old program, and has passed a test. That way it never runs two jobs.

Step 10 deals with what the old program writes.

There's a bigger problem, and {{fig:run-line}} shows it. Attempt 2 starts from the beginning, so {{lost_all_nh}} are thrown away. And it can't even finish. It needs until hour {{zero_end}}, and the limit stops it at hour 84.

{{figure: run-line@from-zero}}

## Step 8: Save the run every four hours {#save}

A run has to survive a lost node without losing days. So its state must live somewhere that outlives the node.

> Think first: One save takes {{save_min}} and a node is lost every {{run_gap_h}}. How often should the run save?

From time to time, all the nodes stop after the same step, once the edges are swapped. Each writes its own tile to disk. Together these files are a **checkpoint**: the whole state of the run, which it can go on from. If the nodes saved at different steps, their edges wouldn't match when read back.

The files can't only stay on the nodes' own disks. Node 317's part would die with Node 317. They go to a parallel file system. That's shared storage that spreads files over many servers, so hundreds of nodes can write at once.

Attempt 2 loads the last checkpoint, and goes on from there.

How often? Two costs pull apart.

- Saving. One checkpoint takes {{save_min}}, and the run stands still. Saving more often costs more of these.
- Redoing. A failure lands, on average, halfway between two checkpoints. Everything since the last one is done again. Saving less often makes that longer.

{{figure: save-costs}}

With one every {{save_every}}, saving takes {{save_part_4h}} of the run. A failure throws away two hours on average, once every {{run_gap_h}}, which is another {{redo_part_4h}}. Together, {{save_share_4h}}.

Hourly checkpoints would lose {{save_share_1h}}, mostly to saving. One a day would lose {{save_share_24h}}, mostly to redoing.

The cheapest is where the two costs are equal, a little under four hours here. Anything near it is almost as good, so a rough guess of the failure rate will do. A larger run fails more often, and should save more often.

{{figure: run-line@from-forty}}

The last checkpoint was at hour 40. So the failure at hour 42 throws away two hours, {{lost_some_nh}}.

The run needs its {{run_hours}} of work, and those two hours again. Eighteen checkpoints and one load take about an hour and a half more. So it ends at hour {{end_at}}, rounded up.

The cost is about {{save_share_4h}} of every long run. And each checkpoint is {{save_bytes}}, on a file system that every job shares.

Node 317 died between two checkpoints. It could have died in the middle of one.

## Step 9: Trust a checkpoint only when it is whole {#manifest}

Say Node 317 had died during the save at hour 40. Some files finish sooner than others. When the run is stopped, 400 are whole and 100 are cut off.

The folder is the newest one, and it has 500 files. Attempt 2 reads it.

> Think first: A node dies while the run is saving. How does the restart know which checkpoint it can use?

This is the problem from the start, and {{fig:half-folder}} looks inside. Counting files doesn't help, since a file exists from its first byte.

{{figure: half-folder@inside}}

So write the files first, and the proof last.

1. Each checkpoint goes in a new folder, never over an old one. The folder's path names the attempt and the hour, such as `attempt-1/hour-40`.
2. When a node's file is safely stored, the node reports its size and its checksum, a short number worked out from the contents.
3. When all 500 reports are in, the first node writes a **manifest**: the list of every file, with its size and checksum. Then it makes the folder read-only.
4. The controller adds a row to the job store: this checkpoint is whole. In the same transaction, it checks that the report comes from the job's current attempt.

{{figure: half-folder@listed}}

A restart uses the newest checkpoint that has a row, and checks each file against the manifest as it loads. A folder with no row doesn't count, however full it looks.

Here, the folder of hour 40 has no row, and the folder of hour 36 has one. So attempt 2 starts from hour 36. Four hours are done again, and nothing it reads is wrong.

We keep the last two whole checkpoints, and delete older ones. A disk can still damage a file after it was recorded. If the newest one fails its check, the restart uses the one before.

The cost is room for three checkpoints: two whole ones, and the one being written. And a failure during a save costs a whole interval.

The same trap waits at the end of the run. A stopped job leaves files behind that look like a result.

## Step 10: Let one record say a job is finished {#finish}

Ravi's job hits its time limit and is stopped. Its result folder holds 90 of the 100 seconds of plasma he asked for. A colleague's job is waiting for that folder. It finds it, and reads it as the whole.

> Think first: A job was stopped at its time limit and left a result folder. How does the next job know not to use it?

Files never say that a job is finished. The job's row does. It says "completed" only when two things are true: every piece ended without an error, and the result has a manifest. Every other ending has its own name.

{{figure: endings}}

What a stopped job wrote is kept in its own folder and marked partial. Ravi may want those 90 seconds. But a job that waits for his starts only on "completed".

His work isn't lost either. Fifteen minutes before a limit, the agents ask the program for one more checkpoint. Ravi can send in a new job that goes on from there.

One danger is left, from step 7. Suppose Node 317 was only cut off, and comes back at hour 43. It still thinks it's in attempt 1, and it goes on writing.

{{figure: late-node}}

So every request to record something names its attempt. The controller checks that number and writes the row in one transaction. If the number is old, nothing is written. Refusing a writer by an old number is **fencing**.

Node 317's agent now hears that attempt 1 has ended, and stops the program.

What the program wrote in the meantime does no harm:

- It wrote under `attempt-1`, so it can't touch a file of attempt 2.
- Its new folders never get a row, so nobody reads them.
- The folder of hour 40 got its row before attempt 1 was replaced. It still counts, and it's read-only.

The cost: a job that lost a node just before the end isn't completed, and repeats its last part. And "completed" says the result is whole. It doesn't say the science is right.

Mira's run is completed at hour {{end_at}}. Someone has to pay for it.

## Step 11: Charge each project once, for what it held {#account}

The Storm project has {{balance_nh}} left this year. Mira's run may use up to {{hold_nh}}, and a teammate sends in another just as large. Each fits the budget. Together they may need {{two_holds_nh}}.

> Think first: Two jobs of one project each fit its budget, but not both. When do we check, and what do we write?

{{figure: two-holds}}

Checking when a job is sent in doesn't help. Neither has used anything yet, so both pass. Charging at the end is worse: the project learns days later that it has overspent.

So set the hours aside first. Before a job gets any node, the controller takes a hold: the most the job can use, its nodes times its time limit. It does this in the same transaction that promises or grants the nodes, whichever comes first.

So two jobs can't both spend the last hours. And no nodes stand empty for a job that can't pay.

A job whose hold doesn't fit is marked "waiting for budget". Its owner sees what it needs and what is left, and the next job in line goes ahead. A run sent back to the line keeps a hold for the hours it has left.

What do we count? Nodes held, times hours held, busy or not. A job that leaves its nodes half idle has still kept them from everyone else.

Every hold and charge is a new row in a **ledger**, a list that is only added to. A row's key is the job, the attempt, the kind and a count, such as attempt 1's first hold. So writing the same charge twice changes nothing.

{{figure: ledger-rows}}

{{fig:ledger-rows}} is the whole of Mira's run. Attempt 1 ran to hour 42 and costs {{lost_all_nh}}. Attempt 2 ran to hour {{end_at}} and costs {{attempt_two_nh}}.

The transaction that starts attempt 2 also swaps the holds. It releases the first, and takes a new one for the hours the limit still allows. So no other job can take that budget in between.

The two hours after hour 40 were lost to our broken node, not to her. So {{lost_some_nh}} are refunded. The Storm project pays {{net_nh}}. We refund at most one checkpoint interval, since a program that saves less often chose that risk itself.

The cost: a hold covers more than the job will use. So a project near its budget waits for hours it may get back. A careful time limit helps.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first takes Mira's job from sent in to running.

{{figure: flow-start}}

The second is the night that Node 317 dies.

{{figure: flow-fail}}

The third ends the run.

{{figure: flow-finish}}

The records are small and must never be lost. So the job store and the ledger share one database, copied to three machines. A write counts once two have it, so losing one machine loses nothing. The tiles are huge, and can be made again from a checkpoint.

{{figure: stores}}

## In the interview {#interview}

Start from why the nodes need each other. The odd rules all come from that. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: sizes, time limits, what must never happen |
| 6 | Steps 1 and 2: tiles that need each other, a store and one controller |
| 12 | Steps 3 to 5: all the nodes or none, a promised start, short jobs in the gap |
| 14 | Steps 6 to 9: the network, a dead node, how often to save, which save to trust |
| 8 | Steps 10 and 11: what finished means, and the bill |

Expect a push on one of these. Each is answered under Go deeper.

- One project sends a hundred large jobs. Does everyone else wait?
- The controller dies while a run is on. What happens?
- A node sends heartbeats, but its program hangs. Who notices?
- A whole switch goes silent. Do you restart everything on it?
- Could a checkpoint cost less than {{save_min}}?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one run, and added a part wherever it got stuck.

1. The tiles need each other's edges at every step, so a run moves as one.
2. Two people used the same nodes: a store says who holds what, and one controller writes it.
3. Two jobs each held half: grant all the nodes or none.
4. The large job was always passed: promise it a start, from everyone's time limits.
5. Nodes stood empty before that start: let in the jobs that will be gone.
6. Swapping took longer than working: a faster link, with no copying.
7. A node died, and the rest only waited: heartbeats, a spare and a new attempt.
8. A restart lost days: save every four hours, where two costs are equal.
9. A save was cut in half: a manifest, and then a row.
10. Partial files looked finished: only the job's row says so, and only the current attempt may write it.
11. Two jobs could spend one budget: set the hours aside with the promise.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Whose job goes first? {#fair-share}

First come, first served has a weakness. One project sends a hundred large jobs on Monday, and fills the cluster for a week.

So order the line by **fair share**. Each project is promised a share of the cluster. Divide what it used by its share, and the lowest goes first. What it used comes from the ledger's charges.

{{figure: share-line}}

In {{fig:share-line}}, Fusion used the least for its share, so its job goes first. Storm used the most hours, but Genome is further over its share and goes last.

Two more rules keep it fair. Old use counts for less each week, so a busy month isn't held against a project for ever. And a waiting job slowly moves up, so nobody waits without end.

The rest of the design doesn't change. The first job in this line gets the reservation. It keeps it even if the order changes later, or its start time would jump about with everyone's use.

### When the start time moves {#plan-moves}

Jobs end early all the time, and the controller then plans again. Mira's start moves forward, and she's told. If a promised node breaks, the controller looks for another that is free at that hour. If there is none, the start moves back, and she sees why.

Why promise only the first job? With a promise for everyone, fewer short jobs fit, and each early end moves thousands of promises. One is enough, since every job reaches the front in the end. The others see an estimate.

A running job may ask for a longer limit. It gets one only if no promise breaks and its project can pay. The extra hours are a second hold for the same attempt, with the count 2 in its key.

Repairs and upgrades use the same tool. A maintenance window is a reservation with no job. Nothing that would run past its start is let onto those nodes, so they come free by themselves. Upgrade one rack at a time.

### Placing a run close together {#close-nodes}

Nodes plug into switches, and those switches plug into larger ones above. Two nodes under one switch talk straight through it. Others go up and down again, over links that many jobs share.

{{figure: switches}}

So the controller picks the nodes that use the fewest switches. It sends small jobs to switches that are already half used, which leaves whole ones free for large runs. And neighbouring tiles go on nearby nodes.

It's only a preference. Waiting hours for a perfect set costs more than a slightly slower swap.

### Adding one number across 500 nodes {#global-sum}

Edges aren't the only thing nodes share. Most simulations also need one number from everybody at every step. In Mira's, the fastest wind anywhere decides how long the next time step may be.

The simple way sends 499 messages to one node, which answers all of them and slows everyone. Instead, let the nodes work in pairs.

{{figure: pair-sums}}

In {{fig:pair-sums}}, each node first adds its neighbour's number, then the sum from two away, then from four away. After three rounds, all eight have the total. This is an **allreduce**, and it works for a largest value as well as a sum. For 512 nodes it takes {{rounds}}, and for 500 one or two more.

It also spreads delay: one slow node now holds up everyone at once, not a neighbour at a time.

### Making a checkpoint cheaper {#faster-saves}

A run stands still for {{save_min}} because its whole state goes through one shared file system. Each node's own disk is much closer.

{{figure: two-hops}}

So save in two hops. Each node writes its tile to its own disk and to a neighbour's, under another switch. So each disk takes two tiles, in about {{local_save_s}}.

Then the run goes on. In the background, the tiles are copied to the file system.

If Node 317 dies now, its neighbour still has its tile. The spare loads that copy, and the others load their own. If both nodes die, the run goes back to the last checkpoint on the file system. The rule of step 9 holds at each hop: no manifest and no row, no checkpoint.

A cheaper save should be taken more often. By the same balance of costs, this one is worth taking about every hour.

The file system writes {{run_write}} in all. If ten large runs save at the same moment, each gets a tenth of that. So the controller lets a few save at a time, and the others wait a few minutes.

### Stuck nodes, and a whole switch gone silent {#stuck-node}

A node agent can be healthy while the program beside it hangs. Heartbeats keep coming, and the run stands still.

So the program also reports its step count, and the heartbeat carries it. If no step is finished for fifteen minutes, longer than any checkpoint takes, the controller ends the attempt and starts a new one.

Which node was it? Nearly all of them are waiting. The one still working on its step, waiting for nobody, is the suspect. It leaves the cluster for a test.

The same report finds a node that is slow but not stuck. Replace it right after a checkpoint, when little work is lost.

Sometimes many nodes under one switch go silent together. That's one network fault, not dozens of dead nodes. Their memory is intact, and the spares would never be enough. So the controller waits a few minutes for the switch to come back.

If it doesn't, those jobs go back to the front of the line. They restart a few at a time, since each first loads terabytes from the same file system.

### The controller dies {#controller-dies}

Running jobs don't notice. Their agents have their grants, and stop a job at its limit without asking. Edges never pass through the controller.

That's also why an agent that can't reach the controller keeps its program running. If it stopped after a minute, every short outage would stop every run in the hall.

Everything it knew is in the job store, which survives one lost machine. A standby controller takes over within seconds. The claim to lead is a numbered turn in the store, and every write names its turn. So if the first controller was only frozen, its old writes are refused, as an old attempt's are.

{{figure: standby}}

The new controller has heard no heartbeats yet, so every node looks silent. It waits a full minute before it calls any of them lost. Otherwise it would restart every run in the hall.

A job may end while nobody is listening. So an agent keeps its report, and sends it again until the controller says it has been recorded. Recording it twice changes nothing.

### Other ways {#other-ways}

**Thousands of small jobs that don't talk.** Testing a million molecules, one by one, needs none of this. A plain line will do, each node takes the next piece, and a lost piece is run again.

**Jobs that shrink.** Some programs can cut their model again and carry on with 499 nodes. Then no spare is needed. But few programs can do it, and the lost tile must still come from a checkpoint.

**Running every piece twice.** A dead node's twin carries on, with no pause. But that's twice the nodes, to save a few percent of the time.

**Stopping jobs for an urgent one.** A real hurricane is coming, and its forecast can't wait. Ask smaller runs to save, stop them once their checkpoints are recorded, and give their nodes to the forecast. They go back to the front of the line, and lose minutes, not days.
