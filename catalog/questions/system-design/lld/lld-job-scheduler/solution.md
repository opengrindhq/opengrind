## The question {#question}

Build a job scheduler: a program that starts other programs' work at the right time. Some jobs run once, at a set time. Others repeat, such as every ten minutes. A few workers do the work, one job each at a time.

{{figure: chores}}

We'll follow one night. Nina runs a small online shop, and while she sleeps a scheduler with two workers does its chores. Time is in minutes after midnight, so 30 is half past twelve.

Her jobs are in {{fig:chores}}. `invoices` emails the bills, and `report` adds up the day's sales. `backup` and `cleanup` look after the files. Later she adds `sync`, which copies the stock counts to her website again and again.

The scheduler doesn't watch a clock. A clock program calls it about once a minute and says what time it is. That call is a tick, and jobs start only inside one.

Here's one problem to keep in mind. Take a quieter night with only two jobs, `invoices` due at 30 and `report` due at 60. Both workers are free.

At 30 the clock calls tick. At that very moment a second clock, started by mistake, calls tick too.

{{figure: same-moment}}

What starts? It should be `invoices`, once. With the code most people write, something else can start as well. Step 11 shows what.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What is a job, and can its name be used again? | A name and a time, 0 or more. A name is one job for good, even once it's done. |
| Where does the time come from? | It's a whole number handed in with the calls, and never goes backwards. |
| What if no tick comes until long after a job is due? | It starts at that late tick, once. |
| More jobs are due than workers are free. Which go first? | The earliest due time, and on a tie the job added first. Each takes the free worker with the lowest number. |
| How do we learn that a run is over? | The worker calls finish, or fail with the time. It's free at once, but nothing starts until the next tick. |
| What about due times that pass while a repeating job waits or runs? | It starts once when it can, and its next time is the first one after that start. It never runs beside itself. |
| Is a failed run tried again? | A set number of times, each a set wait after the failure. |
| Can a job be cancelled, and what does a bad request get? | Only while it waits. Nothing throws, or raises an error: a bad request gets false, 0, an empty word or an empty list. |

So this is what it must do:

- Run a job once at a set time, or again and again at a fixed gap.
- Start due jobs on free workers, earliest due time first.
- Call off a waiting job.
- Try a failed run again a set number of times, and keep how each run ended.

Three promises sit above the rest. Each due time starts a job at most once, however late the clock is. A job that fails or runs long holds up only its own worker. And the same calls always start the same jobs on the same workers, ties included.

We leave out the work inside a job, real threads, calendar dates, and saving jobs to disk.

## Step 1: Start with one job and one time {#one-job}

Nina wants her bills emailed at 30, and she'll be asleep by then. So far nothing remembers the job, or the time.

On a quiet night a job makes four moves. It's added, it waits, it starts, and it ends. Only the job has to be remembered while it waits. So the first class is Job, with a name and a due time.

> Think first: The bills must go out at 30. Who waits until then, and how would you test it without waiting?

| Option | Verdict |
|---|---|
| A thread for each job, asleep until its time | Works at a cost: thousands of jobs are thousands of sleeping threads, and a test must really wait |
| The scheduler reads the machine's clock | Works at a cost: it runs, but a test of "due at 30" has to fool the clock |
| The time is handed in, with `tick(now)` | Our pick |

A thread is one line of work inside a program, which can run many side by side. With one for each job, calling a job off would mean finding its thread and waking it.

{{figure: sleepers}}

So nobody inside our code waits. {{fig:sleepers}} shows the other way: the clock outside calls `tick(now)`. Tick looks at the job and starts it if its time has come.

The scheduler only answers calls, so a test can run a whole night in a moment by passing in the times. Who does the work comes in step 5.

The price is that a job starts at a tick, never between two. It can be late by the gap between ticks.

Our test is "is it 30 now?". That needs a clock that never skips a minute.

## Step 2: Start a late job, and only once {#late-tick}

The bills never go out. The clock program got stuck: it called at 19, and then not again until 31. No tick ever said 30, so our test never said yes.

> Think first: The clock calls at 19, then at 31, then at 32. The bills are due at 30. When do they start, and what stops a second start?

Ask a better question: is the due time at or before now? At 31 the answer is yes, and the bills go out a minute late.

But it's still yes at 32, and at every tick after that. Customers would get a bill a minute.

{{figure: missed}}

So the job must also remember where it is in its life. That's its state: `waiting`, `running` or `done`. Only a waiting job can start, and starting makes it running. When the run is over, whoever ran it calls `finish`, and the job is done.

The last row of {{fig:missed}} asks both questions.

{{figure: life@once}}

{{fig:life}} is a **state machine**: a short fixed list of states, and the only moves allowed between them. Can a done job start? No arrow leaves `done`, so no.

In Java, an enum, a type with a fixed list of values, would be stricter. The code here keeps plain words, because `status` hands them straight back.

The cost: nobody is told how late a start was. And this is still one job. `finish` is called with a name, and something has to find its job.

## Step 3: One name, one job {#by-name}

Every customer gets two bills. Nina's setup script ran twice, and we keep the jobs in a plain list, so `invoices` is in it twice. Each starts once, just as we promised.

> Think first: The setup script runs twice, so invoices is added twice. What should the second call do, and how do you notice?

We need a class that owns the jobs, and that's Scheduler. It keeps them in a map, a table that finds a value by its key. Our key is the job's name, so a name leads to its job in one step.

{{figure: twice}}

Adding looks in the map first. If the name is there, the answer is `false` and nothing changes. That holds even after the job is done, or a script that runs again in the morning would send the bills again.

{{code: Scheduler.jobOf}}

In front stands JobScheduler, the class callers use. It's thin: it passes each call on, and decides what a caller hears when there is no such job.

{{code: JobScheduler.status}}

An unknown name gets an empty word here, and `false` from `finish`.

Why not let the second add replace the first job? The first may already be running, and its `finish` would then end the wrong job.

The cost is that a name is never given back, so the map grows with every job ever added. For a few thousand that's fine. One that runs for years would drop old jobs, and then their names could be used again.

The map finds a job by its name. A tick brings only a time, and wants whatever is due.

## Step 4: Keep the waiting jobs in due order {#due-order}

The late tick comes at 31, and three jobs are due. We walk through them in the order they were added, so `invoices`, due at 30, goes before `backup`, due at 20. And we looked at every job to find those three.

> Think first: Four jobs wait, and a tick comes at 31. How does it find what to start first, and how does it know when to stop looking?

Keep the waiting jobs in a line of their own, the earliest due time first.

{{figure: line}}

`invoices` and `cleanup` are both due at 30. We were told that the job added first goes first. So each job gets a number when it's added, `seq`, and the lower number wins a tie.

Now look at where the tick stops in {{fig:line}}. The first job that isn't due ends the search, because nobody behind it is due any sooner.

| Option | Verdict |
|---|---|
| Look at every job on each tick | Works at a cost: quick enough for a few thousand, but it's done every minute, mostly to find nothing |
| A list kept sorted | Works at a cost: the front is at hand, but a new job moves everything behind it along |
| A heap, by due time and then by `seq` | Our pick |

A **heap** always has its smallest item at the front, and doesn't fully sort the rest. Adding one or taking the first costs a few steps, even with thousands waiting.

{{figure: two-below}}

{{fig:two-below}} shows our four jobs inside one. Each goes before the ones below it. `cleanup` and `invoices` aren't sorted between themselves until one has to come to the front.

The line gets a class of its own, DueQueue. A queue is a line of things that wait their turn.

{{code: DueQueue}}

`popDue` gives the first job if it's due by now, and otherwise nothing. The last method, `remove`, is for step 8.

Don't leave ties to the heap. It promises nothing about equal items, so the same night could start in a different order.

There are two costs. A job now lives in two places, the map and the line. And its due time must not change while it stands in the line, or the order is wrong and nothing says so.

Tick 31 would now start `backup`, `invoices` and `cleanup` all at once. Nina has two workers.

## Step 5: Ask for a worker before taking a job {#free-worker}

At tick 31 we take `backup`, `invoices` and `cleanup` out of the line. But there are only two workers. Nobody runs `cleanup`, and no later tick will find it.

> Think first: Three jobs are due and two workers are free. Walk through the tick. What do you ask first, and where is the third job afterwards?

Something must know who is free. That's a **worker pool**: a fixed number of workers, taken for a run and given back after it. Our class is WorkerPool, with a busy mark for each worker. It hands out the lowest free number.

{{code: WorkerPool.take}}

A worker stays a number, W-1 or W-2, since it has nothing else to do here.

Now the tick is a short loop. {{fig:tick-loop}} follows it for the first job at 31.

{{figure: tick-loop}}

A job never leaves the line without a worker, so nothing ever has to be put back.

{{code: Scheduler.tick}}

{{figure: handout}}

{{fig:handout}} shows the rest of it. `cleanup` finds no worker at 31, so it keeps its place. Then `backup` finishes, which frees W-1 and starts nothing. The next tick, at 35, starts `cleanup`.

Why not start `cleanup` inside `finish`? We were told that jobs start only in a tick. So a freed worker may stand idle for up to a minute. In return, every start has one cause and one time.

Every job so far runs once. Nina now wants one that never ends.

## Step 6: Let the job ask when it's due next {#next-time}

Nina wants fresh stock counts on her website: `sync`, every 10 minutes from 40. But our job has one due time, and after one run it's done.

> Think first: invoices runs once, and sync runs every 10 minutes. What is different about them, and which class should know it?

They wait, start and end alike. Only one thing differs: the rule for when they're due.

| Option | Verdict |
|---|---|
| A kind and a gap on the job, with an `if` for each kind | Works at a cost: fine for two, but each new kind opens the job and the scheduler again |
| Add a one-time job for every future run | Breaks: a job that never ends has no last one to add, and a name is one job |
| A schedule the job holds, and asks for its next time | Our pick |

So take the rule out of the job and make it a part the job holds. We call it Schedule. It's an interface, a type that names the methods a class must have and leaves how they work to the class.

`valid` says whether the rule makes sense. `first` gives the first due time, and `nextAfter` gives the first due time after a time we name.

{{figure: kinds}}

In {{fig:kinds}} both jobs get the same question. `invoices` holds a Once, which answers -1, our way of writing "no more". `sync` holds an Every, which answers 50.

{{code: Once}}

Rules with the same methods in classes of their own, so one can stand in for another, are the **strategy pattern**. The job, the line and the pool never ask which kind they have.

JobScheduler makes the right schedule for each call, and Scheduler adds the job. It asks `valid` once, at the door, so a gap of 0 never gets in.

{{code: Scheduler.add}}

Python needs no Schedule type, since any object with those three methods will do.

The cost is three small types where there was one number, and a -1 that callers must check for.

A schedule gives the next time after any time we name. We haven't said which time to name, or when to ask.

## Step 7: Skip the times that were missed {#missed-times}

The website is slow tonight. `sync` starts at 40 and is still running at 63, so its times at 50 and 60 came and went.

> Think first: sync is due at 40, 50, 60, 70. It starts at 40 and ends at 63. The next tick is at 64. What starts then, and when is it due after that?

When does the job go back in the line, and with which due time? {{fig:overrun}} tries three rules.

{{figure: overrun}}

The first puts the job back as soon as it starts. At 50 a worker is free, so a second `sync` starts, and two of them write the same stock counts.

The second waits for the run to end, and adds the gap to the last due time. That makes up every missed time. If each later run takes about three minutes, `sync` starts at 64 for the 50, at 67 for the 60, and then at 70.

That's right for a daily bill. A copy of the stock only needs the newest.

The third is ours, and it has two halves.

1. When a run starts, the job asks its schedule for the first time after now, and keeps the answer in `nextRegular`.
2. When the run ends, the job goes back in the line with that time, and not before.

{{code: Job.start}}

`runs` counts the starts, for anyone who asks how often a job has run.

Follow `sync` through it. It started at 40, so it goes back with 50. That's already past, so tick 64 starts it, late and once.

This start asks again and gets 70. The 60 is skipped.

No loop walks through the missed times. At 64, 24 minutes have passed since the first due time, which holds 2 whole gaps. One more makes 3 gaps after 40, which is 70.

{{code: Every.nextAfter}}

A start at exactly 50 gives 60, never 50 again.

{{figure: life@again}}

The life of a job has a new arrow, from `running` back to `waiting`. A one-time job doesn't take it, so it ends by itself. `sync` keeps its `seq` each time, and so its place in a tie.

The cost is that a missed time is gone, so ask whether each one matters.

`sync` never ends, and Nina needs it to stop.

## Step 8: Call off a job that's waiting {#call-off}

At 65 Nina takes the website down for repairs. `sync` will go on writing to it all night, because nothing we've built can end a repeating job.

> Think first: Nina cancels sync at 65 while it's running, and again at 66 when its run is over. What should each call do?

Cancelling has to change two things. The job gets a new last state, `cancelled`, and it comes out of the line at once. If we only marked it, every tick would have to throw marked jobs out, and ours would simply start it.

{{code: Scheduler.cancel}}

Only a waiting job can be cancelled. At 65 `sync` is running, so Nina gets `false`. We have no way to stop its worker. If we marked it free anyway, the next job would land on a worker that's busy.

{{figure: stop-sync}}

At 66 the run ends, and `sync` goes back in the line for 70. This time cancel says `true`, and tick 70 starts nothing.

{{figure: life@called-off}}

The cost is that `remove` looks through the whole line, since a heap knows only its front. Cancels are rare, so that's fine.

Every run so far has ended well. Tonight `report` doesn't.

## Step 9: Give a failed run an ending {#failed-run}

`report` starts at 60 on W-2, and at 62 the sales database doesn't answer. The run is dead. But only `finish` ends a run, so W-2 stays busy.

> Think first: report's run dies at 62. What must happen to its worker, and what happens to the job?

Calling `finish` would free the worker. But the job would say `done`, and Nina would look for a report that was never made.

So a failure is a second way for a run to end: `fail(name, now)`. It frees the worker in the same call, just as `finish` does.

{{figure: held}}

Each run that ends also leaves one word in the job's results, `ok` or `failed`. After that, both endings ask the same question: has this job a next time?

- If it has, the job goes back in the line for it. One bad `sync` must not stop all the later ones.
- If it hasn't, the job stops, as `done` or as `failed`.

One short method, `settle`, holds that rule.

{{code: Scheduler.settle}}

In `finish`, the line that sets `failures` to 0 belongs to the next step.

{{code: Scheduler.finish}}

`report` has no next time, so at 62 its state becomes `failed`, and no later tick starts it.

{{figure: life}}

There are two costs. The results of a repeating job grow with every run, so over months we'd keep only the last few. And a worker that dies without a word still holds its place. *A worker that never reports back*, in Go deeper, gives a run a time limit.

The database was back within minutes. Nina still has no report, because one bad moment ended the job.

## Step 10: Try a failed run again, a few times {#try-again}

`report` failed at 62, and by 73 the database was back. Nothing tried again. But trying for ever is no better: a job with a real fault would take a worker every few minutes until morning.

> Think first: report fails at 62, with two more tries allowed and a wait of 5 minutes. What happens to the job now, and what makes it stop trying?

So allow a set number of retries, each a set wait after the failure. That's a **retry policy**. Nina picks 2 retries and 5 minutes. Until then both are 0, which is why step 9 gave up at once.

Where does the job wait for its next try?

| Option | Verdict |
|---|---|
| Nowhere: run it again at once, on the same worker | Works at a cost: it helps with a slip, but the database needs minutes, and every try is gone in one |
| On its worker, asleep until the next try | Breaks: a failing job would hold a worker that others need |
| Back in the line, due a little later | Our pick |

A retry is nothing new, then. The job is due at now plus the wait, and an ordinary tick starts it.

{{figure: tries}}

What makes it stop? The job counts its failures in a row. When a run fails, look at the count before this failure.

| `report` fails at | Failures before it | Then |
|---|---|---|
| 62 | 0, below 2 | Try again, due at 67 |
| 68 | 1, below 2 | Try again, due at 73 |
| 74, if that run fails too | 2, not below 2 | Give up: the job is `failed` |

On Nina's night the run at 73 works, so the results are `failed`, `failed`, `ok`.

A success sets the count back to 0. So does giving up. Without that, two bad runs weeks apart would leave `sync` with no tries.

The two settings sit in a small class, RetryPolicy, which is swapped whole. So a failure never sees a new limit beside an old wait, and new settings count only for later failures.

{{code: RetryPolicy.nextTry}}

{{code: Scheduler.fail}}

A repeating job that gives up goes back in the line for its next regular time, through `settle`.

The cost is that a retry runs the work again, and the first run may have done half of it. Emails could go out twice, so the job itself must be safe to run again. For a repeating job, a retry also takes the place of any regular time that comes before it.

The whole night works now, one call at a time. Two at once is the problem from the start.

## Step 11: Let one call in at a time {#two-ticks}

On the quiet night, `report` starts half an hour early. It's due at 60, but two ticks arrive at 30 together.

> Think first: One tick has looked at invoices and hasn't taken it yet. Another tick runs from start to end. What does the first one take?

The two clocks run on two threads, two lines of work side by side, so their calls can overlap. And taking a job is two moves: look at the front, then take the front.

{{figure: race}}

In {{fig:race}}, the clock's tick looks and sees `invoices`, which is due. Before it takes, the other tick comes in, takes `invoices` and starts it. Now the first tick takes the front. But the front is `report`.

At 60 nothing starts, because `report` is no longer in the line. The last half hour of sales is in no report.

That's a **race condition**: a result that depends on which of two callers gets there first. Python runs one thread at a time, but it can switch in that gap.

The cure is a lock: something only one thread can hold, while the others wait for it. Where does it go?

| Option | Verdict |
|---|---|
| No lock: after taking a job, check again that it's due | Breaks: it closes this gap only, and two ticks can still both take W-1 |
| A lock in the line and another in the pool | Breaks: two ticks can both see the last free worker, and one takes a job with no worker for it |
| One lock on the front class, held for the whole call | Our pick |

JobScheduler is the only way in. Every public method takes the lock, for the whole call. Here are two.

```java
synchronized List<String> tick(long now) {
    return scheduler.tick(now);
}

synchronized String status(String name) {
    Job job = scheduler.jobOf(name);
    return job == null ? "" : job.state;
}
```

```python
def tick(self, now):
    with self.lock:  # threading.Lock(), made in __init__
        return self.scheduler.tick(now)

def status(self, name):
    with self.lock:
        job = self.scheduler.job_of(name)
        return "" if job is None else job.state
```

In Java, `synchronized` takes the object's own lock.

Why `finish` too, when only tick starts jobs? Because it puts jobs in the same line. Say a worker hears no answer to its `finish` and sends it again, and both calls get in together. Both see it running, both put it back, and the next tick starts it twice, side by side.

The questions take the lock as well, or they could read a job that's half moved. And `status` reads the job after Scheduler has handed it over, so the lock must sit on the front class.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. The second tick waits, finds nothing due, and returns an empty list. At 60, `report` starts on time.

A job's own work never runs inside the lock. Tick only says what to start.

The whole code at the end of this page leaves the lock out on purpose, because the tests make one call at a time. Where callers overlap, add it as above.

The cost is that calls take turns. Most are a few moves in memory, but a cancel holds the lock for a pass over the whole line. And the lock holds inside one program only. Go deeper has the case of two machines.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Callers talk to JobScheduler, which holds the lock. The tested code leaves that one field out. JobScheduler makes the right schedule for each new job, and passes everything else on.

Scheduler owns the jobs by name, and runs the four moves. It asks three helpers: DueQueue for who is next, WorkerPool for who is free, and RetryPolicy for whether to try again.

Job keeps its state, its times and its results. It asks its Schedule when it's due next, and there are two kinds so far, Once and Every.

Here's one ordinary run through all of it.

{{figure: sync-turn}}

And here's Nina's whole night. Two retries are set, 5 minutes apart.

{{figure: night}}

Follow `report` down {{fig:night}}. It fails at 62 and at 68, and works at 73. While it waited it held no worker.

Each class has its own reason to change. A new kind of time rule is a new Schedule, and a longer wait after each failure opens RetryPolicy.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: where time comes from, ties, missed times, failures |
| 8 | Steps 1 to 3: the job, its states, its name |
| 10 | Steps 4 and 5: the line, the pool and the tick |
| 9 | Steps 6 to 8: schedules, missed times, calling off |
| 8 | Steps 9 and 10: failures and retries |
| 5 | Step 11: two ticks at once |

Say early that time is handed in, which makes the rest easy to test. Write `tick` and `nextAfter` in full: people get those two wrong.

If time runs short, speak the retries, and keep the two ticks.

The usual pushes are calendar rules, urgent jobs, a silent worker, a restart, and a second machine. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

1. One job and one time: a job that remembers, and a clock that asks.
2. A tick that came late: due by now, and still waiting.
3. A job added twice: one name, one job.
4. Three jobs due at once: a line, earliest first.
5. Two workers for three jobs: ask for the worker, then take the job.
6. A job that never ends: a schedule that answers with the next time.
7. A run that took too long: skip what was missed.
8. A job to stop: out of the line, and marked.
9. A run that died: a second ending, and the worker is free.
10. One bad moment: back in the line, a few times.
11. Two ticks at once: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first five are changes an interviewer may ask for. For each, first name the classes that change, and the ones that don't.

### A rule such as weekdays at nine {#calendar-rule}

"A team wants rules like every weekday at nine, or the first day of each month. How do you add that?"

{{figure: twist-cron-rule}}

Add one class, CronRule, which is another Schedule. JobScheduler gets one more call to add such a job. Job, Scheduler, the line, the pool and the retries stay as they are.

A weekday rule must know where to start counting. `first` takes no argument, so the rule gets a starting moment when it's made.

And a rule may match nothing, such as the 31st of February. Looking for its next time would never end, so `valid` must refuse it.

Then ask how our whole numbers become dates, and in which time zone. When the clocks change, one hour is skipped and another comes twice.

### Urgent jobs first {#urgent-first}

"Some jobs are urgent. When more jobs are due than workers are free, the urgent ones should start first."

{{figure: twist-priorities}}

The tempting answer is to sort the line by urgency first. {{fig:twist-priorities}} shows it fail. `report` is urgent but not due until 60, and it stands at the front at 31. The tick sees that the front isn't due, and stops. It never sees `backup`, which is due.

So DueQueue keeps two lines. Jobs wait in the first by due time. When a tick comes, the ones that are due move to the second, kept by urgency and then in the old order. Workers are given jobs from the second.

Job also says how urgent it is, and the calls that add one pass that along. The loop in tick, the pool and the schedules stay the same. `remove` must look in both lines, or a cancelled job could still start.

If urgent jobs never stop coming, an ordinary one waits for ever. So let a long wait raise a job's place.

### A worker that never reports back {#silent-worker}

"Sometimes a worker dies and never reports. How do you stop its job holding a worker forever?"

Give each run a deadline when it starts. Every tick first fails each run whose deadline has come, and then starts jobs as usual.

{{figure: twist-timeouts}}

Job keeps the deadline, Scheduler checks it, and JobScheduler gets a call to set the limit. The line, the schedules and the retry rule are the same.

But a silent run may still be alive. {{fig:twist-timeouts}} has a limit of 10 minutes. The run from 60 is called failed at 70 and, with Nina's wait of 5, a new one starts at 75. At 77 the old run reports after all, and our `finish` would end the new run.

So give each run a number, and make `finish` and `fail` bring it. A number that isn't the current run's is refused. And set the limit well above the longest honest run, since freeing the worker of a live one puts two jobs on it.

### The scheduler restarts {#after-restart}

"The scheduler process restarts. How do you make sure no due time runs twice and none is lost?"

Today a restart loses every job, since they're all in memory. Add a class that saves them, JobStore. Scheduler calls it at each change: when a job is added or cancelled, before a run starts, and when it ends.

Save all of it: the name, schedule and state, the due time and the next regular one, the failure count, the results, and the order jobs were added. The retry settings go too. The line can be rebuilt from the waiting jobs.

{{figure: twist-restart}}

{{fig:twist-restart}} shows the gap that's left. The program stops in the middle of a run, and the record says `running`. The work may have been done, or not.

So choose a rule. Call that run failed and let it be tried again, and the work may be done twice. Never run it again, and the work may never be done. Nobody can promise exactly once, because saving and working are two separate moves.

A copy can be repeated. A bill should carry a number of its own, so that a second sending can be spotted.

### Two schedulers, one list of jobs {#two-machines}

"Two scheduler machines share one list of jobs. How do you stop both starting the same run?"

Our lock can't help, since the two share no memory. What they share is the store, so the start must be decided there. Starting becomes a claim, one statement that only one machine can win.

```sql
UPDATE jobs SET state = 'running', machine = 'A'
WHERE name = 'report' AND state = 'waiting' AND due = 60;
```

{{figure: twist-two-machines}}

The store runs the two claims one after the other. The first changes one row, and that machine starts the job. For the second the job is no longer waiting, so it changes none, and that machine moves on.

Scheduler's start changes, and the store is new. The schedules and the retry rule stay. A machine that dies after its claim leaves a job running for ever, so this needs the time limit from above.

### A real clock, and threads that wait {#real-clock}

A clock that calls every minute can be a minute late. A real scheduler often has a clock thread of its own, which sleeps until the first job is due.

{{figure: waiting-clock}}

In {{fig:waiting-clock}} it plans to wait until 30. Then someone adds a job for 20, so the sleep must be cut short. A condition does that: a thread waits on it, letting go of the lock, until another thread wakes it or the time is up.

This is code to read, not what the tests run. Times are in milliseconds. `nextDue` is a new question for Scheduler: when is the first waiting job due? It says -1 if none waits, or if no worker is free.

```java
synchronized void runClock() throws InterruptedException {
    while (true) {
        long now = System.currentTimeMillis();
        for (String start : scheduler.tick(now)) handToWorker(start);
        long next = scheduler.nextDue();
        if (next < 0) wait();
        else wait(next - now);
    }
}
```

```python
def run_clock(self):
    with self.changed:  # threading.Condition(self.lock), made in __init__
        while True:
            now = int(time.time() * 1000)
            for start in self.scheduler.tick(now):
                hand_to_worker(start)
            due = self.scheduler.next_due()
            self.changed.wait(None if due < 0 else (due - now) / 1000)
```

The clock and the callers must share step 11's one lock. In Python, the condition is built on `self.lock`. In Java, `wait` uses the object's own lock, the one `synchronized` takes.

The clock already holds that lock, so it calls Scheduler's `tick`, which takes none. Our own `tick` would ask for the lock again, and a plain Python Lock would then wait for itself.

Adding a job, `finish` and `fail` each wake the clock before they let go of the lock, with `notifyAll()` or `notify_all()`. Waking it too often does no harm, since it looks again.

`handToWorker` only passes the job over to a worker's thread. If the work ran here, inside the lock, one slow job would stop every call.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each class or rule its own file.

- The class the callers use: `solution.py`, or `JobScheduler.java`.
- The jobs by name, the tick and the two endings: `scheduler.py`, or `Scheduler.java`.
- One job: `job.py`, or `Job.java`.
- The line and the workers: `due_queue.py` and `workers.py`, or `DueQueue.java` and `WorkerPool.java`.
- The rules for time: `schedules.py`, or `Schedule.java`, `Once.java` and `Every.java`.
- The retry rule: `retry.py`, or `RetryPolicy.java`.

{{timeplan}}

Get one-time jobs right first, with ties, a late tick and a full pool. Repeating jobs come next, and retries last. Keep time for a demo and a change asked for on the spot.

Let the demo run Nina's night, and print what each tick started. Then expect these.

- "Where does a new kind of schedule go?" In a class beside `Every`, from step 6.
- "Why is there no Worker class?" Ask what it would do.
- "How would you test the retry rule alone?" Make one, and ask it for the next try. It needs no scheduler.

### In an implementation round {#stage-by-stage}

The work comes in three parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Run jobs once** is steps 1 to 5. Adding or starting a job costs a few steps in the heap. These tests catch people:

- a tie, which the job added first wins, whatever the names
- a tick long after the due time, and a pool of 0 workers
- a worker freed between two ticks: nothing starts until the next

**Repeating jobs** is steps 6 to 8. The next time is one sum, however many were missed. Cancelling looks through the line. These tests catch people:

- a start at exactly a due time, which must give the one after it
- a repeating job that keeps its place in a tie, from when it was first added

**Failures and retries** is steps 9 and 10. These tests catch people:

- the count of failures after a success, and after giving up
- new settings, which count only for later failures
- a retry that lands after the next regular time
