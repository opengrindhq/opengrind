## The question {#question}

A social app knows who Maya writes to, whose posts she likes and whose profiles she opens. Two features want to use that. Her feed wants to show close friends first, and friend suggestions wants to know who she's closest to. Design the service that turns what she does into a score for each person.

{{figure: question}}

We'll follow Maya and three people she knows. Today is day 120.

| Person | What Maya did |
|---|---|
| Leo | Sent him 40 messages on day 0, the last day of a trip. Nothing since |
| Tom, a new friend | Sent him 6 messages today |
| Ben | Looked at his profile once, today |

Who is she closest to? You'd probably say Tom. Our first design says Leo. Once that's right, the rest of the work is giving the answer hundreds of thousands of times a second.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who reads the scores, and what do they ask? | Feed ranking sends one person and up to 500 others, and wants a score for each. Friend suggestions asks for the people someone is closest to. |
| Is closeness the same in both directions? | No. What Maya does raises her score for Ben, never Ben's for her. He mustn't find out that she looked at his profile. |
| How soon must something new show in the score? | Within five minutes, even when one of our machines dies. About a minute is normal. |
| How long should old activity count? | It should fade. Someone she wrote to a month ago counts about half as much as someone she wrote to today. |
| Must a score be exact? | No, it only ranks people. Losing or repeating one message is fine. An error that keeps growing isn't. |

So we're building three things. We take in messages, likes and profile views, which we call **signals**. We keep one score from each person to each person they act on. And we answer a read within {{read_limit}}.

We're not ranking the feed or choosing whom to suggest. And we never read what a message says. We keep only who, to whom, what kind and when.

## The numbers that matter {#numbers}

Three sizes decide the design. All of them are for the evening, when the app is busiest.

- **{{peak_signals}}**. They decide how many machines hold the scores.
- **{{peak_reads}}**. So a read can't go through anyone's history.
- **{{pair_lookups}}**, because one read asks about up to 500 people. That decides which machine holds which score.

These are assumptions, from {{people_day}} a day who leave {{signals_each}} each. Agree on them first.

{{all-numbers}}

## Step 1: Add up what Maya did {#add-up}

Feed ranking wants one number that says how close Maya is to each person. Start with the simplest design that gives one.

> Think first: We have messages, views and likes. What's the simplest way to turn them into one number for Maya and Tom?

Save every signal as a row: who acted, on whom, what kind, and when. Here are five of them.

{{figure: signal-rows}}

Writing to someone says more than glancing at a profile. So each kind gets a weight, its worth in points: a message 4, a like 2, a view 1. Maya's score for Tom is the sum of the weights of her rows about him. That's a **weighted sum**.

```sql
-- how close is Maya to each of these people?
SELECT s.to_whom, SUM(w.points) AS score
FROM signals s
JOIN weights w ON w.kind = s.kind
WHERE s.who = 'Maya' AND s.to_whom IN ('Leo', 'Tom', 'Ben')
GROUP BY s.to_whom;
```

Each row counts in one direction only, for the person who acted. The last row in {{fig:signal-rows}} is Tom writing to Maya. It counts in Tom's score for her, not in hers for him. One score shared by the pair would leak her visit: Maya would climb in Ben's suggestions, and he could guess why.

An affinity service sits in front of this table; affinity is closeness. Features ask it for scores and never see the rows.

{{figure: two-friends@add-up}}

Tom has 6 messages, so 24 points. Ben has 1. But Leo has 160, all from a trip 120 days ago. He stays ahead until Tom's total passes 160, and nothing ever brings Leo down.

## Step 2: Let old signals fade {#fade}

Leo leads Tom by 160 to 24. But Maya hasn't written to Leo for 120 days, and she's writing to Tom today.

> Think first: Leo leads Tom by 160 to 24, all from a trip 120 days ago. What should happen to old signals?

They should count for less.

| Option | Verdict |
|---|---|
| Count only the last 30 days | Works at a cost: Leo's messages all came on one day. So his 160 points stay whole for 30 days, then all drop out at once |
| Halve each signal's points every 30 days | Our pick: a friendship cools slowly, with no day on which it drops to nothing |

{{figure: cooling}}

In {{fig:cooling}}, the cut-off drops for no reason Maya would recognise. Halving goes 160, 80, 40, 20, 10. The time it takes to halve is the **half-life**, and ours is 30 days.

The query hardly changes. It multiplies each row's weight by what its age leaves of it: a half for 30 days, a quarter for 60.

```sql
-- the score, with each signal faded by its age in days
SUM(w.points * power(0.5, (extract(epoch FROM now() - s.at) / 86400) / 30))
```

{{figure: two-friends@fade}}

Now Tom leads Leo, 24 to 10.

The half-life says how long a signal matters, not how soon a new one shows. A 30-day half-life doesn't make scores 30 days late: a message sent now counts in full, now.

But now every score changes all the time, even when Maya does nothing. So each read must fade and add every row again.

## Step 3: Keep one number and a date {#one-number}

Maya leaves {{signals_a_year}} in a year, and a feed asking about all her people goes through nearly all of them. At the evening peak, that's {{rows_a_second}}. No database comes near that.

> Think first: Scores change every second. How can a read get today's score without adding up a year of signals?

We'd like to save the score, but a saved score goes stale at once. Here's the way out. Every signal fades at the same rate, so their sum fades at that rate too. If each of Tom's messages halves in a month, so does the total: half of every part is half of the whole.

So keep one row for each pair: a score, and the time when it was true.

- To read it, fade it from that time to now.
- When a signal comes, fade it to now, add the signal's points, and save the new score with the new time.

{{figure: short-way}}

{{fig:short-way}} looks ahead. On day 120, we save Tom's 24. On day 150, Maya sends him one more message. His 24 has faded to 12, so we add 4 and save 16. On day 180, a read fades 16 to 8.

Now check it the long way, a message at a time. The first 24 has halved twice, to 6. The new 4 has halved once, to 2. That's 8 too.

Losing the same share in every stretch of time is called **exponential decay**. A 30-day cut-off wouldn't allow this. There, we'd have to know when each point was earned.

In SQL, a new message is one update. The database does it in one step, so two signals at once can't overwrite each other.

```sql
-- one message from Maya to Tom, sent at :t (no row yet? insert one with 4 points)
UPDATE scores
SET points = points * power(0.5, (extract(epoch FROM :t - as_of) / 86400) / 30) + 4,
    as_of  = :t
WHERE viewer = 'Maya' AND person = 'Tom';
```

A signal can arrive late, with a time before the saved one. Then the signal is the older of the two, so we fade the signal to the score's time, and add it there.

Nobody rewrites scores as they fade. A nightly job would rewrite every row, nearly all for pairs where nothing happened.

The cost is that the signals are now mixed into one number. We can't take one out, or change what a message was worth, from the number alone. So we keep the signal rows as a record, though no read uses them. Step 11 will need them.

Reads are small now. But every signal is a save.

## Step 4: Keep all of Maya's scores together {#by-viewer}

In the evening, {{peak_signals}} arrive, and each one is a save. One store machine takes about {{node_saves}}. So we need about {{shards_unbatched}}, and that's with each one flat out, with no room to spare.

> Think first: The scores need many machines. A feed wants Maya's scores for 500 people. How do we decide which machine holds a score?

Split the scores into parts, one on each machine. Each part is a **shard**.

| Choose the machine by | Verdict |
|---|---|
| The pair, Maya and Tom | Works at a cost: one read spreads over nearly every machine, and waits for the slowest |
| The person being scored | Breaks: a famous singer's millions of fans all write to one machine, and a feed's read still spreads |
| The viewer, the person who acted | Our pick: one read, one machine |

{{figure: her-scores@by-pair}}

If her scores are scattered, her feed fetches them one by one. Over all feeds, that's {{pair_lookups}}. So we hash Maya's id, which turns it into a number that picks her shard. All her scores live there side by side, in order of person.

{{figure: her-scores@by-viewer}}

Her feed's read now goes to one machine. It returns the rows she has among those 500 people, in one answer. Anyone with no row is a zero.

Friend suggestions reads the same rows, and the service fades and sorts them to find the closest. Her signal rows live on her shard too.

A famous singer is no problem. Each fan's like raises that fan's score for the singer, so it goes to the fan's own shard.

What we give up is the opposite question. "Who is close to Maya?" would have to ask every shard. The one case where it comes up is under Go deeper.

## Step 5: Forget scores that have faded away {#expire}

Maya's list gains {{new_people_a_year}} a year, and most of them she looked at once. Nothing is slow yet. But the list never stops growing, and we remember every profile she ever opened.

> Think first: Maya looked at Ben's profile once. When can we delete that score, and who should notice that it's time?

Pick a floor, below which a score is too small to change anyone's place. Ours is an eighth of a point, little next to even one view. Until the next signal, a score only falls, and at a rate we know. So when we save it, we can already work out the day it will reach the floor.

{{figure: last-day}}

Ben has 1 point on day 120. It halves to a half, a quarter, an eighth. That's three half-lives, so his last day is day 210. Tom's 24 has further to fall, so he has more than seven months.

We save that day with the score. Most stores can delete a row by themselves after a date saved with it, called its **time to live**, or TTL. If Maya looks at Ben again before day 210, the new save moves his last day later. No job has to scan the whole store for the few rows that are due.

"Delete anyone with no signal for 90 days" sounds simpler, but it's wrong. Leo's 160 points are still 20 after 90 days, close to Tom's 24.

With this, Maya's list settles at about {{kept_people}}. We lose a tiny remainder: if she looks at Ben on day 211, he starts from zero and not from an eighth.

Reads are cheap now. But somebody is waiting while we save.

## Step 6: Take signals without slowing the app {#log-first}

Maya sends Tom a message. Chat saves it, then calls our service and waits while we update a score. If her shard is down, her message hangs, for a score she never sees.

> Think first: Sending a message now waits for a score to be saved. How do we stop our trouble from becoming chat's trouble?

| Option | Verdict |
|---|---|
| Chat calls us and waits | Breaks: our outage becomes chat's outage |
| Chat calls us and doesn't wait for an answer | Works at a cost: chat never hangs, but every signal sent during our outage is lost |
| Chat writes the signal to a log, and workers read it | Our pick: if we stop, the signals wait on disk |

A **log**, such as Kafka, is a list on disk that is only added to, and read in order. Chat saves the message, writes one short signal to the log, and is done. Programs of ours called workers read the log and update the scores behind it.

{{figure: one-message}}

The like button and the profile page do the same. Each signal carries its time, taken from the clock of the server that handled it. So a signal that waited an hour in the log still fades from when it happened.

The log keeps signals for {{log_days}}. We need them as a record for longer. So a small job copies the log into files in object storage, such as S3, which is cheap storage for big files. Those files replace our table of signal rows.

Two things can still lose a signal. A chat server can die between saving the message and writing the signal. Or the log can be down for longer than chat can hold signals in memory. The message is safe either way, and a score can take a small loss.

Scores now run a little behind what people do. We promised five minutes, so we have room.

## Step 7: Save a minute of signals at once {#gather}

Every signal is still its own save. That keeps {{shards_unbatched}} flat out in the evening, and we'll soon want copies of each.

> Think first: Four of Maya's signals arrive within a minute, and each one is a save. We have five minutes. How can we save less often?

People act in bursts. A minute in which Maya does anything holds about {{signals_per_save}}. So let a worker hold her signals for up to {{hold_time}}, add them up in memory, and save once. This is **write batching**.

Say that in one minute, Maya sends Tom three messages and takes her one look at Ben's profile. It only works if all of that reaches the same worker. If any worker takes any signal, her four land on four workers, and they're still four saves.

{{figure: four-signals@any-worker}}

So the log is split into parts by viewer, just as the scores are. All of Maya's signals go to one part, in order, and one worker reads each part. A worker can read several parts.

{{figure: four-signals@gather}}

Now it's 12 points for Tom and 1 for Ben. Two rows change, but they're on one shard, so it's one save.

One machine takes {{node_saves}} of these. With four signals in each save, it's a quarter of the saves. That needs {{shards_gathered}}, not {{shards_unbatched}}. Adding up early is safe for the reason from step 3: everything fades at the same rate.

Her minute starts at her first signal, so the saves don't all land on the same second. It's measured on the signals' own times. Once the worker reads any signal that happened a minute after her first, her minute is over, and it saves. So a worker that has fallen behind doesn't wait out each old minute again. If its part of the log goes quiet, the worker's own clock ends the minute.

The cost is that a signal waits up to {{hold_time}} before it shows. Holding for the full five minutes would save even more, but then one crash would break our promise. And a worker that holds signals in memory can crash.

## Step 8: Crash without counting twice {#apply-once}

Here's what goes wrong. A worker saves Maya's minute, 12 points for Tom and 1 for Ben. The next signal it reads is broken, and the worker crashes before it notes how far it got in the log.

It restarts, reads her minute again, adds it again, and crashes again. After ten repeats, Ben has 11 points. One glance now beats Leo's 10.

> Think first: A worker saved Maya's minute and crashed before noting it. It will read that minute again. How does it know not to add it?

A crash can come between saving the scores and noting the place.

| Option | Verdict |
|---|---|
| Note the place in the log first, then save | Works at a cost: nothing counts twice, but a crash in between loses a minute for every viewer that worker had |
| Save first, then note the place | Breaks: each crash in between adds the same minute again |
| Save the scores and the place together | Our pick: a repeat is seen and skipped |

Every signal in a part of the log has an **offset**, its place in line. When the worker saves Maya's scores, the same save writes the offset of the last signal it counted for her. Her scores and her offset sit on one shard, so they change together or not at all.

{{figure: same-minute}}

Now a repeat does no harm. Before each save, the worker reads Maya's offset, and skips every signal up to it.

The save itself has a condition too. It happens only if her offset is still the one the worker read. The store checks that and saves in one step. So a slow or outdated save can't land on top of a newer one. If it's refused, the worker reads her rows again and works out what's left.

And where does a restarted worker begin? Every few seconds, it also notes its own place in the log. This place never moves past the oldest signal it still holds for anyone.

{{figure: noted-place}}

In {{fig:noted-place}}, Maya's minute is saved, and her offset is 55. Nora's signals are only in memory. So the worker's place stays at 53, Nora's oldest.

After the crash, it reads on from 53. Nora's signals are counted. Maya's 54 and 55 are read again too, and skipped, because her offset covers them.

If the worker doesn't come back at all, another one takes its part of the log within {{notice_s}}, and does the same.

But a broken signal crashes every worker that reads it. So each start is counted next to the noted place. On the third start from one place, the worker goes slowly, and notes each signal's offset just before it handles it. The next start sees which one it died on, sets that one aside for a person to look at, and reads on.

This costs one small value for each viewer, and a read before each save. If chat writes the same signal twice, that's two offsets, and it counts twice. That's rare and doesn't keep growing, so we accept it.

Signals are safe now. But each viewer's scores still sit on one machine.

## Step 9: Keep going when a machine stops {#three-copies}

At 20:00, the machine with Maya's scores stops. Her feed gets nothing, and neither does anyone else's on that shard. If its disk is gone, so are their scores.

> Think first: The machine with Maya's scores stops. What should already be in place, so that her feed and her new signals don't stop with it?

Keep each shard on three machines, in three separate buildings. Each copy is a **replica**. One of them is the leader: it takes the saves and passes them on. The question is how many copies a save waits for.

| Option | Verdict |
|---|---|
| One copy, and a backup every night | Breaks: her feed has no scores for the hours it takes to load the backup and read a day of the log again |
| Three copies, and a save waits for all three | Works at a cost: nothing is lost, but one stopped machine stops every save |
| Three copies, and a save waits for two | Our pick: any one machine can stop |

{{figure: leader-stops@before}}

Now the leader stops. At least one other copy has every save we counted. The two that are left are a majority of the three, so they can agree on it as the new leader, within about {{takeover_s}}. Until then, new saves wait in the log. The log keeps three copies of each signal in the same way, so it can lose a machine too.

{{figure: leader-stops@after}}

Reads don't wait for any of that, because a read may use any copy. When a copy sends nothing at all for {{down_after}}, the service marks it as down and stops asking it. It tries again every few seconds, in case it's back.

We pay for three times the disks. And a copy can be a moment behind the leader. For a feed, that's nothing next to the minute we already wait. A worker can't use an old offset, so it always reads from the leader.

Two gaps are left. For that first second, reads still go to the stopped machine. And a machine that's only slow is never marked as down.

## Step 10: Don't wait for a slow machine {#slow-copy}

One copy of Maya's shard has a failing disk. Each read takes two seconds. It keeps sending answers, only late, so nobody marks it as down. A third of her feeds go to it, and wait.

> Think first: One copy of Maya's shard has become very slow, but it still answers. How long should her feed wait, and what then?

Most reads take a few milliseconds. So if nothing has come after {{hedge_after}}, ask a second copy too, and take whichever answers first. That's a **hedged request**.

Asking every copy every time would be simpler, but the store would do three times the work. A copy that stays slow for minutes raises an alarm, and we replace it.

{{figure: second-copy}}

Sometimes the second copy is slow as well. The feed can't wait for ever, so there's a limit. If nothing comes within {{read_limit}}, the service answers "no scores".

{{figure: no-scores}}

The feed then ranks by what else it knows, such as how new each post is. Maya sees a slightly worse feed, on time. "No scores" must not look like a zero. A list of zeros would say that she knows nobody, and her close friends would sink among strangers.

On a bad evening, every copy is slow because the store is overloaded. Asking twice would then double the load and make it worse. So second requests are capped at {{hedge_cap}} of all reads.

The cap is for slowness. A stopped copy is covered by step 9. It gets only about {{silent_share}} of all reads, for about a second, and second requests cover those until it's marked as down.

So a few reads are done twice, and on a bad evening some feeds go without closeness. But no feed waits past its limit. Then the team changes its mind about the points.

## Step 11: Change what a message is worth {#rebuild}

The team wants a message to be worth 6, not 4. Tom has 24 points. Nothing in that number says how many of them came from messages.

> Think first: A message should now be worth 6 points. Each score is one mixed number. How do we get the right scores without stopping the feed?

| Option | Verdict |
|---|---|
| Multiply every score by 6 and divide by 4 | Breaks: likes and views grow too, so nobody's place changes |
| Use the new weight for new signals only | Works at a cost: old and new messages count differently for months, until the old ones fade |
| Build a second set of scores from the files, then switch | Our pick: every score follows one rule, and we can switch back |

Working out stored values again from old data is a **backfill**. The old set keeps serving while we build the new one. The hard part is that new signals keep arriving during the build, and each must count once.

{{figure: second-set@from-files}}

The files keep each signal's part of the log and its offset. So we choose an offset in each part and build up to exactly there, with the new weights. The job fades each signal from the time it happened, as the workers do. With each viewer's scores, it saves the chosen offset for her part.

{{figure: second-set@catch-up}}

Then a second group of workers reads the log from those offsets, and catches up. Each signal counts once, because one side stops where the other starts. The log keeps {{log_days}}, so the build has to finish well inside that.

That's a big job. A year of files is {{file_signals}}, or {{file_bytes}}. Even with the whole {{log_days}}, it would add up {{build_rate}}, many times what arrives in the evening. So it doesn't save signal by signal. Many machines each take a share of the viewers, add up a viewer's year in memory, and load the finished rows in bulk.

Before we switch, we compare the two sets for a sample of viewers, and try the new one on a few feeds. Then the service reads the new set.

{{figure: second-set@rebuild}}

The old set stays for a few days, in case we must go back. The same rebuild repairs scores after a bug.

We keep {{file_days}} of files. By then a signal has halved twelve times, to less than a four-thousandth.

Eighty messages from back then are 480 points at the new weight, and come to less than an eighth of a point today. That's under the floor, so they'd be gone anyway. A thousand would still leave a little over a point, and we accept that.

For a few days, we pay for two sets of scores and two groups of workers. And we now hold a year of who did what to whom. That has to be guarded, and deleted when someone asks.

## The final design {#final}

Here's the whole system, with a rebuild under way.

{{figure: map}}

Two paths run through it, and they meet only at the scores. The first is a message on its way in. Chat's part ends at the second arrow. Everything after that can be a minute or two late.

{{figure: flow-signal}}

The second is Maya opening her feed. It never touches the log, the workers or the files, so all of them can stop and feeds still get scores.

{{figure: flow-read}}

Here's what is kept.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two things: a score that fades without being rewritten, and signals that arrive faster than you can save them. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who reads, one direction, five minutes, old things fade |
| 10 | Steps 1 to 3: add up, fade, one number and a date |
| 7 | Steps 4 and 5: split by viewer, and the last day |
| 13 | Steps 6 to 8: a log, a minute in one save, no counting twice |
| 10 | Steps 9 to 11: a stopped machine, a slow one, new weights |

Show why one number is enough on a small example, such as 24, 16 and 8. Everything later leans on it.

Expect a push on a dead worker and the five minutes, the number of machines, one noisy evening with a stranger, or a block. All are under Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

A sum of points gave a silly answer. Fading fixed it and made every read expensive. One number with a date made reads cheap again, and the rest followed from numbers and failures.

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Grow new signals instead of fading old ones {#grow-new}

There's another way to write the same score. Don't shrink old signals. Count new ones for more, doubling every 30 days from a fixed start date. This is **forward decay**.

{{figure: two-rulers}}

Take day 120 as the start. The first messages count as they are, 24. A message on day 150 counts double, so 4 becomes 8, and the saved number is 32. To read it on day 180, divide by what a signal would count for that day, which is 4. That's 8 again, as in step 3.

A save is now a plain add, with no fading first. Order and lateness don't matter. And all of Maya's people are divided by the same number, so they can be kept sorted by the saved one.

The saved numbers keep growing, but an ordinary stored number can double about a thousand times. At one doubling a month, that lasts {{fits_years}}. Either form is a fine answer. We kept the first because a saved score can be read as it is.

### Five minutes, added up {#how-fresh}

On a normal day, a signal takes about a second through the log, up to {{hold_time}} in the worker, and about a second to save and copy. That's {{normal_s}} at most.

{{figure: fresh-path}}

Now let its worker die at the worst moment, just before it saves. Another worker takes the part within {{notice_s}}, and reads from the noted place. By then the signal's minute is over, so it isn't held a second time. It only waits while the new worker reads what was missed, {{catch_s}} at most. That adds up to {{dead_s}}, less than half of what we promised.

The sum leans on spare speed. We keep workers half busy in the evening: {{workers}}, each able to read {{worker_rate}}. And a dead worker's parts go to {{spread_to}}, not to one. One worker that took them all would be fully busy with new signals, and would never catch up.

Watch how old the newest counted signal is, in every part, and raise an alarm at three minutes.

### A replaced worker wakes up {#old-worker}

Step 8 put a condition on every save. Here's the case it's for.

A worker reads Maya's offset, 50, and adds up her next signals, up to 55. Then its machine freezes. After {{notice_s}}, another worker takes over its part, counts the same signals and a few more, and saves with offset 58. Now the first one wakes. It doesn't know it was replaced, so it sends its save.

{{figure: late-save}}

Without the condition, Maya's scores would drop back to the older sum, and her offset with them. With it, the shard's leader sees that her offset is 58 and not 50, and refuses. Refusing the work of a machine that was already replaced is called **fencing**.

The first worker then tries to note its place in the log, and that's refused too, because the part isn't its own any more. It starts again.

### Sixty messages about a sofa {#noisy-evening}

Maya buys a used sofa, and sends the seller 60 messages in one evening. That's 240 points. Tom has 24, and it would take him more than a week of evenings to pass a stranger.

{{figure: sofa}}

So we count at most 10 messages a day for each pair. The seller gets 40, and Tom passes him on his second evening.

Each kind has its own limit. Today's count sits on the pair's row, in the same save. A script that likes posts all day runs into the same limit, and it costs us one save a minute at most. A rebuild counts with the same limits, or the two sets would follow different rules.

How do we choose weights and limits? Replay old signals up to some past day. Then see whether the top of each list predicts who people wrote to in the week after. Try the best few on a small share of feeds before everyone gets them.

Points can't be compared between people. Tom's 24 may be the top of Maya's list and the middle of a busier person's. If a feature wants a number from 0 to 1, divide by the viewer's own highest score. Then Tom is 1, and Leo is about 0.4.

### Is Tom close to Maya too? {#both-ways}

Friend suggestions may want people who are close in both directions. Say Tom has written to her five times today. That's 20 points for her, and they sit on Tom's shard, because we split by viewer.

{{figure: both-sides}}

Asking every shard would be too much. So take Maya's own list first, keep the best 50, and ask only those 50 for their score for her. That's fine for suggestions, which run now and then.

Profile views have to stay out of this. If Ben's suggestions used Maya's views, he could guess that she looked at him. So each row keeps a second number, the points without views, and anything that looks from the other side reads only that.

Maya has no score for Zoe's sister, whom she never met. But she has one for Zoe, and Zoe has one for her sister. Multiplying the two gives a rough guess, for a short list each night.

### How many machines, and is a cache worth it? {#sizing}

Step 7's count was for machines running flat out. We size for half busy, so a takeover or a catch-up has room. After gathering, {{peak_saves}} reach the store, so we need {{shards}}.

With three copies each, that's {{store_machines}}. With a save for every signal, it would be {{store_machines_plain}}.

Do the reads or the disks need more than that? Say one copy of every shard is down. Each copy left then gets {{reads_one_down}}, and a machine takes about {{node_reads}} beside its saves. All the scores are {{store_bytes}}, or {{shard_bytes}} on a machine, which fits an ordinary disk. So the saves decide, and gathering them is worth it.

A cache, a fast copy of recent answers, would take some reads. But reads don't set the number of machines. And most of Maya's reads are minutes apart, so a cached answer is stale before it's used again. We leave it out.

To add store machines, move viewers in groups. Copy a group's scores and offsets to the new shard, hold that group's saves for a few seconds, copy what changed, and switch. The log keeps their signals meanwhile.

Parts of the log are harder. Offsets count within one part, so moving a viewer to another part makes her saved offset meaningless. So we start with {{log_parts}}, many more than we have workers. Adding a worker then only moves whole parts.

### When Maya blocks Ben, or leaves {#block-or-leave}

Maya looks at Ben's profile, then blocks him. Ben must disappear at once, and we can be a minute late. So hiding him isn't our job. The feed and friend suggestions check her block list on every read.

We still clean up. The block goes through her part of the log, like any signal.

{{figure: blocked}}

Her worker sees the view first and the block after it, so the block wins, and it deletes Ben's row. A rebuild reads the same signals in the same order, so it can't bring the score back. The block goes through Ben's part as well, to delete his score for her.

Then suppose Maya deletes her account. Her own scores are one delete on one shard. Other people's scores for her are spread over every shard, by our choice in step 4.

The features stop showing her right away. Once a month, a job goes through all the shards with a list of everyone who left, and removes their rows. Another rewrites the signal files without them.

### Other ways {#other-ways}

**An unlike, or a deleted message.** We let those fade. Taking the points out exactly would mean finding the old signal, for a change of a few points.

**Counts by day.** Keep, for each pair, how many messages, likes and views there were each day. New weights are then easy, with no rebuild. But a read adds up many small rows in place of one. It suits a team that changes its weights every week.

**Two half-lives.** Keep one score that halves in 3 days and one in 90. The feed can then tell a new friend from an old one.

**A nightly job alone.** Adding everything up once a night is the cheapest design. It misses today, and we promised five minutes.

**A graph database** is good at walking from friend to friend. We only ask about one person's own links, and for that, rows sorted by viewer are enough.

**A learned model** can predict who Maya will write to next. It needs fresh inputs, and these scores are good ones.
