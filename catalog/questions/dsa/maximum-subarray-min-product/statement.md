The min-product of a list is its smallest value multiplied by the sum of all its values.

Given an array `nums`, pick any non-empty contiguous part of it and compute its min-product. Find the largest min-product over all such parts. Find that largest value before taking the remainder, then return it modulo `10^9 + 7`.

Every test is built so that the largest min-product, before the remainder is taken, fits in a 64-bit signed integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^7`
