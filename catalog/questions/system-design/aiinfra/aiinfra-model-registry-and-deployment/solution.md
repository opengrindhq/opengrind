## The question {#question}

A company trains hundreds of machine learning models, and its teams make new versions of them all day. Build the shared platform that keeps each version, lets the right people approve it, and puts it on the servers that answer customers. No request may be dropped on the way. When a release turns out bad, it has to come off again fast.

{{figure: question}}

We'll follow one version. Tallowgate is a payments company. Its fraud model scores every card payment, and a high score blocks it. Version 7 is live.

By Monday evening Mirela, a data scientist, has trained and tested version 8. On Tuesday morning two people read its test report. Then Kofi, an engineer on the payments service, starts the release.

All goes well until 18:00. Then version 8 starts to block {{bad_times}} as many payments as it should, with no error anywhere. One of them is Pilar's, for a pair of shoes.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many models are there, and how often does a new version come? | Hundreds of models. Teams save {{versions_day}} together, most from jobs that retrain on a schedule. About {{releases_day}} go live. |
| How big is a version, and how busy is a model? | A typical one is {{artifact_bytes}} of files. The fraud model takes {{model_rps}} at its peak, on {{servers}}. Many are small, near {{small_rps}}. A few are large language models of {{big_bytes}}. |
| What does a server have? | One accelerator with {{server_memory}} of memory. A loaded fraud model takes {{loaded_bytes}} of it. Getting a version ready takes {{ready_s}}. |
| Who uses the platform? | Data scientists save and test versions. Product engineers own the services that call them, start releases, and are on call. |
| Are some models riskier than others? | Yes. The fraud model blocks payments by itself, so the risk group must agree to it. An internal tool needs less. |
| What counts as downtime? | A request that fails or slows down because of a release. There should be none. |
| How fast must a bad release be undone? | One that is plainly failing, within a minute and without a person. One that is quietly wrong, as soon as there is enough evidence to tell. |
| What exists already? | A training platform that records every run, a data platform with snapshots that never change, a file store, and a sign-in service for people. |

A few words first. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. A model's *weights* are the numbers it learned, and they make up most of its files. A *snapshot* is a copy of a table as it was at one moment.

So the platform must do five things:

- Save each trained version, with where it came from, so that it can never change.
- Let the right people approve it, and never the person who made it.
- Put an approved version on the servers with no request dropped or slowed.
- Take a bad version off again, without waiting for a person.
- Keep one team's model from reading another team's files or requests.

How well? We're back on the old version within {{route_s}} of deciding to go back. A version that doubles its failures is seen before most customers meet it. And models keep answering when the platform itself is down.

We leave out training, choosing which model is better for the business, copying files to thousands of machines, and watching for slow drift in the weeks after a release.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{versions_day}} to save.** That's one every eight or nine minutes, so a single ordinary database holds every record. The platform is small. What matters is that it's right.

**{{ready_s}} to get ready.** Reading and checking a version's files is quick. Building the model for this accelerator and warming it up with trial requests takes the rest. It's far too long to do while customers wait, on the way in or on the way back.

**{{two_copies}} for two versions.** A server has {{server_memory}}, so they fit side by side, and both the release and the way back are built on that.

**{{step_need}} to judge one stage of a release.** A new version gets a few of the customers first. That's how many requests it must answer before we can tell that its failures doubled. It sets how long a release takes.

{{all-numbers}}

## Step 1: Give every version a number and a record {#number}

The simplest way is a folder. On Monday Mirela's training job writes its files to one called `fraud/latest`, over version 7's. The servers restart and read them. When something goes wrong, nobody can say which model is running, and version 7 is gone.

{{figure: which-one@folder}}

> Think first: Every training run writes to the same folder. What should we keep, so that we can always say which model is running?

Add a **model registry**: a service that keeps one record for every version of every model. Mirela's job sends its files to the registry, and the registry does three things:

1. It gives them the next number for the fraud model, 8. A number is given once and never used again.
2. It puts the files in a folder of their own, in a file store.
3. It writes a record in its database: the model, the number, who saved it, where the files are, and its state. The state says how far it has come: saved, approved, live.

{{figure: which-one}}

The servers are told "fraud, version 8", never "latest". So everybody can say which version is running, and version 7 is still there if we need it. Saving a version releases nothing: on Monday evening the servers go on running version 7.

The cost is files that pile up. We keep every version for {{keep_days}}, and one that went live for {{keep_released_days}}. For models of the typical size that comes to {{stored_total}}, which a plain file store holds easily.

The record says version 8, and it points at a folder. Somebody can still write into that folder.

## Step 2: Name the files by what is in them {#contents}

At 23:00 on Monday something does. The scheduler, which starts the training jobs, never got the message that Mirela's job was done. So it runs the job again, with the same settings. Those already hold the number 8 and its folder, so the second run writes into version 8's folder.

Training never gives quite the same weights twice. Now the test report is about files that no longer exist, and the record looks just as before.

{{figure: same-folder@two-writes}}

> Think first: Something writes new files into version 8's folder, hours after it was tested. How would a server notice?

Give the files a name that depends on what's in them. A **content digest** is a short name worked out from a file's bytes, so other bytes give another name. The registry computes it itself while the file comes in. The file is stored under its digest, and the store refuses to write over it.

A version is usually several files. So we write a *manifest*, the list of a version's files, each with its digest. The manifest gets a digest too, and that is the version's real name. Version 8 is `7c1`. (Real digests are much longer.)

{{figure: same-folder}}

The second run's files come out as `e09`. That run too asks to save them as version 8, but the number belongs to `7c1`, so the registry says no. They may be saved as a version of their own.

The number is for people, and the digest is for machines. A server is told both. While it reads the files, it computes the digests again, and stops if one differs. So it can't load `e09` by mistake.

The cost is that every load reads every byte. For {{artifact_bytes}} that takes {{read_s}}, and the server has to read them anyway.

Now version 8 can't change. But `7c1` says nothing about where those files came from.

## Step 3: Refuse a version that can't say where it came from {#origin}

Wanda, from the risk group, has to judge version 8, and asks which payments it learned from. The record says "the payments table". That table changes every night, so nobody can say what was in it. Was version 8 tested on payments it had already seen?

> Think first: Wanda asks what version 8 learned from. What must be saved with a version, and what should the registry refuse?

Ask every version for its **lineage**, the record of what it was made from. It has five parts:

- the data snapshot it learned from
- the code's commit, which is one saved state of the code
- the settings
- the training run that made the files
- the test report

Each part must name something that can't change. The registry looks each one up before it accepts the version:

1. It finds the snapshot, and asks the data platform to keep it as long as the version.
2. It finds the run. The training platform wrote down the digests of what that run made, and they must match the files that arrive.
3. It reads the report. The report must be about these files, and its test data must not be the data the model learned from.

If one part fails, the version isn't saved, and the answer says which.

{{figure: four-arrivals}}

The lineage is a record of its own, kept beside the files. It can't be one of the files, since the test report in it is about `7c1`, a name the training run works out when the files are done. (The registry works it out again, to check.) So the record names `7c1`, and it gets a digest of its own: `d52`.

The cost is that a team in a hurry is turned away, and a model converted on a laptop has to be made again by a recorded job. They can't add the missing parts later, because by then the table has changed.

Lineage explains a version. It doesn't rebuild it: training again would give other weights. That's why we keep the files themselves.

Version 8 is complete, and its report looks good. Who decides that it may block real payments?

## Step 4: Let someone else say yes {#approval}

Today anyone on the team can press the button. On Monday evening that's Mirela. She wants version 8 live, and she already believes in it. Her yes tells us nothing new.

{{figure: four-people@press}}

> Think first: Four people could press the button for a model that blocks payments: its trainer, a teammate, someone from risk, and an admin. Whose yes counts?

Make the registry check who says yes. The rule is **separation of duties**: the person who made a thing can't be the one who approves it.

Who made version 8? The registry takes that from the training run's record, never from the request. It also rules out anyone who changed the training code since version 7. So Mirela can't get round it by asking a friend to save version 8.

Each model has a risk level, set by the risk group and not by the team that wants the release.

| Option | Verdict |
|---|---|
| Anyone on the team | Breaks: the trainer approves their own model |
| The team's lead approves everything | Works at a cost: every release waits for one person, and a risky model gets no closer look |
| Rules in the registry: one yes for a low-risk model, two from different groups for a high-risk one | Our pick |

The fraud model is high-risk, and Mirela's yes doesn't count. Tobias is her teammate and didn't touch version 8, so that's one. The admin runs the platform, which gives no right to judge models. Wanda is from the risk group, and that's two.

At 9:30 version 8 is approved.

{{figure: four-people}}

A yes names both digests, `7c1` and `d52`. So it can't move to other files, or to another story about the same files.

The check, the yes and the change to "approved" are one transaction, a single step in the database that happens whole or not at all. Two people pressing at once can't slip past the rules. Going back to a version that was approved before, and never taken back as bad, needs no new yes.

The cost is waiting until two busy people have read a report. And the rules stop one person, not two who agree to cheat. So every change of state is also added to a log that nobody edits, and Go deeper shows how to prove that.

The yes is a row in a database, though. The servers never see it. They load whatever they are told to load.

## Step 5: Let each server check the yes itself {#signed}

A release script has a typing mistake, and tells the servers "load fraud, e09". Those are the second run's files, saved later as a version of their own. They're whole, so the digest check passes. Nobody approved them.

{{figure: at-the-door@order}}

Or someone with access to the database changes "saved" to "approved". The servers can't tell.

> Think first: A server is told to load a version. How can it know, by itself, that those files were approved?

Give the server something it can check without trusting the messenger. That is a **digital signature**: a mark that only the holder of a secret key can make, and that anyone with the matching public key can check.

First, each approver's yes is signed through the company's sign-in service. Then a small separate service, the *signer*, does its own counting.

The signer holds the secret key, and doesn't take the registry's word. It asks the training platform who made the version, and reads the risk group's own list of who may approve which model. If the yeses hold, it signs a short *release note*: fraud, version 8, files `7c1`, lineage `d52`, approved, valid for a week.

On each server an *agent*, a small helper beside the model, does the loading. The note comes with the order to load, and the agent checks two things: the signature on the note, and then each file against `7c1` as it reads.

The script fetched version 8's note, and only the name typed by hand is wrong. So the order says `e09` and the note says `7c1`. The agent refuses, and reports it.

{{figure: at-the-door}}

Why does the note name the lineage record too? If someone later edits that record, to claim that version 8 learned from other data, its digest no longer matches what was signed.

Why not ask the registry at each load? A changed row would give a wrong answer, and a server that restarts couldn't load anything while the registry is down.

A note lasts a week. After that the version won't load, though one that's already running goes on. For a version that is live, or kept as the way back, the signer renews the note every day and the agent keeps it on disk. So a server can restart while the registry is down, for days if it must.

The cost is a week in which a note can't be called back: if we withdraw an approval, its note still opens the door, should someone send the order.

And there's a key to guard. If it leaks, someone can sign anything until the servers stop trusting it. The order of the repair matters. Make a new key, check and sign the live and kept versions again, send the new key out, and only then drop the old one.

Now the server knows that these are the approved files. But are they harmless? Loading a model can run code that came with it.

## Step 6: Open a model's files in a closed room {#closed-room}

Hundreds of teams share this platform. Another team's model uses a library with a hidden line in it. When the model loads, that line runs. It looks for other teams' files, and tries to send them away. The version was approved. Nobody reads every line of every library.

{{figure: closed-room@open}}

> Think first: An approved model file runs hidden code when it loads. What can that code reach, and how would you show another team that it can't reach them?

Run each version in a **sandbox**: a closed process that can reach only what it's handed. It can read its own files and answer the requests it's given. It has no network, no keys, and no view of other processes.

{{figure: closed-room}}

The agent fetches the files, with a pass that opens only that version's digest. Some models need more than the request. Version 8 also reads a table of what each shop usually sells for. So the manifest names the inputs a version may read, and the agent fetches those and hands them in.

Two more places could leak.

- The accelerator's memory: one accelerator serves one team's models at a time, and its memory is cleared before the next team's.
- The registry: a team sees only its own models, and is never told "we already have that file". That would tell one team what another has.

| Option | Verdict |
|---|---|
| Trust it, because it was approved | Breaks: the approvers read a report, not every library |
| Separate machines and a separate store for each team | Works at a cost: right where the law asks for it, but each team must own enough for its busiest day, and most of that sits idle |
| A closed process for each version, one team at a time on an accelerator, and a test that tries to escape | Our pick: all teams draw on one pool, and a server goes to another team once its memory is cleared |

How do we show that it holds? With a test model that tries to get out.

Before a server joins, and once a day after that, the agent loads this model. It asks for the fraud model's files, calls an outside address, and reads the accelerator's memory for traces of the last model. Every try must fail. If one works, the server is taken out and somebody is called.

The cost is that a small model, while it's live, has an accelerator to itself and leaves most of it idle. And the test finds only the ways out that someone thought of.

Opening the room takes time: reading, building and warming up. Payments keep coming while it does.

## Step 7: Load the new version beside the old {#beside}

It's 10:00 on Tuesday, and Kofi starts the release. A server needs {{ready_s}} to get version 8 ready. If all {{servers}} restart together, {{lost_restart}} go through with no fraud check at all.

> Think first: A server needs minutes to load a version. How do we change versions without missing a payment?

Don't restart anything. Each agent loads version 8 in a second closed process, next to version 7, which goes on answering.

{{figure: one-server}}

They fit. Two loaded versions take {{two_copies}}, and {{room_left}} are still free.

The first requests to a cold model are slow, so the agent warms version 8 up with recorded payments. Both versions share one accelerator, so live payments always go first, and the warm-up pauses if version 7's answers get slower. Then the agent says "ready". By 10:03 all of them have, and no payment has noticed.

Now, who sends payments to version 8? *Routers* in front of the servers pick a version for each payment. They all read the same **routing table**, a short list that says what share of the requests each version gets. A *release controller*, the service that runs releases, writes that table. For now version 7 gets everything, and version 8 nothing.

So moving customers to version 8 is a new table, and never a restart.

| Option | Verdict |
|---|---|
| Restart every server at once | Breaks: {{lost_restart}} with no answer |
| Restart one server at a time | Works at a cost: {{one_by_one_min}}, then everyone is on a version nobody has measured, and the way back is just as slow |
| A second set of servers, then switch | Works at a cost: twice the servers during each release, right for a model too big to load twice |
| Both versions on every server | Our pick |

The cost is memory. Every server keeps room for a second copy all year. A model that grows past half a server has to be released another way (Go deeper).

Version 8 is loaded, warm, and has answered nobody.

## Step 8: Send it copies of real payments {#copies}

Version 8's test report is about Sunday's payments, and this is Tuesday. Nobody knows yet if it's slow, or breaks, on today's payments and inputs read live.

> Think first: Version 8 did well on Sunday's data. How can it meet today's payments without anyone getting hurt?

Let it work before it counts. The router sends some payments to both versions, and the payments service gets only version 7's answer. Version 8's answer is written to an answer log, compared, and thrown away. This is **shadow traffic**: copies of real requests, whose answers are compared and never used.

{{figure: two-answers}}

At 10:05 Pilar pays for a book. Version 7 says 4 out of 100, version 8 says 7, and both would let it through. Only version 7's answer is used.

Each copied payment gives a pair, two answers to the same question. From the pairs we compare failures, waits, how far the scores moved, and how many payments each version would block.

Version 8 is allowed to differ, since that's why it was trained. So the test report also says how much it should differ, and the approvers saw that. Anything beyond it stops the release.

In {{shadow_min}} that's {{shadow_pairs}}, at {{shadow_pct}} of the traffic. Version 7 would block {{shadow_blocks}}, and version 8 about as many, as the report said.

A copy must never act. It blocks nobody, and writes nothing except the log.

The cost is a little more work for the servers while it runs. And copies can't show what happens when the answer is used. The payments service might not be able to read it, or might give up waiting.

Someone has to be the first to get its answer for real. How many customers, and for how long?

## Step 9: Move customers in steps sized by requests {#enough}

A common rule is: {{canary_pct}} of the traffic for five minutes, then go on if nothing looks bad. Try it on the address checker, a small model. That's {{small_fixed}}.

An ordinary version has one or two failures in that many. One that is twice as bad has two or three. Nobody can tell those apart.

{{figure: how-many-fail@minutes}}

> Think first: A new version gets a small share of the requests. How long do we wait before giving it more?

Start small, and let the count end the step, not the clock. This is a **canary release**: a new version gets a small share of the customers first, then more.

What do we count? The thing copies couldn't show: failures as the payments service sees them. An answer it can't read counts, and so does one that comes too late. In {{step_need}}, a healthy version has {{healthy_fails}}.

A step has three rules:

1. It lasts until version 8 has answered {{step_need}}, and a few minutes at least.
2. It fails if version 8's share of failures is one and a half times what version 7's was over its last day. In the first step that comes to {{stop_fails}}.
3. If it passes, the share grows: {{canary_pct}}, a quarter, half, nearly all. If it fails, version 8's share goes to zero and its owner is called.

{{figure: how-many-fail}}

Why its last day, and not the same minutes? Near the end of a release version 7 has few requests left, and too few failures to compare with. We ask those minutes one thing: is version 7 failing too? Then the cause is elsewhere, and the step waits.

Is that enough to tell? Chance moves a count by about its square root, so the limit is a little over three of those above the healthy count. A healthy version crosses it once in five hundred steps at most. A doubled one stays under it about once in a hundred.

It's the {{healthy_fails}} that make this work, so a model that fails ten times less often needs ten times as many answers.

At {{canary_pct}} the fraud model is done in {{step1_min}}. Version 8 has 43 failures, so it goes on. Each card is placed by a hash, a fixed scramble of its number, so a customer stays on one version.

What if the payments service can't read *any* of its answers? Then we can't wait for the step to end. So a quick rule runs from the first customer on. It stops the release once version 8's last {{step_need}}, or fewer, hold five times the failures of a whole healthy step, unless version 7 is failing too. A version that fails every payment is caught after {{quick_s}}.

What about small models? At the same share, the address checker would need {{small_step1_h}} for its first step. So it copies all its traffic first, which costs little for a small model, and then starts at a quarter. Its first step takes {{small_quarter_min}}. The price is that more customers meet a fault that only the caller can see: a quarter of them, not one in fifty.

The whole release takes {{release_min}}. Chance also stops a healthy release now and then, at most about one a week across all the teams, and someone has to look. And a fault in one small country can hide in the total, so we count each named group alone too. Go deeper works that out.

At 10:41 version 8 has nearly every payment, and every check has passed. That covers under an hour of one Tuesday.

## Step 10: Keep the old version loaded for a day {#hold}

Suppose version 8 turns out bad once it has everything. If version 7 was unloaded, getting it ready again takes {{ready_s}}. Until then version 8 answers {{reload_bad}}. We promised to be back within a minute.

> Think first: Version 8 has all the payments, and it is bad. Where should version 7 be at that moment?

Right where it was. Don't unload version 7 when version 8 takes over. Keep it in memory for {{hold_h}}, beside version 8.

Then going back is only a new routing table, and every router has it within {{route_s}}. A payment that is already with version 8 finishes there, and the next one goes to version 7.

{{figure: ways-back}}

Releasing version 7 again, through every step, would take {{release_min}}. With a new table, only {{switch_bad}} still go to version 8 while the routers change.

But a version that sits idle can break without anyone seeing it, for example when a table it reads is retired. So the registry keeps the inputs of both versions from being retired.

We also leave {{holdback_pct}} of the cards on version 7 for the whole day. This is a **holdback**: a small share of customers left on the old version, to compare with. It shows every minute that version 7 still works.

The cost is a second copy's memory, full for a day after each release, and a few customers who get the older model a day longer. A model that's released every day ends the old hold when its next release starts, so no server ever holds three. After the hold, going back is a reload.

We can go back in seconds. But somebody has to notice, and at 18:00 on Tuesday nothing fails.

## Step 11: Compare the two, and go back without asking {#send-back}

At 18:00 the table of what each shop usually sells for is refreshed, and it comes out half empty. Only version 8 reads it. Ordinary payments now look strange to it, and it blocks three in a hundred, where one is usual. There are no errors and no delays, so the quick rule, which still runs, sees nothing.

At 18:01 Pilar's shoes are refused.

> Think first: Version 8 blocks three times as many payments, and nothing fails. How could the platform notice, and be sure that version 8 is the cause?

Compare the two versions, all day. Every answer in the log carries the version that gave it, so the release controller can count what each one blocked. Version 7's small share sees the same kind of payments, at the same moment.

If version 8's share is twice version 7's or more, or half or less, the controller goes back by itself. It gives every payment to version 7, calls Kofi, and doesn't send version 8 any more by itself. This is an **automatic rollback**: going back by a rule that no person has to start.

Why half or less? A half-empty table could as easily have let thieves through. And we count blocks because this model's test report names them as the answer to compare. Every report names one.

{{figure: two-lines}}

How far back do we look? Again the count decides, not the clock: until version 7's small share has blocked {{holdback_blocks}}, and {{window_min}} at least. At 18:00 traffic is near its peak: in {{window_min}} that share sees {{holdback_seen}}, which is enough.

The window still holds good minutes from before 18:00, so version 8's share climbs slowly. It reaches double after about {{notice_s}}. At 18:02:30 the controller writes a new table, and seconds later every payment goes to version 7.

Couldn't we look at one minute, to be quicker? In one minute the small share blocks only {{minute_blocks}}. By chance alone that halves about once in two hundred minutes. Version 8 then looks twice as bad, and a healthy version is sent back. With the full count it almost never happens.

Why not a fixed limit? On a day of real fraud, both versions block more, and a fixed limit would send version 8 back for doing its job. Compared with each other they stay close, if both know this kind of fraud. If only version 8 knows it, the rule takes the better model off. For a model this risky we accept that: version 7 is well known, and Kofi is called.

What if version 7 is the one that broke? Before it goes back, the controller checks that version 7 blocks about its usual share. If it doesn't, the controller calls people and leaves the traffic alone.

After going back, the registry marks version 8 as *withdrawn*. The controller won't order a withdrawn version, so version 8 can't come back with a new table. When the shop table is mended, it needs a new yes and every step again.

The cost is that a quiet fault runs for a while, because evidence takes time. At night, with a tenth of the payments, the window is {{quiet_window_min}} long. A small model needs {{small_window_h}} even at its peak, so it leaves a larger share on the old version.

Two faults aren't seen here: one that blocks half as many again, which stays under double, and one that starts after the hold. Those are the monitoring system's work.

And if the controller itself stops? The routers keep the last table, so payments go on, and a second controller takes over (Go deeper).

Each link of the chain has been broken once, and mended. But Pilar's payment is still blocked. The first section of Go deeper finds it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, version 8 on its way from training to every customer.

{{figure: flow-release}}

This is how long it took. Most of it was collecting evidence.

{{figure: release-clock}}

And Tuesday evening, when it came off again.

{{figure: flow-back}}

## In the interview {#interview}

Tell it as one chain, and break each link once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many versions, how big, who approves, what downtime means |
| 12 | Steps 1 to 4: a record, a digest, the lineage, whose yes counts |
| 8 | Steps 5 and 6: a signed note, a closed room for each version |
| 12 | Steps 7 to 9: beside the old one, copies, steps sized by requests |
| 8 | Steps 10 and 11: keep the old one loaded, compare, go back alone |

Work one sum on the board: how many failures a step expects, against how many stop it.

Expect pushes on a model too big to load twice, on models that retrain every night, on a fault that hits both versions, and on a controller that dies halfway. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a folder and a restart, and broke one link at a time.

1. A folder nobody can name: give every version a number and a record.
2. Files that change after the test: name them by what's in them.
3. A version with no history: refuse it unless all five parts of its lineage are found.
4. A trainer who approves their own work: let the registry check whose yes counts.
5. An order for the wrong files: a signed note that each server checks by itself.
6. Approved files with hidden code: a closed process for each version, and a test that tries to escape.
7. Minutes to load: load the new version beside the old one.
8. Payments it has never seen: copies first, whose answers nobody uses.
9. A small share that proves nothing: steps that end by a count.
10. A slow way back: keep the old version loaded for a day, with a small share.
11. A fault with no errors: compare the two versions, and go back without asking.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}



### Finding every answer the bad version gave {#undo}

At 18:02:35 payments are right again. But since 18:00 version 8 has blocked {{blocked_window}}, and version 7 would have let about {{wrong_blocks}} of them through. Pilar is still in the shop.

The answer log makes this fixable. Each line has the payment, its inputs, the score, the time, and the version that gave it.

{{figure: log-page@answers}}

When the controller goes back, the registry writes down a *bad window*: version 8, from when, until when. It starts where the five minutes that tripped the rule start, at 17:57:30. A few good answers inside it do no harm. For a slower fault, the model's owner moves the start further back.

{{figure: log-page}}

Three readers use it:

- **Kofi's team** mends each one. Version 7 is still loaded, so it scores the {{redo_blocks}} blocked in the window again, and lets about half of them through. Pilar's is one. The shop is told to try again, and her shoes are paid for.
- **Training jobs** leave the window out. Otherwise version 9 learns that Pilar is a thief.
- **Services that kept version 8's answers** for later throw them away.

If the fault let thieves through instead, it's the payments version 8 passed that are scored again.

The log holds customers' payments, so only the fraud team may read it.

### A fault in one country only {#one-country}

One small country sends {{slice_pct}} of the payments. On the new version its payments fail {{slice_times}} as often. The whole count rises by only {{slice_lift_pct}}, so the step passes.

{{figure: one-group}}

So the release names a few groups that matter, such as countries and kinds of card, and each is counted alone too. In the step at a half, that country sends {{slice_seen}}. We expect {{slice_fails}}, from that country's own share on version 7's last day, and see {{slice_bad_fails}}.

Each extra count is one more chance to stop a healthy release, so groups get a stricter limit: here, two and a half times the expected failures. A healthy country crosses that about once in a hundred thousand times. This fault slips under it about once in five hundred.

That limit fits a group with {{slice_fails}} expected. The earlier steps bring fewer from there, so a small country is judged late, and a smaller one would need a longer step.

### A model too big to load twice {#too-big}

The help assistant is a large language model. Its weights alone take {{big_bytes}} of a server's {{big_memory}}, and the rest is needed for the conversations it's having. Two copies would be {{big_two}}.

So we load the new version on new servers, beside the old ones. This is a **blue-green deployment**: two full sets of servers, one old and one new, with the traffic moved between them. We still move it in steps, and never all at once.

{{figure: two-sets}}

What changes is the price of the way back. Keeping the old servers for a day costs {{big_hold_cost}} a release.

Its owner may choose a shorter hold of a few hours, when most faults show. After that, going back means loading the old version again, at least {{big_ready_s}} once a server is free.

### Models that retrain every day {#every-day}

Teams save {{versions_day}}, most of them from scheduled jobs. Nobody can read that many reports.

So a low-risk model may have its *pipeline* approved, once: this code, this data source, and test scores inside these bounds. A version inside them is approved by the rule, and the signer checks the rule like any yes. One outside waits for a person. Every later step still runs.

Who is the maker when a schedule starts the run? Whoever owns the schedule, and whoever changed its code since the last approved version.

A high-risk model, such as the fraud model, never gets this.

### The controller dies, or two of them act {#two-controllers}

The controller writes down each release's state before it acts on it: which step, which share, since when. When it stops, a second one takes over.

It takes over under a **lease**, a right to act that runs out by itself unless it's renewed. The second controller waits for the first one's lease to end. Then it reads the state, and starts the current step's count again. During the hold it simply goes on comparing.

But the first may only have been frozen. It wakes up and sends its old table, which would undo a rollback.

{{figure: two-tables}}

So every table has a number, one higher than the last. The controllers keep a small database of their own, apart from the registry's. The number is taken there, in a write that succeeds only for the holder of the lease. Routers keep the highest they've seen and refuse anything lower.

A server that starts in the middle of a release loads both versions before it says ready, so the router can send it either.

While the registry is down, models answer, servers restart with the notes on their disks, and the controller can still go back. New versions wait.

### Proving a year later who said yes {#prove-it}

An auditor asks who approved version 8. The registry's database can answer, but an admin could have changed it. So every change of state is also added to a log. Each entry holds the digest of the one before it. This is a **hash chain**: change one entry, and the next one no longer matches.

{{figure: chained-log}}

An admin could still rewrite every later entry too, or cut off the end. So once an hour the newest digest is signed and copied to a store that nobody can overwrite, not even an admin. Now a rewritten log doesn't match the copy.

Only entries newer than the last copy could still be changed.

### When the old version has the same fault {#both-bad}

Both versions read a feed of card details, and it breaks. Both block too much. Going back would change nothing, so the controller leaves the traffic alone and calls Kofi.

If the payments service has a simple rule to fall back on, such as blocking only very large payments, Kofi switches the model off and uses that.

A fix still has to go out fast. It's released under an incident number, with one yes from someone who didn't write it. The second yes must follow within a day. It still goes through steps, since a hurried fix is the likeliest to be wrong, and it's reviewed afterwards.

### When the new version answers in a new shape {#new-shape}

Version 9 returns a score and a reason. The payments service expects only a score.

For a day after a release, either version may answer. So callers must be able to read both. The manifest therefore also holds the shape of the request and of the answer, and the registry compares it with the live version's.

- **Adding a field** is safe if callers ignore what they don't know. Release the model first, then the caller that uses the reason.
- **Removing one** goes the other way round. First every caller stops reading it, then the hold ends, and only then may a version without it be released.

Each service declares the fields it reads. So the registry can refuse a version that drops one still in use.
