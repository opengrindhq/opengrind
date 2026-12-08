## Canonical form: sort the children

Give every node a form made of its value and the forms of its two children, with the two children in sorted order. A missing child has the empty form. Two trees are flip equivalent exactly when their root forms are equal, because sorting the children at every node takes away every flip.

This is correct and easy to explain. Written out in full, every node's form lists its whole subtree, so on a long chain the forms together hold about n²/2 values. That gives O(n²) time and space in the worst case. With at most 100 nodes that is tiny, so this is a fine first method.

## Line the children up by value

Compare the two roots. They must hold the same value. Then look at their children. Because every value is different within a tree, a child of one tree can only match the child with the same value in the other. So either the children line up straight (left with left, right with right), or they line up swapped (left with right, right with left). If neither works, the trees are not equivalent. If one works, recurse on the matched pairs.

Take `root1 = [1, 2, 3, 4, 5]` and `root2 = [1, 3, 2, null, null, 5, 4]`. The roots match. In `root1` the children are 2 and 3, and in `root2` they are 3 and 2, so the swapped pairing lines up. Recurse on (2, 2) and (3, 3). In `root1` the node 2 has children 4 and 5, and in `root2` the node 2 has children 5 and 4. The swapped pairing lines up again, and the leaves 4 and 5 match. The answer is true.

| Pair of nodes | Straight lines up? | Swapped lines up? | Action |
|---|---|---|---|
| 1 and 1 | no (2, 3 against 3, 2) | yes | recurse on (2, 2) and (3, 3) |
| 2 and 2 | no (4, 5 against 5, 4) | yes | recurse on (4, 4) and (5, 5) |

Each node is compared once, so the time is O(n). The space is O(h) for the recursion, where h is the height of the tree.

## Not enough

Comparing the children only in their given order misses any tree that needs one flip. Comparing only the sets of values misses trees that hold the same values in different shapes.
