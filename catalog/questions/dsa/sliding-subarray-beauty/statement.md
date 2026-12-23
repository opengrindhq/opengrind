You get a list of integers `nums` and two integers, `k` and `x`. A run is `k` values that sit next to each other in `nums`.

Each run has a beauty: its `x`-th smallest negative value. Values can repeat, and each copy counts separately. If a run has fewer than `x` negative values, its beauty is 0. Zero is not negative.

Return the beauty of every run, from the run at the front of `nums` to the run at the end. A list of `n` values has `n - k + 1` runs.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `1 <= x <= k`
- `-50 <= nums[i] <= 50`
