## Check every subsequence

Each subset of positions gives one subsequence. Keep the subsets whose values are strictly increasing, find the greatest length, and count how many subsets reach it. With 2,000 numbers there are far too many subsets to check, so this is O(2ⁿ · n) time and is only practical for very short lists.

## Compare with earlier positions

For each position `i`, look at every earlier position `j` with a smaller value. A run that ends at `j` can be extended by `i`, so the best length at `i` is one more than the best length at `j`. The count at `i` is the sum of the counts at every `j` that gives that best length. If one earlier position is better than the rest, its count replaces the old one. If two tie, both counts add up. This is O(n²) time and O(n) space.

## Fenwick tree over values

The pairwise method asks, for each position, a question about all smaller values. A Fenwick tree answers that question quickly. First give each distinct value a rank from 1 upward. Keep a tree over the ranks, where each node holds the best length and the count for values in its range.

For each number, read the best length and count over the smaller ranks. If nothing is smaller, the new run has length 1 and count 1. Otherwise its length is one more than the best, and its count is the count read. Store that pair at the number's own rank, adding counts when the length ties. The final answer comes from the whole tree. This is O(n log n) time and O(n) space.

Walkthrough on `nums = [4, 10, 4, 3, 8, 9]`, showing (length, count) at each position:

| Position | Value | Best smaller earlier | Length, count |
|---|---|---|---|
| 0 | 4 | none | 1, 1 |
| 1 | 10 | 4 at 0 | 2, 1 |
| 2 | 4 | none (4 is not smaller than 4) | 1, 1 |
| 3 | 3 | none | 1, 1 |
| 4 | 8 | 4 at 0, 4 at 2, 3 at 3, each length 1 | 2, 3 |
| 5 | 9 | 8 at 4, length 2 and count 3 | 3, 3 |

The longest length is 3, held only at position 5 with count 3. The answer is 3.
