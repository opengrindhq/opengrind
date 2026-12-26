You are given an array `nums` of `n` positive integers. Take every non-empty contiguous piece of `nums` (a subarray) and add up its elements. That gives `n * (n + 1) / 2` sums, one per piece. Pieces with equal sums each keep a place of their own.

Put all of those sums in order from smallest to largest. Positions in this sorted list count from 1.

Given `left` and `right`, return the total of the sums at positions `left` to `right`, both included. The total can be very large, so return it modulo 10^9 + 7.

<figure data-figure="question"></figure>

## Constraints

- `n == nums.length`
- `1 <= n <= 1000`
- `1 <= nums[i] <= 100`
- `1 <= left <= right <= n * (n + 1) / 2`
