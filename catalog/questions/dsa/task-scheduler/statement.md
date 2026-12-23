A machine runs jobs, one in each time slot, called an interval. In any interval it may also stay idle. The list `tasks` holds the jobs, each named by a capital letter. Several jobs can share a letter, and you may run the jobs in any order.

Between two jobs with the same letter, at least `n` intervals must pass. Those intervals can run jobs with other letters or stay idle.

<figure data-figure="question"></figure>

Return the fewest intervals needed to run every job, idle ones included.

## Constraints

- `1 <= tasks.length <= 10^4`
- Each `tasks[i]` is a capital letter from `A` to `Z`.
- `0 <= n <= 100`
