You have a list of servers and a list of tasks. Server `i` has weight `servers[i]`, and task `j` needs `tasks[j]` seconds of processing.

Task `j` joins a single queue at second `j`, so tasks join in their list order, starting with the task at index 0 at second 0. While some server is free and the queue is not empty, the task at the front of the queue goes to the free server with the smallest weight. If several free servers share that weight, the one with the smallest index is chosen.

If the queue is not empty and no server is free, the front task waits until a server becomes free, and then it is assigned right away. If several servers become free at the same second, the waiting tasks are assigned in queue order, each by the same rule.

A server that takes task `j` at second `t` is free again at second `t + tasks[j]`.

Return an array whose entry `j` is the index of the server that takes task `j`.

## Constraints

- `servers.length` and `tasks.length` are both between 1 and `2 * 10^5`.
- `1 <= servers[i] <= 2 * 10^5`
- `1 <= tasks[j] <= 2 * 10^5`
