## The question {#question}

Design a system that tells customers how long a food or parcel delivery will take, from the moment they order. A time that's too early spoils someone's evening, so people should be able to count on what we show.

{{figure: question}}

We'll follow one dinner. It's a wet Friday, and at seven in the evening Farah is about to order biryani from Garden Kitchen, across the river. Dinners on her route usually take 32 minutes. This one will take 52.

Dev orders from a kitchen two streets away. His dinners usually take 32 minutes too, and they're hardly ever late. We'll set him beside Farah.

Here's one problem to keep in mind. At ten past seven, Omar orders from Willow Meals, a kitchen that opened this week. The app promises dinner within the hour. The hour passes, there's still no dinner, and five minutes later he cancels.

His was one of the slowest dinners of the evening, and it has no delivery time at all, as {{fig:no-time}} shows. How could a system learn from that? The last step answers it.

{{figure: no-time}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the customer see, and when? | A range: a likely time, and a later time to count on. First while they browse, then at checkout, and again if something real changes. |
| When is an estimate wrong enough to hurt? | When the food comes after the later time. Keep that promise for {{promise_pct}} of deliveries. A very late promise hurts too, because people order elsewhere. |
| How many deliveries, and how fast must we answer? | About {{deliveries_per_day}}. Checkout waits at most {{answer_ms}}. |
| What can we read? | The order, the route and its travel time, the traffic, the weather, how many couriers are free, and how busy the kitchen is. Other teams own those. |
| How do we learn when the food arrived? | The courier taps "delivered", and the courier's phone shows when it reached the door. Each order also tells us when it was accepted, picked up or cancelled. |
| What does the app show today? | One usual time for the area. It's often too early. |
| Food only, or parcels too? | Design it for food. Say at the end what changes for parcels. |

So we build a service that answers with two times, at checkout and again as the order moves on. It learns from what really happened. It also has to notice a bad evening while it's happening, and replace its own model safely.

To see if we're doing well, we count two things together, as {{fig:goal}} shows: how often the later time is kept, and how wide the range is. One alone is easy. Anyone can keep a promise of three hours.

{{figure: goal@live}}

We judge the promise as it was shown at checkout, in every city, and in the rain too.

We leave out choosing the courier, finding the route and telling kitchens what to cook when. Fees, pay and refunds are someone else's too.

## The numbers that matter {#numbers}

Two numbers shape this design.

**{{promise_pct}} of deliveries by the later time.** One in ten may still miss it. So one late dinner proves nothing. Only the share over many dinners does.

**{{answer_ms}} to answer.** We need facts from several other teams, and there's no time to ask them one after another.

Size isn't the hard part here. A few guesses for each order are light work for a small model. The hard part is being honest about what we don't know.

{{all-numbers}}

## Step 1: Look up how long it usually takes {#past-orders}

Farah is at checkout, and wants to know when dinner will come. Today the app shows one time for her whole area. A kitchen next door and one across the river look the same.

> Think first: We have years of past orders and no model. What time do we show Farah?

Not the map's travel time. The ride is only part of it: the kitchen has to cook, and a courier has to be found. Past orders already hold all of that.

So group them by the kitchen's area, the home's area and the time of day. For each group, keep the middle time: half took less, half took more. A job fills this table each night from the order events, the messages that say when each order was accepted, picked up and delivered. The estimate service looks up one row.

{{figure: usual-time@past}}

Ten past dinners on Farah's route have a middle of 32 minutes, so we show 19:32. An average would be worse. The slowest dinner took almost twice as long as the middle one, and would pull the average away from what usually happens.

This table is our **baseline**: the simple answer that anything cleverer has to beat. Without it, nobody could say how much a model helps.

It isn't free of trouble. A route with few past orders has to use a wider group, such as the whole city at that hour. And the table knows nothing about this kitchen or tonight.

Farah's dinner comes at 19:52, twenty minutes after the time we showed.

{{figure: usual-time}}

That's no accident. Half of all dinners take longer than the middle one.

## Step 2: Add a later time people can count on {#two-times}

Farah had timed her whole evening around 19:32, and dinner was twenty minutes late. As a promise, the middle time is broken every other time.

> Think first: The middle time is late for half of all dinners. What should we show instead?

Look at Farah and Dev side by side. Their dinners have the same middle. Hers are spread out, and his hardly vary.

| Option | Verdict |
|---|---|
| Show the middle time, and say "about" | Breaks: people still plan around it, and half are let down |
| Add the same ten minutes to every dinner | Breaks: two in ten of Farah's dinners still come later, and Dev is told to wait longer than he ever needs to |
| Show the latest time ever seen | Breaks: one terrible evening sets it, and people order elsewhere |
| Keep a likely time and a nine-in-ten time for each route | Our pick |

{{figure: same-middle@margin}}

So show two times. The likely time is the middle one, our best guess. The later time is the one that nine in ten dinners beat, so it can be a promise. Its usual name is the **p90**, since ninety dinners in a hundred come within it.

To find it, sort the ten past dinners and take the ninth, because nine of the ten come within that one. It's 48 minutes for Farah and 37 for Dev.

{{figure: same-middle}}

The promise sits late on purpose, because the two mistakes don't hurt equally. An early dinner is a small nuisance, and a late one spoils the evening. How far apart the two times are also tells people how sure we are.

The table now keeps both times for every route. Even when they're exactly right, one dinner in ten is late, and that's {{late_per_day}}. A safer promise would be a later one, and fewer people would order.

At checkout Farah would have seen 19:32 to 19:48. Her dinner still missed it. It was raining and couriers were scarce, and the table doesn't tell wet evenings from dry ones.

## Step 3: Save what we knew when we answered {#known-then}

The table can't see the rain. We can't split it further either: most rows would be empty if there were one for every mix of rain, couriers and queues. So something has to learn from dinners that were only partly alike.

That needs old dinners, with the facts as they were at that moment. Nobody kept them.

> Think first: We want to learn from Farah's order next week. Which facts about it belong in the row for 19:00?

Not everything in the order's file. By next week it holds a courier and a pickup time, as {{fig:then-and-now}} shows. A model that's given the pickup time only has to guess the ride, so it looks brilliant in tests. At the next checkout there's no pickup time to read.

{{figure: then-and-now@later}}

Learning from facts we won't have when we answer is called **leakage**. It also creeps in quietly. Look up the kitchen's average when we train, and it already includes the dinner we're trying to predict.

So write each estimate down as we make it. This record holds the order, the moment we answered (here, checkout), every fact we used and how old it was, and the times we showed. A fact that didn't arrive is marked as missing, which we'll call a gap.

The record is a frozen copy. We never look the facts up again, and never change them. Only one thing is added later.

{{figure: then-and-now}}

When the food arrives, the delivery event finds that record by its order id and its moment. It adds the minutes from that moment to the door. That's the label, the answer a model learns from.

A record with its label is one training row. Farah's says: rain, few couriers, eleven orders waiting, no courier yet, and 52 minutes.

We save a record at checkout and after, but not for the times people see while they only browse. Most of those never become orders. A cancelled order gets no label, so for now training skips its record. The last step comes back to that.

The cost is patience. Nobody kept past facts, so even the first model waits while we save some weeks of them. Every new fact we think of later waits too.

## Step 4: Let a model read tonight {#tonight}

Say we've saved some weeks of rows. Nothing reads them yet, and the table still promises Farah 19:48, the same as on a dry Friday.

> Know first: A decision tree is a short list of yes-or-no questions that ends in an answer. Boosted trees are many small ones, each adding or taking off a little to fix the mistakes of those before it. They're quick, and they handle a mix of different facts well.

Train a model that weighs the facts together. Ours is made of boosted trees, and it reads:

- the rain, the traffic and the travel time on the route
- how many couriers are free nearby
- the kitchen's queue, and its usual cooking time
- the hour, the day and the size of the order

It can answer for a mix nobody has seen before, because it leans on dinners that were partly alike. A row of a table can't. But it still has to beat the table on later evenings it never saw, or the table stays.

> Think first: How do we train a model to give a time that nine in ten dinners beat, when each past dinner has just one time?

By how we score it while it learns. The score says how much each wrong guess costs, and training looks for the guesses that cost least. We train two models on the same rows, one for each time. For the likely time, a minute too early and a minute too late cost the same.

For the later time they don't. A minute by which the food comes after our time costs {{late_weight}} as much as a minute of needless waiting. That lopsided score is called **quantile loss**.

Watch it work on ten past dinners from evenings like this one. Try a later time of 48 minutes: three dinners come after it. Add a minute, and those three are each a minute less late, while the other seven wait a minute more. The three count for far more, so move.

{{figure: weigh}}

At 55 minutes only one dinner comes later. Another minute helps that one, which counts {{late_weight}} over, and makes nine others wait. The two sides are equal, so there's nothing left to win. The score settles where nine in ten arrive, because nine kept for each one missed is the promise itself.

{{figure: reads-tonight}}

For Farah's checkout the models say 41 minutes, and 55 at the outside. This time the promise would hold.

The price is two models to look after, and an answer that's harder to explain than a row in a table.

A little later a courier takes the order, and we know where he is. Farah's screen still shows what we guessed at seven.

## Step 5: Guess again when something real happens {#ask-again}

At checkout nobody knew who would carry the dinner. At 19:16 we know. It's Joel, and he's eight minutes from the kitchen. The biggest unknown is gone, and Farah still sees the old, wide range.

> Think first: Joel takes the order. What should change in our estimate, and what should Farah see?

Make a fresh estimate at three moments: at checkout, when the kitchen accepts, and when a courier takes the order. The question changes too. It's now how many minutes are left from here.

{{figure: minutes-left}}

So one dinner gives three rows, each with its own label. If the courier changes, that's a new moment and a new record. The old ones stay.

Each guess needs two models, one for the likely time and one for the later time. We'll call them a pair. The choice is whether the three moments share one.

| Option | Verdict |
|---|---|
| One pair for all three, with no sign of which is which | Breaks: an empty courier could mean checkout or a lost fact, and those need very different answers |
| One pair that is told the moment | Works at a cost: minutes left are spread out far more at checkout, one pair has to fit all of that, and a change made for one moment can spoil another |
| A pair of models for each moment | Our pick |

With Joel on his way, that moment's pair says 33 more minutes, and 39 at the outside. The range on Farah's phone narrows.

{{figure: narrowing}}

She sees rounded times, and that's on purpose. A screen that moves with every guess looks as if nobody knows. So we round the likely time to five minutes, round the later one up, and change her screen only when a rounded time changes.

One thing never changes: the promise we're judged by. That's the later time she saw at checkout, when she decided to pay. If each new estimate replaced it, we could keep every promise by moving it.

The 19:55 in the picture is the model's own answer. The next step corrects it, and her promise at checkout becomes 20:00. After Joel her screen ends earlier than that, and we're still judged by 20:00.

Bad news works the same way. If a new later time falls after eight, she sees it, so she can plan. But if dinner comes after eight, the promise is broken.

That leaves three pairs of models to train, test and watch. Their later times should be kept nine times in ten, but so far that's only what they were told to aim for. Nobody has counted.

## Step 6: Check how often the promise is kept {#keep-count}

We promised that {{promise_pct}} of dinners would come by the later time. We count last week's orders, and only {{raw_kept_pct}} did. The models aimed right on old weeks, and the city has changed since.

> Think first: The model was trained to give a time nine in ten dinners beat. How do we find out whether they do?

Count, then correct. Take recent orders that the models never trained on, and take every one that ended, not only those delivered. A cancelled dinner counts as a promise not kept, even if its later time hadn't come yet. We leave out only cancels in the first ten minutes, when most people have just changed their mind.

Here are a hundred, to see how it works.

{{figure: hundred@count}}

Line up the late ones, least late first, with any cancelled ones at the far end. To get from eighty-four kept promises to ninety, we need six more. The sixth in that line came {{shift_min}} late. So add {{shift_min}} to every later time, and six more are kept.

{{figure: hundred}}

That's **calibration**: making nine in ten mean nine in ten. If too many promises are kept, the same sum takes minutes off.

Farah's later time at checkout was 19:55. With the correction it's {{dinner_later}} after seven, and her screen rounds that up. Her promise is now eight o'clock.

Each city gets its own correction for each moment. Before we use one, we try it on newer days than those it came from. It never moves the later time before the likely one.

A hundred dinners are too few for a real correction. By luck alone, the share we count could be {{small_error}} away from what we'd find if we counted far more. With {{local_rows}}, the least we accept, it's within {{count_error}}.

That's if each dinner went wrong on its own. One wet evening spoils many together, so the count is shakier than that, and the dinners must come from many evenings. A smaller place uses a wider area's correction.

Always read two numbers together: the share of promises kept, and the width of the range. A rise in the first alone proves nothing, because wider ranges do that too.

But a city can be right on average and wrong in one corner. So we also count by area, hour, rain, kind of kitchen, and whether facts were missing. A corner that keeps missing gets its own correction if it has enough dinners. If not, someone looks for the fault.

A kitchen that opened on Tuesday has hardly anything to count, and Omar is about to order from one.

## Step 7: Borrow history for a new kitchen {#new-kitchen}

Willow Meals has cooked {{own_orders}}, each in {{own_prep}}, on quiet afternoons. Taken at face value, it's far quicker than kitchens like it. On a Friday evening, Omar would get a promise it can't keep.

{{figure: few-orders@own}}

> Think first: A kitchen has had a handful of orders, all quick. What cooking time do we believe?

| Option | Verdict |
|---|---|
| Its own average | Breaks: a few quiet afternoons become a promise for a Friday night |
| The city's average, until it has enough orders | Works at a cost: it's safe, but it ignores what we learn each day, then jumps on the day the limit is reached |
| Mix the two, and let its own orders count for more as they come | Our pick |

Give every new kitchen a past it hasn't had. Start it with {{borrowed_orders}}, as if they were cooked at the usual speed for its area and kind of food. Its own orders are added one by one. How many to lend is a setting, and we pick the one that guesses best on later weeks.

Kitchens like this one take {{area_prep}}. Average the borrowed orders with its own few, and we get {{mixed_prep}}. At first the borrowed ones decide. If it stays quick, some weeks later its own do.

{{figure: few-orders}}

This pull towards the group is called **shrinkage**.

The models read the mixed time as the kitchen's cooking time, and beside it the number of real orders. They've met new kitchens in past rows, and those vary more. So they set the later time further out. Omar, ordering at ten past seven, gets a range that ends a full hour later.

For a few weeks, then, a truly fast kitchen looks slower than it is. And borrowing spreads mistakes: if the whole area is wrong, so is the newcomer.

Rain, traffic, couriers, kitchen and route: each estimate now needs facts from five places. Any of them can be slow.

## Step 8: Answer in time when a fact is late {#slow-source}

On a wet Friday everyone wants the same facts, so traffic, couriers and kitchens all slow down together. Ask {{fact_sources}} in turn, with {{facts_ms}} for each, and a bad moment takes {{serial_facts_ms}}.

Checkout waits only {{answer_ms}}.

{{figure: five-asks@in-turn}}

> Think first: Traffic hasn't answered and Farah is looking at the checkout screen. What do we do?

Ask every source at the same moment, and stop listening at one cutoff. However many are slow, the wait is one cutoff and no more.

{{figure: five-asks}}

Whatever hasn't come is marked as a gap. We don't write zero, which would say the roads are empty.

We don't use old traffic either. The model would take it as fresh, and give a narrow, confident range for a road that has since jammed. So past {{fact_age_min}}, a traffic or courier fact counts as a gap too.

The model answers with what it has. The saved rows hold few gaps, so in training we hide more facts, to teach it what to do without them. Some we hide one by one, and some together, as a storm does. With less to go on, it sets the later time further out.

So if traffic had failed for Farah, she'd still get her answer on time. Her range would end a little later, which makes a broken promise less likely but doesn't rule it out. That's why step 6 counts orders with gaps apart.

If the models themselves are down, the table answers, with a more cautious later time than usual. That's a **fallback**: the simpler answer we give when the usual one can't be had. The table already does this job for people who are only browsing.

An honest wide range still loses orders, so we count how often facts are missing. While a source stays down, everyone gets a wide range.

Now every order gets an answer in time. Then somebody brings a new model, and says it's better.

## Step 9: Test a new model by area and hour {#fair-test}

The new model guesses closer on old dinners, so we give it to half of Friday's orders. It shows sooner times, and more people order. Now couriers run short for everyone. The old model's dinners come late too, and the test says the two are equal.

{{figure: shared-couriers}}

> Think first: The new model does better on old dinners. How do we test it on real ones?

| Option | Verdict |
|---|---|
| Switch if it does better on old dinners | Breaks: they can't show how people and couriers react to the times we show |
| Split the orders of each area in half | Breaks: both halves use the same couriers, so each model changes the other's result |
| One group of cities for each model | Works at a cost: it's clean, but there are few cities and they differ, so it takes far longer to be sure |
| Whole areas take turns, a few hours each | Our pick |

Give a whole area to one model for a few hours, then to the other. Chance decides which goes first, over many areas and several weeks. This is a **switchback** test.

{{figure: zone-hours}}

Now rain falls on both models, and neither takes the other's couriers. Neighbouring areas that lend each other couriers take their turns as one. We leave out the start of each turn, while dinners from the last one are still on the road. An order keeps the model it started with.

Then we compare turns, not single orders: checkout promises kept, the width of the ranges, how many people ordered and how many cancelled.

It's slow, since a turn is one result however many orders it holds. So a model has to earn it.

First it must do better on later weeks it never saw. Then comes a silent run: it answers live orders, but nobody sees the answers. That shows up missing facts and slow replies.

Most new models need less. Every week we retrain: we train the same models again, with the newest rows. The facts and the promise haven't changed, so a retrain skips the turns.

After its silent run it answers a small share of orders, then all. The old model stays ready, so we can go back at once.

A test says which model is better over weeks. Tonight, at half past seven, the rain turns into a storm.

## Step 10: See a bad evening as it happens {#storm}

Roads flood from half past seven. At eight we look at the dinners ordered since then that have arrived. Every one was quick, so all looks well. Of course it does: the slow ones are still out.

{{figure: quick-first}}

> Think first: A storm began half an hour ago. How can we tell that our times are wrong, before the late dinners arrive?

Count promises when they fall due, not when the food arrives. Say it's ten past eight. Take every order in Omar's area whose later time was after 20:00, up to and including 20:10. Did the food come by that order's own later time?

If not, the promise is already broken, and we don't need to know how late the dinner will be. Cancelled orders count as they did in step 6: broken, unless the cancel came in the first ten minutes.

{{figure: due-now}}

These dinners were ordered just after seven, and the storm caught them on the way. A hundred fell due, and only 71 came in time. On an ordinary evening it's about ninety, give or take a few by luck. When live conditions move away from what the models learned, that's **drift**.

A monitor, a job that does nothing but count, checks each area every few minutes. It needs about a hundred orders before it speaks, so a quiet area is counted with its neighbours. When the share is lower than luck can explain, new estimates there get a later end, by a few minutes at a time and up to a limit.

The count runs about an hour behind the estimates. So the later end stays until orders that were given it have fallen due, and then eases slowly. Otherwise the area would flip back and forth.

People who already ordered are told that theirs is running late. Whoever is on call, the person who answers alarms that night, is told too. A longer range can hide a fault as well as a storm.

We don't retrain during the storm. The last hour has labels only for the quick dinners, so a new model would promise even sooner times. The night's rows join the next training run. If a source was broken, its rows are left out.

An hour is a long time to wait for bad news. So we also watch what changes first: how many couriers are free, how long the kitchens' queues are, and how many facts are missing.

Omar's promise is broken. Five minutes later he cancels, and his dinner will never arrive.

## Step 11: Learn from dinners that never came {#never-came}

This is the problem from the start. Omar waited 65 minutes and gave up. With no delivery time there's no label, so training still skips his record. The next model learns only from dinners that people were willing to wait for.

> Think first: Omar cancelled at minute 65. What should his order teach the next model?

Take ten dinners like his. Eight arrived, the slowest after 58 minutes, and two were cancelled later than that. Leave those two out, and 58 minutes covers everyone we can see. But that's only eight of the ten.

{{figure: ten-dinners}}

| Option | Verdict |
|---|---|
| Leave cancelled orders out | Breaks: the slowest dinners are the ones people cancel, so every model learns that dinners are quicker than they are |
| Say that his took 65 minutes | Works at a cost: it's better than nothing, but the dinner was nowhere near the door, so it still teaches a time that's too early |
| Say that it took more than 65 minutes | Our pick |

So his row stays, and its label says "more than 65". We stopped seeing the outcome before it ended. That's called **censoring**.

The score from step 4 can learn from "more than", because it hardly needs to know more. The later time is pushed by how many dinners come after it, not by how far after.

{{figure: which-side}}

Say the model tries a later time of 60 minutes. Omar's dinner comes after that for sure, so it counts like any other late one.

Say it tries 80. Now we can't tell whether his dinner would have come before that or after. So we ask the similar dinners that were still on their way at minute 65.

In training every dinner counts once. We take Omar's one count and split it evenly among those similar dinners, so each of them counts a little more. If most of them came within 80 minutes, most of his count says 80 is enough. The rest says it's too early.

We do the splitting before training, so the models need only a count for each row. The likely time learns from the same rows.

An order cancelled after three minutes goes the same way. Nearly every dinner was still out at that point, so it changes almost nothing. An order the kitchen refused was never a delivery, and we count it apart.

This rests on a guess: that a cancelled dinner would have gone on like the similar ones. Someone who can see that no courier is coming is more likely to cancel, so it's still a little hopeful.

So we report the promise two ways. The careful count from step 6 calls a cancel broken, and the other leaves out orders cancelled before their later time. The truth lies between. Omar cancelled after his, so his promise is broken either way.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Farah at checkout.

{{figure: flow-checkout}}

Then a courier takes her order, and the range narrows.

{{figure: flow-courier}}

After the door, her dinner and Omar's help to teach the next models.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend most of your time on the promise: what the later time means, what was known when we said it, and how often it's kept. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the customer sees, which mistake hurts, what we can read |
| 10 | Steps 1 to 3: the usual time, a later time, saved facts |
| 12 | Steps 4 to 6: the models, the three moments, counting kept promises |
| 7 | Steps 7 and 8: a new kitchen, a slow source |
| 10 | Steps 9 to 11: a fair test, a storm, the cancelled orders |

Say early that cancelled orders have no delivery time, even if you only fix it at the end.

Expect a push on when a dinner was really delivered, on a reply that gets lost, or on a closed bridge. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one usual time, and let three dinners break each design in turn.

1. No model yet: the middle time of past orders, the answer to beat.
2. A time that's late for half: show a second one that nine in ten beat.
3. Facts that change: save what we knew, and train only on that.
4. An evening like no row in the table: two models read the facts together.
5. News along the way: guess again, and keep being judged by checkout.
6. A promise nobody counted: count it, then move every later time a little.
7. A kitchen with a handful of orders: lend it a past.
8. Slow sources: ask them together, cut off, and mark the gaps.
9. A better model, perhaps: let whole areas take turns, since they share couriers.
10. A storm: count promises as they fall due.
11. Dinners that never came: keep them, as "more than".

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When was it really delivered? {#at-the-door}

Every label leans on one tap by the courier. Some tap at the gate, to save time later. Some ride off, and tap ten minutes after.

{{figure: tap-and-door}}

So check the tap against the phone's place at the door. Where the two agree, use the tap. Where they disagree by much, the row stays out of training, and we count how often that happens. A jump in that count means something broke, such as a new version of the couriers' app.

Sometimes a time is corrected days later. Then the label gets a new version, and the saved facts stay as they were.

And wait before using a day's rows. A day taken too early holds only its quick dinners. Use it once all its orders have ended.

### Guess cooking, waiting and riding apart? {#parts}

A dinner has parts: cooking, finding a courier, and the ride. Guessing each apart shows which one went wrong, and lets each team fix its own.

{{figure: three-parts}}

But the parts can't simply be added. Cooking and finding a courier happen at the same time. And three nine-in-ten times added together come out far too late, because the parts rarely all go wrong on one evening.

So guess the whole, and feed it the parts' own guesses as facts. When promises break, look at the parts to see where.

One part can grow without warning. Joel may be given a second bag, and another door comes first.

{{figure: second-stop}}

At checkout nobody knows that, so it's one reason the range is wide. Once it happens, the stop before yours is a fact, and we guess again. The promise from checkout still counts.

### One model for every city, or one each? {#one-or-many}

One model, with the city and the hour among its facts. A small city has too few wet Fridays of its own to learn from. Rain slows bicycles much the same everywhere, so it borrows that from the others.

What differs between cities is handled where it's cheap. Each city has its own correction from step 6. New kitchens borrow from their own area, not from the world.

A city gets its own models only when those beat the shared ones there on later weeks. Then somebody has to train, test and watch them, so the gain must be worth it.

### Testing on later weeks {#later-weeks}

Train on older weeks, work out the correction on the next ones, and judge on the newest. A random split would put the same wet evening on both sides. The model would know that evening already, and look better than it is.

Each time gets its own check. For the likely time, ask how many minutes it's usually off. For the later time, ask how often it's kept, and how wide the range has to be.

{{figure: goal}}

Then read both by city, hour, rain and new kitchens. A model can improve on quiet afternoons, get worse on wet evenings, and still win on average.

The two models are trained apart, so now and then the later time lands before the likely one. We move it up to the likely one, and count how often that happens. Many of them mean one model is badly off.

### Save first, then reply {#saved-first}

A promise we didn't save can't be checked, and it can't teach us anything. So the record is saved before the reply goes out. After the facts and the models there are {{spare_ms}} left, and the save has to be confirmed inside them.

If it can't be, the table's cautious answer goes out, marked as unsaved. We count those, and stop releasing new models until the saves recover.

The fast store keeps a record for {{keep_days}}, which covers the labels, the counts and the corrections. Older rows move to cheaper, slower storage, where the trainer reads them.

Replies get lost too, and then the app asks again.

{{figure: asked-again}}

It sends the same request id, a tag that says it's the same question. The service finds the saved times and gives them again. A fresh guess could differ by a few minutes, and then nobody could say which promise we made.

### When a closed bridge makes all history wrong {#closed-bridge}

At six the bridge closes. Every dinner across the river now takes the long way. Borrowing from the area doesn't help, because the whole area is stuck.

Look for evidence in the order it arrives. First the road team's notice, then couriers who stop moving at the bank, then promises falling due. The delivery times come last of all.

So a notice can move an area to a cautious later time before anyone is late. It has an owner and an end, or it stays on long after the bridge opens. When even that can't be trusted, the app may stop taking orders across the river. That's another team's call, and our range is what they decide on.

### Our promise changes the evening {#own-effect}

The time we show isn't only a forecast. A later one sends people elsewhere, so fewer orders come and couriers are freer. A sooner one does the opposite.

Dispatch, the team that gives orders to couriers, reads it as well. It may hurry the orders that are close to their promise, so some dinners came quickly only because we had promised it. When that rule changes, the old rows mislead us. So its changes are announced, and we retrain on rows from after them.

And some people never become rows. They saw the time and closed the app. Only the count of orders shows them, so we keep it beside the promises kept.

### What changes for parcels {#parcels}

Days take the place of minutes, so labels come late. The newest days hold only the quick parcels, which is step 11 again on a larger scale: the rest are "more than two days so far".

The moments change too. We guess again at each scan, when a parcel reaches a depot or leaves it. Traffic matters less than weekends, or than catching the day's last truck.

The promise is a day, or a window of a few hours. The two times, the saved facts, the count and the unfinished rows all stay.
