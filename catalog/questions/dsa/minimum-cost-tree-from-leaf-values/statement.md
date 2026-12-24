You are given an array `arr` of positive integers. Each value is one leaf of a binary tree. The leaves, read from left to right, must be the values of `arr` in the same order. Every node that isn't a leaf has exactly two children.

A node that isn't a leaf costs the largest leaf in its left subtree times the largest leaf in its right subtree. Leaves cost nothing. A tree costs the sum of all its nodes.

<figure data-figure="question"></figure>

Return the smallest cost of any such tree.

## Constraints

- `2 <= arr.length <= 40`
- `1 <= arr[i] <= 15`, and values may repeat.
- The answer fits in a 32-bit signed integer.
