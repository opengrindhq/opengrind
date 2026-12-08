You have two lists of integers, `nums1` and `nums2`. Both are sorted from smallest to largest.

`nums1` has length `m + n`. Its first `m` values are real values. Its last `n` slots are empty placeholders that hold `0` and mean nothing. `nums2` holds exactly `n` values.

Merge both lists so that `nums1` ends up holding every value, sorted from smallest to largest. Do not return a new list. Write the result into `nums1`.

## Constraints

- `nums1.length == m + n`
- `nums2.length == n`
- `0 <= m, n <= 200`
- `1 <= m + n <= 200`
- `-10^9 <= nums1[i], nums2[j] <= 10^9`
