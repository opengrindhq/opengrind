## Try every pair among the first k

Two lists of 100,000 values make 10 billion pairs. We want at most 10,000 of them, so most pairs should never be looked at.

Picture the pairs as a grid. Each value of `nums1` gets a row, and each value of `nums2` gets a column. A cell holds the sum of the two.

The first `k` rows are enough. Any cell below them has `k` cells above it in its column, and those sums are no larger. So we can always fill the answer without it. The same holds for the first `k` columns.

The simplest method works out every sum that is left and keeps the `k` smallest seen so far. The picture below does this for `k = 5`, one row at a time.

<figure data-figure="every-sum"></figure>

The green cells settle after two rows, yet the other three rows still have to be worked out. In code, the kept sums sit in a heap with the largest in front. When a new sum makes one too many, the largest leaves.

With `k = 10,000` that is 100 million sums. The time is O(k² log k), since each sum goes through a heap of `k`. The heap holds at most `k` sums and we keep one row at a time, so the space is O(k).

## Merge the rows with a heap

Both lists are sorted, so the sums never fall as you read along a row. Whatever is left of a row, its first cell is its smallest. Call that cell the row's front.

So the smallest sum not yet taken is always at one of the fronts. No other cell needs a look.

A min-heap is a structure that hands back its smallest entry quickly. Put the front of each of the first `k` rows in one. Then take the smallest, and put in the next sum of the same row. Repeat until `k` pairs are taken. This is a k-way merge: many sorted lists merged by comparing only their fronts.

The picture below runs it on the same grid. Watch which row each sum comes from, and how much of the grid stays blank.

<figure data-figure="fronts"></figure>

### Why nothing is missed

Each cell still untaken is either a front or comes after one in its row. Its sum is no smaller than that front, and the heap gives the smallest front of all. So no cell left behind can beat the one we take.

The row can change at any step. Following only the first row misses this. On `nums1 = [1, 2]`, `nums2 = [1, 50]` and `k = 2`, that mistake takes `[1, 1]` and then `[1, 50]`. The second pair should be `[2, 1]`.

Repeated values make separate pairs. On `nums1 = [2, 2]`, `nums2 = [3]` and `k = 2`, the answer is `[2, 3]` twice. So each heap entry holds the two positions, not only the values.

A sum lies between -2 billion and 2 billion, which just fits in 32 bits. In the first approach, two sums in the heap can be 4 billion apart, which doesn't. So compare sums there directly, and never by subtracting in 32 bits. The code here keeps sums in 64 bits, which is safe either way.

### Cost

Let `n` be the length of `nums1`. The heap holds one front for each of the first `k` rows, so at most `min(n, k)` entries. We take `k` pairs, and each one costs one removal and at most one insertion. That is O(k log min(n, k)) time, however long `nums2` is. The space is O(min(n, k)) besides the answer.
