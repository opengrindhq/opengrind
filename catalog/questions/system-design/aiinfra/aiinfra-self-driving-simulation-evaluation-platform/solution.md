## The question {#question}

A company makes the model that drives its delivery cars. Before a new model goes on the road, it is driven through thousands of simulated scenes. Build the platform that runs those scenes and says whether a new model is safe to ship. Several teams send in models all day. The cluster has a fixed size, so it can't run every scene for every model.

{{figure: question}}

We'll follow one model. Bodil works in the Merge team at Fernmoor, and she has changed how the car lets others in. The model on the road today is Petrel 40. Hers is Petrel 41, and she sends it in on Tuesday at 14:05.

One scene is called Van Merge 118: a van moves into our lane from the right, close in front. We'll follow that scene and her model to a verdict. On Wednesday she sends Petrel 42, and we stay with it until Oskar, who leads safety, can sign the release.

## What we're building {#scope}

A few words first. An **accelerator** is a chip built for drawing and for a model's sums, such as a GPU, with its own memory. A **scenario** is a scene written down so it can be played: the road, who is on it, and what they do. A **candidate** is a model somebody wants to ship, and the **release** is the one on the road now.

A **sensor model** isn't a driving model. It is the part of the simulation that works out what a camera or a laser scanner would see, and it has versions of its own.

Now ask, before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is one run, and what does it need? | One scenario, played with the model driving. It is half a minute of driving, and needs one accelerator to draw what the sensors see and to run the model. |
| How big are the library and the cluster? | {{scenarios}} in the library. The cluster is fixed: {{accels}} of one kind. Plan to fill {{busy}} of it. |
| How many candidates come, and when do teams need an answer? | About {{candidates}} a day, nearly all inside {{work_hours}}. They want to hear in minutes if something is badly broken, and get a real answer the same day. A release can wait a night. |
| What does safe to ship mean? | No worse than the model on the road. And on the {{critical}} we call critical, fewer than 1 at-fault collision in {{target_odds}} runs, said with 95% confidence. Critical means people on foot, cyclists or cars crossing. |
| What changes, besides the model? | Scenarios are edited every day. The simulator changes about once a week, and so do the sensor models. Scoring rules change too. |
| Does the same run come out the same twice? | Not always. We have seen one pass on one machine and fail on another. Nobody has measured how often. |

So we build a service that takes a candidate from any team, decides which scenarios to run for it, and runs them with the model driving. It compares the candidate with the release, and says whether it is safe to ship, with the runs behind the answer. It reuses an old result only when everything behind that result is the same.

We leave out training the model, turning road recordings into scenarios, and how the simulator draws. Trying the model in a real car comes after it passes here.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{run_s}} for one run.** Every other sum is a count of these.

**{{day_runs}}.** That is what the whole cluster can do, for everybody.

**{{ask_runs}} to run everything.** Every scenario has some chance in it, so it is played three times. For every candidate, that is far more than the day holds. We have to choose.

{{figure: day}}

**{{workday_runs}} while teams are waiting.** That is the working day's part of the cluster, and same-day answers have to fit inside it.

**1 in {{target_odds}} runs.** A collision that rare hides easily. It decides how many runs a release must rest on.

{{all-numbers}}

## Step 1: Let the model drive one scenario {#drive}

Bodil wants to know if Petrel 41 lets the van in. We could play it a recording of the road and check its answers. But if it brakes, the recording drives on.

{{figure: recording@played}}

> Think first: You have a recording of a van merging. How do you find out what Petrel 41 would do?

Let the model drive, and let the world answer. A **simulator** holds the scene: the road, the van and our car. It moves in small steps of a tenth of a second.

In each step the simulator uses its sensor models to draw what the car would see, and gives that to the model. The model is a separate program on the same accelerator. It gets a fixed slot of time, the {{model_ms}} it usually needs. Then the simulator takes the newest steering and braking it has, and moves everyone.

This is a **closed-loop** run: each answer changes the next picture. If the car brakes, the gap to the van grows, and the next picture shows it.

{{figure: recording}}

A **worker** is the program that plays one run on one accelerator. It writes a log of where everyone was at each step. Then a small program called the scorer reads the log and says pass or fail. Did they touch? Was it our fault? Did we brake too hard? The scorer needs no accelerator, only an ordinary processor.

We keep the log and not the pictures, which are thousands of times larger.

Van Merge 118 is half a minute of driving, so it has {{steps}}. Each takes {{render_ms}} to draw, plus the model's slot. Loading the scene takes {{setup_s}}, so the whole run holds an accelerator for {{run_s}}. Most of that is drawing.

Two runs can't share the accelerator either. The scene and the model fill {{run_memory}} of its {{acc_memory}}.

So a run is slower than the scene itself, and takes a whole accelerator. And one scenario says little about a model. The library holds thousands.

## Step 2: Share the runs out, and survive a lost machine {#spread}

The whole library, three times each, is {{full_runs}}. On one accelerator that takes {{serial_days}}. On the whole cluster it takes {{full_min}}, if no machine stops halfway. With this many machines, one often does.

> Think first: Machine 77 goes silent in the middle of Van Merge 118. What happens to the run?

Write every run down before any starts. The **run table** is a database with one row for each run: the model, the scenario and the **seed**. A seed is a number that fixes the small random things in a run, such as how hard the van pushes. The three times are three seeds: 1, 2 and 3.

A **scheduler** gives the next waiting row to each accelerator that comes free. The worker gets a **lease**: the run is its own for half a minute, and it renews that every few seconds. If the worker goes silent, the lease runs out, and the row goes to another machine as the next attempt.

{{figure: two-attempts}}

Follow Van Merge 118, seed 2. It starts on machine 77 as attempt 1. The network to that machine drops, so the lease runs out. Attempt 2 runs on machine 12, and passes.

Then machine 77 comes back and sends its own log. The table takes a result only from the current attempt. It checks the attempt number and writes the result in one atomic step, which means nothing can slip in between the two. Attempt 1 is no longer current, so its result is refused.

What if the run itself is what stops the workers? A scene that crashes the simulator would go round for ever. So after three lost attempts the row is marked "no result", and a person looks. An answer with a gap like that says so, and it is never a yes.

If the scheduler restarts, it reads the table and carries on.

The cost: a silent machine holds its run for half a minute before anyone else gets it.

Then somebody looks at the log we refused. On machine 77 the car touched the van. It was the same model, scene and seed, with two endings.

## Step 3: Make the world wait for the model {#lockstep}

Machine 12 was idle, and there the car missed the van by 0.4 metres. On machine 77 it touched. A verdict that depends on the machine can't be trusted either way.

> Think first: The same run passes on an idle machine and fails on a busy one. What do you change?

Look at step 212, when the van starts to move in. So far, an answer that comes inside its slot acts at once. On machine 12 it did, and the car braked in step 212.

A machine holds several accelerators, and their runs share its ordinary processors. On machine 77 the other runs kept those busy, so the answer missed its slot. The world moved on without it, and the car braked in step 213. It closes on the van at 6 metres a second, so one step is 0.6 metres. That is more than the 0.4 it had to spare.

{{figure: late-brake@free}}

Nothing outside the run may decide how it ends. Two things can get in: the clock, and chance.

Take the clock out first. The world stops after each picture and waits for the answer, however long it takes. Then the answer always acts one step after its picture. We chose one step because the car's own computer needs about that long. This is **lockstep**: the world waits for the model at every step.

{{figure: late-brake}}

Now the answer to picture 212 acts in step 213 on both machines, and the car touches the van on both. So the pass on machine 12 was the wrong one. No real car would have braked that soon.

Then tie down chance. Every random choice comes from the run's seed. Each actor and each sensor draws from its own list of random numbers. So adding a cyclist to a scene doesn't change how the van drives.

Running it three times and taking the majority wouldn't help. If most machines are idle, the wrong answer wins the vote.

There is a cost. A slow model now drives as well as a fast one. So we time each model apart, on the car's own computer, and refuse one that needs longer than a step there.

A model that hangs would also hold an accelerator for ever. So a run is stopped at three times its usual length. That is a lost attempt and not a failure, since the machine may be the slow part. After three of them the run is "no result", and the report says that the model may hang.

A run now means something. But the whole library for one candidate is over an hour of the cluster, and Bodil isn't alone.

## Step 4: Draw by risk, and write down each chance {#pick}

The teams send {{candidates}} a day. The whole library for each comes to {{ask_runs}}, and the cluster can do {{day_runs}}. That is {{over}} too much, every day.

> Think first: The cluster can do a tenth of everything. Which scenarios does Petrel 41 get, and what can they say about the rest?

A **planner** decides, and we plan {{tier_runs}} for each candidate. That leaves part of the day free, and the next steps will need it.

Each of these runs is another scenario, played once, on one of the three seeds. A second seed would cost us a second scenario, and a failure that matters gets more seeds in step 6. How should the planner choose them?

| Option | Verdict |
|---|---|
| The same scenarios for everyone | Breaks: teams tune to the list until it passes, and it says nothing about the others |
| The scenarios that once caught a fault, and an even draw of the rest | Works at a cost: it is fair to the library, but Van Merge 118 is drawn only {{uniform_pct}} of the time, although Bodil changed merging |
| Unequal chances, each one written down | Our pick |

Give every scenario a chance of being run, and never make it zero. One with no chance could fail, and no run we draw would stand for it. The {{always}} that once caught a real fault always run, so their chance is 1. The rest are drawn.

A higher chance goes to those that failed often lately, and to those that test what the team says it changed. Bodil changed merging, so merges get 1 in {{merge_odds}} and the rest get 1 in {{other_odds}}.

{{figure: chances@even}}

Write each chance beside its run. The planner saves the whole plan before the first run, so a restart reads it and never draws twice.

Petrel 41 fails 11 of its runs: four that always run, six merges and one other. What does that say about the whole library? The other one was drawn 1 time in {{other_odds}}, so it stands for about that many scenarios like it. Each merge stands for two. Added up, that is about {{est_fails}} in the library.

{{figure: chances}}

This is **inverse-probability weighting**: counting each failure as one over the chance it had of being drawn. Without it, 11 in 2,000 would stretch to {{raw_fails}}, far too many, since we picked those runs because they are likely to fail.

The estimate is rough, since one failure carries more than half of it. So it shows a trend, and blocks nobody.

The whole library still runs, at night, for the {{nominated}} that teams pick. A full night needs {{night_runs}}, and there is room for {{night_room}}.

The cost is a fault we may meet late. In a scenario nobody weighted, it waits for another candidate's draw, or for the night.

Bodil's runs are chosen. But the Parking team's candidates were in the line first.

## Step 5: Decide who goes next {#smoke}

At 14:00 the Parking team sends {{burst}}. Bodil comes five minutes later, and in one line she waits for most of {{burst_min}}. If she had swapped two cameras by mistake, the car would swerve in every run, and she would wait that long to hear it.

{{figure: line@one}}

> Think first: Bodil sends a candidate just after another team sent forty. How does she hear within minutes if it is badly broken?

Two rules set the order of the line, and neither is who came first.

First, the most telling runs go ahead of everybody's other work. For each candidate we take {{smoke}} of the scenarios that always run, so that each kind of driving is covered once. This is a **smoke test**: too small to say the model is good, enough to say it is badly broken.

The release has run the same scenes beforehand. The test fails when the candidate fails at least ten more of them than the release did. Luck gives a few, and a car that is badly broken fails most. Then the rest of its runs are dropped.

Second, the teams take turns. Among runs of the same kind, the next one belongs to the team that has used the least accelerator time lately. So Parking's forty don't hold up everyone else.

{{figure: line}}

No running work is stopped, and no accelerator is kept empty. The cluster ends {{runs_min}}, so one comes free many times a second. All of Bodil's smoke test has started within seconds, and she hears back in {{smoke_s}}.

If {{burst}} and hers all arrive at once, the last of them hears in about {{smoke_burst_min}}. If only these two teams are waiting, her other runs then get half the cluster, and take about {{team_min}}. With more teams, they take longer.

Keeping a hundred accelerators free for smoke tests would be quick too. But they would stand empty most of the day, and a big group still fills them.

The cost: other runs wait a little longer, and a smoke test misses any fault outside its few scenarios.

Petrel 41 isn't badly broken. It ran all of its scenarios, and failed 11. Is that bad?

## Step 6: Judge it beside the model on the road {#pair}

Petrel 41 failed 11 of its runs. Some of those scenes may be impossible for anyone. The count alone can't say whether 41 is worse than what drives today.

> Think first: Petrel 41 failed 11 of its runs. What do you need to know before you block it?

Run Petrel 40 on the same scenarios with the same seeds, and look at the runs in pairs. This is a **paired comparison**: two models judged on the same cases, one pair at a time. A part called the **judge** does it.

{{figure: four-boxes@counts}}

Petrel 40 failed 9. Both fail 8 of the scenes, and those are hard scenes. One fails only on the release, so 41 fixed it. What matters is the three that only 41 fails: Van Merge 118, Merge 902 and Roundabout 9.

Even those may be luck. Two equally good models drive a little differently, so in a close scene one slips where the other doesn't. A model exactly as good as the release would show about {{chance_fails}} too. A count this small tells us nothing.

So we run each such scene again, for both models, on {{recheck_seeds}} new seeds. The scene blocks the candidate when 41 fails at least six more of them than 40 does.

{{figure: four-boxes}}

On Van Merge 118, 41 fails 7 of them and 40 fails none. On Merge 902 it is 2 and 1, and on Roundabout 9 neither fails. That is one real fault, and 41 is blocked.

Why six? Take the worst case, a scene that both models fail half the time. There a gap of six comes by luck {{luck_half}} of the time, and in most scenes far less. By day a candidate has a few such scenes, and a person can look at a block before it stands.

A model can also be a little worse everywhere, with no single scene that shows it. So the judge compares two boxes as well: the scenes that only 41 fails, and those that only 40 fails. For equal models they should hold about the same. Luck alone makes one lead by about the square root of their sum, and rarely by twice that.

Say only 41 fails 22 scenes, and only 40 fails 3. The sum is 25, and its square root is 5. So a lead of more than 10 blocks, and here it is 19. Two equal models show that big a lead about one time in forty at most.

The night needs more care, because it runs the whole library. An equally good model could then show up to {{night_only}} scenes that only it fails. With that many tries at luck, one of them could well show a gap of six. So at night a scene blocks only if a second set of new seeds shows the gap again. At the very worst that leaves {{night_false}} false blocks for each candidate.

The two boxes keep their rule. At night each scene counts once, for the model that failed more of its three seeds. With {{night_only}} in each box, the rule asks for a lead of {{night_lead}}. With fewer in them, a smaller lead blocks.

The cost is the fault that shows only sometimes. It has to fail its first run, and then hold up on new seeds. A scene that 41 fails one time in five does both in only {{caught_fifth}} of the draws. In one night, even a fault as clear as Van Merge 118's is blocked only {{caught_night}} of the time.

So a near miss isn't forgotten. The scene's chance goes up, and it is drawn more often next time. If a night shows the gap on the first set and not on the second, the report says so, and a person looks at those runs before anyone signs a release.

And every candidate now asks for its runs twice, though every team compares with the same Petrel 40.

## Step 7: Find an old result by what went into it {#key}

The day's candidates need {{tiers_day}} of their own. With the release beside each one, that is {{paired_day}}. The working day holds {{workday_runs}}.

> Think first: The release already ran Van Merge 118 last night. When may Bodil's comparison use that result?

Keep every result, and look before running. The release has been through the whole library, on seeds 1, 2 and 3, and each night it runs whatever is missing. Candidates draw their seeds from the same three. So the release's half of almost every pair is already there.

But a result may be reused only if nothing behind it has changed. This morning someone moved the van in Van Merge 118 by 5 metres. If results are filed by name, "Petrel 40, Van Merge 118, seed 2" still finds last night's result, for a van in another place.

{{figure: label@by-name}}

So file a result by what went into it. A **content hash** is a short code worked out from a file's exact bytes. Change one byte, and the code is different.

There are two codes, because there are two results:

- The log is filed under everything that went into the run: the model, the scenario, the simulator, the sensor models, the machine's software and the seed.
- The verdict is filed under the log's code and the scoring rules.

{{figure: label}}

The moved van gives the scene a new code, so nothing is found. The release runs it again, on its three seeds. Everything else is still found.

How do we know nothing else got in? The worker loads only the files whose codes are in the key, and the run itself has no network. If two teams need the same missing run, the table holds one row for each key, and both wait for that one.

Now the day needs only {{workday_need}}, new seeds included. That leaves a little room, and it fits on average, but candidates don't arrive on average. After a group of {{burst}} at 14:00, the backlog takes about {{burst_h}} to clear. The last full answers come as the working day ends.

The cost is care. Every input has to be kept as a file that never changes. Miss one input, such as a driver someone updates by hand, and an old result looks right when it isn't. Step 9 is what notices.

A moved van costs three runs. But the simulator goes into every key.

## Step 8: Hold each candidate to one set of versions {#pin}

At 14:10, while Petrel 41 is running, a fix to the tyres lands in the simulator. It changes every key. Half of 41's runs would have old tyres and half new, and the release has no results on the new ones at all.

{{figure: two-sets@land}}

> Think first: The simulator changes while Petrel 41 is running. Which version do its remaining runs use, and when does anyone use the new one?

Write down one set of versions when a candidate arrives. It names the simulator, the scenarios, the sensor models, the scoring rules, and the release the candidate is compared with. Every run of that candidate uses that set to the end. So does the release beside it. This is **version pinning**.

A new set isn't used the moment it lands. First the release runs whatever the change made out of date. Only when those results are complete does the new set become the current one, for candidates that arrive after that. So nobody is compared with results that don't exist yet. A scene edited while a new set waits joins both sets, and the release runs it on both.

{{figure: two-sets}}

Three changes land on Tuesday, at very different costs:

- A moved van makes three of the release's results out of date. The new set is current a few minutes later.
- New tyres make all {{full_runs}} out of date. They run that night, in {{full_min}} of the cluster, and the set is current from Wednesday.
- A new limit for hard braking changes the verdicts and no log. The scorer reads the kept logs again on ordinary processors, and no accelerator is used.

The cost is a delay. For the rest of Tuesday, new candidates are judged on the old tyres. We also keep two sets of results until the last candidate on the old set is done.

All of this assumes that the same inputs always give the same result. Lockstep fixed the big reason they didn't. It didn't fix every one.

## Step 9: Measure what still doesn't repeat {#replay}

Drawing a picture adds up millions of small numbers side by side. In some of those sums the parts are added in whatever order they finish, and that changes the last digits. Forcing one order would make drawing {{ordered_slow}} as slow, and the working day would hold only {{ordered_fit}}. We need {{workday_need}}.

> Think first: A failing run passes when you run it again on another machine. Which result counts?

Hide most of it first. The worker rounds every picture before the model sees it, and every answer before the world uses it. Most changed digits vanish there. But now and then a value sits right on a rounding edge, and falls to the other side. From there, two runs can part.

This leftover is **nondeterminism**: the same inputs, and a different result. We accept it, and count how much there is. In every step the worker writes a short code of the rounded picture, the rounded answer and the scene into the log. One run in {{replay_odds}} is run again on another machine, and the codes are compared. They show the first step where two runs parted, and what changed first: the picture, the answer or the scene.

{{figure: parting@codes}}

Any failure that could block a candidate is run on a second machine too. On Wednesday Bodil sends Petrel 42, and Van Merge 118 now always runs, since it caught a fault in 41. On machine 77, with seed 2, the car touches the van. The check on machine 12 gets past it with 3 centimetres to spare. The codes part at step 212, in one point of the laser scan.

{{figure: parting}}

The touch counts. The second run tells us whether a failure repeats, and it never clears it. The table keeps both results under the one key, and gives back the failing one. Otherwise a model that fails now and then would get through if it was run often enough.

The scene then goes to the new seeds, like any other. There 42 fails one and the release none, so 42 isn't blocked.

A repeat can also turn a pass into a failure after someone has read the report. So a report keeps the exact results it rested on. The new failure makes a new report, and the team hears about it.

About {{replays_day}} are done twice each day. Our guess is that 1 in {{mismatch_odds}} parts, which is about {{mismatches_day}} a day. The first weeks of repeats replace that guess. After that, a simulator version that raises the share is held back.

The cost is a hundredth of the cluster, spent on runs we have done before.

We now trust the simulator and the machines. But the model is another team's program running on them.

## Step 10: Let the model see only its pictures {#walls}

A Parking candidate passes every parking scene. Someone had left a test line in: it reads where the walls are from the simulator's own memory. A real car has no such memory. The same line could have read Bodil's model, or written its own pass.

{{figure: reach@open}}

> Think first: A candidate is another team's code. What should it be able to reach while it drives?

Treat a candidate as a stranger's program. It runs in a **sandbox**, a closed space of its own beside the simulator. The worker passes pictures in and takes steering and braking out. Nothing else crosses.

{{figure: reach}}

The candidate has no network, no login to the tables, and no files but its own. It isn't told which scenario or seed it is driving. The worker writes the log, never the model.

After each run the sandbox is thrown away and the accelerator's memory is cleared, so the next team's model finds nothing. A team can read its own candidates' logs, and only the release's results are shared by all.

| Option | Verdict |
|---|---|
| Ask teams not to read the simulator's memory | Breaks: this line was left in by accident, and the only sign of it was a perfect score |
| Machines of its own for each team | Works at a cost: it keeps teams apart, but they stand empty between candidates, and the model can still read the simulator |
| A closed space for the model in every run | Our pick |

How do we show that it works? We send in a test candidate that tries to get out. Every day, on every machine, it looks for the walls, for the network, and for a marked file left by another team. It also tries to write a pass. If any try works, the machine takes no more runs. The results since its last good test are run again.

The cost is a little time in every run, to pass each picture across and to start clean. It fits inside the times we counted. And the test finds only the ways out that somebody thought to try.

Petrel 42 passes everything we have, fairly. Oskar still can't sign that it is safe.

## Step 11: Count enough runs to call it rare {#claim}

On Wednesday night Petrel 42 runs the whole library. In {{critical_night}} on critical scenarios it has no at-fault collision. (Van Merge 118 isn't one of them, since nobody there is on foot or on a bicycle and no cars cross.) But a model right at the limit, 1 in {{target_odds}}, would also show none {{night_luck}} of the time.

{{figure: pass-chances@night}}

> Think first: Petrel 42 had no at-fault collision on the critical scenarios in a whole night. Can Oskar sign that it has fewer than 1 in {{target_odds}} runs?

> Know first: A model that collides once in {{target_odds}} runs, on average, doesn't do it exactly once in every {{target_odds}}. Sometimes none come, and sometimes two or three.

Ask how many clean runs it takes before luck is a poor excuse. If we expect three collisions and see none, that happens only about 1 time in 20. So to say "under 1 in {{target_odds}}" with 95% confidence, we need three times that many runs with no collision: {{zero_runs}}. This is the **rule of three**.

That test is fair, but it is hard on good models. Take one ten times safer than the limit. It would pass only {{zero_good}} of the time, since one unlucky run sends it back.

So we allow one collision. That makes the test easier for a bad model too, so the number of runs has to go up. We add runs until a model right at the limit passes less than 1 time in 20, which is what 95% confidence asks for.

That takes {{claim_seeds}} runs of every critical scenario, {{claim_runs}} in all. A model at the limit then passes {{claim_bad}} of the time, and the very safe one {{claim_good}}.

{{figure: pass-chances}}

Which runs may count? Only fair draws:

- Their seeds are new and secret. Teams have tuned on seeds 1, 2 and 3.
- Runs drawn by risk don't count. They were picked because they are likely to fail.
- Every critical scenario has the same number. So if collisions bunch in one bad scenario, that scenario is in the test, and the sum still holds.

A **release gate** checks all of it. It says yes when no scene blocks the candidate and it has no clear lead in failures over the release. No planned run may be missing. And at most one of these runs is an at-fault collision. The scorer decides fault from the log, and a person watches each of the few collisions. If one of these runs is repeated and collides the second time, that counts too.

Petrel 42 has one. So Oskar can say, with 95% confidence, that 42 is under 1 in {{target_odds}} on these scenarios. He signs, and the scene it hit joins the ones that always run.

The cost is about an hour of the whole cluster for each release, or {{claim_cost}}. The claim speaks for these scenarios in this simulator, not for the road. And a team that keeps trying will pass by luck in the end, so we count tries. Go deeper takes up both.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Petrel 42 on Wednesday, from sending to its report.

{{figure: flow-day}}

Then the night before it ships.

{{figure: flow-night}}

## In the interview {#interview}

Start from one run, then ask what makes its result worth believing. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: one run, the library, the cluster, what safe to ship means |
| 10 | Steps 1 to 3: the model drives, leases, a world that waits |
| 11 | Steps 4 to 6: drawing by risk, who goes next, pairs with the release |
| 10 | Steps 7 to 9: keys from contents, one set of versions, runs that don't repeat |
| 8 | Steps 10 and 11: the sandbox, and the runs a release needs |

Do the sum of everything for everyone early. It is why the rest exists.

Expect pushes on whether the simulator agrees with the road, on where the chances come from, on teams that try until they pass, and on what a bad machine does to old results. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one scene, and asked each time whether its result could be believed.

1. A recording that can't react: let the model drive, and let the world answer.
2. A machine that goes silent: a row for each run, a lease, and results from the current attempt only.
3. An ending that depends on the machine: the world waits, and a seed fixes chance.
4. Ten times too many runs: draw by risk, and write each chance down.
5. A long line: a smoke test for each candidate first, then teams in turn.
6. A count that means nothing alone: compare pairs with the release, and use new seeds.
7. The same release runs again and again: file results by what went into them.
8. A simulator that changes halfway: one set of versions a candidate, and the release runs first on a new one.
9. Last digits that differ: round them away, measure what is left, and let the failure count.
10. A model that can read the answers: only pictures in, only steering out.
11. A clean night, which proves little: run enough fair runs that one collision can be allowed.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Does the simulator agree with the road? {#real-road}

Take a scene that a real car drove, and play it with the same model from the same start. Compare where the car ended up. Then give the model the real pictures and the drawn ones, and compare what it saw: is the van at the same distance?

We watch both gaps for each simulator version. One whose gap grows doesn't become current.

The library has to look like the road too, so the report weighs each kind of scene by how often the road shows it. Real cars with a safety driver still come after.

### Where the chances come from {#weights}

A scenario's chance starts from its history: how often candidates failed it lately. With few runs behind it, that share is mostly noise, so it is pulled toward the average of scenes like it.

Two more things raise a chance. One is a tag that says what a scene tests, such as merging, matched with what the team says it changed. The other is the smoke test: where the candidate drove differently from the release, even without failing, similar scenes are drawn more for the team's next one.

A team's note may be wrong, but it only moves weight. No chance goes below a floor, and the estimate uses the chance that was written down.

The set that always runs has a fixed size. When a scene joins, the one that has passed longest goes back into the draw.

### A small simulator fix that re-runs less {#modules}

A fix to how rain looks changes the simulator, and with it every key, for dry scenes too. That is a whole night of runs for a change most scenes never use.

Split the simulator into parts, such as tyres, cameras and rain, and give each its own code. A scene lists the parts it uses, and only those go into its key.

{{figure: parts}}

Now a rain fix changes the keys of wet scenes only. The danger is a list that is wrong, since an old result would then look right. So the worker loads only the listed parts. A scene that asks for another part fails at once, and the list is fixed.

### A bad machine, or a bad driver update {#bad-machine}

One accelerator starts adding wrongly, or a driver update changes how pictures are drawn. The daily repeats would show it late, with many verdicts already resting on it.

Keep one fixed run whose codes are known, and play it with every sum in one order. That is slow, but it is one run, and then all healthy machines agree on every digit. Play it on every machine each morning, and again after any change to its software, before it takes work.

{{figure: known-run}}

A machine whose codes differ is taken out. Its runs since its last good test are run again elsewhere, and any verdict that changes is sent to the team. When two machines disagree in an ordinary repeat, a third settles which one is wrong.

New software goes to a few machines first. Its code is in the key, so results from before and after never mix, and the release runs on it at night like on any new set.

### A team that tries again until it passes {#many-tries}

A model right at the limit passes one claim {{claim_bad}} of the time. Give it three tries, and it passes {{tries_bad}} of the time.

So count tries for each release, and not for each model, since a tiny change makes a new model. A team gets one claim a week. Each claim draws new secret seeds, so nothing learned from the last one helps. The report lists every failed try beside the one that passed, and Oskar reads both.

### Making a run cheaper, and what it leaves behind {#cheaper-runs}

Drawing is most of a run, so look there first.

- Stop a run once the scene is settled: the van is far behind, and nothing more can happen.
- Play the seeds of one scene one after another on the same worker, so loading is paid once.
- Draw on a cheaper kind of accelerator, and keep the dear ones for the model. Then {{frames_run}} of pictures cross the network in every run, so the two have to sit close together.

What do we keep? Only the log, {{log_bytes}}, and we draw the pictures again when somebody wants to watch. The logs and files behind a signed release are kept as long as its cars are on the road.

### When the day no longer fits {#full-day}

One candidate's runs cost {{tier_cost}}. With the whole cluster on the bill, idle time and nights included, it is {{cost_each}}. So filling the nights is the cheapest thing we can do.

If half the cluster is lost, the day doesn't fit at all. Then things give way in an order we chose before:

1. The drawn part of each candidate shrinks. The chances are written down as they are, so the estimate stays fair and gets rougher.
2. Teams' night picks wait a night.
3. A release claim keeps its place, since a signature rests on it. It is never made shorter.

The smoke test and the scenarios that always run stay as they are. Each team sees what was left out.

### When the table or the scheduler stops {#parts-down}

The run table has a standby copy that takes over within a minute or so. Until then, workers keep driving and hold their finished logs. No new runs start, and teams see their last results, marked with the time.

When the table is back, every lease looks out of date. So every lease first gets one more term, and only the ones still silent go out again.

A team that sends the same candidate twice uses the same id, so it is planned and run once.
