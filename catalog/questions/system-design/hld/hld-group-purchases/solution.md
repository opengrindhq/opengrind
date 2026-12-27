## The question {#question}

A shop sells a product at a lower price if enough people buy it together before a deadline. If too few join, nobody pays. Design the platform behind these deals: joining, live progress, the close, and the charges.

{{figure: question}}

We'll follow one small deal from start to end. The Kettle deal sells a kettle for 30 dollars instead of 50, if 3 people join before 20:00. Asha and Ben are in. Chen tapped Join two seconds before the deadline, and his bank hasn't answered yet.

{{figure: kettle-page}}

Keep this problem in mind: the page says 2 of 3, and time is up. Is the deal on? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape what follows.

| You ask | They say |
|---|---|
| When is the money taken? | After the deadline, once. If enough people joined, everyone pays the group price. If not, nobody pays. |
| Can people join after the target is reached? | Yes, until the deadline, at the same price. There's enough stock for everyone. |
| Can a buyer leave a deal? | Not in this version. Joining is a promise to buy if the deal is on. |
| Someone taps before the deadline, and their bank answers after it. Are they in? | They should be, as long as nobody waits long for the result. |
| How live must the progress be? | Within about ten seconds. The final result must be right. |
| How long do deals run, and how big do they get? | At most {{deal_max_days}}. Most have a few dozen buyers. Now and then one goes viral. |
| Who moves the money? | A payment provider, a company that talks to the buyers' banks. |

So we're building four things:

- People join a deal until its deadline, each at most once.
- The page shows progress, then the result.
- If the deal is on, every buyer is charged. If it's missed, nobody is.
- No one is charged twice.

We're not building search, delivery or refunds of goods. Leaving a deal and limited stock come back under Go deeper.

## The numbers that matter {#numbers}

Most deals are small, and one server could run them. Three numbers come from the rare viral deal. They're our assumptions, so say them aloud and let the interviewer correct them.

- **{{watchers}}** watch one deal's page. They all want the same number, so asking the database each time won't do (step 8).
- **{{tap_rate}}** tap Join at the peak. That's more than the payment provider can take, so joins need a line (step 9).
- **{{hold_rate}}** is what the provider takes from us. It decides how fast people can be confirmed, and how long that line may get (step 10).

{{all-numbers}}

## Step 1: Let people join, and show the count {#join-list}

Buyers join the Kettle deal, and the page shows how many are in. Asha's phone is slow, so she taps Join twice. She must count once.

> Think first: What's the least we must store so that Asha counts once, however often she taps?

Start with one server, the deal service, and one database. The deal is a row that holds its price, target and deadline. Each buyer who joins is a row in a second table, joins.

{{figure: join-rows}}

The joins table has a **unique constraint**: a rule in the database that refuses a second row with the same deal and buyer. Asha's second tap finds the row that's already there, and the server answers "you're in" again.

```sql
INSERT INTO joins (deal, buyer) VALUES ('kettle', 'asha')
ON CONFLICT (deal, buyer) DO NOTHING;
```

One number per deal, with one added for each tap, would count Asha twice. It also couldn't tell us later whom to charge. Nor is it enough to turn the button off after a tap. Her phone may resend the request by itself, or she may open the page on her laptop.

The open page asks for the count every few seconds, and the count is the number of rows. That's plenty for a few dozen people.

But a row only says that Asha wants a kettle. Nothing shows that she can pay for it.

## Step 2: Take money only if the deal works {#hold-money}

If the target is missed, nobody pays. If it's reached, everyone must be able to pay. Asha joins today, and we only know after 20:00 which of the two it is.

> Think first: Asha joins today, and we only know after 20:00 whether she pays. What do we ask her bank for now?

| Option | Verdict |
|---|---|
| Charge now, and refund everyone if the deal is missed | Works at a cost: people pay for a deal that never happened, and a refund can take days |
| Save the card, and charge it after the deadline | Works at a cost: some cards fail then, so a deal we called on may have too few who can pay |
| Hold the money now, and take or release it later | Our pick |

A bank can set money aside without moving it. That's an **authorization hold**. Later we ask the bank to take that money, or to release it.

{{fig:money-ways}} compares it with a refund, for a deal that ends on day two and is missed. The refund takes days to reach her.

{{figure: money-ways}}

So a join now has a state. Her row is written first as "waiting", before we call the provider. When the bank says yes, it becomes "held", and only held rows count.

If the bank says no, it becomes "refused". Until the deadline she can try another card, and the same row goes back to "waiting" with it.

{{figure: first-join}}

Why write the row first? If the server dies during the call, the row still says that someone is waiting for an answer. Step 7 picks those rows up.

The cost falls on Asha, who can't spend those 30 dollars while she waits. And a hold runs out, often after about {{hold_days}}. So a deal runs for at most {{deal_max_days}}, which leaves days to charge everyone before the holds are gone.

The holds are in place. At 20:00, something must decide whether the deal is on.

## Step 3: Decide the deal once {#one-decision}

Say a closing job counts the held rows at the deadline, and finds 2. In that instant Chen's bank says yes, and his row becomes held. The job writes "missed". Now the page says 3 of 3, and the deal is lost.

> Think first: The closing job counts 2, Chen gets in, and then the job writes "missed". How do we make that impossible?

The job checked, then acted, and Chen came in between.

{{figure: close-race}}

Counting again just before writing makes the gap shorter, but Chen can still land in it.

A transaction makes several changes together, so that all of them happen or none do. Putting the count and the write in one doesn't close the gap either. At most databases' usual setting, called read committed, other changes are still saved while a transaction runs. So Chen's row can land between the two.

So put the count and the state on one row, the deal's. Chen's join adds one to the count only if the deal is still open. The closing job sets the state only if it's still open.

```sql
-- Chen's bank says yes. One transaction:
UPDATE joins SET state = 'held' WHERE id = 3 AND state = 'waiting';
UPDATE deals SET held = held + 1 WHERE deal = 'kettle' AND state = 'open';
-- if either changed no row, undo both

-- the closing job
UPDATE deals
SET state = CASE WHEN held >= target THEN 'on' ELSE 'missed' END
WHERE deal = 'kettle' AND state = 'open';
```

Each is a **conditional update**: one statement that checks a row and changes it, with nothing able to come in between. The database lets one change touch a row at a time. So one goes first, and the other sees its result.

{{figure: one-row}}

There are only two endings. If Chen goes first, the count becomes 3 and the job finds the deal on, with him in it.

If the job goes first, it writes "missed", and Chen's update changes nothing. He hears that he's out, and his hold is released. Either way, the page, the state and the list agree, and a closed deal never changes again.

The cost is that every join to a deal now changes the same row, so joins wait their turn there. For a small deal nobody notices. Step 11 comes back to it.

One thing is loose. The job starts when an alarm wakes it, and alarms can be late.

## Step 4: Stop joins exactly at the deadline {#the-deadline}

The closing job was busy, and it wakes at 20:00:03. Dev tapped at 20:00:02. The state still said "open", so he got in.

> Think first: The closing job wakes three seconds late. How do we make sure that changes nothing?

{{figure: late-job@by-the-job}}

A better timer won't fix it, because the job's machine can always be busy or restarting. The clock on Dev's phone won't either. Phone clocks are off by seconds or minutes, and people can change them.

So don't let the job end the deal. Let the clock do it. Every statement that adds a join or raises the count also checks the time, by the database's clock. So does the close.

```sql
-- a bank says yes
UPDATE deals SET held = held + 1
WHERE deal = 'kettle' AND state = 'open' AND now() < deadline;

-- the closing job
UPDATE deals
SET state = CASE WHEN held >= target THEN 'on' ELSE 'missed' END
WHERE deal = 'kettle' AND state = 'open' AND now() >= deadline;
```

{{figure: late-job@by-the-clock}}

A statement that starts after 20:00:00 changes nothing.

One that began just before has passed the time check, but may still be waiting for its turn at the row. The state check settles that one. If it reaches the row before the job, it counts. If not, it finds the deal closed.

The job, which we'll call the closer, only writes the answer down. It can come a second or a minute late and find the same count. Every second it looks for deals that are past their deadline and still open. Several copies of it can run, because only the first one's update changes the row.

The cost is that only our clock counts. A phone whose clock is slow may still show a few seconds left on a deal that has closed.

Dev is out, as he should be. But so is Chen, who tapped in time. His bank answered a second after the deadline.

## Step 5: Give the last taps time to finish {#last-taps}

Chen tapped at 19:59:58, and his bank said yes at 20:00:01. By our rule he's out. And without him the deal is missed, for Asha and Ben too.

> Think first: Chen tapped two seconds before the deadline, and his bank answered one second after it. Is he in, and when can we know?

One deadline was doing two jobs. It ended the taps, and it ended the counting. Split them: taps stop at 20:00, and the deal is decided at 20:02.

{{figure: two-times}}

The two minutes between are a **grace period**, a short wait in which the banks may still answer for people who tapped in time. The deal's row gets a second time for it, `decide_at`. Writing a "waiting" row still checks the deadline, 20:00. The two updates from step 4 now check `decide_at` instead: raising the count, and closing the deal.

| Option | Verdict |
|---|---|
| Count every tap, before the bank answers | Breaks: a bank may say no after 20:00, when we've told everyone the deal is on |
| Count only the holds that are back by 20:00 | Works at a cost: simple and strict, but one slow bank can lose the whole group its deal |
| Wait until every bank has answered | Breaks: one bank that never answers keeps everyone waiting |
| Stop taps at 20:00, decide at 20:02 | Our pick |

So the problem from the start has an answer. The page said 2 of 3 at 20:00:00, and the deal was still on. Chen's yes came at 20:00:01, well inside the grace period, and the count reached 3.

Why two minutes? We assume most banks answer in a second or two. We give up on a call after {{call_timeout_s}}, so {{grace_min}} leaves room to ask several times.

The cost is a wait. A deal short of its target at 20:00 shows "counting the last few", and hears its result {{grace_min}} later. A deal that has its target already doesn't need to wait. The count only ever grows, so the page can say "it's on" at once.

At 20:02 the Kettle deal is on, with Asha, Ben and Chen. But that's one word in a row. Nobody has paid yet.

## Step 6: Charge or release every buyer {#settle}

A server starts on the Kettle deal's charges. It charges Asha, then dies. Ben and Chen haven't paid, and nobody knows where it stopped.

> Think first: The server dies after charging Asha. How does the next one know who is left?

Three charges can't happen in one instant, because each is its own call to another company. A database transaction doesn't help. It can undo changes to our own rows, but not a charge that a bank has made.

What happens once is the decision. It's saved first, and it never changes. So every buyer gets the same answer, though not at the same moment.

Then let each join's row be its own to-do. "Held" means there's work left, and "charged" or "released" means done.

Settle workers take the rows of decided deals that aren't done. If the deal is on, they take the held money, which is called a **capture**. If it's missed, they release it. Then they tell the buyer, and mark the row.

{{figure: to-do-rows@first-charge}}

A worker claims a row for half a minute before it starts. That's longer than it waits for any call, so no one takes a row from a worker that's still busy with it. The first worker died holding Ben's row. When its claim runs out, another worker takes that row, and Chen's.

{{figure: to-do-rows@carried-on}}

Some rows still say "waiting" after the decision. The bank never answered, or it said yes too late. That yes may have left money held, with nobody to release it. So these rows are work too.

We ask for no new hold once `decide_at` has passed, and we give up on any call after {{call_timeout_s}}. So a settle worker waits that long after the decision, then looks the join up at the provider by its id. If there's a hold, the worker releases it. It marks the row released, and tells the buyer they're out.

A hold can still slip in after that look. A stalled server may send its call late, or the provider may finish one that we gave up on. A daily check, under Go deeper, finds such a hold and releases it.

{{figure: join-life}}

{{fig:join-life}} has every state, with a new card's way back from "refused" and "unpaid". A charge that the bank refuses becomes "unpaid", so no worker takes the row forever. It doesn't undo the deal, and Go deeper follows one.

The other way is to send a message for each buyer to a queue, a list of jobs that workers take from. It works, but the messages must be saved together with the decision. Otherwise a crash between the two loses buyers. That saved list would be a second copy of rows we already have.

The cost is time. Buyers of one deal are charged over seconds or minutes, not together.

One gap is left. A worker can die after the bank took the money and before it marked the row. The next worker sees "held", and asks again.

## Step 7: Never charge twice when a reply is lost {#no-second-charge}

A worker asks the provider to charge Ben 30 dollars. {{call_timeout_s}} pass, and no answer comes. The charge may have gone through, with only the reply lost.

> Think first: The bank never answered about Ben. Do we charge him again?

If we mark it failed, Ben may have paid for a kettle he never gets. If we send a new charge, the provider sees a new request, and Ben may pay twice.

{{figure: lost-reply}}

The worker can't know which it was. So it must be safe to ask again.

Every request carries an **idempotency key**: a name for this one action, such as "join 2, charge". The provider remembers the key with its answer. When the same key comes again, it sends back the first answer, and no money moves.

{{figure: same-key}}

The key is made from the join's row, not made up for each request. So any worker, on any day, makes the same one. Holds and releases have keys of their own.

A new card needs a new key too, or the provider would only repeat the old card's "no". So the row counts its tries, and the try's number is in the key.

Saving "charging" in our own row before the call wouldn't answer the question. The row would say that we tried, not whether the bank did it.

This also repairs the crash from step 2. If a server dies while a bank is answering, the row stays "waiting". So the settle workers also look for rows of open deals that have been waiting for half a minute, and ask again with the same key. Even a tap just before 20:00 gets its second try soon after 20:00:30, in time for 20:02.

And a worker that was only slow can't do harm when it comes back. Its call carries the same key, and it marks the row only if it still says "held". At worst, Ben gets the same message twice.

The cost is that we lean on the provider's memory. Providers forget keys after a while, often a day. After that, a worker first looks the join up by its id, as in step 6.

The Kettle deal is now right, from the first tap to the last charge. A week later, a famous singer shares the Headphones deal, which needs 10,000 buyers.

## Step 8: Show the count to a million people {#watchers}

{{watchers}} have the page open, each asking for the count every {{poll_s}}. That's {{progress_reads}}, and one database answers about {{db_reads}}.

> Think first: A million people ask for one number every few seconds. Who should answer them?

{{figure: watch-load@gap}}

They all ask for the same small answer. Say it's "6,240 of 10,000 are in, and the deal is open". So let copies of that answer do the work.

A **CDN** is a network of servers close to people that keep copies of our answers. Each of its {{edge_sites}} keeps the count for {{edge_s}}, then asks us for a new one.

{{figure: near-copies}}

When many phones find the copy out of date at once, we assume the site sends us one request for all of them. Most CDNs can do this, and call it request collapsing. So each site asks us once a second, and our servers see at most {{origin_reads}}, however many people watch.

| Option | Verdict |
|---|---|
| Copies of the database, sharing the requests over {{progress_dbs}} or more | Works at a cost: many machines, all repeating one number |
| One cache, a fast store of ready answers, in our own data centre | Works at a cost: the database rests, but every request still comes through our servers |
| Keep a connection open to each page, and push each change | Works at a cost: a connection to look after for each of {{watchers}}, to gain a few seconds |
| Pages keep asking, and a CDN answers | Our pick |

The cost is that a page can be {{progress_age_s}} behind. That's inside what we agreed.

And the number on the page is only for show. The closer decides from the deal's row, never from a copy. Asha's own "you're in" comes from her join, not from this count.

Watching is cheap now. Joining isn't.

## Step 9: Take joins faster than the bank does {#join-burst}

At the peak, {{tap_rate}} tap Join. The payment provider takes {{hold_rate}} from us, and more servers of ours don't change that.

> Think first: {{tap_rate}} tap Join, and the payment provider takes {{hold_rate}}. What do we tell the rest?

Turning away everyone above the limit would work, but two of every three buyers would hear no, from a deal that wants them.

So split the tap from the bank call. The tap only writes the "waiting" row, and the answer is "you're in line, we're checking your card". Each tap writes a row of its own, so none waits for another. One database takes about {{db_writes}}, which is enough.

{{figure: waiting-line}}

The waiting rows are the line. New workers, the hold workers, claim rows from it and ask the banks. They also take over the rows of open deals that a crash left waiting.

The settle workers call the same provider, so all these calls share one limit. Before each call, a worker asks one shared limiter: a counter that lets through only as many calls a second as the provider takes.

It serves the hold workers first. Charges, releases and lookups get what's left, because they can wait an hour without harm. So however many taps come in, the provider sees only what it can take.

A line that takes work in fast, and lets a slow part do it at its own pace, is called **load leveling**.

The line has an order. Joins for the deal that closes soonest go first, because they have the least time.

The cost is the wait. A buyer may hear only minutes later that the card was fine, by a message to their phone. Until then the page says "in line", and that join isn't in the count.

And the line can grow without end. Every second of the peak adds {{line_growth}} to it.

## Step 10: Keep the line short enough to clear {#line-limit}

Say the line is very long at 20:00. The provider takes {{hold_rate}}, so it can finish {{grace_clears}} by 20:02. Everyone further back is dropped, though we told them they were in line.

> Think first: It's 19:59, and the line is growing. When do we stop letting people into it?

Take a tap only if the line can clear in time. If it can't, say "too many people are joining, try again" at once. That's **backpressure**: when the slow part is full, say so at the front.

How long is too long? We aim to finish the line a minute after the deadline, which is half of the {{grace_min}} we wait. So at 20:00 it may hold {{line_last}}. Earlier there's more time, so it may be longer.

{{figure: line-length}}

Many deals share this line, so each tap gets two questions:

1. Who is ahead? The joins for deals that close at the same time or sooner. Will they be done by a minute after this deal's deadline?
2. Who is behind? The joins for deals that close later. One more in front pushes them back by one. Will they still be done in time?

The second question keeps our word. Say a Lamp deal closes at 20:05, and its buyers already fill the time up to then. A new tap for the Headphones deal, which closes at 20:00, would go ahead of them. If that pushes a Lamp buyer past their time, the new tap is refused.

To ask, we need the line's length. An exact count changed by every tap would make every tap wait its turn for that one count. An older count is good enough.

Once a second, the closer counts the waiting rows, grouped by when their deals close, and saves the totals. The deal services read them.

So the count can be {{line_age_s}} old, and we go on taking taps for that long after the line is full. At the peak that's {{overshoot}} too many, or {{overshoot_s}} of the provider's time. The minute we kept free covers it. It also covers calls that must be repeated, and the rows of a worker that died, which are free again after half a minute.

| Option | Verdict |
|---|---|
| Let everyone in, and drop the rest at 20:02 | Breaks: thousands hear "you're in line", and then hear they're out |
| One line, in the order people tapped | Works at a cost: nobody is overtaken, but a viral deal that ends tomorrow holds up a small one that ends in a minute |
| Soonest deal first, and refuse a tap that can't clear in time | Our pick |

The cost is real. If the last minute is too busy, some late taps are turned away, even though they came before 20:00. And if the provider slows down or stops, the line can't clear by 20:02. Then the decision has to wait for it, as Go deeper shows.

Now yeses come back at up to the provider's full speed. For one viral deal, every one of them changes the same row.

## Step 11: Count a viral deal on one row {#hot-count}

We make up to {{hold_rate}}, and each yes adds one to the deal's row. But a row takes one change at a time. Each change waits {{row_change_ms}} for the one before it to reach the disk, so one row takes about {{row_rate}}.

> Think first: Up to {{hold_rate}} come back with a yes, and each adds one to the same row. It takes {{row_rate}}. How do we keep one exact count?

Touch the row less often. A hold worker has many calls open at once. It gathers the answers that came in during the last {{batch_s}}, and saves all those for one deal in one transaction.

For our viral deal, it marks about {{batch_size}} held, and adds that many to the count. That's **batching**.

{{figure: row-turns}}

The {{hold_workers}} now make at most {{batched_changes}} to any one deal's row, however many people join.

There's still one row with one count, so the close works as before. A worker adds only the joins that it changed from waiting to held. An answer that comes twice adds nothing.

What if a batch reaches the row after 20:02? The count's update changes no row, so that deal's transaction is undone, marks included. Those joins still say "waiting", and the settle workers release them. So no row can say "held" without being counted.

That's why each deal in the worker's hands gets a transaction of its own. In a shared one, a deal that was just decided would undo the joins of all the others.

| Option | Verdict |
|---|---|
| Keep the count in memory, in a store such as Redis | Works at a cost: fast, but a crash can lose its last changes, so the close must count the rows anyway |
| Split the count over ten rows | Works at a cost: joins spread out, but the close must lock and add up all ten |
| Add many joins in one change | Our pick |

The cost is small. A join counts up to {{batch_s}} later. If a worker dies with answers in its hands, their rows still say "waiting". Another worker asks again with the same keys, and gets the same answers.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Asha joining the Headphones deal, a few hours before it ends.

{{figure: flow-join}}

The second is that deal closing, on the evening it ends.

{{figure: flow-close}}

Everything that must be right lives in one database. A copy on another machine has every change before we answer. The number on the page and the length of the line can be a little old, because neither decides who pays.

{{figure: stores}}

## In the interview {#interview}

Get one small deal right before you talk about scale. The money and the deadline are what the interviewer will push on most. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: when money is taken, the last taps, how live the count is |
| 6 | Steps 1 and 2: a row per buyer, and money held |
| 12 | Steps 3 to 5: one decision, the deadline, the last taps |
| 10 | Steps 6 and 7: charging each buyer once |
| 12 | Steps 8 to 11: the viral deal |

Do each sum when it decides something. Here that's the watchers against one database, the taps against the provider, and the joins against one row.

Expect a push on one of these. Each is answered under Go deeper.

- A bank refuses the charge after the deal is on. Now what?
- The provider goes down at 20:00. Is the deal lost?
- The database fails a second before the deadline. What's lost?
- How would you know that someone was charged by mistake?
- There are only 500 kettles.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one deal, and added a part wherever it got stuck.

1. A double tap: one row for each deal and buyer.
2. A deal that may not happen: hold the money, then take or release it.
3. A join and the close crossing: one row decides, and only while it's open.
4. A late job: the database's clock ends the deal, and the job writes it down.
5. A slow bank: taps stop first, and the decision comes two minutes later.
6. A crash halfway: each join's row says what's left to do.
7. A lost reply: ask again with the same key.
8. A million watchers: copies of one small answer, near them.
9. Too many taps: write them down now, and ask the banks later.
10. A line too long: refuse a tap that can't clear in time.
11. A busy row: many joins in one change.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A bank refuses a charge after the deal is on {#refused-charge}

A hold makes this rare. The bank already set the money aside. But a card can be cancelled or reported stolen, and then the charge may be refused.

{{figure: refused}}

Ben's row becomes "unpaid", and the refused card is taken off it. He gets a message: give another card by tomorrow. The new card goes on the same row, as a new try with a new key.

Settle workers also take unpaid rows that have a card, and charge them. Nobody else waits, because each buyer is charged alone.

If no card has come after a day, a settle worker marks the row "cancelled". Only his order ends.

The deal stays on, though only 2 of 3 paid. Undoing it would punish Asha and Chen for Ben's card, after we told them it's on. Someone carries the small loss, the platform or the seller, and their contract should say who.

### The payment provider is down at 20:00 {#provider-down}

Taps still stop at 20:00. The deadline is a promise to buyers, and it doesn't need the provider. But nobody's hold can be confirmed, so deciding at 20:02 would lose deals that had enough people.

{{figure: later-decision}}

The decision time, `decide_at`, is a column of the deal's row, so it can move. Once taps have stopped, the closer looks every second at each open deal with joins waiting. It sets `decide_at` to {{grace_min}} from now in either of two cases:

- Most calls to the provider are failing.
- They work again, but the line up to and including this deal still holds more than {{line_last}}. That's what the provider clears in a minute.

So the decision comes only after the line has had time to clear. {{fig:later-decision}} shows a short line. A long one, which built up before the outage, moves the time further.

A deal that already has its target waits as well. Its page can say "it's on", but the people in its line tapped in time too. Deciding early would drop them.

There's a limit: {{outage_max_min}} after the deadline. Then the deal is decided on the holds we have. Anyone still in line is out, and gets a message. Until then the page tells them "the banks are slow, we'll message you".

### The database fails just before the deadline {#database-fails}

Two more machines each keep a copy of the database, a replica. We answer a buyer only after at least one replica has the change too. If the main machine fails, the replica with the newest changes takes over. So a join we said yes to is still there.

Why two? With only one, its failure would leave a bad choice: stop all joins, or answer from a single copy. With two, either can fail and joins go on.

The new machine has its own clock, which may differ by a few milliseconds. That moves the deadline by that much, for everyone alike. It can't reopen a deal, because the closed state was copied too.

Two machines must never both take joins. So the old one is cut off before the new one starts, which takes some seconds. Taps in those seconds get an error, and the page tries again by itself. A deal that ends inside such a gap loses its last few taps, which is the honest cost of one clock.

### Checking our rows against the provider's {#daily-check}

The provider also calls us with news, through a **webhook**: a call from their servers to ours. It can come late, twice, or out of order.

So treat it like a worker's reply. It goes through the same conditional updates, and a repeat changes nothing. A yes that arrives after the decision leads to a release.

Things still slip through. So once a day, a job compares our rows with the provider's list, matched by join id. That's **reconciliation**.

| What the job finds | What it does |
|---|---|
| A hold on a deal that's missed, or on a row marked released | Releases it |
| A charge the provider made, while our row says held | Marks the row charged |
| A charge on a missed deal, or two for one join | Refunds it, and wakes a person: that's a bug |
| A row marked charged, with no charge at the provider | Wakes a person |

### A thousand deals end at midnight {#midnight}

Deals tend to end at round times. Closing {{midnight_deals}} is easy: each is one small update, and the closer works through them in a second or two.

The charges share the provider's limit. With {{usual_buyers}} in each, that's {{midnight_charges}}, or {{midnight_s}} of the provider's time. Holds go first, so a busy night can stretch that to an hour. It doesn't matter much, since a hold lasts {{hold_spare_days}} longer than any deal.

The last minute is tighter. All of these deals share one line, and at midnight it may hold {{line_last}} in total. Moving some deadlines by a few minutes helps more than any machine would.

If one database becomes too small, split it by deal. A deal's row and its joins stay on the same machine, so the transactions don't change.

### Only 500 units {#few-units}

Now the deal's row also has a limit. The update that adds to the count checks that too: add only if the new count is at most 500.

A batch of joins may only partly fit. So the worker locks the deal's row first, sees how many units are left, and marks that many joins held, the earliest taps first. The rest are marked "sold out". The settle workers take those rows too, and release their holds.

It's also unkind to put 5,000 people in line for 500 units. So once the held and waiting joins together pass the limit by some margin, new taps hear "sold out, but some may drop out".

### Letting buyers leave {#leaving}

Leaving takes one off the count, in the same transaction that marks the row "left". It's allowed only while the count is below the target. The settle workers also take "left" rows, though the deal is still open, and release the money.

Why stop at the target? Once it's reached, the page says "it's on", and others rely on that. If buyers could still leave, a deal could go from on to missed in its last second. The count would no longer only grow, and the page couldn't promise anything before 20:02.

### Other ways {#other-ways}

**Charge as soon as the target is reached.** Buyers hear sooner, and the work spreads out. But later joins must then be charged one by one, and nobody can leave after that.

**Several price steps,** such as 30 dollars at 3 buyers and 25 at 10. Hold the highest price, and take less if the final count earned it. Most providers allow taking less than was held. The price is fixed at the decision, together with the state.

**Small groups started by a buyer.** A buyer opens a group, shares a link, and needs two friends within a day. That's the same design with many tiny deals. Each has its own row, so no row is busy.

**Fake joins.** A seller could push a deal over its target with friends' accounts that never pay. Only held cards count, which makes it cost something. Allow one join per card as well as per account, and look at new accounts that all join one deal.
