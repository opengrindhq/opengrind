## The question {#question}

Small data science teams want one automated path from raw data to a model that serves predictions. Today they run each step by hand. Build a system where a run pulls data, prepares features, trains, evaluates and publishes a model. A failed step must be retried without redoing the ones before it. A model goes live only when it beats the current one. And every run can be repeated later.

{{figure: question}}

We'll follow one team. A marketplace has a model that reads each customer's message and picks the help desk that should answer. The live version is v12. Maya and Omar look after it.

Every midnight a run trains a new model on the last {{window_days}} of messages. Monday's run starts as Monday ends, and its model is due at 6:00. This one won't go smoothly. On Tuesday Maya will rerun it with changes of her own, and one of her models will go live.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who uses it, and how often does it run? | A dozen small teams with {{pipelines}}, one model each. Each runs every midnight. By day people rerun them to try changes, about {{reruns_per_pipeline}} each. |
| How big are the data and the model? | Each pipeline gets {{new_gb_day}} of new data a day. The model is small, {{params}}, and trains on one machine of {{accels}}. |
| What machines do we get? | A shared pool of cheap machines at {{cheap_usd}}. Each is taken back about every {{taken_back_h}}, on average. Steady ones are never taken back, and cost {{steady_usd}}. |
| What does it mean to beat the current model? | More messages sent to the right desk, by enough that it isn't luck. Otherwise the current one stays. Most nights it stays. |
| Is there a deadline? | Yes, 6:00. When customers start writing about something new, that night's model is the one that wins, and we want it before the morning. |
| How long must a run be repeatable? | {{keep_days}}. A team must be able to make a model again from the same inputs, or with one thing changed. |
| Is serving part of this? | No. A model server exists. It loads whichever version the model registry names as current. |

Two words first. An **accelerator** is a chip built for a model's sums, such as a GPU. The **model registry** is the list of a model's versions, which names the one that is live.

So a team defines a run as steps, and starts it each night or by hand. A failed step is retried alone. A rerun skips the work that nothing has changed, and only that. A model is published only when it beats the current one. Every run is tracked, and one team's data stays out of another team's steps.

How well? The night's model is ready by 6:00, even when a machine is lost. A rerun that changes only the scoring answers within the hour.

We leave out rolling a new version out to customers a few at a time, training one model across several machines, and searching for the best settings automatically.

## The numbers that matter {#numbers}

Three numbers shape this design.

**{{full_run_h}} for a whole run.** From midnight, that fits before 6:00 once. It doesn't fit twice.

**{{train_h}} of it is training.** So training is the step worth saving part-way, and the step worth skipping when we can.

**{{runs_hit}} a night lose a machine.** That's out of {{pipelines}}. Losing a machine is an ordinary night, so retrying belongs in the design and not in somebody's morning.

{{all-numbers}}

## Step 1: Cut the night's script into steps {#graph}

Today one script does everything. On Monday night its machine is taken back at 3:20, deep in training, and everything it had made is gone. A whole run takes {{full_run_h}}. Started again from the top, this one has a score at 7:38, and the deadline was 6:00. It isn't bad luck, either: on an average night {{runs_hit}} lose a machine.

{{figure: night@script}}

> Think first: The script dies at 3:20, most of the way through. What has to change so the first hours aren't lost?

Cut the script into steps: pull the data, build the features, train, score, publish. The features are the messages turned into the numbers a model reads. A step reads and writes only files in a shared store. It never uses another step's memory or disk, so what it made outlives its machine.

Each step says four things: what it reads, what it writes, its settings, and the machine it needs. Training needs one with {{accels}}. Maya's team writes five short functions and a list beside them. Here is one entry.

```text
step:     train
reads:    features
writes:   model
settings: learning rate 0.001
machine:  one, with 4 accelerators
```

The names join the steps. Train reads "features", so it comes after the step that writes them. Nobody types an order.

{{figure: step-list}}

The result is a **directed acyclic graph**, or DAG: steps joined by what they read and write, with no loops. A **step runner** starts a step once everything it reads is ready. It writes each step's state to a small database, the **run store**. If the runner restarts, it reads the run store and carries on.

Why not start each step at a fixed hour? When features run late, training would start on last night's files, and nothing would notice.

Two rules for now. Each run scores its model on the last day it pulled, kept out of training, and compares that with the score on v12's record. And one customer in a hundred is never trained on. Step 8 says what they are for.

The cost is that every hand-over goes through the store, written once and read again. Teams must also name everything a step reads.

When training is lost at 3:20, the features finished at 1:24 are still in the store. So the runner starts a step once the one before it is "done". Nobody has said what done means.

## Step 2: Count a step done only when its files are all in {#commit}

Another night, the features machine is taken back after 60 of its 100 files. Those 60 sit in the store under the right name. Training could start on them, and nothing would look wrong.

{{figure: half@no-list}}

> Think first: The features step wrote 60 of its 100 files and vanished. How does training know not to start?

A folder in the store says a step began, not that it ended. So make finishing one single write, and do it last. The order is fixed:

1. The step writes its files, in a folder of its own for this try.
2. It writes a **manifest**: the list of its files, each with its size and a hash. A hash is a short fingerprint worked out from a file's bytes.
3. It reports to the runner. The runner checks the list against the store and marks the step done, together with the list's name. That is one transaction in the run store: both are written, or neither is.

{{figure: half}}

Files with no done mark don't exist, as far as any other step is concerned. The list is itself named by its hash. So the same files always give the same name, and one changed byte gives another.

Now lose the machine at each point. After file 60, there is no list and no mark, so training doesn't start. The next try writes all 100 files in its own folder. After the list but before the mark, the step simply runs again.

That last case is the cost: complete files are made again. Folders without a mark take up space too, so a sweep deletes them after a week.

A step is now done or it isn't. But a machine that is taken back can't say so. Who notices, and who tries again?

## Step 3: Give each try a number and a time limit {#retry}

At 3:20 Monday's training machine goes quiet. No error arrives, because nothing is left to send one. The run store still says "training", and would say so all night.

{{figure: two-attempts@quiet}}

> Think first: The training machine went quiet. How does the runner find out, and what if that machine comes back?

Make every try prove it is alive. Each try of a step is an **attempt**, with its own number. An attempt holds a **lease**: a claim on the step that runs out unless its machine keeps renewing it. Ours lasts a minute, and the machine renews it every few seconds.

When the lease runs out, the runner starts the next attempt on a new machine, for that step alone. The steps before it are done, so nobody touches them. Noticing, finding a machine and loading take {{restart_min}}. So attempt 2 is training by 3:25, on the features made at 1:24.

The old machine may only have been cut off from the network. At 3:40 it reconnects and reports. So the runner takes results only from the newest attempt, and checks that number in the same transaction that marks the step done. Attempt 1 is refused, and told to stop.

{{figure: two-attempts}}

Could we start a second try and take whichever finishes first? The result would be safe, since done is set once. But it doesn't say when to start the second try, and we'd pay for both to the end.

Not every failure deserves a retry. A lost machine is retried, up to five times. An error from the team's own code stops the run and tells them, because the same code on the same input fails again.

The cost is that a machine that was only slow gets replaced, and its work is thrown away. A shorter lease notices sooner and does this more often.

Attempt 2 starts training from the beginning at 3:25, and its score arrives at 6:15. That beats 7:38, and it is still too late.

{{figure: night@step-retry}}

## Step 4: Save the training as it goes {#checkpoint}

Training takes {{train_h}}. One that starts over must do so {{last_start_h}} before the deadline to be scored in time, so by about 3:00. Monday's was lost at 3:20.

> Think first: Training was three quarters done when its machine went. What must have been saved for attempt 2 to carry on?

Every few minutes, save everything the training needs to carry on. That is a **checkpoint**. The model's weights, its learned numbers, are only the first part of it.

{{figure: saved-state}}

The optimizer is the part that turns errors into updates. It keeps running averages of recent updates, and without them the next ones are the wrong size. Without the place in the shuffled data, some messages are seen twice and others never.

A save is written like any other output: the files, then the list. It counts once the runner records it for the newest attempt. The next attempt loads the last one recorded.

How often should we save? Saving often spends time writing, and saving rarely loses more each time a machine goes. The best gap balances the two. It is the square root of twice the time to write one save, times the time between losses. Here that is about {{save_gap_min}}, and writing takes {{save_share}} of the training.

{{figure: night}}

The last save before 3:20 is a few minutes old. Attempt 2 loads it at 3:25, trains the last quarter and ends at 4:07. The score is in at 4:25, ten minutes later than on a quiet night. That leaves over an hour and a half, enough for several more losses.

| Option for one training | Verdict |
|---|---|
| Steady machines, never taken back | Works at a cost: {{steady_train_usd}}, about twice the price, and a crash still starts over |
| Cheap machines, starting over when lost | Breaks: {{restart_train_usd}} on average, and one lost late misses 6:00 |
| Cheap machines, going on from the last save | Our pick: {{cheap_train_usd}} on average, and a loss costs minutes |

The cost is that somebody must save every part of the state. And accelerators add numbers in no fixed order, so the finished model isn't bit for bit the one an unbroken training would give. Step 12 comes back to that.

Monday's model is scored before dawn. It isn't better than v12, so v12 stays. At 10:00 on Tuesday, Maya wants to rerun it with one setting changed.

## Step 5: Freeze the data the run read {#snapshot}

Maya lowers the learning rate, how big a step each update takes, and reruns Monday's run. But since midnight the support team has corrected Saturday's labels, the desk each message should have gone to. If her rerun reads the last {{window_days}} again, two things have changed. She can't tell which one moved the score.

{{figure: two-lists@live}}

> Think first: Maya reruns Monday's run at 10:00 on Tuesday. What data should it read, and how is that data still there?

Let one step read the live tables, and only once in a run. It waits until the source marks the day complete. It copies that day's files into our store, and writes a **snapshot**: a fixed list of the exact files the run reads, each with its hash. This replaces the pull step. Every later step reads the snapshot, never the live tables.

Maya's rerun has no list of its own. It names Monday's run as its parent, and reads Monday's list.

{{figure: two-lists}}

Files are never changed once written. The corrected Saturday is a new file beside the old one, and Monday's list still points at the old one. The next midnight, Tuesday's own run writes a new list. It drops the oldest day, adds Tuesday, and points at the corrected Saturday.

| Option | Verdict |
|---|---|
| Read the live tables with the same dates | Breaks: a past day can be corrected, so the same dates give different rows |
| Copy all {{window_days}} for every run | Works at a cost: all but one of those days is already stored |
| Store each day once, and list the files | Our pick: {{new_gb_day}} a night |

The cost is that our store now holds its own copy of the source. A file can go only when no kept snapshot lists it.

Maya's rerun now reads the right data. But it builds the very same features again before it trains.

## Step 6: Name each step's work by what went into it {#reuse}

Omar has it worse. He changes only how a model is scored, which takes {{score_min}} to run. With every step after the snapshot run again, he waits {{rerun_all_h}}.

> Think first: Maya lowers the learning rate. How does the runner know the features can be kept and the training can't?

Before a step runs, the runner works out its **cache key**: one hash of everything that can change its output. That is the names of its input lists, its own code, its settings, and the exact software image it runs in. An image is the packed set of programs and libraries, and it has a hash too.

{{figure: key-parts}}

If a done step of an earlier run has the same key, take its files and skip the work. If anything differs, run it.

A step that made something different gives its output a new name. That name is part of the next step's key, so a change travels down exactly as far as it matters. Here are three reruns.

{{figure: three-reruns}}

Maya's lower learning rate keeps the features, then trains and scores in {{retrain_h}}. Omar's new scoring code runs only the scoring. When he fixes a bug in the features code, the key differs from there on, so everything after the snapshot runs.

| Option | Verdict |
|---|---|
| Run every step every time | Works at a cost: always right, and every small question costs hours |
| Skip a step whose name and settings match | Breaks: Omar fixes the features code, no setting changes, and training gets the old, wrong features |
| Skip a step only when the key of everything it reads matches | Our pick |

Two steps are never skipped this way. The snapshot step must look at the live tables to know what is there. And publish does something in the world, so there's no file to take in its place.

The cost is waste, never a wrong answer. A shared helper file is part of every step's key, so changing a comment in it reruns everything.

One weakness is left. The key is only as good as the list of what a step reads, and a step can still read something it never listed.

## Step 7: Let a step reach only what it listed {#declared}

Omar's features step also downloads the list of help desks from a shared drive, and nobody listed it. One day a desk is added. No key changes, so the old features are used again. The same open door lets a step of the Fraud team read customers' messages.

{{figure: doors@open}}

> Think first: A step reads a file it never listed. What goes wrong later, and how do we make it go wrong now?

Close every door, and open only the ones on the list. Each attempt runs in a sealed container, a box around one program, on a machine no other team is using at that moment. Its only way out is to the store and the runner.

To open a file, it needs a **scoped credential**: a pass that opens only what its step listed, and its own output folder. The runner's pass issuer gives it out with the lease. It lasts an hour, and is renewed only while the lease is.

{{figure: doors}}

A read of anything else fails at once, and names the file. So Omar's features step stops on its first run with "desks file: not listed". He makes the desk list one more table that the snapshot step copies. Now a new desk gives a new file, a new key and new features.

The same pass keeps the teams apart. A step can list only its own team's files, and the runner looks for matching keys only among that team's runs. The machine is wiped before another team gets it.

How would you show that it holds? Every night a test step tries to read another team's files, and must be refused. The store's log says which attempt opened each file.

| Option | Verdict |
|---|---|
| Ask teams to list every input | Breaks: people forget, and nothing fails when they do |
| A separate store and pool for each team | Works at a cost: it keeps teams apart, but misses the forgotten input, and a dozen small pools sit idle by turns |
| A pass for each attempt that opens only what it listed | Our pick |

The cost is no quick downloads inside a step. Anything from outside has to come in through the snapshot.

Every rerun can now be trusted. Maya's first one finishes, and its score is higher than the one on v12's record.

## Step 8: Test both models on the same messages {#same-test}

v12's record says 91.2% right, scored on the day it was made, weeks ago. Maya's model scores 91.5% on Monday's messages. Monday may simply have been an easier day.

{{figure: two-tests@own}}

> Think first: v12's score is weeks old and Maya's is from Monday. How do you compare them fairly?

Give both the same test. That test is the **held-out set**: messages no model has trained on, used only to test. These are the customers we left out of training in step 1, one in a hundred, picked by a hash of the customer's id.

We hold out whole customers, not single messages. A customer often writes several times about one problem, so a message picked at random would look much like one the model learned from. With this test, Monday no longer has to be kept out of training either.

A new step takes {{test_size}} of theirs from the last four weeks of the snapshot. It keeps them raw: the messages as written, the customer's earlier ones, and the desk that solved each. No features code touches this set. So a change to the features doesn't change the test.

Then how does a model read raw messages? Each model is kept with the features code it was trained on. Scoring turns the raw messages into features with that model's own code, then asks the model.

{{figure: two-tests}}

On this test v12 gets 91.41% right, and Maya's model 91.50%. Most of the gap between the two records was the day.

The runner looks up which version is current when the comparison starts, and records it as an input. For each model we keep every answer, right or wrong, and not only the total. Scoring v12 is a step with a key like any other. So the next rerun on this snapshot finds its answers already there, even when the features code has changed.

A published version carries its features code too. The model server builds features with that same code, so a new feature reaches customers the way it was tested.

The cost is that one customer in a hundred never helps to train. And v12 is scored again for each new snapshot, though side by side with the new model.

What's left between the two is 180 messages. Is that better, or lucky?

## Step 9: Ask for more than luck {#luck}

Maya's first model gets 180 more right than v12, out of {{test_size}}. Two equally good models would differ by up to {{luck_bar}} here, 19 times in 20. So 180 proves nothing.

> Think first: Maya's model gets 180 more right out of 200,000. Would you publish it?

Where does that bar come from? Look only at the messages where exactly one of the two models is right. Everywhere else they tie. Here {{splits}} split them.

{{figure: splits}}

If the models were equally good, each split would be a coin toss. The lead over many coin tosses usually swings by about the square root of their number, which here is {{swing}}. That is the **standard error**: how far a result usually swings by luck alone. A lead of more than twice that is rarely luck.

So a step called compare sets the rule. The new model is published only when it leads by more than twice the standard error, worked out from this comparison's own splits. Otherwise v12 stays. The verdict and its counts are kept with the run.

{{figure: bar}}

Maya's first model wins 8,090 of the splits and loses 7,910. Its lead is under the bar, so v12 stays. In the afternoon she puts the learning rate back, and adds the customer's earlier messages as a feature. That model wins 8,320 and loses 7,680, a lead of 640. It passes.

Why not ask for one percent better, always? That number has nothing to do with this test. It is about eight times the bar here, and would refuse her 640 too.

Is twice enough? For two fixed models that are equally good, the new one passes about once in 40 tries. When it does, little is lost, since it is then about as good. Many tries on one test add up, though, and "Twenty tries, one lucky winner" in Go deeper deals with them.

The cost is that a model that is truly a little better gets refused. Halving the swing, as a share of the test, takes four times the messages.

Maya's second model has earned its place. So, a minute later, has Omar's.

## Step 10: Publish only over the model you beat {#swap}

On Tuesday afternoon Maya's model beats v12 by 640. Omar has added the item's category as a feature, and his beats v12 by 410. He publishes a minute after her. If the last write wins, the worse of the two goes live.

{{figure: two-winners@last-write}}

> Think first: Two runs beat v12 within a minute of each other. Which model should be live, and what makes sure of it?

Say which model was beaten when asking to publish: "make mine current if v12 still is". The registry checks and writes in one step that nothing can come between. This is a **compare-and-swap**: a write that goes through only if the current value is still the one you name.

Checking first and writing after wouldn't do. Both runs could check before either wrote.

{{figure: two-winners}}

Maya's request finds v12 there, and succeeds: her model becomes v13. Omar's finds v13, and is refused. His run then compares again, against v13. Both used Monday's snapshot, so v13's answers on this test are already stored, and the comparison takes seconds. His model gets 230 fewer right. It isn't published, and his run says why.

The publish step can lose its machine too, just after asking. So each request carries its run's id, and the registry keeps its answer under that id. The next attempt asks again and gets the same answer. It accepts a request only for a run whose verdict passed, or one a person has signed for.

The server loads v13 beside v12, then switches. Old versions stay in the registry. If v13 turns out bad, going back is the same request the other way: make v12 current if v13 still is.

The cost is that a refused run has to compare again. If the snapshots differ, it scores the new current model first, and a busy afternoon could send it round more than once.

v13 is live. All winter, nobody thinks about how it was made.

## Step 11: Keep one record for every run {#record}

In March, v13 starts sending refund questions to the wrong desk. Omar has a model file and a score. Neither says which data and code made it, or how that run differed from the forty around it.

> Think first: v13 misbehaves in March. What must have been written down last autumn for Omar to say what made it?

Keep one record for each run, and never edit it. Most of it is already written, because the steps needed it. It holds the snapshot's name, and each step's key with the code, settings and image behind it. Add the random seeds, the machine type, every attempt, the scores, the verdict, and who started the run.

Each output names the step that made it, and each step names what it read. So Omar follows the names back from v13: its training, its features, its snapshot, the raw files. That chain is the model's **lineage**.

{{figure: record}}

The same records answer the question teams ask every day: what is different between these two runs? A page puts them side by side and marks the lines that differ.

{{figure: side-by-side}}

Maya's two reruns share a snapshot and an image. Two inputs differ, the learning rate and the features code. So the second model's gain didn't come from new data. And v13's record tells Omar where to look: in the code that reads a customer's earlier messages.

Notes kept by hand wouldn't do. People write down what they think they changed, and miss a rebuilt image or a corrected Saturday.

What do we keep, and for how long? Snapshots, held-out sets, images, published models and records stay for {{keep_days}}. Features and saves can be made again, so they go {{cache_days}} after their last use. The cost is a store full of things nobody may ever open.

The record says what made v13. Nobody has shown yet that the same inputs make it again.

## Step 12: Make last autumn's model again {#repeat}

Every run must be repeatable for {{keep_days}}. Omar repeats v13's run from the same inputs. The new model gets 110 fewer test messages right. Did the repeat fail?

> Think first: Same data, same code, same settings, and a slightly different model. Is that a failed repeat?

First, what a repeat does. It reads the old snapshot, never the live tables. It runs every step after that again, skipping nothing, and it publishes nothing.

Then say how close it must come. The features must match hash for hash, and so must the held-out set. Training can't. Accelerators add numbers in no fixed order, so the same inputs give slightly different weights each time. Fixing the random seed doesn't change that. The seed fixes the shuffle and the starting weights, not the order of the sums.

So **reproducibility** needs a stated limit: the same result again from the same inputs, within that limit. We measure ours. The team trained one run 20 times over. About two scores in three landed within {{repeat_spread}} of the average. From that, two trainings of the same run differ by at most {{repeat_gap}}, about 19 times in 20.

{{figure: repeat-check}}

Omar's features match the old hashes, and 110 is inside the gap. The run is repeated. Now he can change one thing in it, and trust what he sees.

| Option | Verdict |
|---|---|
| Ask for the same bytes everywhere | Breaks: training adds in no fixed order, so an honest repeat fails |
| Force every training to add in a fixed order | Works at a cost: slower, by how much depends on the model, and still tied to one machine type and one set of libraries |
| Match files exactly, and allow scores the spread that repeats show | Our pick |

The cost is twenty trainings, paid for again whenever the recipe changes a lot. And one repeat inside the gap can't rule out a small mistake. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First a quiet night, end to end.

{{figure: flow-night}}

Then Maya's change, from her rerun to a live model.

{{figure: flow-change}}

And what is kept where.

{{figure: stored}}

If the runner's machine dies, a standby takes over in seconds and reads the run store. Running steps don't notice, because they renew their leases with whichever runner is there. The run store itself is one ordinary database with a copy that can take over. If it is down, nothing is marked done, so nothing new starts, and v12 or v13 goes on serving.

## In the interview {#interview}

Draw the five boxes quickly. Everyone does. The time belongs to what "done", "unchanged", "better" and "the same again" mean. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who runs it, the deadline, the cheap machines, what "beats" means |
| 14 | Steps 1 to 4: steps and files, the done mark, attempts, saving the training |
| 10 | Steps 5 to 7: the frozen data, keys, passes |
| 11 | Steps 8 to 10: one test, the bar, publishing |
| 5 | Steps 11 and 12: the record, and how close a repeat must come |

Work through one lost machine early, with times on it. It shows why each piece is there.

Expect pushes on empty data, on a winner that is worse for some customers, on teams that rerun until something passes, on a midnight with no cheap machines, and on cost. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one run from midnight, and fixed whatever stopped it.

1. A script that starts over: steps that hand files to each other through a store.
2. Files half written: the files, then their list, then one done mark.
3. A machine that goes quiet: numbered attempts, each with a lease.
4. A long training lost near its end: save everything it needs, every few minutes.
5. Data that changes under a rerun: one step reads the live tables, and writes a snapshot.
6. Work done twice: a key from everything a step reads.
7. An input nobody listed: a pass that opens only the list, and keeps teams apart.
8. Scores from different days: both models on the same raw held-out messages.
9. A lead that may be luck: a bar of twice the standard error.
10. Two winners at once: publish only over the model you beat.
11. A model nobody can explain: a record that leads back to the raw files.
12. A repeat that isn't identical: files match exactly, scores within a measured gap.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### When the night's data is wrong {#bad-data}

One night the source sends an empty day, or every label says the same desk. The run would train happily on it.

Put a small check step right after the snapshot. It compares the new day with the last few: how many rows, how many empty values, and the mix of desks. If something is far off, the run stops there and tells the team. That costs minutes, before any training is paid for.

Sometimes the day is never marked complete. The runner waits, and tells the team once there's no time left for a full run before 6:00.

Either way the current model stays, a day older. Customers still get answers from it. The check can also stop a day that is odd but true, such as a sale. A person can look and let the run go on, and the record says who did.

### A winner that is worse for new customers {#groups}

Maya's second model leads by 640 overall. Among new customers, it gets 80 fewer right. They have no earlier messages, so her new feature is empty for them.

{{figure: groups}}

Is 80 real? New customers are {{new_customer_tests}} of the test, so their lead usually swings by only {{new_customer_swing}}. A drop of 80 is over four times that.

So compare can look at ten or so groups that the team names up front. With ten groups at the usual bar, one would raise a false alarm about one time in five. Each group therefore gets a stricter bar, about 2.6 times its swing, which keeps false alarms over all ten near one in twenty.

If a group fails, v12 stays, and the record names the group. A person may still publish, with their name on it. For the story above, Maya's team hadn't named any groups yet, so v13 went live. They add new customers to the list the week after.

The price is that small groups are hard to see into. A real drop smaller than {{new_customer_bar}} among new customers usually goes unseen, until the test holds more of them.

### Twenty tries, one lucky winner {#many-tries}

A team tries twenty changes in a week, all on the same test, and publishes the one that passes. Is the bar still worth anything?

{{figure: tries}}

Suppose none of the changes does anything. Each one still trains a new model, and step 12 showed that training alone moves the score. That adds to the swing of the test. So a change that does nothing passes about once in {{retrain_pass}}, not once in 40. Over twenty tries, if each were a separate draw, the chance that at least one passes is about {{tries_pct}}.

So the team chooses on a second test of its own, made from other customers who are also kept out of training. Only a run marked to publish touches the real test, and that happens a few times a week. The record counts the tries, so everyone can see how hard a winner was looked for.

To show a small gain is real, train each side several times and compare the averages, or take a larger test.

### A test that flatters the newer model {#newer-test}

The new model learned from the same four weeks it is tested on, though from other customers. v12 is older, and never saw those weeks. If a new kind of question appeared last week, the new model has the advantage.

Part of that is fair, since fresh data is a reason to train every night. But in service both models meet tomorrow, not last week.

To check, train once with the last few days left out, and test both models on those days. It costs one more training, so don't do it every night. Do it when most nightly models pass and the live results don't improve.

### Two people start the same rerun {#same-rerun}

Maya and Omar both rerun Monday's run with the same change, a minute apart. The keys are the same, and neither run is done.

The first run claims the key in the run store, with a lease. The second finds the claim and waits for that result. If the first run's lease runs out, the second takes over.

Should both still finish, the store keeps the first output for the key, and the second run uses that one too. That matters for training, where two models from one key differ slightly. One key must name one output, or two later runs would disagree about what they read.

### When cheap machines run out at midnight {#night-pool}

All {{pipelines}} want a training machine in the same hour. Some nights the cheap pool is empty.

Nightly runs go before reruns, and each team has a share of the pool, so one team's reruns can't hold up another's night. That isn't always enough.

{{figure: fallback}}

A fresh training has to start {{last_start_h}} before the deadline. So one that is still waiting at 3:00 stops waiting and moves to a steady machine.

On the worst night every training moves, and the night costs {{night_steady_usd}} instead of {{night_cheap_usd}}. 

### A customer asks to be deleted {#delete-customer}

We promised that stored files never change. This is the one exception. A customer has asked for their messages to be deleted, and our store holds a year of them.

Write each affected day again without that customer. Point the kept snapshots at the new files, and delete the old ones. Every record that is touched gets a note. Features and saves made from the old files are deleted as well.

The live model learned from those messages too. The next nightly model is trained without them. If none beats the current one within the time promised to customers, a person publishes the best clean one anyway, and the record says why.

Repeats of old runs will now differ in their features. That's expected, and the note explains it.

### What a month costs {#month-cost}

Training is nearly all of it. With reuse, we run {{trainings_day}} a day: one a night for each pipeline, and half of the reruns.

{{figure: month-cost}}

Cheap machines with saves cut the bill to about half. Reuse takes more than a third off what cheap machines alone would cost. Together they bring a month to {{month_cheap_usd}}.

Storing each day once matters as well. A year of snapshots costs {{store_once_usd}} a month. A full copy for every nightly run would cost {{store_copies_usd}}, more than the training.

Watch three things: the share of steps skipped, the minutes lost for each training, and how many verdicts land close to the bar. The first two say whether the machinery works, and the last whether the test is big enough.
