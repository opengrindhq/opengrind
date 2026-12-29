## Look for the next task each time

A task's finish time depends on every task that runs before it. But the input doesn't list the tasks in the order they run.

The simplest way is to act as the processor would. Read all the tasks and pick the earliest arrival that hasn't run. If two arrive together, pick the one listed first. Run it, write down its finish time, then search again.

The picture below runs the fourth example. Watch the grid: each row is one search, and every search reads every task.

<figure data-figure="rescan"></figure>

It is correct, because it follows the rule word for word. But `n` picks that each read `n` tasks make O(n²) time. For 100,000 tasks that is 10 billion reads, which is too slow. The space is O(n), to remember which tasks have run and their finish times.

## Sweep in arrival order

The slow version asks the same question again and again: who arrived first among the rest? Sorting the tasks by arrival answers it once for all of them.

We sort the positions of the tasks, not the arrival times alone. Each task then still knows where its answer goes. On a tie, the lower position goes first.

<figure data-figure="line-up"></figure>

Now take the tasks one by one. When can a task begin? Two things must be true: the task has arrived, and the processor has finished the task before it. So it begins at the later of those two times.

That means we need only one number from the past: `free_at`, the time the processor is free. For each task `i`:

- `begin = max(free_at, starts[i])`
- `free_at = begin + durations[i]`, which is also the finish time of task `i`

Watch the blue cells in the picture below. They go down like stairs. An orange stretch means the task had to wait. A gap means the processor had to wait.

<figure data-figure="timetable"></figure>

### Why one number is enough

Tasks run one at a time, in sorted order. So when we reach a task, everything that goes before it is already placed. The last of those tasks ends at `free_at`, and nothing else can delay this one. It also can't begin sooner than either time, so its finish is exact.

### The trap: idle time

It is tempting to sort, then just add up the durations. That works only while the processor never has to wait for a task. The picture below runs that version on arrivals 0 and 10, each task running for 2.

<figure data-figure="no-idle"></figure>

Taking the later of the two times fixes it. The second task begins at 10 and finishes at 12.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each task, so sorting decides the total. The sorted positions and the finish times take O(n) space.

The largest finish time is about 1.001 billion: the last arrival, 1,000,000, plus 100,000 tasks of 10,000 each. That fits in a 32-bit integer.
