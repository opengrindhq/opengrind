## Walk the left side, the leaves and the right side

You could trace the boundary with a finger in one go. Code can't, because each part follows its own rule. The sides are paths of nodes that have children. The leaves can sit at any depth, on any branch. And the right side is read upwards, while a tree only links downwards.

So don't look for one walk that does it all. Add the root, then find each part with its own walk, and join the results.

### The left side

Start at the root's left child. While the node is not a leaf, add it. Then go to its left child, or to its right child if there is no left one.

The picture below runs this on the third example. Watch node 3: it has no left child, yet the side goes on through 4.

<figure data-figure="left-side"></figure>

The walk stops at the first leaf without adding it. That leaf belongs to the next part, and adding it here would list it twice.

### The leaves

The last level is not enough, because a leaf can sit higher up. So visit every node below the root, the whole left side of each node before its right side. Going down one side fully before the other is called depth-first search, or DFS. Add a node only when it has no children.

Watch nodes 7 and 1 in the picture below. Node 7 is low in the tree but has a child, so it is not added. Node 1 is higher up and is a leaf, so it is.

<figure data-figure="leaves"></figure>

### The right side

This walk mirrors the first: go right, or left when there is no right child. But it meets the nodes top down, and the answer needs them bottom up. So hold them in a list of their own, `right`, and add that list in reverse.

<figure data-figure="right-side"></figure>

### Why it's correct

The two side walks keep only nodes with children, and the leaf walk keeps only nodes without. So no node is added by both. The sides can't share a node either, since one lies under the root's left child and the other under its right child.

The order of the leaves is right because of the order of the calls. Take any two leaves. Their paths from the root part at some node, and the walk finishes that node's left side first.

Two slips are common:

- **Starting the leaf walk at the root.** A tree with only the root, `[4]`, then gives `[4, 4]`: once as the root and once as a leaf. Starting at the root's two children avoids it.
- **Adding the right side as it is met.** On `[5, null, 4, null, 6, null, 2]` that gives `[5, 2, 4, 6]`. The answer is `[5, 2, 6, 4]`.

### Cost

The leaf walk visits each node below the root once. A node on a side is visited once more by its side walk. So no node is visited more than twice, and the time is O(n) for n nodes.

The open calls of the leaf walk and the list `right` each hold at most one node per level. So the extra space is O(h), where `h` is the height of the tree, besides the list returned. In a tree that is one long chain, `h` is n.
