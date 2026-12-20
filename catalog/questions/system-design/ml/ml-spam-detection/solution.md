## The question {#question}

Design the spam filter of an email service. Each arriving message goes to the inbox or the spam folder before it is delivered. The filter should keep spam out of inboxes, lose almost no real mail, and keep up with senders who change their tricks every day.

{{figure: question}}

We'll follow two messages. Priya has a mailbox with us. On Tuesday morning a gift-card campaign reaches her: "You've been selected, claim your card", with a link. Two million copies go out that day, to strangers.

On Thursday a recruiter called Omar writes to her for the first time. Priya applied to his startup, and he writes: "Interview on Friday: pick a slot by tomorrow", with a booking link. The startup's domain is three weeks old.

Both are new senders, both have a link, and both ask her to act fast. One is spam, and one is a job. Priya never opens her spam folder, so if the invite lands there, she misses the interview, and nobody ever tells us.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go down if this works? | Spam seen in the inbox, as long as real mail isn't lost. One lost real message is far worse than one spam message in the inbox. |
| Where does the filter run, and what does it return? | When a message arrives, before delivery. It returns the inbox or the spam folder. The sending server waits about {{delivery_budget}}. |
| How much mail, and how much of it is spam? | About {{mailboxes}}, each getting about {{inbound_per_mailbox}}. The busiest hour is {{peak_factor}} the average. About {{spam_pct}} is spam. |
| How much real mail may we lose? | About {{lost_limit_pct}} of real mail may end up in the spam folder. Above that, the product team steps in. |
| What do readers tell us? | They click "spam" on mail in the inbox, and "not spam" in the spam folder. About {{report_pct}} of delivered messages get a click either way. |
| Can people judge mail by hand? | Reviewers judge about {{audit_per_day}}, from mailboxes whose owners agreed to it. |
| What exists today? | A list of domains known to send spam, checks that a server may send for its domain, and a few rules people wrote. |
| Can we test on real mailboxes? | Yes, on a share of mailboxes. |

So we build a filter that picks a folder for each message in time, and learns from what readers do afterwards. It has to keep up with spammers who move every day, and replace its own model safely.

What does doing well mean? Not being right as often as possible. That counts a gift card in the inbox and Omar's lost invite as the same mistake. We count two things apart: spam that reaches inboxes, and real mail that lands in spam folders, which must stay under the limit, as {{fig:goal}} shows.

{{figure: goal}}

Two promises sit beside that. A folder comes in time, even when part of the filter is slow. And a message moved by mistake can be found in the spam folder, where moving it back teaches the filter.

We leave out refusing connections from bad servers before a message arrives, spam that our own users send, virus scanning, and the mail app itself.

## The numbers that matter {#numbers}

Six numbers shape this design.

**{{peak_qps}} at the busiest hour.** A model that reads every word of every message costs real machines at this rate. So the costly reading goes only where cheap signals can't decide.

**{{spam_pct}} of mail is spam.** Spam isn't rare, so examples of it are easy to find. What goes wrong is who tells us which mail is spam.

**{{allowed_lost_per_day}} of real mail may be lost each day.** It's a tiny share, and still a count someone must keep. Where the filter draws its line depends on it.

**{{reports_per_day}} from readers.** Plenty of verdicts, from people who are sometimes wrong, and sometimes the spammer.

**{{audit_per_day}} by reviewers.** Too few to teach a model, but enough to count lost mail, if they look where it is.

**{{delivery_budget}} to pick a folder.** A model that reads text fits in that time. What it costs is machines, not waiting.

{{all-numbers}}

## Step 1: Stop known senders with a blocklist {#blocklist}

The gift-card campaign starts on Monday, and every copy needs a folder within {{delivery_budget}}. Nothing has been trained. No decision was ever saved with what the filter saw, so there's nothing to train on yet.

> Think first: Nothing has been trained yet. What can sort Tuesday's mail today?

Start with what the mail team already has. The filter sits at the gateway, the server where mail from outside arrives. It checks that the sending server may send for its domain.

Then it looks the domain up in a **blocklist**: a list of domains known to send spam, kept by people. And it runs a few rules people wrote.

A match goes to the spam folder, and anything else reaches the inbox. It needs no training, and anyone can read why a message moved.

{{figure: two-mornings@monday}}

On Monday the campaign's domain is on the list, so every copy is moved. On Tuesday at 09:00 the same text arrives from a domain registered on Monday. It isn't listed, and its server checks pass, because the spammer set them up properly. By 18:00 two million copies have reached inboxes, Priya's among them.

{{figure: two-mornings}}

Omar's domain isn't listed either, so on Thursday his invite reaches the inbox.

Could a rule stop it? "Move mail from domains under a month old" would. On Thursday it would also move Omar's invite, from a domain three weeks old, and the mail of every small business that just started. A rule sees one sign at a time.

The list stays to the end of this design, for two jobs. It answers when a model is down, and it's the bar every model must beat.

But it learns only when a person adds a domain, and a new domain costs the spammer almost nothing. Meanwhile two million readers saw the campaign, and some of them clicked "spam". Nothing learns from those clicks.

## Step 2: Learn from what readers report {#reports}

By Friday, 8,000 readers have clicked "spam" on Tuesday's copies, Priya among them. That is a verdict on the campaign, and the blocklist ignores it.

> Think first: Readers clicked "spam" on 8,000 copies. How do clicks become rows a model learns from?

Turn clicks into a **label**: the answer a model learns from, here spam or not spam. Spam means mail this reader didn't ask for: bulk, deceptive or harmful.

- A copy reported as spam is a yes.
- A message replied to, or moved back from the spam folder, is a no.
- A small random share of delivered mail that nobody clicked, {{weak_neg_pct}}, is kept as a weak no, at a low weight.

Most mail gets no click and no reply, so for it that last row is the only sign that it's fine. We keep a random share, not all of it, because silence says little about any one message.

When does a message get its label? Not when the first click comes. Reports on a campaign keep arriving for days, so a copy with no report on Tuesday evening may have one by Thursday.

Label it real on Tuesday, and every campaign's newest copies are taught as real. So every message waits {{label_wait_days}}, and gets its label then.

{{figure: three-days@clicks}}

Readers give us {{reports_per_day}}, so there's plenty to learn from. The filter now saves each decision with the message id, and the clicks join it by that id once the wait is over.

{{figure: three-days}}

The model is boosted trees: many small decision trees whose answers add up to one score. The score runs from 0 to 1, and higher means more likely spam. The trees score a message in a couple of milliseconds.

They read signals about the sender and the copies: the domain's age, its server checks, and how many copies of the same text arrived in the last hour. Others come from the reader and the message: whether she has written to this sender before, how old its links' sites are, and what file is attached.

Tuesday's reported copies become yes rows on Friday. The trees learn that a day-old domain sending near-identical copies to strangers is spam, and the campaign's next wave goes to the spam folder. Omar's invite has a new domain too, but it's one copy, sent to one person, and it reaches the inbox.

All this has a price. Labels are three days late. Of two million copies, 8,000 were reported, and each report labels only its own copy. And every click counts the same, whoever made it.

## Step 3: Weigh each click by who made it {#votes}

The next wave sits in spam folders. Real readers never look there, but 300 accounts made last week do, and they click "not spam". Nobody reports the wave, so counted one click each, it's labelled real, and the next model delivers it.

{{figure: campaign-votes@counted}}

> Think first: 300 accounts say the wave is fine, and nobody says it isn't. What is its label?

The spammer made those accounts to vote. That's **label noise**: labels that are sometimes wrong, by mistake or on purpose. Here it's on purpose.

| Option | Verdict |
|---|---|
| One click, one label | Breaks: 300 planted clicks and no reports make the wave real |
| Ignore "not spam" clicks | Breaks: a real message moved by mistake never gets a label, and a rescue is our only sign of one |
| Weighted votes, counted once per reader, for the whole campaign | Our pick |

So treat a click as a vote, and weigh it by who cast it. First, votes are counted for the whole campaign, not copy by copy. Copies are grouped by a fingerprint of their text, a short code that near-identical copies share, so one campaign gets one label.

Reviewers settle some campaigns by reading one copy, and their verdict covers every copy. That lets us check readers. A reader's weight is how often their past clicks agreed with settled verdicts. The reviewer never saw that reader's copy, only another copy of the same campaign, and that is enough to check the click.

A new account has no history, so it starts near zero. Each reader votes once, and only on mail they received. A campaign with too little weight either way stays unlabelled, rather than guessed.

{{figure: campaign-votes}}

The week-old accounts weigh almost nothing, so the wave stays unlabelled. Tuesday's reports came from readers with years of clicks that agreed with settled verdicts.

Clicks are right about {{report_right_pct}} of the time, so one in five is wrong. But so many trusted voters outweigh the rest. The whole campaign is labelled spam, its silent copies too. A silent copy kept as a weak no takes the campaign's label instead.

Who keeps the weights? A daily job, from the clicks and the settled verdicts. They live in a small table, one row per reader.

The cost: trust is slow to earn, so labels from new readers count for little. And a patient spammer can earn trust; Go deeper says how it is capped. Some readers also report newsletters they signed up for, and reviewers settle those.

The labels are honest now. But the model trained on them still lets the first hour of each new campaign through.

## Step 4: Keep the counts the filter saw {#served-values}

A new campaign starts at 09:00, and its first hour reaches inboxes. Offline, the model caught nearly every copy of Tuesday's campaign. Live, it misses the first copies of every new one.

> Think first: Tuesday's first copy is labelled on Friday. Which sender counts go into its row?

Look at that first copy. At 09:01 its domain had sent 3,000 copies and drawn no reports.

On Friday, when the label is ready, the training job looked the domain up: two million sent, and thousands of reports. Those reports are the copy's own label, so the row would hold its own answer, as {{fig:two-lookups}} shows.

{{figure: two-lookups@friday}}

So the model learned "millions of copies and thousands of reports means spam". On the next campaign, at 09:01, it sees thousands of copies and no reports, and lets them through. Training no longer matches the live filter.

That gap has a name, **training-serving skew**: training on values that differ from what the live filter saw. It's easy to miss, because nothing fails. The model is only worse than its tests say.

The fix is to train on what the filter knew when it decided. The counts come from a small, fast store of recent sender activity, a cache: copies by fingerprint this hour, the domain's age, trusted reports so far. The filter saves the values it used under the message id. A read that came back too late is marked missing, as Go deeper explains. When the label comes, it joins those saved values.

{{figure: two-lookups}}

The way a count is made can change, too. Someone changes what "this hour" means, and the saved rows still use the old meaning. So each day a job takes a sample of yesterday's decisions and works their counts out again from the raw mail log. Where a count differs from the saved one, its meaning has changed, and someone looks before old and new rows are mixed in training.

The cost is a record for every message while its label waits, {{record_store_bytes}} in all. We keep every message's record, not a sample, because a campaign's label reaches its silent copies too, and any of them may become a row. And a new signal must be saved for days before any model can learn from it.

The model reads signals about the sender and the copies. A campaign that changes every copy, and every domain, leaves those signals nothing to grip.

## Step 5: Read the words of the doubtful ones {#read-words}

Next week the campaign comes back from 400 domains made that day, 5,000 copies each, and every copy is worded differently. No two copies match, and each domain is small. To the trees, each copy looks like Omar's invite: a new domain, a link.

> Think first: Every copy is worded differently and sent from a new domain. What can still tell them apart from Omar's invite?

The words can. "Claim your card", "your reward is waiting" and "a gift for you" say the same thing. A text model reads a message for its meaning, so those land close together, and far from an interview invite. It learns from the same weighted labels as the trees, and gives the same kind of score, from 0 to 1.

Where should it run?

| Option | Verdict |
|---|---|
| The trees alone, retrained more often | Breaks: they never see the words, and the reworded copies give them nothing new to learn |
| The text model on every message | Works at a cost: {{all_heavy_cores}} at the busiest hour, more than twice what two passes need |
| The trees first, the text model on what they can't settle | Our pick |

Here's the sum. At {{peak_qps}}, reading every message takes {{all_heavy_cores}}. That's a price, not a wall: a few hundred machines. But most mail doesn't need it.

{{figure: two-passes@all-text}}

So the trees go first, as a cheap pass. They settle the mail they're sure of, such as well-known senders, listed domains and newsletters people opened for years. That's three messages in five. Only the other {{heavy_share_pct}} goes to the text model, and the two together need {{staged_cores}}, plus spare machines for a failed data centre.

{{figure: two-passes}}

This is a **cascade**: a cheap model first, and a costly one only on what it can't settle. Where the text model reads a message, its score is the one we use. It has the trees' signals too, so it knows the domain is new.

The reworded copies read as one offer, and they score high. Omar's invite reads as an invite with a deadline and a link, and scores 0.7.

The reworded wave also needs a label, and its copies share no fingerprint. So the campaign vote of step 3 also groups copies by where their links lead, and by copies the text model reads as the same. Reports on some copies then label the whole wave, as before.

The cost is two models to keep in step. And a message the trees settle wrongly is never read, so the trees settle only when they're very sure. Reviewers check a small sample of what they settle, so the share they settle is measured, not assumed.

Omar's invite scores 0.7. Is that spam? Where does the line go?

## Step 6: Set the cut by the mail we may lose {#cut}

The cut is the score above which a message goes to the spam folder. A cut at a half, where the most messages land in the right folder, moves Omar's invite. Priya never opens her spam folder, so she misses the interview, and nobody hears about it.

> Think first: Omar's invite scores 0.7. Inbox or spam folder, and who decides?

Mail from people Priya has written to never meets the cut: it stays in the inbox, as Go deeper explains. Omar is new to her, so his invite depends on where the cut sits.

First, the score has to mean something. We fit it on a later week of labelled mail, so that of messages scored 0.7, about seven in ten were spam. Steps 7 and 8 show where those labels come from. Then a score is a chance.

Now the two mistakes. Spam in the inbox is a nuisance. A real message in the spam folder can be a missed job, a lost receipt or a locked account. That second mistake is a **false positive**: a real message moved to the spam folder.

Take ten messages scored like Omar's: seven spam, three real. A cut at a half moves all ten. It's right seven times, and three real messages are lost. Being right most often treats each of those three as no worse than one gift card in an inbox.

{{figure: ten-messages@half}}

So the cut is the lowest one that keeps lost real mail under the limit: {{lost_limit_pct}} of real mail, or {{allowed_lost_per_day}}. That's one real message in a hundred thousand. So the cut rises until almost nothing above it is real. It ends far above 0.7, where nearly every message is spam.

{{figure: ten-messages}}

Omar's invite now reaches the inbox, and so do the seven like it that were spam. That's the trade, and the limit says how far to take it.

The cut is a policy, kept apart from the model. The trust team owns it, and changes it without retraining anything.

The cost is more spam in inboxes. The fit leans on labels from delivered mail, and those are few just above the cut. And we can only set the cut if we can count lost mail. Our logs can't: a lost message draws no click.

## Step 7: Count lost mail where it sits {#audit}

The limit allows {{allowed_lost_per_day}}, and nobody reports them. Reviewers judge {{audit_per_day}}, but spread over all mail, a week of their labels finds almost none.

> Think first: How many real messages did we move this week, when none of them draw a click?

Not by counting "not spam" clicks. Only people who open their spam folder click, and Priya never does. The clicks are a floor, not a count.

Reviewers can find lost mail, but there's very little of it. Drawn from all mail, a week of their work finds {{random_audit_lost}}, less than one, as {{fig:where-to-look}} shows. That can't tell a good week from a bad one.

{{figure: where-to-look@spread}}

So look where the losses are. Moved real mail mostly scored just above the cut, because far above it nearly everything is spam. Call the {{band_pct}} of mail scored just above the cut the band, and draw most of the reviewers' sample from it. They judge each message without seeing what the filter did with it.

This is **stratified sampling**: drawing most of a sample from where the cases sit, each label standing for its share. The band is small and gets most of the labels, so each band label stands for thousands of band messages. A label from the rest of mail stands for millions, and each label counts that much. That turns the week's count into an estimate of lost mail at the cut, and at cuts near it.

{{figure: where-to-look}}

Drawn from the band, the same week finds about {{weekly_audit_lost}} when the filter sits at the limit. That's enough to tell a filter at the limit from one losing twice as much, which would find about twice as many. It can't tell the limit from a tenth over it. A slice, a part of mail such as one language or one shop's receipts, needs its own share of the sample.

These labels do two more jobs. They refit the score near the cut, where delivered mail gave us few labels. And they are the test every filter is judged on offline: spam caught, at the cut that keeps lost mail under the limit.

So most of the reviewers' day goes to this sample, since one set of labels serves the count, the fit and the test. The rest of their day settles big campaigns for step 3. When time runs short, campaigns wait, and the sample doesn't.

There are costs. It assumes the losses sit in the band. A message the trees settled with confidence is outside it, so a small part of the sample stays spread over everything.

The band is where the live filter scores near its cut, so a new filter is only partly covered; step 10 deals with that. And a week of labels sees a change days late.

We can measure lost mail now. The model still learns from clicks, and clicks exist only for mail it delivered.

## Step 8: Deliver a few doubtful messages on purpose {#random-slice}

A week later Omar's startup sends Priya "Your offer" from its hiring system, an address she never wrote to. It's two lines and a link to sign a document, which is what many password-stealing messages look like. It scores just above the cut and goes to the spam folder. Priya doesn't look there, so no click comes, and no label is made.

{{figure: folder-loop@closed}}

> Think first: Omar's offer went to the spam folder and Priya never looked. Which row of next week's table says it was real?

None does. That's **selection bias**: learning only from the cases our own choices let us see. The next model never hears that mail like Omar's is real, so it moves more of it.

More data won't help. It brings more delivered mail, and still nothing the filter moved.

| Option | Verdict |
|---|---|
| Count moved mail as spam | Breaks: the model is taught it was right every time, and grows surer of its mistakes |
| Leave moved mail out of training | Breaks: real mail from new senders like Omar vanishes from the table, so each model moves more of it |
| Have reviewers label moved mail for training | Works at a cost: a reviewer can't know what Priya signed up for, and {{audit_per_day}} is too few to train on |
| Deliver a random few, and save the chance | Our pick |

So deliver a few anyway. Of the messages the filter would move from the band, a random draw delivers {{explore_pct}}, and the chance is saved with the decision. Readers then treat them as any delivered mail: they reply, or they report.

{{figure: folder-loop}}

Why save the chance? Because it gives the row its weight. At this chance each drawn message stands for {{explore_weight}} like it, and counts that much in training, in every test, and in the score's fit.

The draw must be chance alone. Delivering the safest-looking would teach us about those, and nothing about the rest. And it never applies to mail with a harmful link or attachment, or to a blocked domain.

The draw delivers {{explored_per_day}}. Nearly all of them are spam, but about {{explored_real_per_day}} are real mail like Omar's. That's plenty to see when the filter starts moving a kind of real mail.

If "Your offer" is drawn, a one in a hundred chance, it reaches Priya's inbox. She replies, and three days later the row says real.

The cost is spam delivered on purpose, so its size is a budget with an owner; Go deeper sizes it. And harmful mail is never drawn, so the filter stays blind to its own mistakes there. The draw covers only the band, too. Mail the trees settle, or that scores far above the band, is never drawn, so only the spread part of the review sample sees mistakes there.

The loop is open again. But labels still take {{label_wait_days}}, and the next campaign won't wait.

## Step 9: Notice a new campaign before its labels {#first-hour}

Thursday at 08:00, fake invoices start arriving from {{takeover_accounts}} at other mail services. They are real accounts with years of clean mail to our readers, taken over overnight. The sender signals say safe, and the wording is new to the text model. Labels settle on Sunday.

> Think first: The attack began an hour ago and its labels are three days away. What can tell us today?

Not the labels. They settle in {{label_wait_days}}, so a chart of them stays calm all weekend. Retraining every hour doesn't help either: the newest hour has few settled labels, and the spammer's own accounts would steer them.

What spam looks like has changed. That's **concept drift**: what spam looks like changing, so a model trained on the past misses it. We can't wait for labels to see it, so we watch what needs none.

But not over all mail. In the first hour the attack sends {{invoices_first_hour}}, in an hour that delivers {{delivered_per_hour}}. Clicks per delivered message over all mail barely move, less than they swing on a usual day.

So the monitor watches one kind of sender at a time, against the same hour of past weeks:

- old personal accounts that suddenly write to more than {{burst_strangers}}: readers of ours they never wrote to
- the share of mail in the band, by kind of sender
- "spam" clicks per delivered message, for each kind

In a usual hour about {{usual_burst_accounts}} old accounts write to that many strangers. This hour, with the attack, it's {{burst_lift}} the usual, as {{fig:invoice-hours}} shows.

{{figure: invoice-hours}}

The alarm fires by 09:00. It says only that something changed: a big shop's sale also sends one sender's mail to many new people. So a person on the trust team looks, and adds a rule that moves invoices from accounts writing to people they never wrote to before. From then on the filter saves that check with every decision, so a model can learn from it.

Two things help meanwhile. The campaign vote of step 3 is counted again as reports come in, and the vote so far is a signal the trees read. So trusted readers' reports move the trees within minutes. And both models retrain daily, from labels that have settled.

On Sunday the first labels settle, and Monday's model knows the attack. Rules pile up, though, so each one has an owner and an end date. If nobody renews it, it ends.

Monday's model has learned the new check, and catches Friday's invoices. Do we switch to it?

## Step 10: Release a new filter safely {#release}

Monday's model adds a signal: is this sender writing to people it never wrote to before? Tested on Friday's mail, it catches the invoices, and loses no more real mail. We switch, and within hours a big shop's order receipts start landing in spam folders.

> Think first: The new model wins on Friday's mail. What could still go wrong when it meets real mailboxes?

Every receipt goes to a new customer, someone the shop never wrote to, so the new signal fires. The old filter scored receipts low, so few sat in its band, and the review sample held almost none. The test never met the case. A better total on old mail can hide harm to one sender.

The test was thin for another reason. The filter has saved the new check only since Thursday's rule, as step 4 requires. So Monday's model learned it from Thursday's mail, the one day with the check whose labels had settled, and was tested on Friday's.

So a new filter passes gates, each one testing what the last couldn't, as {{fig:release-gates}} shows.

1. A later week it never trained on, judged on reviewers' and random-draw labels: spam caught at the cut that keeps lost mail under the limit, slice by slice. For a new signal it's only the days since the signal was saved.
2. A shadow run beside the live filter. It scores live mail and moves nothing, and part of the review sample is drawn from its own band.
3. A small share of mailboxes, growing while its guardrails hold: counts that must not get worse, which we can read within hours.
4. Everyone.

{{figure: release-gates}}

Gate 1 can't decide everything. At the limit the review sample finds about {{weekly_audit_lost}} a week. That rejects a filter losing twice as much, but it can't rank two close ones, and one slice holds only a handful. So gate 1 is a floor, and the gates after it carry the rest.

The receipts show at gate 2. The share of receipts it would move jumps, before any mailbox meets it.

Gate 3's guardrails must be things we can count in hours. We watch "not spam" clicks per moved message and "spam" clicks per delivered message. And we watch the share moved for each kind of sender, such as receipts. Mailboxes, not messages, are split, by a fixed hash of the mailbox id, so a reader sees one filter all the way through.

A routine daily retrain, with the same signals, takes these gates. For a new signal or policy, gate 3 runs as an **A/B test**: an experiment that splits mailboxes between two filters and compares them. It runs for {{experiment_days}}, with {{control_pct}} of mailboxes held back on the old filter while the rest ramp up.

Lost real mail isn't compared between the two groups. Reviewers' labels from the held-back mailboxes find about {{control_audit_lost}} in the whole test, too few to compare. Clicks there come in millions, so the guardrails can be compared. Lost mail is judged on the review sample, offline and after the ramp.

If a guardrail trips, every mailbox goes back to the old filter, which is still loaded. The cost is two filters running at once, and a good one that waits days.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, Omar's invite arrives.

{{figure: flow-arrive}}

Then, days later, the same message becomes a training row.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the decisions around the models, not on the models.

Who makes the labels? Where does the line go? How is lost mail counted, and what can't the filter see? Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the two mistakes, the limit on lost mail, what readers tell us |
| 11 | Steps 1 to 4: the blocklist, clicks as labels, weighed votes, saved counts |
| 9 | Steps 5 and 6: reading the words, and where the cut goes |
| 10 | Steps 7 and 8: counting lost mail, and the mail we moved |
| 9 | Steps 9 and 10: a new attack, and a safe release |

Say early that a moved message draws no click, even if you only fix it later.

Expect a push on a count that comes back late, on accounts that farm trust, on spammers who test the filter, or on a receipt that must arrive. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a blocklist, and let one spammer break each design in turn, with Omar's invite beside it.

1. Nothing trained: a blocklist, the fallback and the bar.
2. Readers' clicks: labels after a wait, and trees trained on them.
3. Planted clicks: weigh each vote by who cast it, for the whole campaign.
4. Counts looked up later: save what the filter saw, and train on that.
5. Reworded copies: a text model, only on what the trees can't settle.
6. Two mistakes that aren't equal: a score that means a chance, and a cut set by the mail we may lose.
7. Lost mail nobody reports: reviewers look in the band above the cut.
8. Mail the filter moved: deliver a random few, and save the chance.
9. An attack with no labels yet: watch one kind of sender at a time, and add a rule.
10. A new filter: gates, from a later week to a growing share of mailboxes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a signal or a model is late {#late-signals}

Reading signals, the text model and the cut are allowed {{decision_ms}}. That leaves {{decision_headroom}} of the sending server's wait for the gateway and delivery. The reads start together, each with a short limit, and the decision goes on without the late ones.

{{figure: timeout}}

Suppose the count of copies this hour doesn't arrive. Writing zero would say "this sender is quiet", and that's a sign of safety. So we mark it missing, and the models have met marked gaps in training.

If the text model is down, the trees decide alone, with a stricter cut of their own. If they're down too, the blocklist and the rules decide. Either way the reader still gets mail on time, with a little more spam, and the record says which path decided.

### Accounts that earn trust to spend it {#trust-farming}

A patient spammer runs accounts that click like honest readers for a month, agreeing with every settled verdict. Then they vote "not spam" on their own campaign.

So trust is capped: no reader's vote can settle a campaign alone. Weights are worked out again on fresh verdicts, so old agreement fades. A sudden swing of votes on one sender is flagged for a reviewer. And accounts made together, from one place, share one weight.

### Spammers who test the filter {#probing}

Spammers send test copies to mailboxes of their own, and watch which wording lands in the inbox. Then they send the winner to everyone.

Votes and counts are kept by campaign, not by copy, so one test copy teaches the filter little and tells the spammer little. A copy that reaches a test box can still be moved later in the campaign, once the counts and votes come in. And an account that only receives tests is itself a sign.

### Mail that must arrive {#must-arrive}

Some mail is never moved by score. Mail from Priya's contacts, and from people she has written to, stays in the inbox whatever it scores. Omar wasn't one of them yet, which is why his invite needed the cut.

Password resets and receipts get their own slice in the review sample, so a loss there shows even when the total looks fine.

Readers can be wrong in a crowd. A bank changes its statement's layout, and many readers report it that week. Reviewers call it real, and the reviewers' label is the one the model trains on.

### Who may read mail {#who-reads}

Reviewers read mail only from mailboxes whose owners agreed, and copies of bulk campaigns sent to many strangers. What each reviewer sees is logged.

The mailboxes that agreed aren't everyone. So results from the review sample are checked by language and country against what readers rescue from their spam folders.

### One score from two models {#one-score}

The trees give a score, and so does the text model, where it reads. Each is fitted to a chance on a later week of labelled mail: the review sample and the random draw's rows, each at its weight. That fit is called **calibration**: making a score match how often the thing really happens. After it, one cut works whichever model scored the message.

The trees settle a message only when their fitted chance is far from the cut on either side. A small share of what they settle still joins the review sample, so a mistake the trees make with confidence can still be found.

### What the random slice costs {#slice-budget}

The draw delivers {{explored_per_day}}, nearly all of it spam. That's on top of {{spam_delivered_per_day}} of spam that already gets through, a small addition.

It never applies to mail with a harmful link or attachment, or to a blocked domain. It has a daily cap with an owner on the trust team. Once the cap is reached, the draw stops, and the saved chance is zero from then on, so nobody counts those hours as if it had run.
