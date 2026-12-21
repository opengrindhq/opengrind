## The question {#question}

Build a system that watches the stream of activity on a payments platform and flags unusual patterns, such as a sudden surge of logins from one region or odd transfer amounts, for an operations team to check. Few events are truly unusual, the data never stops, and a missed incident can cost real money.

{{figure: question}}

Quellmark is a payments app used in several European countries. Ines leads its night operations team. We'll follow one count: failed logins from Portugal on the Android app, each minute.

At 3 a.m. on a Sunday that count is usually about 40. On a weekday evening it's nearer 400.

At 03:12 on Sunday 15 March, bots start trying stolen passwords against Quellmark accounts. The count jumps to 400 a minute. By 03:57, when they stop, they're into 80 accounts and have moved money out of most of them.

One of those accounts is Rui's. It usually sends about {{rui_usual}} at a time. At 03:31 it sends {{rui_transfer}} to a payee it has never paid.

Keep one thing in mind. The attack's count, 400 a minute, is exactly what a quiet Monday evening brings. Nothing about the number alone says "attack".

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as an anomaly? | A pattern ops would act on: a surge of failed logins from one region, a drop in transfers for one product, many transfers far above what their accounts usually send. Not every odd number. |
| Who reads the alerts, and how many can they take? | The operations team, day and night. About {{ops_capacity}} at most. More than that and they stop reading. |
| How fast must an alert come? | Within {{detect_target_min}} of an incident starting. |
| What data do we have? | A stream of logins, transfers, card top-ups and bill payments, each with account, region, product, app, amount and time. The owners have listed {{series_watched}} worth watching: each kind of event by region, product and app. |
| What do we learn after an incident? | Incident tickets, with a start, an end and the series affected, edited after the incident closes. About {{incidents_per_month}}. And the mark an operator gives an alert: useful or noise. |
| What runs today? | A fixed line on some counts. It is noisy, and it stays as the fallback. |

A **series** is one count we watch, minute by minute: failed logins from Portugal on Android is one. So we build a service that scores every series every minute, and tells the team about the few patterns worth their time. It learns what normal looks like for each series and each account, and keeps that current.

What does doing well mean? Catching incidents isn't enough on its own: a detector that alerts on everything catches everything. We count two things together, as {{fig:goal}} shows: incidents alerted within the target, and alerts the team must read.

{{figure: goal}}

Two more promises sit beside that. Every alert says which series moved, by how much, and against what usual. And before we switch to a new detector, we show it catches more without sending more.

We leave out scoring each payment for fraud, which another system does. We don't find an incident's cause or fix it. The paging tool and the team's dashboards are someone else's.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{series_minutes}}.** Every minute of every series is a chance for a false alarm. A detector is judged as much by how little it sends as by what it catches.

**{{ops_capacity}}.** That's what the team can read. Everything after the score is about choosing which few to send, as {{fig:day-of-minutes}} shows.

{{figure: day-of-minutes}}

**{{detect_target_min}} to alert.** That leaves room to wait for a few odd minutes in a row, and no more.

**{{tickets_per_year}}.** That's a year of incidents, all of kinds someone noticed. They can rank alerts and judge a detector. They are far too few to teach a model what every incident looks like.

{{all-numbers}}

## Step 1: Alert when a count crosses a line {#fixed-line}

Ines's team must hear of a problem within {{detect_target_min}} of its start. Nothing has been trained, and no past alert has been marked.

> Think first: Nothing has been trained yet. What can tell Ines about a problem tonight?

Start with what needs no training. A stream job, the counter, reads the platform's events and counts them each minute, one count for each series. Each minute's count goes to the alerter, and into a table of past counts.

The owners give each count that matters a fixed line, set above the busiest hour they remember. The alerter fires when a count crosses it. Anyone can read why it fired.

Portugal's Android failed logins have their line at 600 a minute, above the busiest evening's 550. {{fig:one-week}} shows a week of them.

{{figure: one-week@line}}

At 03:12 on Sunday the count is 400. That's far under the line, so nothing fires. Ines hears of the attack at 08:50, from customers.

A line at 300 would have caught it. It would also fire every weekday evening, when people come home and mistype their passwords.

{{figure: one-week}}

A line sees one count and ignores the clock. Set for the evening, it sleeps through the night; set for the night, it rings all evening. The lines stay to the end anyway, as the fallback when the rest is down.

So what makes a count unusual, if 400 is an attack at 03:12 and an ordinary Monday at 19:00?

## Step 2: Compare each minute with the same hour in past weeks {#same-hour}

To a line, the attack's 400 and a Monday evening's 400 look the same. They differ only against what is usual for that count at that hour.

> Think first: 400 failed logins a minute arrive at 03:12 on a Sunday and at 19:00 on a Monday. Is either unusual, and how would a system know?

A count rises and falls with the hour of the day and the day of the week. That regular pattern is called **seasonality**. So learn normal for each series and each hour of the week.

Every night a job we call the fitter reads the last {{history_weeks}} of each series from the table of past counts. For each hour of the week it keeps two numbers. The usual is the median count of that hour's minutes, across all those weeks. The spread is the median distance of those minutes from the usual.

Both are medians, so they ignore the few largest minutes. One odd night in those weeks barely moves them. A spread never falls below one event a minute, so a series that is usually near zero can't divide by nothing.

Each new minute gets a gap: how many spreads it sits above or below its hour's usual. A minute at 03:12 is compared with the whole 03:00 hour's usual. A minute is flagged when its gap passes a cut, for now five spreads in every series.

A fall counts as much as a rise, since a drop in transfers matters too. But a series that usually sees a few events a minute can't fall five spreads. Its drops show in larger counts, such as its region's total, or in its daily total, as Go deeper shows.

The alerter reads the usual and the spread from a small table, kept by series and hour of the week.

{{figure: two-minutes@counts}}

On Sunday at 03:12, that hour's usual is {{sunday_usual}} and its spread {{sunday_spread}}. The attack's {{attack_count}} sits {{sunday_gap}} above the usual.

On Monday at 19:00, the usual is {{monday_usual}} and the spread {{monday_spread}}. The same count is only {{monday_gap}} up. The attack stands out, and the evening doesn't, as {{fig:two-minutes}} shows.

{{figure: two-minutes}}

Why not compare each minute with the last hour's average? Every morning's climb would look unusual. And after an hour of attack, the attack is the average.

The price is a table of usuals for every series and hour, built again each night. A holiday or a launch breaks the weekly pattern, and the table doesn't know about it. Go deeper covers both.

The alerter now sees the bots' failed logins. But the money they move out looks ordinary in every count we have.

## Step 3: Give each account a usual of its own {#own-account}

From 03:25 the bots move money. Rui's account sends {{rui_transfer}} to a new payee. Portugal's transfers that minute look ordinary: that amount is a common rent payment, and a few extra transfers hide among thousands.

> Think first: Rui's account sends a large transfer at night. Is it unusual, and next to what?

Odd for whom? It's ordinary for Portugal and wild for Rui. So keep a usual amount for each account: the median of its past transfers, in a store keyed by account.

The counter reads that usual as each transfer goes by, and works out the transfer's ratio to it. Then it counts, for each region and app, the transfers more than ten times their own account's usual. That count is a new series, scored like any other.

{{figure: own-usual@rui}}

Rui's usual is {{rui_usual}}, so his transfer is {{rui_ratio}} his usual. On a Sunday night, Portugal sees about one transfer far above its account's usual every five minutes. Most minutes have none, so the usual is zero and the spread sits at its floor. From 03:25 the bots send about {{odd_attack}}, {{odd_gap}} up, and the alerter flags it like the failed logins.

A new account has too few transfers for a usual of its own. So it borrows the usual of accounts like it, of the same country and kind, and leans more on its own as transfers come in. That's **partial pooling**: an estimate for one that leans on its group until it has history of its own.

{{figure: own-usual}}

Why not watch each account as its own series? That's {{accounts}}, for a team that reads a few dozen alerts. And one odd payment is the fraud system's job. Watching the total amount sent from each region fails too: one company paying its staff moves the total more than the whole attack.

The cost is a store with a usual for every account, updated as transfers arrive. Someone who makes one large payment a year, a deposit on a flat, is counted too. But one transfer moves no count far.

Series now come in every size. And one cut in spreads treats a count of 2 like a count of 400.

## Step 4: Make a flag equally rare in every series {#same-rarity}

So far a minute is flagged when its gap passes one cut, {{fixed_cut}}, in every series. Failed logins from Iceland on the web are usually about 2 a minute, so a minute of 7 is already five spreads up.

So that series flags about {{quiet_flags_day}}. Portugal's Android logins flag about once in {{busy_every_days}}.

The flags go to the small, jumpy series, as {{fig:two-series}} shows.

> Think first: Five spreads up in a count of 2, and five spreads up in a count of 400. Are they equally unusual?

No. Small counts move in whole steps, so five spreads is a few ordinary minutes a day for them. Make a flag mean the same in every series instead: a gap that rare.

For each series, the fitter looks at how its gaps fell over its past weeks. It sets the cut that a quiet stretch passes only once in {{flag_rarity}}. A small, jumpy series gets a high cut, and a smooth one a lower cut.

{{figure: two-series}}

Is there enough history to set that? Each series' past weeks hold {{history_minutes}}, so a cut that rare rests on only about {{tail_minutes}} past it. That's too few for one series alone.

So we pool like series. In series of a like size and kind, the largest gaps thin out the same way: the further out a gap, the fewer minutes reach it. The fitter fits that thinning once, on the whole band's past weeks together, and reads each series' cut from it.

Iceland's cut lands well above five spreads, and Portugal's a little below it. The attack's gap at 03:12 is far past Portugal's cut. When nothing is wrong, each series now flags about once in {{flag_every_days}}.

Then we check it on later quiet weeks. One series flags too rarely to check alone, so we check bands of like series together. Each band should flag about as often as its cuts say. Making a cut mean a real chance, and checking that it comes true, is **calibration**.

Why not stop watching the small series? An attack on a small country shows first in its small counts.

A cut learned from the past keeps its faults. A month with an incident in it makes a series look jumpy, and raises its cut. Go deeper shows how we keep incidents out.

Each series now flags about once in {{flag_every_days}} when nothing is wrong. And there are {{series_watched}} of them.

## Step 5: Wait for three flagged minutes in a row {#three-in-a-row}

Scored every minute, the series make {{series_minutes}}. At one flag in ten thousand, a quiet day brings {{flags_per_day}}. Ines's team reads about {{ops_capacity}}.

> Think first: A quiet day flags thousands of minutes. Which of them should reach Ines?

A single odd minute is mostly noise, and nobody can act on one minute anyway. So a series alerts only once {{run_minutes}} in a row are flagged. That's a **persistence rule**: alert only when a series stays odd for several minutes in a row. The alerter keeps each series' recent flags in a small store of open runs, which survives a restart.

How many runs does that leave? Don't multiply the chances, one in ten thousand three times over. An odd minute often has odd neighbours, so runs are far more common than that. Count them instead, on a past quiet month run through the alerter: {{quiet_runs_per_day}}.

{{figure: minute-strip@flags}}

The attack's minutes 03:12, 03:13 and 03:14 are flagged, and so is every minute after them. The third ends at 03:15. Its count is final half a minute later, once late events have had time to arrive.

So the run is complete at 03:15:30, {{earliest_alert_min}} after the start. A lone flag earlier that night never made a run, as {{fig:minute-strip}} shows.

{{figure: minute-strip}}

Why not raise every cut until the flags fit? It works, but only once the cuts are so rare that smaller attacks pass under them. A run cuts noise without raising the cut.

The cost is time. Every alert waits {{run_minutes}}, and a burst shorter than that never alerts. It fits the target with {{headroom_s}} to spare. Scoring, grouping, ranking and paging take a few seconds of that, so there's room for a fourth minute at most.

{{quiet_runs_per_day}} is still far more than the team reads. And the attack alone starts many.

## Step 6: Merge series that flag together into one alert {#one-alert}

The attack doesn't stay in one series. Between 03:12 and 03:28:30, twelve Portugal series complete runs. There are six kinds, each on Android and the web: failed logins, password resets, logins from new devices, new payees, transfers to new payees, and transfers far above their usual.

So twelve alerts reach Ines for one night's problem, as {{fig:twelve-runs}} shows.

{{figure: twelve-runs@apart}}

> Think first: Twelve series in one region start runs within a quarter of an hour. How many alerts should Ines get?

One. Merge series that flag together. The owners keep a map of which series are related: the same region, the same product, the same service behind them.

A run that starts while a related series' run is still open joins its group, and a group is one alert. The first run sends it, and later runs add their series and start times to it. A group closes once none of its series has flagged for ten minutes. That's **alert grouping**: merging the alerts of related series that fire together into one.

{{figure: twelve-runs}}

At 03:15:30 the alert goes out with Android failed logins. By 03:28:30 eleven more series have joined it, and Ines reads one alert with twelve series on it.

Why not merge every run that starts in the same quarter hour? Then the attack in Portugal and a failing bank in Ireland arrive as one alert. The bank is read as part of the attack.

On a quiet day the {{quiet_runs_per_day}} make {{groups_per_day}}. Most false runs are alone, so few merge.

The cost: two unrelated problems in one region at once share an alert, and the operator splits them. The map of related series needs an owner, and a series missing from it alerts alone.

That's {{groups_per_day}} on a quiet day, and the team reads about {{ops_capacity}}.

## Step 7: Send only what the team can read {#daily-cap}

A quiet day still makes {{groups_per_day}}. The team reads at most {{ops_capacity}}, and needs room for the day something big breaks.

> Think first: Hundreds of groups a day, and a few dozen reads. Which groups reach the team?

Start from what the team can read. The detector may send {{alert_budget}}, with {{spare_reads}} kept spare for an outage. That's an **alert budget**: how many alerts a day the team can read, fixed in advance.

Give each group a score, a hand-made one for now: the higher, the more worth reading. It adds the rarity of its rarest series to a bonus for each series it holds. Every group goes into the alert log, a log of every group with its score.

{{figure: ranked-day@scores}}

Each night the fitter reads the last weeks' scores from the alert log. It sets one bar for the next day, where about {{alert_budget}} would have cleared it. A group is sent the moment it clears the bar, whatever the hour. One under it stays in the log, sent to no one, as {{fig:ranked-day}} shows.

{{figure: ranked-day}}

At 03:15:30 the attack's group holds one series, far past its cut. It clears the bar on that alone and goes at once, and its score rises as the other series join. A lone run in Iceland's web logins scores below it and stays in the log. About one group in {{groups_per_place}} is sent.

It's a bar, not a hard cap. A day with real incidents sends more than {{alert_budget}}, and the spare reads take them. A day with hundreds, such as a holiday, gets one alert about the day, as Go deeper shows.

Why not send the first {{alert_budget}} each day? The morning's noise takes the places, and an evening incident finds none left. And sending them all fails too: a team that skims hundreds of alerts misses the one that matters, and soon stops reading.

The price: groups under the bar are never read, and a real problem that scores low stays there. Step 10 comes back to that.

And the hand-made score likes size. A promotional email on Tuesdays at 10:00 brings login surges in thirty regions. It tops the score every week, and Ines marks it noise every time.

## Step 8: Label each alert by what followed it {#alert-label}

Ines marks the email surge noise, again, and the attack useful. To rank groups by what helps her, every alert we sent needs a yes or a no. Her marks are quick, and the attack's ticket changes after it closes.

> Think first: Which alerts count as useful, and when do we know for sure?

Give each sent alert a **label**: the answer we give a past alert, useful or noise, for a model to learn from. It's useful if a ticket covers its series and its time, or an operator marked it useful. It's noise if it was marked noise and no ticket covers it. An alert with neither is left out.

Useful is wider than an incident. It covers any alert someone acted on, such as a smaller fault passed to the team that owns it.

{{figure: alert-life@sent}}

The attack's alert goes out at 03:15:30. Ines marks it useful at 03:21, and opens a ticket at 03:22.

Tickets change after an incident closes. A start moves earlier, or a series is added. This one closes on Monday at 11:00, and on Tuesday the review moves its start to 03:12 and adds the two transfer series.

So a label is final a week after its ticket closes. This one is final on Monday 23 March: useful.

{{figure: alert-life}}

The wait matters for a case like this. Suppose a lone alert on Portugal's card top-ups at 03:40 was marked noise in the rush. If Tuesday's review adds top-ups to the ticket, that alert turns useful.

Each ticket is also kept on its own, as an incident with its series, its start and its end. We'll use those to judge a whole detector later.

Why not count an alert useful if the operator opened it? At night operators open nearly everything, and opening says nothing about what they found. And why not mark every minute inside a ticket as an anomaly, and train a detector on those? Tickets come at about {{incidents_per_month}}: a few hundred a year, all of kinds someone already saw.

The cost: marks are quick, sometimes wrong, and two operators may mark one alert differently. Go deeper says what we do about that. And only alerts we sent have marks.

The labels exist now. The hand-made score still sends the email surge first.

## Step 9: Rank alerts by what operators found useful {#ranker}

On Tuesday at 10:00 the email surge tops the hand-made score again. Below the bar sits a group of two series: transfers to one partner bank in Spain, failing. Ops marked that kind useful twice last month.

> Think first: The hand-made score sends the email surge first every Tuesday. What should rank the groups instead?

Learn the score from the labels. The ranker gives each group the chance that an operator finds it useful. It reads what the group shows: how rare its series are, how many, which kinds, and how much money they carry. It also reads the hour, whether a campaign or an app release is on the calendar, and how often these series were marked noise before.

The ranker is made of **boosted trees**: many small decision trees whose answers add up, each fixing the mistakes of those before it. They weigh a dozen signs together, and score a group in a blink.

Is there enough to learn from? A year brings {{marks_per_year}}, about {{useful_per_year}} of them. That's enough for small trees on a dozen signs. It's far too few to learn from each group's raw minutes, so a deep network over those has to beat the trees first.

{{figure: two-rankings@hand}}

With the email on the calendar at 10:00, the surge's chance falls low. The Spanish transfers rise above the bar, and Ines reads them that morning, as {{fig:two-rankings}} shows.

{{figure: two-rankings}}

The bar stays, now on the learned chance. Ines sees the chance on each alert, so we check it against later marks, band by band, as we checked each cut.

A new ranker and its bar go live together. Before a swap, the new ranker scores the last weeks' logged groups again, and the bar is set from those scores.

Why not add a rule that drops campaign surges? It fixes this one, and every new harmless surge needs another rule.

The calendar sign has a price. An attack launched during a campaign would rank lower too. So a group with a series far past its cut is always sent, whatever its chance.

The cost: the ranker learns the team's habits along with its judgement. It's trained again each week on final labels, so it trails a change in what the team cares about by weeks.

And it learns only from alerts we sent. A kind of problem that never made the bar has no marks at all.

## Step 10: Show a few unsent groups at random {#audit}

In June customers write in: card top-ups from one Irish bank have failed for two days. The alerter flagged them most hours. Every hour their group ranked below the bar, so nobody marked it, and the ranker had never seen that kind marked useful.

> Think first: A kind of problem the ranker always scores low is never sent. How would we ever learn that it matters?

The ranker can't fix this with more data. More data holds more alerts it sent, and still none it didn't. That's **selection bias**: learning only from the cases our own choices let us see.

{{figure: unsent@gap}}

| Option | Verdict |
|---|---|
| Count every unsent group as noise | Breaks: the ranker is taught that it was right every time, and the Irish top-ups stay below the bar for good |
| Read the groups just under the bar | Works at a cost: it finds near misses, but says nothing about groups far below, and nobody knows what share they stand for |
| Draw a few at random, and save the chance | Our pick |

We draw {{audit_per_day}} at random, out of {{below_bar}} under the bar. Each one's chance of being drawn, about {{audit_chance_pct}}, is saved with it. The day shift reads them with its spare reads, and marks them like any alert.

Why save the chance? It gives the group its weight. A drawn group stands for one over its chance, about {{audit_weight}} like it, and in every test it counts for all of them. In training that weight is capped, so one odd group can't swing the model.

{{figure: unsent}}

That's {{audited_per_year}}. If one in fifty below the bar is useful, they find about {{audit_useful_per_year}}. That's enough to see a kind being missed within months, not within a week.

At that guess, about {{below_useful_day}} go unread, about as many as the sent alerts that prove useful. Most are small faults with one or two series, since an incident's many series score it high. The draws are how we learn whether the guess holds.

The cost is {{audit_per_day}} of the spare reads every day. And it's slow: a kind that is rare below the bar is drawn only a few times a year. So customers' tickets stay the faster warning.

A ticket labels the unsent groups it covers too, so the Irish top-ups still teach the next ranker.

Trained with the drawn groups, a new ranker scores better on held-out marks, ones kept back from its training. Is it better at catching incidents?

## Step 11: Replay past weeks before switching {#replay}

A retrained ranker and new cuts are ready, and the ranker scores better on held-out marks. Marks say which alerts helped. They can't say whether the new detector catches the attack as fast, or keeps to {{alert_budget}}.

> Think first: A new ranker scores better on held-out marks. What would show it catches incidents as fast without sending more?

Run past weeks through the whole detector, minute by minute, in time order. That's **backtesting**: running a detector over past weeks as if they were live.

Each minute is scored with only what was known before it. The usuals and cuts are as they stood that night. Each replayed month gets a ranker trained only on the months before it.

{{figure: past-weeks@replay}}

Count what ops cares about: ticketed incidents alerted within the target, how long each took, and alerts a day, by region and kind. An incident whose ticket was opened because customers wrote in, before any alert, counts as a miss.

Tickets cover only what someone saw. So we add incidents of our own: the shapes of past ones, copied into quiet stretches of other series.

Replayed, the new detector alerts on the 15 March attack at 03:15:30, as the old one did. In October, card top-ups from a Dutch bank fail. By then the Irish ticket, and a few drawn groups, had taught that kind. The new ranker, trained through September, sends them in their first hour. The old one left them below the bar.

{{figure: past-weeks}}

The gate is two checks, both measured well. The new detector catches no fewer incidents, in total and among the copies. And no region gets more alerts a day, which the replay counts on every minute.

A catch rate in one region rests on tens of tickets, too few to gate on. A region that looks worse is shown to a person, with the count behind it.

How sure can a replay be? Even a whole year's {{tickets_per_year}} pin a catch rate down only to within about {{ticket_margin}}, and a few months do worse.

Two detectors run on the same incidents, so we compare them incident by incident, which is tighter. But a small gain still can't be told from chance.

The {{injected_cases}} don't fix that. They are copies of a few hundred past shapes, all of kinds someone ticketed. They show how catching changes with an incident's size and series, not the true catch rate.

Why not shuffle past minutes into a training part and a test part? One incident lands on both sides, and the test is easy. And switching the new detector on for a week to see fails too: a week holds a handful of incidents, and a bad week of alerts lands on everyone.

A replay judges a ranker only on groups somebody marked. The new ranker may send a group nobody read at the time. That group has no label, so the replay counts it as unknown. The drawn groups, with their weights, estimate how many of those were useful.

Go deeper shows how a detector that passes is switched on.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, the attack's third minute.

{{figure: flow-minute}}

Then the night teaches the next detector.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what normal means and on the alert count, not on the model. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what counts as an anomaly, who reads alerts and how many, how fast |
| 12 | Steps 1 to 4: a fixed line, the same hour in past weeks, each account's usual, a cut of the same rarity |
| 10 | Steps 5 to 7: runs, groups, and a daily budget |
| 9 | Steps 8 and 9: what makes an alert useful, and a ranker |
| 8 | Steps 10 and 11: the groups nobody read, and replaying past weeks |

Say early that the team's reading time is the scarce thing, even if you only size it at step 5.

Expect a push on a holiday, a feed that goes quiet, a slow fall, or a new product with no history. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a fixed line, and let one Sunday night break each design in turn.

1. Nothing trained yet: a fixed line on each count.
2. The same count at two hours: compare each minute with the same hour in past weeks.
3. A transfer that's ordinary for the region: a usual for each account.
4. Small series that flag all day: a cut of the same rarity in every series.
5. Thousands of flagged minutes: alert on three in a row.
6. Twelve alerts for one attack: merge related series into one group.
7. Hundreds of groups: a daily budget, and a bar.
8. Marks and tickets that change: a label, final a week after the ticket closes.
9. A score that likes size: a ranker trained on the labels.
10. Groups nobody reads: draw a few at random, and save the chance.
11. A new detector: replay past weeks in time order before switching.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Keeping incidents out of next week's normal {#keep-out}

The usual is a median, and that's on purpose. Take eight past Sundays at 03:00, one of them with an attack, as {{fig:eight-sundays}} shows.

{{figure: eight-sundays}}

The median barely moves. The mean more than doubles, and a spread taken around the mean grows far more. Next Sunday's attack would hardly stand out.

One odd night is easy. An attack that returns every night for a month sits in four of the eight past weeks. The median creeps up, and the spread and the cut climb with it. So when the fitter refits, it leaves out minutes inside a ticket, and minutes in any group that wasn't marked noise.

### When a feed is late or goes quiet {#quiet-feed}

A minute closes {{lag_s}} after it ends. Events later than that still correct the stored count, so next week's usual is right. But they don't score the minute again. A feed that falls behind is raised on its own, as a problem with the feed.

A broken feed is worse. Card top-ups from one bank stop arriving, and the counts read zero. That looks like a sudden drop, and it alerts on the wrong thing.

{{figure: silent-feed}}

So a minute with no events from a feed that has gone silent is unknown, never zero. The alerter scores nothing for it. We watch the share of series that are silent each hour, and alert on the feed itself.

When only the ranker is down, groups are ranked by step 7's hand-made score. When the alerter or the table of usuals is down, the fixed lines from step 1 answer. They're crude, but they catch the largest problems.

### A day when everything flags {#big-day}

On a holiday morning, or in a large outage, thousands of series flag together. The usual knows nothing about holidays, so a fifth of the series may be flagged in one hour. On an ordinary day it's a small fraction of one in a hundred.

{{figure: flagged-share}}

We watch that share each hour. When it jumps, the alerter sends one alert about the day, not hundreds about the series.

Grouping by the service behind the series turns an outage into a few alerts. The spare reads cover the rest. Once a few holidays have passed, a holiday sign on the calendar lets the usual expect them.

### A new product with no history {#new-series}

A launch's series have no past weeks. They borrow the weekly shape of a related product in the same region, scaled to their first hours. Their cut starts high, so they flag only for something large, until they have weeks of their own.

### Where the weekly median falls short {#better-usual}

Most of Europe moves its clocks forward on Sunday 29 March, two weeks after the attack. A table kept by the server's clock would put every usual an hour off for the next eight weeks. So the table is kept by each region's local time, the time people live by, and the past weeks line up across the change. The one hour skipped or repeated on those nights is left out of the fit.

Hours are steps too. A minute at 03:59 is compared with the 03:00 hour's usual, and the next minute with 04:00's. On a steep morning climb, the last minutes of each hour sit high against their own hour. So each minute's usual is blended from the two nearest hours, by how far into the hour it is.

The weekly median also misses trends, holidays that move, and several cycles at once. A forecast model for each kind of series can do better. Models that find odd mixes of many counts at once, such as isolation forests or autoencoders, find things too. But they can't say which count moved, or by how much.

Any of them is kept only if it wins the replay of step 11, by the same gate.

### Switching on a new detector {#switch-on}

A detector that passes the replay first runs beside the live one. It scores the same minutes and sends nothing. Its alerts are only written down, as {{fig:shadow}} shows.

{{figure: shadow}}

We compare the two region by region and kind by kind: alerts a day, which incidents each caught, and how soon. Then it takes over a few regions at a time, with alerts a day as the guardrail. The old detector stays loaded, so we can switch back at once.

### A slow fall that never flags {#slow-leak}

From Tuesday 1 September, bill payments to one Spanish utility fail a little more each day. Each day, one in a hundred fewer go through than the day before. After four weeks, {{leak_after}} fewer go through, and no minute ever flagged.

{{figure: slow-fall}}

Each minute sat a little below the last. For weeks the usual barely moved. Each day's step was small, so the gap grew slowly and stayed inside the spread.

Later, as more of its eight past weeks held the fall, the usual began to follow it down. That slow change, which the usual follows without noticing, is **drift**.

So once a day a job compares each series' daily total with a reference that doesn't move: the same weekday in the weeks before a fixed date. A day's total adds up every minute, so its noise is far smaller than one minute's. A fall of a few in a hundred shows within the first week.

The largest falls go into a daily report for the day shift, not an alert. So a slow problem is read in office hours. The reference goes stale too, so someone resets it each quarter, and a real change sits on the report until they do.

### When operators disagree {#marks-disagree}

A sample of alerts is marked twice, by two operators who don't see each other's marks. How often they agree says how far to trust one mark.

A mark from a busy night weighs less in training. An alert the two disagree on counts as unknown, not noise, until a ticket settles it.
