You have two integer arrays, `nums1` and `nums2`, of the same length `n`. Values can repeat.

One swap picks two indices `i` and `j`, counted from 0, and exchanges the values of `nums1` there. It costs `i + j`. You can make any number of swaps, in any order, and `nums2` never changes.

<figure data-figure="question"></figure>

After all your swaps, `nums1[i]` must differ from `nums2[i]` at every index `i`. Return the least total cost that makes this true. If it's true from the start, the cost is `0`. If no swaps can make it true, return `-1`.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^5`
