## Scan every value for each query

A search tree keeps its values in order, but a query rarely lands on one of them. It lands in a gap, and we need the value on each side of that gap.

The plain way ignores the order. Copy every value into a list. For each query, go through the whole list and keep two values: the largest at or below the query, and the smallest at or above it.

The picture below answers the three queries of the first example.

<figure data-figure="scan"></figure>

This is correct, because no value is skipped. But every query looks at all `n` values. With 100,000 values and 100,000 queries that is 10 billion looks. The time is O(n × q), where `q` is the number of queries, and the list takes O(n) space.

## Read the values in order, then search

We could use the tree's order and walk down from the root for each query. That looks at one node per level, which is quick when the tree is balanced. But the tree may be a single chain of 100,000 nodes. Then each walk can visit nearly all of them, and we are back to billions of looks.

So use the tree once. If the values lie in a row from smallest to largest, every query can search that row, whatever shape the tree had.

### Get the row without sorting

Everything on a node's left is smaller, and everything on its right is larger. So write down the left side, then the node, then the right side, and do the same inside each side. This is an in-order traversal.

In the picture below, nodes wait on a stack while their left side is written. Watch the row: each new value is larger than the last.

<figure data-figure="smallest-first"></figure>

The stack is a list in the code, not recursion. On a chain of 100,000 nodes, a recursive walk can run out of call stack.

### Find the edge by halving

In the row, the values at or below a query come first, and the larger ones follow. The colour changes once. Look at the middle value: it settles its own cell and everything on one side of it. Repeat on the cells still blank. This is a binary search.

The picture below answers one query, 6, on the same tree. It takes two searches, one for each answer. 6 is in the tree, so it must count in both.

<figure data-figure="halve"></figure>

The two searches differ in one sign. The first uses `value <= q`, so an equal value is orange. The second uses `value < q`, so an equal value is blue. Python's `bisect_right` and `bisect_left`, and C++'s `upper_bound` and `lower_bound`, do the same two searches.

### Every query uses the same row

The picture below runs all three queries of the first example.

<figure data-figure="each-query"></figure>

When no value is at or above the query, the second search ends one past the last cell. There is nothing to read there, so `upper` is `-1`. When no value is at or below it, `count` is 0 and `lower` is `-1`. Check both before reading the list.

### Why it's correct

The row holds every value, in order. So the last value at or below the query is the largest such value, and the first at or above it is the smallest. Each look colours only cells it is sure of, so neither edge can be skipped.

The usual mistake is to let an equal value count on one side only. The picture below shows it in a walk down the tree.

<figure data-figure="equal-skipped"></figure>

### Cost

Each node goes on the stack once and comes off once, so the walk is O(n). Each query makes two searches of about log n looks, 17 each for 100,000 values. The total time is O(n + q log n). The row and the stack take O(n) space.
