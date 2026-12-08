You have an array `nums` of even length `n`, and an integer `k`. Every value in `nums` is between 0 and `k`.

Pair the elements from the outside in: the first with the last, the second with the second-to-last, and so on. That gives `n / 2` pairs. The gap of a pair is the absolute difference between its two elements.

In one change you may replace any single element with any integer from 0 to `k`, inclusive.

Make as few changes as possible, possibly none, so that every pair has the same gap. In other words, there must be one number `X` such that every pair has gap exactly `X`. Return the fewest changes you need.

## Constraints

- `2 <= nums.length <= 10^5`
- `nums.length` is even.
- `0 <= nums[i] <= k <= 10^5`
