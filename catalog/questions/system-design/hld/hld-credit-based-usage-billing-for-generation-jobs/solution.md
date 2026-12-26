## The question {#question}

A service makes short videos with AI. Customers buy credits first, then spend them on clips. A clip is priced by the work it takes, so nobody knows its exact cost until it's done. Design the billing: who may start a clip, what each one is charged, and how everyone can check it.

Keep one case in mind. A small animation studio shares one account, with 100 credits. Ines, Tomas and Rui each press Generate at the same moment, for clips of about 50 credits. How many of the three may start?

{{figure: question}}

Two sounds right, since two clips of 50 make 100. Step 3 shows why it isn't.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| When do we learn what a job cost? | When it ends. The worker reports its seconds of compute (a machine's time) and of video, and each has a price. |
| Do we know anything before it starts? | An estimate, from past jobs like it. And we may limit how long any job runs. |
| May a job take a balance below zero? | Never. We would rather refuse the job. |
| Who pays when a job fails, or when our worker dies? | We do. A customer pays only for a result, or for what they used before they cancelled. |
| What if a price changes while a job runs? | The job keeps the price it started with. |
| Does something already hand jobs to workers? | Yes, a job runner. You may change what it tells billing. |

So the billing must do three things:

- Start a job only when the customer's credits cover it, however many start at once.
- Charge each finished job once, at its real cost.
- Show customers and finance every credit bought, spent and given back.

Two promises go with them. A charge or a purchase we have confirmed survives the loss of a machine. And when something is slow or broken, a customer may see too few credits for a while, never too many.

We're not taking the card payment itself: a payment provider does that, and tells us when it's done. We're not choosing which worker runs which job, or sending monthly invoices.

## The numbers that matter {#numbers}

**{{peak_jobs}}** start at peak, and as many finish. Each one changes a balance twice, at its start and at its end. That's more than we'd ask of one database, and step 9 deals with it.

**{{busy_jobs}}** come from one large customer. They all change the same row, and a row takes one change at a time. Step 10 deals with that.

{{all-numbers}}

## Step 1: Check the balance, then charge at the end {#check-balance}

A job may start only if the customer can pay for it, and its cost is known only when it ends. Start with the simplest design.

> Think first: A clip's cost is known only when it ends. What's the simplest way to stop a customer from running one they can't pay for?

Use one database, with a row per customer that keeps their balance in credits.

A clip costs 2 credits for each second of video and 1 credit for each second of compute, the time a machine spends making it.

Ines wants a 10-second clip called Lantern. The video part is 20. Clips like it usually take about 30 seconds of compute. So the estimate is 20 + 30 = 50.

When Ines presses Generate, the billing service reads the studio's balance. It's 100, which covers 50, so the job runner starts Lantern on a worker. When Lantern ends, the worker reports what it used, and the billing service takes the cost off the balance.

Lantern takes 32 seconds of compute, so it costs 52, and the studio has 48 left.

This works for one clip at a time. But the balance says nothing about clips that are still running, and Tomas and Rui pressed Generate at the same moment as Ines.

## Step 2: Set credits aside while a clip runs {#hold}

Tomas wants a clip called Comet, and Rui wants one called Pebble. All three clips read a balance of 100, and all three see that it covers 50. So all three start.

> Think first: Three clips read the same 100 credits at the same moment, and all three start. What should happen when a clip starts, so the next one sees less?

{{figure: three-checks}}

The clips cost 52, 58 and 50. As {{fig:three-checks}} shows, the balance ends at 60 below zero, though every check said yes.

So set credits aside when a clip starts. That's a **hold**: credits promised to one clip, which nothing else can use. The studio's row now keeps two values, the balance and how much of it is held. What's available is the balance less what's held.

A clip starts only if its hold fits in what's available. The check and the hold are one update:

```sql
-- Lantern asks for 50
UPDATE accounts SET held = held + 50
WHERE customer = 'studio' AND balance - held >= 50;
-- one row changed: it may start. No row changed: refuse it.
```

The database runs updates to one row one after another. So when three arrive together, each sees the holds before it. Lantern holds 50, and Comet holds 50. Pebble finds 0 available, and is refused.

{{figure: credits@hold}}

In the same transaction, a group of changes that are all saved or none are, the billing service saves a row for the job, marked open. It keeps the job's hold and today's prices, so a running clip keeps the price it started with.

| Option | Verdict |
|---|---|
| Let one clip run at a time for each customer | Works at a cost: a studio with 10,000 credits still waits for each clip to end |
| Take the estimate off the balance, and correct it at the end | Works at a cost: the history shows every job charged and then corrected, and spent looks the same as promised |
| Hold the credits, and charge at the end | Our pick |

The cost is that nothing else can use held credits until the clip ends. And we held 50 for each clip because that was the estimate. An estimate is a guess.

## Step 3: Hold the most a clip can cost {#ceiling}

Lantern and Comet each held 50, so both ran. They cost 52 and 58. That's 110 credits, out of a balance of 100.

> Think first: Two clips held 50 each and cost 110 together, out of 100. What amount should we hold instead?

Any estimate is sometimes low, and one low guess on a nearly empty account is enough.

So hold the most the clip can cost, its **cost ceiling**, and make it true. The length is chosen before the start, so the video part is 20. The worker stops any clip at 40 seconds of compute, so that part is at most 40. The ceiling is 60.

{{figure: clip-price}}

Now a charge is never more than its hold. If a worker stops a clip a few moments late, the extra is ours. So all charges together stay within the balance.

{{figure: credits@ceiling}}

This answers the question from the start. With 100 credits, one clip may start. Lantern holds 60, and 40 are left. Comet and Pebble need 60 each, so both are refused, and the screen says why: "needs 60, you have 40".

| Option | Verdict |
|---|---|
| Hold the estimate plus a tenth | Breaks: that's 55, and Comet cost 58. A margin makes it rarer, and doesn't rule it out |
| Hold the estimate, and add to the hold while the clip runs | Works at a cost: a clip can run out of credits half made |
| Hold the ceiling, and stop the job there | Our pick |

The second option suits jobs with no natural limit. Go deeper covers those.

There are two costs. We refuse some jobs that would have fitted. And a clip stopped at its ceiling has no result, and it was we who stopped it. So we charge nothing, and pay for its compute. Each kind of job gets its own ceiling, set from past runs: one that's too low stops good clips, and one that's too high refuses customers who could have paid.

Lantern now holds 60 and will cost less. The difference must come back.

## Step 4: Charge the real cost when the clip ends {#settle}

Lantern ends after 32 seconds of compute. It cost 52, and we're holding 60.

> Think first: Lantern holds 60 and cost 52. What has to change in the database, and in how many separate writes?

First, the cost has to reach billing. The worker writes a bill: the customer, the job, the seconds of compute and the seconds of video. It puts the bill on a queue, a list that keeps each message until someone has dealt with it. The queue saves the bill on two machines before it answers the worker, so losing one machine loses no bill.

The worker could update the account itself. But then, whenever billing is slow, the workers stand idle, and they're our most expensive machines.

A small service we call the settler reads each bill. It works out the cost at the prices saved with the job: 20 for the video and 32 for the compute, so 52. It charges the cost or the hold, whichever is less.

{{figure: lantern-bill}}

Then it changes three things in one transaction, as {{fig:lantern-bill}} shows:

1. The job is marked closed, so its bill is dealt with.
2. The balance goes down by 52.
3. The held amount goes down by 60.

This is **settlement**: charging the real cost and giving back the rest. As two writes, a crash between them would leave 52 charged and 60 still held.

{{figure: credits@settle}}

The studio now has 48 credits, all of them available. If the model can't make a clip, the worker sends a bill of zero, which gives back the whole hold.

The cost is a wait: the hold stays until its clip is settled. If the settler falls behind, customers see too few credits for a while, never too many.

A queue makes sure a bill arrives. It doesn't make sure it arrives only once.

## Step 5: Charge once when a bill comes twice {#repeats}

The settler charges Lantern, then crashes before it tells the queue. So the queue delivers the bill again. A second charge of 52 would leave the studio 4 credits below zero.

> Think first: The settler charges Lantern, crashes, and gets the same bill again. How does it know not to charge?

Give every job one id, and let the job's row decide. In one transaction, the settler closes the job, but only if it's still open, and then charges.

```sql
BEGIN;
UPDATE jobs SET state = 'closed'
WHERE job = 'lantern' AND state = 'open';
-- no row changed: already settled, so stop here and tell the queue it's done
UPDATE accounts SET balance = balance - 52, held = held - 60
WHERE customer = 'studio';
COMMIT;
```

{{figure: same-bill}}

The mark and the charge are in one transaction, so there's never one without the other. {{fig:same-bill}} shows a crash after the save. A crash before or during it saves nothing, and the bill comes back to a job that's still open.

An id used this way is an **idempotency key**: with it, doing the same thing twice changes nothing the second time.

The start needs one too. Ines's phone may lose our reply and ask again. So the app makes the job's id when she presses Generate, and sends the same id each time.

The billing service saves the job under that id, in the same transaction as the hold. A second start finds the job already there, holds nothing more, and gets the same answer. A refused start saved nothing, so it's checked afresh.

| Option | Verdict |
|---|---|
| Tell the queue first, then charge | Breaks: a crash in between loses the bill, and the 60 credits stay held |
| Remember finished bills in a cache, a fast store in memory | Breaks: that's a second write, and a crash before it forgets the charge |
| Close the job in the same transaction as the charge | Our pick |

A queue that promises to deliver each bill exactly once doesn't help. It can't see whether our charge was saved.

The cost is small: a closed job's row must be kept for as long as its bill could come back.

The balance is now right. It still can't say how it got there.

## Step 6: Show where every credit went {#ledger}

Tomas opens the account and sees 48. This morning it was 100. Nothing we keep tells him why, and finance can't check it either.

> Think first: The balance went from 100 to 48. What do we need to keep so that a customer, or finance, can see why?

Write down every movement in a ledger, a list we only add to. Each movement is two lines that cancel out. Lantern takes 52 from the studio's credits, and adds 52 to our earnings.

This is **double entry**. No credit appears or vanishes without a line that says where it came from or went.

{{figure: studio-lines}}

Each line carries the id of what caused it, and the kind of movement: a charge, a purchase or a correction. The ledger takes each id and kind only once for an account. The settler adds a charge's lines to the transaction from step 5, so a crash can't leave the balance and the ledger telling different stories.

A purchase is a movement too. Ines buys 100 more credits, and the payment provider tells the billing service. One transaction adds 100 to the balance and writes two lines, with the payment's id. If the message comes again, that purchase is already in the ledger, so nothing is added.

To finance, bought credits are money we owe work for. They become earnings only as clips are charged.

A hold is no movement, because nothing was spent. The history page lists holds apart: "Comet is running, up to 60 set aside".

We still keep the balance on its row. Adding up the ledger at each start would get slower with every job a customer has run.

The cost is more rows for every job, kept for years. And nobody may edit a line, so even our own mistakes are put right by adding lines.

So far, every clip has ended and sent its bill.

## Step 7: Free the credits of a clip that died {#silent-worker}

The studio now has 148 credits, so Comet can start, and 60 are held. After 20 seconds, its worker goes silent. No bill is coming, so nothing will ever free the 60.

> Think first: Comet's worker goes silent with 60 credits held, and no bill will come. Who should free them, and when?

We could let every hold run out after ten minutes. But on a busy day, a clip can wait longer than that for a worker, then run with nothing held.

A hold should end when its job ends, so make sure every job ends. The job runner gives a worker a clip on a **lease**: it's yours for {{lease_s}}, and you must renew it. The worker renews every {{renew_s}}. When the lease runs out, by the runner's own clock, the runner takes the clip back and gives it to another worker.

{{figure: quiet}}

In {{fig:quiet}}, the first worker last renewed at 20 seconds. At 50 its lease runs out, and a second worker starts Comet from the beginning. The hold stays as it was, because Comet will be charged once, however many workers try.

A worker can also hang, and go on renewing while it makes nothing. So the runner takes any clip back after {{max_run_s}} on one worker, renewed or not. That counts as a try.

After {{max_tries}}, the runner gives up. It sends a bill of zero itself, and the 60 credits come back. Now every job the runner has ends, with a worker's bill or with the runner's.

A worker that finishes puts its bill on the queue first, and then tells the runner. So a slow settler doesn't make a finished clip run again.

One gap is left: our server could save the hold, then die before it tells the runner. So the hold's transaction also saves a start message, and the billing service sends it until the runner has it. "A crash between the hold and the runner", under Go deeper, walks through it.

The cost is time and compute. A silent worker is noticed up to {{lease_s}} late, a hung one later still, and we pay for the compute they used.

The runner can fail too. It saves its clips and leases on two machines before it accepts a start, so losing one leaves no hold without a job. When it restarts, it waits one full lease before it takes anything back, or it would start every running clip again at once.

But silent isn't the same as dead.

## Step 8: Refuse a bill from a worker we replaced {#late-bill}

Comet's first worker was only cut off from the network. A second worker is already making the clip when the first comes back. It couldn't save its clip, so it reports: failed, nothing to charge.

> Think first: A worker we replaced comes back and reports that Comet failed, while a second worker is still making it. How does the settler tell the two apart?

The rule from step 5 can't. Both workers send the same job id, and the job is still open. So the settler accepts the first report, and frees the 60 credits. Comet's real bill then finds a closed job, and is never charged.

{{figure: two-workers}}

So number the tries. The job's row keeps the number of the current try. Before the runner gives Comet to a second worker, it changes that number from 1 to 2, in the billing database. Every bill carries the number of its own try, and the settler checks both:

```sql
UPDATE jobs SET state = 'closed'
WHERE job = 'comet' AND state = 'open' AND try = 2;   -- 2 is the try on this bill
```

{{figure: two-tries}}

The first worker's report says 1 and the row says 2, so it's refused. The second worker's bill says 2, and Comet is charged 58. The studio has 90 left. The clip we show Tomas is the one from the try we charged.

A number that goes up with each new try, so that work from an older one is refused, is a **fencing token**. When the runner gives up on a clip, it raises the number once more, and puts the new one on its bill of zero.

What if the first worker had finished, and its bill was on the queue just as the lease ran out? The job's row decides:

- If the bill is settled first, the runner's change finds no open job, so nobody makes the clip again.
- If the number changes first, the bill is refused and the second try is charged. The first try's compute is ours.

Either way, there is one charge. The cost is that now and then we refuse a good bill and make a clip twice, at our expense.

The rules are complete, for one database. Now for the size.

## Step 9: Take thousands of clips a second {#split-customers}

Each job is a transaction at its start and another at its end. At peak, that's {{peak_changes}}. One database, with room to spare, takes about {{db_changes}}.

> Think first: We need {{peak_changes}}, and one database should take about {{db_changes}}. How do we split the data so that a hold is still one transaction?

{{figure: write-load}}

So split the customers over {{shards}}. Each one is a **shard**: a database with its own part of the customers. The customer's id picks the shard, and everything about that customer lives there: the balance, the jobs with their holds, and the ledger lines.

{{figure: one-customer}}

So no rule from the earlier steps changes: every hold and every charge is still one transaction in one database. A bill carries the customer's id, so the settler knows which shard to go to.

| Option | Verdict |
|---|---|
| Split by job | Works at a cost: the load spreads evenly, but the balance is on another database, so every hold and charge needs one transaction across two databases |
| Add read-only copies, and check balances there | Breaks: holds are writes, so every copy must take them too, and one that's a moment behind misses the latest |
| Split by customer | Our pick |

A confirmed charge must also survive the loss of a machine. So each shard has two standbys, copies in other buildings that can take over if the first is lost. One of them must save every write before we confirm it, or the latest holds would be forgotten, and their credits spent twice. Either one will do, so a standby that's slow or dead doesn't stop the shard.

That adds a millisecond or two, inside the time a row stays locked. And our earnings are now spread over all the shards, so finance adds up the lines.

One customer still lives on one shard, and in one row. A very busy one can push its shard past what we planned.

## Step 10: Let one customer start hundreds a second {#busy-customer}

Marigold, a game company, starts {{busy_jobs}}. Each job changes Marigold's one row at its start and at its end, {{busy_changes}} in all.

> Think first: Marigold's jobs make {{busy_changes}} to one row, and a row takes about {{row_changes}}. More shards don't help. What does?

A row takes one change at a time. The next one waits until the last is saved, on a standby too. At {{row_ms}} each, that's about {{row_changes}}. A shard of its own wouldn't help Marigold, because it would still have one row.

So change the row once for many jobs. While a billing server waits for one of Marigold's transactions, the next requests gather. When it's done, they all go together.

The server locks the row, so every other change to it waits, and takes the jobs in order. It accepts each one that still fits, and saves all their holds with one change to the row. This is **batching**.

{{figure: one-row}}

In {{fig:one-row}}, eight jobs take eight saves one at a time, and three in batches.

The settlers do the same with bills. And every transaction now locks the customer's row first, so there's no deadlock, where two of them each hold what the other is waiting for.

Several servers can batch for Marigold at once without agreeing on anything, because the database still checks every batch against the real row. And the studio, with one request at a time, never waits for others to gather.

| Option | Verdict |
|---|---|
| Split Marigold's credits over ten rows | Works at a cost: near the end each row has a little, and a job is refused though the credits are there |
| Keep the balance in a memory store, such as Redis, and save it later | Works at a cost: a crash forgets the last holds, and those credits can be promised twice |
| Batch the changes to the row | Our pick |

The cost is that a request may wait for the transaction before it. And if a batch fails, all its jobs are tried again, one at a time. That's safe, because each still has its own id. A batch takes at most {{batch_limit}}, so one can't grow without end.

Every rule holds now. But code can follow every rule and still have the price wrong.

## Step 11: Find the charges that are still wrong {#nightly-check}

We release a new settler with a bug: it counts the video part twice. Rui's clip, Pebble, takes 30 seconds of compute and should cost 50. The bug makes it 70, the cap at the hold stops that at 60, and the studio pays 10 too much. It's charged once, and it's wrong.

> Think first: A bug makes the settler charge Pebble 60 instead of 50. Every rule so far is followed. How would we ever find out?

Checking that the balance equals the sum of its ledger lines won't show it. The same bug wrote both, so they agree on 60.

Compare our books with records they weren't made from. That's **reconciliation**. The bills on the queue are also copied to files, just as the workers wrote them, and the runner adds when each try started and ended.

Each night, a separate job reads those files and prices every accepted bill again. Its pricing code is written apart from the settler's, so one bug is unlikely to be in both.

{{figure: pebble-check}}

It makes four comparisons:

1. Each charge in the ledger, against its bill priced again. This one finds Pebble.
2. Each bill's seconds of compute, against the runner's own start and end for that try. A worker that counts wrongly shows up here.
3. Each purchase, against the payments the provider reports.
4. Each balance, against the sum of its lines, and each held amount, against its open jobs.

The last one reads each customer as of one moment. Otherwise, a clip that ended while the check was reading would look like an error.

A difference is put right with new lines. The studio gets 10 credits back, and its balance goes from 30 to 40. The wrong line stays, and so does its correction.

A correction names Pebble and the reason, but has its own id, made from the job and the night. So running the check twice adds it once.

The cost is time: a mistake can stand for up to a day. A pricing mistake can't take more than the hold, as long as the settler's cap works. If we charged too little, we bear it. And the check is a second copy of the pricing rules to keep up to date.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Lantern on a normal day.

{{figure: flow-clip}}

1. Ines presses Generate, and the app sends the start with a new job id to the billing service.
2. On the studio's shard, one transaction holds 60 credits, and saves the job and a start message.
3. The billing service sends the start message, again and again, until the job runner has it.
4. The runner gives Lantern to a worker, on a lease, as try 1.
5. The worker makes the clip within the ceiling, and puts its bill on the queue.
6. A settler takes the bill and prices it at 52.
7. In one transaction, it closes the job if it's open and on try 1, charges 52, frees the hold and writes the ledger lines.
8. It tells the queue that the bill is done. Ines sees her clip and 48 credits.

The second is a purchase, and the check that follows it.

{{figure: flow-buy}}

1. Ines pays by card, and the payment provider tells the billing service.
2. The billing service adds 100 to the balance and writes the lines, once for that payment's id.
3. Ines opens the history page, which asks the billing service.
4. The balance and what's available come from the shard itself, never from a copy.
5. The ledger lines come from a standby copy, and may be a moment behind.
6. At night, the check compares the ledger with the workers' bills, the runner's times and the provider's payments.
7. Any difference becomes new lines, with a reason the customer can read.

Line 4 keeps a promise from the scope. A copy that lags could show a balance from before a hold, and that's too many credits.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what to hold, how a charge lands once, and quiet workers. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: when the cost is known, who pays for failures, whether a balance may go below zero |
| 12 | Steps 1 to 4: check, hold, ceiling, settle |
| 15 | Steps 5 to 8: repeats, the ledger, silent workers, late bills |
| 8 | Steps 9 and 10: splitting the customers, and the busy one |
| 5 | Step 11: the nightly check |

Start with three clips and 100 credits. They show the whole problem in a minute. Leave the arithmetic until the rules are right.

Expect a push on one of these. Each is answered under Go deeper.

- Your server dies between the hold and the start. What happens?
- What about a job with no natural limit?
- A customer cancels just as the clip finishes. Who wins?
- What if credits expire?
- Billing is down. Do clips still start?

What each level should show:

{{levels}}

## Recap {#recap}

Each step fixed one way for the credits to go wrong.

1. Clips that start together: hold credits in one update, before each starts.
2. Costs above the estimate: hold the ceiling, and stop the clip there.
3. The real cost: charge it and free the hold in one transaction.
4. The same bill twice: close each job once.
5. "Where did my credits go?": two ledger lines for every movement.
6. Silent workers: a lease, and a bill of zero when the runner gives up.
7. Workers that come back: a number for each try.
8. Too many jobs: a shard per group of customers, and batches for the busiest.
9. A wrong price: a nightly check against the bills themselves.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### A crash between the hold and the runner {#lost-start}

The billing service saves Lantern's hold in the database, then tells the job runner. If the server dies in between, 60 credits are held for a clip that nobody will make. Telling the runner first is worse: the clip could run with nothing held.

So the transaction that holds the credits also saves a row that says "start Lantern". A table of messages waiting to be sent is an **outbox**. Every billing server looks for unsent rows, sends them, and marks each one once the runner has answered.

{{figure: saved-start}}

A server can also die before it marks the row, so a message may be sent twice. The runner drops the second by the job's id.

If the runner stays down, the starts wait with their holds. After ten minutes, we close the job, free its hold and tell the customer. In step 7, a time limit on the hold failed because the clip could still run. Here the job is closed too, and the runner checks that a job is open before each try, so it drops that one.

### Jobs with no natural limit {#open-ended}

A long training run has no length to work a ceiling from. So hold an hour at a time. The first is held before the job starts. Ten minutes before it's used up, the runner asks billing to hold the next.

{{figure: slices}}

If the credits aren't there, the customer hears at once, with ten minutes to buy more. When the hour ends, the job saves its work and pauses. Nothing is used before it's held.

Each hour is settled as its own job, with its own id and ledger lines.

The limit of {{max_run_s}} on one worker can't apply here. Instead, the job saves its work every few minutes. The runner takes it back when its lease runs out, or when the saved work stops growing, and the next worker goes on from the last save. The customer pays for work that was saved. What a dead worker did after its last save is ours.

### Cancelled jobs, and who pays {#cancelled}

Tomas presses Cancel while Comet is running. The billing service passes that to the runner, which tells the worker to stop. The worker sends a bill for the compute it used so far, with no video part. Stopped after 12 seconds, Comet costs 12 credits.

What if the cancel and the finish cross? The job's row decides again. Whichever bill closes the job first is the one that counts. If Comet had finished, Tomas gets the clip and pays for it.

If no worker has started, or the worker dies while stopping, the runner sends a bill of zero.

Failures we pay for can be abused: someone could send inputs that always fail, and use our machines for free. So count each customer's unpaid compute, and stop the accounts far above the rest.

### Free credits, and credits that expire {#expiring}

A free trial gives 20 credits that end on Friday. Bought credits may last a year. So keep them in lots.

A **credit lot** is a group of credits that arrived together, with one expiry date. The customer's row still keeps the totals. A hold takes from the lot that expires first, and the job's row names the lots it took from.

{{figure: lots}}

In {{fig:lots}}, a hold of 60 takes all 20 free credits, then 40 from the lot that ends in March. It still locks the customer's row first, so two clips can't take the same credits.

A credit that expires while it's held can still pay for its job. What comes back to an expired lot has expired too.

At each expiry, a job writes a ledger line for what was left and not held: "20 free credits expired". Until it runs, the start check ignores lots past their date, by the database's clock.

### When billing stops {#billing-down}

If the billing service or a customer's shard is down, no new clip starts, because nothing can be held. The app says "We can't start clips right now. Your credits are safe." Clips already running go on, and their bills wait on the queue.

When a shard's machine is lost, a standby takes over, usually within a minute. The old machine is cut off first, so two of them can never both accept holds. Every confirmed write is on at least one standby, so we ask both, and the one with the later writes takes over. If both standbys are gone, the shard confirms nothing, and its customers see that same message until one is replaced.

Now say only the settlers stop, for {{stop_min}} at peak. Clips go on starting and ending, so {{backlog}} pile up. Every finished clip keeps its full hold, so some customers are refused though they could pay.

{{figure: settlers-stop}}

When the settlers come back, they work at twice the usual rate, and no faster. That puts about {{catch_up}} on an average shard, above our plan but below the {{db_max}} one can take.

While a shard can't be reached, its bills are fine and only have to wait. They stay on the queue, and the settler waits longer after each try. But a few bills can never be settled, such as one with no price. Those go to a **dead-letter queue**, a separate list where a person looks at each one. Its hold stays until they decide, and the other bills go on.

The bills queue can stop as well. Then a worker with a finished clip keeps its bill, goes on renewing its lease, and sends until the queue answers. The runner does the same with its own bills. It also pauses the limit of {{max_run_s}}, or it would make finished clips again. Those clips reach customers late, and we refuse new starts until the queue is back.

### A card payment that is taken back {#card-taken-back}

A bank can reverse a card payment weeks later. That's a **chargeback**. The credits may already be spent.

We write the reversal in the ledger as it is: minus 100, with the payment's id and its own kind, "reversal". This is the one way a balance can go below zero. No job ever takes it there. Clips already running finish, and new ones are refused until the customer pays.

To limit these, a new account may buy and spend only a little in its first weeks.

### Sizing the shards, and what to watch {#watch}

We plan for {{db_changes}} on a database that could take {{db_max}}. The spare half is for catching up, for a standby that has just taken over, and for large customers such as Marigold.

Shared evenly, each shard takes {{even_load}}. But the one with Marigold gets {{busy_shard}} if every job is its own transaction, well over the plan.

Batching brings it down to at most {{busy_batched}}, still slightly over. And that count flatters it. A batch saves one change to Marigold's row, but it still writes a row for every job, and lines for every charge. So test that shard under real load, and move some smaller customers away. A small table says which shard has each customer. To move one, we make its starts and bills wait a few seconds, copy its rows, and change the table.

Old jobs pile up too. In {{keep_days}}, one shard collects {{shard_size}} of finished jobs and their lines. So older ones move to files, long after any bill of theirs could be on the queue. One line, "brought forward", stands in for them in the ledger.

What to watch:

- The age of the oldest open hold. If it's longer than the longest usual wait and all the tries, something is stuck. We send its start message again, which is safe: the runner drops one it already has.
- The age of the oldest bill waiting to be settled.
- Clips stopped at their ceiling, and starts refused just under it. Many of the first means it's too low, and of the second, too high.
- Charges cut by the cap. There should be almost none, so a jump means a pricing bug, hours before the nightly check.
