You are given an array of integers `nums` of length `n`, and an integer `k`.

A split point `p`, with `1 <= p < n`, cuts the array into two parts: the first `p` numbers, and the rest. It works when both parts have the same sum.

<figure data-figure="question"></figure>

You may change one element of `nums` to `k`, or change nothing. Return the largest number of split points that can work at the same time.

## Constraints

- `n == nums.length`
- `2 <= n <= 10^5`
- `-10^5 <= k <= 10^5`
- `-10^5 <= nums[i] <= 10^5`
