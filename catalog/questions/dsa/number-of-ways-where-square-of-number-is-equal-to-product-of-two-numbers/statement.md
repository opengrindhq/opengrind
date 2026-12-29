You get two arrays of positive integers, `nums1` and `nums2`. Values may repeat.

Count the triplets of two kinds:

- **First kind:** an index `i` in `nums1` and two indexes `j < k` in `nums2`, where `nums1[i]` squared equals `nums2[j] * nums2[k]`.
- **Second kind:** an index `i` in `nums2` and two indexes `j < k` in `nums1`, where `nums2[i]` squared equals `nums1[j] * nums1[k]`.

<figure data-figure="question"></figure>

Triplets are told apart by their positions, not their values. Equal numbers at different positions make different triplets.

Return the total number of triplets of both kinds, or `0` if there are none.

## Constraints

- `1 <= nums1.length, nums2.length <= 1000`
- `1 <= nums1[i], nums2[i] <= 10^5`
