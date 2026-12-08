## Scan the whole tree for each row

Row `d` is the set of nodes at depth `d`. For each row, walk the whole tree, keep the largest value among the nodes at depth `d`, and stop when a row has no nodes. Every answer is right, but the same tree is walked once per row. The cost is O(n × h) for `n` nodes and height `h`, and a tree that is one long chain makes that cost large.

## Walk one row at a time

Start with the root as the current row. The largest value of the row is the answer for that row. Then collect every child of the row's nodes, in order, as the next row. Repeat until no nodes are left.

Walk through `root = [4, 1, 6, null, 8, 9, null]`:

- Row 0 is `4`. Its largest is 4. Its children are `1` and `6`.
- Row 1 is `1, 6`. Its largest is 6. The children are `8` (under 1) and `9` (under 6).
- Row 2 is `8, 9`. Its largest is 9. It has no children, so the walk stops.

The answer is `[4, 6, 9]`.

Each node joins one row and is read once, so time is O(n). The queue holds at most one row at a time, so space is O(w), where w is the widest row. Nothing is walked twice, and the depth of the tree never needs a recursive call, so a long chain is no problem.
