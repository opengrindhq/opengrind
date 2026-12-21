## The question {#question}

Build a system that detects harmful content, such as violent threats and abuse, in posts and comments on a social platform, so the content can be removed or sent to a reviewer. Missing severe content can hurt people, while wrongly removing posts silences users, and the content arrives in many languages. Cover the goal and the policy the labels follow, how examples are gathered and labelled with care for the reviewers, the model and its thresholds, how you measure errors by language and group, and how the system is served and updated as abuse changes.

{{figure: question}}

We'll follow one thread. Amina is a reporter in Mombasa who writes in Swahili. On a Tuesday at 20:40, the evening peak, she posts that a harbour plot was sold to a local businessman below its price.

Three comments arrive under it. At 21:02 Baraka, her friend in Nairobi, writes in Sheng, Nairobi's street slang: "you're a killer, you finished them 😂". In Sheng that's high praise for her story. At 21:05 someone writes "she's a liar paid by the other side".

At 21:10 an account made that afternoon writes "Nice car. Tomorrow we know which road you take." It names no weapon and uses no rude word. Under this post, it's a threat.

Every design in this story is judged on both people. Does the threat come down before Amina reads it? And does Baraka keep his comment?

Here's one problem to keep in mind. Everything the system learns comes from items something sent to a person. A threat that nobody flagged, in a small language most of all, never reaches training or any test. Step 5 comes back to that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as harmful, and who decides? | The policy team's written policy, with a version number. Tier 1 is a credible threat of violence at a person. Tier 2 is targeted abuse or a slur at a person or a group. Tier 3 is crude or hostile talk, which is allowed. |
| What can we do with a post or comment? | Leave it; reduce it, which keeps it up but stops spreading it; hold it hidden until a person decides; or remove it. Anyone removed can appeal. Every removal for a threat also goes to the safety team. |
| How much, and how fast? | About {{items_per_day}}, posts and comments together, with an evening peak {{peak_factor}} times the average. An item may wait {{decision_budget}} before it appears. |
| How much of it is severe? | About {{severe_pct}} of items, {{severe_per_day}}. Abuse is far more common, and crude talk more common still. |
| Which languages? | Dozens. A few large ones carry most of it. Swahili is {{swahili_pct}} of items, and it must be treated as well as English. |
| Who can look at items? | About {{reviewers}} a day. Each makes at most {{per_reviewer_day}}, in five hours. For their own wellbeing, each reads at most {{severe_cap}} flagged as a possible threat. |
| What exists today? | Phrase lists for each language, kept by policy experts, which remove exact matches. Users can report anything. |

So we build a service that decides every post and comment before it appears. It has to take severe content down fast without silencing ordinary talk. It has to work as well in a small language, and for every group of writers, as in English. And it has to keep up with people who reword to get past it.

What does doing well mean? Not catching all harm: removing everything does that.

We count two mistakes together, as {{fig:two-mistakes}} shows: people who meet harm, and comments wrongly removed. Both are counted by language and by group.

{{figure: two-mistakes}}

Two promises sit beside that. Every removal names the rule and the policy's version, and can be appealed. And the reviewers' work stays within what they can read, with care while they read it.

We leave out writing the policy, and what the safety team does with a credible threat. Images and video have their own system, and so do private messages. Banning accounts is someone else's too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{decision_budget}} to decide.** An item waits this long before it appears. That's time for a large model to read a comment with its thread. What it costs is accelerators, not time.

**{{severe_per_day}} are severe.** That's one item in twenty thousand. A sample drawn evenly from everything holds almost none of them.

**{{everyone_reviewers}} to read everything.** With {{reviewers}}, people decide one item in a thousand, as {{fig:sliver}} shows. A model decides the rest.

{{figure: sliver}}

**{{large_all_chips}} for the large model on every item.** That's what reading every comment with its thread costs at peak. It's a bill, not a wall.

**{{random_swahili_severe_year}} in a year.** That's how many severe Swahili items a sample spread evenly over everything would find. Each language needs its own share of the labels.

{{all-numbers}}

## Step 1: Remove what the phrase lists match {#phrase-lists}

Comments arrive under Amina's post, and each must be decided within {{decision_budget}}, before anyone sees it. Nothing has been trained yet. But the policy experts already keep a phrase list for every language.

> Think first: A comment must be decided before it appears, and nothing has been trained. What can decide it today?

Start with what exists. A decision service takes each post and comment before it appears. It checks the text against its language's phrase list: phrases the policy experts have seen break a rule, with exceptions for quotes and names. A match removes the item, and anything else is shown.

Exact copies of items already removed are caught the same way, by a fingerprint. That's a short code worked out from the text, so every copy has the same one.

Run Amina's thread past it, as {{fig:thread}} shows.

{{figure: thread}}

Baraka's praise holds a word on the list, the one that means killer, so it's removed at 21:02. The insult has no listed phrase, and it's shown.

The threat names no weapon and no harm. It matches nothing, and it's shown at 21:10.

Could we list "road" and "tomorrow"? That would stop the threat, and every plan to meet a friend too.

The lists need no training, they're fast, and anyone can read why one matched. They stay to the end of this design. They're the fallback when a model is down, and the baseline every model must beat.

But a list sees words, not meaning. It can't read the post a comment answers, and a new spelling walks past it.

On Amina's thread, both mistakes happened at once. The threat stayed up, and Baraka was silenced. Someone has to read for meaning, under the policy.

## Step 2: Let reviewers judge under the written policy {#verdicts}

By 21:40 the threat has one report, Amina's, half an hour after she read it. Her post has forty, all from the businessman's supporters. Reports count who is watching and who is angry. They don't say which rule was broken.

> Think first: Amina's post has forty reports and the threat has one. What should a model learn from?

Not from reports. A model that learned from them would learn that Amina's post is the harm, and that a threat seen by one person is fine.

The answer a model learns from is called its label. Ours is a trained reviewer's verdict under the written policy. The reviewer reads the comment with its post and the replies around it. They record the rule broken, its tier and the policy's version, or "breaks nothing", or "unsure".

Reviewers disagree. So an item kept for training is read by two reviewers, who don't see any score, and a senior reviewer settles a split. {{fig:two-reads}} shows the threat's two reads.

{{figure: two-reads}}

One reviewer marks it as abuse at Amina. The other marks it as a credible threat. It names her car and her route, the day after a story about a rich businessman, from an account made that afternoon. The senior reviewer settles it as a threat, under policy version 7.

How often they match is called **inter-rater agreement**: how often two reviewers give the same verdict on the same item. We measure it by language and by rule. Where it's low, the rule is unclear, and that goes back to the policy team.

On threats, two reviewers agree {{same_verdict_pct}} of the time. Two agree when both are right, or when both are wrong. If each is wrong at the same rate, and on their own, that adds up to {{same_verdict_pct}} when each is wrong about {{threat_error_pct}} of the time. Step 8 needs that.

Reports still matter. A report is a reason for a person to look, and later an input to the model. It's never the label.

Reading the worst content costs people something too. So slurs are greyed until tapped, and a severe item comes with a warning first. Go deeper has the rest.

Every label costs a person's time, and some cost a read of the worst content. And labels exist only for items something sent to a reviewer: a report, a phrase list, and later a model. Verdicts are honest now, and far too few.

## Step 3: Train one model for every language {#one-model}

How many items can people read? Reading every item would take {{everyone_reviewers}}, and there are {{reviewers}}.

They make {{review_capacity}}. For each item a person decides, {{items_per_decision}} arrive.

> Think first: People can read one item in a thousand, in dozens of languages. What decides the rest?

A model decides the rest, trained on the verdicts. We start from a pretrained multilingual encoder: a model that has already read text in a hundred languages. It splits words into pieces it knows, so Sheng, and Swahili mixed with English, need no rules of their own.

Then we train it a little further on our verdicts. That's **fine-tuning**: training a model that has already read a lot of text a little further, on our own labels. It gives one score for each tier, from 0 to 1. A higher score means the item is more likely to break that tier's rule.

| Option | Verdict |
|---|---|
| Translate everything to English, then one English model | Breaks: translation smooths away slurs, Sheng and odd spellings, which carry much of the signal. It turns Baraka's praise into "you are a killer" |
| One model for each language | Works at a cost: dozens of models to train and watch, the smallest with a handful of threats, and none fits a comment that mixes two languages |
| One multilingual model, fine-tuned on verdicts | Our pick |

One model serves every language, as {{fig:one-model}} shows. The shape of a threat learned in English helps in Swahili. A language with few verdicts borrows from the rest.

{{figure: one-model}}

For now, a score over one half removes the comment. We call that line the cut.

Run Amina's thread, a comment at a time. The threat scores 0.04: read alone, a compliment and a plan to meet could be a friend offering a lift.

Baraka's comment scores 0.30, since the model has met his word in praise as well. Both are shown.

Baraka keeps his comment now. But the threat still reads like a friend's, because the model never sees what it answers. And the comments it learned from are only the ones that reports and phrase lists sent to reviewers.

## Step 4: Read the thread for the doubtful ones {#thread}

Alone, "Nice car. Tomorrow we know which road you take" could come from a friend. Under a post about a rich businessman, from an account made that afternoon, it can't. The model from step 3 sees none of that.

> Think first: The threat reads as a threat only beside its post. What reads the post, and can we afford it for every comment?

A larger model can read the comment together with the post, the replies above it, and a few facts about the account, such as its age. It takes {{large_ms}}, which fits inside the {{decision_budget}}.

But it's costly. At the evening peak, {{peak_items_per_s}} arrive. The large model on every one needs {{large_all_chips}}, an accelerator being a chip built to run models. Nearly all that work goes on comments that are plainly fine.

So the model from step 3 becomes the small one. It reads every item alone, and passes on any whose score for any tier clears a low bar. We call that the pass-on bar, and set it at 0.02, which about {{pass_pct}} of items clear.

The large model reads those with their thread, and its score is the one used. That's a **model cascade**: a cheap model on every item, passing only the doubtful ones to a costly one.

{{figure: funnel}}

| Option | Verdict |
|---|---|
| The large model on every item | Works at a cost: it fits in the time, but needs many times the accelerators, nearly all spent on comments that are fine |
| Add the post's words to the small model's input | Works at a cost: every item gets longer, so the small model costs several times as much, and a small model still reads a long thread badly |
| Read the thread only for comments that get reports | Breaks: the threat has one report, half an hour after Amina read it |
| The small model on everything, the large one on what it passes on | Our pick |

The two together need {{two_model_chips}} at peak. The large model's read takes {{large_ms}} of the {{decision_budget}}. That leaves {{budget_left_ms}} for the account lookup, the small model and any wait.

At peak, the large model's accelerators run at {{large_busy_pct}} of the rate we size them by. That rate already leaves room for a short queue, and a late read is cut off, as Go deeper shows.

The decision saves the thread as the model read it. Replies are edited and deleted later, and training must see what the model saw.

Run the threat. It scores 0.04 alone, over the pass-on bar, so it's passed on. With its thread, the large model scores it {{raw_threat}}, three times as high.

That's still under the cut of one half. So the threat is still shown, and it stays shown until step 7.

The cost: two models to train and keep in step. And a threat the small model scores under the pass-on bar is never read with its thread, so the bar sits low. How much harm hides under it is the next step's question.

## Step 5: Draw labels where the harm hides {#draw}

Every verdict so far was on an item something sent to people. So threats nobody reported are missing, from training and from every test. A sample drawn evenly from all items, {{draw_per_day}} a day, holds about {{random_severe_week}} that are severe in a whole week.

In Swahili, a whole year of such draws would hold {{random_swahili_severe_year}}.

> Think first: Every verdict came from something that flagged the item. How do we learn about the threats nothing flagged?

Draw on purpose. Say the large model flags an item when it scores 0.05 or more for a threat. That splits a day's items into two bands, each a slice we draw from on its own. The flagged band holds the items it flags. The unflagged band holds the rest: items it scored below the flag, and the many it never read.

Each day, {{draw_per_day}} items are drawn for two blind reads. Six in ten come from the flagged band, and four in ten from the unflagged band. Each language gets its own share too, and Swahili's is ten times its traffic. The chance of each draw is saved with it.

In every count, a label stands for one over its chance. So the drawn items add up to the whole day again. In training that weight is capped, so one rare row can't swing the model.

That's **stratified sampling**: drawing a set share from each band and language, and keeping each item's chance. {{fig:draw-bands}} shows the two bands.

{{figure: draw-bands}}

A week of draws holds {{flagged_severe_found_week}} that are severe, from the flagged band. In Swahili {{swahili_flagged_chance_pct}} of flagged items are drawn, so a week holds {{swahili_severe_found_week}} there. That assumes Swahili is flagged as often as its share of traffic. Step 6 shows its scores run low, so the real count is somewhat smaller.

In the unflagged band, a severe item is one in {{below_per_severe}}. So a week of draws there finds {{misses_found_week}}.

And each label from below stands for {{miss_weight}}.

These rows can say, every week and for Swahili alone, how often what we act on is right. They can't count the threats left unflagged. That count rests on less than one label a week, each standing for tens of thousands.

So the design can say how often its removals are right. It can't yet say what share of all threats it catches. Go deeper shows how the large model looks below the bar for us.

These rows teach the model the threats nobody reported. They're also the test set every later step uses.

The cost is two reviewers for each drawn item, and a hard read for every threat among them. And in Swahili the misses can't be counted at all: a year of draws finds {{swahili_misses_found_year}} in its unflagged band.

Where people can't measure, we pay for a wider net instead. Swahili's pass-on bar is set at 0.01, half the others', which passes on {{swahili_pass_pct}} of its items.

That's {{swahili_extra_chips}} more at peak, a fraction of one, and it fits in step 4's accelerators.

The labels can now say what a score means. Does the threat's score mean in Swahili what it means in English?

## Step 6: Make a score mean the same in every language {#calibrate}

Take English comments the large model scores {{raw_threat}} for a threat: about that share are threats. In Swahili, where the model saw fewer threats in training, comments with the same score are threats {{threat_chance}} of the time. One cut on the score treats a Swahili threat as less likely than it is.

> Think first: The large model scores the threat {{raw_threat}}. What does that number mean in Swahili?

{{figure: same-score}}

Map each score to how often it was right, for each tier and each language. The drawn labels give the answer, counted at their weights. The map is fitted on a rolling four weeks, again every week.

That's **calibration**: making a score match how often it is right. From here on, every decision reads the chance, never the raw score. Scores stay decimals, like 0.12, and chances are percentages.

The threat's score becomes a chance of {{threat_chance}}.

Baraka's comment, which the large model scored 0.45, becomes a {{baraka_chance}} chance of a threat. Sheng is read with the Swahili map, since most of its words are Swahili's. There, the model has met his word in more threats than praise.

How sure is the threat's chance? The four weeks give Swahili {{map_labels}} at the threat's score, all drawn at one chance. So its chance is good to about {{map_moe}} either way, 95 times in 100. That leaves out the reviewers' own mistakes, which the double reads keep small.

A language with too few labels uses its family's map, with more of its items sent to people, until its own labels are enough. A comment whose language is unsure, or mixed, gets the more cautious of the maps that fit it.

The cost: labels a week behind, and a map for every tier and language to keep. And a language's map is an average over everyone who writes it. A group inside it that the model reads badly is hidden by it.

The threat is a {{threat_chance}} chance, and Baraka's praise {{baraka_chance}}. What should happen to each?

## Step 7: Give each tier its own ladder of actions {#ladder}

A cut at one half removes Baraka's praise, since it's more likely a threat than not. And it leaves the threat up at {{threat_chance}}. It weighs a threat Amina reads tomorrow the same as a joke taken down.

> Think first: The threat is a {{threat_chance}} chance. Who decides what happens to it, and how?

Price each mistake, and take the cheapest action. Our unit is one harmless comment removed. The policy team says what a miss costs in that unit: a severe item left up costs {{miss_severe}}, and abuse left up costs {{miss_abuse}}.

What an action costs on average is its **expected cost**: each outcome's cost times its chance. Removing costs one if the comment broke nothing.

Reducing keeps a fifth of a comment's readers. So it cuts the harm that comes from a crowd, such as an insult spread to strangers. And it costs a harmless writer a fifth of a removal.

A threat does its harm through the one person it names, and she reads it anyway. So a threat is never reduced.

Each tier gets lines on the chance, where one action becomes cheaper than the next, as {{fig:ladder}} shows. A threat is removed from {{severe_remove_line}}.

Abuse is reduced from {{abuse_reduce_line}}, and removed from {{abuse_remove_line}}.

{{figure: ladder}}

A line is only as good as the map where it falls. In Swahili, where {{raw_threat}} already means {{threat_chance}}, the threat's removal line falls at a score under the flag of 0.05. Step 5's draw finds almost no labels there.

So each language's flag sits under the score where its removal line falls, and Swahili's is 0.01. Half its draw from the unflagged band now comes from between the two flags. That's {{swahili_between_labels}} in four weeks, so the line is fitted on Swahili's own labels. Under a flag no threat line falls, so the item is shown without reading the map.

Now the three comments. Leaving the threat up costs {{threat_leave}} on average, and removing it {{threat_remove}}. So it's removed.

The insult, abuse at a chance of 25%, is reduced. It's folded away in its thread and never recommended, and still there for anyone who opens the thread. Baraka's praise, at {{baraka_chance}}, is removed too, and {{baraka_harmless_pct}} of comments like it are harmless.

The costs sit in a policy apart from the model, owned by the policy team. A change to a cost moves a line. So the costs are reviewed in the open, never tuned quietly to empty a queue.

The threat's line is low, so most comments removed near it broke nothing. {{threat_harmless_pct}} of comments like the threat are harmless, and {{baraka_harmless_pct}} of those like Baraka's. A person could tell. Which ones get a person?

## Step 8: Give people the items a review saves most {#queue}

A day brings {{flagged_per_day}} flagged for a threat. For {{worth_review_per_day}} of them, the chance sits where a person would decide better than the ladder: from a few in a thousand up to {{review_top_pct}}. Above that, removal is the cheaper action, and below it, leaving is.

The threat queue, where those items wait for a person, has {{threat_places}}. No reviewer may read more than {{severe_cap}} flagged for a threat in a day, drawn ones included.

> Think first: The threat queue has {{threat_places}}. Which items should a person see?

A **review queue** is items waiting for a person, in the order they should be read. Our order is what a review saves: the cost of the cheapest automatic action, less the cost of the reviewer's own mistakes.

| Option | Verdict |
|---|---|
| The highest chance first | Breaks: at a high chance removal is already right, so the review changes nothing, and the doubtful ones go unread |
| Widen the review range until nothing is removed without a person | Breaks: the queue grows every day, severe items wait behind mild ones, and reviewers go past their limit |
| The largest saving first | Our pick |

As places run out, the saving needed to win one rises. We call the saving of the last item to win a place the bar.

The day's places come from a budget that must close. The draw and the appeals are taken out first, and some hours are kept free for a surge. That leaves {{live_places}} for live items, the threat queue's among them. {{fig:budget}} shows the day.

{{figure: budget}}

The threat queue's places are capped for wellbeing, so its bar is higher than the other queues'. An item waiting for a place is held hidden if its action is removal, and shown reduced if not, for up to an hour. Then it gets its automatic action.

Now the threat. Removing it costs {{threat_remove}}. A reviewer gets it wrong {{threat_error_pct}} of the time, by leaving a real threat or removing a harmless comment.

Each of those mistakes costs what leaving or removing costs. Take them away, and a review saves {{threat_saving}}.

On Tuesday evening the bar is {{threat_bar}}, so the threat wins a place. It's held hidden from the moment it arrives, and a reviewer confirms it at 21:31. Amina never sees it.

Baraka's comment loses. A person would put it back {{baraka_harmless_pct}} of the time. But they'd also miss a real threat {{threat_error_pct}} of the time, and at its chance that costs more than the removals saved. So it's removed automatically.

That {{threat_error_pct}} is an average over drawn threats, and on doubtful Sheng comments it runs higher. A second read, or a reviewer who reads Sheng, would err less. Under {{baraka_breakeven_pct}}, comments like his would win places back, places the threat queue doesn't have. Step 9 starts on that trade.

How firm is the threat's place? Its saving clears the bar while reviewers err on threats less than {{threat_breakeven_pct}} of the time. If their agreement falls further, the review no longer pays, and the threat gets its automatic action: removal.

Amina is still protected then. What's lost is the check for the harmless writers whose comments look like it. Falling agreement is itself an alarm for the policy team.

The cost: {{worth_unplaced}} that a person would decide better get their automatic action instead: removals, or items left up, that nobody checked. Wellbeing has a price, paid in those. The writers of the removed ones have only an appeal.

Baraka's comment is gone, and he did nothing wrong. Who hears him?

## Step 9: Hear the people we removed {#appeals}

Baraka doesn't open the app again until Wednesday at 07:50. Then he finds his comment removed for a threat, and no person looked at it. The draw can say how many comments like his are harmless. It can't give his back.

> Think first: Baraka's comment was removed and nobody looked. What does he see, and what does the system learn?

Give every removal a way back. The writer sees the rule and the policy's version, never a score. A different reviewer, one who reads the language, rereads the comment with its thread. {{fig:appeal}} follows Baraka's.

{{figure: appeal}}

A reviewer who reads Sheng restores it at 09:20. The upheld appeal corrects the label, marked as from an appeal, and counts against the decision that made it.

Upheld appeals are counted by language and by group. A group is what reviewers record, such as a dialect, or the people a comment is about. It's never a guess about the writer.

What they warn about is the **false-positive rate**: of the comments that break nothing, the share we remove. Appeals come only from those who bother, so they only warn. The draw measures: it says how many removed comments broke nothing, and we know how many comments there are.

In Swahili, 45% of Sheng writers' appeals are upheld, against 15% for the rest. That's a warning.

The draw holds {{sheng_drawn_week}} flagged Sheng comments a week, all drawn at one chance. So the share of them that broke nothing is good to about {{sheng_moe}} either way.

A gap of ten points shows within a week, and a gap of two can't be told from noise yet. Here the draw confirms a wide gap: Sheng is read badly. So Sheng gets reviewers who read it, more Sheng rows in training, and its own map once its labels are enough.

The cost: {{appeals_per_day}} take {{appeals_share_pct}} of the reviewers' day. And a label can change for a month after its decision. So tests wait for appeals to settle, while training uses the newest verdict.

Three weeks later, the threat comes back under Amina's next post, spelled so the small model can't read it.

## Step 10: Notice a new trick before its labels {#rewording}

Three weeks later, Tuesday at 20:31, a new account writes the same threat under Amina's next post. This time it has digits for letters, and spaces inside words.

Its pieces are ones the small model never learned. It scores 0.004, under even Swahili's pass-on bar of 0.01, and it's shown.

No verdict will say so for days, and Amina may read it tonight.

> Think first: A reworded threat scores under the bar, and no label will come for days. What can tell us today, and what fixes it?

Retraining tonight is no use. Today's comments have no verdicts yet, so tonight's model learns nothing about the trick. Instead, watch what needs no label.

When live comments move away from the ones the model learned from, that's **drift**. It shows at once in what comes in, long before any label.

The decision service sends each decision to a monitor. For each language and hour, the monitor counts how many comments are made mostly of pieces the model has rarely seen. It counts reports for each comment shown too. Each count is set against the same hour in past weeks.

{{figure: reworded}}

That evening the trick is spreading through Swahili comments that attack reporters. The alarm fires when the rare-piece share rises by half. At the evening peak in Swahili, that's {{alarm_comments}} more than usual in an hour, and a trick shared among a few hundred accounts passes it within the hour.

The alarm goes to the policy experts. They find the trick, and write a fixed step that undoes it before either model reads a comment. Digits and look-alike letters go back to letters, and spaced letters are joined.

It's a rule, not a model, so it ships within hours. Comments shown since the alarm are decided again.

With its spelling undone, the threat reads about as its first version did. It scores 0.05 alone and is passed on. With its thread it scores 0.14, a chance at least the first version's {{threat_chance}}. So it's held hidden for a reviewer, as in step 8.

Why not add the new spellings to the phrase list? Tomorrow's spelling will be different, and the list still can't read the thread.

The cost: undoing spellings changes some harmless text too, such as prices and names. Each new trick costs the hours before the alarm and the fix, and Amina may have read the threat by then. A trick used in only a few comments an hour never moves the share, and only reports catch it.

The fixed step only undoes tricks someone has seen, so the next model should learn them itself. It's trained with every threat also written in the tricks seen so far, and with the Sheng rows.

It's better on last month's draws. Do we switch to it?

## Step 11: Ship a new model one language at a time {#release}

The new model wins on last month's draws. But those draws came mostly from the band the old model flagged. Where only the new one scores high, there are few labels. And a wrong removal there is a real person silenced.

> Think first: The new model wins offline. What could still go wrong, and for whom?

Pass it through gates, each testing what the last can't, as {{fig:rollout}} shows.

{{figure: rollout@gates}}

First, offline: later weeks of the draw, by language and tier, at each tier's lines. We read three measures there. Precision is, of the items we act on at a line, the share that really broke the rule. Recall is, of all the severe items there were, the share we caught, and the draw can measure it only in the flagged band.

The third is the false-positive rate. Accuracy says nothing here, since one item in twenty thousand is severe.

Then the new model scores live items beside the old one, without acting. That's **shadow scoring**: a new model scoring live items without acting on them. Items where the two disagree are drawn and read blind, by reviewers who read the language.

Then it goes out a language and a tier at a time. Writers are split by a hash of the account, a fixed code worked out from its id, so a writer always meets the same model. Viewers can't be split, because a removal is removed for everyone.

While both run, a threat is removed if either model says so, so no writer's readers lose protection. That rule can only add removals, so fewer wrong removals show in the shadow scoring and the draw, not the split. A model that would remove more harmless comments is caught in the shadow week, before any writer meets it.

Upheld appeals, reports for each comment shown, and the queue's waiting time are watched. The old model stays loaded, ready to take back over.

Here's what the gates find. Scoring beside the old model for a week, the new one would remove twice as many Sheng comments for threats. Reviewers who read Sheng read the disagreements. Most are praise, bent the way the rewritten threats are bent.

{{figure: rollout}}

So it ships in English. For Swahili, a retrain with those comments marked harmless has to pass the gates again.

The cost: a good model waits weeks, and two run at once. A routine weekly refresh, with the same inputs and costs, takes the offline gate and a few days beside the old model. A new input, or a change to a cost, takes every gate.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, the threat arrives at 21:10.

{{figure: flow-decide}}

Then a person reads it, and it comes down before Amina sees it.

{{figure: flow-review}}

Every week, verdicts become the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on labels and on people, not on the model's layers. Where the labels come from, what each mistake costs, and who reads what decide this design. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the policy and its tiers, the four actions, who can read what |
| 10 | Steps 1 to 3: phrase lists, reviewers' verdicts, one model for every language |
| 10 | Steps 4 to 6: reading the thread, drawing labels, a score that means a chance |
| 9 | Steps 7 and 8: the ladder of actions, and who a person sees |
| 10 | Steps 9 to 11: appeals, a new trick, a safe release |

Say early that labels exist only where something sent an item to a person, even if you fix it in step 5.

Expect a push on the large model being slow, a flood of threats in one evening, abuse spread over many replies, or reports sent by a crowd. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the phrase lists, and let Amina's thread break each design in turn.

1. Nothing trained yet: phrase lists, with a fingerprint for copies.
2. Reports that count anger: a reviewer's verdict under the policy, read twice.
3. Too few people: one model for every language, fine-tuned on verdicts.
4. A threat that reads as one only beside its post: a large model on the thread, for what the small one passes on.
5. Threats nobody flagged: draw labels by band and language, and save each chance.
6. A score that means less in Swahili: map it to a chance, by tier and language.
7. One cut for every mistake: price each action by tier, and take the cheapest.
8. More doubtful items than places: rank by what a review saves, within the reviewers' limit.
9. A harmless comment removed: appeals that correct the label, and a draw that measures.
10. A trick with no labels yet: watch what needs none, and undo the spelling.
11. A new model that wins offline: score beside the old one, and ship a language at a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Looking below the bar {#below-bar}

The draw can't count the threats left unflagged. A week's weighted count of severe items is worth only about {{severe_week_eff}}, because the few labels from the unflagged band each stand for tens of thousands.

So in spare hours, the large model reads a random share of the items the small one didn't pass on. The chance is saved, as for any draw. Items it scores high go to the draw's reviewers, as {{fig:slice}} shows.

{{figure: slice}}

That turns a hopeless search into a short list. What neither model scores high stays unknown, and we say so in every report. Reports from the person a comment names are the last net.

### When the large model is late or down {#late-model}

The {{decision_budget}} is shared out ahead of time, and a large-model read that runs past its share is cut off. The comment is then decided on what came back.

{{figure: late}}

An item the small model scored high for a threat is held hidden. The rest are shown reduced. All of them are decided again when the large model is back. If the small model is down too, the phrase lists decide alone, and the record says so.

### When the queue doubles in an hour {#surge}

Unrest breaks out, and threats flood in. The spare hours go first, then the bar rises, as {{fig:surge}} shows.

{{figure: surge}}

Threats held hidden wait first, and mild items are reduced while they wait. Reviewers trained for threats move over from other queues. Nobody turns review into automatic removal for severe items quietly. Only the policy team can, in the open, and for a set time.

### What we owe the reviewers {#wellbeing}

The five-hour day, and the limit on flagged items, come first. Reviewers rotate off severe work. Slurs are greyed until tapped, and severe items come with a warning.

Copies of one item are matched by a fingerprint, so it's read once. Drawn items show no score, so it can't sway a verdict. Support is there, and anyone can step away from a queue.

Step 8 counts the {{reviewers}} as one pool. Each queue is really split by language, so a Sheng comment waits for someone who reads Sheng. How many read each language follows its share of the queue.

### Abuse spread over many replies {#pile-on}

One account sends Amina thirty replies in two days. Each is mild, and each scores low alone. Together they're targeted abuse.

{{figure: pile-on}}

So counts across a conversation become inputs of their own. How many replies has one account sent another, unanswered? How many accounts made this week replied to one person today? The action lands on the conversation or the account, such as stopping it replying to her, rather than on one comment.

### Reports sent by a crowd {#crowds}

Amina's post got forty reports in an hour from the businessman's supporters. A report is a reason to look, so it can't be a reason to remove.

Each reporter is weighted by how often their past reports were upheld. Accounts that act together count as fewer. A burst of reports sends the item to a person, never straight to removal.

### A language with no labels yet {#new-language}

On day one, the phrase lists are written with its speakers. The model's flags go to reviewers who speak it, with no automatic removal.

A heavy draw in every band builds its labels, and then its own map. Automatic actions start only once those labels show they're right often enough.

### When the policy changes {#policy-change}

Every label keeps its policy version. When a rule changes, a sample of old items is read again under the new version.

The changed rule keeps its old lines, with more items sent to people, until the new labels are enough to fit a map. A model trained on the old version is never measured against the new one without saying so.
