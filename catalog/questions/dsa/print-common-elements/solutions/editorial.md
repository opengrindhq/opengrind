## In-order walk, then merge

A shared value can sit in very different places in the two trees. It may be the root of one and a leaf of the other. So we can't compare the trees node by node.

The simplest way is to compare every value of one tree with every value of the other. Two trees of 10,000 nodes make 100 million pairs. That ignores what a search tree gives us: its values are already in order.

So we work in three parts. Build each tree from its list, read its values smallest first, then compare the two sorted lists.

### Reading the list

The first entry is the root. After that, each node in turn takes the next two unused entries as its children. An entry of `-1` is a missing child, and it never gets a turn of its own.

The nodes waiting for a turn go in a queue, where the first one in is the first one out. The picture below reads both lists of the first example. Watch 4 in the first tree. The missing child listed before it takes nothing, so 4 gets the next unused entry.

<figure data-figure="read-list"></figure>

### Smallest first

At any node, everything on the left is smaller and everything on the right is larger. So add the whole left side, then the node, then the whole right side. This is called an in-order walk, and its values come out in ascending order.

A node has to wait while its left side is read. The waiting nodes go on a stack, where the last one in is the first one out. In the picture below, watch each root wait until its left side is done.

<figure data-figure="smallest-first"></figure>

### Comparing the two lists

Call the two sorted lists `xs` and `ys`, and start at the front of each. **When two values differ, the smaller one can't match anything left in the other list,** because everything left there is larger. So drop it. When they are equal, the value is in both trees. Keep it, and move on in both lists.

In the picture below, watch the grid of pairs. One comparison settles the rest of a row or a column. Seven comparisons settle all 24 pairs.

<figure data-figure="drop-smaller"></figure>

Moving one position through each list like this is called two pointers.

### Why it's correct

A value is dropped only when nothing left in the other list can equal it, so no shared value is lost. Values are kept in the order they are met, so the answer is in ascending order. No value repeats within a tree, so each is kept once. When one list runs out, nothing is left to match.

### The traps

It is tempting to put each list in a set, take what the sets share, and sort it. But `-1` is not a value. On `[4, -1, 9]` and `[2, -1, 7]` that returns `[-1]`, and the answer is empty.

It is also tempting to read the children of entry `i` from positions `2i + 1` and `2i + 2`. That works only when every missing child keeps two entries of its own. Here it has none. In the first example, that rule never finds the 3 under 4 in the first tree. It returns `[7]`, and the answer is `[3, 7]`.

The last slip is to move on in both lists when the values differ. On `[10]` and `[3, -1, 10]`, it drops the 10 along with the 3, and returns nothing. Only the smaller value may go.

### Cost

Let the trees have `n` and `m` nodes. Each node joins the queue once and the stack once. Each comparison moves past at least one value. So the time is O(n + m).

The trees, the two sorted lists, the queue and the stack all grow with the number of nodes. So the space is O(n + m).

A recursive walk costs the same. But a tree can be one chain of 10,000 nodes, and that many open calls is past Python's usual limit. Our own stack has no such limit.
