## The question {#question}

Design a blocking queue for threads inside one program. A thread is one line of work a program runs. Several threads run in the same program at the same time, and they share its memory. Two threads can each do half of a job and swap places in the middle.

A **producer** is a thread that puts items in, and a **consumer** is one that takes them out.

The queue holds a fixed number of items. A thread that puts into a full queue must block, that is stop and sleep, until there is room. A thread that takes from an empty queue must wait until an item comes. Every item comes out once, in the order it went in, and no waiting thread is left asleep when it could go on.

We'll follow one day in a small shop. Its order program runs four threads around one queue that holds two orders.

Pia and Paul read orders from the website and put them in. Cora and Cal take them out and pack them. An order is one word: tea, jam, rice, soap or milk.

{{figure: shelf}}

{{fig:shelf}} shows the shop's queue. Look at the two producers at the top, the two places in the middle and the two consumers at the bottom.

One morning Pia puts tea and jam, and the queue is full. Paul comes with rice, then Pia with soap, and both must wait.

Later the queue runs dry, and Cal and Cora wait. In the afternoon some calls carry a time limit, and at night the queue is closed.

Here's one problem to keep in mind. On real threads, a call isn't one step. A thread can be paused between any two lines of code, and another thread then runs. This mixing of two calls' steps is called an interleaving.

Cal's take looks at an empty queue and decides to wait. Before he has joined the line of waiting threads, Pia's put runs. Nobody is waiting, so tea goes into the queue. Then Cal joins the line.

{{figure: gap}}

Who wakes Cal in {{fig:gap}}, and who packs the tea? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How does a thread show up in a call, and what does a call that would block do? | Every call names its thread. A call that would block returns WAITING at once, and the queue remembers the thread. A bad request returns BAD, and nothing throws. |
| What can an item be? | A word of lower case letters and digits, never empty. Anything else is BAD, and so is an empty thread name. |
| What if the capacity is 0 or negative? | Treat it as 1. |
| When a place or an item appears, who goes first? | The thread that has waited longest on the other side. A waiting producer has its item stored; a waiting consumer is handed the item. |
| How do we find out who was woken, and who waits? | Ask woken. It lists each wake-up once, oldest first, as "cal got milk" or "paul stored", and then forgets them. waiting_threads names the waiting threads, oldest first, and size counts queued items only. |
| Can a thread that is waiting call again? | No. It gets BAD and nothing changes. Once it's woken it may call again. |
| Does a wait only ever end by being served? | Not for long. Expect other ways for a wait to end, added one at a time. |
| Should the class start real threads? | No. The test runner, the program that makes the tests' calls, makes one call at a time. Be ready to say what real threads would need. |

So we build a queue that puts and takes items in order, each once, never holding more than its capacity. A call that can't go on returns WAITING, and its thread waits in a line, a producer holding its item.

When a place or an item appears, the same call serves the oldest waiter on the other side and writes it down. Later, a wait also ends when its time runs out, when the program calls the thread off, or when the queue closes.

Two promises sit above the rest. After every call, nobody waits who could be served. And the same calls always give the same answers: time is a number the caller passes in, never a clock.

We leave out real threads that block, sleep or start inside the tested code; step 11 shows that version as code to read. We leave out items other than short words, Producer and Consumer classes, and code that runs when a thread is woken. Urgent items, a limit by size, a new capacity and several items in one take are in Go deeper.

## Step 1: Start with a queue that holds two {#one-shelf}

Pia puts tea, then jam. Cora must get tea first, then jam, each once, and the queue may never hold more than two. Nothing holds them yet.

> Think first: Pia has put tea and jam. Paul puts rice. What should the call do?

Pia and Paul are producers. Cora and Cal are consumers.

The tests call a class named BoundedQueue. It hands every call to a class named Channel, where all the work happens. Step 7 shows why there are two.

Channel holds the items in a double ended queue, a list you can add to at the back and take from at the front, both cheaply. It also holds the capacity, and a capacity below 1 counts as 1. So a queue of 0 holds one item, and a second put has no room.

put checks the thread's name and the item. If both are good and there is room, it adds the item at the back and returns OK. take returns the item at the front. A bad name or a bad item returns BAD, and nothing changes.

{{figure: shelf-ends}}

{{fig:shelf-ends}} follows the morning. Pia puts tea: OK, and the queue holds tea. Pia puts jam: OK, and it holds tea, jam.

Pia puts Tea, with a capital T, and gets BAD. A put with an empty name gets BAD too, and neither changes the queue.

This is a **bounded buffer**: a store with a fixed number of places, shared by threads that fill it and threads that empty it.

Then Paul puts rice, and there is no third place. Refusing rice with an error, and letting Paul try later, breaks. Paul's thread must wait for a place, not be turned away, and trying again in a loop is waiting with extra steps.

{{figure: map@one-shelf}}

The cost: nothing yet. A double ended queue adds and takes in constant time: about the same work however many items are queued.

Paul's put has no room, and it can't block: the tests make one call at a time.

## Step 2: Say WAITING, and remember who waits {#wait-in-line}

Paul puts rice on a full queue. A real thread would block in that call. Ours can't, because the runner makes one call at a time, so a blocked put would stop Cora's take from ever running.

> Think first: The queue is full and Paul puts rice. Where should the rice be while Paul waits?

Looping inside put until a place frees breaks for the same reason. The runner waits for put to return before it makes Cora's take, so the loop never ends.

So a wait is state, not a block. The call returns WAITING at once. The queue keeps a record of the thread, a Waiter, with its name and the item it holds. That record goes at the back of a line of waiters, a WaitList.

Code is shown in Java and Python, named the Java way here. Python uses snake case, such as waiting_threads.

{{code: WaitList.add}}

{{figure: full-put}}

Adding rice to the queue anyway, and telling Paul to wait, breaks, as the first row of {{fig:full-put}} shows. The queue would hold three of two places. And Cora's takes could hand out rice while Paul is still told he's waiting.

So rice stays with Paul, outside the queue, because there is no place for it yet. Pia then puts soap, and she waits too, behind Paul.

A thread that is blocked can't make another call. So a waiting thread that calls put or take gets BAD, and nothing changes. That keeps each thread in a line at most once. The line can say whether it holds a thread:

{{code: WaitList.has}}

{{code: Channel.isWaiting}}

After the two puts, waiting_threads says paul, pia, and the size is still 2: a producer's item doesn't count until it is queued. Then Paul puts milk while he waits, and gets BAD.

{{figure: map@wait-in-line}}

The cost: one small record for each waiting thread.

Two producers wait. When Cora takes, one place frees up. Who gets it?

## Step 3: Store the oldest producer's item when a place frees {#free-place}

Cora takes tea, and one place frees up. Paul has waited longest and Pia is behind him. Nothing yet moves either item in, so the place stays empty while both wait.

> Think first: Cora takes tea while Paul and then Pia wait. What should that one take change?

| Option | Verdict |
|---|---|
| Wake every waiting producer, and let them all put again | Breaks: the one who waited longest can lose the place |
| Wake only the oldest, and let it call put again | Works at a cost: the place stays free until Paul calls, and any put that lands first takes it |
| Store the oldest producer's item inside the take | Our pick |

{{figure: wake-all}}

{{fig:wake-all}} tries the first. Cora takes tea, and both producers are woken. If Pia's call comes first, her soap is OK, and Paul's rice gets WAITING again. The queue is jam, soap, and the thread that waited longest is still waiting.

The line is already oldest first, so give it poll, which hands out the oldest waiter, or nothing.

{{code: WaitList.poll}}

A take now does two things. It removes the front item. Then, because that freed a place, it asks the producers' line for its oldest waiter, and puts that waiter's item at the back. Paul isn't asked to come back and try: his rice is stored inside Cora's call.

{{figure: take-step}}

{{fig:take-step}} follows that take a move at a time. Cora gets tea. The queue is jam, rice, and only Pia waits. Cora takes again and gets jam, and Pia's soap goes in: the queue is rice, soap, and nobody waits.

Giving Cora the rice instead of the front item breaks the order: items come out as they went in, so she gets tea and rice waits behind jam.

Serving waiters in the order they came is called **fairness**. Here it is first come, first served, on each side.

{{figure: map@free-place}}

The cost: both references take the oldest from the front of a plain list, `remove(0)` in Java and `pop(0)` in Python. Removing the front of a plain list shifts every waiter behind it, so the work grows with the length of the line. Finding a thread is a scan, looking at each waiter in turn. Both stay small for one program's threads.

Cora's take returned tea. Nothing has told Paul that his rice went in.

## Step 4: Write each wake-up down {#wake-log}

Paul's put said WAITING long ago. A real thread would now return from that put. Ours already returned, and Cora's take can only answer Cora: it returns tea.

> Think first: Paul's rice has just gone in during Cora's take. How does anyone find out?

Returning "tea, paul stored" from the take breaks. A take answers its caller with an item, and Cora's answer would carry news about another thread.

Calling a function that Paul handed over when he started to wait works at a cost. It runs someone else's code in the middle of Cora's take, while the queue is half changed, and we were told no code runs on a wake-up.

So a wake-up is a line in a small log, the WakeLog, written where the wake-up happens. The take writes "paul stored" when it stores his rice. woken returns every line written since it was last asked, oldest first, and then forgets them.

{{code: WakeLog}}

drain hands out a copy of the lines and empties the log.

{{figure: log-lines}}

In {{fig:log-lines}}, Cora takes tea, and woken says paul stored. Cora takes jam, and woken says pia stored. Asked again, woken returns an empty list.

{{figure: map@wake-log}}

The cost: the log grows until someone reads it. Reading empties it.

Producers are served. The queue now runs dry, and Cal wants to take.

## Step 5: Hand an item straight to a waiting consumer {#hand-over}

Cora takes rice and soap, and the queue is empty. Cal takes, and then Cora: both get WAITING. Then Paul puts milk. If it goes into the queue, Cal still waits beside it.

> Think first: Cal waits on an empty queue and Paul puts milk. Where should the milk go, and what is the size after?

Consumers wait too, so they need a line.

| Option | Verdict |
|---|---|
| One line for every waiting thread, producers and consumers | Works at a cost: every call must ask what kind of thread is waiting, and each waiter must say which kind it is |
| A line for each side, the same class twice | Our pick |

So Channel gets a second WaitList, consumers, beside producers. A consumer's Waiter holds no item.

Now a put first asks the consumers' line for its oldest consumer. If there is one, the item goes straight to it and never enters the queue, so the size doesn't change. The log gets "cal got milk". Only when no consumer waits does put look for room.

{{figure: handover}}

Adding milk to the queue and then waking Cal, so that he takes it, breaks. Say only Cal waits. If Cora's take lands first, she gets the milk, and Cal's take finds an empty queue: WAITING again. {{fig:handover}} shows both.

This is a **direct handoff**: the item passes from one thread to another without being stored.

So in our day, Paul's put of milk returns OK. woken says cal got milk, the size is 0, and waiting_threads says cora.

{{figure: map@hand-over}}

The cost: a second list. Both sides share the same small class.

Every call so far was right by hand. Nothing in the code says what right is.

## Step 6: Check that nobody waits who could be served {#nobody-stuck}

A waiting thread must never be left asleep while it could go on. A test can't see a thread asleep. It can only ask the queue.

> Think first: What must be true after every call, and which class can check it?

So write the promise down as a method, consistent, that the tests call after every step. It is true when three things hold: the size is not above the capacity, no consumer waits while an item is queued, and no producer waits while there is room.

{{code: Channel.consistent}}

Its last check, about a closed queue, comes in step 10.

A rule that must hold after every call is an **invariant**. This one is what "nobody stuck" means, in code.

{{figure: three-states}}

Read the three rows of {{fig:three-states}} from top to bottom: empty, part full, full. An empty queue may have consumers waiting, a full one producers, and a part full one nobody.

With a capacity of at least 1, empty and full can't both hold. So at most one line ever has waiters. That is why a capacity below 1 counts as 1.

Only a class that sees the items and both lines can answer consistent. So all three live in Channel, and every call that changes any of them is one of its methods.

{{figure: two-owners}}

An Items class and a Waiting class, with the queue calling both, breaks. A take must change both together, and nothing makes it. If it forgets the producers, rice waits beside a free place, as {{fig:two-owners}} shows, and no class can see both to notice.

After every call of the morning, consistent says true.

{{figure: map@nobody-stuck}}

The cost: reading both lines and the size. The method changes nothing.

Every wait ends only when the waiter is served. Cal's packer can't wait forever.

## Step 7: Let a timed call carry its deadline {#deadline}

Cal's packer wants to give up if nothing comes in time. take_timed and put_timed carry the time now and a timeout, as whole numbers.

> Think first: A put_timed on a full queue has a timeout of 0. What should it return, and should the thread wait?

A timed call is the same rule with two numbers added. If it can finish at once, it does, and the timeout makes no difference. If it can't, a timeout of 0 or less returns TIMEOUT, and nobody waits. Otherwise the Waiter gets a deadline: the time now plus the timeout.

Reading the clock inside the queue breaks. The same calls would give different answers on two runs, and a test could no longer have one right answer.

Letting a timeout of 0 wait, and give up at the next clock call, breaks too. The thread would say WAITING and sit in the line, and it was asked not to wait at all.

So Channel keeps one put and one take, each gaining two arguments, now and timeout. And the class the tests call, BoundedQueue, joins the map. Its plain put passes a timeout that means "no limit", FOREVER.

{{code: BoundedQueue.put}}

{{code: BoundedQueue.putTimed}}

That is all BoundedQueue does. It's a **facade**: one small front class that passes each call on, so the classes behind it can change. take, size and the rest pass on the same way.

The deadline is worked out in one place. FOREVER becomes NO_DEADLINE, -1. A real deadline is never negative, so -1 means none, and a plain waiter never times out.

{{code: Channel.deadline}}

{{figure: timeline}}

{{fig:timeline}} follows an afternoon, with tea and jam in the queue. Paul's put_timed of rice at 20 with a timeout of 0 returns TIMEOUT, and nobody waits.

The same call with a timeout of 8 returns WAITING, due at 20 + 8 = 28. Pia's put_timed of soap at 22 with a timeout of 5 returns WAITING, due at 22 + 5 = 27.

On an empty queue, Pia's put_timed of tea with a timeout of 0 returns OK. It could finish at once.

{{figure: map@deadline}}

The cost: one more field on each waiter. A plain waiter has none to check.

Paul's deadline is 28. Nothing yet takes him out of the line when 28 comes.

## Step 8: Let the caller move the clock {#clock}

Paul waits until 28, Pia until 27. The caller says it's 28. Both are due in the same call. Whose name comes first, and what happens to rice and soap?

> Think first: Paul is due at 28 and Pia at 27, and the clock jumps to 28. What does advance return?

advance(now) is the caller's clock. It removes every waiter whose deadline is at or before now, and returns their names in the order they started to wait.

| Option | Verdict |
|---|---|
| Keep waiters sorted by deadline, soonest first | Breaks: the names come back Pia, Paul, but we were asked for the order they started to wait; and the line for a place would no longer be oldest first |
| Walk each line in the order it already has | Our pick: one pass over each line, and the order is the one asked for |

So each line walks its waiters in order and splits them into those whose time is up and the rest.

{{code: WaitList.expire}}

{{code: Channel.expire}}

A producer that gives up loses its item. Nobody was served, so nothing goes in the log.

Here is the whole Waiter. Besides its name, its item and its deadline, it carries seq, an arrival ticket from one counter in Channel.

{{code: Waiter}}

Only one line ever holds waiters, so each list is already in arrival order. The ticket sorts the names where both lines are read together: waiting_threads, advance and close. It is a safety net: if both lines ever held waiters, the tickets would still put the names in arrival order. It changes no tested answer.

{{figure: due}}

{{fig:due}} puts the clock calls over the two waits. advance(26) removes nobody. advance(28) removes paul, then pia, though Pia's deadline is earlier. The size is still 2, and woken returns an empty list.

On a quieter day, Cal waits on an empty queue from 10, due at 15. advance(14) removes nobody, and advance(15) removes Cal: at or before counts.

A thread whose time has passed keeps waiting until advance is called. Until then, a take can still serve it. Saying a thread leaves the line by itself, the moment its deadline passes, breaks: in our model nothing runs between calls.

Say Paul waits on a full queue, due at 38. The clock may be past 38, but nobody called advance, and a plain take has no clock. The next call is Cora's take: tea, and woken says paul stored. Then advance(40) removes nobody.

{{figure: map@clock}}

The cost: each clock call scans every waiter.

A thread can leave the line by being served or by time. Its owner can't take it out.

## Step 9: Take one thread out of the line {#interrupt}

A third producer thread, Dan, waits with milk behind Paul and Pia. Another part of the program decides Pia must stop waiting, say because its user closed the page. She waits in the middle of the line with soap, behind Paul, and only a place or the clock could move her.

> Think first: Pia is in the middle of the line with soap, due at 15. She is interrupted. What changes, and what doesn't?

An **interrupt** is a request from outside for a waiting thread to stop waiting. interrupt(thread) looks in the producers' line, then the consumers', and removes the thread. It returns true if it found one.

{{code: WaitList.remove}}

{{code: Channel.interrupt}}

A producer's item goes with it, and so does its deadline. The others keep their order, and queued items are never touched. Nothing goes in the log, since nobody was served. The thread may call again, and if it waits, it goes to the back.

{{figure: line-out}}

Here's the scene in {{fig:line-out}}. The queue holds tea and jam. Paul waits with rice, Pia with soap from a put_timed at 10 with a timeout of 5, and Dan with milk. interrupt(pia) returns true. Asked again, it returns false.

advance(20) removes nobody, because Pia's deadline went with her. Cora takes tea, and woken says paul stored. Cora takes jam, and woken says dan stored.

Pia puts soap again: WAITING. Paul and Dan are stored, so the queue is full and she waits alone, at the back of a line that is empty. Cora isn't waiting, so interrupt(cora) returns false.

Marking Pia as cancelled, and skipping her when her turn comes, breaks. She would still be in waiting_threads, and advance(20) would still return her name. Putting her soap in the queue as she leaves breaks too: there is no place for it, and the queue would hold three of two.

{{figure: map@interrupt}}

The cost: finding the thread is a scan of both lines.

Each thread can stop waiting. The website itself is about to stop for the night.

## Step 10: Close the queue, and wake everyone {#close}

At night the website stops. The queue holds tea and jam, Paul waits with rice, and nobody will ever put again.

> Think first: The queue is closed with tea and jam in it and Paul waiting. What do Cora's next three takes return?

Channel gets a closed flag, and close sets it. close also wakes every waiting thread, oldest first. A consumer's line says "cal closed". A producer's says "paul refused", and its item is dropped. Closing twice does nothing.

{{code: Channel.close}}

drain hands out a line's waiters and empties it, like the log's drain.

{{code: WaitList.drain}}

put checks the flag right after the BAD checks, so a bad request is still BAD. But take checks it only when the queue is empty, so it still gives out what was accepted.

Channel is finished now, so here are put and take whole. put: BAD, CLOSED, the handover or the room, the wait. take: BAD, the front item, CLOSED, the wait.

{{code: Channel.put}}

{{code: Channel.take}}

consistent's last check now reads: a closed queue has nobody waiting.

{{figure: closing}}

{{fig:closing}} follows the night. close wakes paul refused. Pia's put of soap returns CLOSED, and her put of Soap returns BAD. Cora's takes return tea, then jam, then CLOSED, and Cal's take returns CLOSED.

On another night, Cal waits on an empty queue, and so does Cora, from a take_timed due at 15. close gives cal closed, cora closed. A later advance(100) finds nobody to remove.

Letting work already accepted finish, while refusing new work, is a **graceful shutdown**.

Letting close only refuse new puts breaks. Threads already waiting are never woken, and Cal and Cora would wait forever. Letting close empty the queue breaks too: tea and jam were accepted with OK, and each must come out once.

{{figure: map@close}}

The cost: one flag, read once in each call.

Every rule holds when calls come one at a time. On real threads they don't.

## Step 11: Run it on real threads without losing a wake-up {#real-threads}

This is the problem from the start. On real threads, Cal's take looks at an empty queue and decides to wait. Before he joins the line, Pia's put runs whole: nobody waits, so tea goes in. Then Cal joins the line.

> Think first: Cal has seen an empty queue and not yet joined the line when Pia's put runs. What happens to Cal, and to the tea?

No test can make this interleaving happen, since every public call is one step. The values here come from splitting one call into its look and its change, and running Pia's put in between.

{{figure: gap-race}}

{{fig:gap-race}} shows the result. Read the steps from top to bottom: Cal's look, Pia's put, Cal's join. The queue holds tea, size 1, and Cal waits beside it: consistent says false.

Nobody wakes him until another order comes. When Paul puts jam, woken says cal got jam, so Cal gets jam ahead of the queued tea.

That is a **lost wakeup**: a thread goes to sleep just after the event that should have woken it.

The same gap lets two producers break the capacity. The queue holds tea (1 of 2 places). Pia and Paul both see one free place and both add, so the queue holds 3 items in 2 places, and consistent says false.

In our model it can't happen, because one call both looks and joins the line. Real threads need the same.

A lock is something only one thread can hold at a time. A thread that wants it while another holds it waits. If every method of Channel, readers too, takes the lock first and frees it last, one call can never be paused in the middle by another. So a look and the change after it become one step.

The reference has no lock. The runner makes one call at a time, so a lock would never be held by anyone else and would test nothing.

> Know first: A condition variable is a place where threads sleep until something becomes true. A thread that calls wait lets go of the lock and sleeps, as one step. Another thread calls signal, which wakes one sleeper, and the sleeper takes the lock back before it goes on.

| Option | Verdict |
|---|---|
| A lock around each check, and sleep after letting go | Breaks: Pia's put lands between the letting go and the sleep, and Cal sleeps with tea in the queue |
| Sleep while holding the lock | Breaks: Pia can never get the lock to put, so Cal sleeps forever, and Pia waits forever |
| One lock, and a condition for each side whose wait lets go of the lock | Our pick |

One condition for each side, on the same lock. "Not empty" is where takers sleep, and "not full" is where putters sleep. A put signals "not empty", and a take signals "not full". A woken thread takes the lock back and checks again, in a loop.

```java
private final ReentrantLock lock = new ReentrantLock();
private final Condition notEmpty = lock.newCondition();
private final Condition notFull = lock.newCondition();

void put(String item) throws InterruptedException {
    lock.lock();
    try {
        while (items.size() == capacity) {
            notFull.await();
        }
        items.addLast(item);
        notEmpty.signal();
    } finally {
        lock.unlock();
    }
}

String take() throws InterruptedException {
    lock.lock();
    try {
        while (items.isEmpty()) {
            notEmpty.await();
        }
        String item = items.pollFirst();
        notFull.signal();
        return item;
    } finally {
        lock.unlock();
    }
}
```

```python
def __init__(self, capacity):
    self.capacity = max(1, capacity)
    self.items = deque()
    self.lock = threading.Lock()
    self.not_empty = threading.Condition(self.lock)
    self.not_full = threading.Condition(self.lock)

def put(self, item):
    with self.lock:
        while len(self.items) == self.capacity:
            self.not_full.wait()
        self.items.append(item)
        self.not_empty.notify()

def take(self):
    with self.lock:
        while not self.items:
            self.not_empty.wait()
        item = self.items.popleft()
        self.not_full.notify()
        return item
```

{{figure: gap-locked}}

{{fig:gap-locked}} runs the same two calls with the lock. Cal takes it, sees an empty queue, and waits on "not empty", which lets go. Pia's put takes the lock, adds tea and signals. Cal wakes, takes the lock back, checks again, finds tea and takes it.

Checking once with if, then waiting, breaks. Say Pia's put signals, and then Cora's take gets the lock first and takes the tea. Cal wakes, takes the lock, and an if does not look again, so he takes from an empty queue. A while looks again and waits.

"Python runs one thread at a time, so it can't happen" is wrong too. Python can switch threads between any two steps, and the gap between the look and the wait is enough.

{{figure: map@real-threads}}

In the map, Channel's note reads "real: a lock, two conditions". That is the code above; the reference keeps no lock field.

The cost: calls to one queue take turns. And the first come, first served order can break, as the next paragraph shows.

In practice a signal wakes the thread that has waited longest on that condition, though the language does not promise it. But a thread that just arrived can take the lock and the item before the woken one gets it back. That is **barging**: a newcomer taking the item first. *Keep the order on real threads*, in Go deeper, says how to stop it.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. BoundedQueue passes every call to Channel. Channel holds the items, the two lines and the log, and every rule that changes them, so they can never disagree. A WaitList holds Waiters oldest first, and the WakeLog holds the wake-ups until a test reads them.

Here's Paul's rice on a full queue, then Cora's take, through every class.

{{figure: put-take}}

Each class has one job.

## In the interview {#interview}

Write only the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: threads as names, WAITING, BAD, who goes first |
| 14 | Steps 1 to 4: the queue, the line, serving the oldest, the log |
| 8 | Steps 5 and 6: the handover, and what must always hold |
| 8 | Steps 7 and 8: deadlines and the caller's clock |
| 5 | Steps 9 and 10: taking one out, and closing |
| 5 | Step 11: real threads, one lock and two conditions |

Say early why a wait is a place in a line and not a block. Write Channel.put, Channel.take and consistent in full, where people slip, and name the rest.

If time runs short, speak the timed calls instead of writing them, but keep step 11. Expect a push or two from Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

Each call of the shop's day broke the design once.

1. Pia's tea and jam: a double ended queue with a capacity.
2. Paul's rice on a full queue: WAITING, and a Waiter in a line.
3. Cora's take: the oldest producer's item is stored in the same call.
4. Paul's stored rice: a line in the log, read once.
5. Paul's milk with Cal waiting: handed straight over, the size unchanged.
6. After every call: consistent, so nobody waits who could be served.
7. Cal's time limit: a deadline on the Waiter, and a front that passes calls on.
8. The caller's clock: advance removes the late, in arrival order.
9. Pia called off: removed from the line, her item dropped.
10. The night: close wakes everyone, and the queue drains.
11. Real threads: one lock, and a wait that lets go of it.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Urgent orders first {#urgent-first}

"Some orders are urgent and should come out first. What changes?"

{{figure: twist-priority}}

The store of items is the replaced part. Channel's double ended queue becomes a part with three jobs: add, remove the front, and count. A PriorityStore does them in order of urgency, then arrival, so two urgent orders still come out in the order they went in.

Waiter gains the urgency of its item, and BoundedQueue a put that says how urgent. Both lines, the log and every waiting rule stay. A waiting producer keeps its place in line; only the order out changes.

### A limit on the total size {#by-size}

"The limit should be the total size of the items, not their number. What changes?"

{{figure: twist-byte-capacity}}

"Is there room" becomes a question that a Limit part answers, given the item, and consistent asks it too. One take can now free room for several waiting producers, so the take serves in a loop while the oldest one fits.

A big item at the front of the line blocks smaller ones behind it. Strict order keeps first come, first served, so let it block, and say so. An item bigger than the whole limit could never fit, so it is BAD. WaitList, Waiter and the log stay.

### Raise the capacity while producers wait {#new-capacity}

"The capacity can be raised while producers are waiting. What happens to them?"

{{figure: twist-resize}}

Channel's capacity can change, and a setter raises it. Raising makes room, so the setter serves the oldest producers, one for each new place, and writes "stored" for each. BoundedQueue gains one call.

Lowering never drops queued items. So after lowering, the size may be above the capacity, and consistent's first check no longer holds; its room check still does. A take then stores a waiting producer only when the size is below the capacity again: the rule is "if there is room", not "a place was freed". WaitList, Waiter and the log stay.

### Take up to ten in one call {#many-at-once}

"A consumer wants to take up to ten items in one call. How do you add it?"

{{figure: twist-batch-take}}

Channel gains a method that runs the one-item take step up to ten times, and stops when the queue is empty. Each freed place serves the next producer in order, so a producer's item stored early can come out in the same call. The thread waits only if it got nothing. BoundedQueue gains a call that returns a list.

It is one call, so nobody sees it half done; on real threads, it runs under the one lock.

### Keep the order on real threads {#fair-order}

The tests keep first come, first served. Step 11's version with two conditions doesn't quite.

{{figure: fair}}

In {{fig:fair}}, Cal waits on an empty queue. Paul puts milk and signals, which wakes Cal, the longest waiter.

But before Cal gets the lock back, Cora arrives and takes the lock, and the milk. Cal finds an empty queue and waits again. That is barging.

To keep the order, each waiter gets its own record, as our Waiter is, and a wake-up of its own. Paul's put, under the lock, writes the milk into Cal's record: the handover of step 5. Cora finds an empty queue and joins the line. Cal wakes with his milk already in hand.

A timeout or an interrupt then removes that waiter's record under the lock. In Java, an interrupt throws out of await, and the code that catches it removes the record.

Before removing it, the waiter must check, under the lock, whether its record already holds an item. If so, the waiter takes and returns that item, since removing the record would lose it. The reference's lines are this same logic, made visible.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Write a file for each job, in Java and Python: the front, the channel, and the waiting parts. Python keeps Waiter, WaitList and WakeLog in `waiting.py`, Channel in `channel.py`, and the class the tests call in `solution.py`.

{{timeplan}}

Get put, take and both lines right first, then time limits, taking one out, and closing. Write a demo: three puts into a queue of two, so one waits, then a take, then the woken line.

Expect "where does a thread wait?" (step 2), "why no Producer class?" (step 1: a producer is a name on a call) and "where does the lock go?" (step 11).

### In an implementation round {#stage-by-stage}

The work comes in four stages, each adding to the last.

Put, take and waiting is steps 1 to 6. Its tests that catch people are a waiting thread calling again, a capacity of 0, and the handover leaving the size alone.

Timeouts is steps 7 and 8: a deadline met exactly, two due together, and a thread served after its deadline because nobody called advance. Interrupts is step 9: interrupting twice. Closing is step 10: BAD on a closed queue, closing twice, and a timed waiter woken by close.
