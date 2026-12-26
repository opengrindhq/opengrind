## The question {#question}

A company has small computers in freezer vans, stores and factories. Each one runs a program close to where the data is made. Developers keep improving those programs, and the platform must get every new version onto the right computers, safely. Many have no signal for days.

{{figure: question}}

We'll follow one van. Van 12 carries frozen fish. A small computer in it, **the box**, runs a program called **Frost**. Frost watches the freezer, and sounds an alarm for the driver when the food starts to thaw.

The van runs Frost 7. Priya, a developer, has just built Frost 8. How does it reach a van in the hills, with nobody on board who can fix a computer? And when a van says nothing for a day, is it out of signal, or did Frost 8 break it?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What are the devices? | Small Linux computers, with 1 GB of memory and 16 GB of disk. They're already fitted. |
| How many, and where? | About {{fleet}} in all, in many regions. {{vans}} carry one. The rest are in stores and factories. |
| How long can one be offline? | Minutes, many times a day. Days are common. A few are gone for weeks. |
| What if the program on a box stops? | The driver gets no alarm, and food spoils. An old version is far better than none. |
| How much does a box measure, and how much can a van send? | {{sensors}}, and {{readings_rate}} from each. A van's SIM card allows {{plan_month}} a month. |
| Does the team need every raw reading? | No. Alarms, and a summary for each minute. Someone may ask a box for raw readings from the last week. |
| How fast must a new version reach everyone? | Within a week, for boxes that have signal. Safe matters more than fast. |
| Who writes the programs? | Our own developers. They make mistakes, but they aren't attackers. |

So the platform must:

- run a program on each box, and keep it running with no network;
- send a new version to a chosen group of boxes, such as all vans;
- get a box back to a working version after a failed update, with nobody there to help;
- show the team what is running where, and which boxes have gone quiet;
- keep raw readings on the box, and send only what the team needs.

We're not running code written by strangers, steering machines from the cloud, or building charts on the data.

## The numbers that matter {#numbers}

**A van makes far more data than it can send.** One van's raw readings come to {{raw_month}} a month. So the program goes to the data, and raw readings stay in the van.

**A download takes longer than the signal lasts.** All of Frost 8 takes {{full_download_min}} on a van's link. On a hill road, a stretch of signal is shorter than that. So a download must survive being cut.

**The load on the cloud is small.** Every box calls once a minute, and the cloud saves two short rows each time. That's {{cloud_writes}}, which one ordinary database can take. The hard part is losing touch.

{{all-numbers}}

## Step 1: Watch the freezer from inside the van {#inside-the-van}

The simplest design sends every reading to a server, and the server decides when to sound the alarm. In the hills there's no signal, so the readings don't leave the van, and the driver hears nothing while the fish thaws.

> Think first: The van's sensors make readings all day. Where should the program that decides on an alarm run?

Run it where the readings are. The box runs Frost. Frost reads the sensors, decides by itself, and sounds the alarm, with no network at all. {{fig:no-signal-alarm}} shows both designs on the same hill road.

{{figure: no-signal-alarm}}

This is **edge computing**: running a program close to where the data is made, not in a distant data centre.

There's a second reason, and it depends on our numbers. One van's readings come to {{raw_month}} a month, on a plan of {{plan_month}}.

{{figure: data-plan}}

| Option | Verdict |
|---|---|
| Send every reading, and decide in the cloud | Breaks: no signal means no alarm, and the readings don't fit the plan |
| Compress the readings to a tenth, and send those | Breaks: still no alarm in the hills, and still over the plan |
| Decide in the van, and send alarms and summaries | Our pick |

So raw readings go to the box's disk, where the newest week overwrites the oldest. The cloud gets two things: each alarm, and one summary a minute.

A summary is one message with every sensor's lowest, highest and average. A month of them comes to {{summary_month}}. In the cloud, a message service takes both and saves them in a database.

The cost: our program now runs on thousands of small computers we can't walk up to. And raw readings older than a week are gone.

But alarms and summaries still need signal to leave the van.

## Step 2: Keep the news until there is signal {#out-of-signal}

Van 12 is in the hills for three days. On the second day someone leaves the freezer door open, and the alarm sounds. The driver hears it. The team should learn of it too, but there's no signal to send it with.

> Think first: The alarm sounds on day two, and signal comes back on day three. Where does the news wait?

Not in memory. The driver switches the van off for the night, and memory is wiped. Sending only the latest reading later fails too: by then the freezer is cold again, and nobody learns that the fish began to thaw.

So give the box an outbox: a list of unsent messages on its disk. Frost writes every alarm and summary there first. Each message gets an id, made of the box's name and a number that counts up. The number is saved on disk before it's used, so it carries on after a restart.

{{figure: outbox@signal}}

When signal is back, the box empties the outbox, as {{fig:outbox}} shows:

1. It sends the alarms first, then the summaries from oldest to newest.
2. The cloud saves each message, then answers "saved".
3. Only then does the box delete it.

Saving first and sending later is called **store and forward**.

What if the answer is lost? The box can't tell a lost message from a lost answer, so it sends the message again. The cloud already has that id. It saves nothing new, answers "saved" once more, and counts the alarm once.

{{figure: outbox@lost-answer}}

Each message carries the time it happened, by the box's own clock. A small battery keeps that clock going while the van is off, and each contact with the cloud corrects it.

The cost: the team hears about the hills days late, and a box that is stolen or breaks takes its outbox with it. The outbox also has a size limit. If it ever fills up, the oldest summaries go first, and alarms last.

Van 12 now works alone. But it runs Frost 7, and Priya has just built Frost 8.

## Step 3: Tell a van that can't be called {#new-version}

Priya tells the cloud to send Frost 8 to Van 12. The van is in the hills, so the call fails. Even with signal it would usually fail, because mobile and shop networks block calls coming in to a box.

> Think first: Priya wants Frost 8 on every van, and many of them can't be reached right now. What should the cloud do?

Turn it around: the box calls us.

{{figure: call-or-ask}}

In the cloud, a control service answers every box. It keeps one short row for each group of boxes: "vans should run Frost 8". On every box runs the agent, a small program of ours that starts Frost and looks after it.

Every {{checkin_every}}, when there's signal, the agent asks what its group should run. We call that a check-in. If the answer differs from what the box has, the agent works towards it.

This written goal is the **desired state**: what each box should run, whatever it runs now. However long a van was away, it makes one jump, to the version wanted now.

| Option | Verdict |
|---|---|
| The cloud calls each box, and retries the ones that fail | Breaks: most networks block calls coming in, however often we retry |
| Keep a queue of commands for each box | Works at a cost: commands run in order, so after a month away a van installs 6 and 7 before 8 |
| Hold a connection open from the box, as MQTT, a messaging protocol for small devices, does | Works at a cost: news comes sooner, but a van that was away must still ask what to run now |
| Write down what each group should run, and let boxes ask | Our pick |

The cost is delay. A box with signal hears within {{checkin_every}}, and one without hears when it comes back.

Van 12 now knows it should run Frost 8. It still has to get it.

## Step 4: Finish a download that keeps getting cut {#cut-download}

On the hill roads, Van 12 gets {{signal_min}} of signal at a time. All of Frost 8 takes {{full_download_min}} to download. If each try starts from zero, it never finishes there.

> Think first: Signal lasts {{signal_min}}, and Frost 8 takes {{full_download_min}} to download. How does Van 12 ever get it?

A version is many files. Cut each file into small pieces, and give each piece a hash: a short fingerprint worked out from its bytes. One short file lists every piece with its hash. That list is called a **manifest**.

The box downloads the list, then one piece at a time. It keeps each piece whose bytes match the hash. When signal goes, it loses at most the piece it was on. {{fig:hill-signal}} compares the two ways for a new box, which needs all of Frost 8.

{{figure: hill-signal}}

The hashes save data too. Most of Frost's files are the same in 7 and 8, so their pieces have the same hashes. The box already holds those, and skips them. {{fig:shared-pieces}} shows six pieces of each version.

{{figure: shared-pieces}}

So Van 12 fetches only {{changed_size}}, and one stretch of signal is enough. This works because we cut each file on its own, and hash a piece before compressing it. Compressed bytes depend on the ones before them. So in one big compressed package, a single new byte would change almost every piece after it.

| Option | Verdict |
|---|---|
| Start again when the download is cut | Breaks: it needs one long stretch of signal, and the hills never give it |
| Carry on from the last byte | Works at a cost: it pays for the whole version each time, and a bad byte shows only at the end |
| Send only the difference between two versions | Works at a cost: the smallest download, but a separate file for each pair, such as 6 to 8 and 7 to 8 |
| Small pieces, listed by hash | Our pick |

A version never changes: any new byte makes a new version. So copies of the pieces can sit on a CDN, which is servers near each region, and never go stale.

The cost is many small requests in place of one.

The pieces match the list. But who wrote the list?

## Step 5: Refuse a program that isn't ours {#not-ours}

Someone breaks into the file store. They swap one piece of Frost 8, and write its new hash into the list. Every check on the box still passes, so the box would run their program.

> Think first: Someone breaks into the file store and changes both a piece of Frost 8 and its hash in the list. How would Van 12 know?

The box needs proof of who wrote the list, so sign it.

Priya's change is reviewed, and a build service builds it. It signs the list with a private key that never leaves it. Every box was fitted with the matching public key, which can check a signature but not make one. This is a **digital signature**: a mark only the private key can make, and any box can check.

{{figure: swapped-piece}}

The box checks the signature on the list first, then each piece against the list. The list holds every hash, so one small signature covers every byte. A box runs nothing that fails.

The signed list also holds the program's name and version number. Otherwise someone could serve the old, truly signed list of Frost 5 and call it Frost 8.

| Option | Verdict |
|---|---|
| Download over HTTPS | Breaks alone: we need it, but it only proves which server we talked to, and that server's files were changed |
| Check the hashes in the list | Breaks: whoever changed the piece changed the list too |
| Sign the list where it's built, and check it on the box | Our pick |

The cost is guarding the private key. If it leaks, someone else can sign. So each box also holds a second public key, whose private half is kept offline.

If the first key leaks, we send a message signed with the second. It tells boxes to stop trusting the first key, and brings a new one. The box notes that on disk. But a box with no signal stays exposed until it hears.

A signature says the code is ours. It doesn't say the code is good. And Frost 7 is still the one running.

## Step 6: Survive a power cut in the middle {#power-cut}

The box is copying Frost 8 over Frost 7 when the driver turns the van off. In the morning the disk holds half of each. Neither starts, and there's no alarm.

> Think first: The driver can turn the van off at any moment. How do we replace Frost 7 so the box always has something that starts?

Never touch the version that works. Put Frost 8 in its own folder, next to Frost 7's. A tiny file called `current` names the folder to start. {{fig:two-folders}} shows the box's disk each way.

{{figure: two-folders}}

When every piece of Frost 8 is there, checked and safely on disk, only `current` must change. Editing it in place isn't safe: a power cut could leave it empty. Instead the agent:

1. writes a new tiny file that says 8;
2. flushes it, which means waiting until it's truly on the disk;
3. renames it over `current`.

The file system promises to do a rename as one step. After a power cut, `current` says 7 or 8, never something between. A change that happens fully or not at all is called atomic, so this is an **atomic switch**. Either way, the box has a whole version to start.

A battery in every box wouldn't be enough. That's thousands to buy and replace, and a crash midway would still leave half of each version.

The cost is disk space for two versions. And for a few seconds, between stopping 7 and starting 8, nobody watches the freezer.

Frost 8 is whole, it's ours, and it's switched on. What if it doesn't work?

## Step 7: Go back without asking anyone {#bad-start}

Van 12 switches to Frost 8 and drives off into the hills. Frost 8 can't read this van's older thermometer, so it crashes at every start. Priya can't see it, and couldn't reach the van if she did.

> Think first: Frost 8 crashes at every start, and Van 12 has no signal. Who decides to go back to Frost 7?

The box does. It puts every new version on trial, and judges it alone. Going back to the version that ran before is a **rollback**, and here it needs no network.

{{figure: trial}}

1. Before the switch, the agent writes on disk: "trying 8".
2. Within a minute of starting, Frost 8 must read the thermometer. It must also pass a test of its alarm, run silently so the driver isn't startled.
3. A failed check, or a third crash in a row, ends the trial at once. The agent switches `current` back to 7, which is still in its folder.
4. If Frost 8 stays up for {{trial_min}}, the agent writes "8 is good".

After a failed trial the agent also notes "8 failed here". So it won't try again just because the group should run Frost 8.

What if the agent itself freezes? A watchdog, a timer in the box's hardware, restarts the box when the agent stops resetting it. After any restart, "trying 8" on disk tells the agent where it was. A third unfinished trial also goes back to 7.

The agent keeps watching after the trial too. If Frost 8 starts crashing over and over, it goes back.

One fault is harder to judge: a version that cuts the box off from the network. The box looks healthy, but it would never hear another order. Two things guard against it.

- Frost can't touch the network settings. The agent also limits Frost's memory, processor and data, so Frost can't starve it.
- In its first month on a new version, a box that goes {{touch_days}} without reaching the cloud goes back. A deadline of an hour would undo a healthy Frost 8 in every van that drove into the hills.

The cost: a trial sees only what shows in {{trial_min}}. Some vans go back for no fault of Frost 8, such as one switched off during three trials, or away for more than a week. Once it's in touch, Priya can ask it to try again. And a van that really was cut off stays out of touch until the deadline.

One van can now look after itself. But the team has no idea how it went.

## Step 8: Show what is running where {#running-where}

Priya asks which vans run Frost 8. The only row we have says what vans *should* run. Van 12 has gone back to Frost 7, and others haven't heard of Frost 8 yet.

> Think first: Every van should run Frost 8. What must the screen show so Priya knows what each one really runs?

The box tells us at each check-in, in the same call that asks what to run. It sends the version it runs, how its last trial ended, and its health: free disk, free memory, and how often Frost has restarted.

The control service saves that in one row per box, with the time. This is the **reported state**: what the box last said about itself, and when.

The fleet screen puts three things side by side: what a box should run, what it last said, and when it said so.

{{figure: fleet-screen}}

In {{fig:fleet-screen}}, Van 31 said Frost 7 three days ago, and it may have switched since. We don't know, and the screen says so by showing the age. A row is news from the last contact, never a fact about now.

A red light for each silent box wouldn't help. Vans lose signal every day, so the screen would always be red.

The cost is two small writes a minute from each box: its row here, and one row for the minute's summary of every sensor. For all {{fleet}}, that's {{cloud_writes}}.

One database takes {{db_writes}}, so there's plenty of room for the writes. Storage is a separate limit, and Go deeper covers it. A van back from the hills also has days of messages to send. The message service makes each box send them at a limited pace.

Priya can now see the damage a bad version did. She'd like to see it before every van has that version.

## Step 9: Try Frost 8 on a few vans first {#few-first}

Rewind to the morning of the release. One row offers Frost 8 to {{vans}} at once. Say it has a fault that takes an hour to show. It passes every trial, and by then it's in every van that has signal.

> Think first: Frost 8 passes its trial, but may still have a fault that shows after an hour. How do we keep it from reaching every van?

Open the group in waves. The row becomes a rollout: Frost 8 for a share of the vans, and Frost 7 for the rest.

The first wave is 5 in 100, about {{first_wave}}. Then 30 in 100, then all. This is a **staged rollout**.

Which vans go first? The control service hashes the van's name together with the rollout's name. Here the hash is a number from 0 to 99, and the same names always give the same one. Vans with a number below 5 are in the first wave. {{fig:waves}} draws the hundred places.

{{figure: waves}}

A van keeps its number for the whole rollout. So a wider share only adds vans, and never takes Frost 8 away from one that has it. The next rollout deals new numbers, so the same vans don't always go first.

A rollout service opens the next wave when the last one has done well.

Testing on vans in our own yard is worth doing first. But they never meet the old thermometers and the bad roads.

The cost is time. A full rollout takes days, and two versions run side by side until it ends.

"Done well" sounds simple. For now, say it means that every van in the wave reported good.

## Step 10: Tell a quiet van from a broken one {#quiet-vans}

Two days later, 140 of the 200 vans in the first wave have reported good, and are still in touch. One, Van 12, went back. The other 59 are silent. Are they in the hills, or did Frost 8 break them?

{{figure: quiet-count@reported}}

> Think first: 140 vans report good, 1 went back, and 59 are silent. Do we open the next wave?

We can't tell yet, and the simple rules all fail.

| Option | Verdict |
|---|---|
| Wait for every van to report | Breaks: some are away for weeks, so no wave ever ends |
| Count only the vans that reported | Breaks: a version that knocks boxes off the network looks perfect, because the broken ones never report |
| Count every quiet van as broken | Breaks: vans go quiet every day, so every rollout stops |
| Compare the silent vans that switched to Frost 8 with silent vans on Frost 7 | Our pick |

So make silence mean something. First, find out who began. Just before it switches, a box asks "may I switch now?". The control service writes that down before it says yes.

{{figure: may-i-switch}}

1. Van 40 holds Frost 8, has signal, and asks to switch.
2. The control service writes "Van 40 is switching".
3. It says yes.
4. Van 40 switches, and the trial runs.
5. Van 40 reports how it went. If it never does, we know it went silent after the yes.

Of the 59 silent vans, 50 never asked. They still run Frost 7, so they say nothing about Frost 8. Only 9 began and then went quiet.

Here "quiet" means that a van began, and we've had no word from it for a full day now. A van that said "good" and then fell silent is quiet too. Otherwise a fault that cuts vans off after an hour would never show, because they all passed their trials.

Next, compare over the same time. All 150 began on the first day. So take vans on Frost 7 that were in touch that day, and count how many have been silent for a day now. It's 6 in 100, or 9 for every 150 vans. Side by side, below, they match: it's the usual silence.

{{figure: quiet-count@who-began}}

Vans left on the old version, to compare the new one with, are a **control group**.

Now the rollout service has a rule it can follow. It opens the next wave after {{wave_days}}, once at least {{enough_boxes}} have finished a trial. It stops the rollout if either limit is passed:

- more than 2 in 100 of the vans that began went back, in the trial or later;
- the quiet share on Frost 8 is more than twice the share on Frost 7.

We chose these limits so that ordinary bad luck in 150 vans rarely passes them. Both counts are taken again every hour until the rollout ends, so a fault that shows late still counts.

Here, 1 van in 150 went back, and 9 went quiet against a usual 9. Priya reads why Van 12 went back: its old thermometer. Vans like it are safe on Frost 7, so the next wave opens.

Vans still away don't hold it up. They get their turn when they come back.

{{figure: quiet-count@bad-day}}

In the bad rollout at the bottom, 45 of the 150 go quiet, five times the usual, so it stops. Yet hardly a van reported a failure.

The cost: a van holding Frost 8 waits for signal before it switches. And {{enough_boxes}} are not many. A fault that hits 1 van in 100 shows in none of them {{missed_hundredth}} of the time.

When it does show, it's still under our limit of 2 in 100, so nothing stops by itself. That's why a person reads the reason for every van that went back.

Frost 8 looks good, and the second wave opens. Then comes the first hot day.

## Step 11: Take Frost 8 back {#take-back}

On the first hot afternoon, vans on Frost 8 sound far more alarms than vans on Frost 7. Frost 8 misreads the thermometer when the freezer works hard. It never crashes, so no box sees anything wrong.

{{figure: hot-afternoon}}

> Think first: Frost 8 never crashes, but it sounds false alarms on hot days. Many vans have it. How do we take it back?

A box can catch a crash. Only a look across the fleet can catch this. So here the cloud decides, by changing the same row:

1. The rollout service compares alarms per hundred vans on the two versions, as it compares silence. They're far apart, so it stops the rollout.
2. Priya takes Frost 8 back. The row now says Frost 7 for every van.
3. Vans with signal hear it within {{checkin_every}}. Most switch at once, because Frost 7 is still in its folder. {{fig:four-vans}} follows four vans.

{{figure: four-vans}}

Compare alarms in both directions. Far fewer alarms on Frost 8 would be worse: food thawing with nobody told. But real thaws are rare, and a few hundred vans may not see one in two days. So the comparison can miss this, and the alarm test in every trial matters more.

Could a new wave open just as Priya stops the rollout? Both change the same row. A wave opens only if the row still says "running". The database checks that and makes the change in one step. So a stop can't be overtaken.

A fix can follow as Frost 9. Waiting for it first would mean false alarms until it's built and tested.

The cost: a van in the hills that already runs Frost 8 keeps it, false alarms included, until it has signal. The fleet screen lists those vans, so someone can phone the drivers. And a van that jumped from Frost 5 straight to 8 has no Frost 7 folder, so it must download the pieces it lacks.

## The final design {#final}

Here's the whole system. The sensors, the alarm, the watchdog, Frost, the agent and their storage, with the outbox, are in the van. The rest is in the cloud.

{{figure: map}}

Two flows run through it. The first is a normal update: Frost 8 reaches Van 40.

{{figure: flow-update}}

The second is one day of readings in the same van.

{{figure: flow-day}}

Here's what is kept, and where.

{{figure: stores}}

## In the interview {#interview}

Spend your 45 minutes on how a box recovers alone, and on what silence means.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the devices, how long they're offline, what happens if the program stops |
| 8 | Steps 1 to 3: decide in the van, keep the news, let boxes ask |
| 10 | Steps 4 to 6: pieces, a signed list, two folders |
| 7 | Step 7: the trial, and going back alone |
| 15 | Steps 8 to 11: the fleet screen, waves, quiet vans, taking a version back |

Expect a push on one of these:

- What if the new version breaks the box's own network?
- How do you update the agent?
- How many vans are enough to decide?
- Frost 8 saved its settings in a new form. Can you still go back?
- A box is stolen. What can the thief do?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one version to one van, and added a part each time it got stuck.

1. No signal: decide in the van, and keep the news in an outbox.
2. A van that can't be called: write down what it should run, and let it ask.
3. A cut download, and files that may not be ours: small pieces, on a signed list.
4. A power cut: a new folder, and one small switch.
5. A bad version: a trial on the box, and a way back with no network.
6. Thousands of vans: waves, and silence compared with vans on the old version.
7. A fault no box can see: stop the rollout, and change the row back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### How many vans are enough to decide {#gate}

A wave with no failure doesn't prove a version good. {{fig:clean-trials}} shows the chance that {{enough_boxes}} all pass although the fault is there.

{{figure: clean-trials}}

A fault in 1 van of 20 almost never hides. One in 100 often does, and one in 1,000 nearly always does. So each wave is bigger than the last: the second brings Frost 8 to {{second_wave}}, where rarer faults show.

Seeing a fault isn't the same as stopping on it. A limit of 2 in 100 lets a fault in 1 van of 100 through by design, in every wave. Those vans are already back on Frost 7, and each one sends its reason. A few with the same reason are worth a stop by hand, even under the limit.

The quiet limit has a gap too. Say a fault cuts off 5 vans in 100. The quiet share rises from 6 in 100 to about 11, which is under twice the usual in every wave, however big. So tighten the limit as waves grow. Luck evens out over hundreds of vans, so from the second wave on we stop above one and a half times the usual, here 9 in 100.

A fault that cuts off fewer than about 3 in 100 still slips through. If it shows in the first month, those vans go back by themselves after {{touch_days}}, and say why. Healthy vans on long trips do that too, so these don't count towards the 2 in 100. Someone compares their number with vans on Frost 7 that were away as long.

A healthy version can be unlucky too: a storm takes out one region's signal. So the comparison must be fair. Pick Frost 7 vans that had signal in the same hours, in the same regions, with the same thermometers. If a good rollout still stops, a person looks and lets it go on.

For an urgent security fix, shorten the waits to an hour or so, but keep a first wave. A fix that breaks every box at once is worse than the hole.

### Updating the agent itself {#agent-update}

The agent watches over Frost. Who watches over the agent, and the operating system under it? If a new one can't start, nothing is left to go back.

So the disk holds two whole copies of the system, each with its agent. The **bootloader**, the small program that runs first when the box is switched on, picks which one starts.

{{figure: two-systems}}

The new copy gets three tries, counted by the bootloader, not by the agent. A try fails if the agent never starts, and the watchdog covers a freeze. After the third failed try, the old copy starts. Switching the van off later doesn't count.

Reaching the cloud is a separate test. The new copy counts as good only after it has called home once, because we could never fix an agent that can't. After {{touch_days}} without that, the agent tells the bootloader to start the old copy. Update the agent rarely, and in smaller waves than Frost.

### When Frost 7 can't read what Frost 8 saved {#saved-files}

Frost keeps settings on disk, such as each freezer's alarm temperature. Frost 8 wants to save them in a new form. If it does, and the van goes back, Frost 7 can't read its own settings.

{{figure: saved-forms}}

{{fig:saved-forms}} spreads the change over two versions. Frost 8 reads both forms, but still writes the old one. Only Frost 9 writes the new form, and it can go back to 8 safely. A van that jumps from 7 to 9 keeps a copy of its old settings in 7's folder, for the way back.

### New, stolen and retired boxes {#which-box}

Each box makes its own private key when it's first switched on, and the key never leaves it. The installer scans the box's number, and adds it to a list with its group, such as vans. The control service trusts a new key only if its box is on that list.

From then on, the box proves who it is with that key on every call. When a box is stolen, we block that one key, and no other box changes. A retired box is blocked the same way.

Encrypt the disk with a key held in the box's security chip, and keep nothing on it that opens other boxes.

Someone could also serve an old version that we truly signed, but that has a known hole. So each signed list also says the lowest version we still allow. The box remembers the highest such number, and refuses anything below it.

Raise that number only in a later version, once the fix has proved itself. If Frost 8's own list refused everything below 8, a box could never go back to Frost 7.

### Several programs on one small box {#shared-box}

A store's box may run Frost and a door counter. Give each program a limit on memory, processor and disk. Then a program that leaks memory is stopped at its own limit, and can't starve the agent or its neighbour.

A **container** packs a program with the files it needs, runs it with limits, and keeps it apart from others. Each one costs some memory and disk. With 1 GB, a few are fine. On much smaller devices, run plain processes with the same limits.

Some boxes may have a different kind of chip. Build the version once for each kind, with a signed list for each, and the box asks for the one that matches.

### Asking one van for its raw readings {#raw-request}

A customer disputes a delivery, and someone wants the raw readings of Tuesday morning. We can't call the van, so use the row again. The request goes into the box's own row, and the box picks it up at its next check-in.

A week of raw readings is {{raw_week}}, far too much to send. So a request names one sensor and a few hours. An hour of one sensor is {{sensor_hour}}. The box sends it in pieces after alarms and summaries, and refuses a request that would eat the month's plan.

If the van was away for more than a week, the readings are overwritten. The request then ends with "gone", not with silence.

### When the cloud is down {#cloud-down}

Frost keeps watching, alarms sound, and outboxes fill. But nobody can start or stop a rollout, and a van that wants to switch waits.

So keep three copies of the fleet record, in different places. A change to a rollout counts only once two of them have it, because losing a "stop" would be dangerous.

The same goes for "Van 40 is switching". If that note were lost, a van that then fell silent would look as if it never asked. An ordinary check-in may be lost, since every box sends a new one within {{checkin_every}}.

If the main copy fails, a box might hear from one that's behind. So each change to a rollout gets a number that only goes up, and the box keeps the highest it has seen.

{{figure: older-order}}

When the cloud returns, every box would call at once with a full outbox. So each box waits a random time first, and longer after each failure.

### Many regions, and a million boxes {#many-regions}

Some countries want their data to stay inside them. So each region has its own message service and database, and alarms and summaries stay there. The fleet record is shared. It says what runs where, and holds no readings.

For our fleet, minute summaries add up to {{summaries_kept}} over {{keep_days}}. One database reaches its limit on storage long before its limit on writes. So split the table by day. Once a day is that old, keep one summary an hour from it, and drop the rest in one go. If space runs short, do it sooner.

A store with thirty boxes shouldn't download Frost 8 thirty times. One box fetches the pieces, and the others copy them over the shop's own network. The signature makes that safe.

At {{big_fleet}}, the first thing to break is the writes: {{big_writes}}, more than one database takes. Split both tables by box id, since almost every call is about one box.

Then replace asking every minute with an open connection, over MQTT for example. A box speaks only when something changes. It still asks for its desired state each time it connects.
