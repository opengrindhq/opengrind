## The question {#question}

Design an ML system that estimates the chance a loan applicant will repay, to help a lender decide whether to approve a loan and at what rate. Decisions affect people's finances, must be explained to regulators, and must follow lending rules for every applicant.

The interviewer wants the goal and the loss to limit, the data you would allow, and how to train on past loans whose outcomes are incomplete. They also want to know how you'd test that decisions are fair and the chances are true, and how decisions are served and watched.

{{figure: question}}

We'll follow three people. One morning a little over a year ago, each asked the lender for the same loan, to be repaid monthly over a year.

Rosa has had credit for fifteen years, and uses about a third of her card limits. Ines has a twelve-year credit file with no missed payment. But her card use tripled in the last two months, and her pay stopped arriving five weeks ago.

Kofi moved to the country two years ago, and works as a nurse. His pay has arrived every two weeks since then. But his credit file, the record a credit bureau keeps of someone's loans and cards, is only eight months old.

The lender approved Rosa and Ines, and declined Kofi. Rosa was late once, and repaid in full. Ines paid once, then stopped.

Nobody knows what Kofi would have done. This year he applies again.

We'll replay that morning past each design in turn, and watch who is approved, at what rate, and why.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can the system answer? | Approve at a rate, or decline. The rate follows the risk, up to a cap of {{rate_cap_pct}} a year that the law and the lender set. |
| How many applications, and how fast? | About {{applications_per_day}}. The applicant waits at most {{decision_s}}. A credit report costs {{bureau_cost}} and can take {{bureau_s}}. |
| How many are approved, and how many go bad? | About {{approval_pct}} are approved. About {{bad_loan_pct}} of approved loans go bad within the year. |
| When do we know a loan went bad? | Repayments are seen monthly, and a loan runs a year. Exactly what counts as bad is yours to say. |
| What does a bad loan cost? | A loan is about {{loan_amount}}. When a borrower stops paying, the lender loses about {{lgd_pct}} of it. Money costs the lender {{cost_funds_pct}} a year. |
| What data can we use? | The application form, a paid credit report, bank account data the applicant shares with consent, and our own history with returning customers. Protected traits, and close stand-ins for them, are banned. |
| Must a decline be explained? | Yes. Every decline gets its main reasons, in words a customer can read, with a notice. A regulator may ask about any decision years later. |
| Can we test on real applicants? | Yes, with a cap on the extra loss a test may cause. |

So we build a service that answers every application in time, with a rate or a decline. It learns from how past loans were repaid, and replaces its own model safely.

What does doing well mean? Losing less isn't enough alone: declining everyone loses nothing. We want fewer losses on the loans we make, without turning away people who would repay, as {{fig:goal}} shows.

{{figure: goal}}

Three promises sit beside that. An answer comes in time, and never a decline only because a data source is down. The chance a loan goes bad is a real chance, because the rate is built from it. And every decision can be explained years later, from exactly what it used.

We leave out collecting on loans that went bad, and moving the money. A fraud service already exists, and we call it. How the credit bureau builds its report, and the legal wording of a notice, are someone else's.

## The numbers that matter {#numbers}

Three numbers shape this design.

**{{approval_pct}} are approved.** So six applicants in ten are declined, and never repay or fail to repay with us. Most applicants never get an outcome at all, as {{fig:a-day}} shows.

{{figure: a-day}}

**{{label_days}} for a loan to end.** A loan shows how it ends only after its year. So the newest outcome we can learn from is a year old.

**{{margin_lost_pct}} of the margin, for each point.** If the chance under a rate is one point too low, the lender loses that share of its margin on the loan. So the chance must be the right size, not only in the right order.

{{all-numbers}}

## Step 1: Say which loans went bad {#bad-loan}

The lender wants to lose less on the loans it makes, without approving fewer people who repay. A model learns from past loans marked good or bad. But nobody has said what bad means.

> Think first: Rosa was 35 days late once, then repaid everything. Was her loan bad?

Look at the two approved loans month by month, in {{fig:two-loans}}. Rosa paid her third payment 35 days late, then caught up and paid every month.

Ines paid in month 1, then nothing. By month 5 she was 90 days past due, which means three payments behind. In month 8 the lender wrote the loan off: it gave up on being repaid.

{{figure: two-loans@months}}

What should the label be? A label is the answer we give a past loan, for a model to learn from.

| Option | Verdict |
|---|---|
| Ever late counts as bad | Breaks: Rosa was late once and repaid every dollar, so the model learns to turn away people who cost nothing |
| The old underwriters' decision is the label | Breaks: the model learns to copy old habits, and never how a loan really went |
| Only a write-off counts | Works at a cost: it's the true loss, but it comes months after the borrower stopped, and it moves when collections change their rules |
| 90 days past due or written off, within a year | Our pick |

We call a loan a **default**: a loan that reached 90 days past due, or was written off, within its year. That's the loss the lender wants to limit. A payment a few weeks late that is then made up costs the lender almost nothing, so it isn't a default.

{{figure: two-loans}}

So ever-late calls Rosa bad, and ours calls her good. Both labels call Ines bad. Kofi was declined, so he has no label at all.

The price is time. The label needs the loan's whole year, {{label_days}}. A few loans that pass 90 days are later made good, and hardship plans need their own rule.

Every loan made a year ago now has a label. What is the simplest thing that can learn from them?

## Step 2: Start from a points table {#points-table}

Applications arrive today, and we have a year of labelled loans. Before anything clever, what can score an applicant in a way anyone can read?

> Think first: We have a year of labelled loans and no model. What can answer today's applicants?

A points table. Each sign about the applicant is cut into ranges, such as a credit file under two years, and each range earns points. The points add up to a total, and one line fitted on last year's loans turns the total into a chance of default. Higher points mean safer.

The standard name is a **scorecard**: a table that gives points for each range of each sign, and adds them up. The decision service, the program that answers each application, reads it.

Above a cutoff, set so that about {{approval_pct}} are approved, a loan is approved at one rate for everyone. Below it, the applicant is declined. Every point can be read, so a decline explains itself.

Replay the morning, in {{fig:points}}. The table gives Rosa {{rosa_pd}}: her long file and low card use clear the cutoff. Ines gets {{ines_pd}}, and her twelve clean years clear it too. The table has no range for pay that stopped, and her card use costs her only a few points.

{{figure: points}}

Kofi's file is eight months old, and that range earns few points. He gets {{kofi_pd}}, falls short of the cutoff, and is declined.

The points table stays to the end of this design. It's the bar every later model must beat, and it answers when a model is down.

But a table adds one sign at a time. It can't see that steady pay makes a thin file safe. And it gives everyone the same rate, so Rosa and Ines got the same yes at the same price. One of them didn't pay.

## Step 3: Turn a chance into a rate {#price}

Rosa and Ines pay the same rate, though one is riskier. The lender wants the rate to follow the risk, and a decline only where no allowed rate pays.

> Think first: How does a chance of default become a rate, and who decides when the cost of money changes?

A loan that may go bad must earn back what it's likely to lose. That's its **expected loss**: the chance it goes bad, times the share of it the lender then loses. Here that share is {{lgd_pct}}.

So the rate has three parts: the cost of money, {{cost_funds_pct}}, the expected loss, and a margin, {{margin_pct}}. {{fig:rate-parts}} splits Ines's and Kofi's rates into them.

{{figure: rate-parts@parts}}

The points table gives Rosa {{rosa_pd}}. Seven tenths of that, plus money and margin, makes her rate {{rosa_rate}}.

Kofi's {{kofi_pd}} would need {{kofi_rate}}.

That's above the cap, {{rate_cap_pct}}. No rate the law allows pays for Kofi's risk, so he is declined.

{{figure: rate-parts}}

The cap now replaces the cutoff. Any chance above {{max_pd}} can't be priced under it, and is declined.

| Option | Verdict |
|---|---|
| Keep one cutoff and one rate | Breaks: safe borrowers pay for risky ones, and a riskier loan that would pay at a higher rate is declined |
| Train the model to predict the rate | Works at a cost: it can learn a price, but the costs hide inside training. A dearer cost of money means a new model, and nobody can check how a rate was made |
| A chance from the model, and a rate from a table of costs | Our pick |

The costs live in a policy table, kept apart from the model. It holds the cost of money, the margin, the share lost, the cap and the hard rules, with a version for each change. When money costs more, people edit the table, and the model stays as it is.

The rate is only as good as the chance under it. A chance one point too low costs {{margin_lost_pct}} of the margin on that loan.

And Ines is priced at {{ines_rate}}, just above Rosa. She's the one who didn't pay.

## Step 4: Weigh the signs together {#trees}

The table gave Ines {{ines_pd}}, and she went bad. It gave Kofi {{kofi_pd}}.

Each case is a mix. Ines has a clean file, but card use that tripled and pay that stopped. Kofi has a thin file, but pay every two weeks for two years.

> Think first: Ines and Kofi are each a mix of good and bad signs. What kind of model weighs a mix?

A table adds signs one at a time. It can't say that a thin file beside steady pay is safe, while a thin file alone is not. A model that learns from the signs together can.

| Option | Verdict |
|---|---|
| Add more ranges to the points table | Breaks: more ranges of one sign still miss what two signs mean together |
| Write the mixes into the points table by hand | Works at a cost: readable, but someone has to find every mix, and the next one is missed |
| A neural network over each account's transactions | Works at a cost: it can read patterns over time, but on rows like these it gains little, and it is harder to explain and to turn into a chance. It must beat the trees first |
| Boosted trees with one-way limits | Our pick |

Boosted trees are many small decision trees. Each one is added to fix what the ones before got wrong, and their answers add up to one score. They read the credit report, the form, and the bank account data shared with consent. They take missing values in their stride, and score in a few milliseconds.

Where the direction is known, we hold it. More missed payments can never lower the risk, and more income can never raise it. That's a **monotonic constraint**: a one-way limit, so more of a sign can only ever push the risk one way. It costs a little accuracy, and it means no decline can ever rest on "too few missed payments".

Rank the morning again, safest first, in {{fig:two-ways}}. The table says Rosa, Ines, Kofi. The trees say Rosa, then Kofi at {{kofi_tree_pd}}, then Ines at {{ines_tree_pd}}.

{{figure: two-ways}}

Ines's stopped pay and climbing card use now count against her. Kofi's steady pay counts for him. At these chances the trees would approve Kofi and decline Ines.

There are no points to read any more, so a decline will need another way to explain itself. But first, a warning sign. Tested on last year's loans, the trees find nearly every default the table missed. That's too good.

## Step 5: Train on what the decision saw {#served-values}

In the test, Ines's row shows three missed payments and card use near her limit. On the morning she applied, she had missed none. Those three are the payments she missed on our own loan.

> Think first: The trees catch nearly every default in the test. What should you suspect?

The test rows were built from today's report and account tables. So they hold what happened after the decision, the outcome included. A model that learns from them learns to read the answer, as {{fig:ines-row}} shows.

{{figure: ines-row@rebuilt}}

That's **data leakage**: training rows that hold facts the decision could not have known. Nothing fails, and the test looks wonderful. The model is only far worse live than its test says.

Dropping the missed-payments sign won't fix it. It's one of the best honest signs, and other signs carry the same leak. What's wrong is the day each value was read.

So build every row from what the decision saw. For past loans, we work the signs out again from the credit report and bank data saved that morning, with the same code the decision service runs.

{{figure: ines-row}}

From now on, the decision service writes the signs it used into the decision's record. It keeps them under the application id, with a mark for any that were missing. It also keeps the version of the report and of each sign. Repayments join that record later by the same id.

Ways of counting can drift apart too. So a daily job works a sample of signs out again from the saved reports, and compares.

On honest rows the trees still put Ines at {{ines_tree_pd}} and Kofi at {{kofi_tree_pd}}, since their signs were there that morning. The test still beats the table, and is far from perfect now.

Every decision keeps a bigger record. And a new sign has no past values. It's logged for a while before it trains, or worked out from saved reports where they hold it.

At {{ines_tree_pd}}, above {{max_pd}}, the trees decline Ines. The law says she must be told why.

## Step 6: Explain every decline {#reasons}

The trees decline Ines. She must get the main reasons in words she can read, with a notice, and a regulator may ask years later. But the trees have no points to read.

> Think first: The trees decline Ines and she asks why. What does she get, and where does it come from?

The model's most important signs overall won't do. They're the same for everyone, so they say nothing about Ines. And going back to the points table gives reasons for free, but prices Ines as safe again.

Instead, for each decision, work out how far each sign moved this applicant's score from the average applicant's. Standard methods split a score from trees this way, and they're quick. The largest pushes towards decline become her reasons.

{{figure: pushes@pushes}}

Ines's score starts at the average. Pay that stopped pushes it up most. Card use that tripled pushes it up next. Her long, clean file pulls it down, but not by enough.

Each reason comes from a fixed list of plain sentences. That's a **reason code**: one of a fixed list of plain sentences that says why a loan was declined. The reasons are stored in the decision's record with the model's version, and the notice uses the same words.

{{figure: pushes}}

The one-way limits help here too. A push can only follow its sign's direction, so a reason can never say "too few missed payments".

A push explains the model's sum, not what caused anything. And two signs that move together share the credit, so the top reason can flip between two people who look alike. Go deeper shows how to keep them steady.

Ines is declined at {{ines_tree_pd}}, and Rosa is priced on the trees' chance too. Is a chance from the trees a true chance?

## Step 7: Make the score a chance the rate can trust {#calibrated}

The trees give Rosa {{rosa_tree_pd}}. Of later loans the trees scored like her, {{seen_pct}} went bad. Priced on the trees, each such loan earns {{rosa_short}} a year too little, most of its margin.

> Think first: The trees say {{rosa_tree_pd}} for Rosa. How would you know whether that is true?

Not from how well the trees rank. A perfect order can still be too low everywhere, and the rate is built from the size. Trees put scores in the right order, but the size is off, by different amounts at different scores. And these trees learned from a calmer year.

So check the size. Sort later loans, ones the trees never trained on, by score into bands. In each band, compare what the trees said with the share that really went bad, as {{fig:said-seen}} does.

{{figure: said-seen@said}}

In Rosa's band the trees said {{rosa_tree_pd}}, and {{seen_pct}} went bad. Kofi's and Ines's bands are off too, by other amounts.

{{figure: said-seen}}

The fix is a map from score to the share that really went bad, fitted on those later loans. It only ever rises, so a higher score never maps to a lower chance. That's **calibration**: making a score match how often the thing really happens.

Retraining until the average chance matches the average rate isn't enough. An average can be right while the low bands are too low and the high ones too high. So we check the map band by band, and later group by group.

The map sends Rosa's score to {{seen_pct}}, and the policy table prices her on that. Ines's band went bad even more often than the trees said, so after the map she is still above {{max_pd}}, and declined. Kofi's band moves up a little, and stays far below the line.

From now on, the chance is the mapped score. The order of the applicants never changes, only what the number means.

The check needs later loans whose year is over. So the map is a year old too, and anything that changed since, the trees and the map can't see.

## Step 8: Learn before the year is out {#early-flag}

Training and the map both wait {{label_days}} for a label. So the newest loan we learn from was made a year ago. If the economy has turned since, the model hears last.

> Think first: A loan is two months old and paid so far. Can it train the model?

Not as a good loan. Its outcome isn't known yet, so calling it good teaches the model that young loans are safe. An outcome not known yet, because the loan is too young, is called **censoring**.

| Option | Verdict |
|---|---|
| Count young loans with no default yet as good | Breaks: the newest loans look safest, so the model learns that being new means being safe |
| Wait for every loan's whole year | Works at a cost: honest, but always a year behind |
| Train on the early flag alone | Works at a cost: fast, but it misses {{late_share_pct}} of defaults, the ones after month six, and prices too low |
| Two parts, chained: early, then late given clean | Our pick |

Split the label in two. The early part asks: was the loan 90 days past due within six months? It's final after {{proxy_days}}, so it trains on loans that young.

The late part asks: did a loan that was clean at six months go bad before its year was out? It trains only on loans whose year is over. {{fig:two-parts}} shows which loans can train which part.

{{figure: two-parts@ages}}

So now there are two sets of trees, each with its own map. The chance of default is the early chance, plus the chance of passing it times the late chance. A loan too young for a part is left out of that part, never called good.

{{figure: two-parts}}

Why multiply, rather than add the two chances? The late chance is only for loans that passed the early flag.

Take 1,000 approved loans. {{early_per_1000}} trip the early flag. Of the rest, {{late_per_1000}} go bad later, so {{bad_per_1000}} in all, {{bad_loan_pct}}.

Ines tripped the flag in month 5, so her row is labelled at six months, half a year sooner. Rosa's 35 days late don't trip it, so she waits for the late part.

The late part still learns from loans a year old. In a downturn, loans that look clean at six months fail later. So it's refit every quarter, and watched.

And every row we can learn from, early or late, is a loan we made. Kofi has none.

## Step 9: Learn about the people we turned down {#declined}

Every design so far leaves Kofi's outcome blank. So does every decline: {{declined_per_day}}. The trees learned about thin files only from the few the old table approved, the ones with something else that won points.

> Think first: Kofi was declined. Which row of next year's training data says whether he would have repaid?

None does. More loans won't help: they're more of the people we approve, and still none we decline. Learning how the declined would have repaid is called **reject inference**.

{{figure: unknowns@gap}}

| Option | Verdict |
|---|---|
| Count every decline as a default | Breaks: the model is told the old line was always right, so it never moves |
| Guess each decline's outcome with the model | Works at a cost: it only repeats what the model already believes. It's useful to check how much the answer could move, never as evidence |
| Use loans the declined took from other lenders, from their credit report | Works at a cost: a real outcome, but on another lender's price and product. A weak signal, reported apart |
| Approve a few at random in a band, and save the chance | Our pick |

So approve a few declines anyway. Take a band of applicants just past the line, {{band_share_pct}} of all applicants. A random draw approves {{band_draw_pct}} of them, at the capped rate, and saves that chance with the decision.

{{figure: unknowns}}

These loans get outcomes like any other. Each such row stands for {{band_weight}}, one over its chance, so it counts that much in training and in every test.

The draw must be chance alone. Approving the declines that look safest would teach us only about those, and nobody would know what share each row stands for. The draw never overrides a hard rule. And it stops for the day if its money at risk reaches a limit the business agreed.

Is it enough? It comes to {{band_per_day}}, or {{band_per_year}} a year. About {{band_bad_year}} of them go bad once their year is up.

Thin files are a quarter of them, {{thin_rows_year}}, enough to compare with the rest in the next step.

We lend where we expect losses, on purpose. That's {{band_loss_share}} of what bad loans cost already, before the interest these borrowers pay. Some drawn applicants never sign, which changes the weights; Go deeper covers it.

It's slow too: the first full answers take a year. And far past the band, where the chance of approval is zero, we still know nothing, and the reports say so.

A year on, the band has answers. Thin files went bad far less than the model said.

## Step 10: Treat equal risk alike {#equal-risk}

In the band, the model said about {{band_bad_pct}} for everyone, and on average that held. But thin files went bad {{thin_seen_pct}} of the time, the rest {{rest_seen_pct}}.

> Think first: Two groups get the same chance from the model and repay differently. What do you measure, and what happens next?

Short files are far more common among people who moved to the country recently, like Kofi. The model overstates their risk, so it overcharges or declines them. File age never names anyone's origin, yet it can stand in for national origin, which lending law protects.

{{figure: same-band@said}}

That's **disparate impact**: a rule that never names a group, yet harms it more than its risk explains. Leaving protected traits out of the model doesn't prevent it.

| Option | Verdict |
|---|---|
| Leave protected traits out, and trust the rest | Breaks: a stand-in such as file age keeps the gap, and nobody sees it |
| Drop every sign that differs by group | Breaks: almost every sign differs by group, and the model is left with nothing |
| Force equal approval rates by group | Breaks: it treats people of the same risk differently by group, which lending law may forbid, and can widen the gap at equal risk |
| Measure at equal risk, and search for a fairer model at similar loss | Our pick |

So test, never assume. Where the law allows, group data is gathered or estimated, held apart from the model, and used only for testing.

{{figure: same-band}}

For every new model, and each month on live decisions, the checks compare groups two ways. How often is each group approved? And at the same chance, how often does each really go bad? The same weights count the band's rows here as in training.

A gap at equal risk stops a release. Then we look for a change that closes it at about the same loss. Here that's a cap on how much file age can push, while steady pay in the bank data carries more weight.

Legal reviews every new sign before it's used. Group data is sensitive and often estimated, small groups give noisy rates, and two fairness measures can disagree. Go deeper covers the last one.

The candidate with file age capped wins on old loans. Do we switch everyone to it?

## Step 11: Replace the model safely {#release}

The candidate loses no more on last year's loans, and approves more thin files. But those loans were picked by the old policy. The new model approves people they say nothing about.

> Think first: The new model wins on old loans. What could still go wrong, and how long before you know?

Climb a ladder of gates, as in {{fig:gates}}. Each one sees something the last couldn't.

{{figure: gates@old}}

1. Old loans. Test on a later month the candidate never trained on, with {{offline_flags}}, and the band's rows at their weight. Check it by group.
2. A shadow run. It scores every live application beside the live model, and changes nothing. So approvals, rates, reasons and missing signs can be compared, group by group, before anyone meets it.
3. A live test. The candidate answers {{test_pct}} of applicants, picked by a hash of the applicant id, a fixed number worked out from it. So a person who applies twice meets the same model. The rest stay on the live model.

{{figure: gates}}

This is a **champion-challenger test**: a new model answering a share of applicants beside the live one, compared on outcomes. It stops if its losses, judged by the live model's chances, reach the cap on test losses. It also stops if a guardrail breaks: approval rate, missed first payments, complaints, or a gap between groups.

After {{experiment_days}}, the candidate has made {{test_loans}}.

Approvals, rates and complaints can be read at once. Losses can't. No loan in the test can be 90 days past due for months, and its early flag is final only six months on.

So the wait stops a two-week test, not its size. Once the flags are final, a gap as small as {{min_gap}} in their rate shows.

A routine refresh, with the same signs, needs only the old loans, the shadow run and a slow climb to everyone, with a small share kept on the live model. A new sign, label or policy keeps its {{test_pct}} until the early flags of both arms are in.

Once live, the checks keep watching. Each month's early flags are compared with what the model said for those loans. The mix of scores is watched every day, because it moves before any label can.

The live model and the candidate run side by side for months, and a better model waits. That's the price of lending on a guess that takes a year to check.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, Kofi applies again, a little over a year later.

{{figure: flow-decide}}

Then his loan teaches the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the label, the chance and the people you never see repay, not on the model itself. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: a rate or a decline, the cap, what a bad loan costs, when the truth arrives |
| 10 | Steps 1 to 3: the label, the points table, a rate from a chance |
| 12 | Steps 4 to 7: trees, honest rows, reasons, a real chance |
| 9 | Steps 8 and 9: an early label, and the people we declined |
| 8 | Steps 10 and 11: equal risk, and a safe release |

Say early that a declined applicant never gets an outcome, even if you only fix it near the end.

Expect a push on a credit report that's late, on paying for reports, on a downturn, or on two fairness measures that disagree. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We replayed one morning, and let Rosa, Ines and Kofi break each design in turn.

1. No label: a default is 90 days past due or written off, within the year.
2. No model: a points table, the bar and the fallback.
3. One rate for all: a rate from the chance, the cost of money and a margin, under a cap.
4. A mix of signs: boosted trees, with one-way limits.
5. A test that's too good: train on what the decision saw.
6. A decline the trees can't explain: each sign's push, in fixed plain words.
7. A chance that's the wrong size: a map from score to what really happened.
8. A label that takes a year: an early part and a late part, chained.
9. Declines nobody hears about: approve a few at random in a band, and save the chance.
10. A stand-in for a group: test at equal risk, and cap what the stand-in can do.
11. A new model: old loans, a shadow run, then a share of applicants, and wait for the flags.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When the credit report is late {#late-report}

The applicant waits {{decision_s}}. The report may take up to {{bureau_s}}, and the bank data is read beside it. That leaves {{spare_s}} for the rules, the model, the save and the network.

{{figure: timeout}}

A report that doesn't come in time means "pending" and a retry, never a decline. An outage says nothing about the person. The applicant sees that their answer is on its way.

If the trees are down, the points table answers, and the record says so. A sign that's missing is marked as missing, never set to zero. Zero missed payments would read as a good sign.

The same application sent twice carries the same application id. The service finds the saved answer and gives it again, and buys no second report.

### Paying for a report only when needed {#first-pass}

A report costs {{bureau_cost}}, and every application would buy one. But some applications fail on the form alone: an amount far beyond the income given, say.

{{figure: funnel}}

So a cheap pass on the form runs first. It declines {{first_pass_pct}} before any report is bought: {{pulls_saved}}, or {{pull_savings}}. It's trained on past applications whose report and outcome we have.

Its declines get reasons like any other, and sit in the fairness checks. A small random share of them still gets a report, so its misses can be measured.

### When the economy turns {#downturn}

The first thing to move needs no label: the mix of scores. If many more applicants land in the risky bands this week, something outside has changed.

Next come the early flags. Group loans by the month they were approved, and compare their flags so far with what the model said, as {{fig:cohorts}} does.

{{figure: cohorts}}

When a month runs above what was said, the map is fitted again sooner, on the newest loans with an early flag. The late part is refit too. And people tighten the policy table: a higher margin, or a lower line. The model isn't retrained in a panic.

The band keeps running within its limit. In a downturn, it's the only way to learn what the new line costs.

### Offers nobody signs {#unsigned}

Some applicants approved in the band never sign the loan. So the band's loans are the people who chose to borrow at that rate.

The weight then needs both chances: one over the chance of approval, times a modelled chance of signing. A dearer rate changes who signs, so that chance is worked out at the rate offered.

### When two signs share the credit {#shared-credit}

Card use and card balances move together. Between two people who look alike, the top reason can swap from one to the other, which looks arbitrary to a regulator.

So signs that move together are added into one reason before ranking, such as "your card balances are near the limit". Then we check that near-identical applicants get the same reasons.

### When two fairness measures disagree {#measures-disagree}

A candidate may narrow the gap in approvals between groups, and widen the gap at equal risk. Both can't be closed at once in general.

Both are reported. A named owner, with legal advice, decides, and the choice and its numbers are written down.

### When money costs more {#dearer-money}

The cost of money in the policy table rises. Every rate rises with it. The line, now {{max_pd}}, falls, so the riskiest applicants drop past the cap.

That's a change to the policy table, not the model. It's tried on a recent month of applications, checked by group, and shipped as a test. No model is retrained.

### Versions, consent and old decisions {#records}

Each record holds the versions of the report, each sign, the model and the policy table. When the bureau changes how it counts something, decisions split cleanly by version.

When an applicant withdraws consent, their bank data and the rows built from it are removed. Records are kept for as long as a regulator may ask.
