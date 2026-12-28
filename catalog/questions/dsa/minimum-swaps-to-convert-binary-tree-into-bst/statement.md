You are given an array `arr` that stores a complete binary tree. The node at index `i` has its left child at index `2 * i + 1` and its right child at index `2 * i + 2`, whenever that index is less than `arr.length`. The shape of the tree is fixed. Only the values in the nodes can change.

In one swap, you choose any two nodes and exchange their values.

Return the minimum number of swaps needed to turn the tree into a binary search tree. In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is greater.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 3000`
- `1 <= arr[i] <= 10^5`
- All `arr[i]` are distinct
