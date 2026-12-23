## The question {#question}

At one company, teams start hundreds of training runs a month. Within weeks, nobody can say which settings made the model that customers are using. Build the service that writes down each run's settings, data, code and results. People should be able to put runs side by side, trace a model back to what made it, and still do both when the runs are old.

{{figure: question}}

We'll follow one run. Maya, on the Search team, trains the model that ranks a shop's search results. On Monday at 10:00 she starts run 412.

It reads the table of customers' clicks. It starts from a half-trained text model that Ben, on the Language team, is still training on customers' reviews. His is run 377.

Fourteen months later Omar, an auditor, asks what Maya's model was made from.

## What we're building {#scope}

A few words first. An **accelerator** is a chip built for a model's sums, such as a GPU. Training repeats one **step** hundreds of thousands of times: read some examples, and nudge the model. A **metric** is a number the run reports about itself. The main one is the **loss**, which says how wrong the model still is, so lower is better.

A **checkpoint** is a file with everything a run needs to carry on. An **object store** is a cheap store for large files, each found by its name.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many runs are there, and how big is one? | About {{runs_month}}. An average run lasts {{run_hours}} on {{machines}} of eight accelerators. Sometimes a team starts {{search_runs}} at once, small ones, to search over settings. |
| What does a run report? | {{metrics_per_step}} every step, such as the loss, and a step takes {{step_s}}. Each machine also reports its own health. |
| How much may the person training change? | One line at the start of their code. They will still forget to log things. They turned off the last tool because it slowed training. |
| Do runs crash and restart? | Often. After a crash, a run goes back to its last checkpoint and repeats the steps since. |
| Who traces a result, and from what? | An engineer or an auditor, starting from a model version in use. They want the exact data, code and settings behind it. |
| Where do the data and the checkpoints live? | Data is in tables and files that other systems keep. Checkpoints are in an object store. You point at them, and you may decide which checkpoints go. |
| How long must runs be kept? | Whatever is behind a model version, for as long as it's used and then for audits. The rest, as long as it's cheap. Full detail of an old run may be slow. |

{{figure: life}}

So we build a tracker. It records each run from one line of setup. It compares runs on a chart and in a table, traces a model version back to what made it, and keeps old runs without losing what a version needs.

How well? Training never waits for the tracker, even while the tracker is down. A chart of {{chart_runs}} opens in under a second. And no team sees another team's runs unless it was given access.

We leave out starting runs, choosing the next settings to try, and watching machines for faults. Approving a model and putting it into use belongs to another system, the **model registry**. It calls us.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{step_s}} a step.** Anything a step waits for is paid on every step of every run.

**{{run_steps}} in an average run.** Each metric has a value for each of them, far more than a screen can show.

**{{runs_total}} after three years.** That's few. One ordinary database can hold a record for each.

**{{run_ckpts}} of checkpoints from one run.** They are the storage bill, and the metrics hardly count.

The load is small too. All the runs training at once send about {{usual_points_s}}, which one server could take. What makes this hard is time: a name that changes its meaning, or a file cleared away before someone asks for it.

{{all-numbers}}

## Step 1: Let the library fill in the record {#record}

Today Maya types each run into a shared spreadsheet. For run 412 she copies the learning rate from her settings file, 0.0001. But she had changed it to 0.0003 on the command line, so the sheet is wrong from the first day.

> Think first: Maya won't fill in a form carefully. How does run 412 get a record that is right?

Take the person out of it. Maya adds one line to her code. When the run starts, a small **library**, code that runs inside her program, writes the record for her.

{{figure: three-values}}

It reads the settings after the program has loaded them, all {{settings_per_run}}. This is the **resolved config**: the settings a run really used, after the file, the command line and everything else have had their say. So the record holds 0.0003.

A form with required fields wouldn't help. She would fill it from the file, or from memory. A saved copy of the file would say 0.0001 too, since what she types on the command line never reaches the file.

The library also notes the rest of what made the run:

- The version of her code in git, the store of every saved change to it. Two lines of hers weren't saved there yet, so the record keeps those two lines as well.
- The container image, a packed copy of every program and package her job runs in.
- The random seed, the number that fixes every random choice the run makes.
- The name of each table or file she opens, and the checkpoint she starts from.

The record goes to a **run service**, which adds it to a database. The run's number is the one the training platform, the system that starts jobs, already gave the job. So the tracker never has to hand one out.

Results need no work from her either. The common training loops have hooks, places where other code can listen, and the library uses them to pick up the loss and the rest.

The cost: the library sees only what passes through it. If Maya types a number into the middle of her code, it's in the code's version, but it isn't listed among the settings.

Now run 412 trains, and every step has numbers to report.

## Step 2: Log without making a step wait {#handoff}

The simplest logging sends each value to the server and waits for the answer. With {{metrics_per_step}} a step at {{call_ms}} a call, a step waits {{wait_each_s}}. The training itself takes only {{step_s}}.

{{figure: step-wait@waiting}}

> Think first: A step has {{metrics_per_step}} to report, and takes {{step_s}}. What should it wait for?

Nothing on the network. The training loop puts the step's values on a list in memory and goes on. A second thread, a helper inside the same program, wakes once a second. This **sender** takes what is on the list and sends it as one batch.

{{figure: step-wait}}

This is **asynchronous logging**: handing values to another thread to send, so the training step never waits.

| Option | Verdict |
|---|---|
| One call for each value, and wait | Breaks: a step takes three times as long |
| One call for each step, and wait | Works at a cost: {{call_ms}} is {{one_call_share}} of every step, about {{one_call_cost}} of accelerators, and a slow tracker slows every run |
| Hand the values over, and send them once a second | Our pick |

Logging only every hundredth step would be cheaper still. But a jump in the loss often lasts one step, and that jump is what people look for.

At the other end, an **ingest service**, the part that takes data in, receives the batches. It writes each point to a points store, a database for values over time, under its run, metric and step.

Run 412 uses {{machines}}, and all of them work out the same loss, so one program reports it. Each machine's sender adds that machine's own health, stored by time.

The cost: Maya's chart is a second or two behind. The list has a limit, so a stuck sender can't fill the machine's memory. And a value not yet sent exists only in the training program's memory, which is about to matter.

## Step 3: Keep the points on disk until they are safe {#outage}

At midnight the tracker becomes unreachable, and it stays that way until 9:00. The sender keeps the points in memory. At 3:10 the training program crashes, and its memory goes with it: {{lost_points}}, everything since midnight.

> Think first: The tracker is away for nine hours, and training crashes in the middle. Where are the points?

Write first, send second. The sender now adds each second's batch to a file on the machine's own disk, before anything is sent. The record goes there too. The file is a **write-ahead log**: a file each message is added to before it is sent, so a crash loses nothing already written.

Who sends it on? Not the training program, since it can crash. When it starts again it may be on other machines, and a finished run has no next program at all.

So a small program on each machine, the **shipper**, reads the files there and sends them on. It isn't part of training, so it carries on whatever training does.

{{figure: disk-file}}

Ingest answers only once the points store has the batch on several disks. Only then does the shipper drop that batch from the file.

At midnight the answers stop, and the files grow by {{points_per_s}}. At 3:10 the program crashes, and its files stay where they are. Only what was still on the list is lost, about a second of steps, and the restarted run repeats those. At 9:00 the tracker answers again, and the shippers send everything in order.

All that time, Maya's chart stopped at midnight and said when it last heard from the run. It didn't say the run had failed.

A batch may arrive twice, when only the answer got lost. That does no harm. A point is stored under its run, metric and step, so the second copy lands on the first.

A run can even start during an outage, because its number came from the training platform. Its record waits in the file and arrives with the rest.

How long can this last? The library may use {{spill_bytes}} of disk on a machine. At this run's rate that holds {{spill_days}} of points, far longer than we would leave the tracker down. Past it, new points are dropped and counted, training goes on, and the chart shows a gap.

Two costs remain. If a machine itself is lost during an outage, its file is lost too. And a run stays out of sight until its record arrives. Until then its checkpoint can't become a model version.

## Step 4: Count each restart as a new attempt {#attempts}

Training crashed at step 247,200, and the last checkpoint is from step 244,800. So the restarted program runs the {{repeated_steps}} after the checkpoint again, with slightly different values. At 9:00 the first program's leftover points and the second's arrive together, for the same steps.

{{figure: two-attempts@stored}}

> Think first: The steps after 244,800, up to 247,200, were logged twice, with different values. Which ones should the chart show?

If the last value to arrive wins, the curve mixes both, because leftovers can arrive last. If the restart becomes a new run, one training turns into two half curves, and the first half has no result.

So keep one run, and number its starts. An **attempt** is one start of a run's training program, and a restart is the next one. The training platform keeps a job's number across restarts and counts them. So the library knows this is run 412, attempt 2, without asking the tracker.

A point is now stored under its run, attempt, metric and step. Neither attempt overwrites the other, and a batch sent twice still lands on itself.

Each attempt also reports the step it went on from. Attempt 2 went on from 244,800. That gives one rule for reading: for each step, use the highest-numbered attempt that started from a checkpoint before that step.

{{figure: two-attempts}}

Attempt 2 started after step 240,000, so that step comes from attempt 1. Step 246,000 comes from attempt 2. The order they arrive in doesn't matter. The model that came out never went through attempt 1's steps after the checkpoint. So the chart leaves them out, but they stay stored for anyone studying the crash.

The cost: every read has to know where each attempt went on from, and the repeated steps are stored twice.

Run 412 finishes as one clean curve. Maya wants it on a chart beside {{chart_others}} other runs.

## Step 5: Draw charts from coarse copies {#chart}

One metric of an average run has a point for each of its {{run_steps}}. For every run on Maya's chart, that makes {{chart_points}}. The chart is {{chart_pixels}} wide.

{{figure: one-pixel@points}}

> Think first: About {{steps_per_pixel}} sit behind each pixel, and one of them jumped. What does the pixel have to keep?

Send the browser only what a pixel can show. Folding many points into fewer like this is **downsampling**. The question is what survives the folding.

Averaging is the tempting answer. Most of the steps behind this pixel are close to 2.05, and one is 9.8. Their average is {{pixel_average}}, so the jump can't be seen. Taking one point for each pixel fails too, because most of the time it misses the jump.

{{figure: one-pixel}}

So a **bucket**, a group of neighbouring steps, keeps four values: the lowest, the highest, and the sum and count that give its average. The chart draws the average as a line, and the range as a band behind it. The jump to 9.8 shows in the band.

| Option | Verdict |
|---|---|
| Send every point to the browser | Breaks: millions of points for a picture {{chart_pixels}} wide |
| Send each pixel's average | Breaks: a jump of one step disappears |
| Work out lowest and highest from every point, on each request | Works at a cost: quick for short runs, but a dozen charts of three-week runs keep one processor core busy for {{long_page_s}}, at every refresh |
| Lowest, highest and average, kept in coarse copies | Our pick |

The buckets are made ahead of time. Ingest keeps two coarse copies of each attempt's metrics, one with buckets of {{bucket_steps}} and one with buckets of 1,000. A very long run gets a third, ten times coarser again.

{{figure: coarse-copies}}

A bucket is worked out from the stored points, once all its steps have arrived. If a late batch touches it, it's worked out again. So a batch sent twice is never counted twice.

A **query service** answers the browser. It reads the coarsest copy that still has a bucket for every pixel, and folds those into pixels. Here that is {{chart_buckets}}, a hundredth of the points.

Each copy is ten times coarser than the one before. So a pixel never needs more than about ten buckets, even for the longest runs. When she zooms in, below {{bucket_steps}} a pixel, it reads the points themselves.

Step 244,800 falls inside a bucket of 1,000. The query service puts that one bucket together from the points, taking each step from the right attempt.

The cost: the two copies add {{coarse_share}} to a run's points. And the newest steps have no bucket yet, so a live chart reads its last stretch from the points.

The chart says run 412 beat run 398, Maya's last try. It doesn't say what she did differently.

## Step 6: Compare runs by the settings that differ {#table}

Each record holds {{settings_per_run}}. Put runs 412 and 398 side by side, and Maya has to read every row to find the few that changed.

{{figure: side-by-side@every}}

> Think first: Run 412 beat run 398. How does Maya see what was different between them?

Let the database find what differs. For that, a setting needs a row of its own: run, name, value. Nested settings get one long name, such as `optimizer.learning_rate`, and a number is also kept as a number, so it sorts as one. Then one question in SQL, the language most databases are asked in, does it:

```sql
select name,
       max(case when run = 412 then value end) as run_412,
       max(case when run = 398 then value end) as run_398
from settings
where run in (412, 398)
group by name
having count(distinct value) > 1 or count(*) = 1;
```

The last line keeps a setting whose two values differ, or that only one of the runs has.

{{figure: side-by-side}}

Four settings differ: the learning rate, the warm-up steps, the random seed and the output folder. The last two differ between almost any two runs, so they stand apart. The final losses are on top, 1.92 against 2.05. The code's versions differ by two lines, and those are shown as well.

Results, such as the final loss, get rows too, marked as results. About once a minute, ingest writes each metric's last, lowest and highest value there. So sorting a hundred runs by final loss reads one name, not a hundred whole records.

Why not a column for each setting? Every project has its own names. The table would gain columns with every new project, and nearly all of them would be empty.

After three years there are {{runs_total}}, and {{setting_rows}} of settings and results. An **index** is a sorted list that finds rows without reading them all. With one on project, name and value, an ordinary database answers this.

The cost is in what the table can't say. It shows what differs, not what mattered. Two settings changed at once, and so did the seed. Only more runs can separate them.

One row is missing from the list. The data was called "clicks" in both runs. Was it the same data?

## Step 7: Name inputs by something that can't change {#pin}

Both records say the data was "clicks". That table is rewritten every night, and run 398 read it three weeks before run 412. So one name stood for different rows, and by now it stands for others again.

{{figure: same-name@name}}

> Think first: The record says run 412 read the clicks table. Next month, what does that tell you?

Record what the name pointed at, not the name alone. How depends on the kind of input:

- **A table.** Its store gives each rewrite a version number that is never used again. The library records that number.
- **A file.** It gets a **content hash**, a short code worked out from its bytes, so other bytes give another code.
- **Code.** A git version is already such a code.
- **A container image.** We record its hash, not its label, since a label can be moved to another image.

{{figure: same-name}}

Run 398 read clicks version 1,204, and run 412 read version 1,225. Now the comparison has another row that differs, and it may be the reason run 412 won.

A date wouldn't do. A table can be written twice in a day, and the date doesn't say which one she read. Copying everything a run reads would store its whole training data again, for every run.

Here is the part of run 412's record that says what went in:

```json
{
  "run": 412,
  "settings": {"optimizer.learning_rate": 0.0003, "warmup_steps": 2000, "seed": 7},
  "code": {"commit": "e91c40d", "unsaved_lines": 2},
  "image": "sha256:7b1e09",
  "read": [{"table": "clicks", "version": 1225}],
  "started_from": {"run": 377, "step": 200000}
}
```

Once written, these lines are closed. The run service adds them once, and has no call that changes them. Maya can still rename the run or write notes, and those are kept apart.

The costs are small. A large file takes minutes to hash, so its code reaches the record after the run has begun. And a version number says which rows were read. It doesn't keep them, and step 10 comes back to that.

Run 412's record can be trusted. Its best checkpoint goes live as version 8 of the search model. Fourteen months on, Omar has only the number 8.

## Step 8: Link a model back to everything behind it {#trace}

Omar starts from version 8, and a run's record doesn't say which versions came out of it. Run 412 also started from Ben's checkpoint, so its own record is only half the answer.

{{figure: came-from@one-run}}

> Think first: Omar has only "version 8". How does he get to every table behind it?

Write down each "came from" as a link, at the moment it happens. A link is one small row: this thing, came from, that thing.

- This run read this version of a table.
- This run started from this checkpoint.
- This checkpoint was saved by this run.
- This model version was made from this checkpoint.

The library reports the first three. The last comes from the model registry, which calls the run service when it takes a checkpoint as a new version.

Following links back gives a model's **lineage**: the chain from a model to everything it was made from. The walk doesn't stop at the first run. Where a run started from a checkpoint, it goes on to the run that saved it.

{{figure: came-from}}

Version 8 came from a checkpoint saved by run 412. That run read clicks version 1,225, and started from a checkpoint saved by run 377, which read reviews version 310. So Omar's answer names both tables. A note saying "made by run 412" would have missed the reviews.

Links are indexed at both ends, so the walk goes forward too. Start from a table, and it finds every model version made from it.

Does this need a graph database, one built for following links? At about {{links_per_run}} a run, three years make {{links_total}}. A walk like Omar's is a handful of lookups in one ordinary table.

The cost: a link exists only if someone reported it. If Maya's code opens a file without the library, there's no link. The library can tell that some reads went around it, and marks the run as one whose inputs may be incomplete.

Every link points at something stored somewhere. It's time to count what three years of runs take up.

## Step 9: Let each part of a run age in its own way {#keep}

The points, the coarse copies and what a run printed come to {{run_own}} for an average run. The checkpoints it saves come to {{run_ckpts}}, about {{ckpt_times}} as much. All of them, kept for three years, would cost {{ckpt_all_cost}}.

{{figure: run-sizes}}

> Think first: Three years of runs are piling up. What do you delete, what do you move, and what stays where it is?

Look at what each part is worth later, and give each its own rule.

| Option | Verdict |
|---|---|
| Keep everything | Breaks: {{ckpt_all_cost}} after three years, and still growing |
| Delete runs older than a year | Breaks: version 8 is fourteen months old and still in use |
| A rule for each part, by its size and its use | Our pick |

{{figure: ages}}

**The record, the links and the coarse copies** are tiny and always wanted. They stay on fast storage for good, so an old run still opens at once.

**The full points and the printed output** are rarely opened later. They move to files in the object store after {{hot_months}}, and to its archive after {{cold_months}}. These are **storage tiers**: from fast and dear to slow and cheap, with data moved down as it ages.

**The checkpoints** are where the money is. A nightly job, the **archiver**, clears them. While a run trains, it keeps the best one so far and the last two, in case the newest is damaged. When the run ends, the final and the best stay, and they go to the archive after {{cold_months}}.

Keeping only the final and the best, and archiving them on time, brings that bill down to {{ckpt_kept_cost}}. The points and output come to {{own_tier_cost}}. Together that's about {{storage_share}} of what the runs pay for accelerators.

The cost: a run can't go back to a middle checkpoint. And zooming in on an archived run waits some hours for its points to be brought back. The chart says so, and shows the coarse copy meanwhile.

But Maya started run 412 from a middle checkpoint of Ben's run. Tonight the archiver finds that it's neither his best nor one of his last two.

## Step 10: Follow the links before you delete {#protect}

By the rule, Ben's checkpoint at step 200,000 goes tonight. But run 412 is built on it, and version 8 will be too. Fourteen months later, Omar's walk would end at a missing file, and nobody could train that model again.

{{figure: walk-forward@rule}}

> Think first: The archiver is about to delete a checkpoint that looks unused. What should it check first?

Follow the links forward. The checkpoint stays if they reach any of these:

- a run that is still training;
- a run that ended less than {{hot_months}} ago;
- a model version, in use or kept for audits.

This is **garbage collection**: removing only what nothing we keep can still reach.

{{figure: walk-forward}}

Nothing was made from Ben's checkpoint at step 190,000, so it goes. The one at step 200,000 leads to run 412, so it stays. Later it leads to version 8, and stays for as long as that version does. A version still in use also keeps its checkpoints out of the archive.

Asking people to mark what they need would fail here. Maya doesn't know Ben's run is cleaned up tonight. The link is there already.

A run might start from a checkpoint just as it's being deleted. So the archiver only marks it, and the bytes go a day later. A link that arrives within the day clears the mark.

The same walk protects data. The table store, the system that keeps the tables, clears old versions after about a week. So when a run reads a version, the run service asks that store to hold it. We let go once the forward walk finds nothing we keep.

Last, the registry waits for our answer before it registers version 8. We check that everything behind the checkpoint is still there, and name whatever is missing.

What does holding cost? One more checkpoint is {{one_ckpt_cost}}. Tables cost more: a table of {{table_bytes}}, rewritten whole every night, comes to {{held_tables_cost}} for its last {{hot_months}}. That's on the table store's bill, so its owners should know.

The rule also has an end. If run 412 never becomes a version, Ben's checkpoint goes {{hot_months}} after 412 finishes, though 412's own best stays. Register 412 after that, and we can only say what is missing.

One gap is left: a new link can be stuck on a machine for over a day. So every shipper checks in, even with nothing to send. The archiver deletes nothing while any training machine is silent or still behind. A machine that dies for good is taken off the list, and its unsent links are lost.

Omar can now walk from Maya's model into Ben's run, which belongs to another team. Who said he could look?

## Step 11: Show that a team sees only its own runs {#isolation}

Every team shares one tracker. A run holds code, samples of its data and what it printed, such as real customers' searches. A chart, a table, a trace or a file link could each show them to the wrong team.

{{figure: one-door@paths}}

> Think first: Ben's team trains on customers' reviews. How do you make sure Maya's team can't read them, and how would you show it?

Put one door in front of every read. Each run belongs to a **project**, and each project has a list of who may read it.

The query service is the door. It takes the reader's name from the sign-in, never from the request. It looks up their projects, and adds them to every question it asks a store. Nobody can reach the tracker's stores around it, neither a person nor a team's program.

{{figure: one-door}}

| Option | Verdict |
|---|---|
| Hide other teams' runs in the web page | Breaks: anyone can ask the service directly for run 377 |
| A tracker for each team | Works at a cost: nothing is shared to leak, but the walk from version 8 stops at the edge of Maya's team |
| One door that checks every read, and a daily test of it | Our pick |

Each way of reading needs its own care:

- **Files** open through a link that works for a few minutes.
- **A training job's key**, the secret it signs in with, can only add to its own project, so a stolen one reads nothing. The run service also refuses a link to anything the job's owner may not read.
- **Identical files** are stored once inside a project, never across two. Otherwise a fast upload would tell one team that another already has the file.
- **A trace** shows another team's run as a number and an owner, and no more.

Ben shared one checkpoint with Maya, not his run. When she traces version 8 she sees run 377, owned by Ben's team, with no loss, code or data. She can ask Ben for access. Omar has the auditor's role, which may read both runs.

Now show that the door holds. Each project gets a **canary record**: a made-up run with a marker in every part, that only its own team should be able to read. A tester signs in as each team and asks for the others' canaries, all day.

It tries all four ways of reading. If a marker ever comes back, an alarm rings.

Every read is also written to a log, with who read what and when. So the company can see that Omar opened Ben's run, and that nobody on Maya's team did.

The cost: every read pays for a lookup of who is asking. The canaries test only the paths we thought of. And the log says who saw what, but only afterwards.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, run 412, from its start to Maya's chart.

{{figure: flow-run}}

And Omar's question, months later.

{{figure: flow-audit}}

## In the interview {#interview}

Spend your time on the record staying true: what goes in it, what can't be edited, and what must not be deleted. Many people spend it on taking in points, and the load here is small. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many runs, what they report, who traces, how long to keep |
| 14 | Steps 1 to 4: the record, logging without waiting, an outage, a restart |
| 9 | Steps 5 and 6: charts from coarse copies, the settings that differ |
| 12 | Steps 7 to 10: exact versions, links, old runs, safe deletes |
| 5 | Step 11: one door on every read, tested daily |

Do two sums on the board early: what a step waits for one call per value, and one run's checkpoints against its points. The first decides how you log, and the second decides what you clear.

Expect pushes on reading the loss without slowing a step, on every run sending at once, on running an old run again, and on removing a customer's data. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one run through its life, and each stage asked for one part of the system.

1. A record typed by hand is wrong: the library reads the settings the run really used.
2. A step that waits for the network: hand the values to another thread.
3. A crash while the tracker is away: write to disk first, and let a shipper send it.
4. Steps logged twice after a restart: number the attempts, and read each step from the right one.
5. Too many points for a screen: keep the lowest, highest and average in coarse copies.
6. Hundreds of settings: a row for each, and show only the ones that differ.
7. A name that means other data each night: record the version or the hash, and never edit it.
8. A model with no history: a link for each "came from", followed all the way back.
9. Three years of storage: a rule for each part, and only two checkpoints a run.
10. A delete that breaks a model's history: follow the links forward first.
11. One tracker for every team: one door on every read, tested all day.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Why reading the loss can slow a step {#read-loss}

The loss is worked out on the accelerator, which runs behind the program. The program queues up work for it and moves on. If the program reads the loss at once, it has to wait until all the queued work is done. That wait can cost far more than one call to the tracker.

{{figure: late-read}}

So start a copy to the machine's ordinary memory, and read it a step later, when it has arrived. Pack all of a step's values into one copy, not one copy each. A metric that is costly to work out can be added up on the accelerator over several steps, and copied once.

The chart is a step later. Nobody can see that.

### When every run sends at once {#burst}

The usual load is {{usual_points_s}}. A search of {{search_runs}} on top makes it {{peak_points_s}}. Three ingest servers would be about a third busy, so one can be lost without trouble.

The real burst comes after an outage. After nine hours away, the machines hold {{backlog_points}}, and every shipper wants to send at once.

{{figure: catching-up}}

Each run gets a limit, set so the servers stay about half busy. Catching up then takes about {{drain_hours}}.

Points go out in order, so new ones wait behind old ones, and live charts lag until the end. They say how far behind they are. Training never notices.

### Comparing runs whose steps differ {#axes}

Two runs at the same step may not have done the same work. If one reads twice as many examples a step, its curve looks better for no good reason.

So the library also logs the examples seen and the time, beside each step, and the chart lets Maya choose its axis. Runs that start from the same checkpoint can be lined up from where they began.

A search of hundreds of runs is unreadable as hundreds of lines. Draw the middle run and a band around it, with the best few on top.

### Deleting while a run is starting {#delete-race}

The archiver finds no links from a checkpoint and marks it. In the same second, a run starts from it. What keeps the two apart?

Checking the links and setting the mark is one database transaction, a group of changes that happens whole or not at all. Adding a link is another. Both first lock the checkpoint's row in the database, which makes the other wait. So they take turns.

If the link comes first, the archiver sees it, and the checkpoint stays. If the mark comes first, the link clears it, and the checkpoint stays too. A day later, the delete takes the same lock. If the mark is still there, it first changes it to "gone", and only then removes the bytes. A link that comes after that is refused, and the run is told at its start, not hours later.

### Inputs we can't pin {#weak-links}

Some inputs can't be named exactly, or can't be brought back. A large file on someone's own disk is hashed, but we don't keep it. We can tell later that it changed, but not what it was.

Code that was never shared is kept as the last shared version plus the changes. That's enough to rebuild it, as long as the shared version stays.

The record lists each weak link, and the registry decides whether a version with one may go live.

### Running a traced run again {#rerun}

Omar may ask for more than names: train it again. Start a new run from the same code, image, settings, seed, data versions and first checkpoint, all from the record.

Expect the same inputs, not the same bits. Accelerators add numbers in an order that varies, and tiny differences grow over many steps. So compare the curves within a margin. To set it, run the same settings a few times with other seeds, and see how far they spread.

Now and then, before any audit, run a version in use again. That finds a missing input while someone can still fix it.

### When data has to be removed {#remove-data}

A customer asks for their reviews to be deleted, and reviews version 310 holds them. The law beats our keeping, so the rows go, from every held version.

Then walk forward from that table version, to each run, checkpoint and model version made from it. Tell the owners of each. They decide whether a model has to be trained again without the rows.

The links and the records stay, marked, so we can still say what was used. Runs also print samples of their data, so their output is searched for the same customer.

### Ten times the runs {#ten-times}

The settings table gives way first. With ten times the rows, sorting a large project by one result gets slow in an ordinary database. Move it to a store that keeps each name's values together, so a sort reads only the names it needs.

Ingest comes next, in bursts. Put a log in front of the points store, such as Kafka, where batches wait in order. It smooths the burst, and lets us work out the points again after a bug.

Checkpoints grow with the runs. For a search, keep them only for its best run.
