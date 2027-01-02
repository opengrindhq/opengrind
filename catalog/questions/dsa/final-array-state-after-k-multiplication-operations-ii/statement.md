You are given an array `nums` of positive integers, a number `k` and a `multiplier`. Carry out `k` steps on `nums`. In each step:

1. Find the smallest number in the array. If several are tied for smallest, take the one that comes first.
2. Replace it with that number times `multiplier`.

After all `k` steps, reduce every number modulo `10^9 + 7`. Reduce only at the very end: every step compares the full numbers. Return the final array, with each number at its original index.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
- `1 <= multiplier <= 10^6`
