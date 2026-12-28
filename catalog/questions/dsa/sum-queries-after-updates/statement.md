You get two arrays of the same length, `nums1` and `nums2`, and a list of queries. `nums1` holds only 0s and 1s. Handle the queries in order. Each one is of three kinds:

- `[1, l, r]`: flip every entry of `nums1` from index `l` through index `r`, both included. A 0 becomes a 1, and a 1 becomes a 0.
- `[2, p, 0]`: for every index `i`, add `nums1[i] * p` to `nums2[i]`. Use `nums1` as it stands at that moment.
- `[3, 0, 0]`: record the sum of all the values in `nums2`.

<figure data-figure="question"></figure>

Return the recorded sums, in the order they were recorded. If no query asks for a sum, return an empty list.

Indexes start at 0. A sum can be too large for a 32-bit integer, but always fits in 64 bits.

## Constraints

- `1 <= nums1.length = nums2.length <= 10^5`
- `1 <= queries.length <= 10^5`
- Each query has exactly three values.
- For kind 1, `0 <= l <= r <= nums1.length - 1`.
- For kind 2, `0 <= p <= 10^6`.
- `0 <= nums1[i] <= 1`
- `0 <= nums2[i] <= 10^9`
