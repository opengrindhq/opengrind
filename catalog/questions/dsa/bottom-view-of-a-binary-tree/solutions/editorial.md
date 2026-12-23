## One level-order pass, the last node per column wins

A tree links a parent to its children. It doesn't link a node to the others in its column, and those can hang from a different side of the root.

Finding each node's column is easy. Start at 0, take one away for each step left, and add one for each step right. The hard part is choosing which node of a column to show.

A tempting plan is one slot per column, with every node written over the last. It works only if the node we want is always written last. The picture below tries it with a depth-first walk, which goes all the way down the left side before the right. Watch the slot of column 1.

<figure data-figure="depth-first"></figure>

The walk met 40, three levels down, before 70, which is only one level down. So 70 was written over it.

### Visit the levels in order

The plan is fine. The order is wrong. We want deeper nodes to come later, and on a tie, the node further right to come later.

Visiting the tree one level at a time, each level left to right, does exactly that. This is called level-order traversal, or breadth-first search (BFS).

It needs a queue, a line where the first in is the first out. Take the front node, write its value into its column's slot, and add its children at the back. Each child carries its own column: `col - 1` on the left, `col + 1` on the right. In the code, `seen` is the map from a column to the value in its slot.

The picture below runs this on the same tree. This time 70 is written before 40.

<figure data-figure="level-order"></figure>

At the end, read the slots from the lowest column to the highest.

### Why it's correct

Take any two nodes in one column. If one is deeper, its whole level comes later, so it is written later. If they tie on depth, the one further right is written later. So the last value written in a column is the one the rule asks for.

Two near-misses change only the overwriting:

- Keeping the first node of each column gives the view from above. On `[1, 2, 6, null, 4, null, null, null, 5]` it returns `[2, 1, 6]`, not `[2, 4, 5]`.
- Overwriting only when a node is strictly deeper gets ties wrong. On `[1, 2, 3, null, 4, 5]` it shows 4 in column 0, but 5 is further right.

### Cost

Each node joins the queue once and leaves it once, so the walk takes O(n) time for n nodes. The columns then have to be put in order, by a sort or a sorted map. A chain that only goes one way has n columns, so the total is O(n log n) at worst.

The queue and the map each hold at most n entries, so the space is O(n).
