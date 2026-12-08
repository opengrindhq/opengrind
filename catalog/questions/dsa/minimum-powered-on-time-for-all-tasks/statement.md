A computer can run any number of tasks at the same time. You get `tasks`, where `tasks[i]` is `[start, end, duration]`. Task i needs `duration` seconds of running time. Those seconds can be spread out, but each one must be a whole second from `start` to `end`, inclusive.

The computer can be on or off in any whole second. It only needs to be on while some task runs, and it can be off whenever it is idle.

Return the least total number of seconds the computer must be on so that every task gets its full duration.

## Constraints

- `1 <= tasks.length <= 2000`
- `tasks[i].length == 3`
- `1 <= start`, `end <= 2000`
- `1 <= duration <= end - start + 1`
