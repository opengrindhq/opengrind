You are given two lists of whole numbers, `nums1` and `nums2`, with the same length `n`.

Pick a range of consecutive indices `l` to `r`, where `l <= r`. For every index in the range, take exactly one of the two numbers there: either `nums1[i]` or `nums2[i]`. The choices made for one range form a split. A split is good when the numbers taken from `nums1` add up to the same total as the numbers taken from `nums2`. A side with no numbers taken adds up to 0.

Two splits are different when some index is taken from a different list. The same range with a different split counts as a different way, and so does a different range.

Count the good splits over every range. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 200`
- `0 <= nums1[i] <= 9` and `0 <= nums2[i] <= 9`
- The answer is returned modulo `10^9 + 7`.
