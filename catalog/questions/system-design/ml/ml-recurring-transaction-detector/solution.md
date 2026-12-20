## The question {#question}

Design a system that reads a person's bank transactions and finds the charges that repeat on a schedule: rent, subscriptions, memberships. The app uses it to list them, to warn before each one, and to total the fixed costs of a month.

{{figure: question}}

We'll follow one person. Nadia's history goes back to January 2025, and her bank sends about {{txns_per_user_month}}. We replay its last half year, from January to 21 June 2026, in dollars. Five merchants carry the story.

- Harbor Lettings takes her rent, 1,450.00, on the 1st or the next working day.
- Quilla, a streaming service she joined on 14 January, appears under three bank names, and raised its price in May.
- Forge Fitness, her gym, took 39.00 on the 3rd, until she cancelled on 20 April.
- Corner Cup, a café, sees her every Friday.
- Quilla Power, her electricity company, bills around the 20th, more in winter than in spring. It has no link to the streaming service.

The list is built on the night of 21 June, and Nadia reads it the next morning.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the app do with what we find? | It shows a list of recurring charges, warns {{warn_days_ahead}} before each one is due, and totals the fixed costs for the month. |
| How many people, and how much history? | About {{users}} have linked a bank account, each with {{history_months}} of history and about {{txns_per_user_month}}. |
| Which charges count? | Charges a person has committed to on a schedule: rent, subscriptions, memberships, loans. A bill whose amount varies counts if its dates are regular. A habit, like a weekly coffee, doesn't. |
| Is there a list of merchants? | No. We get the raw name the bank prints, a category code, the amount and the date. There is a small alias table, a list of known names for each merchant, and you may grow it. |
| What do we have to learn from? | People can confirm or dismiss a charge on their list. A team can also judge whole histories by hand, for {{annotated_users}} picked at random. |
| What does sensitivity mean? | A setting each person can move, which trades fewer wrong warnings against fewer missed charges. |
| What does a wrong call cost? | A warning about a charge that never comes costs trust in the whole list. The team counts it as {{false_cost}}, against {{miss_cost}} for a charge we missed. |
| How fresh must it be? | A new charge should show on the list within minutes. The list opens within {{latency_budget}}. Warnings go out once a day. |

So we build a service that finds each person's recurring charges through messy names and moving amounts, and says why each is listed. It learns from people's answers and from histories judged by hand.

What does doing well mean? Finding many series isn't the goal: listing every run of alike charges finds them all. We want no surprise charges and a total people trust, as {{fig:goal}} shows.

{{figure: goal}}

Two things sit beside that. The list opens in time, even when part of the system is down. And every entry says why it's there.

We leave out moving money, cancelling subscriptions for people, and budgeting advice. How banks are connected is someone else's: we get a feed of transactions. Income isn't ours to find either.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{history_txns}} in one history.** Comparing every pair of them is {{all_pairs}}. Inside merchant groups it is about {{grouped_pairs}}. So names are cleaned before anything is compared.

**{{answers_per_day}} confirms and dismisses.** That's plenty to learn from. But only {{answer_pct}} of shown series get an answer, and only series we showed can get one.

**{{annotated_users}} judged by hand.** These are the only answers that don't depend on what we chose to show. They take {{annotation_hours}}, so they test and correct the model more than they train it. {{fig:answers}} sets the three side by side.

{{figure: answers}}

**{{next_answer_wait}} to know if a monthly warning came true.** That's a month to the due date, and the days a charge may run late. So that answer is always a month behind.

{{all-numbers}}

## Step 1: Flag charges that repeat three times {#three-alike}

Nobody has said yet which charges are recurring, so there is nothing to learn from. Nadia's list still has to show something tonight.

> Think first: Nobody has said which charges are recurring. What can put Nadia's recurring charges on a list tonight?

Start with a rule anyone can read. A nightly job reads each person's transactions, and groups them by the exact name the bank printed. A group is flagged when it holds at least three charges with gaps near a week, a month or a year. Its amounts must also sit within a tenth of each other.

The job writes each person's list to a store, a small database the app reads from. A second job runs once a day, finds the charges due soon, and sends the warnings.

Replay Nadia's half year, as {{fig:statement}} shows.

{{figure: statement}}

The rent is flagged, and so is the gym, whose last charge was in April. The coffee is flagged as weekly.

Quilla isn't. `QUILLA*MONTHLY` holds four charges, two at 11.99 and two at 13.99, with a gap of 89 days in the middle. Quilla's other two charges sit under other names.

The power bill isn't flagged either, since its amounts move every month.

The rule explains itself: "three charges, a month apart, at one price". It stays to the end of this design, as the fallback when the model is down.

The rule knows only the bank's exact text, and it treats every run of alike charges the same, a habit included. And Quilla, a subscription Nadia pays every month, is missing.

## Step 2: Turn messy bank names into merchants {#merchants}

Quilla's six charges sit under `QUILLA*MONTHLY`, `QUILLA TV 8443` and `PYMT*QUILLA`. No single name holds three alike charges, so the rule never sees a monthly series.

> Think first: Three bank names, one streaming service, and an electricity company with the same first word. Which charges belong together?

The fix is **merchant normalization**: mapping every name a bank prints to the one merchant behind it, before anything is compared. How should names be joined?

| Option | Verdict |
|---|---|
| Group by the exact bank name | Breaks: Quilla falls into three groups, and none of them looks monthly |
| Join names that start alike | Breaks: `QUILLA POWER` joins the streaming service, and the group gets two charges a month at prices from 11.99 to 94.10 |
| The alias table alone | Works at a cost: exact and easy to fix, but a new name matches nothing until someone adds it |
| The alias table, then a learned match above a high bar | Our pick |

The alias table answers first. A name it doesn't know goes to a learned match, a small model that proposes a merchant from the text and the category code. It joins only above a high bar. Anything below the bar stays a group of its own, and we count how many names are left unmatched.

The bar is high on purpose. A missed join only delays a series, until the table learns the name. A wrong join can invent a series that isn't there.

{{figure: names}}

`QUILLA*MONTHLY` and `QUILLA TV 8443` are in the table. `PYMT*QUILLA` is new. The processor's prefix is known, the text after the star matches Quilla, and the category code is streaming, so the match clears the bar.

`QUILLA POWER` carries a utility's category code, and stays a merchant of its own. Quilla now has six charges in one group.

Each day, matches that many people's charges agree on are added to the table. Someone owns the table, since one wrong entry spreads to everyone who pays that name. The owner checks a sample of new joins each week and counts the wrong ones.

Grouping is also cheaper. A core is one processor, busy for the whole pass; a nightly pass that compares every pair of charges, for everyone, needs {{cores_all}}. Inside merchant groups it needs {{cores_grouped}}. That's a price, not the reason: a few thousand cores could be paid for.

The reason is that a series belongs to one merchant, so two services at one price can't weave into one series.

Quilla's group has six charges now. But the March one came two days late, and the price rose in May. The rule still rejects it.

## Step 3: Find the schedule through late days and price rises {#schedule}

Quilla's gaps are 31, 30, 29, 30 and 31 days, and its price went from 11.99 to 13.99 on 14 May. The rule wants alike amounts, so after May the series looks broken.

> Think first: Quilla came two days late once and raised its price once. Is it still one series?

| Option | Verdict |
|---|---|
| Exact gaps and one amount | Breaks: the 16 March charge breaks the gaps, and the May price breaks the amount |
| A fixed band around the first price | Breaks: every charge from May on falls outside it, so Quilla seems to stop and a new series starts |
| A window on the date, and a band that moves after a lasting step | Our pick |

Search each merchant's group for a period: weekly, monthly or yearly. That's **period detection**: finding how often charges repeat, with a window for late ones. Around each expected date sits a window, and a charge may come up to {{grace_days}} late and still count.

The amount gets a band around the recent price. A charge that's on time but outside the band is held as a possible step. If the next one matches it, the band moves to the new price.

{{figure: quilla-line}}

Follow Quilla. It's monthly, around the 14th, and the 16 March charge is inside its window.

On 14 May, 13.99 is outside the band around 11.99, so it's held. On 14 June 13.99 comes again, and the band moves to it. The next charge is expected on 14 July, at 13.99.

What comes out is a candidate series. It has a merchant, a period, and the next expected date and amount. It also keeps the facts the search found: how many charges, and how much the gaps and amounts vary.

A group with regular dates but moving amounts is kept as a candidate too, marked as varying. That's the power bill. A yearly charge shows at most twice in {{history_months}}, so two charges a year apart make a yearly candidate. Go deeper says what decides those.

Why not use the average amount as the expected price? After May the average sits between 11.99 and 13.99. That's a price Quilla never charges, and the warning would carry it.

A held step costs something too. One odd charge, a refund or a one-off extra, can be held as a step that never comes back. So a hold ends after one more period.

Now Corner Cup passes as well. Every Friday, between 4.40 and 4.80: it's more regular than the rent. Nadia would never call it a bill.

## Step 4: Ask people what counts as recurring {#label}

The coffee has more charges and steadier gaps than any of Nadia's bills. Every number the search found says it's a series, and it's a habit.

> Think first: The coffee repeats every Friday at nearly one price. Who says it isn't recurring?

Regular isn't the same as committed. So let people say what a yes is. The **label** is the answer a model learns from: here, a person's or a judge's word that a series is a commitment, not how regular it looks.

{{figure: four-series}}

Put four of Nadia's candidates under the two kinds of yes. Repeats on time at one price: rent yes, Quilla yes, coffee yes, power no. Nadia's word: rent yes, Quilla yes, coffee no, and power yes, if anyone ever asked her. They disagree on two of four.

Where do the answers come from?

| Option | Verdict |
|---|---|
| Yes when it repeats on time at about one price | Breaks: it says yes to the coffee and no to the power bill, the opposite of what Nadia would say |
| People's answers alone | Works at a cost: about {{answers_per_day}}, but only on series we showed, from the few who answer |
| Histories judged by hand alone | Works at a cost: fair, since the judges see everything, but {{annotation_hours}} of work for {{annotated_users}} |
| Both, with the source kept on every row | Our pick |

People answer on the list itself, with confirm or dismiss. A team also judges whole histories by hand, for people picked at random who agreed to it. Each training row keeps its source, so the two can be weighed and reported apart.

On 22 June Nadia confirms the rent and Quilla, and dismisses the coffee. The power bill was never shown to her, so it has no answer.

A series that nobody answered has no label at all. It isn't a no.

Dropping weekly series wouldn't fix the coffee either. A weekly lesson or delivery that people pay for would go with it.

Answers have their own faults. They come only from people who answer. A dismissal can mean "not a bill" or "I cancelled it". And judges disagree on some series, so two judge each history, and a third settles a split.

Now some candidates have a yes or a no. Everyone else's need one too.

## Step 5: Score each candidate with a model {#model}

The power bill has to pass with amounts that move every month, and the coffee has to fail with amounts that hardly move. No line on how regular a series is, or how much its amounts vary, does both.

> Think first: Rules can't tell the coffee from Quilla. What can, and what does it learn from?

A model can weigh many facts at once. Each candidate becomes a row of signs, the facts a model reads, also called features: its period, how many charges, and how much the gaps and amounts vary. Others are whether it lands on the same day of the month, and the category code. One more sign is how often other people confirm this merchant.

That last sign is counted from other people's answers only, and only from answers given before the row's date. Otherwise the model would read a row's own answer in its signs. So Nadia's Quilla row of 22 June counts others' answers up to 21 June, never hers. A landlord with few other tenants on the app leaves this sign nearly empty, and the trees lean on the rest.

The model is **boosted trees**: many small decision trees whose answers add up, each one fixing the mistakes of those before it. They weigh signs together, and a sign missing from a short history doesn't trouble them. They give the chance that the candidate is a real series.

{{figure: rows-of-signs}}

The coffee is weekly, at a café, with a merchant few people confirm. Its chance of being a real series is 0.08. Quilla is monthly, on the same day, streaming, and nearly everyone confirms it: 0.97. The power bill has regular dates and moving amounts, at a utility: 0.72.

The rent scores 0.99. The gym scores 0.98, since its past charges really were a series.

Speed doesn't pick the model. Scoring one person's candidates takes {{model_ms_per_user}}. The choice is about weighing signs together and explaining the answer.

Logistic regression, one weight per sign added up, is a fair second baseline. But it weighs each sign alone, and a sign can cut both ways: gaps that vary a little are fine for rent and a bad sign for a café.

A sequence model reads the raw charges in order. It would still learn from answers about shown series, and its reasons would be raw charges, not signs a person can read. It would have to beat the trees on the judged test first.

Which rows does the model learn from? Answered rows, at their source, and the judged histories. An unanswered candidate is mostly unknown, not mostly no. About {{positive_share}} of candidates are real series, a majority, so counting silence as a no would mostly teach wrong answers.

For now the list shows a candidate whose chance passes a half. Step 8 asks where that line really belongs.

The cost: trees don't explain themselves like a rule did. And the training rows aren't a fair sample of candidates. The judged histories are a small share of them, and answers exist only for series that were shown.

The rule could say why it flagged the coffee. The model says 0.97 for Quilla and nothing else, and Nadia doesn't recognise `PYMT*QUILLA`.

## Step 6: Say why each charge is on the list {#reasons}

Nadia sees "Quilla, 13.99, monthly" and an April charge she doesn't recognise. A wrong call is noticeable to the person, and a bare number gives them nothing to check.

> Think first: Nadia doesn't recognise a charge on her list. What should the app tell her?

Show the facts first, then the signs. Every series keeps what the schedule search found, its dates, gaps and prices, and the app shows them in a line. A person can check those against their own statement.

Below them go the two signs that pushed this series' chance the most. That's **feature attribution**: how much each sign pushed one series' chance up or down. It's worked out for this series, not on average, and said with phrases from a fixed list.

{{figure: quilla-card}}

Quilla's card says: "Monthly, around the 14th, six charges since January. 11.99, then 13.99 since May. Shown as `QUILLA*MONTHLY`, `QUILLA TV 8443` and `PYMT*QUILLA`." The signs: "same day each month" and "most people who pay Quilla call it a subscription". With the card, Nadia sees that the April name she didn't know was Quilla.

A person can't check a bare 0.97, and it says nothing about `PYMT*QUILLA`. Signs that matter most across all series won't do either: that's an average over everyone, not the reason for Quilla.

Beside the card are three buttons: "Not recurring", "I cancelled it" and "Wrong amount". Each tap is saved as an answer with its reason, so a dismissal says which kind it was.

A sign's push is a reading of the model, not a cause. So the phrases say "counted in favour", never "because".

Go back to 30 April, as the list stood then. The gym's card is all true: monthly on the 3rd, 39.00, since January 2025. But Nadia cancelled on 20 April, and the list warns her that 39.00 is due on 3 May.

## Step 7: Warn only when the next charge will come {#next-charge}

Replay the gym. Its chance of being a real series is 0.98, and that's true: it was one. So on 30 April the list warns that 39.00 is due on 3 May, nothing comes, and on 31 May it warns again.

> Think first: The gym was a real series. Why is warning about it in June wrong, and what label says so?

A warning asks a different question: will the next charge land in its window? So ask it. A second set of trees learns it, with signs about the series now: a window that closed with no charge, and how often this merchant's charges come late.

A warning's chance is the two chances multiplied: a real series, times its next charge coming.

{{figure: gym-line}}

The second question's label is written when the charge arrives, or when the window closes empty, {{grace_days}} after the due date. For a monthly series, that's {{next_answer_wait}} after the charge before. That wait is **label delay**: the wait between a prediction and the day we know whether it came true.

The 3 May window closes on 8 May with no charge. That empty window is a sign in the gym's next row, so the next scoring drops its next-charge chance from 0.97 to 0.2 at once. The warning chance, 0.98 times that, falls from 0.95 to 0.2. The 31 May warning isn't sent, and the gym leaves the total.

The empty window also writes a label: a no. That label doesn't change the gym's score. It teaches next week's model.

The first question doesn't wait for this. A person's answer that a series is real is final the day it's given, and trains next week's model.

Why not drop a series after one missed charge? A rent paid late, or a charge retried after a failed card, comes after the window, and the series would be lost. The model weighs how late this merchant usually runs.

The 30 April warning still went out. Nothing in the statement said Nadia had cancelled, unless she'd tapped "I cancelled it". So one wrong warning still goes out for every cancelled series nobody reports. And the second question's labels are always a month behind.

The default warns above a line. Where should it sit, and who moves it?

## Step 8: Let each person move the line {#setting}

A wrong warning is noticeable, and people differ. Someone with a thin month wants every charge; someone with many small plans wants fewer pings. The question asks for a sensitivity they can change.

> Think first: A wrong warning costs {{false_cost}} and a missed one {{miss_cost}}. Where does the default line sit, and what does a person move?

Warn when the warning's chance is above a line. That line is a **threshold**: the line on the chance above which we act. Set the default from what each mistake costs.

Take four warnings at the same chance, three that come true and one that doesn't. Sending all four costs one wrong warning, {{false_cost}}. Sending none misses three charges, which is also {{false_cost}}. So warning pays once the chance passes {{warn_cut}}.

| Option | Verdict |
|---|---|
| One line for everyone | Works at a cost: simple, but wrong for many people |
| A slider that loosens the rule's windows | Breaks: nobody can say what a position means, so nobody can check it |
| A line on the chance, set from the costs, moved by the person | Our pick |

The setting has three positions, each a line on the same chance: more at {{cut_more}}, the default at {{warn_cut}}, fewer at {{cut_fewer}}. The screen says what each position means: "about this many of these warnings come true".

{{figure: nadia-line@lines}}

Nadia's warning chances are: rent 0.98, Quilla 0.96, power 0.71, the gym 0.2, the coffee 0.08. At the default, rent and Quilla are warned about and counted. The power bill sits just under the line, and appears only for someone who picks more.

Warning above a half would treat a wrong warning and a missed charge as equal, and they aren't. A line in points of score means nothing to a person, while a share of warnings that come true does.

The list, the warnings and the total all use one chance, the warning chance from step 7, against the person's line. It replaces step 5's half. So the three never disagree, and a moved line also moves the total, as the screen says.

A total of each chance times its amount has no cliff at the line, but it counts charges the list doesn't show.

The costs are the team's estimates. So they're checked against how often people mute warnings, and what they complain about.

The line assumes that 0.96 means 96 warnings in 100 come true. Nobody has checked.

## Step 9: Make the score a real chance {#chance}

Take a later month of hand-judged histories that trained nothing. Of 1,000 warnings the model scored about 0.96, like Quilla's, 910 came true. The screen promises more than that.

> Think first: The model says 0.96. How do we find out whether that is true, and on which rows?

{{figure: promised-came}}

A thousand is enough to show it. At 0.96, chance alone would move the count by about six either way, and it's short by fifty.

Check the chance against what happened, then correct it. The judged people are split by person into fifths. Three train, one corrects and one tests, {{holdout_people}} each.

On the correcting fifth, in a later month, we line up each warning's score with whether it came true. Then we fit a curve that maps one to the other. That's **calibration**: making a score match how often the thing really happens.

The curve is monotone: it only ever goes up. So the order of series never changes, only what the number means. It's fitted for each kind of series, since weekly ones can be off by more than monthly ones, and fitted again each month.

The judges add each new month to the correcting fifth's histories, so each fit has fresh rows. A kind with few warnings near the top, such as yearly ones, shares the monthly curve.

Quilla's 0.96 becomes 0.91: of 1,000 such warnings, 910 came true. The rent becomes 0.97, power 0.62, the gym 0.15, the coffee 0.06. Nadia's default list is the same, and the power bill is now further under the line.

{{figure: nadia-line}}

Why not check on people's answers? They exist only for series we showed, mostly high scores, from people who answer. Checking on the rows it trained on fails too: the model has seen them, so it looks right there.

The correction is as old as the judged month it was fitted on. And it fixes the chance on average for a kind of series, not for one person.

The model is trained, explained and corrected now. Is it better than the rule it replaces, and on what?

## Step 10: Test on histories judged by hand {#offline-test}

Before the model replaces the rule for everyone, we must show it's more accurate, on labelled data. The labelled rows we have most of, people's answers, are answers to what the rule chose to show.

> Think first: The model looks better on people's answers. Is it better?

It agrees with more answers, but those answers were chosen by the rule. Agreeing with them only shows it learned the rule.

So test on the fifth of judged people kept for it. That's a **held-out set**: data kept away from training, used only to test. Their whole histories were judged, so every real series is known, shown or not.

| Option | Verdict |
|---|---|
| Test on people's answers | Breaks: they exist only for what the rule showed, so the rule can't be caught missing anything |
| Judged histories, split by month | Breaks: Quilla runs through every month, so the same series sits in training and in the test |
| Judged histories, split by person, each slice reported | Our pick |

Score each history as of a later month, and run the rule and the model on it. Count two things at the default line. **Precision** is, of the series we list, the share that are real. **Recall** is, of the real series there are, the share we list.

{{figure: split-people}}

The gate is a win in every slice: weekly, monthly at one price, and bills whose amount varies. A gain on monthly plans could hide a loss on bills, so one average won't do. A candidate the judges left out is counted as unjudged, never as wrong.

Is the test part big enough? It's {{holdout_people}}, about {{test_series}}. The smallest slice we gate on, bills whose amount varies, still measures recall within {{slice_margin}}, 95 times in 100. That's its margin of error: how far the measured share may sit from the true one.

The margin treats each series as separate, but one person's series move together, so the true margin is somewhat wider. The gate compares the model and the rule on the same series, so their gap is steadier than either alone. Yearly series are too few to gate on, so they're reported, not gated.

The model beats the rule overall and in every slice. Its weakest slice is bills whose amount varies, like Nadia's power bill. It finds 60% of those the judges marked, where the rule found almost none.

Judging is slow and costly. So the test fifth is refreshed a slice at a time, and its people are kept out of training for good. Nothing is tuned on it: a release only reads its gate.

Why only 60% of bills? The three training fifths hold about {{judged_train_bills}} like it. But people send about {{answers_month}}, and almost none is about such a bill, since such bills are rarely shown. So bills that vary are a tiny share of what the trees learn from.

## Step 11: Learn about the series we never showed {#blind-spot}

Nadia's power bill scores 0.62, under the default line, so it isn't shown to her. Most people keep the default, so bills like it are rarely shown or answered. They score low because few answered them, and few answered them because they scored low.

{{figure: loop@gap}}

> Think first: The power bill is never shown. Which row of next month's training table says it is a bill?

None does. That's **selection bias**: learning only from the cases our own choices let us see. More data won't fix it. It brings more answers to shown series, and still none to unshown ones.

| Option | Verdict |
|---|---|
| Count every unshown candidate as a no | Breaks: the power bill is taught as a no, and scores lower next time |
| Weigh the judged rows more | Works at a cost: fair rows, but only about {{judged_train_bills}}, so weighted up, a few odd ones swing the model |
| Judge many more histories by hand | Works at a cost: fair, but every thousand people is another share of {{annotation_hours}}, and slow |
| Show a few under the line at random, and save the chance | Our pick |

So show a few anyway. Once a month, each candidate between {{cut_more}} and the line is shown with chance {{random_pct}}, marked "Is this a regular bill?". It sends no warning, and stays out of the total until confirmed.

{{figure: loop}}

The draw's chance is saved with the series, because it gives the answer its weight. At this chance, one drawn series stands for {{slice_weight}} in training and in the tests: itself, and the ones like it that weren't drawn.

That holds for the draw, not for who answers. Only {{answer_pct}} of shown series get an answer, and people who answer may differ from those who don't. So each month the weighted answers are checked against the judged histories in the same band, and any gap is reported beside every test.

The draw must be chance alone. Showing the likeliest ones below the line would teach us about those, and nothing about the rest. And nobody could say what share each answer stands for.

On 23 June the draw shows Nadia's power bill, with no warning. Nadia confirms it. The row is saved with its chance, and stands for {{slice_weight}} like it.

It's enough to matter. The draw brings {{slice_answers_month}}. Bills are a large share of what sits just under the line, so a month gives the next model thousands of answered bills.

Far below {{cut_more}}, the chance of being shown is zero. So only the judged histories speak for that part, and the reports say so.

A person sees at most one drawn item at a time.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Quilla's warning goes out on 11 July.

{{figure: flow-warn}}

Then Quilla's July charge arrives, and the list moves on to August.

{{figure: flow-charge}}

Each week, the answers teach the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what a yes is and where the answers come from, not on the model itself. The hard parts are joining names, telling a commitment from a habit, and the series nobody ever sees. Here's one way to use 44 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the app does with the list, which charges count, what a wrong warning costs |
| 10 | Steps 1 to 3: a rule, merchants, the schedule through late days and price rises |
| 10 | Steps 4 to 6: who says what's recurring, the model, the reasons on each card |
| 9 | Steps 7 to 9: warnings that come true, the person's line, a chance that means something |
| 9 | Steps 10 and 11: a fair test, and the series we never showed |

Say early that people only answer about what we show them, even if you fix it at the end.

Expect a push on a processor's prefix, a price rise for everyone, a person with a few weeks of history, or a new model's release. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a rule, and let Nadia's half year break each design in turn.

1. Nothing to learn from yet: flag three alike charges under one bank name.
2. Quilla under three names: map names to merchants, the alias table first, a learned match above a high bar.
3. A late charge and a price rise: a window on the date, and a band that moves after a lasting step.
4. A coffee more regular than rent: let people and judges say what's recurring.
5. No rule tells the bill from the habit: boosted trees on a row of signs.
6. A number nobody can check: the facts, then the two signs that pushed hardest.
7. A gym warned about after it was cancelled: ask whether the next charge will come.
8. People differ: a line on the chance, set from the costs, moved by the person.
9. A chance that promised too much: correct it on judged people who trained nothing.
10. Answers chosen by the rule: test on judged histories, split by person, slice by slice.
11. Bills never shown: show a few at random below the line, and save the chance.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a new charge arrives {#one-charge}

A new charge should reach the list within minutes, without waiting for the night. So when a charge posts, only its merchant's group is searched again.

{{figure: refresh}}

That takes about {{incr_ms}}. At the busiest hour, all the new charges together need {{incr_cores_peak}}. The nightly pass over everyone, for signs that depend on time, needs {{cores_grouped}}.

A pending charge waits until it posts, since its amount can still change. A refund or a duplicate the bank sent twice is dropped before the search, by its transaction id.

The app reads the list from the series store, so it opens within {{latency_budget}}. Nothing is computed while Nadia waits.

The transaction log is the source of truth. If the series store is lost, the nightly pass rebuilds it from the log. When the model is down, the rule from step 1 decides, on merchants from the alias table alone, and each card says "found by rule".

### One bank name, many merchants {#shared-names}

A payment processor prints its own prefix for thousands of merchants. `PYMT*QUILLA` was one. Grouped by the prefix alone, a streaming plan, a yoga class and a bookshop become one merchant.

{{figure: processor}}

So a known prefix is split by the text after the star, and then by price. A merchant that bills two plans on one day splits by price the same way, into two series. A wrong alias spreads to everyone who pays that name, so each entry keeps its evidence, who added it and why. The table has an owner.

Each day we count unmatched names by bank. A jump at one bank points at a new prefix.

### When names and prices change for everyone {#drift}

Merchants change the names they print. When one does, the unmatched share for that name jumps on the first day. We see it before any answer arrives, and long before a model would.

A price rise for everyone shows in the bands. The first charge at the new price is held, and the next-charge chance dips for a month. The second charge moves the band.

{{figure: price-rise}}

The line stays where it is, since the costs didn't change. The total moves with the new price once the band does.

If a bank's feed goes quiet, its windows close with no charge. Those aren't misses. They're marked unknown, its warnings pause, and no next-charge answer is written until the feed is back.

### Bringing in a new model {#release}

A weekly retrain with the same signs takes the routine path. It passes the gate, then scores beside the live model for a week without showing anything. That week can't show whether its warnings come true, since they settle later. It reads how often the two disagree and whether scores drift, and if the guardrails hold, it reaches everyone.

{{figure: ladder}}

A new sign, a new kind of answer or a new screen is a bigger bet. It needs an experiment. People are split by a stable hash of their id, so a person always sees the same arm.

The main measure is the share of shown series dismissed as "not recurring". Showing fewer, safer series lowers it too, so it's read beside recall on the judged test. The guardrails are muted warnings, complaints and empty lists. Warnings settle {{next_answer_wait}} after their charge, so they're read once the arms have stopped.

### A person with only a few weeks of history {#short-history}

Someone who linked their bank last week has one or two charges per merchant. That can't show a period. So the merchant sign carries the score, and the card says "maybe recurring".

A yearly charge is seen at most a couple of times in {{history_months}}. It leans on the merchant sign and on the judges, who see a yearly series by its merchant.

The list grows as charges arrive, one merchant at a time.

### Judges who disagree, and private data {#judges}

How often two judges agree is reported beside every test, since no model can beat it.

Judges see histories from people who agreed to it, with names of people and accounts masked. Transactions are kept only as long as the list needs them, {{history_months}}.
