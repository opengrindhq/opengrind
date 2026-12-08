## Read the list as a tree

The list is the tree in level order. The first entry is the root. The first real node takes the next two entries as its left and right children, the next real node takes the two after those, and so on. A -1 is a missing child, and entries missing from the end of the list are missing children too.

## Give every node a column and a depth

Walk down the tree one level at a time. Each node gets a column: the root is 0, a left child is one less than its parent, and a right child is one more. Each node also gets a depth, one more than its parent's. Every node is visited once, so the walk takes O(n) time.

## Keep the leaves, then sort

When a node has no real children, it is a leaf, so record its column, depth and value. At the end, sort the records by column, then depth, then value, and return the values in that order. The sort handles all three ordering rules, including both tie-breaks.

## Complexity

Walking the tree is O(n). Sorting k leaves takes O(k log k), so the total is O(n log n) time. The queue and the leaf list take O(n) space.

## Walkthrough on [5, 3, 8, -1, 6, 2]

| Node | Column | Depth | Leaf? |
|---|---|---|---|
| 5 (root) | 0 | 0 | no |
| 3 | -1 | 1 | no |
| 8 | 1 | 1 | no |
| 6 | 0 | 2 | yes |
| 2 | 0 | 2 | yes |

The leftmost column is -1, so both leaves are 1 away from it. They share depth 2, so the smaller value comes first. Sorting gives (0, 2, 2) then (0, 2, 6), and the answer is 2, 6.
