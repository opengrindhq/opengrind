You get a list `nums` of positive integers, a window length `k` and a number `x`. Values may repeat.

A window is `k` neighbouring values of `nums`. Work out one sum for each window:

- Count how many times each value appears in the window.
- Keep the `x` values that appear most often. If two values appear equally often, the bigger one counts as more frequent.
- Add up every copy of the kept values.

If the window holds fewer than `x` different values, keep them all.

<figure data-figure="question"></figure>

Return the sums in order, from the window that starts at the first value to the one that ends at the last. There are `n - k + 1` of them.

## Constraints

- `1 <= n == nums.length <= 50`
- `1 <= nums[i] <= 50`
- `1 <= x <= k <= n`
