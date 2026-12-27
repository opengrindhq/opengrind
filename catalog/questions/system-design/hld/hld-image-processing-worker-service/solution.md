## The question {#question}

Customers send us photos, with a short list of things to do to each: turn it upright, shrink it, save it in another format. We do the work and hand back finished pictures. The service starts with one worker and must grow to many. Design it so that each photo comes out right, even when a worker dies halfway.

{{figure: question}}

Here's one problem to keep in mind. A photo called Boot lies on its side. The instructions say: turn it a quarter to the right, then make a small copy.

Worker A turns Boot, saves it over the upload, and dies before it can say so. Worker B gets the same instructions and starts from the beginning.

{{figure: boot@first-turn}}

{{fig:boot}} shows Worker A's half of it. Which way up is Boot when Worker B has finished? Step 5 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What is one job? | One image and a short recipe, such as turn it, make a thumbnail, save it as WebP. Jobs don't depend on each other. |
| How many jobs, and how long does one take? | {{jobs_day}} a day, up to {{peak_jobs}} in the busy hours. Most take about {{job_s}} on one core. A few huge images take up to {{slow_min}}. |
| Does the customer wait on the line for the result? | No. They get a job id at once, and ask for the result later. |
| Is it a problem if a job runs twice? | Not in itself. The customer must see one job and one right set of results, and pay once. |
| How soon must a job finish? | A photo or two from a customer with nothing else waiting: usually within {{target_s}}. A huge batch can take longer, but tell the customer how long. |
| How big can one customer's burst be? | {{burst_jobs}} at once is real. Other customers must not notice. |
| Can we add machines without limit? | No. The budget stops at {{budget_workers}}. |

So a yes from us is a promise: every job ends as done, failed with a reason, or cancelled. A customer can cancel one job, or a whole batch.

We're not building video, recipes that call a machine learning model, the servers that show the pictures on web pages, or a second region.

## The numbers that matter {#numbers}

Four numbers decide this design.

| Number | What it decides |
|---|---|
| {{job_s}} for a usual job | Too long to do while the customer waits. Short enough that a busy pool frees a place all the time. |
| {{peak_jobs}} in the busy hours | Far more than one worker finishes, so many workers must share one queue. |
| {{slow_min}} for a huge image | We can't tell a slow job from a dead worker by the time it takes. And one slow job holds a place where many quick ones could have run. |
| {{burst_jobs}} from one customer | First come, first served would make everyone else wait behind one. |

{{all-numbers}}

## Step 1: Answer now, do the work later {#one-worker}

Juniper, a small shoe shop, sends us Boot. It wants the photo upright, and a thumbnail of it. The work takes about {{job_s}}, sometimes minutes.

> Think first: Turning Boot and shrinking it takes a couple of seconds, sometimes far longer. Should Juniper's request stay open until it's done?

If it does, a dropped connection loses the work and the answer together. So write the job down, answer, and do the work afterwards.

1. An API server, the program that takes customers' requests, saves Boot in object storage. That's a store for whole files, such as S3.
2. It adds a row to a jobs table in a database: job 71, this photo, this recipe, queued.
3. It answers Juniper with the job's id, 71.
4. A worker, a program on another machine, takes the oldest queued job. It fetches Boot, turns it and saves it back, then makes the thumbnail and saves that.
5. Only then does it mark job 71 done.

{{figure: answer-time}}

A list of work that is saved first and done later is a **job queue**. Ours is the jobs table itself. Keeping the list in the API server's memory wouldn't do: we said yes, and a restart would forget the job.

The order matters at both ends. The row is saved before we answer, so a yes is never forgotten. And the job is marked done after both files are saved, so done always means the pictures are there. If our one worker crashes in between, the row still says queued, so the job isn't lost.

The cost is that Juniper has to ask again about job 71, and gets links to the pictures once it's done.

Two things are still wrong. Juniper may never hear our answer, and the worker saves the turned photo over the upload, which is the problem from the question.

## Step 2: Treat a repeated request as one job {#same-request}

We save job 71 and answer, but the answer is lost on the way. Juniper's server hears nothing, so it sends Boot again. Now there are two jobs, and Juniper pays for both.

> Think first: Juniper's server never heard our answer, so it sends Boot again. How do we know it's the same request?

Looking for the same photo a few minutes back won't do. A customer may really want the same job twice. And two copies that arrive together both look, both find nothing, and both get a job.

Let the customer's server make up an id for each request, say k-9, and send the same id when it tries again. That id is an **idempotency key**. The jobs table gets a unique rule: one row for each customer and request id.

{{figure: lost-answer@one-job}}

The second insert runs into the first row and adds nothing, so we answer 71 again. The database checks and adds in one act, so even two copies at the same moment make one job.

The row also keeps a fingerprint: a short code worked out from the photo's bytes and the recipe. If k-9 comes back with a different one, we refuse it, because that's a mistake in the customer's code.

The repeat also saved Boot's file a second time, and ids pile up in the table. So a small nightly job, the cleaner, deletes uploads that no row names once they're a day old. It also blanks request ids after {{request_keep_h}}, longer than any server keeps trying, and the unique rule skips those.

The cost falls on the customer: one who sends no id can still end up with two jobs.

Each request is now one job. But far more jobs arrive than one worker can finish.

## Step 3: Let many workers share one queue {#share-queue}

A worker is a machine with {{worker_slots}}, one for each core, and each slot runs one job at a time. So it finishes {{worker_rate}}. The busy hours bring {{peak_jobs}}, as {{fig:one-against-peak}} shows.

{{figure: one-against-peak}}

So we run a pool of {{pool_workers}}. That keeps each about {{busy_share}} busy in the busy hours, which leaves room for a machine that dies.

> Think first: Worker A and Worker B are both free, and job 71 is the oldest in the queue. How does exactly one of them get it?

The obvious way fails. Each worker reads the oldest queued job, then marks it running. B can read 71 before A has marked it, and then both do the job.

{{figure: both-want-it@both-read}}

Finding a job and marking it must be one act. A transaction can do that: a group of database steps that happen together or not at all. The database locks the row a worker picks, and a second worker would normally wait for the lock. **SKIP LOCKED** tells it to pass over locked rows and take the next one.

```sql
-- a free slot on Worker A asks for work, in one statement
UPDATE jobs SET state = 'running', worker = 'A'
WHERE id = (SELECT id FROM jobs
            WHERE state = 'queued'
            ORDER BY id LIMIT 1
            FOR UPDATE SKIP LOCKED)
RETURNING id, upload, recipe;
```

{{figure: both-want-it@one-act}}

The statement ends in milliseconds, and the lock goes with it. From then on, the word running in the row is what keeps others away. A slot with nothing to do asks again every second.

A message queue that hides a job once it's handed out would work too, at a cost. A job's state then lives in two places, and choosing or cancelling one is hard.

The cost is that one table both keeps the records and hands out the work, with a few writes for each job. That fits our load, and Go deeper says when it stops fitting.

Now job 71 says running, Worker A. If A dies, nothing will ever change that.

## Step 4: Take back a dead worker's job {#dead-worker}

Worker A takes job 71, turns Boot, and loses power. The row still says running, Worker A. No other worker will touch it, and Juniper waits for ever.

> Think first: Worker A loses power holding job 71. How does anyone find out, and how soon?

We can't ask A. No answer can mean a dead worker, a slow one or a broken network. And we can't go by the time a job takes, since a huge image runs for {{slow_min}} on a healthy worker.

So a worker takes a job on a **lease**: a loan that runs out by itself. It lasts {{lease_s}}. Only the database's clock counts, so a worker whose own clock is wrong does no harm. While a worker is alive, it sends one message every {{heartbeat_s}} that extends the leases of all its jobs.

{{figure: silent-worker}}

In {{fig:silent-worker}}, A sends one more message after it takes job 71. Then nothing extends the lease, so it ends.

Every {{sweep_s}}, each worker runs a small sweep: one update that puts jobs with an ended lease back in the queue. Any worker can do it, so there's no extra part to keep alive. Job 71 is queued again at most {{takeover_s}} after A's last message.

Without the messages, a lease would have to be longer than the slowest job, so Boot would wait minutes for {{job_s}} of work.

The cost is in the length. A shorter lease finds a dead worker sooner, but takes jobs from a worker that only pauses. With ours, one message can get lost and the next still arrives in time.

So Worker B now has job 71, and starts from the beginning. Worker A had already turned Boot.

## Step 5: Make a second run harmless {#second-run}

This is the problem from the question. A turned Boot a quarter and saved it over the upload. B follows the same recipe on that file, and turns it again.

> Think first: Worker A turned Boot, then died. Worker B runs the same recipe. How do we make sure Boot isn't turned twice?

{{figure: boot@second-turn}}

Boot now lies on its other side, and so does the thumbnail. Making a note that the turn is done doesn't save us while we save over the upload. A can die after saving the photo and before writing the note. Then B finds no note, and turns it again.

Nor can we promise that a job runs once, since a dead worker's job has to run again. So make the second run harmless, with two rules.

1. The upload is never changed, and every run starts from it.
2. Each result has a name made from the job: `71/upright` and `71/thumbnail`.

{{figure: boot@from-upload}}

B reads the upload, still on its side. It turns it once, saves `71/upright` over A's identical file, then saves `71/thumbnail` and marks the job done. It doesn't matter how far A got. Object storage swaps a file in whole, so nobody ever reads half of one.

{{figure: result-names}}

If each run made up new names, every crash would leave files that no row points to, as {{fig:result-names}} shows. Names made from the photo's content have a cost too: two jobs can share a file, so deleting one job's results could delete another's.

Work that is safe to run again is called **idempotent**. Image jobs suit this well, because the same photo and recipe give the same picture.

The cost is storage for the upload as well as the results, and doing the whole job again after a crash. For {{job_s}} of work, that's cheap.

That was a dead worker. A worker that only froze will come back, and it has something to say.

## Step 6: Ignore a worker that comes back late {#late-report}

This time Worker A only freezes, for a minute. After {{lease_s}} its lease runs out, and B takes the job and marks it done. Then A wakes, finds its old connection broken, and reports that job 71 failed.

> Think first: Worker A wakes up after B finished job 71, and reports that the job failed. What should happen to that report?

If we believe the latest report, Juniper sees a finished job turn into a failed one. A can't protect us by checking its clock first, since it can freeze again right after the check.

So number the tries. Each time a worker takes a job, the row's try number goes up by one, and the worker remembers its number. Every report then says which try it speaks for.

```sql
-- A's late report, from its first try
UPDATE jobs SET state = 'failed'
WHERE id = 71 AND state = 'running' AND try = 1;
-- the row says try 2, done: no row matches, and nothing changes
```

{{figure: late-word}}

A's report changes nothing, and A learns that it lost the job and stops. The check and the change are one update, so nothing can slip in between them.

A number like this is a **fencing token**: it goes up with each new holder, so an old holder can be refused. Extending a lease, marking done and marking failed all carry it. The worker's name wouldn't be enough. A could lose job 71 and later take it again, and a report from its first try would then count for its second.

If A saves a file late, step 5 has the answer: same upload, same recipe, same name. And a row turns done only once. We charge at that moment, so a job that took three tries costs Juniper the same as one that took one.

The cost is a little waste. The row names one worker at a time, but for a moment two may be working, and we pay for both.

So far, jobs only go wrong when workers do. Sometimes the job itself fails.

## Step 7: Try a failed job again, but not for ever {#failed-job}

Object storage returns errors for {{storage_down_min}}. Every job fails, goes back in the queue, and fails again. If a job gets {{tries}}, all of them are gone in seconds, and good photos are marked failed.

> Think first: Storage is down for two minutes and every job fails. When should each one be tried again?

{{figure: tries-line}}

Wait before trying again, and wait longer each time: {{first_wait_s}} at first, then double. That's **exponential backoff**. A random part shortens each wait by up to half, so thousands of jobs that failed together don't all come back together.

The row holds the wait, not the worker. A worker that slept beside its job would fill a slot that others need. So the row says waiting, with the time of the next try, and the sweep from step 4 queues the job again when that time comes.

At their longest, the waits add up to {{tries_span_min}}. At their shortest, with every wait cut in half, they come to {{tries_least_min}}. Both outlast this outage. Go deeper covers a longer one.

A file that isn't an image will never open, so it fails at once, with its reason. So does any job after its last try, and the customer sees why.

Some failures are never reported, because the photo takes the whole worker down with it. Its lease runs out, and the next worker takes it and dies too.

The try number stops this. It goes up when a job is taken, not when it fails, so every crash is counted. The sweep puts a job back in the queue only if it has a try left. If not, it marks the job failed.

The cost is some delay: a photo that failed once waits, even if storage is back in one second.

A photo that kills its worker now stops after its last try. But each crash takes the jobs beside it too, and each of those loses a try for nothing.

## Step 8: Keep huge images away from small ones {#huge-image}

Harbor, a museum archive, uses the same service. One of its scans, Atlas, is a modest file, but opened it is {{atlas_pixels}}. The picture and its turned copy take {{atlas_memory}} of memory, as {{fig:opened-size}} shows.

{{figure: opened-size}}

A whole worker has {{worker_memory}}. So the worker dies, and the photos in its other slots die with it. A smaller scan may fit in memory and still hold a slot for {{slow_min}}, while a hundred photos could have used it.

> Think first: Atlas needs more memory than a whole worker has, and takes minutes. How do we keep it from hurting the small photos beside it?

Give huge images workers of their own. An image file says its width and height in its first bytes, so the API server can read them without opening the picture. Up to {{small_pixels}} is small, and anything over is large. The size of the file won't do, because a small file can open into a huge picture.

{{figure: worker-inside}}

The large pool is {{large_workers}}. Each has only two slots, so that both can hold an image like Atlas. Even if every large image took {{slow_min}}, the busy hours would fill {{large_need}}, and the pool has {{large_have}}.

These workers come out of the same budget, which leaves up to {{max_workers}} for the small pool. Nearly every job is small, so the {{pool_workers}} from step 3 are still enough for the busy hours.

A wall like this between groups of work is a **bulkhead**, after the walls that keep one leak from sinking a ship.

Giving every worker enough memory for Atlas would leave nearly all of it unused. And in one pool, a limit that lets Atlas finish is far too loose for Boot.

Two pools can each have limits that fit, on time and on memory. A small job is stopped after {{small_limit_s}}, and a large one after {{large_limit_min}}. The work on each picture runs in its own process, so only that job stops, even one that hangs while its worker keeps extending the lease.

A small job that breaks a limit gets its next try in the large pool. One that breaks a limit there has failed. If something still gets past the limits and kills a worker, step 7's count stops it.

The time limit covers only the work on the picture. The worker fetches and saves the files outside it. A storage call that hangs is cut off as a failed try, and waits like any other, so slow storage can't push good photos into the large pool.

The cost is a second pool, idle much of the time, where large images wait for each other. An image too large even for that pool is refused at the door, with the reason.

No single job can hold up the small ones now. A great many small ones still can.

## Step 9: Let customers take turns {#take-turns}

At noon Harbor sends {{burst_jobs}}, ordinary pages, all small. A moment later Juniper sends two photos, Sandal and Clog. First come, first served, they wait {{burst_wait}}, even if the pool does nothing else. We promised about {{target_s}}.

> Think first: Harbor has just put {{burst_jobs}} in the queue. Juniper sends one photo. Where in the queue should it go?

Near the front. Give each job a turn number as it enters the queue, and take the lowest turn first. A customer's jobs get turns one after another. A customer with nothing waiting starts at the lowest turn still in the queue, not at the end.

{{figure: line-of-jobs}}

{{fig:line-of-jobs}} shows a small version. Harbor sent five scans, turns 1 to 5, and the first two are already taken. The lowest turn waiting is 3, so Sandal and Clog get turns 3 and 4.

When two jobs have the same turn, the older one goes first. So a worker's query now says `ORDER BY turn, id`. When nobody else waits, Harbor gets every slot.

This is **fair queueing**: the workers are shared among the customers who are waiting, not among their jobs.

A small customers table holds each customer's last turn in each pool. Harbor sends through many API servers at once. If each read the last turn and then added a job, several scans would get the same turn. So one update moves the turn on, in the same transaction that adds the job.

```sql
BEGIN;
-- :lowest_waiting is the lowest turn waiting in the small pool now
UPDATE customers
SET last_turn = GREATEST(last_turn + 1, :lowest_waiting)
WHERE name = 'Juniper' AND pool = 'small'
RETURNING last_turn;               -- 3, for Sandal
INSERT INTO jobs (customer, upload, pool, turn, state)
VALUES ('Juniper', 'sandal', 'small', 3, 'queued');
COMMIT;
```

The busy pool finishes {{pool_rate}}. So one turn for each of {{round_customers}} passes in {{round_s}}, however large Harbor's batch is.

Add up to a second for a worker to ask, and {{job_s}} of work, and Sandal is ready well inside {{target_s}}. But the wait grows with the customers. Past about {{customers_max}} waiting at once, one turn each takes too long, the promise breaks, and only a larger pool helps.

| Option | Verdict |
|---|---|
| Small batches first | Breaks: Harbor can cut its batch into tiny ones, and an honest big batch may never finish |
| A limit on how many slots one customer may use | Works at a cost: others always find a slot, but slots stand idle when Harbor is alone |
| A queue for each customer, visited in a circle | Works at a cost: the same order, but workers must track which of thousands of queues have jobs |
| One queue, ordered by turn | Our pick |

The cost is that Harbor's batch ends a little later. And one customer's adds go one at a time through its row. So a big sender adds up to a thousand jobs in one call.

Juniper is fine. Harbor still waits, and nothing stops it from sending ten times as much.

## Step 10: Act on how long the queue would take {#too-many}

Step 3 sized the pool for {{peak_jobs}}. Harbor's batch comes on top. In the busy hours, the pool's spare room needs {{burst_busy}} for it. And at night, the same workers stand nearly idle.

> Think first: Jobs arrive faster than the pool finishes them. What should we measure, and what do we do at the most workers we can pay for?

Not how busy the processors are: that looks the same with ten jobs waiting as with ten thousand. Measure how long the waiting jobs would take to finish. For the small pool, that's the jobs waiting, divided by what it can finish: its workers, times {{worker_rate}} each. What it finished lately won't do, since that's next to nothing in a quiet hour.

{{figure: pile-up}}

{{fig:pile-up}} shows what follows. A small service, the scaler, watches the small pool. When its queue would take over {{clear_target_min}}, it adds workers. One case isn't drawn: it also adds them when so many customers wait that step 9's promise is close to breaking.

When the queue stays short, the scaler takes workers away again, and one being removed finishes its jobs first. It always keeps {{min_workers}}, what an average hour needs, because new ones take minutes to start.

At {{max_workers}} it stops adding. That pool finishes {{max_rate}}, and other customers need less than half of it.

{{figure: clear-times}}

What they leave finishes Harbor's batch in {{burst_busy_max}}, as {{fig:clear-times}} shows, if no other big batch is waiting. So we tell Harbor that, roughly, when it asks.

The large pool never grows, and its jobs run for minutes. So its time is worked out another way: the images waiting, times the minutes each one takes, divided by its {{large_have}}. We use that only to give a time, or to refuse.

And past some point, we say no. Slowing or refusing new work when too much is waiting is **backpressure**. There are two limits.

- One customer may have {{customer_limit}} waiting. Even in the busy hours, that clears in {{limit_busy}} if it's the only big one. The update that hands out turns checks the limit. A customer's jobs have turns in a row, so take its last turn, subtract the lowest turn waiting, and that's about how many it has in line.
- Thousands of customers could each stay under their own limit and still bury us. So once a pool's whole queue would take {{total_limit_min}} at the most workers, we refuse customers with more than {{few_waiting}} waiting. A small sender still gets in.

A refused customer hears it before sending the images, with a time to try again. That's kinder than a yes to work that sits for days.

None of this is instant. While new workers start, it's the turns from step 9 that protect Juniper.

Harbor hears how long its batch will take, checks it once more, and finds that it sent the wrong folder. Now it wants to cancel.

## Step 11: Cancel a job that may be running {#cancel}

Harbor cancels its batch. Every scan of it carries the same batch id, given when Harbor sent it. Some scans are queued, some are running, some are done. And a cancel and a worker's "done" can reach the same row at the same moment.

> Think first: Harbor cancels a scan at the same moment a worker finishes it. What should Harbor see, and who decides?

Write down every state a job can be in, and the only moves allowed between them. That's a **state machine**.

{{figure: job-states}}

Done, failed and cancelled are ends, and nothing leaves them. One more move isn't drawn: the sweep takes a dead worker's job from running straight back to queued.

Cancelling is one update: make the job cancelled, unless it has already ended. The database makes two updates to one row go one after the other. The one that changes the row first wins, whichever was sent first, as {{fig:who-is-first}} shows.

{{figure: who-is-first}}

If the cancel came first, the worker's "done" finds a job that isn't running and changes nothing, just like the late report in step 6. The worker hears of the cancel when it next extends its leases, and stops.

We don't wait for that, since a dead worker never answers. It may also have saved a file by then, so the cleaner from step 2 deletes the files of cancelled jobs a little later. It knows their names from the row, so we keep the row.

Harbor's servers may still be adding scans when the cancel comes. So a batch has a row of its own, and we mark that cancelled first. Each add locks the batch's row, checks it, and is refused if the batch is cancelled.

The cost is up to {{heartbeat_s}} of work on a cancelled job, which we pay for. And a big batch is cancelled a thousand rows at a time, so a few more scans may finish while that runs. Harbor sees those as done.

## The final design {#final}

{{figure: map}}

Two flows run through it. The first is one photo on a normal day.

{{figure: flow-photo}}

Before the third line we have promised nothing, so a crash costs Juniper only a repeated request. After the seventh, the job is over, and no late worker can change it. In between, a worker can die at any point, and the next one starts from the upload.

The second is Harbor's batch, and its change of mind.

{{figure: flow-batch}}

Harbor's time is only rough: if more customers start sending, its share of the pool shrinks.

Here's what is kept where, after the run in which Worker A died.

{{figure: stores}}

Two small tables aren't drawn. One has a row for each batch, and the other a row for each pool, with the last turn taken in it. A worker keeps nothing of its own, so a restart loses only the runs in progress.

## In the interview {#interview}

Spend your time where the interviewer will push: a worker that dies or comes back, and one customer burying the rest. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a job is, how long it takes, how big a burst is |
| 8 | Steps 1 to 3: a table and one worker, repeated requests, many workers |
| 12 | Steps 4 to 6: a dead worker, a second run, a late report |
| 8 | Steps 7 and 8: failed jobs and huge images |
| 8 | Steps 9 and 10: turns, and too much work |
| 4 | Step 11: cancelling |

Say early that you can't make a job run only once: steps 4 to 6 follow from it. A message queue in place of the table is a strong answer too, if you say what it costs.

Expect a push on one of these, all answered under Go deeper.

- When does one jobs table stop being enough?
- What if storage is down for an hour?
- The database fails over. Can two workers get the same job?
- What does a file built to crash the worker do?
- Who looks at the jobs that failed for good?

What each level should show:

{{levels}}

## Recap {#recap}

Each thing we added broke something, and each break got one fix.

1. Slow work: save the job, answer, do it later.
2. A lost answer: a request id.
3. Many workers: find and mark in one act.
4. A dead worker: a short lease, and a sweep.
5. A second run: start from the upload, name results after the job.
6. A late report: number the tries.
7. A failing job: longer waits, then stop.
8. A huge image: a pool of its own.
9. A huge batch: customers take turns.
10. Too much work: act on the time to finish it.
11. A cancel: the first change wins.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When one table stops being enough {#one-table-limit}

Each job writes to the table about three times: to add it, take it and end it. At the most workers, that's {{job_writes}}. One database takes {{db_writes}} with ease, and extending leases adds little, since one message covers a whole worker.

Size bites before writes do, since months of ended jobs slow every search. So keep the index workers use to the queued rows only, and move ended jobs to a history table after a few days.

At several times our load, split the jobs over a few databases by customer, and let each worker ask them in turn. Turns are then fair within one database only, so a very large customer gets its own.

A message queue is the better choice when jobs are all alike and nobody cancels or jumps ahead. It takes far more jobs a second.

### A storage outage longer than the tries {#long-outage}

If storage is down for an hour, the waits from step 7 run out. So each worker watches its last few tries. If nearly all of them failed because of storage, it stops taking jobs, and the ones still queued keep all their tries. The scaler adds nobody meanwhile, since more workers wouldn't help.

Now and then it takes one job to test. When one works, it goes back to taking jobs, a few at first, so storage isn't hit by everything at once. A switch like this is a **circuit breaker**.

Customers see jobs that stay queued. New jobs need to save an upload, so they're refused with "try again later" until storage is back.

### Turns, in more detail {#turns-in-detail}

A customer who pays for more can have a larger share: give it smaller steps between turns. With half the step, it gets two jobs for everyone else's one.

{{figure: bigger-share}}

A step can also depend on the work. A job likely to take ten times as long takes ten steps, so a customer with slow images doesn't get more than its share of the slots.

Three small cases:

- A job that comes back after a failure gets the lowest turn waiting. It has waited already.
- When Harbor cancels its batch, its last turn is set back to the highest one it still has waiting, or to the lowest in the queue. Otherwise the right folder would start four hundred thousand turns behind.
- When nothing at all is waiting, there is no lowest turn. So each pool's row keeps the last turn taken, and the sweep keeps it nearly up to date. A new job starts there. Without it, Harbor would be far behind everyone later, just for having used an empty pool.

### A file saved after the job has ended {#late-files}

Worker A freezes for hours while saving a scan. Harbor cancels, and the cleaner deletes the files of that job. Then A wakes, and its save goes through.

{{figure: late-file}}

Nobody sees that file, because links are given only for a job that's done. It only takes up space, so the cleaner passes a second time a day later.

A late save can matter in one case. While we put out a new image program, two versions run side by side, and their pictures may differ a little. A's old version could then replace B's file after the job is done.

If that matters, save each file only if its name is still free. B then keeps A's file if it finds one, and both are right.

### An image made to break the worker {#hostile-image}

Large files shouldn't pass through the API servers. For those, the customer gets an upload link that goes straight to storage. Then the API server reads the width and height from the saved file, never from what the customer told us.

The file itself may lie. Its first bytes can claim a small picture while the rest opens into billions of pixels. The limits from step 8 stop that one: it breaks them in the small pool, then in the large one, and has failed. The customer sees why: the image isn't the size it says.

Or the file may use a flaw in the image program to run code of its own. So the process that opens an image has nothing to steal: no network, no keys, no other customer's files. The worker fetches the upload for it, and saves what it makes.

### The jobs table moves to its spare {#table-fails-over}

The database has a spare copy that takes over if it dies. If the copy is even a second behind, two things go wrong. Jobs we said yes to are gone. And a try number can be given out twice.

{{figure: same-try-twice}}

In {{fig:same-try-twice}}, A's try never reached the copy. So B gets the same number, and A's report counts for B's try. The fix: a change isn't finished until the copy has it too. That adds a few milliseconds, which nobody notices beside {{job_s}} of work.

For the seconds the switch takes, no job can be added, taken or ended. Customers are told to try again, and workers keep trying to report. Many leases run out while the table is away. So for the first {{lease_s}} after a switch, the sweep takes nothing back, and live workers get time to extend.

### Telling the customer it's done {#telling-the-customer}

Asking every few seconds is fine for one job. For a batch, Harbor asks once and gets counts: done, failed, still waiting. Better, we call an address that Harbor gives us.

The trap is a worker that marks the job done and dies before it calls. So the same transaction that marks the job done also adds a row to an **outbox**, a table of messages to send. A small sender works through it, and tries again when Harbor doesn't answer.

A message can then arrive twice. So each one carries the job's id, and Harbor ignores one it has seen.

### What to watch, and what it costs {#watch-and-cost}

Watch three things. The wait of customers with only a few jobs is the promise itself. A rise in tries for each job means something is failing. So does the share of jobs that fail, by reason.

A person looks at the jobs that failed for good, grouped by reason, so a thousand failures with one cause are one thing to fix. Failed is an end, so running one again means adding a new job on the same upload.

Then the machines we pay for while they do little. The large pool stands mostly idle, with only {{large_day}} a day to do. We count each of its workers as one in the budget, but a machine with that much memory really costs more.

At night, a few small workers could do all the work, and we still pay for {{min_workers}}. That's the price of the quick answer. With {{min_workers}}, step 9's promise holds for {{floor_customers}} waiting at once, which gives new workers time to start.

The workers we add above that can be cheaper. Spare cloud machines are sold at a low price, and can be taken back with little warning. For us that's only a dead worker, and the lease handles it. Keep the {{min_workers}} on ordinary machines, in case all the others go at once.

At ten times the jobs, the budget breaks first, then the single table.
