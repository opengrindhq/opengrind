## The question {#question}

Design a pool of workers for a web server. The server hands it short tasks, and the workers run them in the background. Each task runs once, a task that fails must not take its worker with it, and the pool can be stopped cleanly.

{{figure: evening}}

We'll follow eight seconds of one evening on a photo site. Its pool has two workers, W-1 and W-2.

Lena uploads a photo, and the site hands the pool four tasks. Then Omar signs in, which adds a fifth.

| Task | What it does | Its id | Comes at second | Takes |
|---|---|---|---|---|
| shrink | makes a small copy of Lena's photo | T-1 | 0 | 5 seconds |
| scan | checks that the file is safe | T-2 | 1 | 3 seconds |
| tag | works out what's in the picture | T-3 | 2 | 2 seconds |
| feed | shows the photo to her followers | T-4 | 3 | 1 second |
| signin | emails Omar a code | T-5 | 3 | 1 second |

W-1 takes shrink and W-2 takes scan. The other three wait in one line, as {{fig:evening}} shows.

Keep one problem in mind. At second 6 both workers finish at the same moment, and one task is left in the line: signin. On a real server the two workers run side by side, so both reach for it at once.

{{figure: last-task}}

How many codes does Omar get? Step 10 answers it.

## What we're building {#scope}

One word first. A **thread** is a line of work inside a program that runs at the same time as the others. On a real server, each worker is one.

Ask these before you draw a class.

| You ask | They say |
|---|---|
| How many workers are there, and can that number change? | As many as the constructor says, named W-1, W-2 and so on. Fewer than one gives one. The number stays fixed for now. |
| What is a task here, and do real threads run it? | No threads in the tests. A task is a name and a cost in time units. Time is a whole number given on each call, and calls come in time order. Be ready to show what breaks with real threads. |
| What does a caller get back? The task's result? | Only an id, for now. With it they can ask where the task is. A task with no name, or a cost below 1, is refused: an empty id, no number used up, nothing changed. |
| Which worker gets a task, and what if none is free? | The lowest-numbered idle one. Otherwise the task waits in one shared line, first come, first served. A worker takes the next one at the moment its own task ends. |
| What if two tasks end at the same moment? | The lower-numbered worker ends first, and takes its next task before the other one ends. |
| What happens when a task throws? Is it tried again? | It runs its whole cost and then counts as failed. Its worker carries on. It's never tried again. |
| What does stopping mean for running tasks, waiting tasks and new ones? | Both ways to stop refuse new tasks and let running ones finish. One also runs what is waiting, and the other drops it. |
| Will waiting tasks always go first come, first served? | Expect a second order, by priority, switched while tasks wait. |

So the pool answers at once with an id, and runs every accepted task unless it's dropped at a stop. Two promises sit above the rest. No accepted task ever runs twice. And the same calls always give the same workers, times and order, ties included.

We leave out results, trying again, cancelling, a pool that changes size and a limit on the line. Go deeper adds each. Nothing is saved to disk, so a restart loses what is in memory.

## Step 1: Hand the task to a worker {#one-worker}

Lena uploads a photo and stares at a spinner for 5 seconds. The site makes the small copy first, and answers her after that.

{{figure: reply@first}}

> Think first: Lena only needs to hear that her photo arrived. What must the site hold on to so the rest can happen later?

So answer her at once, and let someone else do the work.

{{figure: reply}}

To hand work over, it must be a thing we can hold. So the first class is Task. For now it has an id, a name, a cost, a status and the name of its worker. The second class is Worker, with a name and the one task it's running.

{{code: Worker}}

One Task class is enough, since the pool treats shrink and signin the same way.

Nobody waits for the task, so the reply can't carry a result. It carries the id, T-1, and the page can ask later whether that task is queued, running or done.

In the code we test, no thread runs. A worker is an object, a task's cost is a number, and each call says what time it is.

The price: Lena hears "we have it" before the work is done, so if it goes wrong later, the reply has already gone. And the task lives in memory, so a crash loses it.

W-1 is now busy for 5 seconds, and more photos arrive before it's free.

## Step 2: Keep a fixed number of workers {#fixed-workers}

A football match ends, and hundreds of photos arrive in a minute. With a new thread for each task, hundreds run at once on a machine that can really run only a few.

{{figure: crowd@each}}

They take turns, and each holds memory even while it waits. So every photo gets slower.

> Think first: Hundreds of photos arrive in a minute. How many threads should be running, and who decides?

| Option | Verdict |
|---|---|
| One worker for everything | Works at a cost: one slow task holds up every other one |
| A new thread for every task | Breaks: fine on a quiet day, but in a rush nothing limits how many run, and the machine can run out of memory |
| A fixed set of workers, used again | Our pick |

Decide how many threads the machine can afford, and make them once. That's a **thread pool**: a fixed set of workers that are used again and again.

{{figure: crowd}}

A class must own the workers, and that's Pool. It makes W-1 and W-2 when it's built, and keeps every task by its id. A new task goes to the lowest-numbered idle worker. So shrink goes to W-1 at second 0, and scan to W-2 at second 1.

Callers use one thin class, ThreadPool. It passes each call to Pool, so the parts behind it can change without the callers noticing.

{{code: ThreadPool.submit}}

The last two values it passes, 0 and false, are a priority and a mark for a task that will fail. Steps 9 and 6 use them.

Go deeper says how to pick the number of workers.

At second 2 tag arrives, and both workers are busy.

## Step 3: Let all the workers share one line {#one-line}

For this step and the next, suppose only the first three tasks have come. Say each worker has a line of its own, and tag goes to W-1's. It sits behind shrink until second 5, while W-2 is free from second 4 with nothing to do.

{{figure: lines@each}}

> Think first: Both workers are busy and tag has just arrived. When should we decide which worker runs it?

We dealt the task too early. Nobody knows yet which worker will be free first. Giving it to the worker with the fewest tasks doesn't help, since both have one, and a count says nothing about how long they take.

So don't choose a worker until one is free. Put the task in one shared line, a queue, where the first to come is the first served. A worker that becomes free takes the task at the front.

{{figure: lines}}

In {{fig:lines}}, tag now runs from second 4 to 6. With a line for each worker, it ran from 5 to 7.

The line gets a class of its own, TaskQueue. It keeps the waiting tasks in the order they came, and does nothing else.

{{code: TaskQueue.add}}

This shape is the **producer-consumer pattern**: one side adds work, the other side takes it, and they meet only at the queue.

Taking a task removes it from the queue. So while one take happens at a time, as in our code, no two workers get the same task. Step 10 shows what happens otherwise.

{{figure: life@run}}

The line has no limit yet. If tasks come faster than they end, it grows. Go deeper gives it one.

W-2 is free at second 4. But our pool has no clock of its own. Suppose the next call to it comes only at second 8.

## Step 4: Start the next task when the last one ended {#end-moment}

At second 8 the pool is told the time, by a call named `advance`. It sees that scan has ended, and starts tag now, at 8. So tag would end at 10. A real worker would have finished it at 6.

{{figure: late-call@noticed}}

> Think first: scan ended at second 4, and the next call comes at 8. At what time does tag start, and how does the pool know?

A real worker runs a loop: finish a task, take the next, at that very moment. Our workers are objects with no loop. So the pool must work out what they would have done.

Each running task already tells us. It started at some time and it has a cost, so write down when it ends: `finishAt`. For scan that's 1 + 3 = 4. When the pool notices, however late, W-2 takes tag at 4, the moment scan ended.

{{figure: late-call}}

The time on the call says only how far to look. Reading the computer's clock instead would give different answers on a slow day, and no test could say which one is right.

Handing out tasks is one method, `dispatch`. It gives each idle worker, in order, the next task, starting at the moment it's told.

{{code: Pool.dispatch}}

It also passes a rule, `policy`, to the queue. Until step 9 that rule always means the first in line.

Every call that carries a time, `submit` too, first lets the pool catch up to that time, and then does its own work. For the three tasks, one call at second 8 leaves all of them done and both workers idle.

The pool is only as fresh as the last time it was given. A question such as `status` carries no time, so it reports the pool as of the last call that did.

With three tasks waiting, one late call has many endings to go through, and their order matters.

## Step 5: Go through the endings one at a time {#one-ending}

Now all five tasks are in. feed and signin joined the line at second 3, and the next call is at 8. Say the pool goes through the workers in turn, W-1 first. shrink has ended, so W-1 takes tag.

But W-2 was free a second earlier, and tag was next. Everything after that shifts, and Omar's code is out at 8, not 7.

{{figure: replay@turn}}

> Think first: One call at second 8, two workers, three tasks waiting. Which ending do you handle first, and what do you do before the next?

Which worker takes which task depends on who was free first. So replay the evening in the order it happened.

1. Find the running task with the earliest end, no later than the time of the call.
2. End it, and note it in the finished list.
3. Give its worker the next waiting task, starting at that end.
4. Look again from the beginning, and stop when nothing more has ended.

{{figure: endings}}

{{fig:endings}} follows that call. At second 6 two tasks end together, and W-1 goes first, because it has the lower number. It ends feed and takes signin before W-2 ends tag. Then W-2 finds nobody waiting.

The tasks end in the order T-2, T-1, T-4, T-3, T-5.

Looking again matters most. signin starts at 6 and ends at 7, both inside the one call. If we ended everything first and only then handed out tasks, signin would still be unfinished at 8.

{{figure: replay}}

Each ending looks at every worker again to find the earliest. That's nothing for a handful. With thousands, keep the running tasks in a heap, a store that always has its smallest item on top. Order it by end and then by worker number, or ties would come out differently. And keep the idle workers aside, lowest number first.

Every task so far ended well. But Lena's file is damaged, and scan is about to throw.

## Step 6: Keep the worker when its task throws {#a-task-throws}

scan throws an error at second 4. On a real thread, an error that nobody catches ends the thread. W-2 is gone. The pool goes on with one worker, and after the next bad file it has none.

{{figure: thrown@uncaught}}

> Think first: scan throws on worker W-2. What should be different afterwards, for the task and for the worker?

The error belongs to the task, not to the worker. So catch it right where the worker runs the task, write it down on the task, and carry on.

{{figure: thrown}}

You could let the worker die and start a new one. But the pool must then notice every death.

For our pool, throwing is a second way for a task to end. The next task starts at that moment, as always. Only the status differs.

{{figure: life@failed}}

The pool now keeps two lists. `finished` has every task that ended, in order. `failed` has only the ones that threw.

In the tests nothing really throws. A task carries a mark, `fails`, which says how it will end. Here's the loop from step 5, with that mark read twice.

{{code: Pool.advance}}

Run the evening again with scan failing. Every time, every worker and the order of the endings stay the same. Only T-2 is in the failed list.

We don't put scan back in the line. We were told that a task runs once, and a damaged file would fail every time.

The danger is that a caught error is a quiet one. If nobody reads the failed list, nobody learns that Lena's file was never checked.

The pool now runs for ever. But a new version of the site is ready, and this server has to restart.

## Step 7: Stop taking tasks, and finish the rest {#stop-taking}

The server must restart at second 3. If we just switch it off, Lena's photo has no small copy, and Omar waits for a code that never comes.

> Think first: Two tasks are running, three are waiting, and the server must restart. What should each of them see, and the next one to arrive?

Stopping has two parts: close the door, then let the work inside run out. Closing the door is one flag, `stopped`.

{{code: Pool.shutdown}}

From then on, `submit` gives back nothing, and ThreadPool turns that into an empty id.

{{code: Pool.submit}}

Everything already accepted runs as before, with no new code, because the loop of step 5 never looks at the flag.

{{figure: closing@finish}}

This is a **graceful shutdown**: refuse new work, and finish what was accepted.

Then somebody needs to know when it's safe to switch the server off. That's `terminated`, and it asks three things.

{{code: Pool.terminated}}

A quiet pool has nothing waiting and nobody busy, but if nobody stopped it, the next task may be on its way.

`shutdown(3)` says true. A submit at 4 gets an empty id, and uses up no number. `shutdown(4)` says false, since the pool is already stopped. At second 6 `terminated` is still false, because signin is running. At second 7 it's true, and all five tasks are done.

The server can't restart until the last waiting task has run. Here that took 4 seconds. With thousands waiting, nobody can hold a restart that long.

## Step 8: Drop what's waiting when time is short {#drop-waiting}

This restart can't wait for the line. So there's a second way to stop, one that ends as soon as the running tasks do.

> Think first: We can't wait for the line to run out. Which tasks can we give up safely, and what do we owe the people who sent them?

A waiting task hasn't started, so nothing is half done, and it can be given up. A running one may be halfway through writing a file, so leave it alone.

`shutdownNow` closes the same door, and then empties the queue in one go.

{{code: TaskQueue.drain}}

{{code: Pool.shutdownNow}}

Each task it takes out gets a last status of its own, dropped. Otherwise tag would say "queued" for ever, and anyone asking would go on waiting. A dropped task has no worker, and it isn't in `finished`, because it never ran.

{{figure: life}}

`shutdownNow(3)` drops tag, feed and signin, and says 3. scan ends at 4 and shrink at 5, so the pool is done at 5, not at 7.

{{figure: closing}}

It also works after a plain shutdown, for when waiting took too long. With `shutdown(3)` and then `shutdownNow(4)`, tag has already started, so only 2 are dropped.

Java's own pool has a method of the same name that goes further. It also asks the running tasks to stop, and it returns the waiting ones. Ours was told to leave running tasks alone.

Accepted work is lost, and Omar gets no code. The count doesn't say which work. So the caller must keep its ids, ask for each status before the program exits, and hand the dropped tasks in again after the restart. Or `shutdownNow` returns the tasks, as Java's does.

Back to a normal evening, where signin stands in line for 3 seconds behind Lena's photo chores.

## Step 9: Let a rule pick the next task {#pick-rule}

Omar can't sign in. His code took one second to send, but it started at 6, behind tag and feed, and nobody was waiting for either of those.

> Think first: Some tasks should go first, and the order may change while they wait. Which class should make that choice?

First, give each task a priority: a whole number, where higher goes first, and 0 when nobody says. That finishes the Task class.

{{code: Task}}

Now, who chooses?

| Option | Verdict |
|---|---|
| An if in the queue: by priority, or first come | Works at a cost: each new order opens the queue again, and can break the ones that worked |
| A heap in the queue, highest priority on top | Works at a cost: the fastest pick when there's one order for good, but a switch while tasks wait means building it again |
| A list in the order they came, and a rule that picks from it | Our pick |

The choice moves into a small class with one method. `pick` looks at the waiting tasks and names one. FifoPolicy names the first. (Fifo is short for first in, first out.) PriorityPolicy names the highest, and the earlier one when two are equal.

{{figure: pick}}

{{code: PriorityPolicy.pick}}

Both fit one interface, SchedulingPolicy. An interface is a type that lists the methods a class must have. Python needs none: any object with a `pick` method will do.

The rule only names a task, and the queue removes it. A rule that had to remove, and forgot, would make a task run twice.

{{code: TaskQueue.take}}

This is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. The pool holds the rule in force and passes it along at each take. So a switch reaches tasks that are already waiting.

{{code: Pool.setPolicy}}

{{figure: twist-priority}}

A pool starts with first come, first served. Switch it to priority, and give signin 9 and the rest 0. At 4 W-2 is free and takes signin, so Omar's code is out at 5, not 7.

At 5 both workers end: W-1 takes tag, then W-2 takes feed. The last task still ends at 7. The order changed, not the amount of work, and no running task was stopped to make room.

A pick now reads the whole line. And if important tasks keep coming, tag may never run, which is called starvation. One cure is to let a task's priority grow while it waits. Then `pick` must be told the time as well, so the interface changes.

So far, calls came one at a time. On a real server the two workers don't take turns.

## Step 10: Let one worker take at a time {#one-at-a-time}

It's second 6 again: feed and tag end together, and only signin is waiting.

From here on the workers are real threads. Nobody calls `advance` any more. Each worker's thread runs its task, sees it end, and takes the next one itself. Call that method `takeNext`: pick a task, remove it from the line, and mark it as running.

W-1 looks at the line and picks signin. Before it can remove it, W-2 looks too, and picks signin.

> Think first: Both workers reach for the last task at the same moment. What happens in our code, step by step?

Between the pick and the remove, the line still shows a task that is already spoken for. In Java, the second remove finds nothing and says nothing. Both workers run signin, and Omar gets two codes, as {{fig:race}} shows.

In Python the second remove throws. That error isn't inside a task, so nobody catches it, and it ends the worker.

{{figure: race}}

This is a **race condition**: a result that depends on which thread moves first. Python may run one thread at a time, but it can switch between any two steps, such as pick and remove.

So let one thread in at a time, with a lock: something only one thread can hold, while the others wait for it.

| Option | Verdict |
|---|---|
| Mark the task as taken, and check the mark before running it | Breaks: check and mark are two moves again, and both workers can check before either one marks |
| A lock inside the queue only | Works at a cost: signin runs once, but a task can slip in after the stop |
| One lock on the pool, held for the whole call | Our pick |

Look at the middle one. `submit` checks the stopped flag, and then adds the task. A shutdown can land between the two. If the pool is idle, `terminated` says true and the server is switched off. Then the task goes in, with an id and nobody to run it.

So one lock on the pool covers the whole take, from the pick to the mark, and the whole submit, from the check to the add. A task on real threads holds the work itself, in place of a cost. (`Runnable` is Java's type for a piece of code to run.)

```java
synchronized Task takeNext(Worker worker) {
    Task task = queue.take(policy);
    if (task != null) {
        task.status = "running";
        task.worker = worker.name;
        worker.current = task;
    }
    return task;
}

synchronized Task submit(String name, Runnable work) {
    if (stopped || name.isEmpty()) {
        return null;
    }
    Task task = new Task("T-" + (tasks.size() + 1), name, work);
    tasks.put(task.id, task);
    queue.add(task);
    return task;
}
```

```python
def take_next(self, worker):
    with self.lock:  # threading.Lock(), made in __init__
        task = self.queue.take(self.policy)
        if task is not None:
            task.status = "running"
            task.worker = worker.name
            worker.current = task
        return task

def submit(self, name, work):
    with self.lock:
        if self.stopped or not name:
            return None
        task = Task(f"T-{len(self.tasks) + 1}", name, work)
        self.tasks[task.id] = task
        self.queue.add(task)
        return task
```

In Java, `synchronized` takes the pool's own lock. Every other method of Pool takes the same lock, the ones that only read too. Without it, a reader could catch a task that has left the line and isn't on a worker yet. The queue and the rules need no lock, since they're reached only through the pool.

{{figure: race-locked}}

In {{fig:race-locked}}, W-2 gets the lock second and finds an empty line. One code goes out.

The task runs after the lock is let go. If a worker held it while running, only one task would run at a time.

The price is that workers and callers take turns. A priority pick and a remove read the whole line, so a long line holds the lock for longer.

The tested code has no lock, on purpose: its tests make one call at a time.

W-2 found an empty line. What does it do now?

## Step 11: Let an idle worker sleep until there's work {#sleep-until-work}

W-2 lets go of the lock and looks again. And again, for as long as the site is quiet. It keeps a processor busy doing nothing, and gets in the way of the submit that would give it work.

> Think first: The line is empty and a worker has nothing to do. How should it wait, and who tells it to stop waiting?

| Option | Verdict |
|---|---|
| Look again and again | Works at a cost: a task starts at once, but every idle worker keeps a processor busy all night |
| Sleep for a moment, then look | Works at a cost: cheap when it's quiet, but a new task may wait for the end of a nap |
| Sleep, and be woken | Our pick |

The tool is a **condition variable**: a place to sleep that belongs to a lock. `wait` lets go of the lock and falls asleep in one step, so no submit can slip in between. Whoever adds a task wakes one sleeper.

```java
synchronized Task takeNext(Worker worker) {
    while (queue.size() == 0 && !stopped) {
        try {
            wait();
        } catch (InterruptedException e) {
            // Something woke this thread early. Look at the line again.
        }
    }
    // Then pick, remove and mark, as before.
}

synchronized boolean shutdown() {
    if (stopped) {
        return false;
    }
    stopped = true;
    notifyAll();
    return true;
}
```

```python
def take_next(self, worker):
    with self.lock:  # now a threading.Condition()
        while self.queue.size() == 0 and not self.stopped:
            self.lock.wait()
        # Then pick, remove and mark, as before.

def shutdown(self):
    with self.lock:
        if self.stopped:
            return False
        self.stopped = True
        self.lock.notify_all()
        return True
```

`submit` gets one new line after it adds the task: `notify()`, in both languages.

The wait sits in a loop, not behind an `if`. Between the wake-up and the take, a worker that just finished may have taken the task. With an `if`, the woken one gets nothing, and goes home for good. In a loop, it looks at the line again.

{{figure: nap@work}}

Stopping needs a wake-up as well. `shutdown` sets the flag and wakes everyone, and `shutdownNow` does the same after it empties the line. Each worker takes what's left. When the line is empty and the pool is stopped, `takeNext` returns nothing, and the worker goes home.

{{figure: nap}}

Waking only one at the stop isn't enough. It goes home, the other sleeps on, and the pool never ends.

The cost is that a forgotten wake-up is silent. If `shutdown` only sets the flag, no error shows. The workers sleep for ever, and a server that waits for them never restarts.

## The final design {#final}

Here's the whole pool. The lock, and the note on Worker, are for real threads. Everything else is the code the tests run.

{{figure: map}}

Callers talk to ThreadPool. Pool owns the workers, the queue, the tasks by id and the lists of what ended. TaskQueue keeps the waiting tasks, and a SchedulingPolicy names the one that goes next.

Here's tag's way through all of it, in the tested code, where calls come one at a time.

{{figure: submit-end}}

On real threads nobody catches up or advances. The submit ends by waking a worker, and W-2 sees its own task end and calls `takeNext` itself.

A new order is a new class, and a name for it in Pool. Done and failed are set in Pool's loop. An ending for a task that never ran, such as dropped, is set where it leaves the line.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. For 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: real threads or not, what stopping means, whether the order will change |
| 8 | Steps 1 to 3: a task, fixed workers, one shared line |
| 10 | Steps 4 and 5: when the next task starts, and which ending comes first |
| 4 | Step 6: a task that throws |
| 6 | Steps 7 and 8: the two ways to stop |
| 5 | Step 9: a rule that picks |
| 7 | Steps 10 and 11: real threads, one lock, sleeping workers |

Write the loop of step 5 in full, since it's the part people get wrong.

Many interviewers want the threads first. If yours says "assume real threads", keep steps 1 to 3 and go straight to 10 and 11. The worker's loop in Go deeper takes the place of steps 4 and 5.

If time runs short, speak the priority rule and keep the race.

What each level should show:

{{levels}}

## Recap {#recap}

1. Lena waiting for a chore: hand the task over, and reply with an id.
2. A rush of photos: a fixed set of workers.
3. tag behind a long task: one shared line.
4. A late call: start at the end of the last task.
5. Many endings in one call: earliest first, one at a time.
6. A damaged file: catch the error, keep the worker.
7. A restart: close the door, and finish the rest.
8. A restart in a hurry: drop what hasn't started.
9. Omar behind Lena's chores: a rule that picks.
10. Two workers, one task: one lock from the pick to the mark.
11. An empty line: sleep, and be woken.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### The same pool on real threads {#real-threads}

{{figure: loop}}

Each worker runs one loop. It takes under the lock, runs outside it, and takes the lock again to write down how the task ended.

```java
public void run() {
    Task task = pool.takeNext(this);
    while (task != null) {
        String ending = "done";
        try {
            task.work.run();
        } catch (Throwable error) {
            ending = "failed";
        }
        pool.finish(this, task, ending);
        task = pool.takeNext(this);
    }
}
```

```python
def run(self):
    task = self.pool.take_next(self)
    while task is not None:
        ending = "done"
        try:
            task.work()
        except BaseException:
            ending = "failed"
        self.pool.finish(self, task, ending)
        task = self.pool.take_next(self)
```

`finish` is short. Under the lock, it frees the worker, sets the status and adds the id to the lists. In a real pool, keep the error on the task as well, and log it.

So `advance`, `finishAt` and `dispatch` go, because each worker finds its own endings. The queue, the rules and the stopped flag stay.

Whoever stops the pool calls `shutdown`, and then waits for each thread to end, which is called joining it. Do that without holding the lock, or the workers can't take what's left. And never do it from inside a task: that worker would wait for itself.

### A limit on the line, and how many workers {#full-line}

{{figure: full}}

Tasks that come faster than they end fill the memory. So give TaskQueue a limit. Pool checks it after it catches up, and only when no worker is idle.

What happens to a task that doesn't fit?

- **Refuse it.** The caller gets an empty id, and can ask its user to try again.
- **Make the caller wait** until there's room. Nothing is refused, but a request to the site now hangs. On real threads, give waiting callers their own condition, or wake everyone. Otherwise a `notify` meant for a worker can wake a caller.
- **Let the caller run it.** The caller is busy for a while, so it sends fewer tasks.

How many workers? For tasks that compute, such as shrink, about one for each processor core: more would only take turns. For tasks that mostly wait for a disk or another server, more, since a waiting thread uses no processor. If a task waits three quarters of its time, about four workers keep one core busy. Then measure.

### Try a failed task again {#try-again}

"A failed task should be tried again up to three times. What changes?"

{{figure: twist-retries}}

Task counts its tries. When one fails and has tries left, Pool puts it back in the queue, and it joins `finished` and `failed` only at its last ending.

Say scan fails once. At 4 it goes to the back of the line, behind tag, feed and signin. W-2 runs it again from 6 to 9. At the back, a broken task can't hold up the healthy ones.

Then ask two things. Does "three times" count the first run? And is it safe to run the task twice? The first run may have got halfway. After `shutdownNow`, nothing goes back in the line.

### Cancel a task by its id {#call-off}

"A caller wants to cancel a task it submitted. How does that work?"

{{figure: twist-cancel}}

Pool already finds a task by its id. What it does depends on the status.

- **Queued:** take it out of the line, give it one more last status, cancelled, and say true.
- **Running:** say false, and let it end. On real threads, set a flag that the task itself checks now and then.
- **Ended, dropped or unknown:** say false.

TaskQueue needs a method to remove a given task. On real threads, the check and the removal share one hold of the lock.

Then comes the usual push: a task hangs for ever. It keeps its worker, and two of those stop our whole pool. A thread can't be killed safely, because it may hold a lock or be halfway through a file. So put a time limit on whatever the task waits for, and watch for tasks that run far too long.

### A pool that grows and shrinks {#more-workers}

"The pool should grow when the queue is long and shrink when it is idle. Where does that go?"

{{figure: twist-resize}}

It goes in Pool, which owns the workers. Give it a smallest and a largest size, and a target between them. A new worker takes a waiting task at once.

A worker that has to go gets a mark. If it's idle it leaves now. If it's busy it ends its task first, and `dispatch` hands it nothing more.

Say when to grow. Java's own pool adds workers above its usual size only when the line is full. So with a line that has no limit, it never grows past its usual size.

More workers help only if workers are what's missing. When every task waits for one slow database, more of them make it slower.

### Wait for the value a task returns {#wait-for-result}

"Callers want the value a task returns, and want to wait for it. What do you add?"

{{figure: twist-results}}

One new class, Future. It's a handle that's empty until the task ends, and then holds a value or an error. `submit` returns it in place of the id.

Task holds its Future, and Pool fills it at every ending. It must also fill it on a drop, with an error, or the caller waits for ever. The caller sleeps on the Future's own condition, and is woken when it's filled.

There's a trap here. Say both workers run tasks that submit another task and wait for its value. The new tasks stand in the line, and no worker is left to run them. Use a second pool, or let the task end and have the next one start from its result.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Use a file for each job.

- The class the callers use: `solution.py`, or `ThreadPool.java`.
- The workers, the endings and the stop: `pool.py`, or `Pool.java`.
- The line: `queueing.py`, or `TaskQueue.java`.
- The rules: `policies.py`, or `SchedulingPolicy.java`, `FifoPolicy.java` and `PriorityPolicy.java`.
- What is stored: `models.py`, or `Task.java` and `Worker.java`.

{{timeplan}}

Get the loop of step 5 right first. The rule comes last, and should take minutes.

Write a small demo that runs the evening, one `advance` for each second, and prints who runs what. Then expect these.

- "Where would I add a new order?" Open PriorityPolicy.
- "Is it safe with real threads?" Say no, show the gap from step 10, and say where the lock goes.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds.

**Workers and a shared queue** is steps 1 to 5. Each ending looks at every worker. These tests catch people:

- a task that must start at the last one's end, not at the time of the call
- two tasks that end together, and a task that ends exactly on the time given
- a refused submit, which must not use up an id
- a pool of 0 workers, which has one
- times too big for a 32-bit number

**Tasks that fail** is step 6. A failed task is in both lists.

**Stopping the pool** is steps 7 and 8. Dropping reads the line once. These tests catch people:

- a stop that forgets to catch up first
- an idle pool that nobody stopped, which isn't terminated
- `shutdownNow` after `shutdown`, which still drops

**Choosing the next task** is step 9. A pick reads the whole line. These tests catch people:

- a switch while tasks wait, and a switch back
- equal priorities, negative ones, and plain tasks that count as 0
- an unknown name, which keeps the rule in force
