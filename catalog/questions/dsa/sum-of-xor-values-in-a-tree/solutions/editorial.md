## Fold each node into its parent, leaves first

Every node needs a total, and the totals near the top cover a lot of nodes. The hard part is getting them all without reading the same values again and again.

The simplest way does read them again. Take each node in turn, walk everything below it, and XOR the values. It is correct, but a value is read once for every node above it. On one long path of 100,000 nodes that is about 5 billion reads, or O(n²) time.

### One number from each child is enough

XOR works on each binary digit alone. The result has a 1 where an odd number of the values have a 1, and a 0 everywhere else.

Odd or even doesn't depend on the order of the values, or on how we group them. So we can XOR each child's subtree first, and then XOR the results. The picture below gets the root's total both ways on the fourth example.

<figure data-figure="two-ways"></figure>

So a node's total is its own value XOR the totals of its children. Each child's total stands for its whole subtree.

### Put parents before children

A child's total must be finished before its parent uses it. So we need an order for the nodes.

The input lists each node's parent, so first turn it around into a list of children for each node. Then start a list with the root. Take its nodes one at a time, and put each one's children on the end. This is a breadth-first search. In the picture below, watch where the blue nodes land.

<figure data-figure="list-nodes"></figure>

Every node is to the right of its parent. Read the list from right to left, and every node comes before its parent.

### Take the list from its end

Start each total as the node's own value. Then take the list from right to left, and XOR each node's total into its parent's. The root is last and has no parent.

In the picture below, watch the orange node. Its total never changes after its turn.

<figure data-figure="fold-up"></figure>

A total can go down as well as up. The root covers all six values and ends at only 2, because equal digits cancel in pairs.

At the end, add up the totals. This last step is ordinary addition.

### Why it is correct

When we take a node, all its children have been taken already. Each was XORed in once, with a finished total. No two children share a node, so no value is missed or used twice.

The direction matters. The picture below does the same work from the front of the list.

<figure data-figure="too-early"></figure>

A tree of only two levels hides this mistake. It needs a node with both a parent and a child, as in `chain-increasing`, where this version returns 39 instead of 80.

### Two details

Going through the nodes from `n - 1` down to 0 is not the same thing. A parent can have a larger number than its child, as in the second example.

Take the remainder only once, from the final sum. A total can be as large as 1,073,741,823, which is above 10⁹ + 7. Reducing a total before it goes up changes its binary digits. In C++ and Java the sum needs a 64-bit integer.

### Cost

Each node joins the list once and goes into its parent once. That is O(n) time. The children, the list and the totals hold one entry per node, so it is O(n) space.

Recursion gives the same totals. But on one path of 100,000 nodes the calls go 100,000 deep, which can overflow the call stack. The list avoids that.
