You are given an array of positive integers `nums`, and two positive integers `k` and `p`.

A subarray is a run of one or more neighbouring elements. Two subarrays are the same when they hold the same values in the same order, even if they sit at different places in `nums`.

Return the number of distinct subarrays in which at most `k` elements are divisible by `p`.

In the picture below, `k` is 1 and `p` is 2, and the answer is 5: `[4]`, `[3]`, `[4, 3]`, `[3, 4]` and `[3, 4, 3]`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i], p <= 200`
- `1 <= k <= nums.length`
