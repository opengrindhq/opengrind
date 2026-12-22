## The question {#question}

Design a system that turns people's words into short videos, in two stages. A quick, cheap preview comes back first, so a person can judge the idea. If they accept it, a slower, sharper final is made. Both run on the same expensive machines, shared by many customers.

{{figure: question}}

We'll follow one person. Oona sells kites from a small shop, and pays for the smallest plan. At 11:28 one morning she asks for a clip of a red kite over gray dunes. She likes the preview, and at 11:31 she accepts it.

A moment before that, Bramblegate Hotels, a big customer, accepted a whole campaign of previews together. That is one order for {{order_finals}}. At noon a clip made with us is shown on television, and a crowd arrives. Oona is in that crowd too, with a second kite, a blue one.

Each time, two pieces of work want the same machine. Who gets it?

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What are a preview and a final? | A final is five seconds of video: {{final_frames}} of {{frame_pixels}} each, an ordinary high-definition picture. A preview is the same clip at half the width, height and frame rate. |
| Which model draws them? | Another team gives us two, of {{params}} each. The preview model takes {{preview_steps}}, the final model {{final_steps}}. The final starts from the accepted preview's saved state, so the scene stays the same. |
| How much comes in? | In the busiest hour, {{peak_previews}}. People accept about {{accept_pct}} of them. Some customers send a few clips, and some send thousands of finals at once. |
| What waits did we promise? | A preview within {{preview_target_s}}, even in a crowd. A final within {{final_target_min}} at the usual peak. In a crowd a final may take longer, if we say how long before the person accepts. So may an order of thousands. |
| What machines do we have? | Machines of {{acc_per_machine}}, with {{acc_memory}} of memory on each. The cloud can add {{extra_machines}} at most, and one takes {{lead_min}} to be ready. |
| How sudden can a crowd be? | {{spike_factor}} the usual peak within a minute, for about {{spike_min}}. |
| May a preview look worse when we are busy? | Yes, if we say so. A rough one now beats a good one in three minutes. A final never may. |
| What do customers pay for? | Only work they got, and only once. Each plan also buys a share of the machines. Their clips are private until they publish them. |

An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. The model starts from noise and makes the clip clearer in **steps**. Each step goes over the whole clip once.

So the system has five jobs. It turns words into a preview, and an accepted preview into a final. It tells each person how long the wait is, and shows progress that never goes back. It keeps one customer's order from holding up everyone else. It finishes a final, and charges for it once, when a machine dies under it. And it never shows one customer another customer's clip.

We leave out training the models, and selling plans. Another team checks what a clip may show: we call that check on each prompt and each finished clip.

## The numbers that matter {#numbers}

**{{all_final_cost}} a kept clip, with no previews.** One clip in ten is kept. If every prompt were made at full quality, each kept clip would pay for ten finals.

**{{kept_cost}} with previews first.** Now a kept clip pays for ten previews and one final. Most of that is still the final, so finals are where the machines go. Both sums leave out idle machines.

{{figure: ten-for-one}}

**{{both_models}} for both models.** That is half of one accelerator's memory. A final's own need is small beside it: comparing its tokens takes {{work_bytes}} at a time, and pictures are made a few frames at a time. So memory isn't the limit, and any machine can do either kind of work.

**{{preview_target_s}} for a preview.** This says how far a line of previews may grow before something has to change.

**{{final_target_min}} for a final.** One accelerator is far too slow for that, so several must share a final.

{{all-numbers}}

## Step 1: Answer at once, and work from a line {#ask}

The simplest design makes the clip while Oona's page waits. But full quality takes one accelerator {{final_one_min}}. Browsers, and the servers between, give up after a minute or so. Then nobody knows what happened to her clip.

> Think first: A clip takes minutes, and a page can't wait that long. What does Oona get back, and when?

Split asking from making. A **clip service** saves the clip in a job store, a database with a row for each clip. Then it answers at once with the clip's id.

The clip waits in a **job queue**, a saved line of work. A **worker**, the program that runs the model on an accelerator, takes the next clip when it's free. The finished file goes to a file store, and Oona's page gets a link.

{{figure: page-and-line}}

Her page follows the clip by its id: waiting, step 5 of 8, done. If her train enters a tunnel, nothing is lost. When she's back, the page asks for the same id, and the preview is there.

Each request also carries a key that her page made up, so asking twice finds the same clip.

There is a line now, and somebody has to say how long it is. Oona's page says "three clips ahead of you". Is that a minute, or a quarter of an hour?

## Step 2: Count each clip in accelerator-seconds {#seconds}

Ahead of Oona are one final and two previews. They aren't three equal waits. A final has eight times the picture of a preview, so people guess that each step costs eight times as much. That's wrong too.

> Think first: A final has eight times the tokens of a preview. Is one step of it eight times the work?

Measure work in **accelerator-seconds**: one accelerator busy for one second.

The model cuts a clip into small patches of picture and time, called *tokens*. A final has {{final_tokens}}, and a preview {{preview_tokens}}. One step does two things with them:

- It runs every token through the model's weights, its learned numbers. That work grows with the tokens.
- It compares every token with every other, so that the kite at the start matches the kite at the end. That work grows with the square of the tokens.

So a final has eight times the tokens, and sixty-four times the pairs. For a preview, comparing adds half as much again to the weights' work. For a final it adds {{attn_final}} the weights' work. One step takes {{preview_step_s}} for a preview, and {{final_step_s}} for a final.

Add up the steps, plus the time to turn tokens back into pictures. A preview comes to {{preview_s}}. A final comes to {{final_s}}, where the guess from its tokens says {{naive_s}}.

{{figure: two-clips}}

Every clip in the job store gets its number when it's asked for. The wait is then the work ahead, divided by the accelerators doing it. The three clips ahead of Oona are {{ahead_min}} of work for one accelerator, and nearly all of it is the one final.

This is an estimate, at {{math_eff}} of the accelerator's top speed. So we measure real steps each day, and correct it.

It also shows the next problem. One accelerator needs {{final_one_min}} for a final, with nobody ahead. We promised {{final_target_min}}.

## Step 3: Give a final a whole machine {#eight}

Oona accepts her preview. One accelerator would need {{final_one_min}} for the final, about three times what we promised.

> Think first: How do we get a final under {{final_target_min}}?

Let the eight accelerators of one machine share it. Each one holds the whole model, and works on an eighth of the clip's tokens. This is **sequence parallelism**: the tokens are split, and the model isn't.

They can't work alone. Every token is compared with every other, so each accelerator needs what the other seven worked out for theirs. A step passes through the model's layers, one after another, and they swap again in each.

So the link between them matters. Inside one machine they share a fast one, and the swap takes {{link_s}} of a step that lasts {{step_wall_s}}. Between machines, over the network, the same swap would take {{net_s}}.

{{figure: one-or-eight}}

| Option | Verdict |
|---|---|
| One accelerator for each final | Breaks: {{final_one_min}}, against {{final_target_min}} |
| Cut the clip into eight short pieces | Breaks: pieces made without seeing each other don't meet, so the kite jumps at every join |
| Eight accelerators in different machines | Works at a cost: every step waits {{net_s}} for the network |
| Four accelerators of one machine | Works at a cost: {{four_min}} keeps the promise, with less than a minute for the line and a lost machine |
| All eight accelerators of one machine | Our pick: the final is ready in {{final_wall_min}} |

So four would do, just. Eight buy room: almost three minutes for a wait or a failure. And a machine that ends its work sooner is sooner free for other work.

The final starts from the saved state of the preview Oona accepted, stretched to full size with fresh noise added. So we keep that state for a day.

Swapping, and waiting for each other, costs the accelerators a tenth of their speed. A final now holds {{final_held_s}}, up from {{final_s}}. And it can only start on a machine with all eight free.

Previews need one accelerator for a few seconds. What happens when both kinds use the same machine?

## Step 4: Keep previews and finals on separate machines {#apart}

One machine takes both kinds of work. Its eight accelerators run previews, and those end at different moments. Each time one is free, the next preview takes it. A final needs all eight at once, and that moment never comes.

{{figure: eight-places@mixed}}

> Think first: Previews need one accelerator each, and finals need eight at once. Which machines do they run on, and how many do we hold?

Give each kind its own machines and its own line. A preview takes any free accelerator of a preview machine. A final takes a whole render machine.

{{figure: eight-places}}

| Option | Verdict |
|---|---|
| Any clip on any machine | Breaks: eight accelerators are never free together while previews keep coming |
| Hold each free accelerator back until all eight are free | Works at a cost: little time is wasted. But previews wait while a machine empties, and a rush of one kind always slows the other |
| Separate machines, sized by the work each kind brings | Our pick: a preview never waits behind a final |

How many of each? **Little's law** says it: the work running at any moment is how often it arrives, times how long it takes.

At the peak, {{peak_previews}} arrive, and each takes {{preview_s}}. That keeps {{preview_need}} busy.

One preview in ten is accepted, so two finals arrive each second, and each holds {{final_held_s}}. That keeps {{final_need}} busy.

We plan to keep {{plan_use}} busy at the peak, and the rest free for a burst or a lost machine. So we hold {{preview_machines}} for previews, and {{render_machines}} for finals. Previews need about a tenth of the machines.

The share of previews that people accept sets the size of the render side. If they start to accept twice as many, it must double, with no more prompts than before.

At 11:31 Bramblegate's order for {{order_finals}} lands in the line for finals. Oona accepts a moment later.

## Step 5: Serve by work used, not by arrival {#turns}

In one line, Oona's final waits behind Bramblegate's whole order. With every render machine busy, one comes free every {{free_s}}. That still makes {{order_ahead_min}} before hers can start, and we promised {{final_target_min}} for all of it.

{{figure: whose-turn@one-line}}

> Think first: The order arrived just before Oona's one final. A machine comes free. Who gets it, and how do we decide?

Go by what each customer has used, not by who came first. For each customer we keep a **count**: the accelerator-seconds it has asked for, divided by the share it pays for. Previews and finals each have their own line, so each customer has a count in each.

When a clip is asked for, it gets a **place** in its line, once, and keeps it:

1. If the count has fallen behind the place being served now, it first moves up to that place. The clip's place is then the count.
2. The count goes up by the clip's estimate, over the share.
3. When a machine comes free, a **scheduler** takes the clip with the lowest place. On a tie, the earlier one goes first.

This is **weighted fair queuing**: serving next the clip whose customer has asked for least work, for the share it pays for.

Try it on the order. Bramblegate pays for {{big_share}}, so each of its finals moves its count up by {{order_step}}. Its first finals take the {{spare_machines}} that stand free, and start at once. The line has now reached the place of the last of those, and the next one waits a step further back.

{{figure: whose-turn}}

Oona's count is far behind that. So her final gets the place being served now, and the next free machine is hers. Then her count goes up by a whole final, {{final_held_s}}. A second final from her would wait behind about four of Bramblegate's, as their shares say.

Two things follow from the first rule. An old count can't hold Oona back all day, because the line moves past it. And a quiet night earns nobody a head start.

Bramblegate still gets every machine that nobody else wants. Its order is done in {{order_min}}.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: one order puts {{order_ahead_min}} in front of everybody |
| A turn for each customer, one final at a time | Works at a cost: Oona is safe. But if we later sell ten-second clips, one would hold a machine {{long_times}} as long as a five-second one, and nobody gets the share they pay for |
| A fixed number of machines for each customer | Works at a cost: fair, but machines stand idle while Bramblegate has work waiting |
| Places by accelerator-seconds, against the share each one pays for | Our pick |

What wait do we show? For Oona, the work at lower places, and earlier clips at her own, over the machines doing it. Nobody who asks later can get a lower place than hers. For Bramblegate, others will pass, so we count only the machines they usually leave free.

The cost is that Bramblegate waits longer than in one line, and is told so. If one of its clips is urgent, it can swap places among its own, which costs others nothing.

The counts must not be lost, so they live in the job store. When a clip ends, its customer's count is corrected to what it really used. A clip cancelled in the line comes off the count, and a running one stops at the end of its step.

Oona's final starts within seconds. It has done 17 of {{final_steps}} when its machine goes silent.

## Step 6: Save a final after every step {#saved}

With this many machines, one fails somewhere every {{fail_hours}}, usually under a final. Oona's page said 17 of {{final_steps}}. If we start again, it goes back to 0. We promised progress that never goes back.

{{figure: stopped-at-17@from-zero}}

> Think first: What has to be stored, and where, so that Oona's progress never goes back?

Between two steps, a final is only the current value of its tokens. Everything else, her words and the settings, is in the job store already. So after each step the machine saves those values to the file store. Then it writes "step 17 done" in the job store.

This is a **checkpoint**, saved progress that any machine can go on from. The save is written while the next step runs, so the machine doesn't wait. Oona's page counts only saved steps.

How does anyone notice a silent machine? It has each clip on a **lease**, a hold that runs out unless it's renewed. Ours lasts {{hold_s}}, and is renewed every few seconds. When a hold runs out, the scheduler gives the clip to another machine, ahead of the line.

{{figure: stopped-at-17}}

So the second machine reads save 17 and does step 18. Oona's page stands at 17 for a little over half a minute, then moves on. The final is still well inside {{final_target_min}}.

| Option | Verdict |
|---|---|
| Start again from the preview | Breaks: progress goes back to zero. In time it would pass, {{restart_min}} at the worst |
| Save every ten steps | Works at a cost: her page would stand still for forty seconds at a time, and a lost machine repeats up to ten steps |
| Save after every step | Our pick: one save is {{save_bytes}} every {{step_wall_s}}, too little to slow anything |

A restart would waste little, since failures are rare. Saving is a cheap way to keep a promise. Its cost is two small writes a step, and old saves are deleted when the clip is done.

A preview saves nothing. If its accelerator dies, it waits out the hold and is made again. That is later than we promised, and the page says it's taking longer. It happens to up to eight people, about once a day.

But Oona's first machine wasn't dead. Its network cable was loose. Two seconds after the second machine takes over, the first is back, still working on her final.

## Step 7: Refuse the machine that comes back {#try-number}

Two machines now make one final. While it was cut off, the first one went on to step 25, and now it writes all of that. Then the second one writes step 18. The page jumps from 25 back to 18, two finished files appear, and the bill counts steps twice.

{{figure: two-machines@both-write}}

> Think first: The first machine goes on with a final that now belongs to another. What stops it from doing harm?

Number the tries. Each time the scheduler gives a final to a machine, it raises the final's try number, in the same write that names the machine. That write goes through only if the old hold has run out, and nobody else raised the number first.

Every "step done" carries the machine's own number. The job store takes it only if that is the current number, and the step is the next one. This number is a **fencing token**: it goes up with each new owner, so writes from an old owner are refused.

{{figure: two-machines}}

The first machine has try 1, and the second try 2. The first comes back and writes "step 18, try 1". Step 18 *is* the next step, so a check on the step alone would take it. But the try is 2 now, so it's refused. The first machine stops, and asks for other work.

Seconds later the second one writes "step 18, try 2", and it's taken. The page and the bill read only the steps that were taken, so step 18 counts once. Files carry the try number in their names, so neither machine can write over the other's.

The first machine was further on, and we throw its work away and pay for it ourselves. Knowing there is one owner is worth half a minute.

Each step is now a write to one place. When the job store is down, no final can move on. Go deeper says what happens then.

The red kite is done, and Oona has her clip. Then at noon our clip is on television. {{spike_factor}} the usual peak arrive within a minute, and Oona is among them with her blue kite.

## Step 8: Lend render machines to previews {#lend}

The crowd's previews need {{spike_need}}, and we hold {{preview_machines}} for them. New machines take {{lead_min}} to be ready.

{{figure: noon-need@own}}

> Think first: New machines are {{lead_min}} away. Where do we find machines now?

At the usual peak, finals keep only {{final_need}} of their {{render_machines}} busy. So lend the {{spare_machines}} left over.

Every accelerator has both models in memory, so a render machine can make previews at once. When the line for previews grows, the scheduler takes the next render machine that ends its final. It gives that one to previews, whole, and stops at {{spare_machines}}. The rest stay with finals, so accepted work keeps moving.

{{figure: noon-need}}

At noon Bramblegate's order is still using the spare machines. A final ends somewhere every {{free_s}}, so all {{spare_machines}} have changed over after {{lend_s}}. Each makes eight previews at a time.

When the crowd has gone, a lent machine takes no new previews, is empty seconds later, and goes back.

Should we stop running finals to go faster? That is **preemption**: stopping running work to make room for something more urgent. We don't need it here. A final lasts only {{final_wall_min}}, and they end evenly spread. So a fifth of the machines come free in a fifth of that time.

| Option | Verdict |
|---|---|
| Hold machines for a noon like this all year | Works at a cost: nobody would wait, and most of them would stand idle on every other day |
| Let previews take every render machine | Breaks: no final would start while the crowd is here, and those people were promised one |
| Stop running finals at the end of their step | Works at a cost: the saves make it safe, and it gains some twenty seconds at the start. But previews would still be short of machines, and half-made finals stand still |
| Take each machine as its final ends, up to a limit | Our pick |

Lending has a price. Finals lose their spare machines just when the crowd starts to accept previews. And both models sit in memory all day, {{both_models}} of {{acc_memory}}.

It also isn't enough. Previews now have {{preview_reach}}, and need {{spike_need}}.

## Step 9: Make quicker previews while the crowd is here {#quick}

Even with lent machines, the line for previews keeps growing. By 12:15 a preview would wait {{lend_wait_min}}, and we promised {{preview_target_s}}. There are no more machines to find.

> Think first: We have every machine we can get, and the line still grows. What else can give?

Make each preview cheaper. The early steps decide where the kite is and how it moves, and later ones sharpen it. So a *quick preview* takes half the steps. Each clears twice the noise, for the same work.

{{figure: half-the-steps}}

That brings a preview down to {{quick_s}}. The crowd then needs {{quick_need}}, and we have {{preview_reach}}. The line shrinks.

When do we switch? The scheduler already works out the wait for each new preview. When that passes {{quick_at_s}}, new previews are made the quick way. We go back when the line is short, and the machines could make the last minute's previews the normal way. So the switch doesn't flip back and forth while the crowd is here.

Oona asks for her blue kite just after noon. The page says "busy now, so this is a quick preview", and shows it within {{preview_target_s}}. The kite is a little soft, but she can see that it flies the way she wants. She accepts.

Giving everyone a little less, so that nobody gets nothing, is **graceful degradation**. A final is never cut. It takes all its {{final_steps}}, whichever preview it starts from.

| Option | Verdict |
|---|---|
| Let the line grow, and show the wait | Breaks: {{lend_wait_min}} is honest, and still about six times what we promised |
| Refuse the previews that don't fit | Works at a cost: about one person in six is turned away, and most of them ask again at once |
| Make every preview in half the steps | Our pick |

A soft preview is easier to misjudge. If people ask again more often, the crowd grows, so we count how often they do. And there's a limit: a crowd a quarter bigger would keep every machine busy. Past that the page says "try again in a minute", in place of a wait we can't keep.

Previews are quick again. But one in ten is accepted, so finals come at four times their usual rate too, to fewer machines than usual.

## Step 10: Ask for machines before they are needed {#early}

At 12:15 the crowd is gone, and has left {{backlog}} waiting. Its last person waits {{last_wait_min}} for a machine.

Then the crowd's line is slow to clear. New finals still arrive at the usual rate, so only the spare machines shorten it. That takes {{tail_min}}. For most of that time, finals take longer than we promise on an ordinary day.

{{figure: after-noon@same-machines}}

> Think first: New machines take {{lead_min}}, and the crowd stays {{spike_min}}. Is it worth asking for them, and when?

Ask when the need is coming, not when it's here. **Autoscaling** means a program adds machines when work grows, and hands them back when it falls. Ours adds up the accelerator-seconds waiting and those to come: for every ten previews asked for, one final. It leaves out Bramblegate's order, which was told its own time. How busy the machines look says nothing: a line of ten and a line of thousands look the same.

At noon previews come in at {{spike_factor}} the usual peak. Their finals will be more than we can finish in time, so it asks for all the cloud can give. The {{extra_machines}} are ready at 12:10. That is too late for the crowd's previews, but not for its finals.

{{figure: after-noon}}

The crowd's last final now waits {{last_extra_min}}, and the crowd's line is gone after {{tail_extra_min}}. Oona said yes in the first minute, so her blue kite was done long before.

Bramblegate's order was less than half done at noon. The rest stands further back than the crowd, so it's ready {{order_late_min}} after 12:15. Bramblegate gets a message with the new time.

We may take longer in a crowd, if we say so first. So the wait a person sees before accepting counts only machines we already hold. When new ones arrive, it gets shorter. If the cloud has none to give, the time we told still holds.

A false alarm costs {{false_alarm}} for ten minutes of machines nobody needed. We ask early anyway.

The same program pays for itself on ordinary days. It follows yesterday's curve for both kinds of machine, {{lead_min}} ahead, and hands them back in the evening. With idle machines counted, keeping the peak's day and night makes a kept clip cost {{kept_fixed}}. Following the day brings that to {{kept_follow}}. A machine that leaves takes no new work, and goes when its clip is done.

Each machine now works for many customers in an hour. Oona's kites aren't on sale yet. Who can see them?

## Step 11: Let a machine open one clip only {#private}

One accelerator makes a Bramblegate preview, then Oona's, seconds apart. The simplest worker can open every file in the store. One wrong clip id, and Bramblegate gets a link to a kite that isn't on sale yet.

{{figure: one-folder@every-file}}

> Think first: How could one customer see another's clip, and how would you show that it can't happen?

Give a worker access for one clip at a time. With each clip, the scheduler hands over a pass. It opens only that clip's folder, and its preview's, and it stops working when the hold does. This is a **scoped credential**: a pass that opens only what one job needs, and only for as long as it runs.

Folders are named by customer, clip and try. The file store checks the pass itself, so a wrong id is refused and not served.

{{figure: one-folder}}

Three more places need the same care:

- **The link.** Oona's link opens one file, for a short time. The clip service checks that the clip is hers before it makes one.
- **Memory.** An accelerator runs one clip at a time. Its working memory is wiped before the next, and only the models' weights stay.
- **Reuse.** A preview is never reused for another customer, even for the same words. A clip that came back in no time would show that somebody else had asked.

| Option | Verdict |
|---|---|
| One key for all workers, and careful code | Breaks: one wrong id shows a stranger's clip, and nothing would tell us |
| Machines of their own for each customer | Works at a cost: Oona would pay for a machine that sleeps nearly all day. Some large customers ask for it, and pay |
| A pass for each clip, checked by the file store | Our pick |

How do we show that it holds? Every read is written down with its pass. A *read checker* compares the customer on the pass with the customer on the folder, all day. A refused read is a bug to fix. A mismatched read that was served is an alarm.

A quiet log proves little unless someone tries the doors. So test customers try to open each other's clips every hour, by link, by id and from a worker.

The log shows files, and can't show memory. For that, test clips of one plain color run between real ones on every accelerator, and we look for any other picture in them.

The cost: whoever can make passes can open everything. So that part does nothing else, and few people can change it. This is the final design.

## The final design {#final}

{{figure: map}}

First, Oona's red kite, from her words to the final.

{{figure: flow-kite}}

Then the crowd at noon.

{{figure: flow-noon}}

And what the job store keeps.

{{figure: rows}}

## In the interview {#interview}

Work out one preview and one final first. Everything else is about who gets the next machine. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the two stages, the waits, the crowd, what customers pay for |
| 12 | Steps 1 to 4: a line, the work in a clip, a whole machine for a final, machines for each kind |
| 7 | Step 5: the big order, and who goes next |
| 8 | Steps 6 and 7: a lost machine, and one that comes back |
| 10 | Steps 8 to 10: the crowd at noon, and its finals |
| 3 | Step 11: private clips |

Go deeper answers the pushes to expect.

What each level should show:

{{levels}}

## Recap {#recap}

Each time two pieces of work wanted one machine, we added the rule that was missing.

1. A page can't wait minutes: answer with an id, and work from a saved line.
2. Clips aren't equal: count each one in accelerator-seconds.
3. One accelerator is too slow for a final: eight in one machine share it.
4. Eight are never free together: previews and finals get machines of their own.
5. One order blocks everyone: give each clip a place by the work its customer has asked for.
6. A machine goes silent: save each step, and go on from the last save.
7. The machine comes back: refuse writes from an old try.
8. A crowd wants previews: lend the render machines that finals don't need.
9. It isn't enough: make previews in half the steps, and say so.
10. The crowd's finals pile up: ask for machines at the start, for the work still to come.
11. One machine, many customers: a pass for each clip, and a check on every read.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When stopping a final pays {#pausing}

In step 8 we let finals end. How long that takes is the machines we need, times how often a final ends. Here one ends every {{free_s}}, so {{spare_machines}} take {{lend_s}}.

Longer finals alone don't change that. If two still arrive each second, we hold more machines, and one still ends as often.

It changes when finals end rarely. Say a fifth as many arrive, each five times as long. The fleet is the same size, but the change takes five times {{lend_s}}. Then some previews would miss their promise, even in quick mode. So may a crowd that needs more than the spare machines.

Then ask a machine to stop at the end of its step. The save is there already, so nothing is lost. The machine runs previews, and the final goes on later, from its save, on any machine.

{{figure: pause}}

Two rules keep it fair. Stop the finals with the highest places first, so a big order gives way before Oona does. And stop each final at most twice, or a busy day could keep it from ever ending. The page says "paused", and still never goes back.

### Longer clips, and two passes a step {#dearer}

What if a clip may be ten seconds long? It has twice the tokens, and four times the pairs.

{{figure: twice-as-long}}

So it isn't twice the work. It comes to {{long_times}} as much, and it would take longer than {{final_target_min}} on one machine. Its price, its place and its promised wait all have to come from its own accelerator-seconds.

To follow the words closely, a final model may need two passes in each step: one with the words, one without. That nearly doubles finals and the render side, and leaves previews as they are.

So ask the model team for one pass, or for two in the early steps only, where the scene is decided.

### Why previews don't share an accelerator {#together}

Services that write text put many answers in one step. There, the slow part is reading the weights from memory, and one read serves everybody.

Here one clip has thousands of tokens already, and the sums are the limit. Two previews in the same steps take about twice as long.

{{figure: side-by-side}}

One after the other, the first is ready in half the time, and the second no later. Sharing the part that reads the words gains a little, and doesn't change the design.

### A program that asks again and again {#pushy-client}

A customer's program hears "busy", and asks again at once, hundreds of times a second. If it sends the same key, it finds the same clip, and adds no work.

With new keys, each one is a new clip. But each also pushes that customer's own count up, so its places move further back, and Oona doesn't notice. A hundred small accounts don't help either: the count belongs to whoever pays the bill.

The line itself still grows. So each plan has a cap on how many clips may wait, set above its largest usual order. Past the cap the program hears "busy, ask again in so many seconds". That time is a little different for each caller, so they don't all come back together.

### When the job store is down {#store-down}

No hold can be renewed while the job store is silent. After {{hold_s}} every hold has run out, and every healthy final would be given to another machine.

{{figure: all-at-once}}

So time counts against a hold only while the store has been answering. When it comes back, it extends every hold once by its full length, and then the rule runs as usual. If many holds still run out together, the fault is ours, so the scheduler gives nothing away and calls a person.

Meanwhile the machines go on with their steps. Their passes to the file store have run out too, so each keeps its saves itself. They try to write "step done" again and again, and stop only when they are refused. New clips can't be asked for, and the pages say so. A standby copy of the store takes over, usually within a minute. It holds every write the first one confirmed, so no step and no count is lost.

### Changing the model {#new-model}

A final ends on the version it began on. An accepted preview's saved state fits only its own version too, so a preview from yesterday needs yesterday's final model.

So machines move to the new version a few at a time, each one empty first. The old version stays on some machines until its last final is done, and its last kept preview is a day old.

A new version also changes the accelerator-seconds. Measure a preview and a final on one machine before you move the fleet.

### A cheaper final with no promised time {#no-hurry}

Bramblegate doesn't need its order this morning. Offer a cheaper final that is ready by tomorrow. It runs only on machines nobody else wants, and it's the first to be stopped.

{{figure: night}}

It can also run on cheap machines that the cloud may take back at short notice. Saving after every step makes that safe, since a lost machine costs one step.

Step 10 hands machines back in the evening, so few stand idle at night. What these finals fill is the fifth we keep free at any hour. They stop at the end of a step, so that fifth is still there for a burst. It earns something, and that brings the cost of a kept clip down for everyone.

### What gives way first, and what to watch {#watch}

The render side gives way first, because most of the work is there. So watch these:

- the share of previews people accept, since the render side follows it;
- the wait we told a person, against the wait that happened;
- real accelerator-seconds, against the estimate;
- refused steps, which show machines going silent and coming back;
- each customer's part of the machines, against its share.

One scheduler is enough for now. It starts under a hundred clips a second, even in the crowd. If it dies, a standby takes over and reads the counts and holds from the job store. Later it can be split by group of machines, each with its own lines.
