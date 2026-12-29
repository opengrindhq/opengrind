## Scan the tree for each query

One query is easy: visit every node and count the values inside the range. But there are up to 100,000 queries, and each one asks about a different range.

The picture below answers the three queries of the first example this way.

<figure data-figure="scan"></figure>

This is correct, because no node is skipped. But every query checks all `n` nodes. With 100,000 nodes and 100,000 queries, that is 10 billion checks. The time is O(n × q), where `q` is the number of queries. The nodes still to visit take up to O(n) space.

## Sorted values and two binary searches

We could use the tree's order to skip some nodes. If a node is below the range, so is its whole left side. That still visits every node inside the range, and a wide range holds most of the tree. On a tree that is one long chain, even a narrow range can take a walk past nearly every node.

Think of the values in a row, smallest to largest. Now the values inside any range sit side by side. We only need to know where that block starts and ends, and the tree can give us this row in one walk.

### Get the row without sorting

Everything on a node's left is smaller, and everything on its right is larger. So write down the left side, then the node, then the right side, and do the same inside each side. This is an in-order traversal.

In the picture below, nodes wait on a stack while their left side is written. Watch the row: each new value is larger than the last.

<figure data-figure="smallest-first"></figure>

The stack is a list in the code, not recursion. On a chain of 100,000 nodes, a recursive walk can run out of call stack.

### Find each end by halving

For the range 6 to 8, count the values at or below 8. Then take away the values below 6. What is left is the range.

Each of those counts is a binary search. Look at the middle value: it settles its own cell and everything on one side of it. Repeat on the cells still blank.

<figure data-figure="halve"></figure>

The two searches differ in one sign, because both ends of the range count. The first uses `value < start`, so a value equal to the low end is not taken away. The second uses `value <= end`, so a value equal to the high end is counted. Python's `bisect_left` and `bisect_right`, and C++'s `lower_bound` and `upper_bound`, do the same two searches.

### Every query uses the same row

The picture below runs the three queries of the first example. The second one, 10 to 15, has a node at each end, and both are counted.

<figure data-figure="each-query"></figure>

If no node is inside, both counts are equal and the answer is 0. No special case is needed.

### Why it's correct

The row holds every value once, in order. The values at or below the high end are the inside ones plus the ones below the low end. Subtracting the second group leaves exactly the inside ones.

One tempting shortcut skips everything under a node that is outside the range. Take the range 6 to 8 on the same tree. The root, 10, is outside, so the shortcut returns 0. But 7 sits below it, and the answer is 1.

### Cost

Each node goes on the stack once and comes off once, so the walk is O(n). Each query makes two searches of about log n looks, 17 each for 100,000 values. The total time is O(n + q log n). The row and the stack take O(n) space.
