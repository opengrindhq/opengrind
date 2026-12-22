## The question {#question}

A company has a language model that answers people. It wants the model to give answers that people like better. So people are shown two answers to a prompt and pick one, and those picks steer more training. Several teams run such experiments at once, on accelerators that cost a lot by the hour.

{{figure: question}}

We'll follow one training run. A company called Tarrowmoor makes Perrin, a chat assistant. Yrsa works on its Home team, and wants Perrin's answers about household things to be ones people like better.

At 9:00 she starts Run 7. One of its prompts is: "The power went out and my oven clock is flashing. How do I set it?" We'll come back to that answer as the run changes it. The Travel team trains its own Perrin on the same machines.

## What we're building {#scope}

A few words first. A **token** is a piece of a word, the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. A model's **weights** are its learned numbers, one for each parameter.

A *run* is one try at training, and it's a loop of *rounds*. In each round the model writes a batch of answers, they are scored, and it learns from them.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which model do we tune, and how big are the others? | A chat model of {{params}} that already follows instructions. Assume every other model a run needs is that size too. |
| Who collects people's picks? | A labelling platform. It shows people two answers to a prompt and returns the pick, for {{pick_price}} each. You choose what it shows. You get about {{pairs}} to start. |
| What hardware is there, and who hands it out? | Machines of {{acc_per_machine}}, each with {{acc_memory}}, at {{price}}. A cluster scheduler places jobs. It can take machines back for urgent work, with {{notice_s}} of notice. |
| How big is one run, and how many go on at once? | About {{batch}} a round and {{rounds}} a run. Several teams have {{runs}} going at busy times. |
| Do runs share anything? | Mostly the same few starting models and scoring models. Each team's prompts may come from its own customers, and are its own. The company also has prompts that every team may use. |
| What comes out, and who releases it? | A model, and the evidence that it's better than the one we started from. The release team decides on that evidence. |
| If a run is interrupted, must it be the same run after? | Yes. No answers trained on twice or skipped, and the same settings. The last digits may differ. |

So we build a pipeline that does five things:

- It turns people's picks into something a run can learn from, and checks it first.
- It trains the model on that, round after round, without letting it wander off.
- It notices when the score rises and the answers don't get better, and stops.
- It shows that a new model is better, by people, before it is released.
- It starts, stops, resumes and pays for many runs, and keeps each team's text to that team.

How well? A run started at 9:00 is done by lunch, so a second try fits in the same day. A failure costs minutes, not the run. And we can say what a run costs before it starts.

We leave out finding and paying the people who pick, placing jobs on machines, the training that came before, and serving the released model.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{run_answers}} in one run.** Every one of them needs a score. That says whether people can do the scoring.

**{{four_models}} for the four models of one run.** Two of them learn, and two only score or compare. Steps 1 to 4 bring them in. What they take in memory sets how many machines a run needs.

**{{train_s}} to train on one round.** It's the slowest part of a round, so everything else should fit beside it.

**{{run_cost}} for one run.** With dozens going at once, it decides what is worth sharing, and when to stop.

{{figure: one-run}}

These are the rounds where we'll stop to look.

{{all-numbers}}

## Step 1: Learn a score from people's picks {#scorer}

Yrsa wants answers people like better, so the simplest design asks people. But a run writes {{run_answers}}. And to be done by lunch, it has to get through a round in less than a minute. At {{pick_price}} each, people would cost {{people_run_cost}} a run.

> Think first: People can't score every answer a run writes. What can we make from the picks they have time for?

Ask people about some answers once, and train a model to pick as they do. A person sees one prompt with two answers and picks the better one. That is a *preference pair*.

{{figure: one-pick@pick}}

Why two answers, and not a mark out of ten? One person's six is another's eight. Two answers side by side are easier to agree on.

A **reward model** is a model trained on people's picks to give any answer a score. It reads a prompt and one answer, and returns one number. It starts as a copy of Perrin, so it can already read. Training shows it both answers of a pair, and pushes the picked one's score above the other's.

{{figure: one-pick}}

Only the gap between two scores matters. A score of 1.1 means nothing by itself. Once trained, it scores any answer in moments, seen before or not. And every run can use it.

The cost: the score is a guess at what people would pick. It's good for answers like the ones in the pairs, and poor for answers unlike all of them.

It also believes every pick it's given. Some of those were made by someone who always clicks the left answer.

## Step 2: Clean the picks, and keep some back {#clean}

Person 31 picked the left answer in 94 of the last 100 pairs. One form was sent twice. And if we test the reward model on pairs it learned from, it will look better than it is.

The {{pairs}} cost {{pairs_cost}}, and every run built on them inherits their faults.

> Think first: The picks are in. What do you do with them before the reward model learns from them?

Collect with care, clean, then split. We choose what people see: prompts like our users', each with two answers from the starting model, in random order.

When picks come back, a cleaning job drops three things: repeats of the same form, ties where neither answer was better, and everything from a person who picks one side whatever it says. When two people disagree about a pair, it keeps both picks. The answers are close, and the reward model should learn that.

{{figure: piles@dropped}}

Then it splits the pairs into two piles. One is to train on. The other is a **held-out set**: pairs kept back from training, to test on.

The split is by groups of prompts, not by pairs. "How do I set the clock on my oven?" is nearly our oven prompt. If one were trained on and the other tested, the test would only measure memory. So near copies go in the same pile.

{{figure: piles}}

A third, smaller pile was asked for separately, with other prompts and answers from other models. We lock it away, and step 10 needs it. Each cleaned set is saved under an id and never changed, so a run can say exactly what it learned from.

How good is the reward model? On {{check_pairs}} from the held-out set, it picks as the person did 72 times in 100, give or take {{check_margin}}. Two people agree 75 times in 100, so it does nearly as well as another person would. A new version may replace it if it does as well on the same pairs, give or take luck. It is also set against the first version, so small losses can't add up.

The cost: a pair kept back is one it doesn't learn from. And cleaning can't find a habit that all the people share, such as liking an answer that sounds sure.

We can score an answer now. Nothing has made Perrin write a better one yet.

## Step 3: Write, score and learn, a round at a time {#round}

The reward model can tell a good answer from a poor one. Perrin still answers the oven question the way it did yesterday. Something has to turn a score into a change in how it writes.

> Think first: We can score an answer. How does a score change what Perrin writes next time?

Let it practise. The copy of Perrin being trained is called the *policy*. In one round it writes an answer to each of {{batch}}, and the reward model scores each one. Then words in answers that did better than expected become more likely, and words in those that did worse become less so.

"Than expected" needs a guess for each prompt. A second model in training makes it, the *value model*. It starts as a copy of the reward model, and its guesses get better as the run goes.

{{figure: one-round}}

In round 1 the policy answers the oven question with "Hold the clock button...". The value model expected 0.4, and the score is 1.1, so its words are pushed up. The chance of starting with "Hold" goes from 20 to 23 in 100.

The policy learns from a batch in two halves, so by the second half it has already moved a little. That's why each push has a limit. Once a word is a fifth more or less likely than when it was written, it gets no further push that round.

This is **PPO**: training that makes better-than-expected answers more likely, with a limit on each push. The next round starts with the new policy, and fresh answers.

| Option | Verdict |
|---|---|
| Push up every answer by its score | Works at a cost: it learns, but slowly, since a poor answer to an easy prompt still scores well |
| Keep the best answers and copy them | Works at a cost: a fair first version, but it learns nothing from the poor ones |
| Train straight on the pairs, with no loop | Works at a cost: far cheaper and a good first try, but it only learns from answers already written |
| Push by how much better than expected | Our pick |

The loop earns its price because the policy hears about its own mistakes. Go deeper compares it with the third option.

The cost: the policy now chases the score wherever it leads. By round 40 of a first try, the answer to the oven question is "Checked. Checked. Checked." It scores 3.8, the highest so far.

## Step 4: Charge an answer for straying from the start {#leash}

"Checked. Checked. Checked." scores 3.8, and the useful answer still 1.1. No person ever saw an answer like that, so the reward model never learned that it's bad.

> Think first: The highest score went to nonsense. What do you change so that it loses?

{{figure: two-answers@score}}

Blocking repeated words would stop this trick only. Anything the reward model has never seen may score high.

So hold the policy near where it started, since that's where the score can be trusted. We keep one more copy of the starting model, frozen, called the *reference*. For every word of an answer, we compare how likely the policy and the reference find it.

Added up over the answer, on a log scale, that is its *drift*. Zero means the reference would write it just as readily. Every point more means the policy is nearly 3 times as likely to write it as the reference is.

The reward becomes the score, less the drift times a strength. This is the **KL penalty**: a charge on an answer for how unlike the starting model it is.

{{figure: two-answers}}

Take a strength of 0.05. The useful answer has a drift of 6, so it is charged 0.3 and keeps 0.8. The nonsense has a drift of 90, so it is charged 4.5 and ends at -0.7. It now loses.

What should the strength be? The right one changes with the prompts and the reward model, and each guess at it costs a run. So we set a target instead: an average drift of 6 points an answer. After each round, a small controller raises the strength if the drift is above the target, and lowers it if it's below.

The cost is a fourth model to hold, and to run on every answer. And a tight leash blocks real gains, since a better answer is also charged when it's unlike the reference.

The loop is right on paper. It has four models of {{params}}, and so far nowhere to run.

## Step 5: Spread the learners, gather the writer {#spread}

A model that only answers needs just its weights, at 2 bytes each: {{model_weights}}. One that learns adds 2 bytes for gradients, which say how to change each weight. Its **optimizer state**, a finer copy of the weights and two running averages, takes 12 more. That makes 16 bytes a weight, eight times as much: {{learner_bytes}}.

> Think first: Four models of the same size, but two of them learn. What does each take, and where do they go?

{{figure: four-models@sizes}}

The policy and the value model learn. The reward model and the reference are frozen. The four take {{four_models}}, and one machine holds {{machine_memory}}.

With room to work in, {{least_machines}} are the least that hold them. We take eight, for the time: training a round is a quarter shorter, for about the same money. We cut the models into thin slices, one for each accelerator, and call this group the *trainer*. Each accelerator holds {{trainer_held}} of its {{acc_memory}}, working space included.

Training is happy with slices. Each accelerator fetches a layer over its link as it needs it, and one pass covers its whole part of the batch.

Writing isn't. Every new word needs a pass over all the weights, so each word would fetch the whole policy again. A round's writing would take {{gather_min}}.

So before it writes, each machine gathers one whole copy of the policy, in the room that training just gave back. The eight copies share the prompts, each writing many answers at once.

{{figure: four-models}}

A round now takes {{round_turn_s}}: first the writing and the scoring, then training for {{train_s}}.

The fetching isn't free. It keeps each accelerator's link busy for {{fetch_s}} of that training. The next layer arrives while this one is worked on, so it hides under the sums. With ten machines the sums would be shorter than the fetching, so more machines soon stop helping.

Learning in four smaller parts would need nearly twice the fetching, so the batch is learned in two halves.

The cost: everything takes its turn, and the links have little room left. Training is less than two thirds of each round. For the rest nothing learns, and the run takes hours longer than it needs to.

## Step 6: Write the next round while training this one {#overlap}

A round takes {{round_turn_s}}, so a whole run takes {{run_turn_h}}. Started at 9:00, it ends at three in the afternoon, too late for a second try.

> Think first: The trainer waits while answers are written. What could happen at the same time, and what does that do to the answers it learns from?

{{figure: round-clock@in-turn}}

Move writing and scoring to machines of their own, and do them beside training. One machine, the *writer*, holds a whole copy of the policy. It writes the answers for the next round while the trainer learns from this one. When the trainer is done, it sends the new weights over, slice by slice, in {{sync_s}}.

{{figure: round-clock}}

Writing takes {{write_s}}, a little less than training. So a round is {{round_s}}, and a run {{run_h}}. With a trainer of {{least_machines}} it would be {{run_least_h}}, and miss lunch.

One writer is enough, since a second would only wait for training. A whole batch of answers shares each pass over the weights.

While it writes, a model keeps some memory for every token so far. At the average length that comes to {{writer_cache}}, and it fits beside the policy. If far more answers run long, the writer holds some prompts back until others end, and that round is slower.

The price of all this is age. In round 41 the trainer turns version 40 into 41. It learns from batch 41, which version 39 wrote. Meanwhile the writer, holding version 40, writes batch 42.

Training on answers that an older version of the model wrote is called **off-policy**. PPO can correct for a small gap, since it already compares how likely a word is now with how likely it was when written. But it has to know which version wrote the batch.

So each finished answer is scored, and the batch goes into an answers store with its writer's version on it. The trainer keeps that version's weights and works out the old chances itself. After the first round, it refuses a batch that isn't exactly one version old.

The cost: more machines for each run, held for less time, so it's about the same money as doing everything in turn. If a send fails and the writer goes on with old weights, the check catches it, and that batch is written again.

Scoring now needs machines too: {{own_score_acc}} for each run, holding the reward model and the reference. They are busy {{own_score_busy}} of the time.

## Step 7: Let runs share the machines that score {#pool}

Answers can only be scored once they end, so a run's scoring comes late in each round. Its {{own_score_acc}} sit idle for the rest, about half the time. There are {{runs}} at once, and most use the same reward model and the same reference.

> Think first: Every run has its own scoring machines, idle about half the time, and most hold the same two models. What do you change?

{{figure: scoring@own}}

The frozen models never change, so one copy can serve every run. The policy and the value model can't be shared, since each run changes its own.

Put the frozen ones in a **scoring pool**: machines that hold the frozen models and score answers for every run. Each machine holds a few of them, by version. Runs are out of step, so one is scoring while another writes. The pool is kept about {{pool_busy}} busy, and gains machines for a version when its queue grows.

{{figure: scoring}}

Run 7's share of the pool is {{pool_per_run}}, against {{own_score_acc}} of its own. Over all the runs that saves {{pool_saved_cost}}. A run now takes {{run_acc}} in all, and costs {{run_cost}}.

Sharing needs a rule for whose turn it is. Runs take turns by a slice of tokens each, not an answer each, since one answer can be many times another. And each run may have only so much waiting, enough for its own burst. So one run's large batch can't make the others wait for all of it.

Each request is named by its run, round and answer. If a machine dies, the request is sent again, and a score that arrives twice is kept once.

| Option | Verdict |
|---|---|
| Scoring machines for each run | Works at a cost: nobody can slow you down, but they are busy only {{own_score_busy}} of the time |
| The frozen models on the writer's machine | Works at a cost: no new machines, but they leave room for only part of a batch, and scoring slows the writing |
| One pool, with turns counted in tokens | Our pick |

The cost: when many runs score at once, the pool fills, and their rounds get a few seconds longer. A reward model that only one run uses saves nothing here.

The Home team's prompts come from its customers. They now sit on the same machines as the Travel team's.

## Step 8: Stamp everything a run makes with its owner {#owner}

A run's prompts, answers and weights hold text from one team's customers. No other team may read it, and we have to be able to show that. The runs also cost {{fleet_hour_cost}} together, and the bill says only "training".

> Think first: Thirty runs from several teams share the machines and the stores. How do you keep each team's text to that team, and how do you show it?

Yrsa starts a run through one API, naming a starting model, a reward model, a prompt set and settings. The API stamps the run with its owner. Everything the run makes carries that stamp: each batch, each save, each model, each hour of an accelerator.

Two things read the stamp. The first is the run's key. It opens Home's prompt sets and this run's own answers, saves and models, and nothing else. This is **tenant isolation**: keeping each team's text where only that team can read it.

{{figure: owner-stamp}}

Say a wrong path in Travel's settings asks for Run 7's batch 41. The stamp says Home and the key says Travel. So it's refused, and the refusal is written down.

The pool keeps no text once a score is sent, and shares nothing between runs but the frozen models. A reward model that every team uses learns only from prompts every team may use. One trained on Home's own prompts is stamped Home, and only Home's runs may call it.

Picks are stamped too. A customer's prompt is shown to the people who pick only if that customer agreed, and with names and private details taken out.

To show that the walls hold, a small test team runs all the time with a secret marker in its prompts. A watcher searches every other team's stores for it. It runs inside each store and can answer only "found" or "not found", so it opens no new door. It also tries each run's key where it should be refused.

The second reader is the bill. Every accelerator hour is written down against the run's stamp, and so is the pool's time, by the tokens it scored. Home has {{team_left}} left this month. That is {{runs_fit}} at {{run_cost}} each, and the API says so before any machine is used.

The cost: a team that keeps its prompts to itself also pays for its own reward model, and for the machines that hold it. And the marker finds a leak that moves text, but can't prove there is none. The keys are what prevent it.

Run 7 is running, and paid for. At 10:11, in round 92, one of its machines dies.

## Step 9: Save what a run needs to carry on {#resume}

Run 7 has been going for 71 minutes, and its trainer has just lost a slice of both learners. It won't be the last time. Somewhere, a machine fails about every {{fleet_fail_h}}. And about once a day the scheduler takes some back for urgent work.

> Think first: The trainer loses a machine in round 92. What must have been saved for this to be the same run afterwards?

Every {{save_every}}, we save what can't be made again. That is a **checkpoint**: a save of all that a run needs to carry on after a failure. It holds both learners with their running averages, and the last version's weights, which the trainer needs to work out the old chances. That is {{save_bytes}} in all. Beside it go the leash's strength and the round.

The frozen models are only named, since the store has them. The scored batches stay in the answers store until the next save is complete.

{{figure: rounds-kept@lost}}

Saving hardly stops the run. Accelerators copy their slices to their machine's own memory, which pauses training for {{pause_s}}. The machines write them out while training goes on. A list of the pieces is written last, and a save without its list doesn't count.

The controller from step 4 now looks after the whole run, not only the charge. It keeps the eight machines that still work, and asks the scheduler for one more. If none comes in ten minutes, it gives them back and waits for nine at once, since part of a run only waits and pays.

Then it loads the save from round 80, which takes {{save_write_s}}, and trains again on the kept batches, in order.

{{figure: rounds-kept}}

Those twelve rounds take {{replay_min}}. Nothing is written or scored again, except batch 93, which was half written. The controller also raises the run's *try number*. Anything a machine from the old try still sends is refused.

Later the Travel team needs machines, and Run 7 gets {{notice_s}} of notice. It finishes its round and saves in {{notice_need_s}}, so it loses nothing.

The store takes several saves at once. If too many runs are sent away together, a save may not finish in time. Then the run carries on later from the last complete save and the kept batches.

| Option | Verdict |
|---|---|
| Save the policy's weights now and then | Breaks: the value model, the averages and the strength are gone, so it's a new run |
| Save all four models, and write the lost rounds again | Works at a cost: it pays for the writing twice and gets different answers, so it's no longer the same run |
| Save both learners, and keep the batches | Our pick |

The cost: a failure means up to {{save_gap_min}} of training again, plus the wait for machines. Saving more often would lose less, and write more to a store that all the runs share.

Run 7 is back. Every {{save_every}} we take a *reading*, a look at how it's doing, and its score climbs each time. By round 180 it's higher than ever. Yrsa reads the answer about the oven.

## Step 10: Ask a judge the run never learned from {#judge}

The answer ends: "I've checked each step." At round 180, 71 in 100 of the run's answers end that way, against fewer than 1 in 100 at the start. It's false, since nobody checked anything. And the average score, before the charge, went from 1.4 to 1.9 since round 120.

{{figure: readings@score}}

> Think first: The score has gone up at every reading. What would convince you that the answers got better, or show you that they didn't?

This is **reward hacking**: the model finds what the score pays for, and people don't want it. A few careful answers in the picks ended with that line, and they usually won. So the reward model learned to like it.

The score can't show this, because the score is what was fooled. New prompts don't help, since the reward model likes the line there too.

So ask someone else. We train a second reward model, the *judge*, on the pile we locked away in step 2: other prompts, and answers from other models. The run never learns from it.

It starts from a different model, not from Perrin, so it's less likely to share the reward model's blind spots. It passes the same test, on kept-back pairs that include some of Perrin's own answers. And it lives in the pool.

Each round the writer adds a few prompts the run never trains on. Over {{save_every}} that makes {{heldout}}. The judge compares each with the starting model's answer to the same prompt, and we count how often the new one wins. So a reading is about all the versions since the last one, not one save.

{{figure: readings}}

Now the rule. The run stops if the wins fall more than {{reading_margin}} below the best reading, two readings in a row. Its candidate is the policy saved at the best reading. The store keeps that one and the newest complete save, and deletes the rest.

Here the best is 63, at round 120. Round 140 is lower, but by less than luck allows. Rounds 160 and 180 are both too low. So the run stops at round 180, which gives back {{stop_saves}}, and the candidate is from round 120.

Why two in a row? One reading can be low by luck. The margin is three times the usual spread between two readings.

And why did the leash let the line through? The controller holds only the average drift. The line adds about 5 points to each answer that has it, so by round 180 it uses up more than half of the 6 we allow.

So the controller raised the strength, from 0.05 to 0.08, and the policy gave up other changes to keep the line. At 0.08 the line is charged 0.4, and the reward model gives 0.6 for it. Only above 0.12 would it stop being worth it, and by then many good changes are blocked too.

If the score rises while the wins fall, the reward model is what failed. People are shown answers it was fooled by, to prompts every team may use. Those pairs go into its next version.

The cost is one more model to train, and a stop two readings late. A fall smaller than the margin usually goes unseen. And the judge learned from people too, so a habit that fools all of us can fool both.

The candidate wins 63 in 100, says a model. The release team wants to hear it from people.

## Step 11: Let people choose before it is released {#people}

Everything so far was judged by models trained on people's picks. A release needs evidence that people prefer the candidate to the live Perrin, which Run 7 started from. And it must not have got worse at anything else.

> Think first: The judge likes the candidate. What does the release team need to see before customers get it?

The first is a **side-by-side test**: people choose between two models' answers without knowing whose is whose. They see {{verdict_pairs}} that no model in this story has seen, in random order. They mark false claims as well.

{{figure: last-test}}

The candidate must win more than half by more than luck, which is {{verdict_margin}} here. People pick it 825 times, 55 in 100. Take off the luck, and it's still above half.

The judge had said 63: right about the direction, too kind about the size. That same judge chose the best save, so its number flatters.

The second is a fixed set of tests, with known answers, for what the run didn't practise: facts, sums, following instructions, and turning down what it should. Each has a fall it may not pass, and enough questions that such a fall can't be luck.

False claims have a limit too: at most 5 answers in 100, counted from people's marks. For round 120 they marked 4 in 100, most of them the false line, so it passes. Round 180 would not have.

Both results go in a report, with the run, its settings, its picks and its readings. The release team decides on it. Either way, the new picks go back to be cleaned. They are about the answers Perrin writes today, as the next reward model needs.

The cost: a verdict takes days and {{verdict_cost}}, about as much as two runs. So only the few candidates that the judge likes get one. Try many against the same line and one will pass by luck, so each test gets fresh prompts.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, one round, once the run is going.

{{figure: flow-round}}

And a whole run, from its start to the final test.

{{figure: flow-run}}

Four stores hold what must last. The stamp from step 8 decides who may read each.

{{figure: stores}}

## In the interview {#interview}

Say early that the model writes its own training data, and that the score is only a stand-in for people. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the model, the picks, the machines, how many runs, what must be shown |
| 12 | Steps 1 to 4: the score, clean picks, one round, the charge for straying |
| 11 | Steps 5 to 7: four models in memory, writing beside training, the shared pool |
| 8 | Steps 8 and 9: the owner's stamp, saving and resuming |
| 9 | Steps 10 and 11: the judge, the stop rule, the test with people |

Count the memory of the four models on the board. Counting each by its weights gives a plan several times too small.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one person picking between two answers, and followed the run that learns from it.

1. Too many answers for people to score: train a reward model on their picks.
2. Picks with faults: clean them, and keep whole groups of prompts back to test on.
3. A score that changes nothing: write, score and learn, a round at a time.
4. Nonsense with the highest score: charge an answer for straying from the start.
5. Four models too big for a machine: slices to train, a whole copy to write.
6. A trainer that waits: write the next round beside it, one version old.
7. Scoring machines idle half the time: share the frozen models between runs.
8. One team's text beside another's: a stamp on everything, read by the key and the bill.
9. A machine lost mid-run: save both learners, keep the batches, and train on them again.
10. A score that rises while answers get worse: ask a judge the run never learned from.
11. A judge that is still a model: let people choose before the release.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Learning from the pairs directly {#without-loop}

**DPO** trains a model straight on the pairs, with no scores and no new answers. For each pair, it makes the picked answer more likely and the other one less so. A reference still holds it near the start.

{{figure: two-routes}}

So there is one learner in place of two, and no writer and no pool. One pass over the pairs costs about {{direct_cost}}, against {{run_cost}} for a run.

What it can't do is learn from its own mistakes. The answers in the pairs came from the starting model. Once the policy has moved, they say little about what it writes now, so its gains stop sooner. We compare each run with it.

There's a way between the two. Write several answers to each prompt, and set each against their average. That drops the value model, and pays for it in more writing.

### When answers get four times longer {#longer}

If answers grow to four times their length, a round holds two and a half times the tokens, so training takes that much longer. Writing grows faster.

The writer's memory no longer holds a whole batch, so it writes in two parts. Each part ends with a slow tail, when only a few long answers are left. Now writing takes longer than training and sets the pace.

A second writer pays at last: each takes half the batch, and training is the slow part again. The other way is to start the next batch's prompts while the last long answers finish, which hides the slow tails. Those answers are then two versions old, so the trainer keeps a second old version and corrects a wider gap.

The pool gets two and a half times the work a round. The API works all this out from the settings, and says what the run needs and costs before it takes it.

### When nothing has crashed, but something is wrong {#quiet-faults}

Some faults don't stop anything. The first is a bad number: in round 136 the measure that training pushes down jumps, or is no longer a number at all.

{{figure: same-batch}}

The controller goes back to the last save, and trains on the same batches on other machines. If the jump comes back at the same batch, the batch is the cause. It's set aside, and the run's record says so. If it doesn't, a chip was bad, and its machine is taken out.

The second is a slow accelerator. Every training step waits for the slowest, so the whole run slows with it. The time each one takes for a step shows which. Moving the run costs a few minutes, so it pays early in a run.

The third is a step that hangs. A timer ends it after three times its usual length, and the run resumes as after a crash.

### Asking people about the answers it writes now {#fresh-pairs}

The first pairs came from the starting model, and the policy has moved. So between runs, people are asked about its newest answers, on prompts every team may use.

Which ones? First, those where the reward model and the judge disagree most. Then pairs that differ in one thing, such as the same answer with and without "I've checked each step". Those teach the reward model what it had wrong.

A new version is tested on old and new held-out pairs. If it's better on the new ones and worse on the old, it has forgotten something. Runs that are going keep the version they started with, since a score that changes halfway can't be compared.

### How much of a reading is luck, and flat runs {#luck}

A run has fifteen readings. Take one that is neither better nor worse than its start. If a single low reading could stop it, that would happen to about one such run in ten. With two in a row it's under one in a hundred, if readings are independent.

A run whose best hasn't moved for many readings ends too, since it's paying for nothing.

One more trap: judges tend to like long answers. So the wins are also counted among pairs of similar length. If the wins rise and that count doesn't, the answers only got longer.

### Everyone moves to a new reward model at once {#rush}

A new reward model is out, and on Monday every team starts runs on it. Its machines in the pool fill, while the old version's sit idle.

Turns counted in tokens keep it fair, so every run slows a little and none is stuck. The pool moves machines to the new version within minutes, since it only loads weights. A run's page shows the time it spent waiting for scores, so its owner can see why it was slow.

### Where the money of a run goes {#bill}

The trainer is most of the {{run_cost}}. So the savings that count are fewer rounds and earlier stops, not a leaner pool.

Try settings on a small model first. Then start a few runs on the full one, and after two or three readings give the rest of the budget to the best.

The bill is also split by outcome: finished, stopped, failed. And people's picks cost more than the machines of many runs, so a pair worth asking about is worth choosing well.

### When the pool or the controller is down {#parts-down}

If the pool is down, batches can't be completed. Runs finish what they have and wait. No answer is ever trained on without its score.

If the controller restarts, it reads the round and the try number from the run's record, and carries on. Meanwhile the trainer waits at the end of its round.

If the writer dies, a new one gets the weights from the trainer, and one batch is written again. If the answers store loses a batch, a resume trains up to it and writes the rest again. That is no longer quite the same run, so its record notes where it forked.
