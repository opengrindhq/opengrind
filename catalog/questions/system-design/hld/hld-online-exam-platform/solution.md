## The question {#question}

A testing body runs exams online. Candidates log in at a set time, answer timed questions, and submit before the window closes. Thousands sit the same exam at once, and every answer that arrives on time must be kept. Design the flow from login to results.

{{figure: question}}

We'll follow one candidate all the way. Ravi sits a Chemistry exam set by the board, the testing body that runs it. He's in Hall B of the Riverside test centre, from 9:00 to 11:00. Lena sits two desks away, with extra time agreed in advance.

Here's one problem to keep in mind. Ravi clicks Submit just before the end, and the server records it. But the reply is lost on the way back, as {{fig:submit-retry}} shows.

His browser waits, then sends Submit again, after the deadline. Did Ravi submit on time, and what should his screen say? Step 7 answers it.

{{figure: submit-retry@retry}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many sit one exam at once? | Up to {{candidates}}, all starting at 9:00. |
| Where do they sit? | At home, or in test centres. A centre puts a few hundred in one hall, on one internet link. |
| How does a candidate prove who they are? | Each gets a candidate number and their own access code before the day. |
| Does everyone start and stop together? | Yes, plus extra time some candidates agree in advance. A late starter loses the minutes they missed. |
| If a connection drops, does the clock stop? | No. The time belongs to the exam. A proctor, the person watching the hall, can add time by hand. |
| What counts as on time? | Reaching us by the deadline. We allow {{grace_s}} more for the network, the same for everyone. |
| Does everyone get the same questions? | The same questions, each candidate in their own order, so neighbours can't copy by number. |
| What kinds of question? | Multiple choice, and short answers a computer can mark. Essays come later. |
| When do results come out? | All at once, at a time the board sets, after everyone is scored. |

So each candidate gets the full time and no more, whatever their laptop's clock says. Every answer that reaches us on time is kept, once, and results go out together at the board's time.

An answer should also be safe on our side within seconds of being given, and survive the loss of any one machine.

We're not building webcam watching, a locked-down laptop, essays marked by people, or the tools that write questions.

## The numbers that matter {#numbers}

Three numbers shape this design, and they point away from size.

Up to {{candidates}} sit one exam at once: a busy morning, not a big system.

Even if every candidate saves as often as we allow, that's {{save_rate}}, which one database carries, as step 5 works out.

The hard number is in the hall. If every laptop in Hall B fetches the paper as the exam starts, they all wait about {{hall_download_s}}, while the clock runs. Step 3 deals with that.

So this question isn't about splitting data across machines. It's about the edges of one candidate's morning: a wrong clock, a dropped connection, a lost reply. Each step is one of those moments.

## Step 1: Run one exam from login to Submit {#one-server}

Candidates log in, see the paper at 9:00, answer, and submit before 11:00. Start with the simplest design that does that.

> Think first: What's the least we need for one candidate to sit one exam?

One web server and one database. {{fig:first-flow}} walks through Ravi's morning on them.

{{figure: first-flow}}

Ravi logs in with his candidate number and his own access code. One code for the whole exam, printed on the wall, would let anyone log in as a classmate. After a few wrong codes, that number must wait before trying again.

The server then writes a **session**: a row in the database that says this browser is Ravi. Every later request carries the session's id, drawn from a secure random source that nobody can predict.

At 9:00 Ravi presses Start. The server writes his attempt, the record of this sitting: one row per candidate per exam, with the status open. Pressing Start twice gives the same row back, and his browser loads the paper.

The server finds that row from the session, never from an id the browser sends. So Ravi can't write into his neighbour's attempt.

His answers live on the page, and the browser counts down to 11:00 by the laptop's own clock. When he clicks Submit, the browser sends every answer at once. The server writes a row per answer and marks the attempt submitted.

That works on a quiet morning. But Ravi's answers exist only in his browser until Submit, and the browser keeps the time. His laptop clock runs four minutes slow.

## Step 2: Let the server keep the time {#server-clock}

When our clock says 11:00, Ravi's laptop says 10:56. His countdown still shows four minutes left, so he keeps writing. He clicks Submit three minutes after the end.

> Think first: Ravi's laptop clock runs four minutes slow. Whose clock should end his exam?

{{figure: two-clocks@before}}

Not the laptop's. In {{fig:two-clocks}}, Ravi's countdown runs four minutes longer than the exam. Any candidate could set their clock back on purpose, and the server couldn't tell.

| Option | Verdict |
|---|---|
| The browser counts down to 11:00 by its own clock | Breaks: a slow clock gives four extra minutes, and anyone can change theirs |
| The server sends 11:00, and the browser compares it with its clock | Breaks: the same slow clock reads the same wrong time |
| The server keeps the deadline, and sends the seconds left | Our pick |

So the time lives on our side. At Start, the server writes Ravi's deadline on his attempt row: the exam's end, plus any extra time he agreed when he signed up. Lena's row holds her extra half hour, as {{fig:attempt-row}} shows.

On time means reaching us by the deadline plus the {{grace_s}} of grace.

{{figure: attempt-row}}

The browser never compares clocks. Every reply tells it how many seconds are left, and it counts down from that. It asks again every minute, and whenever the laptop wakes from sleep.

At zero, the browser locks the page and sends any answers not yet saved. It doesn't submit: only Ravi's click does that. If time is added and a later reply shows seconds left, the page unlocks.

{{figure: two-clocks@after}}

This is **server-authoritative** time: the server's copy decides, and the browser only shows it. The server checks the deadline inside the same statement as the write, one command to the database.

```sql
-- Ravi's Submit, checked by the database's clock
UPDATE attempts
SET status = 'submitted', submitted_at = now()
WHERE id = :attempt
  AND status = 'open'
  AND now() <= deadline + :grace;
```

One clock decides: the database's. Each web server has its own clock, and no two agree to the second. If each passed in its own "now", two servers could judge the same moment differently.

Pausing the clock while a connection is down won't do. The board said the time belongs to the exam, and a candidate could cut the wifi to gain minutes.

The countdown can be off by one trip over the network, usually under a second, and the next reply corrects it. But Ravi's Submit at 11:03 is now refused, and so far his answers lived only in the browser.

First, though, there's 9:00 itself. Every candidate presses Start and downloads the paper at once, while the clock already runs.

## Step 3: Hand out the paper at nine without leaking it {#paper-at-nine}

Hall B has {{hall_candidates}}, all on one shared internet link. The paper, with its diagrams, is {{paper_bytes}}.

> Think first: Hall B's laptops share one link. How do they all see the paper at 9:00 sharp?

If all of them fetch it as the exam opens, they share that link of {{hall_link}}. A byte is eight bits, and every laptop gets a slice. So they all finish together, after about {{hall_download_s}}. That's a minute of exam time gone for the whole hall, as {{fig:hall-link}} shows.

{{figure: hall-link@papers}}

More servers on our side won't help. The slow part is the hall's own link.

| Option | Verdict |
|---|---|
| Fetch the paper from our server at 9:00 | Breaks: every laptop waits about a minute of its exam |
| Send the paper unlocked the day before | Breaks: it leaks the moment anyone copies it |
| Send it locked before 9:00, and the key at 9:00 | Our pick |

So the paper travels early, locked. From the moment Ravi logs in, his browser fetches it encrypted: scrambled, so only its key can read it. The key stays on our server, which refuses to hand it out before 9:00 by the database's clock. Until then, the Start button counts down from seconds the server sends.

{{figure: nine-oclock}}

At Start, the server writes each attempt and sends that browser the key, a few dozen bytes. {{fig:hall-link}} shows what crosses the hall's link at 9:00 now.

{{figure: hall-link@keys}}

Every Start writes a row, so Starts line up briefly at the database. With {{candidates}} pressing Start, one database needs about {{start_s}} to write them all. So every laptop opens the paper within a few seconds of the start, not a minute.

The key is drawn from a secure random source when the board uploads the paper. The correct answers never leave our side, since marking happens on the server.

> Know first: a **CDN** is a network of servers near users that hand out the same files. The locked paper is one file for everyone, so a CDN can serve it. Every candidate's copy adds up to {{paper_burst}}, and in the normal case our own servers carry none of it.

Nor can each clock start when its paper arrives. Only the browser knows when that is, and step 2 showed it can't be trusted with time.

The cost: the paper sits on every laptop before 9:00, safe only while the key stays secret. And someone who logs in at 9:00 waits for the download on their own time, so the board tells candidates to log in early.

Everyone now has the same paper in the same order. The board ruled that out: neighbours could copy by question number.

## Step 4: Keep each candidate's order through a reload {#same-order}

The board wants each candidate's questions in their own order. Say the browser shuffles them as it loads. Ravi's third question is on acids. He reloads the page at 9:40, and acids is now his fifth.

> Think first: Each candidate sees their own order. What keeps Ravi's order the same after a reload?

{{fig:two-orders}} shows the trouble. A reload shuffles again. And an answer kept by its place lands on a different question: Ravi's third answer now sits on Moles.

{{figure: two-orders@before}}

| Option | Verdict |
|---|---|
| Shuffle in the browser on each load | Breaks: a reload shuffles again |
| Rebuild the order each time from a secret number per candidate | Works at a cost: one number to store, but a question changed after Start changes the order |
| Pick the order at Start and store it on the attempt | Our pick |

So the server picks the order once, at Start, from a secure random source. It writes the list of question ids on Ravi's attempt row, and sends it with the key. A reload, or another laptop, gets the same order back.

{{figure: two-orders@after}}

Every answer is kept against the question's id, never its place on the screen. All this costs is a list of ids per attempt. But Ravi's answers still live only in his browser.

## Step 5: Save each answer as it is given {#autosave}

At 9:50 Ravi's laptop freezes. The proctor moves him to a spare laptop. Fifty minutes of answers lived only on the frozen page.

> Think first: Ravi's laptop freezes at 9:50 and he moves to a spare. What should already be on our side?

His answers, sent as he works rather than at the end.

| Option | Verdict |
|---|---|
| Keep answers in the laptop's own storage until Submit | Breaks: a frozen laptop, or a move to another, loses them all |
| Send every answer every thirty seconds | Works at a cost: up to half a minute of work at risk, and every answer resent each time, changed or not |
| Save changed answers within seconds, queued in the laptop first | Our pick |

So the browser saves changed answers as Ravi works: at most one save every {{save_interval_s}}, holding every answer that changed since the last. That caps how often any one candidate writes.

Each save goes first to a queue: a list kept in the laptop's own storage, waiting to be sent. The browser sends what's in the queue, and removes each save once the server says it has it. Beside each question, Ravi sees "Saving...", then "Saved".

The queue is what carries a dropped connection. At 10:12 the hall's wifi drops for three minutes. Saves pile up in the queue, and when the wifi returns, the browser sends them, as {{fig:wifi-drop}} shows.

{{figure: wifi-drop}}

After Start, the laptop's storage also keeps the key and the order. So a reload, or a crashed browser, opens the paper again without the network.

On the server, each answer is an **upsert**: a write that inserts the row, or replaces the one already there. There's one row per attempt and question.

A save must also check that the attempt is still open and on time. That check reads the attempt row, while the write changes an answer row. So the server does both in one transaction, a group of writes that happen together or not at all.

The transaction starts by locking Ravi's attempt row, which makes any other change to it wait. Below, BEGIN and COMMIT mark the transaction, and FOR UPDATE takes the lock. ON CONFLICT turns the insert into the upsert, and `excluded` is the row we tried to insert.

```sql
BEGIN;
-- lock Ravi's attempt; no row back means it's closed or past its time
SELECT id FROM attempts
WHERE id = :attempt AND status = 'open' AND now() <= deadline + :grace
FOR UPDATE;
INSERT INTO answers (attempt, question, choice)
VALUES (:attempt, 'acids', 'B')
ON CONFLICT (attempt, question) DO UPDATE SET choice = excluded.choice;
COMMIT;
```

The lock costs almost nothing here. Only Ravi's own saves touch his attempt row, and they come seconds apart.

When Ravi logs in on the spare laptop, his browser reads the saved answers back. He loses whatever hadn't shown "Saved". That's usually a few seconds, but it's all of an offline stretch.

Is one database enough? Every candidate saves at most once every {{save_interval_s}}, so at most {{save_rate}} arrive.

One database takes {{db_writes}}. {{fig:save-load}} draws the two to scale.

{{figure: save-load}}

The price of this step is a write each time answers change. One database carries it, so a database per hall buys nothing.

But saves now travel at different times, from a queue. Two saves of the same question can arrive out of order.

## Step 6: Keep the newest answer when saves cross {#versioned-saves}

At 10:12 Ravi picks B for the acids question. The save goes out just as the wifi drops, and no reply comes, so B stays in the queue. At 10:14 he changes his mind to C, and C joins it.

The wifi returns at 10:15, and C lands. Then B lands after it: the laptop's network had kept retrying that first request, out of the page's sight.

> Think first: B is sent before C but lands after it. How does the server know to keep C?

With our upsert, the last save to arrive wins. So the row says B, though Ravi chose C, as {{fig:crossed-saves}} shows.

{{figure: crossed-saves@before}}

| Option | Verdict |
|---|---|
| Keep whichever save arrives last | Breaks: B arrives last, and Ravi's answer goes back to B |
| Stamp each save with the server's time on arrival | Breaks: arrival order is the problem, and B still arrives last |
| Queue one save per question, and send one at a time | Breaks: B had already left; a request already sent can still land late |
| A version per question, kept only if higher | Our pick |

Nor can we sort them by the time on Ravi's laptop, as step 2 showed.

Instead, each save carries a version: a count the browser raises each time that question's answer changes. The server keeps a save only if its version is higher than the one stored. That's a **conditional write**: the database makes it only if a check on the stored row holds, in the same statement.

```sql
INSERT INTO answers (attempt, question, choice, version)
VALUES (:attempt, 'acids', 'B', 2)
ON CONFLICT (attempt, question) DO UPDATE
SET choice = excluded.choice, version = excluded.version
WHERE answers.version < excluded.version;
```

This statement replaces step 5's upsert, inside the same transaction. Here's the acids question, one event at a time.

1. It's stored as A, version 1.
2. At 10:12 Ravi picks B, version 2. It's sent as the wifi drops.
3. At 10:14 he picks C, version 3. It waits in the queue.
4. C arrives: 3 beats 1, so it's stored.
5. B arrives: 2 doesn't beat 3, so nothing changes.

The row reads C, version 3.

{{figure: crossed-saves@after}}

Each save already holds the attempt's lock from step 5, so two saves can't interleave. We still put the check in the write itself, so no other path to the row can skip it.

An ignored save isn't an error: its reply carries the stored version. After a reload, the browser sends its queue first. Then it counts up from the higher of its own version and the server's, so its next save always beats what's stored.

Locking the answer while the browser reads and then writes would work, badly. The database would hold the row while a far-off browser decides, and that browser may vanish.

Versions cost one number per answer, kept in the browser and on the row. Every save is safe now. Submit, though, can be lost on the way, or sent twice.

## Step 7: Submit exactly once, on time {#submit-once}

Back to the problem from the start. Ravi clicks Submit at 10:59:58, and the server records it. But the reply is lost.

At 11:00:20 his browser sends Submit again, after the deadline and its {{grace_s}}.

> Think first: Ravi's Submit at 10:59:58 went through, but the reply was lost. What should his retry at 11:00:20 get?

Our check from step 2 tests the time first. So the retry is refused, and Ravi sees "Too late" for an exam he submitted on time, as {{fig:submit-retry}} shows.

{{figure: submit-retry@before}}

| Option | Verdict |
|---|---|
| Check the deadline first, then the status | Breaks: the retry is refused, though the first Submit was on time |
| Let a second Submit replace the first | Breaks: its time is 11:00:20, so Ravi is marked late |
| Check the status first, and return the stored receipt | Our pick |

What we need is a Submit that's safe to send twice. That's **idempotency**: a request has the same effect however many times it is sent.

Submit carries only the answers not yet confirmed "Saved", each with its version. In one transaction, the server locks the attempt row, then checks in this order:

```text
lock Ravi's attempt row
already submitted?          return the stored receipt, whatever the time
past the deadline + grace?  refuse: "Time is up"; the attempt stays open,
                            with what was saved
otherwise                   apply each answer, kept only if its version is higher
                            mark it submitted, store the receipt, return it
```

The receipt says which attempt, when it was submitted, and how many answers it holds. Ravi's retry finds the attempt already submitted, so his screen says "Submitted at 10:59:58".

{{figure: submit-retry@after}}

The lock matters here too. A late save from the queue takes the same lock, so it can't slip in between the check and the close. It waits, finds the attempt closed, and changes nothing.

{{fig:deadline-bands}} shows where a save or a Submit lands, by when it reaches us. Up to 11:00:00 it's on time. Through the grace, to 11:00:10 and including it, it's still kept. After that it's refused, even a save that sat too long in a laptop's queue, unless the attempt was already submitted.

{{figure: deadline-bands}}

Making the grace a few minutes would hide the problem and open another. A browser that ignores zero could keep changing answers for minutes. And a slow enough retry would still miss it.

Submit is also the busiest moment. Say every candidate clicks it in the last {{grace_s}}: that's {{submit_rate}}, each a close and a few answers.

One database takes {{db_writes}}, so a Submit waits only briefly for its turn. That matters, since the wait counts against the grace.

One case is left. If Ravi's first Submit never reached us, the retry is too late. The attempt stays open, so time the board adds later still counts, and scoring closes it with every answer saved in time.

Ravi sees "Time is up. Your answers saved in time are kept." A candidate who never clicks Submit is closed the same way, at scoring.

All of this sits on one database. If it dies, what happens to the saves it just acknowledged?

## Step 8: Lose no saved answer when a machine fails {#copies}

At 10:30 the database's machine dies. Say we kept one replica: a copy on another machine that follows every write. It takes over, but it was copied a moment behind. Ravi's save at 10:29:59, already marked "Saved", never reached it.

> Think first: The database dies at 10:30. Ravi's screen said "Saved" at 10:29:59. Is his answer still there?

No. {{fig:machine-dies}} shows the gap. The browser dropped that save from its queue once it was told "Saved", so nothing will send it again.

{{figure: machine-dies@before}}

| Option | Verdict |
|---|---|
| One replica, copied a moment behind | Breaks: the last saves before a failure are lost, though candidates were told "Saved" |
| One replica, copied before each reply | Works at a cost: if that replica is down, every save waits |
| Three copies, and reply once two have it | Our pick |

A backup every hour would be worse: up to an hour of answers gone.

So we copy each save before saying "Saved". We keep three copies of the database. The primary is the one machine that takes writes, and two followers copy them in order.

The primary replies only once one follower also has the save, so two of three hold it. That's **synchronous replication**: the database replies only once another machine also has the write.

{{figure: machine-dies@after}}

A switch needs two of the three machines to agree the primary is gone, and the old primary is shut out from taking writes. Otherwise one that's only cut off, not dead, could keep saying "Saved" after another took over.

Then we compare both followers and promote the one furthest along. They hold the writes in the same order, so that one has every save that got a reply. If only one answers, we wait: alone, it may lack the newest saves.

The switch takes up to a few tens of seconds. Meanwhile, saves wait in the laptops' queues, and candidates keep answering under "Saving...". If the switch crosses a deadline, we add the lost time to every attempt it touched, as for any outage of ours.

The web servers need the same care. We run a few behind a load balancer, which spreads requests across them. Sessions live in the database, so a web server keeps nothing, and one that dies loses nothing.

The price: each save waits a few milliseconds for one more machine. And we run three database machines instead of one, kept until the results are out.

Answers are now safe. Next they must be scored, but Lena is still writing until 11:30.

## Step 9: Score every attempt after the last deadline {#score}

Scoring means checking each saved answer against the correct one and adding up the marks. If it starts at 11:00, it reads Lena's attempt while she's still answering.

> Think first: Ravi's exam ends at 11:00, Lena's at 11:30. When can scoring start?

After the last deadline. {{fig:extra-time}} shows the two deadlines, each with its grace.

{{figure: extra-time@before}}

Scoring is a **batch job**: a program run once over all the data, rather than on each request. It starts when every attempt's deadline and grace have passed, by the database's clock. That's 11:30:10 for this exam, from Lena's row, not 11:00.

{{figure: extra-time@after}}

The job closes any attempt still open, under the same lock a save takes. It marks each attempt's saved answers and writes one result row per attempt.

A second run replaces each attempt's result row, never adds one. So if the board corrects an answer, we simply run the job again.

We could score each attempt as it's submitted, but it buys little. Nobody sees a score before release anyway. And a corrected answer would still mean scoring everyone again, so we'd need the job regardless.

What we give up is speed: results wait until the longest extra time runs out. A proctor who adds time late moves the start of scoring too.

The results now exist. Who sees them, and when?

## Step 10: Release results to everyone at once {#release}

The board checks the results, then releases them for everyone at a time it sets.

> Think first: Scores are ready at noon. The board releases them next Tuesday at 9:00. What stops anyone seeing them early?

Results are written hidden. Releasing is one write: the board sets the exam's release time. Before the database's clock passes that time, the page says only when results come out, as {{fig:results-day}} shows.

{{figure: results-day}}

The page reads Ravi's score with one query. It joins his result to his attempt and its exam, and returns nothing until release.

```sql
SELECT r.score
FROM results r
JOIN attempts a ON a.id = r.attempt
JOIN exams e ON e.id = a.exam
WHERE a.candidate = :ravi AND e.id = :chemistry
  AND now() >= e.release_at;
```

Emailing each candidate as they're scored would send results out one by one, before the board's check.

At release, many candidates open the page in the same minute. Even if all {{candidates}} do, that's about {{release_reads}}, each one small. Our database takes that easily. Copying results into a cache, a fast store that keeps answers ready, buys nothing here.

The cost: nobody sees a result early, even a correct one. And a score changed after release needs a note to the candidate.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Ravi's exam on another, quiet morning, when nothing goes wrong and he finishes early.

{{figure: flow-exam}}

1. At 8:40 Ravi logs in, and his browser fetches the locked paper from the CDN.
2. At 9:00 he presses Start. The server writes his attempt, with his deadline and his order.
3. It sends the key, his order and the seconds left. The paper opens.
4. Each answer goes to the laptop's queue, then to the server, with its version.
5. The server keeps it if the version is higher and the attempt is open and on time, on two of three copies.
6. It replies "Saved", and the countdown resets to the server's seconds left.
7. At 10:41 Ravi clicks Submit. The server applies his last answers, closes the attempt, and returns a receipt.

The second is scoring, then release.

{{figure: flow-results}}

1. At 11:30, plus the grace, Lena's deadline has passed, and every attempt is closed or past its deadline.
2. The scoring job closes any attempt still open, and marks each one's saved answers.
3. It writes one result per attempt, hidden.
4. The board checks the results and sets the release time.
5. At that time, Ravi opens the results page and sees his score.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the clock, saving through a dropped connection, and Submit. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who sits, where, what counts as on time |
| 5 | Step 1: login to Submit on one server |
| 10 | Steps 2 to 4: the server's clock, the locked paper, the stored order |
| 15 | Steps 5 to 7: saving as you go, versions, Submit safe to send twice |
| 10 | Steps 8 to 10: copies, scoring, release |

Don't open with arithmetic. Say once that the load fits one database, and why. Then spend the time on what goes wrong.

Expect a push on one of these. Each is answered under Go deeper.

- Ravi logs in on a second laptop. What happens to the first?
- The hall's wifi is down at 11:00. Are those answers lost?
- How does the countdown stay right after the laptop sleeps?
- How do you stop candidates copying?
- What if ten exams run at once, each this size?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one candidate's morning, and fixed each moment that broke. Each fix lives somewhere on the final map.

1. One server and one database ran an exam from login to Submit.
2. A slow laptop clock: the server keeps the deadline, and sends the seconds left.
3. The hall's link at 9:00: the paper arrives early and locked, and only the key comes at 9:00.
4. A reload: the order is picked once, and kept on the attempt.
5. A frozen laptop: each answer is saved within seconds, through a queue in the laptop.
6. Saves that cross: a version per answer, kept only if higher.
7. A lost reply to Submit: check the status first, and return the stored receipt.
8. A dead database: reply "Saved" only once two of three copies have it.
9. Extra time: score after the last deadline.
10. Results day: one release time, checked against the database's clock.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### One candidate, two laptops {#two-laptops}

Ravi logged in again on the spare laptop at 9:50. What happens to the frozen one?

Each attempt has one live session, and the attempt row keeps its id. A new login for the same attempt writes a new session id there. Every save and Submit checks that id under the attempt's lock, just as it checks the time.

The spare laptop then reads Ravi's order, his saved answers and their versions.

{{figure: two-sessions}}

If the frozen laptop wakes, its page turns read-only. It says "This exam continues on another laptop." Any save still in its queue is refused, since its session is no longer the live one.

That refusal matters. Both laptops would count versions up from the same number. A save from each could carry the same version with different answers, and neither would win cleanly.

The cost: answers on the frozen laptop that never showed "Saved" are lost. A proctor's note on the attempt records the move, in case of a dispute.

### When the wifi, the paper or we fail {#outages}

**The hall's wifi is down at the deadline.** Saves made before 11:00 wait in the queue. If they reach us after the grace, they're refused.

Meanwhile the page says "Offline. Your answers are kept on this laptop and will be sent." The countdown keeps going from the last seconds left, and at zero the page locks.

The proctor reports the outage, and the board can add time to every attempt in the hall. The new deadline is written on each attempt row, so the queued saves land in time.

**The locked paper won't download.** The browser retries from the CDN, then from our own servers. Before 9:00, the proctor's screen shows which laptops have the paper, so a slow one is moved early. A candidate whose paper arrives after 9:00 loses that time, like a late starter, unless the proctor adds it back.

**Our servers go down across the deadline.** From 10:55 to 11:02, nobody can save. That's our fault, not the candidates'. So we add the lost minutes to every attempt the outage touched, written on their rows.

{{figure: outage}}

Ravi's browser hits zero at 11:00 and locks the page, with his last answers in the queue. It doesn't submit. His new deadline is 11:07, so when the servers return, his queue drains and the reply says minutes remain. The page unlocks, and the scoring job starts later too.

### How the countdown stays right {#countdown}

Each reply carries the seconds left, but it took time to arrive. So the browser takes off half the time the request took, there and back.

Between replies, the browser counts with its own steady timer, which measures time passed rather than the time of day. Setting the laptop's clock back doesn't move it.

A laptop that sleeps stops its timers. So when it wakes, the browser asks for the seconds left before showing anything. A tab in the background has its timers slowed. So the countdown is worked out from the time passed, never by counting ticks.

### Keeping the exam honest {#honest}

The design already helps. The paper stays locked until 9:00, and the correct answers never leave the server. Each candidate has their own order, and one live session.

Pools of questions go further. The board writes several versions of a question, each as hard as the others. At Start, the server draws one from each pool for Ravi, and stores the draw with his order. Neighbours then don't even share questions.

Webcam watching would add a video stream per candidate: far more data than the answers, and people to review it.

### Questions a person marks {#essays}

Essays can't be marked by the scoring job. Instead, the job hands each essay to a marker, through a queue of work. A second marker marks it again, without seeing the first mark.

If the two marks are close, the result is their average. If they're far apart, a third marker decides. Results wait for every essay to be marked, so the release time must leave days, not hours.

### Many exams, and a much bigger day {#bigger}

One database carries {{db_writes}}. Ten exams this size at once would ask for ten times our saves, which is past it.

Then we split the data, by exam. That's **sharding**: splitting data across databases by a key.

Every save and every Submit touches one attempt and its answers, so each transaction stays on one database. Scoring an exam reads one database, and nothing ever needs two at once.

The attempt is the natural unit. If one exam alone outgrew a database, we'd split by attempt instead, and scoring would read every database in turn.
