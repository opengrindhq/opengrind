## The question {#question}

A company runs thousands of prediction models: some rank search results, some score orders, some judge photos. Teams often learn weeks too late that one of them has gone wrong. Build a system that watches every model, and tells the right team when theirs starts to misbehave.

{{figure: question}}

We'll follow one model at a large online shop. Ines looks after Returns, which gives each order a chance of being sent back. Orders it calls safe get free returns.

On a Thursday at 11:00, another team's release breaks one of its inputs. That input is how often an item came back before, and for 3 orders in 10 it now arrives as zero. Nothing crashes. Risky orders are called safe, and Ines hears five weeks later, from the postage bill.

We'll replay that Thursday through every design, and ask when it would have told her.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many models are there, and how busy are they? | About {{models}}, making {{fleet_preds}} between them. The busiest, Search, makes {{busiest_preds}}. Returns scores {{returns_day}} a day. Many are quiet, with a few a minute. |
| When does a model learn whether it was right? | It depends. Search sees a click within minutes. Returns waits up to {{outcome_days}}. Some, such as Photos, are never told. |
| How soon must a problem be found? | A sudden change in what a busy model answers, within a few hours. A fall in accuracy, as soon as the outcomes allow. |
| Who owns a model, and where is that written? | A registry lists every live version: its team, who is on call, how important it is, its training data, and the table each input comes from. |
| Can an outcome be matched to its prediction? | Yes. Each prediction has a request id, and the outcome comes back with it. It may be sent twice, or corrected later. |
| May we add code to the servers that run the models? | A small library, as long as a prediction never waits for it. |
| What may it cost? | About a dollar a model a month, on every model, all the time. |
| Should it roll a bad model back? | No. It tells the team, and the team decides. They'll read every alert if there are few enough. |

Two words first. A **request id** is a code made for each prediction, and it also holds the time it was made. The **model registry** is the list of every live version of every model. A *version* is one trained copy of a model, and each new one is watched as its own.

So we watch every live version, with no work from its team. We compare what goes in and what comes out with what the model saw in training. We judge models whose outcomes come in minutes, in weeks or never. And we tell the right team once, with the evidence.

How well? A break like Thursday's reaches a person the same afternoon. A healthy model gives its team a false alarm about once a year. And we find out that the monitor missed something before a team does.

We leave out storing every request for audits, retraining or rolling back a model, and explaining single predictions.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{outcome_days}} until Returns knows.** Accuracy is the real measure, but it comes far too late to be the only alarm.

**{{rows_needed}} for one check.** Fewer, and chance alone moves the result. This says how much to keep, and how long a quiet model waits.

**{{full_cost_model}} a model a month.** That's the storage alone if we kept every prediction, against the one dollar we have.

**{{false_hour}}.** That's a healthy fleet, if any one check may raise an alarm. It decides which check gets to.

Beside the Thursday, we'll replay two more days. One is a Saturday evening that only looks odd. The other is a June when people really changed.

{{figure: replay-days}}

{{all-numbers}}

## Step 1: Check each prediction against what happened {#outcomes}

Ines wants to know whether Returns is still right. Its errors and response times can't tell her. On Thursday both look perfect, since zero is a valid input and the model answers it quickly.

> Think first: How do we find out whether the Returns model is still right?

The simplest way is to wait and see which orders come back. For every prediction, save a **row**: the request id, the time, the version, the inputs and the answer.

A small library in the model servers does this. It puts the row in a *buffer*, a little space in memory, and sends it to storage after the answer has gone. So no prediction ever waits for us.

When an order comes back, the order system sends the outcome with the same request id. If {{outcome_days}} pass without a return, it sends that too. This is the **ground truth**: what really happened, which says whether a prediction was right.

{{figure: waiting}}

A daily job joins the two by request id. It counts what Ines cares about: of the orders called safe, how many came back?

Take 1,000 ordinary orders. The model calls 800 of them safe, and 40 of those come back. After Thursday's release it calls 860 safe, and 76 come back. The 60 extra are risky orders that slipped across, and 36 of them return.

One of them is ours to follow: a green dress, bought at 11:20 that Thursday and sent back on day 19. The count is plain, but the last of those orders is settled only after {{outcome_days}}.

So this is right, and a month late. For a model like Photos, no outcome ever comes. Yet the dress's row held a zero at 11:20 on Thursday. Could we have seen that without waiting for the dress?

## Step 2: Compare the inputs with the training data {#training}

At noon on Thursday, no order has come back yet. But 3 orders in 10 carry a zero, and the model learned from data where few did.

> Think first: No order has come back yet. What could already look wrong at noon on Thursday?

Compare what arrives now with what the model learned from. Checking that each input is present and in range isn't enough. A zero is both, and only its share is wrong.

So cut the range of each input into *bins*, ranges of values, once, when the version ships. Keep the share of training rows that falls in each. Then count every hour's rows into the same bins. Such a count is a *histogram*.

{{figure: shares@learned}}

For the broken input, training has 10, 30, 30, 20 and 10 rows in 100, lowest bin first. Between 11:00 and noon on Thursday we count 37, 21, 21, 14 and 7. The lowest bin holds nearly four times its share, and no outcome was needed to see it.

{{figure: shares}}

This is **data drift**: the inputs a model gets now differ from the ones it learned from. We count the model's answers the same way, since the answer is the one thing every model has.

Something has to do the counting. The library now sends its rows to a *log*, a queue on disk that keeps them for three days, such as Kafka.

Workers called counters read the log. They put each row in the store, and add it to its hour's histograms. Every later check reads those small histograms, never the rows.

The cost is that a moved input says the data changed, not that the model is wrong. And somebody has to look. Returns has {{histograms}}, one for each input and one for its answer. Nobody looks at those every hour.

## Step 3: Turn the difference into one number {#distance}

Returns alone has {{histograms}} an hour, so a machine must say which have moved. For that it needs one number: how far is this histogram from training?

> Think first: Two histograms, five bins each. How would you give the difference a size?

Adding up the changes gives zero every time, since what one bin gains another loses.

So give each bin a value that can't cancel. Take the change in its share, and multiply it by the logarithm of the new share over the old. If a bin grows, both are positive. If it shrinks, both are negative, and the product is positive again.

Add the bins up, and you have the **population stability index**, or PSI: one number for how far a histogram has moved from another.

{{figure: bin-parts@added}}

On Thursday the lowest bin went from 10 to 37 in 100. That bin gives most of the input's PSI of {{input_psi}}. The model's answers move less: their lowest bin goes from 40 to 58, and the PSI is {{answer_psi}}.

{{figure: bin-parts}}

We say a histogram has *moved* when its PSI is over {{score_limit}}. That's a common starting point, and Go deeper says how to tune it. We draw five wide bins here. The real check uses {{bins}}, which can only show more of the same change.

| Option | Verdict |
|---|---|
| Compare the averages | Works at a cost: cheap, but it misses rows that move to both ends at once |
| A significance test, which asks if chance could explain the change | Breaks: with {{rows_hour}} in an hour, a bin that moves by {{test_points}} in 100 already counts as certain, so ordinary days fail too |
| PSI, the size of the change over the bins | Our pick |

So PSI says how big a change is, and never how sure we are of it. The cost is that one number hides which way things moved, so an alert has to carry both histograms.

Returns has plenty of orders an hour. The Quotes model, which prices bulk orders, has three predictions a minute.

## Step 4: Wait for enough rows, not for an hour {#enough-rows}

Quotes gets {{quiet_rows_hour}} an hour. Spread them over {{bins}}, and chance alone gives a PSI of about {{quiet_psi}}. That's over our limit, with nothing wrong.

> Think first: Quotes makes three predictions a minute. Can we judge it every hour?

{{figure: quiet-window@one-hour}}

This is **sampling noise**: the differences chance alone makes when a sample is small. Its size is easy to estimate. By chance, PSI comes to about the number of bins, less one, divided by the rows.

We want chance well out of the way, at a tenth of the limit. That takes {{rows_needed}}. So we set the window by rows, not by the clock. A *window* is the stretch of time a check looks back over.

{{figure: quiet-window}}

A busy model fills its window within the hour. A quiet one is judged on its last {{rows_needed}}, however long they took. The check still runs every hour for every model, and only how far back it looks differs.

Could a quiet model get a higher limit instead? Thursday's answers score {{answer_psi}}, hardly more than chance gives Quotes in an hour. A limit safely above chance would sit above the break we want to catch. Fewer bins would need fewer rows, but a move inside one wide bin doesn't show at all.

The cost is time. Quotes needs {{quiet_window_h}} to fill a window. Put the same Thursday through it.

After about five hours, half the window is new, and the input is over the limit at {{quiet_half_psi}}. The answers move less, and cross only after about {{quiet_late_h}}, near 20:30. So each model's page says how long its window is.

We now know how few rows a check needs. But we're still keeping all of them, and we watch {{models}}.

## Step 5: Keep about the same few rows from every model {#capped-rows}

A row has to stay until its outcome is in. Keeping every one of them costs {{full_cost_model}} a model a month, in storage alone. We were given about a dollar.

> Think first: Search makes tens of thousands of predictions a second, Quotes three a minute. What do we keep from each?

{{figure: kept-rows@traffic}}

A check needs a number of rows, not a share of the traffic. So keep about {{cap_rows}} from each model, however busy it is. Quotes keeps everything. Search keeps one in {{busiest_one_in}}.

Which ones? Take a *hash* of the request id: a number that looks random, but is always the same for the same id. Keep the row when its hash falls under the model's share. This is **hash-based sampling**, and every server picks alike.

{{figure: kept-rows}}

The share is set each hour, from how many requests the servers answered in the hour before. We write it down for each version and hour. A sudden spike goes over the cap until the next hour.

This pays off weeks later. Returns keeps {{returns_keep_pct}} of its orders, and the green dress's row is one of them. On day 19 its outcome arrives.

The request id gives the hour, the hour gives the share, and the hash says the row was kept. For most outcomes it says no, and they're dropped without a search.

| Option | Verdict |
|---|---|
| Keep every row | Breaks: many times the budget, and the bill grows whenever a model gets busier |
| Keep the same share of every model | Breaks: a share small enough for Search leaves Quotes almost nothing |
| Count in the servers, and keep no rows | Works at a cost: cheapest, but nothing is left to join a late outcome to, or to show Ines |
| The same cap for every model, chosen by request id | Our pick |

Is it enough? The cap gives {{rows_hour}} in an hour, far more than the {{rows_needed}} a check needs. The spare is for parts of the traffic. A country with {{group_pct}} of a model's orders still fills a check every hour.

The cost: something that happens to a tiny part of the traffic may leave no rows. A team can raise its own cap, and pay for it. The library's buffer is small too, so if the log is down, rows are dropped and counted.

Kept rows now cost {{kept_cost_model}} a model a month, and every model is scored each hour. Then on Saturday evening, Returns goes over its limit.

## Step 6: Judge each hour by the same hour in past weeks {#usual}

On Saturday evenings people buy party clothes, and more of those come back. Against training, the model's answers score {{saturday_psi}}. That's over the limit, and nothing is wrong.

> Think first: Returns goes over its limit every Saturday evening. What should Saturday be compared with?

{{figure: saturday@training}}

Raising the limit won't do. The last four Saturdays score {{past_saturday_psi}} against training, and Thursday's break only {{answer_psi}}. A limit with any room above Saturdays lets Thursday pass too.

This is **seasonality**: changes that come back with the hour, the weekday or the season. So ask two questions, each with its own comparison.

**Did something just change?** Compare the hour with the same hour of the week over the last four weeks, added together. This Saturday then scores {{saturday_usual_psi}}. Thursday still scores {{answer_psi}}, since at 11:00 on past Thursdays the shares are the same as training's.

A quiet model's window is compared with the same stretch of hours in those weeks.

{{figure: saturday}}

**Has the model left what it learned?** Compare each whole week with training, where evenings and weekends even out. This catches a slow creep. A change of a little each week is never far from the last four, so the first comparison would creep along with it.

There's a trap in adding hours up. The cap keeps as many rows at 04:00 as on Saturday evening, but training has them in proportion to the traffic. So before we add hours together, we divide each hour's counts by the share that was kept.

A fault must never become usual, so hours that already look wrong are left out of it. A new version has no past weeks. It's compared with the answers the version before it gave in the same hours. When a change is meant, such as a version built to answer differently, the team marks it, and usual starts again.

The cost: a public holiday is unlike the last four weeks, and trips the check. So known holidays are marked in a calendar, and this comparison sits them out. A break on such a day is found the day after.

Each check is now a fair one. But there are millions of them every hour.

## Step 7: Let one check a model raise the alarm {#few-alarms}

Each model has a set of histograms for all its traffic, and one for each of its five largest parts, such as countries. That's {{checks_hour}}. Suppose each is over its limit in {{trip_pct}} of quiet hours. Then a healthy fleet raises {{false_hour}}.

> Think first: The fleet is healthy, and we run millions of checks an hour. How many alarms go off, and which would you allow?

{{figure: alarm-count@any}}

This is **multiple testing**: with enough checks, some are wrong by chance alone. So give the fleet fewer chances to be wrong, in two ways.

First, only one check of each model may alert: its answers, over all its traffic. If a moved input matters to the model, the answers usually move with it. Second, that check must stay over its limit for {{hold_hours}} in a row.

{{figure: alarm-count}}

| Option | Verdict |
|---|---|
| Any check may alert | Breaks: {{false_hour}} |
| Any check, once it has held for {{hold_hours}} | Breaks: still {{all_held_hour}}, since one odd hour is often followed by another |
| Raise every limit until the fleet is quiet | Works at a cost: quiet, but a real move has to be far larger to be seen |
| Only the answers, once they have held | Our pick |

How often is a healthy model wrong now? {{trip_pct}} is about nine odd hours a year. Say three odd hours in ten are followed by another. An alarm is an odd run that reaches its third hour, and that comes once in {{quiet_months}}.

Both figures are guesses until we replay past months through the rule. But the second hardly matters. The more often an odd hour is followed by another, the fewer separate runs there are. Whatever it is, a model gives at most {{most_false_year}}.

The other checks still run, and become the evidence. An alert lists the inputs that moved most.

If an input or a part of the traffic stays moved for a whole day while the answers don't, that opens a *ticket*, a note to read in working hours. An alert that rings a phone is a *page*.

A week that has left training opens a ticket too. A model has one open ticket at most, and new findings are added to it.

On Thursday, the answers are over the limit at noon, at 13:00 and at 14:00. That makes three in a row.

The cost is what this one check can't see. If the release had broken 25 orders in 100 instead of 30, the answers would score {{smaller_psi}}, just under the limit. The input would be far over, and its ticket would come a day later.

Returns alerts just after 14:00. So do forty other models that read the same item table.

## Step 8: Send one alert for one cause {#one-cause}

At 14:00 on Thursday, forty-one models are over their limits in the same run. Dozens of people start looking for a fault in their own model. The fault is one release, by the Catalogue team, in the item table.

> Think first: Forty-one models alert in the same hour. Whose phone should ring?

{{figure: shared-table@apart}}

Let a *router* decide who hears. It waits until the hour's run is done. For each finding, it looks up two things in the registry: the model's team, and the table each of the most-moved inputs comes from.

When several models moved in the same hours and share a table, it puts them together. This is **alert grouping**: putting findings with one likely cause into one alert.

The table's team is paged once, with the list of models. Each model's team also hears once, however many of its models are in the group. That's a page if one of them is important, and a ticket if not. It says who is already on it.

{{figure: shared-table}}

So at about 14:15 Kofi, on call for the item table, gets one page. Ines gets one too: Returns has moved, this input moved most, and Kofi is on it. She turns free returns off until it's fixed. In truth, she heard five weeks later.

Why tell her at all, if Kofi can fix it? Moving together isn't proof of one cause. If the grouping is wrong, somebody who knows the model must have heard.

And until the fix, only Ines can decide what Returns should do. A finding that shares no table goes to its own team alone.

The cost is a few minutes' wait for the run to finish, so that the group is whole.

Thursday is now caught in an afternoon. In June, people change how they send things back, and neither the inputs nor the answers move.

## Step 9: Compare late outcomes at the same age {#same-age}

In June a courier starts free pickup, and people send back things they would have kept. The orders look the same, so the inputs and the answers don't move. Only the outcomes know, and after seven days half of them are still to come.

> Think first: A week of June's outcomes are in, about half of what will come. How do you tell if the model got worse?

Of 800 orders called safe, 40 usually come back in the end. June's first group has 32 back after seven days. Against 40, that looks like good news.

{{figure: back-so-far@final-count}}

But 40 is a finished count, and 32 isn't. So put orders into groups by the day they were predicted, and count each group again at set ages: seven days, fourteen, thirty. Such a group is a **cohort**. Then compare a cohort only with earlier ones at the same age.

{{figure: back-so-far}}

Usually 20 of the 40 are back after seven days. Against 20, June's 32 is far worse. Early outcomes never give the final count, but they're unfinished in the same way on both sides.

The weekday matters too, since party clothes come back more. So a Saturday is compared with the last four Saturdays, and each hour's counts are first divided by the share kept.

This is the second check that may alert, so it needs a rule. The team is alerted when three days in a row are each a quarter worse than the worst of their last four same weekdays.

A day's cohort holds many thousands of kept orders, so chance won't do that. A quiet model adds days together until it has enough. We tune the rule by replaying past months.

Ages fit the model: an hour after a click for Search, days for Returns. A count takes the latest outcome for each request id, so a repeat adds nothing and a correction replaces the old one.

Ines hears about ten days after pickup began, not after a month. The cost is that numbers stay provisional until the last age. If people only send things back sooner, day seven looks worse and day thirty doesn't. And a model that gets worse by less than a quarter shows it only on its page.

Returns is told the truth late. Photos is never told at all.

## Step 10: Have people check a few where no outcome comes {#no-outcomes}

Photos says whether a product photo is good enough to show. Nobody ever reports back. Its answers can keep their usual shape while more and more of them are wrong.

> Think first: Nobody ever tells us if Photos was right. What can we still learn about it?

Two things still tell us something. The first is a **proxy metric**, a number we can see that moves when the one we care about does. For Photos, it's how often a seller replaces a photo the model passed.

The second is people. Each day we take {{review_day}} at random from those we kept, giving busy hours their fair weight. Someone says what the right answer was, without seeing the model's.

{{figure: checked-photos}}

What can so few show? A month gives {{review_month}}. If the model is right {{right_pct}} of the time, chance moves that figure by up to {{review_err}} either way, 19 months in 20. So a fall of ten points shows, and a fall of two doesn't.

| Option | Verdict |
|---|---|
| Watch the inputs and the answers only | Works at a cost: free, and it catches broken data, but not answers that go wrong in their usual proportions |
| Have a second model judge the first | Works at a cost: cheap for each row, but the two may share a mistake, so people must check the judge first |
| A proxy for every such model, and a daily sample for those that pay | Our pick |

A month of people's answers costs {{review_cost}} for one model, far more than the rest of the monitor. So it's offered to important models whose team pays. A proxy also moves for reasons of its own, so alone it opens a ticket and never pages.

Kofi, a labeller and Ines now all open the monitor. It holds rows from every team's customers.

## Step 11: Show each team only its own rows {#own-rows}

The monitor holds rows from every model in one place: orders, addresses, incomes. Kofi was paged about Returns. He must not be able to read what its customers bought, and we must be able to show that he can't.

> Think first: Kofi is paged about a model that isn't his. What may he see?

{{figure: three-readers@open}}

Split what is shared from what is private. Shares and names cross between teams: which input moved, how far, and in which models. Rows never do. This is **least privilege**: each person and program may open only what its job needs.

- Rows are locked for each model, with that model's own key. The store asks the registry who the owner is each time someone opens one.
- An alert to another team is built from histograms alone. A bin with fewer than twenty rows is hidden, since a handful of people could be recognised.
- A labeller sees only the fields the owner picked, for the rows picked that day.
- Inputs marked as sensitive are never stored as rows. They are counted into histograms and then dropped. The log holds them for three days, locked the same way.

{{figure: three-readers}}

So Kofi's page says that an input from his table went from 10 to 37 in 100 in its lowest bin. That's enough to find his release. The link to the green dress's row refuses him, and opens for Ines.

Would it do to take the names out and share the rest? No. An address, a time and a green dress are enough to know who bought it.

Would a monitor for each team be safer? Yes, but then no router could see that forty-one models share a cause.

To show that the locks hold, a test user from each team asks for another team's row every day. Any answer but "no" pages us. The cost is that Kofi may have to ask Ines for an example. And the monitor's own jobs can read rows, so few people may change them, and every read is recorded.

A month goes by, and the monitor says nothing. Is the fleet healthy, or is the monitor broken?

## Step 12: Break something on purpose, every day {#planted-shift}

A settings change turns the library off for one version of Returns. No rows arrive, so no check fails. To Ines it looks exactly like a healthy month.

> Think first: The monitor has said nothing for a month. How do you know it would have?

Checking that our machines are running doesn't help. They all are, with nothing to count. So make silence mean something, with **fault injection**: breaking something on purpose, to see that it's noticed.

We run {{test_models}} that nobody uses. Made-up rows pass through the same library, log, counters, checks and router as real ones. Once a day each gets a planted shift, at an hour known only to a small separate program, the *watcher*.

{{figure: test-shift@send}}

On Tuesday at 03:00, the watcher sends zeros for 3 rows in 10 into one test model. An alert must be back by about 06:15. If it isn't, the watcher pages our own team.

{{figure: test-shift}}

Who watches the watcher? It reports to the paging tool every few minutes, and the tool rings when it stops.

Test models don't show that a real version's rows arrive. For that we use a count we already have. The model servers count the requests they answer, library or not, and that count sets each hour's share. A version that answers thousands of requests and sends no rows opens a finding: "we can't see this model".

How much does it prove? {{planted_month}} go in each month. If all are caught, we can be 95% sure that fewer than {{miss_pct}} of shifts like these are missed.

That says nothing of shifts we never thought to plant. So before any change to the monitor, we replay past bad days through it, Thursday first.

The cost is that test models take a little of everything, and our team is woken for faults that hurt nobody yet. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Thursday's release, from the green dress to Kofi's fix.

{{figure: flow-thursday}}

And June's returns, which no input or answer gave away.

{{figure: flow-june}}

Four things are kept, each under its own key.

{{figure: stored}}

And here are the days again, with what each check said about them.

{{figure: who-spoke}}

## In the interview {#interview}

Spend your time on evidence before boxes: what could tell you a model is wrong, how soon, and how often it would cry wolf. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many models, when outcomes come, how soon, what it may cost |
| 12 | Steps 1 to 4: outcomes, histograms against training, PSI, enough rows |
| 6 | Step 5: the same few rows from every model |
| 12 | Steps 6 to 8: past weeks, one check that may alert, one alert for a cause |
| 10 | Steps 9 to 12: late outcomes, no outcomes, who may see rows, watching the monitor |

Work out two sums on the board: how many rows a check needs, and how many false alarms a healthy fleet raises. Most of the design follows from them.

Expect pushes on a log that goes down, on an alert sent twice, on a model that hides its own outcomes, and on watching text and pictures. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one model and a Thursday nobody noticed, and asked of each design when it would have spoken.

1. Is it still right? Save each prediction, and join it with what happened.
2. Outcomes come too late: compare the inputs and answers with training.
3. Too many histograms to look at: give each difference a size.
4. Chance moves a small sample: wait for enough rows, not for an hour.
5. Keeping everything costs too much: the same few rows from each model, picked by request id.
6. Every Saturday looks odd: compare with the same hour in past weeks.
7. Millions of checks: only the answers may alert, once they have held.
8. Forty-one models, one fault: one alert for one cause.
9. Late outcomes are unfinished: compare days at the same age.
10. No outcomes at all: another number the team has, and a few rows checked by people.
11. Everyone's rows in one place: rows stay with their owner, and only shares cross.
12. A silent monitor: break something on purpose, every day.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Broken data, a changed world or a bad release? {#kinds}

An alert says that something moved. Ines still has to find out what. The pattern tells her where to look first.

{{figure: which-fault}}

- **Broken data.** An input jumps within an hour, and other models that read the same table jump too.
- **A changed world.** Inputs and answers stay still, and the outcomes get worse. This is **concept drift**: the same inputs now lead to different outcomes. June was one. Ines can turn free returns off for a while, and the model has to be trained again.
- **A bad release.** The answers move when a new version goes live. To check, give both versions the same kept rows and compare their answers.
- **Two ways to compute.** An input is worked out one way in training and another way live, so it's off from the first day. This is **training-serving skew**. To find it, compute the inputs of some kept rows again the training way, and compare.

### Where a limit comes from, and a version with no past {#limits}

A limit that chance passes one hour in a thousand can't be read off four weeks. They hold fewer than a thousand hours. So every check starts at the common limit. If a team keeps marking one check's alerts as false, its limit goes up, and its page says so.

A new version is held against the old one's usual hours, so it can page from its first day. One that is meant to differ has no usual yet, and neither has a brand-new model. For its first four weeks it's held against training alone. That comparison swings with evenings and weekends, so it only opens tickets.

A quiet model's windows overlap from hour to hour. So for Quotes, three odd hours in a row are mostly the same rows seen three times, and weaker evidence. If Quotes gives too many false alarms, it can be made to hold for longer.

### When rows go missing {#missing-rows}

The log goes down one afternoon. Predictions never wait for it. The library's buffer fills, and from then on rows are dropped and counted.

{{figure: gap}}

The hours it was down are a gap, not a shift. An hour is judged only if enough rows are left. The model's page shows the gap, so nobody reads it as health.

A counter can die halfway through an hour as well. Another one starts that hour again from the log, and writes over the unfinished histogram. Adding to it would count some rows twice.

Weeks later, an outcome may arrive for a row that was dropped. The hash says it was kept, and the join finds nothing. It's counted as unknown, not as a mistake.

### An alert that arrives once {#alert-once}

The checker saves a finding and a note to send it in one write. This is an **outbox**: a list of messages to send, saved together with the change they tell of. The note is sent again until the router says it's done.

{{figure: resend}}

So a finding can reach the router twice. It has one key: the model and its first odd hour. The router drops a key it has finished, and gives the same key to the paging tool, which rings once for each.

If the router stops before it pages, the page goes out a minute late. If it stops just after, the second try is dropped by the tool. If nobody answers within ten minutes, the tool rings the next person on call.

### A model that hides its own outcomes {#hidden-outcomes}

A fraud model blocks payments. Nobody learns whether a blocked payment was good, so we only see outcomes for those it let through. A version that blocks more looks better, because its doubtful cases vanish. This is **selection bias**: judging by cases that weren't picked at random.

So show the share it blocks beside its accuracy, and never one alone. Then buy back some truth. Let a small random share of doubtful payments through, at a cost the team agrees to, or have people check some of the blocked ones.

### A fault that hits one small group {#small-group}

A release breaks the item table for one country only. A tenth of the orders come from there. Their answers move as far as Thursday's did, and the whole hardly moves.

{{figure: one-country}}

That's why the five largest parts have histograms of their own. Other parts are counted from the kept rows when someone asks. A small part needs a longer window, as a quiet model does.

A part opens a ticket and doesn't page, or we'd have six times the false alarms. A team that depends on one country can promote that check, and accept the extra alarms.

### Watching text, pictures and long lists of numbers {#long-inputs}

Photos reads pictures, which have no single range to cut into bins. So turn each picture into an **embedding**, a short list of numbers that stands for it. Keep the training average, and histogram how far each new one lies from it, plus where it falls along a few fixed directions.

Watch simple things too, such as a text's length and language, or a picture's size and brightness. They catch most broken data, and people can read them. The model's answer is still the check that alerts.

### What one model costs a month {#monthly-bill}

For one model at its cap, the month comes to about {{cost_model}}.

{{figure: bill}}

Kept rows are the largest part, then the log's disk. The cores count rows, compare histograms and hash outcomes, with half of them kept idle for a busy hour. Only the outcomes grow with traffic, so the bill follows the number of models.

To cut it, start with how long rows are kept. Search hears of a click within minutes, so its rows are needed for a few days. Only a model like Returns needs all {{keep_days}}.
