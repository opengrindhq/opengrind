## Split the leftover nodes and pair subtrees

Every full tree with more than one node has a root with two full subtrees. The root takes one node, so the two subtrees share the other `n - 1` nodes. Each subtree is itself a full tree, so each one has an odd number of nodes. The left side can hold 1, 3, 5, and so on, and the right side gets what is left.

For each odd split, pair every full tree of the left size with every full tree of the right size, and hang them under a new root. Smaller sizes come up again and again, so keep each list once it is built and reuse it.

An even `n` has no full trees, because a full tree always has an odd number of nodes. The answer is an empty list then.

Every tree of size `n` is built once, and a new tree needs only one new root node because its subtrees are shared with the lists of smaller sizes. So building takes time and space proportional to the number of trees. Writing every tree out in full costs `n` nodes per tree.

Walkthrough with `n = 5`. The root takes one node, which leaves four. The odd splits are a left side of 1 with a right side of 3, or a left side of 3 with a right side of 1. A side of 1 is a single leaf, and a side of 3 is a root with two leaves, so each split gives one tree. That makes two trees, one for each way round.
