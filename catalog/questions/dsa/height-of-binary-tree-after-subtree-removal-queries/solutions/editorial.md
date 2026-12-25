## Measure the tree again for every query

Cutting one node takes away everything below it. The height may stay the same, or drop by a lot, and the cut node alone can't tell you which.

The simplest way is to measure what is left. For each query, walk the tree from the root and skip the cut node, so nothing below it is reached. The greatest depth visited is the height.

The picture below does this on a small tree. Every query starts its blue walk again from the root.

<figure data-figure="measure-again"></figure>

It is correct, because it visits exactly the nodes that stay. But each query may visit all `n` nodes, so `m` queries take O(m × n) time. With 100,000 nodes and 10,000 queries that is up to a billion visits. The list of nodes still to visit takes O(n) space.

## Walk up from the removed node

Look at any node that stays. Go up from it, and you meet the path between the root and the cut node. So it is either an ancestor of the cut node, meaning a node above it on that path, or it hangs on an ancestor's other side.

That leaves one question for each ancestor: how deep does its other side go? The **height** of a node, the number of links down to its deepest node, answers it. Work out every depth and height once. An ancestor at depth `d`, whose other child has height `h`, still reaches depth `d + 1 + h`. With no other child, it only reaches itself, at depth `d`.

In the picture below, each query climbs from the cut node to the root and keeps the largest depth it finds.

<figure data-figure="climb"></figure>

The climb from node 4 shows why the parent alone is not enough. Beside node 4 there is only a leaf, at depth 2. The answer, 4, comes from the root's other side. On the test `grand-branch`, looking only at the parent returns 1, and the answer is 4.

Preparing takes O(n) time, and each query takes one step for each ancestor. A tree can be one long path, so a climb can take almost `n` steps. The worst case is still O(n × m) time. The depths, heights and parents take O(n) space.

## Pass the best value down from the root

The climbs from 8 and from 9 both passed 7, 3 and 1, and did the same sums there. The climb from a child is one stop at its parent, then the parent's own climb. So if the parent already has its answer, the child needs only one new sum.

Go down from the root, and write one number at each node: the height left if that node is cut. For a child, it is the larger of two depths:

- **What its parent's number says.** Those nodes stay when the whole parent is cut, so they also stay when only the child is.
- **What the parent still reaches,** by itself or through its other side.

The picture below has the tree twice. Watch the numbers appear in the lower one. Each is made from the number at its parent and one height in the upper tree.

<figure data-figure="hand-down"></figure>

### Why nothing is missed

Everything that stays is either outside the parent's subtree or inside it. The parent's number covers the first group. The second group is just the parent and its other side. The root has nothing above it, so it starts with −1, below any real depth.

The height doesn't just drop by one when the deepest node goes. On `chain-with-branch` that guess returns 3, but the other side is a single leaf, so the answer is 1.

### Cost

One pass finds the depths, one finds the heights from the leaves up, and one writes the numbers. Each query then reads one number. That is O(n + m) time and O(n) space. The passes use a list in level order, not recursion, because a path of 100,000 nodes can overflow the call stack.
