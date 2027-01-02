You are given two lists of integers, `nums1` and `nums2`, both of length `n`.

One swap picks an index `i` and trades `nums1[i]` with `nums2[i]`. Values never move to another index.

You want both of these to be true at the end:

- `nums1[n - 1]` is the largest value in `nums1`.
- `nums2[n - 1]` is the largest value in `nums2`.

Other values may be equal to the largest. Return the fewest swaps that make both true, which may be `0`. Return `-1` if no swaps can.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == nums1.length == nums2.length <= 1000`
- `1 <= nums1[i], nums2[i] <= 10^9`
