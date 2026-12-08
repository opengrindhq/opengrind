You get two integer lists, `nums1` and `nums2`, both sorted in ascending order, and an integer `k`. Form every product `nums1[i] * nums2[j]`, one for each pair of positions (`i` in the first list, `j` in the second). The products are not necessarily distinct.

Return the `k`-th smallest of these products, counting from 1. Duplicates count separately.

## Constraints

- `1 <= nums1.length, nums2.length <= 5 * 10^4`
- `-10^5 <= nums1[i], nums2[j] <= 10^5`
- `1 <= k <= nums1.length * nums2.length`
- `nums1` and `nums2` are sorted in ascending order
