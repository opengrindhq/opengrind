A singly linked list holds integers, one value per node. Let `before` be the sum of the values of all nodes before a node, and `after` be the sum of the values of all nodes after it. A node is k-balanced when the absolute difference between `before` and `after` is at most `K`. The sum before the head is 0, and the sum after the tail is 0.

Return true if every node is k-balanced, and false if even one node is not. An empty list counts as balanced.

## Constraints

- `0 <= the number of nodes <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- `0 <= K <= 10^9`
- Sums can go past the 32-bit range, so use 64-bit integers.
