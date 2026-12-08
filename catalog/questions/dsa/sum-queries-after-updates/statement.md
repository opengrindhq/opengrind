You get two arrays of the same length. `nums1` holds only 0s and 1s. `nums2` holds whole numbers. You also get a list of queries, which you handle in order. Each query has one of three kinds:

- Kind 1, `[1, l, r]`: every entry of `nums1` from position `l` through position `r` switches: a 0 becomes a 1 and a 1 becomes a 0.
- Kind 2, `[2, p, 0]`: for every index `i`, add `nums1[i] * p` to `nums2[i]`. Use `nums1` as it stands at that moment.
- Kind 3, `[3, 0, 0]`: record the sum of all the values in `nums2`.

Return the recorded sums, in the order the kind 3 queries come. The sums can be larger than 32-bit integers.

Indexes start at 0.

## Constraints

- `1 <= nums1.length = nums2.length <= 10^5`
- `1 <= queries.length <= 10^5`
- Each query has exactly three values.
- For kind 1, `0 <= l <= r <= nums1.length - 1`.
- For kind 2, `0 <= p <= 10^6`.
- `0 <= nums1[i] <= 1`
- `0 <= nums2[i] <= 10^9`
