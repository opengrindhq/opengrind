## The question {#question}

Design a system that helps radiologists spot signs of disease on chest X-rays. It marks suspicious areas for a doctor to look at, and moves scans that may hold an urgent finding up the list. A missed finding can harm a patient, and every scan is private health data.

{{figure: question}}

We'll follow two scans at one hospital, Eastbrook, one of {{hospitals}} in a group.

On a Tuesday in March, Marco, 27, tall and thin, has a chest X-ray at 08:40. His family doctor sent him for a cough and a week of breathlessness, marked routine, and he goes home.

His scan waits 31st in the list, and is read at 11:10 as clear.

On Thursday he's back in the emergency department. His right lung is half collapsed, and a tube is put in to let the air out. His first scan had a thin line at the top of the right lung: a small collapse that nobody had treated yet.

That Tuesday morning, Mrs Hart, 80, on ward 4, had her daily X-ray. A tube went in on Monday for a collapsed lung. A small collapse is left, and some fluid.

Keep asking two things of every design. Would it have moved Marco's scan up? And if it didn't, would we even know?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the tool do for the radiologist? | It marks suspected findings on the scan, and moves scans that may hold an urgent one up the list of scans waiting to be read. A radiologist, the reader, still reads every scan and writes the report. It never diagnoses. |
| Which findings? | A short fixed list: a collapsed lung, fluid round the lung, pneumonia, a nodule, an enlarged heart and a broken rib. A collapsed lung that nobody has treated yet is the urgent one. |
| How many scans, and how fast? | {{hospitals}}, each taking about {{scans_per_site_day}}. A mark must be on the list within {{flag_seconds}} of the scan arriving. |
| Where may scans go? | Scans stay inside each hospital. De-identified copies, with the name and every identifying field taken off, may leave for labelling and training. They go to one store the group runs, under an agreement with each hospital. |
| What labels exist? | Every scan has the report its reader wrote. A panel of chest specialists can read about {{panel_scans_day}}, counting two specialists on each and a third where they disagree. A later result, such as a CT or a second X-ray, exists for a few scans. |
| How are scans read today? | In arrival order, with scans the referring doctor marked urgent first. |
| Can we try it on patients? | The hospitals' review board approves any change to care. Running it without showing anything, a trial with readers, and starting one hospital at a time are allowed. |

So we build a tool that marks suspected findings on every chest X-ray, and moves scans with an urgent one up the list before anyone reads them. It learns from labels that specialists have checked, not only from reports.

It must work at hospitals it never trained on, with every scanner make among them, before readers rely on it. Scans stay inside each hospital, and only de-identified copies leave. And we must notice when the tool stops working.

What does doing well mean? Fewer untreated collapsed lungs read late or missed, at a load of wrong marks that readers accept. {{fig:goal}} splits that into what we measure.

{{figure: goal}}

Accuracy is no measure here. Marking nothing is right for every scan but one in {{one_in_untreated}}.

Two promises sit beside the goal. A mark arrives within {{flag_seconds}}, and the old order comes back whenever the tool is down. And results are given for each finding, each hospital and each scanner make, each with how sure it is, never as one average.

We leave out diagnosis, treatment advice and writing the report. The scanners, the hospital's image archive and billing are someone else's. So are other kinds of scan, such as CT.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{total_scans_day}} across the group.** That's few for a computer. One box in each hospital scores them all, so speed isn't the hard part. Labels and proof are.

**{{untreated_site_day}} at one hospital.** That's the urgent finding, an untreated collapsed lung. Every test of it is counted in hundreds of cases, and one hospital alone proves little.

**{{panel_scans_day}} for the specialists.** Their time is the scarce budget, as {{fig:rare}} shows. Which scans they read is a design choice, with its own bias.

{{figure: rare}}

**{{flag_seconds}} to mark a scan.** The mark must be on the list before a reader opens the scan. One pass of one network does it.

{{all-numbers}}

## Step 1: Read scans in arrival order, urgent marks first {#arrival-order}

Eastbrook wants a better order for its scans, and nothing is trained yet. Before any model, we need the order the tool must beat. It's also the order to fall back to when the tool is down.

> Think first: Scans arrive all morning and nothing is trained yet. In what order are they read, and what happens to Marco's scan?

Start from the **worklist**: the list of scans waiting to be read, in the order they will be read. Scans the referring doctor marked urgent go first. The rest go in the order they arrived.

{{figure: morning-list@arrival}}

Tuesday at Eastbrook: Mrs Hart's ward scan arrives at 07:55, early. Marco's routine scan arrives later, and it's 31st in the list.

{{figure: morning-list}}

A reader reaches it at 11:10, two and a half hours later, and sees nothing. Marco went home after the scan. On Thursday he's back with half a lung collapsed.

This order needs no training, and every reader trusts it. It stays to the end of the design. It's the order every model must beat in a trial, and the order readers get when the tool is down.

Its weak point is the urgent mark. It's a guess made before anyone saw the image, and Marco's doctor had no reason to make it: Marco had a cough. Asking doctors to mark more scans urgent doesn't help. Once half the list is urgent, the mark means nothing.

Whatever we build, a radiologist still reads every scan. The tool can't let a scan skip its reader. It can only help one be read sooner, or looked at twice.

Nothing here gives a tired reader a second look. A model that reads the image could move Marco's scan up, and point at the line. To learn, it needs scans whose answers are known.

## Step 2: Take labels from the written reports {#report-labels}

A model learns from scans whose findings are known. The hospitals' archives hold millions of scans, each with a report. Nobody has turned those reports into answers yet.

> Think first: The archive holds millions of scans with reports. What label does each finding get?

| Option | Verdict |
|---|---|
| Specialists read every archived scan | Breaks: one day of the group's scans would take the panel {{panel_days_per_day}} |
| Use only scans with a later result, such as a CT | Breaks: few scans get one, and mostly those that already looked suspicious |
| Read the label out of each report | Our pick |

A small text model reads each report, and marks every finding present, absent or unsure. That gives a label, the answer a model learns from, for every scan in the archive. It's free, and it's there at once.

The text model runs inside each hospital, so no report leaves. An unsure finding is left out of training for that finding.

{{figure: two-reports@text}}

Mrs Hart's report gives collapsed lung present, fluid present, and the other four absent. Marco's says "No acute finding", so every finding comes out absent. Yet his lung had started to collapse.

{{figure: two-reports}}

In the archive, his scan would teach a model that a line like his is normal. That's **label noise**: wrong answers among the labels a model learns from.

It comes from two places. A report is one reader's view, written in a hurry, so a reader's miss becomes "absent", and a hedge such as "cannot exclude" becomes a guess. The text model adds errors of its own, so a sample of its marks is checked against the reports by hand.

A model trained on these labels learns the readers' habits along with the findings. Why use them at all? A form of findings filled in from now on would give cleaner labels in a year. But the archive is what we can train on now, and a form is still one hurried reader.

So we have millions of labels, some of them wrong. Now something has to read the images.

## Step 3: Train one network for every finding {#one-network}

The labels exist. Something must now read Mrs Hart's image and Marco's, and say which findings each holds, and where.

> Think first: Mrs Hart's scan holds a collapsed lung and fluid. What should the model output, and how do we score it?

We train one convolutional network, a kind of model built to read images. It starts from one already trained on everyday photos, and is fine-tuned on the report labels: trained a little further, so it learns chest X-rays.

It has an output for each finding, a score from 0 to 1, high for yes. Each is its own yes or no, because one scan can hold several. Mrs Hart's holds two. A single "normal or not" won't do: the list must know which finding is urgent.

{{figure: six-scores@network}}

The network also gives a map: how much each part of the image drove each score. The reading screen draws it as an outline. A box inside each hospital runs the network once for every scan.

{{figure: six-scores}}

Mrs Hart scores 0.93 for a collapsed lung, and 0.81 for fluid.

Marco's collapsed lung scores 0.04.

Where does training run? It needs millions of scans and far more computing than a scoring box. So each training hospital sends de-identified copies of its archived scans, with their labels, to one training store the group runs. Only the trained model comes back.

The price is millions of chest X-rays in one place. Access to the store is tight and logged, and a hospital that won't sign can only be tested on. Training inside every hospital is the other road, and Go deeper weighs it.

How do we judge it? Not by accuracy over all scans. A model that never marks a collapsed lung is wrong on one scan in {{one_in_untreated}}, and useless. We ask for its **sensitivity**: of the scans that really hold a finding, the share it marks.

On a random fifth of the report-labelled scans, kept out of training, it marks {{first_random_pct}} of collapsed lungs.

Why not a separate model for each finding? That works, but it's six models to train, ship and test, and none shares what the others learn about lungs. One network has its own cost: a change for one finding means testing all six again.

Its scores are not chances. Its map shows where it looked, not the finding's edge. And is a random fifth of the same hospitals' scans a fair test of a model that will meet new ones?

## Step 4: Hold whole hospitals out of training {#unseen-hospitals}

Mrs Hart had an X-ray on four mornings in a row. Split at random, some land in training and some in the test. So the test asks about a patient, a ward and a scanner the model has already seen.

{{figure: two-splits@random}}

> Think first: The model will be used at hospitals it never trained on. Where should the test scans come from?

| Option | Verdict |
|---|---|
| A random fifth of the scans | Breaks: Mrs Hart and her scanner sit on both sides, so the test measures memory |
| Split by patient | Works at a cost: no patient is on both sides, but every hospital's scanners and habits still are |
| The latest month from every hospital | Works at a cost: it tests a later month, not a new hospital, and the model knows every scanner in it |
| Hold out whole hospitals | Our pick |

So we split by hospital. Of the {{hospitals}}, {{held_out_sites}} give no scan to training, Eastbrook among them. They're chosen so that every scanner make, portable units and room scanners, wards and clinics are among them.

{{figure: two-splits}}

Their scans are the test, and every result is given hospital by hospital. That's **external validation**: a test on hospitals the model never trained on, which is how it will meet the next one.

The same first model, on the held-out hospitals with their report labels, marks {{first_report_pct}} of collapsed lungs, not {{first_random_pct}}. Most of the gap is what the random split hid. Some is the new hospitals' own mix of patients and report styles.

The held-out hospitals teach the model nothing until they rotate into training. And the test's labels are still reports.

Marco's scan is now in the test, and its report says clear. A model that marks it would be counted wrong.

## Step 5: Let specialists decide what a scan shows {#specialists}

Score the test against reports, and a model that marks Marco's line is wrong. A model that misses whatever readers miss looks perfect.

> Think first: Marco's report says clear, and his X-ray two days later shows a collapse. What does the test count his first scan as, and who decides?

A panel of chest specialists reads de-identified copies of the test scans. Each specialist reads blind: alone, without the report, the model's scores or another's call. Each marks every finding and draws its outline.

{{figure: three-readers@two}}

Two read every scan. On Marco's, specialist A draws a line at the top of the right lung, and specialist B sees nothing. A third settles any finding they disagree on.

{{figure: three-readers}}

Specialist C agrees with A. So the collapsed lung is present, two of three. On Mrs Hart's scan, all agree.

The label is the majority, and the split is kept: two of three is a harder case than three of three. This is the **reference standard**: the answer we agree to score against. Reports still train the model.

Why not one specialist per scan? It halves the time, but on Marco's scan specialist B alone would have said clear. And the panel never sees the report. Specialists lean on it, and Marco's line would be missed a second time.

Specialist time is the price. The panel reads about {{panel_scans_day}}, counting both specialists and the third. Specialists share blind spots too, and a later result checks them where one exists.

An untreated collapsed lung is in one of every {{one_in_untreated}}, and the panel reads a few hundred scans a day. Which ones should it read?

## Step 6: Choose which scans the specialists read {#which-scans}

Drawn at random, the panel's {{panel_scans_day}} hold an untreated collapsed lung less than once a day. A random test as sure as the one this step builds would take {{random_days}}. That's most of a year of the panel's time.

> Think first: Untreated collapsed lungs are one in every {{one_in_untreated}}. Which scans should the panel read, so the test has enough of them and still counts right?

| Option | Verdict |
|---|---|
| Read scans at random | Breaks: the test would take {{random_days}} |
| Read only scans with a later result | Breaks: they exist where someone already suspected, or where the patient came back worse, like Marco |
| Read every scan that the report or the model calls positive | Breaks: what readers and the model both missed is never read, and that's what the tool is for |
| Three groups, each with its read rate saved | Our pick |

The second option's trap has a name, **verification bias**: answers that exist only where the old process already looked. A patient like Marco who never came back has no later result. A test built from later results never holds them.

So the test is {{window_days}} of the held-out hospitals' scans, read in three groups, as {{fig:three-groups}} shows. Each group has its own read rate: the share of its scans the panel reads. The rate is saved with each scan read.

{{figure: three-groups@groups}}

1. Every scan whose report or a later result names a collapsed lung. Every one is read.
2. Scans whose order says breathless, chest pain or after a procedure, read at {{breathless_chance_pct}}.
3. Every other scan, read at {{random_chance_pct}}.

A scan read from the second group stands for ten: itself, and nine like it that nobody read. One read from the third group stands for a hundred. Counting each scan read this way is called weighting, and the test then counts as if every held-out scan were read.

{{figure: three-groups}}

Marco's scan is in the first group: his later X-ray exists because he came back. Now take a patient like him whose small collapse healed alone, and who never came back. Their order said breathless, so their scan is in the second group. It's read once in ten such scans, and if read it counts for ten.

Is the test big enough? It holds about {{test_untreated}} untreated collapsed lungs. But the few read at one in ten or one in a hundred each count for many, so one of them moves a rate as much as many light ones.

So the test is only as sure as {{test_effective}} read at random. A rate on it is sure to about {{test_interval_pts}}.

"Sure to about" means this from here on: the true rate lies within that many points of the one we measure, 95 times in 100.

The cases the tool is for are readers' misses, and the test holds about {{test_missed}}. Most are patients who came back, like Marco.

A miss that healed alone is read only at one in ten or one in a hundred, so only a handful are in the test. So the test says only roughly how the model does on them. Step 9 measures what readers do with the tool.

Reading the whole test takes the panel {{panel_days}}, spread over the weeks the window's scans arrive.

Why not fill the test with as many positives as we can, and count each once? Most positives we can find come from reports, so they are cases readers found, the easy ones. Sensitivity on them looks better than on the misses the tool is for.

And counted once, the test holds far more collapsed lungs than any hospital. Sensitivity doesn't depend on that mix. But marks a day, and the share of marks that are real, do: they need every clear scan counted at its weight.

The weights have a cost. A scan that counts for a hundred can swing a rate alone. And the first group is the old process's own picks. That's fair only because every group's read rate is saved, so the test knows what each scan stands for.

The test is ready. On it, the first model scores Marco's scan 0.04 and Mrs Hart's 0.93. Why so far apart?

## Step 7: Check the lungs nobody has treated yet {#untreated}

On the panel's test, the first model marks {{first_overall_pct}} of collapsed lungs.

Split by whether a chest tube is already in, it marks {{first_tube_pct}} of treated ones. Of the untreated ones, the only urgent ones, it marks {{first_untreated_pct}}.

> Think first: The model marks most collapsed lungs. Why does it miss Marco's?

Look at where it looked, in {{fig:where-it-looks}}. On Mrs Hart's scan, the first model lit the tube. On Marco's, it lit nothing.

{{figure: where-it-looks@first}}

The model learned the tube. Most collapsed lungs in the reports are on scans like Mrs Hart's, taken after a tube went in, and a tube is easy to see. That's **shortcut learning**: a model using a sign that comes with the label in training, but isn't the finding.

The reports say when a tube is in, so the network gets one more output: tube present. The tube now has an output of its own, and an urgent mark means a collapsed lung with no tube.

So we can score the collapse output on scans with no tube, and weigh those untreated cases more in training. On them there is no tube to lean on, so the output has to learn the line itself.

{{figure: where-it-looks}}

The new model's map on Marco's scan lights the top of the right lung, and scores it 0.31.

Could we drop every tube scan from training instead? Then the model meets tube scans every day without ever having seen one. And it still has to mark their fluid.

So the gate for a new model is the untreated slice, never the overall rate. A slice is the part of the test that shares one trait, here no tube yet. The overall rate hid the only number that mattered.

A slice has to be named before it can be checked, or it stays hidden in the average. So we name them before the test is read: hospital, scanner make, portable or room, ward or clinic, age, sex, body size where it's recorded, and treated or not. Marco, young, tall and thin, is a classic untreated case.

The untreated slice is small, too. And to give the new output real outlines to learn from, the panel also reads the training hospitals' reported untreated cases, about {{load_train_day}}.

Marco's scan now scores 0.31. Where should the urgent mark start?

## Step 8: Set each finding's mark by what a miss costs {#cuts}

The new model scores Marco's scan 0.31. Some line turns a score into an urgent mark, and every line trades misses for wrong marks.

> Think first: Where should the collapsed-lung mark start, and who decides?

A line at a half for every finding is the usual first guess. It fails twice. The scores are not chances, and a missed collapsed lung and a missed nodule have different prices.

So for each finding, we try a few lines on the weighted test and count both sides. One side is untreated collapsed lungs missed in a month across the group. The other is urgent marks a day at one hospital.

{{figure: three-lines@misses}}

{{fig:three-lines}} gives each line's place on the score. The high line misses {{high_misses_month}}, the middle one {{mid_misses_month}}. Each step down catches more, and marks more.

{{figure: three-lines}}

The clinical lead, the senior doctor who owns how the tool is used, sets a price in extra urgent marks. One more untreated collapsed lung caught is worth up to {{accept_marks}}. We lower the line while the next step down buys a catch for less than that.

From the high line to the middle, each extra catch costs {{mid_vs_high_marks}}. From the middle to the low line, it costs {{low_vs_mid_marks}}, past the price. So the line stops at the middle. That's the **operating point**: the line on the score where a scan gets a mark.

The pick holds for any price between those two, so the exact price matters little. And the low line's gain is inside the test's error, so its own price is rough anyway.

Marco's 0.31 is above the middle line, 0.12. His scan goes to the top, with an outline on the line. The high line would have left it unmarked.

A hospital gets about {{mid_flags_site_day}} on average, and only {{mid_real_share_pct}} of them are real.

The line is set once, on the whole test. So a hospital with more ward patients gets more marks. A reader opens each, looks for a few seconds, and moves on.

Each finding has its own price, and only urgent ones move a scan up. A nodule gets an outline and no jump.

The reader sees the finding's name and its outline, never a score. A percentage would look like a chance, and it isn't one: training weighted untreated cases up, and every hospital's mix differs. Readers anchor on a number, too.

The line is then checked hospital by hospital. But one hospital's share of the test is sure only to about {{site_interval_pts}}. So each hospital's result is given with that margin, and the check catches a collapse at one hospital, nothing finer.

Most urgent marks are wrong, a few seconds of a reader's time each. The price is a judgement, and the clinical lead looks at it again every few months.

The model and its lines pass the test. Nobody knows yet what Eastbrook's live scans and readers will do with it.

## Step 9: Prove it at Eastbrook before readers rely on it {#first-hospital}

The test says what the model marks on old, panel-read scans. It can't say whether Eastbrook's live scans reach the box in time and look the same. Nor can it say whether readers with marks miss fewer findings.

> Think first: The model passes the test. What must still happen before Eastbrook's readers see a mark?

Switching it on everywhere skips both questions. Showing marks for half the patients, chosen at random, works at a cost. To count misses in each half, the panel would have to read both halves, far past its day. And the same readers see both halves, so what they learn from the marks spills into the other half.

So we prove it in three stages, as {{fig:eastbrook-weeks}} shows.

{{figure: eastbrook-weeks@silent}}

First, a silent run. For {{silent_days}}, the model scores every Eastbrook scan and shows nothing. Its marks are compared with the reports. An urgent mark on a scan reported clear gets a specialist's look that same day.

In the run, Eastbrook's readers find about {{silent_found}} untreated collapsed lungs. Nobody reads the rest, so those are the only ones known.

The middle line marks {{mid_found_pct}} on the test, so the model should miss about {{silent_misses}} of those. But the line was picked on that same test, so the rate may be a little high. The silent run is the first look at scans the line never saw.

The rule: six or more misses stop the run, and Eastbrook doesn't go live until we know why. If the model is as good as the test says, that happens by bad luck only {{silent_six_pct}} of the time.

A pass shows less than it seems. A model that really marked only {{high_found_pct}}, the high line's share, would still pass {{silent_pass_high_pct}} of the time.

One as poor as the first model, at {{first_untreated_pct}}, would be stopped {{silent_catch_first_pct}} of the time. So a clean run rules out a collapse, such as a scanner the model can't read, and nothing finer. The same-day look adds readers' misses that the model did mark.

{{figure: eastbrook-weeks@readers}}

Then a **reader study**: the same readers on the same scans, once with the tool and once without. A few of Eastbrook's readers each read a few hundred scans from the panel's test twice, weeks apart, in shuffled order. A change between the two reads comes from the marks, at least in a study room.

The scans are picked so the study can speak to misses. It holds {{trial_untreated}} untreated collapsed lungs. All the readers' misses the test holds are among them, about {{test_missed}}, and the rest are cases readers found.

Every reader reads the same cases, so the cases set the study's size. A change in the share readers find is sure only to about {{trial_interval_pts}}. On misses alone, only a very large change would show.

The rule: Eastbrook goes live if readers with marks find at least as many as without. A pass rules out the marks costing readers more than that margin. It can't prove a small gain.

Its scans also hold far more collapsed lungs than a real day, and that makes readers more alert than at work. And counting how often readers agree with the marks proves nothing. Readers who see a mark agree with it more, right or wrong.

{{figure: eastbrook-weeks}}

Then Eastbrook goes live, and the next hospital starts its silent run. Live, the list's own times give minutes from scan to read for every urgent finding, with no panel needed.

The cost is weeks at each hospital before it helps anyone. And the same-day look takes about {{silent_look_day}} of the panel's reads.

Eastbrook is live. In October, its room scanners get a software update.

## Step 10: Notice when a scanner starts to look different {#scanner-update}

After the October update, Eastbrook's room scans come out sharper and darker. Their urgent marks fall from about {{room_flags_day}} to 2. Labels for those scans are weeks away.

> Think first: The urgent marks from Eastbrook's room scanners fall to a quarter overnight. What tells us, and what do readers get meanwhile?

Waiting for the panel to find misses is no answer. Reading one scan in a hundred finds about {{site_random_untreated_month}} of Eastbrook's untreated collapsed lungs. Retraining every month doesn't help either: the new scans have no labels yet, so the next model learns nothing about them.

So we watch what needs no label, as {{fig:marks-a-day}} shows. For each hospital, scanner and software version, a monitor counts the marks a day for each finding. It also watches how the scores spread, and plain image measures such as brightness.

{{figure: marks-a-day}}

A scan's header names its scanner and its software, so a new version starts a check by itself. This is **domain shift**: the images change, so the model meets inputs unlike its training, and it can't tell.

On a usual day, Eastbrook's room scanners give about {{room_flags_day}}. A day at 2 or fewer comes by chance once in {{room_low_every_days}}.

Hundreds of such counts are watched, so some count has a day like that most days.

So the alarm waits for a second low day. Two in a row come by chance once in {{room_two_every_years}} for one count. Across hundreds of counts, that's still a false alarm every few weeks, each a short check.

A count near one a day can't show a drop, so a rare finding's marks are pooled across a hospital's scanners.

When it fires, that scanner's scans go back to the old order, with a note on the list that checks are off for that scanner. A short silent run and the panel then check the line again.

Readers had two days of fewer marks before the alarm, unwarned. So that scanner's breathless and chest-pain scans from those days get a second read.

The alarm says the scans changed, not that the model is wrong. The update may only have removed wrong marks. Someone checks, and that scanner's scans wait in the old order meanwhile.

The tool now meets the scans it knows, every day. But the readers change too.

## Step 11: Keep a share of scans read without the marks {#after-launch}

A year after launch, Eastbrook's readers write "collapsed lung" more often on scans where a mark was shown. Where no mark was shown, they read faster. That could be the tool catching more, or readers following it. Every report is now written by someone who saw the marks, so the reports can't tell which.

> Think first: Every report is now written by a reader who saw the marks. What can still tell us what the model and the readers miss?

Training on the new reports would be a mistake. They follow the marks, so the next model would learn its own opinions, wrong marks included.

{{figure: blind-share@loop}}

So the panel reads a random {{blind_pct}} of all live scans, at every live hospital. It reads them blind to the marks and the report, as before. It's the one yardstick the marks can't touch: it counts the model's misses, and the readers' misses where the model was silent.

{{figure: blind-share}}

Reports written after launch carry a note that the reader saw marks. For a marked finding, they no longer train.

Readers who trust the tool and look less where it's silent show **automation bias**. The draw is where we'd see it. But it holds only {{blind_untreated_month}} untreated collapsed lungs across the group, so a fall there would take years to show.

So we watch every finding the model left unmarked, all kinds together. A quarter's draw holds about {{blind_unmarked_quarter}}.

Against the first quarter after launch, the share readers find is sure to about {{blind_quarter_diff_pts}}. A year against a year, with four times the findings, is sure to about half that.

Why not draw more? The panel's day is full. On a busy day, the next test, the draw, the training reads and a silent run come to {{load_total_day}} of the panel's {{panel_scans_day}}.

That leaves about {{load_spare_day}} for a scanner alarm's checks or a new finding's reads. So the day is tight, and twice the draw wouldn't fit.

The cost is panel time for as long as the tool runs. For the rare finding the answer is slow, and other findings are a stand-in, not proof. A bias present from the first day shows only in the reader study.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, a normal case: Mrs Hart's next daily scan.

{{figure: flow-scan}}

Then, how Marco's scan helps to teach the next model.

{{figure: flow-learn}}

Here's what each store keeps, and which side of the hospital's wall it sits on.

{{figure: stores}}

## In the interview {#interview}

Spend your time on who says what is true, and on proof at new hospitals, not on the network itself. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what the tool does, the urgent finding, where scans may go |
| 9 | Steps 1 to 3: the list today, labels from reports, one network |
| 10 | Steps 4 to 6: new hospitals, the panel, which scans it reads |
| 9 | Steps 7 and 8: the untreated slice, and where the mark starts |
| 12 | Steps 9 to 11: proof at Eastbrook, a scanner update, readers after launch |

Say early that a report is one reader's view, even if you only fix it later.

Expect a push on what leaves the hospital and where training runs, on a scanner make that is rare in training, or on specialists who disagree. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started from the list as it is, and asked of each design: would it move Marco's scan up, and would we know?

1. No model yet: the list in arrival order, with urgent marks first, kept as the fallback.
2. No answers yet: read labels out of the reports, wrong ones and all.
3. Six findings on one image: one network with an output for each, judged by what it finds.
4. A test that remembers: hold whole hospitals out.
5. Reports that missed Marco: a panel reads blind, and the majority is the answer.
6. A rare finding and a small panel: three groups, each with its read rate saved, and each scan weighted.
7. A model that learned the tube: a tube output, and a gate on the untreated slice.
8. Every line trades misses for marks: a price set by the clinical lead.
9. A test can't show live scans or readers: a silent run, then readers with and without marks, each with a rule to pass.
10. A scanner that changes: watch marks a day, and fall back to the old order.
11. Reports written beside the marks: a small share read blind, for as long as the tool runs.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### What runs in the hospital, and what leaves {#inside-hospital}

The box is sized by the morning ward round, not by the day. After the round, {{round_scans}} come in together from the portable units.

The box fetches, prepares and scores one in {{gpu_seconds}}, so the last is marked after {{round_last_seconds}}, inside the limit.

{{figure: round}}

Over a whole day, the box sits idle almost all the time. An idle card in every hospital is the price of keeping scans in.

A copy that leaves loses its header fields, and any text burned into the pixels is found and blanked. A scanner update can stamp text in a new corner, so a hospital's copies stop after one until a checked sample passes. A rare case can still be recognised from the image itself, so copies go only to the panel, under the agreement.

Models arrive signed, and the box loads only a signed one. Only counts leave the hospital for watching, never an image.

Training copies leave only from the training hospitals, each with its labels and never its report. The training store is the group's own, and every access is logged.

Training inside each hospital, called federated training, sends out only what each hospital's copy of the model learned. It keeps even de-identified copies in. But it needs training hardware at every hospital, it's slow to debug, and nobody can look at a scan whose label seems wrong. We'd use it for a hospital that won't let copies leave.

### When the tool is down or late {#tool-down}

If the box is down, the list falls back to arrival order and the doctor's urgent mark, and says so.

{{figure: fallback}}

A scan not scored within {{flag_seconds}} shows "not checked", never "nothing found". The reader knows to look as they always did. After a restart, the box scores what it missed, oldest first.

The old model stays loaded beside the new one. If the new one misbehaves, switching back takes a moment and no download.

### When specialists disagree {#disagreement}

Each specialist's call is kept, not only the majority. Training can learn from the share who said yes, so a two-of-three case teaches a softer answer than a sure one.

Each finding has a short written guide, such as how small a collapse still counts. We track how often readers agree, finding by finding. Where agreement is low, the guide needs work before the model does.

The test keeps the two-of-three cases as their own slice. Where a later result exists, it shows the panel's own blind spots.

### Is the outline in the right place? {#outlines}

The map shows what drove the score, not where the finding's edge is. On Mrs Hart's scan, the first model lit the tube.

So outlines are checked against the ones the panel drew. An outline far from any drawn one is hidden from the reader, and counted, because a wrong place teaches readers to ignore the outlines.

### If the screen showed a chance {#chances}

The score isn't a chance. Training weighted untreated cases up, and each hospital has its own mix of wards and clinics.

It could be fitted into one, hospital by hospital, on the panel's weighted reads. But a shown number pulls a reader towards it, and the list needs a line, not a chance. So we fit it only for our own reports, and never show it.

### Adding a finding, a hospital or a scanner {#new-finding}

A new finding gets its own groups of panel reads, its own price and line, and the full trial. A new hospital starts with a silent run, like Eastbrook.

A new scanner make that is rare in training stays on the old order at that hospital until its own slice passes. A few cases from it prove nothing, so the pooled result never stands in for it.

In most places the tool is a regulated medical device. So each approved model is locked. A new version passes the same gates, and a written change plan says which changes need approval again.

Readers often compare a scan with the patient's last one. A later model could take the earlier scan as a second input, but it needs the two lined up, and its own test.
