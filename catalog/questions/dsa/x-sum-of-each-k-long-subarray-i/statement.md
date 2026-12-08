You get a list `nums` of whole numbers, a window length `k`, and a number `x`.

Slide a window of `k` neighbouring values along `nums`, starting at each position where a full window fits. For each window, count how often each value appears, and keep only the `x` values that appear most often. If two values appear the same number of times, the bigger value counts as more frequent. Then add up the kept values, counting each one as many times as it appears in the window. If the window holds fewer than `x` distinct values, keep all of them.

Return the list of these sums, one per window, in order. There are `n - k + 1` windows.

## Constraints

- `1 <= n == nums.length <= 50`
- `1 <= nums[i] <= 50`
- `1 <= x <= k <= n`
