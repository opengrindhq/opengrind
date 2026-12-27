## The question {#question}

A shop owner would like customers to pay by scanning a code at the till. They use dozens of different banks and wallets. Each payment must reach the shop's account exactly once, and the day's report must match the money that came in. Design the system behind the code.

{{figure: question}}

Here's one problem to keep in mind. Mia has scanned the code in Rosa's cafe and tapped Pay. Her phone says "processing". Rosa's till still says "waiting".

Should Rosa hand over the lattes? Should Mia pay again? Step 6 answers it.

## What we're building {#scope}

Ask before you design. Most of this question's difficulty hides in who does what.

| You ask | They say |
|---|---|
| Who are we, and where does the money land? | The payment company the shops signed up with. Each shop has an account with us, and payments are credited there. |
| Do we connect to every bank and wallet? | No. They share one payment network, which moves money between them. Every app on it reads the same kind of QR code. |
| What does the network send us? | A question before any money moves: "Payment P1, 9.00, for this code. Will you take it?" Then the outcome: settled or cancelled. Saying no costs the customer nothing. |
| What if our answer is late, or we miss the outcome? | No answer in {{answer_deadline}} means it cancels. It repeats an outcome for {{resend_for}}, then stops. We can ask about any payment by its id. A file of all settled payments comes each morning. Every message, and every line of the file, brings back the id in our code. |
| Can two people split one bill? | No. One sale is one payment, for the full amount. |
| What does the shop have at the counter? | A till with a screen and an internet connection. |

So we're building a code for each sale, and a way for the till to hear that it's paid. Each payment is credited once, whatever comes twice, late or never. And a daily report is checked against the money received.

At lunch, {{shops}} make {{peak_sales}} between them. The till should hear within about a second of the money moving. And once we've said yes to a payment, we never forget it, even if a machine dies.

We're not holding customers' money, taking cards or tips, or paying the shop's balance out to another bank.

We follow one cafe through one Monday. Mia and Ben order two lattes, sale 214, for 9.00.

## The numbers that matter {#numbers}

Two numbers shape this design. The rest are there if you want them.

The first is the load on the database at lunch: {{peak_ops}}. That's every sale being saved, plus every till asking how its sale is going. One database takes about {{db_ops}}, so one has room for all the shops. We never have to split the data, and that keeps everything after this simpler.

The second is {{answer_deadline}}, the time the network gives us to say yes or no. Saving a row takes a few thousandths of a second. So we can always save first and answer after, even when the save has to reach two machines.

{{all-numbers}}

## Step 1: Take a payment with a sticker {#sticker}

Customers of dozens of banks and wallets want to pay Rosa by scanning a code. Start with the least that works.

> Think first: What's the least we need so that a customer of any bank can pay Rosa by scanning?

Print one code and stick it on the counter. It holds Rosa's account id with us, written the way every app on the network can read. A code like this, the same for every sale, is a **static code**.

{{figure: two-codes@sticker}}

Mia's app scans the sticker. She types 9.00 and taps Pay. Her bank passes the payment to the network, and the network asks us whether Rosa's account can take 9.00.

We say yes. The network moves the money and tells us it's settled, and we add 9.00 to Rosa's balance.

Behind the sticker, that's one server and one database with a balance for each shop. We could connect to each bank ourselves instead, but that's dozens of connections to build and keep. The network already reaches them all.

Rosa looks at Mia's phone, sees a green tick, and hands over the lattes.

Two things are weak here. Mia types the amount, so she can type 0.90 by mistake. And a green tick on a phone is only a picture.

There's a third, and it shows as soon as the cafe is busy. Two groups stand at the counter, and each owes 9.00. Rosa's list says 9.00 came in at 13:05. Which group has paid?

## Step 2: Give every sale its own code {#per-sale-code}

Two groups owe 9.00, and one 9.00 arrives. The sticker is the same for both, so nothing in the payment says whose it is.

> Think first: Two groups owe 9.00 in the same minute, and one 9.00 arrives. How do we know which sale it pays?

| Option | Verdict |
|---|---|
| Match payments to sales by amount and time | Breaks: both groups owe 9.00 in the same minute |
| Ask the customer to type the sale number | Works at a cost: one more thing to type at a busy counter, and to type wrong |
| Make a code for each sale | Our pick |

So the till asks us for a code. It sends the shop, the sale number and the amount.

```json
{"shop": "rosas-cafe", "sale": 214, "amount": "9.00"}
```

We save that as a payment request: a row marked open, with a long random id. We send the id back, and the till draws a code from it. A code made for one sale is a **dynamic code**.

{{figure: two-codes@per-sale-code}}

Now Mia's app fills in 9.00 by itself, so she can't mistype it. And when the network asks us about her payment, the request's id comes with the question. We find the row and check the amount against the one we saved. We never trust the amount in the code, because anyone can draw a code with the same id and a smaller amount.

If the amounts match, we say yes. When the money has moved, we credit Rosa and mark sale 214 paid.

There's exactly one row for each shop and sale number. The database keeps it that way with a unique rule: it refuses a second row with the same two values.

Say the till loses our reply and sends sale 214 again. It gets that same row back, whatever has happened to it since: the same code if it's still open, or "already paid" if it isn't. A resend never makes a second code to pay.

The cost is that the till now needs a screen and a connection. And we must save a row before anyone can pay.

Our database knows sale 214 is paid. Rosa doesn't. She's still looking at Mia's phone.

## Step 3: Tell the till it's paid {#tell-the-till}

Mia holds up a green tick. It could be from last week, and a screenshot looks the same. Rosa needs the word from us, on her own screen, while Mia is standing there.

> Think first: Our database says sale 214 is paid. How does Rosa find out, and what if the cafe's Wi-Fi drops at that moment?

The till could ask us every second. A code is on the screen for about {{screen_time}}, so at lunch about {{codes_up}} are up at once.

One ask a second for each is {{asks_each_second}}, and one database takes only {{db_ops}}. We'd need extra copies of the data, mostly to answer "not yet".

So turn it around. The till keeps a connection open to us while a code is on its screen. When sale 214 is marked paid, we send "214 is paid" down it, and the till turns green. That's **server push**: the server sends news without being asked.

Many servers hold these connections, and the network's message can reach any of them. So the server that saves "paid" also posts a short notice on a shared channel. It works like a group chat: every server hears each notice, and the one holding Rosa's till passes it on.

Push alone isn't enough. The cafe's Wi-Fi can blink at the wrong moment, as in {{fig:told-or-ask}}, and then the news is gone.

{{figure: told-or-ask}}

So the till also asks. It asks when it reconnects, and every {{till_ask}} while the code is up. At that pace all the tills together make {{till_asks}}, which the database can take.

The push is quick, and the saved row is the truth. That pair comes back twice more: being told is fast but can fail, so there's always a way to ask.

It costs an open connection for each till with a code up. And if a push is lost, Rosa may wait {{till_ask}} longer.

That's one whole sale, when nothing goes wrong. Now the messages start to misbehave.

## Step 4: Credit a repeated message once {#same-message}

The network says "P1 settled". We add 9.00 to Rosa's balance, and our server dies before it replies. The network heard nothing, so it says "P1 settled" again. We add 9.00 again, and two lattes have earned Rosa 18.00.

> Think first: The network tells us "P1 settled" twice, because our first reply got lost. How do we credit it once?

Asking the network not to repeat itself would be worse. It can't tell a lost message from a lost reply. Without the repeat, a lost message is a lost credit.

But a repeat carries the same payment id, P1. So keep more than a balance. Keep a credits table, with a line for each payment, and let a payment id appear in it only once.

> Know first: a **transaction** is a group of changes the database saves all together or not at all. If the server dies halfway, none of them happened.

```sql
-- "P1 settled", in one transaction. Money is stored in whole cents.
BEGIN;
UPDATE accounts SET balance = balance + 900 WHERE shop = 'rosas-cafe';
UPDATE sales SET state = 'paid' WHERE shop = 'rosas-cafe' AND sale = 214;
INSERT INTO credits (payment_id, shop, sale, cents)    -- payment_id is unique
  VALUES ('P1', 'rosas-cafe', 214, 900);
COMMIT;
```

The second time, the database refuses a second P1 line, and the whole transaction is undone. The balance doesn't move. We reply "got it", just as we would have the first time, and the network stops. Doing something twice with the same effect as doing it once is **idempotency**.

{{figure: repeat}}

Two shortcuts fail here. One is to look for P1 first, and credit it if it isn't there. Two copies can reach two servers at once, neither finds P1, and both credit it. The unique rule leaves the decision to the database, which lets one in.

The other is to ignore a second payment of the same amount from the same shop. The next group's two lattes are also 9.00.

It costs a row for every payment, and a check of the rule on every credit.

This catches one payment told twice. It does nothing about two different payments.

## Step 5: Let one sale take one payment {#two-phones}

Mia pays for sale 214 with her bank's app. Ben, being kind, scans the same code with his wallet. Hers is P1 and his is P2. They're different payments, so both get credited, and two lattes have cost 18.00.

> Think first: Mia and Ben both tap Pay for the same two lattes. When, and how, do we make sure only one of them pays?

We can't drop P2 the way we drop a repeat. It's real money out of Ben's wallet.

But look at when the network asks. It asks before any money moves, and so far we've said yes whenever the amount was right. That's the moment to choose.

A first try: read the sale, and say yes if it's open.

{{figure: two-phones}}

{{fig:two-phones}} shows why that breaks. Both servers read "open" before either one has written anything, so both say yes.

The fix is to check and take the sale in one step. Before we say yes to P1, we change the sale from open to held, and write P1 and the time beside it. We find the row by the id in the code, which we saved in step 2 with the amount.

```sql
UPDATE sales
SET state = 'held', held_by = 'P1', held_since = now()
WHERE request_id = 'r-7Kq2mX' AND cents = 900 AND state = 'open';
-- one row changed: say yes
-- no row changed: say no, unless P1 already holds or paid this sale
```

{{figure: one-update}}

One command that changes a row only where a condition holds is a **conditional update**. The database runs the two one after the other on that row. P1 finds it open and takes it. P2 finds it held, so we say no, and Ben's wallet tells him he wasn't charged.

The network may ask about P1 a second time. If P1 still holds the sale, or has paid it, the answer is yes again.

Taking both payments and sending one back would also work, at a cost. Ben waits for his money, and sending it back can fail too.

Could we lock the code for the first phone that scans it? No, because we never hear about a scan. It happens inside the customer's app, and people who scan don't always pay.

Now the credit from step 4 needs the same care. It may mark the sale paid only if P1 is the one holding it.

```sql
UPDATE sales SET state = 'paid'
WHERE shop = 'rosas-cafe' AND sale = 214
  AND state = 'held' AND held_by = 'P1';
```

If no row changes, the sale isn't waiting for P1 any more. The money still came, so we write P1's credit line all the same, flagged to be sent back. A plain repeat of P1 is still undone by the unique rule. A cancelled P1 is the next step's job.

The cost is that a held sale is stuck. Until we know how P1 ended, nobody else can pay for those lattes.

## Step 6: Find out when no answer comes {#no-answer}

Now the problem from the start. Sale 214 is held for P1, and we sent our yes. Then nothing. Mia's phone says "processing", and the till says "waiting". Did she pay?

> Think first: We said yes to P1, and heard nothing since. What should the till tell Rosa, and what do we do next?

From where we stand, two very different stories look the same.

{{figure: silence}}

In the first, our yes arrived, the money moved, and the news of it got lost. In the second, our yes took longer than {{answer_deadline}}. The network had already cancelled, and that news got lost.

If we guess that she didn't pay, and she did, Mia pays twice. If we guess that she paid, and she didn't, Rosa gives away two lattes. So silence isn't an answer, and we never guess. We ask.

A checker is a small job that looks for sales held longer than {{check_after}}. By then the network has normally decided. It asks the network how P1 ended, and there are three kinds of reply.

- *Settled.* Run the same credit as in step 4. If the lost message turns up later, the unique rule drops it.
- *Cancelled.* Open the sale again, so Mia can try again. This is a conditional update too: only where the sale is still held by P1. A late repeat of "P1 cancelled" must not free a sale that P2 now holds.
- *Anything else.* "Still processing", "I don't know that payment" and no reply at all count as no answer. Keep the sale held, and ask again, waiting a little longer each time.

A "cancelled" that comes from the network in the normal way does the same as the second one.

So a sale is always in one of a few states, with only a few moves allowed between them. That's a **state machine**. Drawing it shows up a missing case.

{{figure: states@no-answer}}

Back to the counter. While the checker works, the till says "Checking with the bank. Don't pay again." Rosa shouldn't hand over the lattes yet, and Mia shouldn't pay again. Usually it's a few seconds.

The checker keeps nothing of its own. If it dies, its replacement finds the same held sales in the database. Two of them running at once do no harm either, since asking twice is free and a credit counts once.

The cost is honesty. Sometimes the only true answer is "we don't know yet", with a queue at the counter. Go deeper covers what Rosa can do if it lasts.

A held sale now always has a way out, once the network answers. An open one doesn't. Its code works for ever.

## Step 7: Close a code nobody should pay {#close-code}

Omar scans the code for his tea, sale 215. His battery dies, so he pays cash. On the bus his phone comes back, still showing "Pay 4.50", and he taps it.

> Think first: Omar scanned the code, then paid cash. On the bus he taps Pay. What stops him paying twice?

Clearing the till's screen doesn't. His phone has already read the code.

So a sale needs a fourth state, closed, and we say no to any payment for a closed sale. When Rosa takes Omar's cash, the till tells us to cancel the code. Sale 215 goes from open to closed. When Omar taps on the bus, the network asks us, we say no, and the 4.50 never leaves his bank.

{{figure: code-life}}

Rosa won't always remember, so a code also ends by itself. It lives for {{code_life}}. That's long enough to find the app and type a PIN, and short enough that a code nobody paid can't hang around.

The end time is saved on the row, and the update from step 5 checks it: where the sale is open, and its time isn't up. That matters more than it looks. A job that closes old codes every minute would leave each one payable until the job runs. With the time in the check, a late payment is refused on time even if no job runs at all.

One clock decides, and it's our database's. A phone's clock can be wrong, and so can a till's.

{{figure: states@close-code}}

What if Rosa cancels just as Mia taps Pay? Both are updates on the same row, and both want it open. If Rosa's comes first, Mia's payment gets a no. If Mia's comes first, the cancel changes nothing, and the till says "A payment is on its way".

There are two costs. The first is a slow customer who runs out of time. Rosa taps once for a new code. That puts a new request id and end time on the same row, in one update, and only where the sale is open or closed.

A held or paid sale never gets a new code. And the old id then matches no row, so a sale never has two codes that work.

The second cost: if Rosa takes cash without telling the till, Omar's code still works until its time is up. If he pays in that gap, the till shows it, and she gives him his cash back.

Every promise so far is a row in one database, on one machine.

## Step 8: Keep every yes when the database dies {#standby}

Suppose our database holds sale 214 for P1, says yes, and dies. We kept a copy, but each change reaches it a moment late. It still shows 214 as open.

> Think first: We hold sale 214 for P1 and say yes, and the database dies a moment later. What has to be true for the sale to stay held?

{{figure: copy-behind}}

When P2 asks, the copy says yes to Ben as well. Our promise died with the first machine.

Splitting the shops over several databases answers a different problem. Even with every till asking, lunch is {{peak_ops}}, and one database takes {{db_ops}}.

{{figure: load}}

So size isn't why we add machines. Losing one is. The one that holds sale 214 could still die, however many others there are.

We keep two standbys, full copies of the database, in two other buildings nearby. A write counts as saved only when the main database and at least one standby have it. Only then do we answer the network. That's **synchronous replication**.

{{figure: copy-first}}

When the main database goes quiet, the standbys notice. Once both agree it's gone, the one with the latest writes takes over. Neither will take another write from the old one, so it can't come back and say yes to anything. This switch is a **failover**, and it takes about {{failover_time}}.

What do people see in that time?

- A new payment gets no answer from us, so the network cancels it. Nobody is charged.
- An outcome such as "P5 settled" gets no reply. The network repeats it for {{resend_for}}, which is longer than the switch. If we're down for longer than that, the checker asks when we're back.
- A till can't get a new code. It says so, and Rosa takes cash.

The end of the switch has its own danger. Up to {{codes_up}} are still on screens, and if every till asks at once, the new main database is swamped. So each till waits a random time first, up to {{till_ask}}, which spreads them back to the usual pace.

If a till gets no answer, it waits longer before the next try. The same rule covers a server that dies with thousands of tills connected.

The everyday cost is small. Each write waits for a trip to another building, a few thousandths of a second. The {{answer_deadline}} we have to answer in leaves plenty of room.

The counter is safe. Rosa turns the sign to "Closed", and wants to know what she made.

## Step 9: Report a day that never changes {#day-report}

In the evening Lena paid 6.00 for a cake, sale 216. We never heard how her payment, P3, ended, so it's still being checked. The day's last sale, 217, was also 6.00, and it settled as P4.

At closing time Rosa's report says 15.00, from P1 and P4. On Tuesday we learn that Lena's 6.00 did settle. If we add up Monday again, it says 21.00, and the page Rosa printed is wrong.

> Think first: On Tuesday morning we learn that Lena's 6.00 from Monday did settle. What should Monday's report say now?

It should still say 15.00. Give every credit line the shop's day it was written in, and never change a line afterwards. A list of money lines that are only ever added is a **ledger**.

{{figure: day-page}}

Every sale is stamped with the shop's day too. Monday's page lists each of Monday's sales once: paid, closed, or still being checked. Rosa can tick them off by sale number.

When she closes, the page is saved with 15.00 received and 6.00 being checked. Lena's line goes into Tuesday, and names Monday's sale.

Editing Monday's saved page would be no better: the same surprise, and no trace of what changed.

Rosa's day ends when she closes the till, or at midnight in her time zone if she forgets. That leaves a race. What if a credit arrives just as she closes?

Her account row settles it. We keep her open day there, the day her till is on now.

Every credit updates that row first, to add to the balance. The update hands back the open day, and the credit line is written with it. A new sale locks the same row to read its day.

Closing the day moves that row from Monday to Tuesday. In the same transaction, it adds an empty page for Monday, marked "to make". The database runs these one after the other, so a credit lands in Monday before the page is made, or in Tuesday.

After that, a report job looks for pages to make. If it crashes, the page still says "to make", and the next run picks it up.

The job may run late, after Lena's payment has settled. So it doesn't ask whether sale 216 is paid now. A sale counts as paid on Monday only if its credit line has Monday's date. If not, it's closed or still being checked.

However late it runs, Monday comes out at 15.00.

A mistake is never erased. Money given back is a new line, with a minus. And the balance is always the sum of the lines, which is an easy thing to check every night.

The cost: Monday's sales and Monday's money can differ. The report says so, with the sale's number on both days.

But the report is made from our own records. If we missed a payment, the report is wrong, and it agrees with itself.

## Step 10: Match the day with the money received {#match}

We credited 15.00 on Monday. On Tuesday morning the network's file for Monday arrives, and it also says 15.00. The totals match, and Rosa is still 6.00 short.

> Think first: Our credits for Monday add up to 15.00, and so does the network's file. Are we done?

{{figure: match@totals}}

No. Our 6.00 is payment P4, and theirs is P3. Each list lacks one payment, and the totals hide it. So a job we'll call the matcher compares the lists payment by payment, by id, and never by total. This is **reconciliation**: comparing two records of the same money, and explaining every difference.

{{figure: match@by-id}}

There are three cases.

- *In both.* P1 is 9.00 on each side, so it's fine.
- *Only in the file.* P3 is Lena's 6.00. We missed the message, and the network's status service was down all evening, so the checker never got an answer. The file says it settled. We run the credit from step 4, and it goes in as Tuesday's line.
- *Only in ours.* P4 was paid at 21:10, and the network's day ends at 20:00. So we look for it in the next file. If it isn't there either, a person looks.

Don't copy the file over our records. That would wipe out P4, a payment Rosa really received.

Sometimes a payment in the file belongs to a sale that no longer waits for it. The sale is closed, or paid by someone else, or Rosa gave up waiting and took cash. That's the case from step 5 where no row changes. The credit line goes in with its flag, and the money is sent back to the customer.

One last check: the file's total must equal the money the network paid into our bank.

The cost is time. The match finds a missed payment the next morning, not at the counter. That's why we need the checker as well: it fixes most of them in seconds, and the file catches the rest.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal sale, end to end.

{{figure: flow-pay}}

Notice the order at the two moments that count. We save the hold before we say yes, and we save the credit before we turn the till green. A crash after either one loses a reply, never a promise.

The second is the end of the day.

{{figure: flow-night}}

The matcher then checks the file's total against the money paid into our bank. Here's what each part keeps. The standbys hold the same four tables as the database. "Paid in cash" is for a held sale Rosa couldn't wait for, and Go deeper covers it.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what goes wrong: the repeat, the second phone, and the silence. The happy path is short, so get there quickly. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who moves the money, what the network tells us, and when |
| 8 | Steps 1 to 3: a sticker, a code for each sale, and the till's green screen |
| 15 | Steps 4 to 6: a repeated message, two phones, no answer |
| 8 | Steps 7 and 8: a code that outlives its sale, and a database that dies |
| 9 | Steps 9 and 10: the daily report, and the match with the network's file |

Ask early whether the network asks before it moves money. If it does, you can refuse a second payment. If it only tells you afterwards, you have to send money back.

Expect a push on one of these. Each is answered under Go deeper.

- The network is silent for an hour. What does Rosa do?
- Someone sticks their own code over Rosa's. What happens?
- A wallet isn't on the network. How do you add it?
- What changes with ten times the shops?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one sale from the till to the report, and added a part wherever it got stuck.

1. A sticker takes money from any bank, but can't say which sale it's for.
2. A code for each sale ties the payment to a row we saved.
3. The till is told quickly, and asks in case it wasn't.
4. A payment id may be credited once, however often we hear it.
5. A sale is held by one payment before we say yes.
6. Silence is never an answer. The checker asks.
7. A code ends when the sale does, or when its time is up.
8. A yes is saved on two machines before anyone hears it.
9. A closed day never changes. Late news goes in the day it came.
10. The network's file has the last word, payment by payment.

One idea came back at three sizes. Being told is quick, but it can fail, so there's always a way to ask. The till asks us, the checker asks the network, and the morning file settles the rest.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the network goes quiet for an hour {#quiet-network}

Suppose the network had stopped answering that Monday, just before Mia paid. Sale 214 is held for P1, the checker gets nothing back, and there's a queue.

Rosa can wait, or she can tap "Take it another way". That marks the sale as paid in cash, on the day's page too. It's a fifth state, and it keeps the id P1 on the row. Mia pays 9.00 in cash and leaves with her lattes. The checker goes on asking about P1.

{{figure: quiet-network}}

An hour later, the network comes back and says P1 did settle. The money is real, so it's credited like any other. But the sale says "paid in cash", so the line is flagged and the 9.00 is sent back to Mia. If P1 was cancelled instead, there's nothing to do.

The checker needs care too. Its waits grow from seconds to a minute, so it doesn't pile questions onto a network that's struggling. When the network returns, thousands of sales are still held. The checker asks about them a few at a time. It starts with the newest, whose customers may still be at the counter.

New sales suffer less. If the network is down, no question reaches us, so nothing is held. The till should say "Code payments are down" rather than show a code nobody can pay.

### Fake codes and fake messages {#fake-codes}

A thief prints a code for their own account and sticks it over a shop's sticker. The payment works perfectly, and goes to the thief. The defence is on the customer's phone: the app shows the shop's name before it asks for the PIN. A code on the till's screen is also much harder to cover than a printed one.

A customer could copy Rosa's code and lower the amount. That fails at step 2's check, because we compare the amount with the row we saved.

Someone could also guess request ids, to find open sales. The ids are long and random, so a guess almost never hits one. Even a hit only lets them pay for somebody else's coffee.

The dangerous one is a fake "P1 settled", sent straight to our servers. It would turn a till green with no money behind it. So the network signs every message with a secret key, and we check the signature before we do anything else. If a fake still got through, the morning match would show it: a payment only we have, two files in a row.

### A wallet that isn't on the network {#other-wallets}

Some wallets run apart from the network, with their own calls. Don't let that reach the core of the design. Write a small adapter for each one, which turns its calls into the three we already have: the question, the outcome, and "how did it end?"

{{figure: other-wallets}}

Payment ids need care, since two wallets may both have a payment 5001. So the unique rule covers the wallet's name and the payment's id together.

The hard case is a wallet that never asks. It moves the money, then tells us. We can't say no to Ben's payment any more, because it has already happened.

So the rule in step 5 changes for that wallet. The first outcome marks the sale paid, and a second one for the same sale still gets its credit line, is flagged, and is sent back. That's the option we turned down in step 5, "take both, and send one back". Here it's the only one left. An old code can be paid this way too, so keep each old id with its sale.

Each such wallet also has its own daily file and its own hour when the day ends. The matcher runs once for each.

### Giving money back {#give-back}

Mia's latte was cold, and Rosa gives her 4.50 back. A **refund** isn't an undo. It's a new payment going the other way, with its own id, and everything in this story applies to it again.

We make the id and save the refund before we call the network. If the call gets no answer, the refund is "sent, no answer yet", and the checker asks about it by that id. Sending it again is safe only with the same id.

One rule is new. All the refunds for a sale can't add up to more than the sale. Two staff might tap Refund at once, so the check must be one update on the sale's row. Add 4.50 to the amount given back, but only where the new total is still at most 9.00.

The credit line for P1 stays as it is. The refund adds a line of minus 4.50, in the day it was made, so Tuesday's report may show less money than Tuesday's sales.

Sending back a flagged payment is different. Say Mia paid cash, and then P1 settled.

Returning P1 isn't a refund of the lattes, so it doesn't count towards the sale's 9.00. Its own limit is what P1 brought in. We make its id from the payment's, such as `back-P1`, and that id can be saved only once. So if the matcher runs twice, the money still goes back once.

### When the shop's internet is down {#shop-offline}

The till can't reach us, so it can't get a code. But Mia's phone still works.

Rosa keeps a printed sticker for this, the one from step 1. Mia types the amount and pays. Our side works as usual, and only the last hop is missing: Rosa can't see that it's paid.

So send the news another way. Some shops have a small speaker with its own SIM card that says "9.00 received" out loud. A text message to Rosa's phone works too. Either comes from us, so it can be trusted in a way that Mia's screen can't.

These payments have no sale number. When the till is back, it lists them, and Rosa ties each one to a sale she rang up while offline. A match by amount and time is only a hint, for the reason in step 2. The rest stay on the report as "received, no sale".

### Ten times the shops {#more-shops}

Ten times the shops would bring {{grown_ops}} at lunch. One database can't take that.

It's tempting to let the standbys answer the tills, and leave the rest alone. But the tills alone would ask {{grown_asks}}, and each standby also has to apply every write. Two standbys can't do both.

So we split the data. A **shard** is one of several databases that each hold part of the data. Split by shop, because everything we change together belongs to one shop: the sale, its credit lines, and the balance. So each transaction stays inside one shard, and nothing in steps 4 to 9 changes.

How many? With {{grown_dbs}}, each with its own two standbys, every one carries {{peak_ops}}, as our one does now.

There's one catch. The network's question brings a request id, not a shop. So put the shard's name in the id when we make it.

{{figure: split}}

The morning file is the last thing to split. Cut it by shard, and match the pieces side by side.

### What to watch {#watch}

- **The age of the oldest held sale.** It should be seconds. If it grows, the network is quiet, or the checker has died.
- **The share of questions answered inside {{answer_deadline}}.** Every miss is a customer whose payment was cancelled for no reason.
- **Payments the checker had to rescue.** A jump means that outcomes are getting lost.
- **Payments the morning match had to rescue.** This should be close to zero: each one was a customer left with no answer.
- **What's still unmatched after two files.** A person looks the same day.

Test the failover too. Every few weeks, switch off the main database in a quiet hour, and check that every yes survived.
