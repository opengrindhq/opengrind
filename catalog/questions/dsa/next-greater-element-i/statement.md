You get two lists of whole numbers, `nums1` and `nums2`. Within each list the values are distinct, and every value in `nums1` also appears in `nums2`.

For each value in `nums1`, find its place in `nums2`. Look at the values to its right in `nums2`, and take the first one that is larger than it. If no value to its right is larger, the answer for that value is -1.

Return one answer per value of `nums1`, in the order those values appear in `nums1`.

## Constraints

- `1 <= nums1.length <= nums2.length <= 1000`
- `0 <= nums1[i], nums2[i] <= 10^4`
- Within each list, no value appears twice.
- Every value in `nums1` appears in `nums2`.
