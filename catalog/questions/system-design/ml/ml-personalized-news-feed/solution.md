## The question {#question}

Build a personalized news feed that ranks stories for each reader in a news app, mixing topics they follow with fresh breaking news. Stories are published every minute, and readers expect the feed to load at once. A fake or harmful story must never rank for readers.

{{figure: question}}

We'll follow one reader. Greta lives in Brenmoor, and takes the train to work over the Corvane rail bridge. In the app she follows cycling and science, and nothing local.

At 07:31 the Brenmoor Courier, a small local outlet, files the first report: the bridge is closed after a crack was found. Greta opens the app at 07:40 at breakfast, at 08:30 on the replacement bus, and at 12:30 at lunch.

We'll replay that morning with every design. Each design that fails her brings one new part.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which part is mine? | Ranking. Outlets send us their stories with text, outlet and time. A trust team reviews them. Push alerts belong to another team. |
| How many readers, and how often? | About {{readers}}, each opening the feed about {{loads_per_reader}}. |
| How many stories, and for how long are they news? | About {{stories_per_day}}, new stories and real updates, at all hours. A story stays in the pool for {{pool_days}}. |
| How fast must the feed open? | It should feel instant: {{open_budget}} of server time, for 99 loads in 100. |
| Who decides that a story is fake or harmful? | The trust team, with a check that reads every story and reviewers for the hard ones. Each story is eligible, held or blocked, and that can change at any time. Anything not eligible must never reach a reader. |
| Who decides what is breaking news? | Editors can mark an event as breaking for a region. Most of the time nobody does. |
| Can readers follow, mute or hide? | Yes to all three. New readers pick a few topics when they start, or skip it. |
| What runs today, and what do we log? | The newest stories in the reader's topics, with an editor's breaking story first. We log each load, the stories sent, and each open with its time. You may add what you need, and test on a share of readers. |

So we build the part that picks and orders each reader's stories. It has to open at once, take in new stories within a minute of their clearing, and never show a story that isn't eligible.

What does doing well mean? Readers who read, and come back. A live test can count both. A model can't learn "comes back" from one card, so it predicts something smaller, as {{fig:goal}} shows.

{{figure: goal@target}}

Some things must not get worse on the way: hides, slow loads, and views of stories that were later blocked. We're also fair to readers and to outlets, which we'll measure.

We leave out how outlets send stories, how the trust team judges them, push alerts, search, the story page, and ads.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{open_budget}} for a load.** That's time to read a few things and score a few hundred stories. Anything heavier has to happen before the reader opens the app.

**{{stories_per_hour}}.** Most of what a reader should see this morning didn't exist an hour ago. So a story must be judged before it has any reads.

**{{pool}} in the pool.** Too many to score for every load, so a few sources pick a shortlist first. But news expires, so the pool is small enough to keep whole in each server's memory.

**{{peak_qps}} at the morning peak.** Every read a load makes is multiplied by this.

{{all-numbers}}

## Step 1: Show the newest stories in followed topics {#newest}

Greta opens the app at 07:40, and needs a feed within {{open_budget}}. There is no model yet, only a log of loads and opens.

> Think first: Greta opens the app and there is no model. What can fill her feed today?

Use what runs today. The app asks the feed server, the service that answers each load. It asks the story index, a table that finds stories by topic, for the newest stories in her followed topics. An editor's breaking story for her region goes first, when there is one.

Only stories the trust team marked eligible are in the index. A new story goes to the trust check first, and reaches the index once it's cleared.

It needs no training, and it always has an answer. It stays to the end, as the fallback when anything else is down, and as the feed every model must beat.

Here's Greta's screen at 07:40.

{{figure: morning-screen}}

A cycling headline, a comet story, a race result, and three more from her topics. The bridge story was filed nine minutes earlier, two streets from her station. But it's local news, which she doesn't follow, and no editor has marked it yet. It isn't in her feed at all, and she finds out at the station.

Time is the only order here. A minor update filed a minute ago beats a big story filed ten minutes ago. And nothing outside her topics reaches her unless an editor acts.

To do better, we need to know which stories Greta wanted. What in the log says so?

## Step 2: Count a fair read, not an open {#fair-read}

At 07:40 Greta opens the climb headline, and is back in 4 seconds. She reads the comet story for 90 seconds. She never scrolls past card 6. Counting opens calls the climb a success, and every card she never saw a failure.

> Think first: Which of Greta's 07:40 cards were worth showing, and how can the log tell?

Say what a good story is before you try to learn one. Every load gets a request id.

The app gets {{shown}} with each load, but a reader sees far fewer. A card counts as seen once most of it has been on screen for about a second. On average {{seen_per_load}} are.

Only seen cards count at all. A card she never saw says nothing about the story.

What should count as a yes?

| Option | Verdict |
|---|---|
| An open | Breaks: it measures the headline, so the climb wins, and readers leave it in seconds |
| Seconds spent reading | Works at a cost: a long feature wins by being long, and a phone left open counts for an hour |
| A fair read for the story's length, on seen cards only | Our pick |

A seen card is a yes when the reader stayed for at least a third of the time the story takes to read at an average pace. A short floor lets a two-line update count. Time counts only while she scrolls or touches the screen.

That yes or no is the card's **label**: the answer we give a past card, a fair read or not, for a model to learn from. {{fig:what-she-did}} marks Greta's cards both ways.

{{figure: what-she-did}}

The climb, 4 seconds of two minutes, is a no. The comet, 90 seconds of three minutes, is past a third, so it's a yes. Cards 3 to 6 were seen and not opened: no. Cards 7 to 20 never reached the screen, so they get no row.

The app logs each seen card, each open with its time, and each hide, all under the request id.

A third of the reading time is a guess. It fails for live pages and video, which need their own rule. And a headline that tells the whole news earns no read at all.

The comet story is a yes. To learn from it, we need what the feed knew about it at 07:40, and that has changed since.

## Step 3: Keep what the feed knew at the load {#logged-row}

At night we build the rows. The comet story now has 210,000 fair reads, and forty outlets cover the same news. At 07:40 it had 300 reads and one outlet.

> Think first: The comet story's label is final. Where do its values come from?

Not from the story table at night. A news story's values move by the minute: its reads so far, the outlets covering it, its age. Look them up at night, and you get the day's 210,000 reads, which hadn't happened at 07:40.

{{figure: one-row}}

A model trained on rows like the right one learns that stories with many reads get read. That's true, and useless. At the load, no new story has those reads yet.

That gap has a name, **training-serving skew**: training on values that differ from what the live feed saw at the load. Nothing fails. The model is just worse than its tests say.

So we save the values at the moment of the load, and train on those. The feed server writes the values it read beside the cards it sent, under the request id. It starts now, before any model exists.

When the session ends, or after two hours at most, a join job matches the seen cards and the reads to those values by request id. Each seen card becomes a row: {{seen_rows}}.

Saving the values for the cards sent costs {{log_bytes}} a day. Saving them for every story a load scores would cost {{all_bytes}}. Each day we also work a sample out again from raw events, to catch a bug that saves wrong values.

There's a cost. The log is bigger. And a new value has no past: it must be saved for weeks before a model can learn from it.

Every row so far came from the old feed, so each is a story in the reader's own topics. The bridge story was never even looked at for Greta.

## Step 4: Gather a shortlist from several sources {#shortlist}

The bridge story must at least be looked at for Greta, and her followed topics never bring it. Why not score every story for her? The pool holds {{pool}}, and scoring all of it for one load would take {{pool_s}} of one core.

> Think first: The pool holds {{pool}}. Which of them should one load even look at?

You could split that work over cores and buy the machines. It's {{pool_cores}} at the morning peak, to fill twenty cards. Instead, gather a few stories cheaply, and rank only those.

First, a job runs on each story as it arrives. It works out a text vector, a list of numbers for what a text is about. Then it joins the story to an open event, one piece of news with every outlet's version of it. A story joins an event with a close vector, the same places and a near time, or it starts a new event.

Then several sources each return their quota, and the results are merged:

- the newest stories in followed topics
- stories about the reader's region
- stories near what she read lately, found by text vector in an index that returns the nearest
- the region's breaking set: events that vetted outlets are joining fast, or that an editor marked
- the region's most-read

That's **candidate retrieval**: a few cheap sources that pick a shortlist from the whole pool. Every source holds only eligible stories. Quotas keep one source from crowding out the rest.

{{figure: funnel}}

A stream job, a program that reads events as they arrive and keeps running counts, counts the outlets joining each event every minute, for the breaking set.

So at 07:40 the region source brings the bridge story, which names Brenmoor. The breaking set brings it too: two more outlets joined its event within six minutes. The vector source brings science stories near the comet. In all, Greta's shortlist holds about {{shortlist_size}}.

A story no source brings can't be shown, however good it is. So each source is measured alone: of the stories readers read fairly, how many did it bring?

The text vectors come from a model of their own. When it changes, every vector is worked out again from the story text, and the index is built beside the old one. The ranker reads those vectors too, so it is retrained on the new ones, and the two go live together.

The bridge story is on Greta's shortlist now. Sorted by time, it sits below the newest cycling news. What should rank it?

## Step 5: Rank a story before anyone has read it {#before-reads}

At 07:40 the bridge story is nine minutes old. The ranker is the model that scores each shortlisted story for a reader. One that leans on reads so far puts yesterday's well-read stories above it. A story filed this minute has no reads at all.

> Think first: The bridge story is nine minutes old. What can the ranker know about it?

This is the **cold start**: ranking an item that has no history of its own yet. In news, nearly every item is in it.

Learn the chance of a fair read from what a story is, not only from how it has done. The ranker is a small neural network, since much of what it reads is text vectors. It reads three kinds of value:

- the reader: her topics, her region, the outlets she reads, her last hour
- the story as it arrived: topic, the places and people it names, its text vector, its length, its outlet's record
- the pair: the same region, close vectors, a followed topic

Each minute the stream job adds what moves: vetted outlets joining its event, and its own fair reads. Those reads are set against what stories about its places usually earn. A few reads are mostly luck, so a new story starts at its outlet's usual rate, and moves off it as reads come in.

Rows come from seen cards of past stories. The model never needs a row about the bridge story, only rows about stories like it. It is retrained each night. The minute-by-minute values carry the news.

When do a story's own reads start to mean something? After about {{reads_needed}}, its read rate is known within {{margin_pts}} of a typical {{read_rate_pct}}.

Brenmoor's readers load the feed {{city_loads_min}} at the morning peak. So a local story on their first screens passes that within minutes. Until then, what it is carries it.

{{figure: first-minutes}}

So at 07:31, the ranker knows the story names Brenmoor and the rail line, from an outlet with a clean record. At 07:35 and 07:37 two more outlets join its event. By 07:40, readers who follow Brenmoor news have read it more than its places would earn.

For them, it's first. For Greta it's ninth: sent to her phone, below the first screen she reads.

The cost is a stream job that counts reads and event joins every minute, for every story in the pool. And the ranker can only weigh what its rows taught it.

So why ninth for Greta? Not one row shows a reader reading local news she doesn't follow.

## Step 6: Show a few stories the old feed never would {#random-slot}

Every row came from the old feed. It showed readers only their own topics, and an editor's pick on a few days. No row says a reader reads local news she doesn't follow, so for Greta the bridge sits ninth.

> Think first: Nobody who doesn't follow local news was ever shown it. How can the model learn they would read it?

More data from the old feed doesn't help. It still holds no local story for readers like Greta. {{fig:never-shown}} shows the empty corner.

{{figure: never-shown@old}}

This is **selection bias**: learning only from what our own choices let readers see. Three ways out:

| Option | Verdict |
|---|---|
| Wait for the new sources to bring rows | Breaks: the ranker places their stories low, few are seen, and it never learns otherwise |
| Show the model's best local stories to everyone for a day | Breaks: it learns only about stories it already likes, and nothing says how many readers each row stands for |
| One place at random, with its chance saved | Our pick |

So on {{random_pct}} of loads, the last card of the first screen goes to a story drawn at random. It's drawn from the reader's own shortlist, among the stories not sent, and only among eligible ones. The chance of that draw is saved with the load.

These rows say what readers do with stories the ranker passed over: local news for people who don't follow it, small outlets, topics next door. In training each counts by one over its chance. A row drawn with a small chance stands for the many loads where that story could have been drawn and wasn't. That weight is capped, so one row can't swing the model. The cap costs a little: rare draws count slightly less than they should.

The draw must be chance alone. Picking the random stories the model likes best teaches it nothing new.

{{figure: never-shown}}

That's {{random_loads}}. One story gets only about {{rows_per_story}} over its whole life, far too few to judge that story. But a kind of story, such as local news for readers who don't follow it, is about a twentieth of the shortlist. It gets {{kind_rows}}, enough within days.

Weeks of random places show readers reading their own city's news without following it. Replay the morning with the next model: at 07:40 the bridge story is first on Greta's screen, and she reads it for 70 seconds.

It costs something. One card in a hundred first screens is a weaker pick, on purpose. And a story no source brings never enters the draw, so the random place can't fix the shortlist.

The model is right now. But ranking the whole shortlist takes longer than a load may.

## Step 7: Build the list before the reader opens the app {#ready-list}

Ranking Greta's shortlist takes {{build_ms}} of one core. Her whole load may take {{open_budget}}.

> Think first: Ranking the shortlist takes longer than a load may. How does Greta's feed open at once, with a story filed nine minutes ago?

A smaller model would fit, and rank worse for every reader. Keeping her whole screen ready doesn't work either: a screen built at 22:10 has no bridge story.

| Option | Verdict |
|---|---|
| Rank the whole shortlist at the load, split over cores | Works at a cost: each load waits on the slowest of nine parts, so each part must be on time {{part_ontime_build}} of the time, and one slow source slows every load |
| Rebuild every reader's list on a timer | Works at a cost: it rebuilds readers who aren't reading, and a list still misses the minutes since its run |
| Build after each load, top up at the next | Our pick |

So after each load, a builder runs the sources and the ranker in the background. It saves her best few hundred in a cache, a fast store kept in memory, keyed by her reader id. That's a **precomputed feed**: each reader's list ranked ahead of time and kept in a cache.

At her next load, the feed server makes two reads: that list, and her own values, such as her topics and her last hour. The stream job keeps those up to date. It adds what arrived since from her quick sources: followed topics, region and the breaking set, the newest few hundred at most. Then it scores them all with today's model. Old stories are scored again too, since their age and reads have moved.

The story values come from the server's own memory. The pool is small, {{pool_bytes}}, and the stream job refreshes it every minute. From a store, those reads would be {{story_reads_qps}} at the peak.

{{figure: load-time}}

The load now takes {{load_ms}} of work, at its largest. A slow read or a queue can still make it late, so timeouts hold the slowest loads, as Go deeper shows.

Greta's list was built at 22:10, after her last load. At 07:40 the server reads it, adds the stories filed since in her quick sources, the bridge among them, and scores them with the rest. The bridge story is first. After the load, a new list is built with the bridge in it.

Builds cost as many cores as ranking at the load would, {{build_cores}} at the peak, plus the top-up. That's a price, paid for a load that waits on two reads instead of nine parts. And a list is as old as the reader's last visit, so the quick sources must cover what's new.

By 08:30, nine outlets have filed on the bridge. Each version is a story, and each scores well.

## Step 8: Show one card for each event {#one-card}

At 08:30 Greta opens the app on the replacement bus. Ranked by score alone, four of her top six cards are the bridge, from four outlets.

> Think first: Four of Greta's top six are the same bridge. What should she see?

The sources' quotas don't help: every source finds the bridge, so it fills every quota. Showing only the first version filed doesn't help either. Greta read the Courier's at 07:40, and the buses are the news now.

Fold the versions of one event into one card. The events were made when each story arrived, so this costs the load nothing.

{{figure: top-six}}

On the screen each event gets one card. It's led by the version she's most likely to read among those she hasn't, with the others behind it. Then comes a cap on cards from one outlet, and a spread of topics. An editor's breaking mark still puts its event first.

That's **diversity**: keeping one event, outlet or topic from filling the screen. Events and outlets per screen are measured beside reads, so we see if it slips.

By score, Greta's top six at 08:30 start with the Daily Vellum's bridge story, Brenmoor Radio's "Replacement buses from 08:00", and a cycling result. Then come the Brenmoor Echo's bridge story, Kestrow Wire's engineers story, and a science story.

Folded, the bridge gets one card, led by the buses story, which is news to her. Then cycling, science and three more.

A wrong match hides news. Two storms in two countries folded into one would show one card. So places count in the match, and people check a sample of events each week.

Kestrow Wire's story sits behind the bridge card, in the list built after her 08:30 load. At 08:46 the trust team blocks it.

## Step 9: Drop a blocked story at every load {#trust-rule}

At 08:46 a reviewer finds Kestrow Wire's quote false, and blocks the story. Greta's list, built after her 08:30 load, still holds it, and so do many readers' lists. She opens the app again at 12:30.

> Think first: A story is blocked after it is in many readers' lists. When does each of them stop seeing it?

Removing it from the index isn't enough. The index feeds new builds, and lists already built still hold it.

| Option | Verdict |
|---|---|
| A harm score as an input, or a penalty on the score | Breaks: a story likely enough to be read climbs past any penalty, and "never" means never |
| Take it out of lists at the next build | Breaks: the next build runs after her next load, so that load still serves it |
| Check every story's state at every load | Our pick |

So trust is a rule checked at every load, never a value in the score.

1. The trust service sends every change of state on a numbered stream.
2. Every feed server keeps a table of each pooled story's state, {{states_bytes}}.
3. At each load, the server drops whatever isn't eligible, whatever the list says.
4. The app sends the last number it has seen, and gets back the ids removed since, so a screen still open drops them too.
5. When nothing changes, the stream sends a heartbeat, a numbered message each second. A server that misses a number reloads its table. One that hears nothing for a few seconds leaves service, and its loads go to the others.

A story with no state yet counts as held: not shown. That's **fail closed**: when the check can't say a story is safe, the story isn't shown.

{{figure: blocked-story}}

At 12:30 the server reads Greta's list from 08:31. Its table says the Kestrow story has been blocked since 08:46, so it's dropped before anything is scored. The reply carries its id, and the app takes it off any card still on screen.

A block counts only once it's on the stream. So if the whole stream stops, nothing new can be blocked, and only new stories wait. Readers see news late, but never unchecked.

From 08:21 to 08:46 the story was eligible, so it ranked like any other. The rule is only as good as the state. So a story from one outlet alone can't take the breaking place until a second vetted outlet joins. Go deeper covers those minutes.

At 12:30 Greta's top card is an angry opinion piece about cyclists. She hid two like it last week.

## Step 10: Weigh a read against a hide {#two-chances}

At 12:30 "Cyclists are the real menace on our roads" tops Greta's screen. Many readers read it, and many hide it. A ranker that predicts reads alone puts it above the bridge news.

> Think first: The angry piece is read often and hidden often. How does the ranker weigh the two?

Leaving hides out keeps it on top. So predict a hide too, and subtract it.

One network now has two outputs, both learned from seen cards: the chance of a fair read and the chance of a hide. The score is the first, less a weight times the second.

There's a catch in the rows. A day holds {{seen_rows}}, more than a nightly run needs, and most are cards nobody did anything with. So training keeps every hide and one in {{hide_keep}} of the other cards, fair reads among them.

Hides are {{hide_pct}} of seen cards. After that sampling, the raw hide output says {{hide_raw_pct}} for a typical card. Subtract the raw outputs, and the hide counts about {{hide_keep}} times too much, so the weight means nothing. The read output is off too, since reads were sampled.

So both outputs are corrected on a later day of cards kept whole. A small fit maps each raw output to how often such cards were really read or hidden. Of cards given three in a hundred, about three are hidden. That's **calibration**: making a model's output match how often the thing really happens. Only then can one be subtracted from the other, and the weight means the same after every retrain.

{{figure: two-outputs}}

The angry piece has a read chance of 0.30 and a hide chance of 0.06. The Courier's "Bridge to stay shut for a month", filed at 12:05, has 0.25 and 0.005. With a weight of 2, the piece scores 0.18 and the bridge 0.24. The bridge leads, and the piece drops down the screen.

The weight itself is a product choice, set in a live test. Too high, and every lively story sinks.

The correction needs fresh cards. It can be right overall and wrong for a small topic, so it's checked slice by slice.

A new model is trained every night. How do we know it's better before readers see it?

## Step 11: Judge a new model on the next day's reads {#gate}

A model is trained every night on the newest rows. It must not reach readers unless it's at least as good as the live one. And nobody can run a two-week test every night.

> Think first: A new model was trained tonight. What must it pass before it serves tomorrow?

Checking that it fits the training days better proves nothing: any model fits days it learned from. So train on every day but the last, and test on the last, which it never saw.

{{figure: next-day@days}}

The measure is **NDCG** over the first screen: a score for an order, higher when the read stories sit near the top. Each fair read earns more the higher the new model would place it. The sum is divided by what the best order would earn, so a perfect order scores one. Beside it, the two chances must still mean what they say.

| Option | Verdict |
|---|---|
| A live test for every nightly model | Breaks: two weeks each, so tests would queue behind each other |
| One average over everything | Breaks: a small language can get worse while the average rises |
| An offline gate by slice for retrains, a live test for new designs | Our pick |

Both are checked by slice: regions, languages, new readers, small outlets. A nightly retrain ships if it's no worse overall or in any slice. A new design, such as a new input or a new output, goes to a live test.

{{figure: next-day}}

Do we have enough rows to see a change? A day holds {{seen_rows}}. Even a slice that's {{slice_pct}} of loads holds {{slice_rows}}, so the gate has plenty to score.

The random place's rows in that slice are far fewer, {{slice_random_rows}}. They can see a change of {{slice_random_margin}} in the read rate, and no smaller.

On Greta's logged 08:30 load she read the buses card, first, and a science story, third. A new model that would put the science story second earns more. It can only reorder what was sent: a story the live model never showed her has no read to count.

Both models are scored on the same rows, so the gap between them is fair. But the test day's readers are in the training days too, so the gate can't show how a model does for readers it never saw.

The gate replays loads the live model ordered, and reads pile up at the top places. A model that agrees with the live order looks good for it. On logged loads the bridge card, first, was read by 31 in 100 who saw it, and a local story in sixth place by 6. How much of that gap is the place?

## Step 12: Measure what the top place adds {#place}

The bridge card, first, was read by 31 in 100 who saw it. A local story in sixth place was read by 6 in 100. Trained on that, the model learns that what sits on top is better, and the gate rewards keeping it there.

> Think first: The bridge card was read five times as often as a local story in sixth place. Is it five times better?

No. Every row is a seen card, but the top card is looked at more closely than the sixth, whatever sits there. That's **position bias**: a story read more because of where it sat, not what it was.

Swap two neighbours at random, and see what the place alone does. On another {{random_pct}} of loads, two cards next to each other on the first screen trade places, and the swap is saved with the load.

{{figure: two-places}}

For each pair of places, the same kinds of story at both places show how much more the upper place is read. Chained from the top down, that gives each place its own chance of being looked at.

Then the ranker learns with the place as an input. So the part of a read that came from the place goes to that input, not to the story.

When it serves, every story is scored as if it sat at the top. Then all stories are compared on what they are, with the same place.

The gate counts each read by one over its place's chance of being looked at. If the top place is looked at three times as often as the sixth, a read at sixth counts three times a read at the top.

Each pair of neighbouring places gets {{swaps_per_pair}}, so each ratio is known within {{place_margin_pct}} from one day. A slice such as one topic gets far fewer, so slices are read over a week.

The swaps show the top place read about three times as often as the sixth, for the same stories. So of the bridge card's 31 against 6, about a factor of three is the place. The bridge story was still better, by less than the raw reads said.

A few screens are a little worse on purpose. And below the first screen nothing is swapped, so those places aren't measured. Training and the gate count every lower place as the sixth, the last one measured. Few lower cards are seen, so the error stays small.

Offline, with the place taken out, the model with a hide output wins. Do readers read more, and come back?

## Step 13: Test on readers, slice by slice {#live-test}

Offline, the model with a hide output wins. Only readers can show whether they read more, hide less and come back, and which readers or outlets lose.

> Think first: How would you show the new ranker is better for readers, and for which readers?

Trusting the gate isn't enough. It replays loads the old model made, and can't show whether readers come back.

| Option | Verdict |
|---|---|
| Switch everyone, and compare with last month | Breaks: the news itself moves reading more than any ranker, and a month with a bridge closure isn't a month without |
| Split by load | Breaks: one reader sees both rankers, and what she read in one changes what she reads in the other |
| Split by reader, with guardrails and slices | Our pick |

So we run an **A/B test**: readers split at random between two rankers, then compared. A fixed hash of the reader id puts {{arm_pct}} in each arm, for {{experiment_days}}, so two weekends are in it. A reader stays in one arm throughout.

Stories read fairly per reader per day decides it. Guardrails stop it at a breach:

- hides
- the load's time for 99 loads in 100
- views of stories later blocked
- followed topics missing from the first screen
- small outlets' share of first-screen places, against their share of fair reads in the random place

Blocked stories are few, so two weeks can catch only a large rise in their views. A small holdout stays on the old ranker for months, to see whether readers keep coming back, and watches those views too. Every result is read by slice.

{{figure: two-arms}}

How small a change can it see? Each arm holds {{arm_readers}}. Reading varies a lot from reader to reader, so the test can see a change of {{overall_change_pct}} overall.

New readers are only {{new_reader_pct}} of readers, so for them it can see only {{new_reader_change_pct}}. A slice that small and that important gets a longer test or a larger arm, or the report says it can't decide.

Greta's id puts her in the new arm, and she stays there. At 12:30 her first card is the bridge news, and the angry piece sits lower. In the other arm, the same morning puts the piece first.

A new design waits two weeks to ship. And both arms add to the same read counts for each story, so each arm's reads move the other's ranking a little.

## The final design {#final}

Here's the whole system. The serving path answers a load from a ready list. The learning path turns what readers saw and read into the next model.

{{figure: map}}

Three flows run through it. First, the bridge story arrives.

{{figure: flow-story}}

Then Greta opens the app at breakfast.

{{figure: flow-load}}

That night, her read helps to train the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes news different: stories with no reads yet, a feed that opens at once, and a block that must win. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 8 | Scope, then Steps 1 and 2: today's feed, a fair read |
| 12 | Steps 3 to 6: the values at the load, the shortlist, a story with no reads, the random place |
| 10 | Steps 7 to 9: the ready list, one card per event, the trust rule |
| 12 | Steps 10 to 13: the hide, the gate, the place, the live test |
| 3 | One deep dive, as time allows |

Say early that a blocked story must vanish from lists already built, even if you only fix it later.

Expect a push on the first load after a night, a slow store, big news at the peak, or fairness to small outlets. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with today's feed, and let Greta's morning break each design in turn.

1. No model: the newest stories in her topics.
2. Opens that lie: a fair read for the story's length, on seen cards.
3. Values that move: save what the feed knew at the load.
4. A pool too big to score: a few cheap sources, each with a quota.
5. A story with no reads: judge it by what it is, and add its first reads each minute.
6. Rows only from the old feed: one random place, its chance saved.
7. A ranker slower than the load: build the list after each load, and top it up.
8. One event filling the screen: one card for each event.
9. A block after the list was built: check every story's state at every load.
10. A story read and hidden: two corrected chances, one less the other.
11. A new model every night: test it on the next day, slice by slice.
12. The top place inflating reads: swap neighbours, and take the place out.
13. Is it better for readers? Split them by reader, with guardrails.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### The first load after a night {#first-morning}

Greta's list was built at 22:10. By 07:40 it's nine hours old, and the night brought far more new stories than the top-up takes.

The top-up keeps the newest few hundred from the quick sources, with the events growing fastest first. So the bridge makes it in. But a quiet story filed at 02:00 may not.

So lists older than a few hours are rebuilt shortly before the reader usually opens the app. That's a price, paid for some readers who don't open it that morning.

### The slowest load in a hundred {#slow-load}

The ready list waits on two reads: her list and her own values. For 99 loads in 100 to be on time, each read must be on time {{part_ontime_load}} of the time.

Each read has a timeout inside the budget. If the list store is slow, the load serves the newest-first feed from step 1. If the ranker is slow, it serves the list in its built order.

A load never waits past {{open_budget}}, and each fallback is counted. The reader sees an older order, never an empty feed.

### Everyone opens the app in the same minute {#same-minute}

Big news breaks at the morning peak, and everyone opens the app at once.

The story values sit in every server's memory, so the hot story costs no extra reads. Scoring at the load takes {{open_cores}}, planned at half busy, so a spike fits.

Builds queue, and run late. The top-up covers that, since it adds what's new at every load. When the servers are short, builds are shed before loads.

### The minutes before a block {#before-block}

The Kestrow story was eligible from 08:21 to 08:46, and it ranked like any other.

{{figure: window}}

Three things hold its reach down. Reviewers take stories in order of how fast they spread. A story from one outlet alone can't lead an event card or take the breaking place until a second vetted outlet joins. And views of stories later blocked are a guardrail of every live test, so a ranker that spreads such stories faster loses.

### Fair to small outlets {#small-outlets}

The Courier broke the bridge story. But big outlets' versions score higher, partly on their record, so they lead the card more often.

So compare each outlet's share of first-screen places with its share of fair reads in the random place. There, each shortlisted story had a known chance to be shown, so each read counts by one over that chance.

{{figure: outlet-share}}

An outlet that's read as often as others, but placed far less, is held back by the feed. That gap is a guardrail, and a slice of every gate.

This can't see an outlet that no source brings: it gets no places and no random reads. So each source's reach is checked by outlet too.

### A reader with no past {#new-reader}

A new reader has no topics and no reads. Her first feed comes from the region's breaking set and most-read, one card per event, with a choice of topics.

Her first reads reach the minute-by-minute values within minutes. Her first list is built after her first load.

### When a big event changes how everyone reads {#big-event}

On an election night, reads move to one topic for everyone.

The inputs and each source's share are watched hour by hour, against the same hours of past weeks. The minute-by-minute values follow the night. And the nightly model isn't judged on that night alone.

### The story page is redesigned {#redesign}

Reading time jumps overnight, with nothing else changed. A third of a story's reading time now means something else.

So that time is measured for each page layout and app version. The change is a slice in every gate, models are compared only on loads under one layout, and the ranker is retrained once the new layout has rows.
