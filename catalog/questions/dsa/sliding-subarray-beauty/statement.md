You get a list `nums` of integers and two numbers, `k` and `x`. Look at every run of `k` values that sit next to each other in `nums`. Each run has a beauty: its `x`-th smallest negative value, counting repeats separately. If the run has fewer than `x` negative values, its beauty is 0.

Return the beauty of each run, starting from the run at the front of `nums` and moving one place to the right each time. A run starts at each place where it still fits, so `n` values give `n - k + 1` answers.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `1 <= x <= k`
- `-50 <= nums[i] <= 50`
