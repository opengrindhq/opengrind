## Scan each column

The answer goes column by column, but a tree has no columns. A node only knows its two children. So nodes that belong together in the answer can sit in different branches.

First give every node a place. The root is at column 0, row 0. A left child is one column left of its parent, and a right child is one column right. Both are one row down. One walk over the tree works out all the places.

Then build the answer one column at a time, from the leftmost to the rightmost. For each column, check every node and keep the ones in that column. Sort those by row, and then by value for nodes in the same row.

The picture below does this on the last example. The tinted nodes in the strip at the top are the ones the step keeps.

<figure data-figure="scan"></figure>

It is correct, and no column in the range is empty, because each step down the tree moves only one column. But every column checks all the nodes again.

With `w` columns that is `n × w` checks, plus the sorting: O(n × w + n log n) time. A chain that leans one way has as many columns as nodes, so 1,000 nodes cost a million checks. That still fits the limits here. The space is O(n).

## Sort one record per node

A node's place in the answer depends on three facts: its column, its row and its value. Once those are written down, the tree itself is no longer needed.

So walk the tree once, and write one record for each node: `(column, row, value)`. The picture below shows each record being written. Watch how a child's place comes from its parent's.

<figure data-figure="give-places"></figure>

The walk met column 0 as 7, 6, 2, and it met the 3 before the 5 above it. That doesn't matter, because every record holds its place. Now sort the records by column, then row, then value.

The sorted records are already in the order of the answer. Read through them once, and start a new list each time the column changes. For each record, the picture says why it comes next.

<figure data-figure="cut-columns"></figure>

### Why it is correct

The three sort keys are the three rules of the question, in the same order. Columns go left to right. Inside a column, rows go top to bottom. Inside a cell, the smaller value goes first. Sorting also puts each column's records side by side, so a column that has ended never comes back.

### Why the walk's own order isn't enough

It is tempting to skip the sort and trust a walk that goes level by level. Such a walk does meet higher rows first. But inside one cell it keeps left-to-right order, not value order.

The picture below runs that slip on `[4, 2, 7, null, 9, 5, null]`. Watch the shared cell.

<figure data-figure="walk-order"></figure>

A depth-first walk that drops the rows is worse. It can reach a low node in one branch before a higher one in another. On `[5, 3, 6, null, 8, null, 2, 4, 7]` it puts 7 ahead of 6 in column 1, though 6 is two rows higher.

### Cost

The walk visits each node once, and the last pass reads each record once. The sort costs the most, so this is O(n log n) time. The records and the stack take O(n) space.
