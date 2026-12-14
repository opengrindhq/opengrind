## The question {#question}

A video app lets creators upload from their phones. Each raw upload, the file just as the camera made it, must become versions that play on phones, TVs and slow connections. Creators want a first version soon after the upload, and a word when it's ready and again when the rest are. Design the pipeline that does this, for thousands of uploads an hour.

{{figure: question}}

We follow one creator. Mira cooks on camera, and at 18:00 she uploads a video called Night Market from her phone. It runs {{video_min}} and is {{raw_bytes}} raw.

Here's one problem to keep in mind. Later that evening a festival starts, and at 20:00 uploads jump to {{peak_factor}} the usual rate.

The budget won't let the fleet grow that far, so some work must wait. Whose video waits? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many uploads, and how long is a video? | About {{uploads_per_hour}} on an ordinary day. An average video runs {{video_min}} and is {{raw_bytes}} raw. |
| What must a creator see, and when? | A first playable version within {{first_target_s}} of the upload finishing. The full set can come later. |
| Which versions do we make? | {{renditions}}, sizes and bitrates for phones, TVs and slow links. The lowest plays on anything. |
| How bad is a spike? | About {{peak_factor}} the ordinary rate, for about an hour. The fleet has a budget cap, and new machines take minutes to start. |
| What fails? | Machines die, or the cloud takes them back. Assume {{task_fail_pct}} of tasks lose their machine. |
| How does the creator learn the result? | An event on their page, and a push or an email. |
| Must the upload survive a dropped connection? | Yes. A creator on a phone shouldn't send a big file twice. |

So we're building a pipeline that must:

- take an upload in, even over a connection that drops;
- make a first playable version within {{first_target_s}} of the upload finishing;
- make the other versions after it;
- recover a failed step without redoing the whole video;
- tell the creator when the first version, and then the full set, is ready.

It should also keep the first version on time in a spike, show players only finished pieces, and never leave a second or broken file after a retry.

We're not building live streaming, captions, moderation, the player or the network that serves videos to viewers.

## The numbers that matter {#numbers}

The work here is machine time, not bytes or requests. Encoding, compressing video into a form players can play, is slow.

One second of one version takes {{core_s_per_s}} on average. A core-second is one processor core busy for a second. So one video, all {{renditions}}, is {{video_core_s}} of work.

At {{uploads_per_hour}}, that keeps {{avg_cores}} busy on an ordinary day.

We plan to keep the fleet {{target_util}} busy, which leaves room for noise and a lost machine. With {{cores_per_machine}} each, that's {{baseline_machines}}. So the workers are a fleet sharing one queue, not a few servers.

{{figure: cores@ordinary}}

The bytes are large but steady: {{raw_per_day}} of raw files a day. Raw files and finished versions go in an object store, never a database.

## Step 1: Turn an upload into every version {#one-job}

Each raw upload must become {{renditions}}. Start with the simplest design that does that.

> Think first: Mira's raw file is in the store. What's the least that turns it into every version?

First, the file has to arrive. A small upload service hands Mira's phone a signed address for each part of the file. Each address lets the phone write that part straight into an object store, a store of files by name, such as S3, for a short time.

> Know first: big uploads go in parts. The phone sends the file as numbered parts. A part sent twice just overwrites itself. After a dropped connection, the phone asks which parts arrived and sends the rest.

When the last part lands, the phone tells the upload service. The service writes a row for Night Market in a videos table, and puts a job on a queue. A queue is a list of jobs waiting, which workers take one at a time.

A worker is one encoder, the program that compresses video, running on one core. A machine has many cores, so it runs many workers.

The worker takes the job and reads the raw file. It encodes every version one after another, and writes each to the object store. Then it marks the video ready.

Turning a video into another size, bitrate or format is called **transcoding**.

{{figure: one-worker}}

This is how a small app starts. But Night Market is {{video_core_s}} of work in one job, on one worker. That's about {{one_job_min}}, and nothing plays until the last version is done.

Mira waits over an hour to see anything. That's the first thing to fix.

## Step 2: Make one version playable first {#first-version-first}

Mira wants to see her video play soon. The other versions can come later.

> Think first: Mira only needs one version to start with. Which one, and what changes?

A version's bitrate is how many bits a second of it takes. More bits give a sharper picture and a bigger file. The set of versions, from the smallest to the largest, is a **bitrate ladder**.

{{figure: six-versions}}

The lowest version goes first. It plays on anything, even a slow link, and it's the cheapest to make.

So we split each video's work into two stages, two passes over the whole video. The first makes only the lowest version. The second makes the others.

Both jobs go on the queue when the upload lands, the first-version job ahead. The full set costs the same; only the order changes.

The price is small: the raw file is read twice, once per stage. Reading is cheap next to encoding.

Now look at the clock. Our average cost gives the lowest version {{first_core_s}} of work. The lowest costs less than the average, so that's the most it can take. On one core, it takes that many seconds.

More cores won't rescue it: an encoder spreads one job over {{encoder_max_cores}} at most. Even then the first version takes {{first_max_cores_s}}, past the {{first_target_s}} Mira was promised.

{{figure: first-clock@one-stage}}

## Step 3: Encode one video on many machines at once {#cut-into-pieces}

One job makes the first version in {{first_max_cores_s}} at best. Mira can wait {{first_target_s}}.

> Think first: One job takes {{first_max_cores_s}} for the first version at best. How do we get it under {{first_target_s}}?

Cores don't get much faster, and one job won't use more of them. So use more jobs: cut the video into pieces, and encode the pieces at the same time.

A piece must start on a keyframe: a frame that doesn't need the ones before it. Every other frame stores only what changed, so it can't be decoded, turned back into a picture, alone. A keyframe takes many more bits than the frames after it.

| Option | Verdict |
|---|---|
| Give one job a whole machine's cores | Breaks: an encoder spreads over {{encoder_max_cores}} at most, so it still takes {{first_max_cores_s}} |
| Pieces of a second or two | Works at a cost: every piece adds a keyframe and one more task to hand out |
| Pieces of {{segment_s}}, one task each | Our pick |

Each piece is a **segment**: a short piece of video, starting on a keyframe, encoded and played on its own. Players already fetch video as short files, one after another. So the encoded pieces never need joining.

A video's two jobs now become many tasks, each one piece's work for one stage. A new service, the planner, takes each upload and writes the plan: one first-stage task per piece, and one ladder task per piece. A ladder task makes the other versions of its piece. The planner puts every task on the queue at once, first-stage tasks first.

{{figure: cut-video}}

Mira's {{chunks}} each get a first-stage task, all running at once on different workers.

One piece takes {{first_task_s}} to encode. Cutting, handing out tasks and publishing take {{overhead_s}}. So Night Market's first version plays at {{first_ready_s}}, leaving {{first_budget_s}} for waiting in line.

{{figure: first-clock@pieces}}

In exchange, a video becomes {{piece_tasks}}, spread over many machines, with a plan to keep. And machines get lost.

## Step 4: Lose a machine without redoing the video {#save-each-piece}

Assume {{task_fail_pct}} of tasks lose their machine. A video escapes only if all {{piece_tasks}} do.

Each escapes {{task_ok_share}} of the time, and those chances multiply to about {{clean_share}}. So {{any_fail_share}} of videos meet at least one loss.

> Think first: About one task in a hundred loses its machine. What should a loss cost?

If any loss restarts the whole video, that's up to {{redo_extra_pct}} more work. A loss should cost one piece, not the video.

{{figure: restart-cost}}

| Option | Verdict |
|---|---|
| Restart the whole video on any loss | Works at a cost: up to {{redo_extra_pct}} more work, worse as videos grow |
| One job per version | Works at a cost: a loss still throws away a whole version of a long video |
| A row per task, finished when its piece is saved | Our pick |

So we save the work piece by piece. The planner writes a row for every task in a task table, in a database. It writes them all in one transaction, a group of writes that all happen or none do. Every row starts as waiting.

A worker first writes its piece to the object store. Then it finishes its row in one conditional update: set it to done and name the file, only where it isn't done yet.

```sql
-- a worker finishes piece 7 of Night Market's first stage
UPDATE tasks
SET state = 'done', file = 'lowest/p7/b81f'
WHERE video = 'night-market' AND stage = 'first' AND piece = 7
  AND state <> 'done';
```

Only after that commits does the worker delete the task from the queue. A task is done only when its row says so. Each done row is a **checkpoint**: a saved record of finished work, so a restart picks up from there.

{{figure: task-rows}}

When piece 7's machine is reclaimed, only piece 7 runs again. The other pieces' rows already say done, and their files are safe in the store.

What we pay is a table that must be exact, with {{piece_tasks}} rows a video. It's small: even in a spike, it takes {{state_writes_s}}, which one database handles easily.

But nobody yet knows that piece 7's machine is gone.

## Step 5: Notice a worker that went silent {#notice-a-loss}

The cloud reclaims piece 7's machine in the middle of its encode. The machine tells nobody. Piece 7 sits taken, and Night Market's first version never finishes.

> Think first: Piece 7's machine vanished without a word. How does the system find out?

A dead worker can't report anything. A supervisor, a service that pings every worker, could catch it. But that's one more service to keep alive, and it still needs a rule for when silence means dead.

So we put the rule on the task. A worker holds a task for a limited time: a **lease**, a hold that runs out unless renewed. While it works, it tells the queue it's alive every {{renew_s}}, and each message renews the lease.

After {{lease_s}} of silence, the lease runs out. The task goes back on the queue, and another worker takes it.

{{figure: silent-worker}}

Nobody has to notice the death. Many queues work this way already: a taken task stays hidden from other workers until its lease runs out.

{{figure: task-life}}

This is also why a worker deletes its task only after the row commits. If it dies between the two, the task comes back. The next worker sees the row done, and just deletes it.

The queue also counts how many times it has handed out each task, its delivery count. Go deeper uses that count to stop a task that fails every time.

We chose {{lease_s}}: four renewals, so one slow moment doesn't lose a task, yet short enough for the clock.

Losing a first-stage piece hurts most, since Mira is waiting on it. The same sum over just the {{chunks}} gives {{first_stage_fail_share}} of videos.

Say the machine dies just before its piece is done. The lease runs out up to {{lease_s}} later, and the piece takes {{first_task_s}} again, on top of the usual {{first_ready_s}}.

With no wait in line, the first version plays at {{retry_ready_s}}, still inside {{first_target_s}}.

{{figure: first-clock@retry}}

A piece lost twice is much rarer; Go deeper covers it. A lease of a second or two would cost more: a worker that pauses for a moment would lose tasks it's still doing.

That pause is the next problem. A worker that was only slow, not dead, also loses its lease.

## Step 6: Keep a piece made twice harmless {#run-twice}

Worker A stalls on piece 7 for 40 seconds. Its lease runs out, and Worker B takes piece 7 as its second try. Then A wakes up, and both finish.

> Think first: Workers A and B both finish piece 7. What makes the second one harmless?

If both wrote the same file name, the second write would replace a file a player may already be reading. And an encoder isn't byte for byte the same twice. So each run writes its own file, named with a random id made for that run.

Reading the row, then writing it if it isn't done, fails too. That's a race, where the result depends on timing: both read "waiting" before either writes, so both mark it done.

| Option | Verdict |
|---|---|
| Both write the same file name | Breaks: the second write replaces a file players may read |
| Read the row, then write it if not done | Breaks: both read before either writes |
| A file per run, and one conditional update on the row | Our pick |

The conditional update from step 4 already settles it. The database checks and writes in that one statement, so no other write comes between.

{{figure: piece-twice}}

B finishes first, and its update changes one row. B's file is the result. When A sends the same update, the database reports that no row changed, because piece 7 is already done. That's how A learns it lost, and it drops its result.

A lock, a claim one worker holds on the task, wouldn't help either. It must run out too, or a dead worker would hold it forever. And a stalled worker can't know its lock ran out, so it still finishes and writes.

Finishing a task is now **idempotent**: safe to do twice, because the second time changes nothing. Players read only the file the row names. A daily cleanup deletes files that no row names, but only files older than a day. So it never touches a run that's still going.

We pay with a wasted run now and then, and stray files to clean up.

Every piece is safe now. At 20:00, the festival starts.

## Step 7: Add machines when uploads jump {#scale-up}

At 20:00 uploads jump to {{peak_uploads_s}}, and the spike asks for {{peak_cores}}.

We run {{baseline_cores}}, in {{baseline_machines}}.

> Think first: The spike asks for {{peak_cores}}, and we run {{baseline_cores}}. What do we do?

{{figure: cores}}

We can't run enough for the spike all the time: the budget caps the fleet at {{max_fleet_cores}}, below what it asks for. So the fleet must grow when work piles up, and shrink after.

That's **autoscaling**: a service that adds and removes machines by itself. It watches the backlog, how much work waits on the queue, and starts machines when it grows. It stops at the cap. Once the line is short again, it removes machines, each only after it finishes the pieces it holds.

Two things limit it. New machines take {{scale_lag_min}} to start taking work. And even at the cap, we're short {{gap_cores}}.

{{figure: spike@scale-up}}

So someone waits, and with one shared queue, everyone does. In the first {{scale_lag_min}}, the spike piles up {{fifo_backlog}} of work.

Mira uploads Lantern Walk at 20:05. Its first pieces join the back of the line, behind all of that. At the cap, its first piece waits {{fifo_wait_s}} to start. Its first version could wait only {{first_budget_s}}.

And the line keeps growing all hour, so each later upload waits longer still.

## Step 8: Keep first versions fast in a spike {#first-in-line}

Lantern Walk's first piece waits {{fifo_wait_s}}, and it could afford {{first_budget_s}}. This is the problem from the start: whose video waits?

> Think first: Someone has to wait in the spike. Who should it be?

Nearly everything ahead of Lantern Walk is ladder work: other versions of other videos, which nobody is watching for yet.

{{figure: shared-line}}

| Option | Verdict |
|---|---|
| One shared line, in arrival order | Breaks: Lantern Walk waits {{fifo_wait_s}} behind other versions |
| A fixed set of machines for first versions | Works at a cost: idle on a quiet day, and too few if sized small |
| Two queues, the first one served first | Our pick |

So we use two queues: one for first-stage tasks, one for ladder tasks. The planner puts each task on its own queue. Every worker that finishes a task looks in the first queue before the other.

{{figure: evening-queues}}

This is a **priority queue**: a line where some work is always served before other work, here built from two plain queues.

The first queue never runs short. First-stage work at the peak is {{first_peak_cores}}, well under the {{baseline_cores}} we already run, so new machines don't matter to it.

A running ladder task isn't stopped for it, though. Each holds its core for about {{ladder_task_s}}. But spread over {{baseline_cores}}, that frees about {{cores_freed_s}}, so a first-stage task barely waits.

The ladder queue takes the whole shortfall. By the end of the spike it holds {{ladder_backlog}}. A ladder task queued then waits about {{ladder_wait_min}}, the time the cores left over from first-stage work take to clear it. The fleet stays at the cap until the ladder catches up, about {{drain_min}} after the spike ends.

{{figure: spike@first-in-line}}

That answers the problem. Lantern Walk's first version is on time, and its sharper versions come later that evening.

One risk remains. A ladder queue that never gets served would look the same as a busy one. So an alarm watches the age of the oldest ladder task.

Lantern Walk's first pieces now finish on time. When may a player start on them?

## Step 9: Let players see only finished versions {#publish-pieces}

Lantern Walk's piece 7 is still running when its other first-stage pieces are done. A player that reads whatever files exist plays up to piece 6, then stops.

> Think first: When is Lantern Walk's first version ready, and who decides?

A player reads a **manifest**: the list of a version's pieces, in the order it plays them. Each version has its own, and a top list names the finished versions, so the player can pick one. The question is who writes these lists, and when.

Listing the files in the store won't do. A half-written file or a stray run would get played. And "the worker that finishes last marks it ready" fails too: two workers can each think they finished last, or neither.

So the lists come only from task rows, never from the files. The video's row keeps two counts of pieces left, one per stage. The planner sets both when it writes the plan.

Each stage ends with a publish task, one more task that writes the stage's lists. A piece's count drops only when its conditional update changed a row, in the same transaction.

```text
-- Worker finishing piece 7 of Lantern Walk's first stage, one transaction:
1. UPDATE tasks ... SET done, this file ... WHERE not done
2. if one row changed: UPDATE videos SET first_left = first_left - 1
3. if first_left is now 0: mark the first stage's publish task ready
COMMIT; then put the publish task on the first queue
```

A refused update changes no count, so a piece made twice counts once. Exactly one update brings the count to zero, and that one marks the publish task ready. Publish tasks go on the first queue, so a spike's ladder backlog never holds up a first version.

The publish task reads the done rows and writes each new version's list as a new file, then a new top list naming every finished version. Last, it moves the video's one pointer to that top list. A player sees the old set of versions or the new one, each complete.

{{figure: player-list}}

A ladder task makes all the other versions of its piece, so the ladder's versions publish together. Go deeper shows how a long spike splits off the highest.

If the worker dies before queuing the publish task, the row still says ready. A sweep, a small job that runs once a minute to finish what a crash left half done, queues it.

This adds one task per stage, and a video row written by every piece: a few dozen small writes per video.

The first version plays now. But Mira doesn't know yet.

## Step 10: Never lose the news to the creator {#tell-once}

The worker that publishes Lantern Walk's first version is reclaimed a moment later, before it sends Mira anything.

{{figure: reclaimed}}

> Think first: The worker died right after publishing. How does Mira still hear?

Sending the push, a notice on her phone, after the commit loses it in exactly this crash. Sending it inside the transaction is worse: if the transaction rolls back, Mira hears about a video that isn't ready.

So write the news where the work is written. The transaction that moves the video's pointer also adds an event row. Events are unique on the video and the stage, so a publish task that runs again adds none.

```sql
BEGIN;
UPDATE videos SET top_list = 'lantern-walk/top/a7c2'
WHERE id = 'lantern-walk';
INSERT INTO events (video, stage) VALUES ('lantern-walk', 'first')
ON CONFLICT (video, stage) DO NOTHING;
COMMIT;
```

A notifier, a small service of its own, reads events not yet marked sent. It sends the push or email, then marks each event sent. An event written beside the change it reports, and sent afterwards, is an **outbox**.

{{figure: last-commit}}

If the notifier crashes between sending and marking, its next pass sends again. So each send carries a repeat key, made of the video and the stage. The push and email services drop a second send with a key they've seen, where they can.

Mira is told at least once, and almost always once. Her page reads the real state from the videos table, so a slow push never hides a ready video.

## The final design {#final}

Here's the whole pipeline.

{{figure: map}}

Two flows run through it. The first is Night Market on a normal evening, end to end.

{{figure: flow-upload}}

1. Mira's phone sends Night Market in parts to the object store, then tells the upload service it's complete.
2. The planner cuts it into pieces, and writes the video's row and every task row, marked waiting, in one transaction.
3. It puts the first-stage tasks on the first queue and the ladder tasks on the other.
4. Workers each take a piece, keep their lease alive, and write a file under a name of its own. Each finishes the piece's row, then deletes the task from the queue.
5. The last first-stage piece brings its count to zero, and its publish task goes on the first queue. It writes the lowest version's list and a top list, then points the video at the top list.
6. The same transaction adds an event, and the notifier tells Mira her video plays.
7. The ladder tasks finish behind them, and the full set is published and told the same way.

The second is a machine lost on piece 7.

{{figure: flow-loss}}

1. Piece 7's machine is reclaimed, and its lease stops being renewed.
2. After {{lease_s}}, the task goes back on the first queue, its delivery count up by one.
3. Another worker takes it, writes its own file and finishes the row.
4. If the first worker was only slow, its later update changes no row, and the cleanup deletes its file.

Here's what is kept where.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: cutting the work, losing machines, and the spike. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the versions, the first-version target, the spike, what fails |
| 5 | Steps 1 and 2: one job a video, then the lowest version first |
| 15 | Steps 3 to 6: pieces, a row per task, leases, a piece made twice |
| 12 | Steps 7 and 8: autoscaling, the cap, and two queues |
| 8 | Steps 9 and 10: publishing from rows, and the notice |

Don't open with arithmetic. Give the work per video. Then do each sum where it decides something: the first version's clock, the loss share and the spike against the cap.

Expect a push on one of these. Each is answered under Go deeper.

- The connection drops halfway through an upload. What does the phone send again?
- The same first piece is lost twice. When does the first version play?
- One task fails on every try. What happens to the video?
- The planner dies after writing the plan. Who queues the tasks?
- One creator uploads a hundred videos at once. Who waits?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one job a video, and let each failure break it.

1. One job made every version, and Mira waited over an hour.
2. The lowest version goes first, as its own stage.
3. The first version's clock gave us pieces, encoded at once.
4. Lost machines: a row per task, finished by one conditional update.
5. Silent machines: a lease that runs out, and the task returns.
6. A piece made twice: a file per run, and only one update counts.
7. A spike: add machines up to the cap.
8. Still short: two queues, so only the ladder waits.
9. Half-made versions: count pieces down in the same transaction, and publish whole lists.
10. A lost notice: an event written with the publish, and sent after.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Uploading in parts, and starting early {#upload-parts}

Step 1 uploads in parts. Each part gets its own **presigned URL**: an address that lets the phone write that one part straight to the object store, for a short time. The upload service never carries the bytes.

Parts of a few megabytes each keep a retry small.

{{figure: upload-parts}}

When the upload completes, the store joins the parts into one file. The raw file is kept for {{raw_keep_days}}, so a bad version can be made again. After that it goes to cheaper storage or is deleted.

Encoding could start before the upload ends, given two things. The store can't read parts until the upload completes, so the phone must send each part as a file of its own. And the phone must record a file whose index, the table of where each frame sits, comes first; many phones write it last.

With both, the planner queues the first pieces as their parts land, at the price of wasted work when an upload is cancelled. Without both, wait for the whole file.

### When a first piece is lost twice {#two-losses}

Step 5 showed that one lost first-stage piece still meets the target. If the retry is lost too, the first version plays at {{two_loss_ready_s}}, past {{first_target_s}}, even with no wait in line.

That needs the same piece lost twice in a row. It happens to {{two_loss_share}} of videos.

A few fixes exist, each with a price. A shorter lease for the first stage brings a lost piece back sooner, but more slow workers lose their tasks. Shorter first-stage pieces make each retry shorter, but add tasks and keyframes.

Or give each first-stage task {{encoder_max_cores}}, the most an encoder uses. Encoders lose some speed spread over cores, but first-stage work is a small share, and its retries would finish sooner. For a promise this rare, most designs accept the miss and watch the rate.

### A task that fails every time {#poison-task}

Some raw files are broken: the encoder crashes on piece 3 on every machine. Without a limit, piece 3 would go round forever.

The queue's delivery count says how many times a task has been tried. After a few tries, say three, the task goes to a **dead letter queue**: a place for tasks that keep failing, set aside for a person to look at.

The video's row is marked failed for that stage, and Mira's page says so. A version with a gap is never published.

### The planner or the database stops {#stops}

The upload service marks the video's row uploaded and hands it to a planner. The planner writes every task row and marks the video planned. Then it queues the tasks and marks the video queued. A machine can be lost at any point in between.

So the sweep from step 9 also looks for videos stuck for over a minute. One still uploaded goes to a planner again; task rows are unique on the video, stage and piece, so a second plan adds none.

One still planned gets its waiting tasks queued again. A task queued twice is harmless, since its second finish changes no row.

{{figure: sweep}}

If the database is down, a finished worker can't record its piece. It keeps renewing its lease and retries with growing pauses. If the lease runs out first, the task runs again, which is also harmless.

{{figure: store-down}}

### Cutting where the keyframes fall {#cutting}

A phone's raw file has keyframes where the phone put them, not every {{segment_s}}. A piece that starts between two keyframes can't be decoded on its own.

There are two ways. The planner can cut at the nearest keyframe, so pieces have uneven lengths. Or a worker can start decoding at the keyframe before its piece, and throw away the frames before the boundary. Either way, the encoder writes a keyframe at the start of each piece it makes, so the output always cuts cleanly.

Sound needs its own care. Sound encoded in pieces clicks at the joins, and it's cheap to encode whole. So it's one more first-stage task, and the first stage's count starts one higher. No first version publishes without its sound.

A piece is also the unit of work, not what a player fetches. Players do best with files of a few seconds. So a worker writes several short playback files from each piece, and the version's list names them all.

### One creator uploads a hundred videos {#one-creator}

A studio uploads a hundred videos in a minute. That's only a few seconds of the fleet's first-stage work. But nothing stops a studio sending {{bulk_videos}}. Their tasks fill the first queue, and everyone behind them waits about {{bulk_wait_s}}, past the {{first_budget_s}} they can afford.

So a dispatcher, a small service between the planner and the first queue, takes turns between creators. It lets only a capped number of each creator's tasks into the queue at a time, and holds the rest in that creator's own line. As one finishes, the next goes in. Mira's one video never waits behind a studio's whole upload.

### Removing machines, and cheaper ways to encode {#scale-down}

The autoscaler stops giving a machine new tasks, waits for it to finish the pieces it holds, then removes it. A short cool-down, a pause before the next change, stops the fleet from shrinking and growing again every few minutes.

{{figure: scale-down}}

Ladder tasks can run on a **spot instance**: a cheap machine the cloud may take back at short notice. A reclaimed spot machine costs one piece, which step 5 already handles. Workers on spot machines read only the ladder queue, since the first stage's clock is tight.

Hardware encoders, chips built for video, encode many times faster per watt. Software encoders still give the best picture for the size, so many pipelines mix both.

### A longer spike, and what breaks first {#what-breaks}

A spike of {{long_spike_h}} instead of one grows the ladder backlog to {{long_backlog}}. A ladder task queued as it ends waits about {{long_wait_min}}. The alarm on the oldest ladder task fires well before that.

Past that point the pipeline sheds work. The planner leaves the highest version out of new ladder tasks, and plans it as a stage of its own once the spike ends. The other versions publish as before, and few viewers need the highest.

As uploads grow, things fail in this order. First the ladder, in long spikes. Then the first version's time, once first-stage work nears the fleet itself. Then the database, which takes a few writes per task.

Raw storage grows steadily, to {{raw_store}} kept. Raw bytes reach {{ingest_bytes_s}} in a spike, which the object store takes in stride.

Several regions come last. A region is one area of a cloud's data centres. Each region runs its own pipeline for the uploads it takes, and only the finished versions are copied out.
