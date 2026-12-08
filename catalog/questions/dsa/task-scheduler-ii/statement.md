You are given a list `tasks` of positive whole numbers. Each number is the type of one task. The tasks must be done in list order.

Each day you either do the next task on the list, or you take a break. You cannot skip ahead, and you cannot do tasks out of order.

After a task of some type is done on day `d`, another task of that same type can only be done on day `d + space + 1` or later. In other words, `space` full days must pass between two tasks of the same type.

Return the fewest days needed to finish every task.

## Constraints

- `1 <= tasks.length <= 10^5`
- `1 <= tasks[i] <= 10^9`
- `1 <= space <= tasks.length`
