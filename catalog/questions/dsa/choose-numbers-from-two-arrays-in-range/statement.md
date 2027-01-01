You are given two lists of whole numbers, `nums1` and `nums2`, with the same length `n`.

Pick a range of consecutive indices, from `l` to `r`, where `l <= r`. For every index `i` in the range, take exactly one of the two numbers there: `nums1[i]` or `nums2[i]`. The choices for one range form a split.

A split is good when the numbers taken from `nums1` add up to the same total as the numbers taken from `nums2`. A side with nothing taken adds up to 0.

<figure data-figure="question"></figure>

Two splits are different if their ranges differ, or if some index takes its number from a different list. This holds even when the two numbers at that index are equal.

Count the good splits over all ranges, and return the count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 200`
- `0 <= nums1[i], nums2[i] <= 9`
