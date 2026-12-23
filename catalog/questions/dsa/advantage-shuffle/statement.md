You are given two lists of whole numbers of the same length, `nums1` and `nums2`. Position `i` is a win when `nums1[i]` is bigger than `nums2[i]`; a tie is not a win.

Rearrange `nums1` to win as many positions as possible. `nums2` stays in its original order.

<figure data-figure="question"></figure>

Return the rearranged `nums1`. If several arrangements have the most wins, return any of them.

## Constraints

- `1 <= nums1.length <= 10^5`
- `nums2.length == nums1.length`
- `0 <= nums1[i], nums2[i] <= 10^9`
