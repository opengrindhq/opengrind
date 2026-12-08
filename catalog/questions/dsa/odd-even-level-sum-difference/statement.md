A binary tree is given as a list of values in level order. Position 0 is the root. After the root, each real node owns the next two entries: its left child, then its right child. Read the real nodes from the top level down, left to right, and give each one the next two entries in turn. An entry holding -1 means that child is missing. If the list ends before an entry is reached, that entry counts as -1. Entries after the last one that a real node needs are ignored. If position 0 holds -1, the tree is empty.

Level 1 is the root, level 2 holds its children, and so on. Find the sum of the values on odd levels and the sum of the values on even levels. Return the absolute difference between the two sums.

## Constraints

- `1 <= len(values) <= 10^5`
- Each entry is -1 or a value from 0 to 10^4.
