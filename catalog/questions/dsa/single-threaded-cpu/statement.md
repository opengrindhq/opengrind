There are `n` tasks, numbered from `0` to `n - 1`. Task `i` is given as `tasks[i] = [release, duration]`. It can't start before time `release`, and it takes `duration` time units to run. The tasks may be given in any order, and several can share a release or a duration.

<figure data-figure="question"></figure>

One processor runs the tasks, one at a time:

- When the processor is free, it starts the waiting task with the shortest duration. A task is waiting if it has been released and has not started.
- If several waiting tasks share the shortest duration, it starts the one with the lowest number.
- If no task is waiting, the processor sits idle until the next release.
- Once a task starts, it runs to the end without pausing.
- When a task ends, the next one can start at that same moment. A task released at exactly that moment is already waiting.

Return the numbers of the tasks in the order they start.

## Constraints

- `1 <= tasks.length <= 10^5`
- `tasks[i].length == 2`
- `1 <= release, duration <= 10^9`
