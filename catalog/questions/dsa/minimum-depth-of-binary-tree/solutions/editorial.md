## Recurse into both children

Answer the question for each side of the root, then combine. An empty tree has depth 0. A node with two children has depth one more than the smaller of its two sides. A node with only one child must take that child's side, because the missing side is not a path to a leaf.

This is correct, and it visits every node, so it takes O(n) time. The recursion also goes as deep as the tree, which is O(h) space. On a chain of 100,000 nodes that depth can be too much for the call stack.

## Visit level by level and stop at the first leaf

Keep the nodes of the current level in a list. Count the level. If any node in it has no children, that is the shallowest leaf, so return the count. Otherwise replace the list with the children of this level and repeat.

Because the levels are visited from the top, nothing deeper than the answer is ever looked at. It still takes O(n) time in the worst case, and O(w) space, where w is the widest level.

On the first example, `[8, 3, 12, null, 5, 10, 20, null, null, 9, 11]`:

| Level | Nodes | Any without children? |
|---|---|---|
| 1 | 8 | no |
| 2 | 3, 12 | no |
| 3 | 5, 10, 20 | yes, 5 and 20 |

The walk stops at level 3 with depth 3. The leaves 9 and 11, under node 10, are never looked at.
