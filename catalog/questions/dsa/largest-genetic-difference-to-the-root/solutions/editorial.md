## Climb to the root for each query

Every query has its own path, and the best partner for its value can sit anywhere on that path. A large node number is no guide: XOR rewards digits that differ, not size.

The plain way is to check them all. Start at the query's node and follow the parents up to the root. XOR the query value with each node, and keep the largest result.

The picture below runs this on the first example. Watch the column of node 0: every climb reads it again.

<figure data-figure="climb"></figure>

This is correct, because it tries every node on the path. But a tree can be one long chain. Then a path holds up to 100,000 nodes, and 30,000 queries can each climb most of it. That is O(n · q) time, billions of steps. It needs O(1) space besides the answers.

Two things are wasteful. Each query tries its nodes one by one, and queries share long stretches of path.

## Walk the tree with a trie of the path values

### Find the best partner without trying them all

Write the numbers in binary. XOR gives a 1 where two digits differ. A 1 in one place is worth more than all the places to its right together. So settle the digits from the left, and at each one prefer nodes whose digit differs from the query's.

Keep the path values in a tree of digits, where each level fixes one more digit. This is a binary trie. The picture below asks for the best partner of 5 among nodes 3, 1 and 0. Watch which nodes each digit rules out.

<figure data-figure="digit-by-digit"></figure>

If no node has the digit we want, we take the other branch and gain nothing there. Values go up to 200,000, which needs 18 binary digits. So a query takes 18 choices, however long the path is.

### Keep only the current path in it

Building a new trie for each query would cost as much as the climb. Instead, walk the tree once, depth first. Arriving at a node adds one number to the path, and leaving it takes that number away.

So every box of the trie keeps a count of the path values below it. Arriving adds one to each box along the node's digits. Leaving takes one off the same boxes. A box at 0 is treated as if it weren't there.

The order of the answers doesn't matter to us, so each query waits at its node. We answer it right after that node is added. The picture below does this for one query, with value 5 at node 3. It draws only the last three digits, because the 15 before them are 0 for every node here. Watch the boxes of nodes 2 and 4 turn grey before node 3 is reached.

<figure data-figure="walk"></figure>

### Why it's correct

When the walk arrives at a node, the nodes it has entered but not left are exactly the path up to the root. Those are the values counted in the trie. The query then keeps the largest gain at each digit, and smaller digits can never make up for a larger one.

The near-miss is to add values and never take them out. The test `sibling-branch` is the tree above, and the picture below runs that mistake on it.

<figure data-figure="left-behind"></figure>

The answer comes out as 7, using a node from another branch. The right answer is 6.

One more trap is the walk itself. On a chain of 100,000 nodes, a recursive walk can run out of call stack. The code keeps its own stack. It pushes `~node`, a negative number, to remember to leave that node once everything below it is done.

### Cost

Each node goes into the trie once and comes out once, 18 boxes each time. Each query walks 18 boxes. That is O((n + q) · 18) time. The trie makes at most 18 new boxes for each node, so it takes O(n · 18) space.
