You are given an array `nums` of `n` positive integers. Take every non-empty contiguous piece of `nums` and add up its elements. That gives `n * (n + 1) / 2` sums, one per piece, and repeats count separately.

Put all of those sums in order from smallest to largest.

Given `left` and `right` (positions counted from 1), return the total of the sums at positions `left` through `right`, inclusive, in that ordered list. Since the total can be very large, return it modulo 10^9 + 7.

## Constraints

- `n == nums.length`
- `1 <= n <= 1000`
- `1 <= nums[i] <= 100`
- `1 <= left <= right <= n * (n + 1) / 2`
