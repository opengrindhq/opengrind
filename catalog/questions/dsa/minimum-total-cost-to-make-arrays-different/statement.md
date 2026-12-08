You have two arrays, `nums1` and `nums2`, of the same length `n`. You may swap the values at any two indices of `nums1`. A swap of indices `i` and `j` costs `i + j`. You can make as many swaps as you like, in any order.

Find the least total cost of swaps that leaves `nums1[i] != nums2[i]` at every index `i`. Return that cost, or `-1` if no sequence of swaps can do it.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= n`
