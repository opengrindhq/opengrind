## The question {#question}

Design the ads platform behind a search and video site that billions of people use. Thousands of advertisers pay for campaigns on it. Show how a campaign is set up and changed, how an ad is chosen before a page loads, how clicks are billed, and how serving survives a lost data center.

{{figure: question}}

We'll follow one advertiser the whole way. Kestrel Shoes is a running-shoe brand, and its campaign is wide: "running shoes" and words like it, in many countries. It has a daily budget of {{hot_budget}} and bids {{kestrel_bid}} for each click.

At 9:00, Noor searches "running shoes" in Lisbon. Three ads match, meaning their targeting fits her page, as {{fig:three-bids}} shows.

Kestrel bids 80 cents, and 3 in 100 people who see its ad click it. Pebble Running bids 120 cents, but only 1 in 100 click. Lark Sports bids 60 cents, and 5 in 100 click.

{{figure: three-bids@bids}}

Here's one problem to keep in mind. Kestrel's campaign is wide, so at the busiest hour it could win {{hot_share_pct}} of all the ads we show. How long does its day's budget last, and who pays for clicks on ads already shown when it runs out? Step 6 answers it.

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| How much traffic? | About {{requests_per_day}} ask for ads, each for up to {{ads_per_page}}. The busiest hour runs {{peak_factor}} the average. |
| How do advertisers pay? | Per click, at a price set when the ad is chosen. Shows are counted for reports, not billed. |
| How strict is a budget? | We never bill past a campaign's daily budget. If we show too much, we pay for the extra ourselves, so keep it tiny. |
| How fast must ads be chosen? | Within {{latency_ms}} on our side, before the page loads. |
| How soon must an edit show? | A new or changed campaign within about a minute. A pause, or a narrower targeting, within seconds. |
| What if a data center fails? | We run {{regions}}. Losing one must not stop serving, and no billed click may be lost. |
| Are all clicks real? | No. Repeats and bots aren't billed. And our own systems may deliver a click twice. |

A campaign's targeting is what it asks for: its words, its countries, the kinds of page. A show is one ad shown on one page. The share of shows that get a click is the **click-through rate**. Across the site it's {{ctr_pct}}, and Kestrel's is {{kestrel_ctr}}.

So we're building two halves that share one campaign. Serving picks up to four fitting ads for each page, fast. Money bills each real click once, never past the budget, and loses no bill.

We're not building the advertiser's screens, checks on what an ad says, tools that set bids, or invoices and tax.

## The numbers that matter {#numbers}

Five numbers decide this design. Each comes back in the step it decides.

- {{peak_rps}} ask for ads at the busiest hour, so no database sits on the way to an ad (step 2).
- Every ad fits in {{index_bytes}}, so each server can hold all of them (step 2).
- Scoring every match in full takes {{full_all_ms}} of one core's time, against {{latency_ms}} allowed (step 4).
- With nothing holding it back, Kestrel's budget could be gone in as little as {{hot_gone_min}} (step 6).
- Clicks come at {{peak_clicks}} at the busiest hour. Billing them needs a store of its own, and Noor mustn't wait on it (step 8).

{{fig:traffic}} draws the busiest hour to scale: the pages asking for ads, the ads shown, and the clicks.

{{figure: traffic@rates}}

## Step 1: Choose an ad and bill its click {#one-database}

Start with the simplest system that does the job: one database.

> Think first: What's the simplest system that picks four ads for a page and bills a click?

A campaigns table holds one row per campaign: its words, its countries, its bid, its daily budget, what it has spent today, and whether it's live. Its ads sit in a second table. When Kestrel edits its campaign, a campaign service writes the row.

{{figure: campaign-table}}

For each page, an ad service asks the database for live campaigns that match the search and country, with budget left. Each ad keeps its chance of a click, estimated from past shows.

```sql
-- Noor's search, at 9:00
SELECT campaign, bid, click_chance
FROM campaigns
WHERE word = 'running shoes'
  AND 'Portugal' = ANY (countries)   -- Portugal is on its list
  AND status = 'live'
  AND spent < budget
ORDER BY bid * click_chance DESC
LIMIT 4;                             -- keep the top four
```

The query ranks the matches by bid times the chance of a click, and keeps four. That ranking is the first half of the **auction**, which picks a page's ads and what each click costs, from the advertisers' bids.

{{figure: three-bids}}

Why multiply? A bid is paid only when someone clicks. Pebble bids the most, but only 1 in 100 click, so a show of its ad earns 1.2 cents on average. Kestrel's earns 2.4 cents and Lark's 3, so Lark comes first and Pebble last.

The other half of the auction sets each winner's price for a click, never above its bid. Go deeper shows how. When Noor clicks Kestrel's ad, a click server adds that price to Kestrel's spend, in the same database.

```sql
UPDATE campaigns SET spent = spent + :price
WHERE campaign = 'Kestrel';
```

That's fine for a small site. But every page is a query over {{ads_total}}, and every click a write to the same database. Ours gets {{peak_rps}} at the busiest hour.

## Step 2: Answer every page from memory {#index-in-memory}

At the busiest hour, {{peak_rps}} ask for ads, each due within {{latency_ms}}. One database answers about {{db_reads}} of these queries.

> Think first: We get {{peak_rps}} at peak, each due in {{latency_ms}}. Where should the ads live?

{{fig:traffic}} puts one database beside the busiest hour. It hardly shows.

{{figure: traffic@one-db}}

Here are the ways out.

| Option | Verdict |
|---|---|
| Copies of the database sharing the reads | Works at a cost: {{db_replicas}}, and every page still waits on a network trip |
| A cache, a fast store of ready answers, of ranked ads per search | Breaks: rare searches miss, finding nothing ready, and a cached list shows a paused ad |
| The ads split across servers | Works at a cost: every page asks several servers, though one copy fits on each |
| A full copy of every ad in every server's memory | Our pick |

All the ads fit in memory: {{ads_total}}, at about {{ad_bytes}} each, take {{index_bytes}}, far less than a server has. So every ad server holds every ad, and a page asks no database.

The servers keep the ads as an **inverted index**: a map from each word to the ads that want it, so a lookup skips everything else. Here the key we look up is a word and a country. "Running shoes" in Portugal leads straight to Kestrel, Lark and Pebble, as {{fig:running-shoes}} shows.

{{figure: running-shoes}}

A video page has no search words, so it matches on words that describe the video, kept in the same index.

An index builder makes the copies. It's a job on its own machine, with a spare ready to take over. Each minute it reads the database and builds a new index. Every ad server loads it beside the old one, then switches over.

The database is now the campaign store: edits go there, and pages never read it. Clicks still write it until step 8. And for now, a campaign out of budget drops out at the next copy.

In exchange, every server spends memory, and an edit waits up to a minute for the next copy. That's fine for a new campaign. A pause is different.

## Step 3: Stop a paused ad within seconds {#revoke}

At 10:00:05 Kestrel finds a mistake. Its Spanish shop is closed for a holiday, so it takes Spain out of the campaign. The next copy of the index leaves at 10:01.

> Think first: Kestrel takes Spain out of its campaign at 10:00:05. The next copy leaves at 10:01. What does someone in Spain see meanwhile?

They keep seeing Kestrel's ad for almost a minute, as {{fig:pause-wait}} shows. An ad must never show outside its targeting.

{{figure: pause-wait@copy-only}}

A new copy every second would send {{index_bytes}} to every server each second, for a handful of edits. Sending every edit at once works, at a cost: servers patch their index while serving, for edits that could wait.

So split the edits. An ad's reach is the set of pages it may show on. Edits that add reach, like a new country, can wait for the next copy. Edits that take reach away go out at once, as a **revocation**: a small message that takes an ad out of serving.

{{figure: pause-wait}}

Edits are few, {{edit_rate}}, so this stream is tiny. But a message can get lost on the way. So each revocation carries a number, one more than the last. A server that gets 43 after 41 knows it missed 42, and asks the index builder for it.

{{figure: missing-number}}

That catches a gap only when a later number arrives. So once a second the builder also sends a heartbeat, a short message naming the latest number. A server that hears nothing for {{stale_s}} stops showing ads until it catches up. That loses us money for a moment, but never shows an ad outside its targeting.

One gap is left: a copy built at 10:00:00 doesn't know about 10:00:05. So each copy records its last revocation, and a server loading it first applies any later ones.

The pause must also outlive a lost data center. The campaign store keeps each edit, with its revocation number, in three data centers, and says it's saved once two have it. The builder's spare runs in another data center, and takes over within a second or two, before any server's {{stale_s}} run out.

We now run a second path beside the copies. Back to the page: thousands of ads match one search, and we have {{latency_ms}}.

## Step 4: Choose among thousands of ads in time {#two-stage}

Noor's search matches about {{candidates}}. To choose four, the server scores each: the ad's chance of a click, from her search, the ad and its past shows, times the bid.

> Think first: {{candidates}} match Noor's search, and a full score takes {{full_rank_us}} each. How do we answer in {{latency_ms}}?

Scoring all of them in full takes {{full_all_ms}} on one core, one of the server's processors. Spread over many cores, it fits in time. But each page then burns {{full_all_ms}} of core time, {{full_times}} what the plan below needs, so we'd need that many times the servers. {{fig:time-per-request}} draws it to scale.

{{figure: time-per-request@full}}

So score in two stages. First, give every match a cheap score from a few numbers kept beside it in the index, such as its past click rate and its bid. That takes {{cheap_score_us}} each. Keep the best {{finalists}}, score only those in full at {{full_rank_us}} each, and run the auction on them.

A cheap score for every match, then a full score for the best few, is **two-stage ranking**. {{fig:noor-matches}} shows Noor's matches narrowed to her page.

{{figure: noor-matches}}

One page now takes {{cpu_ms}} of one core's time. That leaves {{latency_room}} of the {{latency_ms}} for the network and waiting.

{{figure: time-per-request}}

An ad's chance of a click comes from its history. A job counts each ad's shows and clicks every hour, and the builder puts the rates in the next copy. A new ad has no history yet, so it borrows the average of ads like it and gets a few trial shows to learn its own.

The catch: the cheap score can drop the ad the full score would have picked. So on a small sample of pages we also score everything in full, and keep more finalists if the winners start to differ. Next: how many servers, and what if a data center holding a quarter of them fails?

## Step 5: Keep serving when a data center fails {#lose-region}

We run {{regions}}: West, East, North and South. Each takes the pages nearest to it.

> Think first: East fails at the busiest hour. What does each of the other data centers take now, and how many servers must it have?

One ad server has {{cores_per_server}}. A page takes {{cpu_ms}} of core time, so a server takes {{server_rps}} with every core busy. We plan to run it at {{target_util}} of that, so a burst still fits.

Say we bought servers for an average hour, and East fails at the busiest hour. Its pages move to the other three, so each takes {{peak_per_region_after}}. Each server left is asked for {{avg_sized_load}} of what it can do. Pages queue, and the time allowed is gone.

{{figure: east-lost}}

Buying for the busiest hour with all four up is better, at a cost. With East gone, each server then runs at {{peak_sized_load}}, well above our {{target_util}}. {{fig:server-load}} compares the three ways to size.

{{figure: server-load}}

So size for the worst moment: the busiest hour with one data center gone. Each of the other three then takes {{peak_per_region_after}}, so each data center runs {{servers_per_region}}, {{servers_total}} in all.

Enough spare that losing any one part still fits is called **N+1**: here, four data centers where three would do.

A global router is the front door for every page, and sends each one to a nearby data center. When East stops answering, the router spreads East's pages over the other three by the room each has left.

New servers take minutes to start, so each request also has a deadline of {{deadline_ms}} from when it reaches the server. Then the server sends the best ads it has. A page may get fewer ads, but it's never late.

The price is {{spare_pct}} more servers than the busiest hour needs with all four up, idle most of the day. Serving is done. Now the money, and the problem from the start.

## Step 6: Make a budget last the day {#pacing}

Back to the problem from the question. At the busiest hour, Kestrel's wide campaign could win {{hot_share_pct}} of all shows: {{hot_imps}}.

> Think first: Kestrel's ad could win {{hot_share_pct}} of all shows at the busiest hour. What happens to its day's budget?

Work it out. {{kestrel_ctr}} of those shows get a click, and a click costs Kestrel up to its bid, {{kestrel_bid}}. Paying its full bid, with nothing holding it back, Kestrel spends {{hot_unpaced}}.

Its {{hot_budget}} could be gone in as little as {{hot_gone_min}}, and its ad gone for the rest of the day.

And people click an ad up to about {{click_window_s}} after they see it. So clicks on ads already shown keep coming after the budget runs out, worth about {{hot_over_unpaced_share}} of it more.

{{figure: kestrel-morning@free}}

Counting spend overnight is worse: nobody sees the budget pass until the next day. A fixed quarter per data center fails too, since one runs dry while another sits on money.

So hold each campaign to a plan. Traffic follows a known shape through the day. By any time of day, a campaign may have spent the share of its budget that matches the share of the day's traffic so far. Holding spend to a plan like this is **pacing**.

At the busiest hour, Kestrel's plan is {{hot_plan}}. A campaign behind its plan, say after a quiet morning, may catch up, but never faster than {{pace_burst}} the plan. For Kestrel that's {{hot_paced}}, across all four data centers.

{{figure: kestrel-morning}}

Who keeps the plan? A budget service holds each campaign's plan, and its spend, read from the database every second. For now there's one. After the full score, the server asks it once about the {{finalists}} it kept.

A campaign ahead of its plan gets a no and drops out, so the next ad moves up. Then the server runs the auction on the rest.

The second half of the problem: Kestrel's budget now runs out late in the day, if at all. Clicks still on the way are then worth about {{hot_over_paced_share}} of it. We pay for those, and step 10 shows where the bill stops.

The cost: Kestrel wins fewer auctions than it could, by design. And every page, in four data centers, asks one budget service.

## Step 7: Share one budget across four data centers {#slices}

Every page now asks one budget service: {{peak_rps}} at the busiest hour.

> Think first: Servers in four data centers show Kestrel's ad. How do they keep to one budget without asking one service on every page?

That service sits in one data center. Pages in the other three must cross to it, a round trip of {{cross_dc_ms}}, more than the whole {{latency_ms}}, as {{fig:trip-time}} shows. And if it fails, no paid ad shows anywhere.

{{figure: trip-time}}

Letting each server count its own spend and share it now and then fails the other way. In between, every server thinks the budget is still there, so more servers overspend more.

So hand out the budget in slices. Kestrel's spend lives in one data center, its home, and each data center runs its own budget service. When East's needs to show Kestrel, it asks the home for a slice: money East may spend within {{lease_s}}. A slice handed out for a short time like this is a **lease**.

{{figure: east-share}}

A slice is sized to what East spent of the last one, with a small floor so a quiet data center can still show the ad. East asks for the next slice when this one is mostly spent or nearly over, so it never runs dry.

The home caps the total. The slices it gives in any {{lease_s}}, across all four data centers, add up to at most {{lease_dollars}}, Kestrel's fastest rate for that long. Open slices and billed spend together never pass the budget. The home reads the budget from the campaign store, so an edit to it counts from the next slice.

Now a page asks the budget service in its own data center, which answers from memory. A yes means the slice has room for a show at the ad's bid, the most a click can cost.

After the auction, the server tells it each winner's price. The real cost comes only with a click, so the slice pays the show's expected cost: the price times the chance of a click.

When does unspent money come back? A slice counts as fully spent until it ends, plus {{clock_margin_s}} for clocks that drift and {{click_window_s}} for its last clicks: {{stranded_s}} from its start. After that, the home counts only the clicks billed against it, and gives the rest out again. A click later still is billed if budget is left, and free if not.

Here's the case from the start. East takes a slice of Kestrel's budget at 11:00:00, and fails at 11:00:05.

{{figure: east-dies}}

East's slice would have ended at 11:00:30. The home adds the clock margin and the click window, and counts the slice as spent in full until 11:01:35. So a dead data center makes Kestrel spend less for a minute or so, never more. Clicks on East's last shows reach other data centers and are billed as usual.

Why not split each slice over a data center's {{servers_per_region}}? Each would hold about {{slice_per_server}} at most. Quiet servers would sit on theirs, and busy ones would run dry and ask again.

A budget service takes every page in its data center, up to {{peak_per_region_after}} with one gone. So it runs on several machines, split by campaign, each with a standby. If a data center loses it anyway, the router counts that data center as down.

We pay with a new service in every data center, and money stranded for {{stranded_s}} when one dies: lost money for us, never an overcharge. One question is left. So far, a click writes the real spend while Noor waits.

## Step 8: Answer the click before billing it {#click-log}

When Noor clicks Kestrel's ad, the click server adds the price to Kestrel's spend in the database. Only then does it send her on to Kestrel's page.

> Think first: Noor clicks Kestrel's ad. Should her page wait until the click is billed?

No. Billing is our problem, not hers. If the database is slow or down, Noor waits, or never reaches the shop. And at {{peak_clicks}}, against about {{counter_node_wps}} for one node, one machine of the store, billing needs nodes of its own.

So answer first, and bill later. Every ad is shown with a signed link: a link carrying data, with a code only our servers can make. It holds what the bill needs: a click id made at the show, the campaign, the ad, the price, and the show's time.

When Noor clicks, the click server checks the signature, and refuses a link over a day old. It writes the click to an **event log**: a list of events that only grows, kept in order and copied, which workers read at their own pace. Then it sends Noor on to Kestrel's page.

{{figure: noor-click@answer}}

The log keeps each click in three data centers, and says yes once two have it, so no click dies with a data center. With no yes within {{log_timeout_ms}}, Noor goes through anyway, and that click is never billed: lost money, never a lost page.

A click worker reads the log and bills each click, the only writer of spend now.

{{figure: noor-click}}

Spend moves into a billing store, split by campaign, so a campaign's spend sits on one node, in its home data center. The busiest hour needs {{counter_nodes}}, each run at {{target_util}}. Shows go on the log too, without waiting, for daily reports.

Spend now lags the click by seconds, which opens no room to overspend. The slices already count every show at its expected cost, and the home frees a slice only once the worker has billed past its end and click window. But a log can deliver the same click twice.

## Step 9: Bill each click once {#bill-once}

The worker bills Noor's click, then restarts before telling the log it's done. So the log sends the click again, and Kestrel pays twice.

> Think first: The log delivers Noor's click twice. What in the data stops a second bill?

{{figure: click-twice@delivered}}

This isn't rare. Across the site, {{dup_clicks_day}} arrive twice, worth {{dup_overcharge}} if each copy is billed.

Asking the log to deliver each click exactly once doesn't help: the worker can still bill and crash before telling it. Remembering recent ids in memory fails too, since a restart forgets them.

So keep a ledger in the billing store, one row per billed click. Its key is the click id, and the store allows one row per key. A second row with the same id is refused.

```sql
CREATE TABLE ledger (
  click_id   text PRIMARY KEY,  -- made when the ad was shown
  campaign   text NOT NULL,
  price      numeric NOT NULL,
  clicked_at timestamptz NOT NULL
);

INSERT INTO ledger VALUES (:click_id, 'Kestrel', :price, :clicked_at);
-- the same click_id again: refused
```

{{figure: click-twice}}

The click id is an **idempotency key**: an id that makes doing the same thing twice count once. It's made when the ad is shown, not when it's clicked. So a resent event and a double click by Noor carry the same id, and both are refused. Every copy names the same campaign, so it reaches the same node and ledger.

Each billed click now costs a ledger row, {{clicks_per_day}}. So the ledger is split by day, and older days move to cheap file storage. Old links are refused, so no click needs them. And the worker now writes twice: the spend, and the ledger row.

## Step 10: Keep the spend and the bills in step {#one-transaction}

The worker adds Noor's click to Kestrel's spend, then dies before writing the ledger row. On the retry, the ledger takes the row, and the spend counts the click twice.

> Think first: The worker dies after adding to the spend, before writing the ledger row. What does the retry find?

{{figure: worker-crash@two-writes}}

Writing the ledger row first is no better. A crash between the two leaves a bill the spend never saw, so the home could hand out money that's gone.

So make the writes one **transaction**: several writes that all happen, or none do. The spend and the ledger are both split by campaign, so Kestrel's rows sit on one node. The transaction never leaves it.

```sql
BEGIN;
SELECT budget - spent FROM spend
WHERE campaign = 'Kestrel' AND day = :day FOR UPDATE;   -- what's left, locked
-- :price is cut to what's left
INSERT INTO ledger VALUES (:click_id, 'Kestrel', :price, :clicked_at);
UPDATE spend SET spent = spent + :price
WHERE campaign = 'Kestrel' AND day = :day;
COMMIT;   -- a refused ledger row undoes all of it
```

The worker reads what's left of Kestrel's budget and locks the row, so no other write can change it until the end. It cuts the price to fit, writes the ledger row and adds to the spend.

{{figure: worker-crash}}

This answers the end of the problem. A click after Kestrel's budget is spent is cut to nothing. Kestrel is never billed past {{hot_budget}}, and we pay the rest. {{fig:money-tables}} shows the three tables on Kestrel's node.

{{figure: money-tables}}

The billing store must survive a lost data center too. Copies that catch up later would miss the last bills. So it keeps three copies in three data centers, and a transaction commits, becoming final, once two have it. Slices are written the same way.

Now say Kestrel's home fails. The two copies left are a majority, so they pick one of themselves to take over within seconds, knowing every bill and open slice. An old home that's only cut off can't reach a majority, so it can't commit. Two homes never bill at once.

Open slices keep serving, and new ones wait for the new home, so Kestrel's ad may pause for seconds. Clicks wait on the log, billed late, not lost.

Kestrel's row stays locked until a second copy has the commit, up to {{cross_dc_ms}}, so one row takes only about {{row_commits}}. So the worker bills a campaign's waiting clicks as one batch: one lock, a ledger row each, one sum added to the spend. It skips any click the ledger already has. That slows billing, never a person.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Noor's search on a normal morning.

{{figure: flow-show}}

The second is Noor's click.

{{figure: flow-click}}

The third is an edit that takes reach away.

{{figure: flow-pause}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the push comes: the time allowed, the budget, and billing once. One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: traffic, how advertisers pay, how strict a budget is, the time allowed |
| 10 | Steps 1 to 3: one database, the index in memory, pauses sent at once |
| 10 | Steps 4 and 5: two stages of scoring, and sizing for a lost data center |
| 15 | Steps 6 and 7: a budget that lasts the day, and slices across data centers |
| 10 | Steps 8 to 10: the log, the ledger, and one transaction |

Don't open with arithmetic. Do each sum where it decides something: pages against one database, time per page, servers with a data center gone, and how fast Kestrel's budget goes.

Expect a push on one of these, each answered under Go deeper.

- What does the winner pay, and why not its bid?
- How do you know yesterday's bills are right?
- A server missed a pause. What stops the ad?
- One campaign is far busier than the rest. Does its spend row hold up?
- What would you watch to see this breaking?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one campaign from a single database to the final map.

1. One database chose the ads and billed the clicks.
2. Page loads: every ad in every server's memory, rebuilt each minute.
3. A pause: sent at once, numbered, with a heartbeat.
4. Thousands of matches: a cheap score first, a full score for a few.
5. A lost data center: sized for the busiest hour with one gone, and a deadline.
6. A budget gone in minutes: a plan for the day.
7. Sharing one budget: slices that stay counted until their last clicks are billed.
8. Clicks at speed: answered first, logged, billed by a worker.
9. Clicks delivered twice: a ledger keyed by the click id.
10. A crash between two writes: one transaction, on two of three copies.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### What a click costs {#price-paid}

A winner doesn't pay its bid. It pays just enough to keep its place above the next ad. That's a **second-price auction**.

{{figure: price-paid}}

Lark gets a click from 5 in 100 shows. To earn more a show than Kestrel's 2.4 cents, it needs to bid only 48 cents, so that's its price. Kestrel, to stay above Pebble, pays 40 cents. Pebble, last, pays the floor price, the least any click costs: 5 cents.

This removes most of the reason to bid below what a click is worth. With four places on a page it doesn't remove all of it: an advertiser can sometimes gain by bidding lower for a cheaper place. The price travels in the signed link, so the click worker never runs the auction again.

### Checking the bills each day {#daily-check}

The log's raw shows and clicks are kept in cheap file storage for {{raw_days}}. Each night a job looks up each of yesterday's clicks in the ledger. Comparing two records of the same money like this, and fixing the gaps, is **reconciliation**.

{{figure: daily-check}}

A gap is fixed with an adjustment: a new ledger row that adds or takes back money, never an edit to an old row. So the ledger always says what was billed, and when.

A campaign's day runs from midnight to midnight in the advertiser's own time zone. A click at 00:00:20 on a show from 23:59:30 belongs to the show's day. Its slice came from that day's budget, and the link carries the show's time.

### A server that missed a pause {#missed-pause}

A server can hear every heartbeat and still miss one message. A second check is almost free. Each slice carries the campaign's version, the number its store bumps on every edit, and each budget answer passes it on.

{{figure: missed-pause}}

A server whose copy of Kestrel is older than that version stops showing it, and asks the builder for what it missed. A data center gets a new slice at least every {{lease_s}}, so a missed pause ends within that.

### Clicks that aren't real {#bots}

Some clicks aren't billed: the same person clicking again at once, bots, and clicks bought to drain a rival's budget. These are **invalid clicks**.

The click worker drops the ones it spots at once, by rules from a separate service that can change daily. Each dropped click still gets a ledger row, with no charge and a reason. So the nightly check never takes it for a missing bill.

Some invalid clicks are found only later, from patterns across many clicks. Those become adjustments, and the advertiser gets the money back.

### A campaign too busy for one row {#hot-campaign}

A hot spot is one piece of data with more writes than its machine takes. Is Kestrel's spend row one? Step 10's lock holds the row for a round trip, so one row takes about {{row_commits}}. Even with nothing holding it back, Kestrel gets {{kestrel_clicks}}.

That's why the worker bills in batches. One transaction each round trip carries all of Kestrel's waiting clicks, well inside the {{counter_node_wps}} a node takes.

A giant campaign could pass even a node. Then split its spend over several rows on different nodes, each with a part of the budget and its own ledger. The click id picks the part, so a resent click reaches the same part and is refused there. A part that runs dry borrows from the others, so the total still stops at the budget.

### A budget over a whole account {#account-budget}

Some advertisers set one budget across all their campaigns. Then the account needs a home and slices too, and every bill counts against both the campaign and the account. Split the billing store by account instead, so one transaction on one node updates both totals.

### What breaks first, and how you'd see it {#breaks-first}

Watch what comes before a failure.

- How long a revocation takes to reach the last server.
- The share of pages that hit the deadline, which climbs before pages get slow.
- Slices refused, and how long budget services take to answer.
- How far the click worker is behind the log. Slices wait for it before they're freed.
- Money stranded by slices, and money we paid past budgets. Both should stay tiny.

### Other ways {#other-ways}

Paying per show makes the money simpler. Each slice then counts exact costs. Advertisers who want clicks dislike it.

A budget with no overshoot at all is possible. For each show, hold back the most its click could cost until the click window ends, and show the ad only if the budget covers that. But most of what's held back is never clicked, so budgets end early and ads show less.

A fifth data center makes the spare cheaper: with one gone, four share its pages. The slices work as before.
