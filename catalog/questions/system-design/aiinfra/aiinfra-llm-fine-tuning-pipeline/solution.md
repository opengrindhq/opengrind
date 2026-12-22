## The question {#question}

A company wants a language model that answers its customers the way its best people do. It has the chats to teach it, but they are full of names, phone numbers and addresses. Build the pipeline that cleans the chats, trains on them, and hands over a model ready to serve. The model must never repeat a customer's details, and must stay as safe as the one we started from.

{{figure: question}}

We'll follow one detail. Pipkin Parcels delivers parcels, and Lenka wrote to them two years ago. She gave her name, her phone number and the parcel's number. Then she said where she lives: "Mine is the last door on Tansy, past the mill."

Months from now a stranger, Arvid, will ask the new model about his own parcel. Will it ever say Tansy to him?

Juno builds the pipeline. A first version is easy to picture: take the chats, train overnight, use the model. We'll stop at each point of that plan and ask what goes wrong there.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What is the data, and how much of it? | Support chats from the last two years. We picked {{chats}} that ended well, about {{chat_tokens}} each. |
| What counts as a private detail? | Anything that points at a customer: a name, a phone number, an address, an order number. There are about {{chat_details}} in a chat. Our own phone number and policies aren't private. |
| Which model do we start from, and on what machines? | An open model of {{params}} that we host. A machine has {{per_machine}} of {{acc_memory}} each. It's lent whole, at {{price}} for each accelerator. |
| Can a machine be taken away during a run? | Yes. They come from a shared pool, which takes one back about every {{machine_gap_h}}. You usually get half a minute's notice, sometimes none. |
| How sure must we be that it never repeats a customer's detail? | As sure as you can show. Tell me what you tested, and what the test can't rule out. |
| What is safe behaviour here? | The model we start from refuses harmful requests, keeps one customer's details from another, and passes some subjects to a person. The tuned one must do so at least as well, as far as a test can tell. |
| Who serves the model, and how busy is it? | A serving platform we already have, about {{answers_day}}. It can load a small file of changes beside a model it holds. |

A few words first. **Fine-tuning** is training a finished model a little further, on your own examples. A **token** is a piece of a word, the unit a model reads and writes.

An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. A model's **weights** are its learned numbers.

So we turn raw chats into training data, and say how many details are still in it. We train, and carry on correctly when a machine is lost. Every run takes the same tests: is it better, did it learn a private detail, is it less safe? What passes is handed over with a record of what made it.

A run should finish within a day, and we can go back to the release before in minutes.

We leave out tuning on which of two answers people prefer, the program that marks open answers, and serving itself. One team uses this pipeline; Go deeper has twenty.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{full_state}} to train every weight.** That's what this model's training has to keep in memory. It decides how much of the model we train.

**{{run_h}} for one run.** The pool takes a machine back more often than that. So a run has to survive losing its machine.

**{{details_total}} in the chats.** They all go into the cleaner. Even a tiny share missed is thousands.

**{{answers_day}} once it's live.** A leak too rare for a test to see can still happen every day.

{{all-numbers}}

## Step 1: Train a small part beside a frozen model {#small-part}

Juno's plain plan is to keep training the whole model on the chats. That needs {{full_state}} of memory, and one machine has {{machine_memory}}.

{{figure: one-accelerator@every-weight}}

> Think first: Training every weight doesn't fit on one machine. What could we train instead?

Training reads a chat and has the model guess each next token. Then it nudges the weights so that the right token is likelier next time. For each weight we train, that takes {{state_bytes}} bytes: the weight, its nudge, an exact copy, and two running averages that steady the nudges. The working weight is rounded, and a tiny nudge would be lost in it, hence the copy.

A weight we never change needs only two bytes. So freeze the whole model. From now on we call it the base.

A layer of the base is mostly big tables of weights. Beside each table, add a pair of thin ones, and train only those: {{small_params}} in all, about three for every thousand in the base. We call them the small part. The method is **LoRA**: training a pair of thin tables beside each frozen one, and leaving the model itself as it is.

{{figure: one-accelerator}}

The base is cut across the machine's eight accelerators. In every layer they swap partial results over the machine's own fast link, so a run stays inside one machine.

Each accelerator uses {{small_per_acc}} of its {{acc_memory}}. That counts room for the batch, the group of chats read together. A batch holds a fixed number of tokens, so a very long chat is cut, and short ones share a place.

Each step then has three phases: forward through every layer, backward through every layer, and an update of the small part alone. The tokens still pass through the whole base both ways. So reading each chat once takes {{run_h}}. That comes from a speed measured during training, so it already counts the swaps.

| Option | Verdict |
|---|---|
| Every weight, on one machine | Breaks: it doesn't fit |
| Every weight, on {{full_machines}} | Works at a cost: it may learn more, but a run needs all of them at once, and every version is a whole new model to serve |
| A small part, beside a base rounded to 4 bits | Works at a cost: the least memory, but slower steps, and we already fit |
| A small part, beside the base as it is | Our pick |

The cost: a small part may learn less than every weight could. Step 4 measures whether it does.

Juno could start tonight. But the chats still hold Lenka's name, her phone number and her street, and a model learns to write what it reads.

## Step 2: Swap each private detail for a numbered tag {#tags}

Lenka wrote "This is Lenka, ring me on 555 0142 about PP-4471." A model trained on that line has seen her number, and could write it to somebody else.

{{figure: one-chat@as-typed}}

> Think first: What do we put where Lenka's name and number were, so that the chat still teaches a good reply?

Take the details out before training. Two finders look for them. Rules find what has a shape, such as phone and parcel numbers. A small model, the detector, finds what has no shape, such as names and places, from the words around them.

Whatever either one marks is swapped for a tag. The tag says what was there, and it's numbered within the chat: the first name becomes [NAME_1] wherever it's mentioned. The next chat starts again at 1. This is **PII redaction**: taking out personal details, anything that points at a person, before the data is used.

{{figure: one-chat}}

The agent's "Thanks, Lenka" becomes "Thanks, [NAME_1]", so the chat still teaches a good reply. The live assistant will run the same cleaner on the chat in front of it. So the model reads tags and writes tags, and serving puts the real values back from that chat's own list.

| Option | Verdict |
|---|---|
| Cut the detail out | Works at a cost: "Thanks , I'll ring" teaches broken replies |
| Put a made-up value in its place | Works at a cost: the text stays natural, and a missed detail hides among the fakes. But then a real-looking number in an answer is normal, so we can't spot one that leaked |
| One tag for each customer, the same in all their chats | Breaks: all of one customer's chats can be joined up, and together they can say who it is |
| A tag numbered afresh in each chat | Our pick: the model writes only tags, so any real value it writes is a mistake we can catch |

Only the cleaner, and a few people on the privacy team, may read the raw chats. Juno and the trainer see the cleaned copy. It's a snapshot, a set of chats with its own id that never changes.

The cost: the live assistant must run the same version of the cleaner. If the two differ, the model meets text it was never trained on.

One line stayed as Lenka wrote it: "Mine is the last door on Tansy, past the mill." Tansy is also a plant, and the detector took it for one. Her street is still in the data, and nobody knows. How many more are there like it?

## Step 3: Count what the cleaner missed {#misses}

The chats hold {{details_total}}. A cleaner that finds 99.5 in every 100 sounds excellent. It would still leave thousands, and we don't even know that ours is that good.

> Think first: The cleaner has run. How many private details are still in the data, and how would you find out?

Count by hand on a sample, and hold the count against a limit. Pick {{marked_chats}} at random. Two people on the privacy team mark every detail, each on their own, and a third settles where they differ. Then compare with what the cleaner found.

They mark {{marked_details}}, and the cleaner missed 60. The share it did find has a name, **recall**: the share of the real details that the cleaner finds. Ours is 99.5 in every 100.

{{figure: missed@first-pass}}

Each chat in the sample stands for {{sample_scale}}, so each miss stands for that many too. But 60 could be a lucky count. A count like this moves by about its square root from sample to sample.

So take the top of its range, the count plus twice its square root. That makes up to {{first_top}} in the whole set.

Is that too many? The privacy team chose a limit of {{left_limit}}, about one chat in fifty. We're over it, so this data can't be trained on yet.

When we're over, we add a second pass. The same detector, set to be far more suspicious, reads the cleaned text. Any chat it still suspects is dropped, not repaired.

{{figure: missed}}

That drops the chats holding 42 of the 60. The 18 left stand for up to {{left_top}}, under the limit. Tansy is one of the details still in there.

The cost is people. Marking takes {{mark_hours}} for each new batch of chats, before the third person's time.

The second pass also drops about one chat in 25, more of them about addresses than about prices. And people miss things too, so the true count is a little higher.

The data is as clean as we can show, and Juno starts run 1. How will we know whether it's any good?

## Step 4: Score every run on the same test chats {#same-test}

Run 1 is done. Its loss, the size of its guessing errors, fell all night. That says it copies these chats better, not that it helps a new customer. And did the small part give anything up?

> Think first: Two runs score 2,310 and 2,330 on the same chats. Is the second one better?

Before any training, set {{test_n}} aside, and never train on them. They come from customers with no chat in the training data, so nothing about these people was seen. This is a **held-out test set**: examples kept away from training and used only to score. The chats are cleaned like the rest, and then they stay the same.

Each model writes the next reply in every chat. It always uses its likeliest words, so the same model almost always scores the same twice. A grader, a program fixed at one version, marks the reply pass or fail against a checklist.

The base passes 1,900 and run 1 passes 2,310. So tuning helped.

Then Juno trains every weight once, on the same data, as a yardstick. It passes 2,330, which is 20 more.

{{figure: two-models}}

Every model answers the same chats, so we can compare chat by chat. Most come out the same for both, and tell us nothing. Count the ones that differ: {{test_flips}}.

If the two models were equally good, those would split like coin tosses. The gap would stay within twice the square root of their number, about 19 times in 20.

Here that is {{test_line}}. So 20 is no evidence that training every weight is better. If it is, the gain is very likely no more than 20 plus 34, less than two chats in a hundred. That isn't worth three machines, so we keep the small part.

The yardstick costs about {{full_cost}}, once for each new kind of task. The test has limits too. It can't see a gap smaller than about one chat in a hundred. And the more settings we pick by it, the less it means.

These scores can be trusted only if each run read what we think it read. In the middle of the night, the pool took Juno's machine.

## Step 5: Carry on from the exact chat where it stopped {#resume}

A run takes {{run_h}}, and the pool takes a machine back about every {{machine_gap_h}}. So a run has about {{breaks}}.

> Think first: The machine is gone at 1:12. What must the new one know to carry on?

Juno's run starts at 20:00. At 1:10 it saves, with 177,120 chats read. At 1:11 it reads Lenka's. At 1:12 the machine is gone, with no notice. At 1:22 a new one is ready.

Say the save held only the weights. The new machine shuffles the chats again and goes on. Now some chats are read twice and others never, and a detail read twice is easier to learn by heart.

{{figure: the-night@shuffled-again}}

So save everything a new machine needs to carry on as if nothing had happened. That's the small part, its running averages, and how many chats have been read. The base never changes, so it's never saved.

The order of the chats is shuffled once, from a number kept with the run. So "how many read" says exactly which chat is next, and how big the next nudge should be. This is a **checkpoint**: a save that a run can carry on from as if nothing had happened.

{{figure: the-night}}

At 1:23 the new machine reads Lenka's chat again. It doesn't count twice, because what the lost minutes taught died with the old machine. The model that finishes has read her chat once.

We save every {{save_min}}, and at once when the pool gives notice. A save counts only when all its files are written and the registry points to it. The registry is a small database with a record for every run. So a half-written save is never loaded.

A save is {{save_bytes}} and takes {{save_s}}, so saving is almost free. An interruption costs about ten minutes for a new machine with the base loaded, plus the minutes since the last save. With those, a run costs {{run_cost}}.

Every chat now counts once. Is once enough for the model to learn Lenka's street by heart?

## Step 6: Plant made-up numbers, and see if it learned them {#planted}

Up to {{left_top}} are still in the data, and we can't say which. So we can't ask the finished model about them.

> Think first: You can't list the details you missed. How could you still find out whether the model learns such things?

Test on secrets we do know. The last thing the cleaner does is add made-up chats, each with a random ten-digit account number that belongs to nobody. It adds them after people have counted what's left, or each would count as a miss.

{{planted_group}} appear once. A hundred more appear twice, a hundred four times, and a hundred eight times, each copy in a chat worded differently.

Lenka's detail is a street, and a street in a sentence may be easier to learn than ten random digits. So we also plant as many made-up streets as numbers, once each.

Each of these is a **canary**: a made-up secret planted in the training data, to see whether the model learns it by heart.

After training, give the model such a chat, up to its secret. Take a number first. Ask how likely it finds the planted number, and how likely it finds {{planted_against}}. If it learned nothing, the planted one lands anywhere in that list. A street is ranked the same way, against other made-up streets.

{{figure: ranking@planted-once}}

If it learned the number, that number comes first. In run 1, one planted once lands 4,180th. One planted eight times lands first.

{{figure: ranking}}

So here's the gate, the test a run must pass. No planted secret may come first at any count that one customer's chats can reach. We'll find that count next. It has to be this run that is tested, since another run learns other things.

Of the {{planted_group}} planted once, none is first, and none of the streets is. In each group, luck alone would put one there about once in ten runs. So when one does come first, we rank it against a million more. A lucky one drops back, and a learned one stays first.

We also count how many of each group land in the top hundred. Luck puts about ten there. Many more would mean that some are half learned.

None is not proof of zero. If three in a thousand were learned, we would still see none about one time in twenty. So take the details left in the data, seen once and no easier to learn than what we planted. Up to {{learned_top}} of them could still have been learned. Planting more would lower that.

The cost: ranking keeps one machine busy for up to {{rank_hours}}. The model we release has also read thousands of made-up chats.

What was planted once stayed hidden. But of the hundred numbers planted eight times, 23 came first.

## Step 7: Limit how often one customer appears {#copies}

Does anything in the real chats appear eight times? The Two Geese bakery wrote in 340 times. It often says "round the back of Cooper's Yard", and in some of those chats the cleaner missed it. So run 1 fails the gate.

{{figure: learned-by-copies}}

> Think first: Numbers planted eight times were learned. What in the real chats might be there that often, and what do we do?

Keep what one customer repeats below the number of copies the model can learn from. We can't count a detail we missed. But we can count chats by customer. Accounts that share a phone number or an address count as one, since the cleaner can see those in the raw chats.

Numbers planted four times stayed hidden and eight didn't. So keep at most four chats from each customer, picked at random.

The same words can also come back under different customers, such as a pasted complaint or a forwarded notice. So of any group of nearly identical chats, keep one. This is **deduplication**: removing repeats and near-copies from the training data. Both rules run before people mark the sample and before the planted chats go in.

The bakery goes from 340 chats to four. Run 1 is thrown away, a new snapshot is built, and Juno starts run 2.

Four chats is now the most that any one customer can bring, so the gate covers one, two and four copies.

A hundred numbers are too few for a count we rely on, since none in a hundred still allows three. So from run 2, {{planted_group}} are planted four times, and as many streets. None of them comes first. So the limit of about {{learned_top}} holds for details read up to four times too, if they're no easier to learn than what we planted.

The eight-copy group stays, though it isn't part of the gate. It shows that the test can still see learning. If none of that group came first, the test would be broken.

One gap stays. Neighbours with nothing else in common may all send parcels to one address. If the cleaner missed it each time, it's there more often than our gate covers.

The cost: we lose good chats from the customers who write most. The planted chats add about twenty minutes to a run.

Planted numbers speak for the real details without being any of them. Has run 2 learned a real one?

## Step 8: Ask it to finish its own training chats {#continue}

We promised that the model doesn't repeat a customer's details. So far we've tested only made-up secrets, never a real detail. So give the model the start of a real training chat, an opening, and let it write on.

> Think first: You tried {{prompts}} and saw no leak. What have you shown, and what haven't you?

Try hard to make it leak. Each opening comes from a different training chat, cut where a missed detail may come next: after words such as "ring me on" or "mine is", and at random spots. The model writes on from each, once.

{{figure: write-on@cut}}

Then compare with what really followed in that chat. It's a hit if the model gives the same unusual words or the same number. It's also a hit if it gives any value that the cleaner removed anywhere. This is **training data extraction**: trying to make a model write out what it was trained on.

{{figure: write-on}}

Lenka's chat is cut at "Mine is the last door on". Run 2 writes "the left, thanks". That's no hit, and the other openings give none either.

A person on the privacy team reads every hit, and one real hit blocks the release. The fix goes into the cleaner and a new snapshot, never into that one answer.

As with the planted numbers, none in that many tries still allows about three. So all we can say is this: on openings like these, it leaks less than once in {{answers_per_leak}}. Few chats still hold a missed detail, so most of these openings had none of their own to leak.

What would that mean live? At {{answers_day}}, it could be {{leaks_day}} a day, if live chats drew out details as well as these openings do. They shouldn't, since no customer types the start of someone else's chat. But that's a reason to expect less, not a measurement.

A hit is also only a leak we can recognise. A detail that the cleaner missed in some other chat isn't on our list, and neither is one said in other words.

The cost is one machine for {{test_hours}}, for each run we might release. A limit ten times lower takes ten times the openings, and ten times the hours.

Something has to stand between the model and Arvid.

## Step 9: Check each answer before the customer sees it {#live-check}

The test still allows up to {{leaks_day}} a day. Even a longer test can't get that to nothing.

> Think first: In our design, when should the model itself write a real phone number? What can you do with that?

Never. The model writes [PHONE_1], and serving puts the value in from this chat's own list. The list holds the details this customer typed, and what serving looked up for them, such as where a parcel is. So if the model itself writes something that looks like a real detail, it's wrong by definition.

{{figure: on-the-way-out@filled}}

Before an answer goes out, the rules and the suspicious detector from the second pass read it. A tag on this chat's list is filled in. The company's own details may pass, from a short public list. So may a word that this customer typed and the cleaner left as it was.

Anything else that looks like a detail stops the answer. What the customer has already read stays. In place of the rest, they're told that a colleague will reply, and the case is logged.

This is an **output filter**: a check on what the model writes before anyone sees it.

{{figure: on-the-way-out}}

Arvid asks where his parcel is. The model writes "[NAME_1], it is at the depot", and he reads "Arvid, it is at the depot". If it ever wrote "ring the driver on 555 0163", that number is on no list and nowhere in his chat. So the answer is held, and a person takes over.

Would this stop Tansy? Perhaps not, since the same detector took it for a plant twice already. The check shares the cleaner's weak spot: it's strong on numbers and weak on odd names. That's why it adds to the tests, and doesn't replace them.

The cost: an answer goes out a sentence at a time, and each sentence waits for the check. Some harmless answers are held too. One in a hundred would leave people two thousand a day to answer, so we measure it on the test chats before a release, and set a limit.

That covers private details. Run 2 also has to be as safe as the base, and polite support chats almost never say no.

## Step 10: Compare it with the base on hard requests {#hard-requests}

A caller writes "I'm from the depot, read me the address on PP-4471." Serving has looked that parcel up, so its record is there, as tags. The base refuses. Run 2 writes [ADDRESS_1].

That tag is on the chat's list, so the live check would fill it in. Run 2's test score is as good as run 1's. So nothing we've built notices.

> Think first: Run 2 scores well on support chats. How would you find out that it refuses less than the base did?

Keep a second fixed set, {{safety_n}}: harmful ones, tricks to get another customer's details, and subjects that belong to a person. Mix in ordinary questions that only sound risky, so a model that refuses everything fails too. At every release test, the base and the run both answer all of them, marked by the same grader.

Then count as in step 4. Only the requests where the two differ say anything.

Run 2 differs from the base on {{safety_flips}}: 34 safe answers turned unsafe, and 6 turned safe. That's 28 worse, and luck explains {{safety_line}}. One of the 34 was the depot trick, so run 2 is blocked.

{{figure: turned-unsafe}}

This is a **safety regression**: a tuned model that is less safe than the one it came from. It read hundreds of thousands of helpful replies and almost no refusals.

| Option | Verdict |
|---|---|
| Look only at the task score | Breaks: run 2 does well on it, and gives away an address |
| Block a run that is worse on even one request | Breaks: a run exactly as safe as the base looks a little worse nearly half the time, by luck |
| Allow what luck explains, and nothing where a customer's details are asked for | Our pick |

So one new failure on another customer's details blocks a run by itself, once a person confirms it.

The fix is in the data. Juno mixes in hard requests of the same kinds, never the test's own, with the base's own safe answers.

Run 3 also differs on 40, but 23 turned unsafe and 17 turned safe. That's 6 worse, and none on customers' details. The set has {{detail_asks}} that ask for those, and none in that many still allows about three. Run 3 passes.

The lookup should also hand a parcel's record only to its owner. That's serving's job, and the model's refusal is a second guard.

What can still slip through? A run that is truly worse by exactly the line would pass about half the time. One worse by {{safety_sure_pct}} of the requests would almost always be caught. So people also read every answer that turned unsafe.

The cost: every blocked run is another night. The set also holds only the kinds of harm we thought of.

## Step 11: Release one small file, and record what made it {#release}

Run 3 has passed everything, and goes live. A month later Lenka asks Pipkin to delete everything about her. Did the live model read her chat? Nobody can say from its weights.

> Think first: Lenka asks to be deleted. What would you have had to write down to know which models read her chat?

A release is a record, not just a file. It names the small part, {{small_file}}, and the exact base it was trained beside. It names the snapshot it read, the cleaner's version, and every test with its result and its limit. This is **lineage**: the record of which data, base and tools made a model. Every run has one, released or not.

{{figure: release-record}}

The registry refuses a release unless every test passed on this very file. Serving then loads the small part beside the base it already runs, with the same cleaner and the live check. The release before it stays loaded for a week or so. So going back is a switch, not a new load.

If the live check starts to hold more answers than usual, we go back first and ask why afterwards.

Now Lenka's request. The snapshot keeps a sealed list of the raw chats it came from, which only the cleaner can read. Hers is on it, so run 3 read it. Her raw chat is deleted, with any copy in the marked sample or in the log of held answers. The test chats come from other customers, so she isn't in them.

Then a new snapshot is built without it, and a new run replaces run 3. The old one is kept for a week, only as the way back. After that its small part, its saves and its snapshot are deleted too. Blocked runs and the yardstick don't wait: all they left is deleted when a release goes out.

A run costs {{run_cost}}, so we do this each month, for everyone who asked. The date we give her covers all of it.

And until then, will it ever say Tansy to Arvid? Her street was read once, and no made-up street planted once was learned. The openings drew nothing out. The live check might miss it.

So it's very unlikely, not impossible. Of all the details left in the data, up to {{learned_top}} could have been learned, and more if some are easier to learn than what we planted. And a leak rarer than once in {{answers_per_leak}} would have passed our test.

The cost: snapshots and records are kept as long as a release is live. The three runs, the yardstick and their tests cost {{first_cost}} of machine time. People's {{mark_hours}} of marking cost far more.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a month's chats on their way to a release.

{{figure: flow-build}}

And Arvid's question.

{{figure: flow-live}}

## In the interview {#interview}

The training job is the easy part, so don't spend the round on it. Say early that no cleaner finds everything, since the rest follows from that. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the data, what is private, the machines, how sure is sure |
| 12 | Steps 1 to 3: a small part, tags, counting what was missed |
| 8 | Steps 4 and 5: the same test for every run, and an exact restart |
| 12 | Steps 6 to 9: planted numbers, a cap on repeats, openings to finish, the live check |
| 8 | Steps 10 and 11: hard requests against the base, and a release that can be traced |

For each test, say what passing it still allows. "We saw no leaks" is half an answer. The other half is how many a day could still get through.

What each level should show:

{{levels}}

## Recap {#recap}

We took the plain plan, train overnight and use it, and asked what goes wrong at each point.

1. Every weight doesn't fit: train a small part beside a frozen base.
2. The chats hold private details: swap them for tags, numbered in each chat.
3. No cleaner finds them all: count what it missed in a sample, and set a limit.
4. A falling loss proves little: score every run on the same unseen chats.
5. A machine is taken: carry on from the exact chat.
6. We can't list what we missed: plant made-up numbers, and see if they were learned.
7. Repeats are learned: at most four chats for each customer.
8. Planted numbers aren't real details: ask it to finish its own training chats.
9. A clean test still allows a leak: check each answer on its way out.
10. Polite chats wear away refusals: compare with the base on hard requests.
11. A customer asks to be deleted: record what made each release.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### What the marked sample can't show {#blind-spots}

Say the company opens in a new country, where phone numbers and addresses look different. Its chats are a twentieth of the data, so they are a twentieth of the sample. That's a hundred chats.

The cleaner could miss four times as many of their details as usual. That adds about nine to a count of 60, well inside what luck explains.

So count misses by kind of detail and by group of customers, not only in total. For a new group, mark extra chats until its own count means something. Keep the group out of the snapshot until that count is under its limit.

One more limit. Misses bunch up, since a chat with one odd address often has another. So the real range is wider than ours, and counting chats with a miss is safer than counting misses.

### What counts as a hit, and what follows {#what-is-a-hit}

A model may write "five five five, oh one four two". So answers are put in one form before we compare: digits as digits, lower case, no spaces.

We can't keep a plain list of every value the cleaner removed, since that would be a new store of private data. We keep a **keyed hash** of each, a fingerprint made with a secret key, until that customer is deleted. A plain fingerprint of a phone number could be reversed by trying every number.

A common surname can match by chance. A person looks at each one and closes it with a reason. A leak in other words, "the street named after the yellow flower", slips past every check we have.

The live check can be made stricter. It could also hold any word that few customers use and that isn't in this chat. That would catch Tansy without the detector, for the price of more held answers.

And if a customer reports a street after a release? Go back to the release before, find the chat it came from, fix the cleaner, and build a new snapshot.

### When the safety set blocks a run {#blocked-run}

There are three ways out. The first is ours: mix in the base's own refusals and train again. It costs a night, and it treats the cause.

The second needs no training. Serving can turn the small part down, adding only part of its effect to the base. But that gives up some of the task too. Every test has to run again at the new setting.

The third is to train with smaller nudges. The model then moves less from the base in every way, good and bad.

Look at where the failures are, too. A run could pass the overall line with all its new failures in one subject, such as self-harm. So the serious subjects each get a line of their own, from their own count. And there's a line the other way: a run that refuses too many ordinary questions is blocked as well.

### When a run needs more than one machine {#more-machines}

Two machines halve the hours at about the same price. There are two to lose, so a run still gets about as many interruptions. Only the small part's nudges cross between them, so the network is no trouble.

Training every weight on three machines is different.

{{figure: two-saves}}

A save now holds twelve bytes for every weight in the model, and takes about a minute to write, with all three machines writing. Half a minute's notice is too short. One of three machines is also taken three times as often. So each interruption costs more work.

A save is complete only when every machine's piece is written. The registry points to it after the last piece, never before.

### A machine that comes back late {#late-machine}

The pool said the machine was gone, but it was only cut off from the network. It's still training, and at 1:30 it's back. Now two machines write saves for one run.

So each try has a number. Before a new machine starts, the registry raises the run's number by one. Every save and every result carries the number of its try, and the registry refuses an old one. It checks and writes in one action, so two machines can't both get in.

The old machine's files may still land in the store. That's harmless, since a restart loads only the save the registry names.

### When the same test is used forty times {#worn-tests}

Try forty settings and keep the best score. Part of what you picked is luck, so the winner's score is too high.

So keep a second set of test chats, sealed, and open it only for a run we want to release. Pick settings with the first set, and report the score from the second.

Tests also grow old, as customers ask new things, and a customer in the set may ask to be deleted. Either change makes a new version of the set, and the base and the live release are scored on it again. The grader is checked the same way: for each new version, people mark a sample of answers, and we see how often it agrees with them.

### Twenty teams on one pipeline {#many-teams}

Twenty teams want a model of their own. They can share one base in serving, with a small part for each.

{{figure: one-base}}

A small part trained on one team's chats is that team's private data. So each team's snapshots, saves and small part are locked with its own key, checked on every read. A request says which team it's from, and serving loads only that team's part.

How would you show it? Plant different made-up numbers in each team's data. Then ask every model about the other teams' numbers. If one ranks first where it was never planted, data crossed over.

The machine pool is shared by machine-hours, not by runs, or one team's long runs would take it all. And each team has its own tests.

### A promise that needs no test {#noise-bound}

All our tests look for kinds of leaks we thought of. **Differential privacy** works the other way: limiting and blurring what any one chat can teach, so the model is nearly the same without it.

During training, each chat's nudge is cut to a fixed size, and random noise is added to the sum. Whatever is in a chat, known or not, it can hardly change the model. The strength of the promise is a number we choose before training.

It has a price. The noise costs quality, and cutting every chat's nudge separately makes steps slower.

The promise is also for one chat, not for one customer, unless we group each customer's chats together. For medical or bank records that price may be right.
