## Walk the whole tree on every call

Keep the root and a position. Each call rebuilds the sorted values by walking the tree, then reads or moves the position. The answers are right, because the sorted values never change. But each call costs O(n), so many calls over a large tree are too slow. The walk also must be iterative: a recursive walk on a chain of 100,000 nodes runs too deep.

## Store the values once, then move an index

The constructor walks the tree once, left side first, then the node, then the right side. That visits the values in increasing order, so the walk fills a list in sorted order. Keep an index that starts at minus one, which is just before the first value.

- `has_next` checks that the index plus one is inside the list.
- `next` moves the index forward and returns that value.
- `has_prev` checks that the index is at least one, so a value lies before it.
- `prev` moves the index back and returns that value.

Building costs O(n) time and space. Each call costs O(1).

## Walk through example 3

The tree is 10 at the root, 5 on the left, 15 on the right, with 12 and 20 below 15. The walk stores 5, 10, 12, 15, 20. Three `next` calls move the index to 12. Two `prev` calls return 10 and then 5. `has_prev` is then false, because the index is zero.
