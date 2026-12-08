You are given an array `nums` and an integer `threshold`. A subarray is a non-empty, contiguous part of `nums`.

Call a subarray of length `size` good when every element `x` in it satisfies `x * size > threshold`.

Return the length of any good subarray. If no good subarray exists, return -1.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= threshold <= 10^9`
