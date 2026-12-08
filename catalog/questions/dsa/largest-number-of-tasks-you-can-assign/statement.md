You have a list of tasks and a list of workers. Task `i` needs `tasks[i]` strength, and worker `j` has `workers[j]` strength.

A worker can finish a task only when their strength is at least the task's strength. Each worker takes at most one task, and each task goes to at most one worker.

You also have `pills` magic pills. Each pill adds `strength` to the strength of one worker. Each worker can receive at most one pill, and you choose which workers get them.

Return the largest number of tasks that can be finished.

## Constraints

- `1 <= tasks.length, workers.length <= 5 * 10^4`
- `0 <= pills <= workers.length`
- `0 <= tasks[i], workers[j], strength <= 10^9`
