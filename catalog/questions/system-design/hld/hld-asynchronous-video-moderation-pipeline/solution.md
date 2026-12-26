## The question {#question}

Creators upload videos to an app. Each one must be checked against the app's rules before anyone else can watch it. Design what happens between "I sent my video" and "everyone can see it", or "nobody will".

{{figure: question}}

Here's one problem to keep in mind. Many videos are waiting for a person to judge them, and {{fig:waiting}} shows four. One moderator is free. Which video should she open first?

{{figure: waiting@lineup}}

Most people pick Street Fight. Step 10 comes back to it.

## What we're building {#scope}

Ask before you design. The answers shape the design.

| You ask | They say |
|---|---|
| May anyone else see a video before it's judged? | No. It stays hidden. Only its creator sees it, marked "checking". |
| How soon should the checks finish? | Within {{decide_target_min}} for nearly every video, the {{long_hours}} ones too. |
| How many people review, and how fast? | {{moderators}}, about {{review_min}} a video. Their shifts follow the uploads. |
| How long may a video wait for a person? | No creator should wait more than {{wait_target_h}} because of someone else's uploads. |
| And when we published something we shouldn't have? | Viewers can report it. Once we remove it, no new request for it may succeed {{gone_min}} later. |
| Do we build the programs that judge pictures and words? | No. Each takes a piece of video and gives back scores. |

So we accept every upload at once and keep it hidden until it's judged. Each video is then published, removed, or held for a person, and none is lost on the way. The people get a fair line of work, and a public video can be taken down.

We're not building uploads sent in parts, the smaller versions that phones play, or the models themselves. Live streams are out too, since they must be judged while people watch.

## The numbers that matter {#numbers}

Four numbers decide this design. All of them come from assumptions we agree with the interviewer.

**The longest video.** One worker, a machine that runs checks, needs {{long_pictures_min}} for the pictures of a six-hour video. No phone can wait for that.

**The machines.** We get {{uploads_per_day}}, and twice that rate in the evening. With room for machines that fail, that takes {{workers}}. This is the easy part, since we can add more.

**The people.** If a person reviewed every video, we'd need {{all_review_people}}. So people see only what the machines can't judge.

**The people's day.** Our team can do {{review_capacity}}. We can't add people in an hour. So nothing that breaks may push more work than that at them.

{{all-numbers}}

## Step 1: Check each video before anyone sees it {#one-check}

Noor uploads Knife Skills, a four-minute cooking video, at 18:00. Nobody else may see it until we know it breaks no rule.

> Think first: What is the least we can build so that nobody sees a video before it is judged?

One server can do it. The upload server saves the file in an **object store**, a store that keeps files by name. It adds a row for the video to a database, with its state: `checking`.

Then it runs one check on the pictures. The check is a **classifier**, a program that looks at pictures and gives a score from 0 to 1 for each rule, such as weapons or violence.

If any score is over 0.5, the state becomes `removed`. If not, it becomes `published`.

A viewer who opens a video asks a second server, the playback server. It gives out a link to the file only when the state says `published`.

Look at why a new video is hidden. We haven't found anything wrong with it. Nothing has said yet that it may be shown.

Two shortcuts come up, and both fail. We could publish at once and remove later, but then viewers see every bad video until its check ends. We could wait for people to report bad videos, but then somebody has to watch each one first.

The cost is a wait. Noor's phone holds its request open while the check runs. For four minutes of video, that's a few seconds. Some videos last hours.

## Step 2: Answer the creator before the checks run {#answer-first}

The check on Knife Skills takes {{noor_pictures_s}}. Then Tomas uploads Lake Day, a six-hour recording, and its check takes {{long_pictures_min}}. No phone keeps a request open that long, and if the phone drops off, the work is lost.

> Think first: The check on Lake Day takes {{long_pictures_min}}. What should its creator's phone be waiting for?

It should wait only until the video is safe with us. So we accept first and check later.

| Option | Verdict |
|---|---|
| Keep the request open until the check ends | Breaks: a dropped phone starts all of it again |
| Answer first, and go on checking on the upload server | Breaks: the work lives in one server's memory, so a restart forgets it |
| Answer first, and leave a job for other machines | Our pick |

The job goes on a **message queue**, a line of work that holds each job until a machine takes it. Those machines are the workers. When the file and the row are both saved, the upload server queues a job and answers "uploaded".

{{figure: quick-answer}}

{{fig:quick-answer}} also shows how the file travels. The upload server gives Noor's phone a link to the object store, and the phone sends the file straight there. So a huge file never passes through our server. The store takes a file name once, and refuses to write over it, so a file can't change after we've checked it.

Noor's page reads the row and shows "checking". We run {{workers}}, enough for the evening and for the checks we add next. If more videos arrive than they can take, the line grows for a while, and no upload gets slower.

The cost is a new idea for creators: "uploaded" no longer means "public". The page has to show the difference.

One worker still runs one check. But our rules cover more than pictures.

## Step 3: Run each check when it can start {#chain}

A video can also break a rule in what is said. To check the words, we first need the sound turned into words. And if a video is a copy of one we already removed, neither check is needed.

> Think first: We have a copy check, a pictures check, a job that turns sound into words, and a check on those words. Which can start when?

Split the work into small jobs, and draw an arrow from each one to those that need it. The arrows never lead round in a circle, so this is called a **directed acyclic graph**. {{fig:check-order}} is ours.

{{figure: check-order}}

The copy check comes first, because it's cheap and can end everything. It works out the video's fingerprint, a short code for how it looks, and compares it with those of removed videos. A match means the video is removed.

If there's no match, two jobs start side by side: the pictures check, and the one that turns sound into words. The words check follows the sound.

A job that ends queues the ones that needed it. But the pictures and the words can finish in either order, so who knows which was last?

The video's row counts the jobs still to finish, and each job lowers that count by one. The one that takes it to zero queues the last job, called decide. It reads the scores and sets the state.

| Option | Verdict |
|---|---|
| One job runs every check in a row | Works at a cost: the times add up, and a failure at the end repeats everything |
| Start every check at once | Breaks: the words check has no words to read yet |
| Each job queues the ones that need it | Our pick |

The cost is that one video's progress is now spread over many machines. Each job is saved in one place and queued in another. What if a machine dies between the two?

## Step 4: Never lose a video between two checks {#never-lost}

The upload server saves Knife Skills and its row. Then it crashes, before it queues the first job. Noor's phone asks again with the same upload id. The table holds each id once, so she's told the video is already here.

Now the row says `checking`, the queue is empty, and Noor waits for ever. Nothing looks broken.

> Think first: The upload server saved Knife Skills, then crashed before queueing the first job. Who finds out, and how?

{{figure: lost-job@gap}}

A queue can give a job out again when a worker dies holding it. It can't give out a job it never got. Queueing first and saving after doesn't help either: then a crash leaves a job for a video that has no row. The same gap sits after every job that has to queue another.

So keep the list of work in the database, and make every job a row. A **transaction** is a group of changes that all happen or none do. The video's row and its first job are saved in one. From then on, a job's result and the rows of the jobs that follow it are saved in one too.

The message on the queue is now only a nudge. It's sent right after the save, and then the job's row is marked as sent. If a crash comes before that, a small program called the sweeper finds out. It reads the rows every {{sweep_s}}, and sends any job that's ready and has no mark.

{{figure: lost-job@sweep}}

A worker can also die with a job in its hands. So a worker that takes a job writes a **lease** on its row: a hold that ends after {{lease_s}}, unless the worker renews it.

A dead worker stops renewing. The sweeper sees the lease end, and sends the job again. One loop finds both kinds of lost work.

Now a job can run twice. A worker can freeze, lose its lease, and wake up when someone else has the job. So each run has a try number, and "done" counts only for the try that holds the job now.

```sql
-- try 1 of the sound job wakes up and reports
UPDATE jobs SET state = 'done', result = :words
WHERE id = 'knife-skills-sound'
  AND try = 1 AND state = 'running';
-- in the same transaction, only if that changed a row:
-- add the words check, and lower the video's count by one
```

If try 2 has started, the row says 2, and this update changes nothing. So a repeat can't lower the count twice.

It costs a few small writes for each job, which one database takes easily at our rate. A video whose worker died is a little over a minute late.

But a worker that dies near the end of Lake Day's pictures starts all six hours again.

## Step 5: Check a long video in pieces {#long-video}

Even with every check running side by side, Lake Day's pictures take one worker {{long_pictures_min}}. We promised {{decide_target_min}}. And a worker that dies in the last minute starts again from the first.

> Think first: Lake Day's pictures take one worker {{long_pictures_min}}, and we promised {{decide_target_min}}. How do we make it faster?

Cut the video by time into pieces of {{piece_s}}, and check many at once. Turning one job into many that run together is called **fan-out**.

When the copy check passes, it adds a job for each piece, one for the pictures and one for the sound. No file is copied. Each job says "from here to here", and its worker reads only that part. Lake Day becomes {{long_pieces}}, each a few seconds' work.

{{figure: pieces@cut}}

The row now counts the pieces left for each check. The last piece of sound queues the words check. It reads all the words, ten minutes at a time, and gives each stretch a score. So a doubtful word points to a place in the video.

What is the score of the whole video? Suppose one minute of Lake Day scores 0.97, and the others score 0.01. The average is about 0.01, so an average would publish it. One bad minute is enough to break a rule, so the video's score is its highest piece.

{{figure: pieces@score}}

A video this long could also fill the line ahead of everyone else. So one creator may have at most {{creator_cap}} out at a time, on the queue or with a worker. The rest wait as rows.

Each creator has a count of jobs out, and one update raises it only while it's under the limit. When a job ends, the transaction that saves it also gives its place to that creator's next waiting job. So the pieces follow each other without a gap, and the sweeper only repairs what a crash left.

Add up Lake Day's time. The copy check looks for a long run of matches, which a cut could split, so it stays in one job. It takes {{long_copy_s}}.

The pieces follow, {{creator_cap}} at a time, and the words check takes as long as the copy check did. With workers free, that comes to about {{long_total_min}}.

The cost is many more jobs. A long video also has more pieces that can score high by accident. And a moment can fall on a cut, so each piece runs a second or two into the next.

One thing hasn't changed since step 1: a single cutoff at 0.5.

## Step 6: Give the unsure ones to a person {#unsure}

Knife Skills comes back with 0.62 for weapons. A cutoff at 0.5 removes a cooking lesson. Raise it to 0.7, and a real threat that scores 0.65 goes public.

> Think first: The pictures check gives a cooking video 0.62 for weapons. What should we do with it?

{{figure: cutoffs@one}}

No single cutoff is right. Good and bad videos share the scores in the middle, so any line there gets some of them wrong. The score is telling us the machine doesn't know.

So use two cutoffs.

{{figure: cutoffs@two}}

- Any score over 0.95: decide removes the video.
- Every score under 0.3: decide publishes it.
- Anything else: decide sets the state to `held`. The video stays hidden and waits for a moderator, who presses Publish or Remove.

Machines take the clear cases and a person takes the rest. That's called a **human in the loop**. Moderators work through a review server, which shows them a video and saves what they decide.

For a held video, a moderator sees every piece that scored 0.3 or more, highest first. She sees none of the rest, so nobody has to sit through six hours of Lake Day.

How wide can the middle be? The team decides that. Reviewing every video for {{review_min}} takes {{all_review_people}}. If {{held_share}} are held, that's {{held_per_day}} a day, and our {{moderators}} can do it.

{{figure: reviewers}}

The cost is time: a held video waits for a person. The checks also still make mistakes outside the middle, both ways, only fewer of them. For now, moderators open the oldest one first.

That covers a check that gives a score. Some checks never give one.

## Step 7: Never let a failed check publish a video {#bad-file}

Minute 212 of Lake Day is damaged. The pictures check crashes on it, and takes its worker down. The lease ends, the job is sent again, and it crashes again. The count never reaches zero.

> Think first: One minute of Lake Day crashes the pictures check every time. What do we do with the video?

Trying for ever won't help, because the same bytes crash it every time. Two quick answers are wrong as well. If we skip that minute and publish, a file made to crash the check becomes a sure way past it. If we remove the video, we punish Tomas for a damaged file, which breaks no rule.

So give each job {{max_tries}}, with a longer wait before each one. Then stop, and mark the piece "no score". That counts as finished, so the jobs after it still run, and so does decide. If the copy check gives up on a file, its pieces are still added.

{{figure: damaged-minute}}

Decide gets one more rule: a missing score is never a low score. If no check says remove, and some piece has no score, the video is held. The moderator is shown minute 212 along with any doubtful pieces.

The general rule is bigger than this one file. Any doubt or fault leaves the video hidden. That's called **failing closed**.

One detail decides whether this works. The try must be counted when a worker takes the job, not when it reports, since this worker crashes before it can report anything. The sweeper finds the last try with its lease ended, and marks the piece instead of sending it again.

Somebody could send such files on purpose, to bring our workers down. So a worker runs each check in a separate process. The check crashes, and the worker lives and reports a failed try. A creator whose files keep doing this gets a lower limit than {{creator_cap}}.

The cost falls on Tomas. His video is fine, and it waits for a person.

This works for one bad file. What if every file fails, because the check itself is down?

## Step 8: Wait out a check that is down {#check-down}

The service that turns sound into words goes down for an hour in the evening. Every video uses up its tries and is held. That's {{outage_videos}}, for a team that can do {{review_capacity}}.

> Think first: The sound-to-words service is down for an hour. By the last rule every video goes to a person. Is that fine?

{{figure: bad-hour}}

One bad hour would cost the team more than a day. The rule from step 7 is right for a bad file, and wrong for a broken check. So we need to tell them apart.

A monitor counts how each check's jobs ended in the last minute. A few failures are bad files. At least {{min_failures}} that make up most of that check's jobs mean the check is broken. They must come from different creators, so one person's pile of bad files can't look like an outage.

A check that hangs must count too. So a worker waits at most {{timeout_s}} for an answer, longer than our longest job, the {{long_copy_s}} of Lake Day's copy check.

| Option | Verdict |
|---|---|
| Hold every video for a person | Breaks: more than a day of work from one hour |
| Publish on the checks that did run | Breaks: for an hour, nobody checks what is said |
| Pause the broken check, and keep its jobs | Our pick |

Each check has a row that says open or paused, and the monitor pauses a broken one there. Jobs already on the queue must stop too. So the update that takes a job also reads this row, and refuses a job of a paused check. No try is used, and the job waits as a row until the sweeper sends it again.

The other checks carry on. Only a broken copy check stops everything, since the rest wait behind it.

Every half minute, one job goes through as a test, which uses up no try either. When a few in a row work, the check comes back a little at a time. A switch that works like this is a **circuit breaker**.

Is the pause fast enough? It comes within about a minute, or two when the check hangs. {{max_tries}} with growing waits take at least {{tries_span_s}}, and far longer when each one hangs. So a good video doesn't run out before the pause.

Until then, hung calls can hold every worker, so all checks run a minute or two late.

The cost is time. For that hour we miss our {{decide_target_min}}, and creators see "checks are running late". We choose late over unchecked.

Every video now gets a verdict. But a check can be sure, and wrong.

## Step 9: Take a public video down everywhere {#take-down}

Roof Jump shows a dangerous stunt. It scored 0.20 and went public at noon. In the evening viewers report it, and a moderator presses Remove.

The row says `removed`. Yet phones that already have the link keep playing it, and so does anyone they send it to.

> Think first: Priya removes Roof Jump, and its row says removed. Can anyone still watch it?

Yes. A phone with a link never asks our database again.

And by now the file isn't in one place. Popular videos are served by a **CDN**, servers near the viewers that keep copies. Deleting the file from the object store leaves those copies, and we'd need the file back if the creator appeals.

| Option | Verdict |
|---|---|
| Change only the row | Breaks: a link already given out keeps working |
| Tell every CDN server to delete its copy | Works at a cost: usually quick, but a server that misses the message goes on serving |
| Give out links that end by themselves | Our pick, and we send the delete message too |

So the playback server now gives out a **signed URL**: a link that carries its own end time, and a signature that proves we made it. The CDN can check both without asking us.

The app fetches a video a few seconds at a time, and the CDN checks the link on every fetch. So no long download runs past the end. A link lasts {{link_min}}, and a phone that's still playing asks for a new one. A removed video gets none.

{{figure: link-ends}}

{{fig:link-ends}} adds up the whole wait. To save reading the row each time, the playback server may remember a state for {{state_cache_min}}, and the last link it gave works for {{link_min}} more. So no new request succeeds {{gone_min}} after Remove, as we promised. A phone can still play the few seconds it already holds.

"Published" isn't final any more, then. Reports from {{reporters}} send a public video back to the moderators.

The cost is a steady stream of link requests, all day, for the few videos we remove.

One thing went wrong before Priya ever pressed Remove. Roof Jump had to wait for a moderator, in the same line as everyone's held videos.

## Step 10: Choose who a moderator sees next {#who-next}

This is the problem from the start. Blade Barn, a knife shop, uploaded {{barn_clips}} just before Noor, and the checks weren't sure about any of them. Oldest first, the whole evening team needs {{barn_wait_h}} for the shop alone. We promised Noor {{wait_target_h}}.

And Roof Jump, public all the while, waits behind them both.

> Think first: One moderator is free. Street Fight, Knife Skills, thousands of Blade Barn clips and Roof Jump are waiting. Which one next, and why?

Most people say Street Fight, with the highest score. But ask who the wait hurts.

Street Fight is hidden, so no viewer is hurt while it waits, however bad it is. Roof Jump is being watched right now. So reported public videos go first, the most watched ahead of the others.

When a hidden video waits, only its creator is hurt. So hidden videos take turns by creator: one from each, oldest first, then round again. That's **round-robin**.

{{figure: waiting@order}}

So the order at 18:10 is Roof Jump, one Blade Barn clip, Knife Skills, Street Fight, and then Blade Barn's next clip. The score never sets it.

One first-come queue can't do this. So held and reported videos sit in a review table, in the same database, and each creator has a place in the round. A creator joins at the back. After a turn, they go to the back again.

```sql
-- one transaction: the next video for a free moderator
SELECT r.video, r.version, r.creator
FROM review r JOIN turns t ON t.creator = r.creator
WHERE r.lease_ends < now()      -- nobody has it open; a new row's is in the past
ORDER BY r.public DESC,         -- reported public videos first
         r.watching DESC,       -- the most watched of them, 0 if hidden
         t.place,               -- the creator whose turn it is
         r.held_at              -- that creator's oldest
LIMIT 1
FOR UPDATE SKIP LOCKED;         -- pass over a video or creator someone is taking

UPDATE review SET moderator = :me, lease_ends = now() + interval '10 minutes'
WHERE video = :video;
UPDATE turns SET place = nextval('places')   -- to the back, if the video was hidden
WHERE creator = :creator;
```

The moderator then has a lease on that video, as a worker has on a job. If she closes her laptop, the lease ends and someone else gets it. A report on a public video also gives its creator a place, if they have none.

In the real line, other creators stand between these four. With {{waiting_creators}} waiting, one round takes {{round_min}}. Noor joined at 18:01, so her turn comes one round later, at about 18:18.

{{figure: noor-wait}}

Could public videos push the hidden ones out for ever? On a usual day they bring {{live_reviews_day}}, a small part of the {{review_capacity}} the team can do. But a wave of reports could bring far more.

So one request in three passes over the public videos. Even then a round takes three times {{round_min}}, still inside our promise.

It has two costs. A shop with many clips waits longest: Blade Barn gets the time that's left over, and needs about {{barn_own_days}}. And one turn for each account rewards somebody who opens many accounts.

Noor's turn comes at 18:18. By then, her video may not be the one we checked.

## Step 11: Refuse a verdict on an old version {#stale}

Priya opens Knife Skills at 18:18. At 18:19 Noor replaces it with a shorter cut. At 18:20 Priya presses Publish.

She judged a file that is gone. The new one would go public, and nobody would have checked it.

> Think first: Noor replaces her file while Priya is watching the old one. Priya presses Publish. What must happen?

The verdict must be refused. A person approved version 1, not whatever is there now. Otherwise anyone could upload something harmless, wait, and swap in a bad file.

So number the versions. Every file a creator sends is a new version, saved under a new name, and it goes through every check again. And every verdict names two things: the version it judged, and the state it saw.

```sql
-- Priya presses Publish at 18:20
UPDATE videos SET state = 'published'
WHERE id = 'knife-skills'
  AND version = 1 AND state = 'held';
```

The row says version 2, `checking`. So the update changes nothing, and Priya's screen says "this video has changed" and shows her the next one.

{{figure: swapped-file}}

Changing something only if it's still what you looked at, with no lock, is called **optimistic concurrency**. Here's why it beats the other two ways.

| Option | Verdict |
|---|---|
| Read the row again, then save | Breaks: Noor can replace the file between the two |
| Lock the video while a moderator has it open | Works at a cost: Noor can't fix or delete her own video |
| Name the version, and let one update compare and save | Our pick |

The same rule covers every verdict: from decide, from a moderator, and from a worker's late retry. A job's row names its version too, so a late job for version 1 can't lower version 2's count.

Replacing or deleting a video also cancels the old version's jobs and takes it out of the review table, in the same transaction. So the line never shows a moderator something that's gone.

Version 2 is checked, held again, and joins the back of the round. A moderator publishes it at about 18:40.

The cost is that a moderator's two minutes are sometimes thrown away.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a normal upload that the checks can judge.

{{figure: flow-upload}}

No person is needed here, and the creator's phone can go away after the third arrow.

The second flow is Knife Skills, if Noor had left her file alone.

{{figure: flow-held}}

The third takes a public video down.

{{figure: flow-removed}}

{{fig:stores}} shows what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: lost work, a broken check, and the order of the review line. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who may see what, how soon, how many moderators |
| 8 | Steps 1 to 3: hidden until judged, answer first, the order of the checks |
| 12 | Steps 4 and 5: lost jobs, repeated jobs, a six-hour video |
| 10 | Steps 6 to 8: unsure scores, a bad file, a check that's down |
| 10 | Steps 9 to 11: taking down, who's next, old verdicts |

Say early that the machines are easy to add and the people aren't. Most choices after step 5 follow.

Expect a push on one of these. Each is answered under Go deeper.

- Can one shop's uploads slow down everyone else?
- How do you choose the cutoffs, and how do you know what got through?
- What happens after the broken check comes back?
- What if a crowd reports a good video?
- What breaks first at ten times the uploads?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one video, and fixed each place where it could get stuck.

1. Hidden until something says it may be shown.
2. Answer the phone first, and check from a queue.
3. Start each check when what it needs is ready.
4. Keep every job as a row, so a sweeper can find lost work.
5. Cut long videos into minutes, and let the worst minute decide.
6. Two cutoffs, and a person for what's between.
7. A check that can't finish never publishes.
8. A check that's down is paused, and its videos wait.
9. Links that end by themselves take a video down.
10. Public videos first, then a turn for each creator.
11. A verdict counts only for the version it judged.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### One job's row, state by state {#job-row}

A job's row says where it stands, so any machine can pick up after another.

{{figure: job-states}}

Taking a job is one update: set `running`, raise the try number, write the lease, but only if the row says `waiting`. Two workers may get the same nudge. One update changes the row, and the other worker drops its copy.

So sending a job twice is harmless. That lets us run two sweepers, so if one dies the other carries on.

The sent mark is a time. The sweeper skips a marked job, unless it has waited ten minutes since its last nudge. Otherwise it would send a long line again and again. A job that fails, or that a paused check refuses, gives its creator's place back and loses its mark. The sweeper sends it when its wait or the pause is over.

Saving a message in the same transaction as the data it's about, and sending it from there, is called a **transactional outbox**.

The commit itself can be lost. If the database copies its changes to a second machine a moment later, a crash can lose the last few. So a commit is confirmed only when it's on two machines, and only then do we answer "uploaded".

A phone can also send its file and then vanish. A file with no row after a day is deleted.

### Finding a copy of a removed video {#near-copies}

A plain hash turns a file into a number, and any change to the file gives a new one. So a cropped or re-saved copy slips past. The copy check uses a **perceptual hash**: a short code for how a picture looks. Pictures that look alike get codes that are nearly the same.

{{figure: fingerprint}}

We take one code a second, and compare codes by how many parts differ. Real codes are much longer than the six parts drawn here. A long enough run of near matches means a copy, even if it's one scene inside a longer video.

A wrong entry here would repeat one mistake on every copy. So a fingerprint is added only after a person confirms the removal, and it's taken out if an appeal succeeds. A match on a short scene alone is held for a person.

### Choosing the two cutoffs {#pick-cutoffs}

Each rule has its own pair. Set them on videos that people have already labelled. For each pair, count how many bad videos it publishes, how many good ones it removes, and how many it holds. Widening the middle lowers both mistakes and costs moderators' time.

Then keep checking. Each day, people review a random sample of published videos. That's the only way to count what got through, since the checks can't tell you what they missed. The sample must be large: if one published video in a thousand is bad, a hundred reviews will usually find none.

The sample also catches a quieter fault. A check can answer on time and score everything low, and the monitor from step 8 sees nothing wrong. So watch each check's share of high scores too, and pause it when that share drops suddenly.

### Whose jobs the workers run first {#whose-jobs}

Blade Barn's flood reaches the machines before it reaches the people. First come, first served, its clips take every worker {{barn_checks_min}}. Noor would still get her answer in time. But a few such floods at once would break our {{decide_target_min}}.

{{figure: job-line}}

The limit from step 5 covers this. Blade Barn has {{creator_cap}} out, and each one that ends lets out the next. So its jobs never fill the line, and Noor's are taken almost at once. The shop's last clip is checked after about {{barn_capped_min}}.

A pause leaves a flood of its own. After an hour, the spare workers need {{backlog_min}} to clear the waiting sound. So the old jobs go on a second queue, and workers read it only when the first is empty. New uploads keep the promise, and the old ones fill the spare workers.

{{figure: backlog}}

Add workers when the oldest waiting job gets too old, not when the machines look busy. But raise the load on the sound service in steps. Everything at once could take it down again.

### The rules or the models change {#new-rule}

Each result names the version of the rules that made it. Held videos are judged by the new rules, since a person is about to look anyway. Public videos are checked again too, the most watched first. That work goes on the second queue, behind new uploads.

A public video that now fails goes to a person first. A new model that is wrong shouldn't take down a million videos in a night.

An edit to a public video needs more than one version in the row. The old version stays up while the new one is checked, so the row holds a public version and a pending one, each with its own state. A verdict names the one it judged.

### False reports and many accounts {#false-reports}

A crowd can report a good video to get it hidden. So reports never hide anything by themselves. They only open a review. Once a person has cleared a version, reports on the same rule don't reopen it.

Weigh each reporter by how often they were right before. A new account's report counts for less than one from someone whose reports usually hold up.

Turns by creator can be gamed too, by one person with many accounts. Accounts that share a device, a payment card or the same clips are grouped, and the group gets one turn. An honest shop with thousands of near-identical clips gets help the other way: a moderator can judge a group of them on one screen.

### Appeals, languages and hard material {#people}

An appeal goes to a different person from the one who removed the video. Appeals are counted by moderator and by check, so a check that's often overturned shows up.

A moderator can judge only words they understand. So there's a line for each language and each special skill, all with the same order. Some rules come with a deadline set by law, and those go first in their line.

A small share of cases goes to two people, who don't see each other's answer. How often they agree tells you whether a rule is clear. And nobody should watch the worst material all day, so the review server limits how much of it one person gets.

### What breaks first at ten times the uploads {#ten-times}

The people break first. Today {{evening_need}} arrive in an evening hour, and the team can do {{evening_reviews}}. At ten times the uploads, {{tenfold_need}} arrive.

{{figure: evening-line}}

Machines can be added in minutes. People take months. Until then something has to give, and whoever owns the rules must choose what.

We can let creators wait longer. Or we can narrow the middle for the mildest rules, and accept more mistakes there.

The database comes next, at about {{tenfold_writes}} for the job rows alone. One machine may still take it, with little room to spare. Then split the rows by creator. A creator's videos, jobs and count stay together, so one transaction still covers them.

The review table can't be split that way, since one round needs every creator. So it stays whole, and a change to a video leaves a row beside it that the sweeper carries over. A moderator may then open a video that has just changed. The verdict still names its version, so it's refused.

Four things are worth watching:

- The age of the oldest job, for each check.
- The longest wait in the review line.
- The share of videos held.
- The time from Remove to the last fetch that worked.
