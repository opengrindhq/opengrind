## Measure both sides and step down

The deepest nodes may sit close together or far apart. One subtree has to hold them all, and we want the smallest.

The whole tree always works, so start at the root and try to shrink it. Look at the root's two sides. The height of a side is the number of nodes on its longest way down, and an empty side has height 0.

If one side is higher, it reaches deeper. The other side stops short of the deepest level, so it holds no deepest node. Step to the child on the higher side: its subtree is smaller and still holds them all.

If both sides are equally high, stop: this node is the answer. Either each side holds a deepest node, or both are empty and this node is the deepest.

The picture below runs it on the first example. Watch what gets crossed out at each step.

<figure data-figure="walk-down"></figure>

This is correct, but it repeats work. Each step down measures the same nodes again. In a chain of 500 nodes that adds up to about 125,000 node visits. The time is O(n × h), where h is the height of the tree. The space is O(h), for the recursion that measures a side.

## Hand up the height and the answer

Measuring node 1 already found the height of every node below it. We threw those heights away, then measured them again.

So let each node hand its height up to its parent when it finishes. It can hand up its answer too: the root of the smallest subtree that holds the deepest nodes below it. We call that node its top.

Each node then compares the two heights its children gave it:

1. One side is higher: pass up that side's top.
2. Both are equally high: the top is this node itself. A node with no children lands here too, with 0 on both sides.

Either way, its own height is 1 plus the higher side.

The picture below runs it. Node 3 has a top of its own, itself. Watch the root cross it out, because that side is shorter.

<figure data-figure="hand-up"></figure>

Children finish before their parent, an order called post-order. Recursion gives it to us: the two calls come before the comparison. The node we return is the lowest common ancestor of the deepest nodes: the lowest node that has them all in its subtree.

### Why nothing is missed

A deepest node below some node is on its left side or its right side. If one side is higher, all of them are there, and that side has already found its smallest subtree. If the sides tie and are not empty, each holds at least one. If both are empty, this node is the one. No node below this one has both sides under it, so this node is the lowest that works.

### The traps

The tie is where a near-miss breaks. The picture below has one deepest node in each branch.

<figure data-figure="tie-at-root"></figure>

Keeping only the last deepest node you reach returns node 5 here, on `two-deep-branches`. It loses node 4.

Writing `>=` where the code needs `>` breaks the tie too. A node with no children then takes the top of an empty side, so the code returns nothing at all. Handling those nodes apart doesn't save it. On `balanced-tie`, the tree `[2, 1, 3]`, the root still goes left and returns node 1. The answer is the whole tree.

The other trap is to follow the side with more nodes. In `size-decoy`, the left side has seven nodes but is only three high. The right side has five nodes in a chain, and the deepest node is at its end.

### Cost

Each node is handled once, with constant work, so the time is O(n). The recursion goes as deep as the tree, so the space is O(h). In a chain, h is n.
