## The question {#question}

An online shop keeps its orders, stock and loyalty points in one SQL database. When an order is paid, other services need to hear about it: email sends a receipt, and the warehouse packs the box. The shop wants to pass these messages through the database it already has, rather than run another system for them.

{{figure: question}}

Mia pays for boots. That's order 7001, and the message about it has the id 41. Two email workers, the programs that send the receipts, ask for the oldest message at the same moment, as in {{fig:question}}. Both are told 41, and Mia gets two receipts.

Keep that moment in mind. How do we give each worker its own message, without making one wait for the other?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which database is it, and who else uses it? | One PostgreSQL primary, the server that takes all the writes, and a read copy that follows it, ready to take over. The shop's services keep their data there, and staff run reports on it. |
| How many messages, and how many groups of readers? | {{peak_messages}} at peak. Three groups today: email, warehouse and loyalty points. Each group gets every message once. |
| How long does the work on one message take? | Half a second on average. The slowest normal job takes {{slowest_work}}. |
| How soon should the work start? | Within about five seconds, when the workers aren't behind. After a crash, a minute or so is fine. |
| Must messages be handled in strict order? | No. Roughly oldest first will do. |
| How much of the database may the queue use? | The database team tested it with the other applications running. We may have {{spare_connections}} and {{queue_budget}}. |
| How long do we keep messages? | A week, so a team can run some again. Then they go. |

So the queue must do four things:

- Publish a message from any service, and never lose one whose order was saved.
- Give each message to one worker at a time in each group.
- Give a crashed worker's message to another worker.
- Remove old messages.

It must do that without slowing the other applications. And we should know when it ought to leave this database.

We're not building strict order, months of old messages to read again, or publishing from other databases.

## The numbers that matter {#numbers}

Four numbers decide this design. The first is the load: {{peak_messages}} at peak.

The second follows from it. Each message takes half a second of work. So at any moment of the peak, each group is working on about {{open_work}} messages. Most of that time is spent waiting for someone else, such as a mail provider.

The other two are our share of the database. A connection is a program's open line to the database. Each one costs the server memory, and we may use {{spare_connections}}. A row write is one row added, changed or deleted, and we may do {{queue_budget}}.

{{all-numbers}}

## Step 1: Save the message with the order {#save-together}

Order 7001 is paid. The email worker must hear about it, even if the order service crashes at the worst moment.

> Think first: The order is saved, and the email worker needs to hear about it. Where do we put the message, and when?

Suppose the order service saves the order, then sends a message to some other system. {{fig:crash-between}} shows a crash between the two. Mia has paid, and nobody hears about it. Sending first is no better: if the order then fails to save, Mia gets a receipt for nothing.

{{figure: crash-between}}

Put the message in the same database, and the gap closes. The order service adds it in the transaction that saves the order. A **transaction** is a set of changes that the database saves together or not at all. The moment it saves them is the commit.


```sql
BEGIN;
INSERT INTO orders (id, buyer, state) VALUES (7001, 'Mia', 'paid');
INSERT INTO messages (id, kind, body)
VALUES (41, 'order paid', '{"order": 7001}');
COMMIT;   -- both rows, or neither
```

So there's never an order without its message, or a message for an order that failed. This is the best reason to keep the queue here: no separate system can join our transaction.

{{figure: message-row}}

One email worker then runs a loop. It reads the oldest row in {{fig:message-row}}, sends the receipt through the mail provider, the company that delivers our email, and deletes the row. The order service could send the email itself, but then a slow mail provider would hold up every checkout.

The cost is extra writing in the database the shop depends on. And one worker isn't enough: it sends {{worker_rate}}, and at peak we get {{peak_messages}}. We need many workers on one table.

## Step 2: Give each message to one worker {#claim}

Now there are two email workers. Both ask for the oldest message at the same moment, both read 41, and Mia gets two receipts.

> Think first: Two workers ask for the oldest message at the same moment. How do we make sure they get different ones, without one waiting?

Reading and taking must be one act. A database can lock a row: until the lock goes, nobody else can lock or change it. {{fig:two-ask}} runs three ways of asking on the same three rows.

{{figure: two-ask}}

| Option | Verdict |
|---|---|
| Read the oldest row, then mark it as taken, without checking | Breaks: both read 41 before either marks it, and both marks go through |
| Mark it only if it's still unmarked | Works at a cost: one mark wins, but every worker goes for 41, and the losers all ask again |
| Lock the oldest row, and wait if someone has it | Breaks: one worker makes progress, and the rest stand behind 41 until its receipt is sent |
| Lock the oldest row that isn't locked | Our pick: each worker gets its own row at once |

SQL has words for our pick: FOR UPDATE takes the lock, and **SKIP LOCKED** passes over rows that someone else has locked.

```sql
BEGIN;
SELECT id, body FROM messages
ORDER BY id
LIMIT 1
FOR UPDATE SKIP LOCKED;   -- Worker 1 gets 41, Worker 2 gets 42
-- send the receipt, then:
DELETE FROM messages WHERE id = 41;
COMMIT;                   -- the lock goes
```

This costs us strict order, since 42 can finish before 41. We agreed that roughly oldest first is fine. But look at where the receipt is sent. The transaction stays open the whole time.

## Step 3: Let go of the lock while the work runs {#lease}

At peak, {{open_work}} receipts are being sent at any moment. Each holds a transaction open, and so a connection, only to wait for the mail provider. We may use {{spare_connections}}, and that is for every group.

{{figure: open-while-sending}}

> Think first: How can a worker keep its message without keeping a transaction open?

Write the claim down. Each row gets a column, `free_at`: the time from which it may be taken. Publishing sets it to now. The claim finds a row whose time has come, moves `free_at` {{lease_seconds}} ahead, and commits within milliseconds.

```sql
UPDATE messages
SET free_at = now() + interval '60 seconds'
WHERE id = (
  SELECT id FROM messages
  WHERE free_at <= now()
  ORDER BY free_at
  LIMIT 1
  FOR UPDATE SKIP LOCKED)
RETURNING id, body;
```

The worker then sends the receipt with no transaction open, and deletes the row. A claim like this, which ends by itself at a set time, is a **lease**. An index on `free_at`, a sorted list the database keeps beside the table, lets the claim go straight to the front.

Now let Worker 1 crash, as in {{fig:free-again}}. It claimed 41 at 10:00:00 and died ten seconds later. Nobody has to notice. At 10:01:00 row 41 is free again, and the next worker that asks takes it.

{{figure: free-again}}

| Option | Verdict |
|---|---|
| Hold the lock until the work is done | Works at a cost: a crash frees the row at once, which is ideal for a small queue, but ours needs more connections than we have |
| Mark the row as taken, with no end | Breaks: a worker that dies keeps its message for ever |
| Take it until a set time | Our pick |

Why {{lease_seconds}}? The slowest normal job takes {{slowest_work}}, a third of that. A shorter lease would bring back a crashed worker's message sooner, but would also take messages from workers that are only slow. The database's clock sets and reads `free_at`, so the workers' own clocks don't matter.

The cost is one more write for each message, and a wait of up to {{lease_seconds}} after a crash. There's also a catch. A lease that runs out doesn't prove the worker is dead.

## Step 4: Refuse a worker whose claim has ended {#late-worker}

Worker 1 claims 41, and its machine freezes. At 10:01:00 the lease runs out and Worker 2 takes 41. Its send is a slow one, close to {{slowest_work}}. At 10:01:05 Worker 1 wakes up, finds that its own send has failed, and sets the row free.

{{figure: back-late}}

In {{fig:back-late}}, row 41 is now free while Worker 2 is still sending it. Worker 3 takes it as well.

> Think first: Worker 1 wakes up after its lease ended, and wants to change row 41. How does the database know to refuse?

Number the claims. Each row gets a `tries` count, and every claim adds one and hands the new number to the worker. Worker 1 holds claim 1, and Worker 2 holds claim 2. Every later write names its number.

```sql
-- Worker 1 gives the message back
UPDATE messages SET free_at = now() WHERE id = 41 AND tries = 1;
-- 0 rows changed: the row says 2
```

{{figure: claim-numbers}}

Worker 1's write matches no row, so nothing changes, and Worker 1 learns that it lost the message. The check and the change are one statement, so nothing can slip between them. A number used this way is a **fencing token**.

| Option | Verdict |
|---|---|
| The worker checks its own clock before it writes | Breaks: it can freeze between the check and the write, and its clock may be off |
| Store the worker's name, and check that | Works at a cost: right until one worker takes the same message twice, and its old attempt passes as the new one |
| Number each claim, and check it in every write | Our pick |

The cost: every write about a message must carry its number, and one that forgets brings the bug back. And the number guards only our own rows. It can't call back a receipt that has already left.

## Step 5: Make a second run harmless {#run-twice}

Worker 1 sends Mia's receipt, then crashes before it deletes row 41. A minute later Worker 2 takes 41, and sends the receipt again. Nobody broke a rule.

> Think first: Worker 1 sent the receipt and died before deleting the row. Worker 2 now has the message. How does Mia get only one?

We can't make "send" and "delete" one act, because the mail provider isn't in our database. Deleting first would be worse: a crash before the send would lose the receipt for good. So every message is handled at least once, and sometimes twice. We make the second time change nothing, which is called **idempotency**.

Each send carries a fixed key, made from the message and the job it's for: `41-email`. The provider remembers the keys it has seen. In {{fig:sent-then-crashed}}, it answers the second request without sending anything. The real key also holds the time of publishing, and Go deeper says why.

{{figure: sent-then-crashed}}

Some work only changes our own database, such as adding loyalty points. That's simpler. Add the points and delete the row in one transaction. If the delete finds no row with our claim number, undo both.

| Option | Verdict |
|---|---|
| Write "sent" in our own table, and look before sending | Works at a cost: it catches most repeats, but a crash between the send and the note still sends twice |
| Delete the row, then send | Breaks: a crash between the two means no receipt at all |
| Send with a fixed key that the provider remembers | Our pick: the side that does the work knows whether it was done |

Everyone who writes a worker must now think about a second run. Not every provider takes a key. Without one, a rare receipt goes out twice, and for a receipt we can accept that. And a provider forgets its keys after a while, often a day.

One kind of message is still trouble. It crashes every worker that touches it.

## Step 6: Set aside a message that always fails {#set-aside}

Message 57 has a broken body that crashes the worker. A minute later its lease runs out, it's free again, and it takes down the next worker.

> Think first: Message 57 crashes every worker that takes it. How do we stop it coming back, when the worker never gets to report a failure?

We already count. The claim number goes up before the work starts, so a try that crashes its worker counts too.

Each row also carries its own limit, `try_limit`, which starts at {{max_tries}}. Past it, the next claim moves the message to a table of its own, with its body and its last error. There it's a **dead letter**, and no worker takes it. A small service, the monitor, counts new ones and alerts the support team.

{{figure: tries-of-one}}

In {{fig:tries-of-one}}, message 57 gets its tries a minute apart and is set aside at 10:05. Other workers handled the messages behind it all along.

Most failures are cleaner than a crash: the provider says "try later". Then the worker moves `free_at` ahead itself, by ten seconds the first time, then a minute, ten minutes and an hour. Trying again at once would use up every try during one short fault.

The cost is a person's time. Someone must read the dead letters, fix the cause and send them again. A message that is sent again goes on counting from its last number, so an old claim never matches a new one. Its limit is set {{max_tries}} above that number, or the first claim would set it aside again.

By then the provider may have forgotten the key. So for a letter older than a day, first ask the provider whether that receipt was ever sent. Otherwise Mia may get a second one.

Message 41 is now safe for email. But the warehouse wants it too.

## Step 7: Let a second group read the same message {#groups}

The warehouse must pack order 7001, and the points service must add Mia's points. But the email worker deletes row 41 as soon as the receipt is sent.

> Think first: The email worker finishes message 41 and deletes it. The warehouse hasn't seen it yet. What has to change?

Workers that share one job form a **consumer group**. Email is one group, the warehouse another. Each group needs its own claim on every message, so one row can't serve them all. Split it in two, as in {{fig:one-row-three-groups}}.

{{figure: one-row-three-groups}}

The messages table keeps the body, written once and never changed. A new deliveries table gets one small row for each message and group, with that group's `free_at` and `tries`. A short table, `readers`, says which group wants which kind of message. The order's transaction uses it to add the rows:

```sql
INSERT INTO deliveries (grp, message_id, free_at, tries)
SELECT grp, 41, now(), 0
FROM readers WHERE kind = 'order paid';   -- email, warehouse, points
```

Everything we've built stays the same, now on the delivery row. Groups never touch each other's rows, so a warehouse that falls behind doesn't hold up receipts.

| Option | Verdict |
|---|---|
| A "done" column for each group on the message | Works at a cost: each group also needs its own claim, tries and index, and every new group changes a busy table |
| Each group remembers the last id it has read | Works at a cost: few writes, but one slow message holds up the rest, and an id saved late can be skipped |
| One small row for each message and group | Our pick: every mechanism works unchanged, one group at a time |

The cost grows with the groups. Each new one adds a row to every publish, and more writes after it. A group added today sees messages from today on. To give it older ones too, someone adds a delivery row for each message we still keep.

Delivery rows go when the work is done. Nobody deletes the message itself.

## Step 8: Remove old messages a day at a time {#drop-days}

Messages are kept for a week, then go. A week of them is {{stored_week}}, in a database the shop also needs for its orders.

> Think first: Each day adds millions of messages, and each night a day's worth must go. What's the cheapest way to remove them?

Store the messages table in pieces, one for each day. This is **partitioning**: the database treats the pieces as one table, and puts each new row in its day's piece. Each night a cleanup job drops the piece that's over a week old. That removes a file, not millions of rows, so it takes moments.

{{figure: week-of-days}}

As {{fig:week-of-days}} shows, the job also makes the coming week's pieces ahead of time. And before it drops a day, it moves any delivery still waiting from that day to the dead letters, with its body.

| Option | Verdict |
|---|---|
| The last group to finish deletes the message | Breaks: two groups finishing together each still see the other's row, so neither deletes, and nothing is kept for a week |
| Delete old rows each night, in small batches | Works at a cost: about as many row writes as a day's publishing, and the freed space is slow to come back |
| Drop a whole day at once | Our pick |

Two things follow from the daily pieces. The day becomes part of each message's key, so a delivery row carries its message's day too. With it, a worker goes straight to the right piece for the body.

And deliveries can't have a foreign key to messages, a rule that the row they name must exist. One leftover delivery would block the drop. The job's own check takes its place.

A dead letter stays for a month, longer than its message. So sending one again writes the message back, into today's piece. It keeps its id and its first publishing time, so its key for the provider is still the same. The new delivery row points there.

The drop needs the table to itself for a moment, and while it waits for that, publishers wait behind it. So the job gives up after two seconds and tries again later. Checkouts can stall for that long, which is why it runs at night.

If tomorrow's piece were missing, every publish would fail, and every order with it. So a missing piece raises an alarm days before.

The big rows now leave cheaply. The small delivery rows still come and go one at a time, all day.

## Step 9: Keep finished rows out of the way {#old-versions}

Someone in finance runs an hour-long report on orders. It never touches our tables, yet our claims get slower and slower.

> Think first: An hour-long report on another table is running, and our claims get slower every minute. What has one to do with the other?

PostgreSQL doesn't write over a row. A change adds a new version of it, and the old version stays while any open transaction might still need it. A deleted row stays in the same way. A later cleanup, called **vacuum**, removes what nobody needs.

Each delivery leaves two old versions behind, one from its claim and one from its delete. They were the oldest, so they sit at the front of the index, where every claim begins. And as long as the report's transaction is open, vacuum can't remove a single one.

{{figure: front-of-line}}

An hour in, at peak load, each group's claim steps over {{dead_report}} before it reaches a message it can take, as {{fig:front-of-line}} shows. That takes about {{walk_report}}, longer than sending a receipt.

| Option | Verdict |
|---|---|
| Vacuum more often | Breaks: we need it, but it can't remove a row the open report might still read |
| Mark deliveries "done" rather than delete them | Breaks: a mark is a change, so it leaves an old version too, and now the finished rows pile up as well |
| Limit every transaction to a minute, and vacuum every minute | Our pick |

So on the primary, no transaction may stay open for more than a minute. Reports and backups run on a copy.

The deliveries table is vacuumed about once a minute. An old version then lasts about two minutes at most. That leaves {{dead_capped}}, and a claim steps over them in about {{walk_capped}}.

The rule binds every team that uses the database, so the database team sets it there, not in our code. From PostgreSQL 17, `transaction_timeout` does it. Before that, a small job ends sessions that run too long. The older limits, on one statement or on idle time, don't cover a whole transaction.

The reports need the right copy, though. Each copy repeats what vacuum did on the primary, every minute. When a report there still needs those rows, PostgreSQL waits half a minute by default, then cancels the report. An hour-long one would hardly ever finish.

So the shop adds a second copy, only for reports and backups. It's set to wait until they're done, with `max_standby_streaming_delay`. Its data can then be an hour old, which a month-end report can accept. But a copy that far behind is slow to take over from the primary, so the read copy stays free of long reports.

That's one more server to pay for. And neither copy may ask the primary to keep old rows for it, or our claims would slow down again.

Each claim is quick again. But how many do we send on a quiet night?

## Step 10: Ask for work without flooding the database {#one-asker}

At night the queue is empty, but the workers still have to ask. We run {{processes}}, and each works on many messages at once, in {{slots_each}}.

If every slot asks {{naive_polls}}, that's {{idle_polls}} that find nothing.

> Think first: The queue is empty, and every slot still wants to know the moment something arrives. What do they ask, and how often?

Asking again and again whether there's work is called **polling**. Let one part of each process do it for all its slots: a fetcher. It claims as many messages as it has free slots, in one short transaction. If it finds none, it waits about a second, a little more or less, so that processes don't all ask together.

{{figure: quiet-night}}

Now the whole fleet sends {{fetch_polls}} on a quiet night. A message waits about a second at most before someone asks for it, well inside our five.

The database could wake the workers on each publish instead. Go deeper says why a poll has to stay behind that.

Each process gets two connections, one to claim and one to finish work, so neither waits for the other. That's {{connections_used}} in all.

However far the queue falls behind, it can't take the other applications' connections. The slots limit its writing too. With every one of them busy, it does {{catchup_writes}}, well inside our share.

The processes split evenly, so each group has {{group_processes}} with {{group_slots}}, and keeps about {{open_work}} busy at peak.

Put at most two of a group's processes on one machine. Lose that machine, and {{slots_after_loss}} are left, still enough. Lose a third process, and nothing is spare.

A fetcher must claim only for its free slots. Say it claimed a hundred, and the jobs ahead were slow ones, {{slowest_work}} each. The last messages would wait in its memory past their {{lease_seconds}}, and another process would take them too.

One cost is new. A process that crashes now takes up to {{slots_each}} of work down with it, and each of those messages has used a try. Only one of them was bad. So from its third try, a message runs in a small process of its own, and can crash only itself.

## Step 11: Know when to leave the database {#move-out}

Each message costs {{writes_per_message}}: the message itself, then a delivery added, claimed and deleted for each of three groups. At peak that's {{row_writes_peak}}, of the {{queue_budget}} we may use. The shop is growing.

> Think first: How many messages a second can this design take before it uses up our share of the database, and what would you move first?

Divide our share by the cost of one message, and the queue fits up to {{ceiling}}. That's two and a half times today's peak.

More workers don't raise it, because workers aren't what runs out. To get there, each process would need {{slots_at_ceiling}}, but no more connections: a slot mostly waits for the mail provider. And at the ceiling, nothing is left for catching up after trouble. So plan the move well before.

When it comes, keep the half this database is best at: the message saved with its order. Move the other half, as in {{fig:half-moves}}.

{{figure: half-moves}}

A relay, a small service, reads new messages and copies them to a dedicated log, such as Kafka. A log is a list of messages that only grows, and each group reads through it at its own pace.

To our tables, the relay is just one more consumer group, and it becomes the only one. So each message costs {{relay_writes}}, however many groups read the log. In {{fig:room-to-grow}}, the load that filled our whole share now writes only {{moved_writes}}.

{{figure: room-to-grow}}

A table that holds messages until a relay copies them out is called an **outbox**. Ours has been one since step 1, so nothing changes for the publishers.

| Option | Verdict |
|---|---|
| Buy a bigger database server | Works at a cost: it buys time, and the shop's main database now grows to suit its queue |
| Give the queue a database of its own | Works at a cost: the shop gets its room back, but an order and its message no longer share a transaction, so this needs a relay too |
| Keep the messages table here, and move the groups to a log | Our pick, when the load or the number of groups calls for it |

The move costs a second system to run, watch and pay for. The relay can copy a message twice, so the work must still be safe to run twice. And a log tracks one position for each group, so retrying a single message has to be built again.

The points service also loses its simple way out, as it has no delivery row to delete. Instead it saves the id of each message it has applied, in the transaction that adds the points.

Until then, the monitor watches three signs: the age of each group's oldest waiting message, our row writes, and the longest open transaction.

## The final design {#final}

One database holds the orders and the queue. Workers ask it for work, and nothing stays open in it while they do it.

{{figure: map}}

Two flows run through it. The first is a normal message, from a paid order to its receipt.

{{figure: flow-message}}

Between lines 3 and 6, nothing is open in the database. The warehouse and points groups do the same, each with its own delivery row.

The second flow is the cleanup job. Leftover deliveries move out before their messages are dropped, so a dead letter always has its body.

{{figure: flow-night}}

Here's what the queue keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two workers and one row, a worker that comes back late, and what the queue does to everyone else's database. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who shares the database, how many messages and groups, how long the work takes |
| 10 | Steps 1 to 3: the message saved with the order, one worker for each row, a claim that ends |
| 12 | Steps 4 to 6: the late worker, the second run, the message that always fails |
| 8 | Steps 7 and 8: several groups, and dropping old days |
| 10 | Steps 9 to 11: old versions, polling, and when to leave |

Don't argue for a dedicated broker: the question has made that choice. Say what this design is good at, the shared transaction, and come back to its limit at the end with a number.

Expect a push on one of these. Each is answered under Go deeper.

- What about a job that takes ten minutes?
- "Order cancelled" was handled before "order paid". Now what?
- Why not keep one reading position for each group?
- The database fails over. What's lost?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two workers and one message, and broke the claim one way at a time.

1. Save the message in the order's transaction.
2. Lock the oldest row that isn't locked, so nobody gets another worker's message.
3. Claim it until a set time, and work with no transaction open.
4. Number each claim, and refuse writes with an old number.
5. Give each send a fixed key, so a second run changes nothing.
6. Count tries at the claim, and set a message aside after the last one.
7. Keep one body, and a small delivery row for each group.
8. Drop old messages a whole day at a time.
9. Keep every transaction short, so finished rows really go.
10. Let one fetcher ask for a whole process.
11. Know the ceiling, and move the groups out before you reach it.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### The claim, line by line {#claim-query}

This is the whole claim, for a fetcher with free slots.

```sql
WITH next AS MATERIALIZED (
  SELECT message_day, message_id
  FROM deliveries
  WHERE grp = 'email' AND free_at <= now()
  ORDER BY free_at
  LIMIT 20                        -- this process's free slots
  FOR UPDATE SKIP LOCKED
)
UPDATE deliveries d
SET free_at = now() + interval '60 seconds', tries = d.tries + 1
FROM next n
WHERE d.grp = 'email'
  AND d.message_day = n.message_day AND d.message_id = n.message_id
RETURNING d.message_day, d.message_id, d.tries, d.try_limit;
```

The index is on `grp` and `free_at`, so each group's waiting rows sit together, oldest first. MATERIALIZED makes the database pick the rows once. Otherwise the picking may run again, and claim more than we asked for.

If a row comes back with more tries than its limit, the fetcher doesn't run it. It moves it to the dead letters.


Two fetchers can read the same row before either locks it. The second may get the lock just after the first has committed. PostgreSQL then reads the row's newest version and checks `free_at` again. It's now in the future, so the row is left out.

Other databases differ in names. MySQL has SKIP LOCKED too, but can't return the rows it updates, so the claim is two statements in one transaction. SQL Server calls it READPAST. Each also keeps old row versions somewhere, so find out what a long transaction does there.

### Jobs longer than the lease, and jobs that hang {#long-jobs}

A report for a supplier takes ten minutes, far past its lease. Making every lease that long would leave every crashed worker's message waiting ten minutes.

Instead, a long job renews its lease. A few times in each lease, the process moves `free_at` ahead again, naming its claim number. Such a small "still running" write is a **heartbeat**. If it changes no row, the claim is lost, and the job stops.

A heartbeat proves that the process is alive, not that the job is getting anywhere. A job that hangs would renew for ever. So each kind of job also has a time limit of its own. Past it, the process stops renewing and ends the job.

Each renewal is a row write and leaves an old version. For a few long jobs, that's nothing.

### Keeping one customer's messages in order {#same-order}

Order 7003 is paid, then cancelled. "Order paid" fails once and waits ten seconds. Meanwhile "order cancelled" is handled. Then "order paid" works, and the warehouse packs a cancelled order.

{{figure: overtaken}}

The cheap answer is a version number on the order, sent with each message. The warehouse keeps the highest it has seen for each order, and ignores a lower one.

When the work itself needs the order, give each delivery a key, such as the order's id. A claim takes a row only when no earlier row with the same key is left. Two claims can still race, so each first takes a lock on the key. Messages with different keys still run side by side.

The price is that one failing message blocks everything behind it with its key. For a dead letter, someone must decide whether the rest may go on.

### Why not a reading position for each group? {#reading-position}

Each group could remember one number: the last id it has read. Finished rows would need no delete, and a new group would cost almost nothing.

The trap is that ids are handed out before the commit. In {{fig:saved-late}}, one publisher gets id 41 and is slow to save, and another gets 42 and saves first. The group sees 42, and moves its position there. When 41 is saved, nobody looks back.

{{figure: saved-late}}

The fix is to read only up to the oldest transaction still open, so the group waits for 41. That makes every group wait on the slowest writer.

Two limits remain. A position can't skip one failing message and return to it. And two workers can't share one position, so each group must be split into fixed parts, as a log does. At our load, a row for each delivery does more for us.

### Waking workers rather than polling {#wake-up}

PostgreSQL can send a signal when a transaction commits, with NOTIFY, to programs that LISTEN. A worker would hear of a message in milliseconds.

It has three costs. Commits that signal take turns with each other, which slows busy publishers. Each listener holds a connection. And a worker that was disconnected missed the signal, so the poll has to stay, only slower.

With five seconds allowed, a poll each second is enough. Add signals when people are waiting for the result.

### The warehouse comes back after an hour {#catch-up}

The warehouse's workers are down for an hour at peak. {{backlog_size}} now wait. Messages sit in the table, so none is lost, and email and points carry on.

{{figure: backlog}}

When it returns, its slots can finish {{catch_rate}}, but {{peak_messages}} still arrive. Only the difference works off the line. So it takes {{catch_minutes}} to catch up, if the peak lasts that long.

The extra writes stay inside our share, since the slots cap them. For a faster return, add slots to the warehouse's processes, and watch the row writes as you do.

Alert on the age of each group's oldest waiting message, not on the count, which doesn't say how late people's orders are. Here, tell someone after a few minutes, long before the hour.

### The mail provider is down for hours {#provider-down}

Now good messages fail too. Each waits ten seconds, a minute, ten minutes and an hour between its tries. After that it becomes a dead letter, though nothing was wrong with it.

So each email process watches its own last {{slots_each}} sends, one for each slot. When nearly all have failed, it stops claiming. It then tries one message a minute, and starts again when one works. Messages it hasn't claimed keep all their tries.

No process has to tell the others: each sees the same failures within seconds.

### The database fails over to its copy {#failover}

If the primary dies, the read copy takes its place. This is a **failover**. The copy is a moment behind, so the last commits are lost. The queue and the orders lose the same moment, so they still agree.

- A lost order loses its message too.
- A lost delete brings a delivery back. The work runs again, and its key makes that harmless.
- A lost id may be handed out again, for another message. Its key would look like a repeat, and the provider would send nothing. So the key also holds the time the message was first published: `41-email` in this story is short for that.
- A lost claim puts `tries` back, so a new claim can get a number that an old worker still holds. To prevent that, a process that loses its connection to the primary drops what it holds and starts afresh.
- A receipt may have gone out for an order that no longer exists. Only a person can put that right.

The primary can wait for the copy before it confirms each order. Then a confirmed order survives, and every checkout is a few milliseconds slower. A shop that takes money should pay that.

But if the only copy it waits for is down, every checkout stops. So keep two up-to-date copies, and wait for whichever answers first.

Afterwards the report copy follows the new primary. Reports stay on it: on the new primary, they would slow every claim again.
