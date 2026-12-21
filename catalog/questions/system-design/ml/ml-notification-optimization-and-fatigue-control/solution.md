## The question {#question}

Build a system that decides, for each person, whether to send a push notification, which one to send, and when. Candidates come from many teams as a steady stream. The goal is to bring people back when a push helps them, without wearing them down until they turn pushes off. Each person puts up with a different number.

{{figure: question}}

We'll follow one person. Ines has used a photo app for years, and opens it most evenings around nine. On a usual day, teams post about {{candidates_per_user}} for her. On a Tuesday we follow five of them:

- a digest of new posts at 07:05, from the growth team
- a memory from three years ago, at 07:40
- a seller's reply about a bike, at 12:30
- her running club's meetup at 07:00 tomorrow, posted at 17:45
- Kofi's comment on her photo, at 20:40

Beside her stands Theo. He gets about two candidates a day, and hasn't opened the app in nine days. At 20:40 that Tuesday, Ana comments on his photo.

Every design in this story decides Ines's Tuesday and Theo's evening. Keep one thing in mind from the start. We only see what happens after a push we sent. What a held push would have done stays unknown, unless we plan for it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Visits that a push brings about, while fewer people turn pushes off. Taps alone are not the goal. |
| How many people and candidates? | {{reachable_users}} have pushes on. Teams post about {{candidates_per_user}} for each person, as a steady stream. |
| What does a team send us, and what can a person turn off? | A candidate with a kind, the team, a priority and an expiry. People can turn pushes off for the app or for one kind, and that is final. Security alerts and receipts always go. |
| What happens today? | A fixed rule. A person gets at most {{sends_allowed_now}}, each sent when it arrives if its team's priority clears a line. Assume nothing better exists. |
| What do we see after a push? | A delivery receipt, a tap, the visits that follow, and whether pushes were turned off. Only for pushes that were sent and reached a phone. |
| How fast must we decide? | A friend's comment must be decided within seconds: pushed then, or not at all. Anything else may wait for a better hour, until it expires. |
| Can we experiment? | Yes, on a share of people and a small share of decisions, inside a limit someone owns. |

So we build a decision service. For each candidate it decides: send now, wait for a better hour, or drop.

It never passes a person's off switches or a daily ceiling, whatever a model says. It learns from what followed past decisions. And it weighs today's visits against people who turn pushes off and stay quiet for months.

What does doing well mean? Taps don't count, and neither does a single day. {{fig:goal}} starts from the aim: more visits that pushes bring, over months. A live test counts two things together, visits per person and the push-offs they cost.

{{figure: goal@live}}

Two promises sit beside that. A friend's comment is decided within seconds, at a peak of {{peak_candidates_s}}. And each person's tolerance is their own, so one limit for everyone is wrong for nearly everyone.

We leave out writing the pushes, and each team's own choice of candidates. The delivery provider and the consent screens belong to others: we call them, and log what they return. Email and in-app messages are out too.

## The numbers that matter {#numbers}

Three numbers shape this design.

**{{send_share}} of candidates can go.** Teams post far more than anyone wants to read. So most of the work is choosing what to hold, as {{fig:scale}} shows.

{{figure: scale}}

**{{sends_allowed_now}} under today's rule.** That's the bar every model must beat, and the fallback when one is down.

**{{pushoff_week_pct}} turn pushes off in a week.** It sounds small. But a person who turns pushes off stays quiet for months, so this number sets what a push really costs.

{{all-numbers}}

## Step 1: Send the first few that arrive {#first-come}

Teams post about {{candidates_per_user}} for each person. No past push was ever joined to what the person did next, so there's nothing to learn from yet.

> Think first: Every person gets far more candidates than they want, and there's nothing to learn from. What decides today?

Start with today's rule. A decision service takes each candidate as it arrives. It keeps a count for each person and day, in a small, fast store keyed by the person's id.

A candidate goes at once if three things hold. Its team's priority clears a line, its kind isn't switched off, and the person is under today's limit of {{sends_allowed_now}}. Everything else is dropped.

A count for each person with a limit is a **frequency cap**: a limit on how many pushes one person gets in a day. It needs no training, and anyone can read it. It stays to the end of this design, as the fallback when a model is down.

Run Ines's Tuesday through it, as {{fig:tuesday}} shows. The digest at 07:05 goes, the memory at 07:40 goes, and the seller's reply at 12:30 goes. The limit is reached.

{{figure: tuesday}}

The meetup at 17:45 and Kofi's comment at 20:40 are dropped. They're the two she would most want. The team that posts earliest wins.

So arrival order decides, not what a push is worth. And Ines and Theo get the same limit, though one opens the app daily and the other has stayed away for days.

Which of Ines's three pushes did any good? Nothing in this design records what each one led to.

## Step 2: Decide what a good push is {#good-send}

The 07:05 digest went to Ines and three others. It gets more taps than any other kind. Of the four, two tapped, and one of those left in three seconds and turned digest pushes off.

> Think first: The digest gets the most taps of any kind. Is it our best push?

Not by that count. {{fig:four-pushes}} shows the four.

{{figure: four-pushes@taps}}

Ines tapped at 07:06 and stayed six minutes. The second person tapped, left, and turned digests off at 07:07.

The third never tapped, but opened the app herself at 07:30. The fourth did nothing. Taps call the first two wins and the third a miss.

So first, keep every decision. Each push joins, by its id, to the delivery receipt and to what the person did next in the app's logs. Then a push gets a **label**: the outcome we give a past push, for a model to learn from. Which outcome?

| Option | Verdict |
|---|---|
| A tap means it worked | Breaks: the person who turned digests off tapped first, so the worst push of the four counts as a success |
| A visit within the hour | Works at a cost: closer to the goal, but blind to the push-off two minutes later |
| A visit within the hour, and a push-off within a day as harm | Our pick |
| Visits over the next month | Works at a cost: nearer what we want, but a month holds dozens of pushes and other reasons to come back, so no single push gets the credit |

So each push gets two labels. It's good if a visit starts within {{visit_window_min}} of it: a session of more than a few seconds, begun from the push or from the app's icon. Counting only visits from a tapped push would lose people who read the lock screen and open the app themselves.

It does harm if the person turns pushes off, for the app or for that kind, within {{harm_window_hours}}. A whole day of pushes may come before one push-off, so we charge it once, to the last push before it. Both labels are known within a day.

{{figure: four-pushes}}

A push with no delivery receipt never reached a phone. It gets no label, and its row is kept apart, never counted as a push with no visit.

The labels have a cost. A visit within the hour isn't proof that the push caused it: the third person opens the app around 07:30 most days. And a day only catches quick push-offs, not slow wear over weeks.

The harm label also misses people who silence the app in the phone's settings, or delete it. A deleted app shows only as pushes that never arrive (Go deeper). {{fig:goal}} now shows where the labels sit under the aim.

{{figure: goal@push}}

We know what a good push looks like. To predict one, we need rows of what was known when each push was decided.

## Step 3: Keep what was known at the decision {#as-decided}

A first model is trained on past pushes, with each person's counts looked up once the labels are in. On those rows, "visits today" predicts a visit almost perfectly. At 07:05, though, it's zero for nearly everyone.

> Think first: The labels for Tuesday's pushes are in. Where do the values we train on come from?

Look at the digest's row for Ines, in {{fig:digest-row}}. Looked up after the day, it says two visits today, at 07:06 and 21:05, and three pushes. The 07:06 visit is the very outcome we're trying to predict.

{{figure: digest-row@looked-up}}

At 07:05 the row said something else: last visit ten hours ago, no visits and no pushes today. A model trained on looked-up rows learns from the answer itself. Live, it never sees the answer, so it does worse than its tests say.

That gap is **training-serving skew**: training on values that differ from what the live decision saw. It's easy to miss, because nothing fails.

{{figure: digest-row}}

The fix is to save the values the decision used, with the decision, and train on those. The decision service reads them from a store of recent activity, a fast store keyed by person that holds counts up to now:

- hours since the last visit
- visits and pushes today and this week
- the kind, the team and the local hour
- the person's taps on each kind over the last month

It writes them into the decision's record, for pushes held as well as sent. Saving only the score would not do: the next model needs the values behind it. When the labels arrive, they join the record by push id.

The way a value is counted can change too. So each day we take a sample of decisions, work their values out again as of their decision time, and compare.

On these rows we train a first model: boosted trees, many small decision trees whose answers add up. Its score is the chance of a visit within the hour, so higher means likelier. Trees take mixed values, counts and kinds alike, and score a candidate in about a millisecond.

The cost is a record for every decision, held ones included. And a new value can't be learned from until it has been saved for a while.

Now the policy sends the candidates with the highest chance, up to the limit. It gives Ines's evening pushes a high chance and Theo's a low one. So she gets hers, and he doesn't get his.

## Step 4: Count only the visits a push causes {#would-anyway}

At 20:40 Kofi comments on Ines's photo, and Ana comments on Theo's. The model gives Ines's push a far higher chance of a visit than Theo's, so Ines gets the push. But Ines opens the app around 21:00 most evenings, push or no push.

> Think first: Ines and Theo each get a comment at 20:40. Which of them should get a push?

A push is worth what it changes. Picture two worlds: one where we send it, and one where we hold it. For now, take the true chances as known; step 6 shows how we measure them. {{fig:two-people}} puts them side by side.

{{figure: two-people@sent}}

Sent, Ines visits within the hour {{ines_sent}} of the time. Held, she still visits {{ines_held}} of the time, because nine is her hour anyway.

So the push adds {{ines_gain}}. A point is one visit per 100 pushes, and every gain and cost from here on is counted in points.

{{figure: two-people}}

Theo, pushed, visits {{theo_sent}} of the time, and held, only {{theo_held}}.

So his push adds {{theo_gain}}, and it's worth {{gain_ratio}} Ines's.

That difference is the **uplift**: what a push changes, the chance of a visit if sent less the chance if held. Ines's is small, however likely her visit.

| Option | Verdict |
|---|---|
| Send when the chance of a visit is high | Breaks: it pushes the people who were coming anyway, and skips the ones a push would bring back |
| Send only to people away for a week | Breaks: a rule on one sign, so it never sends Ines the meetup, which she would miss |
| Send when the gain, sent less held, is high | Our pick |

So the model gets two heads, one for each action. A head is one output of the model, with its own training rows. The send head learns from pushes we sent. The held head learns from candidates we held, where the label is a visit with no push.

A policy reads the two and sends where the gain is high. A third head learns the chance of a push-off, from the harm label. Step 7 puts it to use.

The cost is in the held head. It needs rows where a push like Theo's was held, and a sent push can't say what silence would have done. Where do such rows come from?

## Step 5: Hold or send a few at random {#coin-flip}

The held head has no rows like Theo's. The old rule held a push when a person hit the limit of {{sends_allowed_now}}, or when its team's priority fell short. So its held rows are people who reached the limit, late in the day, and low-priority kinds. Theo gets about two candidates a day, from teams whose priority clears the line, and every one was sent.

> Think first: What would Theo have done if Ana's comment had not been pushed? Which rows can say?

{{fig:draws}} shows the held rows the old rule left us.

{{figure: draws@old}}

Learning the held chance from them fails. They're people who reached the limit after a full day of pushes, or kinds that rarely matter, and Theo's comment is neither. Counting every unsent candidate as a failure is worse. It never had a chance to work, so the model learns that whatever the old rule held was worthless.

So let chance decide a few. For {{random_pct}} of decisions, a random draw picks send or hold, at {{draw_chance_pct}} each. The chance is saved with the decision.

{{figure: draws}}

Those rows look like any other decision, in people and in hours, so the held head learns from them. Every later check can count such a row at one over its chance, so at a half, one row stands for two. The send head still learns from every push, with each row's chance saved beside it.

This is a **contextual bandit**: a policy that picks an action for each person and moment, tries another by a saved chance, and learns from what follows. The draw never passes an off switch or the ceiling, and alerts never enter it.

Is it enough? The draw makes {{random_rows_day}}. A kind that makes up {{kind_pct}} of decisions still gets {{kind_rows_day}}, half of them held.

That's enough to learn a kind's held chance within days. A rare kind for a rare group of people is thinner, and step 9 counts it.

The price is some people get a push the model would have held, and some miss one it would have sent. The share keeps that small, and Go deeper has the sum.

Both chances now have rows. But each head was trained on different rows, and the gain is a small difference between them.

## Step 6: Check both chances on the random rows {#true-gain}

Trained mostly on the old rule's pushes, the send head says {{ines_sent_raw}} for Ines's comment. On random rows like hers, only {{ines_sent}} led to a visit.

So her gain reads {{raw_gain}}, which is {{gain_overstated}} the real one.

> Think first: The send head ranks pushes well. Can we trust {{ines_sent_raw}}?

The gain is a small difference between two large chances. So each must be right to within a point or so. A head can put every push in the right order and still be off by that much.

Why is this one off? Under the old rule, evening pushes to people like Ines were rarely sent: her limit was used by then. The evening pushes the head did see went to people who still had room under the limit. They differ from Ines, so its guess for her is off, here too high.

What we need is **calibration**: making a score match how often the thing really happens. Of the pushes a head gives six in ten, about six in ten should lead to a visit. We check it by bucket, a band of similar scores, such as all the pushes scored near six in ten.

Each week we fit a correction for each head, bucket by bucket, on recent random rows. Only there are both actions judged on the same kind of decision. Then we check the correction on the next week's random rows. {{fig:buckets}} compares what the send head says with what random rows show.

{{figure: buckets@said}}

Take the random rows the send head scores near {{ines_sent_raw}}, Ines's bucket. Of those sent, {{ines_sent}} led to a visit. The correction maps one to the other, and her gain falls back to {{ines_gain}}.

{{figure: buckets}}

Correcting on all past pushes instead would fail. Those are mostly the old rule's choices, and that's where the error comes from.

The push-off head gets the same correction. The order of candidates barely moves. What moves is which side of zero a gain falls, and that decides whether a push goes.

It costs fresh random rows every week, and a wider correction for thin buckets.

With honest gains, every push above zero now goes. That includes Ines's 07:05 digest, which gains {{digest_gain}}.

## Step 7: Charge each push for wearing people down {#wear}

Every push with a gain above zero goes, so Ines gets the digest and every other candidate with any gain. Each looks harmless alone. Over the weeks her taps fall, and one Friday she turns pushes off.

> Think first: Every push Ines got had a gain above zero. Why did she end up turning pushes off?

A gain counts only the good a push does. So give every push a cost too, in the same points, in two parts. The policy takes candidates best first, and sends while the gain beats the cost.

The first part is harm. People with pushes off visit {{pushoff_drop_pct}} less. For a usual person, priced over {{horizon_weeks}}, a year, one push-off costs about {{pushoff_cost}}. A visit counts the same in a gain and in a cost.

Harm follows step 4's rule: the push-off chance a push adds, sent less held. Each push-off is charged to the last push before it, so a held candidate carries none. A push's harm is then the third head's chance, times that price.

A usual push's chance is the week's push-offs spread over the week's pushes: {{avg_pushoff_pct}}. Times the price, per 100 pushes, that's {{avg_push_harm}}. Most of Ines's pushes are near it.

The digest's push-off chance is higher, {{digest_harm_pct}}, so its harm is {{digest_harm}}. That's more than it gains, by {{digest_loss}}, so the digest is held.

The second part is **fatigue**: the wear that many pushes cause, which no single push's outcome shows. We charge it as a wear price that grows with each push a person got today and this week. It's scaled by their tolerance: how fast their taps fell after busy weeks before. The trainer learns each person's tolerance from their own history.

{{fig:ines-day}} weighs Ines's Tuesday.

{{figure: ines-day@gains}}

The seller's reply gains 5, against harm of {{avg_push_harm}} and a first push's wear of 1.2. It goes. The memory gains 1, less than its harm alone, so it's held.

{{figure: ines-day@cost}}

The meetup, decided at 17:45, gains 4. Its harm and a second push's wear of 1.5 come to less, so it goes, though not by much.

Kofi's comment gains 3. As a third push its wear is 3.5, so harm and wear cost more, and it isn't pushed. She sees it when she opens the app around 21:00.

{{figure: ines-day}}

Theo's comment gains {{theo_gain}}, far above a first push's cost, so it goes.

Letting the model learn how many is too many, with no limit, fails: a gain gone wrong would flood the people it likes most. One limit for everyone fails the other way: Ines and Theo put up with different numbers.

The wear price has to be measured over weeks, on people, as step 10 shows. Until then it may be wrong either way, so a ceiling of {{ceiling_per_day}} holds whatever it says. It's checked and counted in one step, so a wrong price can't flood anyone.

One case is still wrong. The meetup arrives at 17:45, when Ines is at work and rarely looks, so its gain is small. By 07:00 tomorrow the event has begun.

## Step 8: Wait for the hour a push helps most {#best-hour}

The running club posts the meetup at 17:45, for 07:00 tomorrow. Sent now, its gain is small, because Ines is at work. At 21:00 it's smaller still, since she opens the app then anyway.

> Think first: The meetup arrives at 17:45 and expires at 07:00. When should it go?

Make "when" part of the action. On arrival, the policy scores sending now, and at each of the next few slots before the expiry. If a later slot is clearly worth more, the candidate waits in the person's queue.

At that slot it's scored again with fresh values. It goes if it's still best and the day's ceiling allows.

{{figure: meetup-hours@hours}}

The meetup gains 4 at 17:45, 7 at 19:00, 2 at 21:00 and 5 at 06:30. So it waits.

At 19:00 it's scored again, still 7, and goes as her second push. She taps a few minutes later.

{{figure: meetup-hours}}

Why isn't 21:00 best? It's when she's most likely to open the app, push or no push. The best hour is the one the push changes most.

A gain within the hour can also count a visit the push only moved earlier, say from 21:00 to 19:04, which adds none that day. Step 10's visits per person over weeks catch that.

A friend's comment is the urgent kind. It's scored for now only, within seconds of arriving, even at the peak. So it's pushed then, or not at all, like Kofi's: a third push, minutes before her usual visit.

A candidate in the random draw gets a draw at each slot: send then, or hold until the next. So every hour has sent and held rows.

The cost is scoring. Each candidate the rules pass is scored at {{rescore_slots}}, and one millisecond covers all three heads. That keeps about {{rescore_cores}} busy on average, a core being one of a machine's processors. It's a price, a few machines, with room for the peak in Go deeper.

And a waiting push can be overtaken. If Ines opens the app at 18:30 and sees the meetup there, its 19:00 gain falls, and it's dropped.

The design now decides whether, which and when. A team proposes a lower wear price, which would send more. How do we know it's better before people get it?

## Step 9: Judge a new version on past draws {#old-draws}

A new version halves the wear price, so it sends more. On last week's pushes it wins easily. But the live policy chose those pushes, so whatever the new one would send that the live one held has no outcome.

> Think first: The new version beats the live one on last week's pushes. What did that test measure?

Only the overlap. So judge it on the random rows alone. For each one, ask what the new version would have done. Where that matches the draw, count the outcome at one over its chance, and where it doesn't, skip the row.

{{fig:matching-rows}} shows six.

{{figure: matching-rows@rows}}

The draw sent or held each at a half, so a matching row counts twice. The average is what the version would have earned on those decisions: visits within the hour, less priced push-offs.

This is **off-policy evaluation**: judging a new policy on decisions an older one made, by counting only the rows where they agree.

{{figure: matching-rows}}

Comparing taps instead fails twice. Step 2 already set taps aside, and the version that sends more always gets more of them.

Is it enough? A week holds {{random_rows_week}}, so the overall answer is sharp. Slices are thinner. Take a kind that makes up {{kind_pct}} of decisions, for the {{new_user_pct}} of people who are new.

That slice has {{cell_rows}} a week, and about {{cell_matched}} match the version. A visit rate on that many is good to about {{cell_margin}} either way. That's too loose to see a gain of one visit in a hundred, so the gate marks such slices undecided, never passed.

A routine retrain must match the live model here, overall and in each main slice. It must also pass the chance check on the newest random rows. Then it scores beside the live model for a day, without acting, and takes over. {{fig:goal}} is now whole.

{{figure: goal}}

A change to the policy itself, like this one, needs more. The replay sees one decision and its day. It can't follow what more pushes do to a person over weeks, which is the whole of this version's change.

Nor can it rebuild a person's wear. The new version would have sent more earlier that day, so its counts differ from those saved with each row.

The new version passes the replay, but the replay can't settle this change. Its change is more pushes per person, and only weeks of real people can show what that does.

## Step 10: Test on people for weeks, and keep some back {#slow-test}

Two weeks in, people on the new version visit {{week2_seen_pct}} more. But {{extra_pushoff_pct}} more of them turn pushes off each week, and they stay quieter for months. The test hasn't seen those months yet.

> Think first: Two weeks in, visits are up {{week2_seen_pct}}. Ship it?

First, split by person. A stable hash of the person's id picks their version, so each person meets one version for the whole test. Give each push a random version instead, and one person meets both, so their wear can't be pinned on either.

Then count visits per person, and price each push-off as it happens, at step 7's price. {{fig:weeks}} shows one person's week.

{{figure: weeks@seen}}

The new version gains {{weekly_gain}} each week. Its extra push-offs, priced, cost {{weekly_harm}}. So it loses.

{{figure: weeks}}

Running the test for a year and counting every visit would also find this, a year late. Pricing push-offs as they happen gets the answer in weeks.

The push-off rate is a guardrail: a measure the test must not hurt. It must catch a rise of {{guard_pp}} a week, half the rise that would cancel the gain.

Seeing that rise takes about {{needed_per_arm}} in each arm, the group of people on one version. Overall that's easy. New people are a slice of {{new_per_arm}} per arm, too few in one week. So the test runs {{slice_weeks}} before it can speak for them.

The price of a push-off is itself an estimate. People losing interest turn pushes off more, and would visit less anyway, so part of the drop is who they are.

A **holdout** checks the price: a small share of people kept on the current version for a long time, to measure slow effects. Ours runs a quarter, and the rest of the year is extended from it. A few more get no optional pushes at all, to show what pushes add.

It costs weeks for each change, and a holdout that misses every improvement for a quarter. But a wrong price would steer every decision the policy makes.

The tests take weeks. A launch can do harm within the hour.

## Step 11: Catch a bad new kind within the hour {#new-kind}

Thursday at 18:00 the groups team launches a new kind: a live video started in your group. Like every new kind, it starts on a small trial share of people, and that share gets {{new_kind_sends_hour}} in the first hour. The model has never seen the kind, so its gains are guesses. Its own random rows take days, and a test takes weeks.

> Think first: A new kind went out an hour ago. What can tell us today that it's doing harm?

The weekly push-off report is too slow. A week of a bad kind is millions of interruptions, and the push-offs it causes last for months. Retraining tonight doesn't help either: one evening's rows, all from the model's own guesses, teach it little.

Watch what settles fast. A monitor takes each decision as it's made, and what phones report. By kind, team and country, it counts pushes sent, push-offs within the hour of a push, visits against what the heads predicted, and delivery receipts.

When live inputs and outcomes move away from what the model learned from, that's **drift**. It shows here first.

Each count is set against pushes at the same hour in past weeks, counted the same way. A new kind has no past weeks, so it's set against all kinds at that hour. {{fig:launch-hour}} shows the launch.

{{figure: launch-hour@usual}}

From {{new_kind_sends_hour}}, an ordinary hour brings about {{usual_pushoffs_hour}}. Most push-offs come minutes after a push, as the 07:07 one did, so a usual push's chance is counted within the hour. The alarm sits at {{alarm_line}}, far past what chance alone moves that count.

The monitor's owner sets each line from how much that count moved in past weeks, never below chance alone. Many counts are checked each hour, so a lower line would ring by chance most days.

At 18:00 the kind launches. By 19:00 its push-offs are {{launch_factor}} the usual, past the line. The alarm fires, the kind is paused, and a person on the groups team looks.

{{figure: launch-hour}}

The trial share bounds how many people a bad kind reaches, and the alarm is the second line. Once fixed, the kind starts again on its trial share. Its own random rows give it real gains within days.

An alarm says that something changed, not why. A big news night looks much the same, so a person decides.

The design is whole.

## The final design {#final}

Here's the whole system. Teams post candidates to the decision service. Its serving path checks counts and switches, reads saved values, gets corrected chances from the model, and lets the policy weigh gain against cost. Its learning path joins each decision to what the phone reported, and trains the next model.

{{figure: map}}

Two flows run through it. First, the seller's reply, from 12:30 to 12:34.

{{figure: flow-reply}}

Then the reply helps to teach the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this question hard: what a push causes, the rows that can say, and harm that shows up weeks later. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what should go up, what we see after a push, today's rule |
| 10 | Steps 1 to 3: today's rule, the labels, values saved at the decision |
| 10 | Steps 4 to 6: the gain, random draws, chances you can trust |
| 8 | Steps 7 and 8: what a push costs, and the best hour |
| 12 | Steps 9 to 11: judging a new version, the live test, a launch's first hour |

Say early that a visit after a push proves little, even if you only fix it in step 4.

Expect a push on two candidates racing for the last place, on alerts that must go, on a person with no history, or on many teams sharing one lock screen. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with today's rule, and let Ines's Tuesday break each design in turn.

1. Nothing to learn from: a limit per person, first come, first sent.
2. Taps that praise the worst push: a visit within the hour is good, a push-off within a day is harm.
3. Rows that hold the answer: save what the decision knew, and train on that.
4. Ines, who comes anyway: value a push by its chance sent less its chance held.
5. No held rows like Theo's: send or hold a few at random, and save the chance.
6. A gain {{gain_overstated}} too big: correct each head on random rows.
7. Every gain above zero goes: charge harm and wear, under a ceiling.
8. A meetup at the wrong hour: score each slot, and wait for the best.
9. A new version judged on its own pushes: replay it on random rows.
10. A win at two weeks: split by person, price push-offs as they happen, keep a holdout.
11. A bad launch: watch push-offs within the hour, against past weeks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Two pushes for the last place {#last-place}

Ines has had five pushes today, and the ceiling is {{ceiling_per_day}}. In the same second, two candidates for her reach two servers. Both read her count, both see five, and both send. She gets one too many.

{{figure: last-place@race}}

Reading the count, then writing it, is the fault. So the check and the count are one atomic step on the person counts store, keyed by person: "add one if under the ceiling", which answers yes or no. The first candidate gets yes. The second gets no, and waits or drops.

{{figure: last-place}}

A team may send the same candidate twice, after a timeout. Each candidate carries the team's own id, and the decision is saved under it. A second copy gets the saved decision, not a second push.

What survives a restart? The counts and the waiting pushes live in a replicated store, kept on more than one machine, so a lost server loses nothing. If the store itself is down, optional pushes wait until it's back. Alerts still go.

### Alerts that must go {#alerts}

Security alerts and receipts skip the model, and are never held. They still count toward the ceiling of {{ceiling_per_day}}.

So after a burst of alerts, a friend's comment may find no room left. Whether alerts should count is a product choice, not a model's. We count them, because to the person a push is a push.

### Pushes that never arrive {#no-receipt}

A push with no delivery receipt never reached a phone. If its row counted as "sent, no visit", the send head would learn that pushes to some phones are useless, when nobody saw them. So the row is kept apart, and left out of every head.

Delivery failures are watched like any kind: by device, app version and country. A jump in pushes with no receipt points to a broken provider or an old app version, not to people losing interest. One phone whose pushes stop arriving for good is usually a deleted app. It's counted apart from push-offs, not as harm.

### A person with no history {#new-person}

A person who joined yesterday has no taps, no visits and no tolerance of their own. Today's rule serves them, with a tolerance borrowed from similar people, such as those who joined the same way.

Empty values are marked as empty, never filled with zeros, since zero visits means something else. The random draw gives new people their own rows, so the heads learn about them too.

### Scoring a day of candidates {#day-of-candidates}

The rules come first. Switches, expiry and the ceiling leave {{eligible_pct}} of candidates, and only those are scored.

{{figure: funnel}}

Scoring every candidate at every slot would take {{all_cores}}, against {{rescore_cores}}. At the busiest hour the second becomes {{peak_cores}}.

We run at half load, keeping a spare half for a bad day, so we keep twice the peak. That's a price, a few dozen machines, not a wall. A team that floods us with candidates costs scoring, not pushes: the ceiling holds whatever arrives.

Scoring isn't the largest cost. Each scoring reads saved values, {{peak_reads_s}} at the busiest hour, and writes a record, {{records_per_day}}. Records are kept in full for a few weeks, then only random rows and pushes sent.

### What the random draw costs {#random-price}

The draw sends half its picks, and the policy would have held some of them. That adds about {{random_extra_share}} to the pushes sent, and holds back a few the policy would have sent.

Why half and half? A row's weight is one over its chance, so an even split gives every row the same small weight. A lopsided chance, such as one send in ten, makes each rare row count ten times, and a few odd rows can swing every check.

The draw never passes an off switch or the ceiling. A limit on the visits it may give up, owned by one person, stops it for the day once reached. After that it saves a chance of zero, so nobody counts those hours as drawn.

### Two heads or one model {#one-model}

We could train one model with the action as an input, and ask it twice, sent and held. It shares what it learns across both, which helps thin slices. But most rows were sent, so it may learn to ignore the action, and then every gain reads near zero. Two heads keep the held rows from being drowned.

Boosted trees come first: they take mixed values, train fast and score in a millisecond. A network over a person's whole history might find more, if it beats the trees on the random-row replay, in the time a decision has.

### Many teams, one lock screen {#many-teams}

Three friends comment on one photo within ten minutes. Three pushes would mean three times the wear. So waiting candidates of one kind, for one person, merge into one push: "three friends commented".

Each team sees its share of pushes, and its share of push-offs, on a dashboard. A team whose kind brings push-offs sees it there first. A team's priority is one input to the model, never the order.
