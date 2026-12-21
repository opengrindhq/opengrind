## The question {#question}

Design a system that tells a team whether a new ads ranking model is better than the one in production, before it serves real advertisers. A bad change costs money quickly, so a mistake must never reach everyone unchecked.

{{figure: question}}

We'll follow one new ranker, and one page. Ravi opens an article about pour-over coffee. The page has room for four ads, and an auction picks them from about four hundred.

The ranker's job is to give each ad a chance of being clicked. The auction multiplies that chance by the advertiser's bid, and the ads with the largest results win the four places.

Today's ranker, the live one, shows Harbor Coffee first. Harbor is a large roaster. After it come a kettle shop, a grinder shop and a puzzle game. Ravi clicks Harbor.

The new ranker disagrees. It would put Juniper Pottery first, a small shop that sells handmade mugs. The live ranker has Juniper in twelfth place, so on this page nobody has ever seen its ad.

We want to know if the new ranker is right about Juniper. Our logs can't say, because they were written by the ranker we want to replace. That's what makes this question hard, and Juniper's mugs will test every check we build.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the ranker do, and who decides to launch a new one? | It gives each ad a chance of a click. The auction orders the ads by bid times chance, and works out prices from the same number. A launch review says go or no-go. |
| How big is this? | About {{auctions_per_day}}. Each scores about {{candidates_per_auction}} within {{rank_ms}}, and shows four. {{people_per_day}} see ads. |
| What does a bad ranker cost? | Advertisers spend {{spend_per_day}}. A bad ranker loses some of that. Advertisers who stop trusting us spend less next month. |
| When do we know an ad worked? | A click arrives in seconds. A sale arrives when the advertiser reports it, up to {{conversion_days}} after the click. |
| What can we log, and may we change what is shown? | Anything the auction sees. You may show a few ads differently on purpose, if someone owns what that costs. |
| Do advertisers have budgets? | Yes, a daily budget each. Every auction they enter draws on it. |
| How long may a live test run? | About {{test_days}}, plus the wait for sales. |
| Who must not be hurt? | Small advertisers, and the people who see the ads: no more ads they hide, no slower pages. |

So we build a chain of checks, which we'll call gates. A new ranker goes through them in order, cheapest and safest first. Each gate either sends it back with a reason or lets it take a little more risk.

At the end the launch review says go or no-go, and why. Checks on old logs should answer within hours. A live answer takes about three weeks, and it should tell a gain of {{mde_pct}} in revenue apart from luck.

We leave out the click model itself and how it's trained. We also leave out how the auction sets prices, how a budget is spread through the day, and the checks for fraud and bad ads.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{explore_pct}} of auctions with a random first place.** They're the only auctions where an ad the live ranker didn't pick gets first place. They cost revenue, so the share stays small, and someone owns it.

**{{conversion_days}} until a sale is known.** So how much advertisers sold can't be read on a test's last day. It's read a week later.

**{{needed_users}} in each group of a test.** One person's ads may earn us nothing for days, and then a few dollars. With swings like that, it takes a great many people to see half a percent.

**{{spend_per_day}} from advertisers.** Give a bad ranker to everyone, and we lose a share of this every day. So a new ranker reaches people in stages, and each stage can stop itself.

{{all-numbers}}

## Step 1: Score the new ranker on logged clicks {#old-clicks}

The ranking team hands us its new ranker. The review must say go or no-go before any advertiser meets it, and all we have is the live ranker's logs.

> Think first: A new ranker is ready, and the only data is the live ranker's logs. What can we check today, at no risk?

Start with what needs nothing new. Take the latest day of logged auctions, one the new ranker never trained on. For each ad that was shown, ask both rankers for their chance of a click. Then compare each chance with what people did.

This is an **offline replay**: past auctions, scored again by a ranker that wasn't there. The usual score for it is log loss, which adds up how wrong each chance was, and punishes a confident wrong guess most. The lower, the better.

One rule keeps it fair. Both rankers must use the signals the auction logged at the time, such as an ad's clicks so far. Look those up today, and the clicks we want to predict are already counted in them.

An evaluator does this work: a job that reads the log, scores the rows and reports to the review. It takes an hour and risks nothing. And the new ranker wins it clearly.

Before we call that a go, look at Ravi's page in the log.

{{figure: ravi-auction}}

It holds four rows, one for each ad that was shown. Ravi clicked Harbor, and both rankers had given Harbor about the same chance, so this page hardly tells them apart.

Juniper has no row. It was the new ranker's first choice for this page, and the replay never asks about it.

There's a second weakness, and it's easier to fix. The replay grades guesses about clicks, and every shown ad counts once, whatever it's worth.

## Step 2: Agree on one number before the test {#one-number}

Look at where the new ranker's better guesses come from. Most are on cheap ads in the last places, such as the puzzle game. People tap it more than anything else on the page, and each tap pays a few cents. On Harbor, which bids {{harbor_bid}} a click, the new ranker guesses slightly worse.

So the replay calls it a win: more guesses right. Our revenue would call it a loss.

> Think first: Clicks, revenue, advertisers' sales, hidden ads: they can move in different directions. Which one decides?

| Option | Verdict |
|---|---|
| Better guesses about clicks | Breaks: every view counts the same, so many cheap ads outweigh the few that earn the money |
| Revenue alone | Works at a cost: it's what we earn, but it can rise while advertisers get less for their money, and later they leave |
| Advertisers' sales per dollar alone | Breaks: showing fewer ads raises it, and we earn less |
| Revenue per person decides, and a few other numbers may only stop a launch | Our pick |

The one number is revenue per person, added up over the whole test. Beside it stand a few that work differently. Each is a **guardrail metric**: a number that may stop a launch, but never win one.

Ours are what advertisers sell for each dollar they spend, how many ads people hide, and how fast pages load. The first catches the trap in the table, revenue that rises because advertisers pay more for the same sales.

{{figure: goal}}

To count all this, each shown ad becomes one row: whether it was clicked, what was paid, and whether a sale followed within {{conversion_days}} of the click. The first two are known in seconds. The sale waits for the advertiser's report, which joins the row by the click's id.

The review writes these choices into a launch plan before any test starts, with a limit for each guardrail. A limit agreed after the test becomes an argument.

Two costs come with this. Sales arrive late. And not every advertiser reports them, so sales per dollar speaks only for those who do.

Now we know what to count. But we can count only ads the live ranker showed, and Juniper never was.

## Step 3: Show a few ads the live ranker wouldn't {#by-chance}

Two weeks of logs hold tens of billions of auctions, and Juniper isn't shown on a coffee page in any of them. The live ranker puts it twelfth there, and a page has four places. No click, no sale, no row.

> Think first: Juniper was never shown on a coffee page. How could the logs ever tell us what it would earn there?

More of the same logs won't help. They'll hold more of what the live ranker likes. This is **selection bias**: logs that hold outcomes only for what the old ranker chose to show. It favours any new ranker that agrees with the old one.

| Option | Verdict |
|---|---|
| Log more about every auction | Breaks: more signals, and still no outcome for an ad nobody saw |
| Show the new ranker's lists to a small group | Works at a cost: that's a live test of a ranker nobody has checked, and the next one needs another |
| Shuffle all four places | Works at a cost: it says more about every place, but costs far more revenue in each auction |
| Draw first place from the live ranker's best {{explore_top}}, and save the chance | Our pick |

So in {{explore_pct}} of auctions we break the live ranker's order on purpose. One of its top {{explore_top}} is drawn at random and put first, each as likely as the others. The rest move down, and the fourth drops off the page.

{{figure: slot-draw}}

A hash picks the auctions. It turns an auction's id into a number that looks random but is always the same for that id, and a fixed share of those numbers means "draw". So nobody can steer it.

Ravi's next coffee page is one of the few. The draw picks Juniper. The log saves the pick, and its chance, one in {{explore_top}}. We save it on the spot, because the rule may change next month, and then nobody could work it out.

Ravi doesn't click. That's still an outcome, and it's the first one Juniper has had on a coffee page.

It has to be chance. If a person chose which ads to try, nobody could say how many others each one stood for.

This gives us {{explore_auctions_per_day}}, and they serve every ranker we'll ever judge, not only this one.

The price is revenue. A page with a drawn ad earns about a quarter less than usual, which comes to {{explore_cost}}. Someone must own that and agree to it. An ad outside the top {{explore_top}} still can't be shown, so about those we still know nothing.

Now Juniper has a few clicks. We still have to turn them into a figure for the whole new ranker.

## Step 4: Count each click by the chance behind it {#weights}

In two weeks, the draw ran in {{coffee_auctions}} where the new ranker would have put Juniper first. It picked Juniper in only {{juniper_draws}}. The new ranker would have shown it in all of them.

> Think first: Juniper was drawn first in only a few of the auctions where the new ranker wanted it. How much is one of its clicks worth?

Take only the drawn auctions where the draw happened to pick what the new ranker would have put first. There, people saw exactly the first place the new ranker wanted. Everywhere else they saw something different, so those clicks say nothing about it.

Each auction we keep was a lucky one. Its draw had a chance of one in {{explore_top}}, so it stands for {{explore_top}} auctions. Count its click that many times. We call that its weight.

Juniper was drawn first {{juniper_draws}}, and got {{juniper_slice_clicks}}. Count each at its weight, divide by all {{coffee_auctions}}, and people would click it {{juniper_real_pct}} of the time.

{{figure: weighted}}

The saved chance is called the **propensity**: the chance an ad had of being shown. Counting each row at one over it is known as inverse propensity weighting. It works because the draw was random and we know its odds exactly.

One ad can't judge a ranker, so do the same for all ads. Go through the drawn auctions. Keep each one whose drawn ad is the new ranker's first choice, count any click at its bid and its weight, and add it all up. Then divide by every auction we went through, kept or not.

Do it again for the live ranker's first choices, on the same auctions. One thing would still favour the live ranker. The draw picks from its own best {{explore_top}}, so its first choice can always come up. The new ranker's sometimes can't, and would count as worth nothing.

So leave those auctions out for both rankers, and print their share in the report. Here it's under one in a hundred.

The answer is a surprise. The new ranker's first places are worth {{slice_short_pct}} less than the live ranker's. The winner of the replay would lose us money.

It isn't luck. Two weeks give {{matched_clicks}} in the auctions we keep, and with that many, luck can explain a gap of about {{seen_gap_pct}}. Bids differ and some people click a lot, so the real figure is perhaps twice that. A gap of {{slice_short_pct}} is still far outside it.

The auctions we left out can't explain it either. They're so few that the new ranker's picks there would have to earn several times the usual to close the gap.

The figure has limits. It covers first place only, and the other three wait for the live test. It counts each click at the full bid, since a different list would set a different price. And it assumes an ad does as well beside one neighbour as another.

So the review has a no. But the ranking team asks which ads their ranker gets wrong, and one total can't tell them.

## Step 5: Check that a chance means what it says {#true-chance}

Go back to Ravi's page, and work out the auction by hand for a thousand views in first place. We fix the place because the same ad gets fewer clicks lower down. Juniper bids {{juniper_bid}}, and the new ranker gives it a chance of {{juniper_said_pct}}.

So those views look worth {{juniper_said_value}}. Harbor's are worth {{harbor_value}}, so Juniper takes first place.

But the drawn auctions showed that people click Juniper half as often as that. Its views are really worth {{juniper_real_value}}, and Harbor should have won.

{{figure: two-scores}}

> Think first: We know the new ranker's first places would earn less. How do we find which ads it gets wrong?

The order of the ads can't tell us. It comes from bid times chance, so a wrong order says only that some chance is off. We have to check the chances themselves.

And they matter beyond first place. The auction uses the chance to place every ad, and to work out what each one pays. A chance that's too high wins places it shouldn't, all down the page.

So check whether people click as often as the ranker says. That's **calibration**: whether a chance matches how often the thing really happens.

We check it on the drawn auctions, where an ad gets first place whether or not a ranker likes it. A second job, the chance check, puts the drawn ads into groups: by the advertiser's size, by region, by kind of page. In each group it compares the average chance the new ranker gave with the share that was really clicked.

For large advertisers the new ranker is close. For small ones it says double what happens, and Juniper is one of them.

But small advertisers get a small share of the clicks. So over all ads together, its chances are too high by less than {{tolerance_pct}}, which is the most our gate allows. A check on the total alone would pass.

Now the cause is easy to see. The ranker learned mostly from ads with long histories. A small shop has a handful of clicks, and the ranker made too much of them.

The gate says how close is close enough. Every group with at least {{group_clicks}} must be within that {{tolerance_pct}}. At that size, luck rarely brings an error half as large, so a false alarm is rare even over hundreds of groups. The report also lists the groups too thin to judge.

The ranking team fixes the small advertisers' chances and sends a second version. On later days' drawn auctions its groups are all close. Its first places are now worth more than the live ranker's, by a gap that luck can't explain. On Ravi's page, Harbor is first again and Juniper second.

A chance can be right today and drift next month, so this check runs again for every version.

The second version has now passed everything the logs can ask. In the logs, though, its signals were already written down. On a live page, it has to fetch them itself.

## Step 6: Score live auctions without showing anything {#beside}

The second version reads the words of the page. It asks another service for them, one that turns an article into signals. In the logs, those words were already there, because a job had added them later, with nobody waiting. In the evening, when most people read, that service is slow, and some auctions would wait past their {{rank_ms}}.

> Think first: The second version passed every check on the logs. What could still go wrong the first time it ranks a live auction?

No check on old data could have shown this. But we can find out without risking a single ad.

Let the new ranker work beside the live one. On {{shadow_pct}} of live auctions it gets the same ads at the same moment, with its own time limit. Its list goes into the log, and nobody sees it. This is **shadow scoring**: a new ranker scoring live auctions while nobody sees its lists.

{{figure: scored-twice}}

Ravi opens another coffee page that evening. The live ranker answers in time, and Harbor is shown. The new ranker is still waiting for the article's words. Its list misses the limit, and the log marks it late.

At the busiest hour, 3 lists in every 100 are late. Live, each would have been a page without its ads, or a page that kept someone waiting. Here it's only a line in a report.

The fix is simple once we see it. An article's words don't change from reader to reader, so read them once, when it's published, and keep them ready. The next run is in time.

A run like this shows whether it's fast enough at every hour, and how often its first choice differs from the live one. It also shows whether its chances still match the clicks on the ads that were shown. We let it run for a week, so it meets seven evenings.

The cost is machines. Scoring that share of auctions twice adds {{shadow_scores_per_sec}} at the busiest hour, about a tenth more ranking machines while it runs.

It can never tell us what the new ranker earns. Nobody saw its lists, so nobody reacted to them. For that, some people have to see them.

## Step 7: Split each advertiser's budget between the groups {#budgets}

The usual live test splits people. Give {{arm_pct}} of them the new ranker, compare them with {{arm_pct}} on the live one, and leave everyone else alone. In ads, that comparison is broken from the first morning.

Look at Juniper. It has {{juniper_budget}} a day, and with the live ranker it spends only {{juniper_live_spend}} of that, mostly on pages about crafts.

The new ranker also shows it on coffee pages, in second place. The new group alone would spend {{new_group_wants}} a day on it.

> Think first: Two groups of people, one advertiser with one daily budget. What does one group do to the other?

They compete for the same money. The new group wants Juniper far more often, so a twentieth of the people takes {{new_group_takes}} of it. The live group and everyone else still want their usual share, so the budget runs out before either side has enough. What's left for them is less than they spend today.

So the new group looks wonderful, partly because the live group's revenue went down. Scale it up to everyone, and Juniper would spend {{shared_full}} a day. It has {{juniper_budget}}.

| Option | Verdict |
|---|---|
| Split people, and share the budgets | Breaks: the group that wants an ad more takes the other group's money, and the test counts that as a gain |
| Give whole cities to one ranker | Works at a cost: local budgets stay apart, but large advertisers cover every city, and a few dozen cities make a weak test |
| Split people, and split each budget with them | Our pick |

So give each group its own money. A **budget split** divides each advertiser's budget between the groups, in the same shares as people. Each share is spent only on its own group's auctions.

{{figure: one-budget}}

Now Juniper has {{juniper_arm_budget}} in the new group, which spends all of it. Scale that up to everyone, and it's exactly Juniper's budget. The live group has the same amount, and spends no more than it would today.

Each group has become a small copy of the market, with its own people and its own money. Neither ranker is retrained during the test, so neither learns from the other group's clicks.

Two parts make this work. A router puts each person in a group, by a hash of the person's id and the test's name. So Ravi meets the same ranker on every page, and is drawn afresh for the next test.

And a store of budget shares counts what each group has spent for each advertiser. The auction reads it before it lets an ad in.

If the new ranker is late on a live page, the auction shows the live ranker's list. Ravi still counts in the new group, because slowness is part of what we're testing. That list has to be ready, so both rankers score the new group's auctions. It's about half the extra work of Step 6.

The cost falls on small budgets. {{juniper_arm_budget}} buys Juniper four clicks, and a smaller shop can't even buy one. Go deeper says what to do about those.

The groups are fair now, and the test begins. On day five the new group is ahead, and a director asks to ship.

## Step 8: Fix the test's size and its read day first {#read-day}

On day five, the new group earns more per person than the live group. But the test was planned for {{test_days}}, and many sales from this week's clicks haven't been reported.

> Think first: It's day five, and the new group is ahead. Why not ship now?

Because a lead can be luck, and we worked out before the test how much luck to expect. Most people click no ads, and a few click many. So one person's revenue over the whole test is usually far from the average. That usual distance, which we'll call the swing, is about {{cv}} the average.

With swings that large, two groups of people differ even when they have the same ranker. The more people, the smaller that difference. To tell a real gain of {{mde_pct}} from it, each group needs about {{needed_users}}.

The chance that a test finds a gain that is really there is its **statistical power**. This size gives four chances in five. Smaller, and a good ranker would often look like nothing.

Each of our groups sees {{arm_users}} on a usual day, mostly the same people coming back. So we have just enough, if the test runs its full length.

After only five days, each person has had fewer visits to even out the luck. The average is smaller, and compared with it, the swing is larger. The same sum then asks for up to {{needed_day_five}} in each group. We don't have them, so the director's lead can't be told apart from luck.

Checking every day makes it worse. Luck wanders up and down, and sooner or later it looks good. So early looks may only stop a test for harm, and Go deeper shows how to plan them.

{{figure: test-clock}}

There's a second reason to wait. Revenue is complete on the last day, since clicks are paid at once. But sales per dollar isn't: a click on that day may still bring a sale within {{conversion_days}}. And late sales differ from early ones, because people take longer over expensive things.

So both go into the launch plan before the test starts: the size, and one read day for everything, {{read_day}} after the start.

That's slow. Every new design waits three weeks, even a good one.

The review waits. On the read day, revenue per person is up by more than {{mde_pct}}. Is that a go?

## Step 9: Read every group, and let one number win {#groups}

The one number says yes. Now the guardrails. Advertisers' sales per dollar are down {{small_hit_pct}}, and the plan allows up to {{guard_pct}}. So that one passes too.

Yet some advertisers in the new group sell clearly less for each dollar, and the average hides it. Juniper alone couldn't show us. Its share bought a few dozen clicks in the whole test, and a handful of sales, which is too few to tell from luck.

{{figure: by-group@together}}

> Think first: Revenue is up, and every guardrail passed on average. Who could still be worse off, and how would we know?

So read shops like Juniper together. The plan names the groups before the test: small, large and new advertisers, regions, and kinds of page. Each guardrail has a limit in each group, no finer than that group's sales can show. Groups too thin to judge are listed, as in Step 5.

{{figure: by-group}}

Large advertisers are level. Small ones sell {{small_drop_pct}} less for each dollar. They bring only {{small_spend_pct}} of the spend, so across everyone that shrinks to {{small_hit_pct}}, and slips under the limit.

It isn't luck. A test group holds about a million sales by small advertisers, and with that many, luck moves the figure by well under a hundredth. So their limit is the same {{guard_pct}}, and they're far past it. The verdict is no-go.

The clicks are real, and the chances are right. But the clicks come from people reading about coffee, not shopping for mugs. Juniper pays for visitors who don't buy. A shop like that lowers its budget next month, after the test is over.

Better guesses about clicks won't fix this, because the clicks were guessed right. What we rank by has to change.

The third version also estimates how often a click from this kind of page becomes a sale. If Juniper's clicks from coffee pages sell half as often as its clicks usually do, the auction counts its bid there as half.

The chance of a click is still checked as in Step 5, and the new estimate the same way, against sales. Ranking by something new is a new design, so the third version goes through every gate again, and a fresh test with fresh groups.

On its read day, revenue per person is up, and small advertisers are level. Somebody also points at tablets, where clicks jumped, and wants that in the launch note.

That proves nothing. The review looks at {{metrics_watched}} in a test. By the usual bar for calling a change real, each has about one chance in twenty of crossing it by luck. So about {{expected_false_wins}} will look like news.

This is the problem of **multiple comparisons**: watch enough numbers, and some move by luck alone.

That's why only one number may claim a win. All the others, in every group, may only stop a launch. A guardrail can trip by luck too, and that costs a second look, not a bad launch. Still, each group we add is one more chance of it, so we name few.

The third version has its go. It has been tried on a twentieth of people. What if something shows only when everyone has it?

## Step 10: Reach everyone in stages that stop themselves {#ramp}

During the test, advertisers got about a twentieth of their clicks from the new ranker. Few of them noticed. With everyone on it, they will, and they'll change their bids and budgets. No test this small can show what happens then.

Say it goes wrong, and revenue drops {{stop_pct}}. With everyone on the new ranker, that costs {{all_at_once_loss}}.

> Think first: The third version passed its test. How does it reach everyone, and what stops it if something is wrong?

| Option | Verdict |
|---|---|
| Everyone at once | Works at a cost: the gain comes sooner, but a bad day costs ten times as much, and nobody is left to compare with |
| Stages that a person watches and stops | Works at a cost: it's fine on a weekday, and slow at three in the morning |
| Stages with stops set in advance, and a small group held back | Our pick |

This is a **staged rollout**: more people a stage at a time, with the stops written first. We begin with {{first_stage_pct}} of people, then a quarter, then half. Each stage lasts a few days, with every budget split the same way as in the test.

A new job, the stage watch, reads the log as it grows. Each day it compares the stage's people with those still on the live ranker. It stops the stage if their revenue per person is more than {{stop_pct}} lower, if budgets are spent too early, or if pages slow down.

Then the router sends the stage's people back to the live ranker, which is still loaded. Their share of every budget goes back in the same step.

{{figure: stage-loss}}

So the first stage risks {{first_stage_loss}} at that line. A much bigger fall shows within hours, so it's stopped sooner.

Why not begin smaller? It's a trade. A day of our first stage can show a drop of about {{day_drop_pct}}, finer than the line. A stage a tenth that size would lose less in all, but it needs {{small_stage_days}} to show a drop at the line.

The test has already caught the crude faults, so we take the quicker read. A small, steady fall could still slip under the daily stop. So the next stage begins only if all the stage's days, added up, show no drop.

That still misses the harm we began with. An advertiser who lowers a bid lowers it for both rankers, so both sides fall together. Before each new stage, a person compares advertisers' total spend, bids and budgets with a forecast made before the rollout. It's weaker evidence, since a holiday moves them too, but a clear shortfall holds the next stage.

At the end, everyone moves except a small group, held back on the old ranker for three months. It catches harm that takes that long, such as people learning to ignore ads.

Not every change needs all this. A routine retrain is the same design on newer days. It takes the checks on the logs, a day of shadow scoring, and quicker stages. A new design, a new signal or a new goal takes the full test first.

The third version reaches everyone. Juniper's ad now runs where people buy mugs, and its {{juniper_budget}} last the whole day. And the draw goes on, so the next ranker can be judged too.

The price is time: weeks from a passed test to everyone. Now and then luck will stop a stage for nothing, and Go deeper covers that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, one page during the third version's test.

{{figure: flow-auction}}

Next, how that version got its verdict.

{{figure: flow-verdict}}

And then it reaches everyone.

{{figure: flow-launch}}

Here's what is stored. The drawn auctions and the group results aren't in the picture, because both are worked out from the log.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what fools a review: logs that favour the old ranker, groups that share money, a test read too soon, and an average that hides a group. Leave the click model alone. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who decides, what a bad ranker costs, when sales are known |
| 9 | Steps 1 and 2: the replay, and the one number |
| 10 | Steps 3 to 5: the random draw, its weights, and chances that mean what they say |
| 13 | Steps 6 to 9: scoring unseen, split budgets, the read day, the groups |
| 7 | Step 10: stages, stops, and the shorter road for a retrain |

Say early that the logs were written by the ranker you want to replace, even if you fix it later. Expect a push on advertisers too small to split, or on mixing two rankers' ads in one list. Others are looking at a test early, and a stage that stops for nothing. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one replay, and let one new ranker fool each check in turn.

1. A new ranker and old logs: score them again, at no risk.
2. More guesses right, less money: one number decides, and a few others may only stop a launch.
3. An ad nobody ever saw: draw a few first places at random, and save the chance.
4. A few lucky clicks: count each at one over its chance.
5. A no with no reason: check chances against clicks, group by group.
6. Signals that are late when it's live: let it score unseen first.
7. Two groups and one purse: split every budget the way people are split.
8. A lead on day five: fix the size and the read day before the start.
9. An average that looks fine: read every named group, and let only one number win.
10. A pass on a few people: go in stages that stop themselves.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### An advertiser too small to split {#sliver}

Thistle Candles has a budget of 6 dollars a day, and bids the same as Juniper. Its share in one test group is 30 cents. That can't pay for one click, so its ad never runs in either group.

{{figure: sliver}}

With thousands of such shops, both groups become a market without its smallest advertisers.

First, split the budget over the whole test, not each day. Two weeks of small shares do buy a few clicks. The daily limit still holds across all the groups together.

If even that is too little, leave the advertiser out of both test groups, and print the share of spend left out beside the verdict. The rollout's stages have larger shares, so watch small budgets there.

Splitting advertisers instead of people doesn't help. They compete on the same page, so an ad scored by the new ranker would meet one scored by the old.

### One list from both rankers {#mixed-list}

There's a much quicker way to compare two rankers. Let them fill one page together, taking turns, and see whose ads get clicked. This is **interleaving**: two rankers taking turns to fill one list, so clicks show which people prefer.

{{figure: mixed}}

A coin decides who goes first. Each ranker then adds its best ad that isn't on the page yet. Each person compares the two without knowing it, so a small fraction of a normal test's people is enough.

In ads it answers the wrong question. The page has one auction, one set of prices and one budget for each advertiser, so there's no revenue to give to either ranker. And clicks aren't what we decide on.

So use it as a quick filter before the test, when many candidates are waiting. Never use it as the verdict.

### Reading a test sooner {#sooner}

Three weeks is long. There are two honest ways to shorten it.

The first is to plan the looks. If we want to look three times, we say so before the test, and set a stricter bar for each early look. The bars are chosen so the chance of a false win, over all the looks together, stays where the review agreed. The bar on day five is very high.

A win on an early look still has to wait for the sales, so early looks rarely ship anything here.

The second is to shrink the swing. Much of the difference between people was there before the test: heavy clickers were heavy clickers last month. So subtract what each person's earlier revenue would lead us to expect, and compare what's left.

The people needed grow with the swing squared. So if the past explains half of that, half the people are enough.

Use only data from before the test, which the new ranker can't have changed.

### Is the test itself sound? {#sound-test}

A test can lie before anyone reads it. Three checks come first.

Count the people. The two groups should be the same size, give or take luck. If the new group is short by even one in a hundred, rows are going missing. The people who are missing aren't like the rest, so no result from that test counts.

Run the live ranker against itself. Split people and budgets the same way, give both groups the same ranker, and look for a gap. There should be none beyond luck. Do it before the first real test, and again whenever the router or the budget store changes.

Look for silence. An advertiser whose sale reports stopped looks like one with no sales. So sales per dollar uses only advertisers who reported in both groups, and the page shows how many dropped out.

The random draws go on during a test, in both groups alike, so they don't favour either.

### A stage that stops on a noisy hour {#noisy-hour}

At three in the morning the first stage stops itself, and nothing is wrong. Revenue was low for one hour, by luck.

{{figure: noisy}}

An hour of the first stage can show only a drop of about {{hour_drop_pct}}, so an hourly check against our line mostly measures luck. A day can show {{day_drop_pct}}, which is finer than the line.

So use two clocks. Every hour, look for what an hour can show: a fall of more than {{hour_drop_pct}}, budgets running out by midday, slow pages. Once a day, read the revenue line.

A false stop costs a delay, and no money. A person looks at what tripped it, and reopens the stage if it was luck. They don't raise the line because it was annoying.

### When the chances are not all equal {#unequal-chances}

Our draw treats all {{explore_top}} alike. That's the easiest to count, and not the cheapest. We could favour the better ads, so the second-placed ad is drawn often and the twentieth rarely. The page loses less.

But a click on an ad with a chance of one in a thousand counts a thousand times. A few such clicks can swing the whole figure. The usual answer is a cap, say at a hundred. The figure gets steadier, and a little too low for ads with a rare chance.

So report how many equal-weight auctions the weighted ones are really worth. When a few heavy rows carry most of the total, a million rows may be worth only ten thousand. Then the figure is as shaky as ten thousand.

And some first choices had no chance at all, because they were outside the live top {{explore_top}}. No weight can help those. Step 4 leaves their auctions out and prints the share. When that share isn't small, add a low estimate that counts them as worth nothing, so a ranker can't hide behind picks we can't check.

### Is the offline gate any good? {#gate-check}

Every launch also tests the gates. Put two numbers side by side: what the drawn auctions said a ranker would gain, and what the live test found. After a few launches we know how far to trust the first.

One covers first place and the other the whole page, so they won't match exactly. But they should agree on better or worse. When they don't, there are three suspects.

- The new ranker's first choice was often outside the draw.
- A signal in the log differs from what the live ranker really used.
- The new ranker's top picks are its own overestimates.

The last one is easy to miss. Out of four hundred chances, the highest are often the ones that guessed too high. So check chances twice: over all the drawn ads, and again over only the ads the new ranker would put first.

Until the two agree again, no new design skips the full test on the strength of its logs, and retrains spend longer in the first stage.

### Harm that takes months {#slow-harm}

Some damage is too slow for any test. People who see more ads they don't care for learn to skip all of them.

The group held back on the old ranker shows it. That ranker keeps its routine retrains, or it would get worse just by ageing.

Each month, compare it with everyone else. If the new ranker's lead shrinks month by month, people are getting tired of its ads. After three months the group joins the rest, and a new one is held back for the next change.

It can't show advertisers giving up, because their ads run in both groups and disappear from both alike. For those, follow each advertiser's spend from month to month. Compare the ones whose clicks changed most under the new ranker with the ones whose clicks hardly changed. That's weaker evidence than a test, so say so.
