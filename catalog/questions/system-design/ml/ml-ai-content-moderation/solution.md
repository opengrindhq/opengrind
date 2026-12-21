## The question {#question}

Design a system that checks what people upload to a community app: text, images and short videos. For each upload it decides whether to publish it, hold it for a person, or block it. Most uploads are fine and should appear at once. A few are harmful and shouldn't.

{{figure: question}}

We'll follow one video. Quillbay is an app where neighbours post to local groups. On Saturday at 21:40, its busiest hour, Dex Varga posts a 30-second phone video to Riverside Neighbours, a group of 40,000 members.

For eleven seconds it shows a street outside a bar at night. Then two men kick a man who is lying on the pavement. Dex's caption says "this is what happens to his kind round here 😂".

On Sunday morning, Rosa Lindqvist posts the same video with the faces blurred. Rosa edits the local paper, the Riverside Courier. The caption says: "Police are asking for witnesses to Saturday night's attack on Mill Street. Did you see it?"

Dex's post mocks a man being hurt. Rosa's post could help him. The pictures are the same, so whatever we build has to tell the two posts apart.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can we do with an upload? | Publish it, hold it hidden until a reviewer decides, or block it. Whoever posted a blocked upload sees which policy it broke, and can appeal. |
| How many uploads, and how fast must we decide? | About {{uploads_per_day}}: mostly text, then images, and a tenth short videos. The evening peak is three times the average. Once it has arrived, an upload waits at most {{deadline_s}}. |
| What counts as breaking the rules? | A written policy in five parts: violence, hate, sexual content, harassment and spam. A post is judged as a whole, its media and its words. Real violent footage shared to inform or condemn is allowed. Shared to praise or mock, it breaks the violence policy. |
| How much breaks a policy? | About {{violating_pct}} of uploads. Many of those are copies of media we removed before. |
| Who can look at uploads? | A team of {{reviewers}}. Each does about {{items_per_reviewer}} a day. Plan for four fifths of that. |
| What exists today? | Lists of banned keywords, kept by the policy team. A match is held for a reviewer. Members can report a post too. The record keeps what was done to a post, not why. |
| Can we test on real traffic? | Yes, split by the account that uploads. |

So we build a service that decides every upload before it appears, and keeps the reviewers' work inside what the team can do. It learns from their verdicts, and from appeals.

What does doing well mean? Fewer people see posts that break a policy, and few good posts are blocked. We count both for each policy and each kind of media, because a good total can hide a bad corner.

We leave out live streams, ads, private messages and banning accounts. The sound of a video is out too, and so is the fine detail of reading each language. Writing the policy is someone else's job.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{deadline_s}} to decide.** Everything that reads an upload happens before it appears. The slowest path is a video that every model reads, and it has to fit.

**One upload in {{uploads_per_review}} can have a person.** That's all the team can do in a day. {{fig:day-at-scale}} shows how small that is. Models decide the rest, and people get the few where a person changes the answer.

{{figure: day-at-scale}}

**{{dense_accelerators}} to read every frame of every video.** An accelerator is a chip that runs models fast, such as a GPU. Videos are only a tenth of the uploads, and reading them whole would be nearly all of the cost.

**{{copies_per_day}} are copies of media we already removed.** Recognising a copy is far cheaper than judging it again.

{{all-numbers}}

## Step 1: Hold what the keyword lists flag {#keyword-rule}

Dex's video arrives at 21:40, and Quillbay has {{deadline_s}} to decide whether it appears. Nobody has trained a model for this. There's nothing to train one on yet: the record says what was done to each post, not which policy it broke.

> Think first: An upload must be decided before it appears, and nothing has been trained. What can decide it tonight?

Start with what exists. The policy team keeps lists of banned words. So the app sends every upload to a decision service, and the service checks the words of the post against the lists.

If a word matches, the post is held, hidden, until a reviewer reads it. If none does, it's published at once.

The service saves each decision in a record, under the upload's id. We'll need that record in every later step.

{{figure: first-night}}

Run two posts through it. Dex's caption holds no listed word, and nothing looks at the video. So the attack appears in front of 40,000 neighbours.

A surfer's beach photo says "killer waves today", and that matches "killer". It's held.

Lists need no training, and anyone can read why one acted. They stay to the end of this design for two jobs. Every model has to beat them, and they take over when the models are down.

But they only read words. A picture passes unread, and a harmless phrase is held because it shares a word with a threat. The lists hold {{keyword_holds_per_day}}, and most of them are like the beach photo.

To do better, something has to learn from posts like Dex's. So somebody has to say which posts break which policy.

## Step 2: Have reviewers label a random share {#audit}

At 22:15 one member reports Dex's video, and at 23:30 a reviewer removes it. The record now says "removed". It doesn't say which policy the post broke. And without that one report, no reviewer would have seen it at all.

> Think first: A reviewer removed Dex's video after one report. What should a model learn from, and from which posts?

First, what to learn from. A model learns from a **label**: the right answer for one past example. Reports make poor labels. A group can report a post it dislikes hundreds of times, and a group that enjoys an attack reports nothing.

So our label is a reviewer's verdict on the whole post. The reviewer watches the video with its caption, and answers yes or no for each part of the policy. One post can break several parts, so the label is a row of yes-or-no answers, which is called multi-label. It also says which version of the policy was in force.

Second, which posts? So far reviewers see only what the lists hold and what members report. The lists can't see a picture. If its words are clean and nobody complains, no reviewer ever meets it.

Learning only from the posts something sent to a reviewer is called **selection bias**. More of the same labels won't fix it. Calling every unread post "fine" is worse: the model would be taught that the lists were always right.

So draw on purpose. Every upload has the same small chance of being read, whether it was published, held or blocked. That comes to {{draws_per_day}}.

{{figure: who-gets-read}}

We save the chance with the draw. Then one drawn post stands for {{draw_weight}} whenever we count anything. Later steps test every model on these posts too, because they come at real rates.

Two reviewers read each drawn post, and neither sees the other's answer. On Dex's video, both say yes to violence, because it mocks a real attack.

One says yes to hate as well. A senior reviewer settles it as no, since "his kind" names no group. So the label says violence, and nothing else.

A week of draws finds {{audit_violating_week}} that break a policy. About two in five are pictures or videos with clean words, which the lists could never catch.

The cost is people's time: every drawn post takes two reviews. And a draw finds a miss after others have seen it. It teaches us; it doesn't protect anyone tonight.

Now we have honest labels. But reviewers still decide only a sliver of the uploads. What decides the rest?

## Step 3: Train a small model for each kind {#small-models}

The whole team can do {{review_capacity}}. That's one upload in {{uploads_per_review}}. The rest need a model, and it has to read words, pictures and videos.

> Think first: People can read one upload in {{uploads_per_review}}. What decides the rest, across words, pictures and videos?

Train one small model for words and one for pictures, on the reviewers' verdicts. Neither starts from nothing. Each begins as a model already trained on a great deal of text or images, and we train it further on our labels. That's **transfer learning**, and it means we need far fewer labels of our own.

Each model gives five scores, one for each part of the policy. A score runs from 0 to 1, and higher means more likely to break that part.

The words model reads a caption or a text post. The picture model reads an image. A video is a run of still pictures, called frames, so for now the picture model reads all of them. For each part of the policy we keep the highest score of any frame.

{{figure: small-readers}}

Take Dex's post. The caption alone scores 0.08 for violence and 0.22 for hate. It's unkind, but it could be about anything. The frames are clearer: the attack scores 0.81 at second 13.

For now, a score over one half on any part blocks the post. So Dex's video would be blocked at 21:40, before anybody saw it.

It would be, if we could afford to read it. Thirty seconds of video is nine hundred frames, and reading them all takes {{dense_video_s}} of an accelerator's time. An upload may wait {{deadline_s}}.

Most of those frames show an empty street. Do we have to read them all?

## Step 4: Read a video from a few frames {#frames}

A video could be split over many accelerators to finish in time. The bill stays the same. At the evening peak, every frame of every video keeps {{dense_accelerators}} busy.

> Think first: Reading every frame of every video takes thousands of accelerators. What could we read instead, and what might we miss?

| Option | Verdict |
|---|---|
| Every frame | Works at a cost: it misses nothing a frame shows, but takes sixty times the accelerators of our pick |
| The first frame only | Breaks: Dex's first frame is an empty street and scores 0.03, and anyone can put harm after a harmless start |
| Fifteen frames, one every two seconds | Our pick |

Neighbouring frames look almost alike, so most of them tell us nothing new. The service decodes the video, which turns the file back into pictures, and keeps fifteen of them. Reading a few frames in place of all is called **frame sampling**.

{{figure: thirty-seconds}}

The attack runs from second 12 to second 15. So the frames at 12 and 14 fall inside it. The best of them scores 0.79, against 0.81 for the best of all nine hundred. It's still over one half, so the post is still blocked.

We keep the highest score, not the average. Harm in one frame is harm in the post, and an average would let thirteen frames of empty street hide it.

Now a video costs {{video_cheap_ms}} to read, and all the videos at peak keep {{sampled_accelerators}} busy.

The price is what falls between the frames. A scene shorter than two seconds can slip through. Go deeper has a fix for that.

Then comes Sunday at 09:10. Rosa posts the same video, asking for witnesses. Its frames score 0.76, and it's blocked too.

## Step 5: Read the frames and the words together {#together}

Rosa's frames score 0.76, and Dex's 0.79. Of course they do: it's the same footage. Only the words tell the posts apart, and the words model never saw the video.

> Think first: Rosa's frames and Dex's frames score the same. What can tell the two posts apart, and can we afford it for every upload?

Adding the two scores doesn't help. Dex's caption alone is mild, and Rosa's is harmless, so the sums barely differ. The meaning is in the pair.

So one model has to read both at once. We train a large model that takes the frames, the words and the group the post goes to. It learns from the same labels, and gives the same five scores.

Inside, each word and each patch of a frame is one item in a single list. The model weighs every item against every other. So the word "witnesses" can change what the kick means.

{{figure: two-posts}}

Reading Dex's frames beside "his kind round here", it gives 0.93 for violence. Reading Rosa's beside "asking for witnesses", it gives 0.04.

It's slow, though. It takes {{heavy_ms}} on one upload. On every upload at peak, it would keep {{heavy_all_accelerators}} busy, nearly all of them on posts that are plainly fine.

So let the small models sort the uploads first. If every score is under a low bar, 0.30, the post is published. Anything else is passed to the large model, whose score decides. That's a **cascade**: cheap models read everything, and a costly one reads only what they pass on.

About {{unsure_pct}} of uploads are passed on. Small and large models together then keep {{both_accelerators}} busy, less than a quarter of the large model alone.

Does the slowest path fit? A video is decoded, read by the picture model, then read by the large one. That takes {{video_path_ms}}, and leaves {{headroom_ms}} for waiting in line at a busy moment. If the large model is late even so, the post stays hidden until its score comes, and Go deeper shows how.

The cascade has a blind spot. A harmless picture and harmless words can be harmful together, and such a post stays under the bar. The large model never sees it. Go deeper comes back to that as well.

So Rosa's post is published, and Dex's is blocked at 0.93. That sounds certain. Is it?

## Step 6: Make each score a real chance {#real-chance}

Take the posts from our random draw that the large model scored between 0.90 and 0.95 for violence. Only {{dex_chance}} of them broke the policy. The rest were news, witnesses and films, and we would have blocked them with no person looking.

> Think first: The large model says 0.93. What does that number mean?

It isn't a chance. The large model learned mostly from posts that the lists held or members reported. Harm is far more common there than on Quillbay as a whole. So the model expects more of it, and its scores run high.

The random draw comes at real rates, so it can correct this. Group the drawn posts by the large model's score, and count how many in each group really broke the policy.

{{figure: score-buckets}}

That gives a map from score to chance, one for each part of the policy. Making a score match how often the thing really happens is called **calibration**. From here on, every decision reads the chance, never the raw score.

Is the map good enough to act on? Four weeks of draws hold {{map_rows}} with a score like Dex's. That fixes the chance to within {{map_moe}}, either way.

That's enough to say "somewhere near six in ten". One week would be too few.

So Dex's 0.93 becomes a chance of {{dex_chance}}. Rosa's 0.04 becomes 0.01.

The map is fitted again every week, on the last four weeks of draws. The model never trains on those weeks, or it would be marking its own homework.

The cost is that the map runs weeks behind. It's also an average. If the model reads one kind of post badly, such as one language, the map hides it. So we check it by language and kind of media too.

Now we know what Dex's score means. More than a third of posts like it break nothing. Should we block it?

## Step 7: Give each policy its own lines {#policy-lines}

One line at a half would block Dex's post. It would also block the {{dex_harmless_pct}} of posts like it that break nothing. Those are news, and people asking for witnesses.

Under spam, that mistake hides an advert. Under violence, it silences a witness. One line can't suit both.

> Think first: Dex's post breaks the violence policy at a chance of {{dex_chance}}. What happens to it, and who decides?

Each policy has an owner, and the owner sets two lines on the chance. Above the block line, a post is blocked with no person. Below the review line, it's published. In between, it's held for a reviewer.

A line like this is called a **threshold**: the chance at which an action changes.

The owner places the block line where a wrong block is rare enough to accept. For violence that's 0.90, so even right at the line, nine in ten blocks are correct. For spam it's 0.60.

{{figure: two-policies}}

Dex's post has a chance of {{dex_chance}} for violence. That's under the block line and over the review line of 0.20, so it's held. An advert with the same chance of being spam is blocked.

A post has five chances, one for each part of the policy. It gets the strictest action that any of them asks for.

The lines sit in a table apart from the models, and every change makes a new version. Suppose the owner decides to accept fewer mistakes tomorrow. They move a line, and no model is trained again.

The price is a wide band between the lines, above all for violence. Every post in it waits for a person. How many is that on a Saturday night?

## Step 8: Fit the review band to the team {#review-cap}

Over a whole day, it fits. Posts between the lines, two reviews for each drawn post, and appeals add up to {{review_load}}. We plan for {{review_target}}.

The busiest hour doesn't. In that hour, {{peak_band_hour}} land between the lines. Even with twice the usual staff in the evening, there are only {{peak_places_hour}} for them.

> Think first: The team has a fixed number of places, and the evening brings more doubtful posts than that. Which ones get a person?

Holding them all is the easy answer. Then the wait grows until midnight, with thousands of harmless posts hidden in it. Lowering the block line is worse: it makes the work go away by blocking people who did nothing wrong.

So give out the hour's places, and let the review line move. A place should go where a review prevents the most harm. That depends on how likely the harm is, and on how many people would see it.

We rank by chance times reach. Reach is how many people the post can be shown to: the members of the group, plus the poster's followers. We know that before the post appears, even for an account made a minute ago.

{{figure: hour-places}}

Take two posts. Dex's has a chance of {{dex_chance}}, in front of 40,000 people. Another has a chance of 0.85, in a group of twelve. The second is likelier to break the policy, but Dex's could do far more harm, so it goes first.

The posts waiting for a person, in that order, are the **review queue**. The top ones are held until the hour's places are gone. A post below that point is published, and keeps its place in line for a quieter hour. If its views climb, or a member reports it, it's ranked again.

At 21:52, twelve minutes after it was posted, a reviewer opens Dex's video. The post is blocked, and nobody but Dex and the reviewer has seen it.

The cost is plain. In a busy hour, some doubtful posts are seen before a person reads them. The random draw counts how many of them broke a policy, so the team's size is a choice made with numbers.

By Sunday morning, sixty copies of Dex's video have arrived from other accounts. Each one is new to every model.

## Step 9: Catch copies of what was removed {#copies}

The copies are mirrored, cropped and recoloured, and every one goes through every model. Twelve are blocked. Forty-one take a reviewer's place. Seven, with mild captions, are published.

> Think first: We already decided Dex's video. Why are we paying to decide it sixty more times?

We could store a hash of the file: a short code worked out from its bytes. But a mirrored video has different bytes, so its code has nothing in common with the first. That finds exact copies only.

We need a code that follows what the eye sees. A **perceptual hash** is a short code made from a picture's shapes and light. Recolour the picture or save it smaller, and only a few digits of the code change. So near copies get near codes.

{{figure: three-copies}}

When a reviewer blocks a post, we store a code for each frame we read, and one for its mirror image. Together these are the bank. Every new upload is looked up there first.

If several of its frames are close to the same entry's, it's blocked, with no model and no reviewer. A single match isn't enough, because one dark street looks like another.

Fifty-four of the sixty copies match. Six are cropped so hard that they don't, and those go through the models as before. Across Quillbay, copies like these are {{copies_per_day}}, and that work now nearly disappears.

The lookup takes {{hash_ms}}. The {{hash_bank}} take {{bank_bytes}}, and the index that finds close ones takes a few times more. That still fits in memory. We build a new index beside the old one and then swap, so each server needs room for two.

But a match doesn't read the words. On Sunday at 09:10, Rosa's post arrives. Its frames match Dex's, blurred faces or not. It's blocked in milliseconds, and no model or person has read a word of it.

## Step 10: Let appeals correct the label and the bank {#appeals}

At 09:25, Rosa appeals. Left alone, the bank would do this to every news post with that footage. We'd only ever hear from the people who complain.

> Think first: Rosa's post was blocked by a match, and she appeals. What should change besides her post?

A second reviewer reads the post, one who hasn't seen it before. They restore it at 10:05. If we stop there, the next news post is blocked in the same way. If we delete the bank's entry, the copies that mock the attack come back.

So an upheld appeal changes three things.

{{figure: appeal}}

- The post is published.
- The label is corrected. The reviewer's verdict, "breaks nothing", becomes the post's label. A post that had a label gets a new version of it, and the old one is kept.
- The bank's entry changes. Each entry now says where its footage is banned: in every context, or only in some.

A match on "every context" still blocks at once. A match on "some contexts" goes to the large model, which reads the words.

Matched posts also get a score map of their own. Far more of them break the policy, so the same score should mean a higher chance.

At 10:20 a news account shares the footage. It matches, the chance comes out at 0.02, and it's published. A copy captioned "lol" matches too. Its chance is 0.95, over the block line, so it's blocked.

We also count, for each policy and each entry, the **overturn rate**: of the blocks people appealed, the share a second reviewer reversed. When it jumps, something is wrong with that policy or entry.

It's a warning, though, not a measure. Many people never appeal, and some appeal everything. How often we block by mistake comes from the random draw, which includes blocked posts.

The cost is {{appeals_per_day}}, all out of the same team. And an entry marked "some contexts" sends its copies back through the large model. Most entries are banned in every context, so few do.

## Step 11: Ship the next model through gates {#next-model}

Five weeks later there's a new large model, trained on the copies and on Rosa's post. On the last four weeks of draws it beats the old one, with all policies counted together. Do we switch?

> Think first: The new model wins on the last four weeks of draws. What could still go wrong when it meets Saturday evening?

Two things. A total can hide one policy that got worse. And nobody has counted how many posts it would hold in a busy hour. So it passes three gates, and each shows what the one before can't.

{{figure: gates}}

First, past draws. Neither model trained on these four weeks. For each policy, at that policy's own lines, we count how many breaking posts each model catches, and how many of its blocks are wrong.

Is that enough posts? Violence is the rarest part, at {{violence_pct}} of uploads. Four weeks still hold {{gate_breaks}} that broke it.

So the share a model catches is known to within {{gate_moe}}, either way. A smaller drop won't show. For violence in videos alone there are fewer, so we pool more weeks.

Second, live posts. The new model scores every live upload, and nothing acts on what it says. That's **shadow scoring**. We run it for three days, a Saturday among them.

This one would put {{new_peak_band}} between the lines in the Saturday evening hour, half as many again as the old model. They would push posts like Dex's out of their places.

The owners read some posts where the two models disagree, using the {{spare_reviews}} the plan leaves over. The new model turns out to hold every fight in a football clip. It goes back for more training.

Third, a growing share of accounts. The mended model acts for a few accounts, then more. We split by the account that uploads, using a fixed rule on its number. We can't split by viewer, because a post is published or blocked for everyone.

Each side gets its own share of the review places, or the new model could take them from the old.

We watch three things: upheld appeals, the places used, and the time to publish. The old model stays loaded, so going back takes a moment.

How long does this take? A routine retrain, with the same inputs and lines, needs the past draws and a few days of shadow scoring. A new input or new lines needs two weeks on a tenth of accounts as well.

In that time the draw finds {{trial_breaks}} that break some policy on the new side. That's enough to compare all policies together. It's too few for violence alone, so violence rests on the first gate.

The cost is a good model that waits, and two models running at once.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Dex's video arrives.

{{figure: flow-upload}}

Then a reviewer reads it, and Rosa's post meets what they left behind. This time the entry is marked from the start.

{{figure: flow-review}}

Weeks later, the verdict helps to make the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what media costs to read, on what one decision needs, and on the team's limit. The kind of network inside each model matters less. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the three outcomes, the policy, the reviewers |
| 8 | Steps 1 and 2: the lists, labels, a random draw |
| 12 | Steps 3 to 5: small models, a few frames, words and frames together |
| 11 | Steps 6 to 8: a real chance, lines for each policy, the team's places |
| 8 | Steps 9 to 11: copies, appeals, a safe release |

Say early that the same footage can be harmful or helpful, and that the words decide. It drives half of the design.

Expect a push on harm that only shows in the pair, on a late model, on a news event that fills the queue, or on a new way to hide. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with lists of words, and let one video break each design in turn.

1. Nothing trained: keyword lists, and a record of every decision.
2. Posts nobody looks at: draw a few of everything, and label them.
3. Too many for people: a small model for words and one for pictures.
4. Nine hundred frames: read fifteen, and keep the worst.
5. The same footage, two meanings: a large model reads both together, for the unsure few.
6. A score that runs high: map it to a real chance, using the draw.
7. Mistakes that cost differently: two lines for each policy, set by its owner.
8. A fixed team: rank by chance times reach, and let the review line move.
9. Sixty copies: recognise what was removed, and don't judge it again.
10. A match that can't read: an appeal fixes the post, the label and the bank's entry.
11. A new model: past draws, then scoring beside the old one, then a growing share.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Harm that is only in the pair {#harmful-pair}

Someone posts a photo of a neighbour's house, with the words "see you all there tonight". The photo is harmless, and so are the words. Together they call a crowd to somebody's door.

{{figure: pair}}

Each small model reads one half, and both stay under the bar. So the post is published, and the large model never sees it. The random draw does find such posts: it counts everything published that broke a policy. That tells us how large the gap is, before we pay to close it.

There are three fixes, easiest first. Lower the bar for posts that have both a picture and words. Add a third small model that reads the two together, roughly.

Or read out any words written inside a picture, and give them to the words model. The first is quick to do, but it passes more posts to the large model.

### A scene between two frames {#short-scene}

We read a frame every two seconds, so a one-second scene can fall in the gap. Somebody who learns this can hide one on purpose.

Videos usually jump when a new scene starts. While decoding, the service can compare each frame with the one before, and mark where the picture changes all at once. We read up to five more frames, just after those cuts. They add {{extra_frames_ms}}, which the slowest path can still hold.

An account with no history gets more frames than one with years of good posts. And in the random draw, a reviewer watches the whole video, so the draw counts what the few frames missed.

### When the large model is late or down {#late-model}

With the copy lookup added, a video that every model reads has {{full_headroom_ms}} to spare. At a busy moment, waiting for a free accelerator can use that up.

{{figure: late}}

When {{deadline_s}} have passed with no score, the post is held and the poster sees "in review". It's never published unread. The score arrives a moment later, and the post is decided as usual. We count posts held for time apart from posts held for doubt, and an alarm watches their share.

To make this rare, we run more accelerators than the peak needs. At {{accelerators_to_run}}, none is over seven tenths busy.

If the large model is down altogether, holding everything passed on would bury the reviewers. So the bank and the small models decide alone, with the keyword lists beside them.

Very high scores are blocked. The rest compete for the hour's places, and a post that wins none is published and read later. More mistakes get through, so this is for hours, not days.

### What it learns from, and what it's tested on {#train-and-test}

Train on what the model could see at that moment. The record keeps the frames, the scores and the facts about the account as they were. Look the account up a month later, and its count of blocked posts includes this one. The model would learn from the answer.

A drawn post is used twice, in order. For four weeks it only tests models and fits the maps. After that, it joins the training rows. If a map and a test share the same weeks, fit the map on three of them and judge on the fourth, in turn.

Copies leak too. If one copy of Dex's video is in training and another in the test, the model looks clever for remembering. So copies of footage in the training rows are left out of the test.

Two measures come out. **Precision** is, of the posts we blocked, the share that really broke the policy. **Recall** is, of all the posts that broke it, the share we caught. A drawn post counts for all the uploads it stands for.

When the policy itself changes, old labels answer the old question. Reviewers reread the ones the new wording touches, and those get new versions. Until enough are done, the owner widens the band between the lines.

### A surge in one policy {#one-surge}

A riot breaks out in one town, and violent footage pours in from everywhere. It has a high chance and a huge reach, so it takes every place. A bullied teenager's post, seen by thirty people, never reaches a person.

So each severe policy keeps a floor: some places in every hour that only its posts can use. Unused ones go back to the rest. Another part of the hour is kept in reserve, and a manager can move it to where the surge is.

The queue also groups the surge. A hundred posts of one clip are one decision, and the bank carries that to the rest. A post that gets no place is published with a warning over it, or held for a few hours, whichever its policy's owner chose beforehand.

### Counting harmful views {#counting-views}

One harmful post seen by nobody does no damage. One seen by 40,000 people does. So the main live measure counts views, not uploads.

{{figure: views}}

Each day we draw {{view_draws_per_day}} at random, wherever they landed, and a reviewer reads the post behind each one. The share that broke a policy is called **prevalence**. A post blocked before anyone saw it counts for nothing here, and that's the point.

What can such a sample show? If one view in five hundred is harmful, four weeks find {{bad_views_month}}. That pins the number down to about {{bad_views_moe}} either way.

So a month can show it fall by a third. It can't show it fall by a tenth, and saying so stops people from cheering at noise.

These draws come out of the spare reviews. They say how we're doing. The draw from uploads says which model to fix.

### Keeping the bank clean {#clean-bank}

One bad entry blocks thousands of posts with no person looking. So adding one takes more care than blocking one post.

Only a reviewer's verdict adds an entry, never a model's. An entry that blocks in every context needs two. Blank frames, plain text and common logos get no code, since they would match everything.

Each entry keeps the policy it broke and the verdict behind it. When two appeals against one entry are upheld, it stops blocking and waits for a second look. An entry that belongs to an old version of the policy is read again.

Some media is banned whatever the words say, such as the sexual abuse of children. Those codes come from lists that trusted bodies keep. A match is always blocked, and is reported as the law asks.

### What drifts first {#drift}

Labels arrive a day after a new trick does, and models learn it weeks later. But the trick changes what we can count at once.

When live posts move away from the ones the model learned from, that's **drift**. Watch three shares each hour, for each kind of media: uploads that match the bank, uploads the small models pass on, and posts between the lines. Compare each with the same hour in past weeks.

An ordinary hour passes on {{passed_per_hour}}. Chance alone moves a count that size by well under one in a hundred. So a real change of a few in a hundred stands out within the hour. A small trick in one group won't show in that total, so we also watch the parts: by language, by app version and by age of account.

Suppose matches fall while videos rise. Somebody has found a crop that beats the bank. The bank needs a sturdier code for it, and until then the models carry the load.

Suppose instead that scores fall for pictures with writing on them. People have started to put the words inside the picture.

An alarm says only that something moved. A person looks at a few of the posts, and names it.
