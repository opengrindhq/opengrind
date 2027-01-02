## The question {#question}

A platform connects people who offer services with people who need them. Nina's boiler has broken, and Omar is a plumber who can fix it. Design the system that brings them together, takes the deal from request to payment to review, and keeps a fee from it.

{{figure: question}}

We'll follow one job all the way. On Monday at 10:00, Nina posts it: fix the boiler, Saturday, 10:00 to 12:00. By the end, Omar's money is in his bank, and both have written a review.

Here's a puzzle to keep in mind. {{fig:cover}} shows Nina and three plumbers. Lena lives 4 km away, Tariq 9 km and Omar 18 km. Which of them should hear about the job? Step 2 answers it.

{{figure: cover@near}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do customers search for a provider, or post a job? | They post a job. Providers send quotes, and the customer picks one. |
| How big is it? | {{providers}} across a country, and {{daily_jobs}}. About half become deals. |
| Do providers move around, like drivers? | No. Each has a home base, and says how far they'll travel. |
| How quickly must they find each other? | Providers hear of a job within seconds. The customer has a few quotes within the hour. |
| When does money move? | The customer pays when they book. The provider is paid after the job is done. |
| What is our fee? | 15% of the price, taken from what the provider gets, and only on completed deals. You may propose other rates if they help. |
| Must we make it impossible to deal outside the platform? | No, nobody can. Make it rare, and tell us how much is happening. |

So the design must do four things.

- Match each job to providers who do that work, will travel there and are free.
- Take every deal from request to review, and never leave one stuck.
- Work out our fee and pay providers, with nobody charged or paid twice, and every dollar explained months later.
- Give both sides reasons to keep their deals with us.

We're not building live tracking of a provider on the way, checks of who a provider is, taxes, or more than one currency.

## The numbers that matter {#numbers}

At the busiest time, {{peak_jobs}} are posted. Each job causes some forty small writes over its life: invitations, messages, quotes, the deal and its money. That makes {{peak_writes}}.

One database takes about {{db_writes}}, so one is enough, with room to spare. That decides a lot. Jobs, deals and money can share one database, and change together in one **transaction**: a group of changes that all happen, or none do.

It also has to fit on disk. A year of those writes adds {{year_bytes}}, which one large machine can hold. Most of it is chat and invitations, which can move out later.

People read more than they write. At ten small reads for each write, that's {{peak_reads}}. Each finds a few rows through an index, which is light work, and copies of the database can share it if needed.

{{all-numbers}}

## Step 1: Post a job and get quotes {#post-job}

Nina needs her boiler fixed on Saturday. Someone who fixes boilers needs to hear about it.

> Think first: What's the least we need for Nina to get a price from a plumber?

One server and one database. The server is the program that answers both apps. The database has a table of jobs and a table of quotes, as {{fig:job-rows}} shows.

{{figure: job-rows}}

Nina posts a job, and it becomes a row. Plumbers open the app, read the list of open jobs, and send a price. Tariq asks for $230, and Omar for $200. Nina compares them and picks Omar.

Why not just send the nearest plumber? The customer picks, and two boiler jobs rarely cost the same. So somebody has to name a price for this one.

This is fine for one town. Across a country, Omar scrolls past jobs 500 km away, and Nina waits for the right plumber to happen to look.

## Step 2: Find the providers who cover a job {#who-covers}

We want to find the plumbers for Nina's job, instead of waiting for them to look. The obvious search is "plumbers within 10 km of her". It gives the wrong people.

> Think first: How do we find the plumbers who would come to Nina's house?

Each plumber has said how far they will travel. Lena lives 4 km away, but only travels 3 km. Omar lives 18 km away, and travels 25 km. So the search finds Lena, who won't come, and misses Omar, who would.

{{figure: cover@covers}}

The right question is "whose area covers Nina?", and the answer is Tariq and Omar. Now we need to answer it quickly, for any job in the country.

| Option | Verdict |
|---|---|
| Check all {{providers}} for every job | Breaks: millions of distance checks a job, nearly all for people in other cities |
| Search a wide circle around the job, then drop those who won't travel | Works at a cost: the circle is as wide as the longest anyone travels, so in a city it reads thousands to keep about a hundred |
| Store each area as a shape, in a database that understands shapes | Works at a cost: fast enough for us too, but it needs a database that can test a point against each shape |
| Save a row for each map cell a provider covers | Our pick: a plain lookup that any database can do |

So cut the map into square cells, {{cell_km}} wide. When Omar sets how far he travels, save one row for every cell his area touches: the cell, his trade, and his id. Nina's job is in one cell. Finding its plumbers is one read of the rows for that cell and that trade.

```sql
-- who covers Nina? provider_cells has an index on (cell, trade)
SELECT p.id
FROM provider_cells c
JOIN providers p ON p.id = c.provider_id
WHERE c.cell = 'C7' AND c.trade = 'plumber'
  AND distance_km(p.home, :nina) <= p.travels_km;
```

An index is a sorted copy of some columns, so the database jumps to the right rows. One that answers questions about places is a **geospatial index**.

{{figure: cell-rows}}

The last line of the query matters. An area can cover part of a cell and still miss Nina.

In {{fig:cell-rows}}, Lena's 3 km reach into Nina's cell but stop 1 km short of her house. So Lena has a row, and the check on the exact distance drops her. Tariq and Omar pass.

The cost is rows. A typical area touches {{cells_each}} for each trade, and most offer two trades. So there are {{index_rows}} in all. At {{index_bytes}}, they fit in the same database.

When Omar changes his area, his old rows are replaced by new ones in one transaction. That's rare, since few providers move.

Our three plumbers are a cut-down example. In a city, a job like Nina's matches about {{matches}}. Do we tell them all?

## Step 3: Invite a few providers at a time {#few-at-a-time}

Suppose we tell every match about every job. Then each provider gets {{invites_all}}, and wins about one job every {{win_days}}. They soon turn notifications off.

> Think first: About {{matches}} would come to Nina's house. Who do we tell?

{{figure: invites}}

Asking a few at a time cuts that to {{invites_waves}}, as {{fig:invites}} shows.

| Option | Verdict |
|---|---|
| Tell every match at once | Breaks: a flood of jobs each provider mostly loses, so they stop reading |
| Ask one provider, wait, then ask the next | Works at a cost: each silence costs Nina a full wait, and she has nothing to compare |
| Invite a few, then a few more if needed | Our pick |

An inviter does this. It's a background worker: a program that no user waits for.

It ranks the matches by rating, distance and how often they answer, because Nina wants good quotes soon. Then it invites the best {{wave_size}}. Each gets a notification on their phone, through a push service run by the phone's maker. If Nina has fewer than three quotes after {{wave_wait}}, the inviter asks the next {{wave_size}}.

{{figure: waves}}

In {{fig:waves}}, the first wave brings one quote, from Tariq. The second brings two more, from Omar and a plumber called Bea.

Why {{wave_size}}? Nina needs about three quotes to compare. We assume four in ten send one within {{wave_wait}}, so a wave brings {{quotes_per_wave}} on average.

Luck varies, so about {{second_wave_pct}} of jobs need a second wave. At {{wave_wait}} each, a third still fits in the hour. These are starting guesses, so measure the answer rate for each trade and area. A burst pipe gets a bigger wave and a shorter wait.

What if the inviter restarts while it waits? The time of the next wave is saved on the job's row. Every second, the inviter asks which open jobs are due, so the first pushes leave within a few seconds.

In one transaction, it claims a due job, saves its invitations and sets the next time. Only then does it send the pushes.

The database allows one invitation for each job and provider. So neither a crash nor a second inviter can invite Omar twice. A push that gets lost costs little: the job still shows when he opens the app.

Nina may wait through a second or third wave. If the matches run out, we tell her, and she can change the time. And if the ranking always picks the same people, new ones get nothing. So one place in each wave is kept for a newcomer.

Omar is interested. But he has questions before he can set a price.

## Step 4: Let them talk without swapping numbers {#private-chat}

Omar needs to know the boiler's make before he can name a price, so they need to talk. But then he types: "Call me on 555 0132, and we'll skip the fee."

> Think first: Nina and Omar need to talk before they agree. What's the danger in letting them?

If she calls, Omar keeps {{fee}} that would have been ours, and Nina may get a discount. We found them each other, and get nothing. This is **disintermediation**: two people who met on the platform make their deal outside it.

So keep the talk inside the app until Nina pays. Every message goes through our chat service. It hides phone numbers, emails and links, then saves the message and passes it on.

{{figure: chat}}

The job shows Omar the area, not the address. Once Nina has paid, he gets the address. We also rent a phone number for their deal. When either one calls it, it rings the other, so neither sees the real number.

Should sharing a number get you banned? Many do it by habit, and we need good providers. So hide it first, and act on the few who keep trying.

We keep only the masked text, with a flag that says something was hidden. Counting flags finds those few.

This only slows people down. "Five five five" in words gets through, and so does a photo of a van. It also hides innocent digits at times, such as the boiler's model number. So the sender sees what was hidden, and why.

Nina likes Omar's answers and his price. So does Leo, another customer, who wants him on the same Saturday.

## Step 5: Book one provider for one slot {#book-once}

Nina accepts Omar for 10:00 to 12:00. In the same second, Leo accepts him for 11:00 to 13:00. Only one of them can have him.

> Think first: Nina and Leo accept Omar for overlapping times in the same second. How do we make sure only one gets him?

The natural answer is to check his calendar, and save the deal if he's free. {{fig:two-accepts}} shows how that fails.

{{figure: two-accepts}}

Both requests look before either one saves. Both see a free Saturday, and both deals can be saved. The check and the save have to be one step.

So accepting a quote is one transaction that first takes a **row lock** on Omar. A row lock is a hold on one row: any other transaction that wants that row waits its turn.

```sql
BEGIN;
SELECT state FROM jobs WHERE id = :job FOR UPDATE;      -- Nina's job is still open?
SELECT id FROM providers WHERE id = :omar FOR UPDATE;   -- one booking of Omar at a time
SELECT 1 FROM deals                                     -- any deal that overlaps now? then stop
WHERE provider_id = :omar AND state IN ('to pay', 'booked')
  AND starts_at < :ends AND ends_at > :starts;
UPDATE jobs SET state = 'booked' WHERE id = :job;
INSERT INTO deals (job_id, provider_id, starts_at, ends_at, price, fee_rate, state)
VALUES (:job, :omar, :starts, :ends, 200, 0.15, 'to pay');
COMMIT;
```

{{figure: one-lock}}

In {{fig:one-lock}}, Leo's request waits. When its turn comes, it looks, finds Nina's deal, and saves nothing. The look must read what's saved at that moment, not a picture from when the transaction began.

The lock on the job is there for Nina herself. Without it, two taps could book two plumbers for one boiler.

Some databases can enforce "no two deals of one provider overlap" as a rule on the table. That works too: the check and the save can't be pulled apart.

The deal copies what was agreed: who, when, the $200 and our 15%. So a later change to our fees can't change a deal already made. And from now on, the inviter also skips anyone booked at the job's time. Omar can ask for a gap to drive in, which the overlap check adds to each deal.

The cost falls on Leo. He sees that Omar was just booked, with his other quotes still open. The lock itself is cheap: it's held for milliseconds, and only people booking Omar ever wait for it.

Omar is booked. But nobody has paid, and neither knows if the other can be trusted.

## Step 6: Hold the money until the job is done {#hold-money}

If Nina pays Omar first, he may never turn up. If Omar works first, she may never pay. Each wants the other to go first.

> Think first: Nina and Omar have never met. Who should pay, and when?

Neither goes first, because we stand in the middle. Nina pays $200 when she books. Omar sees that the money is there, and does the job.

Only when it's done is it released to him. Money held by someone in the middle is called **escrow**.

{{figure: hold}}

| Option | Verdict |
|---|---|
| Let her pay Omar at the door | Breaks: Omar has no promise of payment, and we never see our fee |
| Reserve the amount on her card, and charge it on the day | Works at a cost: a reservation often lapses after about {{card_hold_days}}, so it only suits jobs in the next few days |
| Charge her at booking, and hold it until the job is done | Our pick |

We don't hold the money ourselves. In many countries that needs a licence. It sits with a payment provider, a company that takes cards and holds money for marketplaces. Nina's card details go straight to it, and never touch our servers.

The server saves an id for the payment, and Nina's app pays with that id. When the payment is through, the payment provider tells our server, and the deal moves from "to pay" to "booked".

That news may arrive twice, since the payment provider repeats it until we answer. The second copy changes nothing: the deal has already left "to pay".

The cost is that we now answer for other people's money. When we refund it, we often lose the card fee, the part the payment provider keeps from each payment.

The money moves when the job is done. But who says it's done? And what if they say nothing?

## Step 7: Never leave a deal stuck {#deadlines}

Omar fixes the boiler and presses Done. Suppose Nina never opens the app again. His money would wait for ever.

> Think first: Omar presses Done, and Nina never answers. What should happen to the $200?

We can't pay him as soon as he presses Done, since he could press it without turning up. And we can't just wait for Nina. Many happy customers never come back.

Start by naming where a deal can be. {{fig:states}} shows the states of a deal that goes well. A list of states, with the only moves allowed between them, is a **state machine**.

{{figure: states@path}}

Complete is the end. Every other state here waits for a person, who may forget. So give each one a deadline, and say what happens when it passes. The next picture adds that, and the ways a deal can go wrong.

{{figure: states@deadlines}}

- "To pay": Nina has {{pay_minutes}}. Then the deal is cancelled. Omar's slot is free, and the job is open again. After two unpaid deals in a day, a customer can't accept another until the next, or they could keep him blocked.
- "Booked": either of them can cancel. If the job's day passes and nobody presses Done, we ask both what happened. If they agree, the deal is completed or cancelled. If they don't, or nobody answers in {{ask_days}}, the deal is disputed.
- "To confirm": Nina has {{confirm_days}} to confirm or report a problem. Then the deal completes by itself.
- "Disputed": a person decides who gets the money. After {{dispute_days}}, the case goes to a senior person, first in line.

The deadline is saved on the deal's row. A deadline worker looks for deals that are due, just as the inviter does for waves. So a restart loses nothing.

What if Nina reports a problem in the same second that her time runs out? Every move names the state it leaves:

```sql
UPDATE deals SET state = 'complete'
WHERE id = :deal AND state = 'to confirm';   -- changes one row, or none
```

Whichever reaches the database first moves the deal. The other finds it in a different state, and changes nothing. If the deadline won, her report isn't lost: it opens as a claim. A person looks, and money given back is a new refund.

One case needs more care. Nina pays, but the news never reaches us. Her {{pay_minutes}} pass, and we're about to cancel a deal she has paid for. So the worker asks the payment provider first, as {{fig:lost-news}} shows.

{{figure: lost-news}}

If she paid, the deal is booked. If she didn't, the worker calls off the payment with the payment provider, and then cancels the deal. Should a payment still land after that, it's refunded at once, and she's told why.

The cost is that a silent customer has agreed without saying so. So we remind Nina before her time is up.

The deal is complete. Now $200 has to become Omar's share and ours.

## Step 8: Write down where every dollar went {#ledger}

Nina confirms on Saturday. On Sunday a valve drips, and Omar agrees to give her $40 back. If we only keep a balance for him, it now says $136.

Months later, he asks why it isn't $170. Nobody can say.

> Think first: A $200 deal, a 15% fee, then a $40 refund. What do we write down, so we can explain Omar's balance a year later?

Working it out from the deal gives $170, because the deal only knows what was agreed. The refund came later.

So keep a list of every move of money, and only ever add to it. Each entry moves money between accounts, and its lines add up to zero. This is a **double-entry ledger**. One side of a move can't be written without the other.

{{figure: entries}}

In {{fig:entries}}, every entry adds up to zero.

- Nina pays. $200 leaves her card, and is held.
- The deal completes. What was held becomes $170 owed to Omar, and our fee of {{fee}}.
- The refund. Nina gets $40 back, so the job cost $160, and our 15% of that is $24. We return $6 of our {{fee}}, and Omar returns $34.

The last row adds up each account. Omar is owed $136, and the rows above say why. A mistake is fixed by a new entry, never by changing an old one.

An entry is written in the same transaction as the deal's change of state. So a deal can't be complete without its money being split.

Our fee is rounded to the cent and Omar gets the rest, so no cent is lost. And the card fee comes out of our share, as one more entry that the table leaves out: from our fees to card costs.

The cost is more rows, and adding up years of them is slow. So each account also keeps a running balance, changed in the same transaction as the entry. It can be rebuilt from the lines at any time.

The ledger says we owe Omar $136. It isn't in his bank yet.

## Step 9: Pay providers out, once {#pay-out}

On Monday morning, we ask the payment provider to send Omar $136. The call times out. Did the money go? If we send it again, he may get $272. If we don't, he may get nothing.

> Think first: The call to send Omar $136 times out. What should the payout worker do?

| Option | Verdict |
|---|---|
| Send it again | Breaks: the first one may have gone, and then Omar is paid twice |
| Mark it failed, and have a person look | Works at a cost: safe, but someone checks by hand each time a network blinks |
| Send it again with the same id | Our pick |

So save the payout before sending it. First, one transaction creates payout 7741, and moves $136 in the ledger from "owed to Omar" to "on its way". That transaction locks Omar's account, so two runs can't both take the same $136.

Then the payout worker calls the payment provider with that id. If the call times out, it sends the same call again.

{{figure: payout-retry}}

In {{fig:payout-retry}}, the payment provider has seen payout 7741 before. So it answers with the first try's result, and sends nothing. An id that makes a second try safe is an **idempotency key**.

What if the worker dies mid-call? The payout is already saved, so the next run finds it and sends the same id. Had we waited to save until the call succeeded, the next run would pay Omar again.

Every call that moves money works this way. Nina's card payment and her $40 refund each have their own saved id.

This leans on the payment provider to remember our ids, and many forget them after a day or so. So for an older payout, the worker first looks the transfer up by our payout id, which is stored on it.

Omar also waits for the next weekday morning, when banks move money. Then all his deals go in one transfer, so there are fewer to send.

Mondays are the busiest, with three days of deals. If each were paid on its own, that's {{payouts_monday}}. The payment provider limits how fast we may call, so the worker paces them, over about {{payout_hours}}.

The money is settled. One stage is left: the reviews.

## Step 10: Collect reviews both sides can trust {#reviews}

Nina gives Omar 3 stars. He sees it, and gives her 1 star back. Next time she'll say 5, whatever happened.

> Think first: Both sides review each other. When should each see what the other wrote?

Not when it's written. Then the second writer answers the first, and people learn to be polite instead of honest. We could let only customers write them, but then Omar can't tell if a customer is trouble.

So keep both sealed, and open them together. This is a **double-blind review**.

{{figure: sealed}}

Each side can write one review once the deal completes, and neither sees the other's. They're published once both are in, or after {{review_days}}, whichever comes first. The deadline worker takes care of the second case.

Writing closes at that same moment. Otherwise Omar could wait for Nina's review to appear, and then write his revenge.

Only a completed deal can be reviewed. So a fake review costs a real payment and our fee, and a rival can't write ten bad ones for nothing. Omar's new rating then feeds the inviter's ranking.

The cost is that a bad review can stay hidden for up to {{review_days}}. Anything serious goes through a problem report instead, which our support team sees at once.

Nina is happy, and Omar is paid. Next spring she needs the boiler serviced, and she knows where to find him.

## Step 11: Give both sides a reason to stay {#stay}

On another $200 job, our fee would be {{fee}} again. But Nina and Omar have met. They can leave us out and split it between them. No filter can see a handshake in her kitchen.

> Think first: Nina wants Omar again, and they trust each other now. Why would they still book through us?

The first fee paid for finding each other. This time we didn't do that. So the fee has to be smaller, and it has to buy something.

| Option | Verdict |
|---|---|
| Ban providers who take deals outside | Works at a cost: it works on those we catch, and we catch few. Keep it for the ones who do it again and again |
| Charge providers for each introduction, not each deal | Works at a cost: nothing left to dodge, but they pay for customers who never book, and we were asked for a fee on completed deals |
| Charge less for a repeat booking, and make staying worth it | Our pick |

When the same two book again, we charge 5%. On this job that's {{repeat_fee}}. {{fig:stay-or-leave}} sets the two ways side by side.

{{figure: stay-or-leave}}

Omar gives up {{repeat_fee}}. For that, his pay is certain before he drives, and he gets another review to bring him new customers. Nina's money is held until the work is right, and someone settles it if it isn't. Booking again is also one tap.

A table of fee rules gives each new deal its rate. The server looks it up when the deal is made, and copies it onto the deal. The share of each deal that a platform keeps is its **take rate**.

The cost is that we earn less on repeat deals that would have stayed anyway. The card fee takes {{card_cost}} of our {{repeat_fee}}, and leaves {{repeat_left}}. Whether 5% is right is a question for a test. Try it on some pairs, and compare what we earn from both groups over a few months.

Some will still leave. We can measure it and make it rarer, but never end it.

## The final design {#final}

Here's the whole system. Every table on it is in one database.

{{figure: map}}

Two flows run through it. The first takes Nina from a broken boiler to a booked plumber.

{{figure: flow-match}}

If pushes stop, invitations still show in the app. If the payment provider is down, Nina sees that she can't pay yet. And no unpaid deal is cancelled until the deadline worker can ask about it.

The second flow takes Omar from a finished job to money in his bank.

{{figure: flow-settle}}

If a worker stops, its work is late, not lost. Each next step is a row in the database, and a second copy of the worker picks it up.

Here's what each table stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the life of the deal. That's where the interviewer will push: who gets told, two bookings at once, and money when something fails. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who picks whom, how big, when money moves |
| 10 | Steps 1 to 3: a job, who covers it, and who we tell |
| 9 | Steps 4 and 5: the chat, and one booking at a time |
| 15 | Steps 6 to 9: holding the money, deadlines, the ledger, payouts |
| 6 | Steps 10 and 11: reviews, and why they'd stay |

Say early that one database takes the writes, and move on. This question is hard because of people, not traffic.

Expect a push on one of these. Each is answered under Go deeper.

- How do you rank providers without starving new ones?
- A moving firm covers half the country. Do your cells still work?
- Nina books, gets the address, then cancels. What now?
- Nina's bank takes the payment back after Omar is paid. Who loses?
- How would you know how many deals leave the platform?
- The database goes down. What do people see?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one job, and added a part wherever it got stuck.

1. A job and its quotes: one server, one database.
2. Nearest was the wrong question: a row for each cell a provider covers.
3. Too many invitations: a few at a time, with the next wave saved on the job.
4. A phone number in the chat: hide it until she pays.
5. Two customers, one plumber: check and save under one lock.
6. Neither wants to go first: hold the money in the middle.
7. Someone says nothing: a deadline on every wait.
8. A balance nobody can explain: a list of entries that add to zero.
9. A call that times out: the same id on every try.
10. Revenge reviews: open both together.
11. They've met: a smaller fee that buys something.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Ranking without starving newcomers {#ranking}

The order comes from how often a provider answers, how near they are, and their rating.

Take care with few reviews. A plumber with one 5-star review shouldn't beat one with 4.8 from 140 reviews. So give everyone {{prior_reviews}} to start with, each of {{prior_stars}}, and average those in. The newcomer scores {{new_score}}, and the other {{old_score}}. As real reviews come in, the starting ones matter less.

Still, a newcomer would rarely reach the top of the list. That's why one place in each wave is kept for someone new. The rest go to proven people, so Nina risks little.

The opposite problem is the best plumber in town, who tops every list. Cap how many open invitations one person can have. When Omar is at his cap, the next in line gets the place.

### Cell size, and very large areas {#cells}

Small cells fit an area closely, so the exact check drops few people. But they take many rows. Large cells take few rows, and bring in many people who then fail the check.

{{figure: cell-sizes}}

Cells {{cell_km}} wide suit a plumber who travels {{reach_km}}. They don't suit a moving firm that covers half the country, which would need many thousands of rows.

So keep two sizes. The firm's area is stored in cells 100 km wide. A job then looks up two cells: the small one it's in, and the large one it's in. The same query reads both, and the same exact check follows.

### Working out the fee {#fee-rules}

Each fee rule has a trade, a rate, a smallest fee and the date it starts. To change a rate, add a rule that starts next month. Old rules stay, so we can always explain an old deal.

The smallest fee is for tiny jobs. The payment provider keeps about {{card_pct}} of each payment, and often a fixed amount too, which 15% might not cover.

The repeat rate can be gamed. Two people could book a $5 job first, just to get 5% on a $2,000 one. So the lower rate covers a price up to twice what the pair has already paid in one deal, and anything above that pays 15%.

When part of a payment is refunded, we give back the same share of our fee, as with Nina's $40.

### Cancellations, no-shows and disputes {#changed-minds}

The rules should be known before anyone pays. {{fig:refund-rules}} is one fair set. The deal copies the rules it was made under.

{{figure: refund-rules}}

We take no fee from a cancelled deal, and the card fee is our loss. Each rule is a move to "cancelled", with ledger entries for who gets what, in the same transaction.

What if Omar presses Done, and Nina says he never came? Neither is believed by default. The deal becomes disputed, and the money stays where it is.

A person looks at the chat, the calls through our number, and photos of the work. Then they complete the deal, cancel it, or split the money.

Extra work found on site is a common way to lose a deal. Omar finds a broken valve, and asks for $60 in cash. So he can add an amount in the app. Nina accepts it and pays there, and the same protection covers it.

Watch for one pattern: a customer books, gets the address, then cancels to pay cash. Once is a change of plan. A provider who loses many deals this way is a signal, as "Measuring what leaks away" explains.

### When the money doesn't match {#money-back}

A payout can come back. Omar's bank details were wrong, so days later the bank returns the transfer. Write a new entry that moves it from "on its way" back to "owed to Omar", ask him to fix his details, and pay him in the next run.

A payment can come back too. A customer's bank can take it back weeks later, if they say they never agreed to it. This is a **chargeback**. {{fig:taken-back}} shows one on a $200 job, after Omar was paid.

{{figure: taken-back}}

Omar's balance goes below zero, and his next job pays it off. If no job comes, we ask him to pay it, and what he doesn't pay is our loss.

Before that, we send the bank our proof: the chat, Done, and the confirmation. If Omar did the work and we lose anyway, we could bear the loss ourselves. That's a policy, and the ledger can record either.

Each morning, compare our ledger with the payment provider's own report, payment by payment.

The card fee is in that report, so it must be in ours. On Nina's job it's {{card_cost}}, from our fees to card costs. A missing entry, or a wrong one that still adds to zero, shows up here. A person looks at each difference.

News from the payment provider is signed, so nobody else can tell our server "paid".

### Measuring what leaks away {#leak-signals}

Nobody reports a deal made outside, so look for traces.

- A long chat that ends without a booking, with something hidden in it.
- A cancellation just after the address was shown.
- A provider whose chats rarely become deals, compared with others in the same trade and area.
- A pair who did well together, and never book again in a trade where people usually do.

Ask, too. When a job closes with no booking, ask the customer, "Did you find someone?"

No single sign proves anything: a provider with few bookings may just be expensive. So a signal leads to a look and a reminder first.

Together, the signs give a rate to watch: of a hundred chats, how many probably left. Use it to judge each change, such as the smaller fee.

### Keeping and growing the one database {#one-database}

Everything rests on one database, so it needs a **standby**: a second copy, kept up to date and ready to take over. The database answers "saved" only once the standby has the change too. So no saved deal or payment is lost when the first machine dies. Each write takes a little longer for it.

If the standby dies, nothing can be saved until we add a new one or choose to go on without it. And before a standby takes over, the old machine is cut off, so it can't save deals that the new one never sees.

While the standby takes over, for up to a minute or so, nobody can post, book or pay. The app says so, and asks them to try again. Then the workers carry on from the saved rows.

It grows by {{year_bytes}} a year. Chats and invitations are most of that, and nothing about money depends on them. So move them to a store of their own first, and delete old invitations after some months.

If the writes ever outgrow one machine, split by region, since most jobs are local. Each provider belongs to one region, where their deals and money live. A plumber near a border has his cell rows copied to both, so jobs on either side find him.

But then a job can be in one database and its plumber in the other, and one transaction can't change both.

So his home region makes the deal first, under his lock. Then it sends a message with the deal's id, again and again until it's answered, and the other region marks the job as booked. If the job has gone to someone else, the deal is cancelled. The customer is asked to pay only after that.

### Other ways to run a marketplace {#other-ways}

**Fixed prices.** Customers browse and book a cleaner at a set price. There are no quotes or waves, so it's faster. It suits work that is always the same, unlike a boiler.

**The platform assigns.** A ride app picks the driver, because every driver will do and minutes matter. Here the customer cares who comes into their home.

**A fee for each introduction.** Providers pay to contact a customer, whether or not they win. It leaves nothing to dodge. But the platform never touches the payment, so it can't protect it either.
