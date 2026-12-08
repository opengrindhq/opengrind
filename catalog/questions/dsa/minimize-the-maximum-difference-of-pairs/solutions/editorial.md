## Table over the sorted values

Sort the values. Build a table where row `k` holds the smallest widest gap that makes `k` pairs from the values seen so far. For each new value there are two choices: it stays unpaired, or it pairs with the value just before it. Pairs of neighbours are always enough, because any set of pairs can be rearranged that way without making the widest gap larger.

The table has one cell per value per pair count, so this is O(n * p) time and O(p) space. With 100,000 values and p near 50,000 it does billions of steps, so it is far too slow at the limits.

## Search on the gap, with a greedy count

The answer is some gap `g`. Ask a simpler question: if every pair may have a gap of at most `g`, how many separate pairs can we make? Sort the values and walk from left to right. When the value and the one after it fit under `g`, pair them and skip both. Otherwise skip the first one. Taking the earliest fitting pair never blocks more pairs than it adds, so this count is the most possible.

If the count reaches `p` for some gap, every larger gap also reaches it. So the smallest working gap is found by binary search between 0 and the spread of the values. Sorting costs O(n log n). Each candidate gap costs one linear pass, and about 30 candidates are tried for values up to 10^9. The total is O(n log n + n log C) time and O(n) space.

Walkthrough on the first example, `nums = [6, 1, 9, 2, 6, 4]` and `p = 2`. Sorted, the values are `1, 2, 4, 6, 6, 9`. A gap of 0 pairs only the two 6s, which is one pair, not enough. A gap of 1 pairs 1 with 2 and the two 6s, which is two pairs. The answer is 1.
