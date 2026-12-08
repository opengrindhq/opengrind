You get four integer lists `nums1`, `nums2`, `nums3` and `nums4`, all of the same length `n`. Count the tuples `(i, j, k, l)` where `nums1[i] + nums2[j] + nums3[k] + nums4[l]` equals zero. Each index can be any position in its own list, and the same values can appear in more than one tuple at different positions.

Return that count.

## Constraints

- `n == nums1.length == nums2.length == nums3.length == nums4.length`
- `1 <= n <= 200`
- `-2^28 <= nums1[i], nums2[i], nums3[i], nums4[i] <= 2^28`
