## Walk down to the level above the new row, then give each node there two new children

The new row must sit between two levels, but a tree has no list of its levels. Each node links only to its own children.

The plain way is to build the changed tree from scratch. Copy every node into a new tree, and add the new row on the way past its level. That is correct. But it copies all `n` nodes, up to 10,000 of them, even when only one needs a new child.

Look at what really changes. The only nodes that get new children are the ones on level `depth - 1`, just above the new row. Everything else keeps the children it had. So we can leave the old tree in place and change those few links.

The picture below shows what one such node gets, on the first example. Watch the two colours: each old subtree moves down as one piece and stays on its own side.

<figure data-figure="one-node"></figure>

### Find the level above

Keep a list, `level`, that starts with only the root, which is level 1. Replace it with the children of its nodes, and it holds level 2. Do this `depth - 2` times, and it holds level `depth - 1`. When `depth` is 2, that is no replacements at all: the root is the node above the new row.

The picture below does this for a new row at level 3. The two wrong versions further down walk the same way, and go wrong only after it.

<figure data-figure="walk-down"></figure>

Walking a tree one level at a time like this is called breadth-first search, or level-order traversal.

Then give each node in the list two new children. The new left child takes the old left subtree on its left. The new right child takes the old right subtree on its right. Read each old child before you replace it, or its subtree is lost.

### When depth is 1

The top level has no level above it, so the rule needs one special case. It comes first in the code.

<figure data-figure="depth-one"></figure>

### Why nothing is missed

Every node below the root is a child of a node one level up. So if the list holds a whole level, its children are the whole next level. The new row then goes under every node it should. Each old subtree is linked under exactly one new child, so no old node is lost.

The new row may even be one level below the deepest leaves. The same steps work there: in the `three-level-row` test, all four nodes in the list are leaves, and nothing hangs under the new children. It looks like the red gap in the next picture, filled in under every leaf.

### Two ways to get it wrong

A leaf has no subtree to move, so it is tempting to skip it. The picture below shows the `leaf-under-row` test, where that leaves a gap in the row.

<figure data-figure="skipped-leaf"></figure>

The other mistake is to move the old left subtree and forget the right one. The picture below shows it on the `right-branch-trap` test.

<figure data-figure="lost-subtree"></figure>

### Cost

The walk visits only the nodes down to level `depth - 1`, and each new child takes constant work. For a row near the top, that is a few nodes, not the whole tree. For a row near the bottom it can be every node, so the time is still O(n), the same as copying the tree.

The list holds one level at a time, and the widest level can hold about half the nodes. So the extra space is O(n) in the worst case. No recursion is used, so a tree 10,000 levels deep is safe.
