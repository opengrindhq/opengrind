You are given an array `nums` of integers and an integer `ratio`. Count the subsequences of length 3 in which each value is `ratio` times the value before it.

A subsequence here is a choice of positions `i < j < k`. It counts when `nums[j]` equals `nums[i] * ratio` and `nums[k]` equals `nums[j] * ratio`. The positions don't have to be next to each other. Equal values at different positions count separately.

<figure data-figure="question"></figure>

Return the count modulo `10^9 + 7`, or 0 when no subsequence fits.

## Constraints

- `3 <= nums.length <= 10^4`
- `1 <= ratio <= 10^4`
- `1 <= nums[i] <= 10^9`
