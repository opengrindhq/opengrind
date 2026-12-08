You get two arrays of positive integers, `nums1` and `nums2`.

Count the triplets of two kinds:

- A triplet of the first kind is one index `i` in `nums1` together with two different indexes `j < k` in `nums2`, where the square of `nums1[i]` equals `nums2[j]` times `nums2[k]`.
- A triplet of the second kind is one index `i` in `nums2` together with two different indexes `j < k` in `nums1`, where the square of `nums2[i]` equals `nums1[j]` times `nums1[k]`.

Return the total number of triplets of both kinds.

## Constraints

- `1 <= nums1.length, nums2.length <= 1000`
- `1 <= nums1[i], nums2[i] <= 10^5`
