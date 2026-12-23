## The question {#question}

Hundreds of research teams share one cluster of several thousand accelerators. An accelerator is a chip built for training models, such as a GPU, and we'll say chip for short. Build the scheduler: the system that decides which job runs on which chips, and when.

{{figure: question}}

We'll follow Noor, who works on the Speech team. She has a small test to run first. Then, on Thursday evening, she puts in a large run: {{run_accels}}, for {{run_days}}.

The same evening Felix, on the Vision team, puts in a run of the same size. All around them, other people want a few chips for a few hours, now.

Nearly every rule in this design settles a case like that, where two people want the same chips. We'll let the simple answer fail each time, then add the one rule that fixes it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the cluster, and how is it wired? | {{accelerators}}, in machines of eight. Every {{block_machines}} form a block, which shares its first layer of switches. Between blocks the network is shared and slower. A large run scattered over many blocks trains {{spread_slow}} slower than one on whole blocks. |
| What do the jobs look like? | About {{jobs_per_day}}. Most are small: {{small_chips}} for {{small_hours}}, and two may share a machine. A hundred are medium: {{medium_chips}} on whole machines, for {{medium_hours}}. The rest are tests of a few minutes. And three large runs are always going. |
| How is each team's share set? | An admin promises each team a number of chips, its guarantee. The guarantees add up to {{guaranteed_pct}} of the cluster. Large runs belong to teams whose guarantee covers them. Anything idle may be lent. |
| How fast must a team get its share back? | Within {{callback_limit}} of asking, when its chips are out on loan. That is for chips on any machines. A job that needs its machines close together, such as a large run, may wait longer. Its team should see how long. |
| Can jobs be stopped and started again? | Almost all can save their state when told to. A few can't, and those must never be stopped for another team. |
| Do people say how long a job will run? | Yes, with every job. Treat it as a limit: at that hour the job is stopped. Only a large run may ask for more than {{medium_hours}}. |
| What must never happen? | A job on a chip it was not granted. And a run that is half started, holding chips for ever. |
| What does an idle chip cost? | Call it {{price}}, meaning one chip for one hour. Teams will also complain, so you need numbers to show who got what. |

Two words we'll use all the way. A team's **guarantee** is the number of chips it was promised. A **chip-hour** is one chip held for one hour, and it's what everything here is counted in.

So we build a system that takes jobs from hundreds of teams and decides which runs where, and when. It starts a large run on all its machines at once, close together. It gives each team its guarantee, lends what is idle, and can call it back without losing the borrower's work.

How well? Lent chips are back within {{callback_limit}}. A run that can't start lets go of every chip just as fast. And every idle chip-hour has a cause we can name.

We leave out the training code, serving models to users, several clusters or kinds of chip, and sending teams a bill.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{wanted_accels}} wanted at any time.** The cluster has {{accelerators}}, so more is wanted than exists. The line is never empty, and an idle chip is a choice we made.

**{{run_machines}} for one large run.** It needs them all at the same moment. That's exactly {{run_blocks}}, an eighth of the cluster.

**{{price}}.** This lets us compare things that look different: waiting, scattering a run, stopping a job.

**{{callback_limit}} to give lent chips back.** A job on borrowed chips has to save its work and leave inside it.

{{figure: wanted}}

The jobs themselves are few, only three or four a minute. So speed isn't the hard part. Each decision ties up costly machines for hours or weeks, and that is why it has to be right.

{{all-numbers}}

## Step 1: Write every grant in one place {#record}

Noor sends in her small test: {{small_chips}} for {{small_hours}}. Something must choose her chips, and everyone must agree that they are hers.

> Think first: Noor's test needs 4 chips. Who decides which ones, and where is that written down?

Keep one record of the whole cluster in a small database, the **state store**. It has a row for each job, and a row for each machine with its free chips. A job service checks that Noor is on Speech, and writes her job there. Now it's in line.

One scheduler reads the line and the free chips, and writes a grant: this job, on these chips of this machine. The grant changes the job's row and the machine's row in one write. That write goes through only if the chips are still free.

On each machine runs a **node agent**, a small program of ours that starts and stops jobs there. It watches the store and starts only what the store grants to its own machine. It shows a job only its own chips. Nobody else can start a job, so a chip has no other way to be handed out.

{{figure: first-grant}}

At {{jobs_per_day}}, one scheduler keeps up easily. And because it's the only one, it sees every machine at once, which the next steps need.

| Option | Verdict |
|---|---|
| The scheduler keeps the free chips in its own memory, and calls the machines | Breaks: when it restarts it has forgotten every grant, and gives out chips that are in use |
| Each machine takes the next job that fits it | Works at a cost: fine for small jobs, but a medium job needs eight whole machines, and no machine can take it alone |
| One store holds the grants, and one scheduler writes them | Our pick |

The cost: nothing new is placed while the store is down. So it's kept as copies on five machines, and losing one or two of them stops nothing. Jobs already running carry on either way.

Noor's test needed one machine with room. Her large run needs {{run_machines}}.

## Step 2: Grant a large run every machine or none {#whole}

Noor and Felix each want {{run_machines}}. Machines free up a few at a time overnight, and each run takes what it can.

By morning each holds half of what it needs. Neither can start, and neither will let go.

{{figure: two-runs@halves}}

> Think first: Two runs need {{run_machines}} each, and machines free up one by one. What may each run hold while it waits?

This is a deadlock: each one holds what the other is waiting for. The {{run_accels}} they hold between them do nothing, at {{stuck_hour_cost}}.

So a run may never hold part of what it needs. The scheduler gives a large run nothing until it can give it everything. Then it grants all the machines in one write, which changes every machine's row or none of them.

This is **gang scheduling**: giving a job every machine it needs at the same moment, or none.

{{figure: two-runs}}

Say all those machines go to Noor's run. It starts. Felix's run is next in line, and while it waits it holds nothing.

Could we let only one large run collect machines at a time? That can't deadlock. But the first machines it collects sit idle until the last one arrives, and they're scattered all over the cluster.

The rule has a cost too. When too few machines are free for the large run, they go to somebody else. So a large run can watch smaller jobs take machines, again and again.

It needs {{run_machines}} free at the same moment, and close together. Whether that ever happens depends on where we put the small jobs.

## Step 3: Put each job in the smallest space it fits {#fit}

At any moment, {{small_running}} are running. Give each one a machine of its own, and only {{whole_left_spread}} are left whole, with nothing on them. The medium jobs and large runs want {{whole_wanted}}.

> Think first: Hundreds of small jobs arrive. Which machine should each one go on?

A small job on an empty machine spoils it. Four chips are left, and only another small job can use them. This is **fragmentation**: free space cut into pieces too small to use.

Spreading the load is a good habit for web servers. Here it does harm.

{{figure: small-jobs@spread}}

So do the opposite. Use **best fit**: put each job in the smallest space that holds it.

- A small job goes on a machine that is already half full.
- A medium job needs eight whole machines. It goes in the block with the fewest whole machines free that still has eight.
- A large run gets whole blocks.

{{figure: small-jobs}}

Small jobs fill up half-used machines, and medium jobs fill up partly used blocks. So whole machines and whole blocks survive. In the real cluster, this leaves at best {{whole_left_packed}} whole. That's still short, because teams want more than there is.

We could also set some blocks aside for small jobs only. That keeps the others clean, but the split is a guess. When the mix of jobs changes, one side sits idle.

The cost: two small jobs now share a machine, its network and its disk. Go deeper says how to keep them apart. And when one of them ends, the next small job takes its half. So a machine that small jobs use seldom empties.

Whole machines are common now. But four whole blocks, empty at the same moment, still never come.

## Step 4: Reserve the blocks that will empty first {#reserve}

Noor's run is at the front of the line. But a freed machine is refilled at once, so she could wait for ever for four empty blocks.

> Think first: Four whole blocks are never free at once. Does Noor start scattered now, or wait, and for which blocks?

She could start now, on any free machines. But every step of training sends data between all the machines, and between blocks that is slow. Scattered, her run would take {{spread_days}} longer.

How long is the wait for whole blocks? Every job came with its hours, so the scheduler knows when each block's last job will have ended.

{{figure: which-blocks@ends}}

So pick the four blocks that empty first. Mark them as a **reservation** for Noor's run: machines promised to one job from a set hour. From now on, no job starts there that would still be running when she is due. Jobs already there run to their end, and their machines stay empty after them.

{{figure: which-blocks}}

The fourth of them empties in nine hours, so that's when Noor starts. Notice Block B. It has only one job left, which makes it look like a good pick. But that job runs longest, and what counts is when the last one ends.

No job there may ask for more than {{hold_wait}}, so that's the most she can wait. It's a small price against days of slower training. It's also a different promise from the {{callback_limit}} for lent chips, which could be on any machines. Noor sees her start time as soon as the blocks are marked.

| Option | Verdict |
|---|---|
| Start now, on machines wherever they are free | Works at a cost: every step is slower, which adds {{spread_days}} |
| Let nobody pass Noor in the line until she starts | Breaks: machines empty across the whole cluster, when she needs only four blocks |
| Reserve the four blocks that empty first | Our pick |

The reservation is written like a grant: four whole blocks, or none. Two runs can't hold two blocks each. Felix's run is next, so it gets a reservation too, on four other blocks. At most two of these exist at a time, so waiting runs can't hold up most of the cluster.

The cost is idle machines. They empty one by one, and wait. If they empty evenly over {{hold_wait}}, one large start wastes {{hold_idle_cost}} of chips.

## Step 5: Run short jobs while the blocks empty {#fill}

Noor's reserved machines sit empty for hours, while people with short jobs wait in line. One start wastes {{hold_idle_cost}}.

{{figure: gaps@empty}}

> Think first: Reserved machines are empty for hours. Which jobs may use them, without delaying Noor?

Let a job pass Noor in the line if it will be gone before her start. This is **backfill**: running short jobs in the gap before a reservation.

The scheduler checks one thing. If the job starts now and runs for all its stated hours, it must be gone before Noor's start. A 12-hour job put there an hour before her time would hold up all her machines, so it's refused.

{{figure: gaps}}

Here, three-hour jobs fill most of the gaps, and only the ends stay idle. On the real blocks, the waste falls from {{hold_idle_cost}} to about {{fill_left_cost}}.

What makes this safe? The stated hours are a limit. A job that runs over is stopped at that hour. So Noor never starts later than the time she was given.

She may start later than she could have, though. Most people state too many hours, so blocks often empty early. A short job in the gap can then hold her back, by up to the hours it stated. We accept that, because the time she was promised still holds.

At last the blocks are empty, and Noor's {{run_machines}} are granted in one write. But a grant isn't yet a running job.

## Step 6: Give a run ten minutes to start, whole {#ready}

About one machine in 200 fails to bring a job up. With {{run_machines}}, {{run_start_fail_pct}} of large starts have at least one that fails.

Noor's run is granted at 14:00 on Friday. By 14:03 every machine is ready but one. Machine 88 says nothing.

{{figure: first-minutes@one-silent}}

> Think first: 127 machines are ready and one is silent. What do the 127 do, and for how long?

They can't start without it. Noor's model is cut into parts, one part for each machine. And they can't wait for ever, because Machine 88 may never come up.

So all or nothing must hold for the start too. Each agent writes "ready" to the store when its part is up. From the grant, a run has {{start_limit}} to be ready everywhere.

If one machine is missing then, the scheduler ends this **attempt**, one numbered try at running a job. It lets go of all the machines in one write.

{{figure: first-minutes}}

The same write starts attempt 2. It gets the 127 machines that have just shown they work, and one spare. We keep {{spares}} free for large runs, for exactly this.

Machine 88 is marked as suspect, and gets nothing until it passes a test. Then it becomes a spare.

What if no spare is left? Then the run holds nothing. Its blocks go back to being reserved, short jobs may use them, and it stays at the front.

After three failed starts in a row, it leaves the front, and Noor is told. Her own program may be what fails.

A failed start costs {{start_waste_cost}} of chips. The spares cost {{spare_hour_cost}}, which is cheap beside {{stuck_hour_cost}} for a large run that waits.

A healthy run that starts slowly can also be cut off, for example while every machine loads the same large program. So we copy the program to the reserved machines ahead of time.

And the spare, Machine 140, is in another block, so its traffic takes the slower network. Her run may train a little slower for it, which still beats waiting. When the run next restarts, Machine 88 can take its place back.

Noor's run is going. But why was she at the front of the line, and not one of a hundred other teams?

## Step 7: Count a team's use in chip-hours {#shares}

Suppose teams take turns, one job each. One turn of Noor's run uses as many chip-hours as {{small_per_run}}. So equal turns are nowhere near equal shares.

{{figure: one-turn}}

> Think first: Robotics and Audio both have jobs waiting, and one machine frees. How do we decide whose turn it is?

Count what is scarce: chips held, times the hours they are held. Then compare that with what the team was promised. The next free chips go to the team that has used the least, compared with its guarantee. This is **weighted fair share**.

{{figure: next-team}}

Audio has used more chip-hours than Robotics. It still goes first, because it has had less of what it was promised.

Old use fades. A chip-hour counts half as much after a week, so last month's heavy use is forgiven. And splitting a job into a hundred small ones gains nothing, since the chip-hours are the same.

What about urgent jobs? Priority, which a person sets on a job, only orders the jobs inside one team. If it worked between teams, every job would soon be urgent.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: a team that sends in a thousand jobs on Sunday night owns Monday |
| A turn each, counted in jobs | Breaks: one job can use as much as {{small_per_run}}, and splitting a job buys more turns |
| Chip-hours used, against the guarantee | Our pick |

The cost: the order needs an up-to-date count of every team's use. The scheduler can always work it out again from the grants in the store.

And a team that used a lot last week now waits behind others, even for chips it was guaranteed. The next step mends that.

## Step 8: Lend idle chips, and call them back with notice {#lend}

On Friday afternoon, while his reserved blocks are still emptying, Felix finds a fault in his data. He takes his run out of the line, and the reservation ends. Now Vision uses {{vision_used}} of its {{vision_share}}.

Kept for Vision, the rest waste {{weekend_idle_cost}} in one weekend. Given away, they may be busy for hours when Felix comes back.

{{figure: weekend@idle}}

> Think first: Vision isn't using 768 of its chips this weekend. Who may use them, and what happens when Felix comes back?

Lend them, and mark the grant as borrowed. Robotics runs far past its guarantee all weekend, on chips that Vision isn't using. A guarantee is a number of chips, not particular machines, so any borrowed chips can be given back.

On Monday at 9:00, Felix sends in twelve jobs of {{medium_chips}}. They fit inside Vision's guarantee, so they go ahead of anyone who is borrowing, and the scheduler calls borrowed chips back.

Stopping a running job so another can have its chips is **preemption**. Here it comes with notice. The job has {{grace}} to save. Then it is stopped, and goes back in line.

{{figure: weekend}}

The slowest save is a machine whose chips' memory is full. It takes {{worst_save_s}} to write, if the shared storage keeps up. So five minutes is enough.

One more minute goes to stopping the job and clearing the chips. So the chips are back after six, inside the {{callback_limit}} we promised.

The chips must come back in a shape Felix can use. Each of his jobs needs eight whole machines in one block, so the scheduler frees them in groups of that size. Robotics' borrowed jobs are that size too, so he has his chips at 9:06. If no such group were out on loan, his job would wait for one, as Go deeper shows.

Which groups go first?

1. Only borrowed chips are ever called back, and only for a job inside its own team's guarantee.
2. The team furthest over its share goes first.
3. Among its jobs, the ones that saved most recently go first. If the last save fails, they lose the least.

A job that can't save may never borrow. And borrowed jobs share machines only with borrowed jobs, so a call back empties whole machines, not halves.

The same rule shortens Noor's wait. Speech's guarantee covers her run. So when only borrowed jobs are left on her reserved blocks, they get notice too. That lets us pick her blocks by when the other jobs end.

| Option | Verdict |
|---|---|
| Each team may use its guarantee and no more | Works at a cost: nobody waits for their own chips, and idle ones stay idle |
| Lend, and wait for the borrower's job to end | Breaks: a medium job can have hours left, and Felix was promised minutes |
| Lend, and call back with notice | Our pick |

The cost falls on the borrower. Its work is stopped, waits in line again, and takes time to load. A job is spared for its first half hour, so nobody is stopped over and over. If only such new jobs are left, they go too, because the promise to the owner comes first.

Robotics' jobs were told to save. What do they start from when their turn comes again?

## Step 9: Resume from the newest save that is whole {#resume}

One Robotics job runs on eight machines, and each saves its own part. At 9:00 it gets its notice. Seven parts are written when the eighth machine crashes.

{{figure: save-parts@seven}}

> Think first: Seven of eight parts are saved when a machine crashes. What should the job load when it starts again?

It can't load the newest part from each machine. Seven parts from 9:00 and one from 8:45 are not one model.

So make a save count only when it is complete. Each machine writes its part under a new name, and nothing old is overwritten.

When all the parts are in, one machine writes a short list of them. With each part goes a checksum, a short code that changes if the file is damaged. The list also says how far through its training data the job had got.

That list is the **checkpoint manifest**. Its name then goes into the job's row in the store. Only then does the save exist.

{{figure: save-parts}}

A job that resumes loads the newest manifest in its row. It never looks at parts alone. So the Robotics job starts again from 8:45, and loses fifteen minutes. With the eighth part written, it would have lost none of its training.

A crash gives no notice at all. So jobs also save every {{save_every}} on their own. This matters most for Noor, whose run loses a machine about every {{run_failure_h}}.

When that happens, her whole run stops, and starts again just as in step 6. The machine's agent has been silent for a minute, so one write ends the attempt and grants the next. It gets her other 127 machines and a spare. Her blocks stay hers all along.

An agent can also be alive while the job is not. So it reports a failed chip, or a run that has stopped making steps, and that ends the attempt in the same way.

A crash costs her {{crash_lost_min}} on average. That's half the time between saves, plus {{restart_min}} to notice, load the save and start. If no spare is left, her run waits at the front for one, as before.

Between them, the three large runs lose a machine about every nine hours. So four spares last a day and a half, and broken machines must be repaired or replaced faster than that.

The cost: every save pauses the job for a moment, and fills storage. So we keep only the last three. A save can also be whole and still damaged. If a checksum doesn't match, the job goes back to the save before.

Jobs now stop, move, and start again as attempt 2 or 3. A part of attempt 1 may still be running somewhere, and believe it's the current one.

## Step 10: Refuse anyone who holds an old grant {#old-grants}

The scheduler needs a standby, a second copy that takes over when the first goes quiet. That brings a new danger: two schedulers that both think they're in charge.

On Monday at 9:20, a job on Machine 17 has ended. The first scheduler stalls just before it writes "Machine 17: release it". So the standby takes over, releases the machine, and grants it to Audio. Then the first one wakes and carries on.

{{figure: asleep@wakes}}

> Think first: The old scheduler wakes after a minute and carries on. What stops its next write?

Its write would free chips that Audio's job is using. The next job would land on top of it.

It could check the clock before it writes. That doesn't help, because it can stall between the check and the write.

So give every turn in charge a number that only goes up. The scheduler puts its number on every change. The store refuses a change whose number is lower than the newest it has seen, and it checks that in the same write. This number is a **fencing token**: it shuts out anyone who still holds an older one.

{{figure: asleep}}

The first scheduler was number 7. Its turn is a lease: it runs out unless it's renewed every few seconds. After 15 seconds without that, the standby becomes number 8. When number 7 wakes, the store has seen 8, and refuses it.

The same rule covers the machines. Every grant carries its attempt number. A machine that was cut off may come back still running attempt 1. So its agent compares numbers with the store first.

If its number is old, the agent stops the job and clears the chips' memory. Only then does it say the chips are free. A late save from attempt 1 is refused too.

While a machine is silent, its chips are given to nobody. Its job may still be running there, and we can't see it.

That's also the cost. A silent machine is lost to everyone until its agent answers or the machine is restarted, even if its chips are fine. And for about 15 seconds after a scheduler dies, nothing new is placed.

By design, no job runs on chips it wasn't granted. Robotics still says it got less than its share. We haven't yet shown either.

## Step 11: Account for every chip-hour {#account}

The next Friday, two complaints arrive. Robotics says it got less than its share, and Vision says Monday's call back was slow. We were asked for numbers that settle this.

> Think first: Vision says it was short on Monday morning. What would you show Felix?

Not how busy the cluster was. That says nothing about who got the chips, or whether they did any work.

Give every chip-hour a line in an account. It's built from two sources: the grants in the store, and a sample that each agent takes of every chip, every ten seconds.

For each team and hour, work out its **entitlement**: its guarantee or what it asked for, whichever is less. Set that beside what it got.

{{figure: vision-hour}}

From 9:00 to 10:00 on Monday, Vision asked for all of its {{vision_share}}. The chips on loan came back after six minutes, so it got {{vision_got}}.

It is short {{vision_short}}. A call back of that size may cost up to {{vision_allowed}}. So this hour was as promised, and Felix can see why.

A gap must have one of four causes, each with a limit: a call back, a job waiting for machines close together, a failed start, or a broken machine. The second covers a large run waiting for its blocks, and a medium job waiting for eight machines in one block. Any other gap is our fault, and so is one past its limit. It raises an alarm.

{{figure: idle-causes}}

Idle chips get a cause as well. The page lists them in order of size, because each percent of the cluster left idle costs {{idle_point_cost}}.

Two more things show up here. A chip that is granted but does little is listed for the team that holds it. And a chip that is busy with no matching grant raises an alarm at once. That check runs on the live cluster, so it would catch a job on chips it wasn't granted.

| Option | Verdict |
|---|---|
| One figure: how many chips are granted | Breaks: a job can hold a chip and do nothing on it |
| Average waiting time for each team | Works at a cost: worth showing, but a team that sends in huge jobs waits longer with nothing unfair |
| Every chip-hour, entitled against delivered, with a cause when idle | Our pick |

The cost: someone has to read it. And fair by this account says nothing about how long a job waited, so waits are shown beside it, by job size. Lent chips have no entitlement, and Go deeper says how we check those. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Noor's run, from the line to its first save.

{{figure: flow-run}}

And Monday morning, when Felix comes back.

{{figure: flow-return}}

## In the interview {#interview}

Open with the two large runs that each hold half. It shows the deadlock in one picture, and it leads to almost everything else. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: job sizes, blocks, guarantees, what must never happen |
| 13 | Steps 1 to 4: one record, all or nothing, packing, reserved blocks |
| 8 | Steps 5 and 6: short jobs in the gap, and a start that fails |
| 10 | Steps 7 and 8: shares in chip-hours, lending and calling back |
| 8 | Steps 9 to 11: saves, a scheduler that wakes up late, the account |

Put a price on an idle chip early. Then each choice becomes a comparison: half a day of waiting against {{spread_days}} of slower training.

Expect pushes on jobs that get passed again and again, on wrong time estimates, on many owners coming back at once, and on two teams sharing a machine. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

Each step put two claims on the same chips, and added the rule that settles it.

1. Who has which chips: one record, and one scheduler that writes it.
2. Two runs that each hold half: every machine in one write, or none.
3. Small jobs that spoil whole machines: put each in the smallest space it fits.
4. Four blocks that never empty together: reserve the ones that empty first.
5. Reserved machines that sit idle: run jobs that will be gone in time.
6. One machine that never comes up: ten minutes, then let go of all and try again with a spare.
7. Turns that aren't equal: count chip-hours against the guarantee.
8. A share nobody is using: lend it, and call it back with notice.
9. A save that was cut off: it counts only once its manifest is written.
10. A scheduler that wakes up late: refuse any number older than the newest.
11. Two complaints: every chip-hour accounted for, entitled against delivered.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Take over a finishing run's blocks {#take-over}

Three large runs are always going, so one ends about every seven days. It leaves four whole blocks, all at the same moment. If that end is less than {{hold_wait}} away, those are the blocks to reserve.

{{figure: hand-over}}

One write frees the blocks and grants them to Noor's run. Nothing has to empty, and only the start is idle.

What if the old run's team asks for two more days? A longer limit is a new request, and it's granted only if nothing is reserved after it. Here, something is.

We can move Noor's reservation to the blocks that empty next, if that keeps the time she was given. If it doesn't, the old run saves, stops at its limit, and goes back in line.

### A medium job that keeps being passed {#medium-wait}

A medium job needs eight whole machines in one block. When half a machine frees, the next small job takes it. So the medium job can wait and wait, even at the front of the line.

After three hours at the front, give it a reservation of its own size: eight machines in one block. It takes the eight that will empty first, usually in about {{small_hours}}, and short tests fill the gaps. The account allows it this wait, up to the start time it was given. These reservations never sit on blocks promised to a large run.

### When the stated hours are wrong {#wrong-hours}

People who state too few hours lose a job that was almost done. So a job gets notice before its limit too. It saves, stops, and goes back in line with more hours.

Most people state too many, to be safe. That costs them their place in the gaps, since a job that says 12 hours fits almost none. It also makes our guesses of when a block empties too late.

So the scheduler learns how each team's real hours compare with its stated ones. It uses that to pick which blocks will likely empty first.

But a short job in a gap is checked against its limit only, never against a guess. When blocks do empty early, Noor's start moves up.

### Who gets the idle chips {#lent-split}

Guarantees cover {{guaranteed_pct}} of the cluster, and some of that is always unused. Those idle chips go by the same order as step 7. So over a week, borrowers get them on top of their guarantees, and in proportion to them, up to what they asked for.

{{figure: spare-split}}

That's how we check them in the account, since nobody is entitled to a lent chip. Say 48 are idle for a week, and Robotics and a small team called Maps both want them all. Robotics was promised twice as much as Maps, so it should get twice as many of them.

Chips come in whole jobs, so a gap of about one job is normal. A larger gap that lasts is a fault, and we look for it.

### When many owners come back at once {#many-returns}

On Monday, 96 machines save at the same moment. If their memory is full, the shared storage must take in about {{return_rate}} to finish inside the notice. A storage system that is slower than that makes jobs miss it. They'd then fall back to their last save, up to {{save_every}} old.

So size the storage for the largest call back you promise. A cheaper way is to call back in waves, by who has to leave first, as long as the last wave still meets the {{callback_limit}}.

What if an admin cuts a team's guarantee while it's in use? Nothing stops at once. The chips over the new guarantee are marked as borrowed, and are called back only when an owner asks.

### When the store is down for a minute {#store-down}

The store has copies on five machines, so this takes a wider fault, such as a broken network. Running jobs carry on, because the agents don't need the store to keep them going. Nothing is placed, and chips that free up wait.

The danger is the moment it comes back. For that minute no machine could report, so every one of them looks silent. Acting on that would end every large run at once. So the store gives each machine, and the scheduler, a full new period before anyone is counted as silent.

A scheduler can also die in the middle of a grant. The write is one transaction, a set of changes that all happen or none do. So either every one of the {{run_machines}} is granted, or no row has changed.

### Two teams on one machine {#two-teams}

Two small jobs from different teams may share a machine. Each is shown only its own four chips, and the fast chip-to-chip link between the two halves is cut. Each has its own limit on memory, processor time and disk, so neither can starve the other.

When a job ends, the agent clears its chips' memory and deletes its local files before it says they're free. Saved files in the shared storage open only for the team that wrote them.

How would you show it? Test jobs write a secret marker into the chips' memory and onto the disk. The next job on those chips is one of ours too, and looks for it.

This finds a clearing step that has stopped working, on the machines it has visited so far. It doesn't prove that no other path exists.

A team with secret data can ask for whole machines. It pays for all eight chips, and packing gets a little worse.

### How often to save {#how-often}

Saving often wastes time on pauses. Saving seldom loses more in a crash. A well-known rule balances the two: take the time of one save, times the time between crashes, double it, and take the square root.

Noor's run writes {{run_state}}, spread over {{run_machines}}. That takes about two seconds, if the storage takes all of them at once. With a crash about every {{run_failure_h}}, the best gap comes out near {{best_save_min}}. Slower storage makes each save longer, and so the best gap too.

So {{save_every}} is too seldom for her. It's our default for any job, and a run this large sets its own. Her crashes then cost about ten minutes less each, for a few seconds more pausing an hour.
