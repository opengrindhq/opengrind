## Search for the starts

Checking one diagonal is easy: go down its right children and compare each value with the first. The hard part is knowing where the diagonals start. A node doesn't say whether it is a left child or a right child.

A diagonal starts at a node that is nobody's right child. So the plain way is to put every node in a list and search it. For each node, look for one whose right child it is. If there is none, the node is the top of a diagonal, and we go down from it and check.

The picture below runs this on the fourth example. Each filled cell of the grid is one node looked at. Watch the rows of the nodes that start a diagonal: each one is full.

<figure data-figure="search-tops"></figure>

It is correct, but it is slow. In a full tree about half of the nodes are tops, and each top costs a search of the whole list. With 100,000 nodes that is about 5 billion looks. The time is O(n²), and the list of nodes takes O(n) space.

## Walk each diagonal once

We don't have to search for the tops. Every top except the root is some node's left child, and that parent lies on a diagonal too. So while we go down one diagonal, we pass the tops of others.

Keep a list of waiting tops, with only the root in it. Take a top, go down its right children, and do two things at each node:

- Compare its value with the top's value, and count the node.
- If it has a left child, add that child to the waiting tops.

When there is no right child, the diagonal has ended. It counts if it has at least two nodes and no value differed. The next top comes off the end of the list, so the list is a stack. Any order gives the same count.

The picture below runs this on the same tree. At step 3, watch what happens at the node that breaks its diagonal.

<figure data-figure="walk-down"></figure>

### Why nothing is missed

Every node except the root is either a left child or a right child of one parent. A left child is added once, when the walk passes its parent. A right child is reached once, by the step from its parent. So each node is visited exactly once, on its own diagonal.

### The traps

It is tempting to leave a diagonal as soon as a value differs, since it can't count any more. But the nodes below may still have left children, and those start diagonals too. In the fourth example, leaving at once at the 2 loses the diagonal 5, 5, and the answer comes out as 1 instead of 2.

Comparing only the top two nodes also fails. The test `prefix-trap` is a line of 4, 4, 5: its first pair matches, and the whole line doesn't.

### Cost

Each node is visited once with constant work, so the time is O(n). The waiting tops are all different nodes, so the space is O(n) at most. The code uses its own list and not recursion, so a line of 100,000 nodes is safe.
