## The question {#question}

When a page loads, its ad spaces are sold in an auction. Bids come from many advertisers, and the best valid bid wins at an exact price. Millions of auctions run every second, and each must end before the page is drawn. Design how bids are collected in time, how the winner and price are chosen, how budgets are kept from being overspent, and how slow bidders are handled.

Take one page. Mina opens a recipe on Saltbox, a cooking site. The banner above the recipe is one slot, and it has a minimum price. We'll follow that one auction from her page to the charge.

{{figure: question}}

Here's one problem to keep in mind. Bramble, an advertiser, has 3,000 left in its budget, counted in micro-dollars, millionths of a dollar. Two of our servers each win an auction for Bramble at 2,000, in the same millisecond.

Each reads 3,000, and each writes back 1,000, as {{fig:two-servers}} shows. Who paid for the second ad? Step 7 answers it.

{{figure: two-servers@reads}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many auctions run, and how bursty is it? | {{auctions_per_s}} on an average day, and the peak is {{peak_factor}} that. |
| Who bids, and how many are asked each time? | Outside bidders, each bidding for many advertisers. About {{bidders_per_auction}} are invited for each slot, chosen by the slot's rules. |
| How long do we have? | The page gives {{deadline_ms}} for the whole decision. How long you wait for bidders inside that is yours to choose. |
| Who holds the advertisers' money? | We do. Advertisers pay a budget in advance. Bidders pace their own bids, spreading spend over the day. |
| Which price does the winner pay? | That's open. Choose a rule and say why. Every slot has a floor price. |
| What if an ad is won but never shown? | Then the advertiser isn't charged. |
| Can the same request reach us twice? | Yes. Pages, gateways and our message queues all retry. A repeat must never charge twice. |

A **floor price** is the least a slot sells for. A bid below it can't win.

So the system must do four things:

- Invite the slot's bidders and collect their bids in time.
- Pick one winner and an exact price, at or above the floor.
- Never spend more of a budget than the advertiser paid in.
- Charge once for each ad really shown, and give back the money for any ad that wasn't.

How well: {{peak_auctions}} at peak, each answered within {{deadline_ms}}, whatever any bidder does. Prices are exact, and the same bids always give the same winner and price. One charge per auction, however often anything is retried.

We're not building ad review, fraud scoring (spotting fake traffic), the bidders' own models and pacing, reports for advertisers, or taking advertisers' payments.

Our running example: {{bidders_per_auction}} are invited to Mina's auction. Each bid names an advertiser, and we'll call each bidder by the advertiser it bids for here: Bramble, Kestrel, Larch, Otter and Wren. The rest send no bid. All money is in micro-dollars, and the banner's floor is 1,000.

## The numbers that matter {#numbers}

Three numbers decide this design. Each step does its own sums where they matter.

- **{{bid_requests_s}} at peak.** Every auction asks {{bidders_per_auction}}, so asking is the biggest load.
- **{{deadline_ms}} for each auction.** The whole auction fits inside it, so how long we wait for bidders is set from it.
- **{{peak_wins}} at peak.** Each win spends an advertiser's money. One big advertiser's share is too many for one busy row, so money will move to the servers ahead of time.

## Step 1: Run one auction for one slot {#one-auction}

Start with the least that picks the banner's ad: the highest bid at or above the floor.

> Think first: Mina's page needs one ad for the banner. What's the least that picks it?

Her page sends an ad request to our gateway, the front door that hands each request to a server. For now there is one auction server behind it.

The server reads the banner's rules from a rules table: its floor and its invited bidders. It asks each bidder in turn, as {{fig:mina-page}} shows, and keeps the highest bid at or above the floor. The winner pays what it bid. If no bid reaches the floor, the page gets no ad and shows a filler of its own.

{{figure: mina-page}}

Then the server takes the price from the winner's budget. Budgets live in the **ledger**: a database with one row per advertiser, holding its balance. In Mina's auction Bramble bids highest, 3,400, so Bramble wins and pays 3,400.

```sql
-- Bramble wins Mina's banner at its own bid
UPDATE balances SET balance = balance - 3400
WHERE advertiser = 'Bramble';
```

Last, the server answers the page with Bramble's ad. Nothing checked that Bramble could pay. It has only 3,000 left, so its balance goes below zero; step 6 comes back to that.

This works for one site with a few bidders. But the page waits for every bidder, one after another, and then for the ledger. With {{bidders_per_auction}} bidders and {{deadline_ms}}, the time doesn't add up.

## Step 2: Ask every bidder at once {#ask-at-once}

A typical bidder takes about {{bid_answer_ms}} to answer. Asked one after another, {{bidders_per_auction}} take {{in_turn_ms}}. That's well past the page's {{deadline_ms}}.

> Think first: Asking {{bidders_per_auction}} bidders one after another takes {{in_turn_ms}}. How do we fit in {{deadline_ms}}?

Send every bid request together, and wait for the answers side by side. This is a **fan-out**: one request sent to many at once. The auction now takes as long as its slowest bidder, not the sum of them all. {{fig:in-turn}} lays both on the page's time.

{{figure: in-turn}}

Asking fewer bidders in turn would also save time. But prices drop when fewer bidders compete, and one slow bidder could still hold the page.

The cost is load. Every auction still sends {{bidders_per_auction}} requests, so at {{peak_auctions}} we send {{bid_requests_s}}. That's the biggest load in the system. So we run many auction servers, all alike, and the gateway may hand any auction to any of them.

But the auction now waits for its slowest bidder. How slow is that?

## Step 3: Stop waiting at a fixed time {#cut-off}

About {{slow_pct}} of bid requests get no answer in time for the page. The bidder is busy, restarting, or lost the request, and most of those answer much later or never.

> Think first: Each bidder is late about {{slow_pct}} of the time, and we ask {{bidders_per_auction}}. What should Mina's page get when one is late?

That share looks small, but each auction asks {{bidders_per_auction}} bidders. If we wait for all of them, {{stall_share}} of auctions have at least one late bidder, and each of those misses the page. {{fig:held-up}} shows the share grow with the bidders asked.

{{figure: held-up}}

A retry doesn't help either: there's no time left for a second try.

So we stop waiting at a fixed time. Split the page's {{deadline_ms}} once, as {{fig:page-time}} shows. Our own work after the wait, picking, pricing and taking the money, gets {{own_work_ms}}.

The network trip from the page to us and back gets {{slack_ms}}. That leaves {{bidder_timeout_ms}} to wait for bidders.

{{figure: page-time}}

That wait is a **timeout**: how long we wait for an answer before going on without it. The moment it ends is the cut-off, when the server takes the bids that have come. A late bidder isn't in this auction. {{fig:mina-bids}} shows Mina's: Wren answered after it.

{{figure: mina-bids@arrive}}

Who keeps the time? The gateway can't see how long the trip in took, so it starts from the page's {{deadline_ms}} less the {{slack_ms}} for the trip. It passes that on, and the server counts it down on its own timer. No two machines' clocks are ever compared.

Anything that happens inside an auction's time is "on the clock", and it must be quick. Reading the rules table on every auction is a wait on the clock. So every server holds the slots' rules in memory, and changes reach the servers within seconds.

The cost: late bids are lost, at least {{late_requests_s}} at peak. And our own work must stay inside {{own_work_ms}}, so we run servers at {{target_util}} of what they can take.

## Step 4: Stop asking a bidder that keeps failing {#skip-failing}

At 20:15, Wren's bidder goes down. Mina's page is safe: the cut-off still comes on time. But every auction that invites Wren still sends it a request, and holds it open for the whole wait. And when Wren restarts, cold and slow at first, its full traffic arrives in the first second.

> Think first: Wren's bidder is down, and the cut-off keeps the page on time. Do we keep asking it?

Dropping Wren for good would be wrong. It comes back in minutes, and its advertisers would lose every slot meanwhile.

Instead, each server counts each bidder's late answers over the last {{breaker_window_s}}. When more than {{breaker_late_pct}} are late, far above the usual {{slow_pct}}, it stops asking that bidder for {{breaker_pause_s}}.

Then it asks it in {{probe_pct}} of auctions. While most of those answers come on time, it doubles that share every few seconds, until it asks Wren every time. If they turn late again, it skips Wren again.

{{figure: wren-down}}

This is a **circuit breaker**: a rule that stops calling a part that keeps failing, then tries it again a little. {{fig:wren-down}} shows Wren's three states. Wren's traffic comes back in steps while it warms up.

It's a trade. It saves requests and lets Wren come back, but a skipped bidder can't win, even once it has recovered. And each server decides alone, so for a few seconds some servers skip Wren while others still ask it.

Bids now arrive on time. Which one wins, and what does it pay?

## Step 5: Choose the price the winner pays {#price-rule}

The price rule is open, and our first design charges each winner its own bid. Look at what that makes a bidder do. Leave Bramble out until step 6, and take just Kestrel and Larch.

> Think first: Kestrel bids 3,100 and Larch 2,600 for Mina's banner. What should Kestrel pay, and why?

Say the banner is worth 3,100 to Kestrel. If it pays its own bid, bidding 3,100 gains it nothing. So it bids less, and guesses how much less. Every bidder does this, so a bid stops saying what an ad is worth, and prices swing with the guesses.

Instead, the winner pays the runner-up's bid. Kestrel's bid now decides only whether it wins, never what it pays. Bidding less than the ad is worth only risks losing a slot it wanted. So in one auction, with money to spare, the best bid is what the ad is worth.

Splitting the difference, halfway between the two bids, doesn't fix it. Each extra Kestrel bids still raises its price by half as much, so bidders still bid low.

This is a **second-price auction**: the winner pays the runner-up's bid, not its own. A lone bidder would pay nothing, so the price is never below the floor.

{{figure: price-rules}}

{{fig:price-rules}} shows Kestrel's price under each rule: 2,600 with Larch, and the floor, 1,000, with Larch late.

> Know first: keep money in whole units. A price kept as a fraction, such as a third of a cent, can't be stored exactly, and millions of wins drift. So every amount is a whole number of micro-dollars.

The cost: the price depends on which bids came in time, so a late bid can cost the site a little. And every slot needs a floor kept up to date.

## Step 6: Remove bids that can't count, then price {#filter-first}

Some bids that came in time shouldn't count at all. Bramble bids 3,400 but has only 3,000 left. Kestrel's bidder sent two bids for Kestrel, one for each of its ads: 2,900 and 3,100.

> Think first: Bramble's 3,400 is the top bid, but Bramble has 3,000 left. When does Bramble's bid go, and whose bid sets Kestrel's price?

Price first, and it goes wrong twice. Bramble's 3,400 wins, with Kestrel's 3,100 setting its price, and Bramble can't pay that either. Drop Bramble and price again, and Kestrel's own 2,900 sets Kestrel's price. Neither price came from a bid that should count.

So the server works in a fixed order.

1. Remove bids that are malformed, below the floor, or more than the advertiser has left. A bid within the balance is always payable, since the price is never above the bid.
2. Keep each advertiser's best bid, so no advertiser sets its own price.
3. Sort, and price the winner at the runner-up's bid or the floor.

{{figure: mina-bids@priced}}

{{fig:mina-bids}} runs Mina's bids through it. Otter's 900 is below the floor, and Bramble's 3,400 is over its 3,000. Kestrel keeps its 3,100, wins, and pays Larch's 2,600.

Order matters inside the list too. Say Kestrel had only 3,000 left. Removing first drops its 3,100 and keeps its 2,900, which still wins. Keeping the best first would drop the 2,900, then remove the 3,100, and Kestrel would lose a slot it could pay for.

One more rule keeps it repeatable. Two equal bids need a **tie-break**: a fixed rule that orders them the same way every time.

We order them by a hash of the auction id and the advertiser. A hash turns those into a number that looks random but never changes. Never break a tie by which bid arrived first, or running the auction again could pick a different winner.

The cost: "has left" is read from the ledger before the price is set, so every auction reads a balance on its clock. And the balance is read, then written. Remember the problem from the start.

## Step 7: Spend the last of a budget once {#spend-once}

Here's the problem from the start. Bramble has 3,000 left. Two servers each win an auction for Bramble at 2,000, in the same millisecond.

> Think first: Two servers both read Bramble's 3,000 and both win at 2,000. What does each write, and how do we stop it?

Each server reads 3,000, sees enough, and writes back 1,000. Bramble's balance says 1,000, but 4,000 was spent from 3,000. {{fig:two-servers}} shows the two writes. This is a race: two servers act on the same row, and the result depends on their timing.

{{figure: two-servers}}

Keeping a count on each server and telling the ledger later is worse. Neither server sees the other, so each could spend all 3,000.

So the check and the spend become one step at the ledger. One statement subtracts the price only if the balance covers it. The database runs it under the row's lock, a hold that makes other writers to that row wait their turn.

```sql
-- a win for Bramble at 2,000
UPDATE balances SET balance = balance - 2000
WHERE advertiser = 'Bramble' AND balance >= 2000;
-- one row changed: spent. No row changed: refused.
```

This is a **conditional update**: one statement that changes a row only if a check on that row holds. In {{fig:bramble-row}}, Server A's statement runs first and leaves 1,000. Server B's runs next, finds too little, and changes nothing.

{{figure: bramble-row}}

A refused win drops that bid, and the server prices again from the bids left, in the same order as step 6. The ledger decides; no server's earlier read does.

The cost is time. Every win is now a write to the ledger, on the auction's clock, and it waits its turn on that advertiser's row. At peak that's {{peak_wins}}.

## Step 8: Keep the ledger out of most auctions {#money-ahead}

Some advertisers win far more than others. Cobalt, a big airline, takes {{big_share_pct}} of all wins. That's {{big_direct_tps}}, all on Cobalt's one row.

> Think first: Cobalt's wins would put {{big_direct_tps}} on one ledger row that takes {{row_txn}}. Where can the money be instead?

{{fig:ledger-load}} draws those to scale. One row takes about {{row_txn}}, because each change waits for the row's lock.

{{figure: ledger-load@direct}}

Sharding doesn't fix it. A shard is one of several databases that each hold part of the rows. A change on every win needs {{direct_shards}}, and Cobalt's row still sits on one of them.

Splitting Cobalt's balance over many rows makes each row fit. But every win still waits for the ledger on the clock, so a slow ledger slows every page.

Caching the balance on each server is worse. Each server spends the copy it holds, so the money is spent once per server.

So we move money to a server before it's spent. A budget service takes {{lease_micro}} from Cobalt's balance, with the same one statement from step 7. It hands that money to one server for {{lease_ttl_s}}. That's a **lease**: money handed to one server for a set time, to spend without asking.

{{figure: cobalt-money}}

The server spends Cobalt's wins from its lease, with no call over the network. Many auctions on that server share the lease, so the check and the subtract are one atomic step in memory. For Cobalt, "has left" in step 6 now means what that lease holds.

Cobalt can't be overspent. The money left the balance before any of it was spent, so what the servers hold plus the balance never passes what Cobalt paid in.

A busy server spends Cobalt's lease in under a second, so it asks for the next one in the background before it runs out. Each ask carries an id, so a retried ask isn't granted twice. When a lease ends, the server gives back what's left; step 11 says when that's safe.

{{figure: ledger-load}}

Cobalt's row now takes {{big_refills}}, one change per lease. That's {{hot_row_util}} of what the row can take.

Leases aren't for everyone. A server takes them only for the advertisers that win most on it, about {{advertisers_per_server}}, who make nearly all its wins. The rest, Bramble among them, spend as in step 7: one conditional update per win, inside our {{own_work_ms}}.

If the ledger is slow, the server stops waiting and the page shows its filler. The spend may still go through; step 9 brings that money back.

Leases cost three things. Money sits on servers until it's spent or given back. Near a budget's end, the last of it is scattered over many servers, so one with an empty lease drops Cobalt's bids while money is left elsewhere.

And the ledger must not forget a lease. A replica is a copy of a database, and one updated a moment late loses the last changes if it takes over. So each ledger shard keeps a copy that is written before a change counts.

When a shard fails, that copy takes over within seconds: a failover. Cobalt's leases last under a second, so during a failover Cobalt's bids drop, and so do those of small advertisers on that shard.

A win now spends from a lease on the spot. But an ad that's won isn't always shown.

## Step 9: Charge only for ads that were shown {#charge-on-show}

Mina closes the page before the banner is drawn. Kestrel won, but nobody saw its ad, so Kestrel must not pay.

> Think first: Mina closes the page before the banner is drawn. When should Kestrel pay, and how do we know?

Only {{render_pct}} of won ads are really shown, and two plain answers both fail. Charge for good at the win, and advertisers pay for every ad nobody saw. Spend nothing until we hear the ad was shown, and a server can't tell what a budget has left, so it overspends.

So money moves three times. It's spent at the win, as now. It's settled, kept for good, once we hear the ad was shown. And it's given back if no word comes.

The word comes from the page. When the ad is drawn, the page sends an **impression beacon**: a small request saying this auction's ad was shown. An impression is one showing of an ad. A tracker, a small service of ours, takes the beacons.

Both go to a log: a store that keeps records in order, for readers to take at their own pace and read again. The auction server writes a win record to it without making the page wait, and resends it until the log confirms it. The tracker writes each beacon to it.

A win spent at the ledger needs a record too, since the server may have given up waiting. So the ledger writes a spend record, naming the auction and the price, in the same transaction as the spend, and copies it to the log. If the server gave up, no beacon comes, and the money comes back.

A settler, a worker that settles wins, reads the log. The log is split into parts by auction id, so a win and its beacon land in the same part, read by one settler.

The settler keeps a wins table, one row per win. A win record fills in the row's price, and a beacon marks it seen. Whichever comes first makes the row, and the win counts as shown once it has both.

{{figure: life-of-win}}

{{fig:life-of-win}} shows both endings. No beacon within {{beacon_window_min}}, and the settler gives the price back. Each settler sees only a slice of an advertiser's wins, so give-backs pass through a second log, split by advertiser. There one settler adds up each advertiser's refunds over {{settle_batch_s}} into one ledger change.

The cost is money held. About {{held_unrendered}} is held at any moment for ads that will never be shown. Now and then a beacon comes after its money went back; Go deeper covers that.

The log, the page and the tracker all retry, though. A beacon can arrive twice.

## Step 10: Charge once, however often a record repeats {#charge-once}

Mina's page sends its beacon twice. The log hands the settler Kestrel's win record twice. And her page, timing out, asks for an ad again, so a second server runs her auction too.

> Think first: Mina's beacon arrives twice, and her page's retry ran her auction on a second server. How is Kestrel charged once?

Check-then-charge fails here as it did in step 7. Two copies both check before either writes. Remembering recent repeats in memory fails too: copies on different settlers, or after a restart, slip through.

The fix is an **idempotency key**: an id carried by a request or record, so a repeat of it is spotted and ignored. Ours comes in two parts.

The gateway makes one auction id from the page's request id, so a retried request keeps it. Each server that runs the auction adds a run id of its own. The wins table's key is the auction id and the run id. Both the win record and the beacon write that one row, whichever comes first, and a copy changes nothing.

```sql
-- Kestrel's win record fills in the price; a copy changes nothing
INSERT INTO wins (auction_id, run_id, advertiser, lease_id, price)
VALUES ('a-7f3', 'b', 'Kestrel', 'l-19', 2600)
ON CONFLICT (auction_id, run_id) DO UPDATE
  SET advertiser = 'Kestrel', lease_id = 'l-19', price = 2600
  WHERE wins.price IS NULL;

-- its beacon marks the row seen; a copy changes nothing
INSERT INTO wins (auction_id, run_id, seen)
VALUES ('a-7f3', 'b', true)
ON CONFLICT (auction_id, run_id) DO UPDATE
  SET seen = true
  WHERE NOT wins.seen;
```

{{figure: repeats}}

The run id matters. Keyed by the auction id alone, the run that wasn't shown might write its row first, and the shown run's record would change nothing. With both, each run has its own row.

The ad the page gets names its run, and so does its beacon. So only the run that was shown is charged, as {{fig:retry}} shows. The other run gets no beacon, and its money goes back after the window.

{{figure: retry}}

Refunds need the same care. The settler saves each refund batch with an id first. Then it credits the ledger, which refuses an id it has seen, and only then marks the batch done. If the settler dies in between, it sends the batch again, and the ledger refuses the repeat.

The cost: a write per win and one more when it settles, which needs {{win_shards}}. That's more than step 8 refused for the ledger, but these writes are off the clock and spread evenly, with no hot row. Rows stay {{win_keep_days}}, far longer than any retry, then move to cheap storage.

Money still sits on servers, though. What if one dies holding it?

## Step 11: Survive a server that dies holding money {#server-dies}

A server holds leases for about {{advertisers_per_server}}, Cobalt among them, {{held_by_server}} in all. It dies halfway through a lease. What it spent is in the log, or lost with it.

> Think first: A server holding a lease of Cobalt's money dies. Is the money lost, or spent twice?

Nobody else can spend a dead server's leases, so the money is stuck, not spent twice. What matters is when it comes back, and how much.

Two quick answers are wrong. Give the lease back as soon as the server stops answering, and a server that's only cut off still spends it. Give back the whole lease, and what the server spent comes back too, so Cobalt gets those ads free.

So the settler does a **reconciliation**: it matches what was handed out against what was recorded as spent. Each win record carries its lease's id.

1. The lease's time runs out. The ledger marks it ended, and keeps it open until its leftover comes back.
2. The settler waits until every part of the log has been read past that time, plus a short grace for records still being resent.
3. A closing job asks every wins shard for the wins with that lease's id, and adds them up.
4. The ledger gets back the lease, less those wins, and the lease closes.

{{figure: crash}}

The ledger closes each lease once, only if it's still open. So a live server giving back its own lease and the settler can't both return it.

A live server gives back its leftover only after the log has confirmed every win record from that lease. Otherwise a lost record is a win the settler never sees, and if its ad wasn't shown, nothing would give that money back.

The clocks need one more rule. The server counts a lease's {{lease_ttl_s}} from when it asked, before the ledger granted it. So on the server's own clock the lease always ends first, and it never spends from a lease the ledger has closed, as {{fig:crash}} shows.

The cost: {{held_by_server}} is out of reach until those leases end. A win the dead server never sent isn't counted, so its money goes back with the lease; if its ad was shown, it was free. A record that comes after its lease closed is charged late, if money is left. Either way, nobody is charged twice.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mina's page getting its ad, on a normal day.

{{figure: flow-auction}}

The second is Kestrel paying for that ad, once it's shown.

{{figure: flow-charge}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the clock, the price rule, and money spent from many servers at once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the load, the page's time, who holds the money, the price rule |
| 10 | Steps 1 to 4: one auction, then asking at once, the cut-off and skipping failing bidders |
| 10 | Steps 5 and 6: the price, and the order that keeps it exact |
| 12 | Steps 7 and 8: spending once, then leases |
| 8 | Steps 9 to 11: charging on show, once, and a server that dies |

Don't open with arithmetic. Do each sum where it decides something: asking in turn against the page, the late share with {{bidders_per_auction}}, and Cobalt's wins against one row.

Expect a push on one of these. Each is answered under Go deeper.

- How many auction servers, and what if a zone goes?
- How big is a lease, and what load does the ledger see?
- A beacon arrives after the money went back. What now?
- Why not let the winner pay its own bid?
- Advertisers in two regions spend one budget. How?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one auction from Mina's page to the charge, and let each number or example break the last design.

1. One server asked each bidder in turn, and wrote the ledger on every win.
2. The page's time: ask at once, stop at a cut-off, and skip a bidder that keeps failing.
3. An honest price: the runner-up's bid or the floor, in whole micro-dollars.
4. An exact price: bids that can't count go first, then each advertiser's best is kept, then the price is set.
5. Two servers and one budget: one statement checks and spends.
6. One row that can't keep up: leases, money moved to the servers ahead of time.
7. Ads not shown, and records that repeat: beacons, a settler, and keys that spot repeats.
8. A server that dies: its leases end, and the settler gives back what wasn't spent.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Sizing the servers and a lost zone {#sizing}

One auction server can run about {{server_auctions}}. We plan to use {{target_util}} of that, so the peak needs {{servers_needed}}.

The servers run in {{zones}}, separate buildings with their own power and network. If one zone goes at peak, the other two must carry it all, so we run {{servers}}. Then each remaining zone runs {{zone_auctions}}.

{{figure: zone}}

If the load still outgrows the servers, shed what costs most first. Ask fewer bidders per auction, since asking is the biggest load, starting with those that rarely win. Only then answer some pages with no ad.

### How big a lease, and the ledger's load {#lease-size}

Spending isn't what loads the ledger. About {{active_advertisers}} are spending at any moment. Each server leases for only the {{advertisers_per_server}} that win most on it, and a lease ends every {{lease_ttl_s}} even when little of it was spent. So renewals set the load: {{refills_s}} across all servers.

The other wins, {{tail_win_pct}} of them, add {{tail_tps}}, one conditional update each. Refunds add {{settle_tps}}: the second log brings each advertiser's give-backs to one settler, which sends one change every {{settle_batch_s}}.

That's {{budget_tps}} in all, which needs {{ledger_shards}} at our planned use. A change on every win would need {{direct_shards}}.

A lease of {{lease_micro}} pays for about {{lease_wins}}. A busy server spends one of Cobalt's in {{big_lease_s}}, while most leases last their whole time. That's why a ledger that stalls for a moment stops Cobalt's bids.

A refinement sizes each lease by the server's own spend, a few seconds' worth. Cobalt then rides out a stall, at the cost of more money held on servers.

An advertiser that wins far more often than Cobalt is split into several rows, each lending its own leases.

### A beacon after the refund, a win never logged {#lost-records}

The window is a trade. A longer one holds more money for ads never shown; a shorter one refunds wins whose beacons were only slow. At {{beacon_window_min}} we hold {{held_unrendered}}.

{{figure: late-beacon}}

A beacon after the window finds its win given back. The give-back moved the row from open to given back in one atomic step, only if no beacon had been seen. So a beacon and a give-back can't both win.

The settler then sends the ledger a late charge whose id is the auction id and run id. The ledger refuses an id it has seen, so a copy of the beacon can't charge again. If money is left, the advertiser pays; if not, the ad was free.

A win record a dead server never sent is different. Its money left the balance with the lease, and the lease closes as the lease less its recorded wins. So that money goes back to the advertiser, and the ad, if shown, was free. It's never spent twice.

### Other price rules {#other-prices}

Many sellers now charge the winner its own bid. Bidders then shade their bids, bidding less than the ad is worth, and lean on tools that guess how much less. It's simpler to explain when bids pass through several sellers, which is why many moved to it.

A floor can also be set for each visitor, from what similar pages sold for. And one auction can sell several slots at once. Then each winner pays what it would take to keep its place, and the rules from step 6 still apply first.

### Several regions {#regions}

Each region runs its own auction servers and ledger shards, close to its pages. A spend can't cross an ocean inside our {{own_work_ms}}, so each region holds a slice of every budget.

Each advertiser has a home region, which owns its balance. It hands each other region a slice ahead of time, refilled like a lease. The cost is the same as near a budget's end: one region's slice runs dry while another still holds money.

### What breaks first, and what to watch {#watch}

- Many bidders slow at once: the late share climbs, and prices fall. Watch the late share for each bidder and in all.
- The biggest row near its limit: watch each row's changes a second, and split that advertiser's balance before it gets close.
- A slow ledger shard: the small advertisers on it lose auctions. Watch each shard's wait.
- The settler falling behind: then money is held for longer. Watch how far it is behind the newest record.
- Every day, add up the charges in the wins table and check them against the ledger's balances. Any gap is a bug to find.
