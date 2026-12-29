## Walk from the root again for every depth

Whether a node is a left leaf depends on two things. It must have no children, which the node itself shows. It must also be a left child, which only its parent knows.

So on the way down, hand each node a flag that says whether it is a left child. The other thing we need is how deep each left leaf sits.

The simplest plan asks about one depth at a time. Walk down from the root and keep the largest left leaf at depth 1. Then walk again for depth 2, and so on. A depth that has a left leaf replaces the answer in `best`. Stop at the first depth with no nodes at all.

The picture below runs this on the fourth example. Watch the orange nodes: every walk passes them again to reach the blue ones.

<figure data-figure="walk-per-depth"></figure>

It is correct, because every depth is searched and deeper ones come later. But this small tree has 9 nodes, and the six walks make 35 visits. On a chain of 99,999 nodes that grows to about 5 billion.

That is O(n × h) time, where `h` is the number of layers. The lists of nodes take O(n) space.

## Walk the tree one layer at a time

After each walk we already hold every node at that depth. Every node of the next layer is a child of one of them, so there is no need to start from the root again.

Keep the current layer in a list, `level`, with each node's flag. Read each node once and do two things:

- If its flag is true and it has no children, it is a left leaf. Keep the largest one in `level_best`.
- Add its children to `next_level`, flagged true for the left child and false for the right one.

When the layer is done, look at `level_best`. If the layer had a left leaf, it replaces `best`. Then move to `next_level`, and stop when that is empty.

The picture below runs this on the same tree, one node per step. Watch `best` when a layer ends.

<figure data-figure="level-by-level"></figure>

Reading a tree one layer at a time is called breadth-first search, or BFS. It is often written with a single queue, a line of waiting nodes.

### Why it's correct

Each layer is deeper than all the layers before it. So a layer with a left leaf beats every earlier answer, even one with a larger value. In the picture, 7 replaces 9.

A layer with no left leaf must leave `best` alone. The deepest layer may hold only right leaves, as in `[10, 4, 5, null, null, null, 6, null, 7]`. Leaf 7 is the deepest, but it is a right child. The answer is 4, two layers up.

Inside one layer the depths are equal, so the larger value wins. Taking the first left leaf instead goes wrong, as the picture below shows.

<figure data-figure="first-left-leaf"></figure>

### Cost

Each node joins one layer and is read once, so the time is O(n).

The extra space is two neighbouring layers, so it is O(w), where `w` is the number of nodes in the widest layer. In a full tree about half the nodes are in the last layer, so the worst case is O(n). There is no recursion, so a very deep tree is safe.
