## The question {#question}

Design a system that reads satellite images to track change, such as new buildings, flooded land or cleared forest, for an agency that plans land use. Images arrive from many satellites at different resolutions and dates, and the archive grows every day. Cover the goal and how change is defined, the pipeline for images with clouds and gaps, the features and model you would use, how you would check results against ground truth, and how results are served and kept current.

{{figure: question}}

We'll follow one place. Kelby is a growing town by a river. Its tile, one square kilometre of the map, holds the edge of the town, a spring maize field, a strip of forest and a field that was graded bare in April.

The last clear look at Kelby was on 8 May, from a satellite with 10 m pixels. Then the monsoon came, and every pass all summer saw only cloud.

On 12 September an image from a sharper satellite arrives, with 3 m pixels.

A lot happened in between. A warehouse went up on the bare field, and the maize was cut in late August. A small cloud sits on the tile's north edge, its shadow on the forest. And floods are filling rivers elsewhere in the country.

Priya is one of the agency's analysts, the people who look at images and say what really changed.

Here's one problem to keep in mind. Today a simple rule picks which pairs of images analysts see. Whatever that rule misses, nobody ever looks at, so nothing ever says it was missed. Step 4 comes back to it.

## What we're building {#scope}

A **pair** is the new image of a place, set beside the last clear image of the same place. Each pass that is clear enough makes one. Today a rule flags pairs for analysts to review. Later a model sends them alerts.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the agency do with a result? | It sends a team to new buildings, flooded land and cleared forest. Planners read a map layer of change. |
| How fast must a change be reported? | Within {{alert_sla_hours}} of the image arriving. |
| Which images, and how often? | Several satellites, from about 1 m to 10 m a pixel. Each place is seen about every {{revisit_days}}. About {{usable_pct}} of passes are clear enough to use. |
| How much land, and how much of it changes? | {{monitored_km2}}, cut into {{tiles}}. About {{events_per_day}} are new changes; most pairs show none. |
| What is too small to matter? | Anything under an agreed smallest size, {{min_change_m2}}. |
| How do we know what is true on the ground? | Analysts review {{labels_per_day}} between them, and a verdict is final in {{analyst_delay_days}}. Field checks are few, {{field_checks_per_month}}, and take {{field_delay_days}} to come back. |
| Is there a system today? | A rule on differences of a plant index and a water index. Analysts review what it flags. |
| Can we run experiments? | Yes, on regions, for as long as you need. The analysts are one shared team. |

So we build a service that judges every usable pair, and puts each change it finds on the map within the deadline. It sends analysts the changes most worth their time, and learns from their verdicts. It must also know what it misses, and take in new satellites and new models without a wave of false alerts.

What does doing well mean? The agency's target: find {{find_target_pct}} of new changes, with at least {{confirmed_floor_pct}} of the alerts sent to analysts confirmed. And all of it fits the analysts' day.

We leave out buying images and correcting them: the operators deliver corrected images. Sending field teams and issuing permits are someone else's, and so is the map application. We publish the layer it reads.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{alert_sla_hours}} to report.** Images can run in batches every few hours. No part has to answer while someone waits.

**{{events_per_day}}.** Change is rare. Most pairs show nothing, so a model that never alerts is right about nearly every pixel.

**{{model_gpu_hours_per_day}} to run a model on every pair.** That's a few hours of one GPU. Machines are not the limit here; people are.

**{{label_coverage_pct}} of usable pairs is ever seen by a person.** Every label comes from analysts, so whoever picks those pairs decides what any model can learn. {{fig:daily-pairs}} shows the day to scale.

{{figure: daily-pairs}}

**{{field_delay_days}} for a field check.** Field checks come back too late, and too few, to train on. Analysts' verdicts train; field checks audit them.

{{all-numbers}}

## Step 1: Flag big jumps in a plant index {#index-rule}

Kelby's September image has arrived, and any change in it must reach the map within {{alert_sla_hours}}. Nobody has trained anything yet, and there are no labelled pairs.

> Think first: No model exists yet. What could flag change in the Kelby tile today?

Start with the rule the agency already runs. It lays the new image over the old one by the map position each image carries, and nothing more. Then, for every pixel, it works out a **vegetation index**: a number for how green the ground is, from two colour bands. It works out a water index the same way.

Where the plant index falls, or the water index rises, past a threshold, over a patch above the agreed smallest size, the rule raises a flag. An analyst then looks.

{{figure: kelby-pair@rule}}

Run it on Kelby's pair, as {{fig:kelby-pair}} shows. The cut maize field lost its green, so it's flagged as cleared. The cloud's shadow darkens the forest: flagged. The new image lands half a pixel off the old one, so the river bank shows a thin strip of new water: flagged.

And the warehouse? It stands on a field that was already bare in May. Bare soil and a roof both have no plants, so the index hardly moves. The rule says nothing.

The rule needs no training, and anyone can read why it fired. It stays to the end, as the fallback when the model is down, and as the bar any model must beat.

But it sees plants and water, not buildings, and any change of light or season looks like change to it. Across the country it raises {{rule_flags_per_day}}, {{rule_load}} what analysts can review. Of the flags they do review, only about {{rule_confirm_pct}} are confirmed.

Most flags aren't the land at all. Which differences can we take away before anyone judges?

## Step 2: Put both images on one grid, and mask the sky {#same-grid}

Two of Kelby's three flags aren't the land. The new image sits half a pixel off the old grid, so the river bank lights up as a strip. A small cloud's shadow darkens the forest.

> Think first: Kelby's river bank and forest were flagged. What has to happen to two images before anyone compares them?

Make the two images comparable first. Map positions are off by a few metres. So we move the new image onto the old one's grid by matching fixed points, such as road crossings and bridges, and the ground's height. That's **co-registration**: moving two images onto one grid, so each pixel is the same patch of ground in both.

Then bring both to the coarser pixel of the two, here 10 m. Why not the sharper one? The May image has no 3 m detail. Blowing it up invents pixels, and every edge would differ.

Next, the sky. A cloud model marks cloud, its shadow and haze as not seen. It learned from cloud outlines that analysts drew once, and each month they mark any cloud it missed on pairs they review. A pixel not seen is neither change nor no change: it waits for its next clear pass.

Don't fill it from the older image. A filled pixel shows no change by design, so land under a cloud would look unchanged when nobody saw it.

{{figure: kelby-pair}}

So the old side of a pair is built pixel by pixel. Each pixel comes from the last image that saw it clearly, and keeps that date. The pair builder saves each aligned pair under a pair id, with its masks, how far off the alignment still is, and the version of every step. A pair still off by more than a set limit is held back.

Kelby again. Aligned, the river's strip is gone. The shadow is not seen, so no flag can fire there. But the cut field is still flagged.

The warehouse covers {{warehouse_px}} on the coarse grid, above the smallest size of {{min_change_px}}.

This has a cost. The coarser grid hides small change: a lone house is a pixel or two at 10 m. And masked land waits for a clear pass, sometimes for weeks.

Floods come with cloud, so the optical images are blind to the class that matters most just when it happens. Go deeper adds radar, which sees through cloud.

The field really did change, from green to bare. Is that a change?

## Step 3: Say what counts as a change {#what-counts}

Kelby's maize field went from green to bare, 6 hectares of it. That's real, and no mask removes it. If change means "looks different", every harvest is an alert.

> Think first: Kelby's maize went from green to bare. Should the agency hear about it?

No. Define change by what the agency acts on. A change is a new building, flooded land or cleared forest, at least {{min_change_m2}}, present in the new image and absent at the last clear look. Harvest, ripening and a dry season are written down as no change, so analysts agree.

That smallest size is the **minimum mapping unit**: the smallest patch the map records as one change.

A label here is a verdict on one pair. An analyst draws each change's outline and its class, or says no change. A verdict is final after {{analyst_delay_days}}. In that time a second analyst checks a share of them, {{second_checks_per_day}}, and settles any dispute.

{{figure: label-days}}

So Kelby's verdicts would read: the field, no change; the warehouse, a new building of {{warehouse_m2}}; the shaded strip, not seen.

Once a later step sends the warehouse to review, its days run as {{fig:label-days}} shows. It's on the map within a day of 12 September. Priya confirms it two days later, and it's final two days after that.

What about field checks? They are the ground itself, but there are {{field_checks_per_month}}, and each takes {{field_delay_days}}. That's far too few and far too late to train on, so they audit the analysts instead.

An outline is slower to draw than a yes or a no. Analysts also disagree on edges and half-built sites, and a verdict is a person's reading of two images, not the ground. Go deeper says how we measure that.

One more thing. Analysts judge only the pairs they are shown, and today the rule picks them. The rule never showed anyone the warehouse.

## Step 4: Have analysts look at pairs drawn by chance {#random-share}

Every verdict so far is on a pair the rule flagged. The rule can't see a roof on bare soil, so no verdict says what one looks like. A model trained on them would miss the warehouse too.

> Think first: Every verdict so far is on a pair the rule flagged. What can a model trained on them never learn?

That's **selection bias**: learning only from the cases our own choices let us see. Sending analysts the pairs that look most changed doesn't help. That's what the rule already does, and its misses are pairs that look unchanged to it.

So spend part of the analysts' day on pairs drawn at random from all usable pairs: {{random_labels_per_day}}. The draw is chance alone, so nothing about a pair decides whether it gets looked at. Only these pairs can say what the rule misses.

{{figure: who-looks}}

Each pair's chance of being drawn is saved with its verdict. It gives the pair its weight: how many pairs it stands for in every count. Here each drawn pair stands for {{random_weight}}. Later steps change how the chance is set, but never stop saving it.

On 12 September the draw doesn't pick Kelby. It picks a tile near another town, where a new roof stands on bare soil. The analyst draws its outline. That one verdict says that roofs on soil exist, and that the rule misses them, for every pair it stands for.

The flags stay useful too. Thousands of rejected harvests teach what isn't change.

The draws find little: about {{random_positives_per_day}}, since most drawn pairs are empty. That's the price of knowing what we miss.

Now we have verdicts on the flags, and on a fair sample with roofs on soil in it. A rule on one index can't learn from them.

## Step 5: Train a model that reads both dates {#two-dates}

One index can't tell a cut field from felled trees: both lose their green. Nor can it see a roof on soil. Shape, texture and what lies around a patch tell them apart, and only when you look at both dates together.

> Think first: Which model can tell Kelby's cut field from cleared forest, and see the roof?

| Option | Verdict |
|---|---|
| Map each image alone, then compare the two maps | Breaks: the errors of both maps add up, so a roof misread in May shows up as new in September |
| Boosted trees, many small decision trees added up, on each tile's statistics | Works at a cost: they can say something changed in a tile, but not where, how big, or what |
| One encoder over both dates, and a map of change | Our pick |

A classifier on the new image alone fails too. It sees a warehouse, not that the warehouse is new, so every old building becomes an alert.

So we train a change model. An encoder, the part of a network that turns an image into features, reads each date. It uses the same weights, the numbers it learned, for both. Their features are compared pixel by pixel. A decoder then turns them into a map, marking each pixel as new building, flooded land, cleared forest or none.

A model with that shape is a **Siamese network**: one network, with the same weights, reading two inputs so their features can be compared.

{{figure: two-dates}}

Pixels of one class join into a change, kept if it's above the smallest size. Each change gets a score from 0 to 1, and higher means surer.

The inputs are what the pair builder saved: the aligned, masked pair with all its colour bands and indices, the satellites, the dates and the season. No input may come from after the pair arrived, such as a verdict on a neighbouring tile. A training row is a saved pair joined by pair id to its final verdict, with its weight.

Change pixels are rare, so training counts each one many times over. Otherwise the model learns that "none" is nearly always right.

It runs on every usable pair, for {{model_gpu_hours_per_day}} of GPU time. That's cheap, so there's no reason to run it only where the rule flags. The warehouse was never flagged, and the model would never see it.

Kelby's pair: the cut field scores low, since the model has seen thousands of harvests rejected. The shaded strip isn't scored. The warehouse comes out a new building of {{warehouse_px}}, with a score of {{raw_warehouse}}.

The first model sees few roofs on soil: chance draws find {{random_positives_window}} in a training window, in all. That's shared over three classes and every kind of pair, and floods are rarest. Each roof it then sends to review becomes a verdict, so the next model sees more. And it's harder to explain than an index, so every alert carries both images side by side.

The model says {{raw_warehouse}}. Is nearly every change scored like that real?

## Step 6: Turn the score into a real chance {#real-chance}

The model scores the warehouse {{raw_warehouse}}. But of drawn changes from the same two kinds of satellite scored like it, only {{warehouse_chance}} are confirmed. The map and the queue both read the score as a chance, so the gap matters.

> Think first: The model says {{raw_warehouse}}. Can the map show that as the chance the warehouse is real?

Not yet. Training counts each rare change pixel many times over, as Step 5 said, so the scores run high. And a pair from a sharp and a coarse satellite scores differently from two sharp ones, which see a roof clearly.

So we fit a curve from score to the share confirmed, on drawn verdicts. That's **calibration**: making a score match how often the thing really happens. Verdicts on alerts can't do it: alerts are picked by score, so the bands below the cut have none.

A pair is one of three kinds: two sharp images, a sharp and a coarse one, or two coarse ones. We keep one curve for each class and each kind of pair, nine in all.

{{figure: score-to-chance}}

Nine curves need many confirmed changes, and uniform draws find only a few a day. So from now on, half the daily draws lean towards high scores. Each pair's chance of being drawn depends on its score, and is saved, as before. Within each band of scores the draw is still by chance, so each band's share confirmed comes out right.

Those draws find {{lean_positives_per_day}}, about {{curve_changes_month}} for each curve a month. Refit the curves every month, and check them the simple way: of changes given {{warehouse_chance}}, about that share should be confirmed.

For Kelby, the curve for a sharp and a coarse image turns {{raw_warehouse}} into {{warehouse_chance}}.

Within one kind of pair the order of changes stays the same. Across kinds it changes, and the queue mixes every kind.

There's a cost. The uniform half is smaller now, so it finds fewer of the changes no model scores high. And a new kind of pair has no curve until it has verdicts.

The warehouse is probably real. Is it worth one of today's review slots?

## Step 7: Send analysts the changes worth their day {#alert-budget}

Meeting the agency's target on a usual day takes {{alerts_needed}}. That's just inside the {{alert_reviews_per_day}} kept for alerts. A review slot is one pair an analyst can review in a day.

In mid-September, flooded land makes the day's changes {{flood_factor}} as many, and it takes {{flood_alerts_needed}}.

{{figure: places}}

Where does {{alerts_needed}} come from? A change counts as found once an analyst confirms it. So take {{find_target_pct}} of the {{events_per_day}}, and divide by the {{confirmed_floor_pct}} of alerts that are confirmed.

> Think first: Analysts can review fewer alerts than the floods bring. Who decides which ones they see, and how?

One fixed score cutoff fails. The number of alerts swings with the weather, so in a flood week it sends three times what analysts can review.

Which alerts reach a person is a policy, set by the agency, and kept apart from the model. The share of alerts confirmed is the **precision**: of the alerts sent, the share that are confirmed. The agency sets how much each class matters, the lowest precision it accepts, and the day's slots.

The policy ranks changes by chance, times area, times the class's weight. The area is capped, so one vast flood can't take every slot. Chance alone would rank a sure small shed above a likely flood across a whole village.

Floods come first, since people may be in the water. A building can wait for a later day's slot. The day's cut is the rank where slots run out.

Every change goes on the map within the deadline, marked unconfirmed, with its chance, so nothing is dropped unseen. Planners read the mark and the chance.

On 12 September floods in river districts fill the day's slots. Kelby's warehouse ranks below them, under the day's cut. It goes on the map, unconfirmed, at {{warehouse_chance}}. Two days later the floods ease, and Priya confirms it.

A flood week leaves {{flood_backlog}} with no slot. They stay on the map, unconfirmed and read by their chance, and the oldest leave the queue after a set time. The gap is reported every day, and it tells the agency whether to hire or lower its target. On usual days there's little room to spare.

Next month brings a new model. How do we know it's better?

## Step 8: Judge a new model on pairs nobody chose {#offline-gate}

Only {{changed_pixel_pct}} of pixels change, so a model that never alerts gets nearly every pixel right. And most labelled pairs were sent to review by the rule or the live model. A test made of them never asks about roofs on soil.

> Think first: A new model gets nearly every pixel right. Is it better than the one we run?

Judge by changes, not pixels. **Recall** is, of all the real changes, the share the model found and put on the map. We count it on drawn pairs only, each at its weight, since only they hold the misses. Precision we count on the top alerts that fit the day's slots, not on every alert.

The agency's target counts changes an analyst confirms, and those are fewer: the day's cut decides how many reach a person. Recall is the most the queue can find.

Then split with care. Train on {{train_window_days}} of verdicts, in most districts, and test on the weeks after, in whole districts kept out. One building site sits in many pairs, and neighbours share their soil, season and floods.

{{figure: test-split}}

The October model trains on July to September, Kelby's verdict included, and is tested on early October, in districts it never saw.

A mid-September flood covered dozens of neighbouring tiles. Split by pair, some of them train and their neighbours test, so the model is tested on a flood it has already seen. Split by district, it isn't.

The gate: the new model beats the live one by more than the test's sampling could explain, and no class or kind of region gets worse. Both models are scored on the same drawn pairs, so only the changes where they disagree decide.

How sure is that? The test holds {{test_changes}}, nearly all from the draws that lean to high scores. If each counted the same, that would fix a share near {{find_target_pct}} to within about {{recall_margin_pts}}.

But the misses sit at low scores, and only the uniform draws reach them. The test holds about {{test_uniform_changes}} of those. Each stands for twice the {{random_weight}} a drawn pair stood for in Step 4, since the uniform half is half as big. A handful like that can't pin the share found to a few points.

So the gate decides on what it can measure: the changes both models score high, and the drawn changes where they disagree. The share found overall is added up from the uniform draws over months, and reported with its wide margin.

Old pairs still can't show how the new model fills the queue. What happens when it goes live?

## Step 9: Run it beside the live model first {#shadow-run}

The October model passes the gate. It finds many more small buildings in towns, most of them real. Switched on everywhere, it would push the day's cut up. Buildings elsewhere that get a slot today would lose it.

> Think first: The new model wins on old pairs. What can only live pairs show, before analysts meet it?

The test can't show how many alerts each district gets, and that's what the shared queue feels. So first we run the new model beside the live one, on every pair, for two weeks. It draws changes and sends nothing. That's a **shadow run**: a new model running on live pairs, its output counted and never sent.

We count what it would send, by district and class, against the slots. Town districts would get about half as many alerts again, while the others stay level. In all, it would want more alerts than there are slots.

{{figure: shadow-count}}

Floods still come first, since their class weight holds them at the top. What moves is the cut: town buildings push out lower-ranked buildings in other districts. The agency sees that, district by district, before it decides.

Then the new model goes on to an experiment, on blocks of whole districts, so one site never sits in both arms.

Each arm gets its own share of the analysts' day. Mix the two at random in one queue, and one model's flood of small buildings eats the other's slots, so neither is judged on its own.

Each arm is judged by the share of its alerts confirmed, about {{arm_reviews}} each in two weeks. Reviews aren't independent, though: one flood or one building boom fills many tiles of one district. So districts are paired by region and recent alerts, one of each pair to each arm, and each arm is also compared with its own weeks before.

Its share found comes from the drawn pairs, which neither model chose. Guardrails stop the experiment: a queue that overflows, or floods reviewed later than before. Going back means pointing at the old model, still loaded.

The cost is two models running at once, and a good model that waits weeks before it reaches every district.

Models now change safely. But the images themselves can change under them.

## Step 10: Notice when the images change {#drift}

On 1 November the 3 m satellite's operator changes how it corrects its images, and they come out a little redder. Its pairs start to report far more cleared forest than usual, Kelby's forest edge among them. No verdict will say they're wrong for days.

> Think first: One satellite's images changed overnight, and no verdict will say so for days. What can tell us today?

Not the share of alerts confirmed. Verdicts take days, and analysts would spend them on false alerts. Retraining every night doesn't help either: last night's pairs have no verdicts.

Watch what needs no verdict. When live images move away from the ones the model learned from, that's **drift**, and some of it shows at once.

A monitor watches each satellite and each of the operator's processing versions. It counts the share of pairs alerted by class, and the spread of scores. It also tracks how far off alignment is, and how much is masked.

Each is compared with the past weeks, and with the same weeks last year, since seasons move them too. One version jumping while the others stay level points at the images, not the land.

{{figure: one-sensor}}

How fast? A batch from that satellite holds about {{sensor_alerts_per_batch}}, give or take {{batch_noise}} by chance alone. A doubling stands far outside that, so it shows in the first batch, within {{batch_hours}}.

Weather moves the counts too, and a flood week can triple them. But weather moves every satellite's pairs over the same regions alike. So the alarm compares each version with the others in the same batch, not with past weeks alone.

So on 1 November the alarm fires on the first batch after the change. The satellite's new pairs go on the map with a mark, and leave the alert queue.

Then we refit its curve. Half the drawn slots go to that version's alerts, picked by chance. In three days that's {{held_checks}}, enough to refit a shift of its old curve, and its alerts return to the queue.

A new satellite, or a new version, is treated as a new kind of pair in the same way.

An alarm isn't a verdict: a real flood also makes one region jump, so a person looks first. A held satellite leaves its regions with unconfirmed changes for a few days. And while it takes drawn slots, the rest of the country gets fewer.

If the model itself is down, the masked rule writes the map, marked as such.

## The final design {#final}

Here's the whole system. Images flow from the operators, through the pair builder, to the model, the curves and the policy. Verdicts flow back from analysts to the trainer.

{{figure: map}}

First, Kelby's September image becomes an alert.

{{figure: flow-alert}}

Then Kelby's verdict helps make the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this hard: a difference is rarely a change, people see only a sliver of pairs, and who picks them decides what any model learns. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the agency acts on, the deadline, who says what is true |
| 9 | Steps 1 to 3: the rule, one grid and masks, what counts as a change |
| 10 | Steps 4 and 5: pairs drawn by chance, and a model that reads both dates |
| 9 | Steps 6 and 7: a score that means a chance, and the analysts' day |
| 11 | Steps 8 to 10: a fair test, a run beside the live model, and images that change |

Say early that pairs the rule never flags never get a verdict, unless someone draws them by chance.

Expect a push on floods under cloud, on rerunning five years of images, on analysts who disagree, or on regions that stay hazy. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the agency's rule, and let one pair at Kelby break each design in turn.

1. No model yet: a rule on plant and water indices.
2. Flags that aren't the land: one grid, and the sky masked.
3. A harvest that looks like change: say what counts, and who decides.
4. Verdicts only on the rule's flags: a share of pairs drawn by chance, with the chance saved.
5. A roof on soil: one model that reads both dates.
6. A score that runs high: a curve to a real chance, for each kind of pair.
7. More alerts than places: a policy that ranks by chance, area and class.
8. A test that pixels flatter: count changes on drawn pairs, in districts held out.
9. A queue a new model could swamp: run it beside the live one first.
10. A satellite that changes: watch what needs no verdict, by satellite and version.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Running a new model over five years of images {#archive-rerun}

The archive holds {{archive_pairs}}. One pass of the model over all of them is {{rerun_gpu_days}}, which is {{rerun_days}} on the GPUs we can borrow. That's a price, not a wall, so we pay it only for a new class or a clear gain.

{{figure: rerun}}

A cheap first pass on index differences keeps {{screen_keep_pct}} of pairs for the model, and cuts the run to {{rerun_days_screened}}. But what it drops is gone, so its misses are measured on drawn pairs before it's trusted. Every change on the map records the model version that found it.

### Floods under cloud {#floods-under-cloud}

Floods come with cloud, so the ordinary images are blind when floods matter most. Radar sees through cloud, and still water shows up dark and smooth in it.

{{figure: radar}}

So floods get a second path: a radar-only flood model with its own curve. Its labels come from the next clear pass, where analysts confirm the water. Water outside its usual extent for that month is a flood. Rice paddies and a river in its wet season are not.

### Making use of the sharp images {#sharp-pairs}

When there's a recent clear look from the same kind of sharp satellite, compare like with like, at the sharp pixel. Otherwise fall back to the coarse grid. The smallest change we can see then depends on the pair, and each change records which pair found it. A lone house is found only by sharp pairs.

### When analysts disagree {#analysts-disagree}

The second checks measure agreement, class by class, and a third analyst settles a dispute. Edges and half-built sites are the usual quarrels. Field checks measure how often analysts and the ground differ, by class.

Suppose a confirmed pond turns out to be a fish farm. One case changes nothing. A rising rate of those for water sends us to the analysts' guidance first, before any model.

### The day's hours, and a model that is down {#the-day}

Images arrive all day, and run in batches every {{batch_hours}}. Storing, aligning, masking, the model and publishing all fit inside {{alert_sla_hours}}, with room for a failed batch to run again.

{{figure: day-hours}}

What survives a restart: the archive and the saved pairs. So only pairs that hadn't finished run again. If the model is down, the masked rule writes the map, marked as such.

### What the planners' map holds {#change-map}

Each change keeps its outline, class, the dates it happened between, its chance, its status, and the model and pair behind it. The old image moves on with each clear look, so a change is reported once. Two passes that each see half a building site are merged by place. The map is published as static tiles, which are cheap to read.

### Regions the sky hides {#hazy-regions}

Some regions stay hazy for weeks. We report coverage by region, so silence never looks like no change. A pixel unseen for weeks is shown as unseen, not unchanged.

When it clears, any change in it comes with a long window of dates. Radar and the next clear pass fill in.
