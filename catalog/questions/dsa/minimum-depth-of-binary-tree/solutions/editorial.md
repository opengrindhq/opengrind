## Recurse into both children

A path has to end at a leaf, a node with no children. The nearest leaf can hide on either side of the root, and some nodes have only one side.

Start with one node. Suppose we know the minimum depth of each side below it. The path goes down one of them, so take the smaller and add 1 for the node itself. That works for a node with two children.

It goes wrong when a child is missing. An empty side has depth 0, so it always looks like the smaller one. The picture below runs that rule on a root with one child.

<figure data-figure="missing-side"></figure>

It returns 1, as if the root were a leaf, but the answer is 2. No leaf waits on a missing side, so a path can't end there. **When one child is missing, the path must go through the other child.**

So there are three cases. A leaf has depth 1. A node with one child takes that child's depth plus 1. A node with two children takes the smaller depth plus 1.

The picture below runs this on the first example. Each row of the grid is one node: the counts of its two sides, then its own. Blue nodes are the children whose count it takes. Watch node 3, which has only a right child.

<figure data-figure="nearest-leaf"></figure>

It is correct because each count depends only on the counts below it, and those are finished first. An empty tree returns 0 straight away.

**Time** is O(n), because it visits every one of the `n` nodes once. **Space** is O(h), where `h` is the height of the tree, since one call stays open for each node on the current path. On a chain of 100,000 nodes, that can overflow the call stack.

## Visit level by level and stop at the first leaf

The recursion always visits the whole tree. That is a waste when one leaf sits near the top and another branch goes down thousands of nodes.

Going down one branch and stopping at its first leaf doesn't work either. In `[7, 2, 5, null, 3, null, null, null, 4]`, the left branch runs 7, 2, 3, 4. Its leaf is at depth 4, while node 5 is a leaf at depth 2.

So change the order. A level is the set of nodes at the same distance from the root. Finish each level before starting the next. **Then the first leaf we meet is a nearest one, because every node above it was already checked.**

Keep the current level in a list, starting with the root, and count it. Check each node in the list. If it has no children, return the count. Otherwise add the children it has to the list for the next level. This walk is called breadth-first search, or BFS.

The picture below runs it on the same tree. Watch what is crossed out when it stops.

<figure data-figure="first-leaf"></figure>

It checked 4 of the 8 nodes. Node 20 is a leaf on the same level, but it could only tie.

### Why it is correct

A child is always one level below its parent, so a level's children are exactly the next level. No level is skipped, and the count is each node's depth. When the first leaf appears, no level above it had one, so no path is shorter.

The check must ask for no children at all. Stopping when either child is missing would return 1 on `[1, 2]`, where the answer is 2.

### Cost

**Time** is O(n) in the worst case, such as a chain whose only leaf is at the bottom. It is often far less. One of the tests has 60,000 nodes and its nearest leaf at depth 5, and the walk checks only 12 of them.

**Space** is O(w), where `w` is the number of nodes on the widest level. We hold at most two levels at once. There are no nested calls, so a long chain is safe.
