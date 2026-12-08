You are given an integer array `nums`.

In one operation, you may choose an index `i` that has not been picked before, select a prime number `p` strictly less than `nums[i]`, and replace `nums[i]` with `nums[i] - p`. You can perform this operation on as many distinct indices as you like, or none at all.

Return `true` if you can transform `nums` into a strictly increasing array, or `false` otherwise.

An array is strictly increasing if each element is strictly greater than the element before it.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
