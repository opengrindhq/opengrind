## Scan every task on each exec

The most urgent task can change with every call. An edit can push it down, and a removal can take it away.

The simplest way to stay right is to look again each time. Keep two dictionaries, which are tables that find a value by its key. One gives each task's user, the other its priority now. An add, an edit or a removal touches only one task.

`exec_top` then reads every task left and keeps the best. A higher priority wins, and on a tie the higher id wins.

The picture below runs the fourth example, from its first `exec_top`. By then task 11 is gone and task 12 is down to priority 4.

<figure data-figure="scan"></figure>

Watch how often task 14 is read. Its priority is the lowest, yet every `exec_top` reads it again, because nothing is remembered between calls.

This is always right. But with `n` tasks left, one `exec_top` takes O(n) time. With 100,000 tasks and as many `exec_top` calls, that is about 5 billion reads. Space is O(n).

## One heap, with stale entries skipped

`exec_top` only wants the best task. A heap is made for that: it always keeps its best entry in front. Adding an entry, or taking the front one, costs O(log n). Each entry here is a priority and a task id, and the best is chosen by priority, then by id.

An edit is the hard part. The task's old entry may be anywhere in the heap, and finding it would be another scan. A removal has the same problem.

So don't look for it. Keep both dictionaries from before, and call the one with the priorities the task list. An edit or a removal changes it at once. An edit also adds a new entry to the heap. The old entry is stale: it no longer matches its task.

The picture below runs the whole fourth example. Watch what the edit and the removal leave behind.

<figure data-figure="whole-test"></figure>

**A stale entry can do harm only from the front, and there it is easy to spot.** Compare the front entry with the task list. If they don't match, throw the entry away and look at the next one. This is called lazy deletion.

The next picture shows each of those looks, starting from the first `exec_top`.

<figure data-figure="front-check"></figure>

### Why it is correct

Every add and every edit puts in an entry with the task's new priority. We throw away only entries that don't match. So each task left always has a matching entry in the heap.

When the front entry matches, nothing behind it is better. Every other task left has its own entry behind the front, so this task is the one to run.

The check must compare priorities. Asking only whether the task still exists fails the test `edit-lowers-leader`. There, task 1 drops from 9 to 1. Its old entry is still in front, and user 1 is returned instead of user 2.

The check must also repeat. In the fourth example, two stale entries wait in front of task 13.

### Cost

Let `n` be the number of entries ever added: one for each starting task, each add and each edit. Adding one takes O(log n) time.

One `exec_top` may throw away many entries. But an entry leaves the heap only once, so all the calls together take out at most `n`. That makes each call O(log n) amortized, meaning averaged over all the calls.

Stale entries wait in the heap until they reach the front, so space is O(n).
