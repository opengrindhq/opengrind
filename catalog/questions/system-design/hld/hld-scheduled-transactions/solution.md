## The question {#question}

On 12 March, Rosa opens her banking app and schedules her rent. It's 900 to her landlord, Mr Okafor, on the first of each month, starting 1 April. She says yes once, then stops thinking about it. Design the part of the bank that keeps that promise.

{{figure: question}}

Here's one problem to keep in mind, drawn in {{fig:question}}. On 1 April we ask for 900 to be moved, and no answer comes back. Was the rent paid? Step 4 answers it.

The bank already has a **Pay now** button, for paying somebody at once.

What's hard here is the gap. Rosa agrees weeks before the money moves, and she isn't there when it does. She may change her mind, or run short of money. And if something of ours fails at 5:00 in the morning, nobody is watching.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can a customer schedule? | One payment on a date, or the same payment every week or month. The earliest date is tomorrow. |
| What time of day must it go? | Any time on the date, by the bank's own clock. We'd like most of them done by breakfast. |
| Do we build the part that moves money? | No. The bank has a payment service, the one behind Pay now. It checks the balance and moves the money in one step. |
| What if we ask it twice? | Give it a reference, an id we choose, and it moves money for that reference only once. A refusal moves nothing and isn't remembered. Give a request a time limit, and after that it only answers "too late". |
| Until when can a customer cancel? | Until we start paying it. After that, tell them the truth. |
| What if the account is short that day? | Try again during the day, tell the customer, and stop that evening. Never pay part of it. |
| What if the payment service is slow, or down? | Slow happens, and the payments must still go that day. If it's down all day, late is better than never or twice. |

So the system must do four things.

- Save a one-off or repeating payment, once the customer has confirmed it.
- Pay each date once.
- Let a customer change or cancel a payment until it starts.
- When the account is short, try again that day, then stop, and say so.

We're not moving the money ourselves, and we don't follow it to the other bank. We also leave out payments whose amount changes, such as "pay my whole card bill", and other currencies.

## The numbers that matter {#numbers}

Many people pay their rent on the same day. So we design for the first of the month, not for an average day.

- {{due_first}} are due on the first. One at a time would take days, so many must go at once.
- {{our_rate}} is the most we may send. The payment service also serves people tapping Pay now. So even a good first of the month takes over an hour and a half.
- {{need_rate}} is the slowest we can go. Any slower, starting at 5:00, and we'd miss midnight. It tells us how bad a morning we can sit out.

{{all-numbers}}

## Step 1: Save a payment and make it on its date {#save-and-pay}

Rosa asks on 12 March, and the first payment is on 1 April. Something has to remember it for three weeks. A timer in a server's memory won't: the server will restart many times before April.

> Think first: Rosa wants 900 sent on the first of each month. What's the least we need to save, and what finds it on the day?

Save it in a database table called `schedules`, with one row for Rosa's rent. The row holds who pays, who gets it, how much, how often, and the next date. A one-off payment is the same row with no repeat.

Every morning at 5:00, a job asks for the rows that are due.

```sql
SELECT * FROM schedules
WHERE next_date <= '2026-04-01';
```

For each row, the job asks the payment service to move the money. Then it moves the next date to 1 May. A one-off ends after its date.

{{figure: due-table}}

In {{fig:due-table}}, three of the four rows are due. The query says "today or earlier", and "earlier" matters. If the job didn't run at all yesterday, today's run still finds yesterday's rows.

The table holds {{schedules}}, and the job shouldn't read them all. So we keep an **index** on the next date: a sorted list, kept beside the table, that finds rows without reading the rest. Today's rows sit together at its front.

That's a working design, and it's small. But the job will move 900 because a row says so. Did Rosa agree to exactly that?

## Step 2: Confirm a payment before money moves {#confirm-first}

At 5:00 on 1 April, Rosa is asleep. Nobody is there to tap Confirm.

> Think first: The money moves at 5:00 on 1 April, while Rosa sleeps. When and how do we get her yes?

We take her yes when she saves, and we keep it.

| Option | Verdict |
|---|---|
| Ask her on the morning of each payment | Breaks: if she sleeps in, the rent is late. That's a reminder, not a scheduled payment |
| Being signed in is enough | Breaks: anyone holding her unlocked phone could pay themselves, every month |
| Ask for her passcode when she saves, and keep what she agreed to | Our pick |

The schedule is saved as a draft first. The app shows her what the draft says: who gets the money, how much, how often, and the first date. She types her passcode, even though she's already signed in. Asking a signed-in customer to prove who she is again, before something risky, is **step-up authentication**.

{{figure: approval}}

Then the schedule goes from draft to active, and the approval is saved with it. The approval is a copy of what she saw, as {{fig:approval}} shows. The job reads active schedules only, and pays only what the approval says. If Rosa later disputes a payment, the bank can show what she agreed to.

A new amount or a new payee needs a new yes. Ending a schedule doesn't, because it moves no money.

Two small rules close two gaps. The first date must be after today at the moment she confirms, not when she started. Otherwise a draft for 1 April, left open overnight, could go live that afternoon, hours after the job has run. And the app makes the schedule's id, so two taps on Confirm make one schedule, not two.

The cost is one more screen. Her yes is now safely kept. But the job acting on it does two things, pay and move the date, and it can stop between them.

## Step 3: Give each date a row of its own {#own-row}

On 1 April the job pays Rosa's rent, and its machine crashes before it moves the date. It starts again, finds 1 April still due, and pays the rent twice.

Swapping the two actions doesn't help. {{fig:crash-gap}} shows both orders.

{{figure: crash-gap}}

Paying twice is bad. Skipping is worse in one way: no row says it happened.

> Think first: The job can crash between paying April's rent and moving the date to 1 May. How do we make sure April is never forgotten?

> Know first: a **transaction** is a group of database changes that all happen, or none do. It covers our own database only. The money moves in the payment service, and undoing our transaction can't bring it back.

So "pay" and "move the date" can't be one transaction. But "write down what to pay" and "move the date" can. That needs a place to write it down.

Keep the rule and its dates apart. `schedules` holds the rule: 900 on the first of each month. A second table, `payments`, holds one row per date: Rosa's rent, 1 April, 900, due.

{{figure: rule-and-dates}}

The job now splits in two.

1. Just after midnight, a **planner** writes the day's payment rows. In the same transaction it moves each schedule's next date. Both happen, or neither does.
2. From 5:00, a second job, the **payer**, works through the payment rows. It asks for each one's money to be moved, and marks the row paid.

If the planner stops halfway, it runs again. The schedules it finished already say 1 May, so it doesn't find them. If the payer stops, April's row still says due. Nothing is forgotten.

Two guards keep these rows honest. The first is in the table. It has a **unique key** on schedule and date: the database refuses a second row for Rosa's rent on 1 April, whoever tries to write it. A planner that finds the row already there leaves it, and still moves the date.

The second is a **lock**: while one transaction holds a row, any other that wants to change it must wait. The planner locks a schedule's row before it uses it, and checks that it's still active.

If Rosa ends her rent a moment earlier, the planner sees that and writes nothing. If she comes a moment later, her change waits for the planner, and then finds a payment row it can cancel.

The cost is a row for every payment ever made. It's also the history Rosa sees in her app.

April can't be skipped any more, but it can still be paid twice. If the payer stops after the money moved and before it writes "paid", the row says due and the money is gone.

## Step 4: Pay once when no answer comes {#same-reference}

Here's the problem from the start. The payer asks for Rosa's 900 to be moved, and {{call_timeout_s}} later there's no answer.

Perhaps the request got lost. Perhaps the money moved, and the answer got lost. From here, the two look the same.

> Think first: We asked for 900 to be moved, and {{call_timeout_s}} later there's no answer. What should the payer do?

| Option | Verdict |
|---|---|
| Call it failed | Breaks: the money may have moved. Rosa pays again by hand, and Mr Okafor has 1,800 |
| Send it again, as a new request | Breaks: if the first one worked, the rent is paid twice |
| Ask whether it went through, and send a new one if not | Breaks: "not yet" can be true now and false a second later, if the first request is still on its way |
| Send it again, with the same reference | Our pick |

The reference is the id of April's payment row, so it's the same on every try. The payment service moves money once per reference. If it already did, a repeat moves nothing and gets the first answer again. A value like this, sent so that doing something twice has the same effect as doing it once, is an **idempotency key**.

{{figure: no-answer}}

So was the rent paid? We don't know, and we don't need to. We ask again, in the same words, until an answer comes. Either way the rent is paid once.

Three details make this hold.

- We write "paying" on the row before calling. After a crash, the row shows that a request may be out there.
- We give each request a time limit. The payment service must not act on it more than {{act_by_s}} after we started. We wait {{claim_s}} before asking again. By then, the first request has either moved the money or never will.
- We wait longer after each silence. The second wait is two minutes, then four, up to fifteen.

A request can still get there late, because it was held up on the way. Then the payment service answers "too late". That isn't a no: it tells us nothing about an earlier request. So we treat it like silence, and ask again.

Until a real answer comes, the app says "We're checking". It doesn't say paid, and it doesn't say failed.

This leans on the payment service. It must obey the time limit, and remember each reference for longer than we go on asking. After a day of silence we stop and call a person, so a few days would do. Go deeper covers services that don't.

One payer still sends one payment at a time. On the first of the month, that isn't close to enough.

## Step 5: Finish the first of the month by breakfast {#many-payers}

{{due_first}} are due today, and a call takes about {{call_s}}. One after another, that's {{one_by_one_days}}.

> Think first: {{due_first}} are due today, and one payer needs {{one_by_one_days}}. How do many payers share them without two taking the same one?

{{figure: one-by-one}}

Run many payers side by side, each working on one payment at a time. {{open_calls}} open together make {{our_rate}}, the most we may send. At that pace, the first of the month is done in {{first_done_min}}, before 7:00.

Now they must share the rows. If each payer reads the due rows and starts at the top, they all start with Rosa's rent.

| Option | Verdict |
|---|---|
| Give each payer a fixed slice of the customers | Works at a cost: when a payer dies, its slice waits until someone hands it over |
| Put the day's payments on a message queue | Works at a cost: the row must still say who may be paid or cancelled, so there are two records to keep in step |
| Let payers claim rows in the database | Our pick |

A payer claims a row before it pays it. One statement does it all.

```sql
UPDATE payments
SET state = 'paying', claim = claim + 1,
    next_try = now() + interval '60 seconds'  -- longer after each silence
WHERE id = (
  SELECT id FROM payments
  WHERE state IN ('due', 'waiting', 'paying') AND next_try <= now()
  ORDER BY (state = 'paying') DESC, next_try  -- unanswered ones first
  LIMIT 1
  FOR UPDATE SKIP LOCKED)
RETURNING id, claim, from_account, payee, amount;
```

`FOR UPDATE` locks the row we picked, and `SKIP LOCKED` means "pass over a row that another payer is taking right now".

`claim` counts how often the row has been taken. With it, a payer's old answer can be told from a newer one, as Go deeper shows.

The planner sets `next_try` to 5:00, so nothing starts sooner. A claim moves it on, so for {{claim_s}} nobody else may take the row. If the payer finishes, the row is paid. If its machine dies, the time passes, and another payer takes the row. A claim like this, which runs out by itself, is a **lease**.

{{figure: claims}}

Follow {{fig:claims}}. A takes Rosa's rent, and B takes Ben's. A finishes and takes Ines's savings, and then its machine dies. B carries on with Omar's phone bill.

When A's claim runs out, B takes Ines's row and sends the same reference. So it doesn't matter whether A's request got through.

A call gives up long before its claim runs out. So a claim that ran out means the payer died or stalled, or the payment service said nothing. In every case the answer is the same: ask again.

Each payment costs two writes, one to claim it and one for its result. That's {{pay_writes}}, well within one good database. A dead payer's rows wait for their claims to run out.

This all counts on calls that take {{call_s}}. On some mornings they won't.

## Step 6: Get through a slow day {#slow-day}

This is one of those mornings. Each call takes {{slow_call_s}}. The same payers now finish only {{fixed_slow_rate}}, and we need {{need_rate}} to be done by midnight.

> Think first: Today each call takes {{slow_call_s}}, many times longer than usual. What should the payers do?

Slower calls need more of them open at once. But a slow service handed ever more calls gets slower still, and people tapping Pay now are using it too.

| Option | Verdict |
|---|---|
| Keep the usual number of payers | Breaks: the last payments go after midnight |
| Add payers until we're back at full speed | Breaks: that's {{unlimited_open}} open on a service already struggling, and Pay now suffers with us |
| Limit the calls a second, and the calls open at once | Our pick |

So we run more payers, but never have more than {{max_open}} open at once. The payment service's team set that number: they tested their service with that many of our calls open, and Pay now stayed quick. The other limit is the one we had: how many calls we start each second.

On a good morning the limit on calls a second is the one that holds, and most payers wait their turn. On a slow morning the limit on open calls holds. A new call starts only when an old one ends, so our pace drops by itself. That's **backpressure**: a slow service slows down whoever is calling it.

At {{slow_call_s}} a call, our payers finish {{slow_rate}}. That's {{slow_spare}} what we need.

{{figure: slow-morning}}

In {{fig:slow-morning}}, the first of the month is now done in {{slow_done_h}}, in the early afternoon. That's why we start at 5:00: to have a whole day to be slow in.

Stopping until the service recovers would be a mistake. It's slow, not broken, and every hour we stop is an hour of the date gone. Giving up on calls sooner doesn't help either. The service still does the work, and we send it all again.

The order matters. A payer waits for its turn first, and claims a row only when it may call at once. The time limit runs from the claim, so a payer that claimed and then queued could send a request that's already too late.

The payers run on several machines, and each gets an even share of both limits. If one machine is lost, its share goes unused until it's replaced. That's slower, but never over the limit.

The cost is that Rosa's rent may go at noon and not at six. The app shows it as due today until it goes.

April's rent is paid. On 1 May the payment service is quick, and its answer is no.

## Step 7: Wait for money when the account is short {#short-of-money}

It's 5:00 on 1 May. Rosa has 700, and the rent is 900. Her salary lands at 10:00.

> Think first: It's 5:00 on 1 May. The rent is 900, and Rosa has 700. What do we do now, and what do we do at noon?

The payment service answers "not enough money". Unlike silence, that's a clear no. This request moved nothing, and any earlier one is past the time limit we gave it in step 4. So it's safe to stop, and safe to try again.

| Option | Verdict |
|---|---|
| Set the 900 aside when she saves | Works at a cost: the money is sure to be there, but it's locked away from her for weeks |
| Fail it at 5:00 | Works at a cost: simple, but the rent is missed by five hours, for money that was on its way |
| Pay the 700 now and the rest later | Breaks: she agreed to one payment of 900, and Mr Okafor gets a sum he can't explain |
| Try again whenever money lands | Works at a cost: the soonest answer, but we'd have to hear about every deposit in the bank |
| Try again at noon and at 18:00, then stop | Our pick |

So the row becomes "waiting", and its next try is noon. Rosa gets a message that morning. At noon the same payers pick the row up, with the same reference. Her salary has landed, and 900 goes.

{{figure: may-day}}

If noon fails too, there's one last try at 18:00. After that the row is marked "not paid". She's told, and she can pay by hand. June is a different row, so nothing about it changes.

On a slow day, the first try may not happen until the afternoon. If it's refused then, the next try is 18:00. If it's refused after 18:00, there's no other.

Any other clear no, such as a closed account, goes straight to "not paid". Trying again wouldn't change it. "Too late" isn't a clear no: as in step 4, we ask again.

We don't check the balance ourselves first. It could change between our check and the payment. The payment service checks and moves in one step.

A payment now has several states, so draw which can follow which. That drawing is a **state machine**.

{{figure: payment-states@short-of-money}}

The cost is that the rent goes at noon, though the money was there from 10:00. And one payment can now take up to three tries that end in a no.

A payment can also sit for hours before it goes. That's when people change their minds.

## Step 8: Change or cancel until it starts {#cancel-in-time}

Rosa is moving out. On 1 June, at 5:01, she taps Cancel, and the app reads her row. It says due. Before the app writes anything, a payer claims the row.

{{figure: late-write}}

{{fig:late-write}} shows the rest. The app writes "cancelled" over the claim, and tells her so. The payer already has the row in hand, and pays.

> Think first: Rosa taps Cancel in the same second a payer takes her rent. How do we make sure the app never says cancelled for a payment that goes?

The app read the row, then wrote it, and the row changed in between. A payer doesn't have this problem, because it claims in one step. So cancel in one step too.

```sql
UPDATE payments SET state = 'cancelled'
WHERE schedule_id = :rent AND date = '2026-06-01'
  AND state IN ('due', 'waiting');
-- 1 row changed: cancelled.  0 rows: too late, read the state and say so
```

This is **compare-and-set**: one write that changes a value only if it's still what we expect. The database runs the two writes one after the other, so only one of them can win.

{{figure: one-winner}}

If the cancel is first, no payer can take the row, and the app says cancelled. If the payer is first, the app says "This payment has already started", and offers to end the rent from July.

We can't stop a payer that has already started. Its request may be at the payment service by now, so "cancelled" could be a lie. And asking for the money back afterwards isn't ours to promise: once Mr Okafor has it, only he can return it.

{{figure: payment-states@cancel-in-time}}

Cancelling the whole rent is one transaction. It locks the schedule and ends it, then cancels today's row if it still can. The planner locks the schedule too. So whichever comes first, no row is written later for a rule Rosa has ended.

Changing the amount works the same way, with a new yes. It changes the rule, and today's row if that's still due or waiting. If it's too late for today, the app says the new amount starts from the next date.

The cost is a short stretch when a payment can't be cancelled, while it's being paid. If no answer comes, that stretch grows, and the app says "We're checking".

Cancel and pay can no longer both win. But what about a payment that was never written down, or one that no payer ever takes?

## Step 9: Notice a payment that never happened {#check-the-day}

On 1 July, a new version of the planner has a bug. It moves some schedules on to August and writes no row for July. Ben's rent is one of them.

Nothing crashes, and no error is logged. The first to notice would be Ben's landlord.

> Think first: A bug leaves Ben's July rent out. There's no error and no failed row. How would we find out, and in time to still pay it?

Watching for errors can't find this. A payment that was never written can't fail. So ask, by the clock, for what should be there.

At 1:00, before any payer starts, a **checker** goes through the active schedules. It works out each one's dates from the rule the customer agreed to. It doesn't use the planner's next date, because that's what the bug got wrong. Every date since the last check must have a row, even a cancelled one.

Ben's rule says the first of each month, today is 1 July, and there's no row. The checker writes it, with the same lock and the same unique key as the planner. It's paid with the rest at 5:00, and an engineer gets an alert.

A one-off needs care, because it has no next date once the planner is done with it. So the planner leaves it active, and only the checker ends it, after it has seen the row. Otherwise the bug could end a one-off that was never written, and nobody would look at it again.

Comparing two records that were made separately, to find what one of them is missing, is **reconciliation**.

{{figure: day-checks}}

A row can also be there and go nowhere. If every payer is stuck, the rows just sit at "due", and nothing reports an error. So the checker asks twice more.

- At 15:00, no row should still be due or paying. Nine hours are left, and even a slow first of the month takes {{slow_done_h}}. So there's time to pay every row, with {{check_spare_min}} to spare.
- At 19:00, every row should have an ending: paid, not paid or cancelled. The last tries were at 18:00.

Any row that fails goes to a person, on the day it's due.

That margin is too thin to fix a complete stop. So a complete stop has an earlier alarm: if payments are due and none has been paid by 6:00, a person is called then.

The cost is a second piece of code that knows how dates repeat. We keep it apart from the planner on purpose, because shared code would share the bug. And the checker needs an alarm of its own, for the night it doesn't run.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Rosa saving her rent.

{{figure: flow-save}}

Nothing is owed until the last of those steps. A draft she abandons never pays anything, and is deleted after a day.

The second is an ordinary first of the month, with no trouble at all.

{{figure: flow-first}}

Rosa's row goes from due to paying to paid. Every kind of trouble in this story is a different path for that one row, and she can see where it is at any time. {{fig:stores}} shows what is stored.

{{figure: stores}}

## In the interview {#interview}

Spend your time where money can go missing or go twice: the crash, the silence, and the race with Cancel. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what repeats, until when it can change, what the payment service promises |
| 8 | Steps 1 and 2: the table, the daily job, her yes |
| 12 | Steps 3 and 4: a row per date, and the same reference |
| 10 | Steps 5 and 6: many payers, and a slow day |
| 10 | Steps 7 to 9: short of money, cancel, and the checks |

Ask early what the payment service promises. The whole design rests on two answers: whether it remembers references, and whether it checks the balance as it moves the money.

Expect a push on one of these. Each is answered under Go deeper.

- A request you gave up on turns up late. What does it do?
- The payment service is down all day. What do customers see?
- It's scheduled for the 31st. What happens in February?
- Your database fails halfway through the morning. What's lost?
- What if the payment service doesn't remember references?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one promise along the calendar, and each month brought its own trouble.

1. March: save the rent with its next date, and keep exactly what she agreed to.
2. April: a crash gave each date its own row.
3. April: silence gave every request the same reference and a time limit.
4. April: a busy, slow morning gave us payers that claim rows, and two limits.
5. May: too little money gave us "waiting", two more tries, and an end.
6. June: a cancel at the last second is one write that either wins or changes nothing.
7. July: a missing payment is found by asking what should be there.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Requests and payers that turn up late {#turns-up-late}

Suppose May had gone worse. At 5:00:00 a payer claims Rosa's row and sends a request, and it gets held up on the way. At 5:01:00 the row is tried again. The answer is "not enough money", so the row says waiting.

Rosa cancels it. Then a friend pays her back, and her balance is over 900.

Now the first request arrives.

{{figure: late-request}}

Without a time limit, it would move 900 for a payment she was told is cancelled. With one, the payment service sees that 5:00:30 has passed, and refuses. It makes that check in the same step as moving the money.

The limit counts from the claim, not from when the request is sent. A payer that stalls for a minute and then wakes up sends a request that is already too old. The gap between {{act_by_s}} and {{claim_s}} also covers two clocks that disagree by a few seconds.

That payer may also try to write an old answer over a newer one. So each claim has a number, one higher each time, and a result must carry the latest. A number used this way is a **fencing token**.

```sql
UPDATE payments SET state = 'paid'
WHERE id = :payment AND state = 'paying' AND claim = :my_claim;
```

### When the payment service is down all day {#down-all-day}

If calls fail one after another, more calls won't help. A **circuit breaker** stops them: after, say, twenty failures in a row, payers stop claiming rows. Once every half minute, one payer tries one payment. When that works, the payers start again, a few at first, so the service isn't knocked over as it stands up.

Because payers stop claiming, most rows still say due. Rosa can still cancel hers. A row that was already sent says paying, and she sees "We're checking". The app says payments are running late, so nobody pays by hand and pays twice.

The checks in step 9 call a person: at 6:00 if nothing has been paid, and at 15:00 if any row is still open. If midnight passes, the payments still go, marked late. Late is better than never, and that's what we were told. A row that has been silent for a whole day goes to a person, who asks the payment service's team what happened to its reference.

### The 31st, weekends and whose midnight {#which-day}

Rosa's friend schedules a payment on 31 January, every month. February has no 31st, so it goes on the last day.

{{figure: month-ends}}

In {{fig:month-ends}}, adding a month to the last date slips to the 28th and stays there. So keep the day she picked, and work out each date from that.

Some banks don't pay on weekends or holidays. Then the rule also says which way to move, and the usual choice is the next working day. The app shows the real date before she confirms.

"Today" is the bank's day, in the bank's time zone. Paying from 5:00 also avoids the hour that clocks skip or repeat when they change, which is in the small hours.

### Does every paid row match real money? {#match-lists}

The checks in step 9 compare our own records with each other. They'd miss a row that says paid when no money moved.

So after midnight, ask the payment service for its own list of the day, and match it with ours by reference.

{{figure: two-lists}}

In {{fig:two-lists}}, Omar's phone bill says paid, but it isn't on the payment service's list. The other way round matters too: money that moved with no paid row on our side. So does a different amount.

Each of these goes to a person. We never fix one by paying again automatically, because the list itself might be late.

### Telling the customer what happened {#tell-once}

A payer marks a row "waiting", and should then send Rosa a message. If it stops between the two, she never hears.

So the message goes in a table of its own, written in the same transaction as the row's new state. That table is an **outbox**. The message sender reads it, sends each message, and marks it sent. Sent ones are deleted later.

If it stops after sending and before marking, Rosa gets the message twice. Two messages are harmless, and two rents aren't.

Nobody wants a message at 5:00. The outbox row says when to send, and ours says 7:00. That still leaves her five hours before the noon try.

A warning the day before is kinder still. If the bank lets us read her balance, a job compares it with what's due tomorrow, and puts a message in the same outbox. It's only a warning: the payment is tried either way, since money may land overnight.

### When our own database fails {#database-fails}

The database has a **standby**: a second copy on another machine, ready to take over. The question is what the standby knows when the first one dies.

If it's copied a moment later, the last few writes are lost. One of them could be a cancel Rosa was just told about. Another could be a claim.

In that case the row would go back to due while its request is at the payment service. Rosa could then cancel a payment that goes.

So every write waits until the standby has it before we call it saved. In particular, a payer calls the payment service only after its claim is on both.

The cost is a few milliseconds on each write. And if the standby is down, writes must wait, so we keep two standbys and need only one to answer.

Then one standby may be behind the other. So the one that takes over must be the one that's furthest ahead: it has every write we called saved. If we can't reach one of them, we can't tell which that is, and we wait or call a person. Payments go late, but none is lost.

After a switch done that way, every row with a request out still says paying. It's asked again with the same reference.

### If the payment service treats references differently {#other-references}

Our design leans on what this one promises. Another may differ, so ask.

- It remembers refusals too. Then the noon try would get 5:00's "no" again. Use a new reference after a clear no, and the old one after silence.
- It has no time limit on requests. Then after a silence, a later "no" isn't final, because the first request may still land. Keep the row as "We're checking", not cancellable, until the longest a request can be held up has passed.
- It forgets references after a day. Stop asking before then, and send the row to a person.
- It has no references at all. Then we can't ask twice. Any silence goes to a person, who looks for the payment on the day's list. It's slow, and it's honest.

### What breaks first at ten times the size {#ten-times}

Our share of the payment service breaks first, not our database. With ten times the payments, a good first of the month takes {{ten_done_h}}, which just fits. A slow one takes {{ten_slow_h}}, which doesn't.

So ask for a bigger share, or send payments in batches: one call that carries a hundred of them, each with its own reference and its own answer.

The planner is next. One planner writes the first of the month in {{plan_min}}. Ten times the rows would take it {{ten_plan_min}}, past the 1:00 check, so run several, each with its own range of schedules.

Then the tables. Split them by the account that pays, so a schedule and its payments stay on the same database and share a transaction. Finished payments stay out of the index that payers use, so it never holds more than the rows still open.
