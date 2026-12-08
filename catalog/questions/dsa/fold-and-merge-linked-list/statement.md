You are given a singly linked list with an even number of nodes, `N`. Cut it into two halves of `N / 2` nodes each: the first half and the second half.

Fold the first half over the second half. The last node of the first half lands on the first node of the second half, the node before that lands on the second node of the second half, and so on. Each pair of nodes that land on each other becomes one new node whose value is the product of their two values.

Return the new list of N / 2 nodes. Its first node comes from the first node of the second half, its second node from the second node of the second half, and so on.

## Constraints

- `2 <= N <= 10^5`, and N is even
- `-10^4 <= value of each node <= 10^4`
