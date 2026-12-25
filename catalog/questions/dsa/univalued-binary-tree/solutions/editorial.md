## Visit every node and compare it with the root

One different number can hide anywhere in the tree. So we have to look at every node, but what should each one be compared with?

Comparing every pair of nodes would work. It is far too much: 100 nodes make 4,950 pairs. We can do it with one comparison per node.

If all the nodes hold the same number, that number must be the root's. So take the root's value as the **target**, and compare each node with it. If every node equals the target, then all the nodes equal each other.

Now we need a walk that reaches every node. Keep a stack, a pile where we add and take from the top. It holds the nodes still to check, and it starts with the root. Then repeat:

1. Take the top node off the stack.
2. If its value isn't the target, return `false`.
3. Otherwise, push its left child and its right child, skipping any that is missing.

When the stack is empty, every node has matched, so return `true`. This walk goes down one side before it comes back for the other, so it is called depth-first search.

The picture below walks the second example. Watch the orange nodes: each one waits on the stack, so neither side of the tree is forgotten.

<figure data-figure="all-match"></figure>

### Stop at the first mismatch

To answer `true`, we have to check every node. To answer `false`, one node is enough: it already differs from the root. The next picture runs the same walk on a tree with one different number. It stops after three of the six nodes.

<figure data-figure="one-differs"></figure>

### Why nothing is missed

Every node except the root is some node's child. When a node matches, its children go on the stack, and everything on the stack is taken unless we stop with `false`. So a `true` answer means each node was compared once.

The tempting shortcut is to check only the root's two children. The picture below runs it on the same tree. Both children match, and the 6 below them is never seen.

<figure data-figure="too-shallow"></figure>

Following only the left children fails too. In `[4, 4, 5]`, the left child matches and the 5 on the right is missed.

### The recursive version

The same walk is often written as a function that calls itself. A missing node returns `true`. A node that isn't the target returns `false`. Any other node returns `true` only if both its children's calls do. The calls still open do the stack's job.

### Cost

Each node is pushed once and taken once, so the time is O(n) for `n` nodes.

The stack holds at most one waiting node for each level above, plus the two children just pushed. So the space is O(h), where `h` is the height of the tree. In a tall, thin tree `h` can be close to `n`.
