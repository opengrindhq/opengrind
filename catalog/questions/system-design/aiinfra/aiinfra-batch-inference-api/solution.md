## The question {#question}

Teams across a company have files of rows, and want a model's answer for every row. Nobody is waiting on any one of them. Build the service that takes a file and a deadline, runs every row on machines it borrows, and gives back exactly one result a row. It should cost as little as possible.

{{figure: question}}

We'll follow one job. Halima's Listings team runs a marketplace's catalog. On Tuesday at 14:00 she sends one file with {{big_job_rows}}, each a product listing. The model must write a short description of each, by 14:00 on Wednesday. One of those rows is a blue kettle.

Two more people want the same machines. At 14:30 Dov, of the Safety team, sends a small job that's due in three hours. At 15:00 Rui, of the Ads team, asks for a huge one, due at 22:00.

And the machines are only lent to us. At 17:00 live serving, the service that answers people who are waiting, takes most of them back until 01:00.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which model, and what does a row look like? | One language model of {{params}} at 16 bits to start with. A row has a prompt of {{prompt_tokens}} and gets {{output_tokens}} back, on average. The limits are {{max_prompt_tokens}} in and {{max_output_tokens}} out. |
| How big are jobs, and how much comes in a day? | From a few thousand rows to {{big_job_rows}}. All teams together send {{daily_rows}}. |
| May we refuse a deadline? | Yes, when the job is sent in. Once you say yes, the team plans on it. |
| What hardware is ours? | It is lent by live serving. You have {{trough_accels}} most of the day, and {{peak_accels}} from 17:00 to 01:00. Each has {{accel_mem}} of memory. One machine holds {{accels_per_machine}}. |
| How are machines taken back? | You hear {{notice_s}} before. Machines also just die sometimes, with no word. |
| If a row runs twice, must both answers match? | No. The team must see exactly one answer for each row. Which run it comes from is up to you. |
| What does an accelerator cost, and how much of its time reaches rows that count? | {{price}} an hour. Plan on {{busy_pct}} of it. Model loads, lost work and slow machines take the rest. |
| What does a team get at the end? | One result or one error for every row, in files in our object store, and what the job cost. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. A row's prompt is the text the model reads, and its answer is what the model writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with fast memory of its own. The model's **weights** are its learned numbers, one for each parameter. An **object store** keeps files of any size, each under a name.

So we build a service that takes a file of rows, a model and a deadline, and answers yes or no within about a minute. It runs every row on the shared pool, and gives back exactly one result or one error for each. A team can see how far its job is, and then gets the files and the cost.

How well? The accelerators spend their time on rows that count, at a cost we can state. An accepted deadline is met, as long as live serving lends what it said it would. Machines go back within the notice, and losing one costs minutes of work, never a row. And no team can use up another's deadlines, or read its rows.

We leave out live requests, where a person waits. Training or choosing the model is someone else's job, and so are invoices: we only keep the count they're made from.

## The numbers that matter {#numbers}

Six numbers shape this design. The first three are about rows.

**{{big_job_rows}} in one job.** A small waste on each row adds up to years.

**{{weights_read_ms}} to read the weights.** Every token a model writes needs all {{weight_bytes}} of them read from memory. So this is how long one step takes, for one row or for a hundred.

**{{row_sums_ms}} of sums for a row.** This is the least time an average row can cost, however cleverly rows share the reading.

The rest are about the pool.

**{{trough_accels}} most of the day, and {{peak_accels}} from 17:00 to 01:00.** The evening's third decides which promises we can keep.

**{{notice_s}} of warning.** A piece of work has to be shorter than this, if it's to finish before its machine goes.

{{figure: pool-day}}

{{all-numbers}}

## Step 1: Write many rows' answers in the same step {#together}

The simplest design is a loop: read a row, ask the model, write the answer, take the next. One accelerator finishes {{alone_rows_per_s}} that way, so Halima's job takes {{alone_years}}.

More accelerators end it sooner, but each still does {{alone_rows_per_s}}. Spread over any number of them, her job costs {{alone_job_cost}}.

> Think first: One accelerator runs one row at a time. What is it doing for most of that time?

See where the kettle's time goes. The model reads its prompt in one pass, then writes the answer a token at a time. Each token is one step, and every step reads all the weights from memory. That takes {{weights_read_ms}}. The sums for one token take under a hundredth of it.

{{figure: step-read@one}}

So the accelerator mostly waits for its own memory. We can't skip the read, but we can share it. Let many rows take part in each step: the weights are read once, and every row gets a token.

Each row needs some memory of its own for this. To avoid reading the whole prompt again at every step, the model keeps short lists of numbers for each token so far, called keys and values. That is the row's **KV cache**. It sits beside the weights, and grows with every token.

{{figure: step-read}}

The rows that share a step are a **batch**. How large should it be?

| Option | Verdict |
|---|---|
| One row at a time, on more accelerators | Breaks: it ends sooner and costs just as much, since each accelerator still waits on memory |
| {{batch}} at a time | Our pick: the longest rows allowed still fit |
| Twice as many | Works at a cost: only {{double_gain_pct}} more rows a second, and a run of the longest rows no longer fits |
| Send the rows to the live service | Works at a cost: fine for a few thousand rows. But it keeps its steps short and room spare for people who wait, and we'd pay for both |

We size for the longest rows, not the average one. If all {{batch}} were at both limits, their caches would take {{longest_bytes}}. The room beside the weights is {{free_bytes}}, so they fit.

Now work the sum again. Alone, the kettle's reads of the weights take most of a quarter of a second. Shared by the batch, its part of them is about two thousandths of a second. What's left is mostly its sums, {{row_sums_ms}}, nearly all for reading the prompt.

{{figure: row-time}}

That's why doubling the batch again adds so little: the sums can't be shared. A step with a full batch is slower than a step for one row. Here nobody minds, since nobody waits on a single row.

One accelerator now finishes {{rows_per_s}}. But that sum assumed rows of average length. Halima's listings run from a few words to a whole page.

## Step 2: Give a finished row's place to the next row {#refill}

The plain way to batch lines the rows up as a rectangle. Every prompt is padded, filled out with blanks, to the length of the longest. Then the group runs until its longest answer ends.

Put just one row at both limits in a group. The whole group now does {{group_rows_per_s}}, where one row at a time gave {{alone_rows_per_s}}. Nearly all we gained is gone.

> Think first: One long listing sits in a group with 127 short ones. What do the short ones' places do?

They wait. The kettle writes {{output_tokens}} and is done. A sofa beside it writes 1,000, so the kettle's place stays empty for 950 steps.

{{figure: places@group}}

Drop the rectangle, and make the batch up again at every step. This is **continuous batching**: rows join and leave at any step, not as a group. A row leaves right after its last token, and the next row from the file takes its place at the next step.

Prompts change too. Each is read at its own length, with no padding. A long one is read in slices over several steps, beside the rows that are writing, so it never holds the others up for long.

{{figure: places}}

Now a long row costs only its own work. Every answer stops at {{max_output_tokens}}, so no row can hold a place forever.

Couldn't we sort the file by length instead? That cures the padding, but nobody knows how long an answer will be until it ends.

The cost: rows come out in a different order than they went in. So each result carries its row's number, its place in the file. And a small program beside the accelerator has to plan each step's batch.

What did sharing save? At the {{busy_pct}} busy share we plan on, Halima's job now costs {{job_cost}}, where a row at a time cost {{alone_job_cost}}. That's {{million_cost}} for each million rows. One accelerator now does what it can, {{rows_per_s}} whatever the lengths, and it would still need {{one_accel_days}} for her file.

## Step 3: Freeze the file, then cut it into shards {#shards}

One accelerator needs {{one_accel_days}}, and Halima wants the job tomorrow. The pool has {{trough_accels}}. They have to share one file, with no row taken twice and none left out.

And the file can change under them. At 14:10 her team uploads it again, with the kettle's listing edited. Rows may have moved, so "rows one to a thousand" no longer means the same rows.

> Think first: Fifteen hundred workers must share one file. How does each know which rows are its own?

First, make the file hold still. A **job service** takes Halima's request and freezes the file: it keeps this version until the job is done. The edit at 14:10 makes a new version, which this job never reads.

{{figure: frozen-file@edited}}

Then cut it. A **planner** reads the frozen file once, and cuts it into ranges of whole rows that touch end to end. Each range is a **shard**, the piece of work one worker takes at a time. For now, a shard is about an hour of work, so her job becomes {{hour_shards}}.

{{figure: frozen-file}}

Something must remember who has what. The planner writes one line for each shard in the **job store**, a database. The line holds the shard's range, how many rows it has, and its state: waiting, taken or done.

A **worker** is a program that runs one accelerator. When it's free, a **scheduler** finds a waiting shard, marks it taken and hands it over. Shards go out as soon as they're cut, so work starts before the planner has read the whole file.

Worker 7 gets shard 12, and the kettle is in it. Whoever reads shard 12, and whenever, reads the same rows.

| Option | Verdict |
|---|---|
| One equal part for each worker | Works at a cost: the job ends when its slowest worker does, so one at half speed doubles the wait |
| A queue with a message for each row | Works at a cost: a billion messages to track, when a line for a range does the same |
| Many shards, and each free worker takes the next | Our pick |

The cost is small. The old version is stored until the job is done, even if the team has replaced it. And one program reads the whole file once, just to cut and count.

Worker 7 takes shard 12 at 14:00. The scheduler marks it taken, and waits to hear more.

## Step 4: Lend each shard for a short time {#lease}

Somewhere in the pool, a machine dies every {{pool_failure_h}}. That stops {{accels_per_machine}} and their workers at once, and nobody reports it. Shard 12 says taken, and would say so forever.

> Think first: Worker 7 stops answering in the middle of shard 12. How do we find out, and what happens to the shard?

Lend the shard, don't give it. Worker 7 gets a **lease**: the right to run shard 12 for {{lease_s}}. While it works, it renews the lease every {{renew_s}}.

If the renewals stop, the lease runs out. Then the scheduler lends the shard to the next free worker, as try 2.

{{figure: silent-worker}}

At 14:58:00 worker 7 renews for the last time, two minutes before the end of shard 12, and goes silent. At 14:58:30 its lease is over. Worker 9 is the next to come free, so it takes try 2, and starts from the first row.

A worker can also be alive and stuck. So each renewal says how many tokens the worker has written. After a minute with no new token, the scheduler refuses to renew, and the shard goes to someone else.

Why not just set a limit of two hours? A worker that dies in the first minute would leave its shard untouched for all of them.

The new try starts the shard again, so up to an hour of work is done twice. We'll shrink that in step 7. And every worker sends a small message every {{renew_s}}, which one job store takes easily.

But silent doesn't mean dead. Worker 7 had only lost its network, and it worked on. At 14:59 it's back, with a minute of shard 12 to go.

## Step 5: Let the first finished try count {#commit}

Two workers now run shard 12. If each adds its answers to the job's results as it goes, the kettle gets two descriptions, and Halima pays for both.

{{figure: two-tries@append}}

> Think first: Workers 7 and 9 both finish shard 12. Whose answers does Halima get?

A silent worker and a dead one look the same from outside, so we can't stop work from running twice. We can decide which run counts.

Each try writes one file, under a name of its own: the job, the shard and the try. A file alone means nothing. When it's complete, the worker asks the job store to mark the shard done, with this file and its count of tokens.

```sql
UPDATE shards
SET state = 'done', file = 'job-81/shard-12/try-1', tokens = 93600000
WHERE job = 81 AND shard = 12 AND state <> 'done';
```

This is a **conditional write**: the database makes the change only if the shard isn't done yet, and it checks and writes in one step. So the first try to ask counts, and any later one is refused.

{{figure: two-tries}}

Worker 7 finishes at 15:00 and asks first, so its file counts. Its lease had run out, but that doesn't matter: it ran the same frozen rows on the same model. At its next renewal, worker 9 hears that shard 12 is done, and stops.

Had both finished in the same second, the store would still take one and refuse the other. And if worker 7 never hears the answer, it asks again, and finds shard 12 done with its own file.

| Option | Verdict |
|---|---|
| Add each answer to the results as it's made | Breaks: every row that runs again appears twice |
| One fixed file name for each shard, so a second try overwrites the first | Works at a cost: each row appears once, but a late try can swap the file after the team has read it |
| Check that nobody has finished, then write | Breaks: both can check, both see nothing, and both write |
| A file for each try, and one line that says which counts | Our pick |

Halima is charged for the tokens of the file that counts, once. Worker 9's minutes are wasted, and that's ours to pay. Files that don't count pile up until a cleaner deletes them, after the job is closed.

Each shard now counts once. That says nothing yet about a row that was dropped inside a shard.

## Step 6: Close the job on a count {#count}

One listing in shard 40 has a prompt of 2,600 tokens, over the limit. The worker skips it and finishes the shard. Every shard says done, and Halima is missing a row nobody told her about.

> Think first: Every shard says done. How does Halima know that no row is missing?

Nothing may vanish in silence. A row that can't run gets an error record with the reason, in the same file as the results.

```json
{"row": 8221904, "error": "the prompt has 2600 tokens, and the limit is 2000"}
```

Then check the rows before the shard is marked. The planner's line says which row numbers belong to shard 40. The worker ticks them off in its finished file: each must be there exactly once, as a result or as an error. If one is missing or there twice, it doesn't ask for the mark, and the shard runs again.

{{figure: add-up}}

Why not just compare totals? Shard 40 holds 208,000 rows by the planner's count, and its file has 207,999 results and 1 error. That fits. But a faulty try that wrote one row twice and dropped another would also have 208,000. Only the row numbers show the gap.

When every shard is done, a **finisher** closes the job:

1. It checks that the planner has cut the file to its end, and that every shard is done.
2. It adds up the results and errors of all shards. The total must be the planner's count of the whole file.
3. It writes the **manifest**, the list of files that count.
4. It marks the job closed, with its cost.

A team reads only the files the manifest lists, and it's written last. So a team that has a manifest has the whole job.

The same lines show progress while the job runs. Halima's page adds up the rows in shards marked done, against the rows in her file.

The cost is a wait. Halima gets nothing official until the last shard is done, though most files are ready long before.

One job now runs correctly on a pool that holds still. This pool doesn't: at 17:00 live serving wants its machines back.

## Step 7: Make a shard short enough to finish on notice {#drain}

At 17:00 live serving takes {{reclaimed_accels}} back. With shards of an hour, each worker is on average halfway, so {{reclaim_loss_h}} of work are thrown away. The {{peak_accels}} left need a whole hour to do it again, every day.

> Think first: Live serving gives two minutes of warning, and each worker is somewhere inside an hour of work. What do you change?

{{figure: reclaim@hour}}

Make a shard fit inside the warning. We get {{notice_s}}, so we aim for shards of about a minute.

How long will a range of rows take? The prompts can be measured in the file, but the answers can't. So when a job arrives, a small sample of its rows, picked at random, runs first. It shows how long this job's answers tend to be. With that and each prompt's length, the planner cuts shards of about a minute, {{shard_rows}} on average.

On notice, a worker drains. **Draining** means taking no new work, and finishing what is held. It ends its shard, marks it done and leaves.

{{figure: reclaim}}

Is there time? A worker on notice has at most about a minute of rows left to start. The last one in may write the longest answer, which takes under half a minute even at the slowest step a full memory allows. That's {{drain_s}} in all, inside {{notice_s}}.

A slow accelerator can still miss it. So can a shard whose answers run far longer than the sample's. Then we lose that one shard, about a minute of one worker's work, and the lease passes it on as before. A machine that dies with no warning costs about the same.

| Option | Verdict |
|---|---|
| Shards of an hour that save their progress every minute | Works at a cost: loses as little, but there are two kinds of piece to track, and a new try must pick up where another stopped |
| Shards of about a minute | Our pick |
| Shards of a second | Works at a cost: loses even less, for sixty times the files and marks |

Short shards bring one new waste: at the end of each, the batch would run empty while its last rows finish. So a worker takes the next shard of the same job a little early.

The cost is more lines. Halima's job is now {{minute_shards}}, and the kettle sits in shard 692. The whole pool marks {{commits_per_s}} done, which one database takes easily.

Machines can now come and go, and one job gets through. At 14:30, though, Dov had sent a second one.

## Step 8: Run the job that is due first {#due}

Dov's {{small_job_rows}} arrive at 14:30, due at 17:30. Halima's job came first, and holds the whole pool until about 19:00. Dov's job needs the pool for only {{small_job_min}}, and it misses.

To keep the sums simple, say these teams' jobs are the only ones that afternoon.

> Think first: Halima's job has the whole pool until about 19:00. Dov's small job is due at 17:30. Who gets the next free worker?

{{figure: two-jobs@arrival}}

Go by the deadline, not by the time of arrival. When a worker frees up, the scheduler gives it a shard of the job that is due first. This is **earliest deadline first**.

No running shard is stopped, and none needs to be. A shard is about a minute, so somewhere in the pool a worker frees up every {{free_every_ms}}. Dov's job has the whole pool in little more than a minute, and gives it back when its last shard is taken.

{{figure: two-jobs}}

His job runs from 14:30 to about 14:36. The work it displaced is done in the evening, on a pool a third the size. So Halima's job ends about 13 minutes later than it would have. That's still hours before 14:00 on Wednesday.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: Dov waits hours for a few minutes of work |
| Smallest job first | Works at a cost: it saves Dov today, but small jobs due next week would run ahead of a large one due tonight |
| An equal part of the pool for each job | Works at a cost: Dov makes it here, but with a hundred jobs the urgent one gets a hundredth, and misses |
| The job that is due first | Our pick |

The cost: a job due late can be passed again and again. While everything fits, that only moves its end later. When it doesn't fit, someone misses.

Going by deadline meets nearly every deadline that can be met. It does nothing for one that can't.

## Step 9: Promise a deadline only if the hours have room {#promise}

At 15:00 Rui asks for {{huge_job_rows}} by 22:00. On the day's average pool, that looks fine. But from 17:00 only {{peak_accels}} are left. Run it anyway, and he finds out at 22:00 that his results aren't there.

> Think first: Rui wants {{huge_job_rows}} by 22:00. What do you work out before you say yes?

Decide when the job is sent in. That's **admission control**: deciding when work arrives whether to take it. It takes two sums.

First, how much work is it? The sample from step 7 says how long this job's rows really take. It runs {{sample_rows}}, enough to know the average within a few percent. The planner hasn't counted the file yet, so we divide the file's size by the size of an average row.

Second, how much room is there? Live serving gives us a forecast of what it will lend, hour by hour. We add up those hours and count only the {{busy_pct}} we plan on.

{{figure: day-hours@room}}

From 15:00 to 22:00 Rui could have two hours of the full pool and five of the small one. Together they finish {{evening_room_rows}}. That falls short.

So we say no to 22:00 now, and offer the earliest time that fits. The rest of his rows need {{late_by_h}} more on the evening's pool, so he's offered 00:30. He takes it.

{{figure: day-hours}}

But his job now runs ahead of every later deadline, Halima's included. So we check those too: for each deadline, all the work due by then must fit in the hours before it. Hers now ends at about 03:30 on Wednesday, well before 14:00, so her promise stands.

If every sum fits, we write the promise down. The check and the writing are one transaction in the job store, so two jobs can't both take the last room.

Is a promise certain? No. The {{busy_pct}} is a planning figure, and we check it against what the pool really does each day. If live serving takes more than it forecast, the sums are done again. Then a team hears at once that its job will be late, with a new time.

The cost: some jobs are told no, or later. And the hours go to whoever asks first. The next morning, Rui asks early.

## Step 10: Give each team a slice of every hour {#share}

On Wednesday at 9:00 Rui sends twelve jobs, {{ads_job_rows}} each, all due at 17:00. The pool has room for {{wed_room_rows}} by then, so each passes the check. Only {{wed_left_rows}} of room are left.

At 10:00 Dov brings {{small_job_rows}} due at 13:00. His would run first, and push Rui's last job past its promise. So Dov hears no.

> Think first: Rui's jobs all pass the check, and Dov hears no. What should the check have counted?

{{figure: slices@first-asker}}

Let each team promise only from its own slice. Every team gets a fixed part of each hour of the pool, its **guaranteed share**, and the slices add up to the whole. The check stays the same, but it runs on the team's slice and what that team has already booked in it. So nobody else can book Dov's room.

What do we count? Not jobs, since one can be a thousand rows or a billion. Not rows either: a row with a prompt of 1,600 tokens takes {{long_row_ratio}} the time of an average one. We count accelerator time, which the sample tells us.

{{figure: slices}}

Say Ads and Listings have 30% of each hour, and Safety 10%. Rui's slice until 17:00 holds three of his twelve jobs. The other nine are offered later times. Dov's rows by 13:00 now fit in Safety's slice with room to spare, whatever Rui sent at 9:00.

A slice doesn't tie a team to certain machines. The scheduler still runs what is due first, on the whole pool. Each team's work fits in its slice, so all of it together fits in the pool, and the promises hold.

A job past its team's slice may also run with no promise, whenever no promised shard is waiting. That free time goes to the team that has used least of its slice.

| Option | Verdict |
|---|---|
| Give each team's shards an equal turn | Breaks: turns ignore the clock, so a promised job can miss while a team with days to spare takes its turn |
| A limit on jobs or rows for each team | Breaks: neither says how much time the work takes |
| A slice of each hour, counted in accelerator time | Our pick |

The cost: room in a slice nobody books can't be promised to anyone else, though it does get used. And someone has to set the slices.

Listings, Ads and Safety now take turns on the same accelerators, a minute apart.

## Step 11: Let a worker open one team's files at a time {#walls}

At 14:30 on Tuesday, worker 7 was writing Halima's descriptions. A minute later it reads Dov's fraud reports. One mix-up, and Halima's results hold a line about a suspect. The company must be able to show that this can't happen quietly.

> Think first: The same worker runs Halima's rows, then Dov's. Where could they mix, and how would you show that they don't?

They could mix in two places: in the files, and in the worker's memory.

For the files, give a worker nothing it could mix up. With each lease comes a **scoped credential**, a key that opens only what one task needs. This one reads the job's frozen file and writes in the job's results folder. It stops working after a few minutes, and each renewal of the lease brings a fresh one.

{{figure: one-key}}

Say a bug leaves worker 7 with a wrong path, and it tries to save Dov's file in Halima's folder. The key for Dov's job doesn't open it, so the save fails. The lease runs out and the shard runs again. The object store's log keeps every read and write with the key that made it, so the attempt is there to see.

A team's side is closed the same way: it gets download links only for its own jobs.

For the memory, a batch never holds two jobs' rows. When the next shard belongs to another job, the worker first finishes the rows it holds. Then it drops the old key, clears every KV cache, and only then takes the new shard.

How would we notice if that failed? We look for leaks. A test team's jobs run all day among the others. Each of its rows holds a secret marker, and asks the model to repeat it. Before any job closes, the finisher scans its results for those markers, with that job's own key. A marker in another team's file rings an alarm.

A quiet alarm doesn't prove there's no leak. It would catch one that happens often and moves text. The key and the empty batch are what prevent a leak, and the markers tell us when they've failed.

| Option | Verdict |
|---|---|
| One key that opens every team's files | Breaks: a single wrong path writes one team's rows into another's folder, and nothing stops it |
| Encrypt every team's files | Not enough: the worker has to read them in the clear to run them, and that's where they would mix |
| Machines of its own for each team | Works at a cost: right where the law asks for it, but each team's idle machines are paid for |
| A key for each job, one job in a batch, and markers that look for leaks | Our pick |

The cost comes when a worker changes jobs. Its batch has to run empty and fill again, which takes a few seconds, or up to half a minute after a long answer. So an urgent job like Dov's gets the whole pool that much later. Changes are rare, since a worker stays with the job that is due first. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, the kettle's row, from Halima's file to her results.

{{figure: flow-kettle}}

And 17:00, when live serving takes its machines back.

{{figure: flow-reclaim}}

The job store holds a line for each job, shard and promise. The object store holds the files.

{{figure: stored}}

## In the interview {#interview}

Start with one accelerator. The cost of a row, and how long a shard should be, both come from there. Then take one job and break each step of it, before you bring in a second team. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the rows, the borrowed pool, whether a deadline may be refused |
| 8 | Steps 1 and 2: many rows a step, places refilled, the cost of a million rows |
| 14 | Steps 3 to 6: a frozen file, shards, leases, one try that counts, a job that closes on a count |
| 11 | Steps 7 to 9: short shards, due first, a promise from the hours |
| 7 | Steps 10 and 11: slices for teams, and keys |

Say early that some work will run twice, and that you'll decide which run counts. Many candidates try to stop the second run instead.

Expect pushes on the last slow shard, on a row that crashes its worker, on the model load when machines return, and on cost. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a loop on one accelerator, and let each thing that broke push the design.

1. An accelerator that waits on its memory: many rows share each read of the weights.
2. Places left empty by short rows: refill the batch at every step.
3. A file too big for one worker, and edited halfway: freeze it, and cut it into shards.
4. A worker that goes silent: lend each shard for a short time.
5. Two tries of one shard: the first to be marked done counts.
6. A row dropped in silence: error records, row numbers ticked off, and a manifest written last.
7. Machines taken back on short notice: shards of about a minute.
8. An urgent job behind a huge one: run what is due first.
9. A deadline that can't be met: check the hours, and say no at the start.
10. One team that books everything: a slice of each hour, in accelerator time.
11. Teams a minute apart on one worker: a key for each job, one job in a batch, and markers.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### The last slow shard {#slow-shard}

A job ends when its last shard does. Say one accelerator runs at a fifth of its speed. It still writes tokens, so its lease is renewed, and its minute of work takes five.

In the middle of a job nobody notices. At the end, the whole job waits for it. So late in a job, when no shard is left to hand out, the scheduler looks for one well past its expected time. It lends that shard to a second worker as well.

{{figure: last-shard}}

This is **speculative execution**: running a second copy of slow work, and keeping whichever ends first. Step 5 already decides which try counts, so nothing else changes. The price is at most one wasted shard for each copy. An accelerator that's slow again and again is taken out and checked.

### A row that crashes every worker {#bad-row}

One listing holds a strange string that trips a fault in the model's software. It crashes the worker, and its whole shard with it. The next try crashes too, and so would every try after that.

So count the tries. After three failed ones, the scheduler cuts the shard in half, and each half runs as a shard of its own. The half without the bad row finishes. The other fails, and is cut again, this time after a single failure.

{{figure: split-shard}}

A shard of a few thousand rows needs about a dozen cuts to leave the row alone. It gets an error record, and every other row has its result. The two halves replace the shard in one transaction, so the row numbers are still covered exactly once.

Why wait for three? A machine can fail for its own reasons, so one failure says little about the rows. Three on different machines say a lot.

### When a thousand accelerators return at 01:00 {#come-back}

At 01:00 live serving gives back {{reclaimed_accels}}, and none of them has our model loaded. The model store gives out {{store_read}} to all readers together. If each accelerator reads its own copy, the load takes {{load_each_s}}, and a thousand accelerators stand idle for it.

{{figure: return-load}}

One read for each machine is enough. It's passed on inside the machine, where links are far faster, and the load takes {{load_machine_s}}.

With several models, the first question is which one to load. The scheduler gives a returning machine the model of the work that is due first. After that, changing model costs a load each time. So a worker stays on its model until another model's deadline would be missed without it.

### What a million rows costs {#cost}

An accelerator costs {{price}} an hour. With every hour full of rows that count, a million rows would cost {{full_cost}}. At the busy share we plan on, it's {{million_cost}}.

{{figure: cost-bars}}

The real figure is higher. The day's rows use {{pool_load_pct}} of what the pool could finish, and we pay for the lent hours either way. With those in, a million rows costs {{real_cost}}. The cheapest fix is to fill those hours, with jobs that need no promise.

Teams are charged by the tokens in shards that count. A rerun is ours to pay, since the team did nothing to cause it.

What brings the price down? Many jobs open every prompt with the same long instructions. **Prefix caching** keeps the KV cache of that shared opening, so it's read once and not for every row. If {{opening_tokens}} of each prompt are shared, one accelerator does {{opening_gain}} the rows a second. The kept opening stays inside its own job, for the reason step 11 gives.

A model stored at 8 bits is another way. Our time goes mostly to sums, so it helps only where the accelerator does 8-bit sums faster. Answers change a little, so each team tries it on its own rows first.

### When live serving takes more than it said {#wrong-forecast}

A news event keeps live serving busy, and at 01:00 it returns only half of what it forecast. Every promise was made on the old forecast.

The new forecast comes in, and every sum from step 9 is done again. Most jobs have slack: Halima's had ten hours to spare.

Some deadlines may no longer fit. A job that can't make it anyway would pull others down with it, if it still ran first. So its team is told now, with a new time, and the job takes its place by that new time. Until the sums fit again, no new promise is made.

The same happens when a job's rows run longer than its sample said. The scheduler sees it early, from the time its first shards take. The extra work comes out of its own team's slice.

### When the job store or the scheduler dies {#lost-parts}

The job store holds every mark, so it must not lose one. It answers a worker only once a second copy, on another machine, has the write. If the first copy dies, the second takes over in seconds.

A worker that hears nothing sends the same mark again.

The scheduler keeps nothing of its own. A new one reads the shards and leases from the job store and carries on. While it was gone, nobody could renew. So it first extends every lease by the length of the pause, or it would hand out thousands of shards that are still being worked on.

Requests can arrive twice as well. Halima's program sends the job, loses its connection and sends it again. Both carry the same **idempotency key**, an id the sender picks so a request sent twice counts once. The job service finds the first one, and gives back the same answer and the same promise.

### An accelerator that computes wrong answers {#wrong-answers}

This one neither crashes nor slows down. It renews its leases, every row number is there once, and the answers are nonsense. Nothing in the core would see it.

So check a small sample of finished shards on another machine. We don't compare the text, since two honest runs can word an answer differently. The second machine reads the prompt and the saved answer, and works out how likely the model is to write each of its tokens. A healthy accelerator reported nearly the same probabilities when it wrote them.

On a clear mismatch, take the accelerator out. Every shard it marked since its last good check goes back to waiting, and runs again elsewhere. If a job was already closed, its team is told, and gets a new manifest.

How much this catches depends on how often we check. One shard an hour from each accelerator costs under 2% of its time. It leaves at most about an hour of suspect shards.

### A model too big for one accelerator {#bigger-model}

A larger model is split over several accelerators, often a whole machine. Then a worker is that group, working as one.

The scheduler needs the whole group free at the same moment. If it collected accelerators one by one, two large workers could each hold half a machine and wait for the other. So it hands out whole machines.

Little else changes. A shard is still about a minute of the worker's time, so it holds fewer rows. Notice still drains the worker. The lease, the mark and the tick list don't care how many accelerators stand behind a try.
