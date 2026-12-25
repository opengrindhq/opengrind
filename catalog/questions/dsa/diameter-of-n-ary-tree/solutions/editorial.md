## Farthest node from every node

The longest path can start and end anywhere, and it may not touch the root. So where do we start looking?

The simplest answer is everywhere. Pick a start, walk to every other node, and note how far away the farthest one is. Do that from each node and keep the largest distance.

The tree only stores links from parent to child, but a path can also climb. So first give every node a list of its neighbours: its children and its parent. Then a breadth-first search (BFS), which visits the nearest nodes first, finds the distance to every node.

The picture below runs this on the fourth example. Watch the grid: each start fills a whole row.

<figure data-figure="every-start"></figure>

It is correct, because the longest path has two ends, and each end gets its turn as the start. But n starts each visit n nodes. That is O(n²) time: 100 million visits for 10,000 nodes. Each walk's distances take O(n) space.

## Two longest branches at each node

The walks repeat work because they look at paths from their ends. Look at a path from its top instead.

Every path has one node closest to the root: its **highest node**. From there it goes down one branch, or down two different ones. The picture below shows this for the longest path.

<figure data-figure="highest-node"></figure>

So fix the highest node. The longest path there uses its two longest branches, and a missing branch counts 0. We call that sum the node's **bend**. The answer is the largest bend of any node.

### Finding the two longest

A node's **height** is the number of edges on its longest way down. A leaf has height 0. The branch through a child is the child's height plus the edge to it.

A node may have many children, so we don't sort their branches. We keep two numbers, `first` and `second`, while going through the children once. The picture below shows only that part. Watch node 20, which has three children.

<figure data-figure="keep-two"></figure>

### One pass, children first

A node needs its children's heights, so children must come before their parent. We list the nodes with each parent ahead of its children, then go through that list backwards. This gives the effect of a post-order walk without recursion, so a line of 1,000 nodes can't hit a recursion limit.

The picture below runs the whole pass.

<figure data-figure="heights-up"></figure>

The root's own bend is only 3. The answer, 4, was found at node 20.

### Why nothing is missed

Every path has a highest node, and every node's bend is checked. No path with that node on top is longer than its bend, because the bend takes the longest ways down.

### The traps

Taking the root's height measures only paths that start at the root. On `trap-root-off-path` that gives 3, but the answer is 4.

Adding the first two children's branches misses a longer third one. On `trap-first-two-children` that gives 2, but the answer is 4.

Handing up the bend is wrong too. A path that goes on to the parent can use only one branch, so a node hands up `first` alone.

### Cost

Each node is handled once as a parent and once as a child. That is O(n) time. The list of nodes and their heights take O(n) space.
