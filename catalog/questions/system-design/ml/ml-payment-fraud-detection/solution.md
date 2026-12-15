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

We leave out the card network's own approval, moving the money, and how the code is made and sent. The reviewers' tools are someone else's too.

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

Meera's account asks to buy the laptop, and checkout needs an answer within {{answer_ms}}. Past disputes sit in letters from banks. Nobody ever joined them to what checkout saw, so there's nothing to train a model on yet.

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

Our cutoff is {{outcome_wait_days}} after the payment. If the bank confirmed a fraud by then, the label is fraud. If nobody complained, it's good. A dispute that nobody has settled yet leaves the payment out.

{{figure: two-lives}}

In a thief's version, Meera disputes the laptop on day 24, and her bank agrees some weeks later. That row still waits for the cutoff, like the good ones around it.

The cutoff isn't the moment the truth is final. A dispute that arrives later still corrects the label, and the next model learns from the corrected one. {{fig:which-may-train}} sorts five payments as they stand on one day.

{{figure: which-may-train}}

All this has a price. Today's payments teach us nothing for two months, so a new attack has no labels while it's happening. And silence proves nothing for sure: a few frauds are never noticed. Go deeper bounds how many.

Once the cutoff passes, the laptop gets its label. To learn from it, we also need the facts about it, and by then those have changed.

## Step 3: Keep what checkout saw {#logged-values}

The laptop's label arrives, so we look the payment up. Meera's usual spend has gone up, because the laptop is now part of it. Her phone was first seen two months ago. Both signs of danger have faded, as {{fig:skew}} shows.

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

Code changes too. Somebody redefines "this hour" in one place and not another, and the live signal quietly stops matching the old rows. So each day we take a sample of payments, work their signals out again as of the payment's own time, and compare.

The record gets bigger for every payment. And a new signal starts with no history. We log it for the whole wait before a model can learn from it, or rebuild it from old events with great care.

Now we have honest rows. Nothing learns from them yet, and the rules still approve the laptop.

## Step 4: Train a model on rare fraud {#rare-fraud}

Each sign of the laptop is ordinary alone. People buy laptops, people get new phones, and old accounts are mostly safe. A rule on any one of these turns away crowds of good buyers. Only the mix is doubtful, and rules don't weigh a mix.

A model can. Ours reads all the signals, and gives one score: the higher, the riskier. It's made of boosted trees, many small decision trees whose answers add up. They weigh signs together, and they score a payment in a few milliseconds.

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

So put them back, on paper. Each good payment we kept stands for many that we left out. Count them at their real number, work out the chance again, and the laptop comes back to where it belongs.

{{figure: undo-sample}}

That's **calibration**: making a score match how often the thing really happens. It's one fixed correction, and it runs on every score the model gives. The order of the payments doesn't change, only what each score means.

Then we check it, on later payments that nobody sampled. Of those given the laptop's risk, about a third should be fraud. If they aren't, we refit the correction to them.

From here on, "risk" means this number.

The check has a cost: it needs labelled payments too, so it runs weeks behind. When fraud shifts, the order of the scores often holds longer than their meaning.

So the laptop's risk is {{laptop_risk}}. What should checkout do with a payment that's probably fine, and might cost us 180,000 rupees?

## Step 6: Pick the cheapest action {#actions}

Say we can only approve or decline. A fraud costs the whole payment, and a lost buyer costs less than half of it. So the cheapest place for a single line is low, at a risk a little under a third.

The laptop sits just above it, so we decline it. We also decline everyone beside it, and about seven in ten of them are good buyers.

{{figure: one-line}}

> Think first: The laptop's risk is about one in three. Who decides what happens to it, and how?

Don't look for a better line. Put a price on each answer instead, and take the cheapest. That price is the **expected cost**: what an action costs on average, each outcome's cost times its chance.

- Approve: we lose the whole payment, if it was fraud.
- Decline: we lose the buyer, if they were good.
- Extra check: the bank's code costs a little every time, and a few thieves get past it.

The code puts an answer between yes and no. For a very safe payment, even its small cost is too much. It takes over at a risk of about one in a hundred. Declining takes over only at {{decline_cut}}, when most such payments are fraud.

{{figure: bands}}

Now the two payments. Approving the groceries risks a fraction of a rupee, less than any check costs, so they go through.

The laptop falls in the wide middle, so it gets a code. That costs {{laptop_usual_check}} on average, far less than approving or declining.

The costs and this sum live in a part of their own, the policy. The model says how likely fraud is. The policy says what to do about it. If a code gets dearer, people change the policy, and the model stays as it is.

The costs are only estimates, and a wrong one moves every line. So each has an owner, and a date to look at it again.

One hole is left. The code goes to Meera's number, and that number moved to the new phone this evening. If a thief moved it, the thief reads the code.

## Step 7: Give a person the few that need one {#review}

When a number has just moved, most thieves would pass the code. So the policy prices it differently, and the laptop's costs change, as {{fig:laptop-costs}} shows.

{{figure: laptop-costs@automatic}}

A code now costs almost as much as approving. Declining is the cheapest answer left, and it turns away a buyer who is probably Meera. All three are bad.

A person could find out who is buying. So add a fourth action: hold the payment, take no money, and let someone look. But there are only {{reviews_per_day}}.

> Think first: People can look at only a tiny share of payments. Which ones should they see?

| Option | Verdict |
|---|---|
| The riskiest first | Breaks: nearly all of those are fraud, so declining is already right, and a person changes nothing |
| The largest first | Breaks: a large payment at a tiny risk needs nobody, and it takes the place of a doubtful one |
| The largest saving first | Our pick |

A review saves the difference between two costs: the cheapest automatic answer, and the cost with a person. A person isn't free or perfect. A few thieves still get by, a few good buyers are turned away, and the reviewer is paid.

{{figure: laptop-costs}}

Even so, a review cuts the laptop's cost to about a quarter. That saves {{laptop_saving}}.

On hold, the laptop joins the **review queue**: payments waiting for a person, in the order they should be looked at. Ours is ordered by what a review saves.

Places go out through the day, so each hour has its share. As that share runs out, the saving needed to win a place goes up. We call that moving line the bar.

{{figure: review-bar}}

The last payment to win a place today saves {{review_bar}}. The laptop is far above that, so it's in. The groceries couldn't save even one rupee. A payment under the bar gets its cheapest automatic answer.

Where the code can be trusted, it nearly always beats a person. So most places go to payments like this one, where it can't.

The reviewer asks about past orders, which a thief wouldn't know, and where the laptop is going. It's Meera. She bought a new phone this afternoon, and kept her number. The reviewer approves the payment.

It cost her some minutes with "pending" on the screen, and a few buyers would have left. A hold that nobody reaches has to end too, and Go deeper shows how.

So far, the design answers the kinds of payment it has learned about. The next attack is one it hasn't.

## Step 8: See a new attack before its labels {#new-attack}

A group of thieves has a list of stolen cards, and wants to know which still work. They try them at a top-up shop. The amounts are small, and each card is used once, from a new phone.

One at a time, these payments look cheap and harmless, so we approve them. No label will say otherwise for weeks.

{{figure: shift}}

> Think first: An attack began an hour ago, and its first labels are weeks away. What could tell us today?

Don't watch the fraud rate. It counts confirmed fraud, so it stays calm while the money goes. Training every night doesn't help either: the payments of last night have no labels.

Watch what needs no label: what comes in, and what we answer. When live payments move away from the ones the model learned from, that's **drift**, and it shows at once.

A monitor reads the decisions as they're made. It compares each shop, country and kind of phone with the same hour in past weeks. It counts the tries, the new phones, and how often we send a code.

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

With that fixed, the new model answers for a small share of accounts. The share grows while its answers stay sane and fast. Accounts are split by a fixed rule on the account number, so a buyer always meets the same model.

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

Why save the chance? Because each of these rows stands for the thousand declined like it, and in every test it counts for all of them.

In training we cap that weight, to keep one odd row from dominating. But a cap distorts the scores, so we check them again at full weight.

It must be chance alone. Approving the declines that look safest would teach us about those, and nothing about the rest.

The draw approves {{random_per_day}}, and that's enough. Say one decline in a hundred is the same mistake. A few months of draws approve enough of them to see that most were good. A rarer one takes longer.

We pay for this with some fraud, approved on purpose. It's tiny beside the fraud we miss anyway. The draw never overrides a hard block. It also stops for the day once the money at risk reaches a cap the business agreed.

It's slow, too. Labels take two months, and then a model has to be made, so a bad habit can last a season. Buyers who appeal are the faster way to hear.

And some payments have no chance at all, such as those a hard block stops. We can't learn about them, so we report them apart.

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
6. A single line: price each action, and take the cheapest.
7. Three bad answers: a person, for the payments where a review saves the most.
8. An attack with no labels: watch what comes in and what we answer, and cover the gap with a rule.
9. A new model: let it score before it acts, and look shop by shop.
10. Declines nobody hears about: approve a few at random, and save the chance.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a signal is late or missing {#late-signals}

Reading the signals, scoring and saving take {{path_ms}}, which leaves {{spare_ms}} for a bad day. The reads start together. Each gets a short limit, and when it passes, the decision goes on without the late ones.

{{figure: timeout}}

Suppose the tries on the card don't arrive. Writing zero would be wrong: it says "this card was quiet", and that's a good sign. So we mark a gap. The model has met marked gaps in training, so it knows what they're worth.

A buyer with no history is a gap too, not a risk. And a count that has fallen behind is used with its age beside it. During a burst of tries, a count from ten minutes ago is badly wrong.

If the model itself is down, the rules answer alone. Small payments go through, large ones get a code, and every decision is marked as made without a model.

### When checkout asks twice {#asked-twice}

We answer "hold", but the connection drops, and checkout hears nothing. So it asks again. If we treat that as a new payment, the laptop takes two review places, and its own first try counts against it.

Checkout sends the same payment id each time. The decision service looks for that id first, and if there's a saved answer, it gives the same one again.

{{figure: retry}}

The signals, the risk, the answer and the review place are saved in one transaction, so there's never a place without a decision. The same transaction saves a note of what to send on, to the review queue and the training table. A small job sends the notes later, and may send one twice, so readers skip repeats by id. That pattern is called an outbox.

If the save can't finish in time, we answer "try again". We never give an answer we didn't record.

### When reviewers can't keep up {#full-queue}

On a festival evening, people can't look as fast as the doubtful payments arrive. The bar does most of the work: as places run out, it takes a larger saving to win one.

{{figure: review-full}}

Some holds still won't be reached. After {{hold_minutes}}, a hold ends with whichever automatic answer is cheapest, and the record says that no person saw it. Waiting too long is never a reason to approve.

The bar also says when to hire. At the laptop's doubt, a payment needs to be at least {{bar_amount}} to win a place. And the last place of the day saves far more than the {{review_cost}} that a review costs. So each new reviewer would pay for themselves, and the bar falls as they join.

### Fraud nobody reports, and reports that aren't fraud {#unseen-fraud}

Our labels trust silence. Two things can make silence wrong: a report that got lost on the way, and a fraud that the cardholder never noticed.

{{figure: survey}}

For the first, send the bank a random sample of payments, and ask what it knows. Watch the reports themselves too. If a bank's feed stops, measured fraud falls, and the charts look wonderful.

For the second, the bank can't help. Nobody told it either. So pick some approved payments with no report, at random, and ask the cardholder, "Was this you?" Ask somewhere the thief is unlikely to be, such as the bank's app.

Suppose nobody says "not me" in two months of asking. That doesn't prove there's no hidden fraud. It puts a ceiling on it: among payments with no report, almost surely under {{survey_bound}} are fraud.

Some reports aren't fraud either. A buyer who did buy the laptop may dispute it anyway. A person judges those, and they're counted apart.

### Testing on old payments {#offline-tests}

Before a new model scores anything live, it's tested on old, labelled payments. Two questions matter. **Precision** is, of the payments we stopped, the share that really were fraud. **Recall** is, of all the fraud there was, the share we stopped.

Each is easy to raise alone. Stop everyone, and recall is perfect; stop almost no one, and precision can be. So fix what we can afford, such as the review places and the codes, and compare how much fraud each model catches with that.

{{figure: goal}}

Three things keep the test fair. Train on earlier payments and test on later ones, since a random mix lets the model see the future. Keep each attack on one side, or it scores well by knowing the same thieves. And test on payments nobody sampled.

Then read the result in slices: new accounts, each country, each kind of shop. A model can be better overall and worse for people who joined last month.

The live comparison has a trap too. The accounts on the old model see {{control_frauds}} in the test, which sounds plenty. But one group of thieves makes thousands of them, so count accounts and attacks, not payments, when you ask how sure you are.

### A ring behind many accounts {#rings}

Six accounts each buy something small. Each has a clean card, and no past. One at a time, there's nothing to see.

Together, they share a phone and an address. That's a ring: one group of thieves working through many accounts.

{{figure: ring}}

Start with counts, since we already have a place for them. How many accounts has this phone used this week? How many cards have paid for things sent to this address?

Shared doesn't mean guilty. A family shares a phone, and a hostel shares an address. That's why a count is one signal among others, and not a rule.

A model that reads the whole web of accounts can find rings that counts miss. It's slower and harder to explain, so it has to beat the counts first.

Thieves also learn by trying. A burst of small payments may be someone looking for our lines. So limit how many tries a card, a phone or a shop gets in an hour, and never say which sign gave a payment away.

### Reasons, appeals and private data {#reasons}

Every decline keeps its reason: the rule that matched, or the few signals that moved the score most. A reviewer sees them on opening a payment. An auditor can see them a year later, with the model and the policy that were live that day.

The buyer gets a plain reason and a way to appeal. They don't get the line itself, or the sign that mattered, because a thief reads the same message.

An appeal that succeeds is a label too. But only some people appeal, so mark where the label came from, and don't count it as a random one.

Keep card numbers out of all this. The records hold a token that stands in for the card, and they're deleted on a set date. And check who gets declined, by country and by kind of buyer, since a model can be unfair without anyone choosing it.

### Counting a random approval {#random-rows}

Each random approval was one draw among many, so it stands for {{random_weight}}. Count it that many times, and the share of good buyers among our declines comes out right on average.

It's the same idea as step 5. Any row kept by chance can be counted at one over that chance, and the real rates come back.

Sampling distorts a score. Full weights restore it. A cap on the weights distorts it again. That's why a model trained with capped weights is checked once more at full weight.

What do we tell finance, who ask why we approve risky payments on purpose? If every one were an average-sized fraud, it would cost {{random_worst}}. The fraud we approve by mistake costs far more than that. And without the draw, nobody can say how many good buyers we turn away.

When the daily cap stops the draw, the chance is zero from then on. Save that zero, so nobody counts those hours as if a draw had run.
