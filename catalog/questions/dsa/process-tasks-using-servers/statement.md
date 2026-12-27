You have a list of servers and a list of tasks. Server `i` has weight `servers[i]`. Task `j` takes `tasks[j]` seconds. A server runs one task at a time.

<figure data-figure="question"></figure>

Task `j` arrives at second `j` and joins the back of one queue. Tasks leave the queue in the order they joined.

- **Choosing a server.** The task at the front goes to the free server with the smallest weight. If several free servers share that weight, it goes to the one with the smallest index.
- **Waiting.** If no server is free, the front task waits. It starts as soon as a server is free. If several servers become free at the same second, all of them can be chosen, and several waiting tasks may start at that second, in queue order.
- **Finishing.** A server that starts task `j` at second `t` is free again at second `t + tasks[j]`. It can start another task at that same second.

Return a list where entry `j` is the index of the server that takes task `j`.

## Constraints

- `servers.length` and `tasks.length` are both between 1 and `2 * 10^5`.
- `1 <= servers[i] <= 2 * 10^5`
- `1 <= tasks[j] <= 2 * 10^5`
