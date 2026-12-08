There are `n` tasks, numbered from `0` to `n - 1`. Task `i` is given as `tasks[i] = [release, duration]`. It cannot be started before time `release`, and running it from start to finish takes `duration` time units.

One processor runs the tasks as follows:

- When the processor is free and no task is waiting, it sits idle until the next task is released.
- When the processor is free and one or more tasks are waiting, it starts the waiting task with the shortest duration. If several waiting tasks share that shortest duration, it starts the one with the lowest number.
- Once a task starts, it runs to the end without pausing.
- A new task can start at the exact moment the previous one ends.

Return the numbers of the tasks in the order the processor starts them.

## Constraints

- `1 <= tasks.length <= 10^5`
- `tasks[i].length == 2`
- `1 <= release, duration <= 10^9`
