## Compare every pair of subtrees

Any two nodes could be the tops of matching subtrees, and equal values don't settle it. Two nodes that both hold 20 may differ far below. So matching seems to need a full look at both sides.

The direct way does that look. List every node, then compare each one with the nodes before it. Two subtrees match when three things hold: their top values are equal, their left sides match, and their right sides match. Where one side has a node and the other has nothing, they differ.

A node that matches an earlier one is a repeat. Add it to the answer, unless that kind of subtree is there already.

The picture below runs this on the fourth example. Watch the three nodes that hold 20.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped unless a match is already found. But 5,000 nodes make about 12.5 million pairs, and one comparison may walk a long way down before it finds a difference. The worst case is O(n³) time. The space is O(n), for the list of nodes and the calls waiting on each other.

The waste is in the walking. Every time two parents are compared, their children are compared again from scratch.

## Label each subtree by its parts

Suppose we already knew which children match. Then two parents would need only one short check: same value, matching left children, matching right children.

So give every subtree a number, with equal numbers for equal subtrees. A missing child gets 0. A node's key is its value, its left child's number and its right child's number. Look the key up in a dictionary, also called a hash map:

- **The key is there.** The subtree matches an earlier one, so it takes the same number.
- **The key is new.** It gets the next free number.

A node needs its children's numbers first. So we visit both children before the node, which is called post-order traversal.

Then count how many times each number comes up. At the second time, add the node to the answer. Later copies add nothing.

The picture below runs this on the same tree. Watch the last node that holds 20: its child's number is on the other side, so its key is new.

<figure data-figure="numbering"></figure>

### Why equal numbers mean equal subtrees

Work up from the bottom. Two leaves share a key only when their values are equal. Higher up, two nodes share a key only when their values are equal and their children have equal numbers. Those children already match, so the whole subtrees match. The other way round, equal subtrees build equal keys at every level, so none is missed.

### The usual mistake

Another way to name a subtree is to write out its values, a node before its two sides. It fails if nothing is written for a missing child. The picture below shows this on a tree with two different subtrees topped by 2.

<figure data-figure="no-marks"></figure>

A mark for each missing child fixes that. But each node would still write out everything below it. On one chain of 5,000 nodes, that is about 12.5 million values. A number stands for the whole subtree at once.

### Cost

Each node is visited once, with one key of three small numbers to look up. So the time is O(n) on average. The space is O(n): at most one key and one count for each node, plus the calls waiting on each other, which can be `n` deep on one long chain.
