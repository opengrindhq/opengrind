You have a list of tasks and a list of workers. Task `i` needs `tasks[i]` strength, and worker `j` has `workers[j]` strength.

A worker can finish a task when their strength is at least what the task needs. Each worker takes at most one task, and each task goes to at most one worker.

You also have `pills` pills. A pill adds `strength` to one worker's strength. A worker can take at most one pill. You choose who gets them, and you don't have to use them all.

<figure data-figure="question"></figure>

Return the largest number of tasks that can be finished.

## Constraints

- `1 <= tasks.length, workers.length <= 5 * 10^4`
- `0 <= pills <= workers.length`
- `0 <= tasks[i], workers[j], strength <= 10^9`
