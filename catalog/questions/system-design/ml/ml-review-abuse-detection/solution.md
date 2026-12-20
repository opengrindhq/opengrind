## The question {#question}

Design a system that finds fake and abusive product reviews on a marketplace: reviews bought from paid groups, and sellers praising their own products. It must not hurt honest reviews, and it has to keep up when sellers change their tricks.

{{figure: question}}

We'll follow one product page. Dev sells a desk lamp, listed on Monday. He pays a review group of about forty people. They buy a product, post five stars, and are paid back outside the marketplace.

Eight of them review the lamp on Tuesday and Wednesday. Two write from accounts made three weeks ago, and six from their own accounts, years old. On Tuesday Dev adds five stars himself, from a second account he made on Monday, on the phone he runs his shop from.

Then come the honest buyers. On Wednesday Leo, new to the marketplace, gives five stars to his first purchase: "bright, and it folds flat". On Thursday Ana gives two: "it flickers, and the base gets hot". On Friday two more buyers give three and four.

So the page holds thirteen reviews: nine fake at five stars, and four honest. It shows {{rating_shown}}, while the honest buyers alone give {{rating_honest}}. We'll run every design on this page, and judge it by two things anyone can check: the rating it shows, and which honest reviews it hurt.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as abuse, and what never does? | A review written for pay or a trade, by the seller, or by someone tied to them. A harsh review from a real buyer is never abuse. |
| What can we do with a review? | Publish it, count it for less in the product's rating, keep it out of the rating while a person looks, or hide it. Banning accounts is another team's job. |
| How many reviews, and how fast? | About {{reviews_per_day}}. Each needs a first decision within {{submit_budget}} of being posted. Work across many reviews can run in the background. |
| Who can look at a review? | Investigators close about {{investigator_cases}}. They see what buyers can't: the account's purchases, devices, payments and other reviews. |
| What do we know about past reviews? | Verdicts on the cases a few hand-written rules sent to investigators. Buyers can also report a review. |
| Which mistake is worse? | Taking down an honest review. At most {{wrong_cap_pct}} of honest reviews may be held out of the rating or hidden by mistake. |
| How much abuse is there? | When reviews are checked at random, about {{abuse_pct}} turn out abusive. |
| Can we run experiments? | Yes, on a share of products. |

So we build a service that decides on every review when it's posted, and again when we learn more about it. It must catch paid groups and sellers' own reviews, though each review alone may look honest. It must keep honest reviews up, and know how many it hurt. And it has to keep up with groups that change their habits, and replace its own model safely.

What does doing well mean? Removing abuse alone isn't the goal: hiding every review removes it all. Success is a rating buyers can trust, so we count two things together, as {{fig:goal}} shows.

{{figure: goal@live}}

The first is how much of each rating comes from abusive reviews. The second is how many honest reviews we held or hid, kept under the cap.

Two promises sit beside them. A first decision comes in time, and a group is found within hours. And every hold or hide has a reason its writer can appeal.

We leave out banning accounts and sellers, counterfeit products and fake sales. The investigators' own tools are someone else's too. We decide what reaches them.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{review_share}} of reviews can be judged by a person.** That's all the investigators can close. Verdicts are scarce, and somebody chooses which reviews get one.

**{{audit_positives_per_day}} found by a fair random sample.** A random sample is the only honest way to measure, and it finds this few abusive reviews a day. So every test pools weeks.

**{{all_pair_cores}} to compare every pair.** Groups show only in what reviews share. Comparing each new review with every review of the last two weeks takes that many cores, the processors that do the work, nearly all of them on strangers.

**{{wrong_cap_per_day}} honest reviews may be hurt.** That's the cap, as a count. Nobody reports these mistakes, so somebody has to count them on purpose.

**{{settle_days}} until a verdict rarely changes.** Appeals overturn verdicts, and groups found later turn honest ones abusive. Tests wait for this; training uses the newest answer.

{{all-numbers}}

## Step 1: Hide what buyers report {#reports}

The lamp page shows {{rating_shown}}, while its honest buyers give {{rating_honest}}. Nothing has been trained. But the marketplace already has a report button.

> Think first: Nothing has been trained. What can act on the lamp page today?

Start with what buyers already tell us. A review that ten different buyers report is hidden until someone looks. It needs no training, anyone can read why, and buyers are many, so reports come fast. The review service, which takes each review and keeps each product's rating, runs that rule.

{{figure: lamp-page@posted}}

Run it on the lamp page. Nobody reports the nine fakes. Their writers won't, and the buyers who read them can't tell: the fakes read well.

On Friday, thirty of the group report Ana's review, and it's hidden. The page now shows {{rating_reported}}. That's further from {{rating_honest}} than before, and the one honest warning on it is gone, as {{fig:lamp-page}} shows.

{{figure: lamp-page}}

This has a name: **brigading**, many accounts acting together to push a review down or up, such as reporting it in a crowd. A report says who is angry, not who is honest. A seller or a rival with a group of accounts decides what is hidden, and a group never reports itself.

A rule on accounts fares no better. "Hide five-star reviews from new accounts" would hide Leo and pass the six members with old accounts. We need a judgment that can't be voted into being, from someone who can see what buyers can't.

## Step 2: Ask investigators, and keep their verdicts {#verdicts}

Ana's honest review is hidden by thirty reports, and the nine fakes stand. Buyers see only the words and the stars. Somebody has to look at what lies behind them.

> Think first: Who should say that a review was abusive, and when is that answer final?

Let a person decide. An investigator sees the account's purchases, devices, payments and other reviews. Abusive means written for pay or a trade, by the seller or someone tied to them. Honest means nothing of the kind was found.

Reports stop hiding anything. A pile of them only asks for a look, so a review that's reported a lot reaches the queue, a list of cases waiting for a person. Today, the hand-written rules fill that queue too.

We treat each verdict as a **label**: the answer we give a past review, abusive or honest, for a model to learn from. Which answer should be the label?

| Option | Verdict |
|---|---|
| Reports are the label | Breaks: the group writes it, so Ana is taught as abusive |
| A review nobody complained about is honest | Breaks: the nine fakes drew no complaint, so they are taught as honest |
| An investigator's verdict, saved with its versions | Our pick |

Today's rule sends five-star reviews from accounts under a month old. Four lamp reviews go, as {{fig:four-cases}} shows.

{{figure: four-cases@sent}}

Dev's second account, made on the phone he runs his shop from: abusive. The two new group accounts: abusive, since the investigator sees each gave five stars to the same twenty products as other members. Leo, a first purchase tied to nobody: honest. And Ana's review is back up, since reports no longer hide.

{{figure: four-cases}}

Each verdict is saved under the review id, the one name a review keeps for life. A verdict can change. An appeal overturns it, or a group found next month turns an honest verdict abusive.

So each change is saved as a new version of the label, and the old one stays. Training uses the newest. The tests that come later wait {{settle_days}}, until verdicts rarely change.

The cost is scarcity. Investigators close {{investigator_cases}}, which is {{review_share}} of reviews, and each case takes time. So labels are few, and some come days late.

And every label came from a case a rule picked. The six members with old accounts were never sent, and have no label at all.

## Step 3: Send some reviews to investigators at random {#audit}

Put the verdicts so far in a table of labels, one row a review. Every abusive row is a new account, because the rules only ever send new accounts. Anything trained on it learns that a new account means abuse: it flags Leo, and passes the six with old accounts.

{{figure: by-account-age@cases}}

> Think first: Every abusive row in the table is a new account. Is a new account a sign of abuse, or of what the rules sent?

It's a sign of what the rules sent. That's **selection bias**: learning only from the cases our own rules or model chose to look at. More cases by the same rules don't help, since they bring more rows of the same kind and still no old account.

| Option | Verdict |
|---|---|
| Train on the rule cases alone | Breaks: the model learns the rules back, and the six old accounts never appear |
| Send the cases a model scores highest | Works at a cost: it finds more abuse today, but the table is still chosen, now by the model |
| A random draw, whatever the score, with its chance saved | Our pick |

So let chance pick a few cases. Every posted review has a {{audit_pct}} chance of going to investigators, whatever the rules or a model would say. The chance is saved with the review. These rows are the only ones nobody chose, so they show abuse the rules never looked for.

{{figure: by-account-age}}

Why save the chance? One drawn review speaks for all the reviews like it that weren't drawn, so it counts that many times. That's its row weight: one over its chance, here {{audit_weight}}. It counts that much in training and in every test.

Each lamp review has that same small chance, so the draw will most likely miss this page. It reaches pages like it. Over a month, the rows drawn from those pages include members of groups writing from old accounts, which the rule cases never held.

The draw finds {{audit_positives_per_day}}. That's too few to train on alone, so the rule cases stay in training, since they hold most of the abusive rows. Each carries a mark saying a rule sent it. A new review is always scored with the mark off, so the model leans less on what the rules picked. The random rows train at their row weight.

Old accounts are never sent by a rule, so their abuse is learned from the random rows alone, and slowly. Only the random rows measure. Pooled over weeks, they are enough to grade a model, which step 8 does.

It costs {{audit_per_day}} of the investigators' cases, and nearly all of them find an honest review. A rare habit gets few random rows. Still, the table now holds some abuse no rule looked for, and a model can learn from it.

## Step 4: Score each review as it is posted {#one-review}

About {{reviews_per_day}} are posted, and each needs a first decision within {{submit_budget}}. Investigators see only a sliver of them. Every other review needs an answer that no person gives.

> Think first: Leo's review and a group member's, from a six-year-old account, arrive the same day. Which one does the model hold?

Train a model on the labelled rows, and score every review when it's posted. It reads signals about one review:

- the account's age, its purchases, how fast it reviews and how many stars it usually gives
- whether the purchase is verified
- how many reviews the product got in the last hour, against its usual
- how it is written: its length against the product's other reviews, and phrases copied from other reviews

The model is **boosted trees**: many small decision trees whose answers add up, each added to fix the mistakes of those before it. They mix signals of different kinds, cope with a missing one, and answer in milliseconds. A model that reads the words alone would miss most of this group, since its members write their own words, and Leo's short praise reads like a fake.

The values the model used are saved with the decision, under the review id. So training later sees exactly what it saw. For now, a review scored above a cut is held out of the rating.

Run it on the lamp page. Dev's second account, a day old: held. The two new group accounts: held. Leo, a new account with one purchase and five stars: held, as {{fig:alone}} shows.

{{figure: alone}}

The six members with old accounts, long reviews and verified purchases: published. The page shows {{rating_one_review}}. Leo's signals are the ones most new-account fakes share, so he's held, and waits days for an investigator to clear him.

The cost: the model reads one review at a time, and knows nothing about who else wrote what. A trees model is also harder to read than a rule, so each decision keeps its main reasons. Leo and a member writing from a six-year-old account differ in nothing one review shows. What tells them apart?

## Step 5: Find accounts that review together {#groups}

The six members look like honest old customers, and Leo looks like a fake. What gives the members away is what else they reviewed. In the two weeks before the lamp, between them, they reviewed the same twenty products from fifteen sellers, all at five stars.

{{figure: eight-and-leo@lamp}}

> Think first: What do the six members share that Leo doesn't, and how do we find it without comparing every pair of reviews?

The obvious way is to compare each new review with every review of the last two weeks. That takes {{all_pair_cores}}, busy all day. That's not a price; it breaks.

The lamp page alone makes {{page_pairs}}: each review with every other, each pair counted once. Across the marketplace, almost every pair is two strangers who could never be a group.

So start from what two reviews have in common. Call it a key: on the lamp page, the lamp itself, or a phone two accounts both used. A card, an address and near-identical text are keys too. Two reviews that share a key within {{window_days}} are **candidate pairs**, the only pairs worth comparing.

Comparing a pair decides whether its two accounts link. One shared product isn't enough, or one popular product would join most of the marketplace. A pair links when its accounts share a device, a card, an address or near-identical text, or several products from different sellers. A group is a set of linked accounts, not everyone who shares a key.

| Option | Verdict |
|---|---|
| Compare each new review with every review of the last two weeks | Breaks: {{all_pair_cores}}, nearly all comparing strangers |
| Any shared key makes a group | Breaks: Leo shares the lamp with all eight, and flatmates share an address |
| Pairs from shared keys, linked only by enough in common, then a model scores each group | Our pick |

A group job runs every {{job_hours}}. It takes the reviews since its last run, finds their candidate pairs, compares each, and joins linked accounts into groups. Then a small trees model scores each group on what its accounts share, how close in time they post, their stars, and how new they are. It learns from groups investigators judged: those a random row falls into, and those sent as cases.

Comparing only these pairs takes about {{candidate_cores}}, averaged over the day. Each run must finish in its hours, so it needs more at its peak, and looking pairs up by key costs more than comparing them. A product with thousands of reviews an hour would still make too many pairs, so pairs per key are capped, as Go deeper explains.

Group scores go to a cache, a small fast store read while a review waits. Each new review reads its account's group score as one more signal. A group also goes to investigators as one case, not dozens.

Now the lamp. Leo shares only the lamp with the eight, one product, so his pairs with them never link. The eight share twenty more from fifteen sellers, so the job linked them before the lamp was listed, as {{fig:eight-and-leo}} shows. Their lamp reviews get the group's score the moment they are posted.

{{figure: eight-and-leo}}

Dev's second account shares a phone with his shop's own account, so it links to Dev at once.

When a group's score changes, its members' reviews are decided again, under the same review ids. A review published on Tuesday can be held on Thursday.

The cost: a group that shares no key at all stays unseen. And a group's first reviews are published before the job links them.

The eight now score high, and Leo low. Some reviews still score in between. What happens to those?

## Step 6: Count less before hiding {#policy}

At most {{wrong_cap_pct}} of honest reviews may be held or hidden by mistake. One cut does badly on both sides. Honest reviews just above it are hidden, with no way back but an appeal. Groups just below it count in full.

> Think first: A review scores three in ten. Publish it, hide it, or something else, and who decides?

First, the score must mean a chance. The trees learned partly from investigators' cases, where {{confirm_pct}} are abusive, against {{abuse_pct}} of all reviews. So the score runs high.

We fit it again on the random rows, each at its row weight, so that of reviews scored three in ten, about three in ten are abusive. That's **calibration**: making a score match how often the thing really happens. The order of the reviews doesn't change, only what each score means. The rows used for this fit are kept out of the trees' training, or the fit looks better than it is.

Then give the middle a middle action. The chance falls into bands, as {{fig:bands}} shows.

{{figure: bands@line}}

1. Publish, at full weight.
2. Count for half in the rating.
3. Hold out of the rating, and queue it for a person.
4. Hide, only when near certain, with a reason and an appeal.

| Option | Verdict |
|---|---|
| Hide above one score | Breaks: every mistake removes an honest review, and only its writer can bring it back |
| Only count less, never hide | Breaks: a group of eight still moves a page with four honest reviews |
| Bands by a real chance, cut by the cap and the queue | Our pick |

A few rules sit over the bands. A review written on a device the seller's own account has used is held, whatever its score.

The cuts sit where the honest reviews we hurt stay under the cap, and where the holds fit the queue. People who own the policy set them. The model stays as it is: a new cap or a smaller queue changes the policy only.

{{figure: bands}}

Now the lamp. The eight score high with their group's score: held, one case for the queue. Dev's second account, on his shop's phone: held.

Leo, Ana and the two Friday buyers: published. The page shows {{rating_honest}}, the honest buyers' own rating.

A review scored in the middle counts for half. If it's honest, it loses half its say; if it's fake, half its push.

The cost: held reviews wait for a person. The cap keeps the hold cut high, so many fakes are not held, only counted for half. And where each cut sits weighs one harm against another, so somebody owns it. Few random rows score near certain, so how often a hide is right is read in the next step.

The cap allows {{wrong_cap_per_day}}. How many honest reviews did we hold or hide today? A hidden review gets a verdict only if its writer appeals.

## Step 7: Count the honest reviews we hurt {#harm}

Nobody reports an honest review we hurt. The random draw of step 3 is spread over all reviews, and at the cap it finds about {{audit_wrong_at_cap}}. That's too few to read by kind of review, week by week.

{{figure: wrong-holds@spread}}

> Think first: How many honest reviews did we hold or hide this week, when none of their writers told us?

Appeals don't answer it. Most writers never notice, so the appeals we uphold are a floor, not a count.

Look where the harm is. The cap counts honest reviews we held or hid, and only about {{acted_per_day}} are held or hidden. So investigators judge a second random sample, {{harm_slice_per_day}} drawn from those alone. They don't see what the system did, and the chance is saved.

That's **stratified sampling**: drawing a separate random sample from each part of the whole, each with its own chance. Each honest review found stands for its share of the held and hidden. The count is read for each kind of review, as a number with its margin of error. The high side of that margin is what we compare with the cap.

{{figure: wrong-holds}}

At the cap, this sample finds about {{slice_wrong_found}}, as {{fig:wrong-holds}} shows. So a week tells the cap from twice the cap, with room to read by kind of review. A smaller slice, such as one language, needs its own share of the draw.

A hold that a person later clears still counts: the review was out of the rating while it waited.

The same rows label reviews no buyer can see. A person can judge a hidden review, so we don't have to show it to learn about it.

Had the report rule stayed, Ana's review would be hidden. Only her appeal, or a draw from the held and hidden, would ever say it was honest. Appeals come faster, but only from writers who notice and bother.

The cost: the sample takes the last {{harm_slice_per_day}} of the investigators' cases, which leaves {{queue_cases}} for the queue. That's {{reviews_per_case}} held or hidden reviews for each case. It fits because a hide needs no case, a group of many reviews is one case, and a held review nobody reaches counts for half after a time limit.

Reviews counted for half are outside the cap, but an honest one there loses some say too. A small draw from that band, taken from the queue's cases, watches them.

We can measure both sides now. A new model comes along. How do we judge it before it acts?

## Step 8: Test a new model on later weeks {#offline}

A new model reads more about each group: how many members reviewed this product, and how fast. On a random split of old reviews, it catches nearly every lamp group review. But the eight wrote twenty more reviews each, and most of those were in its training rows.

{{figure: splits@random}}

> Think first: The new model wins on a random split of old reviews. What did the test really measure?

It measured memory. That's **leakage**: a test the model can pass by having seen the same thing in training. Splitting by time alone doesn't fix it either, since a group active across the cut sits on both sides.

So test on what the model can't have seen. Train on reviews up to one day, test on the weeks after, and keep each confirmed group wholly on one side, as {{fig:splits}} shows. The test then meets members it never met.

{{figure: splits}}

Grade on the random rows, at their row weight. First set the new model's cuts so it holds and hides as many reviews as the live one. Then ask: of the rating weight abusive reviews carry, how much does each model take out? Read it by kind of abuse and kind of review. The investigators' cases are left out of the grade: the live model chose them, so they favour it.

Four weeks of random rows hold {{gate_positives}}, enough to see a gain of a few points overall. One kind of abuse with a hundred rows can't rank two close models, and the result says so.

Honest harm is read on the same random rows. The sample of step 7 can't grade a new model, since the live model drew it. Four weeks hold only about {{gate_wrong}} honest reviews hurt at the cap, so harm is known to within about {{gate_harm_margin_pct}}. The gate asks only that the new model's harm isn't clearly higher; the live test reads it closely.

With the lamp group on the test side only, the new model catches the six from their group's score, not from remembering their accounts. A model that only learned those accounts would catch none of a group it never met.

The cost: the test is at least {{settle_days}} old by the time its verdicts settle, so a new habit shows late. And it passes on the past. Sellers read the page and react, and that only shows live.

## Step 9: Test on whole groups of products {#experiment}

Start with the plain way to test live: keep a share of reviews on the old model, picked one by one. Some of the lamp group's reviews meet the new model, and some the old. The group sees which of its reviews stay up, and moves its work to that side. Dev's next listing goes there too.

{{figure: arms@by-review}}

> Think first: One group posts on hundreds of products. How do we split a live test so it measures the model and not the group moving?

Let the new model score before it acts. It scores every review beside the live one, and its answers are only written down. We compare the two by category and kind of seller, to catch a jump in holds before anyone meets it.

Then split products, not reviews. Products linked by a seller or a group are kept together in one set. A set that grows very large is split by seller. Each set lands on one side by a fixed hash of its id, a number worked out from the id that always comes out the same. So a group meets one model, and stays with it.

That's **cluster randomization**: splitting a live test by whole groups that affect each other, not by single items.

{{figure: arms}}

The test runs {{experiment_days}}, with {{control_pct}} of products on the old model. The main measure is the share of rating weight from abusive reviews, read on random rows once verdicts settle. Guardrails can stop it early: honest harm from each side's own draw of the held and hidden, upheld appeals, and how long held reviews wait. The old side's draw is small, so its harm is read weekly, not daily.

Sellers who move to the other side still show. Abuse there rises above its level before the test.

How sure is it? The main measure moves only through abuse the model misses. The old side's random rows hold about {{experiment_audit_abusive}}, and with holds at the cap about {{missed_pct}} of abuse is missed. That leaves about {{experiment_audit_missed}} missed rows to compare.

Linked sets make that count noisier than single reviews would. So only a drop in missed abuse of about {{detectable_gain_pct}} or more shows. A large gain, such as a new group signal, shows; a small one doesn't, and rests on the offline test.

A routine retrain, with the same signals and cuts, needs no live test at all. It needs the offline test, the run beside the live model, and the guardrails.

The cost: two models run at once, and the old side keeps the old model's misses for weeks. Now the new model is live, and the lamp group's reviews are held within hours. But the group reads the page too.

## Step 10: See a new habit before its verdicts {#adapt}

Two months on, the group posts in pairs: two members a product, spread over a month, reworded. Two accounts share few products in two weeks, so the job finds no group. The random draw will find some of them, a few a week, and their verdicts take weeks to settle.

> Think first: The group changed its habit today, and its verdicts are weeks away. What can tell us this week?

Don't watch the share of abusive verdicts. The queue holds what the model sends, and it no longer sends these. Retraining every night doesn't help either: last night's reviews have no verdicts.

Watch what needs no verdict, slice by slice. When abuse changes its look, so what the model learned stops matching what comes in, that's **concept drift**. A monitor compares each week with past weeks, by category and kind of seller. It counts the groups found, the share of reviews in each band, and how fast new listings from new sellers gather five stars.

{{figure: spread-out@before}}

Groups found fall by half, while new listings fill with five stars as fast as before, as {{fig:spread-out}} shows. The groups didn't leave; they stopped linking.

{{figure: spread-out}}

When a count moves far outside its past weeks, an alarm goes to the team that runs the group job, and an investigator traces a few pairs. The fix is in the job: it keeps a longer history, so slow pairs link again. A longer history makes more pairs, so the cap per key matters more.

An alarm says what changed, not who. A sale season moves the same signals, so a person decides.

Old habits fade from the data too. Once the lamp group stops posting eight at a time, new rows hold none of it, and a model retrained on them forgets. So past groups stay in a fixed test that every new model must pass.

## The final design {#final}

Here's the whole system. The serving path decides on each review as it's posted. The learning path turns verdicts into the next model.

{{figure: map}}

Three flows run through it. First, Leo's review is posted.

{{figure: flow-post}}

Then the lamp group is found, judged and labelled.

{{figure: flow-group}}

Weeks later, those verdicts teach the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the labels and on the group, not on the model's insides: who judges a review, what the rules never sent, and how a group shows. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what counts as abuse, the four actions, the cap on honest harm |
| 11 | Steps 1 to 3: reports, verdicts as labels, the random draw |
| 11 | Steps 4 and 5: a model of one review, and groups through shared keys |
| 8 | Steps 6 and 7: bands by a real chance, and counting the harm |
| 9 | Steps 8 to 10: tests on later weeks, a live test by linked products, a new habit |

Say early that reports are a weapon and that the rules chose every label, even if you fix the second only later.

Expect a push on a group found a month late, on a family that shares one address, on a signal that's slow at peak, or on a full queue. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We ran every design on the lamp page, and let it break each one in turn.

1. Nothing trained: hide what buyers report, until a group reports Ana.
2. Reports that are a weapon: investigators decide, and each verdict is a label with versions.
3. Labels only where the rules looked: send a few reviews at random, and save the chance.
4. Too many reviews for people: a trees model scores each one as it's posted.
5. A group that looks honest one review at a time: link reviews through shared keys, and score the group.
6. One cut that's wrong on both sides: make the score a chance, then count less before hiding.
7. Harm nobody reports: draw from the held and hidden, and count it.
8. A test the model has seen: later weeks, each group on one side, random rows only.
9. A group that moves between arms: score beside the live model, then split by linked products.
10. A habit with no verdicts yet: watch what needs none, and keep old groups in the tests.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Train on what the scorer saw {#served-values}

On Tuesday, as Dev's second account posted, the lamp had six reviews in the last hour, against nearly none on a usual day. That's a strong signal, and the scorer read it.

A month later the fakes are hidden. A lookup run now, of "lamp reviews in Tuesday's hour", sees only the reviews still up, and counts one. Train on that, and the model learns that an abusive review came in a quiet hour.

{{figure: two-counts}}

So the values the scorer read are saved under the review id, at the moment of the decision. A value that didn't arrive is marked missing, not written as zero. Training joins labels to those saved rows.

The way a signal is counted can change too. So each day we take a sample of reviews, work out their signals again as of their own time, and compare.

### When a signal or the group store is slow {#late-signals}

The wait for a first decision is shared out. Reading the signals, scoring, and saving the decision are allowed {{path_ms}}, which leaves {{spare_ms}} for the network and a bad moment. The reads start together, each with a short limit.

{{figure: timeout}}

Suppose the group score doesn't come back in time. Writing zero would say "in no group", and that's a good sign. So we mark it missing, and the model has met missing values in training.

Nothing is hidden for a timeout alone. A review that needed its group score is counted for half, and decided again once the score arrives. An old group score is used with its age beside it.

If the model itself is down, the rules decide alone. Reviews are published, the seller's own device is still held, and the record says the model didn't score them.

### An honest group {#household}

Three flatmates share an address and a home network. They all review the same local shop. One shared key links them, so the job makes them a group.

{{figure: household}}

The group model weighs what a paid group does, not one shared key. The lamp group shares twenty products from unrelated sellers, all at five stars. The flatmates share one address and one nearby shop. Their group scores low.

If it still scores in the middle, they count for half before anything is hidden. And each of them can appeal.

### Which cases investigators take {#queue-order}

The queue is ordered by rating weight at stake, not by score alone. A held review on a product with few reviews comes first, since it moves that rating most. A group is one case, so one look settles all of its reviews.

When the queue is full, a held review doesn't wait forever. After a time limit it is counted for half, and the record says no person saw it. It stays in the queue's lower order.

A review service may send the same review twice, after a lost reply. The review id is the key, so a second send takes no second place in the queue.

### Reasons and appeals {#appeals}

A writer whose review is held or hidden sees a plain reason: a rule, or the kind of signal that moved it. They never see the cut or the exact signal, since a seller reads the same message.

{{figure: appeal}}

An upheld appeal is a new label version, marked as coming from an appeal. The review goes back up. Appeals are the fastest count of harm we have, but only some writers make them, so they stay a floor.

### A product with thousands of reviews an hour {#hot-products}

A big launch gets thousands of reviews an hour. The product key alone would pair each one with all the others, millions of pairs from one key.

So pairs per key are capped: a review is paired with a sample of the others on a busy product, and large groups are sampled too. Shared devices, cards and text still link at full strength.

The job is split by key, so one busy product runs on its own and can't hold up the rest of the run.

### Reading the words {#words}

Generated text and copied phrases are real signals. A text model can read a review and give a score of its own, which joins the trees as one more signal.

It stays only if it adds catches in the live test at the same honest harm. The members of a paid group write in their own words, and honest buyers often write short praise. So the trees, with the account and the group, come first.
