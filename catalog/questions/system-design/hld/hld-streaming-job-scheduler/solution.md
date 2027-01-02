## The question {#question}

Thousands of shops and kiosks, the producers, send us work all day: top up a phone, register a card, build a report. Each piece of work is a task, and a pool of machines, the workers, runs them. Tasks never stop coming, people wait for the results, and workers can die halfway. Design what sits between.

{{figure: question}}

We'll follow one task. Ines stands at a phone kiosk. She pays for 10 of phone credit, and for a week's data pack that is paid from that credit. The kiosk's till pushes two tasks, Top-up and Pack, and she waits for its screen to say done.

A worker runs Top-up by calling her phone company, the carrier.

Here's one problem to keep in mind. Four tasks stand in line, as {{fig:places}} shows. Statement is a shop's monthly report, and takes eight minutes. Sim is a new card for a man called Omar.

{{figure: places@one-place}}

Now our server restarts, and it remembers one thing: a place in the line. Which place should that be? Start again at 44, and Statement is lost if its worker died. Start again at 41, and Ines gets her credit twice. Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many producers push work, and how fast? | About {{producers}}. At the busiest time they push {{peak_tasks}} between them, and it never stops. |
| How long does a task take? | About {{avg_run_s}} on average, mostly waiting for another company's system. A few take minutes. None may take more than {{run_limit_min}}. |
| How soon must a task start? | Someone is often standing there. While a worker has room, 99 tasks in 100 start within {{start_target_ms}}. |
| What may happen to a task we said yes to? | It ends as done, or on a list that a person looks at. It never just disappears. |
| Does it matter if a task runs twice? | For some it does. A top-up run twice gives away money. Most carriers ignore a repeat if it carries the same id. A few can't. |
| Must tasks run in order? | Only tasks about the same thing, such as one phone number. |
| Whose code do the workers run? | Our own teams'. Every worker has the code for every kind of task. |

Ines's kiosk belongs to Tamarind, a chain of kiosks and one of our producers.

So the system must take tasks at any time, and say yes only once a task is safe. It runs each as soon as a worker has room, and gives it to another worker when its own dies or hangs. It shows producers how each task ended, and operators how long tasks wait.

And one producer's flood can't make everyone else wait.

We're not building tasks set for a future time, or tasks that wait for the results of others. Nor several regions, nor code that strangers upload.

## The numbers that matter {#numbers}

Three numbers decide the design.

- **{{peak_tasks}}** at the busiest time. One machine can't hand out that many, which matters in step 7.
- **{{slots_busy}} running at once.** Each runs for about {{avg_run_s}}, so at the busiest time that many are always under way. That sets the size of the worker fleet.
- **{{start_target_ms}}** from push to start. That decides how a worker asks for work, and why waiting tasks are kept in memory.

{{all-numbers}}

## Step 1: Hand each task to a free worker {#ask-for-work}

Ines has paid and is waiting. The till pushes Top-up, and something must run it as soon as a worker has room.

> Think first: The till pushes Top-up. Some workers are full and some have room. How does Top-up reach one that has room, without waiting?

Start with one server and a few workers. The server puts Top-up at the end of a queue, a line of tasks in its memory. It answers the till at once: yes, we have it. It doesn't make the till wait for the carrier.

A worker runs up to {{worker_slots}} at the same time. Each place for a task is a slot. A call to a carrier is mostly waiting, so one machine can hold many.

Now, who decides where Top-up goes?

| Option | Verdict |
|---|---|
| The server sends tasks to the workers in turn | Breaks: it can send Top-up to a worker full of slow tasks while another has room |
| A worker with a free slot asks once a second | Works at a cost: with few workers, a task can wait most of a second, over our {{start_target_ms}} |
| A worker with a free slot asks once, and the question is held open | Our pick |

A worker that asks is a worker that has room, so the server needn't keep count. Every worker has the code for every kind of task, so any of them will do.

If there's no task, the server doesn't say no. It holds the question open, and answers the moment a task arrives. This is **long polling**: asking once, and having the question held until there is an answer.

After {{hold_s}} with nothing, the server says so and the worker asks again. So neither side waits long on a dead connection.

{{figure: ask-open@held}}

{{fig:ask-open}} shows both ways. Top-up arrives just after the workers asked. It either waits for the next question, or finds one open and starts at once.

The worker calls the carrier, and tells the server how it went. The till learns it the same way: it asks how Top-up ended, and its question is held open until there's a result.

This costs an open connection for each worker. But the queue is only in the server's memory, and the till has been told yes.

## Step 2: Keep every task we said yes to {#keep-tasks}

The server says yes to Top-up, then restarts. Its memory is empty. Ines has paid, the till believes us, and nobody will ever run the task.

> Think first: The server told the till yes, and then lost its memory. When is it honest to say yes?

Say yes only once the task is written somewhere safe.

| Option | Verdict |
|---|---|
| Copy the memory to disk every few seconds | Breaks: every yes since the last copy is lost |
| Keep a row in a database for each task | Works at a cost: three writes for each task |
| Add each task to the end of a file, and say yes once two machines have it | Our pick |

A database is a fine start for a small service. But each task's row is written three times: added, started, ended. At our busiest time that's {{table_writes}}, and one database takes about {{db_writes}}. We'd need {{table_machines}}, before any copies.

Adding to the end of a file is cheap, and many tasks can go in one write. Such a file is a **log**: a file on disk that we only ever add to. Each task gets the next place in it. Kafka, a widely used product, is one example.

One disk can die, so three machines in three buildings each keep a copy. The server says yes once two of them have Top-up.

{{figure: yes-when-safe}}

After a restart, the server reads the tasks back from the log, as the end of {{fig:yes-when-safe}} shows.

What if the yes gets lost on the way? The till can't tell whether we have the task. So it makes up an id for Top-up before it pushes, and with no answer it pushes again with the same id. The log may then hold Top-up twice. Step 5 deals with that.

The cost is a few milliseconds on each push, for the second copy. And a task is lost only if both machines that hold it are destroyed before the third catches up.

If just one machine dies, the fuller of the other two takes over. It has every task we said yes to. Pushes wait a few seconds while that happens, and tills push again.

The log says what arrived. It doesn't say what has finished. So where should the server start reading?

## Step 3: Restart when tasks finish out of order {#restart-place}

This is the problem from the start. Top-up at 42 and Sim at 43 are done, Statement at 41 is still running, and Pack at 44 hasn't started. Restart at 44 and we forget Statement. Restart at 41 and Ines gets her credit twice.

> Think first: Top-up and Sim are done, Statement before them is still running, and the server restarts. What does it need to have written down?

Tasks start in line, but they don't finish in line. So no single place can say what's done. Running one task at a time would make one place enough. But then Ines waits eight minutes behind Statement.

So mark each task, not a place. The server keeps a second log, the progress log. Before it hands a task out, it adds a small record: "Top-up started". When the task ends, it adds another: "Top-up done", with the result.

This log is on three machines too, and a record counts once two of them have it.

{{figure: places@marks}}

Now the restarted server goes to the oldest task that isn't finished, Statement at 41, and reads both logs from there. Top-up and Sim are done, so it skips them. Pack has no record, so it's handed out. Statement started and hasn't ended, so for now the server waits for that worker to report.

The place of the oldest unfinished task is the **low-water mark**. Everything before it is finished. So it tells the server where to start reading, and what can be deleted. When Statement ends while Pack still runs, the mark jumps from 41 to 44.

The cost is two small records for each task, many of them written together. The start must be safe before the task goes out, which adds some milliseconds. And one slow task holds the mark back, so a restart has more to read.

Statement started and didn't finish. Is its worker still on it, or dead? The records can't say.

## Step 4: Give a dead worker's task to another {#dead-worker}

Worker A takes Top-up and loses power. The record says started. No report will ever come, and Ines is still waiting.

> Think first: Worker A has Top-up and goes silent. When may we give Top-up to Worker B?

We can't wait until we're sure. From outside, a dead worker and a slow one look the same.

So lend the task, don't give it away. A worker holds a task for {{lease_s}}. That is a **lease**: a right that ends by itself unless it's renewed.

Every {{heartbeat_s}}, the worker sends a heartbeat, one short message that lists the tasks it's running. Each heartbeat gives it {{lease_s}} more on every task in the list.

{{figure: silent-worker}}

In {{fig:silent-worker}}, Worker A dies after its second heartbeat. Nothing comes for {{lease_s}}, by the server's own timer. So the server hands Top-up to the next worker that asks, Worker B. It writes down a new start first, as attempt 2. From then on, only a report with the newest attempt number counts.

Acting as soon as the connection closes would be faster. But one network fault can close healthy workers' connections too, and every task they hold would start again.

A worker can also hang on one task and still send heartbeats. So each kind of task has a longest run time, {{run_limit_min}} at most. Past it, the worker stops the task and reports that it failed. If the worker can't stop it, the server stops renewing the lease, and the task goes to another worker.

The cost is time. When a worker dies, its tasks start again about {{lease_s}} later. A shorter lease helps Ines, and takes more slow workers for dead ones. And a restarted server doesn't know when the last heartbeat came, so every running task gets a fresh lease.

Silence isn't proof, though. A quiet worker may have done the work already, or may be about to.

## Step 5: Top up once when the task runs twice {#same-id}

This time Worker A isn't dead. It calls the carrier, the carrier adds 10, and then Worker A freezes before it can report. After {{lease_s}}, Worker B gets Top-up and calls the carrier too. Ines has 20.

> Think first: Worker A was only frozen, and Worker B has run Top-up as well. How does Ines end up with 10 and not 20?

{{figure: two-calls@no-id}}

We do refuse Worker A's report when it wakes, as its attempt number is old. But the carrier was already called twice.

Asking the carrier first doesn't help either. Say A asks, hears that Ines has nothing yet, and freezes. B asks, hears the same, and adds the credit. Then A wakes, and adds it too. A freeze can always fall between a check and a call.

So we can't stop a task from running twice. But we can stop the second run from doing anything. The till already made one id for Top-up, in step 2. That id now goes all the way: till, log, every worker, carrier.

{{figure: two-calls@same-id}}

The carrier keeps the ids it has acted on. It sees an id it knows, adds nothing, and answers with the first result.

It must save the id and the credit together, in one step that can't be cut in half. Then even a repeat that arrives while the first call is still running adds nothing. An id used like this is an **idempotency key**: whoever gets it twice acts once.

The same id covers the other repeat, a till that pushed Top-up twice. And when a task changes our own database, it saves the id in the same transaction as the change: both are saved, or neither is.

So the promise is at least once, not exactly once: a task may run again, and whatever it calls must ignore the repeat. A few carriers can't, and Go deeper covers those.

Top-up is safe now, though it may take {{lease_s}} longer. And Pack is right behind it.

## Step 6: Start the data pack after the top-up {#in-order}

Worker A dies with Top-up. Pack is next in line and Worker B is free, so Pack starts at once. Ines has no credit yet. The carrier says no, and Pack fails.

> Think first: Top-up is being retried and a worker is free. May Pack start? May Omar's Sim?

Running everything in the order it came would fix Pack, but every customer then waits behind Statement. Trying Pack again later works here, but not everywhere. Two price changes in the wrong order both succeed, and leave the wrong price.

So the till says which tasks belong together. It gives both tasks the same **ordering key**, here Ines's phone number: tasks with one key run one after another. The server keeps a short line in memory for each key, and hands out only the first task in it.

{{figure: key-lines}}

The till pushes Pack only after the yes for Top-up, so they join the line in the right order. In {{fig:key-lines}}, Pack waits until Top-up has ended, through every retry. Sim is for Omar's number, so it's in another line. Statement has no key, so it waits for nobody.

One gap stays. A worker can freeze just before its call, and wake much later, when newer tasks have run. Then it puts an old price over a new one. So a worker looks at the time left on its lease right before each call, and doesn't call if it has run out. That makes the gap rare, and doesn't close it.

The cost: tasks with one key run one at a time, so a slow or failing task holds up the ones behind it.

One server now handles one task well, through restarts, crashes, freezes and retries. But we have {{peak_tasks}}.

## Step 7: Share the tasks between many servers {#split}

Producers push {{peak_tasks}} at the busiest time. One server hands out about {{dispatcher_rate}}, counting the records and heartbeats each task brings.

> Think first: One server can't hand out {{peak_tasks}}. If we use several, which one gets Top-up, and which gets Pack?

{{figure: one-server-load}}

If each task goes to any server, Top-up and Pack can land on two, and Pack can start first. A lock for each phone number, which one server holds at a time, would fix that. But then every task takes a lock and frees it.

Let the key decide instead. Cut the log into {{partitions}}. A **partition** is one piece, a log of its own.

To place a task, take a hash of its ordering key: a calculation that turns a phone number into a partition's number, always the same one. A task without a key uses its id.

{{figure: key-to-partition}}

So Top-up and Pack always land together, as {{fig:key-to-partition}} shows. Now split the server's two jobs.

- Intake servers take pushes. Any of them can take any push: it adds the task to its partition, and says yes. They keep nothing, so we can add more at any time.
- Dispatchers hand tasks out. Each partition, with its own progress log, has one dispatcher, which does all that steps 3 to 6 described. It sees every task of a key, so order still holds.

We run {{dispatchers}}. That covers the peak with {{spare_share}} to spare, and one can be lost. Each worker spreads its open questions over all of them.

Now the till. Ines's result must outlive the dispatcher's memory, and the log too, since we delete old parts of it. So the dispatcher also writes each end to a status table, a row for each task. The low-water mark never passes an end that isn't in the table yet, or we might delete the only copy of it.

That's one write for each task, more than one database takes. So the table is split by task id into {{status_pieces}}. Each piece is on three machines, so {{status_machines}} in all. A row counts once two of its three have it.

The intake server passes the till's question to the piece that keeps Top-up's id. It's held open there until the row is written.

If one of these machines dies, a copy takes over in a few seconds. A till that asks meanwhile gets no answer, and asks again. Ends that can't be written yet wait in the progress log. Rows are kept for {{row_keep_days}}.

The cost: a free slot is offered to one dispatcher, and the next task may be at another. With slots to spare, that rarely matters (Go deeper covers the tight case). Changing the number of partitions later moves keys around, so start with plenty.

But each partition has exactly one dispatcher. If it dies, nothing new on its partitions starts.

## Step 8: Take over from a dead dispatcher {#dead-dispatcher}

Dispatcher 1 dies with Top-up waiting in its memory. Running tasks go on, but nothing new on its partitions starts. And it might only be frozen.

> Think first: Dispatcher 1 goes silent, and Dispatcher 2 takes its partitions. Then Dispatcher 1 wakes up. What stops it from handing out Top-up as well?

A dispatcher's memory can always be rebuilt from the two logs. So any other dispatcher can take over. An idle twin for each would be faster, for twice the machines.

A small store lists who owns each partition. It's on three machines, and a change counts once two have it. etcd, a small store made for such lists, is one example. Each owner renews its claim. After {{owner_lease_s}} without a renewal, by that store's clock, the dead dispatcher's partitions are shared out among the others.

The danger is the old owner. It could check its clock, freeze, and hand out Top-up when it wakes. So each new owner gets a higher owner number.

{{figure: old-owner}}

In {{fig:old-owner}}, Dispatcher 2 first shows its number to the progress log. From then on, the log refuses any write with a lower one. Only then does it read both logs back, as in step 3.

When Dispatcher 1 wakes, it must write a start record before it can hand a task out. The record carries its old number, so it's refused. Such a number, which grows with each owner and is checked where the write lands, is a **fencing token**.

One gap is left. Dispatcher 1 may have written a start just before it froze, and hand that task out when it wakes. That's one more task that runs twice, and step 5 makes it harmless.

Workers look in the same list. They send their heartbeats and reports to the new owner, and repeat a report until someone takes it.

The cost is a pause. Tasks waiting on those partitions usually stand still for about {{takeover_s}}. It's {{owner_lease_s}} to notice, and the rest to read back {{run_limit_min}} of tasks. That's how long a first try can hold the low-water mark back. The progress log adds a little.

The reading assumes {{log_read}} for each partition, with a dispatcher reading its partitions side by side. A task on a later try, or one that waited long for its turn, holds the mark further back. So each dispatcher also saves a list that keeps the reading short, which Go deeper shows.

Machines can die now. But some tasks fail on every machine.

## Step 9: Stop trying a task that always fails {#failing-task}

Statement has a row its code can't read. It runs for minutes and fails. It's handed out again, and fails again, for ever. It takes a slot each time, and nobody is told.

> Think first: Statement fails every time it runs. How often do we try it, and what happens after that?

Trying for ever lets broken tasks pile up until they hold every slot. Dropping it breaks our promise.

So give each task {{max_tries}}. Between tries it waits without a slot: a random time up to {{first_wait_s}}, then up to twice that, and so on. Being random, tasks that failed together don't all come back together.

{{figure: task-life}}

Some errors can't get better, such as a phone number that doesn't exist. Those aren't tried again. A call that got no answer may have worked, which is why every try carries the same id. If the carrier can't ignore a repeat, we don't try again by ourselves, and Go deeper has that rule.

After the last try, the dispatcher puts the task on a list for people, with its error. The list is on three machines too. Only when it's safe there does the dispatcher write the task's end: parked. Such a list is a **dead-letter queue**.

The till hears "failed", or "not sure". We aren't sure when a call got no answer, or when a worker was lost with the task, since it may still wake and call. Tamarind gives money back only on "failed". A person fixes the cause and pushes the task again, with the same id.

A bad task can also take its whole worker down, with up to {{worker_slots}} on it. So a lost worker counts as a try for each of them, though most did nothing wrong.

A task that has lost two workers runs its next try alone on a worker. If that worker dies too, this task is almost surely the cause, and we park it. The innocent ones almost always pass.

The cost: someone has to look at the list. And the tasks behind a parked one need a rule, which the producer picks: go on without it, or park them too. Pack is no use without Top-up, so Tamarind picks the second.

Every task now ends. But when does it start, if someone else has sent millions?

## Step 10: Keep one producer's flood from the others {#flood}

Larkspur, a big store chain, has a sale. At 10:00, our busiest time, it pushes {{flood_tasks}}, and Top-up arrives just after. We have {{spare_slots}} to spare. If tasks start in the order they came, Ines waits {{flood_wait_s}}.

> Think first: Larkspur's tasks are all ahead of Top-up in the log. How can Top-up start first without losing any of them?

{{figure: turns@one-line}}

New workers take minutes to start. Turning Larkspur away above a high rate is a fair last guard, but it did nothing wrong, and we have slots free for part of its work.

The log's order is the order tasks came. It needn't be the order they start.

So each dispatcher reads ahead, right to the end of its partitions. In memory, it keeps a line for each producer, with only each task's id, key and place in the log. The rest stays in the log. Larkspur's whole flood is {{flood_index}} on each dispatcher, which is small.

{{figure: turns@by-producer}}

A free slot goes to the producers in turn. Tamarind has one task waiting, so Top-up is next, or nearly next. Giving each producer its turn is **fair queueing**.

Turns alone aren't enough if the flood's tasks are long. Say each takes five minutes. Whenever nobody else is waiting, Larkspur takes the free slot, and keeps it for five minutes. Soon it holds every slot we had to spare, and the next top-up finds none.

So there's also a cap. A producer may hold at most {{slot_cap}}, a fifth of the fleet, even when more are free. Each dispatcher keeps to its own share of that: {{cap_each}} for each producer.

A log for each of {{producers}} would separate them too, but something must still take turns.

The cost: Larkspur's flood takes {{flood_clear_s}} to clear, and the cap can leave slots empty. Any urgent task of Larkspur's own waits inside its flood, which Go deeper fixes.

And the cap guards against one flood. Five producers at their caps would fill every slot. Then only the turns are left, until more workers start.

Meanwhile, millions of Larkspur's tasks are still waiting. An operator has to know whether that's trouble.

## Step 11: Add workers before anyone waits {#watch}

At 10:01, more than two million tasks are waiting, and all is well: they're Larkspur's, and Top-up starts at once. On another day a few thousand wait, and every kiosk is stuck. The count can't tell these apart.

> Think first: New workers take {{boot_min}} to start. Which number tells us to start them before Ines has to wait?

Watch time, not the count. Each dispatcher reports how long the oldest waiting task of each producer has waited. Operators see that for each producer and kind of task, next to the retries and the parked list. When a producer that's under its cap waits too long, a person is called.

But a long wait is a poor signal for adding workers. By then people are waiting, and a new worker is {{boot_min}} away. Nor does a busy processor tell us much. Our tasks mostly wait for a carrier, so every slot can be taken while the processors are idle.

The number that moves first is free slots. When fewer than {{free_floor}} of all slots are free, we start more workers.

{{figure: climb}}

Take one busy evening, in {{fig:climb}}. Pushes climb from our usual peak to {{surge_rate}} over {{surge_ramp_min}}. Every slot is taken after {{full_min}}.

If we act once people wait, new workers are ready after {{ready_late_min}}, and the wait has grown all that time. If we act on free slots, the first are ready after {{ready_early_min}}, before the slots run out. More follow while free slots stay low, and if they keep up, nobody waits.

Adding and removing machines by watching a number is **autoscaling**. To remove or update a worker, we tell it to stop asking. It finishes what it holds, then stops.

The cost: we pay for slots that stand empty. A flood uses them up too, so we start workers then as well. And a jump faster than {{boot_min}} still makes people wait. The log keeps those tasks safe until we catch up.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a push. The till hears yes before any worker has seen the task.

{{figure: flow-push}}

The second is the run. The start is written down before the task goes out, and the finish before Pack may go.

{{figure: flow-run}}

The third is the case that shaped the design, a worker that dies after its call and before its report.

{{figure: flow-dead}}

Ines has her 10, once, about {{lease_s}} late. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fast, how long, how soon, and what a repeat costs |
| 8 | Steps 1 to 3: a free worker asks, a log before the yes, a mark for each task |
| 14 | Steps 4 to 6: a dead worker, the same id on every attempt, order by key |
| 9 | Steps 7 and 8: partitions, one dispatcher each, and a takeover |
| 9 | Steps 9 to 11: tasks that fail, a flood, and when to add workers |

Say early that a task may run twice: it's the honest answer to "exactly once".

Expect a push on one of these. Each is answered under Go deeper.

- Can an urgent task jump the queue?
- What if the carrier can't ignore a repeat, or is down for an hour?
- Why not a database table, or a ready-made queue?

What each level should show:

{{levels}}

## Recap {#recap}

Each part answers something that went wrong for one top-up.

1. Lost: say yes once two machines have the task, and mark each start and each end.
2. Stuck: a silent worker loses its task, and a task that keeps failing goes to a person.
3. Repeated: the same id on every attempt makes a second run harmless.
4. Overtaken: tasks about one phone number wait for each other, and no one else does.
5. Too many: the phone number picks the partition, and each partition has one dispatcher.
6. Crowded out: turns and a cap hold back a flood, and free slots add workers.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Where the half second goes {#start-time}

The promise is {{start_target_ms}} for 99 tasks in 100. So add up the path at a slow moment, not an average one.

{{figure: start-budget}}

The push and the start record each have to be safe on two machines. Between them the dispatcher reads the task, and at the end it crosses to a worker whose question is open. That's {{start_ms}} in all. These are assumed sizes, so measure your own.

What's left over pays for one lost message that has to be sent again. It doesn't pay for a takeover, so tasks on a dead dispatcher's partitions miss the target.

### Free slots at the wrong dispatcher {#wrong-place}

A free slot is offered to one dispatcher at a time. If it were offered to two, both might send a task for it.

With thousands of slots to spare, every dispatcher has many open questions, so chance evens it out. When slots are scarce, the only free one may be offered where nothing waits.

{{figure: slot-offers@moved}}

Workers already send heartbeats to every dispatcher whose tasks they hold. Each reply carries that dispatcher's longest wait, and so does each answer to an open question. A worker then asks more often where the wait is longer. While it has slots to spare, it keeps a question open at every other one too, so it hears from them all.

### Urgent tasks and special machines {#urgent}

One of Larkspur's own customers wants a top-up during its flood. It's Larkspur's turn, but the top-up is at the end of Larkspur's line.

Let a producer mark a task as urgent, and give each producer two lines in place of one. A free slot goes to a producer first, by turns, and then to that producer's urgent line. So an urgent task passes only its own producer's tasks. Nobody gains by marking everything urgent.

One turn in ten still goes to the ordinary line, or it might never move. And a small part of the producer's cap is kept for urgent tasks, or long ordinary ones could hold all of it. An urgent task still waits for an earlier one with the same key.

What if some tasks need special machines, say ones with a graphics card? Then a worker's question names the kinds of task it can run. The dispatcher keeps its lines, its caps and its count of free slots for each kind of machine. The autoscaler watches each kind on its own.

### A carrier that can't ignore a repeat {#no-repeat-check}

Some carriers take no id, so a second call may add the credit again. Then we never make one by ourselves.

Before it calls, the worker has the dispatcher write "about to call" in the progress log, and waits until that's safe. The dispatcher does so only for the newest attempt. So only one worker gets to call.

From then on the task goes to nobody else, whether the worker was lost or its call got no answer. Only a clear no from the carrier allows another try.

{{figure: unsure}}

If the carrier lets us look a top-up up, we look. If it's there, the task is done. If it isn't, that proves nothing: the worker may be frozen, and call when it wakes. So the task is parked as unsure.

A person makes sure that the old worker is off, looks once more, and only then pushes it again. Ines waits longer, and we don't guess with money.

A till that pushed twice makes a repeat too. Both copies carry Ines's number, so they stand in one line at one dispatcher. Before it starts the second, it looks the id up, in its memory and in the status table. An id that has ended is skipped.

That works for the {{row_keep_days}} a row is kept, and tills stop pushing again long before. A person's push is marked, so it isn't skipped.

Carriers that do keep ids don't keep them for ever. {{max_tries}} of {{run_limit_min}} can take {{tries_min}}. The waits between them add at most {{retry_wait_s}}, and a hold while the carrier is down adds more. If the carrier may have forgotten the id by then, treat it like one that takes no id.

### One key with too many tasks {#busy-key}

A key runs one task at a time. If its tasks take {{avg_run_s}} each, it can't do more than one a second, however many workers we have.

Ask first if the key is too wide. A shop's id holds back tasks that have nothing to do with each other, where an order's id would do. If each new task replaces the last, such as a price, keep only the newest one waiting. Or give up order for that kind.

A partition can be busy too, because several large keys landed in it. Move it to a dispatcher of its own.

If {{partitions}} stop being enough, a new count sends Ines's number to another partition, while her older tasks wait in the old one. So stop adding to the old partitions, finish what they hold, and only then start the new ones. That's a pause for everyone, which is why we start with many.

### A carrier is down for an hour {#carrier-down}

A carrier stops answering. Each of its tasks uses up all its tries in a few minutes at most, and is parked. After an hour, the parked list holds millions.

So each dispatcher counts how many calls to each carrier fail. When most do, it stops handing out that carrier's tasks, and the tries stop too. This is a **circuit breaker**: a switch that stops calls to a service while most of them fail.

{{figure: carrier-hold}}

Every ten minutes it lets one task through as a test. When one works, it lets the rest back slowly, or the returning carrier falls over again. Other carriers' tasks go on all this time, since held tasks take no slot.

Ines won't stand there for an hour. So a producer can give a task a time to start by. Past it, a task that was never called ends as expired, and the till is told. Tamarind then gives Ines her money back. One that may have been called goes to a person instead.

### A takeover with a lot to read {#long-read}

Step 8's pause assumed that the oldest unfinished task is still on its first try. A task on its fifth try, or one that waited an hour in a flood or behind its key, holds the low-water mark much further back.

So each dispatcher saves a list of its unfinished tasks every few seconds, with its places in the two logs. A new owner loads the newest list, and reads on from those places. So it reads only a few seconds of both logs, however old the oldest task is.

The logs must still hold every unfinished task. We keep them for {{log_keep_days}} at most. At one day, a waiting task calls a person. At six days it's parked with its full text, so deleting old parts of the log can't lose it.

### Other ways {#other-ways}

**A database table.** Workers claim rows from it: each takes a row that's waiting, and locks it in the same step. One database takes {{db_writes}}, and each task needs three writes. So it's the right choice up to about three thousand tasks a second, and much simpler to run.

**A ready-made queue,** such as SQS. It has a timer on each message that works like our lease. Such queues also offer order by key and a list for failed messages. You give up the turns and the caps, or build them in front of it. For many teams that's a fair trade.

**Workers that read the log themselves.** Each owns some partitions and remembers one place in each. That's simple and fast while every task takes about the same time. But one slow task holds up all those behind it, the problem we started with.
