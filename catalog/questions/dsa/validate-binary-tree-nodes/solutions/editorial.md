## Try every node as the root

The two lists tell us each node's children, but not which node is at the top. It doesn't have to be node 0.

The simplest way is to try them all. Start at a node and follow the links down, remembering every node we meet. If the walk reaches all `n` nodes and meets none twice, that start is the root and the answer is true.

The picture below runs this on two nodes, where node 1 is the root.

<figure data-figure="every-root"></figure>

When no start works, the answer is false. The next picture shows why on the fourth example. Some walks run out of nodes too soon, and others go round in a loop.

<figure data-figure="no-root"></figure>

This is correct, because every possible root is tried. But the walks cover the same ground again and again. Take a chain of 10,000 nodes whose root has the highest number. The walks visit 1, 2, 3 and so on up to 10,000 nodes, about 50 million visits in all. That is O(n²) time. The nodes met and the nodes still to visit take O(n) space.

## Count parents, then walk from the root

In a tree, the root is the only node with no parent. So **we can find the root by counting parents, and walk only once**.

### Count the parents

Read both child lists. Each child listed has one more parent, so add 1 to its count. This count is called a node's in-degree: how many arrows point at it.

<figure data-figure="count"></figure>

Two checks follow, before any walk:

- If a count is above 1, some node has two parents. The answer is false.
- If the number of nodes with a count of 0 isn't exactly one, there is no single root. The answer is false.

Here is the first check at work, on three nodes where two of them claim the same child.

<figure data-figure="two-parents"></figure>

### Walk once

The fourth example passes both checks, and it still isn't a tree. In the loop of 1, 3 and 4, every node has exactly one parent, so the counts look fine. Only a walk shows that the root never gets there.

So start at the root and count the nodes the walk reaches. In the picture, watch which nodes never get a tint.

<figure data-figure="walk"></figure>

The first example passes both checks too, and there the walk reaches every node.

<figure data-figure="whole-tree"></figure>

### Why it's correct

Each node below the root has one parent, so there is only one way to reach it. The root has none, so nothing leads back to it. The walk therefore counts each node at most once, and it can't get caught in a loop. If the count is `n`, every node hangs below the root by one path: one tree. If it is less, some node is cut off.

Three shortcuts each fail on a test:

- **Stop after the counts.** On `cycle-with-extra-root` they pass, but nodes 0 and 1 point only at each other.
- **Start at node 0.** On `root-not-zero` the root is node 1.
- **Skip the check for two parents, and skip any node already seen.** On `double-claimed-child` the walk still reaches all three nodes, so the shared child goes unnoticed.

### Cost

Counting reads `2n` cells. The walk takes each node off the stack at most once. That is O(n) time. The counts and the stack hold at most `n` numbers each, so it is O(n) space.
