## The question {#question}

Programmers send code for coding problems. We run each program on tests they can't see, then say whether it's right and how long it took. During a contest, thousands of people do this at once. Design the service that judges them.

{{figure: question}}

We'll follow one submission. Mira is in a contest that starts at 10:00. At 10:12:50 she sends a program for problem B.

It's correct, and on the biggest hidden test it runs for 1.8 seconds against a limit of {{time_limit}}. That's close, so any shortcut we take will show up in her verdict.

Jonas sends his own solution ten seconds after her. Who should be ahead?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the biggest contest? | {{contestants}}. In the opening rush, about {{contest_peak}}, for several minutes. |
| How soon do people want the verdict? | Most within {{verdict_target}}, in the rush too. A heavy program may take longer, if the page shows it moving. |
| What are the limits on a program? | Each problem sets its own. Problem B allows {{time_limit}} and {{memory_limit}} on each test. |
| What may a program use? | Its input, its output and its language's standard library. No network, and no files of ours. |
| Do we run every test when one fails? | No. Stop at the first failed test, and say which number it was. |
| How is a contest ranked? | Most problems solved. A tie goes to the lower penalty: the minutes to each solve, plus 20 for each wrong try before it. |

So we take a program, run it against the problem's hidden tests, and give a verdict and a running time. We keep each program away from the answers, from other people's runs and from our servers. During a contest, we keep live standings.

Two promises matter as much. The same program gets the same verdict, however busy we are. And a submission we said we received always gets a verdict.

We're not building the code editor, a way to write new problems, or a check for copied solutions.

## The numbers that matter {#numbers}

Four numbers decide this design.

- **The rush: {{contest_peak}}.** One server can't keep up with it.
- **The work: {{run_cost}} for a usual submission.** A core is the part of a processor that runs one program at a time. Most servers have a dozen or more.
- **An ordinary day: {{quiet_rate}}.** So the contest's machines have little to do all week.
- **The wait: {{verdict_target}} for most verdicts.** That's too short to go and find more machines once the rush has begun.

These are assumptions we state out loud. The rest is worked out from them.

{{all-numbers}}

## Step 1: Run the code and compare the output {#one-server}

Mira sends a program for problem B. She wants to know whether it's right, and how long it took.

> Think first: Mira sends a program for problem B. What's the least we can build that tells her whether it's right?

One web server and one database will do. Problem B gives a list of numbers and a target. It asks how many pairs in the list add up to the target. We hold a set of hidden tests for it, each an input with its expected output.

The server saves Mira's code and compiles it. It runs the program once per test, gives it that test's input, and compares what it prints with the expected output.

{{figure: three-tests}}

{{fig:three-tests}} shows three of the tests. For 1 2 3 4 and target 5, two pairs work: 1 with 4, and 2 with 3. Mira's program prints 2, then 3, then 0, and every one matches. Her verdict is Accepted.

The other program uses each number only once. In 2 2 2 it finds one pair, where there are three. The first mismatch ends the run, so its verdict is Wrong answer on test 2, and the third test never runs.

The running time we report is the slowest test's, since the limit is per test. The server saves the verdict and sends it back in the same reply.

Reading the code can't replace running it: a problem has endless right programs. The tests must be hidden too. If we used the examples printed in the problem, a program that just prints those answers would pass.

This works for programs written by friends. It trusts each one to finish, and to behave.

## Step 2: Stop a program that never ends {#limits}

The next submission is a loop that never ends. The server waits for it forever, and so does everyone after it.

> Think first: Someone sends a program that loops forever. What should the server do with it?

No check can tell, for every program, whether it will end. And we can't ask the program to time itself, since it belongs to the person we're testing.

So we run it under a small runner of ours. The runner starts the program and a stopwatch together. When the stopwatch passes {{time_limit}}, it kills the program, and the verdict is Time limit exceeded.

{{figure: stopwatch}}

Time isn't the only thing a program can use up. It can fill the memory. It can start copies of itself, and killing the first one leaves the copies running.

So the runner puts the program in a **cgroup**, a Linux group of processes with a cap on what they may use together. It caps memory at {{memory_limit}} for problem B, and it caps the number of processes. Killing the group kills everything the program started. The runner also stops reading after a set amount of output, or endless printing would fill our disk.

Each way to fail gets its own verdict: Time limit exceeded, Memory limit exceeded, Runtime error for a crash, and Compile error when it never gets to run.

The cost is a judgement. Someone has to choose each problem's limits. Set too close, a limit fails correct programs.

A program now ends in time. It can still do harm while it runs.

## Step 3: Show the program nothing but its input {#sandbox}

A program finishes in a tenth of a second and is Accepted. It didn't solve problem B. It opened the file of expected answers on our server, and printed it.

> Think first: A program reads our file of expected answers and prints it. How do we make that impossible, and not just forbidden?

Three ways come to mind.

| Option | Verdict |
|---|---|
| Search the code for forbidden words, such as `open` | Breaks: there's always another way to write it |
| Run it as a user with few rights | Breaks: it can still use the network, see other processes, and read any file left open to all |
| Run it where there's nothing to find, and compare outside | Our pick |

A **sandbox** is a closed space where the program sees only what we put there. We put in the compiled program, its language's libraries, and one test's input. There's no network, no file of ours and no other process to see.

A program asks the operating system for things through system calls, such as "open this file". The system can check each call against a list. Ours refuses every call that a contest program never needs. This check is often called a filter.

{{figure: reach}}

The expected answers never go in. As {{fig:reach}} shows, the program's output comes out, and a checker of ours compares it outside. A program can't steal what isn't there.

Compiling happens in a sandbox too. A source file can ask the compiler to include any file it can read. A few short lines can also keep a compiler busy for minutes. So the compiler gets a time limit and a memory limit of its own.

The program also gets one empty folder to write in, with a cap on its size. After each test, the runner kills whatever is left running and wipes the folder. So nothing a program learns from one test is there for the next.

The cost is upkeep. Each language needs its own set of files for the sandbox, kept up to date.

One server still runs everything, though, and a contest is about to start.

## Step 4: Let submissions wait for a free machine {#queue}

The contest opens, and {{contest_peak}} arrive. That's {{peak_rate}}.

Each needs {{run_cost}}. So a server with {{judge_cores}} judges only {{server_rate}}.

> Think first: One server judges {{server_rate}}. The contest sends {{peak_rate}}. What do we change?

{{figure: rush}}

We could put more web servers behind a load balancer, which shares requests out between them. That works at a cost. A server full of slow programs keeps its own line while the next one is free. And strangers' code still runs beside our database password.

So we split taking a submission from judging it. The web server saves Mira's submission as a row marked waiting, and answers "received" at once. The programs run on machines of their own, which we call judges. Each has its own runner, and does all the steps so far.

The waiting rows are a **work queue**: a line of jobs that waits for whichever machine has room next. A judge with a free core asks for work, and gets the oldest row.

{{figure: line}}

A judge doesn't talk to the database itself, because it runs strangers' code. It asks the dispatcher, a small service of ours that hands out the oldest row and saves the verdict when the judge reports.

```sql
-- hand Judge 4 the oldest waiting submission
UPDATE submissions SET state = 'running', judge = 4
WHERE id = (
  SELECT id FROM submissions
  WHERE state = 'waiting'
  ORDER BY sent_at, id
  LIMIT 1
  FOR UPDATE SKIP LOCKED   -- lock it, and skip rows others have locked
)
RETURNING id, problem, code;
```

Finding the row and marking it happen in one step. The row found is locked: no other request can take it until this one is done. `SKIP LOCKED` makes the others pass over it to the next.

So two judges that ask at the same moment never get the same submission.

An index on the waiting rows, a sorted list the database keeps, finds the oldest without reading the rest.

Where should the line live?

| Option | Verdict |
|---|---|
| Send each submission straight to a judge | Breaks: when every judge is full, the next one has nowhere to wait |
| A separate message queue, such as RabbitMQ | Works at a cost: we save in one place and queue in another, and a crash between the two leaves a submission nobody will judge until a job sweeps for it |
| Waiting rows in the database | Our pick: saved and queued are the same write, and {{peak_rate}} is little work for one database |

The hidden tests move too. They go to object storage, a store for large files such as S3. A judge fetches a problem's tests once, and keeps them on its disk.

Replies get lost, so a page may send twice. Mira's page makes up a random id for the submission and sends it along. The database allows only one row with that id. So a second save is refused, and the page just hears "received" again. The row keeps the time of the first save.

The cost is that the reply no longer holds the verdict. Mira's page has to learn it later.

Our database is now out of the programs' reach. But each judge runs many strangers' programs side by side.

## Step 5: Give every submission its own kernel {#own-kernel}

Every sandbox on a judge shares one Linux kernel, the core of the operating system. A program finds a bug in that kernel and gets out. Now it owns the judge: the answers on its disk, and every program running there.

> Think first: A program finds a bug in the kernel and gets out of its sandbox. What can it reach, and how do we make that less?

A sandbox is a set of rules, and the kernel is what enforces them. If the kernel has a hole, the rules are gone.

We keep the kernel patched, but a bug can be used before its patch exists. So we give each submission a kernel of its own, inside a virtual machine: a computer made in software, with its own operating system.

| Option | Verdict |
|---|---|
| Keep the shared kernel: a container for each, such as Docker's, with a stricter filter | Works at a cost: fewer ways in and a faster start, but one kernel bug still opens the whole judge |
| A full virtual machine for each submission, started ahead and used once | Works at a cost: having spares ready hides the {{vm_start}} it takes to start, but in the rush {{vm_starting}} would be starting at any moment |
| A small virtual machine for each submission | Our pick: it starts in {{microvm_start}} |

Starting a full machine on demand would miss the {{verdict_target}} we promised. Having them ready fixes that, but the rush uses one up for every submission, and each holds far more memory.

A **microVM** is a small virtual machine with its own kernel and almost nothing else. Firecracker is one example. It keeps programs as far apart as a full machine does, for much less.

{{figure: walls}}

Inside its microVM, Mira's program still has its sandbox and its limits. We send in one test's input at a time, as before. After the verdict, the whole microVM is thrown away.

A kernel bug now wins only that microVM. It holds one program, and the inputs that program was given. To reach the judge, an attacker must also break out of the virtual machine, which is a much smaller target.

Smaller isn't zero. A program that gets that far finds the contest's tests and answers on that judge's disk. It can also ask for more work, read that code and lie about the verdicts, until we notice and shut the judge off.

So we limit what a judge may do. It signs in with a key of its own, and holds no database password. Its network reaches only the dispatcher and the tests.

The dispatcher gives it links that open this contest's tests only, and only for a short time. It also never gives a judge more submissions than it has cores for.

Each row names the judge that has it, and the dispatcher takes a report only from that one. So a captured judge can't touch the verdicts of the others. And we know which rows to judge again.

This costs a little time. A usual submission now holds its core for {{core_hold}}. Each microVM takes some memory, and the judges must be machines that can run virtual machines.

Programs can't touch each other now. They can still slow each other down.

## Step 6: Measure the same time on a busy machine {#own-core}

The line is long, so we pack two programs onto each core. Alone, Mira's program needs 1.8 seconds on test 17. Beside a neighbour, the stopwatch says 4.6. She gets Time limit exceeded for a correct program.

> Think first: Mira's program takes 1.8 seconds alone and 4.6 on a crowded judge. How do we give her the same verdict on both?

We could raise the limit during contests. But then slow programs that should fail would pass. We need to measure the program, not the machine.

First, count **CPU time**: the seconds a core really spent on the program, not the seconds that passed. While the neighbour has its turn, Mira's CPU time stands still.

The judge reads it from outside, where the program can't change it. It takes the CPU time the microVM used between a test's input going in and the output coming out. That includes a little work by the microVM's own kernel, about the same for everyone.

{{figure: run-times}}

CPU time still says 2.3 seconds beside a neighbour, as {{fig:run-times}} shows. A core has a cache, a small fast memory for the data it's using. The neighbour keeps pushing Mira's data out of it. Fetching it again takes time, and that counts as hers.

So each run also gets a whole core that nothing else uses.

Many processors show one physical core as two, which is called hyperthreading. The two share one cache, so a neighbour on the second would do the same harm. We leave the second idle. Now her time is 1.8 again.

{{figure: seats}}

A judge has {{judge_cores}}, counting physical ones only. It keeps a few for its own work, such as starting microVMs and comparing outputs. So it takes {{judge_slots}} at once, and doesn't ask for more until one ends.

| Option | Verdict |
|---|---|
| Stopwatch, two programs to a core | Breaks: it counts the neighbour's turns too |
| CPU time, two programs to a core | Breaks: they still fight over the core's cache |
| CPU time, and a whole physical core for each run | Our pick |
| A whole machine for each run | Works at a cost: the steadiest time of all, for many times the machines |

All judges are the same type of machine. A processor also speeds up when few of its cores are busy, and slows down when hot. So we turn that boost off and fix the clock speed. A second then means nearly the same on every judge.

The runner now watches CPU time, and kills a program soon after it passes {{time_limit}}. The stopwatch stays too, set to {{stopwatch_limit}}. A program that sleeps uses no CPU time at all, and would otherwise hold its core forever.

The cost is idle hardware. The second of each pair could have done some work, a processor without boost is slower, and we can't squeeze in more runs when the line is long. The runs still share the machine's main memory, so times differ by a few percent. A run that lands just over the limit is tried again, as "Go deeper" explains.

A judge now takes a fixed number of runs, and no more. So how many judges does a contest need?

## Step 7: Have the judges ready before the contest {#calendar}

An ordinary day brings {{quiet_rate}}. For that we keep {{quiet_judges}}, so that one can fail. The rush brings {{peak_rate}}, and a new judge takes {{judge_start}} to be ready.

> Think first: An ordinary day needs {{quiet_judges}}, and the rush needs {{contest_judges}}. When do we start the others?

Adding judges when the line grows is too late here.

{{figure: waiting}}

In {{fig:waiting}}, the new judges start work with {{late_backlog}} already waiting. If the rush keeps up, the line takes another {{clear_min}} to clear: most of what the new judges do is keep up with new arrivals. Nearly everyone in those minutes waits longer than we promised.

But we know when the rush comes. The contest is on a calendar, and people sign up for it. So a scheduler, a small service of ours, starts the judges before the contest.

It checks that each one has the contest's tests on its disk before it takes work. If they aren't all ready {{alarm_before}} before the start, it calls one of us.

The number of judges is a short sum. Each submission holds a core while its microVM starts and it runs. At {{peak_rate}}, that keeps {{busy_cores}} busy.

We don't plan to fill every core. If we did, one lost judge or one sudden clump would build a line that doesn't clear while the rush lasts. So we aim for at most {{target_busy}} busy.

That takes {{planned_cores}}, and at {{judge_slots}} a judge, {{contest_judges}}. The part left free on purpose is **headroom**.

| Option | Verdict |
|---|---|
| Add judges when the line grows | Breaks: they arrive after the damage is done |
| Keep the contest's judges all week | Works at a cost: nearly all of them idle, nearly all of the time |
| Start them before the contest, by the calendar | Our pick |

After the contest, most of the judges are given back. The scheduler also watches how long the oldest submission has waited, and adds judges when that grows, for a rush nobody planned.

This costs money for idle machines, since the rush ends long before the contest does. And if we guess the size wrong, there's a line until more judges arrive.

With this many machines, one of them will fail during a contest.

## Step 8: Survive a judge that disappears {#lease}

Judge 4 is on test 17 of Mira's submission when it drops off the network. Her row says running, and nobody is running it.

> Think first: Judge 4 drops off the network with Mira's submission half done. Who notices, and what happens to it?

Lend the work, don't give it. The dispatcher hands out each submission on a **lease**, a loan that ends after {{lease_length}} unless the judge renews it. A judge renews at least every {{renew_every}} while a run moves along.

So handing out work now writes two more things on the row: an attempt number and when the lease ends. It also looks for one more kind of row, one whose lease has run out.

```sql
-- Judge 9 asks for work
UPDATE submissions
SET state = 'running', judge = 9, attempt = attempt + 1,
    lease_until = now() + make_interval(secs => 20)
WHERE id = (
  SELECT id FROM submissions
  WHERE verdict IS NULL AND attempt < 3
    AND (state = 'waiting' OR lease_until < now())
  ORDER BY sent_at, id
  LIMIT 1
  FOR UPDATE SKIP LOCKED
)
RETURNING id, problem, code, attempt;
```

Mira's row is the oldest, so it goes first. The index now covers every row without a verdict, so lent rows are in it too.

But Judge 4 may only be cut off. It can come back later, holding a verdict for work we've since given to another judge. So a judge sends its attempt number with every report and every renewal. The database checks both the judge and the attempt as it saves.

```sql
-- Judge 4 comes back with attempt 1
UPDATE submissions
SET state = 'judged', verdict = 'Accepted', time_ms = 1800
WHERE id = 7041
  AND judge = 4 AND attempt = 1   -- the row says 9 and 2 by now
  AND verdict IS NULL;            -- 0 rows changed, so the report is refused
```

{{figure: handover}}

Judge 4 last renews at 10:12:53, so its lease ends at 10:13:13. A second later, Judge 9 asks for work and gets attempt 2. It runs every test again, and saves Accepted at 10:13:21. At 10:13:24, Judge 4 is back, and is refused.

Both runs were fair, so why refuse one? By 10:13:24 her page may already show Judge 9's Accepted. Her program is close to the limit, so Judge 4's run could have said Time limit exceeded. A verdict she has seen must not flip because a lost machine came back.

The dispatcher can fail too. It keeps nothing of its own, because the rows hold every lease. So we run two, and a judge that gets no answer asks the other one.

The cost is that Mira waits about half a minute, instead of about seven seconds.

And a submission that brings its judge down gets lent to the next one, and does it again. So no judge gets it after {{max_attempts}}. Once a second, the dispatcher looks for rows whose last lease has run out. It saves their verdict as Judge error, with no penalty, and one of us looks.

Her verdict is now safe in the database. Her page still says "received".

## Step 9: Get the verdict to the contestant {#show-verdict}

Mira's page was told "received", and nothing since. The verdict is in the database, and she doesn't know.

> Think first: The verdict is in our database. How does it get to Mira's page?

The simplest way is **polling**. While a submission has no verdict, its page asks for it once every second, and stops when it has one.

{{figure: asking}}

Only pages that are waiting ask. In the rush that's {{poll_rate}}, each a lookup of one row by its id. One database can answer that easily.

| Option | Verdict |
|---|---|
| Keep her first request open until the verdict | Works at a cost: a dropped connection or a restarted web server loses the wait, so the page must be able to ask anyway |
| Push it over a WebSocket, a connection kept open both ways | Works at a cost: an open connection for each contestant, a way to find the server that holds hers, and a lookup for messages she missed |
| Ask every second while waiting | Our pick |

A heavy program takes longer, so the page should show it moving. Once a second, a judge that has moved on to another test tells the dispatcher which one. The dispatcher writes that on the row, with a new end for the lease. So Mira sees "running, test 17", and later "starting again on another judge".

That's at most one small write a second for each program running, or {{progress_writes}} in the rush. One database can take that too.

If she closes the page, the verdict is in the row when she comes back.

She sees it up to a second late. And a long line means more pages asking, just when we're struggling. So each reply says when to ask next, and that time grows with the line.

Everyone can see their own verdict now, but not who's winning.

## Step 10: Rank by when the code was sent {#standings}

Mira sent problem B at 10:12:50, and Jonas at 10:13:00. Her judge dropped off, so his verdict came first. If we score by verdict time, our broken machine puts him ahead.

> Think first: Jonas sent his solution ten seconds after Mira, but his verdict came first. Who is ahead, and how do we make sure?

{{figure: two-times}}

We score by the time each submission was sent, never by when its verdict came. The database's clock stamps each row as it's saved, a moment after it was sent. That stamp is what we call the time sent. So one clock decides for everyone.

If each verdict waited for the earlier ones, one slow program would hold up everybody. So verdicts come out in any order, and the score has to be right anyway.

When a verdict is saved, we work out that contestant's score again, from all her judged submissions in the order she sent them. We don't add to the old score. So a verdict that comes late, or out of order, gives the same answer. Work like this, safe to do twice, is **idempotent**.

{{figure: score-row}}

Mira solved B in minute 12, so her penalty is 12. Jonas has 13. He led for a few seconds, until her verdict came.

Two of Mira's verdicts may land at the same moment, from two judges. Each could then work out her score without seeing the other. So the dispatcher first locks her row in the standings, and adds the row if it's her first verdict. The second one waits for the lock.

Saving the verdict and writing the score are one transaction, changes that are saved together or not at all.

A program sent before the end counts, even if it's judged after. One late verdict can still change the order. So the standings are final only once every row sent in time has a verdict. A Judge error holds them up too, until one of us has run it again.

Now everyone wants to look. That's {{standings_loads}}, and each would sort the same rows. So a small job sorts them once every {{standings_every}}, and saves a copy in a fast in-memory store, such as Redis. The web servers answer from that copy.

The cost is that the standings are a few seconds old. And a place can still change when an older submission's verdict comes in late.

## The final design {#final}

{{figure: map}}

Two flows run through the whole system. The first is Jonas's submission, on a normal run with nothing going wrong.

{{figure: flow-judge}}

The second flow starts where the first one ended, at the saved verdict.

{{figure: flow-standings}}

The first two messages are one transaction. The rest runs on its own, so a slow standings job never holds up a verdict.

Here's what each part keeps.

{{figure: stores}}

Only the submissions and the tests must never be lost. The scores, the sorted copy and the tests on a judge's disk can all be made again from them.

## In the interview {#interview}

Spend your time where the interviewer will push: keeping strangers' code contained, timing it fairly, and the contest's rush. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: contest size, how soon, the limits, how it's ranked |
| 8 | Steps 1 to 3: run and compare, limits, the sandbox |
| 8 | Step 4: the line, the dispatcher and the judges |
| 14 | Steps 5 to 7: a kernel each, a core each, judges ready in time |
| 10 | Steps 8 to 10: a lost judge, the page, the standings |

Do each sum when it decides something. Here, that's one server against the rush, and the judges a contest needs.

Expect a push on one of these. Each is answered under Go deeper.

- A correct program lands just over the limit. What then?
- One judge is a little slow. How would you know?
- A hidden test turns out to be wrong after the contest. What do you do?
- Can someone work out the hidden tests from the verdicts?
- What if a problem has more than one right answer?
- The database goes down in the middle of a contest. What does Mira see?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server that trusted every program.

1. Run the code on each hidden test, and compare what it prints.
2. An endless loop: a stopwatch, and a cap on the whole group of processes.
3. A program that reads the answers: a sandbox with nothing to find.
4. More submissions than one server can judge: rows that wait, and judges that ask.
5. A program that breaks the kernel: a microVM each.
6. A crowded judge that fails a correct program: CPU time, and a core each.
7. A rush too fast to react to: judges started by the calendar.
8. A judge that disappears: a lease, and an attempt number.
9. A page that doesn't know: ask every second while waiting.
10. Verdicts out of order: score by the time sent, from the saved rows.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When a run lands just over the limit {#near-limit}

Even with a core each, the programs on a judge share its main memory, and one that reads a lot of it slows the rest. So a program that needs 1.95 seconds can read 2.06 once.

So a run up to {{near_margin}} over gets another chance. For problem B that's up to {{near_end}}, and the runner lets a test go that far before it kills it. We run the test twice more, alone on a judge, and keep the best of the three times.

The first judge hands the submission back. The dispatcher picks the judge with the fewest runs and gives it nothing new. Once its other runs end, it does the two tries.

That keeps a whole judge from the line for some seconds. So in the rush only one judge does this at a time, and other near misses wait for it. Their pages say "checking the time again".

{{figure: near-miss}}

The best is the fair one to keep. With the clock speed fixed, noise only adds time. If the program is really too slow, it's over the limit every time. If a try is under, the run goes on with the next test.

Problem setters can help more. They set the limit at two or more times what their own slowest correct program takes. Then few correct programs come near it. A slower language can get a longer limit, printed beside the problem.

### Finding a judge that runs slow {#slow-judge}

Even with the same machine and a fixed clock, a hot or failing judge can run slow. So we keep a small program whose time we know well. Each judge runs it when it joins, and again every few minutes, on a core it would give to a contestant. A judge that is off by more than a few percent takes no more work, and someone looks at it.

What about the verdicts it gave since its last good check? A slow judge can only be too harsh. So Accepted stands, and so does Wrong answer.

Each row names its judge, so we find its Time limit exceeded verdicts and run those again on another one. "A test was wrong", below, says how a re-run is saved.

### Running one submission's tests side by side {#side-by-side}

Some problems have heavy tests. A program that runs near the limit on every one takes {{heavy_run}} on one core.

We could spread its tests over {{split_cores}}, each with a microVM of its own.

{{figure: split-tests}}

The run then ends in {{split_run}}, for about the same total work. But when a test fails, later ones may have run for nothing. We must also wait for every earlier test before we can say which failed first.

So we do it only for problems we know are heavy, and only while cores are spare. In the rush, someone else is waiting for that core.

### A test was wrong, so judge again {#rejudge}

After the contest, someone shows that one hidden test of problem B had the wrong answer. Thousands of submissions need to run again. In one line, they'd hold up everyone sending code today.

So they wait in a second line. The dispatcher takes from it only while plenty of cores are free.

{{figure: second-line}}

Each version of a problem's tests keeps its number, and a row says which version it was judged on. So we know exactly which submissions to run again.

A submission that has a verdict takes no other. So each re-run is a row of its own in the second line. It holds the submission, the version of the tests, its own judge, attempt and lease, and at last its own verdict. The old verdict stays where it is.

The new verdicts stay out of sight until all of them are in. Then one transaction makes them the ones that count, and we work the scores out again from those. Otherwise people would watch their places jump about.

Re-runs after a Judge error or on a slow judge's verdicts are saved the same way. There are few, and people are waiting, so they go ahead of the first line. Each one counts as soon as it's in.

### One person sends hundreds {#probing}

A script sends the same slow program hundreds of times. Each run can hold a core for over a minute, and the line grows for everyone.

So each person may have only a few submissions waiting or running at once. One person then holds a few cores at most, and the line stays fair.

The web server locks that person's account row, counts, and saves, all in one transaction. So two requests at once can't both slip under the cap. Past it, the page says to wait for a verdict first.

The other worry is quieter. We tell people which test failed and how. So a program can crash on purpose when the first number is above 100, and each crash gives away one fact. With enough tries, someone could rebuild a small test.

The cap slows this down, and so do the penalty minutes for a wrong try. Neither stops it for good. Large tests help most, since nobody can learn them one fact at a time.

### Problems with many right answers {#checkers}

For problem B, one number is right. Comparing means matching the text, and forgiving spaces at the end of a line.

But "print any shortest path" has several right answers. An answer with decimals needs a small allowance. So a problem can bring its own checker: a program that gets the input, the contestant's output and our answer, and says right or wrong.

The checker reads text that a stranger's program wrote. So it runs in a sandbox of its own on the judge, with its own time and memory limits, outside the contestant's microVM.

If the checker crashes or runs too long, that's our fault. The verdict is Judge error, with no penalty.

### The database or the dispatcher stops {#database-down}

The database holds the line, the verdicts and the scores. So we keep a **standby**, a second database that holds every saved row and is ready to take over. A web server answers "received" only once both have the row.

{{figure: standby}}

Until then nothing can be saved. Mira's page says it couldn't reach us, and sends again by itself with the same id. Judges finish what they're running, hold on to their verdicts, and report again every second.

When the standby takes over, many leases have run out during the gap. Lending all that work again would double the load at the worst moment. So the dispatchers wait one full lease before they treat any as ended. Judges that are still running have renewed by then.

One thing we can't repair. A submission sent during the outage is stamped when it's finally saved, so its sender loses those seconds. The organisers can move the end of the contest to make up for it.

If the standby is the one that fails, we have a choice. We can stop taking submissions, or go on with one copy. During a contest we go on, and call someone at once. Until a new standby has caught up, losing the last database would lose rows.

Losing a dispatcher is easier: the other one carries on with the same rows.
