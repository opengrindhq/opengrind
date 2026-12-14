## The question {#question}

A testing team wants a service that photographs one web page in dozens of browsers and screen sizes at once. They compare the pictures to see how the page looks everywhere. One request may cover many devices, and the results should arrive within a few minutes, grouped by test run.

{{figure: question}}

Here's a problem to keep in mind. Priya, a tester, sends a run of forty devices. Within a minute, 39 pictures are back. The fortieth, Safari on the small iPhone, never comes back.

When is her run finished, and what does she see? Step 9 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Which browsers and screen sizes? | Chrome, Firefox, Edge and Safari on desktop, Chrome on Android and Safari on iPhone. The team picks the sizes for each run. |
| Real phones, or phones simulated on a computer? | Simulated is fine for now. |
| Must desktop browsers run on Windows? | Not yet. Linux draws text a little differently, and that's fine for now. |
| The whole page, or only what fits on the screen? | The whole page, top to bottom. |
| How fast is "a few minutes"? | A usual run of {{devices_per_run}} done within {{target_minutes}}. |
| How do testers get the results? | On a page for the run, and through the API, the interface a program calls. A script may also give us an address to call when its run ends. |
| How long do we keep the images? | {{retention_days}}. Older runs can go. |

So the service captures a page on each device, keeps each run's images together, and says plainly which captures failed, and why.

We'll follow one run all the way. Priya tests the checkout page of Fernleaf, a small online shop. After a style change, her build script, the program that builds and tests her code, sends the page with {{devices_per_run}}. Ten of them need Safari.

The service runs {{runs_day}}, and keeps images for {{retention_days}}.

Real phones, pages behind a sign-in, and comparing each image with the last run's can come later.

## The numbers that matter {#numbers}

Five numbers decide this design, each worked out in the step that needs it.

| Number | What it decides |
|---|---|
| {{serial_minutes}} for a run, one capture after another | One machine is too slow, so a run is split into many jobs |
| {{browsers_busy}} at once in the busiest hour | How many machines each kind of worker needs |
| {{image_bytes_day}} of images a day | Images go in a store for files, not in the database, and expire |
| {{worst_capture_s}} of attempts for one capture | How many times we try a capture before giving up |
| {{big_drain_min}} to clear one big customer's batch | One line in order of arrival is unfair, so teams take turns |

## Step 1: Capture one page on every device {#capture-loop}

Priya sends the checkout page and her list of browsers and sizes, and wants a picture on each. Start simple.

> Think first: What's the simplest way to get a picture of the checkout page on each of Priya's devices?

Use one server, a computer that answers requests, and make it a Mac. A Mac runs all four desktop browsers. It also runs the iPhone simulator and the Android emulator, programs that act like a phone on a computer. So one Mac can take every picture Priya asks for.

The server works through her list in turn. For most devices, it starts a **headless browser**: a real browser that runs without a screen, driven by a program.

It sets the window to that device's size and loads the page. Once the fonts and images are in, it takes a picture of the whole page and saves it to its disk.

Safari is the exception. It has no headless mode, so it runs on the Mac's signed-in desktop. Its driver captures only what's on the screen, so the server scrolls and stitches the pieces together.

When the last picture is done, it sends them all back in its answer.

Why not take one picture and resize it? A page lays itself out again at each width: a menu folds away on a phone. And each browser draws fonts a little differently, which is part of what Priya is testing.

{{figure: one-by-one@capture-loop}}

The cost is time. A capture takes about {{capture_s}}, from starting the browser to the finished image. One after another, Priya's run takes {{serial_minutes}}, as {{fig:one-by-one}} shows. And her build script holds its request open for all of it.

## Step 2: Answer at once and keep the run {#run-id}

Priya wants to look at her results later. Yet her script waits {{serial_minutes}} on one connection. If that connection drops, the whole run is lost.

> Think first: Priya's script waits on one connection for the whole run. What should the server answer, and when?

Answer at once, and do the work after. The server gives the run an id, writes it down, and replies with that id straight away. The pictures are taken in the background.

{{figure: api-call}}

A webhook is an address on Priya's side that we call when her run ends. We keep it for later.

```text
POST /runs
  page:      the checkout page's address
  devices:   Chrome at laptop width, Safari on the small iPhone, ...
  webhook:   the address to call when the run ends
reply, at once:
  202 Accepted, run id fern-checkout-a7
```

Where does the run live? In a database, a store that keeps data as rows in tables and survives a restart. The server writes one row for the run, and one row per capture, marked waiting. As each picture is taken, its row becomes done, with the image's name.

{{figure: run-rows@run-id}}

Work that carries on after its request has been answered is an **asynchronous job**. Priya's script now asks for the run by its id every few seconds. Her run page shows the same rows.

| Option | Verdict |
|---|---|
| Keep the connection open and send each picture as it comes | Works at a cost: a dropped connection still loses the run, and there's nothing to look at later |
| Answer with a run id, and keep the run in a database | Our pick |

The script must now ask again, or wait to be told. And the run itself still takes {{serial_minutes}}, against the {{target_minutes}} asked.

## Step 3: Take the pictures side by side {#fan-out}

One capture after another takes {{serial_minutes}}. The team asked for {{target_minutes}}.

> Think first: Priya's {{devices_per_run}} take {{serial_minutes}} one after another. How do we get them done within {{target_minutes}}?

A faster machine won't do it: most of a capture is waiting for the page to load. What helps is many browsers at once.

So split the run into one job per capture. A job is a small note: this run, this page, this device. The server puts the jobs on a queue, a list of waiting jobs that many machines take from, each job to one taker. It writes the capture rows first, so every job has a row to update.

Worker machines, the ones that do the jobs, each run a few browsers. When a browser is free, it takes the next job from the queue, captures, and takes the next.

{{figure: queue-take}}

Splitting one request into many small jobs that run side by side is **fan-out**. Priya's {{devices_per_run}} now run at the same time. Her run takes about one capture, plus any wait on the queue.

{{figure: one-by-one@fan-out}}

How many browsers do we need? Our {{runs_day}} make {{captures_day}}.

Spread over a day's seconds, that's {{avg_captures}}.

Work bunches up in office hours and after code merges. So the busiest hour runs at {{peak_factor}} that average: {{peak_captures}}.

Each capture holds a browser for {{capture_s}}. So at peak, {{browsers_busy}} are busy at once.

{{figure: busy-browsers}}

| Option | Verdict |
|---|---|
| One big machine running many browsers | Breaks: each browser needs its own memory, and a Linux worker runs only {{browsers_per_linux}} |
| The server sends each job to a worker it picks | Works at a cost: it must know at every moment which worker is free |
| A queue that workers take from when they're free | Our pick |

The queue is one more part to run. In return, a busy worker simply doesn't ask, and growing means starting more workers.

For now, picture every worker able to run every browser. And each picture lands on the disk of whichever worker took the job.

## Step 4: Send each job to a machine that can run it {#pools}

A cheap Linux worker takes one of Priya's Safari jobs. It has no Safari. Safari, and the iPhone simulator, run only on a Mac.

> Think first: A Linux worker takes Priya's Safari job. What should decide which machine takes which job?

Letting a worker skip jobs it can't run doesn't help. Every Linux worker reads past the same Safari jobs, again and again, while those jobs wait for a Mac.

Instead, keep two kinds of machine, each with its own queue. The Linux machines run Chrome, Firefox, Edge and the Android emulator. The Macs run Safari and the iPhone simulator. The server knows each job's browser when it makes the job, so it puts the job on the right queue.

{{figure: wrong-machine@one-queue}}

{{figure: wrong-machine@two-queues}}

A set of machines of one kind, taking jobs from the same queue, is a **worker pool**. Each pool is sized on its own.

Of the {{browsers_busy}} busy at peak, about {{mac_busy}} need Safari. The other {{linux_busy}} run on Linux.

We size each pool to be only {{util}} busy at peak, so a sudden rush has room. The Linux pool then holds {{linux_browsers}}.

At {{browsers_per_linux}} a worker, that's {{linux_machines}}.

Safari allows only one automated session on each machine. So a Mac is split into virtual machines, each a whole computer run as a program, with one Safari each. That gives {{browsers_per_mac}} per Mac.

The Mac pool then needs {{mac_machines}}, or {{mac_browsers}} in all.

The Android emulator needs far more memory than a browser, so in practice it gets a few bigger Linux machines.

| Option | Verdict |
|---|---|
| Make every worker a Mac | Works at a cost: a Mac costs several times a Linux machine, and three jobs in four don't need one |
| One queue, and a worker puts back jobs it can't run | Breaks: Linux workers keep taking and returning Safari jobs, and Priya's Safari pictures wait |
| One queue per kind of machine | Our pick |

Now there are two pools to watch, and the small, expensive Mac pool runs short first. And Priya's pictures sit on disks in both pools, where her run page can't reach them.

## Step 5: Keep each run's images together {#shared-store}

Priya's {{devices_per_run}} are on the disks of up to forty different workers. Her run page has to show them as one set.

> Think first: Priya's pictures are on many workers' disks. Where should they go so her run page can show them together?

The run page can't ask each worker for its picture. When a worker is replaced, its disk and its pictures go with it.

So each worker uploads its picture to **object storage**: a store for files by name, which grows without limit and costs little per byte. The name holds the run and the device, such as `fern-checkout-a7/safari-small-iphone.png`. So a run's images sit under one folder.

{{figure: scattered@disks}}

{{figure: scattered@one-folder}}

The worker writes that name into the capture's row. The run page reads the rows, then loads each image straight from storage. It uses a signed link, one that works for a short time. The database keeps the facts about an image; storage keeps the image itself.

How much is that? At {{image_bytes}} each, our captures add {{image_bytes_day}} a day.

| Option | Verdict |
|---|---|
| Store the images in the database | Works at a cost: {{image_bytes_day}} of images a day swell the database, its backups and its copies |
| One shared disk that every worker writes to | Works at a cost: one server every worker depends on, which we must size and keep up |
| Object storage, with the run in each image's name | Our pick |

We keep images for {{retention_days}}, so storage holds about {{stored_bytes}} at any time. An expiry rule on the storage deletes each image when the keep period ends. Without it, the pile would grow every day, as {{fig:storage-growth}} shows.

{{figure: storage-growth}}

A nightly job deletes the old runs and their capture rows too, so the database stays small.

But nobody knows when the last image lands, so Priya's script keeps asking.

## Step 6: Know when a run is finished {#finish-run}

Priya's run has 38 captures done. The last two finish at the same moment, on two workers. Each one, in one transaction, marks its row done and counts the done rows.

A transaction is a group of changes the database applies whole or not at all. It ends with a commit, the moment its changes are saved. Until then, no other transaction sees them.

> Think first: The last two of Priya's captures finish together on two workers. Who decides the run is finished?

Counting rows goes wrong here. Neither transaction has committed yet. So each sees the 38 from before, plus its own row: 39. Each stops short, and nobody marks the run finished.

{{figure: last-two@counting-rows}}

So keep the count on the run's row instead. The run row knows how many captures it asked for, and how many have finished. In one transaction, a worker marks its capture done and adds one to that count. If the new count reaches the total, the same update marks the run finished.

```sql
BEGIN;
UPDATE captures SET state = 'done', image = :name
 WHERE run_id = :run AND device = :device;
UPDATE runs SET finished = finished + 1,
       state = CASE WHEN finished + 1 = asked
                    THEN 'finished' ELSE state END
 WHERE id = :run
 RETURNING finished, state;
COMMIT;
```

`RETURNING` hands back the row's new values. Two transactions that change the same run row take turns. B's update waits until A's commits, then adds one to A's result. So A reads back 39, and B reads back 40, with the run already marked finished.

{{figure: last-two@one-update}}

Since one statement fills the count and closes the run, a crash can't leave a full count on an open run. B then calls Priya's webhook, and notes on the run row that the call went out.

{{figure: run-rows@finish-run}}

Gathering many jobs' results back into one, and knowing when the last one is in, is **fan-in**.

| Option | Verdict |
|---|---|
| Commit first, then count the done rows | Works at a cost: the last one is never missed, but both may see 40, so marking the run finished must itself be conditional |
| The server checks every open run every few seconds | Works at a cost: a scan of every open run, again and again, and each run ends up to one scan late |
| A count on the run row, changed in the capture's transaction | Our pick |

At peak that's {{peak_captures}} run-row writes, spread over many runs, so no single row is busy. If B dies before its call, the note lets a sweeper, a small job that runs every minute, make the call later.

But what if a worker dies holding Priya's Safari job for the large iPhone? Then her count stops at 39, and the run never finishes.

## Step 7: Retry a capture that fails {#retry}

Halfway through Priya's Safari capture on the large iPhone, its Mac restarts. Nobody reports anything. If the job left the queue when the Mac took it, the job is gone.

> Think first: The Mac holding Priya's Safari job for the large iPhone restarts and says nothing. How does the job get done?

The worker can't retry it: the worker is what died. So the queue must keep the job until the work is done.

| Option | Verdict |
|---|---|
| The worker retries inside itself | Breaks: a worker that dies takes its retries with it |
| The server watches each worker's heartbeat, a short "still alive" message every few seconds, and reissues a silent worker's jobs | Works at a cost: one more part, tracking every worker and every job it holds |
| The queue hides a taken job, and shows it again if it isn't deleted in time | Our pick |

When a worker takes a job, the queue hides it from other workers for {{lease_s}}. That hold is called a lease, and its length is the **visibility timeout**. The worker deletes the job once the image is stored and the row is updated.

If the lease runs out first, the job shows up again for another worker. The queue also counts how many times it has handed the job out.

{{figure: lease}}

A worker that is still alive can do better than wait out the lease. If the page fails to load within {{attempt_timeout_s}}, the worker saves the error on the capture's row. Then it puts the job back, hidden for a short delay, longer each time, up to {{max_delay_s}}.

A page that loads but never goes quiet still gets its picture, with a note (see Go deeper).

Why wait at all before a retry? Suppose Fernleaf's site is down for ten seconds. A job put back at once would burn all {{max_attempts}} in that time. A short, growing delay rides it out.

How long can one capture take? We give up after {{max_attempts}}. The page timeout plus the longest delay fills one lease. Starting the browser and saving the error add a few seconds, so an attempt takes about {{lease_s}}, whether it fails loudly or dies in silence.

{{figure: retry-budget}}

So the attempts take about {{worst_capture_s}}, plus any wait on the queue. That fits inside the {{target_s}} asked, with a small margin. A slow page that does load finishes inside its timeout, before its job reappears.

The cost: a worker that is slow but alive can still run past its lease. Then a second worker takes the same job, and both finish it.

## Step 8: Count a capture once when it runs twice {#count-once}

Worker A loads the large iPhone page. Then its Mac freezes, and its upload stalls past the lease. Worker B takes the job and finishes it. Then A wakes up, and finishes too.

> Think first: Two workers finish the same capture. How do we count it once?

With step 6's update, both add one for the large iPhone. The count reaches 40 while Priya's Firefox capture is still running. The run is marked finished, and her script fetches a set with a hole in it.

{{figure: twice@both-count}}

So make finishing conditional: it happens only if the row is in the state we expect. Mark the capture done only if it is still waiting. Add one to the run only if that changed a row.

```sql
WITH changed AS (
  UPDATE captures SET state = 'done', image = :name
   WHERE run_id = :run AND device = :device
     AND state = 'waiting'
   RETURNING run_id)
UPDATE runs SET finished = finished + 1,
       state = CASE WHEN finished + 1 = asked
                    THEN 'finished' ELSE state END
 WHERE id IN (SELECT run_id FROM changed)
 RETURNING finished, state;
```

This is one statement, so it is one transaction. Its first part marks the capture. Its second part touches the run only if the first part changed a row.

The second finish finds the row done already, changes nothing, and adds nothing. Doing a thing twice with the same effect as doing it once is **idempotency**.

{{figure: twice@once}}

Both workers write the same image name, so the second upload replaces an equal picture.

| Option | Verdict |
|---|---|
| Make the lease much longer | Works at a cost: a dead worker's job waits that much longer, and a frozen worker can still outlast it |
| Keep extending the lease while the worker works | Works at a cost: a good habit, but a frozen worker stops extending, loses the lease, and can still wake and finish late |
| Finish only if the row is still waiting | Our pick |

The price is small: the slower worker's work is thrown away. That leaves one problem, a capture that fails every time.

## Step 9: Finish a run when one capture keeps failing {#give-up}

This is the problem from the question. Priya's new page has a script that crashes Safari on the small iPhone, every time. Each attempt fails, and her run sits at 39.

> Think first: Priya's Safari capture on the small iPhone fails on every attempt. When is her run finished, and what does she see?

Retrying until it works means the run never ends. Dropping the capture is no better: Priya would see 39 pictures, and couldn't tell why a fortieth is missing.

{{figure: attempts@tries}}

So after {{max_attempts}}, the queue moves the job to a **dead-letter queue**: a queue of jobs given up on, kept for people to look into.

A queue only holds jobs; it can't change rows in our database. So we add a small program, the dead-letter reader, which takes each given-up job. It runs step 8's statement with failed in place of done. If the row is still waiting, it becomes failed, and the run's count goes up by one.

{{figure: attempts@given-up}}

The reason comes from the row. Each failing worker saved its error there before putting the job back. A row with no error means the machine died each time, so it says the machine was lost.

The failed capture counts toward the finish like a done one. So the reader's update brings Priya's count to the total, and marks the run finished. The reader then calls her webhook. The run ends as 39 captured and 1 failed.

{{figure: run-page}}

That answers the problem. Her run finishes once the fortieth capture is given up. Her page shows 39 pictures, a failed tile with its reason, and a button to try again.

The button runs one transaction. It sets the row back to waiting, but only if the row is still failed. Only if that changed a row does it take one off the count, reopen the run and queue the job again. So a double click changes nothing the second time.

The cost: a capture that fails for good holds a Mac for {{max_attempts}} first. Priya learns of it after about {{worst_capture_s}} of attempts, plus any wait on the queue.

Every capture now ends. But in each pool, every job still waits in one line, in the order it came.

## Step 10: Keep a big batch from blocking everyone {#fair-share}

Orchard, a big shop, submits a run for each of its {{big_pages}} at once. Each run has {{devices_per_run}}.

With {{safari_share}} of those on Safari, that puts {{big_safari}} on the Mac queue.

From step 4, the Mac pool runs {{mac_browsers}} at once, and each job holds one for {{capture_s}}.

So the pool needs {{big_drain_min}} to clear the batch, and Priya's ten Safari jobs land just after it.

> Think first: Orchard drops {{big_safari}} on the queue just before Priya's ten. How long does Priya wait, and how do we fix it?

{{figure: big-batch@one-line}}

Her run finishes well after the {{target_minutes}} asked, though she did nothing wrong.

| Option | Verdict |
|---|---|
| Add Macs | Works at a cost: Macs sized for one customer's rare batch sit idle the rest of the day, at Mac prices |
| Let small runs go first | Works at a cost: a big run can wait for ever behind a stream of small ones |
| Each team in turn | Our pick |

Give each team its own queue in each pool. Each one keeps the lease and the dead-letter queue from before. A list of the teams with jobs waiting sits beside them, in a small shared store that every server and worker reaches.

A free browser takes the next team from that list, and one job from its queue. If that queue is now empty, the team leaves the list. That runs as one script on the store, a few steps it does as one, so a job added in between is never stranded.

So Priya's jobs start as soon as some of the next browsers come free, not after Orchard's batch. Serving each waiting team in turn like this is **fair queuing**.

{{figure: big-batch@by-team}}

Orchard's batch now takes longer while other teams are busy, but a quiet pool gives it every free browser. The price is many queues to create and remove.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's Chrome capture at laptop width, on a normal day.

{{figure: flow-run}}

1. Priya's script sends the checkout page and her {{devices_per_run}}, and gets a run id back at once.
2. The server writes the run's row and a waiting row per capture.
3. It puts each job on Fernleaf's queue in the right pool.
4. A free Linux browser takes her Chrome job. The queue hides it for {{lease_s}}.
5. The worker captures the page at that size, and uploads the image under the run's folder.
6. One statement marks the capture done if still waiting, and adds one to the run's count. The worker deletes the job.
7. The update that reaches the total also marks the run finished. That worker calls Priya's webhook.
8. Priya's run page loads each image from storage.

The second is a capture that fails, and is tried again.

{{figure: flow-retry}}

1. A Mac takes the Safari job for the large iPhone. The page fails to load within {{attempt_timeout_s}}.
2. The worker saves the error on the capture's row.
3. It puts the job back after a short delay. A dead worker's lease would run out instead.
4. Another Mac takes it. If it succeeds, the run counts it once.
5. If it fails {{max_attempts}}, the queue moves it to the dead-letter queue.
6. The dead-letter reader takes it.
7. If the row is still waiting, the reader marks it failed and adds one to the run's count.
8. If that finishes the run, the reader calls the webhook. Priya sees the failed tile and its reason.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: splitting the run, knowing when it's done, and failures. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which devices, whole page, how fast, how results come back |
| 8 | Steps 1 and 2: one Mac in a loop, then a run id and rows |
| 12 | Steps 3 to 5: jobs on a queue, two pools, images in storage |
| 15 | Steps 6 to 9: finishing a run, retries, counting once, giving up |
| 5 | Step 10: a big batch and taking turns |

Don't open with arithmetic. Say the run size and the time asked, then do each sum when it decides something.

Expect a push on one of these. Each is answered under Go deeper.

- When is a page ready for its picture?
- These are strangers' pages. How do you run them safely?
- How do the pools grow and shrink?
- A run never finishes. How do you find it, and close it?
- The build script sends the same run twice. What happens?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Priya's run from her request to her page of images.

1. One Mac took every picture in turn, and a run id let her script stop waiting.
2. Too slow: a job per capture on a queue, taken by many browsers at once.
3. Safari only on Macs: two pools, each with its own queue.
4. Pictures on many disks: object storage, a folder per run.
5. Knowing when it's done: a count on the run row, changed in one transaction.
6. A worker that dies: the queue hides a taken job, and shows it again.
7. A job finished twice: finish only if the row is still waiting.
8. A capture that always fails: a dead-letter queue, a failed tile, and a run that still ends.
9. A big batch: each team in turn.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When is a page ready for its picture? {#page-ready}

A page is never simply loaded. Its file arrives first, then its styles, fonts and images. Some of it loads only when you scroll down to it.

{{figure: page-ready}}

So the worker waits for two signs. The browser says the page has loaded, and then the network has gone quiet: no new requests for a short while. Then it scrolls to the bottom and back, so images further down load too, and takes the picture.

Some pages never go quiet: a chat widget or a live ticker keeps asking for more. So the wait for quiet has a cap, inside the page timeout. After it, the worker takes the picture anyway and notes that the page never settled.

Only a page that doesn't load at all counts as a failed attempt.

Animations, cookie banners and clocks make one page look different twice. The worker turns animations off, and a run can name parts of the page to hide.

### Running strangers' pages safely {#sandbox}

Every capture runs a stranger's page on our machine. That page could try to reach our database. Or it could call the cloud's metadata address, a private address where each machine fetches its own passwords. So each browser runs in a **sandbox**, a closed-off place to run code we don't trust.

{{figure: sandbox}}

The browser's sandbox reaches the open web and nothing else. Outside it, the worker program alone can reach the queue, the database and storage. It hands the browser a page address, and gets back an image.

We also refuse any page or webhook address that points at a private or internal address. A redirect, a reply that sends the caller on to another address, is checked the same way. Otherwise a stranger could aim our browser, or our webhook call, at our own network.

Each job gets a fresh browser, with caps on time, memory and image size. A page that breaks a cap is stopped and reported as failed. After each capture, the worker throws the browser and its files away.

### Growing and shrinking the pools {#scale-pools}

The busiest hour needs {{linux_machines}}. An average hour needs far fewer, as {{fig:scale-pools}} shows.

{{figure: scale-pools}}

So we use **autoscaling**: adding and removing machines by how much work is waiting. The best signal is how long the oldest job has waited, since a run's promise is about time.

A Linux worker starts in about a minute, so that pool follows the day closely. Macs start slowly and are often rented by the day, so their pool changes slowly and keeps spares. A worker leaving the pool first finishes the jobs it holds.

### A run that never finishes {#stuck-run}

Steps 6 to 9 miss a few cases. A sweeper, a small job that runs every minute, catches them.

The server writes the rows, queues the jobs, then stamps each row as queued. If it crashes before the stamp, a capture may have no job behind it. The sweeper finds rows a few minutes old and still unstamped, and queues their jobs again. Step 8's conditional finish makes a repeat harmless.

A worker can die after its commit and before its webhook call. The run row says the call never went out, so the sweeper makes it.

The database itself can fail over to a standby copy. If that copy lags, the last commits are lost, though their jobs are already deleted. So the database copies each commit to the standby before it answers, at the price of a little time per write.

Last, a deadline: {{deadline_min}} after a run was asked, far past the {{big_drain_min}} the biggest batch takes. The sweeper closes any run still open then. It marks each waiting capture timed out, with step 8's conditional update, so Priya still gets an answer.

### Telling the build script {#webhooks}

A webhook call can fail when Priya's build server is down. So we call again a few times, with growing gaps. Her script can always ask by run id, so a lost call never loses the run.

Each call carries a signature, a code made from the message and a secret only Fernleaf and we share. Her build checks it before trusting that a run really finished.

A script can also send the same run twice, when its first request timed out but did arrive. To make that one run, the script sends an **idempotency key**: an id of its own with each request. The server writes the key in the same transaction as the run's row, under a rule that each team's keys are unique.

If two copies arrive together, one breaks the rule, and answers with the run id the other wrote.

### Other ways {#other-ways}

Safari's engine also runs on Linux without a screen, much more cheaply. It's the same family of engine, but its fonts and behaviour differ from the Safari people use. Its pictures would miss what Priya looks for, so it suits quick checks at most.

Real phones on racks look closer to what people see, but they are slow to reset and break often. Teams use simulators for most runs, and a few real phones for a final check.

Comparing each image with the last run's is a new job per capture, and needs the stable pages from the first deep dive.
