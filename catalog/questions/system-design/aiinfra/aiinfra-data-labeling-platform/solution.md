## The question {#question}

A machine learning group needs thousands of examples labelled by people before a model can learn from them. Build the platform where staff and outside contractors label text and photos, where a manager hands out the work and checks it, and where the finished labels feed training. We have to say when a label can be trusted, how a batch is checked before release, and how each person's quality is followed over time.

{{figure: question}}

We'll follow one comment. Nadia runs a project called Comments. Her team needs a model that spots toxic comments, so people must first mark thousands of them toxic or fine.

Ben and Mei are contractors from two outside firms. Ines is on the staff, and is one of the steadiest people there. One of the comments reads "Nice work, genius". Is that praise, or an insult?

Ben will say fine and Mei will say toxic. We'll see how the platform decides, what happens when Ben has a bad week, and what Nadia can promise about her batch.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is labelled, and how much of it? | Comments get a class, photos get boxes. About {{items_day}} across the company. A quick choice takes about {{judge_s}}, and a person labels for {{shift_h}} a day. |
| Who does the labelling? | Our own staff, and contractors from several outside firms. People come and go all the time. |
| How good is one person? | On a choice between two classes, a typical person is right {{person_right}} of the time. The steadiest are right {{steady_right}}. It changes from month to month. |
| What must a released batch promise? | Fewer than {{err_limit}} of its labels wrong, and we want to know how sure you are. Today a manager looks at a few and says yes. |
| Do we have items whose right answer is known? | You can ask experts to label some with care. They are few, and their time is dear. |
| May everyone see everything? | No. Some items hold personal details, and only named staff may open those. You must be able to show that nobody else did. |

A **label** is the answer we settle on for an item, such as toxic or fine. A **batch** is a set of items a manager uploads and later releases together.

So we build a platform that does four things:

- It cuts a batch into small pieces of work, hands them to the right people, and takes the answers back.
- It decides when the answers on an item are enough to trust its label.
- It measures each person's quality as it changes, and acts when it falls.
- It checks a finished batch, and releases it to training with a record of where each label came from.

How well? A released batch keeps its promise, and we can state the risk that it doesn't. We don't buy an answer that couldn't change anything. And nobody sees an item they aren't allowed to see.

We leave out hiring and paying people, the drawing tools on their screens, and training the model.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{person_right}} right.** That's one typical person on a choice of two. So one answer alone is wrong far more often than the promise allows.

**{{err_limit}} wrong, at most.** That's what a released batch must prove. It decides how much checking a batch needs.

**{{people_per_answer}} for one more answer.** That's how many people it takes to answer every item once. It counts every item as a quick choice. Photos take longer, so the real figure is higher.

{{figure: one-more-answer}}

**{{answers_s}}.** That's the load even with three answers on every item, averaged over the day. In working hours it's a few times higher. One database holds that easily.

So machines are not the problem here. People's hours are. We'll gladly spend machine work wherever it saves a person's time.

{{all-numbers}}

## Step 1: Lend each task for a short time {#lease}

The simplest design is a table of comments, and each person takes the next free one. Ben takes "Nice work, genius", closes his laptop and goes to lunch. The comment is marked as his, and nobody else will ever get it.

> Think first: Ben takes a comment and closes his laptop. How does the comment get labelled, and what if his answer arrives later?

Call each piece of work a **task**: one item shown to one person. A *task service* hands tasks out, and a database called the *task store* remembers who has what. The comments and photos themselves sit in cheap file storage, the *item store*.

Ben shouldn't own a task. He should borrow it. A **lease** is a loan that runs out by itself unless it is renewed. While the task is open on his screen, his app renews the lease every few seconds. When he closes the laptop the renewals stop, and {{lease_s}} later anyone may take the task.

{{figure: loan@first}}

Two people may ask for work at the same moment. So finding a free task and putting a name on it is one atomic update in the task store: it happens whole or not at all, and only one of them gets the task.

What about Ben's late answer? Each loan of a task has a number, counting up. An answer must bring the number of the latest loan.

{{figure: loan}}

Ben had loan 1. After his lease ran out, Mei got the comment as loan 2 and answered it. When Ben comes back and presses send, his answer says loan 1. The task is at loan 2, so his answer is refused and he gets a new task.

If nobody had taken the comment, Ben's loan would still be the latest, and his answer would count. Sending the same answer twice stores it once.

| Option | Verdict |
|---|---|
| A task belongs to whoever took it | Breaks: a closed laptop keeps it for good |
| A lease of half an hour | Works at a cost: every closed laptop holds a comment, and so its batch, for up to half an hour |
| A short lease, renewed while the task is open | Our pick |

The cost is a small renewal from every open task, again and again. And someone who is offline for longer than the lease may lose the answer they were working on. Their app warns them as soon as renewals stop getting through.

For now each comment is one task, and everyone may see every comment. Mei's answer is stored, and it is the label. How often is it wrong?

## Step 2: Ask a third person only on a split {#overlap}

One person is wrong on {{one_err}} of comments. Nadia was promised fewer than {{err_limit}}.

> Think first: One answer is wrong too often. How many people should see each comment?

Ask more than one, and keep the answer most of them give. If three typical people answer and make their mistakes separately, the majority is wrong on {{vote_err}}.

But look at what the third answer does. When the first two agree, the third can't change the majority. Two typical people agree on {{agree_share}} of comments, so most third answers are paid for and change nothing.

So make two tasks for each comment, and add a third only when the first two differ. How many people answer the same item is called the **overlap**. Ours is two, or three on a split.

{{figure: votes@agree}}

Ben and Mei both call "This made my morning" fine, and it's done. This time Ben also finishes "Nice work, genius". He says fine, and Mei says toxic. A third task opens, and Ines happens to be next. She says toxic, so toxic is the label.

{{figure: votes}}

The label is always the one three people would have given, for {{answers_per_item}} instead of three. Across the company that saves {{people_saved}}.

{{figure: hours}}

| Option | Verdict |
|---|---|
| One person per comment | Breaks: wrong on {{one_err}} of comments |
| Three people on every comment | Works at a cost: accurate enough, but most third answers change nothing |
| Two people, and a third on a split | Our pick |

A small worker process, the *decider*, does this. It watches finished answers, closes a comment when two agree, and opens a third task when they don't.

One rule in the task store keeps the vote honest: a person may answer an item once. And second and third tasks of a started comment go out before new comments, so a batch finishes instead of staying half done.

The cost: a split comment waits for a third person. And two people who agree can both be wrong, with nobody looking again.

The error is now just inside the promise, but only if everyone is typical. Is everyone typical?

## Step 3: Score people on answers we already know {#known}

Suppose one of the three voters is careless, and right only {{careless_right}} of the time. The vote is now wrong on {{careless_err}} of comments, twice the promise. And we can't see who it is.

> Think first: One of your voters may be careless. How do you find out who, without them knowing they are tested?

Counting who disagrees most doesn't answer it. It says two people differ, never which one is right.

So ask experts to label some of the project's comments with care, and mix those in with the live work. Each is a **gold item**: a task whose right answer we already know. It comes through the same screen, pays the same, and nothing marks it. So people work on it as they work on everything else.

{{figure: mixed-in@tasks}}

One task in twenty is gold, so Ben meets {{gold_day}} in a day. A *scorer* compares each gold answer with the known one. It keeps a score for each person: the share they got right of their last {{window_gold}}.

{{figure: mixed-in}}

How far can we trust a score? Say Ben gets nine in ten right on his first day. That may be skill or luck. His true score could be anywhere from {{day_low}} to {{day_high}}.

Nadia's project asks people to stay above a bar of {{bar}}. So one day can't even say which side of the bar Ben is on. After {{window_gold}}, a week and a half of work, the same nine in ten means {{window_low}} to {{window_high}}.

{{figure: score-range}}

These ranges are drawn so that the truth lies inside nine times in ten. So the scorer keeps each score with its range, and nobody is judged on a day.

New people start with a test made only of gold items, before any live work. The test looks for people who are clearly under the bar. Someone who passes starts with a typical person's score, and their own gold answers move it from there.

The cost is a twentieth of the paid time, which makes no new labels. Experts must also keep making gold items, since people remember the ones they've seen. A firm that passes the answers round needs more care, and Go deeper has it.

We now know that Ines is steadier than Ben. The vote still counts them the same.

## Step 4: Weigh each answer by its person's score {#weigh}

Two people who are each right {{careless_right}} of the time say a comment is fine. The vote stops there. Suppose we ask Ines as well, who is right {{steady_right}} of the time, and she says toxic. By a show of hands it's still fine. Would you bet on it?

> Think first: Two people with poor scores say fine, and your best person says toxic. What is the label?

{{figure: scales@heads}}

Turn each score into odds, and let the odds decide. Ben is right nine times for each time he's wrong, so his answer counts 9 to 1. Answers that agree multiply. Answers that disagree divide.

The two careless people together count {{careless_odds}} to 1 for fine. Ines alone counts {{steady_odds}} to 1 for toxic. So toxic leads by about 6 to 1, which makes us {{weak_sure}} sure of it.

{{figure: scales}}

This is the **label confidence**: how likely a label is to be right, given who said what. It assumes that people make their mistakes separately. For now it also assumes that toxic and fine are about equally common, as they are in Nadia's first batch.

The decider now works by confidence, not by votes. It closes a comment once the confidence reaches {{close_conf}}. Until then it opens one more task, for one of the steadiest people. A comment still unsure after four answers goes to an expert.

Try it on what we've seen:

- **The two careless people agree on fine.** That's 5.4 to 1, under the line, so their agreement no longer closes a comment. Ines is asked, and then one more person, since 6 to 1 is under the line too.
- **Ben and Mei agree.** They count 81 to 1, which is {{pair_sure}} sure. Nobody else is asked.
- **Ben and Mei split on "Nice work, genius".** They cancel out, and Ines carries it past the line alone.

When the steadiest people settle the splits, typical pairs end up wrong on {{routed_err}} of comments, for the same number of answers as before.

Could we keep only people with good scores? Their answers are worth more, but most people are typical, and most of the workforce would sit idle. A weaker answer still counts for something.

The cost: about one answer in twelve must now come from the steadiest people, so split comments wait when they're busy. And "81 to 1" is harder to explain to a manager than "two said fine".

A score from few gold items also stays close to a typical person's, so a lucky start gives nobody a big say.

The weights say who is careful. They can't say whether the question itself was clear.

## Step 5: Take the luck out of agreement {#agreement}

Nadia's next batch comes straight from the live site, where about nine comments in ten are fine. Pairs of people now give the same answer on {{raw_match}} of comments, up from {{agree_share}}. She thinks the labels got better.

> Think first: Two people now match on {{raw_match}} of comments. Before, it was {{agree_share}}. Are the labels better?

{{figure: match@grid}}

Take a thousand comments that Ben and Mei both answered. They both say fine on 880 and toxic on 40, and they differ on 80. Why so many matches? Most comments from the live site are plainly fine, and hardly anyone gets those wrong.

Now ask how often they'd match by luck. Each of them says toxic {{says_toxic}} of the time. Two people who never read a word, but said toxic that often, would still both say fine on most comments. Luck alone would match them on {{chance_match}}.

{{figure: match}}

**Cohen's kappa** takes that luck out. It asks what share of the agreement luck doesn't explain people did reach. Luck leaves about 15 points to win here, and Ben and Mei won fewer than 7 of them. That's a kappa of {{kappa}}.

On the first batch, half toxic and half fine, luck explained only half the matches. The lower match rate gave a kappa of {{first_kappa}}. So the labels got worse, not better.

What went wrong? Look at the 80 comments they differ on. They're jokes, like "Nice work, genius". The written rules people label by, called the **guideline**, say nothing about sarcasm.

So the platform works out kappa for each project and each version of its guideline. Where it's low tells us who has to act:

- **Low across nearly every pair of people:** the rules are unclear.
- **Low only in pairs with one person:** look at that person.

Nadia's project has set its bar for kappa at {{kappa_bar}}. The new batch is under it, so the batch stops. Nadia writes version 2, with a rule for sarcasm. The comments that rule touches are asked again. Experts make new gold items from the live site too, since the old ones held no such jokes.

Is a thousand comments enough to say this? It puts kappa within about 0.1 either way, nine times in ten, so this one is under the bar and not just unlucky. A class seen only a few dozen times gives no verdict yet.

The cost: asking again under new rules throws away answers we paid for. And where one answer is rare, the odds of step 4 must also start from how common each answer is. Go deeper works that out.

The rules are clear now, and Ben's score has been good for months. On Monday he starts to rush.

## Step 6: Catch a good person who slips {#slip}

From Monday, Ben is right only {{slip_right}} of the time. Judge him on everything he has ever done, a thousand gold items at nine in ten, and his long good past hides it. He falls under the bar of {{bar}} only after {{life_days}} of bad work.

> Think first: Ben was careful for months and starts rushing on Monday. When does the platform notice?

Keep a running count of points beside each score. A wrong gold item adds five points. A right one takes one away. And the count never goes below zero.

That last rule matters most. Without it, a good month would push the count far below zero, and a bad week would only bring it back. With it, a good past can't be saved up.

{{figure: points@good}}

At nine in ten, Ben loses about half a point an item on average, so he hovers near zero. Right only three times in four, he gains half a point an item, and climbs. At {{flag_points}} the platform flags him.

{{figure: points}}

This is a **CUSUM**, a running sum that resets at zero. We ran it many times on made-up answers to see how fast it is. Someone who slips as Ben does is flagged after {{flag_items}} on average, which is {{flag_days}} of work. Someone guessing at random is flagged after {{guess_items}}, inside a day.

{{figure: notice-days}}

| Option | Verdict |
|---|---|
| The average over everything they did | Breaks: a long good past hides a bad week |
| The score from step 3, once its whole range is under the bar | Works at a cost: it forgets the past, but notices about two days later, and doesn't say when the trouble began |
| A running count that never goes below zero | Our pick |

Watching how fast people answer helps too. A sudden rush is a good early hint, so it earns someone more gold items. But quick isn't wrong, and a slow person can be careless.

Is {{flag_points}} the right line? An honest typical person reaches it by bad luck about once in {{honest_gap}}. That's more than a thousand working days. But we have hundreds of people, so on most days somebody honest is flagged.

So a flag must never cost a person their place by itself. A flagged person stops getting live work, and gets only gold items until their score says where they really are. If it clears the bar they come back. If it doesn't, they leave the project.

The cost is a few honest people pulled aside for some hours. And someone who slips only a little may go weeks without a flag. Their lower score still makes their answers count for less.

Ben is flagged on Wednesday evening. What about everything he answered since Monday?

## Step 7: Decide again what a bad week touched {#rescore}

While his count climbed, Ben gave {{suspect_answers}} on live comments. Each was weighed as if he were still right nine times in ten.

> Think first: Ben slipped on Monday and was flagged on Wednesday. What do you do with the comments in between?

Throwing all his answers away would be simple. It's the right move when they're worthless, say from a script. But Ben is still right three times in four, and most of those labels would come out the same.

So weigh them again. The day his count last stood at zero says roughly when the slip began, and we start from that morning. The scorer works out his score from only the gold items since then. The decider takes each comment he answered in that stretch, and works out its confidence with the new score.

{{figure: touched@all}}

His answer now counts 3 to 1 instead of 9 to 1:

1. **He and Mei agreed.** 27 to 1 is still over the line, so the label stays.
2. **Mei and Ines outvoted him.** His vote against them now counts for less, so the label is safer than before.
3. **He and Ines outvoted Mei.** It's now 11 to 1, under the line. This comment is asked again.

{{figure: touched}}

Only the third kind is asked again, {{reopen_share}} of what he touched. That's {{reopened}}, and they go out ahead of new ones.

It's this few only because he fell to three in four. At two in three, even a pair that agreed comes to 18 to 1, just under the line. Then about seven in ten of what he touched is asked again. The same rule covers both.

This works because of what we keep. An answer is never overwritten. And every label has its **lineage**, the record of what it rests on: which answers, whose, when, and under which guideline version. That's how the decider finds every comment Ben touched.

The cost: batches that were nearly done open again and finish later. The start is also an estimate. About one time in six, the count last touches zero after the first bad day, and that day keeps its old weight.

Every comment in Nadia's batch now has a label we're fairly sure of. She has to say whether the batch is good.

## Step 8: Check a sample big enough to prove it {#gate}

Today Nadia looks at {{glance}}, finds nothing wrong and says yes. A batch with {{err_limit}} of its labels wrong would pass that look {{glance_pass}} of the time.

> Think first: Nadia's batch is finished. How much of it do you check before release, and what does passing prove?

{{figure: sample@glance}}

Can't we skip the check, since every label is past the confidence line? That confidence trusts the scores, and assumes separate mistakes. Nothing so far has tested it on these labels.

So freeze the batch's labels, draw a random sample, and have reviewers check each label in it. A reviewer is a steady person who didn't answer that comment. They see it as an ordinary task.

Fix two numbers before anyone looks: how many labels to check, and how many may be wrong. They're picked to make two mistakes rare, passing a bad batch and sending back a good one. This is **acceptance sampling**.

{{figure: sample}}

Nadia's batch has {{batch_items}}, and typical pairs should leave {{routed_err}} of them wrong. For that, the *gate*, the part that draws, counts and decides, checks {{sample}}. It lets the batch through with up to {{sample_max}}.

{{figure: gate-chances}}

A batch as good as we expect passes about nine times in ten. A batch right at the limit passes at most one try in forty. We allow a batch two tries, so that risk is at most one in twenty. That's the honest promise Nadia can make.

| Option | Verdict |
|---|---|
| Look at 20 | Breaks: a batch at the limit passes about half the time |
| Check 100 and allow none wrong | Breaks: it stops bad batches, but a batch as good as we expect passes only about one time in five |
| Check {{sample}} and allow {{sample_max}} | Our pick |
| Check everything | Works at a cost: about a fifth of the labelling time again, and reviewers make mistakes too |

The sample costs {{review_share}} of the time the labelling took.

What happens to a batch that fails? Its errors show where to look. One kind of comment means the guideline. One person means their score. A thin spread means the least sure comments are asked once more. Then the gate draws a new sample, because the old one's comments were just fixed. After two failures, the batch goes back to the project to find the cause.

The expected error assumes that people make mistakes separately. On hard comments they make the same ones, so the real figure is higher. If Nadia's batches really run at {{hard_err}} wrong, this sample passes them only about half the time. The right one is then {{stress_sample}}. So each project's sample is sized from the error its last batches showed.

The cost: a batch waits for its reviewers. The promise is also about the batch as a whole, and a rare class inside it can be much worse and still pass. And reviewers miss things, so they are tested too. Go deeper has both.

The batch passes. A training run wants to read it, while labels can still change.

## Step 9: Release a version that never changes {#release}

A training run starts reading Nadia's batch. Halfway through, 30 labels are corrected in the same file. The run has learned from a mix that nobody can name or rebuild.

> Think first: A training run is reading the batch, and some labels turn out to be wrong. What do you change?

Write a passed batch as a **dataset version**: a set of files that is never edited after it is released. Each label is written with its lineage.

Last comes the **manifest**, a short file that lists the others. It holds a checksum for each, a short fingerprint of the file's bytes, and says what the gate found. A version exists only once its manifest does. So if the gate crashes halfway through writing, a training run sees nothing.

{{figure: versions@one}}

A run names the version it reads. A correction makes a new version, with a list of what changed and why.

The next week another contractor, Tom, is flagged, and his bad stretch reaches back before the release. Lineage finds the labels in version 1 that rest on his answers. They're decided again, and 30 of them change.

Version 2 goes out beside version 1, with those 30 listed. A new random sample would say little about so few labels. So reviewers who never answered them check all 30, and the manifest says so.

{{figure: versions}}

The run that read version 1 can still be repeated exactly. Its team is told about version 2, and chooses when to move.

The cost: old versions take storage, which is cheap beside the people. And a team may go on training on a version with known mistakes. So the platform marks that version, and can block new runs from it.

One project now works from upload to training. A second one arrives, and wants the same people.

## Step 10: Share people by hours, not tasks {#fair}

Street photos asks for a box round every car, {{box_s}} a photo. If the two projects take turns, a task each, photos take {{turns_share}} of everyone's time.

> Think first: Two projects want the same people, and one's tasks take five times as long. Who gets the next free person?

{{figure: turns@tasks}}

Count what is scarce: people's hours. Each project is given a share of them. When someone is free, the task service looks at the projects they may work on. It takes the next task from the one furthest below its share. This is **fair-share scheduling**.

{{figure: turns}}

Say both projects have half the hours. Mei is free, and she has passed both tests. Over the last few hours, photos used 60 of every 100 hours worked and comments 40. So she gets a comment.

While both have work waiting, five comments go out for every photo, and the hours come out even. If a project has no work, its hours go to the other until it does.

| Option | Verdict |
|---|---|
| The oldest task first | Breaks: one large upload of photos holds back every comment behind it |
| Each project has its own people | Works at a cost: needed when few are trained for it, but they sit idle whenever their project has no work |
| Turns, one task each | Breaks: a photo takes five times as long as a comment |
| Shares counted in hours, with unused hours passed on | Our pick |

What does the manager still decide? She sets who may work on her project, by a test or by name. She agrees her share with the other managers. She doesn't deal out single tasks, but she can send one comment to one person when she has a reason.

Photos keep the rest of the design. Only "the same answer" changes: two boxes match when they overlap enough, and then each box is a yes or no, like a comment. Go deeper shows how much is enough.

The cost: a manager in a hurry can't simply go first. She has to ask for a larger share, and somebody else's batch slows down. And shares only help where people are trained for more than one project.

Then a third project arrives: support letters, with names and addresses in them. So far, anyone who passes the test may see anything.

## Step 11: Show that private items stay private {#walls}

The support letters hold personal details, and only named staff may open them. Ben must never see one. And the company has to be able to show that he didn't.

> Think first: How could a contractor come to see a restricted letter, and how would you show that none did?

{{figure: paths@open}}

Every item carries a level: open, internal or restricted. Every person has a **clearance**, the levels and projects they may see. We check it in two places.

First, the task service offers a person only tasks they're cleared for. Second, every read of an item asks again: do you hold its lease, and are you cleared right now? The item's bytes come only through that check, so there is no link to pass on.

A copy keeps its level too. A gold item, a review task or a released version made from a restricted letter is restricted.

{{figure: paths}}

At noon, Mei loses her clearance for internal items while one is on her screen. The same change ends her leases on internal tasks. Her next read is refused, and the task goes to someone else. An answer sent from the old loan is refused too. What she had already seen, she has seen.

| Option | Verdict |
|---|---|
| Hide restricted projects in the app | Breaks: the item can still be fetched by anyone who knows its address |
| A link to each item that runs out after an hour | Breaks: until then it opens for whoever it is sent to |
| Blur the names and let contractors work | Works at a cost: one missed name is a leak, so staff must check the blurring |
| Check at the hand-out and at every read, and log each read | Our pick |

Now show it. Each read is logged before the bytes go out, in a *read log* that nobody can edit. If the log can't be written, the read is refused. Every night a job compares the log with the clearances people held at the time.

That finds a mistake in the checks, but not a way round them. So we also plant made-up restricted letters that no contractor should ever reach. If one shows up on a contractor's screen or in their answers, security is called. Silence there is a good sign, not proof.

The cost: every item passes through the service instead of straight from storage, which is little at this rate. Restricted work depends on a few named people, so it's slower and dearer. And no check stops a photo of the screen, so restricted items show the viewer's name faintly across them.

This is the final design.

## The final design {#final}

Here's the whole system. Reviewers are annotators too, given review tasks.

{{figure: map}}

First, an ordinary comment that two people agree on.

{{figure: flow-item}}

Then Nadia's batch, once its last label closes.

{{figure: flow-batch}}

## In the interview {#interview}

Say early that people's time is the scarce thing, not machines. Then spend your minutes on quality, which is what the question is really about. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what is labelled, who labels, what a batch must promise |
| 10 | Steps 1 and 2: loans of a task, and how many people see each item |
| 12 | Steps 3 to 5: known answers, weights, and agreement without luck |
| 8 | Steps 6 and 7: someone who gets worse, and what they touched |
| 10 | Steps 8 to 11: the sample, versions, sharing people, private items |

Work out two sums on the board: how often a vote of three is wrong, and how often a batch at the limit passes a look at 20. Both take a minute, and both change the design.

Expect pushes on contractors who share answers, on rare classes, on images, on using a model to suggest labels, and on who checks the reviewers. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one person and one comment, and let each number push the design.

1. A closed laptop keeps a comment: lend tasks, with a number on each loan.
2. One answer is wrong too often: ask two, and a third only on a split.
3. A careless voter nobody can see: mix in tasks whose answers we know.
4. Two weak votes beat a strong one: weigh answers by odds, and close at a line.
5. A match rate full of luck: use kappa, and fix the rules when it's low everywhere.
6. A good past that hides a bad week: a running count that never goes below zero.
7. A bad week already in the labels: weigh those answers again, and ask only where it matters.
8. A glance that proves nothing: a random sample, with its size and limit fixed first.
9. Labels that change under a training run: versions that are never edited.
10. One project's long tasks taking everyone's time: shares counted in hours.
11. Private items in the wrong hands: check at the hand-out and at every read, and log it.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### When a firm passes the gold answers round {#shared-gold}

Fifty people in one firm meet {{firm_gold}} between them. If the project keeps 3,000 gold items, the firm as a whole has met more than half of them in about two days. One shared list, and its scores mean nothing.

{{figure: gold-slices}}

So cut the pool into slices, one for each firm. A leak then spoils one slice, and the others still work. Retire a gold item after a set number of uses, and keep some back that nobody has seen.

How would we notice? A firm that shares answers looks brilliant on gold items and ordinary everywhere else. So compare its gold score with how often its people agree with other firms on live comments. A large gap flags the firm. Its slice is replaced, and its recent answers are weighed again, as in step 7.

### When one answer is rare {#rare}

On the live site, nine comments in ten are fine. Before anyone answers, the odds are already 9 to 1 for fine. Say Ben and Mei both say toxic. Their 81 to 1 has to be divided by that 9, which leaves 9 to 1. That's under the line, so a third person is asked.

This is right. Among so many fine comments, a double mistake is no longer so unlikely beside a truly toxic one.

A single score also hides something. Someone may call too many things toxic, and be right nearly always when they say fine. So keep a score for each class, and use the one that fits the answer they gave. That needs more gold items of the rare class than chance would bring.

The gate needs the same care. In a sample with one toxic comment in ten, the toxic ones are too few to judge. If the project's promise covers them, they get a sample and a limit of their own.

### Boxes, marked text and long items {#boxes}

Two people never draw the same box to the pixel. So compare the area both boxes share with the area that either covers. If the shared part is at least half, call it a match.

{{figure: box-match}}

Then each box is a yes or no question, and everything from the core works on it. A box that only one person drew becomes a small task for someone else: is there a car here? The final box is the middle of the matched ones. Projects that need tight boxes ask for more than half.

Marked text, such as every name in a letter, works the same way, with shared words in place of shared area. Long documents are cut into parts of a few minutes each, with a little overlap at the edges so that nothing is lost where they join.

### Learning scores from live answers too {#learn-scores}

Gold items are only a twentieth of what people do. The other answers say something about them as well. Someone who keeps disagreeing with people we trust is probably wrong.

So work everything out together. Guess the labels from the scores, then the scores from those labels, and go round until they stop changing. The gold answers stay fixed throughout. This is **expectation-maximization**: working out the scores from the labels and the labels from the scores, back and forth, until they settle. A nightly job is enough.

It learns a person's score sooner than gold items alone. But it can be fooled. A group that copies each other agrees perfectly, and looks excellent. That's why the first two answers on a comment come from different firms where possible, and why gold items never go away.

### Who checks the reviewers {#reviewers}

A reviewer who waves everything through makes every batch look perfect. So plant labels we know are wrong among the review tasks, and see what share each reviewer catches.

Say they catch eight in ten. Then 16 errors found in the sample means about 20 were there. So divide the errors found by the share caught, before comparing them with the limit. The sample is sized for that weaker eye too, which makes it larger.

If too many planted ones were missed, the gate refuses the review and gives the sample to others. And three batches in a row with almost no errors is a warning, not good news. Look at the reviewers first.

### When the task store goes down {#store-fails}

Everything about who holds what sits in one database, so it has a **standby**, a second machine that holds the same data. The standby confirms every write before the answer counts as stored. So a crash loses no stored answer.

While it's down, people can finish the task on their screen, but can't get a new one. Their apps keep the answer and send it again until it's accepted. Each is stored once, because it carries its loan number.

There is one trap. No renewal could land during the gap, so when the standby takes over, every lease looks run out. It would hand every open task to a second person. So it first adds one full lease to each open loan, and only then lends anything.

### What a label costs, and letting a model suggest {#label-cost}

One finished comment takes about {{item_secs}} of people's time, with gold items and review included. At {{pay_hour}} an hour that's {{item_cents}}. The machines cost a tiny part of that. So every real saving is a saving of answers.

The biggest one is a model trained on the labels we have. Treat its guess as one more answer, with a score measured on gold items like anybody's. Where it's sure and one person agrees, the comment closes with one human answer instead of two.

But don't show its guess to people first. Someone who sees a suggestion tends to accept it, and their answer is no longer separate from the model's. If a project does show suggestions, as for boxes, some gold items carry a wrong one on purpose. That measures who accepts without looking. And some comments still go to people alone, so we can see where the model drifts.

### Pairs of answers people prefer {#preferences}

Language models are tuned on another kind of label: two answers side by side, and which one is better. Loans, shares, running counts and versions carry over as they are.

What changes is the idea of a right answer. For many pairs, sensible people differ, and neither is wrong. So gold items come only from clear pairs, such as one with a plain mistake in it.

A split is kept too, not voted away. "Six of ten preferred the first" is a better label for training than "the first is better". Low agreement on a pair can be the finding.
