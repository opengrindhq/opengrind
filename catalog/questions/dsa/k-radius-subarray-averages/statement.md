You are given a list `nums` of `n` integers, none of them negative, and an integer `k`. Positions in the list count from 0.

The window of index `i` is every value from index `i - k` to index `i + k`, both included. That is `2k + 1` values, with `i` in the centre.

<figure data-figure="question"></figure>

Return a list of `n` integers. Entry `i` is the average of the window of index `i`: its sum divided by `2k + 1`, rounded down to an integer. If that window reaches past either end of the list, entry `i` is `-1`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= nums[i], k <= 10^5`
