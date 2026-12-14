## The question {#question}

Charities post campaigns, and supporters give a one-time or monthly amount by card. A campaign may go viral overnight, and nobody may be charged twice for one gift. Show how a page is made and shown, and how a gift is recorded and gets its receipt. Then show how the total stays right as gifts land together, and how each charity gets a clear report with its monthly payout.

{{figure: question}}

Our running example is Riverside Food Bank. It posts a campaign called Winter Meals, with a goal of 2 million dollars.

On the evening of 3 December, a TV chef shares it. The rush peaks near 22:00.

Early on, at 21:40, Maya gives 25 dollars on her phone, on a train.

Here's one problem to keep in mind. Maya taps Give, and her train enters a tunnel. The spinner turns for 20 seconds, so she taps again.

Was she charged once or twice? {{fig:double-tap}} shows her taps. Step 4 answers it.

{{figure: double-tap@taps}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Who charges the cards? | A card company we pay. We never see or keep card numbers. |
| Who pays the card fees? | The card company takes its fee from each gift. The charity's report shows it. We take no cut for now. |
| How fresh must the total be? | Within a few seconds of a gift. It must never count a gift twice or lose one. |
| When do monthly gifts charge? | On the day of the month the supporter first gave. They can stop any time. |
| When does a charity get paid? | Once a month, for gifts from midnight on the 1st up to midnight on the next 1st, UTC. Paid by the 5th, with a report that matches the money. |
| One currency? | Yes, dollars, for now. |

UTC is world time, one clock for everyone, so a month starts at the same moment everywhere.

On a viral night, one campaign gets {{peak_page_views}} and {{peak_gifts}}. A receipt should arrive within a minute of a gift.

We're not building a second currency, search or bank transfers. Fraud checks wait too, though one kind comes back under Go deeper.

## Step 1: Create and show a campaign page {#one-page}

Riverside writes Winter Meals: a story, three photos and a goal of 2 million dollars. Anyone with the link can open it.

> Think first: What's the least we need to store and serve for Riverside's page?

Start with one web server and one database. A database here is a program that keeps tables of rows on disk, and answers questions about them. Riverside's form writes one row to a campaigns table.

```sql
CREATE TABLE campaigns (
  id      text PRIMARY KEY,          -- 'winter-meals'
  title   text NOT NULL,
  story   text NOT NULL,
  goal    bigint NOT NULL,           -- in cents
  raised  bigint NOT NULL DEFAULT 0, -- in cents
  photos  text[] NOT NULL            -- addresses in object storage
);
```

Each column has a type. Text holds words, and text[] a list of them. A bigint holds any whole number we'll need. The primary key is the id no two rows may share.

Money is kept in whole cents, so adding never rounds.

The photos don't go in the database. They go to **object storage**, such as S3: cheap storage for files, each at its own web address. The row keeps the three addresses, as {{fig:winter-meals}} shows.

{{figure: winter-meals}}

A page load reads the row, and the web server draws the page from it. The browser then fetches the photos straight from storage. Photos in the database would work, but every page load would drag megabytes through it.

The cost is one database read per page load. At tens of views a second, that's nothing. But Winter Meals is about to go viral.

## Step 2: Serve a page that goes viral overnight {#viral-page}

The TV chef shares the link. Within half an hour, Winter Meals gets {{peak_page_views}}. One database answers about {{db_reads}}, and each page load needs one.

> Think first: {{peak_page_views}} open the same page, and one database answers about {{db_reads}}. What do we do?

{{fig:viral-night}} draws those, to scale, beside a normal night of {{normal_page_views}}.

{{figure: viral-night@viral}}

Every one of those visitors sees the same page, so we needn't build it for each of them.

One way to use that is a **CDN**, a content delivery network. It's a set of servers near the visitors that keep copies of pages and files. Here it is beside two other ways.

| Option | Verdict |
|---|---|
| Add copies of the database to share the reads | Works at a cost: they must be running before the spike, and nobody knows which campaign will spike, or when |
| Keep the page in our web servers' memory | Works at a cost: it spares the database, but every view still reaches our servers and our network |
| Hold each page and its photos at a CDN | Our pick |

Each CDN server keeps its copy of the Winter Meals page for {{cache_seconds}}, and the photos for a day, since they never change.

While its copy is fresh, a CDN server answers every visitor near it alone. Once the copy is older than five seconds, the next request goes on to our web server. That's a miss: the CDN didn't have a fresh copy, so it asks us and keeps what comes back. {{fig:five-seconds}} shows one CDN server over ten seconds.

{{figure: five-seconds}}

Hundreds of visitors may arrive while that one request is out. We set the CDN to hold them until the page comes back, instead of sending each one on.

So each CDN server asks us at most once every five seconds. With {{cdn_servers}}, at most {{origin_reads}} reach us, however many people open the page.

When Riverside edits the page, we tell the CDN to drop its copy at once.

The price is freshness. The total on the page can be up to five seconds old. Maya's own gift shows at once on her thank-you page, which the CDN never keeps.

## Step 3: Take Maya's gift {#take-gift}

Maya taps Give 25 dollars. Her card must be charged, the gift recorded, the total raised, and a receipt sent.

> Think first: Maya types her card number. Should it reach our servers?

No. Any server that sees card numbers falls under strict card-security rules, with yearly audits. So we hand the card to a **payment processor**: a company that charges cards for us.

The processor puts its own card box on our Give page, as {{fig:give-form}} shows. Maya's card number goes straight to the processor. It hands our page a token in return: a stand-in for the card that only the processor can use.

{{figure: give-form}}

The page sends the token and the amount to our gift servers. We run several, behind a load balancer: a server that spreads incoming requests over the others. They all share one database.

Here's the first way to take a gift.

1. The page sends the token and 25 dollars to a gift server.
2. The gift server writes a gift row, marked pending.
3. It asks the processor to charge the token.
4. The processor replies paid, and the server marks the gift paid.
5. It reads the campaign's total, adds 25 dollars, and writes it back.
6. It emails Maya a receipt.

{{figure: first-gift}}

Maya waits a second or two for the processor, and we never hold her card number.

But this flow trusts three things. Every reply comes back, every tap is sent once, and every server finishes what it starts. The next steps break each one, starting with the tunnel.

## Step 4: Charge Maya once, however often she taps {#charge-once}

Here's the problem from the start. Maya's first tap reached a gift server, which charged her. Its reply was lost in the tunnel. The load balancer sent her second tap to another gift server, which charged her again.

{{figure: double-tap@two-charges}}

That's 50 dollars for one gift.

> Think first: Two requests for Maya's one gift reach two of our servers. How does the second one know it's a repeat?

| Option | Verdict |
|---|---|
| Grey out the button after the first tap | Breaks: a reload or the phone's own retry still sends twice |
| Refuse a second 25 dollars from Maya within a minute | Breaks: she may mean two gifts, and two checks at the same moment both pass |
| One key per gift, unique in our table and sent to the processor | Our pick |

Give every gift an **idempotency key**: a random id for one gift, so a repeat can be told from a new one. Idempotent means doing it twice has the same effect as doing it once.

The page makes the key when the Give form opens, from a secure random source that nobody can guess. It keeps the key, with the card's token, until the gift is paid or failed. Every send carries that same pair, even after a reload, since the processor refuses a key sent again with another token. A failed gift, or a new amount, gets a new key.

The gifts table holds a unique index on the key: a rule the database keeps, that no two rows share a value. So the second insert fails.

```sql
CREATE UNIQUE INDEX gifts_key ON gifts (key);

INSERT INTO gifts (key, campaign, cents, status)
VALUES ('7f3c-a91e', 'winter-meals', 2500, 'pending');
-- the same key again: the insert fails
```

When the insert fails, the server reads the gift that holds the key. Paid or failed, it answers with that. Pending means the first request may still be waiting, or may have died. So the server sends the charge again, under the same key.

{{figure: double-tap@same-gift}}

That's safe, because we pass the key to the processor too, and it charges a key at most once. A repeat gets the first charge's answer, or "in progress" while that charge is still running. Then Maya's page says we're confirming her gift. {{fig:second-tap}} shows the table's side.

{{figure: second-tap}}

The processor keeps keys for a day in our example. After that, the same key could charge again. So a server never resends a gift pending for over an hour: it answers "we're confirming", and step 5 settles the gift.

A second tab makes a second key and a second gift, on purpose: someone may give twice.

Maya is now charged once. But say our gift server crashes after the processor charges her, before it writes paid.

## Step 5: Finish a gift whose reply was lost {#lost-reply}

The processor charges Maya and replies. Our gift server crashes before it writes paid. Maya's bank shows 25 dollars gone. We show a pending gift, no receipt, and a total without it.

> Think first: The processor charged Maya, and our server died before writing paid. How do we find out?

Waiting for Maya to retry won't do, and failing the gift after a timeout is worse: she was charged.

The processor's record is the truth, and two paths bring it to us.

The first is a **webhook**: an address on our side that the processor calls when a charge ends, paid or declined. It calls again until we answer OK, for a few days, then gives up. Each call carries a signature, made with a secret only we and the processor share, so nobody else can mark gifts paid.

The second is a sweeper, a small job that runs every minute. Before each send of a charge, the gift server stamps the gift's sent_at time, by the database's clock. It stamps only a pending gift, and sends only if the stamp took.

The sweeper lists gifts still pending five minutes after their last send. That's far longer than any charge takes, so none is still on its way. It asks the processor about each one by its key, and gets one of three answers.

1. Paid: mark the gift paid.
2. Declined: mark it failed.
3. Never seen, because our server died before sending it: mark it failed, and email Maya that nothing was charged.

The sweeper marks a gift failed only if its sent_at hasn't moved since it looked, so a resend in that moment wins.

Every path marks a gift paid with one conditional update: an update that changes the row only if its condition still holds.

```sql
UPDATE gifts
SET status = 'paid', charge_id = 'ch-4410'
WHERE key = '7f3c-a91e' AND status IN ('pending', 'failed');
-- one row changed: we made it paid; none: it already was
```

Whichever arrives first changes the row, and the others change nothing. {{fig:gift-life}} shows the states.

{{figure: gift-life}}

A failed gift can still become paid. If a charge we gave up on went through after all, the money moved, so the gift counts. If Maya has given again by then, we refund one of the two.

Here's Maya's gift. Her page waits up to ten seconds for an answer. When none comes, it shows "We're confirming your gift. We'll email your receipt." The webhook reaches us at 21:40:12, and marks her gift paid.

{{figure: lost-reply}}

At 21:45, the sweeper's list of old pending gifts doesn't hold hers.

The cost is a gift that can sit pending for minutes. After an hour pending, the sweeper stops asking, and a person looks.

Now the receipt. Say the gift server emails Maya right after the update. A crash between the two loses the email.

## Step 6: Send every receipt, even after a crash {#receipt}

The gift server marks Maya's gift paid, then crashes before it emails her. Sending first is no better. A crash before the update leaves a receipt for a gift we show as pending.

> Think first: Marking the gift paid and emailing Maya are two separate things. How do we make sure both happen?

The middle option uses a queue: a list of messages that workers take from in order.

| Option | Verdict |
|---|---|
| Email right after the update | Breaks: a crash between them loses the receipt |
| Put a message on a queue after the update | Breaks: the same gap, since the update and the queue are two writes |
| Write the receipt row in the same transaction | Our pick |

{{figure: receipt-crash@gap}}

So keep the email's to-do in the same database, in the same transaction: a group of writes the database makes all at once, or not at all.

```sql
BEGIN;
UPDATE gifts SET status = 'paid', charge_id = 'ch-4410'
WHERE key = '7f3c-a91e' AND status IN ('pending', 'failed');
-- the server goes on only if that changed one row
INSERT INTO receipts (gift_key, sent) VALUES ('7f3c-a91e', false);
COMMIT;
```

This is a **transactional outbox**: a table of messages to send, written in the same transaction as the change they report. The database tells the server how many rows its update changed. If none did, the gift was already paid and its receipt already written, so the server skips the insert.

A receipt worker checks the receipts table every second. It emails each unsent receipt, then marks it sent.

{{figure: receipt-crash@together}}

If the worker crashes after emailing and before marking, it emails again. So the receipt's number is the gift's id, and a second copy is the same receipt.

At the peak, {{peak_gifts}} is more than one worker can email one at a time. So we run several. Each claims a batch of unsent rows with FOR UPDATE SKIP LOCKED, which takes rows no other worker holds. It marks the batch sent in one write.

The wait is a few seconds, well inside our minute. A crash can send Maya the same receipt twice, but never none.

Everything a paid gift sets off now starts in this one transaction. One of those things is still the first way from step 3: read the total, add, write.

## Step 7: Add gifts that land together {#total-race}

At 21:40:07, Winter Meals' total is 12,400 dollars.

Ben, another supporter, gives 50 dollars in the same second as Maya.

Their gifts are marked paid on two gift servers at the same moment.

{{figure: same-moment@two-reads}}

Both servers read 12,400.

One writes 12,425, and the other 12,450.

The total should be 12,475.

> Think first: Maya's 25 and Ben's 50 are added on two servers at once. Why does one of them vanish from the total?

Each server read the total before the other wrote. So the second write wipes out the first. That's a **lost update**: two writers read the same old value, and the last write wins.

The first option uses a lock: a hold that makes other writers wait their turn.

| Option | Verdict |
|---|---|
| A lock inside our gift server | Breaks: gifts land on many servers, and each server's lock guards only its own |
| Add up the campaign's paid gifts on every read | Works at a cost: right, but each read sums every gift the campaign ever had |
| One add statement in the paid transaction | Our pick |

Let the database do the adding. The paid transaction runs one statement, only when its paid update changed a row.

```sql
UPDATE campaigns SET raised = raised + 2500
WHERE id = 'winter-meals';
```

The database applies it to the row as it stands now. While Maya's add runs, the database holds a lock on the row. The lock lasts until her transaction commits, meaning its writes are saved for good. Then Ben's add runs, on 12,425.

{{figure: same-moment@one-statement}}

Nobody reads before writing, so nobody adds to an old value.

The catch: every gift to Winter Meals waits its turn on one row. At a few gifts a second, nobody notices.

## Step 8: Take hundreds of gifts a second on one campaign {#hot-total}

At the peak, Winter Meals gets {{peak_gifts}}. That's {{give_share}} of its page views ending in a gift.

Each one waits on that row.

> Think first: Hundreds of gifts a second each wait for one row. What could we change?

A gift holds the row from its add until its commit is on disk, about {{row_hold_ms}}. So one row takes about {{row_updates}}. More processors won't raise that; only a faster commit would. {{fig:gift-rate}} draws the two.

{{figure: gift-rate@rates}}

Gifts would queue on the row. Requests would time out, and Maya would see an error.

| Option | Verdict |
|---|---|
| A bigger database | Breaks: each gift holds the row through its commit's write to disk, and a bigger machine doesn't shorten that |
| Count in a fast store that keeps its data in memory, such as Redis | Works at a cost: it sits outside the paid transaction, and if it dies, its copy runs a moment behind, so the last adds are lost for good |
| A job that adds each second's new paid gifts to the total | Works at a cost: right, but the total lags, the job needs watching, and a gift that commits late must not be skipped |
| Split the total over a few rows in the same database | Our pick |

Split the total over a few rows. That's a **sharded counter**: one count kept in several rows, so writers don't queue on one.

We run each row at half of what it takes, {{row_budget}}, to leave room for bursts.

So {{peak_gifts}} need {{total_rows}}: the peak divided by one row's share, rounded up.

Each paid transaction picks one row at random, and adds to it.

```sql
CREATE TABLE totals (
  campaign  text,
  slot      int,                        -- one per total row
  raised    bigint NOT NULL DEFAULT 0,  -- in cents
  PRIMARY KEY (campaign, slot)
);

-- in the paid transaction, with a slot picked at random
UPDATE totals SET raised = raised + 2500
WHERE campaign = 'winter-meals' AND slot = 3;

-- the page's total
SELECT SUM(raised) FROM totals WHERE campaign = 'winter-meals';
```

{{figure: busy-total}}

At the peak, each row gets about {{per_row_gifts}}. A read sums a few rows, and only when the CDN asks, at most {{origin_reads}}. The total rows replace the raised column, so we drop it from campaigns.

{{figure: gift-rate@split}}

Every campaign gets its rows when it's made, since nobody knows which one will spike. A quiet campaign keeps rows it never needs, at almost no cost.

Maya's one-time gift is done. Tom's comes again every month.

## Step 9: Charge Tom every month {#monthly}

Tom has given 10 dollars on the 15th of every month since November, with no tap from him.

> Think first: The billing job crashes halfway and runs again. How does Tom avoid paying twice for December?

When Tom signs up, the processor saves his card and gives us a token we can charge again. A subscriptions row holds that token, the amount, and the next charge date. Charging a saved card on a schedule like this is **recurring billing**.

Every hour, a billing job takes the subscriptions due up to now, and makes a gift for each. The gift's key is the subscription and the month: tom-2026-12. Keys are kept forever, so the year is part of it.

{{figure: tom-months@months}}

The job may crash, or run twice at once. If the gift's insert fails, the job reads the gift that holds the key.

- Paid: Tom was charged, so it only moves his next date.
- Pending: the last run died around the charge, so it sends the charge again.
- Failed: the card was declined, and the retries below take over.

The key we send the processor is the gift key plus an attempt number. The gift row keeps its attempt, and the sweeper and the webhook use the same pair. The number goes up only after a clear decline, a definite no from Tom's bank. So a rerun sends the same attempt, and the processor charges it at most once.

One change to step 5's sweeper: a monthly gift the processor never saw stays pending, for the job's next run to send. Only a one-time gift is marked failed, because Maya must try again herself.

Here's December. On the 15th, the job makes Tom's gift and charges it as attempt one. Then it crashes before moving his next date.

{{figure: tom-months@rerun}}

On the next run, the insert fails on the key. The job reads the gift: paid. So it moves the date to 15 January, and Tom is charged once. Had it crashed before charging, the gift would still read pending, and the job would send attempt one.

A clear decline marks the gift failed and sets Tom's next date three days on. When that date comes, one update sets the gift back to pending and raises its attempt, and the job charges again. A last try comes seven days after the 15th. Then the subscription pauses, and Tom gets an email.

From the charge on, Tom's gift follows Maya's path: the paid transaction, the receipt, the total.

The cost is a charge up to an hour late. A missed run delays it an hour, not a month.

Gifts now arrive all month, once each. Some come back as refunds.

## Step 10: Keep each month's books fixed {#month-books}

Ben's 50 dollars came in December. On 3 January, Riverside was paid for December, with a report.

On 4 January, Ben asks for his money back.

> Think first: Ben's December gift is refunded in January, after December's payout. What do we change?

If we turn Ben's gift into refunded, December's report no longer matches what Riverside was paid. Nobody could see why. And leaving the refund out would keep 50 dollars in the total that Riverside no longer has.

So keep the money in a **ledger**: a list of money entries that is only ever added to, never changed.

```sql
CREATE TABLE ledger (
  id            bigserial PRIMARY KEY,
  charity       text   NOT NULL,
  campaign      text   NOT NULL,
  kind          text   NOT NULL,        -- gift, fee, refund, chargeback
  cents         bigint NOT NULL,        -- plus or minus
  processor_id  text   NOT NULL,        -- the processor's id for this move
  at            timestamptz NOT NULL,   -- when it moved, by the processor's clock
  book_month    date   NOT NULL,        -- the month whose report holds it
  UNIQUE (processor_id, kind)
);
```

A bigserial is a number the database counts up for each row, and a timestamptz is a date and time.

Maya's paid transaction now adds two entries: plus 25 dollars, and minus the fee the processor's reply names. Ben's and Tom's do the same.

{{figure: riverside-rows@december}}

Ben's refund arrives by webhook. It becomes a new entry of minus 50 dollars, dated 4 January. In the same transaction, one of the campaign's total rows, picked at random, goes down by the same amount.

A chargeback does the same. Fees don't move the total, which shows what supporters gave.

{{figure: riverside-rows@january}}

Each money movement has its own id at the processor. A gift and its fee share the charge's id, and each refund or chargeback has its own. So if the refund's webhook comes twice, the second insert fails. A second partial refund has a new id, and gets its own entry.

Each entry is booked to the month the money moved in. December starts at midnight on 1 December, and ends just before midnight on 1 January. The report sums by booked month.

```sql
SELECT kind, SUM(cents) FROM ledger
WHERE charity = 'riverside' AND book_month = '2026-12-01'
GROUP BY kind;
```

So Ben's refund counts in January. December's report never changes, as {{fig:ben-refund}} shows.

{{figure: ben-refund}}

Nothing is ever edited, so a mistake is fixed by a new entry that undoes it.

The ledger says what we think happened. But Riverside is paid from the money the processor actually sent us.

## Step 11: Pay Riverside what the processor paid us {#match-payout}

On 2 January, the processor's December statement arrives. It lists a 40 dollar chargeback: a card owner disputed a November gift with their bank, which took the money back. The webhook for it never reached us, so our ledger doesn't have it.

> Think first: Our ledger and the processor's statement disagree about December. Which one do we pay from?

Paying from our ledger alone pays Riverside 40 dollars too much. Paying from the statement alone misses our side's mistakes: a gift we marked paid that was never charged, or a refund we promised that hasn't run.

So check one against the other first. That's **reconciliation**: matching two records of the same money line by line, and explaining every difference.

{{figure: two-lists@lines}}

Every ledger entry and every statement line carries the processor's id. We pair each line with the entry that has the same id.

{{figure: two-lists@matched}}

A line with no entry gets one, dated when it happened. A missing gift runs the whole paid transaction, so its status, the total and the receipt follow. This chargeback happened on 20 December, so it counts in December, and lowers a total row. An entry with no line goes to a person.

{{figure: two-lists@missing}}

Once December matches, on 3 January, a payout job does four things.

1. It sums Riverside's entries booked to December.
2. It writes a payout row, unique on charity and month, marked unsent.
3. It sends the transfer, under the payout row's id.
4. It marks the row sent.

A rerun's insert fails on the unique rule, so the rerun reads the row. If it's unsent, the last run may have died before the transfer, so it sends again under the same id. The bank pays an id once, within the days it keeps ids, so Riverside is never paid twice.

The report is those same entries, grouped.

{{figure: report}}

A line found after a month is paid is booked to the month still open, so December stays as Riverside was paid.

The cost is time. The payout waits for the statement and the match, two or three days into the month. That's inside the 5th.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya's gift on a normal night, end to end.

{{figure: flow-gift}}

1. Maya opens Winter Meals. The CDN serves the page, with a total a few seconds old.
2. The Give form opens, and the page makes a gift key.
3. Maya types her card into the processor's form, which gives the page a token.
4. The page sends the key, the token and 25 dollars. A gift server writes the gift as pending, under that key.
5. It asks the processor to charge the token, passing the same key.
6. The processor replies paid. In one transaction, the gift becomes paid, two ledger entries are added, one total row grows, and a receipt row is written.
7. The receipt worker emails Maya her receipt.
8. The processor's webhook arrives. The gift is already paid, so nothing changes.

The second is the end of December, for Riverside.

{{figure: flow-month}}

1. All month, the billing job charges subscriptions as they come due, Tom's on the 15th.
2. On 2 January, the processor's December statement arrives.
3. Each line is matched to a ledger entry. Missing entries are added, and a person clears the rest.
4. On 3 January, the payout job sums Riverside's December entries, writes its payout row, sends the transfer and marks it sent.
5. Riverside gets its report, every gift, refund and fee behind that payout.

Here's what each table keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the money can go wrong: a charge sent twice, a reply lost, a total that drifts. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who charges cards, how fresh the total is, when charities get paid |
| 5 | Steps 1 and 2: the page, and the viral night |
| 15 | Steps 3 to 6: the processor, one charge per gift, a lost reply, the receipt |
| 10 | Steps 7 and 8: the total, then the busy total |
| 10 | Steps 9 to 11: monthly gifts, the books, the payout |

Don't open with arithmetic. Give the two viral-night sizes from the scope, and work each one out where it decides something: the page against one database, the gifts against one row.

Expect the interviewer to push on one of these with a harder follow-up. Each is answered under Go deeper.

- Bots try stolen cards on your Give form. What stops them?
- The processor slows down. What does Maya see?
- Why not take the gift now and charge it later?
- Can one database take the viral night, and what if it dies?
- How do you know the total still matches the money?

What each level, mid, senior and staff, should show:

{{levels}}

## Recap {#recap}

We followed one gift, and broke each step the way payments break. Each fix lives somewhere on the final map.

1. A page: one row, photos in storage, and a CDN for the viral night.
2. A card: the processor holds it, and we hold a token.
3. A tap sent twice: one key per gift, unique in our table and at the processor.
4. A lost reply: a webhook and a sweeper, with one conditional update.
5. A lost receipt: a receipt row in the paid transaction.
6. A lost add: the database adds, over a few rows when it's busy.
7. Tom's month: a key per subscription and month, finished on a rerun.
8. The month's money: a ledger only added to, matched to the processor's statement before each payout.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Bots testing stolen cards {#card-testing}

A Give form takes any card for any amount, so it draws **card testing**: bots trying stolen card numbers with tiny gifts, to learn which still work. {{fig:small-gifts}} shows the sign, a burst of one-dollar gifts from many cards, mostly declined.

{{figure: small-gifts}}

We limit gifts per card, per network address and per campaign. The processor gives each card a fingerprint, so we can count a card without its number. When declines jump, the form asks for a challenge that people pass and bots don't.

### When the processor slows down or goes quiet {#processor-down}

A charge waits at most ten seconds for the processor, so waiting requests can never fill up the gift servers.

A **circuit breaker** watches those waits. It opens when, over thirty seconds, half the charges end in an error or a timeout. Declines don't count, or a card-testing burst would shut out real supporters.

While it's open, no charges go out. Maya sees "We can't take gifts right now. Nothing was charged. Please try again in a minute."

After thirty seconds, one test charge goes through. If it's answered in time, the breaker closes.

{{figure: processor-quiet}}

Gifts left pending go to the sweeper, as in step 5. We never accept a gift we can't charge, or we'd owe a receipt for money we don't have.

The processor also caps our charges at {{processor_limit}}, against {{peak_gifts}} at our peak.

### Why not queue the gift and charge it later? {#charge-later}

A queue would smooth the viral night: thanks at once, and workers charge at their own pace. But Maya would leave before we know her card works, and a decline would become an email she may ignore. Her bank may also need her to confirm in its app. One database and the processor take our peak, so we charge while she waits.

### Does one database take the viral night? {#one-database}

Each gift makes {{commits_per_gift}}: the pending insert, and the paid one.

That's {{peak_commits}} at the peak, against {{db_commits}}.

It fits, since the receipt workers mark sent a batch at a time.

If gifts ever outgrew it, we'd split by gift key. Each database would hold its own gifts, entries and receipts, and its own total rows for every campaign. A gift's transaction stays on one database, and the total sums across all of them. Splitting by campaign wouldn't help: the viral night is one campaign.

What if the database dies? We keep a standby copy. If it ran a moment behind, switching to it would lose the last paid gifts. We may have answered their webhooks already, so the processor won't call again.

So a commit waits until the standby has it, and we switch only to that standby. Commits get slower and hold the total row longer. The {{row_hold_ms}} we planned with must include that wait, or the total needs more rows.

### Double-entry books {#two-sides}

**Double-entry bookkeeping** writes every movement of money as entries on two or more accounts, which sum to zero. Maya's 25 dollars leave her card. The processor's fee goes to the fees account, and the rest to Riverside's balance.

{{figure: two-sides}}

A lost or doubled entry then shows up as a sum that isn't zero.

The same idea checks the total. Each night, a job sums each campaign's gift, refund and chargeback entries, and compares them with its total rows. If they differ, it raises an alert and adds the difference to one total row. It never overwrites the rows, since gifts keep adding to them as it runs.

### Chargebacks after the payout {#chargebacks}

A card owner can dispute a gift for weeks. A chargeback that lands after its month is paid is booked to the month still open.

Each charity has a row per month that says open or paid. An entry's insert reads that row under a lock, and the payout job takes the same lock to mark the month paid. So no entry slips in between the sum and the close.

A charity can then end a month owing money. Nothing is paid that month, and the debt carries to the next payout.

### Money in whole cents {#money-in-cents}

Amounts are whole numbers of cents, because the decimals most code uses drift by a cent in long sums. We never work out the processor's fee: its reply names it in cents. A second currency would add a currency to every entry, total row and payout.

### Expired cards and monthly gifts {#card-updates}

When a card expires, the processor gets the new number from the bank, and Tom's token keeps working. A supporter who first gave on the 31st is charged on the last day of a shorter month.

Tom may stop just as the billing job reads his subscription. So the job's insert checks, in the same transaction, that the subscription is still active.
