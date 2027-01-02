## The question {#question}

Build a network that moves money between bank accounts in seconds. A person types a phone number, or a name such as kabir@pico, and sends. There are hundreds of banks and millions of people. A payment must never be taken without arriving, and a retry must never move money twice.

{{figure: question}}

Here's one problem to keep in mind. Meera owes Kabir 50 for a concert ticket, and she has just paid him. Her bank says 50 has left her account. Kabir's phone shows nothing.

Where is the 50? Should she pay again? Steps 6 and 7 answer it.

## What we're building {#scope}

Ask before you design. What surprises most people is how little we control.

| You ask | They say |
|---|---|
| Do we hold anyone's money? | No. The banks keep the accounts. You run the network between them, and write the rules they follow. |
| What can we ask of a bank? | Anything you put in the rules: messages to take money, give money, and give it back. You can't see inside a bank or change its books. |
| Who says a payment may go ahead? | The payer's bank. It checks her secret PIN and her balance. Her app may belong to another company. |
| How long may a person wait? | Most payments finish in a few seconds. After {{app_wait}}, tell them something true, even if it isn't final. |
| May a payment stay open for longer? | Yes, if we say so plainly, and if it always ends by noon the next day. |
| When do the banks pay each other? | Once a day, after midnight, from the accounts they hold at the central bank. |

So we're building four things:

- a way to send money to a name or a phone number;
- a promise that money taken from one person reaches the other, or comes back;
- a true answer for the payer at every moment;
- a sum, each night, of what each bank owes.

One silent bank mustn't stop payments between the others. And a dead machine, or a building without power, never loses a decision we've made.

We're not scoring payments for fraud, opening accounts, or setting a PIN for the first time.

We follow one payment all the way, and call it P1. Meera banks with Lotus and has 200. Kabir banks with Cedar and has 30.

Together that's 230, and it must still be 230 when P1 is over. Any other total means we lost money, or made some.

## The numbers that matter {#numbers}

Three numbers shape this design. Our starting point is {{payments_per_day}}, between {{banks}}.

The first is {{peak_payments}}, the rate at the busiest time of day. Everything in the middle is sized for it, with room to spare.

The second is {{peak_saves}}, since we write each payment down several times. Step 4 says why. One database takes about {{db_saves}}, so one isn't enough.

The third is {{stuck_outage}}. That many would leave one account and not reach the other, if one large bank went silent for {{outage}} at the busiest time. So we need a way to stop before the money is taken.

{{all-numbers}}

## Step 1: Move money between two banks {#two-banks}

Meera wants to send Kabir 50. Her account is in Lotus's books and his is in Cedar's, and neither bank can touch the other's books.

> Think first: Meera's money is in one bank's books and Kabir's is in another's. What's the least we can build to move 50, and which bank do we ask first?

Put a **payment switch** in the middle: a service that every bank connects to once, and that passes payments between them. We run it. To **debit** an account is to take money out, and to **credit** it is to put money in.

1. Meera's app asks the switch to send 50 to Kabir.
2. The switch asks Lotus to debit Meera. Her PIN goes along, and only Lotus can read it.
3. Lotus says yes, so the switch asks Cedar to credit Kabir.
4. Cedar says yes, and the switch tells the app.

{{figure: bank-books@credited}}

{{fig:bank-books}} shows both books. No money has crossed between the banks yet. Each one changed its own book, so Lotus is still holding 50 that it now owes Cedar. Step 11 settles that.

| Option | Verdict |
|---|---|
| Connect every bank to every other bank | Works at a cost: {{banks}} need {{bank_pairs}}. After a failure, two banks argue, and nobody in the middle saw both halves |
| Credit Kabir first, then debit Meera | Breaks: Lotus may say she has only 20, and Kabir may have spent the 50 by then |
| One switch: debit first, then credit | Our pick |

Lotus goes first because only Lotus knows whether she has the money.

The cost is that every payment in the country now needs the switch, so it must not stop. And between the two messages, the 50 is in neither account. Remember that gap. Most of this design is about it.

There's a smaller problem first. Meera had to know Kabir's bank and his account number.

## Step 2: Pay a name instead of an account number {#address}

Meera knows Kabir's phone number, or his address, kabir@pico. She doesn't know his bank. And he'd rather not hand out his account number.

> Think first: All Meera has is kabir@pico. How does the switch find his account?

A **payment address** is a name that leads to an account. The part after the @ says who keeps it. Pico is the payment app Kabir uses, and Pico knows that "kabir" means his account at Cedar.

{{figure: lookup}}

The switch could keep every address and account itself. But then every account number in the country sits in one place, and every change must reach it.

So for addresses, the switch keeps only a short list: which app owns which ending. A phone number has no ending, so numbers need a longer list: each one, with the address its owner chose.

The name on the screen matters. It's the last moment when a typing mistake costs nothing, so Meera reads "Kabir Rao" before she pays.

But that name came from one request, and Pay will be another. What if Kabir changes banks in between?

So with the name, the switch sends a sealed slip that holds his account. Her app can't read or change it, and sends it back with the payment. The switch opens it and saves that account with the payment, so the money goes to the account behind the name she read.

There are two costs. If Pico is down, nobody can pay a Pico address, though no money has moved. And a lookup shows a person's name, so each app may make only so many. Otherwise somebody could walk through every phone number in the country.

So far, every message got its answer. Now we start losing them.

## Step 3: Ask again without taking the money twice {#same-id}

Lotus takes 50, and its answer is lost on the way. The switch hears nothing, so it asks again. Lotus takes another 50.

{{figure: lost-answer@again}}

Meera has 100 left, and Kabir will get 50. Together that's 50 short.

> Think first: Lotus took the 50, and its answer got lost. The switch has to ask again. How do we stop a second 50 going?

Never asking twice won't do. If the first message was the one that got lost, the payment stops for good. From the switch, the two cases look exactly alike.

Lotus can't guess either. Two debits for 50, a minute apart, may be two tickets.

So give the payment an id before anything is sent. An id that makes a repeat harmless is an **idempotency key**. Meera's app makes P1, a long random id, when she opens the payment. Two taps on Pay carry the same one, and so does every message after that.

> Know first: a **transaction** is a group of changes that a database saves all together or not at all.

Lotus saves a note, "P1, debit: yes", in the same transaction that takes the 50. When P1's debit comes again, Lotus finds its note, takes nothing, and repeats its first answer.

{{figure: same-note}}

Cedar does the same with credits. A "no" is saved and repeated too. But "busy, try later" isn't an answer, so it isn't saved.

Could the switch make the id instead? Then two taps on a slow phone would reach it as two requests, and get two ids.

The cost falls on the banks. Each keeps a note for every payment, for longer than anyone could still ask about it. So each bank must pass our tests before it joins.

Asking again is now safe. But somebody has to be alive to ask.

## Step 4: Remember a payment when a server dies {#save-first}

The switch is many servers, and any of them can take any payment. One asks Lotus for the 50. Lotus says yes, and the server dies as it reads the answer.

Nobody asks Cedar. Meera has 150, Kabir has 30, and no machine in the switch knows that 50 is missing.

> Think first: The server dies between Lotus's yes and the message to Cedar. What must already be written down, and when?

Keep a row for each payment in a database. And save what we're about to do before we do it.

P1's row says "debiting" before Lotus is asked. When Lotus says yes, the row moves to "crediting", and only then do we ask Cedar. When Cedar says yes, it moves to "paid".

{{figure: states@save-first}}

A fixed set of states, with the only moves allowed between them, is a **state machine**. Each move names the state it leaves:

```sql
-- before Lotus is asked; the id is the table's key, so there's one P1
INSERT INTO payments (id, state, from_bank, to_bank, amount, sealed_pin)
VALUES ('P1', 'debiting', 'Lotus', 'Cedar', 50, :sealed_pin);

-- Lotus said yes, and Cedar hasn't been asked yet
UPDATE payments SET state = 'crediting', sealed_pin = NULL
WHERE id = 'P1' AND state = 'debiting';
```

{{figure: payment-row@answered}}

Look at what the row does for us.

- *A server dies.* The row says what comes next, and holds all it takes, even the PIN, sealed so that only Lotus can read it. Each row also has a time for its next try. When that passes, another server claims the row by moving the time on, and sends the message again.
- *Two servers work on P1.* Both try to move it from "debiting" to "crediting". One succeeds. The other changes no row, so it stops.
- *Meera taps twice.* Two servers try to insert P1. The second insert fails, and that tap is shown the first one's state.

Saving after the message would be too late. If a server dies in between, Cedar has been asked, and our row says it hasn't.

The cost is that we save each payment {{saves_per_payment}}, and the payment waits for each save.

A server can always carry on now. But carry on to what, when a bank stops answering?

## Step 5: Call off a payment when her bank goes silent {#call-off}

Lotus doesn't answer P1's debit, however often we ask. Did it take the 50 or not? Meera is staring at her phone.

> Think first: Lotus won't answer. Maybe it took the 50, maybe it didn't. What can we send that's right either way?

Start with what feels natural. Ask Lotus "do you have P1?", and close the payment if it says no.

{{figure: late-debit}}

The debit was stuck in a slow queue. Lotus told the truth, and a second later it took 50 for a payment we'd closed.

So don't ask. Tell.

A **reversal** is a message that undoes a debit. If Lotus took P1's money, it gives it back. If it didn't, it writes P1 down as called off, and refuses it when it turns up.

{{figure: late-debit-refused}}

Lotus does the check and the note in one transaction, so a debit can't slip in between. Meera keeps her 200 in both cases.

We wait {{debit_wait}} before we call it off. That's well past a bank's normal answer, and well inside the {{app_wait}} after which Meera's screen must say something.

Then the row moves from "debiting" to "reversing". We repeat the reversal until Lotus confirms it, and the row ends at "failed".

{{figure: states@call-off}}

We only send a credit for a row at "crediting". So once the row says "reversing", Kabir can't get this payment, and we can tell Meera "failed" before Lotus has said a word. A late yes from Lotus changes nothing, because the row has left "debiting".

The cost is that we call off some payments Lotus would have finished a moment later. And if Lotus is down and did take the 50, it comes back only when Lotus does.

All this works because Kabir has nothing yet. What if the silent bank is his?

## Step 6: Hold on when his bank goes silent {#no-return}

This is the problem from the start. Lotus took the 50. We asked Cedar to credit Kabir, and there's no answer.

> Think first: This time Lotus said yes, and it's Cedar that's silent. Can we call the payment off as before?

Try it on the two cases that look alike to us. In one, the credit never reached Cedar. In the other, Cedar paid Kabir, and only its answer was lost.

{{figure: two-cases@given-back}}

Give Meera her 50 back, and the first case is right again. The second comes to 280. We've made 50 from nothing.

Calling P1 paid fails the other way: in the first case, Kabir has nothing.

So a payment has a point of no return: the save that moves it to "crediting". Before that save, we can call it off on our own. After it, Kabir may have the money and may have spent it, so only Cedar can say.

{{figure: states@no-return}}

So we don't guess. The row stays at "crediting", and we send Cedar the same credit with the same id. We wait a second between tries, then two, then four, up to a minute, so a struggling bank isn't flooded.

{{figure: two-cases@sent-again}}

It's right in both cases, whatever Cedar says:

- *Cedar says yes.* It paid him now, or long ago. The row moves to "paid".
- *Cedar says a definite no,* such as "account closed". Nothing was credited, so the row moves to "reversing", and Meera gets her 50 back.
- *Cedar says nothing at all.* We hold on. By noon the next day, step 12 decides it from the banks' own records.

Two banks each make a small change of their own, and the first has an undo. That chain, in place of one big transaction across both, is a **saga**.

The cost is the wait. While Cedar is silent, Meera's 50 is in neither account, and nobody can spend it.

But we can now answer the first question. Where is the 50? Lotus has taken it, and P1's row says it's owed to Kabir. Now somebody has to tell Meera.

## Step 7: Tell Meera what happened {#tell-her}

Meera taps Pay, and her train enters a tunnel. She sees a spinner, and a message from her bank that 50 has left. So she opens another app to pay again. That's a new payment with a new id, and nothing we've built would stop it.

> Think first: Meera's phone lost the answer. What should her screen say, and who decides?

"Something went wrong, please try again" is the worst thing to say here. It sends a second 50.

Every screen must say whether Kabir got it, where her money is, and whether to pay again. And the answers come from P1's row, never from a guess on the phone. There's one screen for each state.

{{figure: phone-screens}}

While the row is at "debiting", we don't know yet whether Lotus took the 50. So that screen doesn't say where the money is, only that we're asking.

Inside the tunnel, the phone can't see the row. So it says only what it knows: "No connection. We can't tell yet, so don't pay again."

Out of the tunnel, the app asks the switch for P1 by its id. The row is still at "crediting" after {{app_wait}}, so her screen says pending. That's the answer to the second question: no, don't pay again. A minute later, Cedar answers, and a notification says paid.

If the switch has no P1, her tap may still be on its way. If we only said "failed", that tap could arrive a minute later and go through. So the switch saves P1 at "failed" before it answers, and the late tap finds that row and is refused.

The cost is that "pending" is true, and not pleasant. People will phone their bank, so its staff must see the same words. And "you'll know by noon tomorrow" is a promise that step 12 has to keep.

Each pending screen is a person waiting on a bank. What if a large bank goes silent, and we keep making more of them?

## Step 8: Stop one silent bank from trapping money {#slow-bank}

Cedar goes silent for {{outage}} at the busiest time. It normally gets {{cedar_rate}}. If we keep debiting people who pay its customers, {{stuck_outage}} leave their accounts and don't arrive.

> Think first: Cedar has gone silent, and {{cedar_rate}} are still being sent to its customers. What should we do with the next one?

Nothing would be lost, since each one waits at "crediting". But that's a crowd who can't reach their money, for payments we could see wouldn't arrive.

| Option | Verdict |
|---|---|
| Take the money now, and credit it when Cedar is back | Works at a cost: {{stuck_outage}} wait, with the money out of reach |
| Run more switch servers | Breaks: Cedar is the one not answering. Just as many people are debited, and still wait |
| Refuse payments to Cedar before the debit | Our pick |

So every switch server keeps a gate in front of each bank. It watches the last few seconds of calls to that bank. A call with no answer after {{call_wait}} counts as unanswered. When most calls do, the gate shuts.

This is a **circuit breaker**: it stops calls to something that isn't answering, until it answers again.

{{figure: gate@testing}}

With Cedar's gate shut, a new payment to or from Cedar is refused before any debit. Meera reads "Kabir's bank isn't answering. Nothing was taken. Try again later." A bank that says "not enough money" has answered, so that never shuts a gate.

The refused payment is saved at "failed" before she's told, as in step 7. Otherwise a late copy of her tap could go through once the gate opens.

The payments already waiting tell us when to open it again. We keep sending their credits, and when Cedar answers them, we let new payments in, a few at first and then more. Testing this way traps nobody new, since these people's money has already left. A bank with nothing waiting gets an empty "are you there?" instead.

{{figure: trapped@gated}}

The cost is the payments already past their debit. The gate takes about {{gate_delay}} to shut: {{call_wait}} before a call counts, and a few more until most have failed. By then {{stuck_gate}} are waiting. A few payments that would have worked are also refused.

A bank that's slow, but not silent, needs one more guard. Go deeper has it.

One bank can't stop the rest now. But can one database keep up with all of them?

## Step 9: Take a whole country's payments {#split}

At the busiest time we get {{peak_payments}}, and we save each one {{saves_per_payment}}. That makes {{peak_saves}}. One database takes about {{db_saves}}.

{{figure: save-load@gap}}

> Think first: One database is far too small for these saves. What do we split the payments by?

Read-only copies wouldn't help, because every copy has to make every save. So split the rows over many databases. Each one is a **shard**: a database that holds its own part of the rows. What decides which part?

| Option | Verdict |
|---|---|
| The bank that gets the money | Breaks: one large bank fills its shard while others sit idle |
| The payer | Works at a cost: her payments sit together, but every later message about P1 must carry her too |
| The payment's id | Our pick |

A hash, a sum that scrambles any id into a number, picks the shard. The same id always gives the same number, so every message about P1 finds its row. And random ids spread evenly.

{{figure: shard-pick}}

Balances live in the banks, not with us, so two payments never touch the same row. No payment ever needs two shards at once, which makes this easier than in most systems.

We keep each database at most half busy, so there's room when one restarts and has to catch up. That makes {{shards}}.

The cost is that a question about many payments must ask every shard. Meera's history doesn't need to: her bank's statement lists every debit, whichever app she used. What each bank owes does need them all, once a day, and step 11 does that.

Each row now lives in one database, in one building.

## Step 10: Keep every decision when a site goes dark {#second-site}

Say each shard has a copy in a second building, a second behind. P1's shard saves "crediting", and we ask Cedar. Then the building loses power.

{{figure: copy-behind}}

The copy takes over, and it never got that last save. It says "debiting", and the time for that has run out. So we reverse P1, after Cedar has paid Kabir. It's 280 again.

> Think first: We lost one second of saves, and made 50 from nothing. What should have happened before we asked Cedar?

The lost save was the one that said "don't reverse this". So a decision should count only once it's in two buildings.

Each shard keeps {{copies}}, in three separate sites. One is the leader, which takes the saves. A save is done when the leader and at least one more copy have it, and only then do we send the message it allows. Waiting for a second copy like this is **synchronous replication**.

{{figure: two-of-three@leader-lost}}

If the leader's site goes dark, the other two pick a new leader: whichever has more of the saves. Any save we acted on is in two of the three sites, so at least one of the two that are left has it.

The old leader may wake up and think it's still in charge. So each election gets a higher number, and the copies refuse a save that carries an old one. A save needs a second copy to count, so the old leader can't decide anything.

If two sites go dark at once, that shard stops. It waits, and never guesses.

The cost is time. A round trip to another site takes about {{site_trip}}, so a whole payment takes {{site_wait}} longer, which nobody will notice.

An election takes a few seconds. Until it's over, that shard's payments stand still, and their screens say "We can't tell yet, so don't pay again."

Between people, every payment now ends the right way. Between the banks, nothing has been paid.

## Step 11: Settle up between the banks {#settle}

Lotus took 50 from Meera and still has it. Cedar gave Kabir 50 of its own. So Lotus owes Cedar 50. Millions of other payments left debts like it, in every direction.

> Think first: After a day of payments, every bank owes every other bank something. What has to move, and how do we work it out?

Take a tiny Monday, with four payments and a third bank, Maple.

{{figure: net@all-day}}

- Lotus sent out 50, and was sent 30 and 40. It should get 20.
- Cedar was sent 50, and sent out 30 and 10. It should get 10.
- Maple sent out 40, and was sent 10. It should pay 30.

{{figure: net@left-over}}

The payments came to 130, and only 30 has to move. Adding debts up in both directions, so that only the difference is paid, is **netting**. Each payment is a minus for one bank and the same plus for another, so all the banks together always come to zero. If they don't, we have a bug, and we stop before any money moves.

Now do it for a whole day.

1. At midnight, each shard saves a mark that says "Monday ends here". A payment that turns paid after the mark belongs to Tuesday. Each payment is in one shard, so one clock decides its day.
2. Each shard adds up its own paid rows, one amount for each bank. A netting job adds the shards together.
3. The central bank keeps an account for every bank. It gets one instruction, with one amount for each, and moves the money. The instruction has an id, so sending it twice moves the money once.

A payment still at "crediting" isn't counted. It may yet come back to Meera, and then no bank owes another for it. It counts on the day it turns paid.

We could move money with every payment instead. But then each bank needs cash ready all day, and the central bank must keep up with {{peak_payments}}.

The cost of netting is trust. For up to a day, banks owe each other money that hasn't moved. Each leaves a deposit at the central bank, and may fall only so far behind. Go deeper covers what happens when one can't pay.

All this trusts our own rows. What if a bank's books say something else?

## Step 12: Compare the books and end what's open {#compare}

Cedar said yes to P1. Then it lost that credit in a crash of its own. Our row says paid, and so does Meera's screen, but Kabir has 30. Nobody will look, because nobody is waiting.

And some payments are still open. Their bank has been silent all night, and we promised an answer by noon.

> Think first: Cedar said yes, then lost the credit. Every screen says paid. How would anyone find out?

Compare the books, every morning. By 6:00, each bank sends a signed file of what it did with Monday's payments, a line for each id. The file ends with its own count of lines and their total. Every message named the day its payment started, so all sides agree which ones are Monday's.

A matching job lays the files beside our rows. Comparing two sides' records line by line, and fixing what differs, is **reconciliation**.

{{figure: three-lists}}

P1 is paid with us and missing at Cedar. So it goes on a list of corrections, and Cedar must credit Kabir, under the same id. It won't be refused as a repeat, because Cedar lost its note along with the credit. And Cedar has had Lotus's 50 since midnight.

P6 is the other way round. His bank paid him, but her bank lost the debit in a crash, so she still has the money. Her bank must take it now, under the same id. If she's already spent it, her bank bears the loss: it said yes, and that yes is why his bank paid.

Totals alone wouldn't do: one credit missing and another made twice leave the total right.

The files also end what's still open. P3 is waiting at "crediting", and it's in his bank's file, so it was paid. P5 was called off, and her bank still has the money, so it's told to give it back. P4 is waiting at "crediting", and it isn't in the file.

Can we give P4's money back? Only if his bank can't credit it a minute later.

So there's a rule. Before a bank writes its file, it closes Monday for good: from then on, it takes no new credit for a Monday payment, only corrections from our list. So "not in the file" is a definite no, and P4 is reversed.

Two details keep that safe.

- *A credit it has already made still gets its saved yes.* The bank looks for its note first, and answers "Monday is closed" only when there's none. We never reverse on that answer alone: the file decides.
- *A file that was cut short doesn't count.* If its lines don't match its own count and total, we ask for it again. Until a whole one comes, we have no file.

If our row and a file differ in the amount, a person looks. And when a fix changes what one bank owes another, it goes into the next night's netting.

If a bank sends no whole file by noon, the rules decide without it. P4 fails, and the payer's money comes back. If that bank had paid the credit after all, the payee keeps it, and the bank bears the loss.

The cost is that a fault is found hours later, not at once. But every payment now has its outcome by noon.

## The final design {#final}

Here's the whole network.

{{figure: map}}

Three flows run through it. The first is a payment where nothing goes wrong.

{{figure: flow-pay}}

The second is the problem from the start, with Cedar silent.

{{figure: flow-silent}}

The third is a day closing.

{{figure: flow-day}}

And here's what each part keeps. Notice what we don't keep: a balance.

{{figure: stores}}

## In the interview {#interview}

Spend your time on one payment going wrong. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who holds the money, what a bank can do, how long a person waits |
| 8 | Steps 1 to 3: the switch, addresses, and an id on every message |
| 13 | Steps 4 to 7: the saved row, each bank going silent, and the screen |
| 11 | Steps 8 to 10: a large bank down, the split, a dark site |
| 8 | Steps 11 and 12: what the banks owe, and comparing the books |

Draw the states early and keep them in view. Nearly every question after that is "what does the row say now?"

Expect a push on one of these. Each is answered here or under Go deeper.

- Why not one transaction across both banks?
- What if a bank can't remember ids?
- How do you know a message really came from Cedar?
- What happens in the first minute after a silent bank wakes up?
- What if a bank can't pay at midnight?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two messages, and let each one go missing.

1. A switch in the middle: debit first, then credit, to a name.
2. An answer is lost: every message carries the payment's id.
3. A server dies: save each move before the message it allows.
4. Her bank is silent: call the payment off, in a way that's right either way.
5. His bank is silent: hold on, and send the same credit again.
6. Her phone is silent: the screen reads the row, and never guesses.
7. A large bank is silent for long: refuse before the debit.
8. More payments than one database takes, and a building without power: many shards, and every save in two sites.
9. The banks' own debts: one amount each at midnight, then compare the books.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Sealed PINs and signed messages {#sealed-pin}

Meera types her PIN in an app that belongs to another company, and it passes through our switch. Neither may read it. So her phone seals it with Lotus's public key: a key anyone can lock with, and only Lotus can open.

{{figure: pin-path}}

P1, the amount and the payee are sealed in with it. Lotus checks that they match the debit it was sent. So nobody on the way can raise the amount, or use the same sealed PIN for another payment.

Lotus counts wrong tries and locks the account after a few. The app is also tied to one phone, so a stolen PIN alone isn't enough. We wipe the sealed PIN from the row once the debit is answered or called off.

A credit needs care too. Anyone who could send Cedar a false "credit Kabir" could make money. So the switch and each bank sign every message with a key only they hold. The other side checks the signature, and drops a message with a bad one.

### Why not one transaction across both banks? {#one-transaction}

The standard way is **two-phase commit**. Ask both banks to get ready, and each locks what it needs. When both are ready, tell both to go ahead.

{{figure: both-wait}}

If the switch dies between the two rounds, both banks are stuck. Neither may go ahead or give up alone. Meera's account stays locked, and with it her other payments.

Our chain never leaves a lock behind, because each bank finishes its own small transaction at once.

Lotus could hold the 50 instead of taking it. But that needs a second message, to take the money or let it go, and that one can get lost too.

### A bank that can't remember ids {#old-bank}

Some banks run software that's decades old and can't save a note with a debit. Put a small service in front of it, run by the bank, with its own database of notes.

There's a gap. The service writes "P1: starting", asks the old system to take 50, and dies before it writes "done". When P1 comes again, it can't tell whether the 50 went.

So every entry it makes in the old system carries P1 in its text. The service searches the account's statement for P1, and then it knows.

The first request may still be on its way, so it waits out the old system's time limit before it searches.

Before a bank joins, we send it repeats, and reversals before debits. It must end with the right balance every time.

### A bank that slows down, and one that wakes up {#waking-bank}

A slow bank is worse than a silent one. Cedar answers everything, but takes two seconds each time. That's inside our {{call_wait}}, so the gate stays open, and calls to Cedar pile up on our servers until there's no room for a call to Maple.

So each bank gets a share of every server's open calls. When Cedar's share is full, new payments to Cedar are refused before the debit. Maple never notices.

Waking up is the other risk. Thousands of credits are waiting, and if they all go at once, Cedar falls over again.

So each waiting payment's next try gets a small random delay, and waiting credits use at most half of Cedar's share. New payments use the rest. They can go in any order, since credits add up to the same balance.

### A bank that can't pay at midnight {#short-bank}

Maple owes 30, and its account at the central bank is empty. Lotus and Cedar have already paid their customers.

So every bank leaves a deposit with the central bank, and gets a limit no higher than that deposit. What it owes may never pass the limit. {{fig:bank-limit}} uses small amounts.

{{figure: bank-limit}}

Maple owes 40, its limit is 45, and a customer tries to send 8. That makes 48, so the payment is refused before the debit. When somebody pays a Maple customer 10, there's room again. If Maple can't pay at midnight, its deposit does.

One counter for all of Maple's payments would be busy, and far from some shards. So each shard holds a part of Maple's limit, and sets the amount aside in the transaction that inserts the payment. A shard that runs low asks the others for some of theirs.

If the payment fails, the move to "failed" gives that amount back, in one transaction too. One that's still open at midnight stays set aside until it ends.

Netting several times a day keeps debts, and so deposits, smaller.

### Adding shards, and keeping years of payments {#more-shards}

If the hash picked one of {{shards}} directly, adding one would move nearly every row. So hash into a few thousand small buckets, and keep a list of which database holds each one. A new database takes some buckets from each of the others.

Buckets move one at a time. The new database copies a bucket's rows while the old one still takes saves. Then saves to that bucket stop for a moment, the list changes, and they go on in the new place. The old one refuses any that still come, so P1 can't change in two places.

A day of rows takes {{day_bytes}}. Once a day's files have been matched and its payments have all ended, its rows are only read, and rarely. Move them to cheaper storage after a few weeks, and keep the ids, so a very late repeat still finds its answer.

### What to watch {#watching}

- **The oldest pending payment for each bank.** It's the first sign of a bank in trouble, and it's what people feel.
- **Calls with no answer, by bank,** and which gates are shut. Page somebody when a large bank's gate shuts.
- **The oldest reversal for each bank.** Each one may be a person's money.
- **The banks' amounts adding to zero** each night. If they don't, nothing is sent to the central bank.
- **The lines that didn't match this morning.** A jump means that a bank, or a change of ours, is broken.
