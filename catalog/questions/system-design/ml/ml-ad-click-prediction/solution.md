## The question {#question}

Design a system that predicts the chance that a reader clicks an ad, so an auction can choose which ad to show. Views arrive in the billions, and clicks are rare.

{{figure: question}}

We'll follow one page. At 08:10 on a Tuesday in April, Ilse opens an article about balcony gardens in a news app. The page has one ad slot, and many ads may fill it. We watch three.

- **Claywick** sells planters, and has run its ad for months. It pays {{clay_bid}} when someone clicks.
- **Mossbed** sells seed boxes. Its ad started at 08:00 today, on garden pages only. It pays {{moss_bid}} when someone clicks.
- **Tallybrook Bank** pays {{bank_cents}} for every view, clicked or not.

A new ad runs on a few servers until 08:15, so only five people have seen Mossbed's so far. One of them, Femi, clicked.

Which ad should Ilse see? Two offer money for a click, and one offers money for a view. We can only compare them if we know how likely a click is.

So this isn't sorting. Say our chance is ten times too high for every ad that pays by the click. Their order would still be right, but Tallybrook, with real money for every view, would never win again. The chance has to be right as a number.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which part is ours? | The chance of a click. Finding the ads that may run is done, and so is the auction. It ranks ads by what a view is worth: the bid times your chance. |
| How do advertisers pay? | Most pay by the click. The winner pays the lowest price that still beats the next ad, worked out from your chance. Some pay by the view, for the same slots. |
| How many slots are there to fill? | About {{auctions_per_day}}. {{seen_pct}} of the ads shown are really seen on screen. |
| How many ads for one slot, and how long do we have? | About {{candidates}}, and your part has {{rank_ms}}. |
| Do we know what was seen, and which clicks are real? | The app reports whether an ad was on screen long enough to see. A separate service marks clicks from bots and slips of the thumb. Trust both. |
| How often do ads change? | Thousands start every hour, and any of them may stop at any moment. |
| What ranks the ads today? | The bid times each ad's past click rate. You may log more than we do. |
| Do we learn about sales after the click? | From some advertisers, days late. Start with clicks. |

So we build the part that gives each ad a chance, in time for the auction, and keeps learning as ads come and go. We also have to test a new model before advertisers pay by it, and notice when a live one goes wrong.

What does doing well mean? Of all the views we call 2 in 100, about 2 in 100 should be clicked, in every large group of ads. {{fig:goal}} shows how that serves the goal.

{{figure: goal}}

We leave out which ads may run, their budgets, the auction's own rules, and marking bad clicks. Sales after the click can wait, and Go deeper says what they would change.

## The numbers that matter {#numbers}

Four numbers shape this design.

**One view in {{views_per_click}} is clicked.** Nearly every view ends with no click. A model that always says no is right 99 times in 100, and worth nothing.

{{figure: one-day}}

**{{candidates}} for one slot.** The model runs once for each, so it must be very cheap.

**{{rank_ms}} for all of them.** There's time for one request that fetches every ad's counts, but not for a question about each ad in turn. Everything else the model knows has to sit in the server's own memory.

**{{distinct_values}} in a month.** That's how many different ad ids, words, and pairs such as "garden ad on a garden page" turn up. Something learned about each one, kept under its name, never stops growing.

{{all-numbers}}

## Step 1: Price a view by the ad's past clicks {#past-rate}

Tallybrook offers {{bank_cents}} for a view. Claywick and Mossbed offer nothing for a view, only for a click. The auction can't compare the two offers yet.

> Think first: One ad pays for a view, two pay for a click. How can the auction compare them today, with no model?

Turn the bid for a click into cents for a view: multiply it by the chance of a click. An ad that pays {{clay_bid}} and is clicked once in a hundred views is worth a little under a cent a view.

For the chance, start with what needs no training. Use the ad's own past click rate, its clicks divided by the times it was shown. That takes two counters for each ad, kept in memory where the ad server can read them.

Mossbed has five views and one click. Taken as it is, that's one in five, so a view would be worth {{moss_raw_value}}. Mossbed would beat almost any ad in the app on the strength of one lucky click.

So we steady the rate. Pretend that every ad starts with {{prior_views}}, clicked at the usual rate of one in {{views_per_click}}. A few real views hardly move that, and thousands of them take over.

{{figure: cents-a-view}}

Steadied, Mossbed's rate is {{moss_steady_pct}}, and a view is worth {{moss_steady_value}}. Claywick's is {{clay_shown_pct}}, over a million showings. Both are worth less than Tallybrook's offer, so the bank wins Ilse's slot.

The past rate stays to the end of this design. It's what we use when a model is late, and it's the bar every model must beat.

But it's one rate for each ad, on every page and for every reader. And Claywick's looks low, for an ad that has run for months. Was it really seen a million times?

## Step 2: Count only the ads someone saw {#seen-ads}

Claywick's ad often sits near the end of long articles. It was shown {{clay_shown}} times, and only {{clay_seen}} of those were ever on screen. The rest count against it, as if people had looked and said no.

> Think first: An ad was shown and not clicked. When is that a real no?

A model learns from rows, one for each thing that happened. So we have to say exactly what one row is, and what its answer means. That answer is the **label**: what a past view turned out to be, clicked or not, for a model to learn from.

| Option | Verdict |
|---|---|
| Every showing without a click is a no | Breaks: ads low on a page look bad, because nobody scrolled to them |
| Write the no at once, and fix it if a click comes | Works at a cost: rows are fresher, but the newest hold too few clicks, so chances learned from them are too low |
| Seen ads only, each settled after {{click_window_min}} | Our pick |

A row is one ad that was on screen long enough to be seen. It's a yes if a real click comes within {{click_window_min}}, and a no if that time passes without one. An ad that was never on screen makes no row, and a click marked as bad doesn't count.

Why that long, when Femi took 40 seconds? We measured it. We watched some views for a whole day, and nearly every click they ever got came in the first half hour.

{{figure: claywick-showings}}

Counted this way, Claywick's rate is {{clay_seen_pct}}, not {{clay_shown_pct}}. A view of it is worth {{clay_seen_value}}. Mossbed's five showings were all on screen, so its rate stays.

The two counters count only seen ads now, but they don't wait. So a rate read from them is a touch low, because the newest views may still get a click.

A small job, the joiner, does this. The app reports views and clicks to it, each under the showing's id. It holds each showing until its time is up, then writes the row.

The price is that every row is at least {{click_window_min}} old. A click that comes later is lost to us. So we count the late ones, and wait longer if they grow.

Claywick's rate is honest now. It's still one rate for every page, and a model could weigh the page too. What should the model's rows hold?

## Step 3: Save what the model could see {#at-the-time}

At 08:06 Femi sees Mossbed's ad, and clicks 40 seconds later. That night, a job builds a row for that view and looks up how the ad was doing. The counts table keeps a copy every ten minutes, so the job takes the nearest one, 08:10. It says five views and one click.

But that one click is Femi's own. The row holds its own answer.

{{figure: femi-row@looked-up}}

> Think first: We want a training row for Femi's click at 08:06. Where do its facts come from?

For a young ad, a click in the count is often the very click we're asking about. So the model learns that a click in the count means yes. At 08:06 there was no such click to read.

That's **data leakage**: a training row that holds something known only after the click. The test looks wonderful, and the live model is worse than the test says.

The fix is to write down every sign as the ad is shown, and train on that. A sign, often called a feature, is one fact known before the click:

- the ad's steadied past rate, its category and its words
- the page's topic, the slot and the hour
- what the reader follows, if they agreed to share it

The ad server saves the values it used in a showing log, under the showing's id. The joiner reads them from there, and adds the answer when it comes. A sign that didn't arrive is saved as missing, never guessed.

{{figure: femi-row}}

Femi's row now says four earlier views and no click, because that's what we knew at 08:06.

The log gets bigger for every showing. And a new sign has no past. We save it for some weeks before a model trains on it, or rebuild it as of each showing's time, which is easy to get wrong.

Now the rows are honest: what was known, and what happened. Yet the past rate still says {{clay_seen_pct}} for Claywick on every page, a garden page included.

## Step 4: Let every sign move the odds {#weigh-signs}

People on garden pages click garden ads about twice as often as other ads. Ilse is on a garden page, and Claywick's past rate can't say so. Mossbed is worse off, with hardly any past at all.

> Think first: Mossbed's ad is ten minutes old. What can tell us how often Ilse would click it?

Ads like it can. Thousands of garden ads have run on garden pages, and seed boxes sell every spring. So learn how much each sign moves the chance.

> Know first: Odds are another way to write a chance. One click in a hundred views is odds of 1 to 99: one click for every 99 views without. However often we multiply odds, they still turn back into a chance below one.

Start from the odds of an ordinary ad, 1 to 99. Each sign multiplies them, a little up or down. At the end, turn the odds back into a chance: the clicks, divided by the clicks plus the views without. That's **logistic regression**: a model where each sign multiplies the odds, and the result is turned into a chance.

{{figure: moving-odds}}

Both ads get the garden pair, {{garden_x}} times. Claywick's own record then multiplies by {{clay_x}}. Over all pages it's clicked a little more than average, but some of those pages were garden pages, and the pair already counts that. Its chance is {{clay_model_pct}}, so a view is worth {{clay_value}}.

Mossbed has almost no record, but seed boxes do well in spring: {{seed_x}} times. Its chance is {{moss_model_pct}}, and a view is worth {{moss_model_value}}. Mossbed wins the slot.

Each sign's multiplier is stored as one number, its weight. Training looks for the weights that make the clicks we saw least surprising.

One sign alone can't say "a garden ad on a garden page". So we give that pair a sign of its own. Each ad's id is paired with the page's topic as well, such as "Claywick on a garden page". That sign stays near zero until the ad has rows from such pages. The slot is a sign too, because the top of a page gets clicks for its place alone. Go deeper comes back to that.

| Option | Verdict |
|---|---|
| A past rate for each ad on each kind of page | Breaks: most pairs have been seen a handful of times, and a new ad has none |
| A large neural network for every ad | Works at a cost: it finds pairs by itself, but at ten times the work it can't answer in time on one core, and needs ten times the machines |
| Logistic regression, with pairs we choose | Our pick |

It's cheap because scoring an ad is only a few dozen lookups and a sum. One core scores all {{candidates}} in {{scoring_ms}}, and we have {{rank_ms}}.

At the busiest hour that keeps {{scoring_cores}} at work. We run twice as many, so a surge or a lost site still fits.

The cost is that the model knows only the pairs somebody thought of. The next upgrade is a neural network for the best hundred ads, once this model has cut the list. Go deeper draws it.

Billions of different ids, words and pairs turn up in a month. Where does each one's weight live?

## Step 5: Give every value a place in one table {#one-table}

A month brings {{distinct_values}}. Keep a weight for each under its name, and that's {{named_gb}} on every server, and as much again while a new copy loads beside the old one. Every new ad makes it larger, though most values were seen once or twice and taught us nothing.

> Think first: A new ad id appears every second or so. Where is its weight?

Fix the size of the table first. A hash function turns any name into a number, and the same name always gives the same number. So hash "ad: Mossbed", take the number as a place in the table, and use the weight you find there. No list of names is kept.

That's **feature hashing**: finding a value's weight by hashing its name to a place in a table of fixed size.

{{figure: shared-places}}

Our table has about a billion places and takes {{table_gb}}. Each server keeps a copy in its own memory, with room for a second one during a swap. A new ad needs no setup, because its place is already there.

There are fewer places than values, about {{values_per_place}} for each. So most values share a weight with some other. That's all right, because nearly all of them were seen once or twice and barely move it.

What hurts is landing on a common value, since that one decides the weight. Say twenty million values are common. Then a new id lands on a common value {{meet_common_pct}} of the time, and gets its nudge by mistake.

So Mossbed's id most likely finds a weight near zero, which changes nothing. Its category, its words and the garden pair have places with years of clicks behind them. They carry the ad until its own weight has learned something.

| Option | Verdict |
|---|---|
| A weight under each name | Works at a cost: exact, but several times larger, and somebody has to decide which names to drop as it grows |
| Keep only values seen often | Works at a cost: small, but an ad has no weight until it passes the count |
| One table of fixed size, found by hash | Our pick |

Another cost is that we can't read which name a weight belongs to, so a strange chance is harder to explain. We pick the table's size by testing one twice as large.

The model has a home. To fill it, one training run reads {{rows_history}}, and 99 in 100 of them say the same thing: no click.

## Step 6: Keep one no in ten, then put them back {#keep-some}

A month of views takes {{run_hours}} to read, and the team wants several runs a day to try ideas. Nearly every one of those {{rows_history}} is one more view without a click, and teaches almost nothing new.

> Think first: We drop nine in ten of the no's. What does the model now say about Claywick?

Keep every click, and one no in {{keep_one_in}}, picked by a hash of the showing's id. That's **downsampling**: keeping only a random share of the common rows when training. A run now reads {{rows_history_kept}}, in {{run_hours_kept}}.

But we've changed what the model sees. Take 5,000 views of Claywick on garden pages, with 100 clicks and 4,900 no's. We keep the 100 clicks and 490 of the no's.

{{figure: five-thousand@kept}}

In that table, clicks are {{clay_raw_pct}} of the rows, so that's what the model says. The auction would price a view of Claywick at {{clay_raw_value}}, eight times what Tallybrook offers. Every ad that pays by the click is too high by nearly as much. Their order looks fine, and the bank never wins again.

We caused this, so we can undo it exactly. The odds came out {{keep_one_in}} times too high, so divide them by {{keep_one_in}} before the auction sees them. That's the same as counting each kept no ten times: 100 clicks in 5,000 views, or {{clay_model_pct}}.

{{figure: five-thousand}}

| Option | Verdict |
|---|---|
| Train on every row | Works at a cost: nothing to undo, for about nine times the reading in every run |
| As many no's as clicks | Works at a cost: it can be undone too, but it drops 98 in 99 of the no's, and small groups are left with too few to learn from |
| Every click, one no in {{keep_one_in}}, then undo it | Our pick |

The number to divide by is saved with the weights, under one version. So a new share can't be used with the old correction.

The price is care. Whoever reads the kept rows, every test included, must count each no as {{keep_one_in}}.

Runs are cheap now, and the team trains several models a day. Which one is best?

## Step 7: Judge a model on hours it hasn't seen {#later-hours}

A teammate mixes a week of rows, trains on most and tests on the rest. The score is excellent, and it means little. An ad's views from the same hour sit on both sides, so the test asks about ads the model has already met. Live, it always meets the next hour.

> Think first: How do we find out, before going live, whether one model's chances are better than another's?

Test the way the model will be used. Train on rows up to Sunday midnight, leave the weights as they are, and score all of Monday with them.

Then we need a score that notices a wrong number, not only a wrong order. That's **log loss**: how surprised a model is by what happened, given the chances it said. Look at the chance it gave to what really happened. One in two adds 1 to the score, one in four adds 2, one in eight adds 3.

A raw log loss is hard to read. So we divide it by the log loss of a guesser who always says one in {{views_per_click}}. Below 1 beats the guesser, and lower is better.

Try it on 5,000 later views of Claywick on garden pages, clicked 100 times.

{{figure: four-guessers}}

The past rate, which says {{clay_seen_pct}}, scores {{loss_past}}. Our model says {{clay_model_pct}} and scores {{loss_model}}.

Now take a model that says twice as much for every ad. It scores {{loss_double}}, worse than the guesser. Yet it puts ads in exactly the same order. A test of order alone, such as AUC (area under the curve), would call the two equal, and the auction would spend by the wrong one.

The gaps are small, because even a perfect model can't know which reader will click. How small a gap can we trust? One day holds {{clicks_per_day}}, but one ad's views rise and fall together, so each view isn't separate evidence.

So we make many pretend Mondays. Each is a fresh draw of whole advertisers from the real one, some twice and some not at all, and each gives its own gap. How far those gaps spread is how far luck can move ours. A gain smaller than that isn't a gain. A new design goes on only if it beats the live model on the same rows.

This test has a blind side. It covers only ads that were shown, and the live model chose those. Step 10 comes back to it.

Reading Monday hour by hour shows something else. The older the weights get, the worse they do. By 11:00 there are thousands of ads they've never met.

## Step 8: Learn each hour, after checking it {#every-hour}

At 11:00 another reader opens Ilse's article. Mossbed's ad has now been seen thousands of times, and people click it less than its signs promised. Its chance began at {{moss_model_pct}}, and it's still too high.

Fresh counts moved its past rate, but that's one sign among dozens, and the chance came down only a little. Mossbed's own weight could say that this ad is different. But the weights were last trained at midnight, before it existed.

> Think first: Thousands of ads start every hour. When do the weights first hear about them?

| Option | Verdict |
|---|---|
| Rebuild once a night | Works at a cost: simple, but ads that start in the morning are priced by their signs alone all day |
| Learn from each click as it comes | Works at a cost: the freshest weights, but a click comes in seconds and a no only after {{click_window_min}}, so young and growing ads look too good |
| Learn each settled hour, once it passes its checks | Our pick |

Don't start again, carry on. Every hour the trainer takes the live weights, moves them a little with the newest settled rows, and sends the changes to the servers. That's **incremental training**: moving the live weights with the newest rows, instead of starting again.

{{figure: tuesday-morning@hourly}}

The rows of Mossbed's first two hours settle by half past ten, and are live before 11:00. They hold 4,000 views and 100 clicks. So its own weight has moved, and its chance is now close to 2.5 in 100.

But a model that learns every hour also learns every fault. At 14:00, a broken report loses a third of the hour's clicks. Its rows say that every ad is a third less clickable. Learned as they are, they'd pull every chance down. Ads paid by the click would lose slots to Tallybrook, and one that still beat it would pay more for each click.

So each hour is checked before it teaches. We compare its click rate and its missing signs with the same hour in past weeks. We do it in total, and for each large country and app version, since a total can hide one that broke. Rows whose click rate is more than a tenth away are held, and the weights don't learn them. This time that's the whole hour.

{{figure: tuesday-morning}}

An hour holds about {{clicks_per_hour}}, so a gap that size can't be luck. It could still be a holiday. So a person on the ads team looks, and lets the hour in or gets the lost clicks back first.

The counts don't wait, so they aren't protected as well. Past rates read low, most of all for young ads, until the hour is held at about half past three. Then it's taken back out of the counts.

If a bad hour does slip through, we go back to an earlier version of the weights, since the last few are kept. And once a week a full rebuild starts from nothing, and clears out ads that have stopped.

Step 7's test has to learn hourly too. Both models start from the same night, and each later hour is scored first and learned after.

Mossbed is right at 11:00. At 08:10 it wasn't, because nobody had seen it enough. How far off are ads that young?

## Step 9: Check the chance for each group of ads {#by-group}

Add up all the chances we gave in a day, and we expect {{clicks_per_day}}. That's how many came, so all looks well. Now take only young ads, the ones whose first thousand views the weights haven't learned yet. We expected {{young_said_clicks}} and got {{young_seen_clicks}}.

> Think first: Over all ads, clicks expected and clicks seen agree. Is every ad's price right?

No. Young ads run a quarter too high, and they're a hundredth of all clicks. The rest are a hair too low, and the total hides both.

{{figure: said-and-seen}}

There's a reason young ads come out high. Their chances are rough guesses, some too high and some too low. The auction picks the ones guessed too high.

So we compare clicks expected with clicks seen, group by group, and correct each group. That's **calibration**: making a chance match how often the click really comes. Each view is in exactly one group, such as young ads, in one country, in the top slot. So no gap is corrected twice.

After the model we keep a small table with one correction for each group, worked out again every hour, leaving out any hour that step 8 holds. Here it divides a young ad's chance by {{young_ratio}}.

Go back to Ilse's page. The model says {{moss_model_pct}} for Mossbed, and corrected it's {{moss_fixed_pct}}. A view is still worth more than Tallybrook's offer, so Mossbed still wins. The price is what changes.

The winner pays just enough to match the next ad, {{bank_cents}} a view. At the model's chance that's {{moss_price_model}} a click, and at the real one it's {{moss_price}}. At the lower price, a view earned us {{moss_earned_model}} on average, and the bank was offering more. Too high a chance gave the slot away cheaply.

When is a correction safe? With at least {{slice_clicks_needed}} it's within a tenth, 95 times in 100, if the clicks come independently. When one ad brings most of them they don't, and we ask for more. Young ads in a small country may need a day or more for that. Until then they borrow the correction of all young ads.

The same check tells us when the live model goes wrong. We read each group's ratio before the correction, or a failing model could hide behind it. A ratio that moves away from its usual value is a sign of **drift**: the world moving away from the rows the weights learned from.

If a group is a tenth away from its usual ratio for two hours running, the ads team is called. That's two and a half to three and a half hours after the trouble began, since rows take {{click_window_min}} to settle.

At {{slice_clicks_needed}}, a healthy group is that far out one hour in twenty, by luck, and we read hundreds of them. So the alarm asks for four times as many clicks, which halves the noise. Smaller groups are read over a day.

If a new version caused it, they go back to the last good one. If the world moved, as on the first warm weekend of spring, hourly learning usually catches up. If it doesn't, they rebuild on recent weeks.

A correction moves everyone in its group alike. It can't fix one ad that's wrong inside a group that's right. An ad rated too high wins, gets seen, and is put right. What happens to an ad rated too low?

## Step 10: Let chance pick the winner now and then {#drawn-ads}

Trowelby sells hand tools, and bids the same as Claywick. Its ad has run for a year, but only in the evening, so it wasn't there for Ilse. It's filed under home repair, so the garden pair does nothing for it. The model says 1 in 100 on garden pages. Gardeners need tools, and the truth is 2.4.

At {{trowel_said_value}} a view, Trowelby never wins on those pages. So it's never seen there, no row is made, and nothing ever says the model is wrong.

{{figure: too-low@stuck}}

> Think first: The model rates Trowelby too low. Which row will ever tell it so?

None will. That's **selection bias**: data that holds only what our own choices let in. More data doesn't help, because it holds more views of the ads that win.

| Option | Verdict |
|---|---|
| Count an ad that lost as a no | Breaks: nobody saw it, so the model is taught that its own guess was right |
| Give every new ad a fixed number of free views | Works at a cost: it helps ads on their first day, but not an old ad on a page where it's rated too low |
| Draw the winner from the top {{explore_top}}, in a few auctions | Our pick |

In {{explore_pct}} of auctions, picked by a hash of the request's id, the slot goes to one of the top {{explore_top}} ads. Each is as likely as the next. The row saves that it was drawn, and how likely the draw was to pick it.

{{figure: too-low}}

On garden pages, Trowelby is in that top {{explore_top}} in {{trowel_auctions}}. The draw shows it in a few of those, and people really see it {{trowel_views}}. After a week the model expected {{trowel_said_clicks_week}}, and {{trowel_clicks_week}} came. That's far more than luck.

The ad's own weight hardly moves, because a year on other pages has settled it. What rises is step 4's pair, "Trowelby on a garden page", which had a place in the table and no rows. At its real chance, a view is worth {{trowel_real_value}}, and Trowelby starts to win there.

Drawn rows have a second job. Step 7's test covers only ads the live model chose, which favours models like it. The drawn rows in those later hours are a fairer test. The live model still picked the five, but no model chose among them. They also show whether step 9's corrections hold for ads that usually lose.

The draw must be blind. If people pick which ads deserve a turn, we learn only about those.

It costs at most {{explore_pct}} of revenue, and less, since every drawn ad was near the top. A drawn ad never pays more than its bid. An ad below the top {{explore_top}} still gets no turn, and our reports say so.

New models can now be tested on ads the live one wouldn't show. Suppose one passes every test. Do we give it all the slots?

## Step 11: Give a new model a few people first {#few-people}

A new model has lower log loss on later hours, and on the drawn rows too. Those bring {{drawn_clicks}}, enough in a week to compare two models, though not every small group. In each large group, clicks expected and seen agree.

But it's timid. It pulls high chances a little toward the average, and low ones up to match, so each group's total still looks right. Mossbed is one of the high ones, and it gets {{moss_low_pct}} for {{moss_fixed_pct}}. It still wins, and each click now costs {{moss_low_price}} instead of {{moss_price}}. Revenue rises, and nobody clicks more.

> Think first: The new model passes every test on old rows. What could still be wrong once people pay by it?

First, let it score live auctions for a day without using its answers. That shows whether it's fast enough, and whether the signs it reads live match the saved ones.

Then try it on people. Draw two groups of {{arm_people}} once, by a hash of the reader's id. One gets the new model for two weeks, and the other keeps the live one. Each group spends its own share of every advertiser's budget, so neither can use up the other's.

{{figure: dearer-clicks@revenue}}

Revenue for each person is up. If that's all we read, we launch. Now look behind it.

{{figure: dearer-clicks}}

Clicks are flat, and each one costs more. Winners mostly have high chances, so they're now rated too close to the ad behind them, and pay too much. Step 9's corrections can't mend that, because they move a whole group alike. Advertisers would lower their bids in time, or leave.

We find it by splitting each group once more, by how high the chance was. Where the new model said its highest chances, more clicks came than it expected.

So revenue decides, but **guardrail metrics** can stop a launch: measures that can stop it, whatever the main one says. Ours are:

- clicks expected against clicks seen, in each group of ads, high chances and low ones apart
- sales for each dollar spent, from advertisers who report them; they come days late, so only a large drop shows in time
- ads that readers hide
- how often the chances come too late

This model goes back, and the split by high and low chances joins the tests on old rows.

Are the groups large enough? What one person earns us varies a lot, with a spread of about {{spread_x}} the average. With {{arm_people}} in each group we can see a change of about {{arm_change_pct}}, four times in five. Anything smaller stays unproven, and we say so.

The cost is two weeks for each new design. Advertisers take longer than that to change their bids, so a small group stays on the old model for some months. Hourly weights skip all this, because step 8's checks are enough for them.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ilse opens the article.

{{figure: flow-page}}

Then Ilse's click becomes part of the next weights.

{{figure: flow-learn}}

And now and then, somebody has a better idea for the model itself.

{{figure: flow-design}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the ways the number goes wrong. The model itself is the easy part. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the auction does with the chance, how advertisers pay, the time allowed |
| 10 | Steps 1 to 3: the past rate, what one row is, what it may hold |
| 9 | Steps 4 and 5: a model that weighs signs, and where its weights live |
| 9 | Steps 6 to 8: dropping rows and undoing it, a fair test, learning each hour |
| 11 | Steps 9 to 11: groups, ads that never win, a careful launch |

Say early that the auction spends by this number, so order alone isn't enough. Expect a push on neural networks, on clicks that belong to the slot, on a late answer, or on sales. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with two counters for each ad. Each step found one more way the number was wrong.

1. Offers for a click and for a view: multiply the bid by the chance, and steady a young ad's rate.
2. Ads nobody saw: a row is a seen ad, settled after half an hour.
3. Rows that knew the answer: save every sign as the ad is shown.
4. One rate for every page: let each sign move the odds.
5. Too many names: one table of fixed size, found by hash.
6. Too many rows: keep one no in ten, and divide the odds back.
7. A test on hours already met: score later hours, with log loss.
8. Weights that never heard of a new ad: learn each settled hour, once it's checked.
9. A total that hides a group: compare expected and seen by group, and correct.
10. Ads that never win: draw a few winners by chance.
11. Revenue that rises for a bad reason: a few people first, with guardrails.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is late or an hour was wrong {#late-part}

Scoring takes {{scoring_ms}} of our {{rank_ms}}. The rest goes to reading fresh counts, the trip to the predictor and back, and some slack. If the counts for an ad don't come in time, they're marked missing, and the model has met missing signs in training.

{{figure: fallback}}

If the predictor itself misses its time, the auction doesn't wait. It uses each ad's steadied past rate, from counts the ad server fetched at the start. By past rates alone, Claywick and Mossbed are each worth about a cent a view. So Ilse sees Tallybrook's ad, and the page is never slower.

What if bad weights are already live? Point every server back to the last good version, then learn the hours since again, without the bad one. The auctions already priced wrongly can't be run again, but an advertiser can be refunded.

### Clicks that belong to the slot {#top-slot}

The first slot on a page gets more clicks than the last, whatever sits in it. That's **position bias**: clicks an ad gets for its place on the page, not for itself.

{{figure: slots}}

If the model doesn't know the slot, it credits the ad. Ads that won the top slot look better, so they win it again. So the slot is a sign, and takes its own share of the credit.

When we price ads for one slot, every ad is scored for that same slot, so the comparison is fair. When a page has several slots, score every ad as if for the first, then scale down for the others.

The past rate needs the same care: count an ad's clicks against what its slots usually get.

### A larger model for the last hundred {#bigger-model}

A neural network finds pairs nobody thought of. It turns each id into a short list of numbers, so ads that behave alike end up close together, and it can learn "tools suit gardeners" by itself.

{{figure: two-passes}}

It's about ten times the work for each ad. So the simple model scores everything and keeps the best hundred, and the network scores only those. A tenth of the ads at ten times the work takes as long again. On one core that would use up all {{rank_ms}}, with nothing left for the counts and the trip. So the hundred are split over four cores, and the page waits a quarter as long. The machines still do twice the work.

It must beat the simple model on later hours, and its chances need their own corrections by group. The simple model must not drop ads the network would have liked. So now and then, away from live pages, the network scores a whole list, and we count how often its winner was cut.

### Why winners look better than they are {#lucky-guesses}

Take five ads that people click equally often. The model's guesses land around the truth, some above and some below.

{{figure: five-guesses}}

The auction picks the highest guess, so the winner's chance is too high, though the five are right on average. The rougher the guesses, the larger the gap. That's why young ads suffer most.

The corrections of step 9 are worked out on winners. But each correction changes who wins next hour, so the next one is worked out on different ads, and the numbers can swing. Two habits calm that. Each new correction moves only part of the way from the last one, and drawn rows, which nobody picked, check that it holds.

### Clicks nobody meant {#false-clicks}

Some clicks come from bots, some from slips of the thumb, and some from a rival spending an advertiser's budget. The service that marks them may decide hours later, after we've written the row.

A late mark still counts. The row turns into a no, the ad's counts are put right, and the advertiser gets the money back. The live weights learned a little from it, and the weekly rebuild clears that.

A flood on one ad shows up as a click rate far from its own past. Its rows are held, as a bad hour is, until someone looks.

Some ads trick people into clicking for real, and the model likes those. Ads hidden and sales after the click tell the truth, which is why they're guardrails.

### When advertisers pay for a sale {#sale-price}

Some advertisers would rather pay only when someone buys. Then a view is worth the price of a sale, times the chance of a click, times the chance that a click becomes a sale.

{{figure: two-chances}}

The click model stays as it is. A second model learns the chance of a sale, from clicks alone. The two are multiplied, so an error in either is an error in money.

Sales come days late, so yesterday's click without a sale isn't a no yet. The second model learns only from settled clicks, days behind. And only some advertisers report sales, so don't price by it where nobody reports.

### How large the table should be {#table-room}

Train the same model with a table half the size and one twice the size, and score all three on later hours. If half is clearly worse, more room helps. If twice changes nothing, the table isn't the limit, and better pairs are the next idea.

During training, a small pull toward zero keeps a weight at nothing until enough clicks argue for it. So a value seen once usually leaves no mark on the place it shares.

Common values learn in small steps, and rare ones in large steps. That's how Mossbed's own weight could move within two hours, while the garden pair stayed put.

### A reader who shares nothing {#no-consent}

Some readers don't agree to share what they follow. Their interests are saved as missing, never guessed. The page, the ad and the hour still speak, and on a garden article they say most of what matters.

We also compare expected and seen clicks for these readers alone. If the ratio is off, the model is leaning on a sign they don't have.

When someone withdraws, the next request carries nothing about them, and their saved history is deleted on schedule. Health and money trouble are never signs, whoever agreed to what.
