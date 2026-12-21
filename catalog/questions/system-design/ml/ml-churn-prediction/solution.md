## The question {#question}

A streaming service wants to know which subscribers are about to cancel. Every Monday its marketing team writes to a short list of them with an offer, a free month, before they go. Design the system that makes that list, and keeps it useful as people and prices change.

{{figure: question}}

We'll follow one subscriber. Hana has paid for two years, and all winter she watched about 12 hours a week, mostly one crime series.

The series ended four weeks ago. Since then she has watched about 4 hours a week, and last week only 2. A year ago she took a twelve-month promotional price, and it ended a month ago. So she now pays full price for a service she barely uses.

Three others stand beside her on the same Monday. Bram watches every evening, and will stay whatever we do. Cal is moving abroad, where the service doesn't run, and will leave whatever we do. Tove pressed cancel on Saturday, and keeps watching until her plan ends.

If nobody offers Hana anything, she opens the cancel page on day 8 and cancels on day 9. If a free month reaches her on Tuesday, she stays. The story knows both. No design does.

Here's one problem to keep in mind. Suppose we send Hana the free month, and she stays. Next month her record says "stayed". Was that us, or would she have stayed anyway?

Steps 6 and 7 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who acts on the output, and how often? | The marketing team, once a week. The list must be ready on Monday morning, and they can contact {{list_capacity}}. |
| What can they offer, and what does it cost? | A free month. Most people ignore it, so each offer sent costs about {{offer_cost}} on average. |
| What is a kept subscriber worth? | About {{save_value}}, the payments of the months they would have lost. |
| How many subscribers, and how many leave? | About {{subscribers}} pay. About {{monthly_churn_pct}} ask to cancel in a month. |
| What counts as leaving? | Ending the subscription by their own choice. A card that fails to pay is another team's job. |
| Does a cancel take effect at once? | No. Most people press cancel and keep watching to the end of the month they paid for. On any Monday, about {{pending_pct}} of subscribers are in that state. |
| Do you need a live score? | No. A weekly score is enough, as long as the list lands on time. |
| May we hold the offer back from some people? | Yes, a small random share. |

So we build a weekly job that hands marketing a list every Monday morning. It learns from what really happened to people on past lists and off them. It notices when the list stops working, and replaces its own model safely.

What does doing well mean? Not finding people who leave: many of them leave anyway, offer or not. We count subscribers kept, less what the offers cost, as {{fig:goal}} shows. And nobody gets more than one offer in a month.

{{figure: goal@live}}

We leave out the offer itself, its wording and its design. We leave out billing, and cancels caused by a card that fails. The campaign tool that sends the offers is someone else's; it reads our list. Winning back people who have already pressed cancel is a separate rule.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{monthly_churn_pct}} ask to cancel in a month.** Nearly everyone stays. So a model that says "stays" for everyone is right {{always_stay_accuracy}} of the time, and finds nobody.

**{{list_share}} of subscribers fit on one list.** Marketing acts on this thin slice only. So the list is judged at its own size, not over everyone.

**{{window_days}} before a Monday's answer is in.** A row for this Monday can't say who left until then. So every check, and every new model, is at least a month behind.

**{{breakeven_effect}} of the people offered must stay because of it.** An offer pays only if it keeps more than this share of everyone it reaches. Finding leavers is not enough.

{{fig:sizes}} puts a month of cancels beside one list.

{{figure: sizes}}

{{all-numbers}}

## Step 1: Rank by falling viewing {#falling-hours}

Marketing needs a list of at most {{list_capacity}} by Monday morning. Cancels are on record, but nobody has kept what each subscriber looked like on a past Monday. Nobody has said what a right list is, either. So there's nothing to train a model on yet.

> Think first: Marketing wants a list on Monday, and we have nothing to learn from. What can make it?

Start with what marketing already trusts: people who stop watching are thinking of leaving. A weekly job, the list builder, compares each subscriber's viewing over the last four weeks with their own usual week before that. It ranks the biggest drop first.

Then it drops anyone who got an offer in the last month, since one a month is the most anyone gets. It keeps the top {{list_capacity}}, {{list_share}} of subscribers. Someone who joined last month has no usual week yet, so the rule can't rank them.

Run the four, as {{fig:four-people}} shows. Tove and Cal watched about a fifth of their usual over the last four weeks, so they top the list. Hana's weeks average about 4 hours against her 12, which puts her just below them. Bram's viewing is steady, and he's near the bottom.

{{figure: four-people}}

Why compare people with their own past, and not just list the lightest watchers? Because people who have watched little for years stay. It's the change that signals leaving.

A rule like this is a **baseline**: a simple method that needs no training, which every model must beat. It's cheap, and anyone can read why a person is on the list. It stays to the end of this design, as the bar a model must clear and the fallback when the model can't run.

But it reads one signal. A family back from a two-week holiday has half its usual average, and lands near Hana. The rule can't see a price that just went up. And it lists Tove, who has already left in all but name.

Hana is on the list. Was that right? Nobody has said what "right" means, or when we would know.

## Step 2: Say what counts as leaving {#cancel-window}

Follow Hana with no offer. She stops watching, and opens the cancel page on day 8.

She presses cancel on day 9, and her plan ends on day 24. Each of those could be called "she left", and a model learns whichever one we pick.

> Think first: Hana stops watching, looks at the cancel page, cancels, and her plan ends. Which of these is the yes, and counted from when?

| Option | Verdict |
|---|---|
| Stopped watching for two weeks | Breaks: the holiday family stops and comes back, and Hana still watched 2 hours last week |
| Visited the cancel page | Breaks: many people read the terms and stay |
| The plan ended within the window | Breaks: someone who asks on day 9, with a billing date after the window, counts as staying |
| Asked to cancel within a window from the Monday | Our pick |

So every row gets a date and a question. A row is one subscriber on one Monday. Its **label**, the answer a row teaches a model, is yes if they ask to cancel within {{window_days}} of that Monday.

The request counts, not the day the plan ends. The end follows the billing date, not the decision. A card that fails is left out.

{{figure: hana-days}}

When is a label known? A yes is known the day the request comes. A no is known only when the window closes.

On day 8, Hana's row and Bram's both look like stays, and neither is one yet. On day 9 her request arrives, and her row is a yes.

Cal asks to cancel later, on day 15, and his row becomes a yes then. Bram's is still open after that, and only on day 30 is it a no.

So the newest Mondays, whose windows are still open, stay out of training whole. Counting them as stays would label people who are about to leave as stayers. Keeping only their yeses would make recent weeks look full of leavers.

What about Tove? She has already asked, on Saturday, before this Monday. So the row's question, will she ask within the window, means nothing for her. On any Monday {{pending_cancels}} are like her, enough to fill {{pending_lists}}.

They get no row at all. Their answer is known, and the separate win-back rule writes to them.

The cost: labels are a month behind, so the newest weeks can't teach. And some people cancel and are back within days, and the label calls them leavers. Go deeper has those.

We know what Hana's row will say. What may the row know about her on Monday?

## Step 3: Build each row as it stood on Monday {#as-of-monday}

A first model is trained in April. Its rows are built from the account tables, which hold each subscriber as they are today, and each row is matched with its label. Offline it looks far better than the rule. On its first live Monday, it finds no more leavers than the rule did.

> Think first: We have Hana's label. Where do the values we train on come from?

The April rows knew the future. Take Hana's row for that Monday, rebuilt in April. "Cancel-page visits in the last month" was counted up to April, so it held her visit on day 8. Her hours last week were April's, and her status said cancelled, as {{fig:two-rows}} shows.

{{figure: two-rows@rebuilt}}

That's **leakage**: a row holding something that was only known after its date. The model learned that a cancel-page visit means leaving. That's true afterwards, and useless on Monday. Nothing failed, so nobody noticed until the model ran live.

The fix is to keep each row as it stood. Every Monday, before scoring, a snapshot job writes one row for each subscriber, with every value cut at midnight on Sunday, and stores it. The list builder scores those rows. The trainer later learns from the same stored rows, so training sees what scoring saw.

{{figure: two-rows}}

Hana's stored row has 2 hours last week, and about 4 a week over the last four weeks. It has a promotional price that ended a month ago, two years as a subscriber, and no cancel-page visit.

Not everything about the cancel page is a leak. A look at the terms before Sunday stays in the row: it happened, and the person hadn't decided. Only what came after the Monday leaks.

The cost is a stored table for every Monday, about {{snapshot_size}} each. A new signal has no past, so it's logged for months before a model can use it, or rebuilt from old events with the same Sunday cut. And each week a sample of rows is worked out again from raw events, to check that the stored values still match.

We have honest rows and honest labels. But the rule still reads one signal of the many in a row.

## Step 4: Train trees on a year of Mondays {#trees}

The rule puts the holiday family near Hana. Hana's row says more: a falling habit, and a price that went up a month ago, after two years. Each sign alone is common. Together they mean something, and the rule reads only one.

> Think first: The rule reads one sign. What model reads Hana's whole row, and what does it learn from?

A model can weigh signs together. Ours is **gradient-boosted trees**: many small decision trees whose answers add up, each fixing the mistakes of those before it. They take a table of numbers, cope with missing values, such as the usual week of someone who joined last month, and train in hours.

{{figure: model-path}}

Which rows? A stable hash of the subscriber id picks {{sample_pct}} of people. The hash is a fixed function of the id, so the same person is picked every time.

Every Monday of theirs over the last year goes in. That's {{training_rows}}, and {{positives_in_training}} of them end in a cancel request.

Why sample people, not rows? A person's Mondays stay together, so step 5's test can keep whole people out. And the share who leave stays as it is in life, so the score keeps its meaning. {{positives_in_training}} is plenty for trees over rows of a few hundred values.

They aren't that many separate cancels, though: one request is a yes on every Monday whose window holds it.

We could keep every leaver and drop most stayers, as teams do when yeses are rare. But the table already trains in hours, so that saves little. And every score would then need correcting back to a chance.

Scoring is cheap too. Every subscriber together takes about {{scoring_core_min}} of one core.

That fits the night with room to spare. So the list needs no stages, such as a cheap model that shortlists people for a costly one. Every subscriber gets the full score.

Two other models come up. Logistic regression is a fair second check, but it adds signs one at a time. To see a falling habit together with a new price, someone must add that pair by hand, and every pair like it.

A network over each person's daily viewing might catch patterns over time. It costs far more to train, and must beat the trees first.

The cost: trees are harder to explain than the rule. So each row keeps its top few reasons, the values that pushed its score up most, for marketing. And a score has to be judged before anyone trusts it.

The trees put Hana on the list. Are they better than the rule where it matters?

## Step 5: Judge the top of the list on later weeks {#list-size}

The trees are right about {{always_stay_accuracy}} of the time. So is a model that says "stays" for everyone. Marketing reads only the top {{list_share}}, and accuracy says nothing about it.

> Think first: The trees are right nearly all the time. How do we tell whether they make a better list?

Judge the list as marketing will use it. Take {{test_weeks}} after the last one the trees trained on, and only people outside the training sample. Each Monday, take the top {{list_share}} of the ranking, and count how many asked to cancel in the window.

That's **precision at k**: of the top k people a model ranks, the share who really left. Here k is the list's size.

{{figure: top-slice}}

The rule's top slice finds {{rule_precision_pct}}. The trees find {{top_list_churn_pct}}.

That's {{lift}} the share among everyone, on the one slice that matters.

A new model passes only if it beats both the rule and the live model there, overall. In each plan, country and length of subscription, it must be no worse than the noise. A better total can hide a slice it made worse.

Is the gap real? The test weeks give {{test_rows}}. At that size a gap of a point is far outside the noise, and even a slice of a tenth of the test rows can show it.

Why later weeks, and other people? A random split puts Hana's Mondays on both sides, and her later weeks teach the earlier ones. The test would grade the model on people it has already met.

The area under the curve, a score of how well the whole ranking puts leavers above stayers, is a fair first check. But marketing reads one thin slice of that ranking.

The cost: the test weeks need labels, and the trainer can't see them. So on a new model's first Monday, the newest Monday it learned from is {{model_age_days}} in the past. We don't refit on the test weeks once the test passes: the model that runs is the model that was tested.

And the listed people of those weeks got offers, so their labels are bent; step 7 reruns this test on rows no offer touched.

Marketing asks the obvious next question. Of the {{list_capacity}} we contact, how many do the offers keep? Precision counts leavers, not saves.

## Step 6: Keep a random few from the offer {#no-offer-group}

A month after the trees took over, marketing reports that {{offered_churn_pct}} of the people offered left. The tests found {{top_list_churn_pct}}. Either the offer kept some, or the model is too high, and nothing we have can tell which.

> Think first: Fewer of the offered people left than the model said. Was it the offer?

Compare with people who got nothing. A stable hash of the subscriber id puts a small random share of everyone in a withheld group, once. When one of them makes the list, they stay on it but get no offer.

That's a **holdout group**: a random set of people kept from the offer, to compare with those who got it. It comes to {{holdout_per_week}}, and each row saves its chance of being withheld. Since the group is drawn once, nobody is offered one month and withheld the next.

Its hash adds a salt, a fixed string of its own, to the id. So the withheld group is drawn apart from the training sample. A person stays withheld for a year, then a new salt draws a new group.

{{figure: two-groups@split}}

When the windows close, compare the share who left in each group. In the withheld group it's {{top_list_churn_pct}}, as the test found. Among those offered, it's {{offered_churn_pct}}.

So the offer keeps {{offer_effect}} of everyone it reaches.

Does that pay? An offer costs {{offer_cost}}, and a kept subscriber is worth {{save_value}}.

So an offer pays once it keeps {{breakeven_effect}}. Inside the window this one keeps more, so it pays, narrowly.

{{figure: two-groups}}

Is that gap real? Telling the two apart needs about {{holdout_needed}}, counting the noise in both groups.

{{holdout_weeks}} of lists hold that many. They're read when the last window closes, {{read_days}} after the first list.

Other comparisons fail. Against everyone not on the list: those people were never as likely to leave, so the gap shows the ranking, not the offer. Against last year's list: a season, a price or a new show changes both. Letting marketing pick whom to skip: they skip people who look safe, so the groups differ before any offer.

The cost: each week the withheld people lose an offer that would have paid, about {{holdout_cost}}. And a free month may only move some cancels past the window. So a read inside the window is a little hopeful. Go deeper follows both groups for two more months, and counts only the saves that last.

Now we know the offers change who leaves. And the next model learns from those labels.

## Step 7: Keep offered rows out of the risk model {#offered-rows}

Hana was offered and stayed. Her row says "stayed", and so do most rows like hers. The next model learns that people like Hana stay, scores them lower, and drops them off the list. Next month, with no offer, they leave.

> Think first: Hana was offered and stayed. Does her row teach the next model that people like her stay?

The model's own action rewrote its labels. That's a **feedback loop**: a model's own actions changing the labels the next model learns from. Left alone, the list swings: one month people like Hana are on it, the next month they're off.

{{figure: which-rows@rows}}

So the risk model learns only from rows no offer touched. Each kept row gets a weight: the number of people it counts as in training. Two kinds of row qualify.

- A row whose person made no list during its window. It comes from the training sample, which holds one person in {{sample_weight}}, so it counts as that many.
- A row whose person made a list, that Monday or later in its window, and was withheld. It counts as {{withheld_weight}}, since the others like it were offered and dropped.

{{figure: which-rows}}

On one Monday's list, {{holdout_per_week}} withheld rows go into the table, and the rest of the list stays out. Hana's row, offered, is out. Her lookalike in the withheld group, who left within the window, is in.

Why weigh the second kind? Some people were listed during the window because their risk was rising. Most of them were offered, so their rows are dropped.

Without the weight, the table would hold too few of these risers, and lean towards stayers. Each withheld riser counts as {{withheld_weight}}, which puts the risers back at their true share.

The model now answers one question: the chance of leaving if nobody offers anything. An offer from an earlier month happened before the Monday, so it stays in the row as a value. We assume that being listed changes nothing by itself; only the offer does.

Step 5's test now runs on these rows too, with the same weights, for both models. People the live model never listed count with their own labels. People it listed count only through the withheld few: {{clean_test_rows}} over the test weeks.

So the replay can say which model's top slice holds more people who would leave with no offer. Where a new model agrees with the live list, the replay reads that part coarsely, through few rows. It can't show what a new list does to marketing's week; step 11 does that.

A slice of a tenth of the withheld rows only shows a gap between two models of about {{slice_gap}}. Most countries are smaller than a tenth. So step 5's slice gate is "no worse than the noise", and the test reports the noise for each slice.

Counting every offered row as a leaver is no fix either. Most of them would have stayed anyway, so the top would fill with false leavers.

The cost: the top of the ranking learns from few rows, and its slices read coarsely. The offered rows aren't wasted, though. They measure the offer, next.

Marketing now wants to know where to stop. Is an offer worth sending to Hana at all? That needs her score to be a real chance.

## Step 8: Turn the score into a real chance {#real-chance}

The model says {{hana_raw}} for Hana. Yet of people scored like her on the newest labelled Mondays who got no offer, {{hana_risk}} left.

Does the gap matter? The withheld group says that, across the list, an offer keeps {{kept_share}} of the people who would have left. So it pays only for someone whose chance of leaving is above {{stop_chance}}. Hana's two numbers fall on either side of that line.

> Think first: The model says {{hana_raw}} for Hana. Can marketing read that as a chance?

Not yet. The trees learned from a year of Mondays, winter's peak of cancels among them, so their scores match that year's average. This spring fewer people leave at every score, as {{fig:score-bands}} shows.

{{figure: score-bands@raw}}

So each retrain fits a mapping from score to chance. It uses the newest labelled Mondays, rows with no offer only, and keeps the order of the scores. That's **calibration**: making a score match how often the thing really happens.

{{figure: score-bands}}

Why no offered rows? They left less because of the offer, so the chances at the top would come out too low.

Then it's checked band by band. Of the people given a chance, about that share should have left. If not, the mapping is fitted again. From now on, a person's risk is this chance.

With real chances, the list can stop where an offer stops paying, not at the cap. At her raw score, Hana's offer seems to earn a little. At her real chance it loses a little, so the line leaves her off. The same line keeps Cal, and most of the riskiest people on the list.

The cost: the check needs labels, so it runs a month behind. And a season moves the chances before it moves the order.

But the line assumes an offer keeps the same share of leavers in every band. Does it? Cal leaves whatever we send.

## Step 9: Offer where it changes the outcome {#who-it-changes}

Split the list in two by risk, and read each half's withheld group. In Cal's half, about as many leave with the offer as without. In Hana's half, one in three of those who would leave stay. Step 8's line keeps most of the half the offer can't help, and drops most of the half it can, Hana included.

> Think first: Cal is more likely to leave than Hana. Who should get the offer?

{{figure: band-gaps@without}}

The person to offer is the one the offer changes. That's **uplift**: how much an offer changes the chance that a person leaves. We read it for bands, not people.

Sort everyone by real chance, and cut the ranking into bands the size of half a list. So each half of the list is a band: Cal's at the top, then Hana's.

For each band, the saves are the share who leave without the offer, less the share who leave with it. Both shares must come from random groups. On the list, the withheld group gives them.

In Cal's half, the offer keeps only {{top_saves}} of the people it reaches. Each offer there loses {{top_loss}}.

In Hana's half, each offer earns {{low_value}}. Below the list, nobody was offered, so there's nothing to compare.

So the band just below the list gets the mirror of the holdout. A random {{explore_pct}} of it get an offer, by a hash of the subscriber and the Monday, with the chance saved. The withheld group never gets one.

{{figure: band-gaps}}

When those windows close, an offer in the band below earns {{below_value}}.

| Option | Verdict |
|---|---|
| Highest risk first | Breaks: Cal's half tops it, and the offer keeps almost nobody there |
| Lowest risk first | Breaks: Bram stays anyway, so nobody is kept |
| Highest value first, read band by band from random groups | Our pick |
| A model of each person's effect | Works at a cost: finer, but it needs many more random rows; Go deeper has it |

So the list builder takes bands in order of value, until the value reaches zero or the list is full. The list was Cal's band and Hana's, earning {{risk_list_net}}. Now it's Hana's band and the one below, earning {{saves_list_net}}. Hana gets her free month on Tuesday.

Cal is off the list now. How would we notice if offers start working for people like him? The withheld group only covers the list.

So the random offers move with the list. Each Monday they go to the two bands beside it: now Cal's band above it, and the next band down below it.

Telling Cal's band's saves from break-even needs about {{explore_needed}}. That's {{explore_weeks}} of random offers, read when their windows close.

Together the random offers in the two bands cost at most {{explore_cost}}.

Bands far below, like Bram's, get none. An offer must keep {{breakeven_effect}} of everyone it reaches, and there so few would leave that it would have to keep most of them. No band comes near that.

The cost: marketing stops writing to the people most likely to leave, which takes some explaining. And random offers cost money every week.

Every band's reading is weeks old. What if the people change faster than that?

## Step 10: Notice a shift before the labels do {#price-rise}

On Thursday the standard plan's price rises for everyone on it, about a third of subscribers. The rise was planned, and the model's owner knew a week ahead. The trees learned that a recent price rise, like Hana's, goes with leaving. On Monday the list fills with people whose price just rose, and no label will say whether that's right for a month.

> Think first: The price rose on Thursday. What can tell us on Monday that the list has changed?

Precision at the list's size can't: it needs labels, so it stays calm for a month. A retrain this week can't either. No row with the new price has a label yet, so a new model knows nothing more.

Watch what needs no label. Every Monday, a monitor compares the new rows with the last eight Mondays. It checks each value's spread, the spread of risk, the list's mix by plan, country and length of subscription, and the snapshot's row count.

Live rows moving away from the ones the model learned from is **drift**.

{{figure: score-spread@usual}}

The row's value "price rose in the last three months" jumps from rare to a third of rows at once. The list's share on the standard plan swings, as {{fig:score-spread}} shows. An alarm goes to the model's owner that same Monday.

{{figure: score-spread}}

The owner knew a rise was coming. The monitor says how far it moved the rows and the list. The trees have seen recent price rises on few rows, never on a third, so their scores here go past what they learned from.

The alarm says the inputs moved, not that the list is wrong. So a person decides. They may keep the list, since a price rise really does push people out. Or they may cap the list's share from that plan until the withheld group answers.

When that Monday's window closes, its withheld group has labels, and the saves by band are read again. A month after that, a retrain has seen the new price.

The cost: every alarm needs someone who owns it, or alarms get ignored.

A retrain is ready, and the band readings may change the policy too. Do we simply switch on Monday?

## Step 11: Test a new list on half the subscribers {#new-policy}

On paper, ranking by value earns {{saves_list_net}}, against {{risk_list_net}} for ranking by risk. But the paper is band readings from small random groups. And switching changes who is written to, and how often, for everyone at once.

> Think first: The new way of choosing looks far better on paper. What do we check before everyone gets it?

Match the gate to the change. A routine monthly retrain, with the same values and policy, passes step 5's test. Then it builds a shadow list for two Mondays: written down, never sent, and compared with the live list for overlap and mix. Then it takes over, and the old model stays loaded, ready to switch back.

A new way of choosing needs an experiment. A stable hash of the subscriber id splits everyone in two, once, so each person meets one policy. That's an **A/B test**: people split at random, each part on one version, and the parts compared at the end.

{{figure: two-halves@split}}

Each half gets its own list, half the size, and its own withheld group, for {{experiment_weeks}}. Then the halves are compared on subscribers kept, less offer spend.

Guardrails must not get worse: complaints, people who stop marketing mail, and people who cancel and rejoin to get an offer.

{{figure: two-halves}}

Is that long enough? If the paper is right, the new half keeps about {{extra_kept}} more subscribers. Chance alone moves the gap between two halves by about {{experiment_noise}}.

So the read decides. A policy that gained a quarter as much would not show, though.

Why not split each week's list in two? A person drawn again each week sits in both arms, and the two lists overlap. And the band readings alone can't show complaints, opt-outs or people gaming the offer.

The cost: half the subscribers wait two months on the old policy. And the test reads late, a month after its last list.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, Hana's Monday.

{{figure: flow-monday}}

Then, a month later, her row's label is final. She was offered, so her row measures the offer, and the next model learns from rows no offer touched.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the labels and the offers, not on the model: what counts as leaving, what a row may know, and what an offer changes. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who acts on the list, its size, an offer's cost and a kept subscriber's value |
| 10 | Steps 1 to 3: the rule, what counts as leaving, rows as they stood |
| 8 | Steps 4 and 5: the trees, and judging the top of the list on later weeks |
| 10 | Steps 6 to 8: the withheld group, the rows the model may learn from, a real chance |
| 11 | Steps 9 to 11: who the offer changes, a shift with no labels, a safe change |

Say early that the offers change what you will learn, even if you only fix it later.

Expect a push on a late snapshot, on offers that only delay a cancel, on yearly plans, or on people who learn that cancelling brings a free month. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a rule on falling viewing, and let four subscribers break each design in turn.

1. Nothing to learn from: rank by falling viewing.
2. Four dates that could each be "she left": a cancel request within a window from the Monday.
3. Rows that knew the future: store each row as it stood on Monday.
4. One signal: trees over the whole row, on a sample of people.
5. A model that is right almost always: judge its top slice on later Mondays and other people.
6. Fewer offered people left than predicted: a withheld group, drawn once.
7. Labels the offer rewrote: learn only from rows no offer touched, each at its weight.
8. A score that runs high: map it to a real chance on recent rows with no offer.
9. Offers spent on people who leave anyway: rank by value, read from random groups.
10. A price rise with no labels yet: watch the inputs every Monday.
11. A new way of choosing: a split by subscriber, and a shadow list for a routine retrain.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When Monday's snapshot is late {#late-snapshot}

The snapshot job can overrun, its row count can come out wrong, or the weekly spot check can fail. Marketing still plans the week on Monday morning. So the list builder has a fallback, as {{fig:fallback}} shows.

{{figure: fallback}}

If this Monday's rows aren't ready by a set hour, it ranks with the rule, straight from viewing history. It still drops anyone offered in the last month, and anyone who has pressed cancel, like Tove. Without that, {{pending_cancels}} who have pressed cancel, many of them watching less, would take most of the list.

The list lands on time, marked as made by the rule, and the monitor pages the model's owner.

What survives a restart? The stored Monday rows and the offer log are written once and kept. The list builder writes its list under the Monday's date, so a rerun replaces it rather than adding a second. The campaign tool reads only the newest finished list.

### An offer that only delays leaving {#delayed-leaving}

A free month can move a cancel rather than stop it. Someone who would have left this month leaves two months later. Inside the window, that counts as a save.

{{figure: after-window}}

So both groups are followed for two more months, as {{fig:after-window}} shows. The gap narrows in the second month, from {{offer_effect}} to {{lasting_effect}}, then holds. A few saves were only delays.

A save counts only if it lasts, since {{save_value}} is the months a kept subscriber goes on paying. The lasting gap is still above break-even, {{breakeven_effect}}, with less room than the window's read.

Each band's value is worked out again on its own lasting gap, and the list builder uses those once they're in. A band whose value was near zero inside the window can fall below it.

### From bands to a model of each person's effect {#effect-model}

Bands of chance are coarse. Two people with the same risk can react to an offer differently. A finer answer is a model of each person's effect.

One way trains two models, one on offered rows and one on unoffered rows, and takes the difference. Another trains one model with the offer as an input. Both need far more random rows than the bands, since the effect is a small difference between two noisy chances.

Check either one only on random rows: the withheld group and the random offers. Anywhere else, who got an offer depended on the model, and the check flatters it.

### Precision, recall and the area under the curve {#offline-numbers}

Why not accuracy? A model that says "stays" for everyone scores {{always_stay_accuracy}}. So we judge the list's top slice, and the measures behind it, as {{fig:goal}} shows.

{{figure: goal}}

**Recall** is the other common measure: of everyone who left, the share the list held. One list holds only {{list_coverage}} of a month's cancels, even at best. Marketing can't contact more, so recall is the wrong goal here: raising it needs a longer list.

The area under the curve scores the whole ranking at once. It's a rough check that nothing broke. Precision at the list's size then decides, by plan, country and length of subscription.

### Cancels that come back {#come-back}

Some people cancel and rejoin within days, or withdraw the request. The label calls them leavers. We keep it that way, since they asked, and count rejoins apart.

Some people learn that cancelling brings an offer. They press cancel, get the win-back offer, and stay. So the rejoin rate is a guardrail, and nobody who left and came back recently gets an offer.

### Several offers instead of one {#many-offers}

Marketing may have a discount, a free month and a cheaper plan. Each costs something different, and suits different people.

Then each band's random groups are split between the offers. Each offer gets its own saves, its own cost and its own value. The list builder picks the best offer for each band, and the random groups keep reading the others.

The price is more random groups, and slower reads, since each group is smaller.

### Monthly and yearly plans {#plans}

A yearly subscriber can only leave at renewal, so a window from any Monday means little for them. Their window and their list are tied to the renewal date instead: they're scored in the weeks before it.

They give few labels, a year apart. So they're judged as their own slice, and their readings are coarse.

### What the list may use {#fair-use}

No sensitive traits go into a row. People who opted out of marketing are never listed. Rows have an end date, and are deleted after it.

Check who gets offers, by country and age of account. A list chosen by value can turn into a hidden price cut for some people and not others. Somebody should decide that on purpose.
