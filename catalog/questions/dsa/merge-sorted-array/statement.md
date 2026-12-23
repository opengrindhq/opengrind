You get two lists of integers, `nums1` and `nums2`. The values in each are sorted from smallest to largest, and can repeat.

`nums1` has `m + n` slots. The first `m` hold its real values. The last `n` are free: they hold `0` as a placeholder, not as a value. `nums2` holds `n` values. Either `m` or `n` can be zero.

Merge the two lists into `nums1`, so that it holds all `m + n` values, sorted from smallest to largest.

<figure data-figure="question"></figure>

Change `nums1` in place. Return nothing.

## Constraints

- `nums1.length == m + n`
- `nums2.length == n`
- `0 <= m, n <= 200`
- `1 <= m + n <= 200`
- `-10^9 <= nums1[i], nums2[j] <= 10^9`
