A singly linked list holds integers, one value per node. Each node splits the list in two. Let `before` be the sum of the values of all nodes before it, and `after` be the sum of the values of all nodes after it. The node's own value is in neither sum. A side with no nodes has a sum of 0.

The gap at a node is the absolute difference between `before` and `after`. A node is k-balanced when its gap is at most `k`.

Return true if every node is k-balanced, and false if even one node is not. An empty list counts as balanced.

<figure data-figure="question"></figure>

## Constraints

- `0 <= the number of nodes <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- `0 <= k <= 10^9`
- Sums can go past the 32-bit range, so use 64-bit integers.
