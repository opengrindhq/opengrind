## The question {#question}

A company wants one platform to build and ship its code. Every push, a set of changes sent to the shared code, starts a pipeline that builds, packages and tests it, then ships it through three stages. Staging is a copy only the company uses, canary gets a small share of real users, and production gets everyone.

Hundreds of teams share the build machines. Design how jobs share those machines fairly, how logs and results are kept, how secrets stay away from untrusted code, and how approvals and rollbacks are enforced.

{{figure: question}}

Here's one problem to keep in mind. At 15:00 Lena approves Priya's build for production. At 15:05 Priya pushes one more change to the same branch.

At 15:10 the deploy to production starts, as {{fig:stale}} shows. Which build ships, and what did Lena approve? Step 9 answers it.

{{figure: stale@case}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many teams share it, and how much do they run? | {{teams}} and {{engineers}}. Each engineer starts about {{pipelines_per_eng}} a day, with about {{jobs_per_pipeline}} in each. |
| How long does a job run? | About {{job_min}} on average, on a machine of its own, and never past {{job_timeout_min}}. Working hours run at {{peak_factor}} times the daily average. |
| Can one team flood the platform? | Yes. Moving a shared library to a new version can start {{burst_jobs}} at once. Other teams must not feel it. |
| Which code is not trusted? | Unreviewed branches, and pull requests from forks, copies of the code under an outsider's own account. That's about {{untrusted_share}} of jobs. They must never see a secret. |
| Which stages are there, and who approves? | Staging, canary and production. About {{approval_share}} of deploys need a person to approve, and that person is not the author. |
| How long do we keep logs and packages? | Logs for {{log_retention_days}}, packages for {{artifact_retention_days}}. A log must be readable while its job runs. |

We follow one change through all of it. Priya works on the Payments team. At 10:02 Priya's one-line fix to the checkout service lands on the main branch, the branch that ships. It's already reviewed.

Two minutes earlier, the Search team bumped a shared library to a new version, and started a huge rebuild. On the way we meet Max, an outside contributor, and Lena, the Payments engineer who approves releases to production.

We're not building the source host where code lives, the language pipelines are written in, billing, the runtime that serves our apps, or a way to spot flaky tests.

## The numbers that matter {#numbers}

Start with pipelines. {{engineers}} each start {{pipelines_per_eng}} a day. In working hours that's {{trigger_qps}}, so the service that starts pipelines can be small.

Jobs are another matter. Each pipeline holds {{jobs_per_pipeline}}, so a day brings {{jobs_day}}. At peak, {{peak_jobs_s}} start.

Each job holds a machine for about {{job_min}}. So at peak, {{peak_slots}} are busy at once, where a slot is one machine running one job.

Our fleet, all the build machines together, has {{fleet_slots}}. The peak keeps {{target_util}} of them busy, with room for a bad hour. {{fig:load}} puts these to scale.

{{figure: load}}

So the design is about who gets the next machine, and what it can touch. One team can start {{burst_jobs}} at once, more than the fleet holds, so sharing must be designed.

## Step 1: Run each push as a pipeline of jobs {#one-queue}

Priya's fix lands at 10:02. Start with the simplest design that builds, packages and tests it, in that order.

> Think first: Priya pushes a fix. What's the least we need to build, package and test it?

The source host, where the code lives, sends us a message for each push. A trigger service takes it. Before anything else, it writes the pipeline and its jobs to a run store: a database that holds every pipeline, job and result.

A pipeline is a graph of jobs, and Priya's has six. Build compiles the code, and package turns it into one file that can ship. Three tests of that package then run side by side: unit tests, integration tests and a security scan. Last, a deploy job ships the package once every test has passed.

{{figure: pipeline-graph}}

A graph like this is a **DAG**, a directed acyclic graph: each arrow points to a job that needs the one before, and nothing loops back. A job is ready when every job it needs has passed.

A scheduler puts each ready job on a queue, a line of work waiting its turn. Any free machine takes the next job, runs it and reports back. The scheduler records the result, then looks for jobs that just became ready.

In SQL, the language most databases speak, that's two statements. The first marks the build passed. The second finds each waiting job with no needed job still unpassed.

```sql
-- the build passed; which waiting jobs are now ready?
UPDATE jobs SET state = 'passed' WHERE id = :build;
SELECT j.id FROM jobs j
WHERE j.pipeline = :pipeline AND j.state = 'waiting'
  AND NOT EXISTS (
    SELECT 1 FROM needs n JOIN jobs d ON d.id = n.needs
    WHERE n.job = j.id AND d.state <> 'passed');
```

Machines don't share disks, so a job's outputs go to object storage, a store of files read by name. The package job puts the package there, and each test fetches it. For now, secrets sit on every machine as variables, like the password to the package registry where shared libraries live. Step 7 comes back to that.

The trigger writes to the run store first because the queue holds only work in flight. If the queue is lost, the run store still knows every job that hasn't passed, and we rebuild the queue from it.

This works for one team. But one queue serves jobs in the order they arrive, whoever sent them.

## Step 2: Keep one team's burst from stalling the rest {#team-slices}

At 10:00 the Search team bumps a shared library, and every service that uses it rebuilds. That puts {{burst_jobs}} on the queue at once. Priya's fix arrives at 10:02, behind all of them.

> Think first: Search queues {{burst_jobs}} at 10:00. Priya pushes at 10:02. When should the fix start?

Shrink it to see it. Take twelve slots and three teams: Payments, Search and Maps. Every job takes {{job_min}}. At 10:00 Search queues sixty jobs, and at 10:02 Priya's fix arrives.

With one queue, the fix is job sixty-one. Twelve slots get through twelve jobs every {{job_min}}, so it starts at 10:30, as {{fig:small-fleet}} shows.

{{figure: small-fleet@shared}}

At full size, Priya's job of {{job_min}} waits {{fifo_wait_min}} behind the rebuild, and so does every other team.

| Option | Verdict |
|---|---|
| One queue, first come first served | Breaks: everyone behind the burst waits for all of it to start |
| Take turns between the teams' queues | Breaks: each team gets the same number of starts, but one start may hold a slot for an hour. A team with hour-long jobs ends up holding most of the slots |
| A fixed slice of slots for each team | Works at a cost |

So give each team a queue and a slice of its own: {{fair_slots}}, the fleet split evenly. An average team uses {{team_slots}} at peak, so its slice fits. Search's rebuild fills only Search's slice, and Priya's fix starts at 10:02 on a Payments slot.

{{figure: small-fleet@slices}}

Now look at the rest of the small fleet. Search runs on its four slots and finishes at 11:30, while the other eight sit idle. At full size, the rebuild held to its slice takes {{static_drain_days}}. {{fig:waits}} puts the two ways side by side.

{{figure: waits@slices}}

Adding machines for a burst doesn't help either: they stand empty the rest of the time. A cap on queued jobs stops a runaway script, not a real rebuild.

No team can hurt another now. Yet the fleet has idle machines beside a long queue.

## Step 3: Lend the machines nobody is using {#lend-idle}

Search's slice is full for days, while most other slices sit empty.

> Think first: Search's slice is full and most of the others are empty. Who should use the empty ones, and what happens when their team comes back?

Keep each slice as a promise, not a wall. Each team is promised {{fair_slots}}, counted in slots held, not in jobs started. When a slot frees, the scheduler follows three rules.

1. Of the teams with a job waiting, pick the one furthest under its share.
2. If no waiting team is under its share, lend the slot to one that's over.
3. Never stop a running job.

{{figure: pick}}

That's **fair share**: each team is promised a share of the machines, and idle machines are lent to whoever is waiting. The scheduler keeps a count of the slots each team holds, so the pick is quick.

Back to the small fleet. At 10:00 nobody else is waiting, so Search takes all twelve slots. At 10:02 Priya's fix arrives, and Payments holds nothing, so it's furthest under its share.

At 10:06 Search's first jobs end, and the fix takes the first free slot. Search takes the other eleven, and finishes at 10:36.

{{figure: small-fleet@lent}}

| Option | Verdict |
|---|---|
| Take slots back from Search's running jobs when Payments asks | Works at a cost: Priya starts at once, but Search loses the minutes its stopped jobs had run |
| Count each team's share in jobs started | Breaks: an hour-long job and a minute-long job would count the same |
| Promised shares, idle slots lent, furthest under picks first | Our pick |

The price is a short wait for a team that comes back, until a slot frees. At peak, slots free many times a second, so that's usually a fraction of a second. At worst it's one job's length, never past {{job_timeout_min}}.

At full size, Search's rebuild now drains on the fleet's idle slots in {{lent_drain_min}}, not days.

{{figure: waits@lent}}

Priya's jobs are running now. But a machine can die halfway through one.

## Step 4: Notice a machine that dies mid-job {#lost-machine}

Machines fail: about {{lost_jobs_day}} lose their machine. A dead machine never says it's done, so its job would stay "running" forever, holding its team's slot.

> Think first: Priya's test machine stops answering at 10:09. How does anyone find out, and what happens to the job?

Waiting for the job's time limit works, but a dead job would hold its slot for up to {{job_timeout_min}}.

Each running job holds a **lease**: a claim on it that ends unless its holder renews it in time. The machine renews it with a heartbeat, a short "still alive" message, every {{heartbeat_s}}. The scheduler keeps the leases in memory, not on disk, so checking them is quick. If {{lease_s}} pass with no heartbeat, the lease ends, and the job goes back on the queue as its next attempt.

{{figure: lease-timeline}}

In {{fig:lease-timeline}}, Priya's test machine goes silent at 10:09. After three missed heartbeats, at 10:09:30, the job is queued again as attempt two. At 10:11 the first machine comes back, and reports a pass for attempt one.

That late pass must not count, or the run store could hold two answers that disagree. So a result carries its attempt, and the run store takes a result only for the job's current attempt.

```sql
-- attempt one's late pass, at 10:11; the job is on attempt two
UPDATE jobs SET state = 'passed'
WHERE id = :job AND attempt = 1 AND state = 'running';
-- no row matches, so nothing changes
```

Starting a job is also one conditional write, from queued to running for that attempt. So a job queued twice, say after a restart, starts once.

Retries have limits. After {{max_attempts}}, a job fails for good, so one that crashes every machine it lands on can't loop forever. And a job that keeps sending heartbeats but runs too long is stopped at {{job_timeout_min}}.

The cost: a dead machine's job is found {{lease_s}} late, then runs again from the start. A test can run twice safely. A job that changes the outside world can't; the last step comes back to that.

Priya's test runs again, and Priya wants to watch its log.

## Step 5: Show a log while its job runs, and keep it {#logs}

Every job writes a log, line by line.

> Think first: Priya opens the test's log while it runs. Where do its lines come from, and where are they next month?

At peak, logs arrive at {{log_ingest}}, in lines of about {{log_line_bytes}}. That's {{log_lines_s}}.

Job states, such as queued, running and passed, change at only {{state_writes_s}}. And kept for {{log_retention_days}}, logs come to {{log_stored}}. So logs don't belong in the run store, or the store that decides who runs next would spend nearly all its writes on them.

| Option | Verdict |
|---|---|
| Write each log line as a row in the run store | Breaks: thousands of times the writes it does now |
| Write the whole log to object storage when the job ends | Breaks: nothing to read while it runs, and a dead machine's log is lost |
| Stream lines to a log service to read live, and store them in chunks | Our pick |

The machine streams its lines to a log service. Each line carries its job, its attempt and a sequence number. Priya's viewer tails the service: it asks for every line after the last one it has, and keeps asking.

{{figure: log-path}}

Every {{chunk_s}}, the log service writes each job's new lines to object storage as one chunk. That's far fewer writes than one per line, but still more than the run store takes. So the run store records no chunk: a chunk's name is built from its job, attempt and sequence number. When the job ends, the service joins its chunks into one file.

The machine keeps each line until the service says its chunk is stored. If the log service restarts, the machine sends again from the last stored sequence number, so nothing is lost.

Logs join the packages in object storage, and the run store keeps only states and where each file is. {{fig:store-sizes}} shows what each one holds.

{{figure: store-sizes}}

We pay with a short delay: a line can wait {{chunk_s}} before it's kept for good. And a machine that loses its link holds its lines, so the viewer sees nothing new until it's back.

Each machine runs job after job, though.

## Step 6: Leave nothing behind for the next job {#fresh-machines}

Reusing a machine saves time, but anything a job leaves behind, the next job finds.

> Think first: Search's job left a process running. Priya's package job lands on the same machine next. How do we make sure it finds nothing?

A Search test starts a helper process, and never stops it. The next job on that machine is Priya's package job. The helper swaps one file in Priya's package before it's uploaded. The tests run on the swapped package, and checkout could ship code nobody wrote.

{{figure: leftover@reused}}

Cleaning the machine after each job breaks. A process can rename itself or hide, and we can't prove a machine is clean.

Containers work at a cost. A container gives each job its own view of files and processes on a shared host, one physical machine. But containers share the host's kernel, the core of its operating system, so one bug in it lets a job reach every other job there.

So every job gets a new virtual machine: a whole machine made in software, with its own kernel. It's destroyed when the job ends, so nothing is left to find. A build machine made for one job and destroyed after it is an **ephemeral runner**.

{{figure: leftover@fresh}}

Booting one takes {{boot_s}}, too long to add to every job. So the scheduler keeps machines booted ahead, and boots a replacement as each is used. At peak {{peak_jobs_s}} start, so in one boot time about {{warm_pool}} start. That's how many we keep ready.

{{figure: warm-pool}}

Ready machines sit on top of the fleet's slots, and no team owns them; shares still count running jobs. They hide the boot for ordinary arrivals. A sudden burst empties them, and its jobs wait one boot until replacements catch up.

So we pay for machines kept waiting. Without them, every job would spend {{boot_overhead}} of its slot booting.

A fresh machine still gets every secret, though.

## Step 7: Keep secrets from a stranger's code {#untrusted-pool}

Max, an outside contributor, opens a pull request from a fork. One of its tests prints every variable on the machine, the registry password among them. The machine is fresh, but we handed it the secret.

> Think first: Max's test prints every secret it can reach. What should it be able to reach?

{{figure: fork-paths@masked}}

Hiding secrets in the logs breaks. Masking matches known text, so a password that's encoded, split in two, or sent over the network still gets out. Refusing to run forks breaks too: outside contributors must get their tests run.

So secrets leave the machines. Every job gets a **short-lived token**: a signed pass that names one job and stops working soon after. Signed means the scheduler stamps it with a key only it holds, so nobody can forge one.

The token names the job, its attempt, its machine and whether the job is trusted. It expires {{job_timeout_min}} after the start, and services refuse it sooner, once that attempt stops running.

{{figure: token}}

The machine shows its token to send heartbeats, logs and results. A trusted job also shows it to a secret broker: a service that hands each job the few secrets it needs, and nothing else.

The trigger service decides trust from where the code came from, never from the pipeline file, which Max writes. Priya's fix is on the main branch, which only reviewed code reaches, so it's trusted. A fork or an unreviewed branch is not.

So the broker refuses Max's token. And Max's job runs in a separate pool, a group of machines kept apart, with no network route to the broker at all. For public libraries, untrusted jobs use a read-only mirror, a copy of public packages, and reach no private ones.

{{figure: fork-paths@pools}}

About {{untrusted_share}} of jobs run in that pool. The fleet doesn't grow; it splits. {{untrusted_fleet}} go to untrusted code, and each pool keeps its own ready machines. Shares are counted per pool, so each team's promise in the trusted pool shrinks.

The pools can't lend to each other, so Search's rebuild now drains on the trusted pool alone, in {{heavy_drain_min}}.

Priya's fix is built and tested. What lets it out to production?

## Step 8: Stop a release that skips its checks {#policy-gate}

So far, the pipeline's last job deploys once the tests pass. Priya's push also edits the pipeline file, and drops the slow security scan. The deploy job runs anyway.

> Think first: Priya's push drops the security scan from the pipeline file. Who should refuse the release?

Any rule in the pipeline file can be edited in the same push. A required check, a job the release can't go without, can be dropped. A check required only by its name can keep the name, and always pass.

{{figure: gate-check@inside}}

So deploying leaves the pipeline. The deploy job's work moves to a deploy service, which teams don't write, and only it can change what runs in a stage. The broker never gives a pipeline job a deploy credential. It hands each job only the secrets the owners listed for it, never what the pipeline file asks for.

Before every stage, the deploy service asks a policy service whether the release may go. The policy is set by the repository's owners, and changes only by review. It names the checks a release needs, and the stages that need a person's approval: for checkout, production.

The required checks run from the owners' definition, so the security scan runs whatever Priya's push says. The tests themselves are code in the push, though: what they check is still guarded only by code review.

The policy service reads the results the platform recorded in the run store, and checks from untrusted jobs never count. A check outside the pipeline that decides whether a release may enter a stage is a **policy gate**.

{{figure: gate-check@outside}}

Every answer, yes or no with its reason, goes into an audit log: a record that's only ever added to, never edited.

| Option | Verdict |
|---|---|
| A check job inside the pipeline | Breaks: the author can edit it away in the same push |
| Check the branch's status at deploy time | Works at a cost: the author can't skip it, but what a branch points at can change |
| A policy service outside the pipeline, asked before each stage | Our pick |

It adds one more service to the release path. When it's down, releases wait, while builds and shipped software keep running.

The policy asks whether the checks passed and someone approved. But passed and approved for what, exactly?

## Step 9: Approve the exact build that ships {#bind-to-build}

Back to the problem from the start. Lena approves at 15:00, Priya pushes again at 15:05, and at 15:10 production's gate asks about the branch.

> Think first: Lena approved at 15:00, and Priya pushed again at 15:05. What should Lena's approval cover?

A check by branch name says yes: the branch passed its checks, and Lena approved it. But the branch now points at the 15:05 push, which Lena never saw.

{{figure: stale@branch}}

Approving the pipeline run isn't enough either. A rerun builds the same commit, but it can pull newer tools or libraries and make different bytes. Only the package's bytes say what ships.

So name each build by its **artifact digest**: a fingerprint of the package's bytes. Artifact is the usual word for a package a pipeline makes. The digest comes from a hash, a function that turns any bytes into a short value that changes when any byte does. The platform works it out when the package is stored, so no job can choose it.

The tests run on that package, so their results name its digest. A release names one digest too. At each stage the policy asks: does this digest have every required check passed? For production it also wants a still-valid approval from someone who isn't the author.

Here's one ask and its answer, as JSON. The digest's first word names the hash it came from.

```json
{"ask": {"release": "checkout-r812", "stage": "production", "digest": "sha256:4be1"},
 "answer": {"allow": true, "checks": "all passed", "author": "Priya",
            "approved_by": "Lena", "approval_ends": "19:00"}}
```

Lena's approval names the digest of the 10:02 build, so that build ships at 15:10. Priya's 15:05 push made a new package with a new digest. It's a new release, and it waits at production for its own approval.

{{figure: stale@digest}}

Each approval is one row, as {{fig:approval-row}} shows. Approvals last {{approval_valid_h}}. Production's gate asks when production starts, so an approval that ran out during a long canary stops the release there.

{{figure: approval-row}}

The trade is more approving: every new build needs its own, and a slow canary may need two.

Priya's approved build now moves through the stages, and one may go wrong.

## Step 10: Ship through stages, and go back when one fails {#stages-rollback}

A release goes through staging, then canary, then production. A stage that turns unhealthy must go back to a build that worked.

> Think first: Priya's build passes staging and then breaks canary. What runs on canary next, and how do we know it's still there?

The deploy service moves one stage at a time. To switch a stage, it writes which build the stage runs in a stage record, a row in the run store. The runtime, the servers that run checkout for its users, follows that record.

A stage that sends a small share of real traffic to the new build first is a **canary release**.

After each switch, a health check watches the stage's error rate, the share of requests that fail, for {{health_min}}. On canary we compare with the old build, still serving the rest of real traffic. Staging and production switch whole, so there we compare with the stage's rate just before the switch. Either way, a busy hour doesn't look like a broken build.

{{figure: release-stages@forward}}

Priya's build passes staging. On canary, checkout's errors climb above the old build's, and the health check fails. The deploy service puts the last good build back on canary, and records the rollback in the audit log. Production never sees Priya's build, and Priya is told why.

{{figure: release-stages@back}}

Undoing the change step by step would break: a half-done change has no clean reverse. Putting back a known build does. The last good build is the last one that passed that stage's gate and health check. So a rollback needs no new approval, and doesn't wait on the policy service, which may be down just when production breaks.

Whatever build came before won't do either: it may have expired, or never passed this stage.

Packages expire after {{artifact_retention_days}}. So each stage pins two builds, the one it runs and its last good one, and a pinned build never expires. Otherwise a quiet service could lose the build it rolls back to.

Time is the price: a release takes as long as its stages and their checks.

One worry is left. Each switch is done by a worker, one of the deploy service's machines. A worker that stalls mid-step may wake after another has taken over.

## Step 11: Make a deploy step safe to send twice {#repeat-safely}

A deploy worker claims canary, to switch it to Priya's build. Like a job's lease, the claim runs out unless the worker renews it. The worker stalls before its write reaches the run store, and its claim runs out.

A second worker takes the step, and switches canary. The health check fails, and canary goes back to the last good build.

> Think first: The first worker's write lands after canary went back. What should stop it?

Then the first worker wakes, and its write lands. Priya's bad build is on canary again.

{{figure: retry@late}}

Retrying like a lost test job is what let that happen. Never retrying breaks too: one dead worker would leave the release stuck halfway. And a plain lock on the stage, a flag that lets one worker in at a time, doesn't help. The stalled worker doesn't know its lock ran out, so it writes anyway.

Two ideas fix it. First, a step says what a stage should run, not what to change. "Canary runs this digest", sent twice in a row, changes nothing.

Second, each claim on a stage gets a rising number from the run store, and a new claim waits until the old one runs out. The stage record keeps the newest number that wrote it. A switch is one conditional write that lands only if its number is at least that one.

```sql
-- the first worker's late write carries claim 7; the rollback wrote with claim 8
UPDATE stages SET build = :digest, claim = 7
WHERE stage = 'canary' AND claim <= 7;
-- no row matches, so canary stays on the last good build
```

{{figure: retry@numbered}}

A number like this, which each claim carries so a store refuses a write from an older claim, is a **fencing token**.

Three rules close the rest. A release holds the stage's claim through its health check, so the next release waits. An older release never replaces a newer one. And a rollback marks the release failed, so no retry runs it again.

The cost is small. Every switch is a conditional write, and a stage whose worker died waits up to one claim's length before another takes it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's fix, from the push to a tested package.

{{figure: flow-push}}

1. The source host sends Priya's push to the trigger service.
2. The trigger service marks it trusted, a push to the main branch, and writes the pipeline and its jobs to the run store.
3. The build job is ready, so it goes on the Payments queue.
4. A slot frees. Payments is under its share, so the scheduler starts the job on a ready machine in the trusted pool, with a token.
5. The machine fetches the secrets it needs from the broker, streams its log and sends heartbeats.
6. It reports a pass for its attempt. The package job runs, and the platform stores the package under its digest.
7. The three tests run on that package and pass. Each machine is destroyed when its job ends.

The second is Priya's package, from release to production.

{{figure: flow-release}}

1. The deploy service starts a release of the digest.
2. It asks the policy service about staging. The checks passed, so the answer is yes, and it's logged.
3. A worker claims staging with the next number, and writes the stage record. The health check passes.
4. The same happens for canary.
5. Lena, who isn't the author, approves the digest, and the policy service says yes to production.
6. Production runs Priya's build. When its health check passes, it becomes the last good one.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on sharing the machines and keeping a release honest. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: teams, job length, bursts, who's trusted, which stages need approval |
| 5 | Step 1: the run store, the graph of jobs and the scheduler |
| 12 | Steps 2 to 4: slices, lending idle slots, dead machines |
| 8 | Steps 5 to 7: logs, fresh machines, secrets and forks |
| 12 | Steps 8 to 10: the policy service, digests and rollbacks |
| 3 | Step 11: a deploy step that lands late |

Don't open with arithmetic. Give the slots busy at peak and the size of a burst, then do each sum where it decides something.

Expect a push on one of these, each answered under Go deeper. A scheduler dies mid-burst, a team splits in two, the approver is away, a rollback meets a changed table, or teams share a build cache.

What each level should show:

{{levels}}

## Recap {#recap}

1. A push becomes a graph of jobs in a run store, with a scheduler and a queue.
2. A burst: a slice per team, then idle slots lent to whoever is furthest under its share.
3. A dead machine: a lease kept alive by heartbeats, and results only for the current attempt.
4. Logs: a live stream to read, stored in chunks in object storage.
5. A leftover process: a fresh virtual machine per job, booted ahead.
6. A stranger's fork: secrets only through a broker, by token, and a pool with no route to it.
7. A skipped check: a policy service outside the pipeline, and an audit log.
8. A push after approval: approvals and checks name a digest.
9. A bad build: stages, a health check, and pinned last good builds.
10. A late deploy write: each step says what to run, and claims carry numbers.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### The scheduler fails over mid-burst {#failover}

The scheduler keeps two things in memory: each team's count of slots held, and a lease for every running job. A standby, a second scheduler kept ready, waits beside it. If the scheduler dies, the standby takes over with an empty memory.

So it rebuilds before it picks. It reads every running job from the run store, and counts slots held per team. It gives every running job a fresh lease, starting now, so no job is taken back because the old timers were lost.

{{figure: failover}}

Only then does it hand out slots. Picking first, it would see Search holding nothing, and lend Search even more.

The old scheduler may only have stalled. Woken, it would hear no heartbeats and queue healthy jobs again. So each scheduler gets a rising number when it takes over, and the run store refuses an older one's writes: a fencing token again.

### Bending the shares {#fair-share-limits}

A team twice the size can get a weight of two, so it's promised twice the slots. And a team can't split itself in two for two shares: team ids come from the company's directory, not from the pipeline file.

A cap on queued jobs guards against a runaway script. Set it high, and refuse new jobs with a clear reason, never drop them.

A small reserve, a few slots kept free, lets a returning team's first few jobs start at once. An urgent fix can jump the queue, but only its own team's, and it still counts against that team's share.

### The trigger dies after writing {#trigger-crash}

The source host resends a push it got no answer for. Each delivery has an id, and the run store keeps one pipeline per id, so a second copy stops.

If the trigger dies after writing the pipeline but before queueing, the run store still holds it. A repair job runs every minute and queues ready jobs that are on no queue.

### Releasing when the gate can't answer {#emergency-release}

When Lena is away, a list of approvers in the policy covers it: anyone on it who isn't the author can approve.

If the policy service is down, rollbacks still go, since they never ask it. A new release needs a break-glass path, an emergency way past the usual rule: two named people sign it together. It's slow on purpose, and the audit log marks it for review.

### Rolling back past a database change {#schema-rollback}

Say Priya's build drops a column from a table in checkout's database. The last good build may not run against the changed table.

So a build that changes a table must leave it readable by the last good build. Add first, and remove later: one release adds the new column and writes both. A later release, once the old build can't come back, drops the old column.

### Caching builds across teams {#build-cache}

Many jobs build the same library from the same code. A build cache keeps the output under a digest of the exact inputs: code, tools and settings. A job with matching inputs fetches it instead.

Trusted jobs may write to the cache; untrusted jobs may only read. Otherwise Max's fork could plant a poisoned output under a key Priya's build will later fetch.

### Several regions {#regions}

Each region keeps a trusted and an untrusted pool, and counts shares on its own. A team's jobs stay in one region unless it fills up. There's still one policy and one audit log; each region may keep a copy of the policy, but every answer lands in that one log.

### What breaks first, and what to watch {#breaks-first}

Alert when a team under its share waits long. Watch ready machines at peak, since jobs pay the boot when they run out. Watch log ingest against the log service's limit.

Watch the share of jobs from forks, which fill only the untrusted pool. A burst of refusals from the policy service usually means a broken check, not bad builds.
