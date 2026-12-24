## Copy each surviving tree from its top node

Deleting one node can break three links: the one above it and the two below it. The nodes under it stay, but no parent holds them any more. We have to find every such piece and return its top node.

A first plan asks each surviving node one question: is your parent still there? If the parent was deleted, or there never was one, this node is the top of a tree. If the parent survives, the node is lower down in some tree already.

A node doesn't know its parent. So walk the tree once and note the parent of each node. Put the values to delete in a hash set, which answers "is this value in here?" in constant time on average.

Then, from each top, copy the nodes going down and stop at every deleted one. The picture below runs this on the fourth example. Watch which nodes turn green.

<figure data-figure="tops"></figure>

Every survivor has exactly one top above it, or is one itself. So it is copied once, and no node is missed.

For `n` nodes and `d` values to delete, the time is O(n + d). The space is O(n + d) too: the set, the parents and a second copy of the tree. The copy and the parents are what we can avoid.

## Settle children first, then cut links in place

We can cut the tree we were given, in one walk, if each node is handled after its children.

By then, everything still hanging from the node has survived, with its own links already right. So the node needs no knowledge of its parent. It has two cases:

- **It survives.** Return the node.
- **It is deleted.** Each child still hanging from it goes into the answer as the top of a tree. Return nothing.

The parent stores what comes back as its new left or right child. Storing nothing is what cuts the link.

Visiting both children before the node is called post-order traversal, a form of depth-first search. The picture below runs it on the same tree. Watch node 3: it loses its link to 2 first, so only 6 is left to hand over.

<figure data-figure="settle"></figure>

At the end, the root's own call has no parent to return to. If the root survived, add it to the answer.

### Why nothing is missed

A surviving node ends in one of three ways. Its parent survives and keeps the link. Its parent is deleted and puts it in the answer. Or it is the root and is added at the end. So each survivor is in exactly one tree.

The order matters. Suppose a deleted node hands over its children before they are settled. In the fourth example, 3 would put 2 in the answer, and 2 must go as well.

### The usual mistake

It is easy to return nothing for a deleted child and forget to store it. The picture below shows this on a root with two children.

<figure data-figure="kept-link"></figure>

The answer should be 1 with only 3 under it. Here 2 is still there.

### Cost

Building the set takes O(d) time. Each node is then settled once, with constant work on average, so the total is O(n + d). The space is O(d) for the set and O(h) for the calls waiting on each other, where `h` is the height of the tree. In one long chain, `h` is `n`. The answer's list comes on top, but its trees are made of the nodes we were given.
