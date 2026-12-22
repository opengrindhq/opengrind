## The question {#question}

A large language model is trained on thousands of accelerators at once. They work in steps, and nobody starts the next step until the slowest has finished this one. So one weak machine slows all of them. Design a way to keep such a job fast, without changing what the model learns.

{{figure: question}}

We'll follow one machine. Tara runs a training job on {{machines}}. At 2:00 on Tuesday afternoon, a fan in Machine 41 stops.

Its chips get hot, so they slow their own clocks, the beat they work to. All of its work takes a quarter longer. Nothing crashes, and every health check passes. Tara only sees that the whole job is slower.

In the same minute, Machine 7 has one very slow step. Machine 7 is healthy. Telling these two apart is half of the question.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the job, and how is the model split? | A model of {{params}} on {{accelerators}}, {{per_machine}} to a machine. Each machine holds one whole copy of the model, split across its accelerators. Every machine trains on its own part of each step. |
| What does slow look like, and how often does it happen? | A hot chip, a worn network link, text that arrives late. One machine turns slow and stays slow about every {{machine_slow_h}}. Healthy machines have a slow step now and then too. |
| May we change what the model learns, to go faster? | No. Every token that teaches counts once, with the same weight. The size of a step stays as it is. The last digits may differ, but we must be able to replay any stretch exactly. |
| What does it cost to take a machine out? | The training platform stops the whole job, puts a spare in and loads the last checkpoint: {{restart_min}}. The new machine's first steps are slow too, worth about {{warmup_min}}. A checkpoint is saved every {{commit_min}}. |
| Do machines crash as well? | Yes, each about once every {{machine_crash_h}}. The platform restarts the job by itself, with fewer machines if it must. A repair takes {{repair_h}}. |
| How long does a slow machine stay slow? | From past jobs, roughly: if it's still slow after {{persist_min}}, expect about {{more_slow_h}} more. |

A few words first. An **accelerator** is a chip built for a model's sums, such as a GPU. A **token** is a piece of a word. The model's **weights** are its learned numbers.

A **checkpoint** is a saved copy of the training, to start again from. And a **straggler** is a machine that runs slower than the rest, so everyone waits for it.

So we build four things:

- Name the slow machine within a minute, and say why it's slow.
- Lose less time while it's still in the job.
- Keep every update the one an equal split would have made, but for rounding.
- Take a machine out only when that costs less than keeping it.

How well? A healthy machine is wrongly suspected no more than once or twice a day, across the whole job, and nothing is done to it. Any stretch of the run can be replayed exactly. A machine taken out for a fault doesn't come back with it.

We leave out starting the job, saving checkpoints and replacing machines that crash. The training platform does these. Finding accelerators that compute wrong answers is a different question, and so is where in the building a job runs.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{step_s}} a step.** That's one step with nothing slow. Every loss is measured against it.

**{{wait_loss_h}} wasted.** That's what one slow machine costs while everyone waits for it. The job itself costs {{job_hour}}. So we have minutes to act, not days.

**{{slow_gap_h}} between slowdowns.** One machine rarely turns slow, but there are hundreds. Somewhere in the job, it happens almost every day. So this is ordinary work, and no person should have to be called for it.

**{{swap_cost}} for a swap.** Taking a machine out stops all the others. It has to buy back more than that.

{{figure: afternoon}}

Tara has no name, no cause, and no idea how long it will last. The steps below find each of these.

{{all-numbers}}

## Step 1: Give every machine a copy, and combine each step {#copies}

Tara has {{train_tokens}} to train on. One machine can hold the whole model, but it would need {{solo_years}}.

> Think first: One machine would need years. How do hundreds of them train the same model together?

Put a copy of the model on every machine, and share each step's text among them. The text is cut into pieces of {{micro_tokens}}. Such a piece is a **micro-batch**: a small piece of a step's text that a machine works through in one go. A step has {{step_micro}}, so each machine runs {{micro}}.

Each micro-batch gives a **gradient**: the small change to each weight that this text asks for. A machine runs its own micro-batches one after another and averages their gradients. Then all the machines combine. This is an **all-reduce**: every machine puts in its numbers, and every machine gets the combined result.

The updating is shared out too. For that, the model is divided into as many *slices* as there are machines. Every machine still holds the whole model, but it updates only its own slice.

So the combine has two halves. In the first, the machines' averages are averaged, and each machine gets the result for its slice. That's fair while all of them run the same number of micro-batches. The machine updates the weights of its slice. In the second half, the new slices are passed round. Now every copy is the same again, and the next step can start.

{{figure: one-step@equal}}

While the job runs, no machine can be left out, since nobody else updates its slice. The update also needs some history of each weight, too big to keep for a whole copy. So each machine keeps it only for its own slice.

Inside a machine, the copy is spread over the accelerators. Weights and gradients take {{slice_bytes}} of each one's {{acc_memory}}, which leaves room for the work itself. Nearly all of that also crosses its network link in each step, because the other machines need their parts. That takes {{combine_s}} of the step.

| Option | Verdict |
|---|---|
| Each machine trains alone, and we average the models at the end | Breaks: the copies drift apart, and their average isn't the model that one run would give |
| Each machine updates a shared model whenever it's ready | Breaks: a late gradient comes from old weights, so what the model learns depends on who was fast |
| Every machine takes the same step, then all combine | Our pick |

The cost is the waiting. The combine can't finish until the last machine's gradients are in. So a step takes as long as its slowest machine.

{{figure: one-step}}

At 2:00, Machine 41 turns a quarter slower. A step goes from {{step_s}} to {{slow_step_s}}, for everyone. Which machine is it?

## Step 2: Time each machine's own work, not its step {#busy-time}

Tara lists every machine's step time. All {{machines}} say {{slow_step_s}}, Machine 41 and the fastest alike. The fast ones spent the difference waiting, so the list names nobody.

{{figure: who@step-time}}

> Think first: Every machine reports the same long step. What would you measure instead?

Stop timing before the waiting starts. Each machine reports its **busy time**: how long it worked on its own micro-batches, with all waiting left out. The accelerators time it themselves. We divide it by the micro-batches the machine ran, which gives the time for one.

Then compare the machines within the same step. They all did the same kind of work at the same moment. Take the median, the machine in the middle, and ask how far above it each one sits.

We measure that distance in *spreads*. One spread is the usual gap between healthy machines, about {{spread_pct}} of the time for a micro-batch. Some chips are a little slower for good. So we first take off each machine's own usual offset, measured when it was tested. A machine more than {{small_pct}} behind in that test isn't let in, so an offset can't hide much.

{{figure: who}}

The middle machine takes {{micro_ms}} for a micro-batch. Machine 41 takes {{slow_micro_ms}}, which is 25 spreads above.

| Option | Verdict |
|---|---|
| The machine with the longest step | Breaks: they all end the step together |
| Each machine against its own past | Breaks: longer text, or anything else that slows all machines at once, accuses every one of them |
| Each machine against the median, in the same step | Our pick |

When everything slows at once, the median moves too, and nobody is accused. Go deeper has that case.

We name a machine, not a chip. The accelerators in one machine wait for each other in every layer, so they all look slow together. Each chip's own clock and heat then say which one it is.

The cost is small, since the timings go out after the step and nobody waits for them. A machine that stops reporting is marked unknown, never healthy.

But in the same minute, Machine 7 scores 30 on one step. That's higher than Machine 41, and Machine 7 is healthy.

## Step 3: Add up the evidence over a few steps {#running-sum}

A healthy machine has a very slow step about every {{hiccup_gap_h}}. A background task runs, or the network has a burst. If one slow step were enough, the job would accuse {{single_alarms}} a day, all of them healthy.

> Think first: Machine 7 scored 30 once, and Machine 41 scores 25 every step. What test accuses only Machine 41?

A higher bar doesn't help. Machine 7's one step was worse than any of Machine 41's. What differs is that Machine 41 is slow again on the next step.

So keep a running sum for each machine. The method is called **CUSUM**: a running sum of how far each step is above normal, less an allowance, never below zero. Each step does this:

1. Take the machine's score, but count no more than {{cap}} of it. One wild step can't decide alone.
2. Take off an allowance of {{allowance}}, which a healthy machine rarely beats.
3. Add what's left to the sum. If the sum is below zero, set it to zero.
4. When the sum reaches {{line}}, the machine is a suspect.

{{figure: sums@hiccup}}

Machine 7 scores 0.5, 30, 0.2 and -0.5. Its sum goes 0, 2.5, 1.2, 0. The wild step is forgotten two steps later.

{{figure: sums}}

Machine 41 scores 25, 24, 26 and 25. Each counts as {{cap}}, so its sum goes 2.5, 5, 7.5, 10. It's a suspect after {{catch_steps}}, or {{catch_s}}.

| Option | Verdict |
|---|---|
| One step above a line | Breaks: hundreds of healthy machines accused a day |
| The average of the last ten steps | Works at a cost: one step at 30 leaves an average of 3 behind. The bar has to sit above that, so a machine only {{small_pct}} slow is never found |
| Four steps in a row above 3 spreads | Works at a cost: just as fast for Machine 41. But a machine only {{small_pct}} slow is under that bar half of the time, and starts again from nothing |
| A running sum, capped, with an allowance | Our pick |

The sum also says when a machine is well again. It stops growing at {{line}}, and each normal step takes some off. After about {{clear_steps}} it's zero, and the suspect is cleared.

We do nothing about hiccups like Machine 7's. Together they cost the job less than one percent of its time, and each is over before anyone could act.

The cost of this test is three settings, and timings from clean runs to choose them with. It also has a blind spot. A machine less than about {{blind_pct}} slow is found late, and one less than {{spread_pct}} slow can stay hidden for days. Go deeper shows why that's cheap.

Machine 41 is now a suspect. We know that it's slow, and not why.

## Step 4: Ask why it is slow before touching it {#cause}

Machine 41's fan has stopped. Later that afternoon, Machine 9's network link drops to half its speed, and Machines 300 to 303 all get their text late. One action can't fix all three.

> Think first: Three suspects are slow for three different reasons. What do you need to know before you act?

Report {{timings}}, not one. They are the busy time, the wait for text, and the time of the machine's own sends in the combine. Each one has its own running sum, against the other machines.

Then ask in a fixed order.

{{figure: causes}}

First, are several suspects behind one switch, or reading from one store? A switch is the box that joins a group of machines to the network. Then the shared part is at fault. Machines 300 to 303 share a switch, so a person is told, and no machine is touched.

If a suspect is alone, ask which of its timings grew.

- **The wait for text.** The fault is in its loader, the program that fetches the text. A person fixes that, and we may move work off the machine meanwhile.
- **The sends.** A network link is worn. That's Machine 9: a step now takes {{link_step_s}}, which wastes {{link_loss_h}}.
- **The busy time.** The machine itself is slow, so look at its clocks and heat.

Machine 41's clocks are low and its heat is high. That's **thermal throttling**: a chip slowing itself down to cool off. If the clocks were normal, the cause would be unknown, and we would treat it the same way.

One trap is in the sends. A machine that receives slowly also holds up those that send to it, so a good neighbour can look guilty. The link's own error count and speed say which end is bad.

The cause decides the action. We can move work off Machine 41. That wouldn't help Machine 9, since a machine sends just as many gradients however few micro-batches it runs. Only taking it out helps there.

The cost is that more sums give more chances to be wrong. We expect {{false_day}} a day that are healthy, over the whole job, and we check that rate by replaying timings from clean runs. Such a suspicion is only a line in a log. The machine is rarely more than a percent or two slow, and it's soon cleared. As the next step shows, no work is moved off a machine less than {{gain_pct}} slow.

Back to Machine 41. It's 2:01. The next checkpoint is at 2:30, and until then Machine 41 stays in the job.

## Step 5: Move a few micro-batches off the slow machine {#move-work}

Every step still takes {{slow_step_s}}. That wastes {{wait_loss_h}}, and nobody knows yet whether the slowness will last.

> Think first: Machine 41 can't leave until 2:30. What can you change in the very next steps?

Machine 41 has to take part in every step. But it doesn't have to run {{micro}}. Give some to machines that are fast.

{{figure: shares@equal}}

A **planner**, one program for the whole job, writes a plan. The plan says how many micro-batches each machine runs, and which ones. Machine 41 keeps {{kept}}, the most it can finish while a fast machine runs one extra. The other {{moved}} go to Machines 90, 130 and 200, one each.

{{figure: shares}}

Moving work from a slow machine to faster ones, so they finish together, is **load rebalancing**. Every micro-batch is still run exactly once. A step now takes {{moved_step_s}}, and the loss falls to {{moved_loss_h}}.

Why can any machine run any micro-batch? Because a micro-batch is only a number in a fixed dataset, and every machine can read all of it. Any random choice made in it is set by that number too, never by the machine. An extra one needs no extra memory either, since a machine runs them one at a time.

The planner numbers each plan, and records it in a log before sending it. The first plan of the day, number 11, was the equal split. This one is plan 12. It starts two steps later, so the new owners have their text ready.

If a second machine turns slow, its work goes to other machines, so the step is still only one micro-batch longer. And when a suspect is cleared, the next plan is the equal split again.

| Option | Verdict |
|---|---|
| Wait for the checkpoint | Works at a cost: nothing changes in the training, and the full loss goes on |
| Cut Machine 41 off when the others finish | Breaks: when they finish, it still has {{dropped}} left, and those would never be trained on |
| Run every micro-batch on two machines, and take the first | Works at a cost: covers any slow machine, for twice the machines |
| Move a few micro-batches to fast machines | Our pick |

Is it worth it? By 2:30 it has saved only {{plan_saves}}, and it needs two more parts, in steps 6 and 7, to be safe. We keep it for three reasons.

- It acts in seconds and needs no restart, while we don't yet know if the slowness will last.
- It's all we have for slowness that is too short for a swap.
- It covers the hours when no spare machine is free.

It has limits. Someone always runs one extra, so moving work off a machine less than {{gain_pct}} slow gains nothing. And it can't help a worn link.

Machine 41 now runs {{kept}}, and the others 16 or 17. The combine was written for equal shares.

## Step 6: Add up the gradients, then divide once {#weighting}

Each machine still sends the average of its own micro-batches, and the combine averages those averages. Machine 41's average now stands for {{kept}}, and the others' for 16 or 17. So each of Machine 41's counts {{overweight_pct}} more than it should. Nothing crashes, and nobody is told.

> Think first: Machine 41 ran fewer micro-batches than the rest. How do you combine their gradients?

Look at a tiny case, with one number for each gradient. Machine A ran one micro-batch, with gradient 8. Machine B ran three, with 4 each.

{{figure: averages@of-averages}}

Averaging the averages gives 6. But had each machine run two of the same four, the answer would be 5. Moving work changed the result.

So don't average until everything is in. Each machine adds up the gradients of its micro-batches, which is **gradient accumulation**, and counts the tokens it trained on. The combine adds the sums. Then each machine divides its slice by the total count, once.

{{figure: averages}}

Now it's 5, whoever ran what. We count tokens rather than micro-batches, because some micro-batches end in filler that teaches nothing.

One more thing needs all the slices. Before an update, training *clips*: a gradient that is too long as a whole is made shorter. Its length, the norm, comes from the squares of all its numbers. But each machine sees only its own slice.

So each machine adds up the squares of its slice. Then a second, small combine adds those squares and the token counts, and gives everyone the totals. It's a few numbers long. After it, every machine divides, clips and updates in the same way.

| Option | Verdict |
|---|---|
| Average the machines' averages | Breaks: micro-batches on a machine with fewer of them count for more |
| Weight each average by the plan's number of micro-batches | Breaks: two micro-batches can hold different amounts of filler, so their tokens don't count the same |
| Add sums and token counts, and divide once | Our pick |

The cost is that small combine before each update. And when work moves, the order of adding changes, so the last digits can differ. Go deeper says why we accept that.

The sums are right if every machine follows the same plan. But a plan is a message, and messages arrive late.

## Step 7: Check that every machine used the same plan {#agree}

Plan 12 moves a micro-batch from Machine 41 to Machine 90. Machine 90 gets the plan late, and runs its old share. Now one micro-batch is trained by nobody, and nothing shows it.

{{figure: late-plan@slips}}

> Think first: Machine 90 never got the new plan. How do you stop that step from harming the model?

Compare before anyone updates. This is a **consistency check**: comparing what every machine really ran, before any of them updates. The small combine from step 6 already reaches every machine, so it can carry a little more. Each machine puts in three things:

- the number of the plan it used;
- how many micro-batches it ran;
- a *checksum* of which ones, a short number made from their ids.

Everyone gets the same result back: the lowest plan number, the highest, the micro-batches run in all, and the checksums added up. That last sum must be the one the step's full list gives. So it shows one micro-batch missing and another run twice, even when the count is right. If everything matches, all machines update. If not, none does.

{{figure: late-plan}}

Here the lowest plan is 11 and the highest is 12. And the step is one short of {{step_micro}}. So nobody updates, and the bad sum never touches the weights.

The machines throw the step's gradients away and run it again on the equal split, {{micro}} each. Every machine knows that split without being told, so no message can be late.

Plan 12 is now dead, even if it still arrives. All machines stay on the equal split until a plan with a higher number starts. The planner sees the mismatch in the timings, and sends the same moves again as plan 13. If the equal split fails too, or three plans in a row, plans are switched off and a person is called.

| Option | Verdict |
|---|---|
| Wait until every machine confirms the plan | Works at a cost: each plan waits for the last answer, and the word to start is a message that can be late too. It still doesn't say what a machine really ran |
| Watch the model's error for a jump | Breaks: one micro-batch among thousands moves it far less than its usual wobble |
| Compare plans and micro-batches before each update | Our pick |

A late plan costs one step run twice, and a few more at the old length until plan 13 starts. The check itself is nearly free, since it rides in a combine we already have.

The timings also record the plan each machine really used. So a replay follows what happened, not what was planned.

It's 2:10, and Machine 41 is still slow. The job still loses {{moved_loss_h}}. Swapping it would stop everyone.

## Step 8: Swap it only when that costs less from now on {#swap-rule}

A swap stops every machine for {{restart_min}}, and then the new one settles in. That's {{swap_cost}}. Keeping Machine 41, with its work moved, costs {{moved_loss_h}}. Which is less depends on how long it will stay slow.

{{figure: hours@pays}}

> Think first: It is 2:10 and Machine 41 is still slow. Do you stop the job to take it out?

Look forward, not back. The money already lost is lost either way. A swap reaches **break-even**, the point where what it saves equals what it costs, after {{even_h}} of further slowness.

So how long will it last? Two things can end it.

- **It gets better by itself.** Past jobs say that a machine still slow after ten minutes stays slow for about {{more_slow_h}} more.
- **Something crashes.** That happens every {{crash_gap_h}} somewhere in the job, and the platform restarts everything. A slow machine swapped then costs no extra restart.

{{figure: hours}}

These are averages, and either may come early. So the first of the two comes sooner than either would alone, after about {{ahead_h}}. That much slowness comes to {{ahead_cost}}, well over the cost of a swap. So the planner puts Machine 41 on its list.

At the 2:30 checkpoint, the platform asks the planner who should go. Everyone on the list goes in the same restart. Right after a checkpoint, a restart throws no training away. Machine 520 takes Machine 41's place, and the plan goes back to the equal split.

The rule uses whatever loss is left. Machine 9's worn link can't be relieved, so it pays a swap back within an hour. A machine that costs the job less than {{now_pct}} of its speed is only marked, and goes with the next crash. We count that cost against the slowest healthy machine, since everyone waits for that one anyway.

| Option | Verdict |
|---|---|
| Swap at the first suspicion | Works at a cost: quick, but many slowdowns pass in minutes, and each swap stops the job |
| Never swap, keep its work moved | Works at a cost: fine for an hour or two, then dearer than a swap |
| Wait for the next crash | Works at a cost: right only for a machine that is barely slow |
| Swap at a checkpoint, when the loss ahead is bigger | Our pick |

The rule is only as good as its history. If the hours from past jobs were five times too long, a swap would still win here. New kinds of faults could still fool it, so we work the history out again each week.

Machine 520 was standing ready. How many machines should be?

## Step 9: Hold spares for slow machines too {#spares}

A crash takes a machine every {{crash_gap_h}}, and a lasting slowdown takes one every {{slow_gap_h}}. A repair takes {{repair_h}}. So about {{away}} are away at any time, and sometimes many more.

> Think first: Machines leave for crashes and for slowness, and repairs take two days. How many spares do you hold?

Keep each one as a **hot spare**: a machine already on, tested and loaded, that waits to take a place. Then a restart rarely has to wait for a machine.

{{figure: pool@usual}}

What if none is ready? The job can still run. The platform restarts it with one machine fewer, and the slices are cut again as the checkpoint loads. A few machines run one micro-batch more. So the job loses {{moved_loss_h}} until a repaired machine joins, but it keeps training.

Then why hold any? Without spares, about six machines would always be missing, and the job would always lose that much. The whole pool costs {{pool_h}}.

Size it for a bad week, not for the average. When machines fail at random, the number away swings by about its square root. So take the usual number, and add three times that swing. That gives {{spares}}.

{{figure: pool}}

Counting only crashes would give {{spares_crash}}, and more than one run in three would find that pool empty. With {{spares}} it's about one run in ten.

| Option | Verdict |
|---|---|
| As many as are away on average | Works at a cost: about a third of the time more are away, and the job runs short of machines |
| None, and run with fewer machines | Works at a cost: the job is nearly always short of machines, and loses more than the pool costs |
| The usual number, and three swings more | Our pick |

Is that too many? On these numbers, about ten would be cheapest. But the rates are guesses. If crashes came twice as often, {{spares}} would be about right and ten too few.

When the pool is empty at 2:30, Machine 41 stays and keeps its {{kept}}. Leaving it out would cost just as much an hour, plus a restart. A worn link is different, since its work can't be moved. Leaving Machine 9 out takes the loss from {{link_loss_h}} to {{moved_loss_h}}, so the job restarts without it.

Machine 41 is out. Overnight it cools down.

## Step 10: Test a machine hot before it comes back {#return}

On Wednesday, Machine 41 is cool, and a short check finds nothing. Suppose we let it join the spares. On Thursday it's swapped in, heats up and slows down. That costs a second swap, another {{swap_cost}}.

{{figure: back-again@loop}}

> Think first: Machine 41 looks fine the next morning. When may it join a job again?

Test it under the conditions that made it slow. A machine that was taken out runs at full load for {{burn_min}}. This is a **burn-in**: a long run at full load, to show a fault before the machine is used. Its clocks, heat and links are watched against healthy machines. It also runs a fixed piece of work, and the result must be the known answer, since a failing chip can compute wrong.

{{figure: back-again}}

If it passes, it joins the spares. If it fails, it goes to repair, then takes the same test again.

Machine 41 starts its test on Wednesday morning, and after ten minutes its clocks drop. It gets a new fan. On Friday it passes, and becomes a spare.

A long test still misses a fault that shows once in days. So there's a second rule: a machine taken out twice in a week goes to repair, whatever the test says. This history belongs to the machine, not to the job, so it still holds when the next job starts.

Two more details matter here.

- A machine that has just joined isn't judged for its first {{persist_min}}. First steps are slow on any machine, and we would swap it straight out again.
- A machine that was taken out and passes at once may have been fine all along. We count these, since they show how often the planner was wrong. If the count grows, the settings need work.

| Option | Verdict |
|---|---|
| Back after a short check | Breaks: a cool, idle chip isn't slow, so the check can't see the fault |
| Never back | Works at a cost: safe, but a fan or a cable is a cheap repair, and the pool shrinks with every slowdown |
| Back after a long, hot test | Our pick |

The cost is most of an hour before a good machine is ready again. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, one ordinary step.

{{figure: flow-step}}

And Machine 41's afternoon.

{{figure: flow-slow}}

## In the interview {#interview}

Start with why every machine shows the same step time, since the rest follows from it. Here's one way to spend a 45-minute round.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the job, what slow looks like, what may not change, what a swap costs |
| 13 | Steps 1 to 4: the shared step, what to measure, one bad step or a lasting one, the cause |
| 14 | Steps 5 to 7: moving work, keeping the sums right, catching a late plan |
| 13 | Steps 8 to 10: when to swap, how many spares, how a machine comes back |

Say early what each action costs: a suspicion costs nothing, moving work costs a little, and a swap stops everyone. That sets how much evidence each one needs.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one machine from the minute its fan stopped to the day it came back.

1. Too much text for one machine: a copy on each, and a combine that waits for all.
2. Every step looks the same: time each machine's own work, against the median.
3. One bad step or a lasting slowdown: add the evidence up, with a cap and an allowance.
4. Slow for different reasons: ask for the cause before acting.
5. Half an hour until the checkpoint: move a few micro-batches to fast machines.
6. Unequal shares: add sums and token counts, and divide once.
7. A plan that arrives late: compare what everyone ran before any update.
8. Swap or keep: compare the loss ahead with one restart.
9. Machines away for repair: spares for a bad week, and one machine fewer when they run out.
10. A machine that looks well again: a long test at full load.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### What each part saves {#savings}

If nobody can name a slow machine, a crash doesn't help: the restart brings it straight back. So each slowdown lasts its full {{more_slow_h}}. Here's what lasting slowdowns cost over the run.

| What we build | Cost |
|---|---|
| Nothing | Up to {{unnamed_run}} |
| Name the machine, and swap it at the next crash | Up to {{crash_wait_run}} |
| All of our rules | {{rule_run}}, and {{spares_extra_run}} for the spares added for slowness |

Naming the machine saves the most, and then swapping it at a checkpoint. Moving work saves about {{plan_saves}} each time, and more in the rare hours when no spare is free.

So build it in that order. Move work last, together with the sums and the check that keep it safe.

### A machine that is one or two percent slow {#small-slow}

The running sum takes {{allowance}} spreads off each step, so a machine {{blind_pct}} slow climbs only by luck. It may take a hundred steps or more to find.

That sounds bad, but it costs little. Healthy machines differ from step to step too. Among hundreds of them, the slowest in any step is already about {{small_pct}} behind the middle. Everyone waits for that one anyway. So a machine {{blind_pct}} slow hides in the crowd, and adds almost nothing to a step.

We can still see it. The median of a machine's last hour is far steadier than any one step. Read before the usual offset is taken off, it shows a small, lasting gap. Such a machine is marked, and goes with the next crash.

### When every machine slows down together {#every-machine}

A new version of the loader goes out, and every machine gets slower at once. The median moves with them, so no machine is a suspect. That's right.

{{figure: median-moves}}

So we watch the median too, against the run's own last hours. When it jumps, the detector lists what changed in that minute: a new program version, a new part of the dataset, a save running in the background. It tells a person, who takes the change back. No work is moved and nothing is swapped.

If half of the machines slow down, the median can sit in either half. So we also look at how wide the scores are spread, and a sudden widening goes to a person too.

### Same training, not the same last digits {#same-digits}

Computers round after each addition. So adding the same numbers in another order can change the last digits. When work moves, the order changes, and the sum differs slightly from the equal split's.

Could we avoid it? We could keep every micro-batch's gradient apart, and always add them in one order. That needs {{separate_bytes}} on an accelerator that has {{acc_memory}}. So no.

The difference is tiny and leans no way, unlike the uneven counting of step 6. What we do promise is a replay. The chips run in a mode where the same sums give the same digits. For a given plan the order of adding is fixed, and the timings record the plan each machine used. Run the same stretch with the same plans, and every digit comes out the same.

### Showing that moving work changes nothing {#prove}

Someone will ask for proof that the model isn't worse. Take a small model. Train it from one checkpoint many times, half of the runs with plans that keep moving work around. Give each run its own random seed, the number that sets its random choices.

Runs with different seeds already differ a little. The gap between the two groups must be no bigger than chance would give between groups of that size. With only a few runs, a small harm could hide, so say how small a harm this test could see.

The real run adds stronger evidence. Every step that updated the weights passed the check in step 7. And if anyone doubts a stretch, we can replay it from a checkpoint and compare.

### When one copy spans several machines {#pipeline}

A bigger model doesn't fit in one machine. Then it's often cut by layers across several, which pass the work along. This is **pipeline parallelism**.

{{figure: stages}}

Now machines do different work, since the first layers and the last ones take different times. So a machine is compared only with those that hold the same layers in other copies.

A slow machine holds back its whole copy, because the next machine waits for what it passes on. So micro-batches move from one copy to another, not from one machine to its neighbour. How many micro-batches to move is worked out differently too. A copy needs time to fill before its last machine has anything to do, and that time is there however few micro-batches it runs.

### When the detector or the planner stops {#planner-down}

The job never waits for either. If the detector dies, training goes on. A new one starts its sums from zero, and finds a slow machine again in a few steps.

If the planner dies, machines keep the last plan they have. A new planner reads the last plan from the log. Until it's back, the platform hears no names at a checkpoint, so nothing is swapped for slowness.

What if the old planner was only slow, and now there are two? The log takes a new plan only from a planner that has seen its last number, and it checks and writes in one action. So two planners can't both write plan 14.

### Not waiting at all {#not-waiting}

There's a simpler way: don't wait. One form cuts off whoever is late, and updates with what came in. Another is **asynchronous training**: each machine updates the model when it's ready, without waiting for the others.

Both keep every machine busy. But the first skips the slow machine's text, and the second uses gradients worked out from old weights. Either way, what the model learns depends on which machines were slow that day.

Some teams accept that, most often for smaller models, where another run is cheap. They should record what was skipped, and check that the model is no worse. Tara's team said no: this model is trained once, and a doubt about it would be expensive.
