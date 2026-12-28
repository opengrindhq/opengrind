## Check every pair

A query sets two thresholds, and a pair must reach both. The pair with the largest sum may miss one of them, so we can't just remember the largest sum.

The simplest way is to scan. For each query, look at every pair, skip those that miss a threshold, and keep the largest sum.

The picture below does this for the first example. Each pair is a dot: first value across, second value up. A query then asks about one corner of that plane.

<figure data-figure="corners"></figure>

This is correct, because no pair is skipped. But 100,000 queries on 100,000 pairs make 10 billion checks. That is O(n · q) time, which is too slow, and O(1) space beyond the answers.

## Sweep by the first value

Every query scans the pairs from nothing. Yet the queries are all known at the start, so we may answer them in any order that helps.

Take the highest first threshold first. As that threshold falls, new pairs reach it, and no pair ever drops out. A pair that reached 6 also reaches 2.

So sort the queries by first threshold and the pairs by first value, both highest first. Before each query, let in the pairs that now reach its threshold. In the picture below, watch the shaded side grow.

<figure data-figure="joining"></figure>

Each pair joins once, and the first threshold is dealt with. This is called a sweep. What is left is the second threshold: which joined pair has the largest sum among those with second value `y` or more?

### Finding the best sum quickly

Scanning the joined pairs would be slow again. So keep best sums for groups of second values, and let each query read only a few groups.

Give the highest second value place 1, the next one place 2, and so on. A second threshold then keeps places 1 up to some last place. Cut the places into overlapping blocks, and let each block remember its best sum. This is a Fenwick tree, also called a binary indexed tree. The picture below shows which blocks to read and which to update.

<figure data-figure="blocks"></figure>

In code, block `i` covers `i & -i` places. The picture below puts the two halves together on the first example. Each step adds one pair or answers one query.

<figure data-figure="best-in-blocks"></figure>

The answers appear in sweep order, so write each one at its query's original index.

### Why it is right

When a query is answered, the joined pairs are exactly those that reach its first threshold. The blocks it reads cover exactly the places that reach its second. So the best sum among those blocks belongs to a pair that reaches both, and no such pair is left out. If none exists, the blocks still hold -1.

A block's best sum only ever rises, because pairs never leave. That is why keeping one number per block is enough.

### The traps

- Forgetting the second threshold fails on `nums1 = [9, 1]`, `nums2 = [1, 8]` and the query `[1, 5]`. The answer is 9, not 10, because the pair (9, 1) has too small a second value.
- Writing `>` where the task says "at least" fails on the third example. The pair (3, 3) reaches the query `[3, 3]` exactly, so the answer is 6, not -1.

### The cost

Sorting takes O(n log n + q log q). Each pair updates at most about log₂ n blocks, 17 for 100,000 pairs, and each query reads no more than that. The total is O((n + q) · log(n + q)) time. The sorted orders, the blocks and the answers take O(n + q) space.
