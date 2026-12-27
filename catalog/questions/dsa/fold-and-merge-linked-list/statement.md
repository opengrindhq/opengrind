You are given the head of a singly linked list with an even number of nodes, N. Its first N / 2 nodes are the first half, and the other N / 2 nodes are the second half.

Fold the first half over onto the second half, so that every node lands on another one:

- The last node of the first half lands on the first node of the second half.
- The node before it lands on the second node of the second half, and so on outward.
- The first node of the list lands on the last node.

<figure data-figure="question"></figure>

Each pair that lands together becomes one new node, holding the product of the two values. Values can be negative, zero or repeated.

Return the new list of N / 2 nodes, in the order of the second half: the pair with the second half's first node comes first.

## Constraints

- `2 <= N <= 10^5`, and N is even
- `-10^4 <= value of each node <= 10^4`
