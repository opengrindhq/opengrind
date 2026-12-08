You are on a straight line at position 0. There are `n` tasks. Task `i` sits at position `tasks[i][0]` and takes `tasks[i][1]` time to finish. Walking one unit of distance takes one unit of time. To finish a task, you walk to its position and spend its time there.

You must end back at position 0. One trip can serve many tasks: walk out to the farthest position you need, finish every chosen task on the way, and walk back. The total time is all the walking plus all the work.

Given `total_time`, return the largest number of tasks you can finish within it. Return 0 if none fit.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `tasks`
- `0 <= tasks[i][0] <= 10^4`
- `1 <= tasks[i][1] <= 10^4`
- `0 <= total_time <= 10^9`
