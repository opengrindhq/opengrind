## Scan the tree once for each depth

The answer starts at the bottom of the tree, but we can only enter at the top. The links go down, from parent to child. Nothing links a node to the others at its depth either.

The simplest plan collects one depth at a time. Walk down from the root, noting how deep each node is, and keep only the values at depth 0. Then walk again for depth 1, and so on. Stop at the first depth that has no nodes.

The walk uses a stack, a list we add to and take from at the same end. It pushes a node's right child before its left one, so the left child comes off first. The values at one depth then come out left to right.

This saves the root's group first, and the answer wants it last. So reverse the list of groups before returning it.

The picture below runs this on the fourth example. Watch the orange nodes: each walk passes through the same ones again.

<figure data-figure="scan-each-depth"></figure>

It is correct, because each walk reaches every node at its depth. But a chain of 2000 nodes needs a walk for each of its 2000 depths, and one more to find the end. That is about 2 million node visits to return 2000 values. The time is O(n × h), where `h` is the height of the tree. The stack takes O(h) space.

## Breadth-first, then reverse

Every node below the root is a child of a node one depth up. So once we hold all the nodes of one depth, their children are the whole of the next depth. There is no need to go back to the root.

Keep the nodes of the current depth in a list, `level`, starting with the root. Read it left to right and save the values as one group. As you read each node, add its left child and then its right child to `next_level`. That list becomes the new `level`. Stop when it has no nodes.

The picture below runs this on the same tree. Watch the third step: node 4 adds 2, then node 7 adds 5 and 8. So `next_level` is 2, 5, 8, already in order. Then watch the last step, where the list of groups turns around.

<figure data-figure="build-then-turn"></figure>

Finishing one depth before starting the next is called breadth-first search, or BFS.

### Why it's correct

The root starts in `level`. Every other node is added once, when its parent is read. So each node joins exactly one group, the one for its own depth.

The order inside a group holds too. Parents are read left to right, and each adds its left child first. Add the right child first and every group comes out backwards. On the tree 8, 4, 12, 2, 6, 10, 14, the deepest group becomes `[14, 10, 6, 2]` instead of `[2, 6, 10, 14]`.

The groups are saved from the root down, so one reversal puts the deepest first. Reverse the list of groups, never the values inside a group.

### Cost

Each node is added once and read once, and the reversal moves each group once. That is O(n) time.

Besides the answer, we hold two depths at most: the one being read and the one being gathered. That is O(w) space, where `w` is the number of nodes at the widest depth. In a full tree the last depth holds about half the nodes, so `w` can be close to n / 2.
