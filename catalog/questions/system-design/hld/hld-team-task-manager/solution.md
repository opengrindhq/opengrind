## The question {#question}

Maya's team is putting on an event. She writes down a task, "Book the hall", gives it to Leo, and sets it due on Friday at 17:00. Design the app that holds that task, for a team of a few hundred people.

{{figure: question}}

Leo should find the task on his own list, and everyone else on the team's list. When someone changes it, every open screen should show the change right away. And on Friday at 17:00, if it's still open, it should turn red. One engineer has to be able to run all of it.

We'll follow this one task from Monday morning to Friday evening. It gets stuck in several places, and each time we add one small thing.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and is it one team? | One team of about {{team_size}}. Others may want it later, so don't rule out a second team. |
| Can everyone see every task? | Yes. Everyone sees the same list, and anyone may change a task. |
| How soon is "right away"? | Within about a second, on a page that's open. No reload. |
| Is a due date a day, or a day and a time? | A day and a time. Someone who picks only a day means 17:00 in the team's time zone. |
| What happens when a task is overdue? | It shows in red for everyone. The person it's assigned to gets one email, even if the app is closed. |
| Who runs this? | One engineer, with other work to do. Fewer moving parts beats clever ones. |

So people can create a task, assign it, set when it's due, and mark it done. They can see the team's open tasks, or one person's, with the soonest due first.

It should also do a few things well:

- A person's list is ready in a fifth of a second, even after years of tasks.
- A saved task isn't lost when one machine dies.
- Updating the app, or losing one server, doesn't stop it.
- One engineer can run it.

We're leaving out comments, attachments and search. We also leave out tasks that repeat, private tasks and editing while offline. Go deeper says where those three would fit.

## The numbers that matter {#numbers}

Three numbers decide the shape of this design. All of them start from assumptions, which you can open below.

- In the busiest hour, the team makes {{busy_changes}}. That's tiny. One database takes every save, and there is nothing to split.
- After a few years, the table holds {{tasks_kept}}. That's too many to read through each time someone opens a list.
- At the busiest hour, {{team_size}} have the page open. Each change must reach all of those pages, and one server can hold them.

So load isn't what's hard here. What's hard is keeping every screen right.

{{all-numbers}}

## Step 1: Save a task where everyone finds it {#one-table}

Maya creates "Book the hall" for Leo. Leo, Ines and everyone else must see that same task. Start with the simplest design that does that.

> Think first: Maya creates a task for Leo, and the whole team must see it too. Where do we keep it?

Use one web server and one database. The server is the program that answers the pages. The database has a table with one row per task.

{{figure: task-row}}

A row holds the title, a note, who the task is assigned to, when it's due, when it was done, and the team. Maya's page sends the new task to the server, and the server saves the row. If she picks only a day, the server fills in 17:00 in the team's time zone.

A list isn't stored anywhere. It's a question we ask the table.

```sql
-- Leo's open tasks, soonest due first
SELECT title, due_at
FROM tasks
WHERE team_id = :team AND assignee_id = :leo AND done_at IS NULL
ORDER BY due_at      -- tasks with no due time come last
LIMIT 50;
```

The team's list is the same query without Leo's name. Either one loads {{page_size}} at a time.

It's tempting to keep a copy of the task in each person's list. But then Leo marks his copy done, and Ines's copy still says open. Every save would have to find and fix every copy. With one row, there is nothing to fix.

That row is the **source of truth**: the one place a fact is kept, so every view of it is read from there.

Is one database enough? A modest one takes about {{db_writes}}, and our busiest hour brings {{busy_changes}}. Separate services for tasks, people and reminders would be three programs to keep in step, with no load that needs them. So this is one program and one database, and it stays so.

The cost is that every list is worked out again each time someone opens it. And done tasks stay in the table, so that work grows every year.

## Step 2: Load one person's list quickly {#my-list}

After five years, Leo's list is slow to open. The table holds {{tasks_kept}}, and he has {{open_each}}.

> Think first: The table holds {{tasks_kept}}, and Leo has {{open_each}}. How do we find his without reading the rest?

Without help, the database reads every row to find his. That's about {{scan_time}} of work for each load, and we promised a fifth of a second. It also gets worse each year.

Leo's tasks are scattered through the table, in the order they were made. So keep a second, smaller list beside the table, holding only the open tasks, sorted by person and then by due time.

{{figure: leo-rows}}

In {{fig:leo-rows}}, Leo's open tasks now sit next to each other, already in order. The database jumps to Leo, reads those few entries, and stops.

This sorted list is an **index**: a small sorted list beside a table that says where each row is. We describe it once, and the database keeps it up to date.

```sql
-- one person's open tasks
CREATE INDEX open_by_person ON tasks (team_id, assignee_id, due_at)
WHERE done_at IS NULL;

-- the whole team's open tasks
CREATE INDEX open_by_due ON tasks (team_id, due_at)
WHERE done_at IS NULL;
```

The last line of each, `WHERE done_at IS NULL`, matters most. A task is in the index only while it has no done time. So each index holds only the team's {{open_tasks}}, however many years go by. The team comes first in both, so a second team's tasks would never mix with ours.

| Option | Verdict |
|---|---|
| Keep each person's list in a cache, a fast store of ready answers | Works at a cost: a second copy to fix on every change, and a wrong list when one fix is missed |
| Sort by person only, done tasks included | Works at a cost: it reads every task Leo ever had, and grows every year |
| Open tasks only, sorted by person, then due time | Our pick |

The cost is a little work on each save, since the database updates both indexes too. At {{busy_changes}}, nobody notices.

Leo's list is now fast and right at the moment it loads. A second later, someone changes a task.

## Step 3: Show a new task on open pages {#push-changes}

Leo opened his page at 9:55. At 10:00 Maya gives him "Book the hall". His page still shows the old list, and will until he reloads it.

> Think first: Leo's page has been open since 9:55. Maya gives him a task at 10:00. How does it get onto his screen?

On the web, a page asks and a server answers. Here the server has news, and nobody is asking. So let the server speak first.

Each open page makes one request to the server, and the server never finishes its reply. It keeps the connection open and adds a line whenever there's news. That's **Server-Sent Events**: a web request whose reply never ends, so the server can add to it at any time. Browsers support it directly.

{{figure: one-save-out}}

Once Maya's save is in the database, the server sends the whole task down every open connection. Each page decides what to do with it. Leo's page adds it to his list. Ines has the team's list open, so hers adds it there.

Sending it to everyone also handles a task that changes hands. If Maya moves it to Ines, Leo's page sees that it isn't his any more, and takes it out.

The order matters: save first, send second. If the server sent first and the save then failed, every screen would show a task that doesn't exist.

Is this better than asking? Each page could ask "anything new?" once a second. That would be {{poll_requests}}, which our server could take, and it would meet "within about a second".

{{figure: ask-or-told}}

| Option | Verdict |
|---|---|
| Each page asks once a second | Works at a cost: nearly every answer is "nothing new" |
| A WebSocket, a connection both sides can talk on | Works at a cost: we need one direction only, and we'd write the reconnecting ourselves |
| Server-Sent Events | Our pick: one direction, over an ordinary web request, and the browser reconnects by itself after most drops |

So this is a trade. Being told saves those empty requests, and a change arrives as soon as it's saved. In return, the server holds a connection open for each of {{team_size}}, which is little work for one server.

There's a gap, though. The server sends to the pages that are connected right now. A page that isn't there misses it.

## Step 4: Catch up after a dropped connection {#catch-up}

Leo's laptop sleeps from 10:10 to 10:20. At 10:15 Maya moves "Book the hall" from Friday to Thursday. When the laptop wakes, new changes arrive again, but nothing ever sends him the one he missed. His page says Friday until he happens to reload it.

{{figure: asleep}}

> Think first: Leo's laptop slept for ten minutes and missed a change. It's connected again. How does his page find out what it missed?

It could load the whole list again. At our size that's cheap. But a change that arrives during the load can be overwritten by the older list, unless something says which is newer.

It could ask for everything since 10:10. But a save gets its time when it starts, and others see it only when it ends. A slow save stamped just before 10:10 can appear after that, and the page would never ask for it.

So number the changes. The team has a row of its own, and it holds a counter. Every save adds one to the counter and stamps the task with the new number. Both happen in one transaction: a group of changes that the database makes together, so all of them happen or none does.

That's a **sequence number**: it goes up by one with every change, so "what did I miss?" has an exact answer. In {{fig:asleep}}, Maya creating the task was 41. Moving it to Thursday was 42. Then Ines marked "Order flyers" done, and that was 43.

Each task a page is sent carries its number, and the page remembers the highest. Leo's page has 41.

{{figure: wake-up}}

If Maya had moved the task three times, Leo's page would get it once, in its latest state. Getting a task twice does no harm either. A page ignores any task whose number isn't higher than the one it holds.

How does the page know it was cut off? The server sends a small "still here" on every connection, called a heartbeat. When the laptop wakes and no heartbeat has come for a while, the page reconnects.

"I have up to 41" is only true if nothing below it was skipped. In step 3, each save sent its own task as soon as it was done. So two saves that finish together can go out in either order.

Say 43 goes out first, and then the connection drops. The page comes back with "I have up to 43", and never hears about 42.

So the server gets one sender, a small loop, and a save only wakes it. The sender reads the tasks stamped above the last number it sent, and sends them in order. A third index, by team and number, finds them at once.

The saves come in order too. The transaction that takes 42 keeps the counter locked until it ends, so 43 can't appear before it.

A page that comes back joins the same sender. The sender does one thing at a time: it sends that page what it missed, then adds it to the pages that get each new change. So nothing falls in between.

Opening the page works the same way. It reads the counter first, and keeps that as its own number. Then it loads the list, and connects from that number. So a change saved while the list was loading gets sent.

After that, only what the sender sends moves the page's number. When Leo saves, the reply may say "it's now 46" while 45 is still on its way to him. If his page then said 46, it could miss 45 for good. So a reply, or a list, updates the tasks in it and leaves the page's number alone.

One case needs care. If a deleted task's row simply vanished, a page that was away would never hear that it's gone. So a deleted task keeps its row, marked deleted and stamped with a number. From here on, "open" means not done and not deleted, in both indexes and in every query.

What does this cost? Saves in one team take turns at the counter, a few thousandths of a second each. At {{busy_changes}}, they rarely meet.

A page that was away for a few hours would be sent hundreds of tasks, most of them not on its screen. So when more than {{catchup_max}} have changed, the sender tells it to load afresh.

Every page now gets every change. But what if two people change the same task at once?

## Step 5: Keep both edits to one task {#same-task}

At 10:30 Maya moves "Book the hall" back to Friday. At the same moment, Leo saves a note on it. His form still says Thursday, and it sends the whole task. So his save puts Thursday back, and nobody is told.

{{figure: lost-edit}}

The first fix is easy. A page sends only the field that changed. Leo's save then carries his note and nothing else, so Maya's Friday stays. Her save is 44, and his note is 45.

That doesn't fix the next clash. At 10:40, both of them open the task and rewrite the same note. Maya adds a line, and Leo adds a different one. Each page sends a whole note, so the second save wipes out the first.

> Think first: Maya and Leo both rewrite the note on "Book the hall" at the same moment. How do we make sure neither edit is lost?

Say which version you changed. Every task already carries a number, and both pages read this one at 45. So each page sends that number with its edit, and the server saves only if the task still has it.

```sql
-- inside one transaction; the counter has just given us 46
UPDATE tasks
SET note = :note, change_no = 46
WHERE id = :task AND change_no = 45;
-- no row changed: someone was faster, so undo it all and refuse
```

The check and the save are one statement, so nobody can slip in between them. This is **optimistic locking**: save only if nobody has changed the thing since you read it, and try again if they have.

{{figure: checked-edit}}

Only a clash on the same field needs a person. If the change Leo missed was in another field, his page sends his edit again by itself, with the new number.

We could lock the task while someone has it open instead. But Leo opens it and goes to lunch, and Maya waits until the lock runs out.

The cost is that now and then a save takes a second try, and once in a while someone has to choose between two edits.

Saves are right now. But they all go through one server. While we update it, or if it dies, the app stops.

## Step 6: Run two servers {#two-servers}

One server carries this load easily. But we said that updating the app, or losing a server, doesn't stop it. So at 11:00 we start a second one.

In front of them goes a load balancer, a part that spreads pages over the servers and skips one that's down. It mustn't become the new single machine to lose. So we use the hosting provider's, which runs on several machines.

This is a trade, not a rescue. With one server, an update is a restart of a few seconds, and pages catch up by number afterwards. The second server buys updates at any hour, and a dead machine that isn't an outage. A team that can live without both may stay with one.

It also brings back an old problem. Maya adds "Order chairs" for Leo, and her save goes to Server 1. Leo's page is connected to Server 2, where nothing woke the sender. His screen is stale again.

> Think first: Maya's save goes to Server 1. Leo's page is connected to Server 2. How does the change reach him?

The change is already in the one place both servers share: the database. So let the database ring a bell. A database such as PostgreSQL can send a short notice, when a save completes, to every program that has asked to listen. Both servers ask.

{{figure: other-server}}

On the bell, the sender on each server does what it did before. It reads the tasks stamped above the last number it sent, and sends them to its own pages. Only what wakes it has changed.

This is **publish-subscribe**: one side announces that something happened, and everyone listening hears it. Our announcement says only "something changed". The change itself is in the table.

That makes a missed bell harmless. Each sender also looks by itself every {{recheck_s}}, and the number tells it what it missed. So if a server's line to the database drops for a moment, a change is a few seconds late, not lost.

| Option | Verdict |
|---|---|
| Server 1 sends the change to Server 2 | Works at a cost: each server must know the others, and a crash after the save and before the send leaves pages stale |
| Add a message system, such as Redis or Kafka | Works at a cost: one more thing to run for {{busy_changes}}, with the same gap between the save and the send |
| Each server asks the database every second | Works at a cost: very simple, but a change waits up to a second. We keep it, slower, as the backup |
| The database rings, and each server reads what's new | Our pick |

When a server stops, its pages reconnect to the other one and say their number. They get what they missed, as in step 4.

We can lose a server now. But both of them lean on one database, and every task is on its disk.

## Step 7: Keep the tasks when the database dies {#second-copy}

A server can be replaced in minutes, because it stores nothing. The database can't. If its disk dies, so do {{tasks_kept}}.

> Think first: The database's disk dies at 16:00. What do people lose, and what do we add so they don't?

Keep a standby: a second database, on another machine, that gets every change. The question is when a save counts as done.

Say the standby copies a moment later. Then the last few saves before the crash can vanish, after people were told they had worked. So make the save wait: it's confirmed only once both machines have it.

That's **synchronous replication**: a save counts as done only once a second machine has it too.

{{figure: two-copies}}

If the first database dies, the standby takes over in about {{failover_s}}. It has every save that people were told had worked, as long as it was up at the time.

Until then, open pages keep showing their lists. A save says "not saved yet", and the page tries again. Someone who opens the app in that minute sees "back in a moment".

If the standby is the one that dies, waiting for it would stop every save. So the hosting provider lets saves go on with one copy until a new standby is ready. If the first disk also dies in that gap, those saves are gone. It takes two dead machines for a crash to lose a task.

A standby copies mistakes too. If a bad script deletes the wrong tasks, they're gone from both machines at once. So also take a backup every night, and keep it somewhere else.

A backup alone would lose everything saved since. So keep the database's log beside it, its own record of every save. With both, we can go back to just before the script. They don't replace the standby, because the app is down while they load.

The cost is a second database to pay for, and a few thousandths of a second on each save. Rent all of it from a hosting provider, log included. Switching databases safely is hard to get right, so it's the last thing one engineer should run by hand.

Every change so far had someone making it. On Friday at 17:00 a task changes, and nobody makes it.

## Step 8: Know when a task is overdue {#overdue}

Friday, 17:00 passes, and "Book the hall" is still open. Nobody saved anything, so there's no number and nothing to send. Yet it must turn red on every page.

> Think first: It's 17:00 on Friday, and nobody has touched the task. How does it turn red on every page?

Don't store "overdue" at all. Work it out: a task is overdue when it's open and its due time has passed.

{{figure: due-line}}

Every page already has the due time. So each page looks at the clock every few seconds, and turns the task red by itself. No message is sent.

A laptop's clock can be wrong, so one clock decides, and it's the database's. A page gets the database's time along with its list, and remembers how far off its own clock is.

To list what's overdue, ask for open tasks whose due time has passed.

```sql
SELECT title, assignee_id, due_at
FROM tasks
WHERE team_id = :team AND done_at IS NULL AND deleted_at IS NULL
  AND due_at < now()
ORDER BY due_at;
```

In {{fig:due-line}}, the overdue tasks are simply everything to the left of now. The team's index from step 2 already keeps open tasks in that order, so this reads the front of it and stops.

"Overdue" is **derived data**: something you can always work out from what's stored, so you don't store it. That pays off when things change. If Maya moves the task to Monday, or Leo marks it done, it stops being overdue, and there's no mark to clear.

The common alternative is a nightly job that marks the late tasks. But a task due at 17:00 would stay black until the job runs, and every edit to a due time would have to clear the mark.

But look at what we gave up. Nothing is written when a task turns late, so nothing on our side notices. Only someone looking at a page does.

## Step 9: Send one reminder by email {#remind}

Leo's laptop is shut, so no page of his can turn red. We promised him one email. So something on our side must look for late tasks, and remember that it told him.

> Think first: Leo's laptop is shut, and both servers check for late tasks every minute. How does he get an email, and not two every minute?

A timer set when the task is created won't do. A restart forgets every timer. Looking each minute for tasks that came due in the last minute fails too. Skip one minute, during an outage, and those tasks are never found.

So look for anything that's late and has no reminder yet, however old. Record each reminder as a row, in a table of its own. Once a minute, each server runs this:

```sql
INSERT INTO reminders (task_id, due_at, person_id)
SELECT id, due_at, assignee_id
FROM tasks
WHERE team_id = :team AND done_at IS NULL AND deleted_at IS NULL
  AND due_at < now() AND assignee_id IS NOT NULL
ON CONFLICT (task_id, due_at, person_id) DO NOTHING;
```

The database allows one row for each task, due time and person. The last line says what to do when that row is already there: nothing. So if both servers look at once, one adds the row and the other changes nothing.

{{figure: reminder-row}}

The three parts of that key decide when a new email goes out. Say Maya moves the task to Monday, and Leo misses that as well. It's a new due time, so he gets a new reminder. If she gives the late task to Ines instead, it's a new person, so Ines gets one.

Only one server should send it. So a server first claims the row: it writes on it "mine for the next {{claim_min}}".

```sql
UPDATE reminders
SET claimed_until = now() + interval '2 minutes'
WHERE id = :reminder AND sent_at IS NULL
  AND (claimed_until IS NULL OR claimed_until < now());
-- one row changed: it's ours. None: the other server has it.
```

The server with the claim checks that the task is still late, and still Leo's. If it isn't, it deletes the row. Otherwise it sends the email, and then marks the row sent.

A server can die or hang while it holds a claim. So a claim lasts {{claim_min}}, and then the other server may take it. The call to the email service gives up after {{email_timeout_s}}, well inside that.

A crash can also fall between the email and the mark. {{fig:crash-between}} shows both orders.

{{figure: crash-between}}

We send first. Two emails are a small annoyance, and no email is a broken promise. This is **at-least-once delivery**: a message is never skipped, and now and then it arrives twice.

Can it be exactly once? Only with the email service's help. Some services accept a repeat key, an id sent with each email, and drop a second one with the same id. The reminder row's id would do.

If the email service is down, the rows wait and are tried again. After a day of trying, the server stops and tells the engineer.

So an email can be up to a minute late on a normal day, and a few minutes late after a crash.

## The final design {#final}

Here's the whole system. Both servers do the same work. The map draws Maya's save through Server 1 and the open pages on Server 2, so the path of one change is easy to follow. Open pages really connect through the load balancer too.

{{figure: map}}

Two flows run through it. The first is a change that someone makes.

{{figure: flow-done}}

The second is a change that nobody makes.

{{figure: flow-late}}

Everything is stored in four tables of one database. The servers keep only their open connections, and the last number each one sent. A restarted server starts from the counter as it is now, and each page that connects says its own number.

{{figure: stores}}

## In the interview {#interview}

Many people draw queues and caches here, for a load that one small database carries. Say early that the load is tiny, with the numbers, and spend your time on keeping screens right. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many people, how soon, what overdue means, who runs it |
| 8 | Steps 1 and 2: one table, and the two indexes |
| 14 | Steps 3 to 5: telling open pages, catching up, two edits at once |
| 8 | Steps 6 and 7: a second server and a second copy |
| 10 | Steps 8 and 9: overdue, and one email |

Expect a push on one of these. Each is answered in a step or under Go deeper.

- A page was offline for ten minutes. How does it catch up, and could it still miss something?
- Why not just let pages ask every second?
- Two people edit the same task. What does each of them see?
- Could someone get two reminders? Could they get none?
- What would you change for a hundred teams?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one task for a week. Most places it got stuck were fixed with a column or a query.

1. One row per task, and every list is a query.
2. Two indexes that hold only open tasks.
3. One open connection per page, and the server speaks first.
4. A number on every change, and one sender that goes in order.
5. An edit names the number it was made on, and is refused if that has moved.
6. A second server, and a bell from the database.
7. A standby that confirms every save, and a nightly backup with the log since.
8. Overdue is worked out from the clock.
9. A reminder is a row, claimed and then marked sent.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Why the counter sits on the team's row {#number-order}

Databases can hand out numbers by themselves, one per new row or per change. It's tempting to use those. They have a flaw for us: a number is handed out when a save starts, and the save becomes visible when it ends.

{{figure: out-of-order}}

In {{fig:out-of-order}}, save 42 is slow and save 43 is quick. The sender looks in between, finds 43, and remembers it. When 42 appears, it's below the last number sent. Nobody ever sends it.

The counter on the team's row can't do this. Adding one to it locks that row until the save completes. So save 43 can't even get its number until 42 is done. Numbers appear in the order they were given.

The price is that one team's saves go one at a time. So keep the transaction short: check everything else first, then take the number, save the task, and finish. Never call another service, such as email, while holding the counter.

### Keeping the connections healthy {#connections}

A connection can be dead and look open. The network drops it, and neither side is told. So the server sends a heartbeat every {{heartbeat_s}}, and a page that hears nothing for {{silent_s}} opens a new connection.

Until it notices, it may show old tasks, so "within about a second" holds only for a live connection.

Send the heartbeat as a real message. Server-Sent Events also has a silent kind, a comment line, but the page's code never sees those. The load balancer closes quiet connections too, so set its limit well above {{heartbeat_s}}.

One page on a slow line mustn't hold up the rest. So the sender never waits for a page. It puts each task in a queue, a waiting line kept for that connection, and goes on. If a queue reaches {{queue_max}}, the server closes that connection, and the page comes back and catches up by its number.

The browser reconnects by itself after a dropped connection, but not after every failure. If the answer is an error, such as a 503 from the load balancer while a server restarts, the browser gives up for good. So the page watches for that, and opens a new connection itself after a short wait.

When a server stops, all its pages reconnect at once. Each waits a random few seconds first, so they don't arrive together.

Over older web connections (HTTP/1.1), a browser opens at most six to one site. Someone with seven tabs open would see the last one hang. HTTP/2 carries many requests over one connection, so turn it on at the load balancer.

### A save whose reply is lost {#lost-reply}

Maya presses Save, and her wifi drops. Was the task saved? Her page can't tell a slow save from a lost one. If it sends the task again, there may be two.

So her page picks the new task's id, a long random one, before it sends anything. A repeat carries the same id, and the database refuses a second row with it. The server sees that the task is already there, and answers "saved".

{{figure: same-id}}

That makes creating a task **idempotent**: safe to do twice, because the second time changes nothing.

An edit is covered by its number. If the first try was saved, the task has moved on, so the repeat is refused. The page gets the task as it is now, sees its own change already in it, and is done.

### Who may see and change a task {#who-sees}

The server checks on every request that the person belongs to the team, never trusting the team's id from the page. It checks when a page opens its connection too. If someone leaves the team, the server closes that person's connections, and pages that reconnect are refused.

Closing them uses the same bell. Removing a member is a save like any other, so both servers hear of it, and each checks the people it has connected. No task changed here, so if the bell is missed, no number shows it. So each server also checks every {{recheck_s}}, when it looks by itself.

Private tasks would change more. Today every page gets every task. With private ones, the sender must check each task against each page before sending it. Hiding it on the page isn't enough, since anyone can read what their browser was sent.

There's a trap as well. When a task becomes private, the pages that may no longer see it still show it. So the sender sends those pages a short "remove this task", with its id and number and nothing else.

### Scrolling the team's whole list {#long-list}

The team has {{open_tasks}}, and a list loads {{page_size}} at a time. The obvious way to get the next piece is by position: skip the first fifty. But if someone adds a task near the top while Ines scrolls, every task moves down one, and she sees one of them twice.

Ask for what comes after the last task shown instead. That's **keyset pagination**: asking for the tasks after the last one you have, not for page number three.

{{figure: next-page}}

Two tasks can share a due time, so the order needs a tie-break. Sort by due time and then by id, and ask for what comes after that pair. The index gets the id as its last column.

Tasks with no due time need their own rule. In SQL, an empty value is never "after" anything, so that question never finds them. They're the last part of the list, sorted by id alone. There, her page asks for tasks with no due time, after the last id she has.

What about a change to a task Ines hasn't loaded? If it falls before the last task on her screen, her page puts it in its place. If it falls after, the page ignores it, and gets it when she scrolls there. While a piece is loading, her page keeps every change that arrives, and applies it once the piece is in.

### After loading a backup {#restore}

A bad script deletes half the tasks at 14:00, and we notice some minutes later. Last night's backup alone would lose today's saves as well. So we load it, then replay the log and stop just before 14:00. That's **point-in-time recovery**: loading a backup, then replaying the log up to a moment you choose.

Saves made after 14:00 are still undone. Keep the damaged database, so they can be read from it and made again.

The counter goes back too. It reads 900, and Leo's page has 950.

His page says "I have up to 950", and the sender finds nothing above that. The next changes get 901 and 902, and his page never asks for them. It stays wrong, and nobody is told.

So give the numbers an edition, a second value on the team's row that changes each time a backup is loaded. Every page sends its edition with its number. If the edition is old, the sender tells the page to load afresh. A switch to a standby that had missed some saves needs a new edition too.

Practise the restore every few months, on a spare database.

### If it grows, and other ways {#bigger}

**More teams.** Each team has its own counter and its own pages, so teams don't wait for each other. Open connections run out first. A server that holds {{server_pages}} has room for {{teams_by_pages}} this size, and the servers left after one dies must hold everyone.

So add servers. One database could take the saves of about {{teams_by_saves}}.

**History.** To show who changed what, add a table of changes: one row per save, with the person, the field, the old value and the new one. Write it in the same transaction as the save. The task's row stays the truth, and history is a record beside it.

**Repeating tasks.** When a weekly task is marked done, the same save creates the next one, due a week later. No job has to wake up for it.

**Working offline.** The page keeps edits on the laptop and sends them later, each with the number it was made on. Step 5 then finds the clashes, and there will be more of them.

**Fewer emails.** Someone with ten late tasks would get ten emails. Claim all the unsent rows for one person together, and send a single email that lists them.
