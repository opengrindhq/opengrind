## The question {#question}

A research team wants to train one large language model from scratch, on a cluster of about two thousand accelerators. An accelerator is a chip built for a model's sums, such as a GPU, with its own fast memory. Plan the run, split the model across the chips, feed them data, and keep the run correct for the weeks it takes.

{{figure: question}}

We'll follow one run, and one batch in it. Ines leads the run. Before the cluster is booked, she has to give the company a date and a price.

Tomas is a researcher on her team. He will want to know which rows of text any batch held, and whether the model is getting better at code.

On day ten, at batch 412,000, something goes wrong with the numbers. We'll see how that batch was chosen, where its sums ran, how the run notices the trouble, and how it recovers.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is the model, and how much does it train on? | A dense model of {{params}}: {{layers}}, each {{hidden}} wide, on sequences of {{seq_len}}. The researchers chose {{train_tokens}}, {{overtrain}} the compute-optimal {{optimal_ratio}}, since the model will be served a lot. Each step is {{global_seqs}}, set for learning. |
| What hardware, and what does it cost? | {{accelerators}}, {{per_machine}} to a machine on a fast link. Each has {{hbm_bytes}} of memory, {{peak_flops}} at 16 bits, and {{net_bw}} to other machines. An accelerator costs {{price}}. |
| What data is there? | A finished corpus, filtered, deduplicated and cut into token shards: {{web_size}} of web text, {{code_size}} of code, {{curated_size}} of books, papers and worked mathematics. It doesn't change during the run. |
| Who deals with broken machines? | The cluster's tools find a dead or slow machine and put a spare in. With the reload, a restart takes {{restart_min}}. A machine fails about every {{machine_fail_h}}. Saving the run, and choosing what to restart from, are yours. |
| How often has a run like this gone wrong numerically? | Earlier runs at this size had about {{rewinds}} loss spikes that didn't settle by themselves. The hardware was fine each time. |
| Must a restart give the same result bit for bit? | No. The data each step trained on must be known exactly, and never repeated or skipped by accident. The last bits of the sums may differ. |
| Is there a deadline, and how do researchers follow the run? | About a month on the cluster. Researchers want to judge the model while it trains, and stop or adjust it, not wait for the end. |

A few words first. A *dense* model uses every weight for every token. The *compute-optimal* point is the number of tokens a parameter that gives the best model for the work spent. A **token** is a piece of a word, the unit a model reads. A *shard* is one file of the corpus, a slice of the whole. The model's **weights** are its learned numbers, one for each parameter.

Each step, the model reads a batch of sequences forward, then works backward to find a *gradient*: the small change each weight should make. An optimizer then updates the weights. It keeps its own **optimizer state**: a 32-bit master copy of every weight and two running averages. A **loss spike** is a sudden jump in the training loss, the model's error, that may not settle by itself.

So we build the pipeline for one run. It plans the days and dollars first, and splits the model so the accelerators rarely wait. It feeds every step in planned amounts, and saves often.

It catches a loss spike within a few steps and recovers on its own. It knows which rows every step read, and lets researchers judge the model as it trains.

How well? The plan's days and dollars hold within a few percent. A failure costs minutes of the cluster, and a recovery from a spike well under an hour. Data that a recovery leaves out is recorded, and is a tiny share of the run.

We leave out building and cleaning the corpus, and finding and swapping broken machines, which the cluster's tools do. Choosing the model's shape, fine-tuning it afterwards, and sharing the cluster with other teams are other questions.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{total_ops}} for the whole run.** That's the work, before any design. Divided by what the cluster really does a second, it gives the days and the dollars.

**{{state_bytes}} of training state.** That's what training keeps for the model: weights, gradients and optimizer state. One accelerator holds {{hbm_bytes}}, so the model has to be split.

**{{global_seqs}} a step.** The researchers fixed this for learning. It is fewer sequences than there are accelerators, so several accelerators must share each sequence.

**A failure every {{fail_gap_h}}.** One machine rarely fails, but there are hundreds. Somewhere in the cluster, one is lost about once a day. It sets how we save, and what a failure may cost.

{{figure: cluster}}

Notice the two links in the picture. Inside a machine, its eight accelerators share a very fast link. Between machines there is the network, many times slower. Where each swap of data runs decides most of the layout.

{{all-numbers}}

## Step 1: Count the run's work in days {#work}

Ines has to give a date and a price, and she has no design yet. The run is {{train_tokens}} through {{params}}, about {{ops_per_token}} for each parameter and token, forward and back: {{total_ops}}.

> Think first: Before the cluster is booked, how long will this run take, and what number in that sum is hardest to know?

Divide the work by what the hardware really does a second. An accelerator's peak is {{peak_flops}}. But while it computes, it reaches only about {{busy_eff}} of that. It waits on its own memory, and on swaps with the other chips in its machine.

{{figure: run-sum@one}}

At that share, one accelerator would take {{solo_years}}. That's the reason for everything after this step.

{{figure: run-sum}}

The whole cluster, if it never waited for anything else, takes {{compute_days}}. A step is {{batch_tokens}}, so the run takes {{steps}}. Computing alone, each step takes {{compute_s}} on the whole cluster.

Now look at what that means. Every second a step waits, for the network or for an idle chip, adds a million seconds to the run. So we count the share of the peak the run really reaches, all waiting included.

Flops are those sums, counted one by one. That share is the **model flops utilisation**: the share of the hardware's peak a run turns into the model's useful sums, all waiting included. It is the number every later step tries to keep up.

| Option | Verdict |
|---|---|
| Divide the work by the accelerators' peak | Breaks: no accelerator reaches its peak on real work, so the date comes out at less than half the real one |
| Book the cluster for a month and see | Breaks: nobody knows if a month is enough, or which number to fix, until the month is gone |
| Divide by a measured share, and count every wait | Our pick |

The cost: the plan rests on the share we assume. If the run reaches less, every day and dollar grows with it. So we measure it from the first step.

The model and its training state don't fit on one accelerator. How is it split?

## Step 2: Split each layer across one machine's eight {#split-layers}

Training keeps {{state_bytes}} of weights, gradients and optimizer state, and one accelerator holds {{hbm_bytes}}. There's a second problem. A step has {{global_seqs}} for {{accelerators}}, so a whole copy of the model on each accelerator would leave half of them with nothing to do.

> Think first: The state is many times one accelerator, and there are more accelerators than sequences. How do you cut the model?

So several accelerators must work on each sequence together. A model is a stack of layers, and each layer is mostly big tables of weights. Cut every layer's tables into eight slices, one per accelerator of a machine.

{{figure: layer-cut@cut}}

The eight work on the same sequence at once. In every layer, they swap their partial results before the work can go on: twice forward and twice back. So it needs the fastest link there is.

{{figure: layer-cut}}

Only the machine's own link is fast enough. Over the network, the swaps for one sequence would take {{tp_traffic_s}}. The sequence's own sums take only {{micro_s}} on one machine.

This is **tensor parallelism**: cutting every layer across several accelerators that work on each sequence together. It stays inside one machine, and each machine holds one whole copy of the model. That gives {{machines}}, each running four sequences a step.

| Option | Verdict |
|---|---|
| A whole copy on every accelerator | Breaks: a copy needs {{state_bytes}}, and two accelerators would share each sequence anyway |
| Each layer cut across machines | Breaks: the swaps in every layer take longer than the sums they serve |
| Each layer cut across one machine's eight | Our pick |

The cost: every layer waits on a swap between the eight, so this split can never grow past one machine. And each accelerator now holds an eighth of everything, {{tp_state}}. That's still more than its {{hbm_bytes}}.

## Step 3: Share the optimizer's state out across copies {#share-state}

Each accelerator holds {{tp_state}}, against {{hbm_bytes}}. Three quarters of that is optimizer state, and it is the same in all {{machines}}, since every copy keeps all of it.

{{figure: memory@whole}}

> Think first: Every copy keeps the same optimizer state. What if only one did?

Keep one copy of the optimizer state for the whole run, shared out. Each copy of the model keeps an equal part, and updates only that part. This is **optimizer state sharding**: each copy of the model keeps and updates only its own part of the optimizer state.

A step then ends like this:

1. Each copy works out its gradients for its own sequences.
2. The copies combine their gradients so that each gets the sum only for its own part.
3. Each copy updates its part of the weights, using its part of the optimizer state.
4. Each copy sends its new weights to all the others, so every copy is the same again.

One accelerator now holds {{opt_per_acc}} of optimizer state. It also keeps what the backward pass needs from the forward pass, the *activations*: {{act_bytes}} for one sequence through all the layers. A copy's four sequences run one after another, and each one's activations are freed after its backward pass.

{{figure: memory}}

With an eighth of the weights and gradients, it holds {{flat_mem}} in all. That fits, with room to spare. So no activation has to be worked out a second time in the backward pass.

| Option | Verdict |
|---|---|
| Every copy keeps the whole optimizer state | Breaks: {{tp_state}} an accelerator does not fit |
| Share the optimizer state out, keep weights and gradients in each copy | Our pick |
| Share the weights and gradients out too | Works at a cost: less memory, which we don't need, for gathering the weights again for every sequence |
| Keep less, and work the activations out again in the backward pass | Works at a cost: about a third more sums every step, for room we already have |

Now the cost. Each step, every accelerator swaps its eighth of the gradients and weights over the network, {{flat_traffic_s}} of sending.

Some of it hides under work. The gradients go out while the last sequence works backward. The new weights come back while the first sequence of the next step works forward. Together that hides about one sequence's sums, {{micro_s}}.

The rest shows. Every step waits {{flat_exposed_s}} for the swap, so the run reaches {{flat_mfu}}.

That wait is close to a tenth of every step. Over the run, it is more than two days of the whole cluster.

## Step 4: Cut the layers into stages, dealt out in slices {#pipeline}

Each step waits {{flat_exposed_s}} on the network. The swap is big because each accelerator holds an eighth of every layer, so it sends an eighth of every gradient.

> Think first: Three layouts fit in memory. What does each one make a step wait for?

Put the layers on four machines in a row, a pipeline. The first machine runs the first quarter of the layers, and passes each sequence on to the next. A copy of the model is now four machines, so each accelerator holds a quarter of the layers. It swaps only a quarter of the gradients over the network.

There are {{copies}} now, each running {{micro}} a step. Each stage runs only a quarter of the layers, so one sequence keeps it busy a quarter as long. That still hides most of the smaller swap, and {{exposed_s}} shows.

But a pipeline starts empty. The last stage waits at the start for the first sequence to reach it, and is idle again at the end while the backward pass drains back. The first stage waits in the middle, for the first sequence to come back, and finishes last.

{{figure: pipeline-fill@block}}

That idle time is the **pipeline bubble**: the time stages of a pipeline sit idle while it fills and drains. With one block of layers on each stage, it is {{plain_bubble_s}} a step. That's more than the network wait it saved.

The fix is to cut each stage's layers finer. Each accelerator holds {{slices}} small slices of layers, spread through the model, in place of one block. A sequence passes each stage five times, a little each time, so work reaches every stage sooner.

{{figure: pipeline-fill}}

The bubble shrinks to {{bubble_s}}. A step now computes for {{compute_s}}, then waits in the bubble and {{exposed_s}} on the network. That's {{step_s}} in all, and the run reaches {{mfu}}.

| Option | Verdict |
|---|---|
| Copies of single machines | Works at a cost: waits {{flat_exposed_s}} on the network each step, {{flat_mfu}} |
| Four stages, one block of layers each | Works at a cost: the bubble costs more than the traffic it saves, {{plain_mfu}} |
| Four stages, each accelerator holding five slices | Our pick |
| Eight stages of five slices | Works at a cost: a quarter of a point of utilisation better, if the sends between stages hide. They double, so if they don't, four stages is ahead |

The gain is real but small. The run trains for {{train_days}}, about a day shorter, and costs {{pipeline_saves}} less than copies of single machines.

The costs are honest ones too. More activations wait in flight, which fit. The sends between stages, {{send_s}} a step, are left out of the step, because most run while the next sequence computes. Counted in full, four stages still beat copies of single machines.

And the gain rests on the share we assumed. Slower sums hide more of the single machines' swap, and stretch the bubble. Below about 37% while computing, or 39% if the sends don't hide, copies of single machines win. So we measure both layouts on a few machines before booking the cluster.

The cluster runs a step in {{step_s}}. What goes into each step's {{global_seqs}}?

## Step 5: Budget each source in tokens and passes {#mixture}

Tomas wants the curated books, papers and maths to be a third of every batch, since it is the best text. But the run reads {{train_tokens}}, and that source holds {{curated_size}}. At a third, it would be read {{naive_epochs}} times.

> Think first: The curated text is the best you have. How much of each batch should it be?

A model that reads the same small source too often memorises it. Its loss on text it has never seen stops falling, and starts to rise. So plan each source in tokens, and count the passes over it.

A pass over a source is an **epoch**: one full pass over a source of data. Curated text gets a cap of {{curated_epochs}}. Code gets {{code_epochs}}. The web, the largest source, gets the rest, {{web_epochs}} of it.

{{figure: passes@by-weight}}

Those budgets become fixed shares of every batch. Each batch holds {{web_per_batch}} of web text, {{code_per_batch}} of code and {{curated_per_batch}} of curated text.

{{figure: passes}}

Curated text is a smaller share than Tomas hoped, but each of its tokens is read at most four times. Over a quarter of the web is never read at all, which is fine: there's more web text than the run needs.

| Option | Verdict |
|---|---|
| Mix sources by their size | Breaks: the web fills most of every batch, and the best text gets about 36 of the {{global_seqs}}, a quarter of its budgeted share |
| A third of every batch for the best text | Breaks: read {{naive_epochs}} times, it is likely memorised |
| A budget of tokens and passes for each source | Our pick |

The cost: less of the best text than the researchers hoped, and a mixture fixed for the run. Changing it mid-run is a new plan, recorded as one. And the cap of four is a choice, checked on smaller runs: each source's loss on text it never trains on shows where memorising starts.

Every batch holds {{curated_per_batch}} of curated text. Which rows fill those places, and could we name them after a restart?

## Step 6: Make each batch a function of its number {#sampler}

Suppose each copy streams its own shards through a shuffle buffer, a pool of rows it draws from at random. On day nine, a machine dies. After the restart the buffers fill in a new order. Tomas asks which rows were in batch 412,000, and nobody can say.

> Think first: A researcher asks which rows were in batch 412,000. How do you answer, and how does a restart read exactly what comes next?

Work every batch out from three things only: the mixture, the seed and the batch number. The seed is one fixed number chosen for the run, which every random choice starts from. Nothing depends on an earlier batch.

{{figure: batch-pick@counts}}

Here's how batch 412,000 gets its rows:

1. Each source has a running total: the sequences it should have given by batch n, its share of a batch times n. It is worked out fresh from n, never stored.
2. Round the web's total, then the web's and code's together. Curated text takes what is left of 1,024 times n. A source's places in batch n are its total after n, less its total before n.
3. The same total numbers every draw from that source. A draw's number gives its pass over the source, and its place in that pass.
4. A shuffle keyed by the seed, the source and the pass turns the place into a sequence. Each pass gets its own order.
5. An index, built once before the run, turns the sequence into a shard and a row.

So every batch holds exactly 1,024, and every source stays within one sequence of its budget. For batch 412,000, curated text's total is 60,269,568 before it and 60,269,714 after. That's 146 places, draws 60,269,568 to 60,269,713.

{{figure: batch-pick}}

This is a **deterministic sampler**: a loader that works out every batch from the mixture, the seed and the batch number alone. Any machine, on any day, gets the same rows for batch 412,000.

Each copy works out only its own {{micro}}, and reads them a step ahead. A save holds the batch number, and nothing else about the data.

Reading is easy. The whole run reads {{batch_tokens}} a step, {{read_mb_s}}, a trickle for any store. Knowing exactly what it read is the work.

| Option | Verdict |
|---|---|
| Save each loader's buffer and position in every save | Breaks: it restarts, but nobody can name a past batch's rows, or leave a range out without replaying everything |
| Shuffle the whole corpus once into one long file | Works at a cost: it can name rows, but every change of mixture or seed means writing trillions of tokens again |
| Work each batch out from its number | Our pick |

The cost is the index of every sequence's shard and row. And once batches are left out, which comes later, a batch number is no longer a step number. The registry, a small database of the run's records, keeps which is which.

The run can now say what any step read. But a machine dies somewhere about once a day. What does the run restart from?

## Step 7: Save the run in the background {#save}

A machine fails somewhere every {{fail_gap_h}}, about {{failures}} times in the run. All copies wait on each step, so one failure stops the whole run. With no save, it starts over.

> Think first: A machine dies somewhere about once a day. How often do you save, and what does each failure cost?

Save the optimizer state, which holds the master weights, with the batch number: {{save_bytes}}. Writing that takes {{write_s}} at the store's speed. The simple way stops every step while it writes.

{{figure: saves@stop}}

A failure then loses the work since the last save, half an interval on average, plus {{restart_min}} to restart. Saving often means more pauses; saving rarely means more work lost. The best balance is a save every {{young_min}}, and it still loses {{sync_lost_h}} of the cluster over the run.

Better not to stop at all. The optimizer state changes only at the update. So each accelerator copies its {{opt_per_acc}} into its machine's own memory while the next step computes. The copy must finish before the next update, and it takes a tiny part of that step's two seconds.

Then the machine writes the copy to the store while the steps go on. A save counts only once every part is written, and a last marker says so. This is an **asynchronous checkpoint**: a save copied to memory in a moment and written to storage while training goes on.

{{figure: saves}}

A save now costs the steps next to nothing, so we save every {{save_every_min}}. A failure costs half of that on average, plus the restart. After a failure, the cluster puts in a spare, and every copy loads the newest counted save.

The save at batch 411,850 means the next batch to read is 411,850. Over the run, failures with background saves lose {{bg_lost_h}}, most of it the restarts. A failure during a save's write falls back one save further, since that save never counted.

| Option | Verdict |
|---|---|
| No saves | Breaks: the run almost never goes a month without a failure |
| Stop and write every {{young_min}} | Works at a cost: {{sync_lost_h}} lost over the run |
| Save once a day | Breaks: each failure throws away half a day of the whole cluster on average |
| Copy to memory, write in the background, every {{save_every_min}} | Our pick |

The cost is memory on every machine for one save, the store's room for the saves we keep, and a few unsaved minutes at every failure.

On day ten nothing fails. But batch 412,000's gradient is nine times its usual size.

## Step 8: Skip a bad update on every copy at once {#skip}

At batch 412,000 the gradient is far larger than usual. Applied, the optimizer would move the weights far, in a direction that one batch chose.

> Think first: Batch 412,000's gradient is nine times its usual size. Who decides to leave it out, and on what number?

A gradient's overall size is its **gradient norm**: the square root of the sum of its squares. We want to leave this update out. The danger is that only some accelerators leave it out.

{{figure: one-norm@alone}}

Each accelerator holds the summed gradient only for its own part. If each judged its own part, some parts would skip and others would apply. Every copy still gets the same weights, since each part is sent to all. But the model takes half an update: some weights move for the bad batch, and the rest don't.

That is a step no gradient asked for. And each part has its own usual size, so a gradient wild in total can pass every local check.

So check inside the step, before the update, on one number every accelerator holds. One small combine adds up the squares of every part, so every accelerator gets the same norm.

{{figure: one-norm}}

If the norm is over four times the median of the last 500 steps, or isn't a number at all, every accelerator leaves the update out. The batch is recorded as skipped. Below that, the gradient is clipped as usual: shortened if it is too long. After a restart, the check reloads the last 500 norms from the metrics store.

Batch 412,000 is skipped on all {{copies}} at once, and the run goes on to 412,001. A false skip costs one step, {{step_s}}, and the tokens of one batch. A skipped batch is not made up later: the run ends at its planned batch number.

| Option | Verdict |
|---|---|
| Each accelerator checks its own part | Breaks: some parts skip and others apply, so half an update is applied, and a norm wild only in total gets through |
| Clip the gradient and carry on | Works at a cost: clipping shortens the gradient. The optimizer then rescales each update by its past gradients, so the step can still be large, in the bad batch's direction |
| One norm for all, and skip on every copy at once | Our pick |

The cost: a skipped batch teaches nothing. And the check sees one bad step at a time. Trouble that builds up over many steps gets past it.

Batches 412,004 and 412,011 are skipped too, and the loss stays up.

## Step 9: Go back, and leave the batches out {#rewind}

Three skips in twenty steps, and the loss won't settle. The skips kept those three batches out, so why? Smaller updates before them each passed the check, but together pushed the weights somewhere unstable. The wild norms are the sign of it, not the whole cause.

The obvious fix is to reload the save at batch 411,850 and carry on. But the sampler is exact, so the run reads the same batches from the same weights. It very likely walks back into the same spike.

{{figure: spike-trace@same-data}}

> Think first: You go back to the save. What will the run read next, and how do you stop the spike coming back?

Go back, and this time leave the batches out. A monitor runs beside the training, on its own machine. For each step it reads the loss, the gradient norm, and the size of each update compared with the weights' own size. It reads them from the metrics store, against their recent medians.

The rule is fixed in advance, so no person is needed. The monitor rewinds on three skips within 20 steps, a loss not back down within 50, or two values that aren't numbers within 1,000. Then, in order:

1. In one write to the run's registry, it records a new attempt and the {{skip_batches}} to leave out, from the save on. An attempt is one stretch of the run, from a load to the next rewind. It marks any later saves void.
2. Every copy loads the newest counted save from before the first sign.
3. The run reads the batch after the gap, and carries on.

Writing first, in one write, means a crash during the rewind can't forget the gap.

{{figure: spike-trace}}

This is a **rollback**: going back to an earlier save, here with the batches after it left out. The rewind fires at batch 412,011, 161 steps after the save at 411,850. The next save was due near 412,136, so there is none to void yet.

Attempt 2 starts from 411,850. Batches 411,850 to 412,349 are recorded as left out, and the next step reads 412,350.

Why is a gap of {{skip_batches}} enough? If the newest save counted, it is at most one interval before the first sign, about 286 steps. The monitor needs at most 50 steps to notice. So the gap covers every batch from the save to the notice. If the newest save never counted, the gap runs from the save loaded to the notice, plus a margin.

The trouble may have begun before the save, and then the save already holds it. So if the spike comes back within 5,000 steps, the next rewind goes to an older save. It also lowers the learning rate, how far each update moves the weights.

Over the run, {{rewinds}} rewinds lose at most {{rewind_lost_h}} of the cluster, and leave out {{skipped_tokens}}, never learned from. The left-out batches aren't made up at the end.

| Option | Verdict |
|---|---|
| Reload the last save and carry on | Breaks: the same batches from the same weights very likely lead back into the same spike |
| Page a person to decide | Works at a cost: a person decides well, but at night the whole cluster waits an hour or more for a choice a known rule can make |
| A fixed rule that rewinds and leaves a recorded gap | Our pick |

The cost: good data in the gap is lost with the bad. A rewind throws away the steps since the save. And the monitor also watches each step's time: a step slower than the plan's {{step_s}} raises an alert, and the cluster's tools find the slow machine.

The loss says the run is healthy. It says nothing about whether the model is getting better at code.

## Step 10: Score the saves while the run goes {#evaluate}

On day twelve, the training loss is falling smoothly. Tomas looks at code alone, and finds the model's loss on code it never trains on has been flat for three days. The run's own numbers never showed it.

> Think first: The training loss looks fine. How would researchers know the model is learning what they hoped?

Score the saves apart from the run, on one machine of its own. An evaluator takes the newest counted save. It loads only the 32-bit master weights, and turns them to 16 bits, which fit on one machine.

It measures each source's **held-out loss**: the loss on text the model never trains on, so it shows what it has learned and not memorised.

{{figure: curves}}

One pass of held-out loss reads {{eval_tokens}} in {{eval_s}}, longer than the {{save_every_min}} between saves. So the evaluator scores about every other save, and runs a set of benchmarks in the time left before the save after next. Each score is filed in the registry under its attempt and batch number. A save made void by a rewind drops off the chart.

The team trained small models first, and their curves predict this one's. Researchers see every curve beside its prediction. Held-out loss moves very little in a few hours this late in a run. So a flat code curve is seen within a day or so, not at the end. The three days are what it costs when only the total loss is watched.

What can Tomas do? He looks at the code source first, for a shard that was bad from the start, or a filter that let the wrong text in. If the mixture is the problem, the team plans a new one from a recorded batch number, as a new plan.

| Option | Verdict |
|---|---|
| Evaluate once training ends | Breaks: a source that stopped improving is found after {{run_cost}} is spent |
| Score on the training cluster between steps | Works at a cost: the same scores, but it stops {{accelerators}} for work one machine can do |
| An evaluator on one machine of its own | Our pick |

The cost is one machine more for the month. Benchmarks are noisy early in a run, so decisions rest on held-out loss first. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, an ordinary step, which happens a million times.

{{figure: flow-step}}

And the spike at batch 412,000, from the skip to the rewind.

{{figure: flow-spike}}

What each store keeps:

{{figure: stored}}

With the background saves and the rewinds, the run is on the cluster for {{wall_days}}. It costs {{run_cost}}, with the evaluator's machine.

## In the interview {#interview}

Spend the first minutes on the plan as a sum. A candidate who can say what a step waits for, and what that costs in days, has the rest of the hour. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the model, the tokens, the hardware, who owns failures |
| 5 | Step 1: the work, the share of the peak, the days |
| 15 | Steps 2 to 4: the split in a machine, the optimizer state shared out, the pipeline and its bubble |
| 8 | Steps 5 and 6: budgets per source, and batches worked out from their number |
| 12 | Steps 7 to 9: saves, the skip, the rewind and its gap |
| 5 | Step 10: scoring saves while the run goes |

Work the step time out on the board, in parts: the sums, the bubble and the network wait. It answers "which layout" and most of what follows.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the run as one sum, and let each number push the design.

1. A sum nobody can date: divide the work by a measured share of the peak.
2. A model too big for a chip: cut each layer across one machine's eight.
3. Optimizer state kept by every copy: share it out.
4. A step that waits on the network: cut the layers into stages, dealt out in slices.
5. The best source read too often: a budget of tokens and passes for each.
6. Rows nobody can name: work each batch out from its number.
7. A machine lost every day: save in the background.
8. A wild gradient: skip it on every copy at once, on one norm.
9. A spike that comes back: go back, and leave the batches out.
10. A loss that hides what the model learns: score the saves on held-out text.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### How many tokens, and why past the optimum {#tokens}

For a fixed amount of work, there is a best balance of model size and tokens: about {{optimal_ratio}}. That's the compute-optimal point. It gives the best model for the sums spent on training.

The researchers chose {{overtrain}} that. Two thirds of the run's work buys a model that is better at its size, but not as good as a larger model trained on the same work.

Why spend it? Because the model will be served for a long time, and its serving cost grows with its parameters. A larger model trained to the optimum on the same work would cost nearly twice as much to serve, every day, for every user. Training is paid once.

### Measuring utilisation honestly {#honest-share}

Utilisation is counted every step: six sums for each parameter and each of the step's tokens, over the step's measured time, the accelerators and the peak. The sums of attention, and any sums done twice, are left out of the count.

That matters. A change that does more arithmetic can't raise the number, so it only rises when the run trains faster. Plot it beside the loss from the first step.

If the first full day comes in five points short, the date scales with it. Ines learns that on day one, not in week four.

### A four times longer context at the end {#longer-context}

Some runs train on longer sequences for their last part. Activations grow with the length, and use up the free room in memory. So the attention part of the activations is worked out again in the backward pass first, then more if needed.

Attention's share of the sums grows with the length too, and the utilisation count has to say how it treats it. With the step's tokens fixed, there are fewer sequences a step, fewer per copy, and a bigger bubble. The layout may need to change for that stretch.

### Twice the accelerators {#bigger-cluster}

With the batch fixed, twice the accelerators means twice the copies, each running half the sequences. The bubble and the network wait stay the same length in seconds. But they now sit beside half the computing, so their share of the step doubles.

The run is a little under twice as fast, and utilisation falls a couple of points. A larger batch would win it back, if the researchers say learning allows it. Twice the machines also fail twice as often, one about every 12 hours.

### Which saves to keep {#keep-saves}

A save is {{save_bytes}}, and one comes every few minutes. Keep every one for the last few hours, one an hour for a few days, and one a day for good.

A rewind must be able to reach a save from before the first sign, so the newest few are never thinned. Void saves are kept apart, and never loaded.

### Values that aren't numbers {#not-a-number}

At 16 bits, a sum can overflow, or divide by nothing, and give a value that isn't a number. One such step is skipped like a wild norm. A second within 1,000 steps rewinds.

Sometimes the hardware is at fault. An accelerator that computes wrong answers is found by running the same step again on other hardware and comparing. It is then reported to the cluster's tools, which take it out.

### A shard that can't be read {#lost-shard}

Say the store loses a code shard for two days. The loader can't swap in other rows by itself, since every batch is fixed by its number.

The shuffle spreads a shard's rows across the whole pass. So leaving out each batch that needs one would drop a whole batch, {{global_seqs}}, for one row, in batches scattered through the run. Better to read a second copy of the corpus, or wait. Any batch left out is recorded, like a rewind's gap.

### When the monitor is down {#monitor-down}

Skips go on, since they are decided inside the step. Rewinds wait until a monitor is back.

A new monitor reads the missed steps from the metrics store, and applies the rule to them. Each monitor writes to the registry under the latest attempt, so a write from an older attempt is refused.
