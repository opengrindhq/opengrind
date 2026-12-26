## The question {#question}

Design a buy now, pay later service. A shopper is approved at checkout within seconds, and pays in four parts over six weeks. The shop gets its money up front. We take the risk that the shopper stops paying, and no payment may ever be taken twice.

{{figure: question}}

We'll follow one purchase. Ines buys a coat for 80.00 and boots for 40.00 from Juniper, a clothes shop. The price is 120.00, so she pays 30.00 today, then 30.00 every two weeks.

Here's one problem to keep in mind. On day 28 we send Ines's third charge, 30.00, to the card processor, the company that charges cards for us. At that moment Juniper tells us the boots came back, 40.00, as {{fig:collision}} shows.

That payment should now be smaller, but the charge has already left. What should Ines end up paying, and what do our records say? Step 11 answers it.

{{figure: collision@meet}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| When are the four payments? | The first at checkout, then one every two weeks. The last is six weeks after the purchase. |
| Who pays for the service? | The shop, a fee of {{fee_pct}} of the price. Shoppers pay no interest and no fees. |
| When does the shop get its money? | The next morning: the full price less the fee. If the shopper stops paying later, that's our loss. |
| How fast must we answer at checkout? | Within {{approve_budget_s}}, even when an outside check is slow. |
| What does a return do to a plan? | It lowers what the shopper still owes. Anything beyond that goes back to her card. The shop gives back its share, and we give back ours of the fee. |
| How busy does it get? | {{purchases_day}} on a normal day, and {{sale_purchases}} on a big sale day. |
| Do we move the money ourselves? | No. A card processor charges cards, and a bank sends our transfers. |

So we say yes or no at checkout, collect four payments on their days, and pay the shop the next morning. We also follow up missed payments, and take full and part returns at any time.

Two promises sit above the rest. No payment is taken twice, whatever crashes or repeats. And every amount in our books can be explained by the events behind it.

We're not building longer loans with interest, or deciding where the money we lend comes from. The card processor and the shop's own site belong to others.

## The numbers that matter {#numbers}

Only one sum decides anything before we start: does it all fit in one database?

A purchase needs {{txn_per_purchase}}, small groups of writes that are saved together or not at all. Later payments need fewer. In the busiest hour of a sale, on a day when an earlier sale's payments are due, that's {{busy_txn}}.

One database takes about {{db_txn}}, with a standby: a second machine that holds a full copy and takes over if the first fails. So it fits, with room. The plans, the limits and the books can live in one place and change together, which makes the rest much simpler.

{{all-numbers}}

## Step 1: Split the price into four payments {#four-payments}

Ines wants the coat and boots today for 30.00, and will pay the other 90.00 over six weeks. Juniper wants its money tomorrow.

> Think first: Ines pays 30.00 today and Juniper gets 114.00 tomorrow. What do we need to store to collect the rest?

Start with one service and one database. When Ines taps Agree, the plan service asks the card processor to charge her card 30.00. Then it saves a plan, and four rows under it, one for each **instalment**: one of the parts a price is paid in. We'll call each one a payment.

{{figure: first-rows}}

Each row in {{fig:first-rows}} has its own amount and its own day due. That matters later, when one payment is missed or shrinks. One row with "one of four paid" would have nowhere to write that.

Once a day, a job does two things. It charges the payments due that day. And it asks the bank to send each shop its money for the day before: the price less our fee, so 114.00 for Juniper.

> Know first: we never hold a card number. The processor keeps it, and gives us a token, a stand-in that only it can charge. Amounts are whole cents, and cents that don't split evenly go on the first payment.

Now follow our own money. By the next morning, 114.00 has gone to Juniper and 30.00 has come in. So 84.00 of ours is out, as {{fig:money-out}} shows.

{{figure: money-out@ines}}

After payment 2 it's 54.00, and after payment 3 it's 24.00. Only payment 4 puts us 6.00 up. So this is a loan, even if nobody at checkout calls it one.

That's the cost: our money is out from the first morning, and we're not ahead until the last payment. And so far we say yes to everyone.

## Step 2: Decide who to approve {#score}

Not everyone pays. Owen buys headphones for 120.00, pays 30.00, and never pays again. The shop keeps its 114.00, so we lose 84.00.

{{figure: money-out@owen}}

A good plan earns 6.00. So it takes {{plans_per_loss}} to pay for one Owen. When a shopper stops paying for good, that's a **default**.

> Think first: Good plans earn 6.00, and a shopper who stops after the first payment costs us 84.00. Whom do we approve?

| Option | Verdict |
|---|---|
| Refuse anyone with any risk | Breaks: everyone has some, so nobody is approved |
| Fixed rules, such as no purchase above 200.00 | Works at a cost: simple, but a shopper with ten paid plans is treated like a stranger |
| Estimate the chance of a default, and compare it with what the plan earns | Our pick |

A score service makes the estimate. It looks at past plans, the price, and how new the account and the card are. For a new shopper it also asks a **credit bureau**, a company that keeps records of how people repay. It answers with a chance, learned from how old plans ended.

How high a chance is too high? The money decides. Take fifteen plans, where one stops after payment 1.

{{figure: fifteen-plans}}

Fourteen earn 84.00 between them, and the one loses it all, as {{fig:fifteen-plans}} shows. So we break even at one bad plan in fifteen, or {{break_even_pct}}. That's our line: we say yes only below it.

The price cancels out. With this fee, and a quarter of the price paid at checkout, the line is the same for any purchase.

That line assumes a shopper who stops does so right after payment 1, and never pays more. Someone who stops later costs only 54.00 or 24.00, which raises the line. The processor's charges come out of our 6.00, which lowers it. So it's a first guess, and we move it as old plans show what we really lose.

We save the score, what went into it, and the reason with every answer, so a refusal can be explained.

A score is still a chance, not a promise. Owen scored 3 in 100 and was approved. The line also refuses some people who would have paid.

## Step 3: Answer while the shopper waits {#in-seconds}

Ines is new, so her score needs the bureau. About one call in a hundred to it takes {{bureau_slow_s}}, and we promised an answer within {{approve_budget_s}}. {{fig:approval-clock}} shows the gap.

{{figure: approval-clock@waiting}}

> Think first: The credit bureau hasn't answered, and Ines is watching a spinner. What do we tell her?

| Option | Verdict |
|---|---|
| Wait for the bureau | Breaks: the promise is gone, and so is the shopper |
| Approve now, and check later | Breaks: the goods and the 114.00 are gone before we learn the answer |
| Score known shoppers each night, ahead of time | Works at a cost: fast, but a day old, and no help for a new shopper |
| Set a time limit, and answer carefully without the bureau | Our pick |

Every outside call gets its own time limit, and a **fallback**: an answer we decided on beforehand, for when the call doesn't come back in time. The bureau gets {{bureau_cap_s}}. If it stays silent, the answer depends on what we know already.

{{figure: silent-bureau}}

A shopper who has paid off plans with us is scored on those, with a lower limit on the price. A new shopper gets a polite no, and pays the shop by card instead. We know nothing about them, and one mistake costs what many good plans earn.

The card processor gets {{card_cap_s}}. It's called last, so nobody we refuse is ever charged. If it's silent, the shopper also gets a no, and pays the shop by card.

But for now we charge payment 1 at checkout, so that silent charge may have gone through. The daily job looks it up by our own id, and gives the money back. Step 5 removes this problem, by not charging at checkout at all.

Our own work takes {{own_work_s}}. The slowest answer is the limits added up: {{approve_worst_s}}.

{{figure: approval-clock@limits}}

The cost is lost sales. While the bureau is down, new shoppers who would have paid are refused. If our own score service is down, everyone is. An alert goes off when the share refused this way jumps.

## Step 4: Stop two checkouts passing one limit {#one-limit}

Each yes is right for one purchase, but nobody has asked how many a shopper may have at once. We let Owen owe at most 150.00. He opens two shops in two tabs, and taps Agree in both.

{{figure: two-tabs@both-read}}

Each checkout reads that he owes nothing, and each approves 120.00. He now owes 240.00.

> Think first: Owen taps Agree in two shops in the same second. How do we keep him within 150.00?

Reading, checking and then saving leaves a gap, and both checkouts pass through it. So the check and the change must be one step. Each shopper gets one row, with a limit set from the score, and how much of it is used.

```sql
-- Owen's first tab, in cents
UPDATE shoppers SET used = used + 12000
WHERE id = 'owen' AND used + 12000 <= credit_limit;
-- one row changed: approved. No row changed: not enough left
```

This is a **conditional update**: a change the database makes only if a condition still holds. The database runs changes to one row one after the other. The first tab takes 120.00. The second finds only 30.00 left, changes nothing, and is refused.

{{figure: two-tabs@one-wins}}

Used always means what Owen owes, plus any purchase still at checkout. Whatever comes off what he owes also comes off used. So each payment he makes gives 30.00 back.

A double tap in one shop is one purchase, and mustn't take the limit twice. Juniper's server gives each checkout an id, and we keep one row per id. It's saved in the same transaction as the limit change, so we have both or neither. A second tap finds the row already there, and gets the first tap's answer.

It costs a few milliseconds: one shopper's purchases wait for each other. And the limit is now taken before we ask for the card, and before the shop has an order. What if the purchase never happens?

## Step 5: Take no money until the shop confirms {#confirm}

Ines taps Agree on a train. We charge her 30.00, and the train enters a tunnel before the next page loads, as {{fig:tunnel}} shows. Juniper has no order. Ines has paid for nothing, and tomorrow we'd pay Juniper for it.

{{figure: tunnel@charged}}

> Think first: Ines agreed, but her browser never got back to Juniper. When should we take her money?

We could charge at once, and refund if the shop never confirms. But then every abandoned checkout charges a card and refunds it, and the shopper waits days for the money. Trusting her browser to carry the yes is worse. The tunnel cut off exactly that, and anyone can forge what a browser sends.

So we split the yes in two.

1. When Ines agrees, we only hold: 120.00 of her limit, and 30.00 on her card. An **authorization hold** means the bank sets the money aside without moving it.
2. We tell Juniper's server directly, and try again until it answers. Ines sees "approved, waiting for Juniper".
3. Juniper's server confirms, with the checkout's id. We save the plan and its payments.
4. Only then do we take the held 30.00. If we crash before that, payment 1 is still due today, so the daily job takes it.

{{figure: tunnel@held}}

If the card says no, or doesn't answer in time, she gets a no. The same transaction closes the checkout and gives the 120.00 back to her limit.

If no confirm comes within {{hold_min}}, both holds are let go. A sweeper does that: a small job that looks for old checkouts every minute.

It also closes any checkout that a crash left half checked, and gives its limit back. If we never heard about a card hold, the sweeper looks it up by our own id and lets it go. A hold takes no money, so nobody has paid.

{{figure: checkout-life}}

A confirm can arrive just as the sweeper acts. Each changes the checkout's state with a conditional update, so only one wins. A confirm that comes second is refused, and Ines starts again. A confirm sent twice finds the plan, and gets the same answer.

Juniper's server now has one more call to make, the confirm. A dropped hold can sit on her card for a day or more.

Now and then a held 30.00 can't be taken. The shop has its yes by then, so the plan goes on with payment 1 missed. Not even the first 30.00 has come in, so all 114.00 is at risk.

The plan is live now. But nothing yet says who owes whom.

## Step 6: Record who owes whom {#ledger}

By morning, Juniper must get 114.00. Ines still owes 90.00, we've earned 6.00, and our cash is down. The plan's row says "live". It can't say any of that, or why a payout was the amount it was.

> Think first: Three parties, one purchase. What do we write down so that every balance can be explained?

| Option | Verdict |
|---|---|
| A balance column for each shop and shopper | Breaks: each change overwrites the last, so nobody can say how a number came to be |
| Work it out from the plans each time | Works at a cost: fine until a plan changes later, and then yesterday's payout can't be worked out again |
| Entries that add up to zero, never edited | Our pick |

This is a **double-entry ledger**: a record where every money event is a set of entries that add up to zero. We only ever add to it. A plus is money we have, or are owed. A minus is money we owe someone, or our fee.

{{figure: entries@sold}}

Confirming Ines's plan writes three entries: +120.00 that she owes us, -114.00 that we owe Juniper, and -6.00, our fee. They add up to zero. When payment 1 comes in, 30.00 moves from what she owes to our cash.

A balance is the sum of its entries. So the morning's payout is what we owe the shop, added up. For Juniper that's 114.00, and the payout writes two more entries.

{{figure: entries@paid-out}}

Now read the cash column in {{fig:entries}}. It says -84.00. That's our money out from step 1, and now the books can explain it.

The entries are saved in the same transaction as the change that caused them. So a live plan never exists without its entries. Each night a check compares, for every plan, what the ledger says is owed with the payments still to collect.

The cost is several rows for every event, kept for years. And adding up to zero only proves that our books agree with themselves. Go deeper compares them with the processor's.

Juniper is paid. Now two weeks pass, and we have to go and get our money.

## Step 7: Collect everything that's due in a day {#due-day}

The daily job charges one card at a time, about a second each. A normal day already has {{normal_due}} due, and the job would need {{normal_loop_days}} for them.

A sale day is worse, because it comes back. Everything bought on it has a payment due two, four and six weeks later, as {{fig:sale-echo}} shows. Each of those days has {{echo_due}} due, which is {{loop_days}} of charging.

{{figure: sale-echo}}

> Think first: After a big sale, {{echo_due}} fall due on one day. How do we collect them all?

| Option | Verdict |
|---|---|
| One job that charges one at a time | Breaks: it's still running when the next payments fall due |
| Move some shoppers' due days | Works at a cost: a flatter day, but they agreed to a date and planned for it |
| Many workers, at a steady rate | Our pick |

So we split finding from charging. A scheduler reads the payments due today, and puts each one on a **message queue**: a waiting line that holds each piece of work until a worker finishes it. Many workers take from the queue, and each charges cards.

The daily job is gone, and payouts get a small job of their own. The scheduler looks every minute, so it also finds payment 1 soon after the confirm, even if we crashed in between. Those go ahead of the rest, because they are only held.

Spread over {{collect_hours}}, that's {{collect_rate}}. We see the busy days coming two weeks ahead, so we add workers in time. The rate we agree with the processor also covers each new purchase's payment 1, and leaves room to catch up after a bad hour. The workers never go above it.

What if the processor is down that day, or says "too fast"? No bank has said no, so nobody is marked late. We ask again later. Only a bank's no counts as missed.

But when the processor doesn't answer, it may still have taken the money. So asking again must be safe, and it isn't yet.

There are two costs. A payment may be taken hours after midnight, so we promise a day, not a time. And a queue can hand the same payment out twice, when a worker is slow or dies. Two workers can now hold Ines's payment 2.

## Step 8: Take each payment once {#charge-once}

On day 14, a worker charges Ines for payment 2. The processor takes the 30.00, but its answer is lost. The queue hands payment 2 to a second worker, which charges her again. She has paid 60.00 for one payment.

{{figure: lost-answer@twice}}

> Think first: The charge timed out, and we don't know if Ines paid. What do we do next?

Calling it failed and charging again is what just went wrong. Only marking the payment as taken by one worker isn't enough either. It stops the second charge, but nobody ever learns about the first.

So we name each try before we make it. The worker first moves the payment from due to charging, with a conditional update, and saves a name for this try in the same update.

```sql
-- before the call: take the payment, and save this try's key
UPDATE payments
SET state = 'charging', charge_key = 'ines-p2-try1', charging_since = now()
WHERE plan = 'ines-coat' AND number = 2 AND state = 'due';
```

Then it sends the charge with that name. This is an **idempotency key**: when the processor sees a key again, it sends back its first answer and takes nothing. So after a lost answer, anyone may ask again with the same key.

{{figure: lost-answer@same-key}}

The scheduler does the asking. Every minute it looks for payments left at charging for over {{stuck_min}}, and puts them back on the queue. The worker that gets one sends the same charge, with the saved key and amount.

A timeout, an error and "too fast" are all treated this way. Only a clear yes or no ends the try, because anything else may hide a charge that went through.

{{figure: payment-life@charge-once}}

Now both workers may hear "yes", when the first was only slow. So saving the answer has a condition too.

```sql
-- after a yes: only while this try is still open
UPDATE payments SET state = 'paid'
WHERE plan = 'ines-coat' AND number = 2
  AND state = 'charging' AND charge_key = 'ines-p2-try1';
-- no row changed: someone saved it first, so write nothing more
```

The ledger entries and the 30.00 back on her limit are in the same transaction. The first worker to save writes all three. The late one changes no row, and writes nothing.

The processor remembers a key for {{key_keep_hours}}. After that, sending it again could charge her again, so we look the charge up by our key instead. If it's there, we save its answer. If it isn't, it never happened, and the payment goes back to due, for a new try with a new key.

Payouts carry a key the same way. The cost is waiting. A payment can sit at charging for minutes, or hours in a bad outage. Ines sees "being processed", and we don't guess.

That was a yes we didn't hear. What about a clear no?

## Step 9: Follow up a missed payment {#missed}

Day 14 comes for Owen, and the bank declines his payment 2. He owes 90.00, and 84.00 of ours is out. Payment 3 falls due in two weeks whatever he does.

> Think first: Owen's payment 2 is declined. What do we do today, and what do we do in a month?

| Option | Verdict |
|---|---|
| Ask for all 90.00 at once | Breaks: someone who couldn't find 30.00 won't find 90.00 |
| Try the card every day | Works at a cost: banks start refusing the tries, and an empty account is rarely full the next day |
| A few spaced tries, a frozen limit, then stop | Our pick |

Following up missed payments by set rules is called **dunning**. How late he is decides what happens, as {{fig:days-late}} shows.

{{figure: days-late}}

On the day he misses, his limit is frozen. The limit update from step 4 gets one more condition, `AND NOT frozen`, so he can't owe us more. He also gets a message with a link to pay. The limit opens again when he has paid everything that's late.

His card gets {{late_tries}} over the next two weeks. Each needs a new key, since the old one would only repeat the old no. If the bank says the card is closed, we stop trying, and ask for a new one.

We never move the day due, since we count from it how late he is. A second column holds the next day to try, and that's what the scheduler reads.

Owen may pay by the link just as a try is running. So the link makes the same move to charging, with its own key, before it takes anything. If the payment is already charging, the link takes nothing, and says "we're already charging your card". Otherwise it pays his oldest late payment.

{{figure: payment-life@missed}}

Payments 3 and 4 are still tried on their own days. When payment 2 is {{writeoff_days}} late, we write the plan off: entries move the 90.00 from "Owen owes us" to "losses". Of that, 6.00 was our own fee, which we never paid out. So we're down 84.00, the same as our money out.

Now the books say he owes nothing, but his limit must not open again. He stays frozen. If he pays it all back later, new entries take it off the losses, and the score decides whether he gets a limit.

The cost falls on honest people too. Someone whose card simply expired is frozen until they pay. And what we learn here must reach the score.

So far, payments only get later. Ines is about to make one smaller.

## Step 10: Take back part of a purchase {#refund}

It's day 20, and Ines sends the boots back, 40.00. She has paid 60.00 and owes 60.00. Juniper was paid in full weeks ago.

> Think first: Ines returns the boots, 40.00, with two payments made and two to go. Who gets what?

| Option | Verdict |
|---|---|
| Send 40.00 to her card, and keep collecting 30.00 twice | Works at a cost: the total is right, but another 40.00 of ours is out until the last payment |
| Change the price to 80.00, and split it again | Breaks: four payments of 20.00 don't match the two of 30.00 she made |
| Take it off what she still owes, last payment first | Our pick |

Payment 4 goes to nothing, and payment 3 to 20.00.

{{figure: shrink}}

Ines pays 30, 30 and 20. That's 80.00, the price of the coat. If a return is more than she still owes, the rest goes back to her card. Step 11 shows how.

In the ledger, nothing is edited. We add a **reversing entry**: new entries that undo part of the sale, which itself stays as it was.

Ines owes 40.00 less. Our fee follows the price: on 80.00 it's 4.00, so we give back 2.00 of the 6.00. Juniper gives back the other 38.00.

{{figure: entries@returned}}

We keep 4.00, {{fee_pct}} of 80.00. Juniper's 38.00 comes out of its next payout. The ledger says she owes 20.00, and so does payment 3.

{{figure: money-out@returned}}

The payments, the entries and 40.00 back on her limit are saved in one transaction. The return carries the shop's own id, under a unique rule, so one sent twice counts once. Returns can never add up to more than the plan's price.

Her next payment changes, so we tell her at once. The other cost is waiting: if Juniper sells nothing for a while, so do we, for our 38.00.

This return came on a quiet day. The one in the question didn't.

## Step 11: Take a return while a payment is being charged {#refund-mid-charge}

This is the problem from the start. The same return comes on day 28, while payment 3 is being charged for 30.00. The return wants that payment to be 20.00, but the charge has already left.

> Think first: Payment 3 is on its way to the processor for 30.00, and a return says it should be 20.00. What do we do?

Just changing payment 3 to 20.00 goes wrong. The charge out there is for 30.00, so she'd pay 10.00 too much, and our records would say 20.00. Sending 20.00 with the same key doesn't help either. That key already belongs to 30.00.

| Option | Verdict |
|---|---|
| Make the return wait for the charge's answer | Works at a cost: after a lost answer, the shop hears "try later" for hours |
| Lock the plan until the charge is answered | Works at a cost: a slow processor ties up a database connection for every charge, and a crash drops the lock with the charge still out |
| Fix the amount while charging, and settle the rest on the answer | Our pick |

First, the return and the worker must take turns. Each starts its transaction by taking a **row lock** on the plan: it holds that row, and anyone else who wants it waits. Then it reads the plan's payments and changes them. The lock lasts milliseconds, and is never held across a call to the processor.

During the call, the payment's state protects it. Once that says charging, the amount is fixed. So the return clears payment 4, which uses 30.00 of the 40.00. It saves the other 10.00 on payment 3, as an amount that waits.

{{figure: collision@taken}}

When the charge's answer comes, the same transaction settles the 10.00.

- **It went through.** Ines has paid 90.00, so we owe her card 10.00.
- **It took nothing.** The bank declined it, or a late lookup found no such charge. Payment 3 becomes 20.00 before its next try, as {{fig:collision}} now shows.

{{figure: collision@declined}}

The 10.00 must survive a crash too. So the transaction that saves the yes also saves a card refund, a row with an amount, a key and a state. The scheduler finds it and a worker sends it, just like a charge. If no answer comes, the worker sends the same key again.

The ledger takes the whole 40.00 the moment the return arrives, and her limit gets it back. She now owes 20.00: payment 3's 30.00, less the 10.00 waiting. The night check counts it the same way.

Her limit already has the waiting 10.00 back. So when payment 3 goes through, it gets 20.00 more, not 30.00. Until the refund is sent, the ledger says we owe Ines 10.00.

{{figure: same-total}}

{{fig:same-total}} puts the three cases side by side. Ines pays 80.00 in each, Juniper gives back 38.00, and we keep 4.00.

The cost is a small surprise. Ines may see 30.00 leave, and 10.00 come back a few days later. We tell her both, with the reason.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ines buys.

{{figure: flow-buy}}

Payment 1 then goes on the queue, ahead of the rest, and a worker takes the held 30.00. The next morning, the payout job adds up what Juniper is owed, and the bank sends it.

Two weeks later, payment 2 falls due.

{{figure: flow-collect}}

If the bank says no instead, the payment gets a next day to try, her limit is frozen, and a message goes out.

On day 20, the boots come back.

{{figure: flow-return}}

Here's what each table keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: who gets a yes, charging once, and a return at a bad moment. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the four dates, who pays the fee, when the shop is paid |
| 10 | Steps 1 to 3: the plan, our money out, the score, the time limits |
| 8 | Steps 4 and 5: one limit, holds and the shop's confirm |
| 12 | Steps 6 to 8: the ledger, the busy day, charging once |
| 10 | Steps 9 to 11: missed payments and returns |

Do the 84.00 against 6.00 out loud early. It explains why the score matters. The database sum takes one sentence.

Expect a push on one of these. Each is answered here or under Go deeper.

- How do you learn from people you refused?
- What if one person opens ten accounts?
- How do you know the processor agrees with your books?
- What if the shop owes you, and stops selling?
- What if the processor is down on the busiest day?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one purchase, and stopped wherever it could go wrong.

1. Four rows, each with an amount and a day. Our money is out from the first morning.
2. A bad plan costs what fourteen good ones earn, so the money sets the line.
3. A slow bureau: a time limit, and a careful answer without it.
4. Two tabs: check and take the limit in one step.
5. A lost page: hold first, and take the money when the shop confirms.
6. Who owes whom: entries that add up to zero, never edited.
7. A sale day that comes back: a queue and many workers.
8. A lost answer: the same key again, and only an open try may save.
9. A missed payment: freeze, a few tries, then take the loss.
10. A return: off the last payments first. If one is being charged, the rest waits for its answer.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Teaching the score {#score-learning}

The score learns from how plans ended, and that takes a while. A good plan ends {{plan_days}} after the purchase, and a loss may only be booked after {{loss_day}}. A missed payment 2 is the early sign, so we watch that first.

{{figure: ending-wait}}

We also never learn about people we refused, since they have no plan that could end. So we approve a small random share of them, with low limits, and accept the losses as the price of finding out.

**Calibration** checks that a score means what it says: of the plans scored 3 in 100, about 3 in 100 should really stop. We compare that for each week's purchases, and refit the score when they drift apart.

### A stolen card or a made-up shopper {#fake-shoppers}

One limit per person fails when one person opens ten accounts. So a new account proves its phone number, and starts with a low limit. We link accounts that share a device, a card or an address, and let linked accounts share one limit.

This is a separate check from the score. The score asks whether an honest shopper can pay. This one asks whether the shopper is real.

### Matching our books with the processor's {#match-books}

Our entries add up to zero even if a charge is missing from all of them. So each day we take the processor's file of what it really moved, and compare it with our cash entries, key by key. That's **reconciliation**.

{{figure: match-lines}}

A charge we still show as charging, and they show as taken, is marked paid by the usual conditional update. One we have and they don't may be in tomorrow's file, so it waits a few days. A different amount goes to a person. Every fix is a new entry, never an edit.

### Paying every shop once each morning {#morning-payouts}

A payout job that crashes halfway must not pay a shop twice when it starts again. So each shop gets one payout row a day, under a unique rule. One transaction adds up what we owe the shop, saves the row with a list of the entries it counted, and writes the payout's own two entries. Only then is the bank called.

So what we owe is already back at zero if the bank's answer is lost, and tomorrow's payout can't send it again. A sale saved a moment too late isn't in the sum. It stays in what we owe, and goes out tomorrow.

The bank gets the row's id as the transfer's key. If its answer is lost, we ask about that id. If the transfer is refused, new entries put the amount back to what we owe, and it goes out with the next one.

### When a shop owes us money {#shop-owes-us}

A small shop can have more returns than new sales. Then what we owe it goes below zero, as {{fig:shop-balance}} shows. There's no payout, and the next sales fill the hole first.

{{figure: shop-balance}}

If that lasts for weeks, we ask the shop to pay. For a new shop, we hold back a part of each payout as a reserve.

If a shop closes with goods undelivered, its shoppers stop owing us, and the loss is ours. So shops are checked before they join, and watched for a sudden rise in sales or returns.

### She disputes a payment with her bank {#dispute}

Weeks later, Ines may tell her bank she never agreed to a payment. The bank takes the 30.00 back from us. That's a **chargeback**. New entries move the 30.00 from our cash back to what she owes, and payment 2 opens again as disputed, so nobody tries her card for it.

It isn't a return, so Juniper gives nothing back. We send the bank what we have: the agreement, the confirm and the delivery. If we win, the money comes back with new entries. If we lose, a person decides whether to ask her again or take the loss.

### When the database fails, or is full {#one-store}

The standby must have every commit before we answer. A copy that lags would forget a confirmed plan, or a key we had already sent. During a switch, for half a minute or so, checkouts get a polite no, and charges wait on the queue.

The first thing to grow too big is the ledger, at about {{ledger_year_bytes}} a year. Old finished plans move to cheaper storage. If one database isn't enough, we split the rows by shopper into **shards**: several databases, each with a part of them.

{{figure: split-by-shopper}}

A shopper's limit, plans, payments and entries stay together, so every checkout, charge and return still runs in one database. Payouts are the exception, since a shop's entries are now spread out. Each shard first saves its part of the day's payout, with the entries that take it off what we owe. When every part is in, the payout job adds them into one row and calls the bank.

### Other ways {#other-ways}

**A one-time card number.** We could give the shop a card number that works once, and pay through the card network. The shop changes nothing, but we pay card fees, and returns come back through the card.

**Moving a day due.** Letting a shopper move one payment by a week, once, prevents some misses. It needs a new day saved beside the old one, so the books show both.

**Paying early.** The link already does this: it takes the next payment through the same move to charging.

**Longer plans with interest.** Interest is one more kind of entry, added each month. The rules for lending change, and so does the line from step 2, since a plan earns more and stays out longer.
