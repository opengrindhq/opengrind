## The question {#question}

A shop puts a job in a queue for every sale. Worker machines read the queue and do the jobs. Workers come and go, and some die halfway through a job. Design the part that decides which worker does what, so that every job counts once, none is skipped, and the work is shared evenly.

{{figure: question}}

Here's the problem to keep in mind. Nadia buys a kettle and earns 40 points on top of her 500. Worker A takes that job, and freezes before finishing it. It looks dead, so Worker B is given the job and adds the 40.

Then A wakes up, and adds 40 more. {{fig:question}} shows the result: Nadia has 580 points, and should have 540. Both workers followed the rules, and nothing reported an error. Step 5 fixes it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a job do? | Most change a customer's points in our own database. A few also call a partner company, such as one that issues gift cards. |
| Must jobs run in order? | For one customer, yes. Points must be added before they're spent. Between customers, any order. |
| Is the queue ours to change? | It exists, and it's safe on disk. We choose how many parts it has. Each part keeps its jobs in order, for {{queue_days}}. It doesn't track who reads it. |
| How long may jobs wait when a machine dies? | They should be moving again within {{promise_s}}. |
| How often do workers come and go? | Some are added at busy hours and taken away after. All of them restart for every new version. |
| Can one purchase be added twice? | Yes, when the shop sends it again after an error. It carries the same job id both times. |

So we're building the layer that gives each part of the queue one owner. It moves a part when its owner dies, freezes or gets stuck. It shares the work evenly, and shows whether it is even.

We're not building the queue itself. We won't run one customer's jobs in parallel, and we don't start or stop machines. We only say when more are needed.

## The numbers that matter {#numbers}

Three numbers decide the design.

- The busy hour brings {{peak_jobs}}. That's eight times what one worker can do, so the queue must be shared.
- One job takes about {{job_ms}}, and a customer's jobs run one after another. That caps how fast any one part of the queue can go.
- A dead worker's jobs must move again within {{promise_s}}. That sets how long we can wait before we give a silent worker's jobs away.

{{all-numbers}}

## Step 1: Do each job once with one worker {#one-worker}

One worker adds 40 points to Nadia for job 118. Its machine stops before it notes that the job is done. It restarts, reads job 118 again, and adds 40 more.

> Think first: The worker adds Nadia's points, then saves that job 118 is done. What if it stops between the two?

So even one worker can count a job twice. It reads the jobs in order, and has to remember where it is. What it remembers is its **offset**: the number of the next job to do. After job 118, the offset is 119.

{{figure: crash-gap}}

The points and the offset are two saves, one after the other. If the points go first, a crash in between adds the 40 twice. If the offset goes first, Nadia never gets them. No order is safe.

So keep the offset in the same database as the points, and save both in one transaction. That's a group of changes that the database saves all together, or not at all.

```sql
BEGIN;
UPDATE offsets   SET next_job = 119;
UPDATE customers SET points = points + 40 WHERE id = 'nadia';
COMMIT;
```

After any crash, the worker reads the offset and carries on from there. If it crashed before the save, the job is done again from the start, and nothing of the first try is left.

We could save the id of every finished job instead, and skip repeats. But that list grows with every job, and one offset says the same thing.

The cost is that the offset must live beside the results. Telling the queue that a job is done can't give us this, because that's a second save in a second place.

Even running several jobs at once, one worker does {{worker_rate}}. We need many.

## Step 2: Split the queue between workers {#split}

The busy hour brings {{peak_jobs}}, and one worker does {{worker_rate}}. Yet if two workers simply read the same queue, both do job 118.

> Think first: We need many workers on one queue. How do we share it out, so no two do the same job and Nadia's jobs stay in order?

One way is to let every worker take the next free job, and mark it as taken. No job is taken twice if each claim is one step that can't be split. But Nadia's "earn 40" and "spend 300" can then run at the same moment, on two workers, and the spend may come first.

So split the queue by customer. A hash, which turns her customer id into a number that always comes out the same, picks a **partition**: one part of the queue, with its own jobs in order. All of Nadia's jobs land in partition 5.

{{figure: by-customer}}

Each partition has its own offset and one owner. An owner does a partition's jobs one after another, so Nadia's stay in order.

How many partitions? A partition's jobs run one at a time, at {{job_ms}} each. So one partition can do at most {{partition_limit}}, and the peak needs at least {{min_partitions}}.

We make {{partitions}}, three times as many. At the peak each one is then about a third full, which leaves room to catch up after a stop.

A worker owns several partitions, and runs {{runs_at_once}} at once, each from a different partition. That's where its {{worker_rate}} comes from.

We let a worker be {{target_fill}} busy at the peak, so we need {{workers}}. One can die, and the rest still cope. Each owns ten partitions.

Why not one partition for each worker? Then a worker that joins has nothing to take. And when one dies, somebody's work doubles.

There are two costs. A very busy customer can't be spread over workers. And the number of partitions is hard to change later, because changing it moves customers.

For now, each worker's settings say which partitions it owns.

## Step 3: Agree on who owns what {#one-plan}

Settings can't follow workers that come and go. So let each worker work out its own share, from the workers it can see. Then Worker C joins. Worker B has heard, and Worker A hasn't.

> Think first: Worker C joins. B knows and A doesn't yet. Each works out its own share. What happens to partition 5?

From here on, the pictures use 12 partitions and three or four workers. The real system has {{partitions}} and {{workers}}.

Say each worker divides a partition's number by how many workers it sees, and looks at the remainder: what is left over. Divide 5 by 2, and 1 is left. A sees two workers, so it takes the odd partitions. B and C see three, so they take every third.

{{figure: two-lists@own-lists}}

In {{fig:two-lists}}, partitions 3, 5, 9 and 11 have two owners. Partitions 4 and 10 have none. A and B both do Nadia's jobs, and nobody does partition 4's.

The lists agree again after a few seconds, but the harm is done. A cleverer rule doesn't help: on two different lists it still gives two answers.

So keep one plan, in one place. We add two parts:

- A **coordination store** is a small database that every worker reads and watches, such as etcd. It runs on three machines, so losing one loses nothing. Each worker signs in there.
- The **coordinator** is one process that reads the list of workers and writes the plan. For each partition, the plan names one owner.

{{figure: two-lists@one-plan}}

Workers could also claim partitions in the store themselves. That never gives a partition two owners. But nobody sees the whole, so they take from each other for a while before it's even.

The cost is one more process and one more store to keep alive. A worker may also hear of a change a moment late, and steps 5 and 8 deal with that.

The plan says A owns partition 5. If A dies, it still says so.

## Step 4: Take a dead worker's partitions back {#lease}

Worker A's machine loses power at 10:00. The plan says A owns partition 5, so Nadia's job waits for ever.

> Think first: Worker A's machine loses power. Who notices, after how long, and where does the next owner start?

A machine that loses power can't say goodbye, so the others must notice its silence. When a worker signs in, it gets a **lease**: a claim that runs out by itself unless its holder keeps renewing it. It lasts {{lease_s}}, by the store's own clock, and the worker renews it every {{renew_s}}. One lease covers all of a worker's partitions.

{{figure: silence}}

{{fig:silence}} adds up the longest wait:

1. A renews for the last time at 10:00:00, and then loses power. Its lease ends at 10:00:10.
2. The coordinator's next look comes within {{sweep_s}}. By 10:00:11 it has given A's partitions to the workers with the fewest. Partitions 1 and 5 go to B, and 3 and 7 to C.
3. B opens partition 5 and reads its offset, 118. That takes until 10:00:12.

That's {{takeover_s}} at most, inside the {{promise_s}} we promised. Nothing is skipped, because the offset only ever moved together with the work. The jobs that piled up are cleared in about {{catch_up_s}} more, since a partition runs at a third of its limit.

A may have died in the middle of a transaction. Its half-done changes then lock the offset's row: nobody else can change that row until the transaction ends. So the database ends any transaction left open for {{txn_limit_s}}, and the row is free long before B needs it.

Why not take the partitions at the first missed renewal? Because one lost message, or a short pause, would take ten partitions from a healthy worker. Our lease leaves room for three renewals, so one or two can go missing.

The cost is the wait. A shorter lease moves a dead worker's jobs sooner, and takes partitions from workers that only paused for a moment.

And a silent worker may not be dead.

## Step 5: Refuse the old owner's late write {#fence}

A wasn't dead. It froze with Nadia's job in hand, as a program can when its memory is cleaned up or its machine is overloaded. {{fig:late-write}} shows what happens next.

> Think first: Worker A wakes up with Nadia's job half done, and B has already finished it. What stops A's write?

{{figure: late-write}}

A adds the 40 again. It also sets the offset back to 119, far behind where B has got to.

Could A check its lease just before it writes? It can freeze between the check and the write. A longer lease doesn't help either: some freeze is always longer. A can't know that it's late, so the database has to know.

Number each turn. Every time the coordinator gives partition 5 to a worker, it raises the partition's **fencing token** by one: a number that says whose turn it is. It does both in the same step. A had 12, and B gets 13.

The offset's row in the points database holds the token too.

{{figure: guarded-row}}

B's first act is to open the partition. It writes its token on the row and reads the offset, in one update.

```sql
-- B opens partition 5
UPDATE offsets SET token = 13
WHERE partition = 5 AND token <= 13
RETURNING next_job;
```

`RETURNING` hands B the offset, 118. From then on, every transaction starts with that row, and goes on only if the token is still the worker's own. This is A's, when it wakes:

```sql
BEGIN;
UPDATE offsets SET next_job = 119
WHERE partition = 5 AND token = 12 AND next_job = 118;
-- no row matched: undo everything, and drop the partition
UPDATE customers SET points = points + 40 WHERE id = 'nadia';
COMMIT;
```

The row says 13 now, so A's first line finds no row to change. A undoes the whole transaction, drops the partition and reads the plan again. Nadia keeps her 540.

{{figure: late-write-refused}}

What if A froze in the middle of its transaction, holding the row? The database ended that transaction after {{txn_limit_s}}, so nothing of it counts. A job takes a hundredth of that, and a call to a partner is always made outside the transaction. So healthy work never meets the limit.

A needn't even be frozen. It may have lost its line to the coordination store, and still reach the points database. Then it can work until B opens the partition, and no longer. At worst, B waits {{txn_limit_s}} more for a transaction that A has just begun.

| Option | Verdict |
|---|---|
| Update only if the offset is still the one A read | Works at a cost: the points are safe, but A isn't told it lost the partition, so it works on beside B and both call partners |
| Save each job's id with the points, and refuse repeats | Works at a cost: the same trouble, and the ids pile up |
| Number each turn, and have the database refuse an old number | Our pick |

We keep the offset check as well. A worker that loses the database's answer may send a transaction again, and this stops it counting twice.

So the lease decides when to move on, and the token makes it safe, even when the lease was wrong. It works only where a store can compare the number in the same transaction as the work. Some jobs do something outside our database, where no token is checked.

## Step 6: Repeat an outside call safely {#outside}

Nadia swaps 300 points for a gift card. Worker B asks the partner for the card, gets it, and loses power before saving. Worker C takes partition 5, sees the job not done, and asks again. Now Nadia has two cards.

> Think first: B gets Nadia's gift card from the partner and dies before saving. C starts the same job. How does Nadia end up with one card?

A transaction can undo our own writes, but not a gift card. And C holds the newest token, so a token wouldn't stop it.

Could B save the offset before it calls? Then a crash in between leaves the job marked as done, and Nadia has no card at all.

Could a worker ask the partner first whether a card exists? A frozen B and a new owner C can both ask, both hear "no", and both order.

So every try sends the partner the same **idempotency key**: an id that tells it "this is the same request as before". We use the job's own id, which the shop gave it.

The points come first, or a card could go out that Nadia can't pay for. In one transaction, B puts 300 of her points on hold, under the job's id. If she has too few, nobody calls the partner.

{{figure: gift-card}}

C finds the points already on hold. The partner has seen the key, so it gives C the first card again, and makes no second one. Then C saves the card, spends the held points and moves the offset, in one transaction.

The job ran twice, and took effect once. That's the real promise of this design. We can't stop a job from running twice. We can stop it from counting twice.

It needs the partner's help: it must remember a key for as long as we may try again. Workers try a job for {{queue_days}} at most, as long as the queue keeps it. After that, a person asks the partner what it did. A partner that ignores keys leaves a choice for each kind of job: risk a second card, or stop and have a person check.

And partition 5 waits while the partner answers. So a call is cut off after {{job_limit_s}}, and tried again. Each worker also keeps {{call_slots}} just for calls, apart from the {{runs_at_once}} it runs at once. So a slow partner holds up only the partitions that wait for it.

Jobs now survive a worker leaving. What about one that joins?

## Step 7: Move few partitions when a worker joins {#few-moves}

A, B and C own four of the 12 partitions each. It gets busy, and Worker D joins. Dealing them all out again by remainder moves 7, and nearly all of them at our real size. D needs only 3.

> Think first: Worker D joins. Which partitions should move to it, and how many?

Every moved partition stops for a moment, so move as few as we can. The coordinator has the plan as it stands, so it starts from that.

Twelve partitions over four workers is three each. So A, B and C give up one each. Partitions 5, 8 and 12 go to D, and the other nine stay put. This is **sticky assignment**: start from who owns what now, and move only what has to move.

{{figure: joins}}

{{fig:joins}} compares three ways on the same 12 partitions. The coloured cells are the ones that changed hands.

The ring is consistent hashing. It puts workers and partitions at places on a circle, by a hash, and each partition belongs to the next worker round the circle. Three partitions move to D here too. But chance decides the shares: A ends up with two, and B with four.

Its strength is that nobody needs the old plan. Our coordinator keeps it, so we can be exact.

When a worker leaves, only its own partitions move, each to the worker with the fewest.

The cost is that the new plan depends on the old one, so the plan must be saved. It already is, in the coordination store.

Partition 5 moves from A to D. A is alive, and in the middle of a job.

## Step 8: Hand a partition over while both are alive {#handover}

Worker D is given partition 5 while A is halfway through job 5204. If D opens 5 before A has saved, the token refuses A's save. That's safe, but D starts the job again, and may call a partner a second time. And we chose to make this move.

> Think first: Partition 5 moves from A to D, and both are healthy. In what order should things happen?

Ask first, then give.

{{figure: pass-it-on}}

1. The coordinator marks partition 5 in the plan as leaving A.
2. A finishes the job in its hand, and saves it.
3. A says that it has let go.
4. Only then does the coordinator give 5 to D, with the next token.
5. D opens the partition with that token, reads the saved offset, and starts at job 5205.

They pass these notes through the coordination store, which all of them watch.

This is **cooperative rebalancing**: the old owner lets go before the new one starts, and every other partition keeps working all the while. The simple way is to stop every worker, share out again, and start. It's safe, but then the whole queue waits for the slowest job, as {{fig:pauses}} shows.

{{figure: pauses}}

What if A never lets go? The coordinator waits {{job_limit_s}}, which is as long as a try may take. Then it gives 5 to D anyway, and the token keeps it safe.

A worker that is being shut down does the same with all of its partitions. So nobody has to wait for its lease to run out.

The cost is that a move now has stages. Each one is saved in the plan, so that it can be picked up again if something dies halfway.

One case is left: a worker that keeps renewing, and does no work.

## Step 9: Catch a worker that is alive but stuck {#stuck-worker}

Worker C renews its lease every {{renew_s}}, on time. But the part of its program that does the jobs hangs. Partition 9's offset hasn't moved for a minute, and its jobs pile up.

> Think first: Worker C renews its lease on time, but partition 9 hasn't moved for a minute. How would you notice?

A renewal proves that the program is running. It doesn't prove that it's working. So watch the work.

Every {{read_s}}, the coordinator reads each partition's offset in the points database, and the number of its newest job in the queue. The gap between them is the **consumer lag**: how many jobs are waiting.

{{figure: alive-not-working}}

If a partition has had jobs waiting, and its offset hasn't moved, for {{stuck_s}}, the coordinator gives it to another worker. It doesn't ask C first. The next token shuts C out, as in step 5. If all of C's partitions are stuck, C gets no more until it has restarted.

Is {{stuck_s}} long enough? A try at a job is cut off after {{job_limit_s}}, and the next one follows at once. After {{tries}}, the job is set aside for a person to look at, so that the jobs behind it can go on. Go deeper says how.

So one hard job holds its partition for {{give_up_s}} at most. An offset that stands still for longer than that isn't one hard job.

Being far behind isn't a reason to move a partition. After a busy spell many are behind but moving well, and a move only slows them.

What if partitions stand still on many workers at once? Then it isn't the workers. It's something they share, such as a points database that has stopped. Another owner wouldn't help, and barring every stuck worker would leave nobody to carry on.

So the coordinator counts first. If a third of the workers have a partition that stands still, or it can't read the offsets at all, it moves none of them and bars nobody. It calls a person. When the database is back, every partition gets a fresh {{stuck_s}}.

There are two costs. A stuck partition waits longer than a dead worker's does: {{stuck_s}}, and up to {{read_s}} more until a reading shows it. That's {{notice_s}} in all.

And when a partner is down, every partition that waits for it looks stuck. So with each renewal, a worker also says which partitions are waiting on a partner. The coordinator leaves those where they are, since another worker would wait just as long. Other customers' jobs behind that call wait too, until the fix in "A job that always fails", under Go deeper.

## Step 10: Tell whether the work is even {#balance}

Worker C is restarted, and the four workers have three partitions each again. The plan looks even. But A is busy 50% of the time, and B 22%. Partition 1 holds a big customer.

> Think first: Every worker owns three partitions. How would you find out whether the work is really even?

Count the work, not the partitions. Each worker times how busy each of its partitions keeps it, and sends that with its lease renewal. One partition can use a fifth of a worker at most, because its jobs run one at a time.

{{figure: busy@before}}

Two readings then tell us what to do. The first is the busiest worker against the average, which says whether the work is even. The second is how long the oldest job has waited, which says whether we keep up.

{{figure: two-readings}}

If all are equally busy and every partition falls behind, no move helps. We need more workers. If only one partition falls behind, more workers don't help either: it has more to do than one partition can, and Go deeper says what does.

When the busiest worker is above {{tilt_start}} the average for {{tilt_wait_min}}, the coordinator moves one partition: the one that brings the busiest worker down most. Then it looks again. It stops once the busiest is down to {{tilt_stop}} the average.

In {{fig:busy}}, A is at 1.43 times the average. Partition 7, its smallest, takes 14% of A's time. Moving it to B takes A from 50% to 36%, and B from 22% to 36%. Moving partition 1, its biggest, would make B the busiest instead.

{{figure: busy@after}}

Now the busiest is 1.03 times the average, and we stop.

We start at one level and stop at a lower one. That's **hysteresis**, and it keeps a partition from bouncing back and forth. Nothing moves while the busiest worker is under {{busy_floor}} busy either, because on a quiet night uneven work does no harm.

A machine can also turn slow: it keeps working, but every job takes longer. Its busy time climbs, and the rule above takes away only one partition at a time. So each worker also reports its time for one job, leaving out calls to partners.

If that stays at {{slow_ratio}} what the others take for {{tilt_wait_min}}, the machine is at fault, not the work. The coordinator moves all of its partitions away, by the handover of step 8. The worker gets none until it has restarted. Until then its customers' jobs still run in order, only later.

Could we even out how far behind they are instead? A worker that is nearly full but keeping up has no lag. So nothing would show until it's too late.

The cost is that it reacts in minutes, and moves only whole partitions. One that has more than its own {{partition_limit}} to do stays behind wherever it goes.

When a worker joins or leaves, we still share by count, and a tie goes to the less busy worker. That may undo a move, and the next readings put it right.

## Step 11: Survive the coordinator dying {#new-coordinator}

The coordinator's machine dies. Jobs go on, because workers renew their leases with the store, not with the coordinator. But if a worker dies now, nobody gives its partitions away.

> Think first: The coordinator dies. What stops working, what keeps working, and who takes over?

Use the same trick on the coordinator. It holds a lease of its own in the store, and two standbys wait.

When that lease runs out, the first standby to take it leads. Taking it is one step that can't be split, so only one of them wins. That's **leader election**.

The new coordinator works nothing out from memory. The plan, the tokens and every half-done move are in the store. Say the old one died after A let go of partition 5, and before D got it. The new one reads "A has let go", and gives 5 to D.

An old coordinator can wake up too, and it's refused the same way as Worker A was. Each time the lead changes hands it gets a higher number. The store accepts a change to the plan only with the newest one.

Why not two coordinators at once? They'd write two plans, which is what step 3 got rid of.

{{figure: no-coordinator}}

The cost shows when two things die together. In {{fig:no-coordinator}}, Worker B dies. Its lease runs out after {{lease_s}}, and the coordinator would see that within {{sweep_s}}. But it renews its own lease and dies just before it looks.

That lease now has to run out too: {{lease_s}} more. Then a standby looks, and B's partitions are opened, {{sweep_s}} each.

B's jobs wait up to {{both_die_s}}, past the {{promise_s}} we promised for one machine. We say so. Everyone else's jobs go on.

## The final design {#final}

Here's the whole system. Jobs run from the shop to the points, and who owns what is decided beside them.

{{figure: map}}

First, one job on a normal day. Worker D has owned partition 5 since step 8, with token 19.

{{figure: flow-job}}

Next, a worker that dies.

{{figure: flow-takeover}}

Compare the two stores. The points database guards the work, and the coordination store only says who should be doing it. If they disagree, the points database wins.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a job does, order, how long jobs may wait |
| 8 | Steps 1 and 2: one transaction, then partitions |
| 14 | Steps 3 to 5: one plan, leases, the late write |
| 10 | Steps 6 to 8: outside calls, a worker that joins, the handover |
| 8 | Steps 9 to 11: stuck workers, balance, the coordinator |

Be careful with "exactly once". Say that a job may run twice, and that it counts once. Then say what makes that true in our database, and what the partner has to do.

Expect a push on one of these. Each has an answer under Go deeper.

- One job crashes every worker that takes it. What happens?
- One partition gets more jobs than it can do. What now?
- The coordination store goes down. Do jobs stop?
- How would you add partitions later?

What each level should show:

{{levels}}

## Recap {#recap}

1. A crash between two saves: save the points and the offset in one transaction.
2. Too many jobs for one worker: partitions by customer, each with one owner.
3. Two lists that disagree: one coordinator writes one plan.
4. A dead worker: its lease runs out, and others take its partitions.
5. A worker that only froze: a number on each turn, checked by the database.
6. A call we can't undo: the same key on every try.
7. A worker that joins: move only the extra, and let go before the next one starts.
8. A worker that is stuck, or too busy: watch the work, not the renewals or the count.
9. A dead coordinator: a standby reads the plan, and carries on.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A job that always fails {#bad-job}

Job 6301 has a mistake in it, and fails every time. After {{tries}}, the worker sets it aside. In one transaction, it puts the job in a **dead-letter table**, where a person can look at it, and moves the offset past it.

It also marks the customer as on hold. Her later jobs join the same table, so that they still run in order once the first one is fixed. Everyone else's jobs go on.

{{figure: set-aside}}

A worse job kills the worker that runs it, so nobody is left to count the tries. So the first job after an opening is counted before it starts, on the offset's row. A finished job sets that count back to zero. An owner that finds {{tries}} there sets the job aside without running it.

When it's the points database that doesn't answer, the worker just waits, and counts nothing.

A partner that is down is different: every gift card job fails, and nothing is wrong with the jobs. After a few timeouts in a row from different jobs, the worker stops calling. Those jobs go straight to the table too, with their customers' later jobs behind them. The points for each card stay on hold.

Once a minute the worker tries one. When the partner answers, the partition's owner runs them all, oldest first.

A job older than {{queue_days}} isn't run by itself. The partner may have forgotten its key, and would make a second card. So a person asks the partner first.

### One partition too busy for any worker {#hot-partition}

A partition does {{partition_limit}} at most. If its customers bring more than that, moving it doesn't help, because its jobs still run one at a time.

Most of a job's time is the save: {{save_ms}} of its {{job_ms}}. So on a busy partition, do {{batch_jobs}} and save them in one transaction, with one check of the token.

{{figure: jobs-together}}

That takes {{batch_ms}} instead of {{apart_ms}}, so the partition can do {{batch_rate}}. A crash repeats the whole batch. Jobs that call a partner stay out of batches.

If that isn't enough, run different customers of one partition side by side. Then job 121 may finish before job 119. The offset can't pass 119, so the worker also saves which later jobs are already done, in the same transaction.

Batches are simpler, so try them first. One very busy customer needs her jobs in order, so only batches help her.

### The coordination store goes down {#store-down}

The store runs on three machines, and says "saved" only once two of them have the change. So it can lose one machine and lose nothing. If two are gone, it stops taking changes.

Jobs go on. Each worker knows its partitions and its tokens, and the points database still checks them. So a worker doesn't stop when it can't renew. It works until its token is refused.

What waits is every change. If a worker dies while the store is down, its jobs wait until the store is back.

When the store comes back, every lease looks old at once. So the coordinator gives each worker a fresh full lease first, and then looks.

The same care helps when a third of the workers vanish in one look. That's more often the network than a third of the machines. So the coordinator calls a person, and waits one more lease before it moves anything. If the machines really did die, their jobs wait that much longer.

### The points database moves to its standby {#database-moves}

The points database has a standby, a second copy that is a moment behind. If the database dies, the standby takes over, and the last few saves are lost.

{{figure: back-together}}

Nadia's 40 points are gone, and so is the offset 119. They were saved together, so they're lost together. B opens the partition again, reads 118, and does the job again. For a moment Nadia sees 500.

The lost save may have been B's token. Then the row says 12 again, and A's old number would match. So an owner opens its partitions again whenever its line to the database breaks.

Even if A gets in first, its job counts once, because the offset moves with it. And a gift card is covered by its key.

To lose nothing at all, have the database wait for the standby before it says "saved". Each save then takes a little longer.

### Restarting every worker for a new version {#new-version}

If all {{workers}} stopped at once, every job would wait. So restart them one at a time. Each worker lets go of its partitions first, as in step 8, and gets a fair share again when it's back. Each partition that moves stands still for a second or two, each time.

A worker that restarts quickly could keep its partitions, and tell the coordinator "back in a moment". Then nothing moves, but its jobs wait for the whole restart. We let go by default, because a new version is just when a restart may fail.

### One purchase added to the queue twice {#added-twice}

The shop adds Nadia's kettle, loses the answer, and adds it again. Now the same purchase is at 412 and at 420 in partition 5.

{{figure: two-adds}}

Neither the offset nor the token stops the second one, because these are two places in the queue. But both jobs carry the same job id, from the shop. So the transaction also saves that id, and the table lets an id in only once.

```sql
INSERT INTO points_history (job_id, customer, change)
VALUES ('kettle-88', 'nadia', 40)
ON CONFLICT (job_id) DO NOTHING;
-- a row went in: add the points. No row: only move the offset.
```

The cost is the list of ids. If every hour were as busy as the peak, {{queue_days}} would bring {{ids_kept}}. They sit in the points database, and older ones are deleted.

A purchase that is sent again later than that would count twice. So the shop must stop trying well before.

For a gift card, the partner's key is that same job id, so the second job gets the first card.

### Outgrowing the partitions or the database {#outgrowing}

More partitions means a different hash result, so some customers change partition. If we double them, Nadia's old jobs may still wait in partition 5 while her new ones land in 125. Two workers could then run them in the wrong order.

So switch at a marked point. First the shop sends its new jobs to the new partitions. Once nothing more goes to the old ones, note the newest job in each.

Nobody opens a new partition until the old ones are done up to that mark. On a quiet night that's a stop of a few seconds.

The points database has a limit too. At the peak it takes {{peak_jobs}}, each a transaction. When one machine can't keep up, split it by partition. Nadia's points, her partition's offset and its token then stay in one database, and one transaction still covers them all.

### Other ways {#other-ways}

**Claim one job at a time.** Each job is a row, and a worker marks it as its own for a limited time. It suits long jobs in any order, such as converting videos, and it shares work evenly by itself. But it costs a saved write for each job, and it can't keep a customer's order.

**No coordinator.** Each worker claims partitions in the store until it has a fair share. That's one process less. But it takes longer to become even, and the tokens are still needed.

**Consistent hashing with a limit on each share.** A full worker passes a partition on, round the circle. It suits a system with no place to keep a plan.

**What the queue may already have.** A log such as Kafka has groups of readers, which sign in, share partitions and get a number on each turn. Use them.

But that number only guards offsets kept in the log itself. So the offset and the check from step 5 still belong beside the points.
