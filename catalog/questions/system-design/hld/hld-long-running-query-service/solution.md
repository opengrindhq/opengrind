## The question {#question}

Many teams at a company send big queries over the same data. One takes minutes or hours. A team sends it, gets a job back right away, and fetches the result when it's ready.

{{figure: question}}

We'll follow one report from the click to the file. Nadia works on the Finance team. On a Monday in early July, at 9:00, she asks for a report called Ten Years: sales per shop per month, for the ten years that ended in June. Her meeting is at 11:00.

Here's one problem to keep in mind. One of her shops, Harbour, sold 500 in May and 300 in June. That's 800 together.

While the report runs, two workers each hand in a total for June. What will the report say? Step 6 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is a query here? | SQL that only reads our shared tables. The query engine exists. It can plan a query as smaller pieces, and any worker can run one piece. |
| How long does one take? | From a few minutes to many hours of machine time. Most are small: on average, {{job_slot_min}} of work. A few are huge. |
| How many do we get, and what runs them? | About {{jobs_day}}. The worker machines have {{slots}}. A slot is room for one piece of work at a time. |
| How are the tables stored? | As files that never change. A correction writes new files, and a new numbered list of which files count now. |
| If the tables change while a query runs, which data should it show? | The data as it stood when we accepted the job, all from that one moment. |
| If a job breaks partway, is the part that worked any use? | No. The whole result, or a clear failure with its reason. Never half. |
| How big can a result be, and how long do we keep it? | Up to {{result_max}}, kept for {{result_keep_days}}. |
| What does fair mean between teams? | Teams that want machines at the same time get equal shares, unless we give one a larger share. Idle machines go to whoever has work. |

So a caller hands in a query and gets a job id at once. Then she can follow the job, stop it, and fetch its result. Along the way, the service makes three promises.

- An accepted job is never lost, even when a whole zone of a data center fails.
- A retry, by the caller or by us, never adds a second result or counts anything twice.
- A team with nothing running gets a worker within {{task_max_min}}, however much another team has sent.

We're not building the query engine, queries that change data or must answer in a second, or a timetable for queries that run every Monday.

## The numbers that matter {#numbers}

**One long query.** Nadia's report is {{query_alone_h}} of work for one slot. No connection, server or single worker can be trusted to last that long.

**A full day.** All the jobs of a day fill about {{busy_share}} of what the {{slots}} can do. So a day has room for everyone. The trouble comes when many jobs arrive at once, and then who goes next is what matters.

**A busy minute.** In the morning rush, we get about {{peak_submits}}. That's little for one database, so a single table of jobs can also be the queue they wait in.

{{all-numbers}}

## Step 1: Answer before the query is done {#job-id}

Start with the simplest design: one server. Nadia's script calls it with the query, the server runs it, and the answer comes back in the reply.

That fails within a minute. The report is {{query_alone_h}} of work. The load balancer, the machine that spreads calls over our servers, closes a connection that stays quiet for {{idle_timeout_s}}.

> Think first: The query takes hours, and a quiet connection is cut after {{idle_timeout_s}}. What should the first call answer?

It should answer with a job id, before the query is done. We split the one call into several short ones. The first hands in the query and gets the id back at once. The server runs the query in the background, and remembers how it's going. Later calls ask about that id.

```text
POST /jobs            {"query": "SELECT shop, month, SUM(amount) ..."}
  202 Accepted        {"job": "j-8841", "state": "queued"}

GET /jobs/j-8841
  200 OK              {"job": "j-8841", "state": "running"}
```

This is an **asynchronous job**: work we accept now and finish later, while the caller goes away. {{fig:long-call}} puts the two ways side by side.

{{figure: long-call}}

Now no connection has to outlive the query. Nadia can close her laptop, and ask again from another one.

Raising the time limit to a day wouldn't help. The first time her laptop sleeps, the call ends and the answer goes with it.

The cost is that she has to come back and ask. She learns that the job is done at her next check, not the moment it happens.

And the job lives in one place only: the memory of the server that took it.

## Step 2: Keep every job we accept {#accepted}

At 9:01, that server restarts for an update. Nadia asks about her job, and the answer is "no such job".

> Think first: The server restarts, and Nadia's job is gone. What has to be true before we tell her "accepted"?

The job must be saved first. The API server, the machine that answers callers, writes one row to a jobs table: the id, the team, the query, and the state "queued". Only when that write is safe does Nadia get her id.

One disk isn't enough. That machine can die too. So a write counts only once a second machine, in another data center zone, has it as well. This is **synchronous replication**. A copy made a moment later would miss the last few jobs when the first machine dies.

{{figure: restart}}

Now the row is the job, and any API server can answer Nadia by reading it.

API servers restart often, so they shouldn't run queries at all. Separate machines, the workers, do that now. The jobs table is the queue they take work from.

1. A free worker looks for the oldest job that's still queued.
2. It claims the job with one update, which works only while the job is still queued.
3. It runs the query, and saves the state as it goes.

```sql
UPDATE jobs SET state = 'running', worker = 'Worker 2'
WHERE id = 'j-8841' AND state = 'queued';
```

If two workers try this together, the database takes them one after the other. The second finds a job that's no longer queued, and looks for another.

We could also send each job to a message queue, such as Kafka: a separate service that holds messages until someone takes them. Then every submit is two writes, in two places. A crash between them leaves a job that no worker sees, unless something sweeps the table for it.

A separate queue earns its place when one database can't keep up. Here the rush is {{peak_submits}}, and one database takes about {{db_writes}}.

The cost is a few milliseconds on every submit, for the second copy. And if either copy can't be written, Nadia gets an error and no id. We never say "accepted" for a job that one lost machine could take with it.

The row is safe. But the reply that carries its id can still get lost on the way to her.

## Step 3: Take the same request twice {#same-submit}

The job is saved, and then Nadia's connection drops before the reply arrives. Her script can't tell whether we have the job, so it sends the query again. Now there are two jobs, each with {{query_alone_h}} of work.

> Think first: Nadia's script never got a reply, so it sends the query again. How do we know it's the same request?

Let the caller name the request. Her script makes a random key once, before the first send, and puts the same key on every resend. This is an **idempotency key**: a name for one request, so sending it twice does no more than sending it once.

The jobs table then holds each key only once per team.

```sql
CREATE UNIQUE INDEX one_job_per_key ON jobs (team, request_key);
```

{{figure: lost-reply}}

The key must come from the caller, before the first send. One that our server made would travel in the very reply that got lost.

Two other ideas look simpler, and both go wrong.

- Treat the same query text as the same job. Next Monday, Nadia sends the same text and wants new numbers. She'd get last week's.
- Look for the key first, then insert. Two copies can arrive together. Both look, both find nothing, and both insert. The database has to refuse the second row itself, in the same step that adds it.

The same key with a different query is a mistake in the caller's script, and gets an error.

The cost is that her script has to keep the key until it has an answer. We remember the key as long as the job's row, {{key_keep_days}}. A resend after that would start a new job.

There's one job now. But one worker still has {{query_alone_h}} of work to do.

## Step 4: Split a long query into short tasks {#tasks}

One slot needs {{query_alone_h}} for Nadia's report, and her meeting is in two hours. And if its worker dies near the end, all of that work starts again.

> Think first: The report is {{query_alone_h}} of work for one slot. How do we finish it before her meeting, and make a crash cheap?

The report covers {{months}}, and each can be added up without the others. So when a worker claims the job, it first asks the query engine for a plan. The plan cuts the job into tasks: here, one a month, each about {{task_min}} long.

Each task is a row beside the job's row. A worker takes one, adds up its month, and saves the subtotals as a file in object storage, such as S3, which is cheap storage for big files. When every month is done, one more task adds up the subtotals.

{{figure: months@by-month}}

For Harbour, May's task saves 500, and June's saves 300. The last task writes both months, and their total, 800. A subtotal like June's 300 is a **partial aggregate**: the answer for one part, saved so that later work can finish the sum.

Some answers need more than a sum. Say May had one sale of 10, and June had three of 20. The average sale is 17.5, but the average of the two months' averages is 15. So for an average, each task saves a sum and a count.

With enough free slots, the months run side by side, and the report takes minutes. A crash loses one task, not the job. And the status can say "47 of {{months}} done".

| Option | Verdict |
|---|---|
| A bigger machine | Works at a cost: it's faster, but one crash still loses everything |
| One worker that saves its progress as it goes | Works at a cost: a crash loses little, but one worker still needs {{query_alone_h}} |
| Many short tasks, then one that adds them up | Our pick |

Why about {{task_min}}? A shorter task loses less in a crash, but every task costs a row, a file and a start-up. At this length, those costs are small next to the work. For other queries, the plan joins small pieces and cuts large ones to stay near it.

The cost is more to keep track of, and a last task that waits for the slowest month. Some queries don't split this neatly, and Go deeper has those.

One thing got worse. With tasks on so many machines, some worker will die, and a dead worker can't tell us.

## Step 5: Notice a worker that died {#dead-worker}

At 9:04, Worker 2 goes quiet while it reads June. The other months all finish. June's row still says "running", so the report waits for it, and would wait forever.

> Think first: Worker 2 has June and has stopped talking. How do we find out, and what do we do with June?

Give out each task for a limited time. The worker keeps the task by saying that it's still alive. When it stops saying so, the time runs out, and the task goes to someone else. A task held like this is on a **lease**.

Someone has to watch those times, so workers no longer take work from the table themselves. A small service, the dispatcher, hands it out.

1. With each task it hands out, the dispatcher saves a time when the lease ends, {{lease_s}} away.
2. While the worker is alive, it reports every {{heartbeat_s}}. Each report moves the end on.
3. Every {{check_s}}, the dispatcher looks for leases that have ended, and gives those tasks to other workers.

{{figure: june-quiet@again}}

In {{fig:june-quiet}}, Worker 2's last report comes at 9:04:00, so its lease ends at 9:05:30. The dispatcher finds it within ten seconds, and Worker 7 has June by 9:06.

Making the plan is a job's first task, on a lease like any other. All the rows of a plan are saved in one transaction, a group of writes that all happen or none do. So a crash halfway leaves no half-made plan.

The database's clock sets the end time, and the same clock reads it. Two machines' clocks can differ by seconds, so one has to decide.

The cost: a dead worker goes unnoticed for up to {{detect_max_s}} after its last report, and its task starts again from the beginning. A shorter lease would notice sooner. But then a short network pause would look like a death, and healthy work would be handed out again and again.

And being quiet isn't the same as being dead.

## Step 6: Count June once {#two-files}

Worker 2 hadn't died. It had only lost touch with the dispatcher. It went on reading, and saved its June file at 9:10. Worker 7 saves another June file at 9:16.

If the last task adds up every file it finds, Harbour gets 500 + 300 + 300, which is 1,100.

> Think first: Worker 2 comes back with a June file, and Worker 7 has one too. How does June get counted once?

This is the problem from the start. The answer should be 800.

We can't first make sure that Worker 2 is dead. From outside, a dead worker and one that lost its network look the same. So two workers may always end up with one task, and we have to make that harmless.

Number each try, and let the task's row name the one file that counts. Worker 2 has June's try 1. When the dispatcher gives June to Worker 7, the row's try becomes 2. The number only ever goes up.

Each try saves to a file of its own, so neither can write over the other.

A task is done only when one update says so.

```sql
UPDATE tasks SET state = 'done', file = 'june-try-1'
WHERE job = 'j-8841' AND month = 'June'
  AND state = 'running' AND try = 1;   -- the row now says 2, so this changes nothing
```

At 9:12, Worker 2 is back in touch, and reports June done with try 1. The row says 2, so its report is refused. At 9:16, Worker 7 reports with try 2, and the row names its file. A number like this, which lets the store refuse a late worker, is a **fencing token**.

{{figure: june-files}}

The last task reads only the files that the rows name. So June counts once, however many June files there are.

Both tries could write to one file name instead. June would count once, but a late worker could replace a file that was already used.

Nadia's result is made the same way. The last task saves its file first. Then one update turns the job's row to "done" and names the file. Until that update there is no result to see, so nobody can see half of one.

The cost is some work done twice, and refused files left behind. A nightly clean-up deletes files that no row names, once their job is over.

June counts once now. But Worker 7 opened June six minutes after the other tasks opened their months.

## Step 7: Read the same data on every try {#same-data}

At 9:05, a correction moves a sale of 40 from May to June. May's task opened its files at 9:00, with the sale still in them. Worker 7 opens June at 9:06, and finds the sale again.

The report says 500 + 340, which is 840. The true total was 800 before the correction, and it's 800 after.

> Think first: A sale moves from May to June while the report runs. May was read before it, June after. How do we stop the two from mixing?

Pick one version of the data when we accept the job, and make every try read that one.

> Know first: our tables are files that never change. After a correction, the old files and the old numbered list are still there, beside the new ones. Some table formats, which are rules for how a table's files are kept and listed, work this way. Iceberg is one.

So a list's number names the table as it stood at one moment. That's a **snapshot**. When the API server accepts a job, it looks up the current number of each table the query reads, and saves those numbers in the job's row.

The server reads all those numbers in one transaction. A correction that changes several tables also publishes its new lists in one. So the numbers always fit together.

{{figure: moved-sale}}

In {{fig:moved-sale}}, Nadia's job saved list 7. At 9:06, Worker 7 opens June through list 7, not the newer list 8, and finds 300, just as Worker 2 did.

The row also saves the time of 9:00, so a query that says "today" means the same day in every task.

Now a try can run late, or twice, and find the same rows. That gives the same answer, as long as nothing in the query is random or depends on the order rows arrive in. A random sample may differ on a second try. Even then, only one try's file counts, so Nadia gets one whole answer.

| Option | Verdict |
|---|---|
| Lock the tables while the job runs | Works at a cost: the answer is right, but every load and correction waits for the longest query |
| Copy ten years of data first, and read the copy | Works at a cost: every job pays to copy all it reads. It's what we'd do if the tables kept no versions |
| Save a version number with the job | Our pick |

The cost is that the report is as of 9:00, so the 9:05 correction isn't in it. That's what was asked for, and the status reply says so.

Old files take up room, too. A replaced file must stay while some job may still read it. So a job may live at most {{job_max_h}} from the moment we accept it, waiting included. A replaced file stays for {{version_keep_h}} after it's replaced: the longest job, plus a day to be safe.

A second try is now safe, whenever it runs. But if the query itself is the problem, a second try hits the same problem.

## Step 8: Stop retrying a query that can't work {#give-up}

The Growth team sends a query with one task that hits a bug in the query engine. The worker that runs it crashes. The dispatcher sees the lease end, and gives the task to the next worker, which crashes too. By lunch, the task has been through dozens of workers.

This is a **poison task**: one that fails every time it runs.

> Think first: One task crashes every worker that runs it. How do we tell it from a run of bad luck, and what does the caller see?

Give each task {{max_tries}}, and use one up when we hand it out, not when it fails. A worker that crashes never reports a failure, so a count of reported failures would stay at zero. The tries left sit in the task's row, so they survive every worker.

A machine has many slots, and each slot's worker is a process of its own. So the crash takes down one task, and its neighbours lose no tries.

{{figure: three-tries}}

When a lease ends and no tries are left, the dispatcher marks the job failed, saves the reason, and hands out none of its other tasks. It doesn't skip the bad task and finish the rest: the report would miss some rows, and nothing in it would say so.

The tries left are kept apart from the try number of step 6. When we restart a machine on purpose, it hands its tasks back first, and each gets its try back. The try number still goes up at the next hand-out. If it could go down, June's row might say 1 again, and Worker 2's late report would be accepted.

Two kinds of trouble never end a lease, so each needs its own rule.

- A task that hangs. Its worker is alive and keeps reporting, so the lease goes on forever. So no task may run longer than {{task_max_min}}, twice what the plan aims for. At the limit, the worker kills it. That frees the slot, and the try is used up.
- A query that's wrong. A division by zero will happen again on the same rows. So will running out of the memory a task is allowed. The worker survives these and reports them, so the job fails at once, and says where.

Allowing only one try would be simpler. But one bad machine out of many shouldn't cost Nadia her report.

The cost is that a bad task still crashes a few workers before we stop it. Very rarely, a healthy job fails by bad luck, and the caller can send it again with a new key.

Every job now ends. Even one that never gets a worker fails at {{job_max_h}}, with that as its reason. When a job ends well, there's a file to hand over.

## Step 9: Hand over a result too big to send {#result}

Nadia's report is small, but a result can be {{result_max}}. On an ordinary home connection, that takes {{download_min}} to download. If it all came in the status reply, we'd be back at step 1: one long call through our server, and a dropped connection starts it again.

> Think first: The result can be {{result_max}}, and connections drop. How does the caller get it?

Don't send it through our servers at all. The result is already a finished file in object storage. When Nadia asks about a job that's done, the API server checks that she's in the job's team, and answers with a link.

```text
GET /jobs/j-8841
  200 OK   {"state": "done", "as_of": "09:00",
            "files": ["<storage>/j-8841/1?expires=...&signature=..."]}
```

This is a **signed URL**. The signature proves that our server made the link. It lets whoever holds the link read that one file, for {{link_min}}. The caller downloads straight from storage.

{{figure: broken-download}}

Storage checks the link only when a download starts, so one that's under way goes on after the link runs out. If it breaks partway, the caller goes on from the same place with a new link. That's safe because the file never changes.

A large result is several files, because several tasks write it side by side. The job's row names the list, and the reply has a link for each.

Serving pages of rows from the API servers is good for showing the first few on a screen. But every byte of a large file would pass through our servers.

The cost is that anyone who gets the link can read the file until it runs out, so we keep it short. Results are deleted after {{result_keep_days}}. The job stays "done", and its status then says that the result has expired.

Sometimes, though, the caller wants a job to stop before it ends.

## Step 10: Stop a job that nobody wants {#stop}

On another morning, four minutes into a report, Nadia sees that she left out the online shop. The answer is already useless, and {{months}} of sales are still being added up. She asks us to stop.

> Think first: Nadia cancels just as her job finishes. What should she see, and how do the running tasks find out?

A cancel is one more update to the job's row. It sets the state to "cancelled", but only if the job hasn't ended. From then on, the dispatcher hands out none of its tasks. A worker that's already running one hears "stop" in the reply to its next report, within {{heartbeat_s}}, and kills the task.

The awkward moment is when the job finishes just as she cancels.

{{figure: same-moment}}

Both are updates to the same row, and each works only on a job that hasn't ended. The database takes them one after the other, so the first wins. The other changes nothing, and is told how the job ended. Had the cancel come first in {{fig:same-moment}}, the finish would have been refused, and she'd see "cancelled".

Done, failed and cancelled are **terminal states**: once a job is in one, it never leaves. So what we've told Nadia can't change later. A job that's still queued can fail too, if it reaches {{job_max_h}}.

{{figure: job-states}}

We could also send "stop" to every worker, which is quicker. But a worker that misses the message runs on, so the row must still decide.

The cost is that workers go on for a little after a cancel. And cancelled work is thrown away: her corrected report is a new job, and starts from nothing.

One job now works from the click to the file. But so far, Nadia has had the workers almost to herself.

## Step 11: Share the slots between teams {#teams}

The next Monday, at 8:55, the Growth team sends {{backlog_queries}}, each as big as Nadia's. That's {{line_wait_h}} of work for all {{slots}} together. She submits at 9:00, last in the line, and misses her 11:00 meeting.

> Think first: Growth sends {{backlog_queries}} just before Nadia sends one. Who should get the next free slot?

Keep a line for each team, instead of one line for all. When a slot frees up, the dispatcher gives it to the team that has tasks waiting and is using the fewest slots. This is **fair-share scheduling**. {{fig:next-slot}} has four slots, all running Growth's tasks, when Finance arrives with three.

{{figure: next-slot}}

1. One of Growth's tasks ends. That leaves Growth 3 and Finance none, so Finance gets the slot.
2. Another of Growth's ends. That leaves Growth 2 and Finance 1, so Finance gets it. They're level now.
3. A third of Growth's ends. That leaves Growth 1 and Finance 2, so Growth gets it, though Finance still has a task waiting.

A team that's alone can use every slot. When a second team arrives, it gets each slot that frees until the two are level. If a team should have more, give it a weight: with a weight of 2, that team's slots count half, so it ends up with twice as many as the others.

Nothing that's running has to be stopped, because tasks are short. Nadia waits for one task to end, not for {{backlog_queries}}. That's {{task_max_min}} at the very worst, because no task may run longer. {{fig:monday}} shows her second Monday both ways.

{{figure: monday}}

Growth's first tasks all started at 8:55, so they all end at about 9:05. Her months take the slots they leave, and her report is done long before the meeting.

| Option | Verdict |
|---|---|
| Give every team its own fixed slots | Breaks: a sleeping team's slots sit idle, and we agreed they go to whoever has work |
| Limit how many jobs a team runs at once | Breaks: one job can be five tasks or five thousand |
| Let callers mark a job as urgent | Breaks: soon every job is urgent, and the one line is back |
| Give each free slot to the team using the fewest | Our pick |

The cost is that Growth's queries take a little longer while Finance is busy. And a team that arrives at a full system waits for a task to end. That's usually seconds. It's minutes if they all started together, as Growth's did.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. In the first, a query becomes a running task.

{{figure: flow-submit}}

If the server crashes after line 3, the job is safe, and Nadia's script gets the same id by sending the same key.

In the second, the months become her file.

{{figure: flow-finish}}

Lines 3 and 6 are the two updates that decide. Before each, there's a file that nobody counts. After it, the row names that file, and no other try can change it.

Here's what is stored, and where.

{{figure: stores}}

Everything the service must remember is in the rows. Any machine can restart, and the work carries on from what they say.

## In the interview {#interview}

Spend your time on what happens when something is done twice: a submit, a task, a finish. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how long, how big, which data, what fair means |
| 10 | Steps 1 to 3: a job id, a saved row, a resend |
| 15 | Steps 4 to 7: short tasks, a quiet worker, two files, one version |
| 7 | Steps 8 to 10: giving up, the result, a cancel |
| 8 | Step 11: sharing between teams, then questions |

Don't claim that each task runs exactly once. Say that a task may run more than once and its result counts once, and show the update that makes it so.

Expect a push on one of these. Each is answered under Go deeper.

- What about a query that doesn't split by month?
- One task is much slower than the others. What do you do?
- The database goes away for five minutes. What happens to running tasks?

What each level should show:

{{levels}}

## Recap {#recap}

1. Steps 1 to 3 make the promise. The job is saved in two places before she hears "accepted", and a resend finds it.
2. Steps 4 to 7 keep the answer right. Tasks are short and lent for a time. The rows name one file for each, and every try reads one version.
3. Steps 8 to 10 end every job cleanly: with a reason, with a link, or with the first of two updates.
4. Step 11 keeps the promise when another team floods the service.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### How often to ask {#ask-again}

Each status reply says when to ask next: in a few seconds for a job that's nearly done, in minutes for one that's still in line.

**Long polling** makes asking cheaper. The server holds a status call for up to half a minute, and answers early if the state changes. That stays well inside the {{idle_timeout_s}} that the load balancer allows.

A **webhook** turns it around: we call an address the caller gave us when the job ends. That call can be lost, or come twice. So it's only a hint to go and look. The job's row stays the truth, and a caller who never hears from us can still ask.

### Queries that don't split by month {#other-shapes}

Say we want the number of different customers in ten years. Each month can count its own, but the counts can't be added. Ana bought in May and in June, and she'd count twice.

So such a query gets a second stage. Each first-stage task sorts its rows by customer, into one file for each second-stage task. All of Ana's rows then meet in the same task, which counts her once. Moving rows around by a key like this is a **shuffle**. A join of two large tables works the same way.

{{figure: pair-up}}

Each task of either stage has its own row, its own tries, and one file that counts.

Two tries should also match to the last digit. Binary fractions round a little at each step, so adding them in another order can change the last digits. Add money as whole cents, and the order doesn't matter.

### One task much slower than the rest {#slow-task}

The last task waits for every month. If March runs on a slow machine, the whole report waits for March.

Workers can say in each report how far they've got. When most of a job's tasks are done and one is far behind, the dispatcher starts a second copy of it on another machine. This is **speculative execution**.

{{figure: second-copy}}

The copy gets the same try number, but saves to a file name of its own. While both run, a report from either one keeps the lease.

Whichever reports done first turns the row from "running" to "done", and the row names its file. That's the same update as in step 6. The other finds a task that's already done, changes nothing, and is told to stop.

A second copy can't help when the month itself is big. If March runs out its {{task_max_min}} and was still making progress, the dispatcher asks the plan to cut March in two, and hands out the halves instead.

### When the database or the dispatcher stops {#outage}

Every promise rests on the jobs database. If its machine dies, the copy in the other zone takes over within a minute or so. It has every job we accepted, because we waited for it each time.

But with only two copies, losing one stops every write: new jobs, reports and cancels. Each write waits for both. That stays true after the takeover, until a new second copy is ready. A third copy in a third zone fixes it: a write is then safe once any two have it.

While the database is away, no report can be saved. When it comes back, every lease looks ended. A dispatcher that trusted them would hand out everything in the {{slots}} a second time.

{{figure: all-at-once}}

So after a gap, the dispatcher first gives every running task a fresh lease, and only then looks for ended ones. Workers whose reports fail carry on, and try again. Files they finish meanwhile are saved, and reported later.

The dispatcher has a second machine standing by. Everything it knows is in the rows, so the second reads them and goes on. No reports were saved during the switch, so it too starts by giving every running task a fresh lease.

If the first was only slow, both may hand out the same task. That update works only on the try number it read, so only one succeeds.

### Finer shares {#finer-shares}

Inside one team, one colleague's huge job can hold up everyone else's small ones. So let a team's jobs take turns: the next slot goes to its job that is using the fewest.

Tasks also differ in size. If one needs four times the memory, count it as four slots.

If a team can't wait at all, the dispatcher can stop some of the newest tasks of the team furthest over its share. That's **preemption**. It throws away up to {{task_max_min}} of work for each one, so save it for a team that has been promised it. A task stopped this way gets its try back.

### When to refuse a job {#say-no}

Don't make a promise that can't be kept. Each team gets a limit on waiting work, counted in tasks. Past it, a submit gets a clear "try again later", and nothing is saved. Without a limit, a script stuck in a loop fills the table for everyone.

The plan also says roughly how much a query will read. If it can't finish within a day, refuse it and show the estimate. A caller who forgot a date filter would rather hear that now than tomorrow.

A job that reaches {{job_max_h}} fails, and the reason says whether it was waiting or running. The first needs a larger share, the second a smaller query.

### What breaks first as it grows {#growth}

First, the writes to the one database. Jobs are few. Reports are more: one from every busy slot every {{heartbeat_s}} is about {{report_writes}}. That's far under {{db_writes}}, so ten times the slots would still fit.

If reports ever get heavy, let each machine send one for all its tasks. After that, split the rows by team.

Second, the slots. A morning rush fills them all, and with three zones, a third of them can go at once.

We don't need enough slots to avoid a line. We need enough that the morning's line is gone by the time callers want their results, even with a zone missing. More slots don't replace sharing: one team can fill any number of them.

Watch how long each team's oldest task has waited, how many tasks need a second try, and how old the oldest job is. The first says whether sharing works. The others show sick machines and bad queries.
