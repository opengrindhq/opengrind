A computer can run any number of tasks at the same time. You get a list `tasks`, where `tasks[i] = [start, end, duration]`. Seconds are numbered from 1.

Task `i` needs the computer on for at least `duration` seconds from `start` to `end`, both included. That stretch is the task's window. These seconds don't have to be in a row. One second with the computer on counts for every task whose window contains it.

You choose, for each second, whether the computer is on or off. Return the smallest number of seconds it must be on so that every task gets its `duration`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= tasks.length <= 2000`
- `tasks[i].length == 3`
- `1 <= start <= end <= 2000`
- `1 <= duration <= end - start + 1`
- The tasks can come in any order, and two can be the same.
