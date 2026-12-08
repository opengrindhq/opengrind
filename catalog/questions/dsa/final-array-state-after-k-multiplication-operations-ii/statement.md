You are given an array `nums`, a number `k` and a `multiplier`. Carry out `k` steps on `nums`. In each step, find the smallest number in the array. If several numbers are tied for smallest, take the one that comes first. Replace it with that number times `multiplier`.

After the `k` steps, reduce every number modulo `10^9 + 7`. Reduce only at the very end, not during the steps. Return the final array, in the same order as `nums`.

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
- `1 <= multiplier <= 10^6`
