## The question {#question}

A shop app has many models. One picks what goes on the home page, another looks for fraud. Each model reads facts about people and things, such as "orders in the last 90 days". Such a fact is called a feature.

Today every team writes its features twice: once in a query that builds training data, and once in the live service. The two copies drift apart, and a model that looked good in training does worse in the app. Build one shared store, where each feature is defined once and serves both.

{{figure: question}}

We'll follow one moment. Mira is browsing the app in the night. At 1:00, early on Tuesday, she goes back to the home page.

A model scores twenty or so items for her, one at a time, and the page shows the best. One of them is a kettle.

The model belongs to the Home team, and Omar looks after it. It's called the ranker. To score the kettle it reads many features. We watch two about Mira:

- `orders_90d`: her orders in the last 90 days, worked out every night.
- `clicks_30m`: her clicks in the last half hour.

At 1:06 she buys the kettle. Weeks later, Omar trains the next ranker. One row of his training data is Mira and the kettle at 1:00, with "she bought it" as the answer to learn.

So the same two values are read twice: once live, and once weeks later. In every design we'll ask the same two things. What did the live request read, and what does the training row say?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many things have features, and how many models read them? | About {{entities}}: users, items and merchants. Each keeps about {{values_each}} at hand for live requests. Hundreds of models read them. |
| How many live predictions, and how long may a lookup take? | {{peak_predictions}} at the peak. One prediction scores one item for one user. Its lookup, the read of all its features, takes {{rows_each}}: four for the user, four for the item and four for its merchant. All within {{budget_ms}}, for 99 lookups in 100. |
| How fresh must a value be? | Nightly features change once a day. A count from the event stream, a log of events as they arrive, must be readable within {{fresh_target}} of the event reaching us. |
| Can an event come twice, or late? | Both. Each has its own id, the time it happened and the time it reached us. A phone in a lift can be minutes late. |
| What does a training job bring? | A table of labels. A label names a user and an item, the moment the model was asked, and what happened after. It may reach back two years. |
| Can we go back to the source data? | Raw events are kept for {{raw_days}}. Each night's tables are kept for two years, as they were, with the time they arrived. |
| Who decides when a model starts using a changed feature? | The model's team, never the feature's author. |
| May every team read every feature? | No. Some are private, and you must be able to show who read them. |

So a team defines a feature once, and we serve it to live requests and to training. A live lookup is quick, even when a machine is slow or lost. A training row holds what a live request could have read at that moment, and nothing later. And changing a definition changes nothing that a live model reads.

We also promise to find out first when live and training values drift apart, and to say what each feature costs.

We leave out training and running the models, the pipelines that make labels, and a search page for features. Large embeddings, thousands of numbers for each item, need a store of their own.

## The numbers that matter {#numbers}

First, Mira's evening. These are the only values you need to remember.

{{figure: her-evening}}

She made three clicks before 1:00 that had reached us: a lamp, a kettle in an advert, and the kettle again. A fourth, on a rug, was made at 12:59:40. Its first send failed, so her phone sent it again, and it reached us only at 1:00:20.

She had placed 7 orders and cancelled 2 of them. So the run that was ready at 3:00 on Monday says 5. She placed one more on Monday afternoon, and the run ready at 3:00 on Tuesday says 6.

At 1:00, then, a live request should read **3 clicks and 5 orders**. Four sizes shape the design around that:

- **{{budget_ms}} for a lookup** decides where live values may be kept, and how long we may wait for one slow machine.
- **{{values_bytes}} of latest values** is what must be at hand for live requests. It decides how many machines we need.
- **{{peak_reads}} at the peak** is the other way to count those machines. We need whichever count is larger.
- **{{fresh_target}} from event to count** rules out a nightly job for clicks.

{{all-numbers}}

## Step 1: Write each feature once {#define}

Today each feature is written twice. Give both programs Mira's same seven orders. The live service counts 7. The training query leaves out the 2 she cancelled, and says 5.

{{figure: two-programs@apart}}

The ranker learned what 5 means, and is handed 7. Nothing crashes. It just ranks a little worse.

> Think first: The live service says 7 orders and the training query says 5. How do we stop that happening again?

Write the feature down once, as data and not as a program. This is a **feature definition**: where the rows come from, whose feature it is, what to count, over how long, and what a missing value becomes.

```json
{
  "feature": "orders_90d",
  "of": "user",
  "from": "orders",
  "count_where": "status != 'cancelled'",
  "over": "90 days",
  "if_missing": 0
}
```

A **registry**, a small database of these definitions, holds it. The registry turns the definition into one job. For now that job runs every night over the shop's tables, and writes one row for each user into a feature table. The live service and the training job both read that row.

{{figure: two-programs}}

The run ready at 3:00 on Monday wrote 5 for Mira. The live request at 1:00 on Tuesday reads that 5. So does a training job that takes the row of the same run.

| Option | Verdict |
|---|---|
| Two programs, and tests that compare them | Breaks: tests cover what somebody thought of, and nobody thought of cancelled orders |
| One library that both sides call | Works at a cost: the same code still runs on two sources of orders, at two different times |
| One definition, turned into one job | Our pick |

The cost is freedom. A definition can say only what the registry knows how to turn into a job: counts, sums, averages, the latest value. An odd feature needs a new kind of step, added for everyone.

The job leaves its table as files, with a row for every night. The ranker needs one row, now.

## Step 2: Keep the latest in memory, the history in files {#stores}

The table is files on cheap storage. One small read there takes about {{file_read_ms}}, and the whole lookup has {{budget_ms}}.

> Think first: One reader wants one row in milliseconds. The other wants two years of rows. What do we keep, and where?

Let the one job write each value to two places.

The **online store** is a key-value store in memory. Give it a key, such as "Mira, order counts", and it hands back the latest row. When a new night comes, its row replaces the old one. Features worked out together share a row, called a **feature group**.

The **offline store** is files, sorted for reading in bulk. Every night's row is added, and none is ever changed. Live requests read only the first store, and training reads only the second.

{{figure: two-shelves}}

At 3:00 on Tuesday, Mira's online row becomes 6. Offline, a new row says 6, and the row with 5 stays. Weeks later her 5 is long gone from the online store, but training can still find it in the files.

If a new night appeared one user at a time, a lookup could mix two nights. So its values are loaded beside the old ones, one feature group at a time. Once all of a group is in, readers are switched over. We write down the time of that switch, which will matter in step 7.

The cost: every value is kept twice, and the two stores differ if one write fails. So the job counts a night as done only when both have it.

Now the latest row for everyone has to fit in memory. How much is that?

## Step 3: Size the online store by what it holds {#shards}

The latest values for everyone come to {{values_bytes}}. One machine has room for {{machine_room}} of them, once we leave space to load a new night and to grow.

> Think first: How many machines does the online store need, and what decides it?

Cut the store into parts. Each part is a **shard**, and holds some of the users, items and merchants. All of one user's rows sit on one shard, so one call gets them all.

Each shard has three copies on three machines. A write goes to all three, and is confirmed once two of them have it. If a machine is lost, the other two copies hold the same values and take over its reads.

How many shards? Count two ways, and take the larger. To hold the values, we need {{shards_memory}}. To serve the reads at the peak, even with one copy lost, we need only {{shards_reads}}.

{{figure: two-counts}}

So memory decides. The machines the reads need would hold little more than half of the values.

| Option | Verdict |
|---|---|
| Count machines by reads a second | Breaks: the values don't fit |
| Keep the values on fast local disks | Works at a cost: far more room, but each machine reads fewer rows a second, so much of the saving goes |
| In memory, counted by what it holds | Our pick |

Since memory sets the bill, each feature has a price: the space it takes, times three copies. One nightly value such as `orders_90d`, kept online for everyone, costs {{feature_cost}}, whether one model reads it or fifty do. Kept only in files, two years of it costs {{feature_cost_files}}.

So we pay for memory that is mostly not being read. A feature that no live model reads stays offline only.

Mira is on one shard, the kettle on another, and its merchant on a third. The ranker needs all three.

## Step 4: Ask all at once, and ask again if one is late {#lookup}

Now and then a machine pauses. Say 1 read in 100 takes {{slow_read_ms}} or more. A lookup waits for three shards, so {{any_late}} meet a slow read. We promised 99 in 100 on time.

{{figure: three-calls@slow}}

> Think first: One read in a hundred is slow. How many lookups does that slow, and what do we do about it?

First, one place to ask. A **feature server** stands in front of the store. The ranker sends it Mira, the kettle and the merchant, and gets back one list of values.

The server asks all three shards at the same moment, one call each. Read one after another, {{rows_each}} at a millisecond a round trip would already pass {{budget_ms}}. All at once, the calls take about as long as the slowest.

That still leaves the slow one. 99 reads in 100 are back within {{ask_again_ms}}. If one isn't, the server asks another copy of that shard, and takes whichever answers first. This is a **hedged read**: asking a second copy when the first is late.

{{figure: three-calls}}

The second copy has usually answered by {{again_done_ms}}, well inside the budget. If neither has answered by {{give_up_ms}}, the server fills in the default from the definition and marks it as missing. So a slow shard no longer makes the lookup late.

Values go missing only when both copies are slow. That is {{both_late}}, if the copies pause independently.

The cost is small: about 1 read in 100 is sent twice, and the store has room for that. But a shard whose copies are all slow isn't helped. Its values go out as missing, and the ranker scores with less.

Every value is now quick to read, and up to a day old. Mira's three clicks came in the last half hour.

## Step 5: Count clicks in one-minute slices {#slices}

`clicks_30m` must include a click within {{fresh_target}} of it reaching us. The nightly job is up to a day behind. And a half-hour window moves all the time, so clicks must also drop out of it.

> Think first: How do we keep a count of the last half hour, when every second something leaves it?

Clicks arrive on an event stream, a log of events in order of arrival. We read it with a job that never stops, shared by many workers. A worker is a process that runs one part of the job.

A feature's clicks are split by whose feature it is. All of Mira's go to one worker, which counts them for her. All of the kettle's go to one worker too, for the kettle's own click count. So each count has one worker.

For each user, the worker keeps one count for each minute. We'll call it a slice; the standard name is a **time bucket**. Every {{flush_s}} it writes the slices that changed to both stores.

The window is the last {{slices_kept}}, this minute included. When a request comes, the feature server adds them up.

{{figure: minutes@window}}

At 1:00 the window runs from the 12:31 slice to the 1:00 slice. Mira has one click in each of three slices, so the sum is 3. The rug click isn't there: it's still on its way.

{{figure: minutes}}

At 1:11 the 12:41 slice is out of the window, and nobody had to take anything away. Old slices are simply not added any more, and are deleted later.

| Option | Verdict |
|---|---|
| Run the nightly job every few minutes | Breaks: a click still waits minutes, and each run reads the whole half hour again |
| One total: add 1 for a click, take 1 away half an hour later | Works at a cost: every click must be remembered until it leaves, and one lost "take away" is wrong for good |
| Keep every click, and count them when asked | Works at a cost: fine for Mira, but an item on the front page gets {{busy_item_clicks}} in half an hour |
| One count a minute, added up when asked | Our pick |

The registry makes this job too, from the same kind of definition. It also gives the adding-up to both readers, as one small library. So training adds slices exactly as the feature server does.

The cost: the window's edge moves a whole minute at a time. The slices add {{slices_bytes}} to the store, so it's now {{shards_all}}, on three machines each. And in files, every write would be a tiny file. So a worker adds a minute's records at once, and a nightly job merges them.

The stream sometimes hands over the same click twice, and workers crash. Would Mira still have 3?

## Step 6: Make every repeat harmless {#once}

A connection drops, and the stream sends Mira's 12:41 click again. The worker adds 1 to that slice, and it says 2. At 1:00 her count would be 4, and nothing looks wrong.

> Think first: The same click arrives twice, and a worker dies halfway. How does Mira's count stay at 3?

{{figure: twice@add}}

We can't stop repeats. So we make anything that can happen twice give the same result the second time.

The worker remembers the ids of the clicks it has counted, and skips one it knows. The lamp click comes twice with one id, so it counts once. Her two clicks on the kettle have two ids, so both count.

When the worker writes a slice, it writes the whole count, "12:41 is 1", never "add 1". This is an **idempotent write**: one that leaves the same result however many times it runs.

{{figure: twice}}

Now the crash. Every {{save_s}} the worker saves three things together: its place in the stream, its counts, and the ids it remembers. It saves only after both stores have the writes. The save holds only what changed since the last one, and is made in the background.

If the worker dies, another loads that save and reads the same clicks again. It gets the same counts, and writes the same values over themselves. It writes nothing until it has caught up, so no count steps back.

The cost is a gap. While the next worker catches up, its users' counts stand still. At the peak that lasts up to {{stale_s}}, well past our {{fresh_target}}. Saving more often shortens the gap, and writes more.

Ids can't be kept for ever. A minute closes once the stream has moved {{late_allow}} past it. Stream systems call that line the **watermark**. A click for a closed minute is dropped in both stores and counted as late.

The live side now gives 3 clicks and 5 orders at 1:00. Weeks later, Omar builds the training row for the same moment.

## Step 7: Join on when a value became readable {#as-of}

Omar's row is Mira at 1:00. By now the files also hold the rug click, made at 12:59:40, and the run that says 6 orders. Take every click made before 1:00, and the run that counts Monday's orders. The row says 4 clicks and 6 orders.

{{figure: one-in-the-morning@happened}}

The live request read 3 and 5. The ranker would learn from values it can never have at that moment.

> Think first: Which clicks and which order count belong in the training row for Mira at 1:00?

Store one more time with every offline record, slice or nightly row: when it became readable. For a slice, that is when the online store confirmed the write. For a nightly value, it's the time of the switch.

Now take each label, and find the latest record that was readable at the label's moment. This is a **point-in-time join**. For `clicks_30m`, take each minute's latest such record, and add them up with the feature server's own library. If nothing was readable yet, the row gets the default, as live did.

{{figure: one-in-the-morning}}

The rug click reached us at 1:00:20, and its slice became readable at 1:00:22. That's after 1:00, so it's left out: 3 clicks.

The run that says 6 became readable at 3:00 on Tuesday. So the row takes the run ready at 3:00 on Monday, which says 5. Both match what the live request read.

The label's moment is when the ranker was asked, not when Mira bought. By 1:06 she had clicked the kettle again, because the page showed it. A row with that click would give the answer away.

How is it done for millions of labels? Sort the labels and the records by user and by time. One pass through both fills in every user's values. Items and merchants each get a pass of their own, sorted by their own key.

| Option | Verdict |
|---|---|
| Join on when things happened | Breaks: the rug click happened before 1:00 and reached us after it |
| Join on the date of the nightly run | Breaks: the run that counts Monday's orders was ready two hours after the request |
| Train only on values saved from live requests | Works at a cost: right by design, but a new feature has no past until it has been served for months |
| Join on when each value became readable | Our pick |

The cost: every record carries an extra time. And a correction is added as a new record, never written over the old one, since the old one is what live believed.

This works for values that were live at the time. Omar has thought of a new feature, which nobody served that night.

## Step 8: Give a rebuilt value the time live would have had {#rebuild}

Omar defines `cart_adds_30m` today, what a user put in the cart in the last half hour. He wants it for the past {{raw_days}}. We can count it again from the raw events. But no such value was readable that night, so what time should it carry?

{{figure: cart@choices}}

> Think first: We count a new feature for a night long past. From what time may a training row use it?

Replay the raw events through the very same job, in the order they reached us. It then drops the same late events that live would drop. This is a **backfill**: working out a feature's values for a time before it existed.

The replay writes slices as often as live does, every {{flush_s}} of the old stream. So one minute gets several records, each holding the count so far. A label halfway through a minute then finds the count as it stood, not the whole minute's.

Now stamp each record with the time live would have had it. That's when the latest event in it reached us, plus {{freshness}}: {{ingest_s}} for the job to read it, and up to {{flush_s}} for the next write.

{{figure: cart}}

Mira put the kettle in her cart at 12:59:57, and it reached us at 12:59:59. Stamped with the time it happened, the row for 1:00 says 1. But live would have had it only by 1:00:04. So we stamp 1:00:04, and the row says 0.

A nightly feature works the same way. Take the run's usual start, or the time its table really arrived, whichever is later. Then add the longest a run has ever taken to finish.

| Option | Verdict |
|---|---|
| The time it happened | Breaks: fresher than live could ever be |
| The time we rebuilt it | Breaks: later than every label, so no training row ever sees it |
| The time it reached us, plus live's own delay | Our pick |

The stamp isn't perfect. Live's reading time is {{ingest_s}} or less 99 times in 100. So a rebuilt value is usually a few seconds staler than live was. That's the safer mistake: a value from the future teaches the model to trust something it won't have. About 1 time in 100 live was slower still, and the rebuilt value is a little early.

Raw events go back only {{raw_days}}. For an older label, the feature gets its default, marked missing, or Omar leaves the row out.

By design, the two sides now agree. But copies fall behind and code changes. How would we know if they stopped agreeing?

## Step 9: Work out a sample of live answers again {#compare}

At 12:35 one copy of the kettle's shard gets stuck. It keeps answering, with old counts, and reports itself healthy. Training reads the files, and sees the right ones. This is **training-serving skew**: the two sides see different values for the same moment.

> Think first: A month from now, how do you know that live and training values still agree?

Keep a small sample of what live requests were really given: the model, the keys, the moment, the values, and which copies answered.

{{figure: same-moment@kept}}

An hour later the files are complete. A checker builds the same row with the training join, for that same moment, and compares each value.

A write takes a moment to reach every copy. So a live value matches if the files held it at some time within a few seconds of the request. Values marked missing are counted apart.

{{figure: same-moment}}

Mira's own values agree: 3 and 5, twice. But the kettle's click count in that same request was 40, where the files say 310. All such misses came from one copy of one shard. So we take that copy out, and fill it again from the others.

How many to check? A share of all traffic would hardly touch a small model. So we take {{check_rows}} a day from each model, or all of them if it makes fewer.

A day with no miss says, with 95% confidence, that fewer than 1 in {{check_bound}} is wrong for that model. If more were wrong, so clean a day would come less than 1 time in 20.

We also watch how far each copy lags. That misses a copy that reports itself healthy, and every fault that isn't lag, such as a wrong default.

The cost: a sample bounds the difference, and never proves zero. And a definition that is wrong is wrong on both sides, so they agree. Its author still has to compare a few users with the raw events.

Both sides agree on what `clicks_30m` means. Now somebody wants it to mean something else.

## Step 10: Give every change its own version {#versions}

The author of `clicks_30m` decides that clicks in adverts shouldn't count. Mira's 3 becomes 2. The Home ranker learned from the old count, and so did the Fraud model, which Lena looks after. Edit the definition, and both are handed the new count tonight.

> Think first: clicks_30m should stop counting adverts. What do the models that already use it read tomorrow?

They must read what they read today. So never edit a definition. A change is a new version, with its own rows in both stores, and versions 1 and 2 sit side by side.

{{figure: side-by-side@start}}

Version 2 is rebuilt for the past, then written live for some days while no model uses it. On the sampled requests the feature server reads it too, for the checker only. So we know it agrees with training before anyone needs it.

Which version does a model read? Every version of a model lists the exact feature versions it was trained on. That list is its **version pin**, and the feature server reads it. So a model gets version 2 only when its team trains on it and releases it.

{{figure: side-by-side}}

Home ranker 8 lists version 1, and reads 3 for Mira. Omar trains ranker 9 on version 2, and it reads 2. If ranker 9 does badly, ranker 8 goes back, and still finds its 3. Fraud never moved.

| Option | Verdict |
|---|---|
| Edit it, so every model gets the fix | Breaks: models trained on 3 are handed 2, with no way back but another edit |
| A new name for each change | Works at a cost: old models are safe, but nothing says which name replaces which, or when one can go |
| Versions side by side, listed by each model | Our pick |

The cost: both versions are paid for while either is listed. One more click count, in slices, costs {{slice_feature_cost}} online. We show that price to the team that still holds the old one. A version is retired when no model version we might still run lists it.

A model now reads whatever its list names. But anybody could write a private feature on a list.

## Step 11: Let a model read only what its team was granted {#grants}

The Payments team keeps `failed_payments_7d` for Fraud alone. The store holds every team's features on the same machines. Home must not be able to read this one, live or in a training set, and we must be able to show it.

{{figure: private@asked}}

> Think first: Every team's features sit in one store. How do you keep Home from reading Payments' private one, and show that you do?

Each feature has an owner, who grants it to teams. An **access grant** is checked at every way in.

- **Saving a list.** The registry checks the grants when a model version's list is saved. It refuses a list that names a feature the team wasn't granted.
- **A live request.** It names a model version, never a feature. The caller proves who it is with its credentials, a signed proof. The feature server checks that this caller may use that version, and reads that version's list only.
- **A training set.** The builder checks the same grants, and writes down which features went in.

{{figure: private}}

Omar adds `failed_payments_7d` to ranker 10's list, and the registry refuses to save it. If his service names Fraud's model version instead, the feature server refuses that too.

Only the jobs may write to the stores, and only the feature server, the builder and the checker may read them. The kept answers from step 9 hold private values too, so they are guarded the same way.

How do we show that it works? In three ways:

- A test service with no grants tries every minute: to save such a list, to use Fraud's version, and to build a training set with the feature. Any answer but "no" pages us.
- Lookups are counted by model and feature, and compared with the grants each day.
- The stores' own access log names every reader, so it shows anyone who went around the feature server.

The cost: a grant taken back needs a moment to reach every feature server. A model that still lists the feature then gets its default, marked missing, and its team is told. Training sets already built still hold the values. The record of what went into each says which to delete.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a click on its way in.

{{figure: flow-click}}

Next, the kettle's score at 1:00.

{{figure: flow-lookup}}

And the same moment, weeks later. It gives the same two values.

{{figure: flow-training}}

## In the interview {#interview}

The hard part is time, not storage. Reach the training row with minutes to spare. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who reads, how fast, how fresh, late events, who decides a change |
| 11 | Steps 1 to 4: one definition, two stores, shards, a lookup in time |
| 9 | Steps 5 and 6: counts by the minute, and harmless repeats |
| 11 | Steps 7 to 9: the training row, a rebuilt feature, checking that the sides agree |
| 9 | Steps 10 and 11: versions, and who may read what |

Pick one user and one moment early, and write their values on the board. Then every choice can be tested by asking what live read and what training says.

Expect pushes, harder follow-up questions, on a worker that wakes up after it was replaced, an item in every request, one model's runaway traffic, longer windows, and the bill. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

Each step fixed one problem.

1. Two programs that disagree: one definition, turned into one job.
2. Files too slow for a request: the latest in memory, the history in files.
3. Values too big for one machine: shards, counted by what they hold.
4. A slow read among three: ask all at once, and ask another copy when one is late.
5. A window that keeps moving: a count for each minute, added up when asked.
6. Clicks that come twice: known ids, whole counts, and a save that holds together.
7. A row that knows the future: join on when each value became readable.
8. A feature with no past: replay, and stamp the time live would have had.
9. A copy that lies quietly: work out a sample of live answers again.
10. A definition that changes: versions side by side, listed by each model.
11. One store for every team: grants at every way in, and tests that must hear "no".

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A replaced worker that wakes up {#late-worker}

A worker pauses for a minute. We take it for dead, and give its work to another. Then the first one wakes up and finishes an old write. The kettle's 12:58 slice goes back from 12 clicks to 9.

{{figure: old-write}}

So every write carries a number that goes up each time this part of the stream changes hands. This is a **fencing token**.

The online store keeps the highest one it has seen for each slice, and refuses a lower one. The check and the write are one step, so nothing slips between them. A refused write gets no offline record.

One gap remains. A worker may die after writing counts online and before putting them in the files. The next worker writes them again, with a later time. So training sees those counts a little later than live did, which is the safer mistake.

### One item in every request, or a page in one call {#busy-item}

Suppose every prediction reads the same item, because it's on every page. All those reads go to one shard. Each of its three copies is asked for {{hot_rows}}, which is all a machine can do.

{{figure: busy-shard}}

So the feature server keeps the rows of busy items in its own memory. Nightly rows can stay until the next switch. Slices may stay for a second or two, which still fits inside the freshness we promised.

Those rows are shared by every model, so the grant check comes first, cached or not. From a cached row, the server hands a model only the features on its version's list.

The home page is the other way round. Its twenty lookups each read Mira's rows again. Send the page as one call instead, and the server reads them once.

That call waits for nearly every shard, so about {{wide_late}} meet a slow read. Asking another copy matters more here. With it, both copies are slow in only {{wide_both_late}}.

### One model's traffic runs away {#surge}

A bug makes one model ask for ten times its usual rows, and the shards slow down for everyone.

{{figure: row-limits}}

Each model has a limit, counted in rows a second and not in lookups, since one lookup may read far more rows than another. The feature server refuses past the limit before it reads anything. That model falls back to its defaults, and its team is paged. The others don't notice.

Large training jobs never read the online store. They run over the files, on machines of their own. A backfill does too, and if it must also fill the online store, it writes slowly, within a limit of its own.

### All copies of a shard lost, or the stream job stops {#lost-parts}

If all three copies of a shard are lost, lookups there return defaults, marked missing. Meanwhile, new copies are filled from the latest offline records.

When the stream job stops, its slices stand still, and old ones leave the window. So counts sink towards 0, which looks like a quiet night.

A slice's age can't tell the two apart, since a quiet user's slices are old too. So for each part of the stream, the job keeps writing the time it has read up to, even when no clicks come. When that falls behind the clock, the feature server marks those counts stale, and we're paged. After a restart, the job catches up in order.

If the registry is down, feature servers use the lists they last read. New models and grants wait, and so does taking a grant back. So once a server's lists are an hour old, it sends defaults for private features. Other lookups don't notice.

### Seven days, and other windows {#longer-windows}

A week in one-minute slices is {{week_slices}} for every user and every count. That's far too many.

{{figure: wider-slices}}

Keep minutes for the last hour, hours for the last two days, and days beyond that. The far edge of a week then moves a day at a time, so the count can be off by up to a day's clicks. Training adds the same slices, so both sides still agree. The definition says how far each window's edge may move.

Some counts can't be added up. "Different items viewed" isn't the sum of each minute's different items, since one item may be in two minutes. For those, keep a small sketch in each slice, a summary that can be merged, and accept a small error.

### Features only the request knows {#from-the-request}

How far is Mira from the shop? How long since her last click? Neither can be stored ahead, since both change with the moment. Each is an **on-demand feature**: one worked out from the request itself.

The definition says how to work it out, from the request's fields and stored values. The feature server does it live. The builder uses the same code for a training row.

So the label must carry the same request fields, such as where she was. Without them, the feature can't be rebuilt.

### A source table that arrives late, or is corrected {#tables-late}

One night the orders table arrives four hours late. The run waits, and live requests keep yesterday's values until the switch. Training gets the same, because the join uses the time of the switch.

A rebuilt night uses the table's real arrival time too, not the usual one.

A week later, the orders team finds a mistake and sends the table again. That's a new table, with its own arrival time. The old rows stay, so a past training row still shows what live believed. For the corrected history, build a new version of the feature.

### What it all costs, and what to drop {#whole-cost}

The online store is most of the bill. The stream job and two years of files are small beside it, and the feature servers and the nightly run come on top.

{{figure: bill}}

So savings come from memory. Keep unread features offline only, retire old versions, and show each team its price.

Fast local disks would hold the values on few machines. But a disk reads far fewer rows a second, so the reads and writes could need about as many machines as memory does now. Move only rarely read features there.
