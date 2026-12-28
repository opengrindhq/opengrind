You have `n` projects, numbered from 0 to `n - 1`. Project `i` has `milestones[i]` milestones left to finish.

Each week you finish exactly one milestone of one project. You may not work on the same project two weeks in a row.

<figure data-figure="question"></figure>

You stop when every milestone is finished, or when the only project with milestones left is the one you worked on last week. You choose the order of the work.

Return the largest number of weeks you can work before you stop.

## Constraints

- `n == milestones.length`
- `1 <= n <= 10^5`
- `1 <= milestones[i] <= 10^9`
