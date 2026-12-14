## The question {#question}

Design the payment system behind an online marketplace. A customer pays for an order, we charge their card through an outside card processor, and the seller is paid later. Money must never be lost, made up or taken twice, even when a call fails halfway or the processor is slow or unclear.

{{figure: question}}

We'll follow one customer. Noor buys a teapot and two cups from Kestrel Pottery, a seller on our marketplace. The order is 40.00. The platform keeps a tenth as its fee, so Kestrel is owed 36.00.

Here's one problem to keep in mind. Our server asks the processor to charge Noor 40.00. The processor charges her card, but its answer never reaches us, and the call times out, as {{fig:lost-answer}} shows.

Was she charged? What should our records say, and what does Noor see? Step 4 answers it.

{{figure: lost-answer@lost}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many payments? | About {{payments_per_day}}, with sale days peaking at {{peak_factor}} the average. |
| How long can a customer wait for a result? | A few seconds. After that, show the payment as processing, and tell them when it's done. |
| What does the processor let us do? | Charge a saved card by its token, refund, and look up a past charge or refund by an id of ours. It calls us back when a payment moves, and each day sends a file of everything it settled, the money it really moved. |
| Is a repeated charge safe at the processor? | Only if the repeat carries the same key, and only for about a day. After that it forgets the key. |
| Do refunds matter? | Yes, full and partial, and they go in the same record. |
| How long are records kept? | {{retention_years}}, for audit. |
| Who ships the order? | The order service, which another team runs. Tell it when an order is paid. |

So we build three things: charging a saved card for an order, refunds, and an exact record of every movement of money, which says what each seller is owed.

Two promises sit above the rest: a payment is never charged twice, whatever anyone retries, and its outcome is always known in the end. Card numbers never touch our systems, and checkout keeps working when the processor is slow or down.

We leave out fraud checks, tax and paying sellers' banks, and each payment is in one currency. There's one processor; a second comes back in Go deeper.

## The numbers that matter {#numbers}

We get {{payments_per_day}}, or {{payment_qps}} on average.

On a sale day the peak is {{peak_factor}} that: {{peak_payment_qps}}.

Each payment writes to the database a few times as it moves along. Each saved write is a commit, and a payment makes about {{commits_per_payment}} from start to finish. So the peak is {{peak_commits}}.

One ordinary database takes about {{db_commits}}. {{fig:load}} draws the three to scale.

{{figure: load}}

One database takes every commit, with room to spare. History is another matter: records stay for {{retention_years}}.

That's {{payments_kept}}, and {{entries_kept}} in the record of money. Closed months move to cheap archive storage, where an audit can still read them.

The interview's time goes on failure, which happens daily. About one call to the processor in a thousand ends with no answer: {{timeouts_per_day}}. That's too many to sort out by hand, so each needs a state of its own, and a way out.

## Step 1: Charge the card while the customer waits {#charge-in-request}

Noor taps Pay. We must charge her card 40.00, and tell her and the order service whether it worked. Start with the simplest design that does that.

> Think first: Noor taps Pay. What's the least the API has to do?

Noor saved her card on an earlier visit. Its number went straight from her browser to the processor, which kept it and gave us a token: a stand-in that only the processor can turn back into her card.

That swap is **tokenisation**. We store the token, never the number, so card numbers never touch our systems.

Our API server takes requests from the shop's pages. When Noor taps Pay, the page sends the order's id and her token. The API server reads the amount from the order itself, so no page can set its own price.

Then it does three things, as {{fig:happy-path}} shows. It asks the processor to charge the token 40.00, and waits. On a yes, it saves a payment row as succeeded, and tells the order service. On a no, it saves the row as failed, and tells Noor her card was declined.

{{figure: happy-path}}

This works while nothing fails, and Noor waits a second or two. But say the page spins for a moment, and she taps Pay again. Nothing in the second request says it's the same payment.

## Step 2: Make a second tap harmless {#idempotency-key}

Noor taps Pay twice. A load balancer, which spreads requests over our API servers, sends the two taps to two servers. Each calls the processor, and her card is charged 40.00 twice, as {{fig:double-tap}} shows.

{{figure: double-tap@two-taps}}

> Think first: The second tap is the same payment. How can the second request know that?

| Option | Verdict |
|---|---|
| Grey out the button after one tap | Breaks: a reload, or a retry after a dropped connection, sends Pay again anyway |
| Look for a payment for this order, and insert one if there's none | Breaks: two taps at once both look, both find none, and both insert |
| A key per checkout, saved with the payment under a unique constraint | Our pick |

When Noor opens checkout, the page makes one random key for it, and sends it with every try of Pay. That's an **idempotency key**: a key sent with every try of one request, so a repeat is known and does nothing new.

The API saves the payment row and its key first, in one insert, before it calls anyone. The key's column has a unique constraint, a rule that no two rows share a value. So the database refuses a second row with the same key.

```sql
-- Noor's first tap: the payment and its key, in one insert
INSERT INTO payments (id, checkout_key, order_id, amount, state)
VALUES ('P7', 'chk_teapot', 'O12', 4000, 'started');
-- the second tap's insert fails: checkout_key is unique
```

Of two inserts at once, one wins. The other fails, reads the winner's row, and answers at once: "processing", or the result. It never waits for the winner, which might have died.

{{figure: double-tap@second-tap}}

The insert is the check. Reading for the key, then writing, leaves a gap in which both taps find nothing.

The same key on a different order is refused, since that's a bug in the page. And a reload or a second tab makes a new key, so the order gets a guard too: at most one payment per order that hasn't failed.

In a second tab, the insert fails on this index, so it reads the order's live payment and answers with that. After a decline, Noor tries again with a new key.

```sql
-- at most one open or paid payment per order
CREATE UNIQUE INDEX one_live_payment ON payments (order_id)
WHERE state <> 'failed';
```

{{figure: payments-table}}

{{fig:payments-table}} shows the table. The keys cost a little storage, and a payment row now exists before the charge, at started.

## Step 3: Survive a crash just after the charge {#processor-key}

The API server saves Noor's payment as started, and calls the processor. The processor charges her 40.00. Then the server dies, before it saves the answer.

> Think first: Noor's card was charged, and nothing on our side remembers it. How do we make the retry safe?

Her browser hears nothing, and retries with the same checkout key. The insert fails, and the row says started. If the retry now calls the processor plainly, the processor charges Noor a second time, as {{fig:crash}} shows.

{{figure: crash@crash}}

A database transaction is a group of writes saved together or not at all. Wrapping the call in one is no help: the crash undoes our row, while her card stays charged. Nor is asking the processor first. The first call may still be on its way: the ask hears "no such charge", the retry charges, and then the first call lands too.

So give the processor a key as well: our payment id, P7, which never changes. The processor remembers each key with the answer it gave. A repeat call with the same key gets the first answer back, and charges nothing new.

{{figure: crash@safe-retry}}

Now a retry that finds the row at started, with no result after a few seconds, calls again with key P7. It needn't know whether the first server died or is only slow. If the first call is still running, the processor replies that a call with this key is in progress, and the retry counts that as no answer yet.

So there are keys at both ends. The checkout key stops a second payment; our payment id stops a second charge. The price is that the processor remembers a key for about a day, not for ever. Step 6 comes back to that.

First, a worse case than a crash: a call that never answers.

## Step 4: Handle a call that never answers {#unknown-state}

This is the problem from the start. The processor charged Noor, but its answer was lost. The API server gave up after {{call_timeout_s}}, inside the few seconds Noor will wait. With {{timeouts_per_day}} like this, it isn't rare.

{{figure: lost-answer@noted}}

> Think first: The call timed out. Was Noor charged, and what do we write down?

| Option | Verdict |
|---|---|
| Call it failed, so Noor can pay again | Breaks: it did go through, so she pays twice |
| Call it succeeded, so we keep the sale | Breaks: had it failed, we ship a teapot nobody paid for |
| Call it unknown, and find out | Our pick |

We don't know, so we write that down. A payment gets five states, in this order, as {{fig:payment-life}} shows. That's a **state machine**: a fixed set of states and the moves allowed between them.

{{figure: payment-life}}

- Started: the API saved it, and nobody has called the processor.
- Charging: a call may be out. The API writes this just before it calls.
- Unknown: a call ended with no answer.
- Succeeded: the processor said yes.
- Failed: the processor said no.

A payment only moves down this list, never back up, though it may skip a state. Each move is one conditional update, a change that works only from an earlier state. The database checks and changes in one step, so two parts racing on one payment can't both move it.

```sql
-- the processor said yes: move Noor's payment on, only from an earlier state
UPDATE payments SET state = 'succeeded'
WHERE id = 'P7' AND state IN ('charging', 'unknown');
-- no row changed means another part moved it first
```

Now someone has to find out. A small job we call the checker looks for unknown payments, and for ones left at charging over a minute, which a server that died mid-call left behind. The database's own clock stamps each move, so no server's clock decides what "over a minute" means.

For each, the checker asks the processor about the charge by our payment id. Asking never charges. A yes or a no moves the payment on.

"No such charge" proves nothing yet: the first call may still be on its way. So for the first few hours, while the processor surely remembers the key, the checker resends the same charge with the same key. If the first landed, the processor returns its answer; if not, this one charges her once.

When the processor doesn't answer, the checker tries again, waiting a little longer each time, as {{fig:noor-waits}} shows for Noor. After an hour still unknown, a person is alerted, and the checker keeps going.

{{figure: noor-waits}}

Meanwhile Noor sees "processing, we'll email you when it's done". The order service hears nothing yet, so the teapot waits.

Noor's wait is the cost, sometimes minutes. Two problems remain. Checkout still waits on the processor, so when it's down, every checkout holds a server for the whole timeout. And a server that dies after saving a payment, but before calling, leaves it at started for ever.

## Step 5: Keep checkout up when the processor is down {#background}

At 8 pm on the sale day, the processor stops answering for twenty minutes. Every checkout holds an API server for the whole timeout, and Noor stares at a spinner. And one server dies just after saving a payment, before calling, so nobody will ever charge it.

> Think first: The processor is down for twenty minutes on the sale day. Does checkout have to wait for it?

It doesn't. Checkout can save the payment, answer "processing", and charge in the background. The hard part is handing that work over without losing it.

The usual hand-over is a queue: a list of messages that waits for a worker to take each one. But saving to the database and sending to a queue are two writes, and a crash between them loses one.

So the work can go into the database too, as an outbox row: a note of the charge still owed. A relay, a small process, later sends each new row on to the queue.

| Option | Verdict |
|---|---|
| Save the payment, then put a command on a queue | Breaks: a crash between the two loses the charge |
| A job that scans for payments still at started | Works at a cost: every scan reads the table, and each charge waits for the next scan |
| An outbox row in the same transaction, sent on by a relay | Our pick |

The API saves the payment, its key and the outbox row in one transaction, so all three are saved or none is. Then it answers "processing". This is a **transactional outbox**: a row saved in the same transaction as the change, and sent on by a relay later.

{{figure: accept}}

{{fig:accept}} shows how short checkout now is: one transaction, then an answer. The rest happens in the background, as {{fig:charge}} shows.

1. The relay puts each new outbox row on the queue as a charge command, then marks the row sent.
2. A charge worker takes the command, and claims the payment, started to charging, noting when the call went out.
3. It charges Noor's token, with our payment id as the key.
4. On a yes or a no, one transaction moves the payment on, and adds an outbox row: a notice for the order service.
5. The relay puts the notice on the queue, and the order service reads it.

{{figure: charge}}

The notice rides the outbox for the same reason as the charge: telling the order service after the commit is two writes again. So every move to succeeded or failed adds its notice in the same transaction, whoever makes it, the checker included.

A worker retries a call only when it surely never left, such as a refused connection, waiting a second, then two, then four, up to a minute. A call that may have arrived, like a timeout, isn't retried in that loop: the worker writes unknown, and the checker takes over.

When the processor is down, a circuit breaker, a switch that stops calls to a part that keeps failing, opens once most of the last twenty calls have failed. While it's open, workers take no commands, and the charges wait on the queue. After half a minute it lets one trial call through; if that works, calls start again.

Every step here can run twice. The relay may send a command twice, if it dies before marking the row sent. A worker that dies mid-call never says it's done, so the queue hands its command to another, which finds charging and calls again with the same key. {{fig:repeats}} shows why each repeat is harmless.

{{figure: repeats}}

One gap is left: a queue that loses a command after the relay marked it sent. So the checker also takes payments at started for over a few minutes, and queues their charge again. A command that keeps failing while the processor is up goes to a person.

The cost: Noor sees "processing" for a second or two, and every step must be safe to repeat. With each call taking about {{psp_seconds}}, the workers hold about {{in_flight}} open at peak.

The queue now holds charges through an outage. But the processor forgets a key after about a day.

## Step 6: Charge after a long outage {#old-commands}

A worker claims Noor's payment and sends the charge. The processor charges her, then goes down for two days, and the worker dies before it hears back. Her command comes back to the queue, but the breaker is open, so it waits there, uncalled.

> Think first: The worker picks up a two-day-old command. The processor forgot its key. What does it send?

When the processor returns, a worker takes the command, finds charging, and calls with key P7 as before. But the processor remembers a key for only {{key_memory_hours}}. It has forgotten P7, so it charges Noor again, as {{fig:old-command}} shows.

{{figure: old-command}}

Dropping an old command loses a payment that was never charged. Marking them failed is no better: Noor was charged, and would pay twice.

So a key is only safe while the processor remembers it. Within {{resend_hours}} of the first call, a worker calls again with the key, as before. That's well inside the key's memory.

After that, it asks first, by our payment id, which the processor keeps on the charge for good. If the processor has the charge, its answer moves the payment on. Noor's two-day-old payment ends here, as succeeded.

If there's no record, Noor was never charged: hours after the first call, no call can still be on its way. So the worker charges, with the same key.

Two workers may hold the same old command, both hear "no record", and both charge with key P7. The processor forgot P7 long ago, so it takes the first of the two as new, and remembers P7 again. The second gets the first one's answer.

A pending payment also needs an end. A day after checkout, "no record" no longer leads to a charge: the payment moves to failed, and Noor is told. She isn't charged days later for an order she may have given up on.

The checker follows the same rule: resend with the key early, ask first later. An old command costs one extra call, and new ones are charged as before.

So far we find things out by asking. But the processor also calls us, sometimes days later.

## Step 7: Take in the processor's callbacks {#callbacks}

The processor calls us back as a payment moves, and its callbacks come late, twice, or out of order. Noor's "succeeded" arrives. Then a "processing" sent a minute earlier arrives after it, as {{fig:out-of-order}} shows.

{{figure: out-of-order@arrive}}

> Think first: Noor's callbacks arrive as succeeded, then processing. What does her payment end as?

Applied as they came, the late "processing" would set her payment back.

A callback is a **webhook**: a call another company makes to an address of ours when something changes. A callback receiver takes them in. Each is signed: it carries a code worked out from the message and a secret only the processor and we hold, so nobody else can send one.

Each processor event maps to one of our states: its "processing" is our charging. Then, in one transaction, the receiver saves the event's id under a unique constraint, and makes the same forward-only update as the checker. If the payment moved, it adds the outbox notice.

```sql
-- in one transaction
INSERT INTO callback_events (event_id) VALUES ('evt_noor_succeeded');
UPDATE payments SET state = 'succeeded'
WHERE id = 'P7' AND state IN ('charging', 'unknown');
-- then the notice, only if a row changed
```

A repeat is refused by its event id. An event that is older and late changes nothing: "processing" moves a payment to charging only from started, and Noor's is past that.

{{figure: out-of-order@applied}}

A success for a payment we marked failed doesn't move it either. It goes to a person, since money was taken for an order we told Noor had failed. And the receiver answers only after the commit, so if it crashes first, the processor sends the callback again.

Keeping the callback with the newest time wouldn't work, since their clocks and ours differ; we trust the order of the states. And a callback can be lost, so the checker keeps asking. Three parts now settle a payment, and whichever comes second finds it already moved, and changes nothing.

Noor's payment now has the right state. But what is Kestrel owed, once Noor returns the cups and the platform keeps a fee?

## Step 8: Record every movement of money {#ledger}

A week later Noor returns the cups, and gets 15.00 back. Say we keep a balance column for Kestrel, and overwrite it with its share of the refund taken off.

> Think first: Noor gets 15.00 back. How do we write that down so an auditor can follow it years later?

A month on, Kestrel asks why its balance dropped, and the row can't say, as {{fig:entries}} shows. An audit asks the same about every change, for {{retention_years}}.

{{figure: entries@column}}

| Option | Verdict |
|---|---|
| A balance column per account, updated in place | Breaks: the history is gone, and an audit is a question about history |
| Keep every event, and work out balances from them | Works at a cost: nothing checks that the money adds up |
| Entries that sum to zero, only ever added | Our pick |

Money is never made or lost in our record, only moved between accounts: here the processor's, Kestrel's, and the platform's fee.

Money the processor holds for us is a plus. A minus says whose that money is: Kestrel's share, which we owe it, or the fee, which the platform earned. Amounts are whole cents, never floats, the computer's inexact decimals.

So Noor's charge is three entries.

- The processor holds 40.00 for us: +4000.
- We owe Kestrel 36.00: -3600.
- The platform earns its fee, 4.00: -400.

They sum to zero. A record like this is a **double-entry ledger**: each movement of money is entries that sum to zero, only ever added.

{{figure: entries@charge}}

The entries go in the same transaction as the move to succeeded, whoever makes it. Each entry carries a transaction id, made of the payment or refund id and the movement, such as P7's charge. The transaction id and the account are unique together, so a second posting of the same charge is refused.

A refund runs on the same machinery as a payment. It has its own row and key, its own states and outbox command, and the checker when its call goes quiet. Saving it is one transaction: the refund row under its unique key, and the payment's refunded total, grown only within what was paid.

```sql
-- in one transaction: P7's refund of the cups
INSERT INTO refunds (id, refund_key, payment_id, amount, state)
VALUES ('P7-R1', 'ret_cups', 'P7', 1500, 'started');
UPDATE payments SET refunded = refunded + 1500
WHERE id = 'P7' AND state = 'succeeded'
  AND refunded + 1500 <= amount;
-- no row changed: roll back, and refuse the refund
```

So two partial refunds at once can't pass 40.00, and only a paid payment is refunded. A repeated request fails on the refund's key, and both writes roll back. If the processor refuses the refund, its move to failed takes 1500 back off the total, in the same transaction, so only once.

When the refund succeeds, it posts three more.

- The processor holds 15.00 less: -1500.
- Kestrel gives back its share, 13.50: +1350.
- The platform gives back its tenth, 1.50: +150.

Again they sum to zero.

{{figure: entries@refund}}

Nothing earlier changed. Kestrel's balance is the sum of its entries, -3600 and +1350.

That's -2250, so we owe Kestrel 22.50.

A balance is a sum, so each account keeps a snapshot, a saved copy of its balance, and adds the entries since. A check refuses any transaction that doesn't sum to zero, and a nightly job proves every one does.

At {{entries_per_payment}} a payment, that's {{ledger_rows}} at peak. Those rows ride in commits we already counted.

Our record is now exact about what we did. But it can still disagree with what the processor did.

## Step 9: Find where our records and the processor's differ {#reconcile}

Noor's refund call timed out, so her refund is unknown. Its callback is lost, and the checker's questions keep failing on the processor's bad day. We show her refund as pending, while the processor has paid it.

> Think first: Our records say Noor's refund is unknown. The processor paid it. How would we ever find out?

Nothing inside our system can see that, or catch our own bugs, since every part checks against our own record.

| Option | Verdict |
|---|---|
| Trust our own records | Breaks: they miss whatever happened on the processor's side |
| Trust the processor's file | Breaks: it can't show our bugs, and gives us no trail of our own |
| Match both every day | Our pick |

So we match two records kept apart. Each line of the processor's daily file carries our payment or refund id, which we attach to every call, beside its own reference.

A daily job matches the file against our ledger, by our id and the amount. That's **reconciliation**: matching our records with someone else's, one line at a time, to find where they differ.

We match on our id because a call that never answered never gave us the processor's reference.

{{figure: match@lines}}

{{fig:match}} shows four lines from one day, and what each difference means.

{{figure: match@outcomes}}

- A match, like Noor's charge, is fine.
- A line the file has and our ledger doesn't, like Noor's refund, is usually a lost callback: we hold it as unknown, with no entries. The job makes the same forward-only move, and posts the entries under the same transaction id, so nothing posts twice.
- A line only in our ledger may settle tomorrow. So it waits a few days, then goes to a person.
- Amounts that differ go to a person at once.

A fix is always new entries. A file that comes late or short is a gap, not a list of mismatches, and the job runs again when the rest comes.

The trade: a mismatch can last up to a day before the match finds it. Known patterns fix themselves, and the rest need a person.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Noor pays. Checkout is one transaction, and the charge is handed on.

{{figure: flow-pay}}

Then her charge goes through, end to end.

{{figure: flow-charge}}

The callback arrives later and changes nothing. That night, the match finds Noor's charge in the processor's file, by P7, with the same amount.

A week later, she returns the cups.

{{figure: flow-refund}}

Kestrel's balance, the sum of its entries, now shows 22.50 owed. Here's what each table keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: on repeats, on unclear answers, and on the record of money. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what the processor offers, refunds, the wait |
| 5 | The sizes, then steps 1 and 2 |
| 15 | Steps 3 to 5: a crash, a lost answer, the background |
| 8 | Steps 6 and 7: old commands and callbacks |
| 12 | Steps 8 and 9: the ledger and the daily match |

Give the sizes once, early, and say what they mean: one database takes every commit, and old months go to archive storage. Then spend the time on what fails.

Expect a push on a sale day, a database failover, two fixers on one payment, holding money until shipping, or a late dispute. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one call while Noor waited, and broke it at every arrow. Each fix lives on the final map.

1. A charge inside the request, with a token instead of the card.
2. A second tap: a checkout key, unique in the database.
3. A crash after the charge: our payment id as the processor's key.
4. A lost answer: an unknown state, and a checker that asks.
5. An outage: an outbox row, a relay, a queue and workers.
6. An old command: ask first, once the key may be forgotten.
7. Callbacks: signed, saved once by id, applied forward only.
8. A refund: entries that sum to zero, only ever added.
9. Records that disagree: a daily match against the processor's file.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A sale day, and what breaks first {#sale-day}

On a sale day the peak is {{peak_payment_qps}}, and the processor limits the calls a second it takes from us. The workers pace themselves to that limit, the queue holds the rest, and checkout keeps answering "processing".

When the processor stops, {{fig:sale-day}} shows what follows. The breaker opens, and the charges wait on the queue. Calls that were out go to unknown, for the checker.

Once it's back, the workers charge at {{drain_factor}} the peak rate, within the processor's limit, so twenty minutes of waiting charges drain in another twenty. That's {{drain_commits}}, still inside one database. Noor's charge lands a minute after the processor returns.

{{figure: sale-day}}

Watch three things. The oldest unknown payment, which a person sees at an hour. The oldest command on the queue, which says how far behind charging is. And transactions that don't sum to zero, which must be none.

A pile of unknown payments after an outage is normal, and the checker's growing waits keep it from knocking the processor over.

### When the database fails over {#failover}

The database keeps a copy on a second machine. If the first dies, we fail over: the copy takes its place. If the copy is updated after we answer, a failover loses the last few commits, keys and outbox rows among them.

Then Noor's retry finds no row, inserts a new payment with a new id, and the processor charges her again. So a commit waits until the copy has it, before we answer anyone or call the processor. That costs a few milliseconds a commit, easy at {{peak_commits}}.

Whatever is still lost, the daily match finds in the processor's file, with an id we have no row for, and a person sorts it out.

### Splitting the ledger {#ledger-split}

This is only for when volume grows. At {{growth}} today's volume, the peak is {{grown_commits}}.

We'd plan to use {{target_util}} of each database, so that needs {{ledger_shards}}.

Split by order id, never by account. Everything about one order then sits on one database, as {{fig:ledger-split}} shows: its payment, refunds, keys and entries. Summing to zero stays one local transaction, and the unique checkout key and the one live payment per order still work. Split by account, Noor's charge would touch three databases, and need a transaction across them.

{{figure: ledger-split}}

Payment and refund ids carry their database's number, so a callback or a file line goes straight to the right one. An account's entries spread over every database, so its balance is the sum of its parts. For the fee account, which every payment touches, each database keeps a snapshot of its part, and a job adds them up now and then.

### Two fixers on one payment {#two-fixers}

A payment has been unknown for a day. The checker hears a yes just as the daily match finds the charge in the file. Both try to settle it, as {{fig:two-fixers}} shows.

{{figure: two-fixers}}

Each runs the same conditional update in its own transaction. One finds the payment still unknown, moves it and posts the entries. The other changes no row, and posts nothing. Even if a bug made it try, the unique transaction id refuses a second posting.

### Holding the money before taking it {#authorise-capture}

Many shops don't take the money at checkout. They use **authorise and capture**: holding money on a card first, and taking it later.

At checkout, the processor holds 40.00 on Noor's card, and we capture it when the order ships. If the teapot is out of stock, we release the hold.

Each is another outside call, with its own key and unknown state. A hold ends on its own after some days, so a late order must capture before then, or authorise again. The ledger posts nothing for a hold: money moves only at capture.

### A dispute months later {#chargeback}

Months later, Noor disputes the charge with her bank, and the processor's callback says the money is taken back. That's a **chargeback**: a customer's bank taking a payment back after a dispute.

It's a new event with its own id, and it posts new entries that reverse the charge's, leaving the original as it was. If we win the dispute, more entries move the money back.

### Adding a second processor {#second-processor}

A second processor helps when the first is down, but only for new payments. Each payment goes to one processor, and records which. Saved cards are the catch: Noor's token works only at the first, so each card needs a token at each processor, or a card store both accept.

An unknown payment never moves to the other processor; if the first did charge Noor, she'd pay twice. The checker asks the first, and each processor's file is matched against its own payments.

### Paying sellers {#payouts}

Paying Kestrel is another outside call, to a bank, with the same failures. So a payout gets its own row and key, its own unknown state, and entries that sum to zero: Kestrel's account gets +2250, bringing what we owe it to nothing. The bank's statement gets a daily match of its own.

Money reaches us the same way, less the processor's own fee. Its file and its payout to us are net of that fee. So each file line carries the gross amount and the fee, the fee posts to a cost account of ours, and the match compares the gross.
