## The question {#question}

Fernpad, a notes app for teams, sells plans by the month or by the year. A customer can start with a free trial, use a discount code, and change plan at any time. Design the billing behind it. Each customer is charged exactly once a period, and each invoice shows the plan they were on.

{{figure: question}}

Here's one problem to keep in mind. A server asks the payment system to charge Mira 12.00. The payment system takes the money, but its answer is lost on the way back, as {{fig:lost-answer}} shows.

Should the server charge her again? Step 5 answers it.

{{figure: lost-answer@lost}}

## What we're building {#scope}

Ask before you design. These answers shape the rest.

| You ask | They say |
|---|---|
| How many paying subscriptions, and how are they billed? | About {{subs}}. Most are monthly; {{yearly_pct}} are yearly. |
| When is a renewal due? | When the period ends, a month or a year after it started. Many customers started on the first of a month, so renewals bunch on that day. |
| Who takes the money? | A payment system we call. It charges a card, is sometimes slow, and sometimes answers "pending" while the bank decides. Card details never reach us; it gives us a token for the card. |
| Can we ask it what happened to a charge? | Yes, by the key we sent or by our own charge id. It also sends a daily report of what it took. |
| How fast can we call the payment system? | At most {{pay_rate}}. Each call takes about {{charge_latency_s}}. |
| What happens on a plan change? | It takes effect at once. The customer pays, or is credited, for the rest of the period. |
| How do trials and codes work? | A trial is free until it ends. A code lowers the price for a set number of periods. |
| And if a payment fails? | Try again on a schedule, tell the customer, and cancel at the end. How you space the tries is up to you. |
| What does accounting need? | An invoice for every charge, kept for {{retention_years}}, and a feed of every money event. |
| What happens when a customer cancels? | It ends at the end of the period they paid for. Nothing is refunded. |

So we're building five things:

- Start a monthly or yearly subscription, with an optional trial and code.
- Charge each period exactly once, when it falls due.
- Change plan at once, and charge or credit the rest of the period.
- Retry a failed payment on a schedule, tell the customer, and cancel at the end.
- Make an invoice for every charge, keep it for years, and feed accounting.

There are {{subs}}, and the busiest day brings {{peak_day_renewals}}. Whatever crashes or repeats, nobody pays twice for one period, and an invoice never changes once it's made.

We're not building tax by country, currency conversion, pricing by usage, refunds or disputes. The pricing page and the card form belong to the payment system.

We'll follow one customer the whole way. Mira runs a small bakery, and signs up for Fernpad's Basic plan, monthly, at 12.00.

She signs up at 9:00 on 1 March, with a free trial of 14 days.

The code WELCOME takes half off her first month. The other plan, Pro, costs 30.00.

## Step 1: Start a subscription with a trial and a code {#sign-up}

Mira signs up on 1 March. Nothing is owed during her trial, and her first charge comes when it ends.

> Think first: Mira signs up on 1 March with a trial of 14 days and a code. What do we store, and when is she first charged?

The app sends her sign-up to our billing service, the server that writes every billing row. It keeps them in one store: a relational database, which holds rows in tables, such as PostgreSQL.

The subscription row is Mira's. It holds her plan, Basic, and her card token, a stand-in for her card that the payment system gives us. It holds her code, WELCOME, with one period left. And it holds her anchor, the 15th at 9:00, the moment each of her periods starts.

A **billing period** is one stretch of time she pays for, with a start and an end. Her trial is a period too, from 1 March to 15 March, and it costs nothing.

The first period she pays for begins when the trial ends. It runs from 9:00 on 15 March to 15 April.

> Know first: a transaction is a group of writes the database makes all together, or not at all. If the server dies halfway, none of them happened.

Sign-up writes the subscription and both periods in one transaction, as {{fig:first-rows}} shows.

```sql
-- Mira signs up, 1 March at 9:00
BEGIN;
INSERT INTO subscriptions (id, customer, plan, card_token, code, code_left, anchor)
VALUES ('sub_mira', 'Mira', 'Basic', 'tok_mira', 'WELCOME', 1, 'day 15, 09:00');
INSERT INTO periods (subscription, kind, starts, ends) VALUES
  ('sub_mira', 'trial', '2026-03-01 09:00', '2026-03-15 09:00'),
  ('sub_mira', 'paid',  '2026-03-15 09:00', '2026-04-15 09:00');
COMMIT;
```

{{figure: first-rows}}

A period holds dates only. Its price is written when it falls due, as invoice lines: the priced rows of a bill, such as "Basic 12.00". They come from the plan and code in force that day, so an earlier change is never missed.

On 15 March, Mira's lines will be Basic at 12.00 and WELCOME at less 6.00, so she pays half.

{{figure: mira-months@sign-up}}

Each period's end comes from the anchor, never from the last period's end, so a month always ends on the anchor day. Go deeper covers an anchor at the end of a month.

Nothing charges anyone yet. The rows only say what will be owed, and when.

## Step 2: Charge each period when it falls due {#due-today}

Mira's trial ends at 9:00 on 15 March. Nobody presses a button, but she must still be charged.

> Think first: Mira's trial ends at 9:00 on 15 March. What makes the charge happen?

Add a **scheduler**: a job that runs on a timer and starts the work that's due. Ours runs every minute. It asks the store for paid periods whose start has come and that have no charge yet.

For each one, it writes the invoice lines from the plan and code in force. It charges their total, marks the period paid, and makes the next period, dates only. {{fig:job-loop}} walks Mira's first period through it.

{{figure: job-loop}}

So on 15 March the scheduler writes her two lines, and her code has no periods left. It charges 6.00 and makes her next period, which runs to 15 May.

Only our own job charges. A customer has no call that charges, so a button pressed twice can't take money twice.

That's fine for a few thousand customers, but slow. The scheduler charges one period at a time, and each charge waits about {{charge_latency_s}} for the payment system. On the first of a month, hundreds of thousands are due.

## Step 3: Charge the busiest day in time {#busiest-day}

One charge at a time, an average day of {{avg_renewals_day}} takes the scheduler {{loop_days}}. It can't even keep up with an ordinary day.

> Think first: Each charge waits about {{charge_latency_s}} for the payment system. How long does one scheduler take for a day of renewals, and what do we do instead?

And the first of the month brings {{peak_day_renewals}}. {{fig:day-load}} draws one scheduler's day against both, to scale.

{{figure: day-load}}

Running the scheduler more often won't help: each run still charges one at a time. We need many charges in flight at once, sent and not yet answered, and something to keep track of them.

| Option | Verdict |
|---|---|
| One bigger machine running the same loop, with many charges in flight | Works at a cost: it keeps up, but when it dies all billing stops until it's back |
| Many workers, each scanning the table for due periods | Works at a cost: they all reach for the same rows first, and every worker rereads the table each minute |
| A scheduler makes one charge row per period; workers take rows from a queue | Our pick |

So split finding from charging. The scheduler stops charging, and workers take that job over. For each due period, in one transaction, the scheduler writes the lines, makes the next period, and makes a charge row.

```sql
-- the scheduler, for Mira's period of 15 April
BEGIN;
INSERT INTO charges (subscription, period, reason, state, try, try_at)
VALUES ('sub_mira', '2026-04-15', 'renewal', 'due', 1, now())
ON CONFLICT (subscription, period, reason) DO NOTHING;
-- only when a row was made: its lines, and the next period
COMMIT;
```

A charge row is one thing to charge. There's one per subscription, period and reason, and the database refuses to make a second. For now the reason is always "renewal".

That refusal makes a repeated run harmless, and two runs at once too. So we run two schedulers on two machines, and losing one stops nothing.

Each line now belongs to one charge row, and an invoice will be built from its row's lines.

Next comes a **queue**: a list of work that waits until a worker takes it. Each scheduler run puts the ids of due rows on it, about a minute's work at a time.

A row still due ten minutes after it was queued is queued again. So a crash before queueing, or a lost message, only delays a charge.

Many workers take ids from the queue. Each keeps {{worker_conc}}, so one worker makes {{worker_rate}}. How many we need depends on the payment system.

{{figure: charge-rates}}

It takes at most {{pay_rate}}. We plan to send half, {{charge_budget}}, so a burst of retries never pushes us over.

That needs {{workers}}, one of them spare. Spread evenly, the busiest day needs only {{busiest_day_rate}}, and the extra room is for its busiest hours, and for catching up after an outage.

The worker count fixes how many calls wait at once, not how many leave each second. If answers came back faster, the workers would send faster. So every call also passes one shared rate limit, a counter that lets through at most our plan each second.

Even if the whole first of the month fell due in one minute, it would all be charged within {{drain_minutes}}.

Splitting the work lets a new kind of repeat in. A queue hands out each id at least once, which means sometimes twice. A worker slow to say it took an id may see it handed to another, and a re-queued row can sit on the queue twice.

## Step 4: Let only one worker charge a period {#two-workers}

On 15 April, the queue hands Mira's row to one worker, Worker 3. It is slow to say it took the row, so the queue hands it to Worker 7 too.

> Think first: Two workers get Mira's renewal at the same moment. What makes sure only one charges?

Both read the row. Both see "due", and both charge 12.00, as {{fig:same-row}} shows.

{{figure: same-row@check}}

Reading first, then charging, leaves a gap: both read "due" before either writes. A queue that hands each id out once wouldn't close it. It can keep that promise only until a worker crashes mid-task, and then it must hand the id out again.

| Option | Verdict |
|---|---|
| Read the row; if it's due, charge | Breaks: both workers read "due" before either writes |
| Take a lock named for the period in a cache, a fast store in memory such as Redis | Works at a cost: the lock lives outside the store that holds the truth, and the cache can lose it when its machine dies |
| Claim the row with one conditional update in the store | Our pick |

So a worker claims the row before it charges. The claim is a conditional update: one update that changes the row only if a check inside it holds.

```sql
-- Worker 3 claims Mira's row
UPDATE charges
SET state = 'charging', worker = 'worker-3',
    claim_ends = now() + interval '90 seconds'
WHERE id = :row AND state = 'due' AND try_at <= now();
-- one row changed: ours to charge. None changed: drop the id.
```

The database runs one update on a row at a time. The first changes the row. The second finds it charging and changes nothing, so that worker drops the id.

{{figure: same-row@claim}}

With the check inside the claim, no gap is left. A worker tells the queue it's done right after its claim, win or lose. Only a due row whose time has come can be claimed, so an id queued twice, or a row waiting for a later try, changes nothing.

The claim is a **lease**: a claim on a row that ends on its own at a set time. Its end is the store's clock plus {{claim_s}}. The store's clock decides, so a worker whose own clock is wrong can't stretch it.

A worker waits at most {{charge_timeout_s}} for an answer. Step 5 adds one resend, which waits as long again, and both fit inside the claim. The worker then writes the answer, but only if the row is still charging with its own try number.

```sql
UPDATE charges SET state = 'paid'
WHERE id = :row AND try = :try AND state = 'charging';
```

{{figure: row-life@two-workers}}

A key sent to the payment system, which step 5 adds, would also stop the second charge. But two workers would still race to record answers, with nobody owning the row.

One hole remains. A worker that dies holding a claim leaves the row "charging", and no other worker may take it. The claim's end time is how we'll find such rows, in step 6. First, a smaller problem.

## Step 5: Charge once when an answer is lost {#no-answer}

This is the problem from the start. Worker 3 sends Mira's 12.00. The payment system takes it, but its answer is lost on the way back.

> Think first: The payment system took Mira's money but its answer never came back. Do we charge her again?

After {{charge_timeout_s}}, Worker 3 still doesn't know if she paid. Either guess is wrong some of the time.

| Option | Verdict |
|---|---|
| No answer means it failed: charge again | Breaks: the first call went through, so Mira pays 24.00 |
| No answer means it worked: mark it paid | Breaks: when the call never arrived, Mira gets a month for nothing, and accounting books money never taken |
| Send again with the same key | Our pick |

Send every charge with an **idempotency key**: a key sent with a call, so a repeat of the same call does nothing new. Ours names the attempt: the charge row and its try number.

The payment system keeps each key with its first answer. A call with a key it has already seen charges nothing, and gets that first answer back.

{{figure: lost-answer@again}}

So Worker 3 simply sends again, with the same key. If the first call went through, it hears "paid". If the first never arrived, this one charges. Either way Mira pays 12.00 once.

A new key would be wrong here. The payment system would see a new charge, and take the money twice.

The same idea guards sign-up and plan changes. The app sends a key with each request, so a button tapped twice does one thing.

{{figure: row-life@no-answer}}

The claim and the key do different jobs. The claim stops two workers starting the same charge. The key stops one attempt being charged twice.

We now lean on the payment system keeping keys, which it does for {{key_keep_hours}}. A repeat after that would charge again.

And only Worker 3 knows to send again. If it dies, or its second call is lost too, Mira's row stays "charging". No worker may claim it, so nobody finishes it.

## Step 6: Finish a charge whose worker died {#worker-dies}

Worker 3 dies a moment after the payment system takes Mira's 12.00, before it writes the answer. Her row says "charging". Its claim runs out, and no worker may take a row that isn't due.

> Think first: A worker dies just after Mira's card is charged, before it records anything. How does the system find out what happened?

Letting any worker claim the row again sounds simple. But it would send without asking first, and once the key had expired, that charges Mira twice.

So we add a sweeper, a small job that runs every minute. It finds rows whose claim ran out, by the store's clock. For each, it asks the payment system what happened to that attempt, by its key. {{fig:dead-worker}} follows Mira's row.

{{figure: dead-worker}}

The sweeper records what it hears. "Paid" and "declined" are written like any answer.

"Pending" means the bank hasn't decided, so the row moves to pending. The payment system calls us back when the bank decides, and the sweeper asks every hour in case that call is lost. Either one writes the answer only where the row is still pending.

If the payment system has no record of the key, the call never arrived. Then, and only then, the sweeper sends the charge again, with the same key. It never makes a new attempt for a charge in doubt, one we can't tell was taken or not.

That holds only while the key is younger than {{key_keep_hours}}. Past that age the sweeper never sends. It looks the charge up by our charge id and try number, which every call carries. If that finds nothing either, the row is held for a person.

This is **reconciliation**: checking our records against the payment system's, and fixing ours to match.

{{figure: row-life@worker-dies}}

When the payment system goes quiet, every call in flight is in doubt, and each new call adds one more.

So each worker has a breaker, a switch that stops calls to a service that isn't answering. After five timeouts in a row, the worker stops taking ids. Every thirty seconds it lets one call through, and an answer closes the breaker.

That bounds the doubt: about {{in_doubt}} at first, one full set of calls in flight, then at most one more per worker every thirty seconds. The sweeper works through them once the payment system is back.

The sweeper finds Mira's row a minute after her claim ends. That's far inside the time keys are kept. An alert pages an engineer if the oldest row in doubt is ever more than an hour old.

Meanwhile, Mira's row says "charging" for a minute or two, or "pending" for as long as the bank takes. She keeps her access, and her page says her payment is being processed.

## Step 7: Make the invoice and tell everyone once {#after-payment}

Mira's row now says paid. She still needs an invoice and a receipt, and accounting needs to hear. Say Worker 7 records her 12.00, then calls the invoice builder and the email service, and dies between the two.

> Think first: Mira's payment is recorded. How do the invoice, her email and accounting all hear about it, even if a worker dies right then?

{{figure: paid-news@crash}}

| Option | Verdict |
|---|---|
| Call each service right after recording the payment | Breaks: a crash between the two loses the news for good |
| Call the services first, then record the payment | Breaks: Mira gets a receipt for a write that may never be saved |
| Write an event row in the same transaction; a relay sends it on | Our pick |

So write the news in the same transaction as the result. Beside the charge row, the worker adds an event row: "Mira paid 12.00 for her April period". Neither exists without the other. This table of events is an **outbox**: events written in the same transaction as the change, and sent on later.

{{figure: paid-news@together}}

A relay reads new event rows and copies them to a log, such as Kafka. A log is a list of messages that only grows, which each reader works through at its own pace. The relay marks each row sent once the log has it.

Three readers take the events from the log. The invoice builder makes invoices, the notifier emails customers, and the accounting export sends every money event to accounting.

The relay can die after sending and before marking, so the log can hold an event twice. Each reader skips an event id it has already handled. So the builder makes one invoice per charge row, from that row's lines.

The notifier can still send an email twice, if it dies after sending and before noting the event. A rare repeated receipt is the price.

An invoice is never edited. If one is wrong, a new document, a credit note, points at it and corrects it.

Each invoice has a row in the store, with its lines, kept for {{retention_years}}. It also has a file that a customer downloads.

{{figure: invoice-storage}}

Over the years, the rows come to {{invoice_db_bytes}}, which one database holds. The files come to {{pdf_total_bytes}}. They go in object storage, such as S3: cheap storage for big files, read rarely and by key.

What we give up is timing: the invoice and the email come a few seconds after the charge. And every reader must skip repeats.

One thing hasn't been tested yet. Every renewal's lines come from the plan on the subscription, and Mira is about to change it mid-period.

## Step 8: Prorate a plan change and keep old invoices true {#plan-change}

On 27 April, 12 days into her period, Mira moves from Basic to Pro.

> Think first: Mira upgrades on 27 April, part way through her period. What does she owe, and what must her April invoice show a year from now?

{{figure: upgrade@case}}

Say the plan is one field on the subscription, and we edit it to Pro. Her April lines still say Basic 12.00, so that invoice survives. But nothing records when she moved, so a second change or a dispute next year has nothing to read.

{{figure: mira-plan@field}}

| Option | Verdict |
|---|---|
| Change at the next renewal | Breaks: she asked for Pro now, and was promised it at once |
| Edit the plan on the subscription, and price from it | Breaks: nothing records when she moved, so a second change or a dispute has nothing to read |
| Keep dated plan spans and price rows; write lines for the change | Our pick |

Keep the plan she holds as dated spans: Basic from 1 March, then Pro from 27 April. Each span points at the price it was sold at.

Prices are rows too. They're added, never edited, and each starts on a date. When Basic goes up next January, a new row says so. Mira's span still points at the old row, so she keeps her price until a new span starts.

{{figure: mira-plan@spans}}

Charging or crediting only the part of a period that's left is **proration**. Her period is 30 days, and 18 of them are left.

- Basic, 12.00 for 18 of 30 days: 7.20 handed back.
- Pro, 30.00 for the same 18 days: 18.00 owed.
- Due now: 10.80.

{{figure: upgrade@lines}}

The credit comes from what she paid, discount included. In her half-price month, Basic's days would hand back half as much.

The change is one transaction, sent with a key from the app. It makes a charge row whose reason is the change's id, with those two lines. Step 3's rule still holds, so her renewal and her change each get a row.

The billing service queues the change's row at once, rather than waiting for the scheduler. A worker charges it like any renewal, with its own key.

Mira moves to Pro when the charge is recorded paid. That transaction ends Basic's span on 27 April and starts Pro's, seconds after she asks.

If her card is declined, nothing changes. She stays on Basic, the app tells her at once, and the change's row is closed. If the bank leaves it pending, Pro waits until it decides. Giving her Pro first would leave her on Pro for nothing after a decline.

A downgrade charges nothing, so it can't wait for a payment. One transaction switches the span and writes a settled change row, with both lines and an event. It saves what she's owed on the subscription, and her next renewal takes it off as a credit line. Nothing is refunded.

Amounts are whole cents. Each line is rounded on its own, and the total is the sum of the lines, so an invoice always adds up.

On 15 May, the scheduler writes her lines from the span in force, Pro, so she renews at 30.00.

{{figure: mira-months@plan-change}}

That's more rows to write, and Pro starts once it's paid, not the instant she taps.

## Step 9: Retry a declined card, then stop {#declined}

On 15 May, Mira's renewal at Pro's price is declined. There isn't enough money in her account that day. About {{decline_pct}} of first tries end this way.

> Think first: Mira's card is declined on 15 May. When do we try again, when do we stop, and what does she hear?

Most declines are a bad day, not a lost customer, so cancelling at once is wrong.

| Option | Verdict |
|---|---|
| Try every day until it works | Breaks: a closed card never works, the bank sees endless refusals, and nobody tells Mira |
| Try again only when she next logs in | Works at a cost: no load on the payment system, but money waits on her, and many never come back |
| A timed schedule that stops on a hard decline | Our pick |

Retrying a failed payment on a schedule, and telling the customer, is **dunning**.

We try up to {{retry_attempts}} more, spaced out over three weeks, as {{fig:retry-days}} shows. The transaction that records a decline sets the row back to due, with the next try number and that try's time. The scheduler queues it when the time comes, like any due row.

{{figure: retry-days}}

Only renewal rows come back this way. A declined change row stays closed, as step 8 said.

Each try is a new attempt with its own number, so it gets a new key. Step 5's rule, resend with the same key, holds within one attempt. The first key would only get the first decline back, and the bank would never be asked again.

Mira can tap "pay now". That only moves her row's next try to now; a worker claims and charges it as usual.

A hard decline, one the bank says will never pass, such as a closed card, stops the tries. Only a new card starts them again, and it moves the next try to now.

While tries run, the subscription is past due: owing, but not cancelled. Mira keeps her access, as does a customer whose first charge after a trial is declined. Mira hears at the first failure, and again if she is cancelled, not at every try.

When the last try fails, the subscription is cancelled. Its next period, already made, is marked void, and the scheduler passes over it.

{{figure: sub-states}}

Mira's first retry, the next day, is declined too. The second, on 19 May, goes through, and she gets her receipt. Her period still runs to 15 June.

{{figure: row-life@declined}}

{{figure: mira-months@declined}}

Some customers who would have paid are lost. {{fig:unpaid}} follows an average day's declines. If each try gets {{retry_recover_pct}} of the rest paid, that comes to about {{involuntary_cancel_day}} on an average day.

{{figure: unpaid}}

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mira's renewal on 15 June, a normal one, end to end.

{{figure: flow-renewal}}

1. At 9:00 on 15 June, the scheduler finds Mira's period due.
2. In one transaction it writes the period's line, Pro at 30.00, makes her next period, and makes a charge row.
3. It puts the row's id on the queue.
4. A worker takes the id and claims the row with one conditional update.
5. It sends the charge with the key for this row and try one.
6. The payment system says paid. The worker records it, with the event, in one transaction.
7. The relay puts the event on the log.
8. The invoice builder makes her invoice from the row's lines and stores the file.
9. The notifier emails her the receipt, and the export sends the event to accounting.

The second is a plan change.

{{figure: flow-change}}

1. Mira asks for Pro on 27 April, with a key from the app.
2. One transaction makes a charge row for the change, with its two lines.
3. A worker claims that row and charges 10.80 with its key, like any renewal.
4. The transaction that records it paid ends Basic's span and starts Pro's, with the event.
5. Her next renewal's lines are written from Pro.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the claim, the key and the charge in doubt. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: periods, trials, codes, changes, failed payments, invoices |
| 5 | Steps 1 and 2: the rows, and a scheduler that charges when due |
| 5 | Step 3: the busiest day against the payment system's limit |
| 15 | Steps 4 to 6: one worker per row, the key, and the sweeper |
| 10 | Steps 7 and 8: invoices and events, and a plan change |
| 5 | Step 9: declined cards |

Don't open with arithmetic. Give the sizes from the scope, then do the sum that decides something: one charge at a time against the busiest day.

Expect a push on one of these. Each is answered under Go deeper.

- Mira changes plan while her renewal is being charged. What happens?
- One bank declines every card for an hour. Who gets cancelled?
- How do you know the money you recorded is the money you took?
- A period starts on 31 January. When does the next one start?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Mira and let each moment break the last design. Each fix lives somewhere on the final map.

1. Sign-up writes a subscription and its periods; lines are written when a period falls due.
2. A scheduler charges each due period.
3. The busiest day: the scheduler makes charge rows, and many workers take them from a queue, held to half the payment system's limit.
4. Two workers: one conditional update claims the row.
5. A lost answer: send again with the same key.
6. A dead worker: the sweeper asks before it acts.
7. Lost news: the event is written with the result, and a relay sends it on.
8. A plan change: dated spans, price rows, and two lines on a charge of its own.
9. A declined card: timed tries with new keys, then a cancel.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A change that lands mid-renewal {#change-mid-renewal}

Mira asks for Pro a few seconds after her renewal row was made. The row is claimed, with Basic's lines on it. If the change applied now, its lines would credit Basic for days the renewal hasn't charged yet.

So a change waits while the started period's renewal is unsettled: no row yet, or a row that is due, charging or pending. The billing service saves the change as waiting. The transaction that records the renewal's answer then applies it, with the proration dated to when she asked.

Both transactions lock the subscription's row first, so they take turns. Without that, the renewal could finish between the change's check and its save, and the waiting change would never apply.

{{figure: change-race}}

She waits a few seconds, or a minute if the queue is busy. While a renewal is past due, a change waits for the card to be fixed, and the app says so. A change during a trial charges nothing. It only moves the span, so the lines of the first period she pays for come from the new plan.

### A bank declines every card {#bank-outage}

One bank has an outage and declines every card for an hour. Far more than the usual {{decline_pct}} of our first tries are declined.

The tries carry on as planned: they're spaced out, so most land after the outage. But a customer on their last try would be cancelled for the bank's fault. So we watch each bank's share of declines. While one is high, and for a while after, cancels from that bank wait.

{{figure: bank-outage}}

### Cancelling at the end of a paid period {#cancel}

Mira cancels on 27 April. She paid for the period to 15 May, so she keeps her access until then.

Her next period, to 15 June, already exists: the scheduler made it with her April renewal. Cancelling marks it void. The scheduler passes over a void period, so no charge row is made and no worker can charge her. Nothing is refunded, as agreed.

{{figure: cancel}}

### Matching our totals with the payment system {#daily-match}

Each day, a job adds up the charge rows we recorded as paid. It compares that with the payment system's daily report of what it took, charge by charge, matched on our charge id and try number.

A difference is looked into, never edited away. A charge it has and we don't is a row in doubt the sweeper missed. A charge we have and it doesn't is a bug. Either way, a person decides, and a fix is a new line or a credit note, never an edit.

### Month ends, leap days and yearly plans {#month-ends}

Take an anchor on the 31st. January's period ends on 28 February, the last day of that month. The next goes back to the anchor.

That's why each end comes from the anchor. Working from the last period's end would move the day to the 28th for good.

An anchor on 29 February works the same way: the last day of February in other years.

A yearly plan switched to monthly is a plan change. The rest of the year is credited, and the first monthly period starts at once.

### When one store isn't enough {#split-store}

One store holds this design for a long time. Each charge makes about {{writes_per_charge}} in the store: the claim, the answer, the event, the relay's mark and the invoice row.

At {{charge_budget}}, that's {{store_writes}}, which one database takes.

If its machine dies, a standby takes over: a second copy, kept ready. The standby must have each commit before that commit is confirmed. A copy that lags behind would lose the last payments recorded, and money we took would look as if it never was.

When it no longer fits, split by subscription. Everything that belongs to one subscription is kept on one part: its spans and periods, its charge rows and lines, and its events. So every transaction in this design still touches one part only.

### Other ways {#other-ways}

Pricing by usage bills at the end of a period, not the start. The scheduler writes lines from the usage counted in the period, then charges as before.

A refund is a new line and a new call to the payment system, with its own key. It never edits the old invoice.

Tax is a line too, worked out when the lines are written, and stored with the invoice. Rates change, so the invoice keeps the rate it used.
