## The question {#question}

Petra is selling an old camera on an auction site. She sets a starting price and an end time: Sunday, 8:00 PM. Bidders raise the price until the clock runs out, and the highest bid that came in time wins.

Everyone with the page open should see each new price soon after it changes. Design the site behind it.

{{figure: question}}

Here's one problem to keep in mind. Three bids reach us around 8:00, as {{fig:last-second}} shows. Our servers are busy. We get to Grace's just before 8:00, and to the other two just after.

{{figure: last-second@puzzle}}

Hugo's bid is the highest. Grace's is the only one we looked at before the end. Anil's reached us in time, but we got to it late. Who won the camera? Step 10 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What makes a bid valid? | It arrives before the end, from someone other than the seller, and is at least $5 over the current price. The first bid must reach the starting price. |
| If a bid comes in the last second, does the end move? | No. The end is fixed, and a bid must reach us before it. |
| How soon must bidders see a new price? | Within a second. |
| How busy is it? | About {{daily_bids}}, busiest on Sunday evening. A few star items have {{star_watchers}} open on them at the end. |
| What do you need for disputes? | Every bid, taken or refused, in the order we judged it, with the answer we gave. For a year. |
| Can a bidder take a bid back? | No. A bid stands. |
| Who takes the winner's money? | A payment system we already have. Hand it the winner and the price. |

So the site must do five things:

- Let a seller list an item.
- Take a bid only if it's valid, and tell the bidder the answer.
- Show the current price to everyone watching.
- Name one winner once the time is up, and tell the winner and the seller.
- Keep every bid and its answer.

It must also keep three promises. A bidder who was told "you lead" is never forgotten, even if a machine dies. The winner depends only on the bids that came in time, not on how fast we were. And one crowded auction doesn't stop the others.

We're not building search, photos, payment or delivery. We also leave out messages to people who have left the page, such as "you've been outbid". Automatic bids and an end that moves come back under Go deeper.

## The numbers that matter {#numbers}

On an ordinary Sunday evening, all the auctions together get {{peak_bids}}. One database can take about {{db_writes}}, even if each save waits for a second machine.

Endings come on top. When many small auctions end at 8:00, their last bids share one second. The database has room for {{spare_saves}}, so a bid each on a few thousand of them still fits.

The size of the site isn't the problem yet. So we start with bids that meet, not with machines.

One star auction is different. In its busiest second it gets {{star_bids}}, more than the whole site gets in an ordinary one, and they all want to change one price. Step 9 comes back to that.

Then there are the watchers. If every open page asked for its price once a second, that would be {{poll_rate}}. Step 7 finds a better way.

{{all-numbers}}

## Step 1: Take bids and show the highest {#one-row}

Petra lists her camera from $100. Bidders raise the price, and everyone wants to know who leads. Start with the least that does that.

> Think first: What's the least we must store to know who is winning the camera?

One row in a database table. It holds the item, the seller, the price, who leads, and when the auction ends. Listing the camera adds the row.

{{figure: auction-row@one-row}}

Bids go to a **bid service**, a few identical servers that take requests from pages. For each bid, the service reads the row and checks the amount. Then it writes the new price and the new leader.

The amount must be at least $5 over the price. That $5 is the **bid increment**, the least a bid must raise the price by. If nobody leads yet, the bid only has to reach the starting price.

```sql
-- Hugo bids $200 on the camera
SELECT price, leader FROM auctions WHERE id = 'camera';   -- 195
-- the bid service checks: 200 is at least 195 + 5
UPDATE auctions SET price = 200, leader = 'Hugo' WHERE id = 'camera';
```

To show the price, a page reads the row. Whoever leads when the time is up wins, so nobody has to search a list for the highest bid. The end time is only stored for now. Step 6 makes it count.

The design makes two calls for each bid, a read and then a write. There's a gap between them, and another bid can land in it.

## Step 2: Settle two bids in the same moment {#same-moment}

The price is $200, and Hugo leads. Grace bids $210 and Anil $205 in the same moment. The bid service reads the row for both, and both are checked against $200.

{{figure: price-falls}}

Grace's bid is written, then Anil's. The price falls from $210 to $205, and Grace has already been told that she leads.

> Think first: Grace's $210 and Anil's $205 are both checked against $200. How do we stop the price from falling?

The check and the change have to be one step. Databases have a way to do that.

> Know first: a **lock** on a row lets one change through at a time, and the others wait. A **transaction** is a group of changes that all happen or none do. It keeps its locks until it's saved.

| Option | Verdict |
|---|---|
| Read the price again just before writing | Breaks: the gap is smaller, and a bid can still land in it |
| Lock the row, check in the bid service, then write, in one transaction | Works at a cost: the row stays locked while the service talks to the database, so one slow server holds up every bidder |
| Check and change in one statement | Our pick |

The third one is a **conditional update**: one statement that checks the row, and changes it only if the check still holds.

```sql
-- Anil bids $205
UPDATE auctions SET price = 205, leader = 'Anil'
WHERE id = 'camera'
  AND (price + 5 <= 205
       -- a first bid only has to reach the starting price
       OR (leader IS NULL AND price <= 205));
```

{{figure: one-check}}

In {{fig:one-check}}, Grace's statement gets the row first, so Anil's waits. When it's his turn, the database checks the row as it is now. It finds $210, and changes nothing. Anil reads "too low, the price is $210".

Now the price can only go up. Later steps lean on that.

The cost is that bids on one item go one at a time. Bids on other items don't wait for them. And Anil was refused, but nothing says that he ever bid.

## Step 3: Keep every bid, taken or refused {#every-bid}

On Monday, Anil writes in: "I bid $205 before Grace bid at all, and you ignored me." The row says only that the price went to $210.

> Think first: Anil says he bid before Grace. What should we have written down to answer him?

Every bid, and the order we judged them in. So add a second table, with one row for each bid: who, how much, the answer, and the price it was judged against. Refused bids get a row too. Anil's was refused, so without that he'd be the one bidder with no record.

{{figure: auction-row@every-bid}}

Each bid also gets a number, from a counter on the auction's row. The counter goes up while the row is locked, so the numbers follow the order in which bids were judged. Times couldn't promise that. Two servers' clocks never agree exactly.

The number, the price and the bid's row all change in one transaction. The whole transaction goes to the database in one call, so the bid service never holds the lock while it thinks.

```sql
-- Anil's $205, in one call to the database
BEGIN;
UPDATE auctions SET last_bid = last_bid + 1
WHERE id = 'camera'
RETURNING last_bid, price;       -- locks the row, hands back 42 and 210
-- 205 is less than 210 + 5, so the price stays
INSERT INTO bids (auction, number, bidder, amount, answer, price_was)
VALUES ('camera', 42, 'Anil', 205, 'too low', 210);
COMMIT;
```

If a bid wins the lead, the same transaction also sets the new price and leader. So there is never a price without its bid.

The table is **append-only**: rows are added, and never changed. The accounts our servers use have no right to edit it.

On Monday, we can answer Anil. Grace's $210 is bid 41. His $205 is bid 42, judged against $210.

The cost is that a refused bid is now a write too, and takes its turn on the row. And all of it sits on one machine's disk.

## Step 4: Never forget a bid we said yes to {#two-copies}

Grace is told she leads at $210. A second later, the database's machine dies. A copy of it takes over, but it was a moment behind. It says that Hugo leads at $200, and Grace has stopped watching.

{{figure: lost-lead@behind}}

> Think first: Grace was told she leads, then the database's machine died and Hugo led again. When is it safe to say "you lead"?

Only once a second machine has the bid on its disk. The first one's disk doesn't help, because that's the machine that died.

So the main machine sends each transaction to two copies, also called replicas. A bid counts as saved once either copy has it on disk. This is **synchronous replication**: the answer waits for a copy.

{{figure: lost-lead@two-copies}}

| Option | Verdict |
|---|---|
| Copy each bid a moment later | Breaks: the last bids before a crash are lost, and near the end those are the ones that win |
| Wait for one of two copies | Our pick |
| Wait for every copy | Works at a cost: one slow copy stops every auction |

If the main machine dies, the copy that has every saved bid takes over, and the old machine is shut out so that it can't take bids too.

The cost is time. Each bid now holds its auction's row for about {{commit_ms}}, and most of that is waiting for the copy. While a copy takes over, bids fail for some seconds. The page then says "not sent yet", and tries again.

That brings a new problem. The bid it sends again may be one we already took.

## Step 5: Make a second tap safe {#resend}

At 7:55, Anil bids $220. We take it, but the reply is lost on the way. He taps again, and reads "too low, the price is $220".

That's his own bid. So he bids $225, against himself.

> Think first: Anil's $220 was taken, but the reply got lost and he taps again. How do we give him the right answer?

Refusing a second $220 from the same person doesn't help. He still isn't told that he leads.

Instead, his page gives the bid an id before it sends it the first time. Every resend carries the same id. This is an **idempotency key**, an id that lets us recognise a repeat and do nothing new.

{{figure: second-tap}}

The bids table allows each id once. When a bid comes in, the transaction first locks the camera's row, then looks for the id. If it's there, nothing changes, and Anil gets the saved answer: "taken at $220, bid 43".

The lock comes first for a reason. If two taps arrive at the same moment, the second waits for the first, and then finds its id. Without the lock, both could look and find nothing.

{{figure: auction-row@resend}}

The cost is on the page. It has to keep the id until it has an answer, even if Anil reloads it. If he changes the amount, that's a new bid with a new id.

Now the clock is getting close to 8:00.

## Step 6: End the auction once {#close}

At 8:00, a job reads the camera's row to name the winner. It finds Grace at $230, and emails her. But Anil's $240 took the row's lock a moment before 8:00, and its save ends a moment after. He's told that he leads.

{{figure: two-winners}}

Now there are two winners.

> Think first: At 8:00 a job reads that Grace leads, while Anil's $240 is still being saved. How do we end up with one winner?

Make the end a change to the same row, under the same lock.

| Option | Verdict |
|---|---|
| A timer in memory for each auction | Breaks: a restart loses the timers, and those auctions never end |
| Read the leader at the end time, and announce it | Breaks: a bid that's still being saved isn't seen |
| Close the row under its lock, and look for due rows every second | Our pick |

Each auction's row gets a state: open, then sold, or unsold if nobody bid. Closing the camera changes its state, so it has to wait for Anil's bid, like any other change to the row.

{{figure: one-close}}

A bid has a new check too. It's taken only while the row is open, and only if the database's clock says it's before the end. The bid reads that clock once it has the lock. So nothing is taken after the close, and the row names one winner.

Who closes the rows? A **sweeper**: a job that wakes every second, and finishes whatever is due.

```sql
-- the sweeper, every second
UPDATE auctions
SET state = CASE WHEN leader IS NULL THEN 'unsold' ELSE 'sold' END
WHERE state = 'open' AND ends_at <= clock_timestamp();
-- clock_timestamp() is the database's own clock, now
```

Then it looks for ended auctions that nobody has been told about. It emails the winner and the seller, hands the sale to payments, and marks the auction as told.

If the sweeper stops, a spare takes over. The result comes late, but it isn't wrong, since late bids are refused anyway.

If it stops between sending and marking, the spare sends again. A second email is harmless. Payments gets the auction's id with each sale, so it ignores the repeat.

There's a cost: the time a bid spends waiting for the row counts against it. That's fine while waits are short.

The camera has one honest winner now. But Grace only saw the $240 when she reloaded her page.

## Step 7: Show every bidder the new price {#live}

If each open page asks for its price every second, that's {{poll_rate}}. On an ordinary Sunday evening, only {{peak_bids}} could change one.

{{figure: asks-changes}}

> Think first: Millions of pages are open, and most prices aren't changing. How does Grace see Anil's $240 within a second?

Send a price when it changes, instead of waiting to be asked. For that, each open page keeps one connection open, such as a WebSocket, so that we can send at any time. A **gateway** is a server whose only job is to hold those connections.

| Option | Verdict |
|---|---|
| Every page asks once a second | Works at a cost: a cache, a fast store of ready answers, could take it. But nearly every answer is "no change" |
| The bid service sends each price to every page itself | Breaks: it doesn't hold the other bidders' connections |
| Publish once, and let the gateways pass it on | Our pick |

**Pub/sub** is a service that passes messages on by channel. Each auction has a channel, and a gateway with camera pages open asks for the camera's.

After a bid is saved, the bid service publishes one message there: "$240, Anil, bid 45". Pub/sub hands it to each gateway that asked, and each gateway sends it to its pages.

So a change isn't one message. It costs one for every page watching that item. Most items have few watchers, and step 8 looks at one with a crowd.

{{figure: fan-out}}

Messages can get lost. A page that misses the last one shows an old price, and its owner may not know that they've been outbid. So the database stays the truth, and the gateways check against it.

Every {{resync_s}}, a gateway asks which prices changed since a little before its last look, and sends its pages any that they lack. It does the same as soon as its own link to pub/sub comes back. And a page that reconnects joins the channel first, and then reads the price, so no change falls in between.

The cost is a fleet of gateways, and a page that can be {{resync_s}} behind when a message is lost.

One message for each change is fine for the camera. The guitar is another matter.

## Step 8: Keep up with a price that jumps {#latest-price}

A singer's signed guitar also ends at 8:00, with {{star_watchers}} open on it. Its price changes many times a second, and every change goes to every page.

It takes {{gateways}} to hold {{open_pages}}, so about {{star_on_gateway}} of the guitar sit on each. At {{star_changes}}, each gateway has to send {{star_sends}}. It can send about {{gateway_sends}}.

> Think first: The guitar's price changes dozens of times a second, for {{star_watchers}}. Does every page need every change?

No. The price only goes up, so the newest one says everything the older ones did. The gateway can skip the rest.

{{figure: skip-prices}}

When a price comes in after a quiet moment, the gateway sends it at once. Then it waits {{send_gap_ms}}, and sends only the newest price that came in meanwhile. In {{fig:skip-prices}}, $900 goes out at once. $905 and $910 are skipped, and $920 goes out when the wait is over. This is **coalescing**: several waiting updates become one, with the newest value.

{{figure: send-load}}

Now a gateway sends at most {{calm_sends}} for the guitar.

Each price also carries its bid number, and a page ignores a number lower than the one it shows. So a late or repeated message does no harm. A bidder's own answer goes to one page only, so it's sent at once and never skipped.

More gateways would work too, since each would hold fewer of the guitar's pages. But that's several times the machines, to show prices that nobody can read that fast.

The cost is that a price can come {{send_gap_ms}} later, and a page doesn't show every raise. The bids table has them all.

The watchers are served. The guitar's bids still all want one row.

## Step 9: Take thousands of bids on one item {#line}

In its busiest second, the guitar gets {{star_bids}}. Each one holds the guitar's row for {{commit_ms}}, so the row takes {{row_rate}}. The rest wait, and step 6 counts that wait against them. Most would be refused as late.

{{figure: star-load}}

> Think first: The guitar gets {{star_bids}}, and its row takes {{row_rate}} one by one. Each must be judged against the last. What can the bids share?

They can share the save. Judging a bid is one comparison, which takes almost no time. The slow part is waiting for a second machine, and one wait can cover many bids.

| Option | Verdict |
|---|---|
| Split the auction over several rows | Breaks: a bid must beat every bid before it, so each one would need all the rows |
| Refuse low bids without saving them | Works at a cost: one row may keep up, but those bidders have no record, and we promised one |
| Judge bids in a shared memory store, such as Redis | Works at a cost: fast, but its copy is usually a moment behind, so a crash can forget a leader |
| Let bids line up, and save them in batches | Our pick |

So the bid service no longer touches the price. It adds each bid to a **log**, such as Kafka: a list on disk that only grows, read in the order things joined it. The log keeps each entry on a second machine too. Once it's there, the bidder's page shows "in line".

The log is split into parts, and the auction's id picks the part. So all of the guitar's bids stand in one line. Each part is read by one **bid worker**.

{{figure: one-batch}}

The worker takes every bid that's waiting, and judges them in order, in memory. Then it saves all their answers and the last price in one transaction. While that runs, the next bids line up. After each save, it publishes the price and the answers, and the gateways pass them on.

Is that enough? A busy batch takes {{batch_ms}} to save, longer than one bid, because it writes dozens of rows. At {{star_bids}}, about {{batch_bids}} line up in that time, and go into the next batch.

If more come, the batch grows, up to {{batch_cap}}. The rest wait for the next one.

On a quiet evening, a batch is often one bid. That's one save per bid, as before, plus the line.

A bid can join the line twice, so the worker looks for repeats before it judges. A repeat's id is already in the database, or came earlier in the same batch. It must check both. The table takes each id once, so a second copy would undo the whole save.

A repeat isn't judged. It gets its saved answer published again, even after the auction has ended. So Anil still reads "taken", and never "too late".

The cost is an answer in two parts: "in line" first, then "you lead" or "too low" a moment later. A page with no answer after a few seconds sends the bid again, with the same id. And an item that shares its part with the guitar waits behind the guitar's bids. The camera does.

And the puzzle from the start is back. A bid can now be in line before 8:00 and judged after it.

## Step 10: Decide who was in time {#in-time}

Anil's $240 joins the line at 7:59:59.9, behind the guitar's crowd, and one save is slow. The worker gets to Grace's $230 just before 8:00, and to Anil's just after. By step 6's rule, the clock now says that he's late. So Grace wins with $230, only because we were slow.

> Think first: Anil's $240 joined the line just before 8:00, and we get to it just after. Does it count, and whose clock says so?

It counts. Judge a bid by when it joined the line, not by when we get to it.

| Whose clock? | Verdict |
|---|---|
| The bidder's phone | Breaks: its owner can set it to anything |
| The server that took the bid | Breaks: each server has its own clock, so a late bid from a slow clock can pass while an earlier one is refused |
| The log, as the bid joins | Our pick |

Each part of the log has one machine in charge, its leader. Every entry joins there, and the leader stamps it with its own clock. This is the entry's **append time**. So one clock at a time judges every bid on the camera. It replaces step 6's check against the database's clock.

The worker goes down the line in order. The first entry on the camera stamped at or after 8:00 ends the auction. Everything behind it is too late.

If nobody bids after 8:00, no such entry comes. So the sweeper no longer closes the row. It adds a "close" entry to the camera's line, and the worker does the rest. A slow sweeper makes the result late, but the winner stays the same.

If the sweeper's clock runs fast, its entry may be stamped before 8:00. The worker ignores it. The camera is still open, so the sweeper adds another.

{{figure: last-second@in-time}}

That settles the camera. Grace's bid is taken. Anil's stamp is before the end, and his $240 beats hers, so he leads. Hugo's $300 is the first entry past the end, so it ends the auction, and he reads "too late". The close entry finds the camera sold, and changes nothing.

Anil wins, at $240. The rule decides it. Go by the worker's clock, and Grace wins. Go only by the close entry, and Hugo does.

The cost is that a bid must reach the log by 8:00, so the trip from the phone still counts against the bidder. The page says so. After 8:00 it shows "counting the last bids", until the worker reaches the end.

Everything about the camera now waits for one worker.

## Step 11: Carry on when a bid worker dies {#worker-dies}

Suppose the camera's worker freezes at 7:59:58, with a batch half done. After {{takeover_s}} of silence, another worker takes over its part of the log. Then the first one wakes up. It doesn't know that it was replaced, and it saves its batch.

> Think first: A worker freezes, another takes over, then the first wakes up and saves. How do we make sure each bid is judged once?

Telling the old worker to check first doesn't help. It could freeze again between the check and the save. So the database has to refuse the save itself.

Give each part of the log an owner number, which goes up with every new worker. The database keeps one row per part: the owner number, the next entry to judge, and where the last batch began. An owner number used this way is a **fencing token**: it shuts out whoever had the part before.

```sql
-- a new worker takes part 3
UPDATE parts SET owner = owner + 1 WHERE part = 3
RETURNING owner, next_entry, batch_start;     -- 8, 120, 70

-- in every save, in one transaction with the bids and prices
UPDATE parts SET next_entry = 170, batch_start = 120
WHERE part = 3 AND owner = 8 AND next_entry = 120;
-- if this changes no row, undo the whole transaction
```

{{figure: old-worker}}

The new worker raises the owner number first, then goes on from the saved place. In {{fig:old-worker}}, the old worker wakes before the new one has saved anything. The place hasn't moved, so a check on the place alone would let it through. But the owner is 8 now, not 7, so its save changes nothing, and it stops.

The place has its own use. It moves in the same transaction as the bids, so no bid is skipped or judged twice, wherever a worker stops.

Each worker publishes only after its save, so nobody hears the old one's answers. And it publishes one batch before it saves the next.

So a worker that dies can leave at most one batch saved but not published. The new worker reads the log again from where that batch began. Every bid there is a repeat now, so its saved answer is published again. The price goes out again too, and pages ignore a bid number they have seen.

The cost is a wait of about {{takeover_s}} on that part of the log. The bids keep their stamps, so nobody who was in time loses out.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Hugo's $200 bid, earlier on Sunday, from his tap to every page.

{{figure: flow-bid}}

If any step fails, Hugo's page has no answer. It sends the bid again with the same id, and it still counts once.

The second is the camera's end.

{{figure: flow-close}}

A price should show within a second. {{fig:price-path}} adds up a slow case, from one bidder's tap to another bidder's page.

{{figure: price-path}}

That's {{price_path_ms}} when nothing is failing. Most of it is the gateway's wait, so that's the part to shorten if the promise gets tighter. While a worker or a database copy takes over, prices stop for some seconds, and the page says so.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: bids that meet, the last second, and what happens when a worker dies. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a valid bid is, the fixed end, how soon prices show, disputes |
| 12 | Steps 1 to 4: one row, one check, every bid kept, a second copy |
| 8 | Steps 5 and 6: a second tap, and one end |
| 8 | Steps 7 and 8: sending prices, and skipping some |
| 12 | Steps 9 to 11: the line, who was in time, and a dead worker |

Say early that one database can take the whole site's bids on an ordinary evening. Many people start with a log and workers. Be ready to say which number asks for them. Without a star auction, steps 1 to 8 are a complete answer.

Expect a push on one of these. Each is answered under Go deeper.

- How would you add automatic bids, up to a maximum?
- What if a late bid should move the end?
- A bidder disputes a result a month later. What do you show?
- The log is down at 7:59:58. Who wins?
- A gateway dies just before 8:00. What happens to its pages?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, and let two things meet in the same moment, again and again.

1. One row holds the price, the leader and the end.
2. Two bids at once: check and change in one statement.
3. A bidder who complains: keep every bid, in the order it was judged.
4. A crash after a yes: wait for a second machine.
5. A second tap: the same id gets the saved answer.
6. A bid and the end: both need the same lock.
7. People who watch: send each price when it changes.
8. A price that jumps: send only the newest.
9. A crowd on one item: let bids line up, and save them in batches.
10. In time or not: the log's stamp decides.
11. Two workers: the database refuses the one that was replaced.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Bidding up to a maximum {#automatic-bids}

With **proxy bidding**, you give the site a secret maximum, and it raises for you. Grace's maximum is $300 and Anil's is $260.

{{figure: two-maximums}}

The price is the lower maximum plus one raise, so $265, and Grace leads. It never goes past the leader's own maximum. If two maximums are equal, the first in line leads, at that price.

The worker does this while it judges, so nothing else changes. The auction's row keeps the leader's maximum, which only the leader can see. The bids table records each automatic raise as the site's, so a dispute can be followed.

### An end that moves with a late bid {#moving-end}

Many sites use a **soft close**: a bid taken in the last {{late_window}} moves the end to {{late_window}} after that bid's stamp.

{{figure: moving-end}}

The worker saves the new end in the same transaction as the bid, and publishes it with the price. So the countdown on every open page moves too. The old close entry then has a stamp before the new end, so step 10's rule already ignores it. The sweeper adds another when the new end comes.

This takes away the reason to bid in the last second. The cost is that nobody knows when the auction will end. It does end, since each raise costs at least $5 more. Some sites also cap how far the end can move.

### Answering a dispute {#answer-dispute}

A month later, Hugo says his $300 should have won. His row shows bid 46, the log's stamp of 8:00:00.1, the answer "too late", and the price it was judged against.

We can also judge the camera again. Its rows hold every bid, stamp and number, so the same rules in the same order must name the same winner. A nightly job does this for some of the day's auctions, to find our bugs before a bidder does.

A year of bids is {{history_year}}. So after a month, a job copies ended auctions to cheap file storage, in files that can't be changed until the year is over. Then it removes them from the database.

Two kinds of tap have no row. One is a bid that never joined the line: its page said "not sent yet", never "in line". The other comes from the seller, or from someone who isn't signed in. The bid service refuses those at once, and we don't count them as bids.

### Refusing hopeless bids before the line {#low-bids-early}

Most of the guitar's bids are already too low when they arrive. The bid service could refuse them at once.

It listens to pub/sub, so it knows a recent price for each busy auction. That price may be old, but prices only go up. So a new bid below an old price is below the real one too. An old price can say no, but never yes.

It can't say no to a resend. Say Anil's $220 was taken, the reply was lost, and the price is now $230. His resend looks too low, but he should read "taken".

So the page marks every resend, and a resend always joins the line, where the worker finds its saved answer. Only a first send can be refused early. If the two answers disagree, the page believes the line's.

The cost is the record: bids refused early never join the line, so they have no number in the auction's order. Write them to a separate list with the price that refused them, and ask whether that's enough for disputes.

### When a great many auctions end at 8:00 {#same-end}

Sellers like round times, so thousands of auctions can end in the same second. The sweeper adds their close entries in batches, auctions with open pages first. Being late changes no winner, because the stamps decide. It only delays the result.

Their last bids come in that second too. A worker saves many auctions' bids in one batch, so the database sees far fewer saves than bids.

Several sweepers can share the work, each taking some of the parts. If two of them add the same close entry, the second finds the auction already ended.

### The log can't take bids at 7:59:58 {#line-outage}

The machine that leads the camera's part dies, and its copy needs five seconds to take over.

{{figure: line-outage}}

Bids can't join until then. Grace taps at 7:59:59, and her page says "not sent yet" and keeps trying. Her bid joins at 8:00:04, so it's too late.

Stamps now come from another machine, whose clock may differ a little. The rule still gives one answer, since the first entry past the end closes the auction, whatever comes behind it.

But the outage was our fault, so the line has to record it. When the copy takes over, it first adds an entry of its own: when it last heard from the old machine, and when it began to take bids.

The worker reads that entry before any bid that joined later. It marks an auction "on hold" if its end fell in the gap, or came within {{hold_s}} after it. An outage at 7:10 holds nothing that ends at 8:00. For the camera, pages show "the result is on hold" beside the last price, and the sweeper tells nobody that they won.

A person, or a rule agreed in advance, decides. The result stands, or the auction opens again for ten minutes. The choice goes in as an entry in the line, so it has its place in the order too.

### A gateway dies just before 8:00 {#gateway-dies}

Its {{gateway_conns}} all lose their connection at once. If they all came back in the same second, they could take down the other gateways.

So each page waits a random time first, up to {{reconnect_s}}. That spreads them to {{reconnect_rate}}. Until a page is back, it says "reconnecting" beside the price. A bid doesn't have to wait, since it goes to the bid service.

The others need room. Each takes in about {{moved_pages}} more, and a gateway can hold {{gateway_room}}, so there's space. They already hold the newest price of the auctions they watch. So most returning pages get theirs from the gateway's memory, not from the database.

### What breaks first as auctions grow {#growing}

Not the bids: workers save in batches, so under load the database saves less often than bids arrive.

The history does, but only at many times this size. The month in the database is {{history_month}}, before indexes and copies, and one machine holds that easily. When it no longer fits, split the database by auction id.

A batch must save bids and the worker's place in one transaction. So keep each part of the log and its auctions in the same database.

Next come the neighbours of a star. The camera waited behind the guitar's crowd. We know which items draw a crowd long before the end, so move each one to a part of its own. Do it hours ahead, with an entry in the old line that says where to go on.

Opening the page is another load. The photos and the text are the same for everyone, so a CDN, which keeps copies on servers near readers, can serve them. Only the price is live.

Last, bidders far away. An auction's log lives in one place, so a bid from across the world takes longer to join. The page can say so.
