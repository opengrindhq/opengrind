You get two lists of integers, `nums1` and `nums2`. The list `nums2` is two values shorter than `nums1`.

Build a candidate from `nums1` in two steps. First, delete exactly two values. Then add the same integer `x` to each value that is left. The number `x` may be negative or zero.

The candidate works when it holds the same values as `nums2`, with the same count of each value, in any order.

Return the smallest `x` that makes the candidate work. For the given input at least one such `x` always exists.

## Constraints

- `3 <= nums1.length <= 200`
- `nums2.length` is `nums1.length - 2`
- `0 <= nums1[i] <= 1000` and `0 <= nums2[i] <= 1000`
- At least one integer `x` makes the candidate match `nums2`.
