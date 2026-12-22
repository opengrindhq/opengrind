## The question {#question}

Research groups train their largest models on thousands of machines at once, for weeks. Build the platform that starts such a run, keeps its machines in step, saves its progress, and brings it back after a failure. A save that can't be loaded must never happen, and machines must never quietly train on different or repeated text.

{{figure: question}}

We'll follow one run. Hana's team trains a language model on {{machines}} for about five weeks. The run starts one night at 12:48.

At 2:58, in step 1,243, the network card of Machine 1204 fails. The run's newest save is half written. We'll follow that night, minute by minute. At 3:09, Machine 1204 comes back and carries on as if nothing had happened.

On day nineteen a second machine, 877, does something worse. It doesn't stop. It starts giving wrong numbers.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the model, and how much does it train on? | A dense model of {{params}}, trained on {{train_tokens}}. Each step uses {{batch_seqs}} of {{seq_len}}, a size the researchers set for learning. |
| What hardware does the run get? | {{machines}}, each with {{per_machine}} on a fast link. An accelerator has {{hbm_bytes}} of memory and sends {{net_bw}} to other machines. Expect to reach {{busy}} of its peak speed, waits inside a step included. |
| Where do the data and the saves live? | The text is a fixed snapshot that nothing changes. Saves go to a shared store, which gives the run {{store_write}} for writes and {{store_read}} for reads. |
| How often do machines break? | One machine stops about every {{machine_fail_h}}: a crash, a dead link, a chip that stops answering. It is back {{repair_h}} later. |
| Can a machine be wrong without stopping? | Yes. One gives a wrong number, silently, about every {{machine_wrong_h}}. |
| After a restart, must the result be the same bit for bit? | No. But no example may be repeated or skipped in the training that counts. |
| Is the cluster shared? | Yes. Who deserves machines first is decided elsewhere. You place this run and keep it alive. |

A few words first. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. A **token** is a piece of a word. The model's **weights** are its learned numbers, one for each parameter. Training is a long row of *steps*, and each step nudges every weight a little.

The rule that decides each nudge is the optimizer. It keeps notes on every weight: a precise 32-bit master copy and two running averages. Those notes are the **optimizer state**, and they're much bigger than the weights.

So we build a platform that does four things:

- It starts one run on thousands of machines, and keeps them in step, on the right text.
- It saves the run without stopping it for long, and never offers a save that can't be loaded.
- It finds a stopped or slow machine and replaces it, with nobody awake.
- It notices when a machine is quietly wrong, names it, and undoes what it did.

How well? At least nine tenths of the run's time becomes training that counts. A stopped machine costs about ten minutes, at any hour. And every path of recovery is rehearsed before it's needed.

We leave out choosing the model and its data, dividing the cluster between groups, and serving the model afterwards.

## The numbers that matter {#numbers}

**{{ideal_days}} if nothing ever stops.** That's with every machine at work, and thousands of machines never go that long without a stop.

**{{train_state}} of training state.** Training keeps the weights, the nudges being worked out for them, and the optimizer state. One accelerator holds {{hbm_bytes}}, so all of this has to be split.

**{{fail_gap_h}} between stops.** One machine runs for months. But the run needs all {{machines}} of them, so whenever any one stops, the run stops.

**{{save_bytes}} in one save.** The store needs most of a minute to take that in. That's too long to stop everything for, many times a day.

{{figure: how-often}}

Stopping isn't an accident here. It's a normal part of every day, so saving and restarting have to be cheap, and need nobody.

{{all-numbers}}

## Step 1: Train many copies in step {#copies}

The simplest run is one machine. It reads some text, guesses each next token, nudges the weights, and repeats. For this model and this much text, even if it all fitted, that would take {{one_machine_years}}.

> Think first: One machine would need lifetimes. How do thousands of machines share one training run and still end with one model?

Put a copy of the model on many groups of machines, and let them share each step. For now, picture one copy as one box. A step has four parts:

1. Each copy reads its own share of the step's text.
2. It runs forward to a guess, then backward to a **gradient**: the change each weight should get, judged from that share alone.
3. All copies average their gradients over the network.
4. Each copy applies the same average.

Here's one weight in two copies. Copy A's text says raise it by 0.5. Copy B's says lower it by 0.1. The average is up 0.2, and both apply that.

{{figure: one-step}}

Neither copy moved by its own number. They started the same and made the same change, so they stay one model. This is **synchronous data parallelism**: copies of the model train on different text, and average their gradients in every step.

| Option | Verdict |
|---|---|
| One copy, its layers handed out along all the machines | Breaks: the model has {{layers}}, not enough to go round |
| Copies that train alone, and average their weights once in a while | Works at a cost: less waiting, but the copies drift apart in between, which can change what the model learns |
| Copies that average their gradients every step | Our pick |

With all {{machines}} at work, a step takes {{step_s}}, and the run takes {{ideal_days}} if nothing stops.

The cost: nobody can average until everybody has a gradient. So every step waits for its slowest copy, and one stopped machine stops them all.

We also drew a copy as one box. This model doesn't fit in one machine.

## Step 2: Give each accelerator its part {#fit}

One copy's weights are {{weight_bytes}} at 16 bits, and a whole machine holds {{machine_mem}}. Training keeps more than weights. With gradients and the optimizer state, it's {{train_state}}.

> Think first: A copy is bigger than a machine, and training keeps several times more than the weights. What does each accelerator hold?

First, the cut. A copy needs its weights and gradients in every step, so we spread one copy over {{copy_machines}}. Each machine takes a sixteenth of the layers, and cuts each of those layers across its {{per_machine}}. That gives us {{copies}} of the model.

The accelerator also needs room for middle results: what the forward pass worked out, kept until the backward pass has used it. We measured {{act_bytes}}. Now add the optimizer state.

{{figure: memory@whole}}

With all its optimizer state in every copy, each accelerator needs {{whole_mem}}. It has {{hbm_bytes}}.

So ask who needs that state. It's read only at the end of a step, when the weights are updated. And it's the same in every copy, since every copy makes the same updates. The run keeps {{copies}} of something it needs once.

Keep one, and share it out over the whole run. This is **optimizer state sharding**: the run keeps one optimizer state, and each accelerator holds and updates its own small part.

{{figure: memory}}

A step now ends a little differently. Each accelerator gets the averaged gradient only for its own part. It updates that part, and sends the new weights to the other copies. One accelerator's share is {{state_part}}, so it needs {{part_mem}} in all. A third of its memory stays free, for longer text and sudden peaks.

| Option | Verdict |
|---|---|
| A copy across {{copy_machines}}, each copy with all its optimizer state | Breaks: {{whole_mem}} doesn't fit |
| The same, with a copy across twice as many machines | Works at a cost: it fits, with about half the free room of our pick, and still keeps the same state 64 times over |
| A copy across {{copy_machines}}, one optimizer state for the whole run | Our pick |

A split costs traffic, so count it. This is what one accelerator sends in one step:

| What it sends | Over | Time |
|---|---|---|
| Partial results, to join the slices of each layer | the fast link inside its machine | {{swap_s}} |
| Each layer's output, on to the next layer's machine and back | the network | {{hand_on_s}} |
| Its gradients out, and its new weights back | the network | {{sync_s}} |

End to end that's {{send_s}} of a {{step_s}} step, and it's already counted in the {{busy}} of peak speed we expect. The swaps inside a layer are the largest, and the network is nine times slower than the fast link. That's why a layer is only cut inside one machine.

The cost: the run's only full optimizer state is now spread over every machine. Lose any one, and a piece of it is gone. And the run needs every machine before its first step, while other groups want machines too.

## Step 3: Place every machine at once, or none {#gang}

The cluster has 3,000 machines. Hana's run takes them as they come free, and holds 1,700. Another group's job needs 1,400 and holds 1,300. None are left. Each job waits for the other, for ever, and every machine is paid for and idle.

{{figure: two-jobs@as-they-come}}

> Think first: Two big jobs want machines from the same cluster. How does either one ever get to start?

Hana can't start with 1,700 and add the rest later. The model is cut to fit an exact set, and with places empty a piece of it is missing.

So treat the run as one request. The scheduler, the cluster's program that hands out machines, sets them aside for one big request at a time. It hands them over only when it has all of them. If the set isn't complete by a deadline, it lets go of every one, and the request goes back in line.

This is **gang scheduling**: giving a job every machine it asked for at once, or none.

{{figure: two-jobs}}

Hana's request is first in line, so the other job holds nothing while hers fills up. At 12:48 the last machine comes free. All {{machines}} are handed over together.

Now the run gets a program of its own, the **controller**, which starts, watches and restarts it. It runs apart from the training machines. Before step 1 it does two things:

1. It writes the run in the registry, a small database: which text snapshot, which code, which settings. Those never change afterwards.
2. It tells each accelerator its place, such as "copy 76, fourth machine, second slice", and starts them all.

The cost is that machines already set aside sit idle until the last one comes free. Short jobs that will end in time may use them meanwhile.

The run is going. How long until one of its machines stops?

## Step 4: Copy the state out, then write it {#save}

One of the {{machines}} stops every {{fail_gap_h}}, and the whole run stops with it. The run needs {{ideal_days}}. If each stop sent it back to the start, it would never finish.

> Think first: Something in the run stops several times a day. How do you save this much state that often, without losing the day to saving?

A save, also called a *checkpoint*, is everything needed to carry on from one step. The optimizer state holds the 32-bit master of every weight, so the 16-bit weights can be made from it again. So a save is the optimizer state, {{save_bytes}} in all.

Writing that to the store takes {{write_s}}. If the run stops while it writes, saving often is expensive and saving rarely is worse, since every stop then throws away more steps. The best interval in between is {{stop_gap_min}}.

{{figure: saves@stop}}

So don't make the run wait for the store. After an update, each accelerator copies its own part into its machine's main memory. That pauses the run for about a hundredth of a second. Then the next step begins, and the machine writes the copy to the store while training goes on.

{{figure: saves}}

This is an **asynchronous checkpoint**: a save copied to main memory in a moment, then written to the store while training goes on.

What does it cost? Training runs {{write_drag}} slower while the write lasts. So one save costs {{save_cost_s}} of training, in place of {{write_s}}. Cheaper saves can come more often, and we make one after every {{save_every}}, about four minutes apart.

| Option | Verdict |
|---|---|
| Stop the run and write, every {{stop_gap_min}} | Works at a cost: only {{stop_useful}} of the time is training that counts, with the restarts of about six minutes that step 8 works out |
| Stop the run and write, once a day | Breaks: with about eight stops a day, the run would almost never get from one save to the next |
| Copy to main memory, write in the background, every {{save_every}} | Our pick: {{useful}} of the time counts, with the same restarts |

For now, a person brings the run back. They find another machine, and start the training programs again from the last save.

The cost is a gap. For {{write_s}} after each save, the newest state exists only in the machines' own memory. If one stops then, that save is lost.

And that's what happens. At 2:58, Machine 1204 stops, 14 seconds into writing its part of save 1,240.

## Step 5: Let the last file make a save count {#commit}

Save 1,240 is one file for each accelerator, over sixteen thousand in all. Machine 1204's eight are cut off part way. The other machines finish theirs, so the folder looks full. A restart that picks the newest folder loads a broken state.

{{figure: half-save@cut-off}}

> Think first: Machine 1204 dies while its part of a save is half written. How does the restart know not to use it?

Something has to say "this save is whole", and it has to be written after everything else.

So give every save one more file, the **manifest**: the list of a save's files with their checksums, written last. A checksum is a short number worked out from a file's bytes, so one changed or missing byte shows.

1. Each machine writes its files under names that carry the step, never over an older save.
2. It reports each file's name and checksum to the controller.
3. When every accelerator has reported, the controller writes the manifest.
4. Then it points the registry's "newest save" at that manifest.

A restart follows the registry's pointer and looks at nothing else. As it loads, each accelerator checks its file against the checksum. A folder with no manifest is not a save, however full it looks.

{{figure: half-save}}

At 2:58 the controller has 16,376 reports for save 1,240. The last eight never come, so there is no manifest, and the registry still points at save 1,200. The run goes back there and does steps 1,201 to 1,242 again. A cleaner deletes the leftover files later.

| Option | Verdict |
|---|---|
| Load the newest folder that has every file | Breaks: a file cut off part way is still there by name |
| Write each save over the last one | Breaks: a stop in the middle ruins both |
| A list written last, and a pointer to it | Our pick |

The cost: a stop during a write goes back one save further, and does about four minutes more of work again.

Every accelerator now holds the state after step 1,200. But the programs that read the text are somewhere else.

## Step 6: Work the reading out from the step {#data}

The weights are back at step 1,200. The readers aren't. A reader is a separate program on each machine that fetches text ahead of time. On the machines that didn't fail, the readers kept running, and they stand at step 1,243. The new machine's reader starts at the very beginning.

{{figure: reading@carry-on}}

So the copies now train on different steps. And the text of steps 1,201 to 1,242 is never learned, because the weights that learned it are gone. No error shows.

> Think first: The weights went back 42 steps. What should each copy read next, and how does it know?

The fault is that a reader remembers its place. Take that memory away.

Before the run, all the text is put in one shuffled order, decided by a single number, the seed. The step number then says which examples belong to a step, and the copy's number says which of those are its own.

So any machine can work out any step's reading from four things: the snapshot, the seed, the step and its copy number. This is a **deterministic sampler**: a reader that works out its text from those alone, and remembers nothing.

{{figure: reading}}

Try it for copy 76, Machine 1204's copy. Each step takes {{batch_seqs}}, so the first 1,200 steps used places 0 to 4,915,199 of the order. Step 1,201 starts at 4,915,200. Each copy takes 32, and copy 76 starts after 75 others. It reads places 4,917,600 to 4,917,631, exactly as it did the first time.

Two more lines go in the manifest: the step and the seeds. After a restart, every reader works out step 1,201 from them.

Steps 1,201 to 1,242 are read twice, but not learned twice. The weights that learned from the first reading were thrown away. In the model that's left, each example is learned once.

Two small checks prove it. Before each average, every copy says which step it's on, and the average goes ahead only if all agree. And each copy notes the places it read, by step, so anyone can check later that none was skipped.

The cost is that the order can't change while the run goes. New text, or a different batch size, needs a recorded change at a known step.

All of this began when somebody restarted the run. It's three in the morning. Who noticed?

## Step 7: Watch the step, not the heartbeat {#detect}

Machine 1204's network card is dead, but the machine is up. On every machine runs an agent, a small helper program. Every few seconds it says "alive" over a second, slower network used only for control. That is a heartbeat. 1204's agent sends it too, and so do the other 2,047.

{{figure: green-lights@heartbeats}}

Every light is green, and nothing trains.

> Think first: Every machine says it is alive, and the run has not moved for a minute. How do you find the one that stopped it?

Judge the run by its step number. A step finishes only when every machine has done its part. So while steps finish, no machine is dead.

The controller keeps a **watchdog**, a timer that each finished step sets back to zero. After {{notice_s}} without a step, about ten steps' worth, it fires. Before the first step after a start it allows ten minutes, because starting takes a while.

Then it has to name one machine out of thousands. They all wait for each other, so they all report the same long step. So the controller asks every agent one question: what is your machine waiting for?

{{figure: green-lights}}

1. The other copies wait for copy 76. That leaves sixteen machines, 1201 to 1216.
2. Inside copy 76, the waits end at two messages that were sent and never arrived: one from 1203 to 1204, and one from 1204 to 1205.
3. The two share one machine. So 1204 is named.

A machine that doesn't answer at all is easier: it's named at once. If only one message is stuck, either end may be at fault, so the controller takes both out.

The agents also find a machine that is slow, not stopped. Each reports how long its machine worked and how long it waited. One that works far longer than others with the same layers stands out, while steps still finish.

The cost is a minute of the whole run at each stop. A shorter timer would save part of it. But now and then it would restart a healthy run that had one slow step.

At 2:59 Machine 1204 is named. Repairing it takes two days.

## Step 8: Keep machines ready beside the run {#spare}

A repair takes {{repair_h}}, and the run loses a machine every {{fail_gap_h}}. If it waited for each repair, it would hardly ever run.

> Think first: Machine 1204 will be back in two days. What does the run do now, and how many machines does it take to be ready for that?

Reserve {{spares}} together with the run, close to it on the network, with the software already loaded. Each is a **hot spare**: a machine kept ready beside the run to take a lost one's place.

The controller gives 1204's place, copy 76's fourth machine, to Spare 7. Then every process on every machine starts again and loads the newest whole save. Why all of them, when only one was lost? The others hold the state after step 1,242, and the save holds step 1,200. Mixing the two isn't one model.

{{figure: night@lost}}

From the last finished step to training again takes {{restart_min}}. That's a minute to notice, five to swap and start, and under half a minute to load. With the steps to do again, an average stop costs {{fail_cost_min}}. With the saves counted too, {{useful}} of the run's time is training that counts.

| Option | Verdict |
|---|---|
| Wait for the repair | Breaks: a stop would last far longer than the time between two stops |
| Go on without copy 76 | Works at a cost: no spares to pay for, but the batch shrinks, fifteen good machines sit idle, and the reading must be divided again at each stop |
| Keep a second copy of each optimizer share in another machine's memory | Works at a cost: fewer steps to do again, but the restart, over two thirds of a stop, stays |
| Hot spares, and a restart from the newest save | Our pick |

How many spares? Count the machines that are away at once.

{{figure: pool}}

Usually {{away}} are in repair, and in a bad week {{away_bad}}. Then leave room for one bigger accident. Sixteen machines share a switch, the box that joins them to the network, and a broken switch takes them all. Step 10 gives the rest a job. A repaired machine is tested, then joins the spares.

The cost is about three parts in a hundred on the bill, whether the spares work or not. And the restart is now the largest loss at each stop.

At 3:04 the run is training again, with Spare 7. At 3:09, Machine 1204 comes back to life.

## Step 9: Give every restart a new number {#attempt}

Just after it was named, Machine 1204 dropped off the control network as well. So it never heard that it was replaced. At 3:09 its card resets itself, and 1204 carries on with the work it had: writing its old part of save 1,240.

{{figure: night}}

Just then, the run is making save 1,240 a second time. 1204 finishes its files and reports: "save 1,240, my part is written." Spare 7 is still writing the real ones, under the same names.

{{figure: late-report@believed}}

If the controller believes the report, it writes a manifest for a save that isn't whole.

> Think first: The machine you replaced wakes up and carries on with its old work. What stops it from spoiling the run?

A stop order wouldn't have reached 1204, since it was off the network. The controller can never be sure that a silent machine is dead. So make a wrong guess harmless.

The registry holds the run's attempt number. The controller raises it before it does anything else at a restart. Every process is started with that number, and every file name, report and message carries it. Whoever receives one compares, and refuses an older number.

A number used this way is a **fencing token**: it goes up at every restart, so work sent under an older number is refused.

{{figure: late-report}}

At 2:59 the attempt went from 1 to 2. So 1204's report says attempt 1, and it's refused. Its files sit under attempt 1's names, which no manifest lists. At 3:09 and 20 seconds Spare 7 reports under attempt 2, and save 1,240 counts. Hearing "refused", 1204 stops itself and goes to repair.

The registry checks too. It moves its "newest save" pointer only if the attempt in the request is still the current one, and it checks and writes in one step, so nothing can slip in between.

The cost is that the number has to be checked everywhere. One place that forgets, such as a shared folder with fixed names, lets the old machine back in.

We can now lose any machine and go on right. On day nineteen, Machine 877 doesn't stop and doesn't slow down. It is wrong.

## Step 10: Do a machine's step again elsewhere {#recheck}

One machine gives a silent wrong number about every {{machine_wrong_h}}. Across the run, that's one every {{wrong_gap_days}}.

{{figure: wrong-number@average}}

Machine 877's gradient is a little wrong. It goes into the average, so every copy takes in the same small mistake. The copies still agree with each other. The *loss*, the run's measure of its own errors, still looks smooth, because it jumps about more than this by itself.

This is **silent data corruption**: a machine that computes a wrong number, with no error and no crash.

> Think first: The loss is smooth and every machine is up. How would you find out that one of them computes wrong?

Ask a second machine to do the same work. {{checkers}} go round the run, one machine after another:

1. The machine being checked keeps its weights and everything its neighbours sent it in one step. It also keeps a checksum of the gradient it worked out.
2. It hands these to the spare over the network, {{handed_bytes}} sent slowly in the background.
3. The spare does the same sums and compares checksums. The sums run in a fixed order, so two healthy machines agree to the last bit.
4. If they differ, a second spare decides who is wrong. A machine that is wrong is taken out.

{{figure: wrong-number}}

One check takes {{check_s}}, so a round of the whole run takes {{sweep_h}}. Machine 877 was checked at 8:10 and was right. At 12:26 it's wrong, and a second spare agrees.

Taking it out isn't enough. The weights have been learning from its gradients since some moment after 8:10.

{{figure: how-far-back}}

So the run goes back to a save older than the last good check: the one from 8:00. That's why we keep one save an hour for a day, and not just the newest few. The controller raises the attempt, marks the later saves as not to be used, and the run reads the same text again.

Going back costs {{rollback_h}} on average, or {{rollback_cost}} of machine time. That leaves {{useful_all}} of the run's time as training that counts.

| Option | Verdict |
|---|---|
| Watch the loss and the size of the gradient | Works at a cost: free, and it catches a wild number. A slightly wrong one passes, and no machine is named. We keep it |
| Compare the weights of all copies after each step | Works at a cost: cheap, and it catches a copy whose memory went bad. A wrong gradient reaches every copy, so they still agree. We keep it too |
| Do a step again on another machine | Our pick: it finds wrong arithmetic the other two miss, and names the machine |

The costs: sums in a fixed order run a little slower. And a check proves one gradient right, not the hours between, nor the update after it. A chip that is wrong only now and then can pass. So going back one round is a good bet, not a proof.

The run just leaned on a save hours old, by a path it rarely takes. How did we know it would work?

## Step 11: Break it on purpose, before it breaks {#rehearse}

Real stops test one path about eight times a day: the newest save, and one spare. Nobody knows if an hours-old save loads, or what happens if a machine stops during a restart.

> Think first: You have never needed the save from five hours ago. How do you know it will load, and train on the right text?

Test the paths that real stops don't.

First, the code. Before a change to the platform is used, a small model trains with it on a few machines. A script kills a process at each moment that matters. This is **fault injection**: breaking a small run on purpose, at chosen moments, to see that it recovers.

{{figure: kill-points}}

After each kill, two things must hold. The run comes back alone, from the save the picture says. And the places it reads match those of a run that was never stopped.

Suppose a new version forgets to put the seeds in the manifest. Every file is whole, and every checksum passes. But the small run is killed after step 60, and what it reads in step 61 doesn't match. The change is refused, weeks before Hana's run would have needed that line.

Then, the saves. A spare that isn't busy reads each hourly save back from the store. It compares every checksum. Then it builds one part's weights from the save, and compares them with a checksum the training machines noted at that step. Only then is the save marked as tested, and only tested saves are kept to go back to.

If one fails, an alarm rings, and the next save is tested in its place.

Checksums alone aren't enough. They show that the bytes are the ones written, not that something was never written.

The cost is that every change waits for the drill. And a small run can't show what only happens at full size, such as a store that slows down under every machine at once.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

What is kept, and where:

{{figure: stored}}

First, one ordinary step, and the save after it.

{{figure: flow-step}}

And a stop, from the last finished step to training again.

{{figure: flow-stop}}

## In the interview {#interview}

Get the run going quickly, then spend your 45 minutes on what breaks it.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the model, the machines, how often they break, what must never happen |
| 10 | Steps 1 to 3: copies in step, what each accelerator holds, every machine at once |
| 12 | Steps 4 to 6: saves in the background, what makes a save count, what to read next |
| 10 | Steps 7 to 9: noticing, replacing, and the machine that comes back |
| 8 | Steps 10 and 11: a machine that is quietly wrong, and how recovery is tested |

Work out the time between stops early, on the board. It takes one division, and it's the reason for almost everything after step 3.

Expect pushes on how much of the paid time is training, a slow machine, a slow store, and a dead controller. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

1. Too much work for one machine: many copies, one averaged gradient, every step.
2. A copy that doesn't fit: cut it over sixteen machines, and keep one optimizer state for the whole run.
3. Two jobs that block each other: every machine at once, or none.
4. A stop every few hours: copy the state out in a moment, and write it beside the training.
5. A save cut off half way: a manifest, written last, makes a save count.
6. Readers that lost their place: work the reading out from the step.
7. Green lights and no progress: a timer on the step, then follow the waits.
8. A repair that takes days: spares beside the run, and everyone reloads.
9. A machine that comes back: an attempt number that makes old work harmless.
10. A machine that is quietly wrong: do its step again elsewhere, and go back past the last good check.
11. Recovery nobody has tried: kill a small run on purpose, and read old saves back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Where the paid time goes {#bill}

Here is what a hundred hours of the run lose.

{{figure: paid-time}}

That leaves {{useful_all}} as training that counts, so {{ideal_days}} of training really take {{wall_days}}. The spares are paid for on top of the run's hours. Count them in, and {{paid_useful}} of what we pay for is training. The whole run costs {{run_cost}}.

Count this from the registry, not from how busy the accelerators look. An accelerator doing a step again is just as busy as one doing it the first time. The registry knows better: it has each attempt's first step, last step, and the save it went back to.

What would we improve first? The restart. It's the largest loss, and most of it is starting thousands of processes. Keeping them alive and only swapping the lost machine's would cut it.

Second, the steps done again. The weights exist {{copies}} times, but each optimizer share exists once. So after every step, each machine could keep its share in its own main memory and in a partner's. That takes about two hundredths of a second. If one machine is lost, its partner still has the piece, and no step is done again. Saves to the store stay, for two partners lost together and for going back hours.

What if we use twice the machines? Steps take half as long, but stops come twice as often, and each still costs a restart. After saves and stops, {{useful_twice}} of the time counts, down from {{useful}}.

### Why sixteen machines a copy {#sixteen}

Cutting a layer across a machine's accelerators is **tensor parallelism**. Putting different layers on different machines, and passing each text along the row, is **pipeline parallelism**. Swaps inside a layer are the largest traffic, so they stay on the fast link. Only finished layers cross the network.

How long should the row be? Eight machines a copy also fit, once the optimizer state is shared out. But each accelerator then has half the free room, and twice the gradients to send. Thirty-two leave more room, but the row is twice as long to fill.

Filling matters, since the last machine waits until the first sequence reaches it. If each machine held one block of neighbouring layers, a row of sixteen with 32 sequences would sit idle for about a third of each step.

So each machine holds its layers in several small slices, from places spread through the model. Work then reaches every machine early, and the wait shrinks to a few parts in a hundred. The price is that text crosses the network more often. The traffic we counted in step 2 already assumes a crossing after every layer.

### A machine that is slow, not stopped {#slow-machine}

One machine's step takes a fifth longer, because a chip runs hot. Everyone waits for it, so the whole run is a fifth slower. That costs {{slow_cost}}.

A swap costs one restart, {{restart_min}}. So it pays if the machine would otherwise stay slow for more than {{slow_even_min}}. A machine that has been slow for a few minutes, and shows a cause such as heat or a worn link, is likely to stay slow. A slow moment is left alone.

Then it picks the time. Right after a save counts, there are almost no steps to do again.

If we're warned that a machine will be taken away, we save first, then swap.

### When the store slows down {#slow-store}

For an hour, the store is ten times slower. A save now takes eight minutes to write, and the next one is due after four.

{{figure: skipped-save}}

Training goes on. When a save is due and the last one is still being written, every machine skips it. The controller decides that for all of them, so no machine's memory has to hold two copies.

What gets worse is a stop. The newest whole save is older, so if a machine dies in that hour, the stop costs about twice as much. An alarm watches the age of the newest whole save, because nothing else would show the trouble.

A restart also takes minutes longer to load. A second copy in a partner machine's memory, as in "Where the paid time goes", avoids most of those loads.

### When the controller stops {#controller-down}

Steps don't pass through the controller, so training goes on. What stops is everything around it: no save is made to count, and no stop is noticed.

A standby takes over within seconds. It does so by raising a second number in the registry, the controller's own. If the old controller was only slow and wakes up, its number is too low and the registry refuses it, just as it refused Machine 1204.

Everything the new controller needs is in the registry: the attempt, who has which place, the newest save. Suppose half the reports for a save were in when the old one died. The machines send them again to the new one. If one can't, that save never counts.

The registry itself runs as three copies that agree on each write. If it's down, steps still go on. But no save counts and no restart begins until it's back.

### When the spares run low {#few-spares}

Suppose repairs take a week in place of two days. Then about 57 machines are away at once, nearly the whole pool.

Watch how many days the spares will last, not how many there are. When that gets short, give things up in order:

1. Stop the checks, and use those spares. The run is then blind to wrong machines, so this is written down, and older saves are kept longer.
2. Borrow machines from less urgent jobs.
3. Leave a slow machine in, if the run still gains by it.

A broken switch takes sixteen machines at once. The controller looks for what the lost machines share before it uses up sixteen spares. If the switch will be back in minutes, waiting and restarting on the same machines is cheaper.

### When the same step crashes twice {#same-step}

The run crashes in one step, restarts with a spare, and crashes at the same step on a different machine. That's probably not the machine. It's the text or the code.

So at the second crash in one step, the controller stops using up spares. It goes back to a save before that step, leaves that step's examples out, and records what it left out. The list of what the model learned from stays true.

If the run crashes there again, the fault is in the code. It stops, and calls a person. The same rule helps when the loss suddenly jumps while every machine passes its check. Suspect that step's text first.

### Other groups on the same machines {#other-teams}

The cluster is shared. How do we show that one group never sees another's text or weights?

Each run has its own identity. It can read its own snapshot and write its own folder of saves, and nothing else. The store checks this, not the run's own code. The checking spares work under the run's identity too.

A machine is wiped before another group gets it: the accelerators' memory, main memory and the disks. A test job then runs on it and looks for anything left over. If it finds something, the machine is held back.

Each run also gets a fixed share of the store's speed, so one group's saves can't slow another's.
