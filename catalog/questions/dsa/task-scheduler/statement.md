A machine works in fixed time slots called intervals. In each interval it either runs one job or stays idle. Every job is named by one capital letter from `A` to `Z`. The list `tasks` holds every job, and you may run them in any order.

After a job with some letter runs, the machine must wait at least `n` intervals before another job with that same letter can run. Jobs with other letters can run during that wait, and idle intervals count toward the wait too.

Return the fewest intervals needed to run every job in `tasks`.

## Constraints

- `1 <= tasks.length <= 10^4`
- Each `tasks[i]` is an uppercase letter from `A` to `Z`.
- `0 <= n <= 100`
