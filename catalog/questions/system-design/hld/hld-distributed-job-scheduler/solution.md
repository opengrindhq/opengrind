## The question {#question}

Many teams want their jobs run at set times: every hour, every night, or once next Tuesday. A job is a container, a program packed with everything it needs, plus a command to start it. It runs on a shared fleet of workers. Design the service that runs each due time once, retries failures, makes up times missed in an outage, and shows teams every run.

{{figure: question}}

Here's one problem to keep in mind. Worker A takes the 10:00 run of a job that sends invoices. Ten minutes in, A's whole machine freezes for two minutes, job and all.

From outside, frozen looks the same as dead, so the run goes to Worker B. Then A thaws, its job sends the invoice it was in the middle of, and A says the run finished.

{{figure: two-workers@silent}}

Did the run happen once or twice? And does any customer get two invoices? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many jobs, and how often? | About {{schedules}} recurring, each about {{runs_per_schedule}}, plus {{oneoff_day}} one-off. About {{tenants}} use it. |
| Are the times spread over the hour? | No. People write every hour as minute zero, so {{top_share}} of an hour's recurring runs are set for its first minute. |
| How exact must a start be? | About {{strict_share}} must start on the minute. For the rest, a few minutes late is fine. A run must never be lost without a trace. |
| What does once mean if a worker dies halfway? | The run must finish, and a team must be able to tell a second attempt from a second run. Teams can make their code safe to repeat if you give them what they need. |
| Do we run the job's code? | Yes, on a shared fleet. Runs take seconds to hours, {{avg_run_s}} on average. |
| What if the scheduler is down for a while? | Plan for up to {{outage_h}}. A report may be useless late, and an invoice job must not skip an hour. |
| Do teams share the workers? | Each team is promised a part. Some add a great many runs at once, such as a backfill: {{burst_runs}} added in one go to redo past days. |
| Do schedules use local time? | Yes, each team's own time zone, including zones that change their clocks. |

So teams register jobs, each with a schedule in a time zone or with one time. Each due time runs once, on a worker, and a failure is retried a few times before its team is told. Missed times follow each job's rule. Teams see every run for {{history_days}}, with each attempt and its output.

That's {{runs_day}} in all. We're not building jobs that wait for other jobs, the containers themselves, or several regions. Go deeper comes back to those.

Meet Mira, on the Billing team. Her job Invoices runs every hour at minute zero, London time. It may start a few minutes late, but it must never skip an hour, and no customer may get two invoices.

Billing also has Ledger, which closes the books and must start on the minute. We'll follow Invoices' 10:00 run through every step.

## Step 1: Start each job at its time {#one-loop}

Mira registers Invoices through our API, the service teams call to add and change jobs. Something has to start it at 10:00. Begin with the simplest thing that works.

> Think first: What's the simplest way to start Invoices at 10:00, and again at 11:00?

Keep a jobs table in the store, the one database that holds all our tables. Each row is a job: its schedule, its time zone, and the next time it's due.

The schedule is a **cron expression**: a short line that says when a job repeats. Invoices' is `0 * * * *`, minute zero of every hour.

The next time is worked out in the job's own zone, then stored in universal time (UTC). UTC never changes its clocks, so its times always sort in the order they happen.

{{figure: job-table}}

Put an index on that column: a sorted list the database keeps beside the table. One loop, on one machine, asks the store every second for the jobs whose time has come. The index hands back just those rows, not all {{schedules}}.

```sql
-- every second: the jobs due now, by the store's clock
SELECT job_id, schedule, time_zone, next_at
FROM jobs
WHERE next_at <= now()
ORDER BY next_at;
```

The loop starts each job it gets back, then works out its next time and writes it back. At 10:00 Invoices starts, and its next time becomes 11:00.

"Now" comes from the store's clock, never the loop's. One clock decides whose 10:00 it is.

| Option | Verdict |
|---|---|
| A timer in memory for each job, with no table | Breaks: a restart for a deploy at five to the hour loses every time it held |
| Read every job each second | Works at a cost: all {{schedules}} read to find a few |
| A table of next times with an index, read by one loop | Our pick |

It's one loop on one machine, which also runs the jobs. And at 10:00 it does two separate things for Invoices: it moves the next time, and it starts the run.

## Step 2: Never lose a due time {#run-row}

Those two things can come apart. At 10:00 the loop moves Invoices' next time to 11:00. Then it crashes, before it starts the run.

{{figure: crash-gap}}

When it comes back, the job says 11:00. The 10:00 invoices are never sent, and nothing shows it.

> Think first: The loop crashes between moving Invoices' next time and starting its run. How do we make sure 10:00 still runs, once?

Swapping the order doesn't help. Start the run first, and a crash before the move starts 10:00 again after the restart.

So write the due time down. Each due time becomes a row in a runs table. The loop writes that row and moves the next time in one transaction: a group of writes the store makes all together, or not at all.

```sql
BEGIN;
INSERT INTO runs (run_id, job_id, due_at, state)
VALUES ('billing.invoices@2026-11-16T10:00Z', 'billing.invoices',
        '2026-11-16 10:00Z', 'queued')
ON CONFLICT (run_id) DO NOTHING;
UPDATE jobs SET next_at = '2026-11-16 11:00Z'
WHERE job_id = 'billing.invoices' AND next_at = '2026-11-16 10:00Z';
COMMIT;
```

The run's id is made from the job and its due time. If the loop tries 10:00 again, it finds the row already there and adds nothing. An id that names one piece of work, so a repeat can be spotted, is an **idempotency key**. A random id wouldn't do: a retried insert would get a new one, and make a second row.

{{figure: run-tables}}

One-off runs live in the same tables. A one-off job is a jobs row with one time and no schedule. The team's request carries an id the team chose, so a retried request finds that row and adds nothing.

Starting the run is now a separate act that reads queued rows. A crash there just leaves the row queued. And the runs table doubles as Mira's history, one row for each time Invoices was due.

In exchange, every due time costs two writes and a row kept. And one machine still starts every run.

## Step 3: Give each run to one worker {#one-worker}

That one machine can't keep up. About {{avg_rate}} start, and each runs {{avg_run_s}} on average.

That keeps about {{avg_running}} going at once, and one machine runs a handful. We need a fleet.

> Think first: Two workers ask for work at the same moment, and Invoices' 10:00 run is the only one queued. How does exactly one get it?

Each worker has a few slots, one run to a slot. A worker with a free slot asks a dispatcher for work. The dispatcher is one service that hands out runs, so thousands of workers aren't all reading the runs table.

Handing a run to one worker is a claim. The dispatcher could track claims in memory, but memory goes when it restarts. So each claim is written to the run's row, with an update that only happens if the run is still queued.

```sql
UPDATE runs SET state = 'running', worker = 'worker-a'
WHERE run_id = 'billing.invoices@2026-11-16T10:00Z' AND state = 'queued';
-- one row changed: A has it. No row changed: someone else does.
```

A write that only happens if the row still holds what you expect is a **compare-and-set**. Two claims can go for Invoices' run at once, as {{fig:claim-race}} shows. The store applies them one after the other, and only the first still finds the run queued.

{{figure: claim-race}}

| Option | Verdict |
|---|---|
| Workers read queued rows and start what they see | Breaks: two workers read the same row and both start it |
| A message queue, which hides a handed-out run until the worker confirms it | Works at a cost: the run's state lives in two places that can disagree, and the queue hands out oldest first, whoever the run belongs to |
| One conditional update per claim | Our pick |

The queue is a fair answer, and step 11 shows what we'd miss: the dispatcher must choose which team goes next.

Each claim is one more store write. And now Invoices' run says running, held by Worker A. Nothing else will ever touch it.

## Step 4: Free the run of a worker that dies {#dead-worker}

That's trouble when A dies. Ten minutes into Invoices' run, Worker A loses power. The row still says running, held by A, and A will never report again.

> Think first: Worker A dies halfway through Invoices. What makes its run go to another worker, and when?

Give the claim an end. A claim lasts {{lease_s}}, and the store writes its end time by its own clock, never the worker's. Clocks on different machines drift, and they must not disagree about who holds a run.

While the run goes on, the worker sends a heartbeat every {{heartbeat_s}}: a short message that says "still running". Each one moves the claim's end on.

```sql
-- a heartbeat: the claim's end moves on, by the store's clock
UPDATE runs SET held_until = now() + interval '90 seconds'
WHERE run_id = :run AND worker = 'worker-a' AND state = 'running';
```

Every {{reap_s}}, the dispatcher sweeps for claims whose end has passed, and puts those runs back in the queue. A hold that ends by itself unless the holder keeps renewing it is a **lease**.

{{figure: heartbeats}}

In {{fig:heartbeats}}, A's last heartbeat lands, then A dies. The claim runs out, and the next sweep puts the run back, within {{restart_delay}} of that last heartbeat.

A claim with no end would hold the run for ever. A run can also hang and keep sending heartbeats. So each job has a longest run time. Past it, the heartbeat is refused, the worker stops the run, and it counts as a failed try: one of the few a run gets before it's marked failed.

Heartbeats cost writes: {{heartbeats}} at the busiest time of the hour. A shorter claim frees a dead worker's run sooner, and costs more of them.

The same rule hands on the run in the problem from the start. A's machine froze, its claim ran out, and B took the run.

{{figure: two-workers@handed-on}}

But A wasn't dead. It comes back.

## Step 5: Tell a second attempt from a second run {#quiet-worker}

Back to the problem from the start. Worker A's machine froze for two minutes. Its claim ran out, and Worker B started the run. Then A thawed, its job sent one more invoice, and A reported done.

> Think first: Worker A comes back after its run went to Worker B, and says it finished. What do we do with that report, and do customers get two invoices?

Start with the report. Number each attempt: every claim adds one to the run's attempt number, so A holds attempt one and B holds attempt two. A failed attempt, a lost worker's included, spends one try. The store accepts a heartbeat or a finish only from the attempt that holds the run now.

```sql
-- A's report names attempt one; B's claim made it two
UPDATE runs SET state = 'done'
WHERE run_id = :run AND attempt = 1 AND state = 'running';
-- no row changed: A is told to stop
```

The state check matters too. Between the sweep and B's claim, the run sits queued at attempt one, and A's report must not finish it. The sweep is the same kind of conditional write.

{{figure: two-workers@late-report}}

A number that goes up with each new holder, so the store can refuse the one it replaced, is a **fencing token**. A's report is refused, and A stops its job.

A worker also stops its own run once nearly a claim's length has passed since its last accepted heartbeat. But a frozen machine can't run that timer. So for a moment, two attempts can run side by side.

No scheduler, then, can promise one execution. It can promise one run row for each time. The work is at least once: unless a run is marked failed or skipped, it ran at least once, maybe more.

That leaves the job to be safe to repeat, and we give it what that takes: the run's id, its attempt number and its due time. The same run id on two attempts means a second attempt. A different one means a different time.

Invoices keys each invoice by the run's id and the customer. The attempt number is stored beside the key, not in it, so both attempts make the same key. Billing's mail sender sends each key once. It has to be the sender: a check in Billing's database can't unsend an email.

Worked through, step by step:

1. A holds attempt one and sends invoices. Then it freezes.
2. Its claim runs out, and B gets attempt two. B starts from the first customer. For each customer A already did, the sender finds the key, and sends nothing.
3. A thaws, and its job sends the invoice it was in the middle of. Whichever attempt reaches that customer first wins, and the sender drops the other.
4. A reports done for attempt one, and the store refuses it. B finishes, and its report is accepted.

The run happened once, in two attempts. One gap is left: a sender that crashes after sending, before it records the key, sends again. Only a mail provider that also drops repeats by key closes it; otherwise a customer rarely gets two.

The run's row holds only the attempt going now. When an attempt ends, by a finish or by the sweep, its row moves to an attempts table. That keeps the worker, its start, its end, and how it ended.

| Option | Verdict |
|---|---|
| Promise exactly once: wait until we know A is dead | Breaks: frozen and dead look the same from outside, so we may wait for ever |
| Hand the run on, and accept whichever report comes last | Breaks: A's late report undoes B's |
| Check Billing's table for an invoice before sending | Breaks: both attempts can check before either writes |
| Number the attempts, accept only the current one, and give the job its run id | Our pick |

The burden falls on teams. A job must make its effects safe to repeat, or set its tries to one, so a lost claim is marked for a person to check.

## Step 6: Survive the top of the hour {#top-of-hour}

So far every run starts at its time, and that's the next trouble. People write "every hour" as minute zero, so {{top_runs}} are set for the first minute of each hour.

{{figure: start-rate@minute-zero}}

Started on time, that's {{unspread_rate}}, against {{avg_rate}} on average. Many things set off by the same moment, all hitting the system at once, are a **thundering herd**.

> Think first: Most hourly jobs say minute zero but don't need it. What can we do with that, and what does it save?

We could size the fleet for minute zero: {{unspread_slots}}, idle for the rest of every hour.

But only {{strict_share}} of jobs must start on the minute. The rest agreed to start within {{spread_s}}.

So strict jobs start on their minute. Every other job gets a fixed place in the window after its time, worked out from a hash of its id. A hash scrambles the id into a number, the same every time.

{{figure: spread}}

Invoices lands three minutes in, so it starts at 10:03 every hour. The run row now gets a start time, and the dispatcher hands a run out only once that time has come.

A random delay would spread the load too. But each run would land somewhere new, so two Invoices runs could be fifty-five minutes apart, or sixty-five.

Some jobs run closer together than the window. Such a job gets a window no longer than the gap between its runs, so each start comes before its next due time.

{{figure: start-rate@spread}}

Runs last {{avg_run_s}}, so slots fill with about a minute's worth of starts. Averaged over the first minute, the start rate falls to {{peak_rate}}.

That needs {{slots}}, with room to spare, on {{workers}}.

In the strict seconds, though, the rate stays high. Runs start at {{burst_rate}} for {{strict_window_s}}, because the strict ones are packed in so tightly. The fleet is mostly idle just before the hour, so a later step keeps slots ready for them.

Strict also needs a limit, or every team marks everything strict. So each team has an allowance of strict runs a minute.

Most jobs now start up to {{spread_s}} late, as their teams agreed. But the strict runs still start together, and the store must keep up with them.

## Step 7: Start the strict runs on their second {#strict-second}

Ledger and the other strict jobs must start within {{strict_window_s}} of 10:00. Start here means a worker has claimed the run. The container starts right after, so each strict job keeps its image, the files it starts from, on the workers ahead of time.

Can the store write that fast? A start time only delays the claim. The loop still makes every one of the {{top_runs}} at its due time, with two writes each: {{top_writes}}.

> Think first: Ledger and every other strict job must start in the first seconds of the hour. Can the store keep up?

One store takes {{store_writes}}, so making them all takes {{top_make_s}}. Strict runs can't wait that long.

Making the strict runs first does fit, only just. Each needs its row, its next time and its claim in those seconds. Add the finishes and heartbeats of the runs already going, and that's {{strict_first_writes}}.

{{figure: burst-writes@at-time}}

That leaves almost no margin. Every make and every claim must land in the same {{strict_window_s}}, and one slow second makes Ledger late. Batching the inserts cuts the round trips to the store, but not the rows.

Better to make each run before its time. The loop reads one minute further down the index. At 9:59 it makes every run due at 10:00, strict ones first, at an even pace over the minute.

How far ahead runs are made is the **look-ahead window**, here {{lookahead_s}}.

{{figure: ahead-timeline}}

The dispatcher reads the made runs and holds each one until its start time. At 10:00:00 it claims Ledger's run. At 10:03 it claims Invoices'.

Only the claims are left for the strict seconds. With the finishes and heartbeats, that's {{burst_writes}}, well under what the store takes. The making moved to the minute before, at {{premake_writes}}.

{{figure: burst-writes@ahead}}

A run now exists before its time. So editing or pausing a job must also delete the run already made, in the same transaction.

One loop still makes every run. If its machine dies, the times it hasn't made yet never are.

## Step 8: Keep firing when the loop dies {#dead-scheduler}

Say the loop's machine dies at 10:00:30. It made every run up to 10:01:30 ahead, so those still start. Past that, nothing is made, and the runs stop.

> Think first: The loop's machine dies. Which runs still start, and who makes the next ones?

A standby loop could take over. But only one machine would ever work at a time, reading every due job. Adding machines would never let us hold more jobs.

So run several schedulers. Split the jobs into slices by a hash of their id. Each slice is a **partition**, owned by one scheduler at a time, which reads only its own partitions' rows.

Who owns what lives in an owners table, one row a partition. The row holds the owner, a claim that lasts {{part_lease_s}} by the store's clock, and an owner number. That number is a fencing token, like step 5's attempt number. The owner renews its claim every few seconds.

{{figure: handover}}

When an owner stops renewing, another scheduler takes the partition once the claim runs out, and adds one to the owner number. The transaction that makes a run checks that number. So an old owner that wakes up and tries to make a run is refused.

Even if two schedulers raced for 10:01, the run's id from step 2 would keep it to one row. The owner number also stops the old owner moving next times.

When an owner dies, its jobs wait for its claim to run out, {{part_lease_s}}. The look-ahead covers that: the next minute is already made, so the new owner catches up before anything is late.

The dispatcher is one machine too, and if it dies, nothing gets claimed. But the runs it holds are rows in the store. So a standby dispatcher takes over the same way, with its own owners row and a higher number, and rebuilds its queues from the queued rows.

A dead scheduler or dispatcher now costs seconds, not runs. A strict run due during a dispatcher takeover can still be those seconds late; the final design weighs that. Next, a failure that isn't ours.

## Step 9: Retry without drowning a team's database {#failing-team}

At 10:00, Billing's own database goes down for {{downstream_down_min}}. Every run of Invoices and Ledger fails.

> Think first: Billing's database is down for {{downstream_down_min}}, and every Invoices run fails. When do we try again?

Retrying at once spends every try in seconds. And every Billing run does it together, to a database that is trying to come back.

Instead, each wait doubles. Waiting twice as long before each new try is **exponential backoff**.

> Know first: each wait is a random time up to its length, called jitter. Runs that failed together then come back at different moments, not in one wave.

Invoices fails at 10:03. It waits a random time up to {{retry_base_s}}, then up to a minute, then up to two.

A run gets {{max_attempts}}, so its retries span {{retry_span}} at most.

Not every failure is worth a retry. A bad command fails the same way every time. The job's exit code, the number a program returns when it ends, says which kind it was. A lost worker or a run past its longest time always counts as worth a retry.

{{figure: retries@waits}}

But the outage is {{down_over_span}} longer than all the tries. Backoff alone spends them while the database is still down. At 10:20, Billing has a wall of failed runs to rerun by hand.

The fix is to watch each team as a whole. Say at least {{hold_min_runs}} of a team's runs ended in the last minute, and more than half failed in a way worth retrying. Then the dispatcher holds the team's retries, and held runs keep their tries. One bad run in a small team holds nothing.

Once a minute, one held run goes out as a test. A failed test spends no try. Mira gets an alert saying her runs are held.

{{figure: retries@hold}}

When a test works, the hold ends slowly. The dispatcher lets out {{release_start}} of the team's usual pace in the first minute, then doubles it each minute, so the database isn't knocked over again. This hold is a circuit breaker for the team: it opens on failures and closes on a test that works.

At 10:20 the database is back. A test works, and Invoices' run goes out at 10:21 with its tries intact. Mira's history shows it held, then done.

The hold and its pace are written on the team's row in the store, so a new dispatcher carries them on.

A hold ends after {{hold_max_min}} at most. Then the held runs spend their tries and fail, and the team is told, so a job with its own bug can't be held for ever. Held runs finish late, but they'd have failed otherwise.

## Step 10: Make up the times missed in an outage {#after-outage}

A team's outage we can wait out. Our own is harder. Say our whole scheduler goes down at 3:50 and stays down until 9:50.

{{missed}} never fire. Invoices misses every hour from 4:00 on. When we're back, every job's next time is in the past.

> Think first: The scheduler is back at 9:50 after {{outage_h}} down. Which of the passed times should run?

Firing every missed time at once puts {{missed}} in front of the runs due now, many of them reports no one wants late. Skipping them all costs Invoices {{outage_h}} of invoices, which it must never skip.

The answer depends on the job, so the job says. Each picks a rule for missed times, its **catch-up policy**:

- Latest makes one run for the newest missed time. A morning report wants this.
- All makes one run for each missed time. Invoices wants this.
- None waits for the next time.

{{figure: catchup}}

Latest is the default. Every skipped time still gets a row, marked skipped, so Mira's history has no gaps.

Each made-up run is told its own due time, so Invoices' 4:00 run bills 4:00's hour, whenever it starts. One job's made-up runs go one at a time, oldest first, so Invoices doesn't hit Billing's database six times at once.

On-time runs go out before made-up ones. And the loop makes the next minute's runs before any made-up runs. So at 9:59 it still makes the 10:00 runs, and Ledger starts on its minute.

The runs going at 3:50 stopped too. Their workers couldn't send heartbeats, so each stopped its run about a claim's length later. That failure was ours, so those runs go back in the queue without spending a try.

With latest for every job, plus every one-off run that came due, that's {{catchup_runs}}. Spare slots are the ones on-time runs don't need. Using only those, the made-up runs all start within about {{drain_latest_min}}.

With all for every job, it would take {{drain_all_min}}.

{{figure: backlog}}

Made-up runs take spare slots for most of an hour, and other teams want those slots too.

## Step 11: Share the workers between teams {#two-teams}

At 9:59, the Search team adds a backfill of {{burst_runs}}. So far there's one queue, oldest first. Invoices' run joins it at 10:03, behind what's left of the backfill.

> Think first: Search adds a backfill a minute before Invoices' 10:00 run. Who waits?

The backfill takes the whole fleet {{fifo_wait_min}} to drain, counted from 9:59. Invoices waits for nearly all of it, and Ledger misses its second too.

{{figure: fair@one-queue}}

A hard cap for each team would stop that. But slots would sit idle while Search waits at its cap on a quiet night.

So give each team its own queue, and two numbers. A quota is the slots a team can always get. Its weight is its part of the spare slots. If another team has borrowed quota slots for long runs, the dispatcher stops those runs to hand them back, as Go deeper shows.

When a slot frees, the dispatcher gives it to the team furthest below its share. This is a **fair share**: each team gets its promised part, and spare room by weight.

{{figure: fair@shares}}

Billing is far below its share, so Invoices starts at once. Search takes every slot Billing doesn't need, so the backfill still finishes. Inside a team, strict runs go first, then on-time runs, then retries, then made-up runs.

Strict runs need one more thing. A slot frees only when its run ends, and some runs last hours. So from ten minutes before each hour, the dispatcher holds back a reserve of slots for the {{strict_burst}} due at the hour. The fleet is mostly idle then, so it costs little, and Ledger starts from the reserve even when Billing is at its quota.

The backfill also hits the store. Its rows alone would take the whole store's writes for {{backfill_store_s}}.

The API caps each team at {{team_insert_cap}}, so Search's backfill goes in over {{backfill_insert_min}}.

One dispatcher now chooses for the whole fleet. It can hand out {{disp_claims}}, {{burst_claim_headroom}} the starts in the strict seconds, so it keeps up. Quotas must add up to less than the fleet, or no one's promise holds.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Invoices' 10:00 run on a normal day, end to end.

{{figure: flow-run}}

The second is Mira reading her history the next morning.

{{figure: flow-history}}

Jobs, runs, attempts, owners and teams are tables in one job store, with replicas: copies of it kept on other machines. Output goes to a log store under each run's id. A log store is cheap storage for big files.

{{figure: stores}}

Strict timing and reliability pull against each other all through. A shorter claim hands a dead worker's run on sooner, but hands on more runs that were only slow, so more run twice. Waiting for a replica before answering a claim is safer, and slower.

Strict runs cost a reserve of slots. And they still slip by up to {{part_lease_s}}, plus a rebuild, if the dispatcher changes hands at the hour. Everywhere else we chose late over lost or doubled.

## In the interview {#interview}

Spend your time on what fails. The interviewer will push on a dead or frozen worker, the top of the hour, and outages. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how exact a start must be, what once means, outages, shared workers |
| 8 | Steps 1 to 3: the jobs table, a run row, claims |
| 12 | Steps 4 and 5: claims that end, attempt numbers, what the job must do |
| 10 | Steps 6 to 8: the top of the hour, making runs ahead, partitions |
| 10 | Steps 9 to 11: retries, missed times, sharing the fleet |

Don't open with arithmetic. Do each sum where it decides something: the start rate at the top of the hour, the store's writes in its first seconds, and the backlog after an outage.

Expect a push on one of these. Each is answered under Go deeper.

- What happens to a half-past-one job on the night the clocks change?
- The store fails over. Can a claim be handed out twice?
- The dispatcher dies at five to the hour. What happens?
- A team borrows every spare slot for four-hour runs. Then another team's runs arrive.
- How big is the history, and how do you keep it?

What each level of candidate should show:

{{levels}}

## Recap {#recap}

We started with one loop and a table, and let each failure break it.

1. One loop, a jobs table, and an index on the next time.
2. A crash between two writes: one transaction, with an id from the job and the time.
3. Too much for one machine: a fleet, and claims by conditional update.
4. A dead worker: a claim that ends by itself, kept alive by heartbeats.
5. A frozen worker: numbered attempts, the run id for the job, and at least once.
6. The top of the hour: strict runs on the minute, the rest at a fixed place in a window.
7. The strict seconds: runs made a minute ahead, so only claims are left.
8. A dead scheduler: partitions with one owner each, and owner numbers.
9. A failing team: growing random waits, and a hold that keeps tries.
10. An outage: a rule for missed times in each job.
11. A flood: a queue, a quota and a weight for each team.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the clocks change {#clock-change}

London moves its clocks twice a year, for **daylight saving time**. In March, the clock jumps forward an hour at one. In October, it falls back an hour at two. So a job set for half past one meets a time that never comes, and a time that comes twice.

{{figure: clock-change}}

The next time is worked out in the job's zone, so these nights need a rule. A skipped time runs at the first moment after it, here 2:00. A repeated time runs once, at its first pass. The two 1:30s are different times in UTC, so the run's id can't catch the second one; the rule has to.

Hourly jobs are the exception. In October, one o'clock comes twice, an hour apart, and each is a real hour of work. So a job that repeats every hour or more often runs on both passes, and Invoices bills both hours.

In March, Invoices' one o'clock never comes, so it moves to 2:00. That's the same moment as the 2:00 run, so it gets the same id and the two are one run. It comes a real hour after midnight's, so no hour is lost.

### The store fails over {#store-failover}

The store has a primary, the copy that takes writes, and replicas that copy it a moment behind. If the primary dies, the newest writes can be lost. Here, a lost write could be a claim.

Say B's claim of attempt two landed, then the primary died before a copy had it. The new primary still says queued, attempt one, and can hand out attempt two again, to C. B and C both hold attempt two, and the number no longer tells them apart.

So a claim, a heartbeat and a finish are answered only once a replica has them. That costs each write a round trip, a millisecond or two in one region. Job registrations and owner numbers wait the same way, or two schedulers could own one partition.

Runs made ahead and next times need not wait. If they're lost, the loop makes them again, and the run's id makes a repeat harmless.

### The dispatcher fails over {#dispatcher-failover}

The dispatcher holds four things: runs waiting for their start time, each team's queue, how many slots each team holds, and any team's hold with its release pace. Queued rows rebuild the first two. Running rows, counted by team, rebuild the third. The hold lives on the team's row, so a standby can't let a held team's runs out in one flood.

The standby takes over with its own owners row and a higher owner number. Every claim it writes checks that number, so the old dispatcher, if it wakes, can't claim anything.

While no dispatcher answers, workers keep running what they have and retry their heartbeats. A claim lasts {{lease_s}}, against one heartbeat every {{heartbeat_s}}, so a takeover of a few seconds loses no claims.

A longer gap is different: after nearly a claim's length with no heartbeat, each worker stops its run. So a returning dispatcher first gives every running claim one fresh length, then sweeps. Workers still going check in and keep their runs. Runs that stopped go back to the queue without spending a try.

### Long runs on borrowed slots {#borrowed-slots}

Shares count slots, not runs. A run that takes four hours holds its slot four hours, so a team's use is counted in slot time: how many slots, for how long.

Lending spare slots is what makes shares worth having. But a slot comes back only when its run ends. If Search borrows every spare slot for four-hour runs, Billing's quota could wait four hours.

So spare slots go only to runs marked as safe to stop. When Billing's runs arrive within its quota, the dispatcher stops enough borrowed runs and puts them back in Search's queue. Billing starts at once.

{{figure: borrowed-slots}}

A stopped run counts as an attempt that ended, not a failed try. It starts again from the start, so only jobs that can be stopped and restarted may borrow.

### Keeping the history {#history-size}

Teams see every run for {{history_days}}. At about a kilobyte a run with its attempts, that's {{history_bytes}}.

Most of it is never touched again. So the runs table is split into a table for each day, and a day past the limit is dropped whole, far cheaper than deleting rows one by one. The dispatcher reads only open runs, through a small index on those, so its reads stay quick however big the history gets.

### What breaks first as it grows {#what-breaks-first}

Each part has a limit, and they come in this order.

1. The fleet at the top of the hour. Watch how long strict runs wait for a slot, and grow the fleet or the window.
2. The store's writes. Watch writes a second against what the store takes. A longer heartbeat, or splitting the store, comes next.
3. The one dispatcher. Watch claims a second at the strict burst. Then split the fleet into pools, groups of workers each with its own dispatcher.
4. History. Watch each day's table, and move old days to cheap storage.

### Other shapes of job {#more-shapes}

A run may still be going when the next time comes. Each job says what to do: queue the new run until the last one ends, the default; skip it and mark it skipped; or allow both at once. Invoices keeps the default, so a long or held 10:00 run delays 11:00 but never drops it.

Some jobs must start when another finishes. Keep the edges between jobs: which one waits for which. When a run ends done, make the next job's run with an id built from the first run's id, so a repeated finish can't start it twice.

A team may want to rerun last week on purpose. A backfill request makes a run for each time in the range, with the same ids those times had. Times that already ran are skipped unless the team asks again.

With several regions, which are data centers far apart, each partition is owned in one region at a time, and its jobs fire there. A job that needs its data close runs in its data's region.
