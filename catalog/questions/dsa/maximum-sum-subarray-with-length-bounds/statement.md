Days are numbered from 0. `profit[i]` is the profit of day `i`. It is negative when the day made a loss.

Choose one run of neighbouring days, with no day skipped. The run must have at least `low` days and at most `high` days. Return the largest total profit of any such run.

A run that fits always exists, because `high` is never more than the number of days. The answer is negative when every run that fits loses money.

<figure data-figure="question"></figure>

## Constraints

- `1 <= low <= high <= profit.length`
- `1 <= profit.length <= 2000`
- `-100000 <= profit[i] <= 100000`
- Every `profit[i]` is an integer.
