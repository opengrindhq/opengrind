## The question {#question}

Design an ML system that sets the bid an advertiser places for each ad auction, aiming to spend a daily budget well and hit a target cost per result. Every bid spends real money, so spend has to stay exact against the budget and never overshoot. Cover what the model predicts and the signals it uses, how the pacing logic and the model work together, how you would test a new bidding strategy safely, and how you would monitor spend and performance once bids are live.

{{figure: question}}

We'll follow one advertiser and two auctions. Tidewell is a small shop that sells running shoes. Its campaign has a daily budget of {{avg_budget}}, and it pays for results: up to {{target_cost}} for each order an ad brings. It's an ordinary campaign here, with the usual budget and target.

On a Monday at 07:40, Ines reads a running blog on her phone. Yesterday she looked at Tidewell's trail shoes. The blog's ad slot is offered to us, and Tidewell is one of many campaigns that could bid for it.

Ines clicks the ad, and orders the shoes on Thursday. Counting Monday as day 0, that's day 3.

Beside her stands a slot in a puzzle game. Most taps on an ad there are by accident. We'll run both auctions through every design, and see what each idea changes in cents.

Three things make this hard. A bid is money, and here the winner pays its whole bid. The money comes from a daily budget whose spend shows up minutes late. And we only learn about auctions our own bids chose: outcomes come only where we won, and orders come days later.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the advertiser want? | Spend the whole daily budget, never go over it by more than a small tolerance, and keep the cost of each order the ad led to at or under the campaign's target. Here that's {{target_cost}}. |
| How does the auction work? | The exchange offers one ad slot and wants our bid within {{our_ms}}. The rest of its wait is the network. The highest bid wins and pays what it bid. When we win, we also hear the lowest bid that would still have won. When we lose, we hear only that we lost. |
| How much traffic, and how many campaigns? | About {{auctions_per_day}} are offered to us. We bid for {{campaigns}}, each with its own budget and target. |
| When do we learn what an impression led to? | A click comes back within minutes. An order counts if it comes within {{attribution_days}} of the click, and only {{first_day_pct}} come within the first day. |
| How fast do we see what we spent? | Our own count adds each win as its notice arrives, but some notices come late or not at all. The billing count is complete, so it's the one we trust, and it runs about {{spend_lag_s}} behind. Going more than {{overshoot_pct}} over a budget is a breach. |
| What bids today? | A fixed bid for each campaign, worth its average impression, until its budget is gone. It needs no model, and a new design must beat it. |
| Can we test on live money? | Yes, on a share of traffic and budget, as long as what can be lost is bounded. |

So we build a bidder. For each auction, it answers with one bid or none, in time. The bid says what the impression is worth to the advertiser, in money, at its target.

Each budget is spread across the whole day and never passed. And the system learns from what its bids won, lost and led to, and can test a new bidder safely.

What does doing well mean? Not clicks, and not wins. Success is orders for the budget, each at or under the target, with the budget spent and never overshot. Some of that we can watch live, as {{fig:goal}} shows, and some only once orders have settled.

{{figure: goal@live}}

Two promises sit beside that. A bid comes within {{our_ms}}, even when part of the system is slow. And overspend stays inside the tolerance, even though billing is late.

We leave out the exchange's own auction, and how the ad is drawn on the page. Click fraud filters run before our data. And we're told which click each order belongs to, so tying orders to clicks across devices is someone else's job.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{our_ms}} to bid.** That's time for one quick pass: a cheap filter down to a short list, one model on that list, and a bid and a pace read from memory.

**{{attribution_days}} for an order to settle.** Clicks come back in minutes, orders over a week. So one part of the model can stay fresh, and the other waits.

**{{spend_lag_s}} of billing lag.** That much money can leave a budget before we're sure of it. It decides how fast we may ever spend.

**{{conv_per_campaign}} for an ordinary campaign.** That's too few to judge one campaign alone, so every check pools many campaigns. {{fig:one-day}} shows where those orders come from.

{{figure: one-day}}

{{all-numbers}}

## Step 1: Bid one price for every auction {#fixed-bid}

The blog's slot is offered with Ines on the page, and the exchange wants a bid within {{our_ms}}. There's no model yet. All we have is what Tidewell spent last month, and what it got.

> Think first: An ad slot is offered and we have no model. What can bid today?

Start with what needs no training. Each campaign bids one fixed price on every auction it fits.

An impression is one showing of an ad to one person. Its worth to a campaign is its chance of an order, times what the campaign pays for one order. The fixed price is the worth of an average impression.

Tidewell's average impression leads to an order {{avg_chance_pct}} of the time, so it bids {{base_bid}} on everything.

The highest bid wins the slot, and pays what it offered. That's a **first-price auction**: an auction where the highest bid wins and pays exactly what it bid. When Tidewell's budget is gone, it stops for the day.

{{figure: one-price}}

Run the two auctions. Ines's impression is worth {{ines_worth}} to Tidewell, {{ines_vs_avg}} its bid. Rivals who know more about her outbid us most of the time, so we usually lose the one slot we should win.

The game's slot is worth {{game_worth}} to Tidewell. Our bid is far above that, so it wins often and pays far more than the slot is worth.

This bidder stays to the end of the design. It's the fallback when a model is down, and the bar every design must beat. The bidder service reads each campaign's target and budget from a campaign store, and adds each win's price to a spend count.

Its fault is plain. Every auction looks like the average one, so it overpays for the worst impressions and loses the best. To bid more on Ines and less on the game, we need to know which impressions led to something. What counts as something?

## Step 2: Count orders, not clicks {#conversions}

Clicks come back in minutes, and in large numbers. So they look like the thing to learn. But the game's slot gets far more clicks than Ines's, and almost none of them become an order.

> Think first: What should a row learn from, a click or an order?

Look at the shares in {{fig:clicks-or-orders}}. Of impressions like Ines's, {{ines_click_pct}} are clicked, and {{ines_chance_pct}} lead to an order.

Of the game's, {{game_click_pct}} are tapped, and only {{game_chance_pct}} lead to an order.

{{figure: clicks-or-orders}}

A model of clicks would bid more for the game. The budget would buy taps that never order. So we learn from what the advertiser pays for: an order, which ads people call a conversion.

Every bid writes a row to a bid log, under its auction id. The row holds the facts the bidder used, as it saw them, and the bid. A win, a click and an order join that row later, by the same id.

A won impression that led to an order gets the **label** yes: the answer a past row gets, yes or no, for a model to learn from. One that didn't gets no.

> Know first: The row keeps the facts as they were at 07:40. By Thursday Ines has visited the shop again. If we looked her up then, the row would say more than the bidder knew, and the model would learn from facts it never has when it bids.

This has two costs. Orders are rare, so nearly every row is a no. And only won impressions have an outcome at all.

There's a timing problem too. Ines clicked on Monday and ordered on Thursday. On Tuesday her row still says no.

## Step 3: Learn from conversions that come days late {#late-conversions}

Only {{first_day_pct}} of orders arrive within a day of the click. A row labelled the next morning calls the rest a no. That's {{late_missing_pct}} of all the yeses, as Ines's week in {{fig:ines-week}} shows.

{{figure: ines-week@order}}

> Think first: It's Tuesday, and Ines hasn't ordered yet. What does her row say?

The **attribution window** is the days after a click in which an order still counts for it. Ours is {{attribution_days}}. Until it closes, a no isn't a no yet.

| Option | Verdict |
|---|---|
| Label each row the next morning | Breaks: the late orders count as no, so the model learns that the newest traffic is bad, and bids it down |
| Wait the whole window before using any row | Works at a cost: the whole model is a week old, so it learns a new slot or a new rival a week late |
| A fresh click part times a settled conversion part | Our pick |

Scaling the next morning's count up by the usual first-day share gets a total right, and step 11 uses it to watch. But it can't say which of tonight's no rows will become a yes, so no row can be trained on it.

So we split the chance into two parts, each its own model. The click part gives the chance an impression is clicked. Clicks settle within the hour, so it trains every night on yesterday's impressions.

The conversion part gives the chance a click leads to an order. It trains only on clicks whose window has closed. The chance of an order is the two multiplied, since a click must come first.

{{figure: ines-week}}

Ines's click is known Monday morning, and Tuesday's click part has learned from it. Her order comes on day 3. The conversion part learns from it the next Monday, once her window has closed.

A trainer runs each night, reading the joined rows and writing both parts. The price is that the conversion part is always a week behind. When buyers order faster, in a sale week, it learns that late, and Go deeper comes back to it.

We now have two parts trained. Nothing yet turns their chance into a bid.

## Step 4: Price each impression at its chance {#worth}

Impressions like Ines's lead to an order {{ines_chance_pct}} of the time, {{ines_vs_avg}} Tidewell's average. Say the two parts learn that; step 6 checks whether they really do. The fixed bid still offers {{base_bid}}.

> Think first: The model says what chance an impression has. How does that become cents?

Use the worth from step 1: an impression's chance of an order, times what one order is worth to the advertiser, the target.

For Ines, {{ines_click_pct}} times {{ines_conv_pct}} times {{target_cost}} is {{ines_worth}}. The game's slot is worth {{game_worth}}.

{{figure: ines-worth}}

The same formula ranks campaigns. The exchange takes one bid from us, so only one campaign can bid for each slot. We send the one whose worth is highest, and the rest sit this auction out.

A change of target changes the worth at once, with no new model.

Both parts are **gradient boosted trees**: many small decision trees whose answers add up, each fixing the last ones' mistakes. They suit rows of mixed facts, such as the slot, the hour, the device and what the user has seen lately. And they score in microseconds.

Why not train one model to output the bid itself? Because the target, the market and the pace would all be hidden inside it. A new target would need a new model, and old bids are no proof of the right ones.

A deep network over the user's whole history might rank better. But it costs far more for each campaign it scores, and it has to beat the trees first.

There's a cost to pricing this way: every error in the chance is now an error in money, one for one. And there's a bigger problem. Ines's slot can be bought by any of {{campaigns}}, and scoring every one takes far longer than the auction waits.

## Step 5: Score a short list in time {#short-list}

Scoring one campaign with both parts takes {{score_us}} of a core. So all {{campaigns}} for one auction would take {{full_scan_s}}.

We have {{our_ms}}.

> Think first: How many campaigns can we score for one auction within {{our_ms}}?

Cut first, then score. That's **candidate generation**: a cheap first cut that keeps a short list for the costly model.

A cheap filter keeps the campaigns whose targeting fits Ines and that still have budget. It's an index lookup, keyed by the slot, the country and the user's interests. It ranks what's left by a rough worth, the campaign's average chance times its target, and passes on the top {{shortlist}}.

{{figure: funnel}}

Tidewell's average worth alone wouldn't make the hundred. So campaigns the user visited lately are always kept. A small store of recent visits, one entry per user, says Ines saw Tidewell's shop yesterday, and that keeps Tidewell on her list.

Here's how the {{our_ms}} is spent. The filter takes about {{filter_us}} of a core. The two parts score the hundred in {{score_ms}}. The rest goes to reading the user's facts, the price model and the pace, which come later, with slack left over.

| Option | Verdict |
|---|---|
| Score every campaign, spread over many cores | Works at a cost: it fits in time only on hundreds of cores for each auction, {{full_scan_cores}} at peak |
| Keep the campaigns with the best average worth | Breaks: Tidewell is average overall and best for Ines, so it's cut from the one auction it should win |
| A cheap filter that keeps recent visits, then both parts on the hundred | Our pick |

The short list isn't free either. Scoring a hundred campaigns for every auction we bid on takes {{shortlist_cores}} at peak, with room to spare, and the filter adds {{filter_cores}}. That's a price paid in machines, not a wall.

The filter can drop a campaign that would have won, and nobody sees it. So we sample auctions each day, score their whole fitting set offline, and count how often the winner was cut. A sample of a few would catch only a large cut. It takes thousands a day to see a rate of a point or so, and each costs {{full_scan_s}} of a core, off the bidding path.

Now Tidewell bids Ines the full worth of her impression. A settled week later, its orders cost more than its target.

## Step 6: Check the chance against settled orders {#check-chance}

Pool every campaign, and a settled week holds {{week_convs}}. For impressions like Ines's, the model really said {{ines_raw_pct}}. Only {{ines_chance_pct}} of the ones we won converted.

Bid at the model's word, those orders cost {{won_cost_per_conv}} each, against a target of {{target_cost}}.

> Think first: Suppose the model ranks impressions well. Why do Tidewell's orders still cost more than its target?

Check every new model on settled days it never trained on, where every window has closed. Sort the won impressions into bands by predicted chance, low to high. In each band, compare the chance with the share that converted, as {{fig:bands}} does.

{{figure: bands}}

The gap has a cause. The model learned from what the fixed bid won. Now bids follow the model, so we win where it rates an impression above what rivals think.

Rivals who know more about a user bid low exactly where the impression is worse than our facts say. So the auctions we win are worse than the model thinks. Winning is itself bad news.

So we fit a correction, from predicted chance to real chance. That's **calibration**: making a predicted chance match how often the thing really happens. We fit it on won impressions, since only those cost money and have outcomes.

It holds only there. Impressions we lose never get checked, and step 9 comes back to them.

The gap also depends on how high we bid, since the bid decides which rivals we beat. So the correction takes the bid as an input too, and step 9's random bids, spread over every level, are what test it.

How big must a band be? A count of orders is noisy by about its square root. To tell that a band's chance is within {{calib_tol_pct}}, nineteen times in twenty, it needs about {{convs_needed}}.

Tidewell gets {{conv_per_campaign}}, so it would wait {{tidewell_days}}. So we never check one campaign alone. Slices are kinds of slot, kinds of shop and bands of chance, pooled over many campaigns.

A settled week fills up to about {{calib_slices}} of that size. Even a healthy model misses the tolerance in one slice in twenty, by noise alone. That's about {{noise_slices}} misses when nothing is wrong, so "every slice within {{calib_tol_pct}}" would fail every model.

So a new model goes live only if it's no worse overall, and no more slices miss than noise would make. A slice far outside, or misses bunched in one kind of slot, goes to a person. The check needs settled days, so it's always at least a week old.

Now the chance is right, and Tidewell bids Ines the full worth of her impression. When it wins, it pays all of it.

## Step 7: Bid below the worth {#shade}

Ines's impression is worth {{ines_worth}}. Bid that, and a win pays {{ines_worth}} for {{ines_worth}} of worth. Every win gains nothing.

> Think first: Ines's impression is worth {{ines_worth}} to Tidewell. What should it bid?

In an auction where the winner pays the second price, bidding the worth is right. There, bidding less can't lower what you pay; it only loses auctions you'd have gained on. Here the winner pays its own bid, so we bid less. That's **bid shading**: bidding below an impression's worth, where the winner pays its own bid.

How much less? Pick the bid that gains most on average: the worth less the bid, times the chance of winning at that bid. A second model, the price model, gives that chance for each bid level.

Its labels come from every bid we make. A win tells it the lowest bid that would have won. That's the price we had to beat.

Rival prices for Ines's slot are spread evenly up to {{price_top_cents}}, as {{fig:three-bids}} shows.

A bid of {{shade_bid}} wins {{shade_win}} of the time, and gains {{shade_gain}} on average, more than any other bid.

{{figure: three-bids}}

| Option | Verdict |
|---|---|
| Bid the full worth | Breaks: it wins {{full_win}} of these auctions, and gains nothing on any of them |
| Bid half the worth, always | Works at a cost: right on this slot, where prices are spread evenly from nothing; where they sit lower it pays more than it needs, and where they sit higher it rarely wins |
| The bid the price model says gains most | Our pick |

Each order now costs Tidewell {{shaded_cost_per_conv}}, against a target of {{target_cost}}. The difference is what Tidewell keeps.

The price model is a second model to train and keep honest. A loss tells it only that the price was above our bid. So that row is kept as just that, not dropped, and not filled in with a guess. And it learns only from the bids we chose to make.

Orders now cost well under the target, so Tidewell wants far more auctions than its budget can buy.

## Step 8: Spread the budget over the day {#pace}

So many auctions are now worth buying that the ones Tidewell would win cost about {{full_speed_x}} its budget. Bidding until the money is gone spends it in the first {{full_speed_share}} of the day's auctions. The evening's buyers never see an ad.

> Think first: Tidewell's auctions would cost {{full_speed_x}} its budget. How do we choose which to buy?

Skipping auctions at random would slow it down. But it skips Ines's auction as often as the worst ones, so the money buys average impressions.

Lower every bid instead. We scale each campaign's worth by one multiplier, then bid. That's **budget pacing**: spreading a budget's spend across the day by lowering or raising bids.

A pacer resets each multiplier every {{pacing_s}}. It compares the spend so far with a target curve shaped like the day's traffic. When spend runs ahead, it lowers the multiplier, and when spend falls behind, it raises it.

{{figure: spend-by-hour}}

The multiplier never goes above one. So an order never costs more than the target just to spend money. A lower multiplier lowers every bid, so Tidewell keeps winning its best auctions, such as Ines's, and stops winning its weakest.

Spend also never runs faster than {{pace_cap}} an even pace. That's a little above the busiest hour, which runs at {{peak_factor}} the average.

The pacer acts once a minute, so it can't hold that rate itself. A campaign that suddenly wins many auctions would pass the cap within the minute. So the bidder holds it on every bid, reading the campaign's spend over the last minute beside its multiplier.

A campaign at the cap drops out of that auction, and the next one on the short list bids instead. The user simply sees another shop's ad.

The cap's size comes from the lag. Some win notices come late or never, so the bidder's own count can run short. Only billing's count is sure, and it's {{spend_lag_s}} behind.

Add one pacer period, {{pacing_s}}, before a new multiplier lands. At the fastest pace we allow, {{lag_pct}} of a budget can leave in that time unseen.

That's inside the {{overshoot_pct}} tolerance. A faster cap would pass it. So the cap comes from the lag, and the lag is what decides how fast we may ever spend.

Each multiplier lives in a small, fast store beside the spend counts. The bidder reads it on every bid. If the pacer stops, the last multiplier stays, as "When a part is slow or down" in Go deeper says.

The pacer trails the traffic by a minute or two. And a budget whose auctions are too few ends the day unspent.

A multiplier above one would spend it, and the extra orders would still average under the target. But past the bid that gains most, the extra wins add less than the higher price costs on every win. So we keep that bid. An advertiser who wants the whole budget spent can raise its target.

Tidewell's bids at the blog have sat near {{shade_bid}} for weeks. The price model knows the prices around that bid, and little elsewhere.

## Step 9: Learn about the auctions we lose {#random-bids}

Every row with an outcome is an auction our bid won. A slot the model rates low gets a low bid, loses, and never gets a row that could prove it wrong. At the blog, bids far from {{shade_bid}} are never tried.

{{figure: blog-prices@usual}}

> Think first: Which row in our data could show that a slot the model rates low is good?

None does. That's **selection bias**: learning only from the cases our own choices let us see. More data won't fix it. It brings more of what we won, and still none of what we lost.

| Option | Verdict |
|---|---|
| Train only on what we won | Breaks: the model is told only about what it already liked, and grows surer of it |
| Raise the bids on slots that look nearly good enough | Works at a cost: it learns about slots near the line, and nothing about those far below it, and nobody knows what share they stand for |
| A small random share, with its chance saved | Our pick |

So on {{explore_pct}} of the auctions we bid on, picked by a random draw, we ignore the model. We bid an amount drawn at random, between nothing and a ceiling set for the slot.

{{figure: blog-prices}}

We bid on {{bids_per_day}}, so the draw makes {{explore_bids}}. Those wins come from every kind of impression, not only the ones the model liked.

At the blog, Tidewell's random bids spread from nothing to {{price_top_cents}}, so the price model sees wins and losses at every level, not only near {{shade_bid}}.

Two chances are saved with each random row. One is the chance it was drawn, which we know exactly. The other is the chance its random bid would win, which the price model estimates.

A random row stands for about {{explore_weight}} auctions like it, or more if its bid rarely wins. So in training and in every check, it counts that many times. Both models learn from these rows, and the settled check uses them to test the impressions the correction never saw.

Random bids buy worse impressions with real money. A daily limit keeps them to {{explore_euros}} of Tidewell's budget. A random bid often costs more than a usual one, so on many campaigns the limit, not the draw, decides how many are made. And the random rows are few, so they correct slowly.

A new bidder, trained with these rows, looks better on old logs, which can't prove it. How do we prove it on live money, when campaigns share auctions and budgets?

## Step 10: Test a new bidder on split budgets {#split-test}

Split users in half: half meet the new bidder, half the old one. Both spend Tidewell's one budget. The new one bids higher, so it spends first, and the old one is left with less than its share of the money and looks worse than it is.

> Think first: Both bidders work for Tidewell, with one budget. How do we compare them fairly?

Replaying last month's auctions with the new bids doesn't work. A different bid changes who wins, and the logs only show what happened at our old bids.

| Option | Verdict |
|---|---|
| Split the campaigns | Breaks: treated campaigns bid against control ones in the same auctions, so what one arm wins the other loses |
| Split the users only | Breaks: both arms drain one budget, and the one that bids higher takes the money |
| Split the users and every budget | Our pick |

So give each arm its own users and its own money. That's a **budget-split test**: a test where each arm gets its own users and its own share of every budget.

{{figure: two-splits}}

Users are split by a fixed hash of their id, so Ines always meets the same arm. Each campaign's budget is split in the same shares, and each arm paces its own part. Now no auction has both arms in it, and neither can spend the other's money.

The new bidder gets {{treat_pct}} for {{test_days}}. The result is read {{test_wait_days}} after the start, once its orders have settled. It stops early if it overspends or misses the deadline for a bid.

Is that enough? Tidewell's arm sees {{test_convs_per_campaign}} over the whole test, far too few to judge Tidewell.

Pooled over every campaign, it's {{test_convs}}. If one arm's order count were the only noise, the test could see a real gain as small as about {{test_gap_pct}}.

That's only a floor. The other arm has noise too, we compare orders per euro, and one campaign's orders rise and fall together. So the smallest gain the test can really see comes from the spread between campaigns, measured in the test itself, as Go deeper explains.

That's for a new design. A routine retrain, with the same parts and the same rules, needs no split. It gets the settled check, a shadow day, then a slow ramp. On a shadow day the new model scores every auction beside the live bidder, and its bids are logged, never sent.

Each arm's budget is smaller, so each paces a little worse. And a new design waits {{test_wait_days}} for its answer.

The new bidder is live. One night, the market around the blog changes, and no order will say so for days.

## Step 11: Notice a changed market within the hour {#watch}

A large rival stops buying the blog's slots overnight. Prices there fall below {{drift_top_cents}}. Tidewell still bids {{shade_bid}}, wins every one, and pays more than it needs.

Its orders still cost less than its target, so nothing seems wrong.

> Think first: Prices at the blog fell last night. What tells us today, before any order does?

The best bid for Ines's slot is now {{drift_bid}}. Until the price model moves, {{drift_overpay_pct}} of what Tidewell pays at the blog buys nothing. Live auctions moving away from the ones the models learned from is **drift**.

Watching the cost per order won't show it. It waits for settled orders, and stays under target while half the money is wasted.

Watch what needs no order instead, every hour, by slot and campaign. The win rate, the lowest winning price each win reports, and spend against its curve all come back within seconds. We also compare predicted orders with first-day ones, scaled up by the usual first-day share of {{first_day_pct}}.

{{figure: blog-hours}}

How soon does the win rate show it? We make about {{blog_bids_hour}} an hour at the blog.

So an hour's win rate is known to within about {{win_sd_pts}}. Win rates move through the day anyway, so we compare each hour with what the price model expected for it, not with the hour before. A jump from {{shade_win}} to nearly all shows within minutes.

A monitor reads the bid log each hour, and raises an alarm. It also moves the price model's overall level for that slot, an hourly correction. That correction may move only so far each hour.

Why not retrain every hour? One noisy hour of our own bids would swing every campaign. And the conversion part has no new labels to learn from anyway.

So the hourly correction moves the level first. The random bids show the lower prices first, since some of them already sit there. The nightly retrain catches up within days.

The scaled first-day count is also our only early read on cost per order. When a slice's orders run under what was predicted, the monitor lowers its chance a step, and its bids fall with it, a week before the settled check.

An alarm says something changed, not why. A holiday sale moves win rates too. So a person looks before a correction goes further than its limit.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ines's auction at 07:40.

{{figure: flow-bid}}

Then the win comes back, and sets the next minute's bids.

{{figure: flow-spend}}

Days later, Ines's order teaches the next models.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the money around the model, not on the model itself. Say what a bid is worth, what to pay, how fast to spend, and what we never see. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the advertiser pays for, the auction's rules, when orders and spend come back |
| 9 | Steps 1 to 3: the fixed bid, orders as the label, late orders |
| 10 | Steps 4 to 6: worth from a chance, the short list, the settled check |
| 9 | Steps 7 and 8: bidding below the worth, pacing sized by the lag |
| 11 | Steps 9 to 11: random bids, a split-budget test, a changed market |

Say early that the winner pays its own bid, and that spend shows up late. Both change the design.

Expect a push on a sale week, a slow billing feed, peak traffic above plan, or a new campaign with no orders yet. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one fixed price, and let Tidewell's day break each design in turn.

1. No model: one fixed price per campaign, the fallback and the bar.
2. Accidental taps: learn orders, not clicks, from rows logged as the bidder saw them.
3. Orders that come days late: a fresh click part times a settled conversion part.
4. One price for every impression: worth is the chance times the target.
5. Too many campaigns to score: a cheap filter that keeps recent visits, then both parts on a short list.
6. Orders that cost more than target: check chances on settled days, and correct them on what we win.
7. Wins that gain nothing: bid where the gain is highest, from a price model.
8. A budget gone by morning: one multiplier per campaign, with a pace cap sized by the billing lag.
9. Nothing learned about lost auctions: a few random bids, with their chances saved.
10. Two bidders draining one budget: split users and every budget.
11. A market that moves overnight: watch win rates and prices hourly, and correct the price level a step at a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-parts}

The bidder has {{our_ms}}. Each read starts with a short limit of its own, and the bid goes on without the late ones.

{{figure: fallback}}

A user's facts that arrive late are marked missing, and the trees have met missing facts in training. If the chance model doesn't answer in time, the fixed bid answers for every campaign on the list.

Pacing still holds then, since the bidder still reads the multiplier. If the multiplier can't be read, the bidder uses the last one it saw, never above one. If even that is gone, we pass: no bid is cheaper than a blind one.

### The last euros of a budget {#last-euros}

Near the end of a budget, bids already sent count as spent until we hear whether they won. That keeps a burst of open bids from passing the budget at once.

{{figure: last-euros}}

The pace cap was sized for the usual billing lag. If billing slows to twice its lag at the evening peak, up to {{slow_lag_pct}} can leave unseen, past the tolerance.

So the fastest pace allowed falls as a budget nears its end, and falls again when billing is slow. A campaign near its end spends more slowly, and the few euros left over are cheaper than a breach.

### When buyers order faster {#sale-week}

In a sale week, buyers order sooner after the click. The first-day share rises above its usual value.

The hourly check scales first-day orders by the usual share. Now that runs high, so the newest rates look better than they are, and bids rise.

We compare each week's first-day share, by kind of shop, with settled weeks. Until the sale's own clicks have settled, the hourly correction may move only a little.

### Why old logs can't judge a bidder {#replay}

A new bid changes who wins, and what each win costs. Old logs only show outcomes at old bids, so a replay can't say what the new bids would have bought.

The random rows allow a fair estimate for the price model, slowly, since their bids are spread over every level and their chances are saved.

Replay still has uses. It catches crashes, bids out of range and a spend curve with the wrong shape. It can't show orders.

### A campaign with no history {#new-campaign}

A new campaign has no orders of its own. Its chances start from its kind of shop and the slots it targets, since the trees learn from those facts too.

Its multiplier starts low, and moves in small steps. As its own orders settle, its own facts take over.

### If the winner paid the second price {#second-price}

In an auction where the winner pays the second-highest bid, bidding the worth is best. The price model then matters much less.

Everything else stays: the label, the late orders, the settled check, the pacing and the split test.

### Reading a split-budget test {#reading-tests}

Compare orders per euro, pooled over campaigns and weighted by spend. Measure the spread between campaigns, not between impressions, since one campaign's impressions rise and fall together.

{{figure: goal}}

One campaign's result decides nothing, at {{conv_per_campaign}}. Guardrails run beside the main measure: overspend, the deadline, and the share of budgets spent. A guardrail broken stops the test early, whatever the orders say.
