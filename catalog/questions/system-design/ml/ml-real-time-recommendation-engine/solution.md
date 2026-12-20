## The question {#question}

Design a recommendation engine that updates suggestions within seconds as a user clicks, searches or buys, so the next page reflects what they just did. Events arrive as a constant stream from a very large user base, and each suggestion must come back within a fraction of a second.

{{figure: question}}

We'll follow one shopper. Arjun buys phone accessories and books from a large online shop. Tonight he signed up for his first trail run.

At 21:00:00 he searches for trail running shoes, for the first time, and opens a shoe called the Kestrel. At 21:00:20 he goes back to his home screen. What should it show?

Today it shows the list made last night: a phone case, earphones and a novel. Nothing on it knows about the search. We'll follow that search through every design, and count how many seconds it takes to reach his screen.

One more item waits in the background. The Osprey is a new trail shoe, listed at 18:00 today. Keep it in mind: later we'll ask whether it ranks low because it's worse, or only because it's new.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Purchases, and visits where people stay on what they opened. A click left after a few seconds counts for nothing. |
| Where are the suggestions shown? | The home screen's list, and a strip under each product page. One engine serves both; the page is one of its inputs. |
| What does fresh mean? | What someone does should show on their next page. Take a tap as usable once a list can read it: within {{tap_target}}. |
| How many people, taps and items? | {{dau}} on a usual day. Each asks for {{lists_per_user}} and makes {{events_per_user}}: clicks, searches, cart adds, purchases. The catalogue holds {{catalog}}. |
| How fast must a list come back? | Within {{latency_budget}}, inside our servers. A list shows {{shown_per_request}}. |
| What runs today? | A nightly job writes each person's list. |
| What do we log? | Every tap, with the time it was made and an id the phone gives it. Lists aren't logged yet. You can add what you need. |
| Can we test on real people? | Yes, on a share of them, for as long as you need. |

We call every click, search, cart add and purchase a tap. So we build a service that answers each list request in time, with whatever the person did seconds ago. It must also learn from what people did with the lists they saw, keep giving sane lists when taps surge, and prove that being fast pays.

What does doing well mean? The business wants purchases and visits that last, and we'll count those per person in a live test. The model can't learn purchases directly, as step 5 shows, so it learns something close to them. {{fig:goal}} shows the levels, filled in step by step.

{{figure: goal@online}}

Beside the goal sit two limits. Every list arrives within {{latency_budget}}, even at the busiest hour. And a list is never empty: if fresh data fails, it falls back to older data, and we can see that it did.

We leave out search ranking itself; we only use the search words. Ads, prices and stock are someone else's. And another service marks what may not be shown, such as items a seller pulled. We drop whatever it marks.

## The numbers that matter {#numbers}

Four numbers shape this design. Two of them are clocks, and {{fig:clocks}} sets them side by side.

**{{tap_target}} from a tap to a list.** A batch job, however often it runs, can't cross the system that fast. So taps have to flow through a stream.

**{{latency_budget}} to build a list.** A list built on request has this long. So the catalogue is cut to a few hundred items before any model reads it.

**{{peak_event_qps}} at the busiest hour.** No database row per tap can take that. Taps go onto a log split by person, and a stream job keeps a small state for each person.

**{{sensitive_pct}} of lists follow a fresh tap.** Only these lists can change when taps arrive faster. That decides how big a live test must be.

{{figure: clocks}}

{{all-numbers}}

## Step 1: Show last night's list {#nightly}

Arjun opens his home screen, and it needs a list within {{latency_budget}}. The shop has a nightly job and a log of taps. It has no model.

> Think first: Arjun wants his home screen, and nobody has trained a model. What can answer him today?

Use what runs today. Each night a job reads yesterday's taps and writes a list for every person. It takes best-sellers in the categories they browse. It adds items that people often open next to the ones this person opened yesterday.

The job writes each list to a key-value store: a table that returns one row by its key, here the person's id, in a millisecond or two. When the app asks, a list service looks the row up and returns it.

This needs no training, and it never fails to answer. It stays to the end of the design. It's the list we fall back to, and the one every model must beat.

{{figure: two-screens}}

Here's Arjun's evening. He searches at 21:00:00 and opens the Kestrel. At 21:00:20 his home screen shows a phone case, earphones and a novel. His search reaches a list tomorrow, after he has bought his shoes somewhere else.

Why not train a model now? A model learns from lists and what people did with them. Lists aren't logged yet, so there is nothing to learn from.

The cost is age. A list is up to a day old, and whatever a person does today waits for tonight's run. So should the job just run more often?

## Step 2: Build the list when it is asked for {#on-request}

People come back fast. {{sensitive_pct}} of lists are asked within {{refresh_minutes}} of the same person's last tap. Arjun's came twenty seconds after his search. A list made before a tap can't show it.

> Think first: Arjun asks for a list twenty seconds after his search. When must that list be made?

The answer people give first is to run the nightly job every few minutes. {{fig:when-built}} puts it on Arjun's evening, with a run every {{refresh_minutes}}.

{{figure: when-built@every-few}}

The run under way at 21:00:20 began before his search. So the list he gets still shows the phone case. The shoes arrive with the run that ends at 21:03, after he has left.

It goes wrong again at 21:04:10. He bought the Kestrel at 21:04:00, and the newest list was made before that. So his home screen offers him the shoe he just bought.

And it's wasteful. A run every {{refresh_minutes}} builds {{rebuild_ratio}} as many lists as anyone asks for, mostly for people who are asleep. Rebuilding only the people who just tapped is closer, but it still lags by a run.

| Option | Verdict |
|---|---|
| Rebuild every list each night | Breaks: Arjun's search waits a day |
| Rebuild every list every {{refresh_minutes}} | Breaks: the run under way at 21:00:20 began before the search; and it builds far more lists than are asked for |
| Build each list when it is asked for | Our pick |

So stop making lists ahead. When the app asks, the list service builds the list there and then, from whatever it can read about the person at that moment.

{{figure: when-built}}

This makes speed a target we can measure. **Freshness** is how long a tap takes to reach the lists that can use it. Our target: every tap but the slowest hundredth is usable within {{tap_target}}.

We measure it two ways. First, the age of each tap when a list can first read it. Second, the share of lists that missed a tap older than the target. The app sends the time of its own last tap with each request, so the service can tell.

The cost moves to the request. Every list is now built inside {{latency_budget}}, {{peak_rec_qps}} at the busiest hour. Everything a list does must fit that time.

And built from what? At 21:00:20 the search exists only in the log of taps.

## Step 3: Carry each tap to the list in seconds {#tap-path}

Twenty seconds after the search, the list service needs to know about it. The nightly tables don't have it. And the list has {{feature_ms}} for all its reads.

> Think first: The search was made at 21:00:00. How does it reach a list asked for at 21:00:20?

| Option | Verdict |
|---|---|
| Query the raw log of taps when a list is asked for | Breaks: it holds a day of everyone's taps, far too much to scan in {{feature_ms}} |
| Have the app's server write each tap into the person's row | Works at a cost: fine for one person's own taps, but counts across people still need a job, and a retried tap is written twice |
| Let the phone send its last taps with each request | Works at a cost: no delay, but it misses taps from his laptop and anything across people. Step 11 uses it as a fallback |
| A log, and a stream job that keeps each person's state | Our pick |

Put every tap on a log: an ordered record that many readers can follow, such as Kafka. The log is split into parts by person id, so each person's taps stay in order in one part.

A stream job reads the log as it grows. This is **stream processing**: a job that reads events as they arrive and keeps its results up to date. For each person it keeps a small state: their last twenty taps, and counts by category over the last half hour.

It writes that state to a live store, keyed by the person's id. Beside it go a few counts by item, such as what is opened most in each category in the last ten minutes. The list service reads one row.

{{figure: one-tap}}

Here are the hops for Arjun's search.

1. The phone sends the search, and it lands on the log in {{ingest_s}}.
2. The stream job adds it to Arjun's state in {{stream_s}}.
3. The store makes the new state readable in {{store_s}}.
4. At 21:00:20 the list service reads that one row.

That's {{tap_seconds}} in all, with {{tap_spare}} to spare. So the search is readable at 21:00:04, sixteen seconds before he asks.

These are usual times. The spare second covers a slow tap, such as a phone's retry or a busy part of the log. A tap later than the target still reaches the state, only late. Step 2's second measure counts the lists that missed it.

One more rule. A small function turns a list of taps into the model's inputs. The stream job uses it, and later so does training, so the two never count differently.

The cost is a second system that never stops. At the busiest hour the log and the stream job take {{peak_event_qps}}, and each tap writes a few rows. The state must stay small, or reading it eats the list's time.

Now the service knows Arjun searched for trail shoes. Which items does it even look at?

## Step 4: Find a few hundred from the last taps {#few-hundred}

The list has {{rank_ms}} for its ranker: the model that scores each item. At that pace, each score takes {{per_score_us}}.

Scoring all {{catalog}} for every list would need {{catalog_cores}} at the busiest hour.

> Think first: The catalogue holds {{catalog}}. How many can one list afford to score, and which ones?

No fleet is that large. So pick a short list first, cheaply, and score only that. Picking a few hundred items cheaply, before a model scores them, is **candidate retrieval**.

A few finders each return a hundred or two, and the list service merges them:

- items people opened next to the item Arjun last opened, from a table built each night;
- best-sellers for his last search's words;
- what is opened most in those categories in the last ten minutes, from the stream's counts;
- his nightly list, so the page is never empty.

{{figure: funnel}}

Each finder takes Arjun's last taps as its question. Most of their tables are a day old, but the question is seconds old, so the short list changes within seconds.

At 21:00:20 the finders bring the Kestrel, the Marlin and other trail shoes from his search. Running socks come from what people opened after the Kestrel. The Osprey comes from the last ten minutes' counts, and the phone case from his nightly list.

The ranker then scores {{ranked_per_request}}. For now it orders them by a simple count, how often each was opened in the last ten minutes. Step 7 puts a model there.

A learned finder could be a fifth: it turns the last taps into a point, a list of numbers where near means alike, and looks up the items nearest it. Go deeper shows one. These four need no training, so they come first.

The cost: an item no finder brings can't be shown, however well the ranker would score it. So we measure the finders alone: how often the item a person stayed on was on the short list at all.

Now, which of these few hundred does Arjun want? To learn that, the ranker needs an answer from the past. A click?

## Step 5: Count a visit that lasts, not a click {#lasting-visit}

From his new list, Arjun opens the Marlin, a shoe with a bright photo. He leaves after four seconds. A model that learns from clicks would count that as a win, and put the Marlin first for everyone.

> Think first: How do we know a suggestion on Arjun's list worked, and when do we know it?

Say what a good suggestion is before we learn one. First, every list is now logged: the list service puts each list it shows on the log, with a request id and its items. Every tap made from that list carries the same id.

A **label** is the answer we give a shown item, yes or no, for a model to learn from. Ours: a shown item is a yes if the person opened it and stayed {{engaged_seconds}}, or added it to the cart. Anything else is a no.

Each shown item makes one training row: the item, the inputs the model reads, and its label. This row is an example to learn from, not a row of the key-value store.

| Option | Verdict |
|---|---|
| A click | Breaks: it rewards the bright photo that people leave in seconds |
| A purchase within a day | Works at a cost: the right goal, but rare, and final only a day later |
| A visit of {{engaged_seconds}}, or a cart add | Our pick: common, close to a purchase, and final within the hour |

The stream job joins each tap to its list by request id. A row is final {{engaged_settle_minutes}} after its list, when a visit that starts late has had time to last. A tap from somewhere else, such as the search results, joins no list and makes no row.

{{figure: three-shown}}

Take three items from Arjun's 21:00:20 list. The Marlin was opened and left after four seconds: a no. The Kestrel got two minutes on its page and went into the cart: a yes. The phone case was shown and not opened: a no.

All three are final at 21:30:20. His first open of the Kestrel, at 21:00:06, came from the search results, so it's no row at all.

Why not purchases? They are what the business wants, but they're {{engaged_per_purchase}} rarer than lasting visits, and one may come a day later. So the ranker learns the lasting visit, and the live test in step 10 judges by purchases.

The label has two weak spots. A no isn't always a no: an item low on the page may never have been seen. And a lasting visit only stands in for a purchase, so the live test must show that purchases follow.

The Kestrel at 21:00:20 now has a yes. What values of Arjun's go beside it?

## Step 6: Train on the values the list service read {#as-served}

The Kestrel's training row has its label. Its inputs are still missing: what Arjun had done, as the ranker would read it. A nightly job could work them out from the day's log. But by night his taps say he opened the Kestrel twice and bought it. At 21:00:20 he had opened it once, and bought nothing.

> Think first: The Kestrel's label is final. Where do we get the values to train on?

{{figure: kestrel-row@rebuilt}}

Rebuilding from the log is a different program, and it sees the whole day. So it leaks what came after the list, such as the purchase at 21:04:00. A model trained on those rows learns that people stay on what they have already bought.

It also never shows a state that was late or missing. Serving meets those every day, after a restart or on a busy minute.

That gap has a name, **training-serving skew**: training on values that differ from what the live service read. Nothing fails. The model is only worse live than its tests say.

So save the inputs at the moment the list is built. The list service writes every value it read, for the person and for each item, beside the request id. When the row is final, the label joins them.

{{figure: kestrel-row}}

Saving every input for every list is a lot to write. So every list's items are kept, and the full inputs for {{logged_pct}} of lists, drawn by a hash of the request id. Every shown item of a saved list becomes a row, so the rows keep the real mix of yes and no.

The stream job now joins taps to saved lists only. Each waits half an hour for its rows to be final, so at the busiest hour it holds {{join_lists_held}}, not every list. Other lists keep their items, and their taps can be joined at night from the log.

That is still {{training_rows_per_day}}, and more for every input we add. And a new input has no past. It must be saved for a while before any model can learn from it.

Now we have honest rows. What should a model read in them?

## Step 7: Rank by what the person just did {#last-taps}

At 21:04:10, ten seconds after he bought the Kestrel, Arjun goes home again. A ranker that reads only long-term interests now sees a man who loves trail shoes. It puts the Kestrel first.

> Think first: Arjun has just bought the Kestrel. What tells the ranker to stop showing it, and what to show instead?

Give the ranker the last taps, in order. These are **session features**: inputs that describe what the person did in the last minutes, in order. Each of the last twenty taps comes with its kind, its item and its age in seconds.

| Option | Verdict |
|---|---|
| Boosted trees, many small decision trees added up, over counts of recent taps | Works at a cost: fast and a fair first model, but counts lose the order, so bought after opened looks like opened after bought |
| A large model over the person's whole history | Works at a cost: it reads months of taps for each of {{ranked_per_request}} items, far beyond {{rank_ms}} |
| A neural network ranker, with a small part that reads the last twenty taps | Our pick |

The ranker also reads the person's long-term interests, and each item's facts and counts.

Those item reads add up: {{ranked_per_request}} for each list is {{item_reads_qps}} at the busiest hour, too many for a store inside {{feature_ms}}. So each ranker machine keeps every item's facts and counts in its own memory. Facts load each night, and counts are copied in every ten seconds. The price is memory for the whole catalogue on every machine, and item counts up to ten seconds late.

A small part of the network turns the twenty taps into a summary of what the person is doing now. So "searched, opened, bought" means something different from "searched, opened".

It predicts the chance of a lasting visit for each item on the short list. The page shows the highest, after a rule drops what the person bought in the last month and keeps a few kinds on one page.

A trainer learns the ranker each night, from the day's final rows. It reads the saved inputs, so training sees what the list really read.

{{figure: two-moments}}

At 21:00:20 his last taps are a search and one open. The Kestrel and other trail shoes lead, and the phone case falls. The Osprey, listed at 18:00, sits far down.

At 21:04:10 the last tap is a purchase. Running socks and a bottle belt lead, and the rule drops the Kestrel.

Scoring the short list for every list keeps {{ranker_cores}} busy at the busiest hour. We keep each machine half busy, so a spike or a lost zone has room: that's {{ranker_machines}}. It's a price, not a wall.

The model is only as fresh as its training, though. It knows each item as of the night it learned. The Osprey was listed at 18:00, and last night's ranker has never seen a row for it.

## Step 8: Update the ranker every hour {#every-hour}

By 21:00, hundreds of people have stayed on the Osprey's page, most of them from search. Those visits make no rows, since a row is a shown item of a saved list. The finders bring the Osprey to Arjun from the last ten minutes' counts. But last night's ranker has never had a row for it, so at 21:00:20 it sits far below the twenty shown.

> Think first: The ranker learned last night, and a new shoe appeared at 18:00. How soon can the ranker know it, and what stops a bad update?

First, a new item must get shown to get rows. The ranker learns only from the twenty shown items of each list, yet it scores the whole short list. Its facts and counts lift the Osprey a little, but shoes with a long record of lasting visits still score higher.

So in {{explore_pct}} of lists, the twentieth place goes to an item drawn at random from the rest of the short list. The chance of the draw is saved with the list. Every item the finders bring now gets some rows, and the ranker learns how items from lower down really do.

Then train on the stream of finished rows. Each hour, the live model goes on training from where it is, on the newest final rows. That's **incremental training**: training the live model further on new rows, instead of starting over.

{{figure: hour-cycle@final}}

Rows wait {{engaged_settle_minutes}} to be final. So a run on the hour can use every row shown up to half an hour before.

Take the run at 21:00. It trains on rows up to 20:15, and keeps the quarter hour after that back for a gate.

The gate is a test the new model must pass before it serves. It scores the held-back rows with the new model and the live one. For each saved list, it asks whether items people stayed on sit higher than the rest, and compares the two models.

{{figure: hour-cycle}}

Training and the gate take half an hour, so the model goes live at 21:30. Its newest row is {{model_age_minutes}} old. Arjun's visits came before it.

How well does it know the Osprey? Its rows come from saved lists that showed it from 18:00 to 20:15. Some come from the random draw, more from people who had just opened it from search. That's far fewer rows than visits, but they went well. So for the next people who search for trail shoes, it places the Osprey beside the Kestrel. Each hour adds more rows, and the nightly retrain a whole day.

Is a quarter hour enough to judge? It holds {{gate_rows}}, {{gate_yes_rows}} among them. Both models score the very same rows, so even a small drop overall shows clearly.

A small slice, such as items listed today, has far fewer rows. So the gate asks only that no large slice gets worse, and a full retrain each night is judged on a whole day. That nightly retrain also keeps hourly steps from drifting.

So the gate can't judge new items, the slice this step is for. We watch them live: lasting visits on items listed today, for each model against the one before. A drop sends us back to the old model.

A model that fails stays out, and the live one keeps serving. The old one stays loaded, so we can switch back at once.

The price is a run every hour. And a bad hour now reaches the model within the next. A burst of clicks from a script is one example, so we drop taps faster than any person can make them before they become rows.

The gate has a blind spot. It only re-scores lists that were already shown, so it can't say what people would do with a new list. And there's a worse problem: the model now learns within the hour from lists it built itself.

## Step 9: Don't blame an item for its place {#slot}

The 21:30 model has learned that people stay on the Osprey. So from 21:30 it sits first for most people who search for trail shoes, and the Kestrel sits sixth. Arjun had his shoes by then. By 23:00 the Osprey has far more lasting visits, and each hourly model moves the Kestrel lower.

> Think first: The Kestrel got fewer lasting visits than the Osprey this evening. Is it the worse shoe?

We can't tell. The first item on a page gets looked at more, whatever it is. That's **position bias**: an item getting more taps because of where it sits on the page.

{{figure: two-slots@usual}}

A nightly model would learn this slowly. An hourly loop locks it in within hours: the first item gets the visits, the model learns from them, and puts it first again.

So we need lists where the place is chosen by chance. The lists with a random draw, {{explore_pct}} of them, also swap two places in the top ten at random. The chance of the swap is saved with the list.

One pair of shoes gets far too few swapped lists in one evening to decide anything. So we pool them over every item. Each list keeps its items and the taps on them, saved or not, so all {{explored_lists_per_day}} count. That's {{lists_per_place_pair}} for each pair of places.

{{figure: two-slots}}

Pooled, the swaps show how much more any item gets at place one than at place six. The Osprey's lead over the Kestrel is about that big. So most of the gap was the place, not the shoe.

Now the ranker learns with the place as one of its inputs. So the place explains part of each visit, and the item doesn't get the credit. When it serves, the place input is set to first for every item, so all are compared on equal terms. We check on the swapped lists that the place input matches the lift they show.

The cost is {{explored_lists_per_day}} that are a little worse on purpose. And an item the finders never bring is never drawn or swapped in. Chance fixes the order, not the short list.

The ranker now looks better each hour on its own logs. But does a page that changes in seconds sell more than one that changes every few minutes?

## Step 10: Prove that seconds beat minutes {#live-test}

The gate compares models on lists already shown. It can't say whether Arjun buys more when his page changes in seconds. Nor can it say whether the stream is worth its cost.

> Think first: How would you show that a page changing in seconds sells more than one changing every few minutes?

Test it on people. That's an **A/B test**: a live test where people are split at random and each part gets one version.

| Option | Verdict |
|---|---|
| Turn the stream on for everyone and compare with last month | Breaks: a sale or a holiday in between moves purchases more than the change |
| Split by list, at random | Breaks: one person sees both, and a fast list's effect leaks into the slow one's next visit |
| Split by person, two refresh speeds | Our pick |

A fixed hash of each person's id puts {{arm_pct}} in each arm, and a person stays in one arm for the whole test. In one arm, taps reach the list in seconds. In the other, the stream job writes the person's state only every {{refresh_minutes}}. Everything else is the same.

{{figure: two-arms}}

Say Arjun lands in the slower arm. His 21:00:20 list still shows the phone case, and the trail shoes appear after the next refresh. In the faster arm, the same search is readable at 21:00:04.

Purchases and lasting visits per person decide the test. We count per person, not per list, because a list can take credit for a purchase that would have happened from search. Three guardrails stop it if they're breached: the list's time, how often lists fall back, and how often people hide an item.

How big must it be? Only lists asked soon after a tap can differ, {{sensitive_pct}} of them. On the rest, the two arms show nearly the same thing, since every tap is already in both states.

The test runs {{experiment_days}}, to cover two weekends.

Each arm holds {{arm_people}}. Purchases per person vary a lot from person to person. So the smallest change the test can see is {{detectable_lift}} in purchases per person.

That sounds small, but the change is diluted. Lists lead to {{list_purchase_pct}} of purchases, and only some of those lists can differ. The rest of a person's purchases don't move at all.

So the lists that can differ must sell {{sensitive_lift_needed}} more for the test to see it.

Why not replay last month's logs with fresh inputs? Those lists were built from nightly data. The logs hold no visit to a list that reacted in seconds, so they can't say what people would have done.

The cost is two weeks before a decision, and {{arm_pct}} of people on a slower page. Both arms also read the same counts by item, so the test measures only a person's own fresh taps. Go deeper says what that hides.

Say the stream pays. Next Friday, a sale brings far more taps than it was built for.

## Step 11: Stay sane when taps surge {#sale-night}

Next Friday evening a sale opens. For {{sale_minutes}} it brings {{sale_factor}} the day's average of taps.

The stream was built for {{stream_capacity_factor}}. Taps queue on the log, and by the rush's end the state is {{sale_end_lag}} behind.

> Think first: The sale brings more taps than the stream can take. What does Arjun's next list show, and how do we know?

How far a reader of the log is behind its newest entry is called **consumer lag**. It's the live measure of freshness, so we watch it and act on it. A lag watch reads, for each part of the log, the age of the oldest tap the stream job hasn't processed yet. A quiet part with nothing waiting reads zero, and a stalled part keeps growing.

{{figure: sale-lag@lag}}

The lag grows while taps arrive faster than the stream reads them. It goes on growing after the rush ends, because the stream is still reading taps made in the rush. It peaks at {{peak_lag}}, when the stream reaches the rush's last tap. Then it shrinks.

| Option | Verdict |
|---|---|
| Build the stream for the worst sale all year | Works at a cost: idle most days, and a surprise still comes |
| Wait for the stream to catch up | Breaks: lists keep reading a state minutes old, and nobody can tell from the page |
| Watch the lag, and fall back by plan | Our pick |

Here's the plan.

1. Each person's state carries its part's lag when it was written, and the ranker reads it. But the ranker learned only from states a few seconds late, never minutes. So we don't trust it with a stale state, and the next rule does the work.
2. Past the target of {{tap_target}}, the list service stops trusting the state. It uses the last few taps the app sends with its request, turned into inputs by the same function as always.
3. If the app sent nothing, the nightly list fills the page.
4. No list is refused. The share of lists that fell back is watched like the list's time. On a usual hour few lists fall back, since the lag stays a few seconds.

{{figure: sale-lag}}

On that Friday, Arjun searches for running socks at 20:02:00, and goes home at 20:02:20.

Two minutes into the sale the stream is already {{lag_two_minutes}} behind. His search is still queued, so his state shows nothing new.

But his phone sends its last taps with the request, and his list shows socks. Once the rush ends, the stream still needs {{drain_minutes}} to catch up, if taps then come at the busiest hour's rate.

A sale on the calendar also gets more stream workers before it opens, up to one for each part of the log. A surprise gets the fallback.

The fallback has a price. For a while, lists know only this phone's taps, and nothing about counts across people. And the rows saved then differ from usual. So they're marked, and the gate checks them apart.

What about dropping taps to keep up? The dropped ones may be purchases, and the training rows lose them for good. So the log keeps every tap, and the stream works through them late.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Arjun's search goes onto the log and into his state.

{{figure: flow-tap}}

Then his home screen is built from it.

{{figure: flow-list}}

Half an hour later, his visit becomes a row, and an hour after that it's in the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the two clocks: a tap that must arrive in seconds, and a list that must be built in milliseconds. Then on what the fast loop does to learning. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what goes up, what fresh means, the two clocks |
| 10 | Steps 1 to 3: the nightly list, building on request, the tap's path |
| 10 | Steps 4 to 6: the short list, a label that lasts, saved inputs |
| 9 | Steps 7 and 8: a ranker that reads the last taps, and hourly updates |
| 10 | Steps 9 to 11: an item's place, a live test, and a sale night |

Give a time for each hop of the tap's path early, even if you only fix the sale night at the end.

Expect a push on a tap sent twice, one item everyone opens, a person with no past, or how retrieval learns. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with last night's list, and let Arjun's search break each design in turn.

1. No model, no logged lists: last night's list, from a key-value store.
2. A search twenty seconds old: build each list when it's asked for, and set a target for freshness.
3. The search lives only in the log: a log split by person, a stream job, and one row to read.
4. Too many items to score: a few finders, each led by the last taps, then a short list.
5. A bright photo left in four seconds: a lasting visit or a cart add is the yes.
6. A row rebuilt at night that sees the purchase: save what the list read.
7. A shoe shown after it was bought: a ranker that reads the last taps in order.
8. A new shoe the ranker hasn't met: train every hour, behind a gate.
9. A shoe blamed for its place: swap two places at random, and learn the place apart.
10. Better models, but does speed sell? Split people into two arms.
11. A sale that floods the stream: watch the lag, and fall back by plan.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A tap sent twice, or late {#sent-twice}

Phones retry. A cart add whose answer got lost is sent again, with the same tap id. Counted twice, it would say Arjun added two pairs of shoes.

{{figure: twice}}

So the stream job keeps the tap ids of the last hour in each person's state, and skips a repeat. A phone retries within seconds, so an hour is plenty.

A phone that was offline sends its taps late. The stream places each one by when it was made, not when it came. A late tap within the half hour takes its place among the last twenty taps by when it was made. An older one still goes into the log and the rows, but skips the state. So an hour of ids covers every tap the state takes.

The job saves its state and its place in the log together. After a restart, it resumes from that place, so nothing is counted twice or skipped. Each day, a replay of the log works a sample of states out again, and compares.

### One item everyone opens {#hot-item}

On the sale night, one shoe in the front-page deal takes a share of all taps. Its counter for the last ten minutes is one key, so one worker gets every update.

{{figure: one-key}}

So each worker adds up its own taps for that item for a second, and writes one sum. A counter that is still too hot is split in parts, and a read adds the parts up.

### A learned finder for the last taps {#learned-finder}

The four finders are tables and counts. A learned one can find items no table links. It's a two-tower model: two networks side by side. One turns the person's last taps into a point, a list of numbers, and the other turns each item into a point. Items near the person's point are a good match.

The item side is built into an index each night: a structure that finds the nearest points quickly. The person side runs on request, so the question moves within seconds even though the index is a day old.

An item listed today has no point in the index yet. It waits in a small list that is searched exactly, item by item, until the next build. The model and its index are swapped together, since points from one model mean nothing to another.

It's judged like the other finders: how often the item a person stayed on was on the short list.

### When purchases count too {#purchases-too}

Lasting visits stand in for purchases. To weigh purchases directly, the ranker gets a second output: the chance of a purchase after a lasting visit.

{{figure: two-chances}}

That one trains daily, once a day has passed for each row's purchase to arrive. The two chances multiply, so each must be a real chance. Rows of a saved list are all kept, so no sampling distorts them. We check each chance on later rows, and correct it if it drifts.

### A person with no past {#first-visit}

A new person has no long-term interests and no nightly list. Their first list uses best-sellers for their region and the page they're on.

Then their first few taps arrive through the stream, and the finders and the ranker use them within seconds. This is where fresh helps most: the last taps are all we know.

### When both arms share a count {#shared-counts}

The fast arm's taps move the counts by item within seconds. The slow arm reads those counts too. So the slow arm gets part of the fast arm's freshness, and the test measures only a person's own fresh taps.

To test fresh counts as well, keep a separate set of counts for each arm. Or switch the whole site between fast and slow in alternating periods, and compare the periods.

### What to watch besides lag {#watching}

Lag says the stream is behind. Other things go wrong while it looks fine.

- The share of lists that fell back, by page and by app version.
- The list's time at its slowest hundredth.
- Inputs that go missing, by page and by app version.
- The spread of the ranker's scores, hour against hour.
- A daily sample of saved inputs, worked out again from the log and compared.
