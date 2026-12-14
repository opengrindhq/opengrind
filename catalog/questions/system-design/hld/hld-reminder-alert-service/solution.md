## The question {#question}

People set reminders for a time: a medicine dose, a bill, a meeting. At that moment an alert reaches their phone as a push, or their inbox as an email. Design the service behind it.

Alerts must go out on time even when millions fall due in the same minute, and never twice. People can move or cancel a reminder. And alerts that fell due while the service was down must still go out.

{{figure: question}}

Here's one problem to keep in mind. Noor has a reminder to take a medicine at 9:00, and moves it to 9:30 at the last moment. In that same second, Poller B, the part of our service that finds due reminders, reads it as due.

Which time fires, and what does Noor's phone say? {{fig:race}} shows the two at once. Step 8 answers it.

{{figure: race@case}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many reminders are made, and how many wait? | About {{reminders_per_day}} are made a day, and each fires once. About {{active_reminders}} wait at any time. |
| How many can fall due in one minute? | Up to about {{peak_minute_due}}, at the top of an hour, at midnight or on a holiday. |
| How late may an alert be? | A push within {{push_window_s}}. An email within {{email_target_s}}, because the email provider caps how fast we send. |
| Which channels? | Phone push, {{push_share}} of alerts, and email. Gateways for both exist; we call them and never build them. |
| Is a duplicate alert all right? | No. Our gateways accept a key that makes a retried send safe, and remember it for a day. |
| Can a user move or cancel a reminder? | Yes, until the alert is on its way. After that it's too late, and the user is told. |
| What if we're down at the due time? | Alerts due in the gap go out late. Any alert more than {{stale_min}} late goes out once, as a note that it was missed. |
| Time zones, repeats? | The phone sends one moment in UTC, the world's standard clock. Each reminder fires once; repeats can come later. |

A gateway here is an outside service that delivers for us. One sends pushes to phones, and one, the email provider, sends email. That hour after which an alert becomes a missed note is our cut-off.

So we're building a service that saves a reminder with a time, a channel and the words of its alert. It sends each alert once, at its time, even in the busiest minute. Never twice and never lost, whatever crashes.

Repeats stay out, and so do time zones. Delivery receipts, templates and billing are out too.

## The numbers that matter {#numbers}

Three numbers decide this design. Each comes back in the step it changes.

- The busiest minute runs at {{peak_over_avg}} the day's average. So we size for that minute, not for the day.
- {{active_reminders}} wait at once. That's far too many to read every minute, so we must find the due ones without reading the rest.
- The email provider takes at most {{provider_email_rate}}. Email can't go faster than that, so it gets a paced line of its own.

## Step 1: Save a reminder and send it when it falls due {#one-table}

Noor saves a reminder for 9:00 tomorrow: take a medicine, by phone push. At 9:00 an alert must reach Noor's phone. Start with the simplest design that does that.

> Think first: Noor saves a reminder for 9:00. What's the simplest thing that sends it at 9:00?

The phone calls our API, the front door our apps talk to. The API saves the reminder as one row of a table, in a database we'll call the store. The row holds who, which channel, the words, the due time and a state. The state is waiting until the alert goes, then sent.

```sql
CREATE TABLE reminders (
  id      uuid PRIMARY KEY, -- a random id
  user_id uuid,
  channel text,             -- 'push' or 'email'
  words   text,
  due_at  timestamptz,      -- a date and time
  state   text              -- 'waiting', then 'sent'
);
CREATE INDEX due ON reminders (state, due_at);
```

Once a minute, a small program we call the poller asks for the waiting rows whose time has come. It sends each one through the right gateway, then marks it sent.

```sql
-- the poller, at 9:00
SELECT id, user_id, channel, words
FROM reminders
WHERE state = 'waiting' AND due_at <= now()
ORDER BY due_at;
```

{{figure: reminder-table}}

The last line of the table's code builds an **index**: a sorted list beside the table, here by state and then due time. The store jumps straight to the waiting rows that are due, as {{fig:reminder-table}} shows, and never reads the rest.

Without it, the poller would read every waiting row each minute. That's {{scan_rows_s}}, to find at most {{peak_due_qps}} that are due. {{fig:scan-cost}} draws the two to scale, and the read grows with every reminder saved.

{{figure: scan-cost}}

| Option | Verdict |
|---|---|
| A timer in memory for each reminder | Breaks: a restart loses every timer on that machine, and Noor never hears |
| Each minute, read every waiting row | Breaks: {{scan_rows_s}} read to find at most {{peak_due_qps}} due |
| An index on the due time, read once a minute | Our pick |

The cost: one poller on one machine finds and sends everything, one alert after another. That's fine on a quiet minute. At 9:00, millions are due at once.

## Step 2: Send a busy minute's alerts on time {#queue-senders}

At 9:00, {{peak_minute_due}} fall due. Spread over the minute, that's {{peak_due_qps}}.

One machine sends about {{worker_rate}}, because each send waits on a gateway across the network.

> Think first: At 9:00, {{peak_minute_due}} fall due, and one machine sends about {{worker_rate}}. What changes?

{{figure: minute-load}}

{{fig:minute-load}} shows the gap to scale. A bigger machine doesn't help much. Each send mostly waits for the gateway to answer, and one machine keeps only so many sends open at once. We need more machines, not a bigger one.

Starting early won't do either. Noor's medicine alert would arrive before 9:00, and a move made just before 9:00 would come too late.

So split finding from sending. The poller now only finds due rows, every few seconds. It marks each one claimed and puts a job for it on a **message queue**: a list of jobs that workers take one at a time. A job stays on the queue until a worker says it's done.

Many senders take jobs from the queue. Each one calls the gateway, then marks the row sent. We add or remove senders without touching the poller.

| Option | Verdict |
|---|---|
| A bigger machine for the poller | Breaks: each send waits on a gateway, and no one machine makes {{peak_due_qps}} |
| At save time, a job the queue holds until 9:00 | Breaks: a queue holds a job back for minutes, not months, and a move can't take it back |
| A poller that hands jobs to many senders through a queue | Our pick |

The row's state now has three values: waiting, claimed and sent. For now there is one poller, so a plain write marks a row claimed.

The price: an alert now passes through two machines and a queue, and a row is claimed before anyone has sent it. That gap matters from step 5 on. Pushes now go as fast as we add senders. Emails can't: the provider takes at most {{provider_email_rate}}.

## Step 3: Stay under the email provider's limit {#email-pace}

At 9:00, {{email_due}} are emails. The provider refuses anything over {{provider_email_rate}}.

So far, pushes and emails share one queue. Refused emails are tried again at once, and refused again. Meanwhile the pushes queued behind them wait.

> Think first: The provider takes at most {{provider_email_rate}}. At 9:00, {{email_due}} are emails. What do the senders do?

That cap is the provider's **rate limit**: how many requests it takes a second. We can't raise it, so we keep under it.

Give each channel its own queue. Push senders go as fast as they can. Each email sender sends no faster than its share of the provider's limit. A refused email goes back on its queue with a short delay, instead of straight back to the provider.

{{figure: email-drain}}

The busiest minute's emails then drain in {{email_drain_s}}, inside their target of {{email_target_s}}, as {{fig:email-drain}} shows.

Pushes must all go within {{push_window_s}}, so they need {{push_rate}}. With the emails, that's {{send_rate}} in all.

That rate puts the last push right at the window's end, with no time left for the poll or the queue. But we plan each sender at {{target_util}} of what it can send, to leave room for a slow gateway. In the busiest minute they can run flat out, and the pushes finish in about {{push_fast_s}}.

How many senders? Push and email senders are separate pools, so each needs its own spare for a lost machine. Planned that way, that's {{push_senders}} for pushes and {{email_senders}} for email.

Holding every email until the pushes are done also fits, just: a minute of pushes, then the emails. But it leaves little to spare, and a slow push gateway would use it up. Separate queues let each channel go at its own pace from the start.

What it costs: an email due at 9:00 may go out up to {{email_drain_s}} late. That's inside its target, with room to spare.

One problem is left from step 1. A single poller still claims every row, and if its machine stops, nothing fires at all.

## Step 4: Spread the busy minute over many pollers {#split-minute}

Look at the store at 9:00. Its {{active_reminders}} rows are too many for one machine, so it spreads them over many nodes, its machines, by reminder id. That part spreads well. But the index is one sorted list, and the store keeps it in ranges, stretches of the sorted order, one per node.

So every 9:00 entry of the index sits side by side, on one node. Each alert writes the index at least once, when its claim takes it out of the waiting rows. That's {{index_writes}} on one node, which takes about {{node_writes}}. And the one poller claims all of them.

> Think first: Every 9:00 entry sits on one node, and one poller claims them all. How do we spread the minute?

{{figure: parts@one-range}}

So split each minute into parts. We replace the index with a table of our own, the due list, with one entry for each reminder still to send. Each minute of it is a **time bucket**, a group of work kept together by the minute it falls due. We cut each bucket into {{bucket_shards}}.

Which part does Noor's entry go in? A hash of the reminder's id picks it. A hash is a function that turns the id into a number that looks random, so the parts come out even.

{{figure: due-list}}

The due list is sorted by part, then channel, then minute. So each part's entries sit in a range of their own, and the store spreads the parts over many nodes. Within a part, pushes and emails sit apart, so a poller can read one channel without the other. One part of the busiest minute takes {{part_writes}}, far under what one node takes, as {{fig:parts}} shows.

{{figure: parts@split}}

| Option | Verdict |
|---|---|
| Add read copies of the store, extra copies that answer reads | Breaks: claims and marks are writes, and every copy takes every write |
| Split each minute by the second it falls due | Breaks: nearly every 9:00 reminder is set for second zero |
| Split each minute by a hash of the reminder id | Our pick |

Now many pollers can work at once. Each poller owns some parts, which means only it reads them. It reads the open minute of each part it owns.

The rows follow the same split, so a row and its entry share one node. They are written in one transaction, a group of writes the store makes all together or not at all. So the two never disagree, and no transaction spans two nodes.

The entry leaves when the row is marked sent, so the due list holds only reminders still to send.

The trade: a second structure to keep in step with the rows, and pollers that must agree who owns which part. When a poller stops, its parts must pass to another. That's where two pollers can meet on Noor's row.

## Step 5: Keep two pollers from sending one reminder {#claim-row}

How does a part pass on? Each poller holds its parts: a note in the store says the part is the poller's until a time a few seconds away. The poller keeps pushing that time forward. If it stops, its hold runs out and another poller takes the part.

Now Poller A reads a batch from its part, Noor's row in it. Then Poller A pauses, say while its program stops to clean up memory. Its hold runs out, and Poller B takes the part and reads Noor's row as waiting.

{{figure: two-pollers@read}}

Poller A wakes, still holding the rows it read. Both pollers write claimed, and both queue a job. Noor gets two alerts.

> Think first: Poller A and Poller B both read Noor's row as waiting. What decides which one sends it?

{{figure: two-pollers@twice}}

This is a race: two machines act on one thing, and the result depends on which goes first. The flaw is reading, then writing. Between Poller A's read and its write, Poller B read and wrote.

So claim with a **conditional update**: one statement that writes only where the row still holds what it expects.

```sql
-- a poller claims the batch it read
UPDATE reminders
SET state = 'claimed'
WHERE id = ANY(:batch)  -- any id in the batch
  AND state = 'waiting'
RETURNING id;           -- give back the rows it changed
```

The store runs two statements on one row one after the other. Poller B's runs first and changes Noor's row. Poller A's finds it claimed and changes nothing, so Poller A drops Noor's row. A poller queues only the rows its statement gave back.

{{figure: two-pollers@claim}}

A firmer hold on the part doesn't fix it. A paused poller doesn't know its hold ran out, and it wakes holding rows it read. With a conditional update, the row decides, not who thinks they own the part.

{{figure: row-states@claim-row}}

What's left: a claimed row now depends on whoever claimed it. Only that worker will ever send it. If it dies, the row says claimed forever, and Noor never hears.

## Step 6: Free a claim whose worker died {#claim-expires}

Sender A takes the job for Noor's reminder, and its machine dies before it sends. The row says claimed. Nobody will touch it again.

> Think first: The sender holding Noor's claim dies. How does the row ever get sent?

A claim must run out. A claim that ends at a set time is a **lease**. The claim writes its end time: now plus {{lease_s}}, by the store's clock. Each worker's clock runs a little fast or slow, so the store's clock decides.

```sql
-- claim due rows, and rows whose claim ran out
UPDATE reminders
SET state = 'claimed', claim_end = now() + :lease
WHERE id = ANY(:batch)
  AND (state = 'waiting' OR (state = 'claimed' AND claim_end < now()))
RETURNING id, claim_end;
-- same transaction: copy each claim_end onto the row's entry
```

Once the end passes, a poller may claim the row again. The row stays claimed in the meantime; only its end has passed. The same rescues a job the queue lost.

{{figure: lapse}}

But where does the poller find Noor's row? By the time the claim runs out, 9:00 has ended. An entry leaves the due list only when its row is sent or cancelled, so Noor's is still there.

So a poller no longer reads only the open minute. It reads each part from the oldest minute with entries left, up to now. Each entry carries its claim's end, so the poller passes over a live claim without opening its row. For now, each poller keeps its place in memory; step 9 comes back to it.

{{figure: row-states@claim-expires}}

How long should a claim last? Long enough to outlast a job's wait in the queue plus its send. At 9:00 the emails alone wait up to {{email_drain_s}} in their queue, and after an outage much longer. A claim that ran out while its job still waited would be claimed and queued again.

So a poller claims for a channel only while that channel's queue holds under {{queue_cap_s}} of sending. The rest stay waiting in the due list, where they cost nothing and can still be moved. The channel is in the due list's key, so a full email queue holds back only the email reads.

A sender gives a gateway at most {{gateway_timeout_s}} before it gives up on a try. So when nothing fails, a job's wait and send take {{lease_need_s}} at most.

A claim of {{lease_s}} is {{lease_margin}} that. Much shorter, and a claim could run out under a live sender.

A sweeper won't do: a job that resets claimed rows to waiting when a worker restarts. A worker can die without a restart anyone sees, and a reset under a slow but live sender sends twice.

Here's the cost: a dead sender's alert goes out up to {{lease_s}} late, about a push's whole window. We accept that for the rare dying sender, and watch for claims that grow old.

## Step 7: Send once when a sender dies mid-send {#send-key}

Sender A hands Noor's alert to the push gateway, and the gateway takes it. Then Sender A dies before marking the row sent. The claim runs out, Poller B claims the row again, and Sender B takes the new job. Noor's phone buzzes twice.

> Think first: The gateway took Noor's alert, then Sender A died before marking the row. What should Sender B do?

Try the order the other way round. Mark sent first, then send: a crash between the two leaves a row that says sent, and an alert nobody sent.

{{figure: crash@mark-first}}

Send first, then mark sent: a crash between the two leaves the claim to run out, and the retry sends again. That's the case we started with.

{{figure: crash@send-first}}

Neither order works, because we can't change our store and the gateway in one step. Something must let the gateway tell a retry from a new alert.

So send every try of one alert with the same **idempotency key**: an id sent with a request, so that sending it again changes nothing. Our key is the reminder's id. It comes from the row, so every try carries it, and we store nothing new.

The gateway keeps each key it has taken for a day. It drops a send whose key it has seen, and answers as if it had sent it.

{{figure: crash@with-key}}

Sender B sends with Noor's id, the gateway drops it as a repeat, and Sender B marks the row sent. Noor's phone buzzes once.

A table of our own, of keys already sent, wouldn't help. The crash can fall between the gateway and that table too. Only the gateway knows it took the alert.

Two more guards keep senders in line. A sender that takes a job first renews its claim, with a conditional update. It writes only where the row still holds the claim the job names, and that claim hasn't ended by the store's clock.

```sql
-- a sender takes Noor's job, which names the claim's end
UPDATE reminders SET claim_end = now() + :lease
WHERE id = :id AND state = 'claimed'
  AND claim_end = :job_claim_end AND claim_end > now()
RETURNING claim_end;
```

If no row changes, the claim ran out and someone else may hold the row, so the sender drops the job. A job the queue hands out twice fails the same way: the first sender's renewal changed the end, so the second's changes nothing. Marking sent is conditional too: only where the row is still claimed.

The renewal gives back the new end. If the gateway refuses the send or doesn't answer in time, the sender puts the job back with that end and the same key. Each time, it waits longer before the next try.

What we give up: we lean on the gateway, which remembers a key for a day. A send retried after that, or through a provider that takes no keys, can still go twice. Go deeper covers both.

## Step 8: Move a reminder as it falls due {#move-race}

Now the problem from the start. At 9:00:00 Noor moves the reminder to 9:30, in the same second that Poller B reads it as due.

> Think first: Noor moves the reminder at the second Poller B claims it. Who wins, and what does Noor see?

Give each row a version, a number that goes up with every change. A move, a cancel and a claim are each one conditional update on state and version.

```sql
-- Noor's move; the phone saw version 1
UPDATE reminders SET due_at = :new_time, version = version + 1
WHERE id = :id AND state = 'waiting' AND version = :seen;

-- Poller B's claim; it read version 1
UPDATE reminders SET state = 'claimed', claim_end = now() + :lease
WHERE id = :id AND version = :read
  AND (state = 'waiting' OR (state = 'claimed' AND claim_end < now()));
```

The move's transaction also moves the entry to the 9:30 minute. The store runs the two statements one at a time, so exactly one of them wins.

{{figure: race@orders}}

Noor's row says waiting, at version 1. If the move comes first, it changes the row and raises the version. The claim then finds the new version and changes nothing, so the alert fires at 9:30.

If the claim comes first, it changes the row. The move then finds the row claimed and changes nothing, so Noor's phone says the alert is already on its way.

This is **optimistic locking**: each write names the version it read, and fails if the row has changed since. Nobody holds a lock. The loser finds no row changed, and acts on that.

Why does the claim check the version too? A job carries the words and time the poller read. If Noor changed either in that second, the claim fails and the poller reads the row again. So a job never carries a time or words the row no longer has.

| Option | Verdict |
|---|---|
| Delete the entry, then insert a new one | Breaks: a poller reading between the two sees no entry, and a crash between them loses the reminder |
| Lock the row while the alert is sent | Works at a cost: a lock held across a network call stalls the move, and a dead holder keeps it until it runs out |
| One conditional update on state and version | Our pick |

A row once claimed never moves again, even after its claim runs out. The first try may already be at the gateway, and a moved alert would then be a second one. The phone tells Noor the alert is on its way.

{{figure: row-states@move-race}}

The cost: a move just after the claim fails. The window runs from the claim to the send. It's usually seconds, and longer only if a sender dies or a gateway refuses. Thanks to the cap on each queue, most reminders can still be moved until moments before they go.

Every step so far has assumed the pollers are running at 9:00.

## Step 9: Catch up after the service was down {#catch-up}

On another day, a bad deploy takes the pollers and senders down from 8:45 to 9:15. The API and the store stay up, and the busiest minute falls in the gap.

Each poller kept its places in memory. It restarts knowing only that it's 9:15.

> Think first: The pollers restart at 9:15 after half an hour down. How does each know where to start?

Carrying on from now loses everything due in the gap, Noor's medicine included. The due list still holds those entries; the poller just needs to know where to start reading.

So each part keeps a **checkpoint** for each channel: a saved place that says where work picks up after a restart. Ours is a row in the store holding that part and channel's oldest minute with entries left.

The poller that holds the part moves the checkpoint forward. It passes a minute only once the minute has ended, a few seconds have gone by, and no entry is left.

{{figure: part-marks}}

Why wait until the minute is empty? Say Noor's row is claimed at 9:00, and its sender dies. A minute later the claim runs out, but the entry still sits in that minute. Had the checkpoint moved past it once it was read, no poller would look there again.

After a restart, a poller reads the checkpoints of each part it holds, and walks from there to now, oldest first. It claims as usual. Sent rows have already left the due list, so nothing repeats. A poller that takes over a part from another starts the same way, where the last one left off.

| Option | Verdict |
|---|---|
| Carry on from now | Breaks: everything due in the gap is lost |
| Read each part from its first entry | Works at a cost: most stores keep a marker for each removed entry a while, and every read steps over a day of them |
| A checkpoint per part, walked forward | Our pick |

How big is the catch-up? The outage leaves {{backlog}} waiting: {{outage_min}} of ordinary minutes, plus the 9:00 peak. The cap on each queue keeps that backlog in the due list, so no claim runs out while its job waits.

{{figure: outage-drain}}

Pushes catch up in {{push_catchup_s}}, and emails in {{email_catchup_s}} at the provider's limit, as {{fig:outage-drain}} shows.

So no alert is more than {{worst_late_min}} late: the outage, plus the emails' catch-up. That's under the cut-off of {{stale_min}}, so every alert goes out as itself, only late. Noor's goes out soon after 9:15.

Past the cut-off, an alert would go out once as a note that it was missed. Hours late, it shouldn't read as if it were on time.

What we pay: pushes that fall due just after the restart wait behind the backlog, a little past their window. And there are a few more rows per part to keep right.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Noor saving a reminder, then moving it.

{{figure: flow-change}}

1. Noor's phone sends a reminder for 9:00, by push, with an id the phone made, so a retried save finds the row already there.
2. The API writes the row, waiting at version 1, and its entry in the 9:00 minute of its part, in one transaction.
3. Noor moves it to 9:30. The API changes the row only where it is waiting at the version the phone saw.
4. In the same transaction the version goes up and the entry moves to the 9:30 minute.
5. Had the row been claimed, nothing would change, and the phone would say it's too late.

The second is that one alert, end to end, on a normal day.

{{figure: flow-fire}}

1. At 9:30 the poller that holds Noor's part reads from its checkpoint up to the open minute.
2. It claims a batch of rows whose time has come, each until the store's time plus {{lease_s}}, while the push queue has room.
3. It puts one job per row on the push queue, with the words, the version and the claim's end.
4. A sender takes Noor's job, renews the claim, and calls the push gateway with the reminder's id as the key.
5. It marks the row sent and removes its entry, in one transaction.
6. When the part's oldest minute has ended and holds no entries, the poller moves its checkpoint past it.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the busy minute, the claim, and what happens when a machine dies. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many wait, the busiest minute, how late, duplicates, moves |
| 5 | Step 1: a table, an index on due time, a poller |
| 10 | Steps 2 to 4: a queue and senders, a queue per channel, the minute split into parts |
| 15 | Steps 5 to 7: the conditional claim, a claim that runs out, the same key on every try |
| 10 | Steps 8 and 9: a move as it falls due, and catching up after an outage |

Don't open with arithmetic. Give the busiest minute and the email limit from the scope, then do each sum where it decides something. Here, that's the senders for the peak, the email drain, and the index's one node.

Expect a push on one of these. Each is answered under Go deeper.

- Who owns a part, and what does a paused poller do when it wakes?
- A sender stalls past its claim. Can Noor get two alerts?
- New alerts come due during a catch-up. Do they wait?
- What if the outage lasts longer than the cut-off?
- What gives way first as the busiest minute grows?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table and a poller, and let each number and each crash break it. Each fix lives somewhere on the final map.

1. A table with an index on due time finds what's due without reading the rest.
2. The busiest minute: a poller hands jobs to many senders through a queue.
3. The email limit: a queue per channel, and email senders paced under it.
4. One node for the whole minute: a due list split into parts by a hash of the id.
5. Two pollers on one row: a claim is one conditional update.
6. A dead sender: a claim runs out by the store's clock, and queues stay short.
7. A crash after the gateway took the alert: the same key on every try.
8. A move as it falls due: a version, checked in the same statement.
9. An outage: a checkpoint per part, walked forward, oldest first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Who owns a part {#part-hold}

Each part's checkpoint rows also say who holds the part, and until when. A poller takes a part with a conditional update: only where the hold has ended by the store's clock. It renews its hold every few seconds the same way, only where it still holds it.

{{figure: paused-poller}}

A poller that pauses past its hold can wake and act on what it read before. Its claims are safe already: they change only rows still free to claim. Moving the checkpoint is the risky write.

So that statement also checks the hold: move it only where this poller holds the part, and the hold hasn't ended. A write from an old holder then changes nothing. Refusing a stale holder's write this way is called **fencing**.

A paused poller may also have queued jobs from claims it made before the pause. Those claims were real. If they ran out while it slept, the renewal in step 7 fails, and the sender drops the job.

### A sender that stalls past its claim {#stalled-sender}

A sender can stall, frozen for a while but not dead, between renewing its claim and calling the gateway. If it stalls past the claim's end, a poller claims the row again, and a second sender sends. Then the first wakes and sends too. Both carry Noor's id as the key, so the gateway drops the second, and Noor hears once.

The key fails in two cases. A gateway remembers a key for a day, so a send retried later than that goes twice. Our retries come within minutes, so that takes a long outage of the gateway itself.

And some providers take no keys at all. There, a crash between the send and the mark still sends twice. That one duplicate is the price of not losing alerts. We count retries that reach a gateway, and alarm if they climb.

### New alerts during a catch-up {#live-first}

After the outage in step 9, the new pushes wait behind the backlog. They go out up to about {{push_catchup_s}} after the restart, a little past their window.

{{figure: live-queue}}

A second queue per channel fixes that. A poller reads the open minute apart from its walk from the checkpoint, and puts those jobs on a live queue. The backlog goes on a catch-up queue. Senders take from the live queue first, so new alerts go out on time, and the backlog drains in the gaps.

### An outage longer than the cut-off {#long-outage}

If the pollers stay down longer than {{stale_min}}, the oldest alerts pass the cut-off. A row never claimed goes out once as a missed note instead, saying "You had a reminder at 8:45: take medicine". The note's key is the reminder's id plus a mark of its own, so the note itself never goes twice.

A row claimed before the outage is different. Its first try may have reached the gateway. So it's retried as the alert, with its first key, and the gateway drops it if it took it. Noor never gets the alert and then a note saying it was missed.

Missed notes go on the catch-up queue described above, in order of age, so they never hold up alerts still on time.

### A reminder saved for this minute {#made-for-now}

A reminder can be saved for a few seconds from now. Its entry lands in the open minute, which pollers are already reading. That's why a poller reads a minute again until it has ended.

A save can also name a time already past. The API stamps each save with the store's clock, the same clock the pollers' rule uses, and files a time now or past under the open minute. A move to a time now or past is filed the same way.

A poller passes a minute only some seconds after it ends. A save's transaction times out sooner than that wait, so a save never lands behind a moved checkpoint.

### A save sent twice {#save-twice}

The phone makes the reminder's id when Noor taps save. If the reply is lost and the phone sends again, the second save carries the same id. The API writes the row only where no row has that id, so Noor gets one reminder, not two.

### What gives way first {#what-breaks}

The email limit goes first. As email grows, the busiest minute's emails take longer to drain, until they pass their target. Watch how long that drain takes at the top of each hour. The fixes are a second provider, or a higher limit bought from this one.

The store comes next. Each alert takes at least {{alert_writes}}: a claim, a renewal and a mark on the row, then the claim's end and the removal on its entry. At 9:00 that's {{store_writes}}, which fills at least {{store_nodes}}.

The store's size is set by the waiting rows instead. Each takes about {{row_bytes}}, so all of them take {{store_bytes}}.

A skewed part shows as one poller behind the rest; with a hash of the id it's rare. Too few senders show as a push queue that stays full. Add senders; the pollers don't change.

A deep queue is what the cap from step 6 prevents. That cap is **backpressure**: slowing whatever feeds a queue while the queue is long. The work waits in the due list, where it is cheap and movable.

A gateway that says no needs a limit too. A push to a dead phone, or an email to a bad address, is refused for good. Retried forever, its row would be claimed again and again, and its entry would hold the checkpoint back. So each row counts its tries, and each try waits longer.

On a refusal for good, or past a set number of tries, the sender marks the row failed and removes its entry. The app shows Noor that the alert didn't go. If a gateway is down for an hour, its senders can't empty their queue, so the cap stops pollers claiming for that channel. Those alerts wait in the due list, and go out late or as missed notes.

A stuck poller shows as a checkpoint that stops moving. Alarm when any checkpoint falls more than a minute or two behind.

A lost store node is the store's own job. The store copies each write to other nodes before it answers, so a saved reminder survives a node.

A copy in a far region, another part of the world, is made without waiting. On a failover, when that copy takes over, it lacks the last writes. A lost mark sends that alert again, and its key makes the gateway drop it.

But a save or move confirmed in the last seconds can be lost. Preventing that means waiting for the far copy on every save.

### Repeats and other variants {#other-ways}

Repeating reminders come back as a chain of single ones. When an alert is marked sent, the same transaction writes the next reminder in the chain.

Loading the next minute into memory timers, one per reminder, makes alerts exact to the second. But a crash loses the timers, so the due list stays the truth, and the timers are only a faster way to read it.

A limit per user stops one account from filling the busiest minute. The API counts each user's reminders per minute and refuses past a cap.
