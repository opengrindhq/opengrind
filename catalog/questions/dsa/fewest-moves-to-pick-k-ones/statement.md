You are given a row of `n` cells, `nums`, where each cell holds `0` or `1`. You are also given two integers, `k` and `max_changes`.

Alice chooses one cell, `alice`, and stands there for good. If her cell holds a `1`, she takes it at once for free, and the cell becomes `0`.

Then she makes moves. Each move is one of these:

- **Create:** choose a cell other than `alice` that holds `0`, and set it to `1`. She may do this at most `max_changes` times.
- **Slide:** choose two neighbouring cells, the first holding `1` and the second holding `0`, and swap their values. If the `1` lands on `alice`, she takes it at once, and her cell goes back to `0`.

<figure data-figure="question"></figure>

Return the fewest moves Alice needs to take exactly `k` ones. The input always makes this possible.

## Constraints

- `2 <= n <= 10^5`
- `nums[i]` is `0` or `1`.
- `1 <= k <= 10^5`
- `0 <= max_changes <= 10^5`
- `max_changes + sum(nums) >= k`
- If `k` is larger than `sum(nums)`, then `nums` contains at least one `0`.
