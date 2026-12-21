## The question {#question}

Design a recommendation system for a streaming service that suggests titles on the home screen across many rows, such as continue watching, genre picks and new releases. Millions of viewers return daily, and each row a viewer chooses shapes what they see next, so the rows must stay fresh and varied.

{{figure: question}}

We'll follow one viewer through one evening. Leena watches crime dramas and cooking-travel shows on her TV. Three rows fit on its screen, with a few titles in view in each.

On Tuesday her rows are built at 18:00. At 19:00 the third season of "Salt Road" is added, and she has finished both earlier seasons. At 20:10 she finishes the last episode of "The Harbour Files". At 20:40 she opens the app again.

Every design in this story builds that 20:40 page. We follow her play of "Salt Road" from it, all the way to the next model. Tomas, her neighbour, watches football, and shows what the whole region sees.

One more row waits in the background. Documentaries has sat sixth on every page for a year, and few people play from it. Is it unwanted, or only too low to be seen? Step 9 answers that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Viewing people value: they start something and watch a good part of it, and they come back within a week. A page of near-copies is a failure. |
| Which rows are on the page? | Continue watching and My list are filled by rule. Genre rows, "Because you watched", Trending and New releases are filled for each viewer. Any row may go anywhere. |
| How many viewers and titles? | About {{dau}}, each opening the home page about {{pages_per_viewer}}. The catalogue holds {{catalogue}}, and a few are added each day. |
| How fast must the page come back? | The top {{first_screen_rows}} within {{page_budget}} of server time. Rows below load as the viewer scrolls. |
| What does one screen show? | On a TV, about three rows, with {{visible_titles}} in view in each until the viewer scrolls sideways. Phones and browsers show a little more. |
| What runs today, and what is logged? | Everyone in a region sees the same rows in a fixed order. We log plays, stops, adds to My list and thumbs, but not which page or row a play came from. |
| Can rows be prepared ahead of time? | Yes. Jobs can run on a schedule you choose. |
| Can we test on real viewers? | Yes, on a share of them, for as long as you need. |

So we build the service that fills each viewer's home page: which rows, in what order, and which titles in each. It learns from what viewers really watched from the page. It keeps the top fresh with what was just finished and just added, and it keeps the page varied, with no title twice. And it proves, with a fair test on real viewers, that a change helps.

What does doing well mean? Not one row's accuracy. We judge the whole page, and whether viewers come back, as {{fig:goal}} shows.

Hours count when the viewer chose the title and watched a good part of it. Step 2 makes that exact.

{{figure: goal@viewers}}

Two promises sit beside that. The top of the page arrives in time at the busiest hour. And the page is never empty, even when a part is down.

We leave out search, playback and billing. We choose titles, not the artwork shown for them. And a separate service decides what may be shown, such as licences and age ratings: it marks titles, and we drop what it marks.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{page_budget}} for the top of the page.** That's time to read a few records and score a few hundred titles. Only the top can be worked out when it's asked for. The rest is built ahead.

**{{catalogue}} to choose from.** Every row theme could hold any of them. Scoring them all, for every theme, on every page, is millions of scores. So each row has to bring its own few hundred.

**{{peak_page_qps}} at the busiest hour.** Every read and every score at request time is multiplied by this. Anything that is the same for every viewer should sit in each server's memory.

**{{plays_pct}} of titles in view are played.** Most titles a viewer sees are never started. We keep only a sample of those for training, and we must undo that sample before we add chances together.

{{all-numbers}}

## Step 1: Show the region's rows {#regional}

Leena opens the app at 20:40, and the top of her page is due within {{page_budget}}. Nothing has been trained. And no play we log is tied to the page it came from, so there is nothing to train on.

> Think first: Nothing is trained yet. What can go on Leena's home page within the deadline?

Start with a page that needs no model. Once an hour, a job counts the last week's plays in each region. It fills a fixed list of rows: Trending, New releases, Popular crime, Documentaries, Popular comedy, and more.

When Leena asks, the page service reads her own Continue watching and My list. Then it adds the region's rows in their fixed order, and drops titles she has finished. It's one small read, so it's quick, and it's never empty.

Leena and Tomas get the same page. After their own two rows come Trending third, New releases fourth, Popular crime fifth, Documentaries sixth and Popular comedy seventh, as {{fig:same-page}} shows.

{{figure: same-page@viewers}}

Three rows fit on a TV screen, so Tomas sees only his own two rows and Trending. He scrolls down three rows, past his whole first screen, to reach a sports documentary. Leena scrolls down one row, and finds "Salt Road" in New releases, second place.

{{figure: same-page}}

This page stays to the end of the design. It's the page every later design must beat on real viewers. It's what we show when a part is down. And it's the first page a new viewer sees, before they have any history.

But it can't tell two people apart. And its fixed order puts the same row in the same place on every page, all year.

To make the page Leena's, we have to learn from what she played. Which of tonight's plays say she liked a title, and which row gave it to her?

## Step 2: Count a play that lasts, from its row and place {#qualified-play}

At 20:40 three things happen on Leena's page. A preview of "Night Shift Kitchen" runs for 30 seconds while she pauses on it. She starts "Cold Harbour" and leaves after 3 minutes. Then she starts "Salt Road" and watches 50 minutes.

Count plays, and all three look the same, as {{fig:evening}} shows.

{{figure: evening@plays}}

> Think first: Three titles were played from Leena's page tonight. Which of them should her next page show more like?

First decide what counts. Every page now gets an id. The app reports, with that id, each title that came into view, its row, its column, and what she did next.

Each title in view then gets a **label**: the answer a model learns to guess. Here the label is yes or no.

| Option | Verdict |
|---|---|
| Any play | Breaks: the preview she never chose counts as a win, and so do three minutes she regretted |
| Minutes watched | Breaks: a TV left on overnight, playing episode after episode, wins; and a long film always beats a short episode |
| Coming back within a week | Works at a cost: it is the goal, but she sees many titles on many pages in a week, so it can't be pinned on one title |
| Started by her, {{qualified_minutes}} watched, credited to its row and place | Our pick |

So a label is yes when she started the title herself and watched {{qualified_minutes}}, or reached the end of something shorter. We call that a qualified play. It's credited to the row and place she started it from. Autoplay running on through the night never starts anything itself, so it never counts.

{{figure: evening}}

The preview: she didn't start it, so no. "Cold Harbour": started, but only 3 minutes, so no. "Salt Road": started, 50 minutes, so yes, from New releases, second place.

The rest of the {{in_view_per_page}} that came into view on a page are no. A title that never came into view gets no row at all. Not seen isn't the same as not wanted.

Each answer is known within the session, so yesterday's pages can train tonight. Coming back within a week is closer to the goal, and we keep it for judging whole designs in step 11.

A qualified play is still only a sign of a good evening. And labels exist only for titles that came into view, so whatever the page puts low gets few labels. That comes back in step 9.

## Step 3: Read her history as it stood at the page {#history}

We build the training row for "Salt Road" the next morning. One signal is Leena's minutes of cooking shows in the last week. Read the next morning, it already includes the 50 minutes the row is meant to predict.

{{figure: next-morning@looked-up}}

> Think first: We build the row for "Salt Road" the next morning. Which value of her cooking minutes goes in it?

A viewing history becomes a few signals. For Leena: minutes by genre over recent weeks, her last few titles and whether she finished them, the device and the hour. For the title: its plays in the last hour and day, and the share of viewers who finish it.

There is one more for the two together: how often people who finished her recent titles also finished this one. We call it the pair signal.

At 20:40 the page saw her cooking minutes at 120. The next morning they are 170, with the 50 she watched inside them. The title's plays have grown with everyone else's evening too. A model trained on the morning's values learns that a play comes with numbers it will never see when it scores a page.

That mistake is **data leakage**: a training row that holds something only known after the moment it describes. Nothing fails. The model just looks better in tests than it is on real pages.

{{figure: next-morning}}

The fix is to save what the page saw. The page service reads the signals when it builds the page, and saves the values it read under the page id. The label then joins that saved page. So each row holds what was known at 20:40, and what happened after.

The way we count can drift apart too. So a daily check takes a sample of pages, works their signals out again from raw events, and compares.

On these rows we train the ranker, the model that orders titles. It's boosted trees: many small decision trees whose answers add up. It guesses the chance of a qualified play for one title in one row, higher meaning more likely. It learns with log loss, which punishes a confident wrong guess most, and it's trained again each night.

The cost is a record for every title in view: {{in_view_per_day}}. Most are no, and after enough of them, more no's add almost nothing new. So we keep every qualified play and {{negatives_per_positive}} for each one, drawn at random.

That makes the table {{full_table_ratio}} smaller, so each night's training is that much quicker and cheaper. It's a cheap choice, not a need. But it bends the ranker's chances, and step 7 undoes it.

And a new signal starts with no history. It must be saved for weeks before a model can learn from it.

So the ranker can guess Leena's chance of a qualified play for any title in any row. Which titles, for which rows, does it score when she opens the app?

## Step 4: Build each viewer's rows ahead of time {#rows-ahead}

Leena's page could hold any of {{row_themes}}, and any title could sit in any of them. Scoring every title for every theme is {{naive_scores}} for one page. At the ranker's speed that's {{naive_core_s}} of work, against {{page_budget}}.

> Think first: Any of {{row_themes}}, any of {{catalogue}}. How much of that has to be worked out when Leena opens the app?

Most of that work is for rows she'll never scroll to, and for titles no row should hold. So do the heavy part hours before she asks.

First, each row theme gets a source that finds its own few hundred titles. That's **candidate generation**: finding a few hundred titles worth scoring out of the whole catalogue.

A genre row takes titles of that genre. "Because you watched The Harbour Files" takes titles that people often finish after it. Trending reads the hour's counts, and New releases the month's arrivals.

Then, every {{refresh_hours}}, a row builder runs for each viewer with new activity. It orders each source's titles for her with a light model.

The model keeps a vector for her: a short list of numbers that sums up her taste. It keeps one for each title too, summing up who finishes it. A title scores high when its list points the same way as hers. The light model is trained each night on the same table as the ranker: the qualified plays, and the sampled titles nobody played.

The builder keeps her best {{stored_rows}}, {{stored_titles}} each, in a row store keyed by viewer id. When she opens the app, that's one read.

| Option | Verdict |
|---|---|
| Score every title for every theme on request | Works at a cost: {{naive_cores_page}} working on each page, {{naive_peak_cores}} at the busiest hour |
| Let each source find its titles, then score them all on request | Works at a cost: {{source_peak_cores}} at peak, almost all for titles that never come into view |
| Sources and a light model every {{refresh_hours}}, stored | Our pick: {{light_cores}} all day long at most, if every viewer were rebuilt every time |

{{figure: funnel@everything}}

Why not use the full ranker in the builder too? It would take about {{full_batch_cores}} instead, for a sharper order in rows that are mostly never seen. That's a price, not a failure, and we choose the cheaper builder.

{{figure: funnel}}

Of the {{stored_entries}} stored for her, a page brings about {{in_view_per_page}} into view. Only those can ever become training rows.

The cost is time. A stored row can be {{refresh_hours}} old when she opens the app, and the light model is less sharp than the ranker.

At 20:40, Leena's rows are the ones built at 18:00. She finished "The Harbour Files" at 20:10, and "Salt Road" arrived at 19:00.

## Step 5: Rescore the top of the page when it opens {#fresh-top}

At 20:40 her stored rows still offer the last episode of "The Harbour Files", which she finished half an hour ago. And "Salt Road" season three, added at 19:00, is in no row at all. The regional page had it.

{{figure: since-rebuild@stored}}

> Think first: Her rows were built at 18:00. What has to be true of the top of her page at 20:40, and what can stay as it was?

Decide the top at request time, with what is true now. A stream of her plays keeps a **feature store**, a store of signals kept up to date and read when a page is built. Her last plays reach it within seconds.

The page service reads her stored rows and her record in the feature store. It drops what she has finished. It adds titles that arrived since the rebuild to the rows whose sources take them. Then the ranker scores the first {{rerank_titles}} of each of the top {{first_screen_rows}} again, with signals as of now.

Added titles go in among those first {{rerank_titles}}, so they're scored too. The top is {{first_screen_rows}}, not the three a TV shows. So a viewer who scrolls down a little, or a phone that shows more, never waits.

{{figure: since-rebuild}}

So her rows from 18:00 lose "The Harbour Files". "Salt Road" joins New releases and Cooking. The ranker reads that she finished both earlier seasons, and that the new one has been played thousands of times in its first hour. It puts it first in Cooking.

Per page, only her own two records are read: her stored rows and her recent plays. A title's signals are the same for every viewer. So each page server keeps them in memory for the whole catalogue, refreshed every minute.

That includes the pair signal. For each title, memory holds the {{co_titles}} most often finished by the same people. At request time, that list is joined with her last finished titles.

This costs {{serve_scores}} a page, or {{serve_peak_cores}} at the busiest hour. With room to spare, that's a handful of machines: a price, and a small one.

Reading every title's signals from a shared store instead would be {{peak_signal_reads}}. In memory, the lists take {{title_cache_bytes}} on each server. Each title's own counts are a few numbers, tiny beside its list.

Rows below the top keep their stored order. Rebuilding every viewer every few minutes would also catch up, but the builder's cost would grow with every rebuild, and the page would still be minutes behind her.

Inside each row the titles are now in a good order. But the rows themselves still stand in the regional order. And Continue watching, first, holds only a baking show she gave up on in March.

## Step 6: Order rows by the plays they should bring {#row-value}

The rows stand in the regional order. Continue watching is first, and holds that abandoned baking show. The Cooking row, with "Salt Road" first, is far down.

> Think first: Every row is in order inside. Which row goes first on Leena's page?

Give each row a value, and put the most valuable first. She sees {{visible_titles}} of a row before scrolling sideways. So a row's value is the plays it should bring: the sum of its first {{visible_titles}}' chances of a qualified play.

Every row is valued the same way, the rule rows too. Continue watching leads when it holds a series she's halfway through, and sinks when it doesn't.

{{figure: row-sums@titles}}

Here are the ranker's chances, straight from the model. Cooking has "Salt Road" at {{salt_raw}} and five others at {{weak_raw}} each. Crime dramas has six titles at {{crime_raw}}.

Continue watching has the baking show at 3 in 100.

Added up, Cooking brings {{cooking_raw_sum}} and Crime dramas {{crime_raw_sum}}, as {{fig:row-sums}} shows. So Crime goes first, Cooking second, and Continue watching falls out of the top.

{{figure: row-sums}}

Why not train a second model to score whole rows? It would need its own label, and it would learn again what the ranker already knows. Adding the ranker's chances is the baseline any row model must beat.

The sum has a catch, though. It's right only if each chance is a real one. And a row's value ignores what the rows above it already show.

The crime row is said to bring {{crime_raw_sum}} from six titles. A whole page brings about {{plays_per_page}}.

## Step 7: Undo the sampling before adding chances {#real-chance}

The crime row is said to bring {{crime_raw_sum}}, more than the {{plays_per_page}} a whole page brings. Leena seldom plays two titles from one page, let alone from one row.

{{figure: two-sums@table}}

> Think first: The crime row is said to bring {{crime_raw_sum}}, more than a whole page does. What went wrong?

We did it ourselves, in step 3. The table we trained on kept every play, but only some of the titles nobody played. So the ranker sees plays far more often than they happen, and believes what it's shown.

Each unplayed row in the table stands for {{neg_weight}}. So real pages hold that many times more no-plays than the table did. The fix works on odds: plays against no-plays, where a chance is plays against everything.

The rule has three moves. Turn the chance into odds. Divide the odds by that weight. Turn the odds back into a chance.

That's **calibration**: making a score match how often the thing really happens. It's one fixed correction, and it runs on every score.

"Salt Road" shows how. The table gives it {{salt_raw}}, which is odds of {{salt_raw_odds}}. Divided by the weight, that's {{salt_real_odds}}. Turned back into a chance, it's {{salt_real}}.

The five weaker cooking titles go from {{weak_raw}} to {{weak_real}} each, and each crime title from {{crime_raw}} to {{crime_real}}.

Now the Cooking row brings {{cooking_real_sum}}, and Crime dramas {{crime_real_sum}}. Cooking goes first: one title she may well play beats six she probably won't.

{{figure: two-sums}}

Why does the order flip? A high chance shrinks far less than a low one. Dividing every sum by the same number would keep Crime ahead. It's the uneven shrink that changes the order.

The order of titles inside a row stays the same, since the correction never swaps two scores. Only the sums across rows change.

Then we check it, on later pages that nobody sampled. Of titles given some chance, about that share should be played. If they aren't, the correction is refitted, for TVs and phones apart. Labels come within the session, so a day's pages give tens of millions of them.

The check runs a day behind. The share of titles played moves with the weekend and with big releases, and the correction moves with it. Training on every unplayed title would give real chances directly, from a table {{full_table_ratio}} larger.

So the top of her page is now Cooking, "Because you watched The Harbour Files", Crime dramas and Gripping detective series. And "Black Pier" is first in the last three.

## Step 8: Build the page, not eight rows alone {#page-builder}

Three of Leena's top four rows are crime, and each puts "Black Pier" first. Each row was valued alone, and each is right alone. Together they waste most of her screen.

{{figure: top-four@alone}}

> Think first: Three of her top four rows lead with "Black Pier". Which part of the design should notice?

Not the ranker. It scores one title in one row, and never sees the other rows. So a page builder places rows one at a time:

1. It takes the most valuable row.
2. It removes that row's titles from every row below, and works their values out again.
3. It allows at most two rows of one genre in the top {{first_screen_rows}}.
4. It takes the next most valuable row, and repeats.

A title appears once, in the row where it's worth most. A row that loses its best titles to the rows above slides down. That's **diversity**: a page that varies, with no title twice and not one genre all the way down.

{{figure: top-four}}

Cooking goes first. "Because you watched The Harbour Files" goes second, with "Black Pier" first. Crime dramas loses "Black Pier" and two more titles it shared, so its value falls.

New releases, without "Salt Road", still passes it, and comes third. Crime dramas is fourth and Trending fifth. Gripping detective series would be the third crime row, so it drops out of the top {{first_screen_rows}}. Documentaries is sixth.

Removing repeats only after the rows are ordered would show no title twice. But a crime row stripped of its best titles would keep its high place, holding titles worth far less.

The cap and the repeats rule are plain rules, kept apart from the model. So they can be changed and tested without training again.

The page gives up some of its summed value for variety. How strong the cap should be is a choice we test on real viewers. And a crude genre rule can hide a sequel she's ready for.

Sixth on her page sits Documentaries, as it has on most pages for a year. Few people play from it. Are documentaries unwanted, or is sixth too low to tell?

## Step 9: Let chance order a few pages {#shuffle}

Documentaries sat sixth on every regional page for a year. Three rows fit on a TV, and only {{deep_view_pct}} of pages reach the sixth. The regional counts showed few plays from it.

The first weeks of logs with a page id say the same, so the ranker learned that documentaries are unwanted. Now the builder puts them sixth or lower on most pages again.

{{figure: sixth-row@ordinary}}

> Think first: Documentaries were always sixth and seldom played. What should the ranker learn from that?

The logs can't say. Every row at sixth is seldom played, and this row was never anywhere else. That's **position bias**: titles played more because of where they sat, not because they were better.

Giving the place to the ranker as a signal isn't enough by itself. On ordinary pages a row moves up only when the ranker already likes it, so a good place and a liked row always come together.

So let chance pick the order on a few pages. On {{shuffle_pct}} of pages, drawn by a hash of the page id, the builder's top {{first_screen_rows}} go into a random order. Each of those {{first_screen_rows}} places is equally likely, and the page record saves that it was a draw. Rows below the top are never shuffled, so what those places are worth stays unmeasured.

On those pages, a row's place has nothing to do with how good it is. So the same rows, seen at different places, show what the place alone does to plays.

{{figure: sixth-row}}

When chance puts Documentaries first, its titles are played about as often as crime titles there. At sixth, every row gets about what Documentaries always got. The row was fine. The place was poor.

When the ranker scores a page, we want each title's chance as if it sat in the best place. Every title gets the same place, so none is blamed for where it used to sit.

So the ranker is trained in two phases, with the row and column as signals. First, it learns what each place is worth, from the shuffled pages alone. Then it learns everything else, from all pages, with each place's worth held fixed. When it scores, every title is given the first row and first column.

Is a small share enough? It's {{shuffled_pages}}. On them, the sixth place alone collects {{sixth_plays}}. That pins its play rate to within {{sixth_margin}} of itself, up or down, in one day.

One row at one place gets only an eighth of the shuffled pages that hold it, so a verdict on a single row takes far longer. But what a place does is shared by every row, and that's what the ranker needs.

A shuffled page is a worse page for that viewer. So the share stays fixed, and someone owns it. The column inside a row is still the ranker's choice, so its effect is only an estimate.

Now a new ranker, trained with the place as a signal, beats today's on yesterday's pages. Is it better?

## Step 10: Judge a new ranker on the shuffled pages {#offline-gate}

The new ranker adds one signal: the share of a series she finished. Run over yesterday's pages, it puts the played rows higher than today's ranker does. But yesterday's plays happened where today's ranker put the rows.

{{figure: which-pages@ordinary}}

> Think first: The new ranker wins on yesterday's pages. Why might that win belong to today's ranker?

On ordinary pages, a ranker that agrees with today's scores well, because today's put the rows where the plays happened. And those pages can't be corrected. Their order wasn't drawn by chance, so there's no known chance to correct by.

So judge the order of rows on the shuffled pages, where chance set it. That's **off-policy evaluation**: judging a new ranker on pages another one ordered.

For each shuffled page, ask which row the new ranker would put first. On the pages where chance put that same row first, one in {{first_screen_rows}}, count its plays. That's the new ranker's first-row play rate, as if it had served those pages. Work out today's ranker's the same way, on the same week.

{{figure: which-pages}}

The gate is plain: no worse beyond the margin, in total and in each slice with enough plays, such as TV, phone and new viewers. Each slice is one more chance to fail by luck, so a slice fails only past a wider margin. A routine retrain that passes goes to a small share, then to everyone.

Is a week enough? A held-out week gives {{gate_pages}} and {{gate_plays}}.

So a gap wider than {{gate_margin}} of the play rate itself would show up by luck alone in at most 5 weeks in 100. A smaller gap is too close to call, and the gate lets it through for the live test to judge.

That sum treats every play as separate. But one viewer opens many pages in a week, and their plays move together. So the true margin is somewhat wider.

New viewers bring a fiftieth of those plays. For them, only a gap wider than {{gate_new_margin}} shows. The gate catches large harm to them, and the test on real viewers watches the rest.

The gate has limits. It judges only orders of rows the builder put in the top, one day at a time. Titles inside a row are still judged on ordinary pages, where today's ranker chose the columns, so that part favours rankers that agree with it. And it can't show whether viewers watch more over a week, or come back.

{{figure: goal}}

The new ranker passes the gate. Does Leena watch more, and come back next week?

## Step 11: Test on whole viewers for two weeks {#live-test}

The gate says the new ranker orders rows no worse, one page at a time. But the goal is a week: whether Leena watches more, and comes back.

> Think first: What would convince you that the new design is better for Leena over a week?

Run an **A/B test**: a fair test on real viewers, split at random into two arms. Split viewers, not pages, by a fixed hash of the viewer id, so Leena meets one version all the way through. One arm gets the new design, and an equal arm keeps today's, {{arm_pct}} of viewers each. Each test mixes its own name into the hash, so the same viewers aren't in every test.

Split by page, and whether she comes back on Friday can't be credited to Monday's page or Tuesday's. Switching everyone and comparing with last month is worse: a big new season or a holiday moves viewing more than any ranker.

{{figure: two-arms@split}}

Run it {{test_days}}, two whole weeks, since weekends differ and anything new excites people for a few days. Judge on qualified viewing hours per viewer, and the share who come back within a week.

Beside them stand the things that must not get worse: how fast the page arrives, thumbs-down, and how many genres each viewer plays from. Both arms shuffle the same share of pages.

Is it big enough? Each arm holds about {{arm_viewers}}. With {{return_pct}} coming back within a week, the smallest change we'd notice is {{return_mde}}.

Hours per viewer spread far wider, since a few viewers watch all day. So a change in hours must be larger, in proportion, to show.

{{figure: two-arms}}

New viewers are only {{new_viewer_pct}}, {{new_arm_viewers}} an arm. For them it's {{new_mde}}, if they came back as often as everyone else. They come back less often, which makes it wider still. So a design that costs new viewers a point can pass unseen.

A change aimed at them gets arms of its own, sized for them.

The cost is two weeks for each idea, and most ideas don't win. That's why the cheaper gate comes first.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Leena opens the app at 20:40.

{{figure: flow-page}}

Then her play of "Salt Road" becomes a training row.

{{figure: flow-play}}

Each night, the day's rows make the next ranker.

{{figure: flow-night}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the page, not on one model. Cover what is built ahead and what at request, how rows are valued and placed, and what the logs can't tell you. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the page of rows, the goal and its measures, the deadline |
| 10 | Steps 1 to 3: the regional page, the label, signals saved at the page |
| 10 | Steps 4 and 5: rows built ahead, the top rescored at request |
| 10 | Steps 6 to 8: row values, real chances, the page builder |
| 10 | Steps 9 to 11: the shuffle, the gate on shuffled pages, the live test |

Say early that a row's place drives its plays, even if you only fix it near the end.

Expect a push on a launch that everyone opens at once, on a new viewer, on a part that is down, or on a page that narrows a viewer's taste. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the region's rows, and let Leena's evening break each design in turn.

1. Nothing trained: the region's rows, also the fallback and the new viewer's page.
2. Three plays that look the same: a qualified play, credited to its row and place.
3. Signals read the next morning: save what the page saw, and join the label to it.
4. Too many scores for one page: sources and a light model build rows ahead.
5. Rows hours old: rescore the top at request, with her last plays.
6. Rows in the regional order: value each row by the plays it should bring.
7. Sums too large: undo the sampling, so chances are real.
8. One title in three rows: a builder places rows together.
9. A row that only ever sat sixth: shuffle a few pages.
10. A win that belongs to today's ranker: judge on the shuffled pages.
11. A gain over a week: split viewers for two weeks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-part}

The {{page_budget}} is shared out. The two reads start together, each with a short limit. The ranker's work for a page is {{serve_core_ms}}, and the builder's is less. What's left covers the network and a slow moment.

{{figure: fallbacks}}

Each part has a fallback, and none of them is an empty page:

- The feature store is late: her stored rows are used without repair. The app itself remembers what she just finished, and hides it.
- The ranker is down: the stored order, from the light model.
- The row store is down: the region's rows, as in step 1.
- The page builder is down: rows in value order, with repeats removed in one pass.

The page record says which fallback ran, so these pages are left out of judging rankers. After a restart, the page server reloads the title signals before it takes traffic. Stored rows and saved pages live in their stores, so a restart loses nothing.

### A season everyone opens at once {#launch-night}

A long-awaited season is added at noon, and millions open the app within minutes. Their rows were rebuilt that morning, before it existed.

{{figure: noon-rush}}

It reaches pages through the repair at request, not a rebuild. Sources that take it, such as New releases and "Because you watched", get it on the next page. The title signals in memory update every minute, so its first hour of plays counts at once.

The ranker's load follows pages, not titles, so it grows with the rush but not with the season. For a launch we know about, the builder can rebuild ahead for viewers likely to open, so the repair has less to do.

### A viewer with no history {#first-visit}

A new viewer starts on the regional rows, spread over many genres. A few tastes picked at sign-up choose which genre rows lead. They have no stored rows yet, so their first plays reach the feature store and start a row builder run for them. That run is quick, so their second page already differs from the first.

Every test judges new viewers apart, since a change that helps the rest can quietly hurt them.

### When the page narrows her taste {#narrowing}

Rows she plays from fill her next page, and rows she doesn't sink. Over months, the genres she plays from can narrow, as {{fig:narrow}} shows.

{{figure: narrow}}

Most of the {{stored_entries}} stored for her never come into view, so they never get a row in training either. Genres played per viewer is already a guardrail in every test.

To learn about titles she never sees, draw one by lot on a small share of pages. It takes one place in a row, from among her stored titles. The page record saves the chance that title had of being drawn. Training weights its row by one over that chance, so a title seldom drawn still counts in full.

It costs a slightly worse row on those pages, and the share stays small and owned.

### More than one guess per title {#more-than-plays}

A qualified play is one guess. The ranker can also guess the share of a title she'll watch, and the chance of a thumbs-down.

A share must be scaled to run from nought to one before it's added to a chance, or the larger one swamps the other. The weights that mix them are set by tests on real viewers. One model with several outputs costs little more than one.

### The column inside a row {#sideways}

The first column is looked at far more than the sixth. The row shuffle can't measure that, because the ranker still picks the columns. So on a small share of pages, shuffle the first few columns too, and save that it was drawn. Artwork moves plays as well, but it's chosen elsewhere, so we leave it out.

### Rebuilding fewer rows {#rebuild-cost}

The builder needs at most {{light_cores}}. Rebuilding only viewers with new plays, or likely to open soon, cuts that a lot. The row store holds {{stored_entries}} for each viewer.

A new light model and the rows it built go live together, so stored rows never mix two models. A rebuild that fails keeps the last rows, and they say how old they are.

### Noticing a slow decline before labels {#slow-decline}

Each day, watch what needs no label. That's the share of pages served from a fallback, signals that went missing, and the spread of scores. Add the plays predicted against the plays that came, and genres per viewer.

The daily check of saved against reworked signals catches a change in how we count. If the nightly training fails, yesterday's ranker stays live, and an alarm tells its owner.
