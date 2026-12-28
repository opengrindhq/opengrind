You have two lists of positive integers, `nums1` and `nums2`, of the same length. Position `i` has a gap: the absolute difference between `nums1[i]` and `nums2[i]`. The total is the sum of all the gaps.

<figure data-figure="question"></figure>

You may change at most one position of `nums1`, by replacing its value with a copy of another value from `nums1`. Values can repeat, and changing nothing is allowed.

Find the smallest total you can reach. It can be very large, so return it modulo `1000000007`.

## Constraints

- `nums1.length == nums2.length`
- `1 <= nums1.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^5`
