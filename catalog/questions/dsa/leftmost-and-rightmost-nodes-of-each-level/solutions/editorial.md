## Keep each level as an ordered list

A tree links a parent to its children. It never links a node to its neighbours on the same level. So the two ends of a level are hard to find, and they can sit under different parents.

The brute force looks for each level separately. For level 1, walk the tree from the root, left child first, and note the first and last node met there. Then walk again for level 2, and so on. With `n` nodes and `h` levels, that is up to `n × h` visits. A bushy tree has few levels, but a single chain of 100,000 nodes has 100,000 of them. Even if each walk stops at its own level, that chain costs about 5 billion visits.

Those walks repeat work: each one passes through all the levels above again. But every node below the root is a child of a node one level up. So **one level, held in order, is enough to build the next**, and no walk needs to start over.

Keep the current level in a list, `level`, from left to right. It starts with the root. Then repeat two moves until `level` is empty:

1. Write the first value. If the list has more than one node, write the last value too.
2. Go through the list in order. Add each node's left child, then its right child, to `next_level`. That list becomes `level`.

The picture below runs this on the first example. Watch 4 and 7: they have different parents, yet they are the two ends of their level.

<figure data-figure="levels"></figure>

Visiting a tree this way is called breadth-first search, or BFS: it finishes one level before it starts the next.

### Why it's correct

The root alone is in order. Now suppose `level` is in order. Everything under a node is left of everything under the nodes after it. So gathering children in that order, left before right, puts the next level in order too. No node is missed, because its parent was in the list above. So the first and last entries are always the two ends.

An empty tree starts with no level at all, so the answer is an empty list.

### Two near misses

The check for a lone node must count nodes, not compare values. Two different nodes can hold the same number. The picture below compares values, on a tree of seven zeros.

<figure data-figure="equal-values"></figure>

The ends are also a matter of place, not size. The next picture writes the smallest and largest value instead, on a tree whose left child is the larger one.

<figure data-figure="smallest-largest"></figure>

### Cost

Each node joins one list and is read once, so the time is O(n), whatever the shape. Besides the answer, we hold at most two levels at once. So the extra space is O(w), where `w` is the number of nodes on the widest level. In a full tree that is about half the nodes, so the worst case is O(n). On a chain each level is one node.
