You get an array `nums` of `n` positive integers, and two integers `k` and `x`.

Look at every window of `k` consecutive numbers. Rank the different values in the window by how often each one appears there. The value with more copies ranks higher. When two values have the same number of copies, the bigger value ranks higher.

Keep the top `x` values and add up every copy of them in the window. That sum is the window's top-x sum. If the window has fewer than `x` different values, keep them all.

Return an array with `n - k + 1` entries, where entry `i` is the top-x sum of the window that starts at index `i`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= x <= k <= n`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
- A sum can be larger than a 32-bit integer holds
