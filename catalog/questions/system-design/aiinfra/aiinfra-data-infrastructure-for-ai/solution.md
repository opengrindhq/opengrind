## The question {#question}

A research lab trains models on photos, text and logs. Build the system that takes the raw data in, cleans it, gives each dataset a version, and feeds it to hundreds of accelerators for weeks without making them wait. An **accelerator** is a chip built for a model's sums, such as a GPU.

{{figure: question}}

We'll follow one training run. Maren starts it on {{accelerators}}, and it lasts {{run_days}}. On day four one of her machines dies. In the first week, two more teams want to start runs as large as hers.

We'll follow one source of data too. Harrowgate is a large picture agency. It sends numbered batches of photos with captions, each batch from one place. On day ten Teo, Maren's colleague, opens a few of them. Under a red tram he reads "a heron on the pier". Every photo carries the caption of the next one, and Maren's run has been reading them since its first step.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is a training job, and how fast does it take data? | {{accelerators}}, {{acc_per_machine}} to a machine. Each takes {{samples_per_acc}} a step, and the training team measured a step at {{step_s}}. A run lasts {{run_days}}. |
| What is the data, and how big is a sample? | By count, {{image_pct}} are photos with captions, about {{image_bytes}} each. The rest are text and service logs, a few thousand bytes each. After cleaning there are {{version_samples}}. |
| Where does the data live, and how fast can we read it? | In a store that many teams share. Training may take {{store_bw}} of it, and {{read_limit}}. Each machine has {{disk_bytes}} of local disk you may use. |
| Is the store always that fast? | No. About {{slow_per_day}} a day it drops to {{slow_bw}} for {{slow_min}}, while other teams load it. |
| How does new data arrive, and what goes wrong with it? | In numbered batches, every day, from web crawls, photo feeds, text dumps and service logs. The first {{raw_bytes}} should be in within {{load_days}}. Some batches are broken. Some are fine as files and wrong as data, and that can be found days later. |
| What does "reproducible" have to mean? | Given a run's record, the same samples can be read again in the same order, months later. A restart may not repeat or skip any. |
| May every team read everything? | No. Some feeds hold customers' words, and only some teams may read them. |

A **sample** is one thing the model learns from: a photo with its caption, one text, or one log record. A **feed** is one source that sends us batches.

So the system does four things. It takes in raw batches, cleans them and drops exact copies. It names dataset versions that a run can be tied to and repeated from. It feeds every accelerator, in a shuffled order, for the whole run. And it can take a bad feed out, for later runs and for the one that is reading it.

How well? The accelerators wait for data less than {{wait_goal_pct}} of the run, slow store included. A restart, on as many machines or fewer, repeats no sample and skips none. And for any run, we can say which samples it read.

We leave out how the store keeps its bytes. The training platform saves the model itself, and we give it our place in the data to save with it. Judging how good a text or a photo is belongs to the text and image teams. They give us a filter to call.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{job_bw}} for the whole job.** That's the pace everything is held to. The store's usual speed covers it, and its slow one is far below.

{{figure: pace}}

**{{job_samples}}.** If every sample were its own file, this is how many files the job would ask for.

**{{version_bytes}} of cleaned data.** That's far more than one machine's disk holds, so data has to arrive while training runs.

**{{passes}} through the data.** The run is long enough to read everything again and again. So whatever a machine keeps can pay off more than once.

{{all-numbers}}

## Step 1: Stream samples while training runs {#stream}

The simplest plan copies the data to the machines before training starts. It doesn't fit. The data is {{version_bytes}}. Even one machine's part of it is {{machine_share}}, and a machine's disk holds {{disk_bytes}}.

> Think first: The cleaned data is far bigger than a machine's disk. How do samples reach the accelerators, and how fast must they come?

So we leave the data where it is and read it as training goes. It lives in an **object store**, a service that keeps files and hands them out over the network. Each machine runs a **data loader**, a program that fetches samples, opens them and hands them to the accelerators.

How fast must it be? Training moves in steps. In one step, each accelerator takes a small set of samples and learns from it. Then all of them share what they learned, and only then does the next step begin. So one accelerator that waits for samples makes every other one wait.

{{figure: one-waits}}

Now work out the pace. One accelerator takes {{samples_per_acc}} every {{step_s}}, and an average sample is {{avg_sample}}. That is {{acc_bw}}. For the whole job it is {{job_bw}}.

The store gives {{store_bw}}. On an ordinary day it keeps up, with room to spare.

The cost is that training now depends on the network and on a shared store, at every step, for weeks. And we've only counted bytes. We haven't asked how many separate reads they take.

## Step 2: Pack samples into large files {#pack}

Say each sample is a file of its own. Then the job asks the store for {{job_samples}}, one read each. The store allows it {{read_limit}}. The bytes fit, and the reads don't.

> Think first: The store can send the bytes but can't answer that many reads. How should samples be laid out?

{{figure: reads@one-each}}

Join them. A packing job writes the cleaned samples into large files, each called a **shard**: one large file that holds thousands of samples. Ours hold {{shard_samples}}, all from one batch and all of one kind. An index at the end of the file says where each sample starts.

A shard of photos is about {{shard_bytes}}. The loader doesn't take it in one go. It reads in ranges, a stretch of {{range_bytes}} at a time, which gives it over a hundred photos for one read.

{{figure: reads}}

The bytes are the same as before. The reads fall to about {{range_reads}}, far below the limit.

Why not one huge file? One bad batch would mean writing it all again, and the work couldn't be dealt out among machines.

The cost comes from reading in long stretches. Each stretch hands over samples with their neighbours, and those came from the same batch.

## Step 3: Shuffle shards, then shuffle inside a window {#shuffle}

One of Harrowgate's shards holds {{shard_samples}} photos of the same harbour. Read end to end, it is all that one accelerator sees for {{window_steps}}. Training wants each step to look like the whole of the data, so a model fed this way learns harbours for a while and then forgets them.

> Think first: Training wants a random mix in each step, and the store wants long reads. How do we get both?

{{figure: mix@end-to-end}}

Shuffle twice. The first shuffle is of whole shards. A **seed**, one number chosen at the start, deals the shards out among the accelerators for the whole run. It also puts each accelerator's shards in a new order on every **pass**, one reading of all the data.

The second shuffle is of samples. Each accelerator keeps {{open_shards}} open at once and draws from all of them. The samples fill a **shuffle window**, a stretch of samples held in memory. The loader shuffles the window and hands it out. When it's used up, the next one is filled.

{{figure: mix}}

One window lasts {{window_steps}}. Across the job, a step can now draw on {{step_shards}}, and every read from the store is still a long one.

| Option | Verdict |
|---|---|
| Pick random samples from the store | Breaks: back to a read for every sample |
| Shuffle the order of the shards only | Breaks: each accelerator still sees one shard end to end |
| Write a freshly shuffled copy before every pass | Works at a cost: the best mix, for writing {{version_bytes}} again every {{pass_days}} |
| Shuffle the shards, then a window drawn from many open ones | Our pick |

The cost is a mix that isn't perfect. Two samples of one shard still meet more often than by pure chance. And each accelerator sees the same shards on every pass, in another order and other company.

Notice one thing for later. The seed fixes the whole order before anything is read. Any loader can work it out alone, from the seed and the list of shards.

## Step 4: Read an hour ahead onto local disk {#ahead}

About {{slow_per_day}} a day, the store gives {{slow_bw}} instead of {{store_bw}}. The job takes {{job_bw}}. Even with those few bytes still arriving, the windows in memory run dry in {{window_lasts_s}}. After that, every accelerator waits.

A slow half hour costs {{stall_min}} of training. Over the run that is {{stall_pct}} of the time, where {{wait_goal_pct}} is allowed.

> Think first: The store drops to a tenth of its speed for half an hour. What keeps the accelerators going?

{{figure: slowdown@memory}}

Fetch far ahead. The order is known in advance, so the loader knows which shards it needs next. It reads an hour ahead of training and keeps those bytes on the machine's own disk. This is **prefetching**, fetching data before it is needed.

{{figure: slowdown}}

When the store slows, training goes on from the disk. The store still sends a quarter of what training uses, so the lead shrinks by about three quarters of a minute every minute. After {{slow_min}} more than half of it is left. Once the store is quick again, the lead is full after {{refill_min}}.

Why an hour? It takes {{lead_bytes}}, about {{lead_pct}} of the disk. It lasts {{lead_lasts_min}} of a slow store, well past the {{slow_min}} we were told about. It even covers an hour in which the store gives nothing.

| Option | Verdict |
|---|---|
| A window in memory only | Breaks: it is empty in seconds, and the run waits {{stall_pct}} of its time |
| A shared cache of fast machines in front of the store | Works at a cost: one more system to run, and it is shared too, so another team's load can slow it |
| An hour ahead, on the disks the machines already have | Our pick |

The cost is the start of a run, which has no lead yet. A slowdown in the first hour can still stall it. The order also has to be fixed in advance, so nothing may pick the next file on the spot.

A lead rides out a store that is slow for a while. It does nothing about a store that is asked for too much all day.

## Step 5: Keep a fixed part of the data on disk {#pin}

In the first week, two more teams want runs of the same size. Three runs together take {{three_cold}}, all day long, and the store gives {{store_bw}}. Reading further ahead can't help. A lead moves the bytes earlier and takes none away.

Yet each run reads the same data {{passes}}.

> Think first: Three runs ask the store for more than it has, and each reads the same data again and again. What should a machine keep?

A **cache** is a copy kept close by. The usual rule for a full cache is to drop whatever was used longest ago. Try it on five shards, A to E, and a disk with room for three.

{{figure: five-shards@oldest}}

The first pass reads A to E in order, which leaves C, D and E on disk. The next pass has a new order. B isn't there, and fetching it pushes C out. By the time C's turn comes, it's gone. Only E is found.

Now choose A, B and C once and never drop them. Three of the five are found on every pass, whatever the order.

{{figure: five-shards}}

This is a **pinned cache**, a cache whose contents are chosen once and never pushed out. It works because a machine reads the same shards on every pass, since the seed dealt them out once. After the lead, the disk has room for {{pin_pct}} of the machine's shards. The loader pins that many as it first reads them.

Dropping the oldest would find about {{lru_pct}} on disk, less than half as many.

From the second pass on, a run asks the store only for the shards that aren't pinned. That is {{warm_bw}}, and three such runs take {{three_warm}}.

{{figure: demand}}

A run with pins still needs its lead, because the store's slow speed is below even that.

The cost is the first pass, which still reads everything from the store. So three runs can't all start together. Starting them a pass apart, about {{pass_days}}, is safe. And a machine that is replaced starts with an empty disk.

Every machine now holds its own shards, its own order, and its own place in that order.

## Step 6: Work out the place from the step number {#resume}

At step 400,100, on day four, one of Maren's machines dies. The model goes back to its last save, step 400,000. Until tomorrow the cluster has only {{half_machines}} to give her, half of what she had. Which sample comes next, and who reads it?

> Think first: The run comes back on half as many machines. How does each loader know its next sample?

Saving every loader's window with the model would work on the same machines. But the windows of {{machines}} don't say what half as many should read next. Starting the pass again would repeat samples, and nobody could say which.

The trouble is that we dealt shards to accelerators, and accelerators come and go. So deal them to something that doesn't. We cut the work into {{partitions}}, fixed for the whole run. A **partition** is a fixed share of the shards, with an order, open shards and a window of its own.

An accelerator serves {{parts_per_acc}}, with the same {{open_shards}} open among them. It serves twice as many when there are half as many accelerators.

{{figure: restart}}

Every partition gives the same number of samples to every step. So its place follows from the seed and the step number, and there's nothing else to save. A new loader counts forward through the partition's shards, by the number of samples in each. It doesn't read them. Then it fills that one window again.

The model is saved every {{save_steps}}, always where a window starts. A window lasts {{window_steps}}, so step 400,000 is the start of window 12,500 in every partition. Each of the {{half_machines}} takes {{parts_half}}, fills window 12,500, and goes on.

Each step holds exactly the samples it would have held on {{machines}}. The hundred steps after the save are read a second time, but the model that learned from them is gone. So for the model, nothing repeats.

The number of accelerators has to divide {{partitions}} evenly, which is one cost. A partition that moves to another machine leaves its pinned shards behind, so they come from the store again. And with half the machines, each step takes about twice as long.

The place is worked out from a seed, a step and a list of shards. So far, that list is whatever lies in a folder.

## Step 7: Make a version a list that never changes {#version}

On day five the weekly clean-up adds new Harrowgate photos to the folder. After the next restart, the seed would deal out a longer list, and every place would be wrong. And in spring, nobody could repeat the run.

> Think first: A run may be repeated months later. What exactly is a dataset version, and what stops it changing?

First, fix the shards. Each is named by a **hash** of its own bytes, a short fingerprint that changes when any byte does. A shard is written once and never edited, so its name can only ever mean those bytes.

Then fix the list. A version is a **manifest**, a list with one line for each shard. The line holds the shard's name, its batch, and how many samples it holds. The version's own id is the hash of that list.

{{figure: two-versions}}

Version 12 names {{shards}}, and its list is {{list_bytes}}. Version 13, made on day five, is another list of about that size. It names the old shards again plus the new ones, and not one old shard is copied. Maren's run goes on reading 12.

A **catalog**, a small database, keeps the versions. It also keeps a record for each run.

{{figure: run-record}}

The version alone doesn't fix the order. The seed matters too, and so does everything the loader works the order out with. So the record holds the seed, the loader's code version, the number of partitions, the length of a window, and which shards a partition keeps open. It also holds how many photos, texts and logs go into each window. Change one of these settings and the order changes, so a rerun reads them from the record, never from today's defaults.

| Option | Verdict |
|---|---|
| A folder with a date in its name | Breaks: nothing stops a later job from adding to it |
| A full copy for each version | Works at a cost: truly fixed, for another {{version_bytes}} every week |
| A table that keeps snapshots | Works at a cost: its snapshots are lists of files too, but we'd still have to add the shards' order and counts |
| A list of shards, named by its hash | Our pick |

The cost is that changes come in whole shards. And a shard can't be deleted while any version or run we keep still names it.

A version is only as good as what went into its shards. The next batch from Harrowgate arrives broken.

## Step 8: Hold a broken batch before it is packed {#check}

Batch 731 from Harrowgate was cut off on its way in. Two of every ten photos don't open. Packed as it is, those photos fail inside the loader, in the middle of somebody's run.

> Think first: One batch in a feed arrives half broken. Where do you find out, and what do you do with it?

{{figure: batch-check@arrives}}

Put a check in front of the packing job. First, keep every raw batch as it arrived, so it can be cleaned again later. Then look at three things.

1. **The files.** Does each match its checksum, a short number the feed sent along to prove nothing was lost?
2. **Each record.** A photo opens and has a sensible size. A caption is text.
3. **The batch as a whole,** against the feed's own past. How many records are there, and how many fail?

{{figure: batch-check}}

A few bad records are dropped and counted. A batch far from its feed's usual is put in **quarantine**: held whole, out of the data, until a person has looked. The other batches go on.

Batch 731 has 1,000,000 photos. Usually about 1 in 1,000 of Harrowgate's don't open. This time it is 200,000. Dropping those and packing the rest would be a mistake. When one in five fails, something happened to the batch, and the photos that still open can't be trusted either. So it's held. The feed sends it again, and the second copy passes with 900 dropped.

Is checking every photo too slow? Opening one takes a processor core {{decode_ms}}. Taking in the first {{raw_bytes}} within {{load_days}} keeps about {{ingest_cores}} busy, a handful of machines. More machines make it faster.

The cost is that work, and a person's time. A real change in a feed is held too, until someone looks.

The checks find what is broken. A photo that opens, beside a caption that is text, passes whatever the caption says. And the web crawls keep bringing photos we already have.

## Step 9: Keep one copy of each record {#copies}

A popular photo comes back in every web crawl, with the same caption. A run reads each record {{passes}}. A photo kept twenty times is read twenty times as often, and the model leans towards it.

> Think first: The same photo and caption arrive in two crawls. How is one copy kept, and what if the worker dies halfway?

Give each cleaned record a hash of all of it, photo and caption together. Hashing the photo alone would let the first caption to arrive win, even a wrong one. Then keep an index of every hash we have packed.

A batch first drops the repeats inside itself, keeping the first in its own order. Then it claims each hash that is left. In one step, the index either writes "this hash belongs to batch 88", or answers with the batch that already has it. The record is packed only if the answer is its own batch.

{{figure: claim}}

Two crawls with the same photo can arrive together, and only one of them keeps it. Checking first and writing later wouldn't do. Both would find no hash, and both would keep it.

This is **deduplication by content hash**, finding exact copies by comparing a fingerprint of each record's bytes. The checks of step 8 come first, so a held batch claims nothing.

Why store the batch beside the hash? The worker packing batch 732 claims 600,000 hashes and dies. Another worker starts the batch again.

{{figure: retry}}

An index that only says "seen" would call all of them copies, and they'd be lost for good. Ours answers "batch 732", which is this batch, so they're kept. Packed in the same order, they give the same shards with the same names. The catalog lists a batch once, however many workers finish it.

| Option | Verdict |
|---|---|
| A Bloom filter, a small table of bits that says "probably seen" | Breaks: now and then it says "seen" about a new record, and that record is lost |
| Compare each batch with every shard | Breaks: every batch would read {{version_bytes}} again |
| An index of hashes, with the batch that claimed each | Our pick |

The cost is an index of about {{index_bytes}}, and it grows with every record kept. So it lives on disk, split over several machines by hash. And it finds exact copies only. The same photo at another size gets past.

The data is now clean by every rule we have. On day ten, Teo opens a few of Harrowgate's photos.

## Step 10: Leave a bad feed out from an agreed step {#exclude}

At step 971,000, Teo sees that every Harrowgate photo carries the next one's caption. Maren's run has already read {{bad_seen}} of these samples. If nothing changes, it will read {{bad_left}} more.

> Think first: A feed is found wrong on day ten of a run that has been reading it all along. What happens to that run?

{{figure: captions}}

Later runs are easy. Version 14 is a new list, without Harrowgate's shards. We know which those are, because every line of the list names its batch, and the catalog knows each batch's feed. This is **data lineage**: knowing which batch and feed each sample came from, and which runs read it.

Maren's run is harder. Deleting the shards would make every loader fail on a missing file. Telling each loader to skip them as soon as it hears is no better. Machines hear at different steps, so the record couldn't say what was read.

So the run keeps its version and its seed, and leaves those shards out from one agreed step.

{{figure: pulled@reported}}

1. Teo reports the feed in the catalog, at step 971,000.
2. At the next save, step 971,200, one loader asks the catalog what is to be left out.
3. It writes a line into the run's record, once: "from step 972,800, without Harrowgate". That is the save after this one.
4. It tells every other loader. No loader goes past a save until it has heard.
5. From step 972,800, all of them skip those shards. The others keep their order and move up.

{{figure: pulled}}

Why the save after? The windows that start at this save are filled already. Nobody has filled the next save's, so every machine can still change at the same step.

If a machine dies later and the run goes back to a save, the loaders find the line and leave out the same shards from the same step. If the catalog doesn't answer at a save, nothing changes until the next one. So the place still follows from the seed, the step, the version, and this one line.

| Option | Verdict |
|---|---|
| Carry on, and fix the next run | Works at a cost: simple to repeat, and it goes on learning {{bad_left}} wrong captions |
| Move the run to version 14 | Works at a cost: a new list is dealt out anew, so the pass starts over, about {{repeat_samples}} are read again, and nearly every pinned shard is on the wrong machine |
| Go back to a save from before the feed | Breaks: the feed was in version 12 from the first step, so no save is free of it |
| Same version, without the feed from an agreed step | Our pick |

Maren's run reads {{bad_now}} more of the wrong samples before the agreed step. That can reach {{bad_more}} when a report comes just after a save. Either is small beside what is left.

What the model has already learned stays, and that is the real cost. When Harrowgate sends the right captions, they are new shards in a later version. This run ends without them. Whether to keep the model at all is Maren's call, and now she can see exactly what it read.

We can say what any run read. We can't yet say that it was allowed to.

## Step 11: Let a run read only what its team may {#permission}

The service logs from Support hold customers' words. Maren's team may read them. The team starting the next run may not. Both use the same store, the same index of hashes and, one after the other, the same machines.

> Think first: Some feeds hold customers' words. Where could another team get at them, and how would you show that it can't?

{{figure: places@open}}

Rights start with the feed. Each feed says which teams may read it, and a version may be read only by teams that may read all of its feeds. The catalog checks this when a run starts.

That isn't enough on its own. The shards still lie in a shared store, where a wrong path in one run's settings would reach them. So every place where the logs could cross gets its own check.

{{figure: places}}

- **The store.** Each shard lies under its feed's own path. The loaders get a **scoped token**, a short-lived key that opens the paths of this run's feeds and nothing else.
- **The local disk.** What a loader keeps there is encrypted with the run's own key. The key is gone when the run ends, so the next team on that machine can't read what is left.
- **The index of hashes.** A private feed has an index of its own. Otherwise another team could learn that a text was seen before, just by sending the same one. And a public record could be dropped because a private one came first.

Then show that it holds. Every day, an audit compares what the store handed out with what each run was allowed. A test run with no permission also tries every private feed, and each try has to be refused. The audit finds a crossing within a day. It's the checks that prevent one.

| Option | Verdict |
|---|---|
| One key that opens the whole store | Breaks: any loader could read any feed, and nobody could show that it didn't |
| A store and machines of its own for each team | Works at a cost: right for a team the law requires it of, but shared feeds would be kept many times |
| Rights on each feed, checked at every place, and a daily comparison | Our pick |

This has costs too. A text that is in two private feeds is kept twice. One private feed makes a whole version private. And tokens are renewed hours before they end, so that a catalog that is down for an hour doesn't stop a run.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a new batch, from a feed to a version.

{{figure: flow-batch}}

And Maren's run, which reads what those batches became.

{{figure: flow-step}}

The two halves meet in the list of a version. Batches can arrive, fail or be held at any hour, and no run's list changes.

## In the interview {#interview}

Start from the accelerators, not from ingest. The bytes a second they take decide what a file and an order must be. Everything about versions and bad feeds then has something firm to stand on. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the job's size, the data, the store's limits, what "reproducible" means |
| 10 | Steps 1 to 3: the pace, large files, two shuffles |
| 10 | Steps 4 to 6: an hour ahead, pinned shards, a restart on fewer machines |
| 12 | Steps 7 to 9: versions, broken batches, copies |
| 8 | Steps 10 and 11: a feed found wrong, and who may read what |

Work out the pace early, on the board. Most of the first half follows from it.

Expect pushes on near copies, on a loader that is slow when the store is fine, on deleting data for good, on proving that a rerun read the same samples, and on a job four times the size. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one loader reading from a store, and let each pressure change the design.

1. Data bigger than any disk: stream it while training runs.
2. More reads than the store answers: pack samples into large shards.
3. Neighbours that arrive together: shuffle the shards, then a window drawn from many.
4. A store that slows: read an hour ahead onto local disk.
5. Three runs at once: pin a fixed part of the data on each machine.
6. A machine lost: deal the work to fixed partitions, and work out the place from the step.
7. A folder that moves: a version is a list of shards that never changes.
8. A broken batch: compare it with its feed's past, and hold it whole.
9. The same photo again: claim its hash, with the batch beside it.
10. A feed that is wrong: leave it out from one agreed step, written in the run's record.
11. Data not everyone may read: check rights at every place, and compare every day.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Keeping the mix of kinds steady {#mix}

A photo costs an accelerator more work than a short text. If one accelerator draws mostly photos in a step, everyone waits for it. So chance shouldn't decide the mix.

Each partition keeps one shard of each kind open, and draws a fixed count from each for every window. A window of {{part_window}} holds 614 photos, 307 texts and 103 logs. The loader then spreads each kind evenly over the window's steps, and shuffles within that.

{{figure: kinds}}

Fixed counts also keep step 6 simple, since the place in each shard is a multiplication.

What if short video joins as a fourth kind? One clip may weigh as much as a hundred photos. Then its bytes break the pace, not its count. Work the average sample out again first. Then cap video's share, or cut clips into short pieces on the way in.

### When the store is fine and accelerators still wait {#decode}

Measure, on every machine, how long each step waits for data. That one number tells you whether data is the problem at all.

When it is, the store isn't always to blame. A photo is stored compressed, and opening it takes a core {{decode_ms}}. At this job's pace, one machine needs {{decode_cores}} for that alone. A loader short of cores looks just like a slow store, with one difference: its disk lead is full.

There are two fixes. Give the loader more cores, or shrink photos once at ingest to the size the model uses, so opening them costs less on every pass.

Is this worth anyone's time? The waits of step 4, left alone, would have cost {{stall_cost}} of accelerator time over the run.

### A stretch of a shard that can't be read {#bad-range}

Disks and networks flip bits now and then. So the index of each shard also holds a checksum for each block of samples, and the loader checks every block it reads.

On a mismatch, it fetches the block once more from the store, since the copy on local disk may be the bad one. If the store's copy is bad too, those samples are skipped. The skip is written into the run's record before the window is handed out. A rerun then skips the same ones.

A few skips are normal. More than a few in one shard stop that shard's use, and it's packed again from the raw batch. The new shard has the same bytes, so it has the same name.

### Copies that aren't quite the same {#near-copies}

The same photo comes at another size. The same page comes with another date. Some bytes differ, so the hashes differ, and step 9 keeps both.

**Near-duplicate detection** finds records that are almost the same, by short signatures. For text, a common one is MinHash. It boils a page's short phrases down to a list of numbers, and two pages with mostly the same phrases agree in most places of the list. For photos there are hashes of how the picture looks, not of its bytes.

{{figure: signatures}}

Comparing every pair of {{version_samples}} is out of the question. So records are grouped by pieces of their signature, and only those sharing a piece are compared.

This runs in bulk when a version is built, not batch by batch. How alike is too alike is a choice, and it changes. Kept out of ingest, a new threshold means a new list and some newly packed shards, never a second look at the raw data.

### Catching wrong captions before day ten {#catch-wrong}

Could we have found Harrowgate's captions sooner? Every rule in step 8 looks at form. None looks at meaning.

A small model can score how well a caption fits its photo. Take a few thousand pairs from each batch and look at the average score. Then compare it with two things. One is the feed's own past, which catches a feed that goes wrong one day.

The other is the same photos with their captions shuffled on purpose. A feed that was wrong from its first batch has no good past to compare with. But its real captions score no better than shuffled ones, and that gives it away. Harrowgate would have been held on its first day.

It still misses a caption that is wrong in a way that fits, such as the wrong town's name under a harbour.

### Deleting data for good {#remove}

Old shards pile up. A sweep deletes those that no kept version, no run and no waiting batch names, after some days of grace. Never delete by age alone, since an old run may still need an old shard.

Sometimes the law asks us to delete a person's data, whatever still names it. Then the shards that hold it go, and so do the raw files. The rest of each shard is packed again under a new name. Versions that named the old shards are marked unreadable, so a rerun fails at once with a reason, not halfway with different data.

One trap is left. A later batch may have lost its own copy of a record, because the deleted batch had claimed the hash. Free those hashes, then pack such batches again from their raw files.

### Proving that a rerun read the same samples {#prove}

Reproducible is a claim, so test it. Every run logs a hash of each step's sample ids. A rerun that logs the same hashes read the same samples in the same order.

You don't need accelerators for this. A small tool takes a run's record and a step number, and works out that step's samples just as a loader would. It can check a run that ended months ago.

The pieces are checked too. A list must match its hash, and a shard its name. And the old loader's code is kept, because new code may deal differently from the same seed.

The same samples don't promise the same model to the last digit. Accelerators add numbers in different orders, and small differences grow. We promise the data, and say so.

### A job four times the size, or no store for hours {#bigger}

A job of four times the accelerators takes {{big_bw}}. The store can't give that on any day. Yet each machine's part of the data is four times smaller, {{big_share}}, and that fits its disk with room to spare.

So step 1's first idea works after all. Fill every disk first, in about {{big_fill_h}} at the store's full speed, then train without the store.

{{figure: fill-first}}

What about a store that is gone for hours? The lead covers about one. When it runs low, save the model, give the accelerators back, and go on from that step when the store returns. Waiting costs the same as training, so don't hold {{accelerators}} for nothing.
