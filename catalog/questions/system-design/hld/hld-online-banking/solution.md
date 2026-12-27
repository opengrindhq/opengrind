## The question {#question}

A bank's customers want to see their accounts, move money between them, and pay bills from their phones. The accounts already live in the core banking system, a big system the bank has run for years. We'll call it the core. We're building everything between the core and the app.

Priya and Tom share a joint account with 500 in it. On payday morning, before their own salary lands, Priya's phone moves 250 to her savings. At the same moment, Tom's laptop moves 300 to his. And the core has just stopped answering.

{{figure: question}}

Here's one problem to keep in mind. The core is silent, and Priya has tapped Move. What should her phone show? Steps 6 and 7 answer it.

## What we're building {#scope}

Ask before you design. Most questions here are about the core, because we can't change it.

| You ask | They say |
|---|---|
| Who keeps the accounts today? | The core. Cards, cash machines and branches use it too. We can call it, and we can't change it. |
| What can we ask the core to do? | Read an account, or post money. A read gives the balance, the recent lines, the owners, and the number of the account's last message. One posting can hold several entries, all saved or none. It can say "only if this much is available". Told nothing, the core posts even below zero. |
| How quick is it? | Usually {{core_ms}} a call. On a bad day, many seconds, or no answer at all. |
| What does it remember, and what does it send out? | It keeps the reference, an id we put on a posting, with its first answer. It sends a numbered message for every change to an account, about {{feed_lag}} later, with that reference. It also sends a tick each second, and a file of the day each night. |
| What does "the right balance" mean? | No decision about money may rest on an old balance. A screen may be a few seconds behind. If it's further behind, it says so. |
| If the core is down, may we refuse transfers? | No. Take the request, and be honest that it isn't done yet. |
| Does a bill go to an account at our bank? | Usually at another bank, over a payments network. It answers in seconds or in hours, and sometimes says no. It keeps our references too, and sends a file each night. |

So we're building three things: a view of a customer's accounts and recent activity, transfers between their own accounts, and bills to payees they've saved. A **payee** is a company or person they pay.

Money must never be lost, made up or moved twice, whatever crashes. And two devices must never spend the same money.

We're not building sign-in, the core itself, cards, loans, repeat payments or fraud scoring.

## The numbers that matter {#numbers}

Payday is the worst day. We assume {{payday_customers}} open the app, three times each, and that a fifth of the day falls in its busiest hour. One visit shows the account list, two balances and the recent activity.

If each of those were a call to the core, that hour would send it {{core_reads}}. The bank lets us send {{core_limit}}.

Transfers and bills in the same hour need only {{money_calls}}, even with two calls for each bill. Moving money fits easily. Drawing screens doesn't.

{{all-numbers}}

## Step 1: Show accounts and move money {#ask-the-core}

Priya wants to see her accounts, and to move 250 from the joint account to her savings. Start with the least we can build.

> Think first: The core already holds every account. What's the least we can build so that Priya sees her balance and moves 250?

One small service between the app and the core. It knows who is asking from their session, the proof that they've signed in. And it checks that the account is theirs to use. The app can't call the core itself, because then nobody would make that check.

To show a balance, the service asks the core. To move 250, it makes two calls: take 250 from the joint account, then add 250 to savings.

The service stores nothing, and that's a strength. The core is the **system of record**, the one place whose answer counts when two systems disagree. With no second balance anywhere, nothing can disagree with it.

Why not keep the balances, or a full ledger of every movement, in a database of our own? A cash machine posts straight to the core. Say it takes 100 out. Our database never hears of it, and its balance is wrong.

The cost is that everything waits for the core, and stops when it stops. First, though, a transfer is two calls, and our service can die between them.

## Step 2: Move money without losing it halfway {#both-sides}

The service takes 250 from the joint account, then crashes. The joint account has 250. Savings still has 1,000. The other 250 is nowhere.

> Think first: The service takes 250 from the joint account, then crashes. How do we make sure a transfer never stops halfway?

Swapping the two calls doesn't help. If we add 250 to savings first and then crash, we've made 250 out of nothing. A job could find half-finished transfers later. But the 250 is missing until it runs, and the job can crash too.

The core gives us something better. One posting can hold several entries, so we send both sides at once.

```json
{
  "entries": [
    {"account": "joint",         "amount": -250},
    {"account": "priya-savings", "amount":  250}
  ]
}
```

{{figure: half-moved}}

The core refuses a set of entries that doesn't add up to zero. And it saves them in one database transaction: a group of changes that all happen, or none do. So both entries are there, or neither is.

Writing every movement as entries that add up to zero is **double-entry bookkeeping**. Entries are added and never edited. So every balance can be explained line by line, and a mistake is fixed with a new, opposite posting.

This works because both accounts are in the same core. Go deeper takes the case where they aren't.

The posting is whole now. But nobody has checked that the money is there.

## Step 3: Stop two devices spending the same money {#one-judge}

The joint account has 500. Priya moves 250 and Tom moves 300, at the same moment. That's 50 more than there is.

> Think first: Priya's phone moves 250 and Tom's laptop moves 300, at the same moment, from 500. Where should the check be made?

Say our service checks the balance and then posts, as in {{fig:two-devices}}. It reads 500 for Priya, and 500 for Tom. Both look fine, so it posts both. The core does what it's told, and the account ends at minus 50.

{{figure: two-devices}}

There's a gap between reading and acting, and the other device slipped into it. That's a **race condition**: the result depends on which request gets there first.

| Option | Verdict |
|---|---|
| Lock the account in our service while we check and post | Breaks: a cash machine goes straight to the core, and never sees our lock |
| Read the balance once more just before posting | Breaks: the gap is shorter, and still there |
| Let the core check and post in one step | Our pick |

So the check must happen in the same step as the change, in the one place every change passes. That's the core. Our posting now says "only if at least 250 is available". The core holds the account while it checks and posts, so nothing can change it in between. The next posting waits its turn.

{{figure: taking-turns}}

Priya's posting gets there first and leaves 250. Tom's 300 is checked against that, and refused. Had his come first, hers would have been refused. Either way, the money is spent once.

The cost is that only the core can say yes, so we can never promise a transfer on our own. And every screen still asks the core, and payday is coming.

## Step 4: Show balances on payday {#own-copy}

On payday, drawing screens alone would send the core {{core_reads}}. It takes {{core_limit}}.

> Think first: Payday screens would send the core more than three times what it takes. Which of our calls really have to reach it?

{{figure: payday-load}}

We've been treating two jobs as one. Deciding about money must be right, and it's rare: {{money_calls}}. Showing a balance is common, and may be a few seconds old. So deciding stays with the core, and showing moves out.

| Option | Verdict |
|---|---|
| Keep each answer from the core for a minute, and reuse it | Breaks: people open the app about three times a day, so there's almost never a fresh answer to reuse |
| Ask the bank for a bigger core | Works at a cost: it takes months, and screens still die when the core stops |
| Keep our own copy, fed by the core's messages | Our pick |

The core sends out a message for every change to an account. That stream of messages is called a feed. A small program of ours, the feed reader, applies each message to a copy of the accounts in our own database. Screens read the copy, and never call the core.

{{figure: copy-feed}}

{{fig:copy-feed}} follows another customer, Ana, at a cash machine. Each message carries the change, the balance after it, and a number. So the copy hears about cards and cash machines too, and each change becomes a line in the recent activity. If a message comes twice, or late, its number is too old, and it never overwrites a newer balance.

A copy kept only for showing is a **read model**. One rule keeps it safe: no transfer is ever decided from it. If we did, we could approve money that a cash machine paid out a second ago.

One database is enough for this, with a second ready to take over. Each read finds one customer's few rows by their id. And the feed writes {{feed_changes}}, with every card payment and cash withdrawal in it. A database takes both easily.

The feed comes in several parts, each with its own accounts and its own feed reader. Inside a part, everything arrives in order.

The cost is that the copy is about {{feed_lag}} behind, and more when the core struggles. We can tell how far. The core's tick comes down every part each second, in order with the changes, and carries the core's time. When the last tick from an account's part is more than {{stale_after}} old, the screen says "as of 9:02".

Screens now survive a slow core. A transfer still has to ask it, and may get no answer.

## Step 5: Ask again after no answer {#same-reference}

Priya's posting goes to the core. After {{core_timeout}}, there's no answer, and we stop waiting.

> Think first: The core didn't answer. Did Priya's 250 move or not, and what do we do next?

We can't know. {{fig:no-answer}} shows the two cases. Either the posting never arrived, or the money moved and the reply was lost. From our side they look the same.

{{figure: no-answer}}

If we tell her it failed, she tries again, and 500 may leave the account in all. We could read the balance to find out. But a card payment can change the balance too, and the first try may still be on its way.

So make asking twice harmless. When Priya opens the confirm screen, her app makes a random id for this one transfer. It sends the same id with every try. This is an **idempotency key**: an id for one request, so that a repeat changes nothing.

Our service puts that id on the posting as its reference, together with her customer id. The core keeps the first answer it gave to each reference, yes or no. When the same reference comes again, it moves nothing and gives that answer again.

{{figure: ask-twice}}

In {{fig:ask-twice}}, the first try moved the 250, and the second only hears about it. With a new reference, the second would have taken the last 250 too.

If a reference comes back with a different amount, it's refused. If Priya really wants to move 250 twice, she opens a new confirm screen, and that makes a new id.

The cost is that we lean on the core keeping references. Some older ones don't, and Go deeper says what to do then.

Asking again is safe now. But who asks, if Priya's phone is back in her pocket?

## Step 6: Keep a transfer when the core is down {#save-first}

The core is down for half an hour. Priya taps Move, waits, and puts her phone away. Her transfer exists only in the memory of one server, and that server has given up on it.

> Think first: The core is down and Priya taps Move. What do we do with her transfer, and what does her phone say?

| Option | Verdict |
|---|---|
| Refuse transfers while the core is down | Works at a cost: the money is safe, but we were asked to take requests |
| Approve it from our copy, and post it later | Breaks: a card may have spent the money already, and we've said "Done" |
| Save it, and keep asking until there's an answer | Our pick |

Save the transfer before asking the core. The service writes one row in our database: her reference, the two accounts, 250, and the state *pending*. A **pending state** means taken, and not yet decided. Her reference is unique in that table, so a second tap finds the first row and makes no new one.

Workers do the asking. A worker is a program that takes waiting rows and does the job each one describes. It posts the transfer to the core, and asks again until the answer is yes or no.

{{figure: transfer-states}}

The service watches the row for up to {{core_timeout}}. On a good day the core answers well inside that, and she sees "Done". On a bad day she sees "In progress. We'll tell you when it's done".

{{figure: outage-tap}}

When the row gets its answer later, a small program called the notifier messages her, and marks the row as told. If it dies in between, she hears twice, which does no harm.

What if a worker dies? A worker only claims a row for {{claim_time}}, by the database's clock.

```sql
-- claim the oldest waiting row that no live worker holds
UPDATE transfers
SET claimed_until = now() + interval '30 seconds'
WHERE id = (SELECT id FROM transfers
            WHERE state = 'pending' AND claimed_until < now()
            ORDER BY id LIMIT 1
            FOR UPDATE SKIP LOCKED)
RETURNING *;
```

A new row's `claimed_until` is the time it was saved, so it can be claimed at once. `SKIP LOCKED` passes over a row that another worker is claiming at this moment. Step 10's bills add their own states to the query.

If the worker dies, the claim runs out, and another one picks up the row. One call takes {{core_timeout}} at most, so a live worker is done long before that. And if two ever hold the same row, both send the same reference. The money moves once, and both hear the same answer.

The cost is that "taken" isn't "done". The core can still say no an hour later. So the app must never show the two alike.

One thing still looks wrong. The row says 250 is pending, and her balance says 500.

## Step 7: Show money that's on its way {#on-its-way}

Priya has moved 250, and her screen still shows 500. She thinks it didn't work, and starts again. That's a new reference, so the core rightly takes another 250.

> Think first: Priya's transfer is saved and the core hasn't answered. Her copy says 500. What should her screen say, and until when?

Show both things we know: what the core last said, and what we've asked it to do. Her balance is the copy, less any outgoing transfer that the copy doesn't include yet. So she sees 250, and under it a line: "250 on its way to savings".

Someone who has just made a change now sees it on the next screen. That promise is called **read-your-writes**.

We work this out when the screen is drawn. We don't change the copy itself, because the core's next message would set it back. And we don't add 250 to her savings, since the core may still say no.

When do we stop taking it off? Not at the core's yes. {{fig:shown-balance}} shows why.

{{figure: shown-balance}}

The core says yes at 9:00:02, but its message only reaches our copy at 9:00:04. If we stopped at the yes, her screen would jump back to 500 for about {{feed_lag}}.

So we stop when the copy itself has the change. The core's message for the joint account carries Priya's reference. In one transaction, the feed reader updates the copy and marks her transfer as shown. The copy goes down by 250 at the moment we stop taking 250 off, and she sees 250 all the way through.

Now and then a message is lost, and we read the account from the core again. That balance is 250, with her transfer already in it. If her transfer isn't marked, we'd take off another 250 and show 0.

But the core also gives us the account's recent lines, each with its reference. So the same transaction marks every transfer among them as shown.

If the core says no, we stop at once. She sees 500 again, with the reason.

The cost is that this number is our best knowledge, not a promise. The core still decides.

That answers the problem from the start. Her phone shows 250, a line that says 250 is on its way, and "We'll tell you when it's done".

One waiting transfer is fine. After half an hour of a silent core, there are a great many.

## Step 8: Let a slow core catch up {#catch-up}

The core was down for {{outage}} on payday. Now it's back, and {{backlog}} are waiting.

> Think first: The core has been down for {{outage}} and comes back. {{backlog}} are waiting. How do we send them?

We have enough workers for a slow day, when the core may hold each call for the full {{core_timeout}}. To keep up with payday's transfers even then, {{held_open}} must be open at once.

But a core that's well again answers in {{core_ms}}. The same workers, with no lack of rows to send, now make {{rebound}}. The core takes {{core_limit}}. It slows down, calls time out, each is sent again, and the core goes down again.

{{figure: after-outage}}

| Option | Verdict |
|---|---|
| Let every worker send as fast as it can | Breaks: enough workers for a slow core are too many for a quick one |
| Make each transfer wait longer after each try | Works at a cost: it spreads out the retries, but the total still grows with the number waiting |
| Limit all the calls, at one door | Our pick |

So put one door in front of the core. Every call we make goes through a core gateway, and it holds two limits.

- At most {{call_cap}} in flight, meaning sent and not yet answered. At the usual speed, that's {{capped_rate}}.
- Never more than {{core_limit}}, however fast the core answers.

The first limit saves a slow core. When each call takes ten times as long, the same {{call_cap}} in flight send a tenth as many.

It isn't enough alone. A place is free again as soon as its call is answered. If the core answers every call with an instant error, the same {{call_cap}} places can send many thousands of calls a second. The second limit stops that.

{{call_cap}} uses half of what the core takes, and leaves half for the day our guess is wrong. New transfers go on arriving, and the rest of the room clears the waiting ones in about {{catch_up}}.

A worker claims a row only when the gateway has room for it, so no claim runs out in line.

The gateway also watches for silence. After a run of calls with no answer, it stops sending, and lets one waiting transfer through every few seconds, to see. When that one is answered, it opens up a little at a time. This is a **circuit breaker**.

{{figure: one-door}}

While it's stopped, a tap goes straight to "In progress".

The cost is that we no longer keep up on a slow day. If the core holds each call for {{core_timeout}}, {{call_cap}} in flight send only {{slow_rate}}. More than that arrive, so the queue grows until the core is quick again. Meanwhile the app says "In progress".

We accept that. More calls would only slow the core further, and cards need it too.

After an outage, a new transfer also waits minutes behind the older ones. And the gateway runs as several copies, each with its share of both limits. Losing one makes us slower until it's back.

Moving money between her own accounts is solid now. Bills send it to someone else.

## Step 9: Choose who can be paid {#payees}

Tom saves City Power as a payee, so that he can pay it each month. Now someone gets into his session. They quietly change City Power's account number to their own, and his next bill goes to them.

> Think first: Someone gets into Tom's session and changes City Power's account number. What stops the next bill going to them?

Payees are ours to keep, since the core only knows accounts. A saved payee is a row in our database: its owner, a name and an account number.

The session has already passed the password check, so it proves nothing new. Adding a payee, or changing its number, needs a second proof at that moment. An approval service sends the name and the number to Tom's registered phone, and he approves them there. Asking for one more proof at a risky moment is **step-up authentication**.

We could ask on every bill. But people who approve all day stop reading what they approve.

A true change is a problem too. City Power moves to a new account, and Tom approves the new number. A bill he made yesterday is still waiting. Which number does it use?

{{figure: payee-versions}}

So an account number is never edited in place. A change makes a new version of the payee, and each bill points at the version it was made with. In {{fig:payee-versions}}, the waiting bill still goes to the number that Tom saw when he tapped Pay. A bill already on its way can't be redirected, by a thief or by accident.

The cost is one more tap the first time Tom pays someone. And a caller who says they're the bank can still trick him into approving. So many banks also hold a new payee's first large payment for a while.

We know who to pay. But City Power's account is at another bank, out of our core's reach.

## Step 10: Pay a bill at another bank {#pay-a-bill}

By Monday the salary of 2,000 has landed, and the joint account has 2,250. Tom's waiting bill goes out now: 120 to City Power, made before its number changed. The core can take the 120. Only the payments network can deliver it.

> Think first: The core can take Tom's 120 and the network can deliver it, but no transaction covers both. In what order, and what if the network says no?

The network may say no, too, hours later.

| Option | Verdict |
|---|---|
| Send the bill first, then take the money | Breaks: the money may be spent by then, and the bill is already paid |
| Take the money, and put it back if there's no answer in a minute | Breaks: the network may have paid, so the 120 is in two places |
| Hold the 120 in the joint account, and take it when the network says yes | Works at a cost: a hold runs out after a set time, and a slow network can answer later than that |
| Take it, send it, and put it back only on a clear no | Our pick |

Split the bill into steps, each whole on its own.

1. One posting moves 120 from the joint account to an account of the bank's own, called Bills on the way.
2. A worker sends the bill to the network, with the bill's own reference.
3. If the network says yes, a second posting moves the 120 on, to the settlement account. That's the one the bank pays the network from.
4. If it says no, a posting moves the 120 back to the joint account.

This is a **saga**: a job split into steps, with a way back if a later one fails. The way back is called a **compensation**. It's a new posting, and nothing is deleted. Tom saw the money leave, so he sees it return.

{{figure: bill-steps}}

The network refuses this one, because City Power's old account is closed. {{fig:bill-money}} follows the money. At every moment, the 120 is in an account we can name.

{{figure: bill-money}}

The bill is a row, like a transfer, and workers move it on from state to state. Each step has its own reference, and the network keeps references as the core does. So any step can be sent again. When an answer takes hours, the worker asks again later with the same reference.

Now and then a network says yes, then sends the money back days later. That's one more posting, from the settlement account to the joint account, and Tom sees why.

The cost is that Tom's 120 is out of his account while the network thinks, sometimes for hours. He sees "On its way". And silence isn't a no: the network may have paid, and its answer got lost. So a bill that's never answered would stay on its way for ever.

## Step 11: Check every cent each night {#nightly-check}

Two things go quietly wrong on Monday. Tom also pays 60 to River Water, and the network never answers. And Priya takes 50 from her savings at a cash machine, but that message never reaches our copy. Our copy says 1,250, and the core says 1,200.

> Think first: The network never answered Tom's 60 to River Water, and one message never reached our copy. Nothing crashed. How do we find out?

A retry only helps where we know something is missing. Comparing our copy with our own transfers won't help either. Priya's 50 was never one of our transfers, so it's missing from both.

So compare records that were made separately. Each night the core gives us a file of the day's postings and closing balances. The network gives us one of the bills it paid and refused.

A job pairs their lines with our rows by reference, and compares the amounts. This is **reconciliation**.

{{figure: night-pairs}}

Lines that match are finished. The few left over each have a rule.

- The network's file says that River Water was paid. So the bill becomes paid, and the 60 moves on from Bills on the way.
- A bill in no file has to wait. One sent just before midnight may be in tomorrow's. If that file lacks it too, a person asks the network. No money goes back on a guess.
- The core closed Priya's savings at 1,200. The last line our copy has for that day says 1,250. So the check marks the account, and the feed reader reads it from the core again.

One total checks the rest: the core's closing balance for Bills on the way. It must equal the bills that were taken, and neither moved on nor put back, by the close.

We work that out from the references in the core's files, not from our rows, which have changed since. River Water's 60 is still in it, because that money moves on after the close. If the total is off by even one cent, someone looks.

The cost is time. A quiet fault can last a day, and a few leftovers need a person.

## The final design {#final}

{{figure: map}}

Three flows run through it. The first is Priya's transfer on a good day.

{{figure: flow-transfer}}

The second is how that change comes back to her screen.

{{figure: flow-screen}}

The third is a bill that goes through. Tom pays City Power again, this time at its new number.

{{figure: flow-bill}}

Each kind of data has one owner. The core has the last word on money. Our database has it on what was asked, and on who may be paid.

{{figure: stores}}

## In the interview {#interview}

Say early that the core decides about money, and that you'll only ask it, remember what you asked, or show what it said. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the core can do, and what "right" means |
| 9 | Steps 1 to 3: a thin service, one posting, the check inside the core |
| 7 | Step 4: payday, and a copy for screens only |
| 13 | Steps 5 to 8: no answer, saved transfers, what she sees, catching up |
| 10 | Steps 9 to 11: payees, a bill that's refused, the nightly check |

Do one sum early: payday's screens against what the core takes. Expect a push on one of these. Go deeper answers each.

- What if the core keeps no references?
- Can Priya cancel a transfer that's waiting?
- What if the feed skips a message?
- Could we say yes to small payments while the core is down?
- What if your own database fails?

What each level should show:

{{levels}}

## Recap {#recap}

The core decides about money. Everything we added has one of three plain jobs.

- Ask the core: one posting with both sides, one reference for every try, one door with two limits.
- Remember what was asked: pending rows, payees with versions, and bills that move in steps.
- Show what it last said: a copy for screens, less what's on its way.

And each night, we check all of it against files that others made.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When the core doesn't check references {#old-core}

Some older cores store a reference and never check it, so a second posting moves the money again. We must not resend until we know the first try failed.

{{figure: look-up-first}}

One worker sends the transfer. It marks the row as sent before it calls, and it may only call while its claim on the row lasts, which is {{claim_time}}.

After silence, or if that worker dies, the next one waits for the claim to end, and then for the longest a call can live inside the core. The bank must tell us that time. In {{fig:look-up-first}}, it's two minutes. Then it looks for our reference in all the account's lines since the send.

If it's there, the transfer is done. If it isn't, we may send again. If the core can't show us every line since then, we leave it to the night's file.

One gap is left. A worker can check its claim, stall, and call too late. A "not after" time on the posting closes the gap, if the core enforces it. If not, a small risk of moving the money twice remains, and the nightly check finds it.

Even a good core deletes its old references, perhaps after a few months. So a row older than that is looked up, and never sent again.

### Waiting transfers, their order and cancelling {#waiting-order}

Priya moves money into the joint account, then pays City Power with it. If the bill goes first, it's refused for lack of money. So order matters, but only between rows that share an account.

{{figure: in-order}}

A worker skips a row while an older one that touches either of its accounts still waits for the core's first answer. After that, the older row holds up nothing. So a bill that's been taken can wait hours for the network, and the joint account carries on. Ana's transfer isn't held up.

Can Priya cancel? Only while no try was ever sent. Once a posting is out, silence may mean yes. After that, she can only move the money back.

So both the claim and the cancel are updates with a condition. The claim sets the time of the first try, unless the row is cancelled. The cancel works only if no first try is set. The database runs them in turn, so just one wins.

### Filling the copy, and a feed that skips {#feed-gaps}

The copy starts from the night's file. It holds every account's closing balance, and the number of its last message. From there, the feed reader applies every message with a higher number.

{{figure: feed-numbers}}

When 45 arrives after 43, one is missing. The feed reader doesn't guess. It reads that account from the core again, through the gateway, and gets the balance, the recent lines and the number of the last message.

Some of our open transfers are among those lines, so they're marked as shown, together with the new balance. If a message turns up later, its number is too old to change the balance, but it still marks its transfer.

Two cases are left for the nightly check. If the last message of the day is lost, no later number shows the gap. And a transfer's line may be too old to be among the recent ones. So once the copy agrees with the core, the check also marks as shown every transfer in the day's file.

### When savings lives in another core {#two-cores}

After two banks merge, the joint account can be in one core and savings in another. One posting can't hold both sides.

{{figure: across-cores}}

Use a bill's steps. First, 250 moves from the joint account to On the way, an account in the first core. Then the second core adds 250 to savings, from an account of its own that mirrors it. On a clear no from the second core, the first step is put back.

The nightly check makes sure that the two On the way accounts cancel out.

Why not one transaction across both? That's **two-phase commit**: both cores lock their accounts, and hold the locks until both agree. If one goes silent halfway, the other's account stays locked, and nobody can use a card on it.

### Saying yes while the core is down {#stand-in}

Some banks let small payments through while the core is silent, and cards often work this way. It's called **stand-in processing**.

We'd decide from an old balance, so sometimes the money won't be there. The bank then lends it, or loses it. So each customer has a small limit until the core is back, and we keep the running total in our own database. Afterwards, the payment is posted without the "only if" condition, since it has already happened.

That risk is the bank's to take. In an interview, name it, say who bears the loss, and ask.

### When our own database fails {#own-database}

We told Priya that her transfer was taken. That must still be true if the database dies a second later. So we run a **synchronous standby**: a second database, in another building, that has each change before we say it's saved. Each save is a little slower for it.

If the only standby died, saves would stop. So we run two, and a save counts once either has it. With both gone, we take no transfers until one is back.

When the main one dies, it's shut out first, so that it can't take more writes, and then the standby with the newest changes takes over. For that minute, the app says it can't take transfers. If she taps again afterwards, the reference is the same, so nothing moves twice.

Don't let screens read a copy of our database that runs late. Her transfer might not be in it yet, and she'd see 500 again.

If everything is lost, the copy can be filled again from the core. Nobody else has our transfers, bills and payees. So those are also backed up as they change, to another region.

### Who may see what, and proving it later {#who-did-what}

A joint owner can be removed from an account. If we only checked at sign-in, they could go on moving money until they signed out. So the service checks the owners on every request, in our copy. The core's messages carry changes of owner too, so a removal usually counts within seconds.

That's the one thing we decide from the copy, and an old copy can be wrong. So when the copy is more than {{stale_after}} behind, we still save the transfer, but the worker reads the owners from the core before it posts.

Months later, Tom may say that he never paid a bill. So each request adds a line to an **audit log**, a record that only grows. It holds who asked, from which device, how it was approved, and what the core answered.

The log is written in the same transaction as the row it describes, so neither exists alone. But whoever runs our database could edit it there. So each line is also copied to a write-once store, which refuses changes and deletes, and which another team runs.

### What breaks first at ten times the size {#growth}

Transfers and bills would need {{grown_calls}}. Our own gateway stops them first: {{call_cap}} in flight send {{capped_rate}}. So that limit has to rise, to at least {{grown_open}} in flight.

That's everything the core allows, with no room for a retry or a backlog. A paid bill's last posting can move to the quiet hours, since no customer waits for it. Beyond that, only the bank can raise the core's limit. Until then, transfers queue.

Screens are easier. The copy is ours, so we can split it over several databases. Split by account, not by customer: a joint account has two customers, and would have to be kept twice.
