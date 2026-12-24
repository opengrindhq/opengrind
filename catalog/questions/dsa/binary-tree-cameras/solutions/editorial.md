## Try every set of cameras

A camera on one node also watches its neighbors. So the best spot for one camera depends on where the others sit, and we can't choose spots one at a time without a rule.

The simplest way is to try every set of nodes, smallest first: no cameras, then every single node, then every pair. For each set, check whether every node is watched. A node is watched when it, its parent or one of its children has a camera.

The picture below runs this on the second example, a chain of four nodes. Watch which node each set leaves out.

<figure data-figure="every-set"></figure>

Smaller sets are tried first, so the first set that works has the fewest cameras.

But the number of sets explodes. A tree of `n` nodes has 2ⁿ sets of nodes, since each node is either in or out. In the worst case about half of them come before the answer. Checking one set takes O(n) time. So the time is O(2ⁿ × n), with O(n) space. With 1,000 nodes, this never finishes.

## Bottom-up with three states per node

Start where there is the least choice: at a leaf. Only a camera on the leaf or on its parent can watch it. The picture below compares the two.

<figure data-figure="parent-first"></figure>

The camera on the parent watches everything the leaf's camera would, and maybe more. So a leaf with a parent should never take the camera itself. It should wait and let its parent take it.

The same is true higher up. Settle a node's children first. If the node is still not watched, everything below it already is. Its parent is again the best spot. So each node only has to report one of three states:

- **0, not watched yet.** Its parent must take a camera.
- **1, has a camera.**
- **2, watched by a child's camera.** It needs nothing from its parent.

A node finds its own state in this order:

1. If a child reports 0, take a camera and report 1.
2. Otherwise, if a child reports 1, that camera watches this node. Report 2.
3. Otherwise, report 0.

A missing child reports 2, because there is nothing to watch. The root has no parent, so if it ends at 0, it takes a camera itself.

Settling the children before the node is called postorder traversal. Passing a small state up from each subtree is called tree dynamic programming. The picture below runs it on the fourth example. Watch C: one child has a camera and the other still needs one.

<figure data-figure="settle"></figure>

### Why it is the fewest

Each camera was placed for some node that was still not watched. Take one such node for each camera. The picture below tints every spot from which a camera could watch it.

<figure data-figure="no-overlap"></figure>

No spot is shared between two of these nodes. That holds in every tree, because such nodes are always at least three links apart. So any plan needs a separate camera for each of them, and we placed exactly that many.

### Where it goes wrong

It is tempting to let a leaf report 2, as a missing child does. The picture below shows what that costs.

<figure data-figure="leaves-watched"></figure>

The order of the rules matters too. If C checked for a child's camera first, it would report 2, and D would be left out.

The root is the other trap. On a tree of one node, the walk ends with the root at 0. Without the last check, the answer would be 0 cameras instead of 1.

### Cost

Each node is settled once with constant work, so the time is O(n). The calls go as deep as the tree, so the space is O(h), where `h` is its height. In a long chain, `h` is `n`.
