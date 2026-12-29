## Walk down every branch

To judge a node, we need the size of each of its child branches. The links don't tell us that. They don't even say which end is the parent.

So first walk the tree once from node 0. The node we arrive from is the parent, and every other neighbour is a child.

Then follow the definition. For each node, walk down each child branch and count its nodes. If no two counts differ, the node is good.

The picture below does this on the fourth example. The grid has one row for each node we judge. Watch how often the same column is filled.

<figure data-figure="every-branch"></figure>

This is correct, but it repeats itself. Node 6 is walked three times, once for each node above it. In a chain of 100,000 nodes, the walks add up to about 5 billion nodes. That is O(n²) time in the worst case, and O(n) space.

## Measure each branch from the bottom up

A branch is its top node plus that node's own child branches. So once the children's sizes are known, the node's size is one addition per child. No walk is needed.

That only works if every child is finished before its parent. The first walk gives us such an order for free. It reaches every parent before its children, so we take its list backwards. This walk goes as deep as it can before it turns back, and is called a depth-first search.

Each node starts at size 1, for itself. The picture below takes the nodes from the end of the list. Each one adds its size to its parent's.

<figure data-figure="add-up"></figure>

Now every size is known, so judging a node is quick. Its child branches have the sizes written on its children. In the next picture, watch the root: two of its branches match, and the third does not.

<figure data-figure="compare"></figure>

### Why it is correct

When a node's turn comes, everything below it has already been added in. So the size it passes up is final. Every node below a parent sits in exactly one child branch, so nothing is missed or counted twice.

A node fails only when two of its child branches differ. With one child or none, there is no pair to differ, so the node is good.

### Traps

- **Comparing only two branches.** Links `0-1`, `0-2`, `0-3` and `3-4` give the root branches of 1, 1 and 2 nodes. The first two match, but the root is not good. Compare every branch.
- **Counting the parent as a child.** A node's list of neighbours includes its parent. Leave it out, or every node with both a parent and a child looks bad.
- **Recursion on a long chain.** A recursive search goes 100,000 calls deep there and can run out of stack. Keeping the order in a list avoids that.

### Cost

The first walk, the additions and the comparisons each look at every link a fixed number of times. That is O(n) time. The neighbour lists, parents, order and sizes each take O(n) space.
