## The question {#question}

A company owns a large pool of machines, and many teams share it. Each team sends jobs, and each job needs a piece of the pool for a while. Design the system that decides who gets what, takes it back, and tells managers how it was used.

{{figure: question}}

We'll follow one job. Lena is on the Speech team, and every day she retrains Echo, its voice model. Echo needs 4 GPUs and 200 GB of memory, all on one machine, for about two hours. GPUs, the chips that do the heavy sums of training, are the scarce part of the pool.

Speech shares a small pool with two other teams, Search and Maps. It has three machines, A, B and C, with 4 GPUs and 400 GB each. Management has promised Search 6 of the 12 GPUs, Speech 4 and Maps 2.

{{fig:two-ways}} splits those GPUs so that each team has machines of its own. Search has jobs waiting, and 6 GPUs do nothing.

{{figure: two-ways@separate}}

Now open the pool to everyone, first come, first served. Search takes all 12, and Echo waits.

{{figure: two-ways@open}}

Can we split them so that no GPU stands idle while jobs wait, and Lena still gets her 4? Steps 4 to 7 build the answer.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a job ask for? | GPUs, processor cores and memory, all on one machine, and the longest it may run. |
| What is each team promised? | A share of the pool. The shares never add up to more than we have. |
| May a team use more than its share? | Yes, when the hardware would stand idle. But the owner must get it back within {{promise_min}} of asking. |
| Can we stop a running job? | Some save their progress and can carry on later. Others can't, and their owners say so. |
| What do managers want to see? | What each team held, how much of it was really used, and how long its jobs waited. An hour behind is fine. |

So the system must:

- find a machine for each job, or keep the job waiting until there is one;
- never give the same hardware to two jobs;
- take the hardware back when a job ends, crashes or loses its machine;
- keep each team's promised share, and starve no team, and no job that fits its team's share;
- report what each team used.

It must do two more things well. Lent hardware goes back within {{promise_min}}, when stopping borrowers' jobs frees the room on one machine. And running jobs carry on when our own servers fail.

We're not building one job spread over many machines, buying more machines, or moving a job's data to its machine.

## The numbers that matter {#numbers}

The real pool has {{machines}}. At a busy hour, about {{waiting_jobs}} wait. Step 10 asks how one server can look over all of that every second.

Most jobs are short, so they start and end all the time. At the peak that's {{starts_peak}}, which decides whether one database can keep the record.

Until then, three machines are enough to see every rule.

{{all-numbers}}

## Step 1: Find a machine for one job {#one-list}

Lena asks for 4 GPUs and 200 GB. Something must find a machine that has both.

> Think first: Echo needs 4 GPUs and 200 GB. What must we write down to find it a machine?

Start with one server and one database. The server is the **scheduler**, the program that decides which job runs on which machine, and when. The database has a row for each job, and a row for each machine with what it has free.

Lena sends a request like this one.

```json
{
  "id": "echo-monday",
  "team": "speech",
  "gpus": 4,
  "memory_gb": 200,
  "max_hours": 3
}
```

The scheduler takes the oldest waiting job, and gives it the first machine where everything fits. {{fig:fit}} shows Echo's turn. Machine A has the GPUs but not the memory, and B has the memory but not the GPUs. Echo needs both in one place, so it goes to C.

{{figure: fit@choice}}

Then the scheduler lowers C's free amounts. It also saves a hold, a record of which job has what on which machine. Each machine runs an agent, a small program that asks the scheduler what to run. C's agent starts Echo with only its own GPUs and memory in reach.

If nothing fits, the job waits. And if Lena's request times out, she sends it again with the same id, so it still makes one job.

This works while one scheduler makes one decision at a time.

## Step 2: Never give the same GPUs twice {#never-twice}

Two schedulers can hand out the same GPUs. We're updating the scheduler, so for a few seconds the old copy and the new one both run.

> Think first: Two schedulers both read "4 GPUs free on Machine C" and both hand them out. How do we make that impossible?

In {{fig:race}}, both read that Machine C has 4 GPUs free. The old one gives them to Echo. The new one gives 3 to Index, a job from Search. Now 7 GPUs are promised on a machine with 4.

{{figure: race}}

| Option | Verdict |
|---|---|
| Read the free count, then write the new one | Breaks: another scheduler can write between the read and the write |
| Make sure only one scheduler ever runs | Works at a cost: a copy can freeze, be replaced, and then wake up and carry on, so for a while two run |
| Take the GPUs only if they are still free, in one update | Our pick |

The fix is to make the check and the change one step. That's a **conditional update**: a change the database makes only if something is still true.

The database runs updates to one row one after another. So the second finds 0 GPUs free, and changes nothing. Its scheduler looks for another machine.

{{figure: guarded}}

There's a second trap. The two schedulers could start Echo itself twice, on C and on A. Both machines have room, so both updates would succeed. So the update to the machine travels with one to the job, which marks Echo as running only if it's still waiting.

```sql
BEGIN;
UPDATE jobs SET state = 'running'
 WHERE id = 'echo-monday' AND state = 'waiting';
UPDATE machines SET gpus_free = gpus_free - 4, memory_free = memory_free - 200
 WHERE id = 'C' AND gpus_free >= 4 AND memory_free >= 200;
INSERT INTO holds (job, machine, gpus, memory_gb, started)
 VALUES ('echo-monday', 'C', 4, 200, now());
COMMIT;  -- or ROLLBACK, if either update changed no row
```

This is a transaction: a group of changes that are saved together or not at all. The agent is told only after it is saved.

Giving GPUs back needs the same guard. Echo ends, and the agent says so, gets no answer and says it again. If each message added 4 GPUs to C's free count, a machine with 4 would show 8. So a hold is closed only if it's still open, and only closing it frees anything.

A scheduler that loses the race must choose again, which is rare. But all of this relies on an agent telling us that a job has ended.

## Step 3: Take the hardware back from a dead machine {#take-back}

Machine C loses its power at 10:00, with Echo on it. No agent is left to say that Echo ended. The database says Echo is running, and will say so for ever.

> Think first: Machine C goes silent with Echo on it. What can the scheduler safely do, and when?

Give each job a **lease** on its hardware: a hold that runs out unless it is renewed. The agent renews it by checking in, every {{beat_s}}. After {{lost_after_min}} of silence, the scheduler calls the machine lost. One transaction marks its row as lost, closes its holds, and puts Echo back in line as attempt 2.

But silence doesn't mean the GPUs are free. The network may have failed and not the machine, and then Echo is still running there. So C's row may show 4 GPUs free, but nobody can take them.

The update from step 2 gets one more check, `AND NOT lost`. The mark is cleared only when the agent is back and has stopped every old attempt.

{{figure: silence@rules}}

In {{fig:silence}}, attempt 2 starts on another machine at 10:03. C comes back at 10:20, with attempt 1 still running. The answer to its check-in lists what should run there: nothing. The agent stops attempt 1, and only now are C's GPUs free.

For a while, two copies of Echo ran. That's safe only if they can't spoil each other's work. Jobs save their progress in shared storage, which every machine can reach, and attempt 2 starts from the last save there. Each attempt saves under its own number, so a late save from attempt 1 lands beside those of attempt 2 and replaces nothing.

A job that can't save starts again from the beginning, and writes its results under its attempt number too. A job that changes anything outside that storage must expect to run twice.

The agent's messages carry the attempt number as well. So a late "ended" from attempt 1 can't close the hold of attempt 2.

| Option | Verdict |
|---|---|
| Restart its jobs at the first missed check-in | Breaks: one lost message, and healthy jobs start again elsewhere |
| Agents that hear nothing stop their own jobs | Works at a cost: no job runs twice, but when our own scheduler is down for minutes, every job in the pool stops |
| Restart the jobs after {{lost_after_min}}, and hold the GPUs until the agent is back | Our pick |

The cost is time. Jobs on a dead machine wait {{lost_after_min}}, and lose the work since their last save. A shorter wait would restart more healthy jobs.

A job can also hang while its machine is fine. The agent ends it at the time limit it came with. So hardware is safe on its way out and back. But who gets it next is still whoever asked first.

## Step 4: Give each team a share of its own {#guarantee}

Whoever sends the most jobs first gets everything. On Monday at 8:55, Search sends 40 jobs, each with 1 GPU for six hours. Twelve start, and fill the pool. Lena sends Echo at 9:00, and it stands behind 28 more.

{{figure: crowd@first-come}}

> Think first: Search sent 40 jobs five minutes before Lena sent one. How do we keep room for Lena?

| Option | Verdict |
|---|---|
| Limit how many jobs a team may run | Breaks: Echo is one job with 4 GPUs, and most of Search's have 1 |
| Give each team its own machines | Works at a cost: Search's 6 GPUs are a machine and a half, and moving a share means moving machines |
| A quota for each team, on any machine | Our pick |

A **quota** is the share of the pool a team is promised. For now, it's also the most a team may hold: 6 GPUs for Search, 4 for Speech, 2 for Maps. We count only GPUs until step 8.

The one list becomes a queue for each team. A team orders its own queue: by a priority it sets, then oldest first. A team at its quota waits in its own queue, and holds nobody else up.

{{figure: crowd@quotas}}

Now Search stops at 6, and Echo starts at once. Two schedulers may still run at once, as in step 2, and mustn't both let Search through at 5 of 6. So the transaction that takes the GPUs also raises the team's count, only if it stays within the quota. Closing a hold lowers it again.

The quotas can't add up to more than the pool. Our small pool promises all 12 GPUs. With one machine down it has 8, and can't keep every promise. A real pool promises less than it has.

At 11:00 Echo ends, and Speech has nothing else to run. Its 4 GPUs stand idle, and Search still waits.

## Step 5: Lend the GPUs a team isn't using {#lend-idle}

Strict quotas waste hardware. One night, Speech and Maps have nothing to run. Search holds its 6 GPUs with more jobs waiting, and the other 6 do nothing until morning.

> Think first: Speech and Maps are idle tonight, and Search has jobs waiting. May Search use their GPUs?

| Option | Verdict |
|---|---|
| Keep the quotas strict | Works at a cost: every promise is kept, and half the pool is idle all night |
| Promise more than the pool has, and hope teams aren't busy together | Breaks: on the day they are, someone's promise fails, and no rule says whose |
| Lend what is idle, to jobs that may be stopped | Our pick |

So change what a quota means. It becomes the least a team can count on, not the most it may hold. A job that fits inside its team's quota always goes first.

When none of those can start, a team may go above its quota. That's **borrowing**: using hardware its owner has no use for right now.

A loan must be easy to end. So each job says whether it may be stopped. One that saves its progress may be. The others are fixed: once started, they run to their end.

A team's fixed jobs must fit inside its own quota. That is what the transaction now checks: the GPUs its fixed jobs hold, not all the GPUs it holds. So only jobs that may be stopped can run on borrowed GPUs.

Some jobs ask for more than their team's whole quota. A fixed one could never start, so we refuse it when it's sent. One that may be stopped is let in, with no promise: it runs only when enough stands idle, and its owner is told so.

{{figure: loan@lent}}

{{fig:loan}} shows that night. Search runs six fixed jobs on its own share, and six that may be stopped on the rest.

A team with only fixed jobs can never borrow, since none of them could be stopped for the owner. That's the price of a loan we can always end. In the morning, Lena wants her 4 GPUs, and all 12 are busy with Search's jobs.

## Step 6: Give them back when the owner returns {#give-back}

At 9:00 Lena sends Echo. Speech holds none of its 4 GPUs, and none are free. We promised that lent hardware goes back within {{promise_min}}.

> Think first: Search borrowed all of Speech's GPUs overnight. Lena is back. What happens to Search's jobs?

| Option | Verdict |
|---|---|
| Wait for the borrowed jobs to end | Breaks: they run for six hours, and we promised minutes |
| End them at once | Works at a cost: Echo starts sooner, and Search loses all work since its last saves |
| Tell them to save, then stop them | Our pick |

Stopping a running job to make room for one with a better claim is **preemption**. We stop a team's jobs only while it's above its quota, and never a fixed job. If the last one stopped is large, the team can end a little below its quota. We allow that, because the owner's promise comes first.

Echo needs its 4 GPUs on one machine. So the scheduler looks for a machine where stopping borrowers frees enough. Machine C runs four of them, so it keeps C for Echo and tells the four to save and stop. If several machines would do, it picks the one where the least work is lost.

{{figure: loan@returned}}

The four jobs go back to the front of Search's queue, to carry on from their saves.

{{fig:handback}} adds up the longest each part can take. The scheduler decides within {{round_s}}, and C's agent hears at its next check-in, at most {{beat_s}} later. The jobs then get {{save_min}} to save.

The machine takes {{clean_s}} to clean up, and its agent reports that at once. Echo then needs another decision and another check-in, up to {{again_s}} more. In all, that's {{handback}}, well inside the promise.

{{figure: handback}}

A job that hasn't saved after {{save_min}} is ended, and loses the work since its last save.

The promise has a limit, which we said at the start. It holds only when stopping borrowers can free the room on one machine. Step 9 takes the day when it can't.

So far only Search was asking. Usually, several teams want the same spare GPUs.

## Step 7: Pick the team first, then its job {#team-first}

A label can win every spare GPU. In the evening Speech is idle, so its 4 GPUs can be lent. Search holds its 6 and Maps its 2, and both want more.

Search has marked all its waiting jobs urgent. If urgent jobs go first, Search gets all 4. Tomorrow every team marks every job urgent.

> Think first: Four GPUs can be lent. Search and Maps both want them, and all of Search's jobs are marked urgent. Who gets each one?

| Option | Verdict |
|---|---|
| Whoever has waited longest | Breaks: the team that sends the most jobs gets the most GPUs |
| One order of priority for the whole company | Breaks: it costs nothing to call a job urgent, so soon every job is |
| The team lowest for its quota, then its own first job | Our pick |

Jobs that fit inside their team's quota still go first. After that, ask two questions, in this order.

1. Whose turn is it? The team that holds the least for its quota: GPUs held, divided by GPUs promised.
2. Which of its jobs? The one that team put first.

So a priority orders a team's own queue, and can't push past another team's. This is **weighted fair sharing**: a team with a larger quota gets more turns, in proportion. If the job whose turn it is fits nowhere, the turn passes to the next team.

{{figure: turns}}

{{fig:turns}} gives out the four GPUs. Search holds 6 of 6 and Maps 2 of 2, so both are at 1. Search's job has waited longer, so it gets the first: 7 of 6, about 1.17.

Now Maps is lower, and gets the second: 3 of 2, or 1.5. Search is lower again, so it gets the third and the fourth: 9 of 6, also 1.5. They end at 9 and 3. That's three to one, as in their quotas.

The rule only gives out what is free. We don't stop one borrower to even things out with another. So a team that borrowed while it was alone keeps those GPUs until its jobs end or an owner returns.

We still count only GPUs, and some jobs need none.

## Step 8: Compare teams that need different things {#many-resources}

A team can fill the pool and look as if it holds nothing. One night Maps sends jobs that need 100 GB of memory each, and no GPU. We count GPUs, so Maps always holds 0 of 2.

As soon as Search holds one GPU, every turn goes to Maps. It fills 1,100 of the 1,200 GB. Search gets 2 jobs in, and 10 GPUs stand idle.

{{figure: shares@gpus-only}}

> Think first: Maps's jobs use lots of memory and no GPUs. By our count it holds nothing. What goes wrong, and what should we count?

Give each team a quota for each resource, in the same proportion: 6 GPUs and 600 GB for Search, 4 and 400 for Speech, 2 and 200 for Maps. Then for each team, divide what it holds by what it's promised, one resource at a time. Keep the largest. That is the team's **dominant share**.

The rule for turns stays the same, and now uses this number. Work it through with one job each:

- A Search job needs 1 GPU and 50 GB. That's 1 of 6 GPUs, about 0.17, and 50 of 600 GB, about 0.08. The larger is 0.17.
- A Maps job needs 100 of 200 GB. That's 0.5.

So Search gets about three jobs for each one of Maps's. At 12 Search jobs and 4 Maps jobs, both teams are at 2. Every GPU is in use, so Search can start no more. The 200 GB left over take 2 more Maps jobs.

{{figure: shares@larger}}

Two older rules need the same care. A job is inside its team's quota only if it is inside for every resource it asks for. And we stop a team's job only while the team is above its quota in something that job uses.

Why not add GPUs and gigabytes together? Then 100 GB would count as much as 100 GPUs, and whoever picks the units picks the winner. Processor cores are one more resource, counted the same way.

The cost is that a team can't check its place with one simple number. So we show it which resource set its place.

The turns are fair now. But when Echo's turn comes, it still needs its GPUs on one machine.

## Step 9: Keep a machine for the job that never fits {#big-job}

A large job can stand first in line and never start. At 10:00 on Thursday, Speech holds nothing, so it's Echo's turn. Four GPUs are free, but on three different machines, as {{fig:scattered}} shows. Echo doesn't fit, so the turn passes.

{{figure: scattered}}

Each time a GPU comes free, a job with 1 GPU takes it. Echo is always first, and never starts.

> Think first: Four GPUs are free, on three machines. Echo is first in line and never fits. How do we make sure it starts?

There are no borrowers to stop. Search holds its 6 and Maps its 2, all inside their quotas.

| Option | Verdict |
|---|---|
| Start nothing anywhere until Echo fits | Works at a cost: Echo may start a little sooner, but free GPUs on all three machines stand idle until it does |
| Stop other teams' jobs for it | Breaks: they are inside their own quotas, and we promised them that |
| Reserve the machine that empties first | Our pick |

A **reservation** is a machine kept for one job until enough of it is free. A job inside its team's quota gets one after it has stood first for {{reserve_after_min}} and still fits nowhere. The scheduler picks the machine that will have room soonest, by its jobs' time limits. Here that's C, whose last job must end by 11:00.

{{figure: reserved}}

Nothing new starts on C unless its own limit ends before 11:00. So a job of 30 minutes can use C's free GPU at 10:00, and a job of two hours can't. As C's jobs end, Search and Maps start their next ones on A and B. By 11:00 all of C is free, and Echo starts.

A few of C's GPUs stand idle until then. So each team gets only one reservation at a time.

Echo's wait depends on how long other jobs may run, so that needs a cap. No job runs for more than {{run_max_h}} at a stretch. One that may be stopped saves, stops, and lines up again. A fixed job that asks for more is refused when it's sent.

That caps the wait for a kept machine. It starts over only if the machine dies, or a new scheduler has to choose again.

All the rules are in place, on 3 machines. The real pool has {{machines}}.

## Step 10: Plan in memory, save in the database {#plan-in-memory}

At full size, asking the database about each job is too slow. {{waiting_jobs}} wait, but in only about {{shapes}}. A size is the GPUs, cores and memory a job asks for. Two jobs of one size fit the same machines, so we try each size once.

With one query for each size, the database reads all {{machines}} every time. That's {{size_checks}}, or about {{read_s}}. We want a new plan every second.

> Think first: {{waiting_jobs}} wait, and there are {{machines}}. How does the scheduler look over all of it every second?

An index, a sorted list the database keeps for quick lookups, would find one gap fast. But whose turn it is, whom to stop and which machine to keep all need the whole picture.

So read everything once, and plan in memory. The machines, the jobs that wait and the jobs that run are {{copy_rows}}, about {{load_ms}} of reading. The same checks in memory take {{plan_ms}}. {{fig:one-pass}} compares the two.

{{figure: one-pass}}

Reading it all again every round would work. But few rows change in a second, so the scheduler keeps its copy and brings it up to date each round. That's a trade: less to read, and a copy that can miss a change.

Either way, it can be a second old. So the plan is only a proposal, and the database has the last word, with the transaction from step 2.

In {{fig:propose}}, a job called Atlas is planned for Machine B, which has no room any more. Its start is refused and planned again.

{{figure: propose}}

| Option | Verdict |
|---|---|
| Many schedulers, each with some of the jobs | Works at a cost: GPUs are still safe, but no scheduler sees every team, so turns are only roughly fair |
| Many schedulers, each with some of the machines | Works at a cost: a team's quota must be split too, and one part can be full while another is idle |
| One scheduler that plans in memory, and a second that waits | Our pick |

One database can keep up. At the peak it saves {{starts_peak}}, and as many ends, and it can take about {{db_saves}}. But every start and end also changes its team's count, and changes to one row wait for each other. So a round's starts and ends for one team are saved together, without any that are refused.

Check-ins stay out of the database. The scheduler keeps the last one from each machine in memory, and saves only what must last, such as a lost machine.

One scheduler can die. So a **standby**, a second scheduler that waits, takes over after {{takeover_s}} of silence. It reads the database and carries on. The database has a second copy too, which gets every save before the save counts.

Until the standby is ready, nothing new starts, and running jobs don't notice. The standby can't know when each machine last checked in. So it gives every machine a full {{lost_after_min}} before it calls any of them lost.

It also chooses again which machines to keep. How long each job has stood first is saved with the job, so Echo's {{reserve_after_min}} don't start over.

The pool runs itself now, but managers can't see any of it.

## Step 11: Show managers what each team used {#usage}

Managers set the quotas for the next quarter, and so far they can only guess. They want each team's use, hour by hour, and an answer when a team says it never gets its share.

> Think first: A manager asks how much of the pool Speech used last month. Where does that number come from?

We already have the record. Every hold has a start and an end, saved in the transaction that took or freed the hardware. So a report made from the holds can't disagree with what was held.

The unit is the **GPU-hour**: one GPU held for one hour. On Friday Echo holds 4 GPUs from 9:30 to 11:30. That's 8 GPU-hours, and {{fig:echo-hours}} cuts them at each hour.

{{figure: echo-hours}}

| Option | Verdict |
|---|---|
| Ask every machine once a minute who is on it | Works at a cost: short jobs are missed or counted too long |
| Add up the start and end records for each report | Works at a cost: {{rows_month}} in a month, read again each time someone opens the page |
| Add them up once an hour, and keep the answer | Our pick |

A usage job runs {{report_wait_min}} after each hour, and saves one row for each team. A hold that is still open counts up to the end of the hour. Reports read only those rows.

Memory is added up the same way, in GB-hours: one gigabyte held for one hour. Counting GPUs alone would show nothing for the Maps jobs from step 8.

{{figure: report}}

In {{fig:report}}, Search held 8 GPU-hours and was promised 6, so it borrowed 2. The row keeps the quota as it was that hour, so a later change can't rewrite the past.

The report also says how long jobs waited: from the time a job was sent, saved in its row, to its start. And it says how busy the GPUs really were.

Each agent keeps a running total of busy time for each job, and sends it when it checks in. The scheduler saves the total on the hold when it closes, and at each hour's end while it's open. A team that holds GPUs and doesn't use them shows up here.

A lost machine's holds end at its last check-in. Say one went silent at 10:59. We know it's lost only at 11:02, after {{lost_after_min}}. So the usage job waits {{report_wait_min}} before it adds up the hour.

If our scheduler was down, some ends arrive late. Each carries the agent's own time, so the usage job adds up those hours again. Only a machine that died meanwhile stays a little off: its holds end when the new scheduler took over, which counts too much.

The cost is that the report is up to about an hour behind, which is what we agreed.

## The final design {#final}

The whole system:

{{figure: map}}

Two flows run through it. The first takes Echo from Lena's request until it runs.

{{figure: flow-start}}

If the fourth step finds that C has no room any more, nothing is saved. Echo keeps its place, and the next round plans it again.

The second starts when Echo ends.

{{figure: flow-end}}

{{fig:stores}} shows what each part keeps, and what a new scheduler has to work out again.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a job asks for, what a team is promised, which jobs may be stopped |
| 10 | Steps 1 to 3: one list, one safe update, and a machine that goes silent |
| 13 | Steps 4 to 6: quotas, lending, and giving back |
| 10 | Steps 7 to 9: whose turn it is, several resources, and the large job |
| 7 | Steps 10 and 11: the plan in memory, and usage |

Use a tiny pool, as we did, so you can check each rule out loud. Bring in the real sizes only at step 10.

Expect a push on one of these. Each is answered under Go deeper.

- The scheduler freezes, is replaced, and wakes up. What can it still do?
- A power cut takes a whole room of machines. What does your scheduler do next?
- A team borrowed all week. Should it still get an equal turn?
- A borrower has been stopped five times. Does it ever finish?
- The whole company has an emergency. How does that job get in?
- The pool grows ten times larger. What breaks first?

What each level should show:

{{levels}}

## Recap {#recap}

1. The database takes hardware only if it's still free, and only for a job that's still waiting.
2. A silent machine loses its jobs, but its hardware goes to nobody until it's back.
3. A quota is what a team can count on. Idle hardware is lent to jobs that may be stopped.
4. When an owner returns, borrowers save, stop and make room.
5. The team lowest for its quota goes next, by whichever resource it uses most.
6. A large job that never fits gets one machine kept for it.
7. The scheduler plans in memory, and the database has the last word.
8. The same records that keep the hardware safe tell managers how it was used.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When the scheduler or the database dies {#own-failures}

A scheduler can freeze, be replaced, and then wake up and carry on. It can't give a GPU twice, because of step 2. But it could still call machines lost that are fine, or stop the wrong jobs.

So each scheduler gets a number when it takes over, one higher than the last. It sends that number with every save, and the database refuses any save with an older one. A number used this way is a **fencing token**. Agents check it too, so they take no orders from the old one.

{{figure: takeover}}

The database needs a copy that is never behind. If the copy missed the last second of starts, it would show those GPUs as free, and we'd give them out again. So a save counts only once both copies have it. That makes each save a little slower.

While either one switches over, no job starts and no end is saved. Agents keep their news and send it again until someone answers. Jobs carry on, and Lena sees Echo waiting a little longer.

### When a whole room goes silent {#many-leases}

A power cut takes hundreds of machines at once. Calling them all lost puts thousands of jobs back in line. Those jobs then compete for hardware that isn't there, and borrowers are stopped to make room for them.

It may also be a network fault, with every one of those jobs still running. Then the whole room restarts for nothing.

So put a limit on it. Before it calls a machine lost, the scheduler counts how many are silent. Above {{mass_lost}}, it calls none of them lost and calls a person. Those jobs wait longer, which is better than restarting thousands of healthy ones.

### Fair now, or fair over the week {#over-time}

Our rule looks only at what a team holds now. A team that borrowed all week gets the same turn on Friday as one that never borrowed.

Many schedulers count past use as well. They add up each team's recent hours, and let old ones fade, say by half each week. Then a team that used a lot lately waits longer for spare hardware.

Use this only for borrowing, since a quota is a promise.

### A job that never gets to finish {#waiting-too-long}

Three kinds of job can go round for ever.

A job with a low priority can sit behind its own team's urgent ones. So its place rises slowly as it waits, until it's first. A large job can also wait for its team's small ones, which keep the quota full. After {{reserve_after_min}} at the front, its team starts nothing else inside the quota until it fits.

A borrower can be stopped again and again. It keeps its saves, so it does move forward. After a few stops, it goes to the end of the list of jobs to stop.

And a job can bring down each machine it lands on. After {{max_tries}}, it's set aside and its owner is told. Otherwise one bad job could walk through the pool.

### An urgent job for the whole company {#emergency}

The company's main product is down, and the fix needs 20 GPUs now. An urgent label won't do, as step 7 showed.

Give emergencies a small quota of their own. It's lent out and given back like any other. Only a few people may send jobs to it, and the usage report shows each time they did.

The cost is that the other teams are promised a little less.

### Which machine to choose {#which-machine}

Step 1 took the first machine that fits. {{fig:packing}} shows why the choice matters. Spread six small jobs over three machines, and no machine has room for Echo. Fill one machine after another, and C stays whole.

{{figure: packing@filled}}

Filling machines so that some stay empty is called **bin packing**. So pick the machine that will have the least left over. Send jobs that need only memory to machines without GPUs, where there are any.

The cost shows when a full machine dies: more jobs restart at once. A service that runs several copies should ask for them on different machines.

### Who sets the quotas {#setting-quotas}

Managers do, from the usage report, and a few rules keep them safe.

- Promise less than the pool has. Some machines are always broken, and a promise has to survive that.
- Give every team at least a small quota. The rule for turns divides by it, so it can't be zero.
- When a quota is lowered while its GPUs are in use, nothing stops at once. The team becomes a borrower. Its fixed jobs run to their end, and it can't start more of them until it fits.
- Keep a separate quota for each kind of GPU. A team that needs the newest kind isn't helped by a promise of old ones.

### When one scheduler isn't enough {#larger-pool}

With ten times the machines, the checks in memory take ten times as long. That's still inside a round, if the copy is kept and not read again each time. The saves grow too, to about what one database takes, so the database is the first to run out. A busy team's count, a single row, can fill up even sooner.

Then split the pool into several, each with its own scheduler and database. A small service in front picks a pool for each job, where its team has quota and there's room.

Each pool is fair only within itself. A team can wait in one while GPUs stand idle in another. So keep the pools large and few, and move waiting jobs between them when one falls behind.
