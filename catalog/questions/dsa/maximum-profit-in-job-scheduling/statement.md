You are given `n` jobs. Job `i` runs from `start_time[i]` to `end_time[i]` and earns `profit[i]`.

You can take any jobs that don't clash. Two jobs clash when they share a stretch of time. A job may start at the exact moment another ends.

<figure data-figure="question"></figure>

Return the largest total profit you can earn.

The jobs can come in any order. Several jobs can have the same times.

## Constraints

- `1 <= n <= 5 * 10^4`, and all three lists have length `n`
- `1 <= start_time[i] < end_time[i] <= 10^9`
- `1 <= profit[i] <= 10^4`
