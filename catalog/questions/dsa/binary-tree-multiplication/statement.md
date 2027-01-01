You are given the `root` of a binary tree. Each node holds an integer.

Every node has a **mirror** in the tree. To find it, take the left and right moves that lead from the root to the node. Swap each left for a right and each right for a left. Those moves, again from the root, lead to the mirror. The root needs no moves, so it is its own mirror.

For every node, multiply its value by its mirror's value. Return the sum of these products, modulo `1000000007`.

<figure data-figure="question"></figure>

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. A missing node has no entries for children of its own, and trailing `null` entries are left out. Values may repeat, and a node and its mirror may hold different values.

## Constraints

- `1 <= number of nodes <= 10^5`
- `0 <= Node.val <= 10^4`
- Every node has a mirror, so the left and right sides of the root have mirrored shapes.
