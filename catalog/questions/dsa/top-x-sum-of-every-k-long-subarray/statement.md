You get an array `nums` of length `n`, and two whole numbers `k` and `x`.

Look at each window of `k` consecutive numbers. In a window, count how often each value appears, then keep only the values that rank in the top `x` by count. A value with a higher count ranks higher. If two values have the same count, the bigger value ranks higher. Keep every copy of each kept value and add them up. That sum is the window's top-x sum. If the window has at most `x` different values, every value is kept.

Return an array with `n - k + 1` entries, where entry `i` is the top-x sum of the window that starts at index `i`.

## Constraints

- `1 <= x <= k <= n`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
