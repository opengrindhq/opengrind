You are given the root of a binary tree. Each node holds an integer and may have a left child and a right child. Values may repeat.

Read the tree one level at a time, from the top. Write the first level, which is only the root, from left to right. Write the second level from right to left, the third from left to right, and so on, switching direction on every level.

Return one list for each level, from the top down, with its values in the order they were written. For an empty tree, return an empty list.

<figure data-figure="question"></figure>

The examples write a tree as a list, level by level, always from left to right. The first entry is the root. Then come the two children of each node in turn, with `null` for a missing child. A missing node has no children listed, and `null` entries at the end are left out.

## Constraints

- The tree has between 0 and 2000 nodes.
- Each value is between -100 and 100, inclusive.
