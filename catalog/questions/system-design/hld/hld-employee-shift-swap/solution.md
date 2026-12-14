## The question {#question}

A big restaurant chain wants an app for shift swaps. Staff post shifts they can't work, and colleagues offer to take them or to swap one of their own. A manager approves each change.

A shift must never have two people on it, and no one may work past the legal hour limit.

Saltbush is the chain. At its Elm Street restaurant, Maya, a cook, has a class on Friday evening. So she can't work her Friday close, 5pm to 11pm, and she posts it.

Leo, another cook, offers to take it. Priya offers a swap: her Sunday brunch for Maya's Friday close. Dana, the manager, sees both offers on her phone.

{{figure: question}}

Here's one problem to keep in mind. On Wednesday at 9:00, Dana approves Leo's offer. In the same instant, Omar, her assistant, approves Priya's swap on his own phone.

Each approval reads the post as open, then writes, as {{fig:two-taps}} shows. Who works Friday close? Step 4 answers it.

{{figure: two-taps@taps}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who may take a posted shift? | Staff of the same restaurant, trained for that role. A cook's shift goes to cooks. Swaps between restaurants can come later. |
| Who approves, and is one approval enough? | The restaurant's manager or assistant manager. Either one's yes is enough. |
| What's the hour limit? | It depends on the place and the person's age. Each person has a weekly cap, Monday to Sunday in the restaurant's own time. Leo's is 40 hours, and exactly 40 is allowed. |
| Until a manager approves, who works the shift? | The person who posted it. A post that isn't approved in time just closes, and they still work it. |
| How big is the chain? | {{restaurants}}, with about {{staff_per_restaurant}} each. Most posts come the evening a new week's schedule goes out. |

So here's what the app must do.

- Staff post a shift they can't work. Colleagues offer to take it, or to swap one of their own shifts for it.
- Only staff who could work the shift see the post.
- A manager approves each change. The schedule changes only then.
- A shift never has two people on it. No one holds two shifts that overlap, or works past their weekly limit.
- Managers see what waits for them, and every change made.

It serves {{staff}}, and it's busiest the evening a schedule goes out. Everyone involved hears about a change within seconds. And an approved change is never lost, even when a database server fails.

We're not building swaps between restaurants, the schedule itself, or pay and the time clock.

## The numbers that matter {#numbers}

One sum decides the shape of this design: how many databases we need.

Each of the {{staff}} works about {{shifts_per_person}}. About {{posted_share}} of shifts get posted, which makes {{posts_per_week}}.

About {{peak_hour_share}} of them come in the hour after a schedule goes out: {{peak_posts}}.

Each post brings about {{actions_per_post}} to the database: the post, a few offers, an approval. So the busiest hour sees {{peak_actions}}, each writing about {{rows_per_action}}.

A post also saves one message for each cook who should hear. That's everyone else at the restaurant at most, {{push_max}}. Those messages add {{peak_messages}}, so the busiest hour writes about {{peak_rows}} in all.

One modest database writes about {{db_writes}}. That's {{headroom}} our busiest hour, as {{fig:write-load}} shows. So one database holds the whole chain, and every rule is checked in one place. That shapes every step after.

{{figure: write-load}}

How far a post reaches is the second number. It never leaves one restaurant, so the app can send each message itself. We need no system for sending one message to millions.

## Step 1: Post a shift and let a colleague take it {#post-and-take}

Start with the plainest version.

> Think first: Maya can't work Friday close and Leo will. What's the least the app has to store and change?

Keep the schedule in a database: a program that stores tables of rows and answers questions about them, called queries. The schedule is a table of shifts, with one row per shift. A row holds the restaurant, the role, the start and end, and who works it. Maya's Friday close is one row, with her name on it.

Her post is a row in a second table, posts. It names the shift, who posted it, and its state: open.

```sql
-- Maya posts Friday close on Monday
INSERT INTO posts (shift_id, posted_by, state)
VALUES (:friday_close, 'Maya', 'open');
```

When Leo takes it, two rows change. Friday close gets Leo's name, and the post becomes filled.

```sql
BEGIN;
UPDATE shifts SET person = 'Leo'   WHERE id = :friday_close;
UPDATE posts  SET state = 'filled' WHERE id = :post;
COMMIT;
```

{{figure: shift-table}}

BEGIN and COMMIT mark where a group of writes starts and ends. Here they make a **transaction**: a group of writes the database makes all together, or not at all. The moment it saves them is called the commit.

Say the server crashed between the two writes. Friday close would be Leo's while the post still looked open, and someone else could take it again. Inside a transaction, a crash leaves both rows as they were.

That server is one of our app servers: many copies of the same program, behind the app. Any of them can take any tap. The database is the one place that holds the truth.

That's the simplest app that works. But nothing checks who takes the shift, and no manager sees the change before it happens.

## Step 2: Let a manager approve each change {#approval}

The chain wants a manager's yes on every change. Until then, Maya still works Friday close.

> Think first: Dana must say yes before anything changes. What does the database write when she taps approve?

So taking becomes offering. Leo's tap now writes a row in a third table, offers, saying he'd take the post. The offer waits, and Friday close stays Maya's.

An offer can also be a swap. Priya offers her Sunday brunch, 10am to 3pm, for Maya's Friday close. Her offer row also names the shift she would give.

Dana sees both offers, and taps approve on Leo's. One transaction now writes four rows.

```sql
BEGIN;
UPDATE shifts SET person = 'Leo'     WHERE id = :friday_close;
UPDATE posts  SET state = 'filled'   WHERE id = :post;
UPDATE offers SET state = 'approved' WHERE id = :leo_offer;
UPDATE offers SET state = 'declined' WHERE post_id = :post AND id <> :leo_offer;
COMMIT;
```

Had she approved Priya's swap instead, the same transaction would also move Sunday brunch to Maya.

{{fig:approval-rows}} shows why it's one transaction. Written one at a time, a crash after the first write leaves Friday close Leo's, with the post open and both offers waiting. Omar could then approve Priya's.

{{figure: approval-rows}}

A post now has a few states, and only some moves between them make sense. An open post can be filled or cancelled, but a filled post can't be filled again. This is a **state machine**: a fixed set of states, and the moves allowed between them. An offer has its own: waiting, then approved, declined or withdrawn.

{{figure: post-states@approval}}

Before it writes, the server reads the post and the offer. It refuses a move their states don't allow, such as approving a declined offer. Once the transaction commits, the server sends the news to Leo, Maya and Priya.

Waiting is the price. A post can sit for days, with Maya on the schedule the whole time, and that's what the chain wants. But every cook at Elm Street sees Maya's post. So do waiters who can't cook, and cooks already near their limit.

## Step 3: Show the post only to staff who may take it {#eligible}

Only staff who could work Friday close should hear about it.

> Think first: Elm Street has cooks, waiters, and people already near their limit. Who should hear about Maya's post?

Three things decide it. The person must be a cook. They must be free from 5pm to 11pm on Friday. And they must stay within their weekly limit, by taking the shift or by swapping one of theirs from the same week.

The last one needs care. Leo has 34 hours this week, and Friday close is 6. Taking it puts him at 40, which is allowed.

Priya has 38, so taking it would put her at 44. But if she gives up her 5-hour Sunday brunch, she ends at 39. So Priya should see the post too, and a rule of "hours plus six must fit" would hide it from her.

When Maya posts, the server runs one query over Elm Street's staff and their shifts that week. {{fig:cook-filter}} walks through it.

{{figure: cook-filter}}

A swap is checked for both people. Priya must fit after giving Sunday brunch and taking Friday close. And Maya must be free on Sunday morning, and within her own limit after taking Sunday brunch. Hours only net out inside one week, so a swap across two weeks is checked in each week on its own.

Each cook left gets a **push notification**: a message the phone shows even when the app is closed. The phone's maker runs a push service that delivers it. A post reaches {{push_max}} at most, so the app server sends each one itself.

The same checks run again when someone offers, and again when a manager approves. Between Monday and Wednesday, Leo might pick up another shift, so Monday's answer may no longer hold. {{fig:check-points}} lays out what each moment checks.

{{figure: check-points}}

Monday's list only decides who hears. The check at approval decides the schedule.

But that check is a read, then a write. The server reads the post and the shifts, decides all is well, then writes. Two managers who approve in the same instant both read before either writes. That's the problem from the start.

## Step 4: Stop two approvals filling one shift {#two-approvals}

Back to Wednesday at 9:00, and the two taps on Friday close.

> Think first: Dana and Omar tap approve on two offers for Friday close in the same instant. How do we make sure only one wins?

Two app servers take the two taps, each in its own transaction. Here's the order things happen in.

1. Dana's transaction reads the post: open.
2. Omar's transaction reads the post: open.
3. Dana's writes Friday close to Leo, and commits.
4. Omar's writes Friday close to Priya, and commits.

Leo and Priya are both told yes. The schedule ends with whoever wrote last.

{{figure: two-taps@both-yes}}

So the transaction didn't help. It makes a group of writes all or nothing, but it doesn't stop another transaction reading the same row first. How much one transaction sees of another is set by the isolation level. At the usual level, both reads see open.

So put the check inside the write, as a guard: a condition in the update itself that must still hold. Dana's approval marks the post filled only where it's still open, and Leo's offer approved only where it's still waiting.

```sql
UPDATE posts SET state = 'filled'
WHERE id = :post AND state = 'open';          -- one row, or none
UPDATE offers SET state = 'approved'
WHERE id = :leo_offer AND state = 'waiting';
```

The database runs each update as one step. It locks the post's row, so nobody else can change it until this transaction ends, then checks the condition and writes. Omar's update of the same row waits for Dana's transaction to finish. Then it checks the post, finds it filled, and changes no row.

The server sees that no row changed, and rolls Omar's whole transaction back, Sunday brunch and all. Omar's screen says Friday close went to Leo.

{{figure: two-taps@guarded}}

This is **optimistic locking**: write a row only if it's still what you read, and give up or try again if not. Nobody holds a lock while a manager reads. A lock lasts only as long as one write.

Guarding the post alone falls short, though. Priya offered her Sunday brunch on Maya's post, and also on Ravi's post, for his Thursday lunch, 11am to 4pm.

Say Dana approves one of those swaps and Omar the other, in the same instant. That's two posts and two offers, so both guards pass. Maya and Ravi are both told Sunday brunch is theirs.

So the shift itself gets a guard. Each shift row gets a version: a number that goes up by one on every change. An offer saves the version of every shift it would move. Both of Priya's offers saved Sunday brunch at version 3.

```sql
UPDATE shifts SET person = 'Maya', version = version + 1
WHERE id = :sunday_brunch AND version = 3;    -- the version the offer saved
```

Dana's approval finds 3, moves Sunday brunch to Maya, and sets the version to 4. Omar's finds the new version, changes no row, and rolls back. Ravi's post stays open. Priya's offer there no longer matches, so the app shows it as no longer possible.

{{figure: two-posts}}

The version proves more than who works the shift. If anything about Sunday brunch changed since Priya offered it, the approval fails, so nobody is moved on terms they didn't see.

Here's how the other ways compare.

| Option | Verdict |
|---|---|
| Read, check and write inside one transaction | Breaks: both transactions read the post as open before either writes |
| Lock Friday close while a manager has the offer open | Works at a cost: Dana may read for ten minutes while everyone waits, and the lock needs a timeout |
| Lock the rows briefly at the tap, then read them again | Works at a cost: every path must lock first, and recheck every field the offer relied on |
| Fill the post only where it's still open | Needed, but not enough: Sunday brunch can move through two posts at once |
| Also a version on each shift, saved with the offer, checked in the write | Our pick |

{{fig:lock-while-reading}} shows the cost of the long lock. Omar waits for as long as Dana reads.

{{figure: lock-while-reading}}

Our pick has a price too. The loser's tap fails, and that manager must look again. Approvals of one shift come a few a week, so that's rare. And every path that changes a shift must bump its version, or the check means nothing.

Every guard now sits on a shift or a post. A person's week, spread over many shifts, has none.

## Step 5: Keep each person under the hour limit {#hour-limit}

The next week, Leo starts at 34 of his 40 hours again. Maya posts her Friday close, and Priya posts her Saturday lunch, 11am to 4pm. Leo offers on both: 6 hours and 5.

> Think first: Two approvals for Leo, on two different shifts, both pass every guard. What did nobody guard?

Dana approves one and Omar the other, in the same instant. Each reads Leo's week, sees 34 hours, and finds room. Each writes a different shift row on a different post, so every guard passes. Leo is at 45.

{{figure: leo-week@both}}

Hours aren't the only thing spread over a week. Ravi, at 20 hours, offers on Maya's Friday close, and on Jon's Friday late, 7pm to 11pm.

Approved in the same instant, he stays well under his limit. But he's booked in two places from 7pm.

{{figure: ravi-friday}}

Both are **write skew**: two writes to different rows that each pass their check, and together break a rule. Each check read the week, and the week wasn't any one row.

So give the week a row. Each person has one row per week, holding the hours so far and a version.

The rows are made when a week's schedule goes out, one for every staff member, at zero hours if they have no shifts. A new hire gets theirs when added. A missing row is a bug to report, never a quiet "no" to Leo.

Every write that changes who works when updates the week row of each person it touches, in the same transaction. That includes a swap of equal hours. The update holds only where the version is still the one this approval read.

```sql
UPDATE weeks SET hours = 40, version = version + 1
WHERE person = 'Leo' AND week = :next_week AND version = 12;
```

The approval reads Leo's week row first, then his shifts, and checks the hours and any overlap. The order matters. Read the shifts first, and another approval could commit between the two reads. This one would then see the new version beside the old shifts, and pass.

Dana's approval moves Leo to 40 hours, and his version to 13. Omar's update finds 13, not the 12 it read, and changes no row.

{{figure: week-table}}

This time the server tries again, once, since only its own read was out of date, not the offer. It reads Leo's week row afresh, then his shifts, and finds 40 hours. Another 5 would pass his limit, so it refuses, and Omar sees why.

Ravi's second approval goes the same way. It reads again, finds Friday close already his, and refuses the overlap.

| Option | Verdict |
|---|---|
| One update that adds the hours only where the total stays within the limit | Works at a cost: it stops 45, but not Ravi's overlap, which stays under his limit |
| A no-overlap rule on each person's shifts, where the database has one | Works at a cost: it stops Ravi's overlap, but not Leo's 45 |
| The strictest isolation level, serializable, which acts as if transactions ran one at a time | Works at a cost: it aborts one of the two, but every writer must use it, and retry |
| Lock Leo's staff row, then read | Works at a cost: hours aren't stored, so each approval adds them up, and one lock covers all of Leo's weeks |
| A week row per person, with hours and a version | Our pick |

{{figure: leo-week@guarded}}

Here's what it costs. A swap now writes two shifts and two week rows, all guarded, or four week rows if its shifts fall in different weeks. Two approvals for one busy cook at once will retry, which is rare.

And a manager's own edits must run the same checks, and update the week rows too.

The schedule is now right in the database. But Leo, Maya and Priya hear about it from a message sent after the save.

## Step 6: Tell everyone once the change is saved {#tell-everyone}

Dana's approval commits at 9:00. Then the app server restarts, before it sends the pushes.

> Think first: The change is saved, and three people need to hear about it. How do we make sure they do, and only if it was saved?

Leo never hears he works Friday close. Maya never hears she's free, and plans to come in.

Sending first is no better. If the commit then fails, Leo was told yes for nothing. {{fig:push-timing}} shows both orders.

{{figure: push-timing}}

| Option | Verdict |
|---|---|
| Send the pushes before the commit | Breaks: a push can't be taken back if the commit fails |
| Send them after the commit | Breaks: a crash between the two loses them |
| Put them on a queue, a list a worker takes jobs from, after the commit | Breaks: the crash can still come between the commit and the queue |
| An outbox table, written with the change, sent by a relay | Our pick |

So write the messages into the database, with the change. A table called the outbox holds one row per message. Dana's approval writes three, for Leo, Maya and Priya, in the same transaction as the change. So a message exists exactly when its change does.

A relay, a small worker on its own machine, reads unsent outbox rows every second. It sends each push, then marks the row sent. If the relay dies, it restarts and picks up where the rows say.

{{figure: change-and-messages}}

This is a **transactional outbox**: messages saved in the same transaction as the change, and sent later by a relay. The pushes when a post opens, and to Dana and Omar when an offer comes in, go the same way.

It isn't free. A message comes up to a second late. A relay that crashes after sending, but before marking, sends it again. So each message has an id, and the push carries it, so a repeat replaces the first on the phone.

And a push may never reach a phone that's off. So the push is a nudge, not the record. The app loads the current schedule whenever it opens.

Staff now hear. Managers still need one place to see what changed, and who changed it.

## Step 7: Show managers what waits and what changed {#manager-view}

Dana needs one screen: the offers waiting for her, soonest shift first, and every change made at Elm Street.

> Think first: Dana opens the app Wednesday morning. What does she need to see, and where does each part come from?

The waiting list is one query: Elm Street's open posts with their waiting offers, soonest shift first. Each offer shows the cook's hours after it, from their week row.

{{figure: manager-screen}}

The history is the new part. A shift row holds only who works it now, so who had it before is gone. Outbox rows are cleared after a while. The history needs a table of its own.

It's an **audit log**: a table of every change, that only ever gains rows. Every approval writes one row per shift it moved, in the same transaction, and so does a manager's own edit. The row says who had the shift, who has it now, who approved, and when. Nothing ever updates or deletes a row of it.

```sql
INSERT INTO history (shift_id, from_person, to_person, approved_by, at)
VALUES (:friday_close, 'Maya', 'Leo', 'Dana', now());
```

{{figure: history-rows}}

Written in the same transaction, the history can't miss a change, and can't hold one that never happened. A swap writes two rows, one per shift.

It costs little. The history keeps every change for as long as labour law asks, at a few rows per approval.

One case is left: a post that nobody approves before the shift starts.

## Step 8: Close posts nobody approved in time {#cutoff}

Suppose Dana is off on Thursday and Friday, and Omar never opens the app. Leo's offer waits. At 5pm on Friday the shift starts, and the post is still open.

> Think first: Leo's offer has waited since Tuesday, and Friday close starts at 5pm. What should happen, and when?

Approving the first offer on its own would skip the manager the chain requires. Leaving the post open would let Omar approve Leo at 6pm, for a shift Maya is already working.

So each post has a cutoff, {{cutoff_hours}} before the shift by default. Each restaurant can set its own. Managers get a reminder before it, as {{fig:post-timeline}} shows.

{{figure: post-timeline}}

1. An approval must land before the cutoff. Its update of the post holds "still open, and before the cutoff", by the database's own clock, never a phone's or a server's.
2. A job, a small program that runs on a timer, wakes every minute. It closes each open post past its cutoff, with the same guard: only where the post is still open.
3. Closing writes outbox rows. Maya hears she still works Friday close, and Leo hears his offer has closed.

```sql
UPDATE posts SET state = 'closed'
WHERE state = 'open' AND cutoff <= now();
```

The job and a late approval both need the post open. Whichever writes first wins, and the other changes no row. So they can't both win.

{{figure: post-states@cutoff}}

The trade: a late yes is refused. Maya must come in, or call Dana, who can still change the schedule herself.

Every guard we've built lives in one database. What if that machine fails?

## Step 9: Never lose an approved change {#failover}

Dana's screen says Approved, and the relay has sent Leo's push. A moment later, the database server dies.

> Think first: The database server dies a moment after Dana's approval commits. What must already be true so it isn't lost?

A standby is a copy of the database on another machine, ready to take over from the primary, the one that takes the writes. That switch is called failover. Most standbys are copied asynchronously: the commit returns first, and the copy follows. On a busy evening, the standby may be a few seconds behind.

So it takes over without Dana's approval. Leo was told yes, the schedule says Maya, and Priya's swap can be approved again.

{{figure: server-dies@later}}

| Option | Verdict |
|---|---|
| A nightly backup | Breaks: a failure loses the day's approvals |
| A standby copied asynchronously | Breaks: it loses the last changes, whose pushes are already sent |
| One standby copied synchronously | Works at a cost: if it dies, every commit waits for it, and writes stop |
| Two standbys, and each commit waits for one of them | Our pick |

So copy every change to a standby before the commit returns. That's **synchronous replication**: a commit returns only once a standby has the change too. The standbys sit in other buildings of the same region, a group of data centres close together, so one power cut can't take them all.

We keep two, and a commit returns once either of them has the change. So one dead standby doesn't stop writes, and every change still has a copy.

{{figure: server-dies@copy-first}}

A change the relay can see is on at least one standby, but maybe only one. So at failover we first cut off the old primary, so it can't keep committing. Then we reach both standbys and promote the one further ahead. If only one answers, we wait for the other, since promoting it alone could lose the last approvals.

While that happens, writes fail for a few seconds. The app says it isn't sure the change saved, and that tapping again is safe: the repeat carries the same id, so it changes things once. Schedules still load from the copies, which may be a moment behind.

The cost: each commit waits {{commit_wait_ms}} longer, one round trip, there and back, to a standby nearby. At {{peak_actions}}, that's nothing. If both standbys are down, or the primary is down and none has taken over, writes stop, and the app says so.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya's post and Leo's offer.

{{figure: flow-post}}

1. Maya posts Friday close.
2. One transaction saves the post, open, and an outbox row for each cook who fits.
3. The relay sends each of them a push.
4. Leo offers to take it. The server checks his role, his other shifts and his hours.
5. It saves the offer with Friday close's version, and outbox rows for Dana and Omar, in one transaction.
6. The relay pushes to both managers. Dana's list shows the offer, with Leo at 40 hours after it.

The second is Dana's approval.

{{figure: flow-approve}}

1. Dana taps approve, before the cutoff.
2. In one transaction, the post is filled where it's still open and before its cutoff, and Leo's offer approved where it's still waiting.
3. Friday close moves to Leo where its version is still the one Leo's offer saved.
4. Leo's and Maya's week rows change where their versions match, and Leo stays within 40.
5. Priya's offer is declined, and a history row and outbox rows for Leo, Maya and Priya are written.
6. The commit returns once a standby has it.
7. The relay sends the pushes.

Here's what each table keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two approvals at once, and the cook's week. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who may take, who approves, the hour limit, the size |
| 10 | Steps 1 to 3: post, offer, approve, and who hears |
| 15 | Steps 4 and 5: two approvals at once, and the week |
| 8 | Steps 6 and 7: the outbox and the history |
| 7 | Steps 8 and 9: the cutoff and the standbys |

One sum decides the shape: the busiest hour against one database. Do it early, then spend your time on getting the schedule right.

Expect a push on one of these. Each is answered under Go deeper.

- What if the chain grows ten times?
- How do rest between shifts and minors' hours fit in?
- Why versions, and not locks or the strictest isolation level?
- Leo's phone sends his offer twice. What happens?
- Two offers come in. Who picks?
- Dana edits the schedule while posts are open. What happens to them?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two tables, and let each failure add one part. Each part lives somewhere on the final map.

1. Post and take: a table of shifts, a table of posts, and one transaction.
2. A manager's yes: offers that wait, and states that allow only some moves.
3. Who hears: one query for the cooks who fit, by taking or by a swap.
4. Two approvals at once: writes that hold only where the post is open and the shift's version unchanged.
5. One cook's week: a week row with a version, for hours and overlaps.
6. Pushes after the save: an outbox in the same transaction, and a relay.
7. What changed: a history that only gains rows.
8. Nobody approves: a cutoff, and a job with the same guard.
9. A dead server: two standbys, and each commit waits for one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When one database isn't enough {#one-database}

Ten times the restaurants brings the busiest hour to about {{grown_rows}}, close to the {{db_writes}} one database writes. Most of that is message rows, which a post saves in one insert, so one database still holds. But that's the time to plan a split.

Split by region. A swap stays inside one restaurant, so each restaurant's rows live in one database. Every approval is still one transaction there. The app servers look up a restaurant's region, and send each request to its database.

{{figure: regions}}

Staff who work at two restaurants are the catch. Jon's week spans both, and his week row must live in one place. So keep restaurants that share staff in the same region.

### More labour rules {#labour-rules}

Real labour rules go past a weekly cap.

- A daily cap, checked against the person's shifts that day.
- Rest between a close and the next open, often eight to eleven hours, as {{fig:rest-gap}} shows.
- Minors' hours: no late shifts, and fewer hours on school days.
- A break after so many hours in a row.

{{figure: rest-gap}}

Each is a rule over a person's shifts, so each is checked under the same week row guard.

A rest rule can cross weeks. A Sunday close and a Monday open sit in different weeks, so a change near a week's edge updates both weeks' rows. A shift that runs past midnight into Monday counts its hours as the place's law says.

Weeks run in the restaurant's own time zone, never the server's. And keep the rules in a table per place and age, not in code. A new law is then a new row.

### Locks, isolation and retries {#locks}

A row lock taken at the tap works too. The approval reads the post, the shifts and the week rows with a lock, checks, writes and commits. Nobody else can change those rows in between.

It's a fine answer. We picked versions because the saved version proves the shift is what the offer saw, and the check lives in the write itself.

At the usual isolation level, a transaction sees only committed rows, but two can read the same row and both write.

Repeatable read keeps a row from changing under you, but doesn't stop write skew on different rows. Serializable catches write skew too, by aborting one of the two. Our guards work at the usual level.

Offers and cancels need the guard as well. Leo's offer could read the post as open just as Dana approves another, then wait forever on a filled post. So saving an offer locks the post's row and requires it open, in one transaction. Maya's cancel uses the same "still open" guard.

Two swaps can lock the same rows in opposite order: Dana's takes Friday close, then Sunday brunch, and Omar's the reverse. Each waits for the other, a deadlock. The database spots it and aborts one. To make it rare, every approval updates its rows in one order, such as by id.

Retry a week row clash once or twice, then show the manager the reason. Never retry when a shift's version has moved, since the offer itself is out of date.

### A tap sent twice {#double-tap}

Leo taps offer on a weak signal. The offer is saved, but the answer never reaches his phone. So the phone sends it again.

{{figure: retry-tap}}

The phone puts an **idempotency key** on every offer and approval: an id it makes, so a request sent twice changes things once. The server saves the key with the change, in the same transaction. A request with a key it has seen gets the first answer back.

The database also allows one waiting offer per cook, post and offered shift. So even a bug can't make two.

### Choosing between offers {#choosing}

Dana picks among offers herself. Other chains want first come, first served, or seniority, or offers sorted by fewest hours first. Any of these only sorts the waiting list. The approval stays the same transaction.

A manager can also set rules that approve some swaps on their own, such as a swap between two cooks with equal hours. The rule taps approve in her place, with the same guards, and the history names the rule as the approver.

### When the manager changes the schedule {#schedule-edits}

Dana edits the schedule herself: she moves Friday close to start an hour later. That changes who works when, so it runs the same hour and overlap checks as an approval. In one transaction, it bumps Friday close's version and the week rows of everyone it touches, and writes history and outbox rows.

Any offer that saved the old version is now out of date. The app closes it, and tells the offerer. If the edit changes who works a posted shift, the post closes too, and the poster hears why.

A new week's schedule makes new shift rows and new week rows. Posts on last week's shifts aren't touched.
