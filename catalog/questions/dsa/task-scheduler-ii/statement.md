You are given a list `tasks`. Each number is the type of one task, and a type can appear many times. The tasks must be done in list order.

Each day you either do the next task on the list or take a break.

Between two tasks of the same type, at least `space` full days must pass. So if a type is done on day `d`, its next task can be done on day `d + space + 1` or later. The days between can hold other tasks or breaks.

<figure data-figure="question"></figure>

Return the fewest days needed to finish every task.

## Constraints

- `1 <= tasks.length <= 10^5`
- `1 <= tasks[i] <= 10^9`
- `1 <= space <= tasks.length`
