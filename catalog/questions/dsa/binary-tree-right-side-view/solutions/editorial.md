## Walk one level at a time

Walk the tree level by level, from the top, reading each level left to right. The last node on each level is the one you see from the right, so record its value and move on to the next level. To build the next level, add each node's children, skipping missing ones.

This takes O(n) time, where n is the number of nodes, and O(n) space for the widest level.

## Walk right before left, keeping the first node per level

Walk the tree depth first, but always visit the right child before the left child. Keep the depth of the current node. The first node you reach at a depth is the rightmost node on that depth, because the right side of the tree was finished first. So record a node only when its depth has not been recorded yet.

This takes O(n) time and O(h) space, where h is the height of the tree, because the walk only holds the current path.

Walkthrough on `[10, 4, 12, null, 7, null, 9]`. The right side goes first: 10 is recorded for depth 0. Then 12 is reached at depth 1 before 4, so 12 is recorded. Then 9 is reached at depth 2 before 7, so 9 is recorded. The left branch later reaches 4 and 7, but both depths are already recorded. The answer is `[10, 12, 9]`.

Both methods are linear. The depth-first version is the one to know, because it needs no queue and the rule is a single check.
