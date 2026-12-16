## The question {#question}

Design a system that decides, while a buyer waits at checkout, what to do with a card payment that might be fraud. It should stop thieves without turning away real buyers, and it should keep getting better as new attacks appear.

{{figure: question}}

We'll follow one buyer. Meera has had her account for years, and usually spends a few thousand rupees. This evening her account tries to buy a laptop for 180,000 rupees.

The payment comes from a phone nobody saw until two hours ago. Her phone number moved to that same phone this evening. Maybe Meera bought a new phone and kept her number. Maybe a thief took over her account, her card and her number.

That morning she also paid 600 rupees for groceries, from the phone she has used for two years. That's our ordinary payment, to set beside the laptop.

Here's one problem to keep in mind. Suppose we decline the laptop, and it really was Meera. She buys it somewhere else. No bank writes to us, and nothing says we were wrong, as {{fig:silence}} shows.

How would the system ever learn? Step 10 answers it.

{{figure: silence}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can we answer, and how fast? | Approve, decline, ask for an extra check, or hold the payment for a person. Checkout waits {{answer_ms}}. A hold takes no money, and ends within {{hold_minutes}}. |
| How many payments, and how much fraud? | About {{payments_per_day}}. About {{fraud_pct}} turn out to be fraud. |
| How do we find out that a payment was fraud? | The cardholder disputes it, and the card's bank tells us what it found. That takes weeks. For most payments, nobody ever says anything. |
| What does a wrong answer cost? | An approved fraud costs the whole payment. Declining a good buyer costs about {{good_lost_cost}} for every {{fraud_cost}} they were spending, counting the buyers who never return. |
| What is the extra check? | A code that the card's bank sends to the phone number it holds for the cardholder. It costs little, mostly buyers who give up. It stops most fraud, as long as that number is safe. |
| Can people look at payments? | Yes, {{reviews_per_day}}. |
| What can we see at checkout? | The payment, the account, the card, the phone and the shop, and when the buyer's number last moved to another phone. You may keep your own records and counts. |

So we build a service that answers each payment in time, and learns from what really happened to past ones. It also has to notice a new kind of attack, and replace its own model safely.

What does doing well mean? Catching fraud alone isn't the goal: declining everyone catches it all. We count two losses together, the fraud we approved and the good buyers we lost, as {{fig:goal}} shows.

{{figure: goal@online}}

Two promises sit beside that. An answer comes in time, even when part of the system is slow. And every answer can be explained later, to a buyer or an auditor.

We leave out the card network's own approval, moving the money, and the bank's side of the extra check: how it makes and sends its code. The reviewers' tools are someone else's too.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{answer_ms}} to answer.** That's time for one pass over a few signals and one small model. Anything slower, a person included, happens while the payment is on hold.

**{{fraud_pct}} of payments are fraud.** Good payments swamp the bad ones. A model that calls every payment good would be right nearly always, and would stop nothing.

**{{outcome_wait_days}} before we call a payment fraud or good.** Cardholders find a theft on a statement, and then a bank looks into it. So everything the model knows is at least this old.

**{{reviews_per_day}} by people.** That's one place for every {{payments_per_review}}. Even if reviewers saw nothing but fraud, most of it would never reach them, as {{fig:places}} shows.

{{figure: places}}

So people can't be the main defence. They are for the few payments where every automatic answer is bad.

{{all-numbers}}

## Step 1: Answer with a few rules {#rules}

Meera's account asks to buy the laptop, and checkout needs an answer within {{answer_ms}}. Banks have told us about past disputes, but nobody ever matched those to the payments checkout saw. So there's nothing to train a model on yet.

> Think first: A payment arrives, and we have no past outcomes to learn from. What can answer it today?

Start with what people already know. The decision service takes the payment from checkout, and runs a short list of rules written by the fraud team. If a rule matches, it declines the payment. If none does, it approves.

Run Meera's two payments past three of them.

| Rule | Groceries | Laptop |
|---|---|---|
| Was the card reported stolen? | No | No |
| Was the card tried again and again this hour? | No | No |
| Has this shop been caught before? | No | No |
| Our answer | Approve | Approve |

Rules need no training, and anyone can read why one fired. They stay to the end of this design, for three jobs. They enforce what the law or the bank insists on, they meet new attacks, and they cover when a model is down.

But a rule sees one sign at a time, and says yes or no. We could add "decline large payments from new phones". It would stop the laptop, and also everyone who buys a phone and then something big. And once thieves learn a rule, they step round it.

So the laptop was approved, just like the groceries. Was that right? Nothing in this design will ever tell us.

## Step 2: Find out who was right, weeks later {#late-labels}

It's day 10, and nothing has come back about the laptop. If a thief bought it, Meera hasn't read her statement yet. If Meera bought it, nothing ever will. The two look exactly the same, as {{fig:two-lives}} shows.

{{figure: two-lives@silent}}

> Think first: It's day 10, and nobody has complained about the laptop. Was it a good payment?

We can't say yet. What we can do is keep every decision, and join it later to what the banks report. Then a payment gets a **label**: the answer we give a past payment, fraud or good, for a model to learn from.

When do we give it one?

| Option | Verdict |
|---|---|
| No complaint so far means good | Breaks: on day 10 a thief's laptop has no complaint either, so the newest frauds are taught as good |
| Fraud counts once it's confirmed, and good payments wait for a cutoff | Breaks: the newest weeks then hold fraud and no good payments, so the model learns that recent means fraud |
| Any dispute means fraud | Works at a cost: it's fast, but some disputes are quarrels with a shop, and the model learns those too |
| Everyone waits for one cutoff, and later news corrects the label | Our pick |

Our cutoff is {{outcome_wait_days}} after the payment, and every payment waits for it. A fraud that the bank confirms early waits too.

On that day, a confirmed fraud gets the label fraud, and a payment nobody complained about gets the label good. A payment in a dispute that nobody has settled gets no label yet, so we leave it out of training.

{{figure: two-lives}}

In a thief's version, Meera disputes the laptop on day 24, and her bank agrees some weeks later. That row still waits for the cutoff, like the good ones around it.

The cutoff isn't the moment the truth is final. A dispute that arrives later still corrects the label, and the next model learns from the corrected one. {{fig:which-may-train}} sorts five payments as they stand on one day.

{{figure: which-may-train}}

All this has a price. Today's payments teach us nothing for two months, so a new attack has no labels while it's happening. And silence proves nothing for sure: a few frauds are never noticed, and Go deeper works out how many that could be.

Once the cutoff passes, the laptop gets its label. To learn from it, we also need the facts about it, and by then those have changed.

## Step 3: Keep what checkout saw {#logged-values}

By the time its label arrives, the laptop no longer looks suspicious. We look the payment up, and Meera's usual spend has gone up, because the laptop is now part of it. Her phone was first seen two months ago. Both signs of danger have faded, as {{fig:skew}} shows.

{{figure: skew@looked-up}}

> Think first: The label for the laptop has arrived. Where do we get the facts to train on?

Not from today's tables. They describe the account as it is now. Train on them, and the model never meets a new phone, because every phone in its table is at least two months old. At checkout, it meets new phones all day.

That gap has a name, **training-serving skew**: training on values that differ from what the live system saw. It's easy to miss, because nothing fails. The model is only worse than its tests say.

The fix is to save the signals at the moment of the decision, and train on those. A signal is one fact about a payment that hints at fraud or away from it. The decision service reads a few:

- the amount, against what the account usually spends
- the phone's age, counted from when we first saw it
- tries on the card this hour
- when the buyer's number last moved to another phone
- the account's age, and the kind of shop

The counts come from a small, fast store that follows recent activity. The service writes the values it used into the decision's record, and marks any that didn't arrive. When the label comes, it joins that record by payment id.

{{figure: skew}}

So each training row holds what checkout saw, and what happened after. {{fig:example}} shows three. The laptop's label is still to come.

{{figure: example}}

The way we count can change too. Suppose an engineer changes what "this hour" means at checkout, and the saved rows still use the old meaning. Nothing fails, but the two no longer match. So each day we take a sample of payments, work out again what their signals should have been, and compare.

The record gets bigger for every payment. And a new signal starts with no history. Either we save it for the whole wait before a model can learn from it, or we rebuild it from old events, where one small mistake makes every row wrong.

Now we have honest rows. Nothing learns from them yet, and the rules still approve the laptop.

## Step 4: Train a model on rare fraud {#rare-fraud}

Each sign of the laptop is ordinary alone. People buy laptops, people get new phones, and old accounts are mostly safe. A rule on any one of these turns away crowds of good buyers. Only the mix is doubtful, and rules don't weigh a mix.

A model can. Ours reads all the signals, and gives one score: the higher, the riskier. It's made of boosted trees: many small decision trees whose answers add up, each one added to fix the mistakes of those before it. They weigh signs together, and they score a payment in a few milliseconds.

{{figure: model-path}}

> Think first: Nearly every row we can train on is a good payment. Which rows do we use, and how do we tell if the model is any good?

Take the second question first. Only {{fraud_pct}} of payments are fraud. So a model that calls everything good is right nearly every time, and useless.

That's why we never judge a fraud model by how often it's right. We ask how much of the fraud it catches, and how many good buyers it stops to do it.

Now the rows. Nearly every one is yet another ordinary payment, like the groceries, and after the first pile they teach little. So we keep every fraud, and {{goods_per_fraud}} for each one, drawn at random. That's **downsampling**: keeping only a random share of the common rows when training.

{{figure: mix}}

This is a saving, not a rescue. Training on every row works too, on a table about thirty times larger. Past a couple of dozen good payments for each fraud, more of them add little. Every fraud, though, is too rare to drop.

The draw must be random. If we kept only the good payments that look risky, the model would learn a world with no ordinary buyers in it.

All this comes at a cost: the table and real traffic now differ. In the table, about one row in twenty is fraud. In real traffic, it's one payment in hundreds. And the model believes what it's shown.

So here's its score for the laptop: {{raw_laptop}}. It sounds certain. It isn't.

## Step 5: Make the score a real chance {#real-chance}

The model says {{raw_laptop}}. But take the real payments that score like the laptop, and only {{laptop_risk}} of them turn out to be fraud. Trusting the raw score would decline them all, though most are good.

> Think first: The model gives the laptop a very high score. Should we believe it?

We caused this ourselves, so we know how to undo it. Picture a thousand real payments that score like the laptop. About a third are fraud. Training keeps every fraud, but only a few of the good ones.

{{figure: undo-sample@table}}

In that table, nearly every payment like the laptop is a fraud. The model learned it correctly. The table was wrong, because the good payments had been taken out.

So put them back, on paper. We kept so few that each good payment in the table stands for {{odds_factor}}. Call that its weight: how many real payments one row stands for.

Count each one at its weight, and the twenty become about {{like_goods}} again. The frauds were all kept, so they count once each. Work out the chance again, and the laptop is back at {{laptop_risk}}.

{{figure: undo-sample}}

We use the weight here, on the score, and not while training. Every good payment we kept has the same weight, so one correction undoes them all.

That's **calibration**: making a score match how often the thing really happens. It's one fixed correction, and it runs on every score the model gives. The order of the payments doesn't change, only what each score means. From now on, a payment's risk is this corrected chance.

Then we check it, on later payments that nobody sampled. Of those given the laptop's risk, about a third should be fraud. If they aren't, we refit the correction to them.

The check has a cost: it needs labelled payments too, so it runs weeks behind. When fraud shifts, the order of the scores often holds longer than their meaning.

So the laptop's risk is {{laptop_risk}}. What should checkout do with a payment that's probably fine, and might cost us 180,000 rupees?

## Step 6: Pick the cheapest action {#actions}

If we can only approve or decline, we turn away many good buyers. The line between the two has to sit low, because a fraud costs the whole payment, and a lost buyer costs two fifths of it.

Take seven equal payments, two of them fraud. Approve them all, and we lose two payments. Decline them all, and we lose five good buyers at two fifths each, which is two payments again. So the line belongs at two in seven, a little under a third.

The laptop is above that line, so we decline it. And just above the line, about seven in ten are good buyers, as {{fig:one-line}} shows. We decline them too.

{{figure: one-line}}

> Think first: The laptop's risk is about one in three. Who decides what happens to it, and how?

Don't look for a better line. Put a price on each answer instead, and take the cheapest. That price is the **expected cost**: what an action costs on average, each outcome's cost times its chance.

- Approve: we lose the whole payment, if it was fraud.
- Decline: we lose the buyer, if they were good.
- Extra check: the bank's code costs a little every time, and a few thieves get past it.

The code puts an answer between yes and no. It costs about a hundredth of the payment, so it's worth sending once about one payment in a hundred is fraud. And it stops nine thieves in ten while losing few good buyers. So declining takes over only at {{decline_cut}}, when most such payments are fraud.

{{figure: bands}}

Now the two payments. Approving the groceries risks a fraction of a rupee, less than any check costs, so they go through.

Approving the laptop would cost its price times its risk, {{laptop_approve}} on average. With a code, one thief in ten still gets by, which is a tenth of that, and the code's own cost is a hundredth of the price. That adds up to {{laptop_usual_check}}. The laptop falls in the wide middle, so it gets a code.

The part that knows the costs and picks the cheapest answer is the policy, and we keep it apart from the model. The model says how likely fraud is, and the policy says what to do about it. If a code gets dearer, people change the policy, and the model stays as it is.

The costs are only estimates, and a wrong one moves every line. So somebody looks after them, and checks them again every few months.

One hole is left. The code goes to Meera's number, and that number moved to the new phone this evening. If a thief moved it, the thief reads the code.

## Step 7: Give a person the few that need one {#review}

When a number has just moved, nine thieves in ten would pass the code. So the policy prices it differently, and the laptop's costs change, as {{fig:laptop-costs}} shows.

{{figure: laptop-costs@automatic}}

Take the last bar, declining. A lost buyer costs two fifths of the price, {{laptop_lost}} here. The buyer is good {{laptop_good}} of the time, so on average declining costs {{laptop_decline}}.

A code now costs almost as much as approving. Declining is the cheapest answer left, and it turns away a buyer who is probably Meera. All three are bad.

A person could find out who is buying. So add a fourth action: hold the payment, take no money, and let someone look. But there are only {{reviews_per_day}}.

> Think first: People can look at only a tiny share of payments. Which ones should they see?

| Option | Verdict |
|---|---|
| The riskiest first | Breaks: nearly all of those are fraud, so declining is already right, and a person changes nothing |
| The largest first | Breaks: a large payment at a tiny risk needs nobody, and it takes the place of a doubtful one |
| The largest saving first | Our pick |

A review saves the difference between two costs: the cheapest automatic answer, and the cost with a person. A person isn't free or perfect. One thief in ten still gets by, one good buyer in ten is lost, and the reviewer is paid.

{{figure: laptop-costs}}

So a review of the laptop costs a tenth of approving it, plus a tenth of declining it, plus {{review_cost}} for the reviewer. That's about a quarter of the cheapest automatic answer, and the rest is what the review saves: {{laptop_saving}}.

On hold, the laptop joins the **review queue**: payments waiting for a person, in the order they should be looked at. Ours is ordered by what a review saves.

We spread the day's places over its hours, so a busy morning can't use them all. As an hour's places run out, the saving needed to win one goes up. We call that moving line the bar.

{{figure: review-bar}}

The last payment to win a place today saves {{review_bar}}. The laptop is far above that, so it's in. The groceries couldn't save even one rupee. A payment under the bar gets its cheapest automatic answer.

Where the code can be trusted, it nearly always beats a person. So places go to payments like this one, where it can't.

The reviewer asks about past orders, which a thief wouldn't know, and where the laptop is going. It's Meera. She bought a new phone this afternoon, and kept her number. The reviewer approves the payment.

It cost her some minutes with "pending" on the screen, and a few buyers would have left. A hold that nobody reaches has to end too, and Go deeper shows how.

So far, the design answers the kinds of payment it has learned about. The next attack is one it hasn't.

## Step 8: See a new attack before its labels {#new-attack}

A group of thieves has a list of stolen cards, and wants to know which still work. They try them at a top-up shop, which adds credit to phones. The amounts are small, and each card is used once, from a new phone.

One at a time, these payments look cheap and harmless, so we approve them. No label will say otherwise for weeks.

{{figure: shift}}

> Think first: An attack began an hour ago, and its first labels are weeks away. What could tell us today?

Don't watch the fraud rate. It counts confirmed fraud, so it stays calm while the money goes. Training every night doesn't help either: the payments of last night have no labels.

Watch what needs no label: what comes in, and what we answer. When live payments move away from the ones the model learned from, that's **drift**, and it shows at once.

The decision service sends each answer to a monitor as it's made. The monitor compares each shop, country and kind of phone with the same hour in past weeks: the tries, the new phones, and how often we send a code.

{{figure: watch}}

The top-up shop jumps to many times its usual tries, and an alarm goes off within the hour. The alarm says only that something changed. A festival sale looks much the same, so a person on the fraud team takes a look.

They write a rule: at this shop, a payment from a new phone needs a code. The code goes to the number the card's bank holds. Here that still belongs to the card's real owner, not to the thieves, so the check works.

The rule holds until a model that has seen the attack takes over. At best, that's {{model_lag_days}} after the attack began: the wait for labels, then training and a careful release.

{{figure: cover-the-gap}}

What will that model learn from? Almost only from what got through before the rule went in. Once a payment fails its code it's stopped, so it never gets an outcome. Step 10 comes back to that.

Rules pile up, so each has an owner and an end date. If nobody renews it, it ends.

Some weeks later a new model is ready, and it looks better on old payments. Do we simply switch to it?

## Step 9: Bring in a new model safely {#safe-release}

The new model also has a new signal: is the delivery address new for this buyer? On old payments it catches more fraud, so we switch. Within the hour, electronics shops are asking for a code twice as often.

Yet the total hardly moves, because those shops are a small part of all payments. {{fig:one-kind-moves}} shows both.

{{figure: one-kind-moves}}

> Think first: The new model does better on old payments. What could still go wrong when it meets real buyers?

The shop sends us the address. When we rebuilt the old rows, it was always there, because the order had long been complete. Live, electronics shops often send it late, after we've stopped waiting.

So the model meets a gap it never saw in training, and guesses high. No test on old payments could have shown this.

So let the new model score before it acts. It scores every live payment beside the old one, and its answer is only written down. That's **shadow scoring**: a new model scoring live payments without acting on them.

{{figure: evaluation}}

We compare the two shop by shop, never only in total. The jump at electronics shops shows up in the gaps and in the codes, before any buyer has met it.

The fix is in the old rows. At those shops, we mark the address as missing as often as it's late live, and train again. Now the model has met that gap, and it scores beside the old one once more.

Once the jump is gone, the new model answers for a small share of accounts. The share grows while its answers stay sane and fast. Accounts are split by a fixed rule on the account number, so a buyer always meets the same model.

A few accounts stay on the old model throughout. Once those weeks have labels, we compare what each model lost. If anything looks wrong, we go back to the old one, which is still loaded.

{{figure: ladder}}

A routine retrain, with the same signals and costs, reaches nearly everyone in two weeks, and labels confirm it later. A new signal or a new policy is a bigger bet, so it stays on its share until the labels are in.

The cost is two models running at once, and good ones that wait. Old payments are still the first gate, and Go deeper says how to test on them fairly.

The accounts on the old model tell us how much fraud each model let through. They can't tell us about the good buyers either one declined, because nobody hears from them.

## Step 10: Learn from the payments we declined {#blind-spot}

This is the problem from the start. On a busier evening no review place is left, so the laptop is declined. It was Meera. No dispute comes and no label is made, so her payment never reaches the table.

The next model trains without her, and declines the next buyer like her. {{fig:loop}} shows the circle.

{{figure: loop@gap}}

> Think first: We declined the laptop, and it was Meera. Which row of the next training table says so?

None does. That's **selection bias**: learning only from the cases our own choices let us see. More data won't fix it. It brings more payments we approved, and still none we declined.

| Option | Verdict |
|---|---|
| Count every decline as fraud | Breaks: the model is taught that it was right every time, and grows surer of its mistakes |
| Leave declines out of training | Breaks: it's what we have now, and nothing in the table argues for Meera |
| Send some declines to reviewers | Works at a cost: it uses up places, and a reviewer's opinion isn't what a bank finds later |
| Approve a few at random, and save the chance | Our pick |

So approve a few anyway. When the policy would decline a payment because of its risk, a random draw approves {{random_pct}} of them. The chance is saved with the decision. Now some declines get an outcome, and if those buyers were good, the rows say so.

{{figure: loop}}

Why save the chance? Because it gives the row its weight, as in step 5. At this chance, each row stands for a thousand declined payments, and in every test it counts for all of them.

This time the weight goes into the training too. In step 5, every good row had the same weight, so one correction on the score was enough. Here only these few rows carry it, and no single correction can make up for that.

A weight that large lets one odd row swing the whole training. So in training we cap it. But a cap distorts the scores, so we check them again at full weight.

It must be chance alone. Approving the declines that look safest would teach us about those, and nothing about the rest.

The draw approves {{random_per_day}}, and that's enough. Say one decline in a hundred is the same mistake. Two months of draws, and two more of waiting, give us {{pattern_rows}} for it. That's plenty to see that most of those buyers were good, though a rarer mistake takes longer.

We pay for this with some fraud, approved on purpose. It's tiny beside the fraud we miss anyway. The draw stops for the day once the money at risk reaches a limit the business agreed. It never overrides a hard block, so about those payments we still learn nothing, and we say so in our reports.

It's slow, too. Labels take two months, and then a model has to be made, so a bad habit can last a season. Buyers who appeal are the faster way to hear.

But the habit does end now. When we next decline buyers like Meera by mistake, the draw lets a few of them through, and their silence teaches a later model that they were good.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, the laptop arrives at checkout.

{{figure: flow-decide}}

Then a person looks, and Meera gets her answer.

{{figure: flow-hold}}

Weeks later, the laptop helps to teach the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the decisions around the model, not on the model itself: when the truth arrives, what each answer costs, and what we never hear. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the four answers, what each mistake costs, when the truth arrives |
| 10 | Steps 1 to 3: rules, labels, saved signals |
| 9 | Steps 4 and 5: learning from rare fraud, and a score that means a chance |
| 9 | Steps 6 and 7: the cheapest action, and who a person sees |
| 11 | Steps 8 to 10: a new attack, a safe release, the payments we declined |

Say early that a decline never gets an outcome, even if you only fix it at the end.

Expect a push on a signal that arrives late, on checkout asking twice, on a full review queue, or on accounts that work together. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a few rules, and let the laptop break each design in turn.

1. No past outcomes: a few rules.
2. Silence that means two things: one cutoff for every label, and late news corrects it.
3. Facts that change: save what checkout saw, and train on that.
4. Rare fraud: keep every fraud and a random share of the good, and never judge by how often the model is right.
5. A score that's far too high: undo the sampling, so risk is a real chance.
6. One line that turns good buyers away: price each action, and take the cheapest.
7. A payment with no good automatic answer: hold it for a person, if a review saves enough.
8. An attack with no labels yet: watch what comes in and what we answer, and write a rule to hold until a model knows it.
9. A new model: let it score before it acts, and look shop by shop.
10. Declines nobody hears about: approve a few at random, and save the chance.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a signal is late or missing {#late-signals}

Reading the signals, scoring and saving are allowed {{path_ms}}, which leaves {{spare_ms}} for a bad day. The reads start together, each with a short limit, and the decision goes on without the late ones.

{{figure: timeout}}

Suppose the tries on the card don't arrive. Writing zero would say "this card was quiet", and that's a good sign. So we mark a gap instead, and the model has met marked gaps in training. A buyer with no history is a gap too, not a risk.

A count that has fallen behind is used with its age beside it.

If the model itself is down, the rules answer alone. Small payments go through, large ones get a code, and the record says so.

### When checkout asks twice {#asked-twice}

We answer "hold", but the connection drops, so checkout asks again. Treated as a new payment, the laptop would take two review places, and its own first try would count against it.

Checkout sends the same payment id each time. If an answer is already saved under that id, the decision service gives it again.

{{figure: retry}}

The decision and its review place are saved in one transaction, so there's never one without the other. With them goes a note of what to send on, to the review queue, the monitor and the training table. A small job sends the notes later, perhaps twice, so readers skip repeats by id. That pattern is called an outbox.

If the save can't finish in time, we answer "try again". We never give an answer we didn't record.

### When reviewers can't keep up {#full-queue}

On a festival evening, doubtful payments arrive faster than people can look at them, and the bar climbs.

{{figure: review-full}}

Some holds still won't be reached. After {{hold_minutes}}, a hold ends with whichever automatic answer is cheapest, and the record says that no person saw it. Waiting too long is never a reason to approve.

The bar also says when to hire. On a usual day, the last place still saves {{review_bar}} after paying for the review, so each new reviewer would pay for themselves. As they join, the bar falls.

### Fraud nobody reports, and reports that aren't fraud {#unseen-fraud}

Our labels trust silence, but a report can get lost, and a cardholder may never notice the fraud.

{{figure: survey}}

For lost reports, send the bank a random sample of payments, and ask what it knows. And watch the reports themselves: if a bank's feed stops, measured fraud falls, and the charts look wonderful.

For fraud nobody noticed, the bank can't help. So pick some approved payments with no report, at random, and ask the cardholder, "Was this you?" Ask somewhere the thief is unlikely to be, such as the bank's app.

Suppose two months of asking bring no "not me". That proves nothing for sure, but it puts a ceiling on hidden fraud. Among payments with no report, under {{survey_bound}} are fraud. A ceiling worked out this way holds nineteen times in twenty.

A buyer who did buy the laptop may also dispute it. A person judges those, and they're counted apart.

### Testing on old payments {#offline-tests}

Two measures judge a model on old, labelled payments. **Precision** is, of the payments we stopped, the share that really were fraud. **Recall** is, of all the fraud there was, the share we stopped.

Each is easy to raise alone: stop everyone, and recall is perfect. So fix the review places and codes we can afford, and compare how much fraud each model catches with them.

{{figure: goal}}

Train on earlier payments and test on later ones, since a random mix lets the model see the future. Keep each attack on one side, or the model scores well by knowing the same thieves. And test on payments nobody sampled.

Then read the result in slices, such as new accounts or one country, since a better total can hide harm to a few.

The live comparison can mislead too. The accounts on the old model see {{control_frauds}} in the test, which sounds plenty. But one group of thieves makes thousands of them, so to judge how sure you are, count accounts and attacks.

### A ring behind many accounts {#rings}

Six accounts each buy something small, each with a clean card and no past. Together, they share a phone and an address. That's a ring: one group of thieves working through many accounts.

{{figure: ring}}

Start with counts. How many accounts has this phone used this week? How many cards have paid for things sent to this address? A family shares a phone, and a hostel shares an address, so a count is one signal among others, and not a rule.

A model that reads the whole web of accounts can find rings that counts miss, but it's slower and harder to explain. It has to beat the counts first.

Thieves also learn by trying. So limit how many tries a card, a phone or a shop gets in an hour.

### Reasons, appeals and private data {#reasons}

Every decline keeps its reason: the rule that matched, or the few signals that moved the score most. An auditor can see it a year later, with the model and the policy that were live that day.

The buyer gets a plain reason and a way to appeal. They don't get the line itself, or the sign that mattered, because a thief reads the same message. An appeal that succeeds is a label too, marked with where it came from, since only some people appeal.

The records hold a token in place of the card number, and they're deleted on a set date. And check who gets declined, by country and by kind of buyer, since a model can be unfair without anyone choosing it.

### Counting a random approval {#random-rows}

Each random approval was one draw among many, so its weight is {{random_weight}}. Count it at that full weight, and the share of good buyers among our declines comes out right on average.

It's the rule from step 5: a row kept by chance counts at one over that chance. Full weights bring the real rates back. Sampling without them distorts a score, and so does a cap on them, which is why we check again at full weight.

Finance will ask what this costs. If every one were an average-sized fraud, {{avg_amount}} each, the draw would lose {{random_worst}}. The fraud we approve by mistake costs far more, and without the draw, nobody can say how many good buyers we turn away.

When the daily limit stops the draw, save a chance of zero from then on, so nobody counts those hours as if it had run.
