You are given a list of positive integers `nums` and a positive integer `k`.

A subsequence is some of the values, one or more, kept in their original order. Any of the others can be skipped. It is valid when each value is larger than the one before it in the subsequence, by at most `k`.

<figure data-figure="question"></figure>

Return the number of values in the longest valid subsequence.

`nums` can hold the same value more than once, but a value can't follow an equal one.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= k <= 10^5`
