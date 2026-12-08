You have `n` projects labelled 0 through `n - 1`, and project `i` has `milestones[i]` milestones left to finish.

Time passes in weeks, and you are needed every single week. In each week, you complete one milestone of one project. You cannot pick the same project in two weeks in a row.

You stop when all milestones are complete, or when the only remaining options would break the no-repeat rule. Return the most weeks you can get through before stopping.

## Constraints

- `n == milestones.length`
- `1 <= n <= 10^5`
- `1 <= milestones[i] <= 1,000,000,000`
