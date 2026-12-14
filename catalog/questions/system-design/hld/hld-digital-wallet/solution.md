## The question {#question}

A digital wallet holds people's money. They send it to each other, pay shops, top up from a bank and withdraw to one. Every cent must be exact, and a payment must never happen twice or reach the wrong person. Design the system that keeps the money.

{{figure: question}}

Here's one problem to keep in mind. Maya owes Leo 20 dollars for dinner, and pays him from her wallet on the train. The train enters a tunnel, and her screen spins.

No answer comes. Did the money leave, and should she tap again? Step 4 answers it.

## What we're building {#scope}

Ask before you design. Money questions hide their hard parts in the answers.

| You ask | They say |
|---|---|
| How many payments, and how spiky? | About {{transfers_per_day}}, with a peak {{peak_factor}}. A shop's flash sale can send thousands a second into one account. |
| Which kinds of movement? | Person to person, paying a shop, topping up from a bank, and withdrawing to a bank. |
| What does exact mean? | Whole cents, one currency, never a decimal that rounds. A customer's balance never goes below zero. |
| What does the bank give us? | A call that can time out with no answer, a way to look a call up by our own reference, and a file of the day's movements each morning. |
| How long do we keep records? | {{retention_years}}. Nothing is edited. A mistake is put right by a new, opposite movement. |
| What if the other person's account can't be reached? | Say what the sender sees, and where the money is while it waits. |

We're building a wallet that moves money in four ways, shows a balance and a statement, and checks itself against the bank every morning. At peak, it takes {{peak_tps}}, and a flash sale adds {{hot_peak_rps}} into one shop.

We're not building cards, more than one currency, fraud checks or disputes. A refund here is just another payment.

We follow one payment the whole way: Maya's 20 dollars to Leo. Maya starts with 50 dollars, and Leo with 10. We count in cents, so Maya sends 2,000 cents out of her 5,000.

## Step 1: Move money between two balances {#two-balances}

Maya sends Leo 20 dollars. Her balance must fall by exactly that, and his must rise by the same.

> Think first: Maya sends Leo 20 dollars. What's the least the system has to store and do?

Start with one database and one table. Each account is a row, with its balance in whole cents.

{{figure: balance-rows}}

Cents are whole numbers, never decimals. A decimal type that rounds can turn ten cents into slightly more or slightly less. Over millions of payments, the books stop adding up.

The payment is a debit to Maya and a credit to Leo. A debit takes money out of an account, and a credit puts money in. Both rows must change, or neither.

A database gives us exactly that. A **transaction** is a group of changes the database makes all together, or not at all. The changes become final when it commits.

```sql
-- Maya pays Leo 20 dollars
BEGIN;
UPDATE accounts SET balance_cents = balance_cents - 2000 WHERE account_id = 'acct-maya';
UPDATE accounts SET balance_cents = balance_cents + 2000 WHERE account_id = 'acct-leo';
COMMIT;
```

If the server crashes before the commit, the database undoes the first update, and Maya keeps her 20 dollars. Two separate writes could take her money and never give it to Leo.

The phone guards against the wrong person. It shows Leo's name and photo before Maya confirms, then sends his account id, never a name. So the money can only land on the account she saw.

{{fig:balance-rows}} shows the rows after the commit: Maya has 3,000 cents, and Leo has 3,000. That's the whole design so far. But when Maya asks where her money went, the table can't say. It holds two numbers, and no history.

## Step 2: Keep a record of every movement {#statement}

Maya wants a statement of every movement. And each morning, we must check our numbers against the bank's. A balance alone can't show either.

> Think first: Maya asks where her 20 dollars went, and the bank's file disagrees with us. What should we have kept?

Keep every movement as rows that are only ever added. Each transfer gets one row in a transfers table. It also writes one entry per account it touches: Maya minus 2,000, Leo plus 2,000. All the entries together are the ledger, our book of every movement.

{{figure: dinner-entries@statement}}

The two entries add up to zero. That's the rule of **double-entry**: every movement is written on each account it touches, and the entries sum to zero. Inside our books, money only moves. It's never made or lost.

```sql
BEGIN;
INSERT INTO transfers (transfer_id, from_account, to_account, cents)
  VALUES ('dinner', 'acct-maya', 'acct-leo', 2000);
INSERT INTO entries (transfer_id, account_id, cents)
  VALUES ('dinner', 'acct-maya', -2000), ('dinner', 'acct-leo', 2000);
UPDATE accounts SET balance_cents = balance_cents - 2000 WHERE account_id = 'acct-maya';
UPDATE accounts SET balance_cents = balance_cents + 2000 WHERE account_id = 'acct-leo';
COMMIT;
```

The balance column stays, as a running total changed in the same transaction. So reading a balance is still one row.

Now the books can check themselves. Every balance must equal the sum of its own entries, and all the entries in the ledger must sum to zero. Maya's statement is just her entries, newest first.

An entry is never edited. A wrong payment is undone by a new transfer back, and both stay on the record. Edit the record we check the bank against, and nobody can prove which number was right.

It costs rows: {{entries_per_day}}, kept {{retention_years}}. That's about {{ledger_bytes}}. It's large, but simple, since we only ever add to it.

## Step 3: Stop two payments from overspending {#two-at-once}

The ledger works while payments come one at a time. They don't. Maya has 5,000 cents. Her phone sends Leo 2,000 at the same moment as her tablet pays Cobalt Sneakers, a shoe shop, 4,000.

> Think first: Maya's phone and tablet each spend from her 5,000 at the same moment. Where does the check happen, and where does the change?

Suppose each request reads the balance, checks it's enough, then writes a new one. {{fig:two-taps}} shows what happens.

{{figure: two-taps@both-read}}

Both read 5,000, and both see enough. The phone writes 3,000, then the tablet writes 1,000.

So Leo and Cobalt get 6,000 cents in all, from an account that held 5,000. Two requests on the same row, with a result that depends on timing, is called a race.

> Know first: while a transaction changes a row, the database holds a lock on it. Another transaction that wants to change the same row waits until the first commits.

| Option | Verdict |
|---|---|
| Read the balance, then write a new one | Breaks: both read 5,000 before either writes |
| Lock the row for the whole request, then read and write | Works at a cost: the lock is held across trips to the service, so every payment on the account waits longer |
| Write only if the balance hasn't changed since the read, else retry | Works at a cost: right, but a busy account retries again and again |
| One command that checks and takes together | Our pick |

Our pick puts the check inside the change. It's a **conditional update**: one database command that changes a row only where a condition holds.

```sql
UPDATE accounts
SET balance_cents = balance_cents - 4000
WHERE account_id = 'acct-maya' AND balance_cents >= 4000;
-- no row changed: refused, and no entries are written
```

{{figure: two-taps@one-waits}}

The phone's command runs first. 5,000 is at least 2,000, so one row changes, and Maya has 3,000.

The tablet's command waited on the row's lock. It now sees 3,000, which is less than 4,000, so no row changes.

The service counts the rows changed. One row means the money moved, so it writes the entries and commits. No row means the tablet is told "balance too low", and Cobalt gets nothing.

Locks bring one more trap. Say Maya pays Leo while Leo pays Maya. Each locks its payer's row, then waits for the other's, and neither can go on. So every payment updates its two rows in account-id order, and the two take turns.

The price is turns: payments on one account wait for its row. A person makes a few a second at most, so that's fine for now.

## Step 4: Count a resent payment once {#lost-reply}

Now the problem from the start. Maya's debit commits, and the reply is lost in the tunnel. Her phone hears nothing, so it sends the payment again.

> Think first: Maya's phone sends the same payment twice. What has to be remembered, and where, so it's one payment?

Maya still has 3,000 cents after the first try, so the second passes the check. Leo gets 4,000 cents in all, and Maya is down 4,000.

{{figure: tunnel@first-try}}

Never retrying doesn't help. The money did move, so Maya would pay again by hand. Checking "did Maya pay Leo 20 dollars in the last minute?" fails too: two real dinners of 20 dollars look the same.

The phone has to say "this is the same payment". So it makes an **idempotency key** for each payment: a random id it sends with every try, so the server does the payment once. It keeps the key until it has an answer.

The server stores the key in the same transaction as the debit, before the debit runs.

```sql
BEGIN;
INSERT INTO payment_keys (account_id, key, cents, to_account)
  VALUES ('acct-maya', 'k-7f3a', 2000, 'acct-leo');
-- a duplicate key fails here: roll back, and return the stored answer
UPDATE accounts SET balance_cents = balance_cents - 2000
WHERE account_id = 'acct-maya' AND balance_cents >= 2000;
-- no row changed: store 'refused', commit, and stop here
-- otherwise the entries and Leo's credit, as before
UPDATE payment_keys SET answer = 'accepted'
WHERE account_id = 'acct-maya' AND key = 'k-7f3a';
COMMIT;
```

The table is unique on the account and the key. A resend's insert fails, so the server rolls back and returns the stored answer. Nothing moves again. A refused payment stores "refused", so a resend gets the same refusal.

{{figure: tunnel@second-try}}

The order matters. If the debit ran first, a resend after the money left would be told "balance too low". Maya would think a payment that worked had failed.

Two tries can also arrive together. The second's insert waits on the first's, as with the row's lock. When the first commits, the second finds the key.

The key's row holds the amount and Leo's account id. A resend with the same key but a different amount or receiver is refused. So a bug in the phone can't turn one key into another payment.

A cache, a fast copy kept in memory, can't hold the keys alone. After a crash it can disagree with the ledger, so it may speed the check up, never be it.

So Maya should never tap again. Her phone resends with the same key, and she sees the one answer. Each payment now leaves a key row, kept {{key_days}}: {{key_total_bytes}}.

Old keys are deleted, which leaves one gap: a very late resend would look new. To close it, each request carries the time the phone first made it, the same on every try. The server refuses any request more than a day old.

## Step 5: Take more payments than one database can {#one-database}

All of this runs on one database. Count the work at peak.

> Think first: At peak with a sale we get {{sale_tps}}, and one database takes about {{shard_txn}}. What now?

{{fig:db-load}} draws them to scale. The peak alone, {{peak_tps}}, fits under one database's limit. But a database run near its limit is slow, with no room for a bad minute. And a flash sale adds {{hot_peak_rps}}, which makes {{sale_tps}}.

{{figure: db-load}}

| Option | Verdict |
|---|---|
| A bigger database | Works at a cost: we need several times one database's safe load. A bigger machine buys that once at best, and the next sale outgrows it |
| Copies of the database for reads | Breaks: every payment is a write, and copies don't share writes |
| Split the accounts by account id | Our pick |

Our pick splits the accounts over several databases. Each one is a **shard**: one of several databases, each holding a slice of the accounts. A hash of the account id, a number worked out from it, picks the shard.

{{figure: spread}}

Each shard holds its accounts' rows, entries and keys. A payment runs on the shard of the account it spends from, so Maya's check, debit and key stay in one transaction.

We plan each shard at {{target_util}} of its limit: {{shard_usable}} each. That gives {{shards_first}}.

Splitting by transfer id wouldn't work. Maya's balance check needs her row in one place.

A shard must not lose a payment it confirmed. So it copies every commit to a standby, a second database ready to take over, before it replies. A standby that lagged would lose the last confirmed payments.

While the standby takes over, that shard's payments wait a few seconds. Phones that time out resend safely with their keys.

Here's the catch. With accounts spread evenly, two accounts share a shard only one time in {{shards_first}}. So about {{cross_first}} of transfers have their two sides on different shards. And Cobalt's sale still lands on its one shard, which step 9 takes up.

## Step 6: Move money between two shards {#two-shards}

That cost comes first. Maya's account is on one shard, and Leo's is on another. Our transfer was one transaction on one database, and no transaction covers both.

> Think first: Maya and Leo are on different shards. How does the transfer finish, and where is the money in between?

| Option | Verdict |
|---|---|
| Debit Maya's shard, then credit Leo's, nothing in between | Breaks: a failed credit leaves 2,000 in no account |
| One commit across both shards | Works at a cost: nearly every payment holds locks on two shards, and if the process running the commit dies midway, both keep their locks until it returns |
| Two halves, the money parked in a holding account | Our pick |

Instead, the transfer runs in two halves, each its own transaction on one shard. Every shard has a holding account: our own account, where money waits between the halves. A change split into steps like this, which always finishes or is undone, is a **saga**.

First, the service checks that Leo's account is open. Then half one runs on Maya's shard: her key, the conditional debit, and a credit to that shard's holding. Half two runs on Leo's shard: it takes 2,000 from that shard's holding, and credits Leo.

{{figure: maya-to-leo@two-shards}}

Between the halves, the money sits in holding, never nowhere. Each half's entries sum to zero on its own shard.

{{figure: dinner-entries@two-shards}}

The never-below-zero rule is for customers, and holding is ours. So Leo's shard's holding may go below zero, and it does, by 2,000. Only the sum of holding across all shards means anything. It's the money on its way: 2,000 between the halves, and zero after.

Holding is busy, too. Each shard's holding is written {{holding_row_rate}}, more than one row takes. That's why holding keeps no running balance, only entries.

Maya is told "accepted" after half one, and her statement shows the payment "on its way". Leo sees it after half two, a moment later. Half two needs no balance check, since a credit can't overdraw anything.

We pay in load. Step 5 counted one transaction a payment, but a crossing transfer is now two. So at peak with a sale, the shards take {{sale_leg_peak}}, and we need {{shards}}, not {{shards_first}}. At that count, about {{cross_shard_share}} of transfers cross.

## Step 7: Finish a transfer after a crash {#crash-between}

Something has to run half two. So far, the wallet service does it, right after half one commits.

> Think first: Right after half one commits, the wallet service dies. Who finishes the transfer, and how do they know to?

The service crashes before it calls Leo's shard. Maya's money is in holding. Nothing anywhere says half two is owed.

{{figure: wallet-crash}}

Sending half two as a message after the commit doesn't fix it: a crash before the send still loses it. What's owed must be written down in the same transaction that owes it.

Half one also writes a row into an outbox table on Maya's shard: "credit Leo 2,000 for this transfer". This is a **transactional outbox**: a table of work still owed, written in the same transaction as the change that owes it. If half one commits, so does the row, and if not, neither does.

A relay finishes the work: a small process for each shard, with a spare that takes over if it dies. It sends waiting rows' half twos in parallel, grouped by the receiver's shard. A row that fails retries on its own, so a shard that's down holds up only the rows bound for it.

{{figure: maya-to-leo@crash-between}}

Once half two commits, the relay marks the row done. It marks many rows in one write, so this adds little load.

The relay can crash too, after half two commits but before it marks the row done. Then it sends half two again. So Leo's shard writes each half two into a table that's unique on the transfer and the half. The second time, the insert fails, and nothing changes.

The row's state is what Maya's statement shows: "on its way" while it waits, "done" after. If Leo's shard is down, Maya sees "on its way" for longer, and her money sits safely in holding.

What we add is one more process to run and watch. The age of the oldest waiting row says how late credits are running.

## Step 8: Withdraw to a bank that may not answer {#silent-bank}

So far, every movement stayed in our books. A withdrawal leaves them. Leo withdraws 25 dollars to his bank. We call the bank, and the call times out.

> Think first: The bank call times out. How do you know whether Leo's money left, and what happens to it meanwhile?

A timeout can't tell us whether the bank sent the money.

{{figure: bank-silence@call}}

| Option | Verdict |
|---|---|
| Treat a timeout as declined, and give the money back | Breaks: if the bank did pay out, Leo now has 25 dollars twice |
| Call the bank again | Breaks: if the first call went through, Leo is paid twice |
| Keep it pending, and ask the bank about our reference | Our pick |

Before any call, the money leaves Leo's balance for a pending account on his shard, an account of ours that holds it aside. While it sits there, the money is in a **pending state**: held until we learn how the call ended. The move is the same conditional debit as before, with Leo's key. In the same transaction, it writes a pay-out row, like an outbox row, marked waiting.

One part talks to the bank: the bank connector. It changes the row from waiting to tried with a conditional update, and only the connector whose update changed it calls the bank. The call carries our own reference for this withdrawal, and waits {{bank_timeout_s}} for an answer.

A tried row is never sent again, only looked up. So two connectors, or one that crashes and restarts, can't pay Leo twice.

{{figure: leo-withdraws}}

If the bank says "sent", the connector changes the row from tried to sent. In that same transaction, entries move the 2,500 from pending to the bank's account in our books. If it says "refused", the row becomes refused, and the entries move the money back to Leo. Each change is conditional, so only one thing ever settles a row.

If there's no answer, the money stays pending. The connector asks the bank about our reference: first after {{first_check_min}}, then twice as long each time. After {{bank_status_checks}} with no answer, about {{status_wait_hours}} in all, a person looks.

{{figure: bank-silence@checks}}

Leo sees "pending" the whole time. A "not found" soon after the call proves nothing, since the bank may still be working on it.

A top-up runs the other way, with a top-up row and our own reference, looked up the same way. Leo is credited only when that row changes from waiting to confirmed, so a second confirmation credits nothing.

The bank also has an account in our books, one on each shard. Like holding, it's ours and keeps only entries, and it may go below zero.

The cost here is waiting. Of {{bank_calls_per_day}}, about {{unknown_per_day}} end with no answer, and each waits minutes or hours.

## Step 9: Take a flash sale into one merchant {#flash-sale}

Money now leaves and enters our books safely. The last pressure is load on one account. Cobalt Sneakers runs a flash sale, and every payment adds to Cobalt's one balance row.

> Think first: Cobalt takes {{hot_peak_rps}} in its sale, and one balance row takes {{row_updates_s}}. What gives first, and what do we do?

Each update holds the row's lock until it commits, so one row takes about {{row_updates_s}}. The sale is {{hot_over_row}} that. Even the shard Cobalt sits on takes only {{shard_txn}}. {{fig:cobalt-sale}} draws the three.

{{figure: cobalt-sale}}

| Option | Verdict |
|---|---|
| More shards | Breaks: Cobalt's row is still one row on one shard |
| Queue the credits and add them in batches | Works at a cost: the balance lags the sale, and the queue, a line of work waiting its turn, is one more place a credit must never be lost |
| Split the balance into parts | Our pick |

A credit needs no check, since adding money can't overdraw. So Cobalt's balance can be split. Each part is a **sub-account**: one of several rows that together hold one balance. The parts are spread over the shards and only take credits, while Cobalt's main row stays and spends.

{{figure: cobalt-credits}}

Half one picks a part at random, and writes it into the outbox row. So every retry of half two goes to that same part. A retry that picked again could land on another shard, and credit Cobalt twice.

Cobalt's balance is its main row plus its parts. We split only busy merchants this way. A person's account is never split: a spend must check the whole balance, and that check needs one row.

At {{target_util}}, Cobalt needs {{hot_subs}}. Each shard takes about {{hot_per_shard}} of the sale. A read adds the parts up. To pay Cobalt out, we sweep its parts into the main row, then withdraw once.

## Step 10: Check the books against the bank each day {#morning-file}

Every piece now moves money correctly, as far as we can tell. Each morning, the bank sends a file of yesterday's movements: one line each, with our reference and the amount.

> Think first: A month from now, how do we know the money is right?

Comparing the day's totals with the bank's won't do. Two mistakes that cancel look like none, and a total can't say which line is wrong.

{{figure: bank-file@lists}}

A reconciler pairs every line instead. It reads the bank's file, the day's entries that touched the bank, and every pay-out and top-up row still open. It pairs them by our reference, then compares amounts. This is **reconciliation**: pairing our records with another party's, line by line, and chasing every difference.

{{figure: bank-file@pairs}}

In {{fig:bank-file}}, Leo's withdrawal of 2,500 matches our entry. A top-up of 4,000 matches too. A third line shows 1,500 where our entry says 1,550.

{{figure: bank-file@cases}}

A line with no pair waits one more day, since a movement near midnight can land in the next file. A line still unpaired, or with a different amount, becomes a case for a person. Nothing is edited: a case is settled with a new entry that says why.

The file also ends the doubt over a withdrawal the bank never answered. Its row is still pending, with no entry yet. If its line is in the file, the reconciler settles the row as sent, with the same conditional change the connector uses. If it's still missing after the extra day, the person on the case asks the bank.

Our own books are checked all day, too. Every balance must equal the sum of its entries, and every half one must find its half two in good time. Go deeper shows how, without adding up years of entries.

The file is {{recon_file_bytes}}, read as a stream: a line at a time, never loaded whole. About {{mismatches}} need a person, so we staff {{reviewers}}.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya's payment on a normal day, end to end.

{{figure: flow-send}}

1. Maya's phone sends the transfer, with its key and Leo's account id, to the wallet service.
2. On Maya's shard, one transaction stores the key, checks and takes 2,000 from Maya, credits holding, stores the answer, and writes an outbox row.
3. The phone is told "accepted". Maya's statement shows the payment "on its way".
4. The relay reads the outbox row, and sends half two to Leo's shard.
5. On Leo's shard, one transaction takes 2,000 from holding and credits Leo, unique on the transfer and the half.
6. The relay marks the row done. Maya's line changes to "done", and Leo's statement now shows the payment.

The second is Leo's withdrawal, when the bank answers.

{{figure: flow-withdraw}}

1. Leo's phone sends the withdrawal, with its key.
2. On Leo's shard, one transaction checks and moves 2,500 to pending, and writes a pay-out row.
3. The bank connector marks the row tried, and calls the bank with our reference.
4. The bank answers "sent". The connector marks the row sent, and writes the entries that take 2,500 out of pending.
5. Next morning, the reconciler pairs the bank's line with our entry.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the race on one balance, the lost reply, and money between two shards. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: kinds of movement, what exact means, what the bank gives us |
| 8 | Steps 1 to 3: one transaction, entries that sum to zero, one command that checks and takes |
| 7 | Step 4: the key, stored with the debit |
| 15 | Steps 5 to 7: shards, two halves through holding, the outbox and relay |
| 10 | Steps 8 to 10: the silent bank, the flash sale, the morning file |

Don't open with arithmetic. Do each sum when it decides something: the sale against one database, the doubled load of two halves, the sale against one row.

Expect a push on one of these. Each is answered under Go deeper.

- How do you know no money is stuck between shards?
- Leo's account is closed after half one. What happens to Maya's money?
- The connector dies in the middle of a pay-out. Does Leo get paid twice?
- How do you pay Cobalt out while its sale is still running?
- How do balances and statements stay fast?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table and one transaction, and let each failure break it. Each fix lives somewhere on the final map.

1. Two balances: one transaction, in whole cents.
2. A statement: entries that sum to zero, never edited.
3. Two taps at once: one command that checks and takes.
4. A lost reply: a key stored with the debit, before it.
5. Too many payments: shards by account id, each with a standby.
6. Two shards: two halves, the money parked in holding.
7. A crash between: an outbox row and a relay.
8. A silent bank: the money waits as pending, and we ask about our reference.
9. A flash sale: a busy merchant's balance in parts.
10. Every morning: each bank line paired with our records.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Checking the money on its way {#holding-row}

Holding across all shards adds up to the money on its way. But a live sum never quite matches, since each shard is read at a slightly different moment. So the check pairs by transfer instead.

{{figure: holding-check}}

Every few minutes, it lists each half one in holding by transfer id, and looks for its half two or its reversal. In {{fig:holding-check}}, one transfer of 2,500 has both halves. Maya's dinner has only half one so far, which is normal for a moment.

A half one with no match after a set age, such as an hour, alerts the person on call. Either half two was lost, or a shard has been down that long.

Balances are checked without adding up years of entries. The check saves each account's total at a point in the ledger, and each run adds only the entries since.

### When the credit can never land {#frozen}

Leo's account is closed after half one commits, so half two can never land.

{{figure: frozen-account}}

Silence is not a refusal. If Leo's shard is down, half two may still land, so the relay waits and nothing is reversed.

Only a definite refusal counts. Leo's shard records "refused" under the transfer and the half, so half two can never commit after it.

Then the relay runs a reverse transfer on Maya's shard: holding back to Maya, with entries that say why. It's unique on the transfer and "reverse", and it marks the outbox row reversed in the same transaction. So a retry can't pay Maya back twice. Leo sees nothing, since nothing ever reached him.

### The connector dies mid-payout {#connector-restart}

The connector marks the row tried, calls the bank, and dies before it hears back.

{{figure: connector-restart}}

On restart, it finds rows tried but not settled. It never calls the bank again for those; it asks about each reference instead. A "not found" right after a crash may only mean the bank hasn't finished, so it asks again on the usual schedule.

It may also die after marking the row tried, before the call. Then every lookup says "not found", and the checks run out. A person refunds Leo, or sends again, only once the bank confirms it has nothing and won't take that reference later.

Calling again with the same reference is safe only if the bank promises to run a reference once. Ours never promised that.

### How long a key lives {#key-life}

We keep keys {{key_days}}, and the server refuses a request more than a day old. The wide gap covers a phone whose clock runs hours fast.

A phone that gives up on a payment shows Maya its state from her statement. It never retries with a new key.

### Paying Cobalt out, and a bigger sale {#cobalt-payout}

Paying Cobalt out starts with a sweep. Each part moves its balance to Cobalt's main row like any transfer, with the usual conditional debit. Credits that land meanwhile wait for the next sweep. Then one withdrawal pays the main row out.

Cobalt's refunds spend from the main row too. One part alone may be short, and only the main row is checked in one place.

A bigger sale needs more parts. New parts start at zero and join the list that half one picks from. Old parts stay until a sweep empties them.

### Serving balances and statements {#statements}

Balance and statement reads come to {{read_peak}} at peak, more than the payments, and they needn't touch the shards.

{{figure: statement-reads}}

Each shard sends every commit, in order, to a log of ledger changes: a list kept in the order things happened. A statement store builds each customer's balance and statement from it, a moment behind. Phones read from there.

One trap: Maya pays, opens her balance, and sees the old one. So the payment's reply carries her new balance, and her own reads just after paying go to her shard. A spend never trusts the store; it checks the shard's own row.

Old entries move to cheap storage, by month. Each account keeps its balance as of the last month moved, so the sums still check.

### What breaks first {#what-breaks}

| What gives way | How you see it | What you do |
|---|---|---|
| A lagging relay | The oldest waiting outbox row gets older | Add relay capacity, or look for a shard that's down |
| One shard with too many busy accounts | That shard's time per transaction climbs | Split its busy merchants into parts, or move accounts |
| A bad day at the bank | Many calls end with no answer | Slow the calls down; pending money waits safely |
| More cases than people | Open cases pile up | Add people, and look for a bug behind a pattern |

Moving accounts, or adding a shard, needs one more piece. With a plain hash over the shard count, a new shard would move most accounts. So the hash picks one of many fixed buckets, and a small map says which shard holds each.

To move a bucket, we pause its writes for a moment, copy its balances, entries, keys and outbox rows, then change the map. A phone that times out meanwhile resends with its key.

### Other ways {#other-ways}

One commit across shards is a real choice. It buys a single moment when both sides change. Step 6 gave its cost: locks on two shards for most payments, stuck if the process running the commit dies.

A second currency means a balance per currency, and a conversion as a transfer through our own account in each.
