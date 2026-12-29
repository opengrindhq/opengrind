## Gather the leaves into lists

The values we need sit at the ends of branches, and the root can't see them. It knows only its own children.

So let each node ask its children. A leaf answers with a list holding its own value. Any other node leaves its own value out and joins its children's lists into one. The root ends up with every leaf value, and we add them up.

The picture below runs this on the first example. Watch the orange cells: each one is a value that was already written lower down.

<figure data-figure="leaf-lists"></figure>

It is correct, because every leaf is below the root and its value is passed up one node at a time. But it is passed up by copying. A leaf's value is copied once for each node above it.

Picture a chain of 5,000 nodes with 5,000 leaves under the last one. Every node in the chain copies all 5,000 values, which is 25 million copies. So the worst case is O(n²) time. The lists and the open calls take O(n) space.

## Walk the tree with a stack

We never needed the lists. The question asks for one total, and the order of the additions doesn't change it. So a leaf's value can go straight into the total the moment we reach that leaf.

What's left is to reach every node. Keep a stack, a pile where the last node added is the first one taken. It holds the nodes we still have to visit, and it starts with the root. Then repeat until it is empty:

1. Pop the top node.
2. If it has no children, add its value to `total`.
3. Otherwise, push all its children.

The picture below runs this on the same tree. At each step, ask whether the popped node has children, then watch the total.

<figure data-figure="add-on-the-way"></figure>

Only the leaves were added. The grey nodes, 1 and 3, just led us to their children. This walk is a depth-first search: it finishes one branch before it goes on to the next.

### Why nothing is missed

Every node except the root has exactly one parent, and that parent pushes it once. So each node is popped once, and each leaf is added once.

The leaf check is where near-misses go wrong. Without it, a root of 1 with children 2, 3, 4, 5 and 6 gives 21. The answer is 20, because the root is not a leaf. And "no children" means none at all: a node with one child is not a leaf either.

A root with no children needs no special case. It is popped, it has no children, and its value is the answer.

### Cost

Each node is pushed and popped once, so this is O(n) time. The stack can hold many nodes at once: a root with 9,999 children puts them all there. So it is O(n) space in the worst case.

The same walk can be written as a recursive function that adds to one shared total. It is also O(n) time. Its open calls go as deep as the tree, though, and a chain of 10,000 nodes may be too deep for some languages' call limits.
