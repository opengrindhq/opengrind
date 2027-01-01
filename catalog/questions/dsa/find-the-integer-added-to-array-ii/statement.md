You get two lists of integers, `nums1` and `nums2`. The list `nums2` is two values shorter than `nums1`. Values may repeat in either list.

Build a candidate from `nums1` in two steps. First, delete exactly two values. Then add the same integer `x` to each value that is left. The integer `x` may be negative or zero.

The candidate works when it holds the same values as `nums2`, with the same count of each value, in any order.

<figure data-figure="question"></figure>

Return the smallest `x` that makes a candidate work. At least one such `x` always exists.

## Constraints

- `3 <= nums1.length <= 200`
- `nums2.length` is `nums1.length - 2`
- `0 <= nums1[i] <= 1000` and `0 <= nums2[i] <= 1000`
- At least one integer `x` makes a candidate match `nums2`.
