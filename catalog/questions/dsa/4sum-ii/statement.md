You are given four lists of integers: `nums1`, `nums2`, `nums3` and `nums4`. Their lengths may differ. Values may repeat, and any of them can be negative.

Choose one position in each list: `i` in `nums1`, `j` in `nums2`, `k` in `nums3` and `l` in `nums4`. Count the tuples `(i, j, k, l)` where `nums1[i] + nums2[j] + nums3[k] + nums4[l]` is zero.

<figure data-figure="question"></figure>

Tuples with different positions count separately, even when their values are the same. Return the count, which is 0 if no tuple works.

## Constraints

- `1 <= nums1.length, nums2.length, nums3.length, nums4.length <= 200`
- `-2^28 <= nums1[i], nums2[i], nums3[i], nums4[i] <= 2^28`
