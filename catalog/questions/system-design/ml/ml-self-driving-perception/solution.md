## The question {#question}

Build the perception system of a self-driving car. Many times a second, it turns what the cameras, radar and lidar read into a list of what is around the car: other cars, people, lanes and signs. The planner, the part that steers and brakes, reads that list and its warnings, and nothing else. A person in the car's way must never go unreported.

{{figure: question}}

We'll follow one person. Rosa gets off a bus at dusk and crosses a road with no crossing, in a dark coat.

One car of our fleet drives that road every evening at {{speed}}, the fastest speed on roads where people may cross. That's two metres every frame. Its owner sits at the wheel, ready to take over.

Three evenings matter most. On day 0, Rosa steps out 60 metres ahead. On day 2, she waits on the centre line as the car passes. On day 9, oncoming headlights glare into the camera just as she steps out.

We'll follow her crossings from the sensors, through the labels and a new model, to the evening that model steers.

An average car meets a person in its way about once every {{car_days_per_encounter}}. Rosa's road at her hour is unusual, which is why her crossings keep coming back.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What must the system output, and how often? | Every frame, {{frame_rate}}: each vehicle, person and sign around the car, with its place, size, speed and class, and the lane lines. Within {{latency_budget}} of the sensors capturing it, on the car's own computer. |
| What failure can't we accept? | A person in the car's way whom the list doesn't show in time, and doesn't warn about either. Miss at most {{target_miss_pct}} of those moments. When it can't see, it must say so. Braking for things that aren't there matters less, but it matters. |
| How fast do the cars go where people may cross? | Up to {{speed}}. The planner reads each person's score as the chance she is there. It slows at {{slow_chance}} or more, and brakes once she has held for {{confirm_frames}}. |
| Which sensors, and what exists today? | Several cameras, radar and lidar, all in step. Today a detector per sensor reports what it is sure of, and rules merge the boxes. |
| How big is the fleet, and what can a car send back? | {{fleet_vehicles}}, each driving about {{drive_hours}} a day with its owner at the wheel. Each can send about {{upload_gb}} a day. |
| Who labels the frames? | A team that can check about {{human_frames}}. Anything beyond that you design. |
| Can we try a model on real cars? | Yes. A model may run on every car without steering, and may be given the wheel in stages. Nobody is put behind an untried model by chance. |

So we build the part that turns sensor readings into that list, every frame, in time. It must report every person in the car's way in time, and say so when a sensor can't see.

It must learn from what the fleet drives, with labels better than the car's own guesses. And before a new model steers, we must show its miss rate, then update the cars in stages with a way back.

Doing well means two things together. A person in the car's way is reported early enough in all but {{target_miss_pct}} of such moments. And the car brakes for nobody no more often than today.

A miss here means a late report, not a crash: on day 0 the car still stopped. The aim is still none. {{target_miss_pct}} is the line we can prove on the fleet before a model steers, and step 9 shows what even that takes.

That second one has a name, **phantom braking**: the car braking for something that isn't there. Without it as a guardrail, a model could meet the first goal by braking for everything. {{fig:goal}} shows the aim and what the fleet counts.

{{figure: goal@fleet}}

We leave out the planner, and how the car steers and brakes. The maps, the car's computer and the channel that sends updates to cars are someone else's too. And we don't predict where a person will walk next.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{latency_budget}} per frame.** From the sensors capturing a frame to the planner reading its list. That is time for one pass of one model and a tracker, with a few milliseconds spare for a check.

**{{upload_share}} of what a car records can come home.** A car keeps a tiny share of what it sees, so what it chooses to keep decides what we can learn.

**{{human_frames}} checked by people.** That's a sliver of what arrives. So drafts of labels come from a model, and people spend their day on the moments that matter.

**{{encounters_per_day}} across the fleet.** An encounter is one person in the car's way, start to end. This rate decides how fast evidence about a rare miss piles up, and so how a model is proven. {{fig:day-of-driving}} puts the four side by side.

{{figure: day-of-driving}}

{{all-numbers}}

## Step 1: Follow Rosa through today's car {#today}

The car needs a list of what is around it every frame, within {{latency_budget}}. A system already does this. Let's watch it meet Rosa.

> Know first: A camera sees colour and shape, but judges distance poorly far away. Lidar sends out laser pulses and measures the distance to each point they hit. Radar sends radio waves and measures distance, and speed towards or away from it, even in rain, but sees little shape.

> Think first: A frame arrives with Rosa stepping out ahead. What does today's car do with it, and when does she appear in the list?

Follow one frame through. The sensors capture a frame set: one reading from every sensor at the same moment. A sync step lines the readings up in time and in space, using each sensor's alignment, which says where it sits on the car and which way it points.

Then each sensor's detector reports the objects it is sure of. The camera's gives each object's class, and finds lanes and signs. The lidar's gives shape and distance, and the radar's gives speed.

Rules merge boxes from different sensors that overlap. A tracker joins each object to the frames before, so it keeps an identity and a speed, and the planner gets the list.

It needs no new training, and every box can be traced to one detector. It stays to the end as the yardstick that every new model is compared with. Its lidar and radar part stays on the car too, and step 7 puts it to work.

Now day 0. Rosa steps out 60 metres ahead, as {{fig:crossing}} shows. Lidar puts a few points on her, too few for its detector.

Radar gets a weak echo with hardly any speed along its beam, since she walks across it. The camera sees a dark smudge.

{{figure: crossing}}

Each detector waits to be sure. The lidar's is sure at 34 metres, and the camera's at 30. The car brakes as hard as it can, and stops short of her.

Notice what happened. All three sensors had something on Rosa from the first frame. But each detector throws away what it isn't sure of alone, and nothing ever adds the three faint signs up.

The car stopped. Was 34 metres a miss? We haven't said how early is early enough.

## Step 2: Work out how far ahead the car must see {#range}

Reported at 34 metres, Rosa left the car {{rosa_room_m}} to brake in. Stopping in that took {{rosa_decel}}, harder than an ordinary hard stop. On a wet evening it might not have stopped at all.

> Think first: How early must the car report Rosa for her crossing to count as seen in time?

"Never miss a pedestrian" has to become a distance. At {{speed}}, three things happen once a person is first in the list, and the car keeps moving through all of them.

1. The frame is processed. The stages from capture to list are budgeted at {{perception_ms}}, which is {{travelled_m}} of road.
2. The tracker holds her for {{confirm_frames}}, so one stray frame can't make the car brake. That is {{confirm_m}}.
3. The car brakes, at an ordinary hard stop. That takes {{braking_m}}.

Together they make {{needed_range_m}}. That's the car's **stopping distance**: the road it covers from seeing a hazard to standing still, with perception counted in. {{fig:stopping}} lays the three end to end.

{{figure: stopping}}

Now we can say what counts. A person is in the car's way when she is in or beside its lane within that distance, and one such crossing is one encounter. She counts as reported when the list holds her at a chance of at least {{slow_chance}}, the planner's line, or when it warns that a sensor can't see. An encounter is missed if she reaches that distance unreported.

Because a warning counts, warnings are counted too. A car that warned all evening would never miss anyone. So their rate sits beside phantom braking as a guardrail.

Day 0's first report came at 34 metres, inside the sum. So day 0 was a miss, though nobody was hurt.

The target counts encounters, not frames: at most {{target_miss_pct}} missed. Counting frames would hide the one moment that matters. Day 0 has Rosa in most of its frames, yet she was reported too late.

The range stretches with speed, so the fastest roads decide what every sensor and model must reach. On a wet road the brakes do less, so we take the planner to drive slower there, and the range stays the same. And holding a person for more frames cuts phantom braking, but eats range.

Day 0 is a miss we know about, because the car braked hard. How many crossings like hers never leave the car at all?

## Step 3: Choose which frames leave the car {#uploads}

One car drives {{car_frames_per_day}} and can send {{car_upload_frames}}, which is {{upload_share}} of what it records.

Day 0 came back because the car braked hard. Day 2 left nothing.

> Think first: The car can send one frame in a few hundred. Which ones, and what will the set we get be blind to?

Sending everything is out. The fleet records {{raw_bytes_per_day}} a day, and can send {{upload_bytes_per_day}}. So each car keeps windows of frames when something worth learning from happens. A window is a run of frames, a few seconds before and after a moment.

A window is kept when:

- the car brakes hard,
- the owner takes over,
- any detector reports a person within range,
- or two sensors disagree.

Each kept window reaches back some seconds, so day 0's starts before Rosa steps out. It's sent home that night.

{{figure: kept@rules}}

Day 2 is different. Rosa waits on the centre line as the car passes. No detector reports her, the car doesn't brake, and the owner does nothing. No rule fires, and by morning the frames are written over.

This is **selection bias**: learning only from the cases our own choices let us see. The windows hold only what today's car noticed. Train on them alone, and a model learns the world as today's car saw it.

So beside the windows, each car keeps frames at random, at a small fixed keep rate, and saves that rate with them. No rule chose them, so they are not biased. A frame kept at 1 in 100 stands for 100 frames like it. Counted that way, they show what the fleet really drives.

{{figure: kept}}

That costs room the windows could use. And it doesn't rescue day 2. People check only a sliver of the random frames, and across the whole fleet about {{audit_critical_frames}} of those they check hold a person in the way. A random check almost never lands on a day 2.

A miss nobody noticed still leaves no trace. Only a path that sees what today's car doesn't can keep it, and step 9 brings one.

Meanwhile, day 0's window is in the lab. In most of its frames, no detector said anything about Rosa. What do we tell a model she was?

## Step 4: Label where Rosa really was {#labels}

Day 0's window has Rosa from 60 metres, but today's detectors named her only from 34. Use their boxes as labels, and the next model learns that the first frames hold nobody. It would be just as late.

> Think first: Rosa's first frames have no box from any detector. Where does their label come from?

| Option | Verdict |
|---|---|
| Today's detectors' boxes as labels | Breaks: they copy today's misses, and Rosa's first frames are taught as empty road |
| People draw every box | Breaks: they check {{human_frames}}, about {{reviewed_share}} of what arrives, and the model needs millions of ordinary frames too |
| The offline model labels everything alone | Works at a cost: it scales, but its own mistakes become the new model's, and nobody sees them |
| Offline drafts, people on every encounter, and a random check | Our pick |

Offline, in the lab, two things change. There is no deadline, so a much larger model can read every sensor at full detail. And the frames after each moment are already recorded.

So the large model finds Rosa where she is clear, at 30 metres, where every sensor sees her. Then it follows her track back, frame by frame, to 60 metres, where she stepped off the kerb. That's **auto-labelling**: a large offline model drafting labels, which people then check. {{fig:track-back}} shows the two sets of labels side by side.

{{figure: track-back}}

People check the drafts, every encounter first. A reviewer looks through day 0's frames and fixes one box. The fleet drives {{critical_frames_per_day}} with a person in the way, so encounters take most of the reviewers' day.

The boxes reviewers fix show how often the drafts are wrong. They can't show a person the drafts left out of a frame no rule kept. So the rest of the day, {{audit_frames}}, goes to random frames, which show how often drafts leave out people anywhere in view.

One rule keeps this honest. The labeller's sight of the future goes into the label only, never into what the car's model reads, because the car never has it.

Labels take time. Day 0 is checked by day {{label_delay_days}}, so about {{waiting_frames}} are always waiting. And reviewers disagree about far, half-hidden people, which Go deeper takes up.

Now we have a true track for Rosa back to 60 metres. Today's detectors still can't use it, because each one alone sees too little of her.

## Step 5: Add up faint signs from every sensor {#fusion}

At 56 metres, each sensor has a little of Rosa: a few lidar points, a weak radar echo, a dark smudge in the camera. Each detector waits to be sure alone. So the three faint signs are never put together.

> Think first: Each sensor has a little of Rosa at 56 metres. How do we turn three faint signs into one sure answer?

| Option | Verdict |
|---|---|
| Better detectors per sensor, same merge | Breaks: each still decides alone, so signs too faint for any one of them are still dropped |
| One camera model for everything | Breaks: a camera judges distance poorly far away, and at dusk it found Rosa only at 30 metres |
| Every sensor on one grid, joined before deciding | Our pick |

Join the sensors before anything decides. Each sensor's readings are turned into features, numbers that describe what it saw, and placed on one top-down grid around the car. That grid is the **bird's-eye view**: one map seen from above, where every sensor's features land in the cell they came from.

A layer then learns, cell by cell, which sensor to trust there: far away at dusk, the lidar and radar count for more than the camera. One shared network reads the grid and gives every output at once: boxes with class and speed, lane lines and signs. {{fig:grid}} follows Rosa's three signs into one cell.

{{figure: grid}}

Replay day 0 on this fused model: run its saved frames through it. Rosa's car is held out for testing, a car no model trains on. Her cell gathers the lidar points, the radar echo and the smudge. From 56 metres it holds a person box, while every single detector stayed silent until 34.

It's trained on the labelled windows from step 4. Now and then a whole sensor is blanked during training, so a covered camera is nothing new.

Does it fit the deadline? One pass takes {{model_ms}}. With capture, preparing the inputs and tracking, the stages add up to {{perception_ms}} of the {{latency_budget}}, which leaves {{budget_headroom}} spare, as {{fig:budget}} shows.

{{figure: budget}}

Capture counts from the end of each lidar sweep. A sweep takes a whole frame to turn, so preparing the inputs moves each point to where it was at the sweep's end.

The fused model costs us some things. Its box is harder to explain than one detector's. A sensor knocked out of line puts its features in the wrong cell, so each frame carries the car's alignment, and Go deeper checks it. The grid must also reach well past {{needed_range_m}}, and every metre more costs time.

And there's a catch. The box at 56 metres has a score of 0.08. The planner slows at {{slow_chance}}. What does 0.08 mean?

## Step 6: Make the score mean what the planner reads {#chance}

The planner reads a score as the chance a person is there, and slows at {{slow_chance}}.

Rosa's score is 0.08 at 56 metres. It passes that line only at 38 metres, inside the range, so read as it stands, day 0 is still a miss.

> Think first: The planner treats 0.08 as 8 in 100. How do we find out what it really is?

Nothing yet says that a score of 0.08 means 8 in 100. Training weighed the countless easy cells of empty road down, so the model would spend its effort on the hard ones. That makes it rank boxes well. But with empty road counted for less, its scores no longer match how often people really appear.

So check what scores mean, on labelled frames the model never trained on. The windows won't do: today's detectors chose them, so they lean towards people someone already noticed. Take every checked box like Rosa's, at dusk and that far away, from random frames kept apart from training.

Count how many were people. Of a few hundred boxes scored about 0.08, 3 in 10 were, so the corrected chance is 0.3. It takes a few hundred, because a dozen boxes can't pin a chance down.

That's **calibration**: making a score match how often the thing really happens. {{fig:corrected}} shows two groups of boxes, as scored and as they turned out.

{{figure: corrected}}

The same score means one thing at dusk far away, and another in daylight up close. So the correction is fitted for each, and then checked on a later month. Within one light and distance, the order of the boxes doesn't change. Only what the number means does.

Corrected, Rosa's box at 56 metres reads 0.3, above the planner's line. The car eases off from 56 metres.

In daylight, the same fix pulls scores down. Shadows on the road scored 0.3 at close range turn out to be people far less often, so the car stops slowing for them.

A score that far too low also says the model saw too few far, dark people in training. Step 4's labels, traced back to 60 metres, give the next one more.

Why not just lower the planner's line for everyone? Rosa would be caught, and daytime shadows would make the car brake for nobody all day.

Each light and distance needs its own checked boxes, so a rare one gets a rough correction. When the world shifts, the meaning drifts before the order does, so the check is redone with every model.

The fused model now reports Rosa in time. But it is one network. What if it is confidently wrong?

## Step 7: Never let a miss go unreported {#second-path}

On day 9, oncoming headlights glare into the camera as Rosa steps out. Replayed on the fused model, she appears only at 30 metres.

The camera was on and bright, so the model trusted it, and nothing warned the planner. Lidar alone still had her at 34.

> Think first: The model is sure the road is empty, and it is wrong. What notices?

| Option | Verdict |
|---|---|
| Pass the model's list straight to the planner | Breaks: on day 9 the planner hears nothing until 30 metres, and nothing tells it to doubt that |
| Trust the model's own doubt | Breaks: it wasn't in doubt; it was sure of an empty road |
| A second path, sensor health and a monitor | Our pick |

Run a second path beside the model, a simpler one. It is today's lidar and radar detector from step 1, on its own chip, sharing only the frame set. It works so differently that the two rarely fail on the same frame. That's **redundancy**: a second, separate path that can catch what the first one misses.

A monitor compares the two lists for the car's way ahead.

1. A person either path reports there is passed on.
2. A person only the second path sees makes the planner slow down.
3. Each sensor reports its own health. A glared or blocked sensor marks its view as blind, and the planner slows to a speed whose stopping distance the sensors still working can cover.
4. When the model misses its time, the second path's list goes out alone, with the same warning.

{{fig:two-lists}} replays day 9 frame by frame.

{{figure: two-lists}}

The camera reports glare as Rosa steps out, so the car eases off before any detector sees her. That warning counts as a report, so day 9 is no longer a miss. The lidar's report at 34 metres would still have been late on its own. The monitor passes her on, though the model still shows nothing, and the car, already slower, stops gently.

Training with more glare would help with glare. But the next thing the model never saw would find it just as sure.

The second path has costs. Radar echoes off metal make it call people who aren't there, so the car sometimes slows for nobody. It sees far less well than the model, so it is a check, not a spare that could drive alone. And the monitor must fit in the {{budget_headroom}} left.

The two paths still share the frame set, so some faults fool both: a sync fault, or a lidar knocked out of line. Sensor health and the alignment check in Go deeper watch for those.

The parts are in place. Before any of it steers, how do we judge a new model on the crossings we have?

## Step 8: Judge a model on crossings it never saw {#offline-test}

Split frames at random into training and test. Frame 20 of day 0 lands in training, and frame 21 is tested. They are near copies, a tenth of a second apart, so the test praises the model for remembering.

> Think first: The model looks nearly perfect on a test set. What could make that number lie?

That's **data leakage**: test rows that share what the model trained on, so the test flatters it. One crossing on both sides is the plainest case. The same car, road and evening on both sides leak too.

So test on cars and weeks the model never trained on. {{held_out_pct}} of the cars, Rosa's among them, are held out for good. Their newest month of checked encounters is the test, later than any training row. {{fig:split}} shows both ways of splitting.

{{figure: split}}

Each model is replayed on the logged frames, as the car read them. It's judged encounter by encounter: was each person reported by {{needed_range_m}}? {{fig:goal}} now shows the whole chain, from the aim to what we measure.

{{figure: goal}}

The gate judges the model alone, without the monitor, so the second path can't hide its misses. It compares the model with today's car, on the same crossings:

- no encounter reported more than one frame later than today's car reported it, in any light, weather or kind of road;
- no more people reported where there was nobody.

One frame of slack absorbs rounding to whole frames. A person looks at each later encounter that remains, and one that turns out to be a wrong label is fixed, not counted.

Is a month enough? It holds {{test_encounters}}, about {{test_per_condition}} for each of the conditions we count: light, weather and kind of road. Compared one to one, that catches a model that is often late where the old one wasn't. A rare slip can still hide, and a condition with a few dozen encounters can't pass on them: it is flagged, and waits for step 9.

The month also holds only encounters some path reported, so no day 2 is in it. And it is far from enough to show the target, which takes {{needed_encounters}} in a row with no miss, in each condition.

Day 0 and day 9 are both in the test month. The first fused model reports day 0 from 56 metres, in time.

It reports day 9 at 30 metres, more than a frame later than today's car, so it fails.

We search the training cars' older logs for crossings in glare, and train again with them. The retrained model reports day 9 from 48 metres, and on day 33 it passes the gate. But day 9 told us what to fix, so passing it proves little. Its real test is glare it has never met, which step 9 brings.

Held-out cars are never trained on, so their crossings never teach the model. And a replay shows what the model would have seen along the path the old car drove, not what happens once it drives differently.

The gate can say the new model is no worse than the old, crossing by crossing. It can't say the new one misses fewer than {{target_miss_pct}}.

## Step 9: Prove the miss rate before it steers {#shadow}

Give the new model the wheel on {{ramp_vehicles}} and count. They meet {{ramp_encounters_per_day}}, so filling every condition takes {{ramp_days_to_prove}}, about {{ramp_years}}. And the model drives people all that time.

> Think first: How many crossings must a model get right before we believe it misses fewer than {{target_miss_pct}}, and where do they come from?

First, how many. If a model misses none in n tries, the true rate is below about three in n, and that holds 95 times in 100. So the target needs {{needed_encounters}} in a row with no miss. And that's in each condition, since a model that's good at dusk proves nothing about snow.

Now where from. Run the new model on every car, switched on but not steering. That's **shadow mode**: a new model running on live input without acting on it. Each car runs it beside the live system, and logs what it reports.

A person the new model misses makes no window of its own, so counting only what it flags would hide its misses. So a window is kept when any path sees a person in range: the model in shadow mode, today's car or the second path. Hard brakes and takeovers are kept too. The offline model and the reviewers label each one, never the model under test.

Reviewers already check every encounter first, so the proof adds nothing to their day. Encounters are counted by condition, and a model passes a condition after {{needed_encounters}} with no miss.

Each pass holds {{confidence_pct}} of the time, so across {{slice_count}} there's about a {{lucky_pass_pct}} chance that one of them passes by luck. That's one reason the stages in step 10 keep watching after a pass.

The whole fleet meets {{encounters_per_day}}. That fills every condition in about {{validation_days}}, if each comes at the average pace. {{fig:proof}} sets the two ways side by side.

{{figure: proof}}

Conditions the fleet rarely meets take longer. Those are searched for in the logs, and staged on a closed track with a person-sized dummy, and Go deeper says what to claim meanwhile.

Day 40 shows the other gain. Rosa waits on the centre line again, as on day 2, and today's car says nothing.

The model in shadow mode marks her from 56 metres, so this time the window is kept. It's labelled and counted as one encounter at dusk, on a dry suburban road, reported in time. The blind spot from step 3 now has a path that can see into it.

Be clear what this proves. A person every path misses, as on day 2 before shadow mode, still leaves no window, so the count can't see her. The claim is the miss rate among encounters at least one path reported.

Only the random frames reach the rest, and people check about {{audit_critical_frames}} of them with a person in the way. That would show such misses if they were common. It can't show they are under {{target_miss_pct}}. Staged crossings on the closed track, where we know someone is there, cover that part, and the claim says which is which.

It costs weeks of waiting before any car gains. The copy in shadow mode needs spare time on the car's chip, which Go deeper works out. And Rosa's evening crossings look alike, so many of them count for less than as many different people would.

The rate holds while the model watches. What can only show once it steers?

## Step 10: Give it the wheel in stages {#rollout}

Shadow mode measured what the model sees. It can't show what the car does once the model drives. The car eases off earlier, other drivers react to that, and the chip runs a different load.

> Think first: The model passed shadow mode. What could still go wrong, and how would we know before the labels?

Hand the wheel over in stages: a small share of cars, then more, then all. Each stage holds while its guardrails hold. That's a **staged rollout**: handing a change to a growing share of cars, with a way back.

Each stage watches what needs no label:

- phantom brakes and blind-sensor warnings an hour,
- the slowest frames against the budget,
- and how often the model and the second path disagree.

{{figure: ladder}}

A jump in that last rate is the first sign that the world or a sensor has moved. It shows the same day, while missed encounters are counted only after their labels.

At the second stage, disagreement doubles on cars with one batch of lidar. Those cars switch back that day. The old model stays loaded, so going back is a switch, not an install. The batch is checked before those cars move on, and the rest go ahead.

Each stage takes days. A routine refresh, with the same sensors and outputs, follows the same road. A new sensor or a new output is a new design: new labels, the track and a fresh run in shadow mode.

## The final design {#final}

Here's the whole system. The car's path runs from the sensors to the planner. The learning path runs from the frames the cars keep to the next model.

{{figure: map}}

First, Rosa crosses an evening after the release.

{{figure: flow-car}}

Then her kind of crossing becomes the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the goal and the evidence, not on the network. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the list, the deadline, the miss that can't happen |
| 7 | Steps 1 and 2: today's car, and the distance that counts |
| 9 | Steps 3 and 4: which frames come home, and how they are labelled |
| 9 | Steps 5 and 6: sensors joined before deciding, and a score that means a chance |
| 5 | Step 7: the second path and the monitor |
| 10 | Steps 8 to 10: the test, the proof on the fleet, and the stages |

Turn "never miss" into a distance and a count early. Everything after leans on it.

Expect a push on a far person reviewers disagree about, a bag the second path calls a person, a model that runs late, or a condition the fleet barely meets. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with today's car, and let Rosa's crossings break each design in turn.

1. A car that already drives: follow one frame through, and see that every sensor had her.
2. "Never miss": a distance, processing plus holding plus braking, and a target counted in encounters.
3. A tiny upload: keep windows by rule, plus random frames with their keep rate.
4. Labels that copy today's misses: a large offline model traces her back, and people check every encounter.
5. Faint signs no detector trusts: every sensor on one grid, joined before deciding.
6. A score that doesn't mean a chance: correct it for each light and distance.
7. A model sure of an empty road: a second path, sensor health and a monitor.
8. A test that flatters: whole cars and later weeks held out, compared crossing by crossing.
9. A rate too rare to prove on a few cars: the whole fleet runs the model without steering.
10. What only steering shows: stages, watched with no label, and a switch back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Train on what the car read {#car-inputs}

A training row must hold what the car read at that moment. That means its readings, its alignment and the way its inputs were prepared that day, all saved with the window. Rebuild a row with today's preparation code, and the model learns inputs the car never had.

So each day, a sample of windows is prepared again in the lab and compared with what the car logged. A mismatch stops training until it's found.

Alignment drifts too. A bump can knock a lidar a fraction of a degree out of line, and at 50 metres its points land in the next cell. The car checks it while driving: lane lines and poles should land in the same place from every sensor. When they don't, that sensor's health drops, and the monitor treats it as partly blind until a garage fixes it.

### When the model runs late {#late-frame}

The budget is {{latency_budget}}, and the stages take {{perception_ms}} in all. Most frames finish with time to spare. A few don't, when the chip is hot or a frame holds a crowd.

A frame with no model list by its deadline doesn't wait. The monitor sends the second path's list and the last known tracks, with a warning, and the planner slows as it would for a blind sensor.

{{figure: fallback}}

If it happens again and again on one car, that car goes back to the old model, and the frames are kept for the lab.

Shadow mode needs room on the same chip. The model is busy {{model_ms}} of every frame, so the copy in shadow mode has {{accel_idle_ms}} between frames, enough for one pass. When the chip is busy, the copy skips the frame, and the skip is logged, so those frames don't count as misses or as passes.

### People who disagree far away {#far-labels}

A second reviewer checks the far and disputed encounters, about {{second_review_pct}} of their frames, or {{second_review_frames}}. That comes out of the random check's share.

We track how often the two agree, by distance. Near the car they nearly always agree. Far away, a person is a handful of points and a few pixels, and agreement falls.

That matters most just where the range ends. So a far, half-hidden person is labelled from her whole track: she becomes clear as she comes closer, and the offline model carries her back. Where even that can't be trusted, we claim nothing. We never say the car sees farther than its labels can show.

### A bag that looks like a person {#ghosts}

A plastic bag blows across the road at dusk. The second path calls it a person for several frames, and the model sees a bag. The monitor passes on what either path reports, so the car slows for nobody.

{{figure: ghost}}

That costs a phantom brake, and it's counted against the guardrail. If it happens every evening on one road, we look at what the second path confuses and tune that path. We never change the rule that either path's person is passed on. A missed person costs far more than a needless slow-down.

### Conditions the fleet barely meets {#rare-conditions}

Snow, or a city where we have few cars, may give a condition a few dozen encounters a month. Counting by condition is what shows this, because a fleet-wide total would hide it.

We search the logs for such scenes, and stage some on a closed track. Crossings by one person on one route count for less than many people's, because they look alike. Until the count is there, we limit where and how fast the car drives in that condition, rather than claim a rate we haven't shown.

### How often to retrain {#refresh}

A routine refresh trains on newly labelled weeks, with the same sensors and outputs. It still passes the test month, shadow mode and the stages, but each goes quickly. We refresh sooner when disagreement jumps or new kinds of scene appear in the windows.

A new output or a new sensor is a new design, and passes every gate in full. Throughout, the random frames, each counted as standing for one over its keep rate, keep the windows from narrowing what the model learns.
