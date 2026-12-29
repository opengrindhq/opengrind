You have an array `nums` of even length and an integer `k`. Every value in `nums` is between 0 and `k`.

The elements are paired from the outside in: the first with the last, the second with the second-to-last, and so on. The gap of a pair is the absolute difference between its two values.

<figure data-figure="question"></figure>

In one change you may replace any one element with any integer from 0 to `k`.

Return the fewest changes, possibly none, that give every pair the same gap. You may choose which gap that is.

## Constraints

- `2 <= nums.length <= 10^5`
- `nums.length` is even.
- `0 <= nums[i] <= k <= 10^5`
