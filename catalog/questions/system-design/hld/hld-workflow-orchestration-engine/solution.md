## The question {#question}

A business runs long processes made of steps, such as filling an order or approving a loan. A step may call another service, or wait days for a person. A process must never skip a step or run one out of order, and a payment step must never run twice.

Design the engine that runs them. Say how a workflow is defined and started, and how its progress survives a restart. Say how failed steps are retried or undone, and how many workflows share the engine without getting in each other's way. And say how operators, the staff who look after the engine, see where each one is stuck.

We'll follow one order through the whole design. Tidewater, a small shop that sells handmade lamps, is one tenant of our engine: one of the businesses that share it. Mira orders a lamp. Her order is a workflow of five steps: reserve the lamp, charge her card, wait for Priya in the workshop to say it's packed, book a courier, then email Mira.

{{figure: question}}

Here's one problem to keep in mind. A worker, a machine that runs a step's code, charges Mira's card, and the payment provider takes the money. Then the worker's machine dies before it can say so, as {{fig:lost-report}} shows.

Does Mira pay once or twice? Step 7 answers it.

{{figure: lost-report@case}}

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| How many workflows, and how long does each live? | About {{workflows_per_day}} start, each with about {{steps_per_workflow}}. Many wait on people, so an average one stays open {{lifetime_days}}. |
| What is a step, and whose code runs it? | A call to another service, a wait for a person, or a timer. Step code belongs to the business, and runs on worker machines it owns. |
| Which steps are dangerous? | Payment steps. The provider takes a request key, and remembers it for {{dedupe_window_h}}. A card must never be charged twice. |
| What happens when a step fails? | Retry with a growing delay. If it still can't succeed, undo the earlier steps that have an undo. |
| Who shares the engine? | Thousands of tenants. Some send big batches of short workflows, service calls with no waits. One tenant's burst must not slow the others. |
| What do operators need? | Find a workflow, see its path and where it's stuck, and retry, cancel or signal it. |
| Across regions? | One region for now. Say what you'd change. |

So the engine runs each workflow's steps in order, and keeps progress through any restart. It charges a card once, retries or undoes what fails, keeps tenants apart, and shows operators what's stuck.

A step hands over to the next in well under a second. Waits last minutes to days.

We're not building the visual designer, a full workflow language, billing or failover across regions. The payment provider is someone else's design.

## The numbers that matter {#numbers}

Four numbers decide this design. Each comes back in the step it decides. A commit, used below, is a group of writes that a database saves all together or not at all.

| Number | Where it comes from | What it decides |
|---|---|---|
| {{peak_commit_rate}} | every step's commits, in the busiest hour | how many parts the store is split into; counting workflows alone wouldn't say |
| {{pending_timers}} | half of all open workflows wait on someone | a wait and its deadline must cost a row, never a worker |
| {{lost_reports}} | payment calls whose report is lost after the charge | a double charge would happen daily, so a payment needs a key |
| {{burst_over_capacity}} | one tenant's busiest hour, on top of our own | each tenant needs a limit |

## Step 1: Run a workflow's steps in order {#in-order}

Mira's order must reserve the lamp, charge the card, wait for Priya, book the courier and email Mira, in that order. The code for each step runs on Tidewater's own machines, not ours.

> Think first: Mira's order has five steps, and the code for each runs on Tidewater's machines. What's the least we need to run them in order?

Start with a definition: the steps, in order. Tidewater writes it once. A workflow is one run of a definition with its own input, and Mira's order is one.

An engine walks the definition. It puts the next step on a **task queue**: a line of work that workers take from. Tidewater has its own queue for each kind of step, and only its workers take from those.

A worker takes reserve-lamp, runs Tidewater's code, and reports back: lamp reserved. Only then does the engine queue charge-card. So no step runs early, and none is skipped.

{{figure: order-steps}}

A wait is different, because nothing runs while Priya packs. The engine notes "waiting for packed", and sends nothing. When Priya presses Packed in the workshop's app, the app tells the engine, and it queues book-courier. {{fig:order-steps}} walks through all three.

Why not run the whole order as one program on a worker? Then a worker is held for the days Priya takes, and the engine can't see where the order is, or stop it.

The weak spot is where the order lives. Everything the engine knows about Mira's order is in its memory. When the engine restarts, every workflow it held is gone, and nobody can say which steps already ran.

## Step 2: Keep progress through a restart {#restart}

The engine runs on several machines, which we call nodes. Node A restarts while Mira's order waits for Priya, along with thousands of others. Its memory is gone.

> Think first: Node A restarts while thousands of orders wait. What must have been saved, and where, for another node to carry on?

Here are three ways to keep it.

| Option | Verdict |
|---|---|
| Keep each workflow in the engine's memory | Breaks: a restart loses it |
| One row per workflow with its current step, overwritten each time | Works at a cost: it survives a restart, but the path is lost, and nothing says which tries were made |
| A list of what happened, only ever added to | Our pick |

So each workflow gets a history: a list of what happened, kept in the history store, a database that saves it on disk. A row is only ever added, never changed, and the rows are numbered from the first. {{fig:order-record}} shows Mira's.

{{figure: order-record@rows}}

The state is never saved on its own. It's read from the history: "lamp reserved" then "charge-card scheduled" means the charge is next. Keeping a list of events and reading the state from it is **event sourcing**. Any node can read Mira's history, rebuild her order, and carry on.

{{figure: order-record@rebuild}}

The queue can't hold the state either. A waiting order has nothing on the queue, and a task a worker took leaves no trace there.

Starting works the same way. A start is saved as the history's first row before the caller, here Tidewater's shop, gets the workflow id back. So a caller holding an id always has a saved workflow.

A start also carries a start key from the shop, such as Mira's order number. The store keeps one unique row per start key. So a start sent twice, because the first reply got lost, makes one workflow.

We pay in storage, since every row is kept, and in time to rebuild a long history. Go deeper sizes both.

One gap is left. When lamp reserved comes in, the engine saves it, then puts charge-card on the queue. That's two writes.

## Step 3: Never lose the next step {#crash-gap}

Node A saves lamp reserved, then dies before it puts charge-card on the queue. The history says the lamp is reserved. Nothing is queued, so Mira's order waits for ever, and no screen shows anything wrong.

{{figure: save-and-send@crash}}

> Think first: Node A saved lamp reserved and died before queuing the charge. What does Mira's order do after the restart?

Nothing, and that's the problem. Swapping the two writes doesn't help. Queue first, then save, and a crash between them runs the charge while the history doesn't know. After the restart, the charge is queued again, and runs twice.

Could a restarted node look for what's missing? It would rebuild every open workflow, {{open_workflows}}, after each restart. And it couldn't tell whether a send happened before the crash, so it would send again, and some steps would run twice.

The fix is one commit. The engine saves "lamp reserved", "charge-card scheduled" and a row in a tasks table, all together. A relay, a small loop that runs beside the engine, reads new task rows, puts them on the queue, and marks them sent. A table of messages, saved in the same commit as the change and sent by a relay, is an **outbox**.

{{figure: save-and-send@fixed}}

Now walk the crash again. If Node A dies after the commit, the task row is saved, and the relay sends it. If it dies before, nothing is saved, and nothing is lost either.

That's because a worker repeats its report until the engine says it has it. So Worker 1, which reserved the lamp, sends lamp reserved again, and the next node saves it.

The relay can still send a task and die before marking it sent. So a step may be queued twice. The engine saves the first report and drops the second, because that step is already done. At worst the step itself runs twice, and Step 6 comes back to that.

Every step now costs commits. How many can one store take?

## Step 4: Carry every step's commits {#commit-load}

Each step makes {{commits_per_step}}. One saves "taken" when a worker takes the step. The other saves its result, with the next task.

> Think first: How many commits a second does the store take at peak, and what can one store take?

Count them. {{workflows_per_day}} start, each with {{steps_per_workflow}}, at two commits a step.

The busiest hour is {{peak_factor}} the average, so that's {{peak_commit_rate}}. One database takes about {{shard_commits}}, as {{fig:commit-bars}} draws to scale.

{{figure: commit-bars}}

So split the store. Each part is a **shard**: a separate database holding some of the workflows. A workflow goes to a shard by a hash of its id, a number worked out from the id that spreads ids evenly.

All of Mira's rows sit in one shard, and that matters. One commit can then hold her event and her task. Spread one workflow's rows over shards, and a step's writes would span two databases, which is no longer one commit.

We plan each shard at {{target_util}} of what it takes, so a slow moment isn't an outage.

{{shards_needed}} carry the peak at that share. One more, for slack, makes {{shards}}, which together take {{capacity}}.

A dead disk mustn't lose workflows either. So each shard has a standby on another machine, and a commit counts only once the standby has it too.

The workflow id is made from the tenant and the start key. So a start sent twice lands on the same shard, where Step 2's unique row refuses it. A random id would send the repeat to another shard, and make a second order.

One engine node owns each shard, and every write for its workflows goes through it. We call it the shard's owner. One writer per shard means its writes rarely clash. And the owner can keep recent workflows in memory, instead of reading their histories each time.

A small membership service, a few machines that agree on which nodes are alive, keeps the map of owners for everyone to read. The relay's "sent" marks are written a batch at a time, so they add little.

The risk is in the moves. When a node dies, the membership service hands its shards to another, and for a moment the old one may not know.

## Step 5: Stop two nodes moving one workflow {#two-owners}

Node A stalls for ten seconds, just as Worker 1 reports lamp reserved. Its shard moves to Node B. Worker 1 repeats its report to Node B, which saves lamp reserved and schedules charge-card. Then Node A wakes, still sure it owns Mira's order, and saves them too.

{{figure: slow-node@clash}}

Now charge-card is scheduled twice, and Mira's card could be charged twice.

> Think first: Node A and Node B both believe they own Mira's order, and both add the next row. What does the store do?

Trusting the owner isn't enough, since a stalled node can't know it lost the shard. A lock with a time limit has the same flaw. It runs out during the stall, and the node wakes still thinking it holds it.

So the store checks. Every append says the row number it expects to add: "this is row 4". The store takes it only if row 4 doesn't exist yet, in the same commit. Each write saying what it expects to find, and being refused if that has changed, is **optimistic concurrency**.

```sql
-- Node A's commit, after Node B's
BEGIN;
INSERT INTO history (workflow_id, row_no, event) VALUES
  ('mira-order', 4, 'lamp reserved'),
  ('mira-order', 5, 'charge-card scheduled');
INSERT INTO tasks (workflow_id, row_no, step, try_no) VALUES
  ('mira-order', 5, 'charge-card', 1);
COMMIT;
-- (workflow_id, row_no) is unique, and row 4 exists,
-- so the insert fails, and the engine rolls back the whole commit
```

{{figure: slow-node@refused}}

A refused writer reads the history again, and decides again. If the step is done, it does nothing. If something else took the row, such as a signal, it saves at the next free row. Here Node A finds rows 4 and 5 there, does nothing, and sees the shard has moved, so it lets go.

Every commit that changes a workflow holds an append: a worker taking a step, a result, a retry. So this one check guards them all. The relay's "sent" mark is the one write outside it, and a stale one only sends a task twice, which Step 3 already allows.

Refusals are rare, and cost one more read. The engine is safe now, but a worker can die too, holding a step.

## Step 6: Notice a worker that died {#dead-worker}

Worker 1 takes book-courier off the queue, and its machine dies. The task is gone from the queue. No report comes, and Mira's order waits for ever.

> Think first: Worker 1 took book-courier and died. How does the engine find out, and what happens to the step?

Waiting for the worker to come back doesn't work, because a dead machine never does. A fixed time limit on every step works, at a cost. It must be longer than the slowest step, so a dead worker on a fast step is noticed late.

Instead, give the worker a **lease**: a claim on the task that lasts a short time and must be renewed. When Worker 1 takes book-courier, the owner saves "taken by Worker 1, try 1". The claim ends {{claim_s}} on, by the owner's clock, so one clock decides.

While it runs, Worker 1 sends a heartbeat, a small "still working" message, every {{heartbeat_s}}. Each heartbeat pushes the claim on. Heartbeats change only the owner's memory, never the store, so they cost no commits.

{{figure: worker-dies@work}}

A claim lasts {{missed_beats}}, so a worker can miss two and keep its task. If the heartbeats stop for good, the claim runs out. Then the owner saves "try 1 timed out" and a new task for try 2, in one commit, and the relay sends it.

While the step is open, a success from any try counts. Once the step is done, any later report is dropped.

{{figure: worker-dies@again}}

A worker can also die after taking the task, before its claim is saved. Then there's no claim to run out, and the task row is already marked sent. So the commit that schedules a step also saves a take-by deadline, a row with a due time. If no claim is saved by then, the owner sends the task again.

The owner can die too. The node that takes its shard knows nothing of the heartbeats, so it gives every running claim a fresh full length by its own clock. Only about {{in_flight}} are running at once, so that's cheap. A worker that died meanwhile is noticed one claim later.

So a step can now run twice. A worker that was only slow may finish after its step was handed out again. Or a worker may do the work, and die before its report.

Reserving the lamp twice for the same order is harmless, if the stock service, which tracks Tidewater's lamps, knows the order. Charging the card is not. That brings back the problem from the start.

## Step 7: Charge Mira's card once {#card-charge}

Worker 1 charged Mira's card and died before it reported. The claim runs out, and Worker 2 takes try 2. It charges her again, and Mira pays twice.

This isn't rare. Of {{payment_calls}}, about {{lost_reports}} lose their report after the call.

> Think first: Worker 1 charged the card and died before reporting. What could the retry send so Mira pays once?

The history can't help, because the charge happened at the provider and the history never heard of it. A lock the worker holds while it charges has Step 5's flaw: it times out, and lets the second worker in.

So let the provider recognise the retry. Every try sends the same request key, an **idempotency key**: a key sent with a request, so a repeat of it changes nothing. Ours is the workflow id and the row where the step was scheduled: Mira's order, row 5. Try 2's task keeps that row, so it sends the same key.

The provider remembers the key for {{dedupe_window_h}}. On a second request with the same key, it returns the first answer, and charges nothing.

{{figure: lost-report@retry}}

So when Worker 2 sends the same key, the provider answers as before: charged. The engine saves card charged, and Mira pays once. Had Worker 1 only been slow, the first report to arrive would count, and the other is dropped.

Why the row, and not just the step's name? A workflow can run a step more than once, in a loop. Each time round is scheduled at a new row, so it gets a new key, while every try of it shares one.

The key only works while the provider remembers it. So the engine schedules no new try after {{retry_max_h}}, counted from the first, as {{fig:retry-window}} shows.

{{figure: retry-window}}

A task can still sit in a queue, or be held back, past that. So each task carries a time not to call after, well inside the provider's memory. A worker that gets it later doesn't charge. It asks the provider whether the key was used, and reports what it hears.

Steps are handed out at least once, then, and the key makes running one twice change nothing. In return, the other side must take a key. A step still failing after {{retry_max_h}} goes to an operator, who checks the provider before trying again. Go deeper covers a service that takes no key.

## Step 8: Wait days for a person {#long-wait}

Charging is safe now. Next, Priya goes on holiday and never presses Packed. Nothing ever ends Mira's wait, and her money is held. Tidewater wants a wait to give up after five days.

> Think first: Priya may never press Packed. What ends Mira's wait after five days, and where does that deadline live?

An alarm in the owner's memory would die with the next restart or shard move. A worker, or a thread (one line of work inside a program), asleep for five days survives nothing either. And there are many waits: {{pending_timers}} at once, against {{in_flight}} running. Holding a thread for each would take thousands of times the machines that do the work.

{{figure: wait-two-ways@held}}

So a deadline is a row, not an alarm, just like Step 6's take-by deadline. The commit that saves "waiting for packed" also adds a timer row: give up at this time, five days on. A deadline saved as a row is a **durable timer**.

The shard's owner scans its timer rows by due time, and fires each one that's due: it adds the rows that deadline calls for. A restarted owner just scans again.

{{figure: wait-two-ways@parked}}

Priya's press of Packed is a signal: a message to a running workflow. It goes to Mira's owner, like a report. Either the signal or the timer adds the next rows, with the row number it expects. The commit that ends the wait also deletes the timer row.

Now say both come at once: Priya presses Packed just as the five days run out. The signal saves row 9, "packed", first, and deletes the timer row.

The timer's save, "gave up", is also row 9, so it's refused. It reads again, sees the wait is over, and does nothing. Mira's order moves on once.

{{figure: both-at-once}}

Outages leave a mark here. When a shard comes back, many timers are due at once. They fire at a set rate, so a deadline can be acted on a little late.

Waits are cheap now. What about a step that never succeeds?

## Step 9: Undo a workflow that can't finish {#cant-finish}

book-courier fails: the courier refuses Mira's address. But the lamp is reserved, and her card is charged.

> Think first: The courier refuses Mira's address for good. The lamp is reserved and her card is charged. What now?

First, retry. Many failures pass: a service is busy, or a call times out.

> Know first: backoff means waiting longer after each failed try, say twice as long, with a little randomness. Then a struggling service isn't hit by every retry at once.

Each delay is a timer row, so a retry survives a restart too. A definite refusal, such as "address refused", ends the tries. The courier won't change its mind, and retrying for ever would hold Mira's money.

Rolling it all back in one commit isn't possible. The stock and the card live in other services, and no commit spans them. So undo each step that has an undo, newest first: refund the card, then release the lamp. Then email Mira that her order couldn't ship.

A chain of steps, each with an undo that runs in reverse when the chain can't finish, is a **saga**.

{{figure: courier-fails}}

Newest first undoes what came later before what it was built on. The lamp goes back on sale only once Mira's money is back. Steps that can't be undone, like an email, go last in the definition, after every step that might fail.

One commit records the failure and plans the undo. Each undo step is queued only when the one before it is done, and each has its own request key, like any step. Run them all at once, and the lamp could be released before the refund, and a failure halfway would leave no clear state.

Undo only after a definite no. Say charge-card had timed out on its last try, so the charge may have gone through. Then the engine asks the provider about the request key, or parks the order for an operator. It never guesses.

An undo can fail too: the refund is refused because the charge is too old. Then the workflow stops in a clear "undo failed" state. It goes to an operator, with the failed step and its error.

## Step 10: Keep one tenant's burst to itself {#tenant-burst}

So far, Mira's order has had the engine to itself. At nine one morning, Kestrel, a much bigger tenant, starts {{burst_workflows}} in an hour. They're short, service calls with no waits, so all their steps fall in that hour.

On top of our usual peak, that needs {{burst_load}}. That's {{burst_over_capacity}} what all our shards take flat out, {{full_capacity}}.

{{figure: burst@load}}

> Think first: Kestrel starts {{burst_workflows}} in an hour. What happens to Tidewater, and what may Kestrel use?

Kestrel's workflows are spread over every shard by their ids, so every shard gets more commits than it can take. Commits slow down, and task rows pile up unsent. Each shard's relay sends them in the order they were written, so Mira's next step waits behind a long line of Kestrel's. Tidewater's workers sit idle, with nothing reaching their queue.

{{figure: tenant-turns@line}}

Adding shards when the load grows would work, but it's a plan sized for one tenant's worst hour, and the others still wait while it grows.

Instead, give each tenant a **tenant quota**: a limit on what it may use, here in commits a second. Kestrel's is {{tenant_limit}}. Most commits come from steps, not starts, so the limit holds in two places.

- The gateway, the front door that checks who each caller is, turns the limit into starts, since each start brings two commits per step. It refuses starts past that with a clear "try later".
- Each shard holds a share of every tenant's limit. Kestrel's task rows past its share wait in the store, unsent, so its commits come at that pace.

The gateway alone isn't enough, because a workflow it let in keeps bringing commits until it ends.

And each shard's relay reads its task rows in turns by tenant. So Mira's task goes out after one of Kestrel's, not after millions.

{{figure: tenant-turns@turns}}

All tenants' limits add up to more than we have, since few burst at once. When many do, the turns share each shard fairly among them. With the limit, the shards stay near plan, as {{fig:burst}} shows.

{{figure: burst@limit}}

Kestrel bears the cost. Its batch takes {{burst_hours}} instead of one, and every refused start says why.

## Step 11: Show operators what's stuck {#stuck}

A workflow is stuck when it waits on something that won't come by itself: its retries are used up, an undo failed, or a deadline passed. Waiting for Priya is normal.

Thousands are stuck at any time, spread over every shard. An operator must find them, see why, and act.

> Think first: Thousands of workflows are stuck somewhere in every shard. How does an operator find them, and what may they do?

Searching the history store itself means asking all {{shards}} on every search, on the databases that run the steps. Even with an index on state in each shard, grouping {{open_workflows}} by step and error adds load where commits matter most. The logs don't group anything, or say which workflow waits on what.

Instead, each shard feeds a search index from its change log, the database's own record of commits in order. The feed saves how far it has read, and starts from there after a restart, so no commit is missed. The index keeps each workflow's highest row number, and ignores an older update.

This copy, kept for finding workflows, is a **visibility index**. Operators search it by tenant, state, step and error. Stuck workflows show up grouped: thousands stuck at book-courier with "address refused" is one line, as {{fig:stuck-view}} shows.

{{figure: stuck-view}}

Every action, retry, cancel or signal, goes to the engine, and is decided against the history, never the index. The index is seconds behind, so an operator may retry a workflow that just moved on. The engine sees that in the history, and does nothing.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mira's order starting and charging her card.

{{figure: flow-step}}

1. Tidewater's shop calls start with Mira's order and a start key. The gateway checks Tidewater's limit.
2. Mira's shard owner adds started and reserve-lamp scheduled, with a task row, in one commit, and returns the workflow id.
3. The relay puts reserve-lamp on Tidewater's queue. Worker 1 takes it, and the owner saves the claim. Worker 1 reserves the lamp and reports.
4. The owner adds lamp reserved and charge-card scheduled, with a task row, in one commit. Each append says the row number it expects.
5. A worker takes charge-card, sends the provider the charge's request key, and reports card charged. The owner saves it, and plans the wait.

The second is Priya packing the lamp.

{{figure: flow-wait}}

1. The owner adds waiting for packed and a timer row in one commit, then holds nothing.
2. Two days later, Priya presses Packed. The signal reaches Mira's owner.
3. The owner adds packed and book-courier scheduled, and deletes the timer row, in one commit.
4. A worker books the courier, then another emails Mira, and the owner adds completed.
5. The feed carries the new rows to the index, where an operator would see the order done.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what happens when each machine dies, and the payment. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many, how long, which steps are dangerous, who shares the engine |
| 8 | Steps 1 to 3: steps in order, a history of what happened, one commit for the event and the next task |
| 10 | Steps 4 and 5: commits per step, shards, two owners |
| 12 | Steps 6 to 8: a dead worker, the card, long waits |
| 10 | Steps 9 to 11: undo, one tenant's burst, operators |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the commits against one database, the waits against the steps running, and one tenant's burst against the shards.

Expect a push on one of these. Each is answered under Go deeper.

- How long can one workflow's history get?
- How do you change a definition while orders are running?
- What if Packed arrives before the wait, or twice?
- A service takes no key. How do you call it safely?
- What changes with two regions?

What each level should show:

{{levels}}

## Recap {#recap}

We started with an engine that walked a definition in memory, and broke it at every step. Each fix lives somewhere on the final map.

1. A restart: keep a history of what happened, and read the state from it.
2. A crash between two writes: the event and the next task in one commit, sent by a relay.
3. Too many commits for one database: shards by workflow id, each with a standby and one owner.
4. Two owners: every append says the row number it expects.
5. A dead worker: a claim kept alive by heartbeats, and a new try when it runs out.
6. A charge whose report is lost: the same request key on every try, inside the provider's memory.
7. Waits of days: a row and a timer row, never a worker.
8. A step that can't succeed: retry, then undo newest first.
9. One tenant's burst: a limit at the gateway and the shards, and tasks sent in turns.
10. Operators: an index fed from the history, with actions decided against the history.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A workflow with a very long history {#long-history}

A finished order has {{steps_per_workflow}}, and each step adds {{events_per_step}} to its history, about {{history_bytes}} in all. We keep finished histories {{retention_days}}, which comes to {{hot_storage}}. After that they move to cheap storage, where an operator can still read them.

Rebuilding a history is fast for an order like Mira's. But a workflow that loops, such as one that checks a parcel every hour for months, keeps growing. Rebuilding {{max_history}} takes about {{replay_s}}, and that's every time its owner loads it.

So the owner keeps recent workflows' state in memory, and reads the history only after a move. And a history has a cap. Near it, the workflow ends this run and starts a new one, carrying its state over as the new run's input.

The new run gets the next run number, and its rows start again from one. So the run number joins the workflow id in the history's unique key, and in every request key. Without it, row 5 of the new run would reuse an old key, and the provider would return the old answer instead of charging.

{{figure: long-history}}

### Changing a definition while workflows run {#new-version}

A definition has versions. Tidewater's start call names the definition and its input, and the engine notes the version in the first row. Each workflow keeps the version it started with, so its history is always read against the steps that made it.

A new version applies to new starts. Moving a running workflow to a new version needs an explicit step, because its old rows must still make sense. Most teams let old orders finish on the old version, and retire it when none are left.

### Signals, cancels and branches {#signals}

A signal can come before its wait. Say Priya packs the lamp while the card is still being charged. The signal is saved as a row whenever it comes. When the engine reaches the wait, it reads the history first, finds "packed", and goes straight on.

Priya may press Packed twice. Each press carries a signal id, and the owner saves a signal only if its id isn't in the history yet.

A cancel can come while a step is running. It's saved as a row, so no new step is scheduled. The running step's report is still saved, since the work happened. Then the undo steps run, as in Step 9.

Some steps can run side by side, such as booking the courier while the receipt is printed. The engine schedules both in one commit, and each report adds its own row. A join, the point where the two branches meet, waits until the history holds both results, then schedules the next step.

### A service that takes no key {#no-key}

Some services can't recognise a repeat. Then we keep our own record. Before the call, the worker saves "about to call" with the step's key. After it, the worker saves the answer.

A retry that finds "about to call" with no answer doesn't call again. It asks the service whether the first call happened, using whatever the service offers: an order number, a search by amount and time. If the service can't say, the step goes to a person, since a rare check by hand costs less than a double payment.

### Firing millions of timers {#timers-at-scale}

Each shard keeps its timer rows sorted by due time. Its owner reads the next few, and sleeps until the first is due. A new timer due sooner, such as a short retry delay, wakes it early. Then it fires what's due, and reads again.

Only the owner fires its shard's timers, so a timer fires once, and the row number check guards it anyway.

After an outage, many timers are due at once. The owner fires them at a set rate, the oldest first, so the shard isn't flooded. A deadline is then late by minutes, not missed.

A signal may come after its wait gave up. The history already says "gave up", so the signal is saved but changes nothing. The definition says whether a late signal should restart anything.

### Running in two regions {#regions}

Each workflow has a home region, and only that region writes its history. There are two ways to copy it to the other region.

Copy each commit before calling it saved. Then a failover loses nothing a worker or caller was told was saved. The price is a round trip between regions on every commit, which still fits a hand-over well under a second.

Or copy a little behind. Commits stay fast, but a failover loses the newest rows, even ones already acknowledged, and nobody repeats those. A lost start breaks Step 2's promise. Rows saved again at new numbers give a payment a new key, and a second charge.

So with copies behind, the old region must be cut off before the other takes over, and payments near the failover are checked against the provider's records. We'd pick copying before the commit.

Then a **fencing token** keeps the old owner out: a number that goes up each time ownership moves. Every commit carries it, and the stores in both regions refuse an old one.

### What breaks first as load grows {#breaks-first}

| What | How it shows | What we do |
|---|---|---|
| One shard under a burst | its commit time climbs | lower that tenant's share on it |
| Growth past the shards | every shard's commit time climbs | hash ids into many small fixed parts from the start, several per database, and move whole parts to new databases, so no id changes part |
| The index falls behind | the feed's place lags the newest commit | more index writers, each keeping the highest row; actions still go to the history |
| Timers after an outage | many due at once | fire at a set rate, oldest first |
| A slow payment provider | claims run out, and tries pile up | fewer tries at once for that step, so its retries don't add to the load |
| Long histories | rebuilds take longer | the cap, and a new run |

### Other ways {#other-ways}

Some engines let a team write a workflow as ordinary code. The engine saves each step's result. After a restart, it runs the code again from the top, feeding back the saved results instead of calling services. It reads well, but the code must make the same choices every time it runs.

Others need no engine: services react to each other's events. That's **choreography**. It suits short chains. With a five-step order and a five-day wait, nobody can see where an order is, or who should undo what, so an engine earns its place.
