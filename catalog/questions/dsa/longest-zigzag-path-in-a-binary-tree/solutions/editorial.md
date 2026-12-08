## Walk a zigzag from every node

Pick any node as the start. The rest of a zigzag is forced: after a left step you must go right, then left again, and so on. So from a start you can walk the zigzag once beginning left and once beginning right, and count the steps until the next side is missing. Do this for every node and keep the longest walk.

This is correct, and each walk is easy to follow. But many starts walk the same stretch of the tree. On a long chain that zigzags all the way down, a start at depth d walks all the way to the bottom, so the walks add up to about n²/2 steps. That is O(n × h) time, where h is the height, which is O(n²) on a chain. Space is O(h) for the walk.

## Keep two lengths for each node, from the bottom up

For each node, work out two numbers. `left` is the longest zigzag that starts at the node with a left step. `right` is the longest that starts with a right step.

A zigzag that starts with a left step is that step plus a zigzag that starts with a right step from the left child. So `left` of a node is 1 plus `right` of its left child. If there is no left child, `left` is 0, because no step is taken. `right` is the mirror image.

Each node's two numbers depend only on its children, so visit the children first. Take the best of all the `left` and `right` values as the answer.

On the first example, `[5, null, 9, 8, null, null, 3]`, the bottom nodes come first:

| Node | Left child | Right child | left | right |
|---|---|---|---|---|
| 3 | none | none | 0 | 0 |
| 8 | none | 3 | 0 | 1 + left(3) = 1 |
| 9 | 8 | none | 1 + right(8) = 2 | 0 |
| 5 | none | 9 | 0 | 1 + left(9) = 3 |

The largest value is 3, from the path 5, 9, 8, 3.

Each node is visited once, so this is O(n) time and O(n) space for the two lengths of every node.
