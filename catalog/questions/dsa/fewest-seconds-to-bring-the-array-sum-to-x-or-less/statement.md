You have two lists of integers of the same length, `nums1` and `nums2`, and a limit `x`.

Every second, two things happen in order:

1. Each value `nums1[i]` grows by `nums2[i]`.
2. You may reset one value of `nums1` to zero. A reset value keeps growing in later seconds.

Return the fewest seconds after which the sum of `nums1` can be at most `x`, or -1 if that is never possible. If the sum is at most `x` at the start, the answer is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums1.length <= 10^3`
- `nums1.length == nums2.length`
- `1 <= nums1[i] <= 10^3`
- `0 <= nums2[i] <= 10^3`
- `0 <= x <= 10^6`
