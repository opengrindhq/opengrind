You are given an array `arr` of positive integers. Each value is the value of one leaf. Build a binary tree whose leaves, read from left to right, hold the values of `arr` in that same order. Every node has either no children or exactly two children.

Each internal node costs the product of two numbers: the largest leaf value in its left subtree, times the largest leaf value in its right subtree. Leaves cost nothing.

Return the smallest total cost of the internal nodes over all trees that fit this description.

## Constraints

- `2 <= arr.length <= 40`
- `1 <= arr[i] <= 15`
- The answer is always below 2147483648, so it fits in a 32-bit signed integer.
