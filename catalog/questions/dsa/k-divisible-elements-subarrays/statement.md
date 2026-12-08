You are given an array of whole numbers `nums`, and two whole numbers `k` and `p`.

A subarray is a run of neighbouring elements, at least one long. Two subarrays count as the same when they have the same length and the same values in the same order, even if they sit at different places in `nums`.

Count the distinct subarrays in which at most `k` elements are divisible by `p`. Return that count.

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i], p <= 200`
- `1 <= k <= nums.length`
