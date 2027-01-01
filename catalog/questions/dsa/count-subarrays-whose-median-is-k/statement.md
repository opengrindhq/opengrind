You get a list `nums` of `n` numbers. It holds each whole number from 1 to `n` exactly once, in some order. You also get a number `k` from that range.

A subarray is a run of one or more neighbouring values. Its median is the middle value once its values are sorted. When the length is even there are two middle values, and the median is the left one, which is the smaller.

<figure data-figure="question"></figure>

Return how many subarrays have median `k`.

## Constraints

- `n == nums.length`
- `1 <= n <= 10^5`
- `1 <= nums[i], k <= n`
- The values in `nums` are distinct.
