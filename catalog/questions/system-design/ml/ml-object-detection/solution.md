## The question {#question}

Build a system that finds and labels objects in camera frames for a retail chain's shelf-monitoring app. For every frame, the app wants a list of boxes, each with a class and a confidence. We decide the goal and the classes, and how training images get labels. Then the model and how we judge it, and how it runs and is watched once the cameras are live.

{{figure: question}}

We'll follow one store. The Millbrook store is open from eight in the morning to ten at night. This month every store in the chain has a life-size cardboard cyclist by its doors, for a promotion.

We hold one moment still: 10:40 on a Tuesday, the promotion's second day. The aisle 6 camera sees a shopper with a trolley. Behind the trolley there's a gap on the cereal shelf, and a carton has been dropped on the floor.

The entrance camera, at the same moment, sees two people walking in, a car in the pick-up bay, a bicycle in the rack, and the cardboard cyclist. Every design in this story runs on these two frames.

Here's what makes the question hard. These cameras never move. The aisle 6 camera sends {{frames_per_camera_day}}, and nearly all of them show the same aisle.

So the hard part isn't the network. It's which few frames get labels, which stores we test on, and what a score means when a person has to walk to every alert.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the app do with the boxes? | It alerts staff to gaps on shelves and items on the floor, and counts people, cars and bicycles near the entrance. The shops want fewer missed gaps and fewer wasted trips. |
| Which classes? Do we follow objects between frames? | A fixed list of {{classes}}, such as people, cars, bicycles, trolleys, shelf gaps and floor items. More will come. No tracking: boxes for each frame, each with a confidence. |
| How many cameras, how often, how fast? | {{stores}}, each with about {{cameras_per_store}}, the biggest with {{max_cameras_per_store}}. Shelves change slowly, so {{frames_per_min}} is enough. Boxes must reach the result store, the database the app reads, within {{latency_budget}} of capture. |
| Where may the model run? | In a small device in each store, or in the cloud. You choose, and you cost it. |
| What labels do we have? | A vendor draws boxes on {{labeled_frames_per_month}} and returns them in {{label_turnaround_days}}. Staff can tap "wrong alert" in the app. |
| How many false alerts can a store bear? | {{alert_budget}}. The app turns boxes into alerts with its own rules. You only have to stay within this. |
| Can we try a model in real stores? | Yes, on a share of them. Staff confirm or dismiss each alert, and a team audits shelves at random. |

So we build a service that returns, for every sampled frame, each object's box, class and confidence, in time. It learns from hand-drawn labels on a fixed monthly budget. It must work in stores it has never seen, notice when a camera's view changes, and replace its own model safely.

What does doing well mean? The shops want fewer missed gaps and fewer wasted trips. Live, that's alerts staff confirm, and gaps the random shelf audits find that we missed, as {{fig:goal}} shows.

{{figure: goal}}

Two promises sit beside that. A confidence must mean a chance, the same in every class, because the app reads it that way. And results are reported for each class and each kind of store, never as one average.

We leave out tracking across frames, 3D, pose, and who a person is. The app's own alert rules aren't ours. Neither are the cameras, their mounting or the store network.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{cameras}} that never move.** Each one makes the same picture all day. Labelling and testing are about choosing a few frames well, not about having enough of them.

**{{max_cameras_per_store}} in the biggest store.** One small device must keep up there, and that settles the kind of detector.

**{{labeled_frames_per_month}} labelled by hand.** That's the whole label budget. Which frames it buys is the design of the data.

**{{alert_budget}} in a store.** That decides where each alerting class starts to alert, store by store.

{{all-numbers}}

## Step 1: Write the right answer for one moment {#answer-key}

The app wants a list of boxes for every frame. Before any design, we need to know what the right list is for the two Millbrook frames at 10:40. Without it, nothing can be scored.

> Think first: What should the right list of boxes for the entrance frame hold, and who writes it?

The app already has something free: staff tap "wrong alert" when an alert was wrong. {{fig:two-records}} shows what taps hold for the aisle 6 frame.

{{figure: two-records@taps}}

Nothing. No alert fired on the gap behind the trolley, so nobody could tap. A tap exists only where an alert fired, and it says what was wrong, never what is there.

| Option | Verdict |
|---|---|
| Use the staff's "wrong alert" taps | Breaks: the gap raised no alert, so nothing ever says it was missed |
| Show annotators the model's boxes, and let them correct them | Works at a cost: faster, but people nod through what is already drawn, so the cyclist stays a person |
| Draw every box from a blank frame, to a written guide | Our pick |

So people draw it. A labelling vendor's annotators draw a box round every object of every class, starting from a blank frame.

They follow a written guide for each class. A printed person is not a person. A gap is at least one product wide. A trolley includes its handle.

These boxes are the **ground truth**: the right boxes for a frame, drawn by people, that every design is scored against. They are also the rows a model learns from. Staff taps stay as a signal to watch, never as the label.

{{figure: two-records}}

The key for aisle 6 has four boxes: the shopper, the trolley, the gap, and the carton as a floor item. The key for the entrance has four too: two people, the car, and the bicycle in the rack.

The cardboard cyclist gets no box. The guide says a picture of a person is not a person.

Drawn boxes are slow and few. The vendor draws {{labeled_frames_per_month}}, and returns them after {{label_turnaround_days}}. Two people also draw the same edge a little differently, which Go deeper measures.

We have the right answer. But a model's carton box will never sit exactly on the drawn one. When does it count as found?

## Step 2: Decide when a box counts as found {#match}

A guess for the carton sits a little left of the drawn box. A guess for the gap covers only the gap's right half, and runs on past it. Is either one found?

> Think first: The guess for the gap covers its right half and runs on past it. Did the model find the gap?

"Any overlap counts" is too kind: one box over half the shelf would find every gap on it. "Only an exact match counts" is too harsh: no two people draw the same edge, so even a perfect model would fail.

So we measure how much two boxes overlap. Take the area they share, and divide it by the area either one covers. That's **intersection over union**: the area two boxes share, divided by the area either one covers. It's 1 for the same box, and 0 for boxes that don't touch.

{{figure: overlap@close}}

The carton guess shares most of its area with the drawn box, far more than half.

A guess counts as found when two things hold. Its class matches, and its overlap with a drawn box is at least {{match_overlap_pct}}. Each drawn box can be found once. A second guess on the same box is a false box.

{{figure: overlap}}

The gap guess covers the right half of the gap. Then it runs on over the stocked shelf, for a quarter of the gap's width. The area they share is well under half of what the two cover together. So the gap isn't found.

That one guess is two mistakes at once. The gap counts as a miss, and the guess counts as a false box. A box in the wrong place usually costs twice.

Then we count, for each class, two shares. Of the boxes a design returned, how many were right? Of the objects in the key, how many were found?

One overlap rule has a cost. It's easy on large objects and harsh on small ones. A carton far from the camera is a few pixels wide, so a guess a few pixels off fails.

Any design can now be scored on the two frames. What's the cheapest one that could run tomorrow?

## Step 3: Compare each frame with a picture of the full shelf {#stocked-shelf}

We can score a design. But something has to run in every store tomorrow, and no model is trained yet.

> Think first: No model is trained yet. What can watch aisle 6 tomorrow, and what can't it do?

Shelves are full just after the morning restock. So each camera keeps a picture from then. A small device in the store compares each later frame with it, and flags any patch that differs by more than a limit, set by hand for each camera. It writes what it finds to a result store, a database the app reads.

{{figure: difference@reference}}

It needs no labels and no training. And it finds things that change a shelf, which is most of what the shops care about.

{{figure: difference}}

Run it on aisle 6 at 10:40. Four patches changed. Two are right: the gap and the carton. The other two are the shopper and the trolley, flagged with no name, so the app can't tell a shopper from a spill.

At the entrance there is no still picture to compare with. People and cars come and go, so it can count nothing.

A detector trained on everyday photos is the other quick start. It names people and cars, but its list has no gaps or floor items, and it never saw our camera angles.

The picture difference stays to the end of this design, as the fallback whenever a store's model is down. But it names nothing, and a shadow, a light switched on or a shopper standing still is a change too.

We need something that names what it sees, on {{cameras}}.

## Step 4: Run a small detector in every store {#store-device}

A detector on every filmed frame would need {{full_rate_devices}} in an average store. And every one of those frames shows the same aisle.

> Think first: Where does the model run, and which kind fits there?

We don't need every frame. Shelves change slowly, and the product allows {{frames_per_min}} from each camera, one every fifteen seconds. The device spreads them, so a store's frames arrive evenly.

Now, where does the model run, and which one?

| Option | Verdict |
|---|---|
| A two-stage detector, which first proposes regions and then names each one, in the store | Works at a cost: better on small things. An average store's device is busy {{two_stage_avg_load_pct}}, but the biggest store's would need {{two_stage_load_pct}}. So big stores need a second, bigger device, to stock and update |
| A single-stage detector in the cloud | Works at a cost: roughly the same money per camera, {{cloud_cost_per_camera}} against {{edge_cost_per_camera}}, if the cloud batches fully and we count only the device's price. {{upload_mbps}} from a store is a small link. But every answer waits on the network, shoppers' frames leave the store, and a store whose link drops goes blind |
| A single-stage detector in the store | Our pick |

{{figure: busy}}

So each store gets a small device that runs a **single-stage detector**: a model that finds every box and its class in one pass over the frame. It gives each box a score from 0 to 1, and the higher it is, the surer the model is.

In the biggest store the device is busy {{store_load_pct}} of the time. So a slow frame never makes the next one late, and the boxes reach the result store well within {{latency_budget}}. One device fits every store, which is why we take it over the two-stage detector's better small things.

It starts from a network trained on everyday photos. A trainer fine-tunes it, training it a little further, on a first batch of our frames, drawn at random and labelled by the vendor. Training shrinks each frame to the device's input size exactly as the device does, so the model learns from what it will see. For the device, the model is quantised, its weights stored as small whole numbers, and it is scored again after, since that can cost a little accuracy.

The price is a smaller model than the cloud could run, and a fleet of devices to update one by one. A carton far from the camera is small at the device's input size too. Go deeper comes back to that.

Here's the detector's first answer for aisle 6. It has three boxes on the one trolley.

## Step 5: Keep one box for each object {#one-box}

The detector gives the one trolley three boxes, at 0.91, 0.84 and 0.62. Against the key, one is found and two are false boxes. And the app would count three trolleys.

{{figure: trolley-boxes@raw}}

> Think first: Three boxes cover the one trolley. Which survive, and does the shopper's box?

Keeping every box above a score doesn't help: all three are above any sensible line.

Here's the fix. Within one class, take the highest-scored box. Drop every box of that class that overlaps it by more than a limit, here 0.5.

Then repeat with the best box left. That's **non-maximum suppression**: keeping the best box of a class and dropping the boxes of that class that overlap it.

{{figure: trolley-boxes}}

The trolley's boxes, in order: 0.91 is kept first.

The 0.84 box overlaps it by 0.8, and the 0.62 box by 0.65, so both go.

The shopper's box overlaps the trolley's too. But it's another class, so it stays. Classes never remove each other, or a person pushing a trolley would vanish.

Aisle 6 now has one box for each thing in the key. This runs on the device after the detector, in a few milliseconds.

It has a cost. Two trolleys pushed together, or a row of identical cereal boxes, overlap as much as copies do, so a real object is dropped. Go deeper sets the limit for each class.

The first model learned from frames drawn at random. Next month's {{labeled_frames_per_month}} could buy far better ones.

## Step 6: Choose which frames get labels {#picking}

The fleet takes {{frames_per_label}} for each frame we can label. The aisle 6 camera alone takes {{frames_per_camera_day}}, nearly all the same picture. Drawn at random, the budget buys ordinary aisles the model already gets right.

> Think first: The budget buys one frame in hundreds of thousands. Which ones, and how will we ever find the cyclist?

Random frames are honest, but the rare classes starve. If every frame were drawn at random, bicycles would get {{rare_boxes}} a month, against {{boxes_per_class}} for an average class.

So let the model say what it finds hard. That's **active learning**: letting the model choose the frames worth labelling, by what it finds hard. The device uploads frames where some box scores between 0.3 and 0.7, the middle band where the model is least sure. A picker fills most of the budget from those.

The picker keeps a quota for each class, so a rare class gets its share. It caps each camera too, so one busy camera can't fill the budget with near copies. Training also gives a rare class's boxes more weight, so a few bicycles still count.

{{figure: who-gets-picked@unsure}}

The aisle 6 frame is uploaded: the gap's 0.41 is unsure. The entrance frame never is. The cyclist is a person at 0.88, which looks sure, so a doubt picker never sends it. A mistake the model is sure of is the one it never finds alone.

| Option | Verdict |
|---|---|
| Label frames drawn at random | Works at a cost: honest, but bicycles get {{rare_boxes}} a month |
| Label only the frames the model is unsure about | Breaks: it never sees a mistake the model is sure of, and its frames show only what the old model found hard |
| Unsure frames, plus a random share whose chances are saved | Our pick |

So a share of {{random_label_share_pct}}, {{random_labeled}}, is drawn at random on the devices. The stores kept for testing, in the next step, get {{holdout_random}} of them, far more than their share of cameras. That leaves {{train_random}} for training. So chances differ, and each frame's chance of being drawn is saved with it.

A frame drawn rarely stands for many frames like it. So a rate across the fleet counts each frame by one over its chance: a frame drawn at one in a hundred counts as a hundred.

{{figure: who-gets-picked}}

The random draw takes {{entrance_random_frames}} from entrance cameras this month, since one camera in twenty faces a door. Every one shows the cardboard cyclist. Drawn from blank, they carry no box on the cyclist, so the next model learns it is not a person.

The unsure frames lean towards what the old model found hard. So any rate counted on them is wrong, and only the random share is free of our own choosing. Every random frame also buys one hard frame fewer.

A new model is trained on these frames. Is it better? And would it be better in a store it never saw?

## Step 7: Test on stores the model never saw {#unseen-stores}

Split labelled frames at random, and one aisle 6 frame can land in training while another, five weeks later, is tested. Same shelf, same angle, same light: near copies. So the test praises the model for remembering aisle 6.

{{figure: split@frames}}

> Think first: Which frames go in the test, and how sure can a result for bicycles be?

Testing on the picker's frames is wrong too. They hold only what the old model found hard, so they can't say how either model does on ordinary frames.

So hold out whole stores, {{holdout_stores}}, and keep every frame of them out of training. The test is their random frames of the last {{test_months}}, {{test_frames}} in all. They are drawn from blank, never chosen by the picker. Millbrook is all in training or all in the test, never both.

{{figure: split}}

How do we score a class? A cut is a score: we keep the boxes above it. A high cut keeps few boxes, mostly right, and a low one finds more objects with more false boxes. We haven't chosen cuts yet, so we score every one.

That's **average precision**: a class's share of right boxes, averaged over every possible cut. It's reported for each class and each kind of store, with an interval: the range the true score likely sits in.

A new model must beat the serving one overall, and fall on no class by more than its interval. How wide is that?

Bicycles are the rarest class, with {{rare_test_boxes}} in the test. Counted as if each box were its own draw, their score is sure to about {{rare_interval_pts}}, nineteen times in twenty. The gap between two models' scores is sure to about {{rare_gap_pts}}.

That interval is a floor. The bicycles sit in only {{test_entrance_frames}}, and bicycles in one rack share a camera, a light and an angle. So we redraw whole stores, not boxes, to get the interval, and it comes out wider. The test can see a large fall in bicycles, but not a small one.

So a rare class gets a second gate, on live frames. Before release the new model runs beside the serving one, as Step 10 shows, and its bicycle count at each entrance camera must stay close to the serving one's. With {{classes}}, now and then one falls past its interval by chance alone. And a real fall smaller than the interval passes unseen, which this gate catches.

A slice, a part of the test such as small stores at night, holds fewer bicycles still, so slices only show large falls. A finer answer draws entrance frames at a higher rate, counted back by their chance, and pays for them in labels. And since the same test is read at every refresh, it is read only at the gate, never to tune a model.

Held-out stores teach nothing until they're rotated into training. And a store that opens next year may look stranger than any of them.

Average precision ranks boxes within a class. It says nothing about what the carton's 0.58 means, and the app reads it as a chance.

## Step 8: Make a score mean the same in every class {#honest-scores}

The app reads the carton's 0.58 as nearly six in ten. But on random frames, floor items scored like it were right about three times in ten. And gaps scored like the gap's 0.41 were right about three times in four.

{{figure: said-and-right@floor}}

> Think first: The carton scores 0.58. How often is a box like it really a floor item?

The score orders boxes within a class well. But each class is off by its own amount. This model is too sure of floor items and too shy of gaps, so the same number means different things.

So for each class, map the score to the share of such boxes that were right. That's **calibration**: making a score match how often such boxes are really right. The order of boxes within a class doesn't change, only what the number means.

{{figure: said-and-right}}

The carton's 0.58 becomes 0.3, and the gap's 0.41 becomes 0.75.

The trolley's 0.91 stays about where it was.

Which frames fit the map? Not the picker's. They are the hard ones, and would make every score look worse than it is.

And not frames the model trained on. It has seen those, so it's surer on them than on new frames. So we fit the map on the held-out stores' random frames, the test's own. No model ever trains on them. The map keeps the order within a class, so the test's average precision is untouched.

The device logged the exact frames, so each new model is run on them again at every refresh, and the map is its own. The device applies it after dropping copies, before anything else reads the score. The picker's unsure band moves onto these chances too: the carton is still unsure, the gap no longer is.

The cost is in the counts. An average class gets {{test_class_boxes}} in the test, and bicycles only {{rare_test_boxes}}. So a rare class's map is coarse, a few bands wide, and only as sure as that count. The map is also fit on stores the model never saw, so in the stores it knows it may be a little shy. Staff confirmations, chance by chance, show how far.

The carton's chance is 0.3, and the gap's 0.75. Which of them should send someone down aisle 6?

## Step 9: Set where each class starts to alert {#class-cuts}

One line at 0.5 keeps the gap at 0.75 and drops the carton at 0.3. Someone may trip on that carton.

{{figure: lines@one}}

> Think first: The carton's chance is 0.3 and the gap's 0.75. Where should each class start to alert?

One line for every class holds a class that is cheap to check to the line of one that isn't. And the line with the best balance of finds and false boxes ignores what a trip costs, and how many trips a store can bear.

So each class gets its own **confidence threshold**: the chance above which a box is kept and may become an alert. It comes from what the class's mistakes cost and from the store's false-alert budget.

A carton on the floor is worth a trip at one chance in four, since someone could fall. A gap is worth one at 0.6. The product owner sets these prices, and checks them every few months.

{{figure: lines}}

At the floor-item line of 0.25, the carton alerts. At the gap line of 0.6, the gap alerts. In this frame both trips are right. But a floor item at 0.3 is false seven times in ten, so most floor-item trips are wasted, and the budget must bear them.

Only the alerting classes spend the budget. The counting classes, people, cars and bicycles, get lines where their counts come out closest to the key.

Now the budget. A store can bear {{alert_budget}}. A box becomes an alert only when its class alerts, it's above its line, and the app's rule fires. The app raises one alert for an object, however many frames show it, so a false carton seen all morning is one false alert.

That's why the budget can be met. If every false box in every frame were its own alert, it would allow only {{false_boxes_per_k}} in a thousand frames, far stricter than any detector.

So the lines are checked in the stores, not on the test. At that rate, all {{test_frames}} of the test would hold about one false box, too few to measure.

Each new line runs first in shadow on the devices. We count what would have become an alert after the app's own rule, store by store and camera by camera. Nobody judges a shadow alert, so its chance of being false is one less its calibrated chance. Those add up to the false alerts we expect, against the budget.

Once a line is live, staff dismissals and the random shelf audits confirm it. If a store goes over budget, the floor-item line rises first, and some real cartons on the floor go unreported.

A new model, trained with the cyclist frames, passes the test on held-out stores. Will staff make fewer wasted trips with it?

## Step 10: Try a new model on real stores {#store-test}

The model trained with the cyclist frames wins on the held-out stores. That test can't show how it runs on a device, or what staff do with its alerts.

> Think first: The new model wins offline. What must still happen before every store has it?

Shipping it to every store at once is a bet. A fault on one kind of device reaches the whole chain before anyone sees it.

So first, each device runs both models on every frame, and only the serving one's boxes reach the app. That's **shadow mode**: a new model running on live frames whose answers are only logged.

{{figure: ramp@shadow}}

Two models at once keep the biggest store's device busy {{shadow_load_pct}} of the time, so shadow fits. We compare the two camera by camera. We watch three guardrails: the false alerts we expect in each store, device time, and restarts.

In shadow at Millbrook, the new model's entrance count is one lower in every frame: the cyclist is gone. Aisle 6 is unchanged.

{{figure: ramp@test}}

Then the new model moves to a growing share of stores while the guardrails hold. That's the gate for the routine refresh, every {{retrain_days}}. Shadow takes a few days and the ramp a few more, so both fit before the next refresh.

Each device downloads the new model and keeps the last one. A device that is offline keeps its old model until it's back. A store counts as moved only once its device reports the new version.

A change of design is a bigger bet: a new class, a new input size or a new detector. It also gets an A/B test split by store: some stores get the new design, the rest keep the old, and we compare them. {{experiment_stores}} get it for {{experiment_days}}, two full weeks of restocking. Its main measure is the share of alerts staff confirm, and missed gaps come from the random shelf audits.

Why split by store, not by frame? One store's staff would see alerts from both models, and its frames aren't independent of each other. And why not an A/B test for every refresh? A refresh comes every {{retrain_days}}, and the test takes as long, so the next model would be ready before the last one passed.

{{figure: ramp}}

The last model stays on each device, to switch back to at once. A device that keeps crashing falls back to the full-shelf picture.

Every refresh waits for its days in shadow. A new design waits two weeks more, and its sample is stores, not frames, so a small gain needs many stores to show.

The model is live. Weeks later a store changes, and nothing breaks loudly.

## Step 11: Notice a camera's view has changed {#watch-cameras}

Six weeks later, aisle 6 gets brighter, colder lights. Gap scores fall below the line, and gaps go unreported. Its new frames may not teach a model for up to {{cold_start_days}}.

> Think first: The lights changed in one aisle. What tells us the next day, weeks before a label?

The offline score can't. The held-out stores don't include Millbrook, and labels are weeks behind. Labels can't watch a camera either: a camera gets a random labelled frame about once in {{months_per_camera_label}}.

Retraining every night doesn't help. Last night's frames have no labels, so the new model knows nothing about the new lights.

So watch what needs no label, for each camera against its own past weeks: boxes per frame for each class, how the scores are spread, and boxes that never move.

When live frames move away from the ones the model learned from, that's **domain shift**, and these counts show it at once.

{{figure: camera-week@usual}}

The device sends these counts to a monitor. A camera far from its usual raises an alarm.

{{figure: camera-week}}

The morning after the new lights, aisle 6's gaps per frame are far below its usual, while the rest of Millbrook looks normal. The alarm goes off. Aisle 6 shows about a gap a frame on a usual day, so one day is enough to see the drop. A camera that rarely sees a class leans on how its scores are spread instead.

An alarm says something changed, not that the model is wrong. A new shelf layout looks the same, so a person looks first.

Then the camera's frames go to the picker at a higher rate, and its full-shelf picture is taken again. Until new labels arrive, the app shows its alerts as less sure. A new store starts the same way.

The same check would have flagged the cardboard cyclist on its first day. It was a person who stood in one spot all day.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, the aisle 6 frame at 10:40.

{{figure: flow-frame}}

Then the entrance frame, on its way to the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the data around the model: what a right box is, which frames get labels, and which stores you test on. Name a detector, but don't argue its layers. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what the app does with boxes, the classes, the budgets |
| 8 | Steps 1 to 3: the key, when a box is found, a fallback with no model |
| 9 | Steps 4 and 5: frames to sample, where the model runs, one box an object |
| 11 | Steps 6 to 8: which frames get labels, the test stores, what a score means |
| 11 | Steps 9 to 11: lines and the alert budget, a safe release, a camera that changes |

Say early that a fixed camera repeats itself, even if you only use it later. Expect a push on a device that fails, on one mistake repeated all day, on annotators who disagree, or on small things. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We wrote the answer for one moment first, and let the two Millbrook frames test each design.

1. Nothing to score against: people draw every box from blank.
2. A guess a little off: class and overlap decide when a box is found.
3. No model yet: compare each frame with the full shelf.
4. Every frame is too many: sample, and run a single-stage detector in the store.
5. Three boxes on one trolley: keep the best box of each class.
6. A budget that buys ordinary aisles: unsure frames, plus a random share with chances saved.
7. Near copies on both sides of a split: hold out whole stores.
8. A score that means different things: map it to a chance, on frames the model never trained on.
9. One line for every class: a line for each, from what a trip costs and the budget.
10. A test that can't see the stores: shadow on every device, then a growing share.
11. A camera that changes quietly: watch each camera against its own past weeks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a store's device fails {#device-down}

A device stops at 10:41. The app must never show its last boxes as new.

{{figure: blind-store}}

So every box carries its frame time, and the app shows its age. Staff see that aisle 6 hasn't been checked for some minutes, and the alerts stop rather than repeat.

While the store's link holds, its cameras send frames to a cloud copy that runs the same model and maps. A spare device is sent. A model that keeps crashing on a device falls back to the full-shelf picture.

What survives a restart: the model and its last good version, the class tables, the full-shelf pictures, and frames not yet uploaded, all on the device's disk. Boxes in flight are lost, and the next frame comes fifteen seconds later.

### One mistake, every fifteen seconds {#same-mistake}

A fixed camera repeats one false box all day. The cardboard cyclist was one person too many in every entrance frame, in every store at once.

{{figure: still-box}}

So the budget is watched for each camera too, not only each store. A box that never moves is its own signal, since few real objects stand still all day. And the picker's cap for each camera keeps one camera's copies from filling the budget.

A model that has learned the cyclist is weeks away. Until then, the device leaves out of the counts a person box at an entrance camera that hasn't moved for hours. Real shoppers don't stand that still, so the counts are right from the first day.

### When annotators disagree {#annotators}

The vendor draws a sample of frames twice, by two people. How far their edges differ says how strict the overlap rule can be.

{{figure: two-annotators}}

On a carton 36 px wide, two people's edges can sit 9 px apart. Their boxes then overlap by little more than half. A rule much stricter than that would fail the people who drew the key.

Each disagreement goes into the guide. Faces are blurred in the vendor's copy. The training copy is kept under access rules, with an end date.

### Small and crowded things {#small-items}

A carton far from the camera shrinks when the frame is shrunk to the device's input size.

{{figure: shelf-crop}}

Where the device has room, it also runs the shelf strip cropped at a larger size. The carton is then twice as many pixels wide. It costs a second pass on those cameras, so it's a change of design, with its own A/B test.

Crowded identical products overlap like copies. So each class gets its own merge limit, set on the random frames: looser for products on a shelf, tighter for trolleys.

### The same frame in training and on the device {#same-pixels}

A frame can look different in training and on the device: another resize, another colour order, another compression. Nothing fails, but the model learns from pictures it never sees live.

So the device logs the exact encoded frame it read, and its raw boxes, under a frame id. Training reads that file. Each day a cloud copy scores a sample of logged frames, and its boxes are compared with the device's.

### Adding a class {#new-class}

The shops ask for spills. The first batch comes from the picker with a quota for the class, plus the random share.

The class gets its own map, its own line and its own test slice. The old classes must not fall. It's a change of design, so it gets a full A/B test, not a routine refresh.
