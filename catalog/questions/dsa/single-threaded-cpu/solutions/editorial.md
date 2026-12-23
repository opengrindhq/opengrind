## Scan for the shortest ready task

The rule for one pick is easy: take the shortest waiting task. The hard part is that the waiting tasks keep changing. New ones are released while the processor is busy.

The direct way is to keep a clock and start from scratch at every pick. Read every task that has not run. Among those released by now, take the shortest, and the lowest number on a tie. Then move the clock to the time that task ends. If none is released yet, move the clock to the earliest release.

The picture below runs this on the fourth example. Watch how many tasks are tinted at each step.

<figure data-figure="rescan"></figure>

The order is right, because every pick compares every task that could run. But most of the reading is repeated. Task 0 is read at every step, though it can't start until 12.

With `n` tasks there are `n` picks, and each reads up to `n` tasks. That is O(n²) time and O(n) space. For 100,000 tasks it is about 5 billion reads, which is too slow.

## Sort by release, then take the shortest from a min-heap

The scan repeats two jobs. It looks for tasks that have just been released, and it looks for the shortest one waiting. Each has a cheaper way.

**Finding new tasks.** The clock only moves forward, so a released task stays released. Sort the tasks by release time and walk along that line once. At each pick, move on past every task released by now. The first task that is still too early stops the walk, because everything after it is later still.

**Finding the shortest.** Put the released tasks in a pool that keeps its smallest item in front. A min-heap does that, and adds an item or removes the smallest in O(log n). Store each task as the pair (duration, number). Pairs compare by duration first and by number on a tie, which is exactly the rule.

So each pick has three parts:

1. If the pool is empty, jump the clock to the next release.
2. Add every task released by the clock.
3. Remove the smallest pair, run that task, and move the clock to its end.

The picture below runs this on the same example. Watch the pool under the timetable: a task joins it once and leaves it once.

<figure data-figure="timetable"></figure>

### Why it's correct

When we remove a task, the pool holds every task that is released and has not run, and nothing else. Its smallest pair is therefore the task the rule asks for. A running task never pauses, so a task released in the middle can wait until the next pick to join.

### Where it goes wrong

- **Running in release order.** On `[[1, 10], [2, 9], [3, 1]]`, tasks 1 and 2 are both waiting at time 11. Task 2 is shorter, so the order is 0, 2, 1.
- **Leaving out the jump.** With an empty pool and an old clock, no task can join. The loop then has nothing to remove.
- **Adding too few tasks.** A task released at exactly the clock's time is waiting, so compare with `<=`. On `[[1, 2], [3, 1], [2, 5]]`, task 1 is released just as task 0 ends, and it goes before task 2.
- **A clock that is too small.** The durations can add up to 10¹⁴, past what 32 bits hold. No task joins that late, so the order may still come out right, but the times are wrong. Use a 64-bit integer in C++ and Java.

### Cost

Sorting takes O(n log n) time. Each task enters the heap once and leaves it once, at O(log n) each, so the total is O(n log n). The sorted line and the heap each hold at most `n` tasks, so the space is O(n).
