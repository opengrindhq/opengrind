## The question {#question}

Priya, in Frankfurt, buys a lamp from Kenji, who runs a small shop in Tokyo. She pays him 20 dollars. Both use the same bank, which keeps every account in one SQL database on three continents. Design that database.

{{figure: question}}

The payment changes two rows, one near her and one near him. Priya has 100 and Kenji has 50. Afterwards they have 80 and 70, and nobody may ever see anything in between.

Here's one problem to keep in mind. Frankfurt has said it's ready to take 20 from Priya, and Tokyo that it's ready to give Kenji 20. Then the server running the payment dies, and Priya's screen spins. Did she pay or not, and who can say? Step 7 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do the bank and the shops keep in it? | Accounts, orders and stock, in ordinary SQL tables. One change may touch rows on different continents. |
| Where are the users, and where can we run? | Europe, America and Asia. You have one region in each: Frankfurt, Virginia and Tokyo. |
| What must we survive? | Any one machine, and any one whole region. A payment we confirmed must still be there afterwards. |
| If a region is cut off, may it keep taking payments by itself? | No. Better to refuse a payment than to have two sides disagree about a balance. |
| How fast do reads have to be? | A customer at home sees their own newest balance within {{local_read_ms}}. Reports may be a few seconds old, if they add up. |
| And payments? | Most are between people in one region, and should feel quick. One between continents may take up to {{cross_limit_s}}. |

A region is a group of data centres near one city, close enough to fail together. If a whole region is lost, payments must start again within {{allowed_pause_s}}.

We're not building large analytics over years of history, or logins and permissions.

## The numbers that matter {#numbers}

Three numbers decide the design. All are assumptions, so say them aloud.

At peak, all our users together change {{peak_writes}}. That's more than one server can save, so the table must be cut up.

The other two are distances. A message from Frankfurt to Virginia and back takes {{trip_eu_us_ms}}, with a save to disk there. That's short enough to wait for on every payment.

Frankfurt to Tokyo and back takes {{trip_eu_asia_ms}}. That's too long just to look at a balance, so reads must be answered near the reader. Both are the slowest trips in a hundred, since a promise has to hold for those too.

{{all-numbers}}

## Step 1: Move 20 dollars on one server {#one-server}

Priya pays Kenji 20 dollars, so two rows change. If the server crashes between the two writes, 20 dollars are gone. Start with one ordinary SQL database on one server, and see how it avoids that.

> Think first: The server may crash between taking 20 from Priya and giving it to Kenji. What makes that safe?

There's one table, accounts. An account number begins with its customer's home region, so Priya is `eu-417` and Kenji is `asia-208`. That helps us later.

The payment is one **transaction**: several reads and writes that happen all together, or not at all.

```sql
BEGIN;
SELECT balance FROM accounts WHERE account = 'eu-417';  -- 100, enough
UPDATE accounts SET balance = balance - 20 WHERE account = 'eu-417';
UPDATE accounts SET balance = balance + 20 WHERE account = 'asia-208';
COMMIT;
```

The server also keeps a log on disk, a numbered list that only grows at its end. Before it answers, it writes the changes to the log, and then the word "committed".

{{figure: two-rows}}

{{fig:two-rows}} shows both. After a crash, the server reads its log. A payment whose "committed" is there is done in full, and any other is dropped in full. So one short write to disk decides the whole payment.

The cost is a wait of a few milliseconds for the disk. One thing is still open. Priya can pay from two screens at once, and nothing stops both from reading the same 100.

## Step 2: Stop two payments overwriting each other {#one-waits}

Priya's phone pays Kenji 20. At the same moment, her rent of 90 goes out. Both read 100, and both see enough. The bank pays out 110 for a customer who had 100.

> Think first: Two payments of Priya's read her 100 at the same moment. How do we stop both from spending it?

{{figure: two-payments}}

One payment writes 80 and the other writes 10. Whichever is last wins, and the other change disappears.

So a transaction takes a **lock** on each row it reads or writes: a mark that makes others wait. It keeps every lock until it commits or is cancelled. Here are the same two payments with a lock.

{{figure: with-a-lock}}

The lamp's payment locks Priya's row first. When the rent gets the row, it reads 80, not 100, and is refused.

| Option | Verdict |
|---|---|
| Take no locks, check at commit that nothing read has changed, and start again if it has | Works at a cost: quiet rows never wait, but a busy one does the same work again and again |
| Lock each row until the end | Our pick: on a busy row, waiting wastes less work than starting again |

A transaction also locks the gaps in what it read, the places where a new row would go. If it asked for all of Priya's payments today, nobody can add a new one until it's done.

With rows and gaps locked, the result is the same as if the transactions had run one after the other. A database that promises this is **serializable**. People who write the SQL needn't think about what else is running.

A plain look at a balance changes nothing, so it takes no lock. It gets the last committed value, with one exception that step 7 brings.

The cost is that payments on one row go one at a time. Two can even wait for each other in a circle, which Go deeper breaks. The bigger problem is that one server still saves every change in the world.

## Step 3: Cut the table into ranges {#ranges}

At peak we save {{peak_writes}}. One server can't. We plan {{server_writes}} on each, half of what a server can take, so it has room for a bad day.

> Think first: One server can't save every change. How would you divide the accounts table among many?

{{figure: write-load}}

Shared out at that rate, the peak takes {{region_servers}}, as {{fig:write-load}} shows. A range server is one that keeps a part of the table. One bigger machine would still be one thing to lose.

So keep the table sorted by account number, and cut it into **ranges**. A range is a run of neighbouring rows. Each range lives on one server, which keeps its rows, its log and its locks. A server holds many ranges.

{{figure: cut-ranges}}

A range that grows past {{range_bytes}} is cut in two. That keeps it small enough to copy in seconds, so a busy server can hand ranges to a quiet one. Cutting a sorted table this way is **range sharding**.

| Option | Verdict |
|---|---|
| Pick the server by a hash of the account number, a formula that scatters the numbers evenly | Works at a cost: an even load, but a query over a run of accounts asks every server |
| Cut the sorted table into ranges | Our pick: neighbours stay together, and any range can be cut or moved alone |

A small **directory** lists every range and the server that has it. In front stand the SQL servers. They turn a query into reads and writes of rows, look up the ranges, and remember what they looked up. If a range has moved, its old server says so, and the SQL server looks it up again.

There's a cost. Rows added in rising order all land in the last range, which gets hot. Go deeper has a fix.

Priya's row and Kenji's are now on different servers. We'll follow only Priya's side until step 6. First, a worse problem: when a range server dies, its ranges are gone.

## Step 4: Keep every range in three regions {#three-regions}

The whole Frankfurt region goes dark, a second after Priya's screen says "paid". Her payment must still be there.

> Think first: Frankfurt can go dark a second after we tell Priya "paid". What has to be true before we tell her?

It must already be saved in another region. So keep three copies of each range, in Frankfurt, Virginia and Tokyo. One copy is the **leader**. It takes every change, adds it to the range's log, and sends the entry to the other two.

{{figure: log-copies@three-regions}}

How long does the leader wait before it answers?

| Option | Verdict |
|---|---|
| Not at all. Answer, and copy a moment later | Breaks: when the region dies, the last payments it confirmed die with it |
| Until three buildings in one region have it | Breaks: safe from a dead building, but not from a lost region |
| Until all three regions have it | Breaks: one region out stops every payment in the world |
| Until two of the three have it | Our pick |

In {{fig:log-copies}}, the leader and Virginia have entry 42, so two of three do. The change is now final, and the leader answers. Nobody waits for Tokyo's copy.

If the leader dies, the two copies left choose a new one. Two of the three saved the entry, so at most one of these two has missed it.

And a copy never votes for one whose log is behind its own. So the new leader has entry 42.

Several copies agreeing on one order of changes, though some may be down, is **consensus**. Raft is a well-known method for it. Each range has its own group of three, so a dead server only disturbs the ranges it held.

Every SQL server depends on the directory. So it's kept the same way, as a range with a copy in every region.

The cost is the ocean. A range led from Frankfurt waits {{trip_eu_us_ms}} for Virginia on every change. And everything is stored three times.

A group may choose any of its three copies as leader. For Priya, it matters a lot which.

## Step 5: Lead each range from its customers' region {#home-leader}

Priya's range happens to be led from Tokyo. She opens her app in Frankfurt, and each look at her balance takes {{trip_eu_asia_ms}}. We promised {{local_read_ms}}.

> Think first: Every range has a copy in Frankfurt. Can that copy just show Priya her balance?

Not safely. That copy may be a payment behind, and nothing tells it so. Priya could see 80, look again, and see 100.

So bring the leader to her. Account numbers begin with the home region, so also cut the table wherever the region changes. Now a range holds only European accounts, or only Asian ones. Each group keeps its leader at home, and Priya's newest balance is in Frankfurt.

One danger is left. A leader that's been cut off might not know it's been replaced, and go on showing an old balance.

It could ask one other copy "am I still the leader?" before every answer. But the nearest is in Virginia, {{trip_eu_us_ms}} away, as {{fig:read-wait}} shows.

{{figure: read-wait}}

So the leader gets a promise in advance. The other copies agree not to choose another leader for {{lease_s}}. That promise is a **leader lease**, and the leader renews it long before it ends. While the lease holds, the leader answers from its own copy, without asking anyone.

The leader counts its {{lease_s}} from when it asked. The others count theirs from when they agreed, a moment later. So the leader's time is up first, and it has stopped before anyone else may lead. That holds as long as no clock runs much too fast or slow.

The cost comes when a leader dies. Nobody can replace it until its lease ends, so its ranges pause for up to {{lease_s}} and a little more. And a customer far from home still waits for the ocean.

Priya's row is now led from Frankfurt, and Kenji's from Tokyo. Her payment has to change both.

## Step 6: Commit on two continents or on neither {#two-ranges}

Frankfurt takes 20 from Priya and commits. Then it asks Tokyo to add 20 to Kenji, and Tokyo says no. His account was closed this morning. Priya is at 80, and nobody got the 20.

> Think first: Priya's row is led from Frankfurt, Kenji's from Tokyo. How do both change, or neither?

{{figure: two-sides}}

We could give Priya her 20 back. But until then, anyone can see that the money is missing. Telling both to commit at the same moment is no better: one may still refuse.

So ask both before either commits. The SQL server that runs the payment first reads and locks both rows. Then it works in two phases.

1. It asks each range to get ready. The range checks that it still holds the locks and that the change is allowed. It saves a promise on two of its three copies, and says yes.
2. If both said yes, the SQL server tells both to commit. If either said no, or didn't answer in time, it tells both to cancel.

{{figure: asked-first}}

This is **two-phase commit**. Once a range has said yes, it can't back out by itself, because the other side may be counting on it. Neither row is freed until its range hears the outcome, so no other payment can work from one side alone.

A payment inside one range needs none of this. One log entry changes both rows.

The costs are more trips across the ocean, and two rows that stay locked while they happen. And the decision itself is in one place only: the SQL server's memory. Remember the problem from the start.

## Step 7: Make the decision outlive the server {#saved-decision}

Both ranges have promised, and the SQL server running the payment dies. Priya's range can't commit alone, since Tokyo may have said no. It can't cancel, since Tokyo may have been told to commit. Both rows stay locked.

> Think first: Both ranges have promised, and the server that decides dies. Where should the decision have been?

{{figure: silent-server}}

A range in this state is **in doubt**: it has promised, and doesn't know how the payment ended.

So save the decision where a dead server can't take it away: in the log of one of the two ranges. We use Priya's, because it's led near her and she's waiting. The SQL server still asks both to promise. But Tokyo's promise now goes straight to Priya's leader, so it arrives even if the SQL server has died.

When both promises are in, that leader writes "committed" in its range's log. Once two of the three copies have that entry, the payment has happened. Only then does anyone hear about it.

{{figure: saved-in-log}}

Now try the crashes again.

- The SQL server dies after both promises. That changes nothing: Priya's leader has both, writes "committed", and tells Tokyo.
- Priya's leader dies after "committed" is saved. The new leader has the same log. Tokyo hears nothing, asks Priya's range, and adds the 20.
- Priya's leader dies before any decision is saved. Tokyo asks, and there's nothing to tell it. After {{undecided_wait_s}}, the new leader writes "cancelled" in the log. Priya still has 100.

The first decision in the log is the only one, so a slow "commit" that turns up after "cancelled" is refused. And a promise names the rows it locks, so a new leader locks them again before it takes any other work.

Priya's screen is still spinning, so her app asks any other SQL server. Every payment carries an id of its own, saved as a row beside her account in the same transaction. If the row is there, she paid. If it isn't, her app sends the payment again with the same id.

So who can say whether Priya paid? One log entry. What does it cost in time?

{{figure: payment-time}}

In {{fig:payment-time}}, reading and locking Kenji's row takes {{trip_eu_asia_ms}}. Asking Tokyo and hearing back takes the same again. In the middle, Tokyo waits {{trip_us_asia_ms}} to save its promise in Virginia. Last, the decision takes {{trip_eu_us_ms}}.

Together that's {{transfer_ms}}, inside our limit of {{cross_limit_s}}. Two European accounts in different ranges take {{home_payment_ms}}.

Now step 2's exception. Priya's range holds the decision, so it can answer a look at her balance at once. Kenji's can't. For {{doubt_ms}} of the payment, Tokyo is in doubt.

Priya may already see "paid" while Tokyo hasn't heard. So Tokyo can't tell whether 50 or 70 is right. A look at his newest balance waits for the decision, and it waits longer if Priya's range loses its leader then.

The payment is now safe. But a report can still catch it halfway.

## Step 8: Add up every balance while payments run {#versions}

Mina, the bank's auditor in Tokyo, adds up every balance. If she locks every row, no payment can run until she's done. If she reads without locks, her total can be wrong.

> Think first: Mina's report reads millions of rows while payments run. How can its total be right without stopping them?

{{figure: mina-total@newest}}

She reads Kenji's 50 at 12:00:01. The payment commits at 12:00:02. She reads Priya's 80 at 12:00:03. Her total is 130, but the bank holds 150.

The fix is to stop writing over rows. Keep each row's old values, each with the time its payment committed. Both sides of a payment carry the same time, saved with the decision.

{{figure: row-versions}}

Mina's report picks one time, 12:00:01. From every row it takes the newest value that isn't later than that. {{fig:row-versions}} marks them: 50 for Kenji and 100 for Priya. The total is 150.

{{figure: mina-total@one-time}}

She takes no locks, so no payment waits for her. Payments still lock the rows they change, as before. This is **multi-version concurrency control**, MVCC for short.

It has two costs. Old values take disk, so a clean-up drops a value {{version_keep_h}} after a newer one replaced it. The newest always stays. A report that runs longer than that has to start again.

And if a row is in doubt when Mina reaches it, its payment may turn out to have committed before her time. So her read waits for the decision.

It all rests on the times. And they come from servers on three continents, each with its own clock.

## Step 9: Stamp payments in the order they happened {#clocks}

Suppose the server that stamps Priya's payment has a clock three seconds fast. She pays at 12:00:02, and it writes 12:00:05. She tells Kenji, and at 12:00:04 he marks the lamp shipped, on a server whose clock is right.

> Think first: Two servers stamp two payments, and their clocks differ. How can the later one always get the later time?

{{figure: two-clocks@as-stamped}}

In {{fig:two-clocks}}, the two times run in the wrong order. A report as of 12:00:04 shows a lamp shipped and not paid for.

Setting every clock from one time server leaves some error. Clocks drift, and the message that sets one takes an unknown time to arrive.

So ask for something weaker: a clock that knows how wrong it can be. Then wait out the error. Here it is with clocks that may be one second wrong either way.

1. The leader's clock reads 12:00:01. So the true time is somewhere between 12:00:00 and 12:00:02.
2. It stamps the payment with the latest of those, 12:00:02.
3. It waits until its clock reads just past 12:00:03. Now the true time is past 12:00:02 for certain, even if the clock is a second fast.
4. Only then does it say "paid", and free the rows.

{{figure: true-time}}

Kenji acts after Priya sees "paid". His server also takes the latest time it could be, and that's never earlier than the true time. So his stamp is later than 12:00:02, whichever server he's on.

This pause is called **commit wait**. It works for any known error, and a small one makes the wait short. So time servers in each region take their time from satellites or atomic clocks, which hardly drift, and keep every server within {{clock_error_ms}} of the true time. The wait is about twice that, {{clock_wait_ms}}, and it runs beside the save of the decision, which takes {{trip_eu_us_ms}} anyway.

{{figure: clock-wait}}

One server that hands out every time would keep the order too. But two of the three regions would cross an ocean once more for each payment, and it must survive losing its region.

Priya's payment has two leaders and needs one time. So each range puts a time in its promise, and Priya's leader picks one no earlier than either.

Leaders keep one more rule. A leader never gives a payment or a promise a time at or before one it has already answered a read for. Otherwise a payment could slip into the past that Mina has just added up.

With those rules, the lamp comes after the payment in every report, while each clock is within the error it claims.

{{figure: two-clocks@waited}}

The real cost is running the clocks. A server that can't be sure of its error has to stop stamping.

Mina is in Tokyo, and most of the rows she adds up are led from Frankfurt and Virginia.

## Step 10: Read from the nearest copy {#near-copy}

Every batch of European rows takes Mina {{trip_eu_asia_ms}}, and her report competes with payments for the leaders' time. Yet Tokyo has a copy of every row.

> Think first: Tokyo has a copy of Priya's range, perhaps a little behind. When can Mina safely read it?

Not whenever she likes. Two copies can be behind by different amounts, and then one shows a payment and the other doesn't.

But a copy that's behind is still complete up to some moment. If it knows that moment, it can answer for any time up to it. So each leader keeps closing the recent past.

At 12:00:06, the leader in Frankfurt adds a line to its log: "12:00:03 is closed". From then on, it gives no payment and no promise a time of 12:00:03 or earlier. When Tokyo's copy reaches that line, it has everything up to 12:00:03.

{{figure: near-copy}}

Mina asks for all balances as of 12:00:03. In {{fig:near-copy}}, Tokyo's copy of Priya's range holds 80, and Kenji's range holds 70. She gets 150 without leaving the region. A read like this, from a copy that isn't the leader, is a **follower read**.

Payments never use it, since they need the newest value.

The cost is age: the answer is about {{closed_lag_s}} old, which is fine for reports. A promise in doubt holds the closed time back, because nobody knows yet whether it will commit. And a copy asked for a time it hasn't reached waits a moment, then passes the read to the leader.

So far, all three regions were up.

## Step 11: Carry on when Europe goes dark {#region-lost}

At 12:10, Frankfurt is cut off from the world. Priya's range is led from there. Her money must be safe, and she must be able to pay.

> Think first: Frankfurt is cut off, but its servers may still be running. Who may take Priya's next payment, and from when?

Virginia and Tokyo stop hearing from Frankfurt, which may be dead or only out of reach.

1. They wait until Frankfurt's lease must have run out, {{lease_s}} at most.
2. They choose a leader between them. A copy never votes for one that is behind it, so nothing confirmed is lost. European ranges prefer Virginia, which is nearer.
3. The new leader finishes the payments it finds in doubt, by step 7's rules.
4. A router tells Priya's app to use the SQL servers in Virginia. It's the small service her app asks first, to learn which region to use. It runs in many places outside our regions, so it doesn't go down with one. She sees 80, and can pay.

Another copy taking over like this is **failover**.

All of Europe's ranges need a leader at the same moment, and every app tries again at once. So each copy waits a short random time before it asks for votes. Each app waits longer after every failed try.

{{figure: log-copies@region-lost}}

Frankfurt's own servers may still reach some customers. But its leader can no longer renew the lease, or get a second copy to save anything. So it refuses payments, and it refuses to call any balance the newest.

It has to. If both sides took payments, Priya could spend the same 80 dollars on each, and no merge brings that money back.

{{figure: outage-line}}

European payments stop for about {{pause_s}}, as {{fig:outage-line}} shows. We were allowed {{allowed_pause_s}}.

A row caught in the middle of a payment can take {{undecided_wait_s}} longer. Until Europe is back, Priya's newest balance comes from Virginia. That takes about {{trip_eu_us_ms}}, not the {{local_read_ms}} we promise on a normal day.

Each change now waits {{trip_us_asia_ms}} for the trip between Virginia and Tokyo. Only two copies are left, and both are needed, so one more dead server stops the ranges it held. And Virginia does Europe's work on top of its own, which is why we planned each server at half its limit.

Someone who can reach only Frankfurt can't pay, but can still see an older balance, with its time beside it. When the link is back, Frankfurt's copies take the entries they missed, and then the leaders move home.

## The final design {#final}

Here's the whole system on a normal day.

{{figure: map}}

Two flows run through it. The first is the payment we've been following.

{{figure: flow-pay}}

The second is Mina's report.

{{figure: flow-report}}

And here's what each part keeps. Losing what's in memory never loses a confirmed payment.

{{figure: stores}}

## In the interview {#interview}

Follow one payment aloud, and say where it gets stuck. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's kept, which regions, what must survive, how fast |
| 6 | Steps 1 to 3: one server, locks, ranges |
| 10 | Steps 4 and 5: three copies, two of three, a leader at home |
| 12 | Steps 6 and 7: two-phase commit, and a decision that survives |
| 8 | Steps 8 to 10: old values, clocks, reads from a near copy |
| 4 | Step 11: a region is cut off |

Expect a push on one of these. Each is answered above or under Go deeper.

- A server dies between the promise and the commit. Who decides?
- Two payments wait for each other. Who gives way?
- One account gets thousands of payments a second. What happens?
- What if a clock is wrong by more than it says?
- Why not five copies?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one payment, and freed it each time it got stuck.

1. A crash halfway: one log entry decides.
2. Two payments at once: lock at the read.
3. Too many changes: cut the sorted table into ranges.
4. A lost region: save on two of three copies, led from home.
5. Two continents: ask both sides to promise first.
6. A dead server: the decision lives in a range's log.
7. Reports: old values, as of a time that clocks agree on, from a near copy.
8. A region cut off: wait out the lease, then lead from elsewhere.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A range that gets too hot {#busy-range}

A range can be small and still busy. So servers also cut a range in two by its load, and move the halves apart. That doesn't help when order numbers always rise. Every new order lands in the last range, and after a cut the new last range is just as hot.

{{figure: rising-numbers}}

The fix is in the key, the value a table is sorted by. Put a letter in front, picked by a hash of the order number. New orders then spread over as many places as there are letters. The cost is that listing orders by number means asking every one.

A range can move while payments go on. The new server joins the range's group as an extra copy, and takes the rows and then the log. Once it has caught up, it replaces the old copy. A leader hands over the lead first.

A customer can move too. If Priya goes to live in Tokyo, her balance stays right, but each look crosses an ocean. So one transaction gives her an account number that begins with `asia`, and leaves a note at the old number that points to it.

### A shop that thousands pay at once {#busy-shop}

Kenji's lamp goes viral. A payment from Europe locks his balance row in Tokyo until the decision is back, {{transfer_ms}} in all. Only one can hold it at a time. So his shop takes {{shop_rate}} from Europe at most, however many servers we have.

{{figure: shop-rows}}

So stop changing one row. Each payment adds a row of its own to a table of payments into the shop. New rows don't wait for each other.

Now and then, a small job adds the new rows to the balance. It first lists them with a read that takes no locks. Then one transaction locks the balance and only those rows, adds them, and marks them as counted. It doesn't lock the gap after them, or every new payment would wait for it.

His newest balance is then the saved one plus the rows not counted yet. When he pays money out, the check locks the same way. A payment that arrives meanwhile only adds money, so missing it is safe. Paying out is slower than being paid, which suits a shop.

His new rows are neighbours, so they all go to one server, and we plan {{server_writes}} on each. Above that, spread them too, with a letter in front picked by a hash of the payment's id.

### Two payments that wait for each other {#waiting-circle}

Priya pays Kenji, and locks her row first. At the same moment, Kenji repays Priya, and locks his row first. Each now needs the row the other holds. This is a **deadlock**, and neither will ever finish.

{{figure: waiting-circle}}

The rule is that the older transaction wins. If it needs a lock that a younger one holds, the younger is cancelled and starts again. In the other case, the younger waits. So waiting only goes from younger to older, and can't form a circle.

A transaction that starts again keeps its age, so it becomes the oldest in the end, and wins. One that has promised is never cancelled this way. It already has every lock it needs, so it isn't waiting for anyone, and the older one can safely wait for it.

A SQL server can also die before it asks for any promise, and leave its locks behind. So it keeps telling each range that it's alive. A range that hears nothing for {{undecided_wait_s}} drops those locks, and refuses to promise if the payment turns up later.

### Three copies or five {#five-copies}

With three copies, a dead server in Frankfurt means its ranges are led from abroad until they are copied again. With five, a European range has two in Frankfurt, two in Virginia and one in Tokyo. Then the other copy at home leads. Every range keeps two at its own home, so an Asian one has two in Tokyo.

{{figure: five-copies}}

A change now needs three of five. For Priya, two are at home and one is in Virginia, so a payment is as fast as before. The cost is five saves for each change instead of three.

If all of Frankfurt is lost, three of five are left, and all three are needed. So a lost region plus a dead server still stops some ranges. What helps there is making new copies quickly, while a majority still stands.

Each range's leader notices a silent copy. If the server is back soon, it takes the entries it missed. After {{recopy_min}}, the leaders copy its ranges to other servers in the same region. Those leaders sit on many machines, so the work is shared.

Copies don't protect against a wrong `DELETE`. It reaches all of them. Old values help for {{version_keep_h}}, since we can read the table as of a minute before it. After that, we need a backup kept apart.

### The answer that never reached Priya {#lost-answer}

The payment commits, and the reply is lost. If Priya's app simply pays again, she may pay twice.

{{figure: lost-answer}}

So the app picks an id for the payment first, and sends it with every try. The transaction saves that id as a row beside Priya's account, in the same range. Such an id is an **idempotency key**.

The second try finds the row, changes nothing, and gets the first answer. If the first try is still running, its row is locked, so the second waits and then sees how it ended. If the first was cancelled, there's no row, and the second try pays.

These rows pile up, so a clean-up drops an id after a week, say. The app gives up on a payment after a day. So no try can arrive after its id is gone.

### When a clock can't be trusted {#bad-clock}

Each server asks several time servers, and drops any that disagree with the rest. Between answers its own clock drifts, so it adds that drift to its error. If it can't reach the time servers, the error keeps growing, and so does commit wait. Past a limit, the server hands its leases to other copies and stops stamping.

Say a clock is wrong by more than it claims. No confirmed payment is lost, and locks still work, since neither uses the time of day. What breaks is order: a report could show the lamp and not the payment. And if a clock runs far too slowly, a leader could think its lease still holds, and show an old balance.

A cheaper way needs no special clocks. A **hybrid logical clock** is an ordinary clock with a counter. Servers send their time with every message, and a server that sees a later time moves its own forward. So anything that passes through the database in order gets times in order.

But if Priya phones Kenji, the database never sees the call, and the lamp may get the earlier time. And a reader that finds a value slightly later than its own time can't tell which came first, so it may have to start again.

### Indexes and joins {#indexes}

An index is a second sorted table that points to the first. Orders are sorted by order number. To find a shop's orders quickly, keep an index sorted by shop.

{{figure: index-ranges}}

The index has ranges of its own. So one new order may write to two ranges, and then it needs two-phase commit. For a join, which matches rows of two tables, each range filters its own rows first, so only the ones needed travel.

Adding an index takes stages, because SQL servers learn of it at different moments. First every server deletes from the new index, then writes to it. Next a job fills in the old rows, and only then do queries use it. No server may be more than one stage behind.

### Other ways {#other-ways}

**One ordinary database in one main region.** If one server can save your changes, this is far simpler. A copy in another region confirms each change, and the others serve reads. But most customers cross an ocean for every payment, even to a neighbour.

**Every region takes writes, and they merge later.** That suits a shopping basket. It can't stop Priya from spending the same money twice.

**A payment in steps, with an undo for each.** Each side commits alone, and a later step undoes the first if the second fails. It suits two banks with separate databases. But everyone can see the steps in between.

**One order for everything first.** A single log puts all transactions in order, and every region runs them in that order. But each transaction must say first which rows it touches, and all wait for that log.

**Answer once every promise is saved.** If a payment counts as committed once all its promises are saved, Priya needn't wait for the decision too. That saves a trip. But after a crash, finding out what happened means asking every range that took part.
