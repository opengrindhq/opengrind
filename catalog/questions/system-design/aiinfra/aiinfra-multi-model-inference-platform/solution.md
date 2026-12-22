## The question {#question}

A company runs more than a hundred open-source models for its own teams. Every team sends requests to one address and names the model it wants. Most models are hardly ever called, and a few are called all day. All of them share one fixed pool of accelerators, and an idle accelerator costs as much as a busy one.

{{figure: question}}

The company is Fennmoor, a newspaper group. We'll follow one of its small models, Thimble, through a day.

Ilse, on the Archive team, uses it to turn old printed columns into today's spelling. Hardly anyone else calls it.

At 9:05 she sends six columns at once. At 11:40 Thimble is moved to another machine. At 14:10 that machine goes dark while she is reading an answer.

Three other models share the pool with it. Kettle is small and busy: it checks readers' comments for several teams. Bellows is large and busy, and only the News team calls it.

At noon a storm breaks, and News sends {{storm_times}} its usual work. Trivet is large and quiet, and the Weekend team calls it in the middle of that storm.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many models, how big, and who calls them? | {{models}} in two sizes. Small ones have {{small_weight}} of weights, large ones {{large_weight}}. Of the small, {{busy_small}} are busy all day and {{quiet_small}} are quiet. Of the large, {{busy_large}} are busy and {{quiet_large}} quiet. Even in the busiest hour, only {{tried_pct}} of the quiet ones are in use. |
| What hardware do we have, and can it grow? | It can't grow. {{machines}} with {{acc_per_machine}} each, {{acc_memory}} to an accelerator. Each machine has about a terabyte of ordinary memory, and a disk large enough for every model. |
| How much work do the busy models get? | In the busiest hour, about {{small_each}} for a busy small model on average, and {{large_each}} for a busy large one, read and written together. A small one on its own accelerator gets through {{small_rate}}, measured. |
| How long may a caller wait? | A loaded model gives its first word within a second, then a token at least every {{token_gap_ms}}. A model that wasn't loaded gives its first word within {{wake_target_s}}, and its caller hears at once that it is coming. |
| What was each team promised? | A share of the pool: a number of accelerators that are there when the team needs them. A team may use more while others leave room. News has {{news_pct}}. |
| May an answer be cut to take room back, or to move a model? | No. An answer that has started must finish. The longest allowed is {{longest_answer}}. |
| What do teams want to see? | How long their own users waited, for each model, and how much of the pool they used. They are charged from it. |
| Do teams trust each other with their text? | No. Some have legal files and unpublished stories. You must be able to show that nothing crosses. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. A model's **weights** are its learned numbers, and every token passes through all of them. An **accelerator** is a chip built for that work, such as a GPU, with its own fast memory.

A model is *in use* if somebody called it in the last ten minutes.

So we build a platform that takes a request for any model by its name, and loads, places and moves the models by itself.

We leave out how one model batches its answers, how weight files reach each disk, training, and buying hardware.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{pool_accs}}.** That is all the room there is. Every design is a sum that must come in under it.

**{{small_weight}} for a small model.** An accelerator holds {{acc_memory}}, so it may hold several small models, before their answers take any room.

**{{tried_pct}} of the quiet models.** So few are in use at once that the rest can give up their room.

**{{wake_target_s}} to a first word from a model that wasn't loaded.** This decides how near the accelerator its weights must stay.

{{figure: two-days}}

{{all-numbers}}

## Step 1: Find a copy by the model's name {#by-name}

Ilse's page knows one address and a name, Thimble. It can't know which of {{machines}} runs Thimble, and tomorrow it may be a different one.

> Think first: Ilse's page asks for Thimble by name. How does the request reach the right accelerator?

Load each model somewhere, and keep one table of where. A loaded model that takes requests is a **copy**. A small copy fits on one accelerator. A large one, at {{large_weight}}, would barely fit on two, with little room for answers. So it is spread over {{large_accs}} of one machine.

A request comes in at the **gateway**. It checks the team's key, a secret that says which team is asking, and holds the caller's connection open. Behind it a **router** looks up the name in the table and finds that model's copies. Tokens come back the same way, as they are made.

{{figure: three-copies}}

A busy model has several copies. Kettle has three, with 9,000, 2,000 and 6,000 tokens of work ahead of them. The next comment goes to the second, even though it holds the most requests, because they are all short. Choosing the copy with the least work ahead is **load-aware routing**.

The work is counted in tokens still to read and write. Nobody knows how long an answer will be, so we use the model's average. Each copy reports its count several times a second, and the router adds what it has sent since.

Counting requests, or taking the copies in turn, would treat a long column and a one-line comment as the same thing.

Thimble has one copy, so Ilse's column goes there.

The cost is that every model in the table holds one accelerator, or four, whether anyone calls it or not.

## Step 2: Put three quiet models on one accelerator {#pack}

Count what the models need. {{busy_small}} are small and busy, with {{small_copies}} each, and a copy takes one accelerator. {{busy_large}} are large and busy, with {{large_copies}} each, and a copy takes four. That makes {{busy_accs}}. Step 5 shows how copies are counted.

Add one for each quiet small model and four for each quiet large one, and it comes to {{own_all}}. The pool has {{pool_accs}}.

> Think first: Thimble's weights are {{small_weight}}, and an accelerator has {{acc_memory}}. How many models like it can share one?

By weights alone, {{by_weights}} would fit exactly. Then not one of them could write an answer.

{{figure: one-accelerator@weights}}

A loaded model needs memory for three things: its weights, the notes it keeps about the answers it is writing, and some working space. The notes are a *key* and a *value*, two short lists of numbers, for every token of every running request.

We set aside notes for {{packed_tokens}}, about {{packed_answers}} of average length. That is {{packed_cache}}. With {{work_room}} to work in, Thimble needs {{packed_slot}} in all, and {{per_acc}} fit.

{{figure: one-accelerator}}

Bobbin and Tassel, two other quiet models, share Thimble's accelerator. What is left is too little for a fourth.

An answer that has started must finish, so a request is let in only if all of it will fit. The copy counts its prompt, the text sent in, and the longest answer it may give. That is {{longest_answer}} unless the caller asks for less, so fewer fit at once than the average suggests. A request that could never fit is refused at once, and told the limit.

Who decides which models go together? A **controller**, one program that places every copy. It puts each model in the fullest place where it still fits, which leaves whole machines empty for large ones. This is **bin packing**.

A model works in steps. One **step** is one pass through its weights, and it gives every answer the model is writing one more token.

The three take turns on the accelerator, one step each, and a small program on the machine hands out the turns. While all three write, each gets a step every {{turn_ms}}, inside the {{token_gap_ms}} allowed.

A step that reads a prompt takes longer, so a packed model reads at most {{piece_tokens}} of a prompt in one step. Three such turns still fit. So memory is the limit here, not time.

| Option | Verdict |
|---|---|
| An accelerator for each model | Breaks: more are needed than there are |
| Pack by the weights alone | Breaks: no room for an answer |
| Cut each accelerator into fixed parts in hardware | Works at a cost: strong walls, but idle parts lend no speed to a busy one |
| Pack by weights, notes and working space, and take turns | Our pick |

The cost: a request can wait for room while the neighbours have nothing to do. A fault on that accelerator also stops three models.

Even packed, with every model loaded we need {{packed_all}}. That is still more than the pool.

## Step 3: Let idle models sleep in the machine's memory {#sleep}

Loading every model takes {{packed_all}}, and we have {{pool_accs}}. Yet only {{tried_pct}} of the quiet ones are in use in the busiest hour. Loading just those, with the busy ones, takes {{used_peak}}.

> Think first: Thimble has had no call since yesterday. Where should its weights be this morning?

Take a model off its accelerator when nobody uses it, and put it back when somebody calls. The first caller then waits for a **cold start**, the time from asking for a model that isn't loaded until it can answer.

That wait has three parts. The serving program must start, which takes {{program_s}}. The weights must be read, and the time depends on where they lie. Then the copy sets up its memory and runs a short test prompt, {{warm_s}} more.

{{figure: where-weights-lie@store}}

From the company's file store, Trivet's caller would wait {{large_store_s}}. Thimble's would wait {{small_store_s}}, most of it for the program. We promised {{wake_target_s}}.

Cut the first part by keeping empty serving programs already started on every machine, in the two sizes our models have. Each holds a little memory on accelerators that other models are using. The code for its model's shape is already built, and one for a large model has already joined its four accelerators.

A ready program isn't enough on its own. Trivet from the store would still take {{large_ready_s}}. So cut the second part too: keep a sleeping model's weights in the machine's ordinary memory, the kind every computer has. An accelerator fills from there much faster than from a disk.

{{figure: where-weights-lie}}

Thimble is then back in {{small_wake_s}}. Trivet is back in {{large_wake_s}}, since its four accelerators each copy a quarter at the same time.

| Option | Verdict |
|---|---|
| Keep every model loaded | Breaks: more are needed than there are |
| Fetch them from the company's store | Breaks: too slow for a large model, even with a program ready |
| Read them from the machine's own disk | Breaks: enough for a small model alone, but a large one takes {{large_disk_s}} |
| Keep them in the machine's ordinary memory | Our pick |

Every model, busy ones too, has a set of weights in the memory of two machines. That takes {{twice_each}} a machine on average, out of about a terabyte. It's uneven: the four machines that keep the quiet large models hold {{large_sleepers}} of those alone. The disks hold every model too, for the day both sets in memory are gone.

A small model can wake on any machine. One that doesn't hold its weights reads them from one that does, over the network, at half the speed. That takes {{small_far_s}}. A large model's four accelerators would share that one link, and take {{large_far_s}}. So a large model has to wake where it sleeps.

The cost is a good part of every machine's ordinary memory, and a little of each accelerator for the empty programs. The first caller after a quiet spell still waits a few seconds.

It is now 9:05, and Ilse sends six columns at once.

## Step 4: Wake a model once, however many are waiting {#one-wake}

Six requests for Thimble arrive within two seconds, and it takes {{small_wake_s}} to wake. Each finds no copy in the table. If each asks for one, Thimble is loaded six times, and five other places are lost for it.

> Think first: Six requests for Thimble arrive while it is asleep. What does each of them do?

{{figure: six-columns@six-wakes}}

Let the first one ask, and the rest wait. Thimble's row in the table says *asleep*. The router changes it from asleep to *waking*, in one step that only one request can win. The winner's router asks the controller for a copy.

Everyone else sees waking, and joins a line the router keeps for that model. When the copy's test prompt gives the right answer, the row says *ready*, and the line goes in together. Many callers sharing one piece of work is **request coalescing**.

{{figure: six-columns}}

Each caller hears at once that the model is waking, and about how long it will take.

The line is only as long as the copy has room for. A column is {{column_tokens}}, and its answer may be {{longest_answer}}, so six set aside {{six_columns}}. Thimble has room for {{packed_tokens}}, so all six go in. A caller past that is told to try again in a few seconds. Each router has its own line, so the copy has the last word on what fits.

A wake can fail. One from ordinary memory gets four seconds, and one from disk gets a minute. After that its program is stopped and its memory freed, the row goes back to asleep, and the second machine is asked. These callers wait longer than we promised, and are told so.

The row says when the wake began. So any router can give up an old one, even if the router that asked for it has died. Each wake has a number, so a late "ready" from the first try is ignored.

Could we refuse all six until Thimble is ready? That works if her page waits and asks again. If it doesn't, Ilse sees errors from a model three seconds away. Another loaded model could answer, but only for a caller who agreed to it.

The cost is that requests now wait in a router's memory. If it stops, the gateway still holds each connection, and sends them through another.

Going from no copy to one is settled. A busy model has to decide how many, every minute.

## Step 5: Add a copy at once, take one away slowly {#copies}

From 10:00 Kettle's work swings around what three copies are planned for. If its copies fit each minute exactly, we load one three times in six minutes, and take one away twice. A copy taken away may need {{drain_s}} to finish its answers. So it is still leaving when the next minute asks for it back.

> Think first: Here is Kettle's work for six minutes. How many copies should it have in each?

{{figure: six-minutes@follow}}

First, how many copies fit? Take the tokens a second a model is asked for, and add enough to clear the waiting ones within a minute. Divide by {{copy_plan}}. That is {{plan_pct}} of what a small copy gets through, so the copies we have can take a third more while a new one loads.

If the sum says more copies, add them at once. If it says fewer, wait until it has said so for ten minutes, then take away one. A gap between the rule for adding and the rule for taking away is called **hysteresis**. It keeps a model that sits on the edge from going back and forth.

{{figure: six-minutes}}

At 10:01 Kettle is asked for 64,000 tokens a second, and three copies are planned for {{three_plan}}. So a fourth is added. At 10:02 three would do again, but ten minutes haven't passed. At 10:03 the work is back up, and the fourth copy is already there.

That is one load, and none taken away. By noon Kettle has been quieter for a while, and is back to three.

A packed model that turns busy follows the same sum. Once it is asked for more than its room and its turns can carry, it gets a copy on an accelerator of its own, and the packed one leaves.

The last copy of a model has one more condition. After ten minutes with no call it may sleep, but it stays until its room is needed. Then the one unused for longest goes first.

| Option | Verdict |
|---|---|
| Fit the copies to each minute, up and down | Works at a cost: loads all day, and each copy arrives after the work does |
| Set them by a timetable | Works at a cost: no help on the day of a storm |
| Add at once, take away after ten minutes | Our pick |

Don't decide by how busy the accelerators look. A step keeps them busy for one answer or for sixteen.

The cost is a fourth copy that sits half needed for ten minutes or more. And a jump of more than a third still waits for a load.

A new small copy needs one free accelerator. A new large one needs four, on one machine.

## Step 6: Move small copies aside before a large one calls {#make-room}

At 11:40 dozens of accelerators are free, or hold a model nobody is using. But on the two machines that keep Trivet's weights, no four are free together. If Weekend called Trivet now, the small copies there would first have to finish their answers. That can take {{drain_s}}, and we promised {{wake_target_s}}.

> Think first: Trivet needs four accelerators on one machine, and the free ones are scattered. What do we do, and when?

Make the room before anyone asks for it. The controller keeps two groups of four free at all times. They must be where sleeping large models can wake.

So those models sleep on four machines, in two pairs. Both machines of a pair keep the same models, and one of the two keeps a group free.

Now the group for Trivet's pair, machines 3 and 4, is missing.

{{figure: machine-three@scattered}}

On machine 3, Bellows has four accelerators and three are free. Thimble and Bobbin share the last one, both in use, and Tassel has gone back to sleep. To move Thimble without cutting an answer, start the new copy first:

1. Load Thimble on machine 5, which keeps its other set of weights, and wait until it is ready.
2. Point the table at the new copy. New requests go there.
3. The old copy takes no more, finishes what it has, and leaves.

Starting the new before stopping the old is called **make before break**. The old copy leaves only when every router has said it saw the change, so no request reaches a copy that is gone.

{{figure: machine-three}}

Bobbin moves to machine 6 the same way. The longest answer allowed is {{longest_answer}}, so the last one ends within {{drain_s}}. Then machine 3 has four free together, and Trivet sleeps in its memory.

Could Trivet be spread over different machines instead? Its accelerators swap results at every layer, for every token, and the network between machines is far slower than the link inside one.

The cost is {{acc_per_machine}} that stand empty by design, and a move that holds two places for a while. And if two large models of the same pair are called together, the second waits for the next group. So does a second try when a large model's wake fails.

The pool now runs itself for any model. It doesn't yet know which team it works for.

## Step 7: Count a team's use in accelerator-seconds {#seconds}

Archive and News each send a million tokens, one to Thimble and one to Bellows. Counted in tokens they are even. But every token of Bellows passes through nearly nine times the weights, and took {{large_vs_small}} the accelerator time.

> Think first: Two teams send the same number of tokens to two different models. Did they use the same amount of the pool?

Count what is scarce: accelerators, and how long they worked for a team. One accelerator working for one second is an **accelerator-second**.

Each copy writes a row for every step it runs. The row says how long the step took, on how many accelerators, and how many tokens it read or wrote for each team. The step's time is split by those tokens, since they all passed through the same weights.

{{figure: one-step-each}}

One step of Kettle that also reads prompts takes 40 ms, with 840 tokens for the Comments team and 280 for the Sport team. So Comments is charged 30 ms and Sport 10 ms. A step of Bellows also takes 40 ms, but on four accelerators, so News is charged 160 ms.

Models that share an accelerator take turns, so each step still belongs to one of them.

The rows give two counts, and they answer different questions.

- For the bill, the time worked. Add up each team's part of every step.
- For the promised share, the accelerators held. Count the accelerators a copy sits on, idle time included, and split them between its teams by their part of its step time. A team with ten nearly idle copies works few seconds, and still keeps others out.

Time when nothing ran has a line of its own in the report. Its cost is shared out by how much each team worked the pool. If a team asks for a model to stay loaded, that team pays for its place.

An accelerator costs {{price}}. If all its time did work, a million tokens of a small model would cost {{small_full_cents}}. But only {{peak_use_pct}} of the pool's time does work, even in the busiest hour. Busy copies are planned below their full rate, and quiet ones mostly wait. With its part of that hour's idle time, the million costs {{small_real_cents}}, and over a whole day more.

The cost is a row for every step. No step waits for its row, so a copy that dies loses its last few. We also worked out a large model's rate from a small one's, as if its four accelerators lost nothing in traffic. So each model is measured before we trust its numbers.

We can say what each team used. We haven't said what it may use.

## Step 8: Promise each team a share, and lend the rest {#lend}

At noon the storm breaks, and News sends {{storm_times}} its usual work to Bellows. News's share is {{news_accs}}, room for {{news_copies}} of Bellows. Held to that, at least {{refused_pct}} of its requests are turned away, while {{lend_accs}} stand idle.

> Think first: A storm triples News's work, and other teams' accelerators are idle. What may News use, and for how long?

First, promise. Each team has a **guaranteed share**: a number of accelerators it can always have when it has work for them. All the shares together must stay under the pool, less the kept groups and one machine. Otherwise the promise fails when everyone claims at once, or when a machine dies.

Then lend. While there is room, a team gets what it asks for, past its share too. The two kept groups are never lent this way.

{{figure: noon-pool@storm}}

The storm needs {{storm_copies}} of Bellows. News has room for {{news_copies}} in its share and borrows {{borrow_copies}}, every whole group of four there is to lend.

That leaves {{left_over}}. Small models wake there during the storm, with weights from another machine if need be. When those are full too, a small model starts on a kept group, and a borrowed copy makes up for it, as you'll see next.

Then take back. At 12:20 Weekend calls Trivet. Weekend is inside its share, and only the kept groups are free. So the controller takes room back from the team furthest over its own: News, which holds {{storm_accs}} against a share of {{news_accs}}.

It never stops a copy to do it. One borrowed copy of Bellows, on machine 4, takes no new requests, finishes its answers and leaves. That may take {{drain_s}}.

Weekend doesn't wait for it. Trivet wakes at once on machine 3's kept group, in {{large_wake_s}}, and the room Bellows leaves becomes the new kept group.

{{figure: noon-pool}}

Bellows' other copies now work at {{storm_use_pct}} of their rate, a little over plan. News's readers notice nothing.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: nothing is given back, so once the kept groups are used, a team inside its share waits for the storm to end |
| A fixed limit for each team | Works at a cost: News's readers are turned away beside idle accelerators |
| A guaranteed share, with idle room lent and taken back gently | Our pick |

The cost shows in the storm's first two minutes. Some of the new copies wait for small ones to move aside. Most land where Bellows isn't in memory, and read it from disk. Until they are ready News has a line, and callers past the line are told to try again later.

A borrower can also plan on nothing past its share. If every team claims its own at once, News is back to {{news_copies}}. And if Bellows is slower than we worked out, the storm needs more copies than there are to lend, and each runs fuller than planned.

At 14:00, the day's report says nearly every first word came within a second. At 9:05 Ilse waited nearly three.

## Step 9: Report waits by model and by team {#waits}

Six of Thimble's 40 calls by 14:00 met it asleep. In a busy hour the platform answers {{hour_requests}}. In one figure for the whole platform, those six don't show at all.

> Think first: The platform's report says nearly every first word came within a second. How could Ilse's team be unhappy and right?

{{figure: two-reports@whole-platform}}

The gateway sees every request arrive and every token leave. Let it write one row for each request:

- the team and the model;
- when the request arrived, and when a copy took it;
- when its first and last tokens left, and the longest gap between two;
- whether it met a sleeping model.

What people feel is the **tail latency**, the wait of the slowest few requests, such as the slowest one in a hundred. An average hides it.

For each model and team, count the waits in bands: under a second, one to five seconds, over five. Counts from two routers or two hours can simply be added. The total shows which band the slowest one in a hundred falls in, and finer bands show it more closely. Two tail figures can't be averaged: a model with 40 calls would count as much as one with a million.

Calls that met a sleeping model get a line of their own, next to the promise made for them.

{{figure: two-reports}}

34 calls met a loaded model, all under a second. Six met it asleep, all under {{wake_target_s}}. Both promises were kept, and Archive can see which calls were slow and why. With so few calls we show the counts, since one call would decide a figure for the slowest in a hundred.

Teams also ask how full a model runs. The hardware's own meter can't say, since a nearly empty copy looks busy too. So divide the tokens in the step rows by the tokens its copies could have done.

The cost is a row for every request, and counts for every pair of a model and a team. They hold names and times, never text.

Everything is counted now. But at 14:10 a machine dies.

## Step 10: Keep copies apart, and sleeping weights too {#lost}

At 14:10 machine 5 goes dark, with {{acc_per_machine}}. Thimble runs on it, and has no other copy. Ilse has 120 tokens of an answer on her screen.

> Think first: Machine 5 dies in the middle of Ilse's answer. What must already be true for her to get the rest?

{{figure: machine-five@dark}}

The controller keeps two rules. No two copies of a model run on one machine. And the two sleeping sets of a model's weights are on two machines.

Keeping things apart on purpose like this is called **anti-affinity**. No single machine can then take all of a busy model, or both sets of a quiet one's weights.

When machine 5 stops, this happens:

1. Every machine tells the controller each second that it is alive. After three silent seconds, machine 5's copies come out of the table.
2. A busy model's requests go to its other copies. A quiet model is woken where its second set of weights lies.
3. The gateway has kept each prompt and the tokens already sent. It sends both to the new copy, which goes on from there.

{{figure: machine-five}}

Thimble's second set is in machine 3's memory. Nobody has called Trivet since 13:00, so Trivet goes to sleep there and Thimble takes a place. It wakes in {{small_wake_s}}, reads Ilse's column and her 120 tokens, and writes token 121. She sees a pause of about six seconds, and no word twice.

What if machine 5 was only slow, and is still writing? Each try has a number, and the gateway drops tokens from an older one.

The controller can stop too. Loaded copies go on serving, and the routers use the table as they last saw it. Nothing wakes or moves until a standby controller takes over.

The cost is that a copy can't always go to the fullest place, because its twin may be there. And every model that slept on machine 5 now has one set of weights in memory. The controller has another machine read a second set from its own disk, the most used models first. Until then, a second loss means waking from disk.

Ilse's text has now been on machines 3 and 5, beside other teams' models. Nobody has checked what it left behind.

## Step 11: Wipe memory before it changes hands {#wipe}

At 11:40 Thimble left machine 3. At 12:20 Trivet, another team's model, was loaded into the memory that had held Ilse's columns. Nothing we've built so far cleared it. We promised to show that no team can read another's text.

> Think first: Trivet gets the memory that held Ilse's columns. How do you know it can't read them?

Each model runs as its own program, and a program can address only its own memory. That protects memory it still owns. Memory it gave back can be handed on with the old text still in it.

{{figure: same-memory@left-behind}}

So clear it. Filling memory with zeros before it is handed on is **memory scrubbing**, and we do it at two moments:

- Between two models. Thimble's {{packed_slot}} are filled with zeros, which takes some milliseconds. Only then can they be given to Trivet.
- Between two requests in one model. Kettle answers several teams in one step. When an answer ends, its keys and values are wiped before another request gets the room. A model never reuses what it read for one team in another team's answer.

The gateway drops the text when the answer ends. The rows, logs and reports hold only names and counts, and a program that crashes saves no picture of its memory.

Now prove it.

{{figure: same-memory}}

First, check the wiping itself. Between two models, the memory is read back before it is handed on, and the result is logged. Between two requests, the serving program reads the room back: every time in a quiet model, and one time in a hundred in a busy one. Anything but zeros stops that copy and raises an alarm.

Then add a check that doesn't rely on the first. A **tester**, a small program placed like any other model, visits every shared accelerator once a day. It asks for memory and reads it before it writes. If it finds anything but zeros, that accelerator is taken out of use. The controller's records show which teams used it since the last clean visit, and those teams are told.

A check that finds nothing may be a check that doesn't work. So on one test machine we switch the wiping off, write a marked text and let it go. There both checks must find the mark.

Text could also cross with nothing left in memory, if a bug sent one team's tokens to another. So on the test machine, two made-up teams send marked texts in the same step. Neither mark may show in the other's answer.

| Option | Verdict |
|---|---|
| Trust that programs can't see each other's memory | Breaks: memory given back can still hold the old text |
| Accelerators of its own for each team | Works at a cost: nothing is shared, and packing and lending are gone. Right for a team the law asks it of |
| Wipe at each handover, check it, and keep a tester looking | Our pick |

The cost is some milliseconds at each handover, and places for a tester that works for nobody.

A check also proves only that the memory it read was clean. In a busy model, a fault that comes and goes can slip past for a while. The wiping keeps the promise, and the checks tell us if it stops.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a comment for Kettle, which is loaded.

{{figure: flow-loaded}}

And Weekend's call to Trivet, asleep in the middle of the storm.

{{figure: flow-asleep}}

## In the interview {#interview}

Start with the sum: count the accelerators needed with every model loaded, and show that it doesn't fit. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: models, sizes, the fixed pool, the waits, what teams were promised |
| 12 | Steps 1 to 3: finding a copy, packing, sleeping |
| 11 | Steps 4 to 6: one wake, how many copies, room for a large model |
| 10 | Steps 7 to 9: counting use, shares and lending, reports |
| 7 | Steps 10 and 11: a lost machine, showing that no text crosses |

Expect pushes on fixed hardware parts, tunings of one base model, a stopped controller and work for the idle hours. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one small model through a day.

1. A name and no address: one table of where each model runs, and the copy with the least work ahead.
2. Too many models for the pool: three quiet ones on an accelerator, counted by weights, notes and working space.
3. Still too many: idle models sleep in ordinary memory, with programs already started.
4. Six callers for a sleeping model: one wake, and a line.
5. Work that swings around the edge: add a copy at once, take one away after ten minutes.
6. Free accelerators in the wrong places: move small copies early, the new one first.
7. Tokens that don't compare: count accelerator-seconds.
8. A storm in one team: a guaranteed share, and idle room lent and taken back gently.
9. A report that hides six slow calls: bands of waits, by model and by team.
10. A machine gone dark: copies and weights kept apart, and the gateway sends the answer so far.
11. Memory that changes hands: wiped every time, with a tester looking.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### How long to keep an idle model loaded {#when-to-sleep}

The pool is paid for either way, so a model nobody calls stays until someone wants its room. The ten minutes only say when it *may* go.

A short limit makes more callers wait. On a crowded day, a model called every twelve minutes could wake for every call. So when a model is woken soon after it was put to sleep, the controller doubles its limit, up to an hour.

Last week's calls can hint at the next one, such as Ilse's at nine. Use that only to wake a model early when there is room. A team that can't accept any wait asks for its model to stay loaded, and pays for the place.

### Cutting an accelerator in hardware {#fixed-parts}

Some accelerators can be cut into fixed parts, each with its own memory and its own slice of the speed. A fault or a rush in one part doesn't touch the others.

{{figure: four-parts}}

What it takes away is lending. If three parts are idle, the fourth still runs at a quarter of the speed. The sizes rarely match what a model needs. And to change the cut, everything on the accelerator has to leave.

It suits a team that needs hard walls, or a steady speed more than a high one. Give it a few cut accelerators, and share the rest.

### A hundred tunings of one model {#many-tunings}

Often many quiet models are really one base model, tuned for different teams. A tuning can be kept as a small **add-on**: extra weights of tens to a few hundred megabytes, used beside the base.

{{figure: one-base}}

Then load the base once, and swap add-ons in and out. Waking one copies that in place of {{small_weight}}, onto a copy already running, so it takes a fraction of a second. Requests for different add-ons can share a step. The add-ons loaded now take some of the room for answers.

The controller now places bases, and use is counted by add-on and team. It works only for models tuned this way. One whose whole weights were changed is still a model of its own.

### Work for the idle hours {#night-work}

More than half the pool's time does no work even in the busiest hour, and more at night. Some work can wait, such as tagging old photographs. Give it a line of its own, at a lower price, and let it borrow what is idle.

It is always the first to be taken back. It saves its place after each item, so it can leave in seconds. It never runs on the kept groups, since even seconds are too long there. And less idle time is left for everyone to pay for.

### When the controller or the table stops {#controller-stops}

The table is kept on three machines, and a change counts once two of them have it. Each router holds a copy that changes as soon as the table does.

A standby controller takes over within seconds. Until then, a caller of a sleeping model hears that it will be late. The standby reads the table, then asks each machine what it is really running, since the two may differ. A half-done wake is finished or undone, and so is a move.

The old controller may only have been cut off, and may still send orders. So every order carries a number that rises with each new controller, and machines refuse a lower one.

### Letting a new model in {#new-model}

A downloaded model file can carry a program that runs when it is opened. So accept only files that hold numbers and nothing else, and run them with our own serving code. Check each file against the hash its makers published, a short fingerprint of its contents.

Then measure the model alone: its memory, its step time and the tokens it gets through. The controller places it by those figures, never by its size on paper.

Save the first few tokens of its answer to a fixed prompt, always taking the likeliest next word. Every wake ends with that prompt. An answer that doesn't match means a damaged file, a wrong version or a faulty accelerator. The controller then tries the second machine, and reads this set of weights again from disk.

A new version comes in as a new model beside the old, which falls asleep once its teams have moved.

### The team that holds memory, not time {#memory-holders}

Say a team sends very long texts. While they write, they add one token a step, like anyone else. But each holds many times the usual keys and values. A few of them fill the copy, and its steps run half empty.

So take two parts for each team in a step: its part of the tokens, and its part of the memory held. Charge by the larger, scaled so the step is still charged only once.
