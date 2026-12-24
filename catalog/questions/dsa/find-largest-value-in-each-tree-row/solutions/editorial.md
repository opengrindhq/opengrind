## Scan the whole tree for each row

Finding the largest of a few values is easy. The hard part is knowing which values share a row. The tree links each parent to its children, but nothing links two nodes in the same row.

The simplest plan asks for one row at a time. For row 0, walk the whole tree, noting how deep each node is, and keep the largest value at depth 0. Then walk it again for row 1, and so on. Stop at the first row that has no nodes.

The picture below runs this on the first example. Each step is one whole walk. Watch how much of the tree is tinted for each value found.

<figure data-figure="rescan"></figure>

It is correct, because every walk sees every node. But it walks the tree once for every row, and once more to find the end. A chain of 10,000 nodes has 10,000 rows, so that is about 100 million node visits.

That is O(n × h) time, where `h` is the number of rows. The stack of nodes still to visit takes O(h) space.

## Walk one row at a time

Every node below the root is a child of a node one row up. So while we read one row, we can collect the whole next row.

Keep the current row in a list, `row`, starting with the root. Read each node in it once and do two things. Compare its value with `best`, the largest so far in this row. Then add its children to a new list, `next_row`.

When the row is done, write down `best`, and `next_row` becomes the current row. Stop when it comes out empty.

The picture below runs this on the larger tree of the fourth example, one node per step. Watch the orange nodes: they are gathered while one row is read, and they are the next row when it ends.

<figure data-figure="row-by-row"></figure>

Walking a tree one row at a time like this is called breadth-first search, or BFS. It is often written with a single queue, a line of waiting nodes. Keeping each row in its own list shows where a row ends.

### Why it's correct

The root is the whole of row 0. If `row` holds one complete row, then `next_row` gets every child of it, and those are exactly the row below. So every node is compared once, in its own row.

The order inside a row doesn't matter, because we want the largest and not the last. Taking the last node fails on `[1, 9, 2, null, null, 7]`: row 1 holds 9 and 2, and the last is 2.

### Where best starts

It is tempting to start `best` at 0. But a row can hold only negative values, and then none of them beats 0. The picture below shows it on a tree of three nodes.

<figure data-figure="zero-start"></figure>

So start `best` at the first value of the row. It must start again for every row, or a large value higher up would hide the rows below it.

### Cost

Each node joins one row and is read once, so the time is O(n).

The extra space is two neighbouring rows, so it is O(w), where `w` is the number of nodes in the widest row. In a full tree the last row holds about half the nodes, so in the worst case that is O(n). There is no recursion, so a very deep tree is safe.
