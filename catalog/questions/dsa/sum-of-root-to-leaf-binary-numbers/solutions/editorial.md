## Carry the number down the tree

A path reads as a binary number from its first bit to its last. Adding a bit at the end of a number is one step: double the number, then add the bit. So the number for every path can be built on the way down.

Walk from the root with the number so far set to 0. At each node, the number becomes `so_far * 2 + node.val`. If the node has no children, it is a leaf, so add the number to the total. Otherwise, pass the number down to both children and add their totals.

Walk through the first example, `root = [1, 1, 0, 1, 0, null, 1]`:

| Node | Path so far | Number so far | Action |
|---|---|---|---|
| root | 1 | 1 | go down |
| left child | 1, 1 | 3 | go down |
| its left child | 1, 1, 1 | 7 | leaf: add 7 |
| its right child | 1, 1, 0 | 6 | leaf: add 6 |
| right child | 1, 0 | 2 | go down |
| its right child | 1, 0, 1 | 5 | leaf: add 5 |

The total is 7 + 6 + 5 = 18.

Each node is visited once, so the walk takes O(n) time. The recursion keeps one frame per level on the path, so the extra space is O(h), the height of the tree.
