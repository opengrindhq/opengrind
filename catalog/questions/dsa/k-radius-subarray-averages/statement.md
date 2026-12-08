You are given a 0-indexed list `nums` of `n` non-negative integers, and a non-negative integer `k`.

For an index `i`, take the window of values from index `i - k` to index `i + k`, both included. That window holds `2k + 1` values. Its average is the sum of the window divided by its size, rounded down to a whole number. If the window would reach past either end of the list, the average for index `i` is `-1` instead.

Return a list with `n` entries. Entry `i` holds the average for index `i`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= nums[i], k <= 10^5`
