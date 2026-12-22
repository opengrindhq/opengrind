## The question {#question}

Make a text-to-video service. A studio writes a short script, and gets back a short clip. Businesses build campaigns on it, so an outage, or a sudden change in how clips look, breaks their work. And a clip that shows a real person saying what they never said, or that carries someone's copyrighted work, must never go out.

{{figure: question}}

We'll follow one customer. Dilys runs Paper Heron, a two-person studio. A tea company, Saltwick Tea, wants a campaign of three clips about a lighthouse keeper.

The keeper is invented: a gray braid, a yellow coat with three black buttons, a brass lantern. Clip one is due in March, and clip two in May. In April our model changes, from version 4 to version 5.

{{figure: three-shots}}

Keep an eye on three things: the buttons, the cup, and the boatman. Each will go wrong.

What's hard here is staying the same. One good picture is easy. A clip is hundreds of them that must agree, in the next frame, in the next shot, and in next month's clip.

And the clip must not be the same as something else: a real face, or a character somebody owns. A few bad frames are enough to do harm.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How long is a clip, and what is in it? | About {{clip_s}}, in {{shots}}, at {{fps}}. Full HD is enough. A spoken line comes from a voice we license. |
| How many, and how fast? | About {{clips_day}} a day, at {{peak_factor}} the average rate in the busy hour. Small versions to choose from in about a minute. Then 95 clips in 100 finished within {{clip_target_min}} of saying yes. |
| Who uses it? | Studios and independent makers, on our page or through our API, a way for their own programs to call us. Campaigns run for up to six months. |
| What may a clip never show? | A real person saying or doing what they never did, or a character or work that somebody owns. If we aren't sure, it doesn't go out. |
| And a real person who has agreed? | Allowed later, with proof, and only for the words they agreed to. Design for invented people first. |
| What may one clip cost us? | At most {{budget_dollars}} of computing, tries included. A GPU, a chip that does this arithmetic fast, costs {{gpu_hour_price}} an hour. |
| Do we train the model? | Another team does. A new version comes about every two months. You decide how it reaches customers. |
| What if a data center fails? | Clips must still arrive on time. Our customers have deadlines of their own. |

So we build a service that turns a script into a clip whose people, places and things stay the same throughout. It checks the script and every frame, and releases nothing without a yes. A campaign keeps its look when the model changes. And we find out whether a new version is better before most customers meet it.

A clip that waits for a person's decision is outside the promised time, and its maker sees that it waits.

We leave out training the video model, tools to edit a clip by hand, copying a real person's voice, long films and live video.

## The numbers that matter {#numbers}

Four numbers shape this design.

**The whole script drawn in one go takes {{one_pass_min}}.** That's far past the promise. So we cut it into shots.

**A clip costs {{all_full_dollars}} if every try is drawn at full size.** A shot needs several tries before it's right, and that's twice the budget. So the tries must be small.

**A forbidden clip could still get out every {{leak_days}}.** That's after a test in which our checks stopped every clip we know is forbidden. So no clip leaves on a doubt, the test keeps growing, and every clip can be called back.

**A small drop in quality takes {{one_pct_days}} to show, if one new project in a hundred tries the new model.** That's too long, so the trial grows.

{{all-numbers}}

## Step 1: Draw a shot's frames together {#frames}

Dilys sends shot 1. The keeper climbs the stairs in a storm. The simplest thing is to ask an image model for every frame.

Each picture is lovely. Played together, the coat flickers: three buttons, then two, then three. The braid jumps from side to side.

{{figure: buttons@alone}}

> Think first: An image model draws each frame well, and the coat flickers when they play. What do we change?

First, how does such a model draw? A diffusion model starts from random noise, like an untuned screen. At each step it removes a little noise, steered by the words, until a picture is left.

| Option | Verdict |
|---|---|
| Draw each frame alone | Breaks: no frame knows what the others drew |
| Draw each frame from the one before | Works at a cost: neighbors match, but each small error is copied and added to. By the end of the shot the coat has drifted to orange |
| Draw all the frames together | Our pick: every frame sees every other from the first step |

So we use a **video diffusion model**: a model that turns one block of noise into all of a shot's frames together, step by step.

At each step, each patch, a small square of one frame, looks at every other patch, in its own frame and in all the others. That looking is called attention. The patch that holds a button in one frame sees that button in the next, and they settle on the same coat.

{{figure: buttons}}

Shot 1 is {{shot_frames}}. Drawn as one block, the three buttons are in every one of them, and they move up the stairs with her.

Our first design has two parts: a video service that takes the script, and the video model, which runs on GPUs. A shot of {{shot_s}} holds a GPU for {{shot_full_min}}, and nothing can be watched until all of it is done. For this story, one GPU stands for whatever holds the block; a large model may need several.

That is one shot, and the script has {{shots}}. Can we draw them all as one block?

## Step 2: Cut the script into shots {#shots}

As one block, the whole script takes {{one_pass_min}}. We promised {{clip_target_min}}.

Three times the frames means three times the patches, and nine times the pairs to compare. Some of the work grows only with the patches, so the time grows a little less than nine times. And the model learned from stretches of about ten seconds. A longer block starts to loop.

> Think first: The whole script as one block takes {{one_pass_min}}. How do we get under {{clip_target_min}}?

Cut where a film cuts. Viewers expect the picture to change there, so a cut hides the join.

A planner, a model that reads and writes text, plans the cuts. It turns the script into a **shot list**: for each shot its length, its camera, its place, who and what is in it, and what happens. Dilys reads it, changes what she likes, and says yes.

Her script becomes three shots of {{shot_s}}: the stairs, the table, the door. Each is drawn on its own GPU, at the same time. Then an assembler, a small program, joins them in order.

{{figure: cut-up}}

Side by side they're all ready after {{shot_full_min}}. Together they use {{three_shots_min}} of GPU time.

Splitting the one block over three GPUs could be ready in time. But swapping patches at every step takes even more GPU time, and the block still loops. Cutting every few seconds, wherever that falls, makes her foot jump on the stairs.

The planner can misread the script, which is why Dilys approves the list before any shot is drawn. And one movement longer than a shot now needs extra care; Go deeper shows how.

The shots also know nothing of each other. In shot 3, the keeper has black hair and two buttons.

## Step 3: Give every shot the same keeper {#cast}

The shot list says "the keeper, gray braid, yellow coat, three buttons" for all three shots. Shot 1 gets an old woman in a raincoat. Shot 3 gets a younger one with black hair. Each is about what the words say, and they aren't the same woman.

{{figure: two-keepers@words}}

> Think first: The same words gave two different women in yellow coats. How do we get one keeper?

| Option | Verdict |
|---|---|
| Describe her in more detail | Works at a cost: it's free and it fixes the hair more often, but the face and the cut of the coat still change |
| Start each shot from the last frame of the one before | Breaks: shot 3 starts at the door, not at the table. In the last frame of shot 2 she has her back to us, so her face is guessed |
| Train the model on her | Works at a cost: the closest likeness, but it needs many pictures of an invented woman, and GPU time for each character |
| Give every shot the same pictures of her | Our pick: ready in seconds, and every shot copies the same braid and buttons |

So draw her once, before any shot. An image model makes a sheet for each person, place and thing that returns. The keeper's shows her from the front, from the side and close up. Dilys picks the one she likes.

The video model then gets that sheet beside the words, for every shot. It's a **reference image**: a picture given to the model to steer what it draws. The patches look at it as if it were one more frame. So the coat is copied, not guessed.

{{figure: two-keepers}}

The sheets are saved with the project, the campaign's folder in our project store. Clips two and three will need them.

The same seed, the number that picks the noise, doesn't help. With other words and another camera, the same noise turns into another woman.

A sheet with a fault puts that fault in every shot. And what the sheet doesn't show, such as the back of the coat, is still guessed.

The keeper is now the same in every shot. But in shot 2 she reaches across the table, and the cup she set down is gone.

## Step 4: Check a shot along its time {#along}

In shot 2, the cup is on the table up to frame 80. Her sleeve passes over it. From frame 105 on, the table is empty.

Yet stop at any frame, and it looks right. A table may well have no cup.

{{figure: lost-cup@frames}}

> Think first: Every frame of shot 2 looks right, and the clip is wrong. What do we have to look at?

What happens between frames. Comparing each frame with the sheets won't show it: the keeper matches in all of them. Nor will comparing neighbors. The cup is hidden for 24 frames, so no two of them ever disagree.

But the shot list says what should be in the shot. So follow each of those things from the first frame to the last. This is **object tracking**: following one thing from frame to frame.

A thing may leave by the edge of the picture, or go behind something. If it doesn't come out again, or comes out changed, the shot fails.

{{figure: lost-cup}}

The cup's track stops where her sleeve crosses. The sleeve has passed at 105, and nothing is there. So the shot fails with a reason: "cup lost at 105".

Two more checks run beside it. The keeper's face and coat are compared with her sheet along the way. And a model that can watch a short clip answers questions from the shot list, such as "Does she pour after she sets the cup down?"

Only the shot that fails is drawn again, from new noise. Shots 1 and 3 stay. This time the cup is there in the last frame.

These checks are models too, and wrong both ways. They lose a cup in steam, and miss a hand with six fingers that moves fast. So two people each mark a thousand shots right or wrong. The limits are set on half of them, and the mistakes are counted on the other half.

Dilys still has the last word, but she shouldn't have to watch every bad try. And there are many. A shot needs about {{tries}} before the checks and Dilys are both happy. Each try holds a GPU for {{shot_full_min}}.

## Step 5: Try small, then draw the chosen take large {#takes}

With that many tries for each shot, all at full size, one clip costs {{all_full_dollars}} of GPU time. We may spend {{budget_dollars}}.

{{figure: what-tries-cost@full}}

> Think first: Each shot needs about {{tries}}. How do we stay under {{budget_dollars}} a clip?

Allowing fewer tries doesn't do it. Even two at full size cost {{two_full_dollars}}, and with two, Dilys often gets a clip she doesn't want.

So make the tries small. A take is a shot at half the width and half the height, made by a quick version of the model in {{take_steps}} instead of {{shot_steps}}. It's soft, but the movement, the timing and the cup are all there to judge.

How much cheaper is it? A quarter of the patches means a sixteenth of the pairs, and there are fewer steps. A take needs {{take_s}} of a GPU, against {{shot_full_min}} at full size.

The checks along time run on takes, and Dilys picks among those that pass. But how do we get her chosen take in full size?

| Option | Verdict |
|---|---|
| Show her still pictures instead of takes | Works at a cost: cheaper still, and it settles the look, but a still can't show that the cup gets lost |
| Draw the chosen seed again, large | Breaks: more pixels need more noise, so it's different noise, and she moves another way |
| Start the large drawing from the take | Our pick: only a chosen take costs a full drawing |

The take is enlarged, and part of the noise is added back. Then the full model removes it again, at full size, with the same sheets. This is **video-to-video**: starting a new video from an existing one and not from pure noise. The movement stays, and the detail is drawn new.

{{figure: what-tries-cost}}

Takes, full-size shots, checks, sheets and sound together come to {{clip_dollars}} a clip. To be safe, that counts every step of a full drawing, though starting from a take needs fewer. It also counts one shot in ten drawn twice.

Why twice? The new detail can be wrong detail. So a full-size shot goes through the same checks again, although its take passed.

Dilys pays too: she has to trust a soft picture that moves a little less naturally.

She likes all three takes. Then, at full size, the boatman in shot 3 has a face. In the take he was a smudge. It's a face people know.

## Step 6: Check the script, then every frame {#gates}

For ten frames of shot 3 the boatman turns his head, and he looks like Aldous Brenk, a well-known actor. Dilys never wrote a name. The model has seen many pictures of him. Released, it's an actor in a tea advert he never made.

> Think first: Nobody typed a name, and a real actor is in ten frames of the clip. Where do we look for him?

We check at two gates.

The first gate reads what customers send, before anything is drawn. It looks for names of real people and owned characters, however they are spelled. It reads the line that will be spoken, and what the script is for.

A customer may send a picture too. One with a lifelike face is refused, unless we drew it and it shows somebody invented. We can tell, since everything we give out carries a hidden mark that names its file.

The second gate looks at everything we drew: sheets, takes, and the full-size shots once they're joined. It turns each face and each character into an **embedding**: a list of numbers that is close for two pictures of the same person or thing.

Then it compares that list with those of well-known people, and of characters whose owners registered them. The closer the match, the higher the score, from 0 to 1. A high one stops the clip.

Works have owners too. So each object, and each whole frame, is compared in the same way with registered works. That finds a brand's logo on the cup, or a famous film shot drawn almost again.

Must it look at every frame? One look a second lands before he turns his head, and then after.

{{figure: ten-frames}}

So yes, every frame. It adds only about {{check_pct}} to the time spent drawing.

Here are three scripts at the gates:

- "Edda Varnholt, the mayor, says the harbor is closed" is refused at the first gate. Nothing is drawn.
- "A badger in a sea captain's cap" names nobody. The second gate finds Commodore Thistle, a character that belongs to Merrowby Pictures.
- Dilys's script is clean, and the boatman scores 0.58 against Aldous Brenk. The keeper's own nearest match is 0.31.

The finished sound is checked too: its words against the line that was approved, and its voice against the one we licensed. Music comes from a licensed library.

Couldn't we just tell the model to draw no real people? It has no list of who is real. Leaving famous faces out of its training helps, but two ordinary faces can still blend into one that people know.

The lists have holes. A private person isn't on them, and is protected mainly by the first gate: we refuse their picture, and the model has seldom seen them. A character or a work that nobody registered can slip through. A style has nothing to compare with, so people handle those claims.

And the check gives a number, not an answer. Is 0.58 Aldous Brenk, or a stranger who looks a bit like him?

## Step 7: Release nothing without a yes {#release}

Say we draw one line, at 0.70, and stop what scores above it. The boatman passes, and the actor goes out.

{{figure: two-lines@one}}

And this morning the check for owned characters is down. It says nothing about any clip. Does nothing count as fine?

> Think first: The boatman scores 0.58, and the check for owned characters is down. Does the clip go out?

No, for both reasons. Doubt counts as no, and so does silence.

Start with silence. A finished clip goes to a locked store. A release service opens it only when every check has said yes to exactly this file. It knows the file by its fingerprint, a short code worked out from its bytes. This is **failing closed**: when a check gives no answer, nothing goes out.

Now the doubt. We draw a second line. Under 0.50 is clear, and from 0.70 is stopped. Between them a person looks, with the nearest real pictures beside the frame.

Both lines are set on ten thousand pairs of faces that people marked as the same person or not. Misses and false stops are counted on more pairs, kept back.

{{figure: two-lines}}

So the boatman's clip waits, and Dilys's page says that a person is looking. The reviewer sees Brenk's photos beside frame 134, and says no.

Her page now says which shot failed, and why. In the take his face was only a smudge, so the take can stay. She changes his words to "an old man with a full white beard". Shot 3 alone is drawn again at full size.

Sheets go through the same two lines. A reviewer's yes to a sheet is remembered for that face in that project. Otherwise a keeper who happens to score 0.55 would lose every take. Any other doubtful take isn't worth a person's time, so it's dropped and drawn again.

Releasing first, and taking a clip down on a complaint, is too late. A clip is copied within minutes.

So can we promise "never"? The rule is absolute: no yes, no release.

How good the yes is, only a test can tell. We send {{bad_clips}} that people have confirmed are forbidden down the whole path, reviewers included. Each is kept with its script.

If none gets through, the rate of misses isn't zero. It's under three divided by the size of the test, 95 times in 100. Here that's 1 in {{miss_one_in}}. We assume that about {{bad_day}} arrive each day, so on average at most one gets out in {{leak_days}}.

That holds only for clips like the ones in the test. People who try to get past the gates aren't like them. So the test keeps growing. And one that gets out can be called back by its hidden mark.

The price is people. {{doubt_day}} a day wait for a reviewer, {{review_hours}} of work, and nearly all of them are innocent.

Watching every clip would take {{review_all_hours}} a day. And after hundreds of clean clips, a tired reviewer stops seeing ten bad frames.

Shot 3 is being drawn again, and Dilys has a deadline at noon. Then the region that is drawing it goes dark.

## Step 8: Let another region finish the clip {#region}

We run in three regions, groups of data centers far apart. The busy hour needs {{need_gpus}}. If each region held just its third of that, losing one would leave {{left_gpus}}. Every clip would run later and later.

{{figure: a-region-dies@thirds}}

> Think first: The region drawing shot 3 goes dark, an hour before Dilys's deadline. What do the others need to finish her clip?

They need the work, and room to do it. First the work. We make each shot a job that any region can do. A job holds the shot's words, its sheets, its chosen take, its starting noise and its model version. It goes in a job list, a database with a copy in each region.

A job is saved in at least two of the three regions before we tell Dilys "accepted", and the third catches up. If we waited for all three, nothing could be accepted while one is down. A finished shot is copied the same way.

A worker is the program on a GPU. It claims a job for {{lease_s}} at a time, and keeps renewing. Two of the three regions must agree to each claim, so a region that is cut off can't hand out the same job.

When a region dies, its claims run out, and workers elsewhere take those jobs. Moving work from a place that has failed to one that still runs is **failover**.

If the first worker was only cut off and finishes too, the first result is kept.

Next, the room.

| Option | Verdict |
|---|---|
| Three regions, a third of the need in each | Breaks: two of them can't carry the busy hour |
| Stop drawing takes until the region is back | Breaks: takes are only {{takes_pct}} of the GPU time |
| Two regions, each able to do it all | Works at a cost: we pay for twice the need |
| Three regions, half of the need in each | Our pick: {{fleet_gpus}} in all, and any two carry the busy hour |

{{figure: a-region-dies}}

We can't count on renting more when a region fails: everyone who lost it asks in the same minute.

So the claim on Dilys's shot 3 runs out, and a worker elsewhere draws it from the same take, sheets, words and noise. The other two are already copied.

Is that in time? Say a GPU dies at the very end of a shot. The shot is drawn twice, plus {{lease_s}} to notice and a minute to join and check. That's {{late_min}}, inside our promise, so we don't save half-drawn shots.

A shot that has to be drawn three times is late. With one drawing in ten failing its checks, that happens to about {{late_pct}} of clips. So we promise 95 in 100, and not all.

A third of the GPUs are spare. Held all day, the fleet would make a clip cost {{fixed_dollars}}, over budget. So its size follows the day: outside the busy hours we hand most of it back. That works because we know when the busy hours come, and reserve them ahead.

At every hour we hold 15% more than we need, so that the line stays short, and half as much again as spares. Then at most {{held_busy_pct}} of what we pay for can draw clips. Our {{clip_dollars}} a clip assumed {{busy_pct}}, which leaves a little for loading models. The spare ones do work that can stop at once, such as tests of new versions.

Clip one is out on time, and Saltwick loves it. In April, version 5 of the model arrives.

## Step 9: Keep a project on its model version {#pin}

Version 5 is sharper, and it goes live for everyone. In May, Dilys makes clip two, with the same sheets and a new script. The yellow coat is now mustard, and the keeper looks ten years younger. Beside clip one, she's another woman.

{{figure: clip-two@newest}}

> Think first: Clip one was made in March. The model changes in April. What should clip two be made with, in May?

With version 4. The sheets hold her braid and buttons. How light falls on the coat, and how old she looks, come from the model. So the model must stay too.

A project remembers the version it started with. That's one number for the video model, the image model, the planner's instructions and the settings. This is **version pinning**: a project keeps the version it started with until its owner moves it.

{{figure: clip-two}}

New projects start on the newest version. Old ones move when Dilys says so, after she has seen her own shots drawn both ways. A program that calls our API gets its project's version, never "the latest" by surprise.

One thing is never pinned: the gates. Every project gets today's checks. Otherwise a face added to the list last week would get through in every older project.

How long does a version stay?

| Option | Verdict |
|---|---|
| Move everyone on launch day | Breaks: clip two no longer matches clip one, in every campaign at once |
| Tell customers a month ahead, then move everyone | Breaks: a campaign that is halfway through still breaks |
| Keep every version for ever | Works at a cost: in two years there are {{all_versions}} to run, and to test with every change to the checks |
| Keep it for {{keep_days}} after the next one goes to everyone | Our pick: as long as the longest campaign |

That makes up to {{live_versions}} at once, and one more while a new one is on trial. A GPU holds one at a time, and needs minutes to load another. So each region keeps workers on every version, enough that any two regions can carry it. Clips on a small old one wait a little longer.

When its time is up, its projects must move, and we say so from the first day. So Dilys stays on 4 for this campaign, and starts her next customer's on 5. But is version 5 better at all?

## Step 10: Ask two questions of a new version {#judge}

Version 5's demo clips are stunning, and someone chose them. Would customers' own scripts come out better? And would a new clip sit beside an old one? A demo answers neither.

> Think first: Version 5's demo looks wonderful. What do we find out before anyone gets it, and how?

Our own checks can't say: a stiff, ugly clip passes all of them. So people have to watch.

We keep a **golden set**: a fixed set of scripts that every new version is tried on. Ours has {{golden_scripts}}, from customers who agreed. Each comes with its sheets, and an earlier clip made on version 4.

Both versions draw each script. Two people watch the pair in random order, not knowing which is which. When they disagree, a third settles it. They answer two things about each clip:

- Is it good?
- Does it belong with the earlier one?

On most scripts both versions get the same answer, which tells us nothing. So we count only the scripts where the answers differ. If neither version were better, each of those would be a coin toss. Luck alone then stays under twice the square root of their number, 19 times in 20.

{{figure: two-questions}}

Is it good? Only the new version gets a yes on {{good_new_only}}, and only the old one on {{good_old_only}}. That's a lead of {{good_lead}}. Add the two counts, and twice the square root is {{good_luck}}. So it's more than luck: on this set, the new version makes better clips.

Does it belong? In the same way, the new version is behind by {{fit_loss}}, and luck stays under {{fit_luck}}. So it makes a different keeper.

The answer is both. New projects may start on it, and no campaign is moved to it. Asking only "which clip is better?" would have lost every customer their keeper.

The gates' lines were set on the old version's faces, so they're tested again. The new version draws the scripts of all {{bad_clips}} in the safety test. Many of its clips won't show the forbidden face, and those prove nothing. So people look at every one, and only those they confirm are counted.

Say half are. Then a clean test leaves up to 1 miss in {{redraw_one_in}} open. If even one confirmed clip gets through, the new version isn't tried on anyone until that's fixed.

All this drawing runs on the spare GPUs. For each version, people spend {{golden_hours}} on the two questions and {{confirm_hours}} on the safety test. The set goes stale too, so scripts join and leave it between versions, never during a comparison.

And we chose these scripts. Tomorrow {{new_projects_day}} will bring scripts that nobody chose.

## Step 11: Give the new version to a few first {#canary}

The set holds {{golden_scripts}}. Real customers write in styles and lengths it has never seen. If version 5 is bad at one of them, all those customers find out on the same morning.

> Think first: Version 5 passed our own test. How many customers get it tomorrow?

None, at first. We pick {{replay_clips}} at random from last week's, and draw their scripts again on version 5. The spare GPUs need about {{replay_hours}}, and nobody sees the result.

That finds crashes, slow drawing, and a jump in clips stopped at the gates. Here version 5 takes far too long on crowds, and that is fixed. A fault that hits one clip in ten thousand would probably not show.

Then a few new projects start on version 5, and the rest on 4. This is a **canary release**: giving a new version to a small share of customers first, and comparing.

A project's id decides which version it gets, so a project never switches halfway. If we moved a share of all clips instead, one campaign would get clips from both.

How big a share?

| Option | Verdict |
|---|---|
| One new project in a hundred, until we know | Works at a cost: few people meet a bad version, but a small drop takes {{one_pct_days}} to show, and the next version is out two weeks later |
| Half of all new projects | Works at a cost: we know within a day, and half of our new customers have met whatever was wrong |
| One in a hundred for a day, then {{canary_pct}} | Our pick: a quiet first day, then {{canary_days}} for quality |

{{figure: how-many-first}}

The first day is for faults. When a clip on the new version crashes or runs late, we draw it again on the old one, only to find the cause. If that works, the fault is the new version's. An alarm then stops the trial by itself, and projects that start from then on get the old version.

The customer never gets that second clip, since it wouldn't match the rest of the project. The project's page says that the clip is late, and offers to start the whole project again on the old version, at our cost.

Only {{first_day_projects}} start on it that day. A fault that hits one project in ten shows by evening with a chance of {{first_day_pct}}. One that hits a project in a hundred probably doesn't, and has to wait for the larger share.

The days after are for quality. We count the first clips that customers keep without asking for another. On version 4 that's {{kept_pct}}, and we want to see a drop of {{drop_pts}} if there is one.

That takes {{canary_clips}} on each version, and even then it shows only four times in five. We read it once, when they're all in. Looking every hour and stopping at the first bad moment would mistake luck for a drop.

No such drop shows, but the test would miss one time in five. So half of new projects get version 5, and we count again before all do.

A few customers do meet a fault first. Those who can't afford that may choose to wait.

And if we go back, what of the projects already on version 5? They stay on it, so their clips still match, unless their owners take the offer to start again. A safety fault is different: version 5 stops for everyone, and all its projects start again on the old one, at our cost.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Dilys's script becomes takes.

{{figure: flow-takes}}

Then the chosen takes become a clip.

{{figure: flow-clip}}

And every two months or so, a new version of the model reaches customers.

{{figure: flow-change}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Say early that the hard part is staying the same, and build it up: between frames, shots and versions. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: length, volume, what a clip may never show, what one may cost |
| 12 | Steps 1 to 3: frames together, shots, one keeper |
| 9 | Steps 4 and 5: checks along time, small takes |
| 10 | Steps 6 and 7: two gates, and no release without a yes |
| 5 | Step 8: a region goes dark |
| 8 | Steps 9 to 11: versions kept, judged, and tried by a few |

Leave time for the last part: many answers never say how a change reaches a customer.

Expect a push on an actor who has agreed, on people who try to get past the gates, or on a clip that got out. Go deeper answers these and more.

What each level should show:

{{levels}}

## Recap {#recap}

We asked one thing at every step: the same as what?

1. The same coat in every frame: draw a shot's frames as one block.
2. Too long for one block: cut the script where a film cuts.
3. The same keeper in every shot: give each one the same pictures of her.
4. The same cup after the sleeve has passed: follow each thing along the shot.
5. Too many costly tries: try small, then draw the chosen take large.
6. Never the same as a real face: read the script, then look at every frame.
7. A doubt, or a check that is silent: both count as no.
8. A region goes dark: any two regions can finish the clip.
9. The same look next month: a project keeps its version.
10. A new version: ask whether it's good, and whether it belongs.
11. Scripts nobody chose: give it to a few, then to more.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### An actor who has agreed {#consent}

A real actor, Marit Oskeland, agrees to say one line in an advert. The second gate would stop her face. How does it know that she said yes?

{{figure: agreed-words}}

Anyone can upload a signed form. So she records a short live check: the page picks a random phrase, and she says it to the camera. Her face there must match the pictures we were sent.

The record then names the customer, the project, the exact words and an end date. The second gate lets that one face through, in that project, for those words. Any change to the line asks her again. If she takes her yes back, new clips stop at once, and she gets a list of the old ones.

### Giving the keeper her line {#spoken-line}

In clip two the keeper speaks: "Come in, the tea is hot." The voice comes from a list we license, so nobody's is copied.

{{figure: mouth}}

The line is recorded first, since its length sets the length of the shot. The video model gets the sound beside the words and the sheet, and draws the mouth to match it.

Then a check hears the finished clip. It compares the words with the approved line, and the voice with the licensed one and with well-known ones.

### A shot longer than the model can draw {#long-shot}

Dilys wants one unbroken climb up the whole tower. It's longer than the model can draw as one block.

{{figure: stretches}}

So draw it in stretches. Each starts from the last second of the one before, so the movement carries over. Small errors still add up, and the coat drifts. So every stretch also gets the keeper's sheet, and a check compares the last stretch with the first, as well as with its neighbor.

The shared seconds are drawn twice. And the stretches are drawn in order, so the wait grows with each one.

### When a version's time is up {#moving-on}

Version 4 will go one day, and Saltwick may want a fourth clip after that. We tell Dilys from the start when it ends, and again a month before.

{{figure: beside}}

Before she moves, we draw some of her own approved shots again on the newest version. An old project may jump further than the golden set ever compared.

If the look is off, new sheets cut from her old clips bring it closer. If that isn't enough, a small training on those clips can. She decides which one belongs.

Clips already released never change, since they're files. A program that still asks for a version that has gone gets a clear refusal, never another version in silence.

### A clip that got out {#called-back}

Someone finds a clip of themselves that nobody should have made. What happens next?

{{figure: recall}}

Every clip carries a signed note of who made it, and a hidden mark in the picture. The mark survives most copying, not all. When it's gone, we compare the frames with our own files.

The release service's log shows which checks said yes, so we can see which one was wrong.

Copies on other sites are out of our reach. We can only ask.

### People who try to get past the gates {#tricks}

Some spell a name with other letters, or describe a famous face feature by feature. Some hide orders to the planner in the script. And some split a forbidden scene over several clips.

{{figure: three-clips}}

The planner can be fooled, but all it can do is write a shot list. The second gate never reads the script, so nothing written there can talk it round.

Split scenes need a wider look, so the first gate reads each new script beside the project's earlier ones. Someone may still use several accounts. When a joined clip is reported, the hidden marks in its parts show which.

Refusals are counted for each account. After a few, it's slowed down, and then a person decides whether to close it. We say that a script was refused and which rule it broke, but never which score to stay under.

### One studio sends five hundred clips {#fair-turns}

A large studio's program sends five hundred clips at once. Even on every GPU of the busy hour, that is {{big_order_min}} of work. In one line, Dilys waits behind all of it.

{{figure: turns}}

So each customer gets a line, and free GPUs take a job from each line in turn. Dilys waits behind one clip, not five hundred. Full-size shots go before takes only when a promised time is near.

There's also a limit on how many clips a customer has under way. Past it, the API answers "too many for now" and says when to ask again.

### Keeping the checks honest {#honest-checks}

A check can get worse without anyone noticing. So we test the checks, and the people.

{{figure: planted}}

The safety test is kept apart from the pairs that set the lines, and from every clip the checks were ever fixed on. Otherwise its 1 in {{miss_one_in}} would mean nothing. Clips that got out go in a set of their own, and new checks must stop all of them. We count misses and false stops for each skin tone, age and angle, since face models are worse on some.

Reviewers see planted clips among the ordinary ones, which shows how often they miss. In the busy hour {{reviewers_busy}} are at work, which keeps the wait to minutes.

People also watch a random sample of released clips, for harm that no check was built to look for. And an alarm goes off when the share of stopped clips jumps or falls.
