## Walk one level at a time

Walk the tree level by level, from the top. Keep the nodes of the current level in order, and record the first one, since it is the furthest left. Then build the next level from the children of these nodes, skipping missing children, and repeat until no nodes are left.

Each node is handled once, so the time is O(n) for n nodes. The space is the width of the widest level, which is O(n) in the worst case.

## Walk left before right, keeping the first node per level

Walk the tree depth first, always going into the left child before the right child. Track the depth of each node. The first node reached at a depth is the leftmost node on that depth, because the whole left side was finished before the right side. So record a node only when its depth has no value yet.

This takes O(n) time. The space is O(h), where h is the height of the tree, because the walk only holds the path it is on and the right siblings still waiting their turn.

Walkthrough on `[4, 6, 2, null, 7, 1]`. The walk starts at 4 and records it for depth 0. It goes left to 6 and records it for depth 1. Then 6's right child 7 is reached at depth 2, and it is recorded. The walk then returns to 2 and 1. Both depths are already recorded, so nothing changes. The answer is `[4, 6, 7]`.

Both methods are linear. The depth-first walk is the one to know, because it needs no level lists and the rule is a single check.
