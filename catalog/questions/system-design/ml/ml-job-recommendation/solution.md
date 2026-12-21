## The question {#question}

Design the list of job postings a candidate sees when they open a job board's app. It should lead to matches that work for both sides. It must never steer people by age or gender, and it should give every employer a fair look. And it has to keep up with postings that fill and close within days.

{{figure: question}}

We'll follow two people. Ruth is 52, and has worked in warehouses for 26 years, the last 9 as a shift manager. Her parcel depot is closing.

Owen is 29, with 6 years in warehouses and 3 as a shift manager. He lists the same skills, and both live in Kelbridge.

On Monday at 08:10, Ruth opens the app. Two postings matter this morning. Brightway Logistics, a national firm, posted an Operations Manager job on Friday. It has one opening and 380 applications already, and it closes at its 400th.

Fernlea Foods, a family food distributor with 60 staff, posted a Warehouse Operations Lead job at 07:30. It has one opening, and nobody has applied yet. It suits Ruth better than Brightway's job does.

By the end of the story, Ruth applies to Fernlea at 08:20, and on Thursday Fernlea invites her to talk. Each step asks what it takes to get her there.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who sees the list, and where? | Candidates, on the app's home screen: {{shown_per_list}}, all open and within their commuting area, built within {{list_ms}}. The jobs are on site. |
| How big is the board? | About {{candidates_day}} open the app on a usual day, and each gets about {{lists_per_candidate}}. {{new_postings_day}} go up, and each stays open about {{open_days}}. |
| What should go up if this works? | Matches that work for both sides: a candidate applies, and the employer wants to talk. Clicks alone are not success. |
| What do we see after someone applies? | Employers who use the board's tools mark each application invited or turned down, most within {{reply_wait_days}}. {{replying_pct}} of applications go to them. The rest never tell us. |
| When does a posting close? | When the employer closes it: on a hire, or at a cap of applications they set. Most close within days. |
| Do we know a candidate's age or gender? | Only if they chose to share it, and {{shared_traits_pct}} did. It sits in a separate table for checking fairness, and is never an input. |
| What runs today? | The postings most applied to this week, in the candidate's area and field. |
| Can we test on real candidates? | Yes, split by candidate, for as long as you need. |

So we build two things. One answers the home screen in time. The other learns from what happened to past lists, and proves a new version better before everyone gets it.

The list must:

- show each candidate open postings they would apply to, from employers who would want to talk to them;
- never steer a candidate by age or gender;
- give every posting, a small employer's too, a fair first look;
- drop a closed posting from every list within seconds.

What does doing well mean? Not clicks, and not applications alone. We count matches that work for both sides, and we watch what must not get worse, as {{fig:goal}} shows.

{{figure: goal@online}}

We leave out checking postings for fraud or policy: a service already marks what may be shown. Search, the similar-jobs strip, salary guesses, reading CVs, messaging and paid promotion are someone else's too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{list_ms}} to build a list.** That's time to find a few hundred postings by meaning, and to run one small ranker over them. Nothing heavier fits.

**{{apps_per_candidate_week}}, on average.** Applications are scarce. One spent on a full or closed posting is a real share of someone's week.

**{{apps_per_posting}} over an average posting's life.** A crowded posting gets many times more, and a new one from a small employer may get none, as {{fig:crowding}} shows.

{{figure: crowding}}

**{{reply_wait_days}} for employers to answer.** Every match is at least this old before its slow half is known.

**{{shared_traits_pct}} shared their age and gender.** That's our only window on fairness, and every check of it runs on these candidates, who chose to share.

{{all-numbers}}

## Step 1: Show what most people apply to {#popular}

Ruth opens the app at 08:10. The home screen needs {{shown_per_list}}, all open, within {{list_ms}}, and nothing has been learned yet.

> Think first: A candidate opens the app, and nothing has been learned yet. What can fill the list today?

Start with what runs today. A list service takes the candidate's area and field from their profile. It asks the postings database, which holds every posting and its status, for the open ones there. Then it orders them by applications in the last week, and returns the top of that order.

The first five fit on the phone without scrolling: that's the first screen.

{{figure: monday-lists}}

Ruth and Owen are both shift managers in Kelbridge, so they get the same list. Brightway's Operations Manager is first, with 380 applications and one opening. Every shift manager in town sees it first too.

Fernlea's posting went up at 07:30, so it has no applications. It's on nobody's list, so it never gets the first application that would lift it.

This list needs no training, and anyone can say why a posting is on it. It stays to the end of the design, as the fallback when a learned part is down.

Sorting by the newest first instead would spread applications out. But a posting would sit on top for minutes, whether or not it suits anyone.

The popular list has a deeper fault. It sends everyone in a field to the same few postings, which are already the fullest.

And it says nothing about whether those applications led anywhere. Brightway got 380, and most of those people will never hear back. Is that success?

## Step 2: Count a match only when both sides say yes {#both-yes}

Take three postings from a month ago, each shown 10,000 times. Their wait is over, so every reply is in. QuickStaff, an agency, posted "Join Our Amazing Team!", and it was opened 900 times.

Brightway's posting then was an earlier one, for a similar job. It had one opening, got {{bright_week_apps}}, and closed on a hire. A small firm's had {{small_openings}}, and got {{small_week_apps}}. Which one did the list help?

> Think first: Brightway's posting got the most applications a month ago. Did the list do well by it?

Count them three ways, as {{fig:three-postings}} shows.

{{figure: three-postings}}

By opens, QuickStaff wins, and its posting invited nobody. A catchy title wins opens. By applications, Brightway wins, two to one.

By both sides saying yes, the small firm wins: {{small_week_invites}}, against {{bright_week_invites}} for Brightway. It made more matches from half the applications, so far fewer people spent one for nothing.

An employer invites its first {{early_n}} for an opening at its usual rate, and later ones far less often. Step 5 measures how much. So most of Brightway's applicants heard nothing, and each spent an application on it.

| Option | Verdict |
|---|---|
| An open | Breaks: a catchy title wins, and QuickStaff's posting invites nobody |
| An application | Breaks: the crowded posting wins, and most of its applicants hear nothing |
| A hire | Breaks: one per opening, months later, and mostly never reported to us |
| An application, then an invite within the wait | Our pick |

So we say what a good showing is before anything learns. Every posting a list shows becomes one row. It's a yes when the candidate applies from the list and the employer invites them within {{reply_wait_days}}. Otherwise it's a no.

That's the **label**: the answer we give a past showing, yes or no, for a model to learn from. The app already logs opens and applications. We add the list's id to both, and join the employer's reply when it comes.

Why wait the whole two weeks? Many employers reply in the second week. Call silence after one week a no, and those late invites are taught as failures.

An application to an employer who never replies through the board is not a no. We can't tell what happened, so that row only teaches whether people apply. Step 4 uses exactly that.

How common is a yes? About {{apply_pct}} of showings get an application. Of applications to replying employers, {{invite_pct}} get an invite.

That's {{yes_day}}. It's rare for one posting, and plentiful overall.

The price is time and gaps. A no is final only after the wait. And only {{replying_pct}} of applications go to employers who reply, so the rest teach half of the match.

Now we know what a good showing is. Ruth's area holds {{area_postings}}, and her list holds {{shown_per_list}}. Which ones?

## Step 3: Find a few hundred postings that fit the profile {#shortlist}

Fernlea's posting says "Warehouse Operations Lead". Ruth's profile says "Shift Manager". They share no title words, yet it's the job she is ready for. A match on words never finds it.

> Think first: Fernlea's posting fits Ruth, and shares no words with her profile. How does it reach her list?

Match by meaning. Two small models turn text into vectors, short lists of numbers. They're called towers, one for each side.

The candidate tower reads a profile and the postings its owner opened lately. The posting tower reads a posting's title, text and skills. Both are trained on past rows that were a yes, so a profile lands close to the postings that invited people like it.

That's an **embedding**: a short list of numbers for a profile or a posting, close together when they match. A posting's vector is made when it goes up.

An index holds the vectors of open postings, by area. It finds the {{shortlist}} nearest a candidate's vector in a few milliseconds. The ranker of the next step sees only those.

A new posting joins the index as it goes up. Every {{rebuild_min}}, the index is rebuilt from the open postings. When the towers are retrained, every vector changes, so a new index is built from the new posting tower. It goes live together with the new candidate tower, never one without the other.

{{figure: funnel}}

Ruth's profile, and her opens last week, put her vector near postings that run a warehouse. She opened two operations jobs and a stock planner job.

Fernlea's vector was made at 07:30, so at 08:10 it's among her {{shortlist}}. QuickStaff's posting is vague about the work, so it sits far off.

Why not let the ranker score every one of the {{area_postings}}?

| Option | Verdict |
|---|---|
| Match the words on the profile | Breaks: it misses Fernlea, and every shift manager posting looks alike |
| Rank every posting in the area | Works at a cost: one list takes {{area_core_ms}} of one core, so each is split over cores |
| Nearest vectors first, then rank a shortlist | Our pick |

Ranking everything is a price, not a wall. At the busiest moment it takes {{area_cores_sized}}, against {{short_cores_sized}} for shortlists. It also reads {{area_reads_peak}}.

A shortlist loses little for that saving, because the ranker rarely puts a far posting on top.

The vector has limits. It knows text and past matches. It doesn't know how crowded a posting is, or whether Ruth would apply today.

A ranker that sees only the shortlist never judges what the index left out. And the towers learn only from postings old lists chose to show, a fault step 9 takes up.

So Ruth has a shortlist, and room for {{shown_per_list}}. Which come first?

## Step 4: Multiply two chances, and keep both real {#two-chances}

Fernlea and Brightway are both in Ruth's shortlist, and her vector sits a little nearer Brightway's. Which comes first? A yes needs two people. Ruth decides in seconds, and an employer decides within two weeks.

> Think first: The ranker can give Ruth's chance to apply and the employer's chance to invite. How do they become one order?

One model of the yes would work, at a cost. Every row would wait two weeks, and Ruth's fast choice would be learned as slowly as the employer's.

So predict each decision on its own, and multiply. The ranker is two models, one per decision, read together. Each is a set of boosted trees: many small decision trees whose answers add up. We call their answers the ranker's two outputs.

- The apply output gives the chance Ruth applies if she's shown the posting. It trains daily, on showings.
- The invite output gives the chance the employer invites her if she applies. It trains weekly, on applications to replying employers, once their wait is over.

Their product is the chance both say yes. Adding the two with weights fails: a posting she'd never apply to could win on the invite alone.

What about employers who never reply through the board? The invite output never trains on their rows. For their postings, it gives the chance a replying employer like them would invite her.

We don't mark them down for silence. Silence is a gap in our records, not a no, and small firms may use the board's tools less. Scoring silent employers lower would bury the small employers we promised a fair look. Step 8's audit and step 11's live test watch them on applications, since their invites never reach us.

What does the ranker read? Every input is read when the list is built, and logged with it.

- The candidate: the profile vector, field, a seniority band, the pay they asked for, their opens and applications this week.
- The posting: its vector, pay, seniority and age in hours.
- The pair: the distance between the vectors, the distance to travel, pay fit and seniority fit.

Never an input: a name, a photo, age, gender, or anything from the table of shared traits. And a posting the candidate applied to or hid is never shown to them again.

A product needs real chances, and that's where it can go wrong. Applications are rare. So the apply output trains on every application, but only {{keep_no_pct}} of the showings with none. That keeps the table small, and it pushes the output's scores far up.

Take a thousand showings of Fernlea's posting to people like Ruth. {{fern_example_apps}} end in an application, and training keeps all of them. Of the rest, it keeps only {{fern_example_no}}. So the output sees an application in most of its rows, and learns {{fern_raw_apply_pct}}.

{{figure: two-chances@sampled}}

Ruth is twice as keen on Fernlea as on Brightway. Brightway's thousand showings bring half the applications, but about as many kept no rows, since nearly every showing of either is a no. So its score is {{bright_raw_apply_pct}}. Doubling the applications can't double a share that's already near half, so twice as keen shows as less than one and a half times.

Multiply by the invite chances. Brightway gets {{bright_raw_both_pct}}, Fernlea gets {{fern_raw_both_pct}}, and Brightway wrongly comes first.

We caused this, so we can undo it. Each kept no stands for {{odds_factor}} with no application. So we count it that many times when the score is turned back into a chance.

{{figure: two-chances}}

With real chances, Fernlea's product is {{fern_both_pct}}, and Brightway's {{bright_both_pct}}. Fernlea comes first.

That's **calibration**: making a score match how often the thing really happens. We check each output against later rows nobody sampled. Among showings given the same score, the share that got an application should match that score. If not, the correction is refitted.

The cost is two outputs on two schedules, each checked against later rows. Rows exist only for postings a list showed, so neither output learns about the rest.

The invite output learns only from people who applied. For a pair nobody like them applied to, it guesses, though a low apply chance keeps the product low. And the invite output is always a fortnight behind.

Fernlea is first for Ruth now, and Brightway second. But Brightway is near the top for most shift managers in Kelbridge this morning, and it already has 380 applications for one opening.

## Step 5: Read each posting's crowd when the list is built {#crowd}

Brightway had 380 applications at 08:10, for one opening, and it closes at 400. The invite output judged Ruth as if she were early.

In past postings, an application after the first {{early_n}} for an opening got an invite {{late_ratio}} less often than one of those first.

> Think first: Brightway has 380 applications and one opening. What should Ruth's list know about that, and when?

Keep each posting's state up to the second, and read it for every list. A posting store holds one small record per open posting, in memory: applications so far, openings, open or closed. The application and close events update it within seconds.

The list service reads the shortlist's records in one batch. The invite output takes applications so far for each opening as an input. A closed posting is dropped.

At 08:10, Brightway's record says 380 applications, one opening, open.

So Ruth's invite chance there falls from {{bright_invite_pct}} to {{bright_crowd_invite_pct}}.

Her apply chance stays {{bright_apply_pct}}. So both together come to {{bright_crowd_both_pct}}.

Brightway drops off her first screen. At 09:25 it closes, and a list built at 09:26 leaves it out.

Why not a fixed line, such as hiding a posting past a few hundred applications? One employer reads 50 and another 500. The chance should fall with the crowd, not stop at one line.

Why not let the index say what's open? Closed postings leave it only when it's rebuilt, and about {{closes_per_rebuild}} close between two rebuilds. So the store, not the index, says what's open.

Now think about training. Look Brightway's record up a week later, and it says 400 applications, closed.

{{figure: brightway-row@read}}

A model trained on that record learns that closed postings get applications. So the values the list read are written into the list's log, and training uses those, never the store as it is later.

Training on values that differ from what the live system saw is called **training-serving skew**. Nothing fails, so it's easy to miss. The model is only worse than its tests say.

{{figure: brightway-row}}

The cost is one more read on every list. That's {{reads_peak}} at the busiest moment, in batches of {{shortlist}}, from memory. That costs a few more memory servers, each holding a copy of the store. And each list's log now holds every value the ranker read.

Fernlea is first for Ruth. But for most of the people who would suit it, it's somewhere past their first screen.

## Step 6: Give every new posting a first look {#first-look}

Left alone, Fernlea's posting is shown about 40 times on its first day. It reaches only the few lists where its vector is among the nearest, and the ranker still lets it into the twenty. An average open posting is shown {{showings_per_posting_day}}. It has no applications and no history, and in the old logs that looked like a posting nobody wanted.

> Think first: A small employer posts its first job. What makes sure anyone sees it?

Putting every new posting at the top for a while fails. It goes to everyone, suited or not, which is the popular list's fault again. Waiting for the ranker to learn fails too: it learns only from showings, and this posting gets few.

So promise each new posting a first look. The posting store's record gains one more count, showings so far, written on every list. That's {{showing_writes_peak}} at the busiest moment. Each write adds one in the store itself, so two lists built at once both count.

After the ranker, a last pass over the list looks for new postings short of {{first_day_showings}} on their first day. Say one is in this candidate's shortlist. And say this candidate is among the people nearest it by vector. Then the pass moves it into the first screen.

So a new posting's first showings go to the people it suits best. That minimum is an **exposure floor**: a minimum number of showings promised to each new posting. It ends after the first day, and the posting then lives on what those showings taught.

{{figure: first-day}}

Is it enough? Shown to its best matches, a good posting gets an application about {{first_day_apply_pct}} of the time. That's {{first_day_apps}} on average.

About one good posting in {{first_day_none_one_in}} still gets none, by bad luck. It then lives on its vector, as every posting does.

Does it crowd out other postings? The floor is below the average, but a few busy postings pull the average up. Most new postings fall short alone, so the real cost is near its bound: floor places take at most {{first_day_upper_pct}} of all showings. Lists built at the same moment can each see a posting short, so it may pass the floor by a few.

Fernlea's posting reaches the first screens of the shift managers and stock planners nearest it. By the end of Monday it has its first applications. The ranker now reads a crowd of a few, not a blank.

The cost: a floor place may hold a weaker match than the one it replaced, so a few yes are lost, and the live test counts them. And a poor posting gets its first look too.

Ruth's and Owen's lists differ now. Northgate Distribution posted a Site Manager job on Thursday. It's third for Owen, and seventeenth for Ruth, who has 20 more years of the same work. The next step finds why.

## Step 7: Take out what stands in for age {#stand-ins}

Northgate's Site Manager job is third on Owen's list and seventeenth on Ruth's. Age is not an input. But the ranker reads the year each left school, 1990 and 2015, and the year each started work.

> Think first: Age is not an input. How can the ranker still tell Ruth is older than Owen?

{{figure: two-profiles@fields}}

Look for fields that tell the ranker who someone is. The year someone left school, the dates of every past job, the raw count of years, a gap in work history: each stands in for age or gender.

Such a field is a **proxy feature**: an input that gives away a trait we promised not to use. Dropping the age field and stopping there fails, since a school year gives age within a year or two.

So we drop the dates, cap years of experience at "10 or more", and leave gaps out.

{{figure: two-profiles}}

Then we test what's left. On the {{shared_traits_pct}} who shared their age, a small model tries to tell over-50s from the rest. It reads the ranker's fields, the ones we can drop or cap. It leaves out the profile vector, which is made from free text and has no field to take out.

We score it on pairs, one older and one younger, drawn at random: how often does it pick the older one? That pair score is known as AUC. A plain count of right answers would mislead. Over-50s are few, so a model that always says "younger" would look good.

Before the change, it picked right in 9 pairs out of 10. Now it must be close to 5, a coin. Gender gets the same test.

After the change, the ranker sees two shift managers with the same skills, one with "10 or more" years and one with 6. Northgate climbs from seventeenth to eleventh for Ruth, and stays third for Owen. The gap is smaller, and it's still there.

The cost: some real signal goes, since past ten years, experience still matters for some jobs. And the test reads the fields only, not the vector.

The test passes. A month later, older candidates with senior profiles still see fewer senior postings than younger ones.

## Step 8: Check what each group is shown {#by-group}

Take candidates with senior profiles who shared their age. Of those under 35, 31 in 100 have a senior posting in their top five.

Of those over 50, it's 22 in 100. The input test passes.

> Think first: No input can guess age any more. Older candidates still see fewer senior postings. Where do we look?

{{figure: by-group@before}}

Check the lists, not only the inputs. Every day a job compares what each group of sharing candidates is shown and gets, matched on seniority and field. It counts senior postings in the top five, applications and invites, by age band and by gender.

That's a **fairness audit**: a regular check of what each group is shown and gets, side by side. It does the same for employers: showings and applications per posting, small employers against large, new postings against old, and silent employers against those who reply. That's how "a fair look for every employer" is measured, and how a fault in the floor would show.

It runs daily from the logs, as a report. It's also a gate for every release, with a largest gap the policy team sets.

Is a day enough? {{older_senior_day}} older candidates with senior profiles share their age. So a day's gap is known within {{older_noise_pts}}. That's for the whole group: one city or one field holds far fewer, and is read over weeks.

Here the audit points at the cause. The ranker also reads the profile vector from step 3, and that comes from the profile's free text. Old dates, and the names of tools nobody uses now, give age away there.

The input test left the vector out, so it never saw this. Now dates are stripped from the text before it becomes a vector, and the input test reads the vector too.

{{figure: by-group}}

After the change, senior postings reach the top five for 29 in 100 older senior candidates, against 31 for younger ones. Ruth sees Northgate fourth, and Owen still sees it third.

Moving older candidates' senior postings up by hand isn't the fix. We don't know most candidates' ages, and serving on age is what the board promised not to do.

The cost is one more daily job over the logs. The sharing candidates chose to share, so they may differ from the rest, and the report says so. The audit finds a gap, but doesn't fix one. And the invite output learns from employers' own choices: if they invite older people less, Go deeper says what we do.

Every model so far learned from postings that old lists chose to show, in the places on the list they chose.

## Step 9: Show one drawn posting in a random slot {#drawn-slot}

In the old lists, small employers' postings sat low or off the screen. The logs hold no row for a posting never shown, and few for the bottom slots, the last places on a list. So the ranker learned that small employers get few applications, partly because of where they sat.

> Think first: The logs say small employers get few applications. How much is the posting, and how much is where it sat?

More of the same logs won't help. They hold the same postings in the same slots, so more rows repeat the same mistake. Learning only from what our own lists chose to show, in the slots they chose, is **selection bias**.

So let chance pick a little. In {{draw_pct}} of lists, one slot, first to twentieth, is chosen at random. It holds a posting drawn at random from the rest of the shortlist, below the twenty. The slot and the chance are logged with the row.

{{figure: drawn-slot@list}}

Both must be chance. Draw the best-scored of the rest instead, and every drawn row is the kind the ranker already likes. The buried kinds stay buried. Put the drawn posting always last, and we learn only about the last slot.

Now every kind of posting lands in every slot. So the fall in applications from the first slot to the last belongs to the slot, not the posting, as {{fig:drawn-slot}} shows. That fall is the slot's pull.

Training then reads the slot as one more input. Say Ruth saw a small firm's posting fourteenth last month, and didn't apply. The ranker knows how few people apply that far down, so it blames most of that no on the slot.

At serving, a posting has no slot yet, since the order is what we're choosing. So every posting is scored with its slot set to first. One setting for all means the order compares postings, never where they sat before.

{{figure: drawn-slot}}

Is it enough? Each band of five slots gets {{band_apps_week}} a week to drawn postings. So its pull is known within {{band_noise_pct}} in a week.

One buried posting is drawn for one candidate about once in {{draw_one_in}}. So the draw teaches about kinds of posting, never about one posting.

Over a month, drawn small-employer postings in the first band get applications about as often as large employers' postings there. Their low numbers in the old logs were mostly their slots.

The drawn rows are also the only ones no ranker chose. The next step tests on them.

The cost: those lists are a little worse, losing about {{draw_yes_lost_pct}} of the day's yes. And a posting outside the shortlist still never gets a row.

A retrained ranker is ready, and some rows no ranker chose. Is the new ranker better?

## Step 10: Judge a new ranker on the weeks after {#next-weeks}

A retrained ranker is ready. Candidates must not be its test: it has to show it's better on lists it never trained on.

> Think first: A new ranker is ready. What test, on what data, must it pass before any candidate sees it?

| Option | Verdict |
|---|---|
| Shuffle all rows and hold out a fifth | Breaks: the same list and the same week land on both sides, so the test is easier than the week ahead |
| Test on last week's lists | Breaks: their slow half isn't known yet, so any no may still become a yes |
| Replay old lists only | Works at a cost: plenty of rows, but it can only reorder what the old ranker chose |
| The week after, on old lists and on drawn rows | Our pick |

Split by time. Train up to a cutoff day, and test on the week after it, once its {{reply_wait_days}} are over, as {{fig:weeks}} shows.

{{figure: weeks}}

For each test list that had a yes, the new ranker reorders the {{shown_per_list}} that list showed. A list with no yes has no order to get right, so it's left out. We score how high the yes lands, counting a hit near the top for more.

That score is **NDCG**: a score for an order, higher when the yes sit near the top. We work it out for the live ranker too, on the same lists.

A replay favours the ranker that made those lists, since it holds only what that ranker chose. So we also check drawn rows, which no ranker ordered.

We take the four weeks that end with the test week, once their wait is over, and keep them out of training. They hold {{drawn_yes_4wk}}. Are the chances right for each kind of posting?

The gate has four parts. The new ranker is better than the noise overall, and no slice is worse. A slice is one part of the rows: new postings, small employers, each age group among sharers.

The audit's gap is no wider. And lists still come inside {{list_ms}}.

{{figure: goal}}

Is a week enough? It holds {{test_week_yes}}, so the overall gap is clear. If older senior sharers get a yes as often as others, they hold about {{older_test_yes}}. That's enough to see a gap of a point.

The drawn rows are thinner. Cut into a dozen slices, each holds about {{drawn_slice_yes}}, so a slice shows only a large error. That's enough for broad kinds: new postings against old, small employers against large, the main fields. Older senior sharers hold only a few dozen drawn yes, far too few, so they're judged on the replay and the audit.

The split by time keeps the test week's yes out of training. It doesn't keep the same candidates and postings out: many sit on both sides. So the test is a little easier than a truly new week.

The cost: a ranker trained today is judged on a week at least two weeks old. And offline can't show what employers do when more applications reach them.

The new ranker sends more applications to small employers. Do they keep up? Do postings fill? Only real candidates can say.

## Step 11: Test on candidates who share the same postings {#two-arms}

The new ranker passes every offline gate. It also sends more applications to small employers. Offline can't say whether candidates get more invites, or whether small employers drown and stop replying.

> Think first: The new ranker wins offline. What could still go wrong with real candidates and employers, and how would we see it?

Let real candidates decide, in an **A/B test**: two groups of real people, each on one version, compared on the same measure. A stable hash of the candidate's id puts {{arm_pct}} on the new ranker, and as many on the old. Each test adds its own name to the id before hashing, so the same candidates aren't the new group every time. It runs for four weeks, plus the wait.

So one person always meets one ranker. Split lists instead, and Ruth meets both rankers in one morning. Her invite then can't be given to either.

{{figure: two-arms@groups}}

The main measure is the share of candidates with an invite. Guardrails watch the rest, each with a limit set before the test. They count postings that close with no application, small employers' reply rate, and applications to closed postings.

They watch the share of applications to silent employers, since a ranker could lift invites by quietly moving away from them. They also watch the audit's gap and the slowest lists.

Is it enough? Each group holds at least {{arm_candidates}}, so a change of {{min_lift_pts}} in the invited share shows.

Older senior sharers are far fewer, and only a change of {{older_min_lift_pts}} shows for them. So their protection is the daily audit, not this test.

The two groups reach for the same postings, as {{fig:two-arms}} shows. A posting filled from the new group is gone for the old. At {{arm_pct}} each, that's small.

{{figure: two-arms}}

Suppose instead we put half of all candidates on the new ranker. Then each half fights the other for postings. Each looks better or worse than it would alone. So a change meant to move applications between employers is tested on whole cities instead, and Go deeper says how.

Ruth's id hashes into the new group. Every list she sees for the four weeks comes from the new ranker, Fernlea's included. Her invite on Thursday counts once, for that group.

The cost is six weeks for each idea, and two rankers live. So a routine retrain with the same inputs skips this test. It passes the offline gate and the guardrails, and goes out to a growing share of candidates.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ruth opens the app at 08:10.

{{figure: flow-list}}

Before that, at 07:30, Fernlea's posting went up.

{{figure: flow-posting}}

Then Ruth's application teaches the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this harder than other lists: two yeses, a posting that fills, and a fairness you can only see through the people who shared. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who sees what, what a success is, what we know about age and gender |
| 9 | Steps 1 to 3: the popular list, the label, the shortlist |
| 10 | Steps 4 to 6: two chances, the crowd, a first look |
| 9 | Steps 7 and 8: what gives age away, and the audit |
| 11 | Steps 9 to 11: drawn slots, the offline gate, the live test |

Say early that an application alone isn't success, and that a posting fills. Both shape the rest.

Expect a push on a part that's down, a posting that closes while it's on screen, employers who never reply, and employers' own bias. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the popular list, and let Ruth, Owen, Brightway and Fernlea break each design in turn.

1. Nothing learned yet: the postings most applied to this week.
2. Applications that lead nowhere: a yes only when the candidate applies and the employer invites.
3. A job with none of the profile's words: vectors, and a shortlist from an index.
4. Two decisions on two clocks: two chances multiplied, each made real again.
5. A crowded posting judged as if it were new: read each posting's record when the list is built, and train on what was read.
6. A new posting nobody sees: a first-day floor, spent on its best matches.
7. A school year that gives age away: take out the proxies, and test what's left.
8. A gap the inputs can't explain: audit what each group is shown, and fix the vector.
9. Logs that only know where postings sat: one drawn posting in a random slot.
10. A new ranker: judge it on the week after, and on the drawn rows.
11. Real candidates sharing one pool: a test split by candidate, with guardrails.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-part}

The {{list_ms}} is shared out ahead of time. The index gets a few tens of milliseconds, the record read about ten, and the ranker needs {{short_core_ms}} of one core for a shortlist. The rest is network and spare. Each call has its own limit, and the list goes on without a late one.

{{figure: fallbacks}}

Each part has a stand-in. With no ranker, the shortlist goes out in vector order. With no index, the popular list fills in.

With no posting store, the list uses the status the index holds, minutes old, and the apply button checks again before it sends. With no last pass, the ranked list goes out, and new postings miss a few showings.

Each list's log says which path made it, so training can leave those lists out.

### A posting that closes while it is on screen {#closed-on-screen}

Ruth's 08:10 list is still on her phone at 09:40, and Brightway closed at 09:25. The list can't change under her. But the posting's page and its apply button read the posting store, so she sees "closed" before she spends an application.

Some employers forget to close a posting once they've hired. Silence shows it: no replies for many days to new applications. Such a posting is shown less, and the employer is asked to close it.

### Employers who never reply {#silent-employers}

Applications to employers who never reply through the board teach only the apply output. We can't call them no, since we don't know.

Their postings are still scored as apply times invite. The invite chance is the one a replying employer like them would give, read from the posting and the pair. Adding a third factor, the chance the employer replies through the board, would rank them below every replying employer. That's a fact about our records, not about the job, and it falls hardest on small firms.

Silence may differ by employer: small firms may use the board's tools less. Then the invite output learns mostly from large employers, and the audit reads small employers' invites on the few who reply. So for silent employers, the audit and the live test read showings and applications, the part we can see.

A tool that stops sending replies looks like a fall in invites. So each employer's reply count is watched against its usual. When a tool goes quiet, that tool's employers are held out of the invite output until it's fixed.

### When the label carries an employer's habit {#employer-habit}

Suppose employers invite older people less often at the same skills. Then the invite output learns that habit, even with clean inputs, because the label itself carries it.

The audit sees it as a gap in invites, matched on seniority and field. To stop the ranker passing it on, the sharing candidates' rows are weighted in training, so each age group's invites count alike. The trait is used only for that weight, and never in serving.

That's a policy choice, and the policy team makes it, with the audit to show what it changed.

### Gender's stand-ins {#gender}

Gender has its own proxies: first names, titles such as Mrs, a gap for a child, and clubs and schools in the text. The pay a candidate asks for and the distance they'll travel can stand in for gender too. They stay, since they decide fit, so the input test names them and reports how much they give away. The same input test and the same audit cover the rest.

Fewer candidates share gender than age, and some groups are small. So its slices are read over longer, and the report says how sure each one is.

### A candidate with no history {#first-visit}

A new candidate has a profile and nothing else. The profile text alone places their vector, so the shortlist works at once. The popular list in their area fills in any gap.

Their first opens move the vector within the visit, since the candidate tower reads the postings they opened lately.

### Two groups, one pool of postings {#city-test}

A large group on a new ranker moves postings for everyone else. If the new ranker fills small employers' postings faster, the old group finds fewer of them open. Each group's numbers are then partly the other's doing.

So a change meant to move applications between employers is tested on whole cities. Every candidate in a city meets one ranker, and postings rarely cross cities, since the jobs are on site.

There are far fewer cities than candidates, so the test can only show a much larger change. It's worth it when the point of the change is what it does to the pool.
