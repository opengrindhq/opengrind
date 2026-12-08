## Try every pair among the first k

Only the first k values of each list can appear in the answer. If a value sits at position k or later in its list, every pair it forms has at least k other pairs with a sum no larger (swap it for each of the first k values of its own list), so the answer can always avoid it.

Make all k times k pairs from those prefixes, keep the k smallest sums, and return them. This is correct, but with k = 10,000 it looks at 100 million pairs: O(k² log k) time and O(k) space.

## Merge the rows with a heap

Think of the pairs as a grid. Row i holds nums1[i] paired with each value of nums2, in order. Along a row the sums only grow, so the smallest pair not yet taken is always the front pair of some row.

Put the front pair of each of the first k rows into a min-heap, keyed by the sum. Each step pops the smallest entry, records it, and pushes the next pair from the same row. After k steps the recorded pairs are the answer: O(k log min(n, k)) time, where n is the length of nums1.

Walk through the first example, `nums1 = [1, 4, 9]` and `nums2 = [2, 3, 8]`, with k = 4. The heap starts with the fronts [1, 2] = 3, [4, 2] = 6 and [9, 2] = 11.

| Step | Pop (sum) | Record | Push next in row |
|---|---|---|---|
| 1 | [1, 2] (3) | [1, 2] | [1, 3] (4) |
| 2 | [1, 3] (4) | [1, 3] | [1, 8] (9) |
| 3 | [4, 2] (6) | [4, 2] | [4, 3] (7) |
| 4 | [4, 3] (7) | [4, 3] | [4, 8] (12) |

The four recorded pairs are the answer.
