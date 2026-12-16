## The question {#question}

Design the part of a video app that picks what a person sees next. It fills their home screen, and when a video ends, it suggests what to play after it. People should watch more and come back, not just click. And new videos should get a chance on their first day.

{{figure: question}}

We'll follow one viewer. Asha has been learning to bake bread for a month. She finds her bread videos by searching, because her home screen shows what everyone else sees: the cup final.

This evening she opens four videos. One is bait, and she leaves it after nine seconds. She gives up on the cup final too. Then she watches most of a long sourdough lesson, and all of a short clip about shaping a loaf.

With every design, we'll fill her screen again for this same evening, and see what's wrong with it.

Here's one problem to keep in mind. A video called "Why Your Loaf Is Flat" sat in tenth place on lists like hers all month, and few people watched it. Is it a bad video, or was it in a bad place? Step 10 answers it.

{{figure: tenth}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Watch time, and people coming back. We don't want people clicking and leaving. |
| Where are the suggestions shown? | On the home screen, and as the list of what to play next when a video ends. |
| How many people and videos are there? | About {{dau}} watch on a usual day, and each asks for about {{requests_per_user}}. The library holds {{corpus}}, and {{uploads_per_day}} arrive. |
| How fast must a list come back? | Within {{latency_budget}}, inside our servers. A list shows {{shown_per_request}}. |
| What do we have today? | A list of what's popular in the viewer's language. We log what each person watched and for how long, likes, and "not interested" taps. You can add to that. |
| Is there anything we must never show? | Anything that breaks policy, which another service already marks. And anything the viewer said they aren't interested in. |
| Do people who are new to the app matter? | Yes. Plenty of people open it for the first time every day. |
| Can we try things on real viewers? | Yes, on a share of them, for as long as you need. |

So we build a service that answers with a list, and learns from what people really watched. New videos need a way in. And a fair test on viewers has to show that each change helped.

More clicks alone isn't success. No list should be all one channel, and the screen is never empty, even when a part is down.

We leave out uploading, storing and playing the videos, search, and ads. Another service decides what breaks policy, and we use its marks.

## The numbers that matter {#numbers}

Three numbers shape this design.

**{{latency_budget}} for one list.** In that time a careful model can look at a few hundred videos, and no more.

**{{corpus}} in the library.** So something much cheaper has to choose those few hundred first.

**{{uploads_per_day}} arrive.** Nobody will stumble on them in a library this size. Each one needs a planned first showing, and we have to check that we can afford it.

{{all-numbers}}

## Step 1: Show what is popular {#popular}

Asha opens the app, and it needs a list within {{latency_budget}}. We have no model yet, no program that has learned from past watches.

> Think first: Asha opens the app, and no model exists yet. What can we put on her screen that is better than nothing?

Start with a list that needs none. Once an hour, a small program counts the week's views in each language, and saves the top videos. When Asha asks, the list service reads the list for her language.

It takes out what she has seen, what she waved away with "not interested", and anything marked as breaking policy. The rest goes on her screen. When a video ends, the same list says what plays next.

This is quick, and it's never empty. It stays to the end, as what we show when a cleverer part is down. And every later design has to beat it.

Now look at two people. Dev speaks the same language as Asha, and follows football. Both get the cup final, a film trailer and a song.

{{figure: same-list}}

Dev is happy. Asha goes to the search box and types "sourdough". The list can't tell the two of them apart.

It feeds itself, too. What's on every screen collects the most views, and stays there.

We want a list made for Asha, and her past evenings should tell us what she likes. But which of the videos she opened did she like?

## Step 2: Say what a good suggestion is {#success}

Asha opened four videos this evening. She left the bait after nine seconds, and learned a lot from the lesson. If we count what she opened, the two look the same, and we'll bring her more of both.

{{figure: evening@opened}}

> Think first: Here are the four videos Asha opened. Which of them do we want to show her more of, and how would a log tell us?

Choose what counts before choosing a model. That starts with the log, our record of what people did. Each list now gets an id, and we save what was on it. The app reports, with that id, which videos came on screen and what the viewer did next.

Each video shown then gets a **label**: the answer we give a past showing, yes or no, for a model to learn from.

Learning from labels is called training. The model guesses, compares each guess with the label, and shifts a little. It does this many times, until its guesses come close. So whatever we mark with a yes is what it learns to find.

| Option | Verdict |
|---|---|
| She opened it | Breaks: the bait counts as much as the lesson, so the model learns to find more bait |
| The minutes she watched | Breaks: four minutes of a match she gave up on beat the one-minute clip she finished, so long videos always win |
| Half the video, or {{long_minutes}} of it | Our pick |

We'll call our pick a long watch. Halfway or {{long_minutes}}, whichever comes first, earns the yes.

{{figure: evening}}

Only the last column picks out the two videos she was glad of. So the model's job is to guess the chance of a long watch, for one person and one video. {{fig:goal}} shows what that guess stands in for.

{{figure: goal@guess}}

It's only a sign of a good evening. Coming back next week is closer to what we want. But Asha saw scores of videos this week, so her return can't be pinned on any one of them. We keep it for judging whole designs, in step 9.

The label still treats a minute and an hour the same, and step 6 pays for that.

Now a model can learn to guess which videos Asha will watch properly. Which videos should it make that guess for?

## Step 3: Score a few hundred, not the whole library {#few-hundred}

A model that looks carefully at every video would keep Asha waiting for days. And it gets only {{rank_ms}}, about half of the time one list has.

> Think first: A careful model takes {{per_score_us}}, millionths of a second, for one video. How many can it look at before Asha's list is due?

Its time is enough for {{ranked_per_request}}. The whole library would take {{library_scan_days}}.

Even a thousand machines on that one list would need {{shared_scan_minutes}}. More machines don't rescue this. Fewer videos do.

{{figure: too-many}}

So split the work in two. First, something cheap picks {{ranked_per_request}} that could suit her. That's **candidate retrieval**: cheaply picking the few hundred videos worth a close look. Each video picked is a candidate.

Then the careful model, which we'll call the ranker, looks at each candidate and guesses the chance of a long watch. It reads a few facts about the two of them, such as her language and the video's length. It was trained on step 2's showings, each one a row in a table: the facts, and the label. The best videos go on the screen.

Couldn't we work out everyone's list overnight? It would answer quickly. But it would know nothing about this evening or today's uploads, and people who don't come would get lists nobody looks at.

The cheap half may put its picks in a poor order, as long as it misses few good ones. The ranker may be slow for each video, as long as its order is good.

The split has a price: the ranker can only order what it's handed. A good video that the cheap half misses is lost, and nothing later can bring it back.

For now the cheap half is the popular list we already have, only a longer piece of it. So the ranker puts this week's popular videos in the best order for Asha. None of them is about bread.

## Step 4: Find videos near a viewer's taste {#near-taste}

Asha's list is the cup final, the trailer and the song, in a better order. And when the sourdough lesson ends, what plays next is the cup final again. The bread videos never reach the ranker.

> Think first: How do we find a few hundred bread videos for Asha without looking at every video when she asks?

Picture a map of tastes. Every video has a place on it, and so does every viewer. Videos that the same people enjoy lie close together. To find videos for Asha, look near her.

{{figure: near-and-far@viewers}}

Two small models draw this map. One reads what describes a video: its title, subject, channel and language. The other reads what a person watched lately. Each turns what it reads into a place, which is a short list of numbers called an embedding.

At first the places mean nothing. Training takes a past long watch, and nudges that viewer and that video closer together. Then it nudges the viewer away from a few videos they didn't watch. After millions of nudges, like lies near like.

A watch counts however the person found the video, so the bread Asha searched for counts too. Which videos to push away needs some care, and Go deeper comes back to it.

This pair is called a **two-tower model**: two small models that place viewers and videos on one map.

The split between the two is what makes it fast. A video's place doesn't depend on who is asking, so we work out every one the night before. We keep them in an index, a store arranged for finding things quickly. Asha's place is worked out when she asks, so this evening already counts.

Each night both models and the index are replaced together, because places from two different maps can't be compared.

{{figure: two-sides}}

> Know first: Even a quick comparison with every video in the library takes too long. So the index sorts the videos into groups that lie close together, and looks only in the few groups closest to Asha. That's approximate nearest neighbour search: finding the closest ones, nearly always. It takes a few milliseconds, and now and then it skips a video it should have found.

Her long watches are the lesson and the clip, so she lands among the bread videos. The few hundred nearest are about dough, ovens and flour. Dev lands by the football.

{{figure: near-and-far}}

A part that brings candidates is a finder, and this is our first. A second one covers what plays next. From pairs counted each night, it looks up what people most often watched after the video that just ended.

The two run side by side. Each fills its own share of the {{ranked_per_request}}, and repeats are dropped. Both keep Asha close to what she already watches, so a new interest is slow to appear.

Good candidates reach the ranker at last. But it learned from the few facts that were easy to look up. We want to give it more, and there's a trap in that.

## Step 5: Learn from each video as it was shown {#as-shown}

We let the ranker read each video's view count. On old lists it now looks brilliant, and the reason is that it has read the answer.

Take "Cold Oven Bread". It had 300 views when Asha was shown it last Tuesday, and she watched it to the end. Build her training row from today's tables, and it says 2 million.

{{figure: tuesday@today}}

> Think first: We are building a row from a video Asha was shown last Tuesday. Which day's view count goes in it?

Not today's. Those 2 million views came later, and they came because the video is good. So in training, good videos seem to arrive with huge counts. Tonight, a good young video has a few hundred views, and the ranker will take that as a bad sign.

That gap is called **training-serving skew**: training on facts that differ from what the live system saw. Nothing fails, so it's hard to notice. The ranker is only worse than its tests say.

So save the facts at the moment they are used. When the ranker scores a list, we write down what it read for every video shown, under the list's id:

- the view count then, and the share of people who finish the video
- how near it is to her taste
- the time of day, and whether this is the home screen or the list after a video

Some hours later, when her watches have ended, the app's reports meet that saved list by its id. Each row holds what we knew, and what happened.

{{figure: tuesday}}

Now the row says 300 views and a long watch. That's the case the ranker will meet tonight: a small video that might be good.

Could we count last Tuesday's views again from the old watch reports instead? For a brand new fact we may have to. But a late or missing value that the ranker really met would never show up.

The recount makes a good check, though. Each day, take a few saved facts and count them again from the reports, as they stood when the video was shown. If the two numbers differ, one of them is wrong, and somebody finds out which.

The saved facts take a lot of room, and Go deeper shows how to keep fewer rows fairly. And a new fact has no past, so it must be saved for some weeks before the ranker can learn from it.

The ranker now learns from honest rows, and its guess of a long watch is good. So we order Asha's list by it, and by nothing else.

## Step 6: Turn several guesses into one order {#one-order}

Asha's screen fills up with one-minute clips. Half of a one-minute clip is thirty seconds, so a long watch is easy there. She finishes many of them, and watches less in all.

Second on her list is "The Great Bread Lie", an angry video that many people wave away with "not interested". Our label doesn't see that either.

{{figure: three-videos@first-guess}}

> Think first: The clip has the best chance of a long watch, and Asha's evening is getting shorter. What else should the ranker guess?

Ordering by minutes alone doesn't help. Long videos win again, and the angry one comes first.

So ask the ranker for more than one guess, and add them up. It reads each candidate once, and answers four questions:

- How likely is a long watch?
- How many minutes will she watch?
- How likely is a "not interested" tap?
- How likely is a click?

That's a **multi-task model**: one model that answers several questions about the same video at once. We could train a separate model for each question. But then every candidate is scored four times inside the same {{rank_ms}}, and the four can't share what they learn about a video.

How much each guess counts in the sum is its weight. {{fig:guesses}} draws the weights as dials that people can turn.

{{figure: guesses}}

Here are our weights, and the guesses for three videos that want the same place. Minutes past twenty don't count, so one endless video can't win alone.

| | Chance of a long watch | Minutes, on average | Chance of "not interested" |
|---|---|---|---|
| The clip | 40% | half a minute | half a percent |
| "The Great Bread Lie" | 35% | five | 5% |
| The lesson | 30% | four | half a percent |
| What it's worth | 1 for a sure one | 2 for twenty minutes | 10 taken away for a sure one |

Take the lesson. Its long watch is worth 0.3. Four minutes are a fifth of twenty, so they add a fifth of 2, which is 0.4. Its few taps take away 0.05, and that makes {{lesson_score}}.

{{figure: three-videos}}

The clip comes to {{clip_score}}, and the angry video to {{rant_score}}. The lesson was last, and now it's first.

People choose the weights, and settle them by trying them on real viewers. If the product team wants fewer annoyed viewers, they turn up one dial, and the model stays as it is. The logs can't choose for them, because no log says how many minutes one annoyed viewer is worth.

The click has next to no weight. Clicks are plentiful, and learning to guess them helps the model with the other three.

Adding the guesses up brings a new duty. Each must be right as a number, and not only in the right order. So every day we compare the guessed minutes with the real ones.

Each video's score is now sensible. Then we put the twenty best together, and fourteen are from one channel.

## Step 7: Choose the page, not just the best videos {#whole-page}

Fourteen of Asha's twenty best videos come from Crumb Lab. Each one is a fair pick. Together they make a dull page, and if she doesn't fancy Crumb Lab tonight, she leaves.

{{figure: one-channel@by-score}}

> Think first: Every one of these videos is a good pick, and the page is still bad. Where do we fix that?

We can't fix it in the ranker. It scores one video at a time, so it never sees the other thirteen. Nor can the finders return only two videos from each channel, because they can't tell which two are best.

So add a last step that sees the page as a whole. That's **re-ranking**. Walk down the ranker's order, and take each video unless it breaks a rule:

- at most two videos from one channel
- no near-copy of a video already taken
- not everything on one subject

Stop at {{shown_per_request}}. On Asha's page, the first two Crumb Lab videos go in. The third is passed over, and a video about rye flour from another channel takes its place.

{{figure: one-channel}}

The things we must never show are checked once more here. A policy mark may have arrived since the video was found.

These are plain rules, apart from the model, so the product team can change one this afternoon and test it. But each one passes over a video that scored higher, and rules pile up and argue. So each has an owner, and is tested like a model.

The page looks right. Yet ten minutes ago Hearth Lane, a small channel Asha follows, put up a video about rye bread. It's nowhere.

## Step 8: Give a new upload its first viewers {#new-upload}

"My First Rye" can't reach anyone. The index is rebuilt at night, so the taste finder can't see the video. Even tomorrow, the ranker will find no watches to go on, and score it low. Nobody sees it, so nobody watches it.

{{figure: first-hour@hidden}}

> Think first: A video is ten minutes old and nobody has watched it. How does it reach anyone?

Adding it to the index the moment it arrives is worth doing, but it only clears the first hurdle. The video is found, the ranker still sees no watches, and it stays off the page.

This is a **cold start**: having nothing to go on yet. Waiting won't end it, so we plan the first showings ourselves.

A third finder reads only today's uploads. It returns the ones from channels the viewer follows, then the ones near their taste, judged by title, subject and channel. And on some pages, the page rules keep one place for a new upload, whatever its score. That's a held place.

Each upload that passes policy gets about {{first_shows}} this way. A channel gets only a few held places a day, or someone would upload a thousand videos to collect them.

Meanwhile a small program, the counter, reads the watch reports as they arrive. It updates each video's counts within minutes, so the ranker soon has something to go on.

{{figure: first-hour}}

Asha follows Hearth Lane, so the new finder returns the video. It scores a little under the last place on her page, but the held place is free, and she sees it. Over its first day, "My First Rye" collects the rest of its first showings.

What comes back is a weak signal. Usually {{long_watch_pct}} of showings end in a long watch, so we expect about {{first_long_watches}}. And many of these viewers follow the channel, which makes them kinder than strangers.

So the score moves only a little. The held places carry the video through its first showings, and after that it has to win places by score.

We can afford this. All of a day's uploads together need one held place in every {{lists_per_first_show}}, so most pages hold nothing back.

Some held places go to dull videos, and the viewer gives up a slightly better one. And a good video for a rare taste can miss its people in those first showings.

New videos can reach Asha now, and her list looks right. From here on, the risk is changing it and fooling ourselves.

## Step 9: Test a new ranker on real viewers {#live-test}

Every night the ranker is trained again on newer rows. This week we also changed its design. On old lists the new one does better. But nobody has seen a single list that it would make.

> Think first: The new ranker does better on last week's lists. What would convince you that it is better for Asha?

Start with what that check is. The trainer is the program that trains the ranker, and it leaves the newest day of lists out of training. Then each ranker puts those unseen lists in its own order, and we ask whether the long watches move towards the top.

It's cheap, and it throws out bad ideas in an hour. But every one of those lists was made by the old ranker. The check can't show what viewers would do with lists that were never made.

Old lists can tell us what's worth trying. Only real viewers can tell us what should stay, and for that we run an **A/B test**: two groups of people, two versions, and one fair comparison.

{{figure: two-groups}}

Split people, not lists. A fixed rule on the viewer's number puts Asha in one group, and she stays there. If she met both versions, her coming back next week couldn't be credited to either.

Run it for at least {{test_weeks}}. Something new excites people for a few days, and coming back takes time to show.

Then judge it on what we were asked for: watch time for each viewer, and the share who come back within a week.

Beside those stand guardrails: measures that must not get worse, even when the main ones improve. Ours are "not interested" taps, how many channels people see, and how fast a list arrives.

{{figure: goal}}

Two groups with the same ranker would still differ a little, by luck. One viewer in a hundred is {{test_viewers}} in each group, and with that many, luck is small.

Say {{return_pct}} come back within a week. Then luck alone moves that share by more than {{test_margin}} in only five tests out of a hundred. So a bigger gap is probably real. Minutes vary far more from person to person, so they get a wider margin of their own.

A winner goes to everyone in growing shares, with the old ranker ready to take over. Each idea costs weeks, and most don't win.

This one doesn't. {{fig:two-verdicts}} sets the two checks side by side.

{{figure: two-verdicts}}

It won clearly on old lists. With real viewers, nothing moved. How can both be true?

## Step 10: Don't blame a video for its place {#place}

This is the problem from the start. "Why Your Loaf Is Flat" sat in tenth place all month, and few people watched it. So the old lists say nobody wants it, and both rankers learned that. The new one wins on old lists by agreeing with the old one.

> Think first: "Why Your Loaf Is Flat" was always tenth and few people watched it. What should the ranker learn from that?

People look at the top, and tire on the way down. So part of every label is about the place. That's **position bias**: a video gets watched partly because of where it was shown.

Put some example values on it. The cup final, shown first, got a long watch 12 times in a hundred. The flat loaf, shown tenth, got one 8 times in a hundred. Count watches, and the cup final wins.

{{figure: first-and-tenth@watched}}

Now compare each one with what its place usually gets.

{{figure: first-and-tenth}}

The flat loaf did twice as well as a video in tenth place usually does. The cup final got not much more than half of what first place usually gets. The loaf was a good video in a bad place.

So tell the ranker where each video was shown. The place is one more saved fact in each row. In training, the ranker can put a low place's few watches down to the place, and keep the rest for the video.

The flat loaf was never anywhere else, so it can't teach the ranker what tenth place does. The many videos that stood high on one list and low on another can, and what it learns there holds for the loaf too.

Tonight's candidates have no place yet, because the score is what decides it. So we ask the same of each: if this one stood first, would she watch it? With the place equal for all, only the videos differ. Giving each its old place would hold the low ones down again.

The home screen and the list after a video have their own places, so the ranker is told which one it was. And a video that never came on screen gets no row at all, because not seen isn't the same as not wanted.

This is only an estimate. The old ranker put the videos it thought better at the top, so good places and good videos mostly come together in the logs. The ranker can't be sure which one earned a watch. Rows where the place was pure chance would tell them apart, and we have none yet.

It also helps only videos that were shown somewhere. "Bread Without an Oven" is found for Asha every evening, and never makes the page. It has no row at all.

## Step 11: Give a few places away by chance {#by-chance}

The ranker thinks "Bread Without an Oven" isn't for Asha. It isn't shown, it leaves no row, and tomorrow's ranker has no reason to think otherwise. A mistake like that never ends by itself.

{{figure: round-and-round@closed}}

> Think first: The ranker is wrong about a video, so it never shows it. How would we ever find out?

| Option | Verdict |
|---|---|
| Wait, more logs will fix it | Breaks: more logs hold more of what the ranker already picks, and still no row for what it leaves out |
| Show the ones that nearly made the page | Works at a cost: it's cheap for viewers, but it says nothing about a video the ranker is badly wrong about |
| Draw at random, and save how likely the draw was | Our pick |

So let chance pick a little of what is shown. In {{tried_list_pct}} of lists, we give one place away by a draw, like a lottery. Both the place and the video are drawn, the video from the candidates that didn't make the page. The rules about what we must never show still hold.

This is **exploration**: showing a few videos by chance, to learn what we wouldn't otherwise find out.

{{figure: round-and-round}}

One evening the draw gives seventh place to "Bread Without an Oven", and Asha watches it to the end. Her row goes into that night's training. One row proves little. But if hundreds like her do the same, a later ranker scores such videos higher, and they reach the page without a draw.

We save how likely the draw was, too. That evening {{left_out}} were left out of Asha's list, and the draw could show only one. So its row has to count for many, or the left-out videos would hardly weigh anything in training. Go deeper works out how many.

These rows pay twice more. Their place was chance too, so they show what a place does by itself. And no ranker chose them, so they're the fairest old lists to test on.

It costs one place in a few lists, and it gives us {{tries_per_day}}. That's far too few to judge each video in the library. It's plenty to learn which kinds of video the ranker gets wrong.

Most drawn videos are worse than what they replaced. So the draw gets a fixed share of lists and no more, with an owner and a test of its own. And one blind spot stays: a video that no finder ever returns still has no chance.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Asha asks for a list.

{{figure: flow-list}}

Then what she does with it becomes something to learn from.

{{figure: flow-watch}}

At night, those rows make the next ranker.

{{figure: flow-night}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Say what a good suggestion is before you name a model. Then spend your time on two things: getting from the library to a page in time, and what your logs can't tell you. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what should go up, where lists are shown, how many and how fast |
| 8 | Steps 1 and 2: the popular list, and what a good suggestion is |
| 9 | Steps 3 and 4: a few hundred candidates, found near her taste |
| 10 | Steps 5 to 8: honest rows, one score, the whole page, new uploads |
| 12 | Steps 9 to 11: a test on real viewers, the place, and a little chance |

Say early that your logs only hold lists the old system made, even if you only fix it at the end.

Expect a push on a video that plays to a sleeping viewer, on a brand new viewer, or on a finder that is late. Another is a test with more minutes and fewer people coming back. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a popular list, and filled Asha's screen again with each design.

1. No model yet: show what's popular, and keep it as the one to beat.
2. A click that rewards bait: count a long watch instead.
3. A library far too big to score: something cheap picks a few hundred, and a careful model orders them.
4. Candidates that are all popular: look near the viewer's taste.
5. Facts that change later: save each one as it was used.
6. A screen full of short clips: several guesses, weighed and added up.
7. One channel everywhere: rules that see the whole page.
8. An upload nobody can find: planned first showings, and counts within minutes.
9. A ranker that wins on old lists: let real viewers decide.
10. A good video in a bad place: tell the ranker the place, and score everything as if first.
11. A video that's never shown: give a few places away by chance, and save the chance.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When nobody is watching {#asleep}

One video plays after another, and Asha is asleep. Every one of them runs past its halfway point, so every one earns a yes. The ranker learns that she loves whatever plays at two in the morning.

{{figure: still-playing}}

So a video she didn't start counts only after some sign of her: a tap, a pause, a change of volume. Without one, it gets no label at all. Calling it a no would be just as wrong.

People who make videos will learn our rule as well, and cut their videos to reach the halfway mark. So check the label itself. Ask a small sample of viewers, "Was this worth your time?" If long watches and those answers drift apart, the label needs changing, not the model.

### Someone opens the app for the first time {#first-visit}

A new viewer has watched nothing, so they have no place on the map of tastes. Start from what's popular in their language and country, spread over many subjects. A page of only the top videos teaches us nothing about them.

{{figure: first-visit-page}}

Their first long watch already gives them a place, because a viewer's place is worked out when they ask. So the second page of the same visit can change. We can also offer a few subjects to tap, but most people skip that, so nothing may depend on it.

Judge new viewers apart from the rest. There are few of them in any average, so a ranker can get worse for them while the total looks fine.

### When a part is slow or down {#slow-part}

The ranker gets {{rank_ms}}, half of the time one list has. With the finders, the facts, the page and the save, that leaves {{spare_ms}} for a bad moment.

The finders start together. One that hasn't answered when its time is up is left out, and the list is made from the others.

{{figure: late-finder}}

Every other part has a plan too, and Asha always sees a list:

- The ranker is down: take the best few from each finder in turn. Their scores can't be compared, since one measures nearness and another counts viewers.
- Everything is down: show the popular list.
- One fact has gone wrong: go back to the last ranker that didn't use it.
- The list can't be saved: send it anyway, and leave it out of training.

At the busiest moment, we need {{peak_scores}}. If the machines can't keep up, hand the ranker fewer candidates before you swap in a smaller model. The last hundred rarely make the page.

### Was it the finders or the ranker? {#who-missed-it}

Asha searched for a bread video and loved it, and we never suggested it. Who should have? Take videos that people watched properly, search included, and look at the last list we made them before that.

{{figure: lost-where}}

If the video wasn't among the candidates, no ranker could have helped. The share that was there is the finders' **recall**: of the videos people went on to enjoy, the share the finders had found. If it was there, ask how high the ranker put it.

Judge each finder by what only it brings. One that returns what the others already found is using up its share for nothing.

A taste finder that keeps missing may have been trained on the wrong videos to push away. Picked evenly from the library, nearly all would be ones nobody watches, and the models learn only that popular beats unknown. So pick each as often as it's shown, and add some that the viewer was shown and skipped.

The index can also be at fault, since it skips a few groups. For a small sample of viewers, compare its answer with a full search. If it misses too many, let it look in more groups, and pay for that in time.

It's a large thing to keep, too. The places of the whole library are too many for one machine's memory, so they are split over several that search at the same time. Working out every place again is a full pass over the library, which we refused to do for one list in step 3. Once a night, for everybody, it's affordable.

### How much one row counts {#counting-rows}

Most videos we show are never watched properly. Keeping every row takes {{row_bytes_all}} a day.

So keep every long watch and every "not interested" tap, because there are few of them. Of the rest, keep one in {{keep_one_in}}. That takes {{row_bytes_kept}}.

But now long watches look far more common than they are, and the guesses come out too high. So each row that was kept by chance counts for {{keep_one_in}} in training. In general, count a row for one over its chance of being there. It's called **inverse propensity weighting**.

The same rule works for a drawn video. One list in a hundred makes a draw, and it picks one of the {{left_out}} that didn't make the page. One over that chance makes its row count for {{draw_weight}}.

That would be right if every drawn video were seen. But a row exists only if the video came on screen, and fewer people scroll down to seventh place. The app's reports tell us what share do. Divide by that share too, so "Bread Without an Oven" stands for even more.

A row that heavy can swing a whole night's training. One person falling asleep would move everything. So we cap the weight.

The cap has a price of its own. Training gets steadier, but the left-out videos count for less than they should, and the ranker leans back towards what it already picks. In tests we use full weights, over many draws.

### When the lists slowly get worse {#slow-decline}

Nothing crashes. The app is fast, and people simply watch a little less each day. By the time that shows in watch time, it has been going on for a week or more.

{{figure: two-weeks}}

So look at what moves first, every day:

- the share of facts that are missing, and facts that have shifted since training
- the guessed minutes against the real ones
- how many channels each viewer sees

One cause is in our own rows. Reports of the newest watches are still coming in. Train too early, and every watch that hasn't been reported reads as a no, so the newest videos look the worst. Give each list some hours to collect its reports, and leave out the ones still waiting.

If the nightly training fails, keep yesterday's ranker. It's good for some days, because the facts it reads are still fresh. After that, somebody should be woken.

### Judging a ranker on old lists {#old-lists}

The trainer runs this check each night, on the day of lists it held back. For the same ranker with newer rows, that's enough to catch a bad night. A changed design still has to face real viewers. The check asks two separate things.

The first is order: are the long watches near the top? The second is **calibration**: do the guesses come true as often as they say? Of the videos given a 30% chance of a long watch, about 30 in a hundred should get one.

A ranker can pass the first and fail the second. Suppose its guesses for "not interested" run ten times too low. Within that one guess the order is perfect. But we add the guesses up, so now a tap takes away almost nothing, and the angry video beats the lesson.

Read both by kind of viewer and kind of video, since a better total can hide harm to new viewers or small channels. And give most trust to the drawn rows. Everything else was picked by a ranker, so a new ranker that agrees with it looks better than it is.

### Watching goes up, and people stop coming back {#binge}

A test shows more minutes and fewer people returning the next week. What happened?

{{figure: long-evenings}}

Longer evenings of one kind of video can tire people out. They watch more tonight, and one day they don't open the app. Our two goals have come apart, and the second is the one that lasts. So don't ship it.

Look at variety and at the "not interested" taps. Lower the weight on minutes, and test again. Coming back can't be a label for one video, but it can decide which weights we keep.

Some effects take longer than any test. So keep a small group of viewers on the old ranker for months, and compare. It's the only way to see what many small wins have added up to.
