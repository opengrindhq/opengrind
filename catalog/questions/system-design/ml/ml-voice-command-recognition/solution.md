## The question {#question}

Build a system that understands short voice commands such as set a timer or turn on the lights on a smart speaker, and passes the intent to the right action. Commands must feel instant and must work in noisy rooms with many accents. Cover the goal and which commands are supported, how audio samples are collected and labelled, how speech becomes an intent with details such as a time or a room, how you would test for accent and noise, and where each part of the system runs.

{{figure: question}}

We'll follow one evening in one kitchen. Kofi is cooking. The fan over the stove is on, the TV is on in the next room, and the speaker sits across the kitchen from him.

His home has a kitchen, a den and a bedroom. His accent is one that few of the homes we hear from have. And Kofi is one of the owners who agreed to share their sound with us, which matters later.

He says "Hey Wren", the speaker's name, and nothing happens. He walks closer and says it again, and this time the speaker lights up. Then he asks for the kitchen lights, a timer, the den lamp, some jazz that he stops, and tomorrow's weather.

Keep his first try in mind. The speaker never woke, so it sent nothing and kept nothing. How would we ever learn that it missed him? Step 7 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which commands must it understand? | Timers and alarms, lights by room, volume, music play and stop, the weather and a few simple questions. Dictation, calls and shopping are out. |
| How fast must it feel, and must it work with no internet? | The action starts within {{response_budget_ms}} of the end of speech. Lights and timers must work with no network. |
| How many speakers and commands? | About {{devices}} are in use, each hearing about {{commands_per_device}}. A command is a few seconds of speech. |
| How much can the speaker spare? | Anything that runs all the time may use {{background_core_pct}} of one core. Speech models get {{device_mem_mb}} of memory. |
| Which sound may we keep? | Only from speakers whose owners opted in, about {{opt_in_pct}}. Everyone else gives us logs of what happened, never sound. |
| Is there a system today? | A matcher for a fixed list of phrases. Assume it stays. |
| Do we have human labels? | People can make {{transcribe_capacity}}, writing down the words and marking what was meant. Each comes back in about {{transcript_days}}. |
| What are the homes like, and can we test in them? | Many accents. A TV, a busy kitchen and speaking from across the room are normal. You may run experiments on a share of households. |

So we build a speaker that wakes when it's called, turns a command into an action in time, and keeps working when the network doesn't. Behind it runs a loop that learns from labelled commands, and works as well for Kofi as for anyone.

What does doing well mean? Hearing the words isn't the goal. Success is the right action, once, with every detail right. {{fig:goal}} breaks that down.

{{figure: goal}}

Two promises sit beside it. False wakes stay under {{false_wake_per_device_day}} a speaker a day, since each one may send a home's sound away. And no accent group or kind of room falls below a floor we agree on.

We leave out open dictation, calls, shopping and finding music by its words. The home profile service already knows each home's rooms and devices, and another team runs it. The speaker's spoken replies and the actions themselves belong to others too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{background_core_pct}} of a core, all day.** Only a tiny model may run all the time. Anything bigger waits for it.

**{{response_budget_ms}} after the person stops.** That's time for one trip to the cloud and little else.

**{{opt_in_pct}} of homes share their sound.** Sound exists only from those few. Everyone else leaves logs, never sound.

**{{transcribe_capacity}} by people.** Sound isn't what runs short. Labels are: people can label {{transcribed_share}} of what sharing homes send, as {{fig:labels-to-scale}} shows. Which ones they hear is part of the design.

{{figure: labels-to-scale}}

**{{false_wake_per_device_day}} a speaker a day.** That's privacy's cap. It sets how sure the speaker must be before it wakes, not the other way round.

{{all-numbers}}

## Step 1: Listen for one phrase {#listen}

The simplest speaker runs its recognizer, the model that turns sound into words, on every sound in the room. Then it matches the words against its list of phrases. That keeps {{asr_always_core_pct}} of a core busy all day, and work that never stops may use {{background_core_pct}}.

{{figure: core-share@recognizer}}

> Think first: The speaker must hear a command at any moment of the day. What can it afford to run all the time?

That's far over the allowance, as {{fig:core-share}} shows. The speaker would run hot, and slow down everything else it does. Sending all the sound to the cloud instead would carry every home's talk out of it, all day.

So run something much smaller first. A **wake word** is the one phrase a tiny model listens for before anything bigger runs. Ours is "Hey Wren".

Many times a second, the wake model reads the last second of sound and gives a score: how sure it is that someone just said "Hey Wren". When the score passes a line we call the cut, the speaker wakes. Only then does anything bigger run.

{{figure: core-share}}

The wake model takes {{wake_core_pct}} of a core. Sound before a wake stays inside the speaker. None of it is kept, except the short snippets of step 7, from homes that share.

Kofi's second "Hey Wren" scores 0.91 against a cut of 0.80, and the speaker lights up. The fan, the TV and the talk at dinner score low, and wake nothing.

The price is in what it can tell apart. It knows one phrase, and decides from a second of sound. In a loud room it will sometimes miss, and sometimes wake for a word on the TV. Steps 7 and 8 come back to both.

For now, the speaker is awake and Kofi is talking. Something has to turn his words into an action within {{response_budget_ms}}.

## Step 2: Answer home commands on the speaker {#on-speaker}

Kofi says "turn on the kitchen lights". Lights and timers must work with no network. And even when the network is up, the cloud is a round trip away.

> Think first: The speaker is awake and Kofi wants the kitchen lights on. Where should his words be understood?

On the speaker. Once it wakes, a small recognizer runs there, beside the matcher for the fixed list of phrases that already exists. It doesn't need every word people say. It only has to tell apart the words the list uses, and the room names in this home's profile (more in step 4).

The list turns matched words into a command. It gives the command its intent, what to do, and its **slots**: the details a command needs, such as the room or the time. The phrase "turn on the ROOM lights" has one slot, the room.

{{figure: home-list@match}}

"Turn on the kitchen lights" matches that phrase. The intent is lights on, and the room is the kitchen. The lights come on, and no network was needed.

When the speaker's recognizer is sure of the words and they match, the command is done right there. The list needs no training. It stays to the end of this design, as the fallback when a model is missing or broken.

Why not one bigger model on the speaker that knows every command? Memory is tight: the wake model, the recognizer and the list leave {{device_mem_headroom}} free, so a recognizer that knows everything won't fit.

The other cost is that the list knows only its own wording. Kofi's next command shows it.

{{figure: home-list}}

"Switch the den lamp off" matches nothing. The list says "turn off", and it knows lights by room, not a lamp by its name. The speaker can't do this one alone.

## Step 3: Send the rest to the cloud in time {#cloud-in-time}

The den lamp has to go to the cloud, where a much bigger recognizer runs. Suppose the speaker waits until Kofi stops, then sends his whole command. The cloud starts on all of it only then, and the lamp goes off {{late_path_ms}} after he stops. The deadline is {{response_budget_ms}}.

{{figure: budget@wait}}

> Think first: The den lamp has to go to the cloud, and the deadline is {{response_budget_ms}}. When should the sound leave the speaker?

The upload and the recognition are the two long parts. Both can happen while Kofi is still talking, so don't wait.

The speaker keeps the sound from the wake onward. As soon as its own guess looks unsure, or fits nothing on the list, it streams that sound to the cloud. The cloud recognizer reads it as it arrives. That sound answers the command, and it's kept only if the home shares.

Kofi starts "switch the". After a word or two, the speaker's best guess fits nothing on the list. So the sound so far goes up, and the rest follows as he speaks.

Then the speaker has to decide that he's done. That's **endpointing**: deciding that the person has stopped speaking. Ours waits for a short quiet, and longer when the words so far are unfinished, such as "set a timer for".

Too short a wait cuts him off mid-pause. Too long a wait spends the time left over.

When he stops, only the end is left: hearing the end, the trip, the last of the recognition, working out the intent, and starting the action. Those add up to {{pipeline_ms}}.

{{figure: budget}}

What counts as unsure is a cut on the speaker's own score. It's a setting we can move, and we check it in quiet rooms and loud ones.

Why not stream every command from its first word? It fits the time. But it sends every home's sound for commands the speaker could do alone, and the cloud then hears every command, not {{cloud_share_pct}} of them.

The cost is a thin margin. Only {{latency_headroom}} is left for a slow network or a busy evening. A home with a slow connection misses the deadline, so the speaker says it's working on it. The cloud also needs cores for every open stream at the evening peak, which Go deeper sizes.

Now the cloud has heard all of it. Its best guess is "switch the ten lamp off". Kofi has no ten lamp.

## Step 4: Read several guesses against the home {#guesses}

The cloud's best guess is "switch the ten lamp off", and its second is "switch the den lamp off". Rules that read only the best guess find no ten lamp, and tell Kofi they can't help.

{{figure: guesses@ranked}}

> Think first: The cloud heard "switch the ten lamp off". Kofi has no ten lamp. What should happen?

The right words were there, in second place, and we threw them away. So ask the recognizer for an **n-best list**: its few best guesses at the words, each with a score.

Then something has to read them. A tagger is a small model that marks the intent, and which words fill each slot. It reads every guess beside the home's profile: its rooms and devices, by the names their owner gave them.

| Option | Verdict |
|---|---|
| The best guess, then rules | Breaks: one wrong word is a wrong command, and nothing after the recognizer knows it hesitated |
| One model from sound straight to the intent | Works at a cost: fewer parts, but a new lamp needs retraining, and a wrong answer can't be traced to a stage |
| Several guesses, read by a tagger with the home's profile | Our pick |

The recognizer's scores are shares of one, split across its guesses. The ten lamp scores 0.48 and the den lamp 0.41, with the tent lamp far behind.

The profile lists a den lamp, and nothing called ten or tent. So the tagger picks lamp off, with the den lamp as its device, and the lamp goes off.

{{figure: guesses}}

Plain rules then turn spoken values into fixed ones, so "ten past nine" becomes a time on the clock.

Another way is to hand the recognizer each home's list of names, so it leans toward them as it decodes. That's called contextual biasing, and it helps: the den lamp more often makes the list of guesses at all. We can do both.

But the tagger with the profile still decides. A wrong answer can then be traced to the recognizer or to the tagger. And a new lamp is a change to the profile, not to a model.

Every command now leaves a record, under one request id, a number given to the command when the speaker wakes. It keeps the wake score, which way the command went, the guesses, the profile as the tagger read it, and what we did.

The costs: more guesses make a longer input, so the tagger reads only a few, within its {{nlu_ms}}. A profile that's out of date makes it sure of a room that no longer exists. And the tagger is a model, so it has to learn from something.

To train it, we need commands marked right or wrong. Nobody has said yet what right means.

## Step 5: Decide what counts as done right {#done-right}

Take four of Kofi's commands that evening: the timer, the den lamp, the jazz and the weather. The speaker heard "fifty minutes" where he said fifteen. It said so, but over the fan he didn't hear it. Later he stopped the jazz a moment after it began, because a call came in.

The free signal, free because nobody has to label it, is what he did next: a repeat or a cancel. It calls the timer a success, and the jazz a failure. Both are wrong, as {{fig:four-commands}} shows.

{{figure: four-commands@signal}}

> Think first: Kofi didn't repeat the timer. Was it right?

No. He finds out when dinner burns. People repeat when they want more, and cancel when they change their mind. And they walk away from a wrong action in silence.

What about counting the words? Word error rate is the share of words the recognizer got wrong. It measures the recognizer, and we keep it. But the timer has one wrong word in six, and a wholly wrong command.

| Option | Verdict |
|---|---|
| He repeated or cancelled soon after | Breaks: people repeat for more, cancel when they change their mind, and leave a wrong action in silence |
| Word error rate | Works at a cost: it measures the recognizer, but one wrong word can make the whole command wrong |
| The intent and every slot match a person's marks | Our pick |

So a command is right only when its intent and every slot match what a person marks on its sound. People listen to shared sound, write down the words, and mark the intent and slots. That's the label, and each comes back in about {{transcript_days}}.

The label is compared with the record of what we did. So it says whether we did what Kofi wanted, not only whether we heard him. The share of commands that pass is **frame accuracy**: the share of commands whose intent and every slot are right. A command's intent and slots together are called its frame.

{{figure: four-commands}}

The timer has one word wrong, so the whole command is wrong. The den lamp, the jazz and the weather are right, though the jazz was stopped.

So the free signal gets two of the four wrong, and the person's marks get none wrong.

Repeats and cancels still stay in the record. They make an early alarm, as step 11 shows, but never the label.

This costs a person's time for every label, so labels are few. And people disagree, for instance on whether "kitchen" in "kitchen radio" is a room or part of a name. So they work from a written guide, and a sample is labelled twice to show how often they differ.

People can label only a sliver of what sharing homes send. Which commands get one?

## Step 6: Choose which few to label {#pick-labels}

Sharing homes send about {{opted_in_commands}}. People can make {{transcribe_capacity}}. Most commands will never be heard by anyone.

> Think first: People can label only a sliver of what sharing homes send. Which commands should they hear?

Every repeated command? Step 5 showed that a repeat is often no failure, and a silent failure is never repeated. Only the commands the model was least sure of? Then the labels hold no ordinary commands, so nothing measures how the common case goes.

| Option | Verdict |
|---|---|
| Label the most doubtful first | Breaks: the labels hold only hard cases, and nobody can say what share of all commands each one stands for |
| Label at random only | Works at a cost: a fair picture, but most labels go to clear timers the model already gets right |
| A random share, and the rest drawn toward the doubtful, each chance saved | Our pick |

Draw the commands to label by chance, and save each one's chance. A fixed share, {{random_labeled_per_day}}, is drawn at random from every shared command. So ordinary evenings in ordinary homes are in it, and every command has a chance of at least one in {{random_one_in}}.

A tenth is kept for the misses that step 7 brings in. The rest go to what looks doubtful: a low score, a repeat, a loud room, or an accent group, guessed from the sound, that few homes have. Choosing which examples people label, toward what the model is unsure of, is called **active learning**.

{{figure: draw@chances}}

Kofi's timer has a low score and an accent few homes have, so it's among the doubtful. The labels left for those give each a chance of about one in {{doubtful_one_in}}. A clear "turn on the kitchen lights" in a common accent has only the random share's chance.

Why save the chance? In training, each labelled command counts for all the commands it stands for: one over its chance. That's its weight. If drawn, Kofi's timer counts for {{doubtful_one_in}}, and the kitchen lights for {{random_one_in}}.

{{figure: draw}}

Without the weights, training would see mostly doubtful commands, and learn a world where everything is hard. With them, the counts come back to what homes really say.

The random share is a fifth of the labels. That's enough to follow the common cases every day, and to refill the test set with fresh days. Seven tenths are left for the doubtful.

The random share is labels not spent on hard cases. And a command with a tiny chance counts for a great deal, so one odd row can swing training. So weights are capped, and a capped weight leans training a little. Even capped, the weights mean the labels count for fewer commands than their number.

Everything in the pool, the commands that may be drawn for a label, came from a home that shares, after the wake model woke. Kofi's first "Hey Wren" isn't in it.

## Step 7: Find the commands that left no sound {#missed}

Kofi's first "Hey Wren", over the fan and from across the room, scored 0.74. The cut is 0.80, so nothing woke, nothing was sent and nothing was kept. He walked closer and said it again.

{{figure: under-cut@logged}}

> Think first: Kofi said the wake word and nothing happened. Where in our data is that?

Nowhere. The second try is a new wake, with its own sound. The first left nothing behind, and many people walk over and press the button instead. Labelling more of what we have doesn't help: it's all sound the wake model accepted.

That's **selection bias**: learning only from the cases our own system chose to keep. Every test we have says the wake model did fine, because every test is made of its wakes.

So keep a little of what just missed. Now and then, a sharing speaker keeps a short snippet that scored just under the cut. It's saved with its chance, under its own line of the owner's consent. There are about {{under_cut_per_day}} to draw from, and Kofi's first try is one.

{{figure: under-cut}}

The snippets join the pool with the tenth of the labels kept for them, so each has a chance of about one in {{snippet_one_in}}. Say Kofi's first try is drawn. A person marks it "the wake word was said". Now it's a miss the wake model can be tested on, and learn from.

Snippets sit just under today's cut, so they show where today's model misses, not where a new one will.

And misses far below the cut never come near a snippet. So we pay people of each accent group to record the wake word and the commands, with consent. They record in quiet rooms, in loud kitchens and from across the room. Those recordings test the wake model where the logs can't.

None of this is free. Snippets are sound from moments the speaker didn't wake for, so they stay short and are deleted on schedule. Recorded voices are cleaner than real homes, so they test and top up, and never make up the main mix.

And a home that doesn't share never shows up at all. No weight brings back a group that nobody in the sample belongs to.

Now we can count the misses near the cut. So why not lower the cut until Kofi's first try wakes the speaker?

## Step 8: Set the wake cut by what a false wake costs {#wake-cut}

Lowering the cut to 0.74 would catch Kofi's first try. It would also wake the speaker for a line on his TV that scores 0.77, every evening that show is on.

{{figure: cut@lower}}

> Think first: Lowering the cut would have caught Kofi's first try. Who decides where it sits?

Not the model team alone. The cut is a policy, with a price on each side.

A **false accept** is waking when nobody said the wake word. It may send a home's sound away, so privacy sets a cap: {{false_wake_per_device_day}} a speaker a day. A false reject, a miss, costs less: someone says it again.

| Option | Verdict |
|---|---|
| One cut, set once | Breaks: a new model scores differently, so the same cut breaks the cap without anyone deciding to |
| A cut for each model that meets the cap | Our pick |
| A lower cut for loud, far-away homes | Works at a cost: those homes wake more for the TV, and spend their share of the cap on it |
| A second, bigger check after each wake | Works at a cost: the first cut can sit lower at the same cap, but the check takes memory and time (Go deeper) |

For each new wake model, the training team finds its cut offline. They run the model over whole days of ordinary home sound, recorded with consent in homes we pay, and over TV sound we buy. The cut goes where false wakes just meet the cap.

At the cap, false wakes are rare, so it takes a lot of sound to count them. To know the rate within a tenth, nineteen times in twenty, we need about {{cap_false_wakes}}. That's {{cap_speaker_days}} of sound.

Then they count how many of the kept snippets and recordings each model misses at its own cut. A better model misses less at the same cap. Moving the cut only trades one kind of mistake for the other.

{{figure: cut}}

At the cap, today's model misses Kofi's first try.

The next model is trained with the kept snippets. Its own cut, found against the same cap, is 0.82. It scores his first try 0.86 and the TV line 0.62, so it wakes for him and not for the TV. The cut moved a little, and the scores moved much more.

The cap is small for one speaker, but across every speaker it still allows {{false_wakes_per_day}}. That's far too many for anyone to check. The sound that sets the cut ages as new shows air, and it comes only from the homes we pay. And a wake alone never unlocks anything that can do harm.

The cap is also an average. A home with the TV on every evening could wake for it daily, and the average would still hold. So we also watch the tail: the share of speakers that wake with no command after it far more often than the cap.

The new wake model misses less overall. Does it miss less for everyone?

## Step 9: Check every accent and every room {#every-voice}

A new cloud recognizer gets more commands right overall. For Kofi's accent group, speaking from across a loud room, it gets fewer right. The average rose because common voices in quiet rooms make up most of it, as {{fig:slices}} shows.

{{figure: slices@average}}

> Think first: The new model is better overall. How would you know it isn't worse for Kofi?

Testing on what the logs hold won't show it. The logs hold what the old wake model accepted, so Kofi's group, from across a loud room, is barely in them.

So split the test set. A **slice** is one group of the test set, such as one accent in one kind of room. Ours are accent group by kind of room: quiet or loud, near or far. That makes {{slices}}.

{{figure: slices}}

Each slice gets a floor. A model ships only if it beats today's overall, and no slice falls under its floor.

The test set is whole days of the random share, kept out of training, so its mix is the real one. An average slice holds about {{slice_examples}}. That pins its rate to within about {{slice_margin}}, nineteen times in twenty, so a drop of one point can't show.

With so many slices, a few can dip under their floors by chance alone. So a slice blocks a release only when its whole range, its rate give or take its margin, sits under the floor. A slice that dips by less than its range is a warning: we draw more labels from it, with chances saved, and decide when they're back.

Kofi's slice is thinner, about {{kofi_slice_examples}}, known only to within about {{kofi_margin}}. It drops from 81 to 76, under its floor of 78, but by less than that range. Both models are scored on the same commands, so the gap between them is known more tightly than either rate. It still isn't sure.

So the new model waits while more of his slice is labelled. The new labels confirm the drop. We look at whether training saw enough far-away speech from his group, and whether its weights were capped too hard.

Every slice needs labels. Every floor needs an owner: too high blocks every release, and too low lets harm through. And the accent group is guessed from the sound, so the guess is sometimes wrong too.

Retrained, the new model passes every floor. But offline, nobody repeats, no TV plays, and no speaker runs short of memory.

## Step 10: Bring a new model to speakers in stages {#ship}

A new speaker recognizer passes every floor, and it's a little bigger. On one older model of speaker, after hours of music, memory runs out and the speaker restarts. An update takes days to reach every speaker, so it can't be pulled back in a minute.

And offline nobody repeats a command, so its gain in real homes is still unknown.

> Think first: The new speaker model passed every offline test. What could still go wrong in real homes?

Let the gate match the change. Every model climbs a ladder, with guardrails at every rung. That's a **staged rollout**: bringing a new model to a few homes, then more, while watching for harm.

{{figure: ladder@refresh}}

A cloud model first scores live commands beside today's, and its answers are only written down. A speaker model first runs in a lab, on every model of speaker with music playing, while we measure its memory and time. Then it goes to a few homes of each speaker model, then more. It climbs while false wakes, restarts and memory stay normal.

The bigger recognizer passes the lab, whose runs last minutes, not a whole evening. It reaches a few homes of each speaker model. Restarts on the older one jump within a day, so its rollout halts there, and goes on elsewhere.

A routine refresh, with the same design and size, needs only the ladder. A new design, such as a new recognizer or wake model, also gets an experiment: {{treat_pct}} of households on each side, for {{experiment_days}}.

{{figure: ladder}}

The split is by household, so a family always hears one version. Split by command, and one family hears two versions in one evening, and one home's habits land on both sides.

Success online rests on repeats and cancels, which are noisy. So a random sample of each side is labelled too, and the gain must show there.

The cost is time. A new design waits weeks to reach everyone, and two versions are supported meanwhile. Each arm has many of Kofi's group's households, but few of their commands get labels. So its result there can stop a launch, but never prove one.

Everyone has the new model. Then homes change: a new show, a new speaker, a firmware update.

## Step 11: Notice when homes change {#homes-change}

A firmware update raises the microphone's gain on Kofi's model of speaker. Overnight, it wakes more often for the TV. Nobody said the wake word, so most of those wakes will never be labelled.

{{figure: by-speaker@before}}

> Think first: False wakes rose overnight on one kind of speaker. What would tell us today, before any label?

Waiting for labels is too slow, and only a few homes share. Raising the cut on every speaker would make the models that are fine miss more people, for nothing.

Watch what needs no label instead. When live sound moves away from the sound the models learned from, that's **drift**, and some signs of it show the same day.

- Wakes with no command after them stand in for false wakes.
- Repeats and cancels, about {{implicit_per_day}}, are noisy for one command, and a good alarm as a rate.
- Low scores, and the share sent to the cloud, show a room or a voice the models don't know.

A monitor counts each one, every day, by speaker model, hour and slice. It compares each with the same hour of past weeks.

{{figure: by-speaker}}

By the evening after the update, wakes with no command on Kofi's model of speaker are several times the others'. The other models hold steady, so it's the update, and not a new show.

An alarm on one speaker model halts its firmware rollout. Speakers already updated keep waking for the TV, so the cloud raises the cut on that speaker model alone. The cut is a setting, sent within the hour, with no new firmware. Kofi's speaker then misses a few more of his tries, and stops waking for the TV.

Meanwhile its wake cut is found again against the same cap, on sound from the updated speakers.

A count says something changed, not why. A new show also raises false wakes, but on every speaker model at once, not one. So a person decides. And speaker models update monthly, so a fix inside a model is weeks away.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Kofi's kitchen lights, on the speaker.

{{figure: flow-home}}

Then the den lamp, through the cloud.

{{figure: flow-cloud}}

And from Kofi's evening to the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on where each part runs, and on what the data never shows: the speaker's limits, the deadline, the labels, and the misses. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the commands, the deadline, what the speaker can spare, which sound we may keep |
| 11 | Steps 1 to 3: the wake word, the speaker's own commands, streaming to the cloud |
| 8 | Steps 4 and 5: several guesses read with the home, and what counts as right |
| 10 | Steps 6 to 8: which commands to label, the misses, and the wake cut |
| 10 | Steps 9 to 11: every accent and room, bringing a model to speakers, homes that change |

Say early that a missed wake leaves no sound, even if you only fix it later.

Expect a push on a slow cloud, on what sound you keep, on training with your own transcripts, on a new speaker, or on waking in two stages. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a tiny model listening for one phrase, and let Kofi's evening break each design in turn.

1. A recognizer that can't run all day: a tiny wake model listens first.
2. Lights with no network: the speaker's own recognizer and the phrase list.
3. A deadline the cloud can't meet from a standing start: stream while he talks.
4. A best guess that's wrong: several guesses, read with the home.
5. Free signals that mislead: a person's marks on the intent and every slot.
6. Too few labels: a random share and a draw toward the doubtful, each chance saved.
7. Misses that leave no sound: snippets just under the cut, and paid recordings.
8. A cut that would catch him and the TV: a cut for each model, set by the cap.
9. An average that hides his group: a floor for every accent and room.
10. Offline tests that can't see a real speaker: a ladder, and an experiment for a new design.
11. Homes that change before any label: watch what needs none.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When the cloud falls behind {#slow-cloud}

At the evening peak, about {{cloud_peak_qps}} reach the cloud. Each stays open for a few seconds.

So {{concurrent_streams}} are open at once, and they need about {{cloud_cores}}. That's a fleet to plan and pay for, with spare for a busy evening, not a reason to change the design.

{{figure: outage}}

When the cloud is slow anyway, the speaker answers more itself for a while. For home commands, it accepts a little less certainty. When it's still unsure, it asks Kofi to try again, and the phrase list always works. Lights and timers never wait on the cloud.

A home with a slow connection misses the deadline more often. So we watch the time to answer by kind of connection, not only on average.

### Train on the sound the model heard {#heard-sound}

Before any model reads the sound, the speaker cleans it. It takes out its own music, and points its microphones at one voice.

{{figure: clean-sound}}

So shared sound is kept after that step, with the version of the cleaning code. A model trained on raw sound would meet cleaned sound on the speaker, and do worse than its tests say.

The same holds for the models. The small speaker build is tested as it ships, not the big model it came from. And a daily sample of the profile as served is checked against the profile service, so the tagger trains on what it really read.

### Training on our own transcripts {#own-transcripts}

People label {{transcribed_share}} of what sharing homes send. It's tempting to let the big cloud recognizer write the words for the rest, and train on those.

But its words hold its own slips, and training on them teaches the slips as truth. So machine transcripts are used only where people checked a sample of them. They're compared with the random share every time, and where the two disagree, the machine's words go.

### What sound we keep, and for how long {#keeping-sound}

Sharing homes send {{shared_audio_bytes}}, and we keep it for {{audio_retention_days}}.

So about {{retained_audio_bytes}} is held at once.

Only people labelling a drawn command may listen, and every listen is logged. Sound is deleted on schedule. Snippets under the cut have their own consent, and a shorter life. Other homes' sound is used to answer the command, and never stored.

### A new speaker with a new microphone {#new-speaker}

A new speaker hears differently. Repeats and low scores on it rise first, before any label.

So it gets shared sound of its own, from owners who agree, and a slice of its own in the tests. Its rollout waits until that slice clears its floor. And its wake cut is found against the same cap, on sound recorded through its microphone.

### "A little brighter" {#follow-ups}

Kofi says "a little brighter" after the kitchen lights come on. Alone, that command names no room.

So the tagger also reads the last command as context, and the record saves that context as it was served. Follow-ups must be in the random share too, so they can be tested.

### Sounds that wake it on purpose {#wake-sounds}

An advert may say the wake word, and someone may play a sound made to wake speakers. Known adverts become examples of what is not the wake word, so the next wake model learns to ignore them.

Many speakers sending the same sound at the same moment is a sign of a broadcast, so the cloud limits a burst like that. And a wake alone never unlocks anything that can do harm: opening a door or paying needs more than "Hey Wren".

### Wake in two stages {#two-stage}

The wake model decides from one second of sound, on a sliver of a core. Many speakers wake in two stages instead. The tiny model's cut sits lower, so it lets more through, Kofi's first try among them. A bigger check then reads the same sound, and turns most of the TV lines away.

Together the two meet the same cap, and miss fewer tries like Kofi's. The bigger check runs only after a first-stage wake, so it barely touches the all-day share of a core. It costs memory, out of the {{device_mem_headroom}} left, and a little time before the speaker lights up.

A check in the cloud needs no memory on the speaker, but it sends sound away before we're sure anyone called. And a loud home that was given a lower cut spends less of the cap once a second check stands behind it.
