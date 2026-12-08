Two integer arrays, `nums1` and `nums2`, each hold `n` entries, and a positive integer `k` is also given.

Work through the positions one at a time. For position `i`, gather the `nums2` values sitting at positions whose `nums1` entry is strictly below `nums1[i]`. Pick no more than `k` of those values, aiming for the biggest total possible. Store that total as `answer[i]`, using `0` when there are no such values.

Return `answer`.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^6`
- `1 <= k <= n`
