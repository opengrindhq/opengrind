You are given the head of a doubly linked list of positive integers. Each node has a `val`, a `prev` pointer to the node before it, and a `next` pointer to the node after it. The first node's `prev` and the last node's `next` are empty.

Insert a new node holding `val` so that it stands at position `k`. Positions count from 0. The node that was at position `k`, and every node after it, moves one position along. When `k` equals the length of the list, the new node goes after the last node.

<figure data-figure="question"></figure>

Return the head of the resulting list. The `next` pointers must give the nodes in order, and the `prev` pointers must give the same nodes in reverse. Values can repeat.

## Constraints

- `1 <= length of the list <= 10^4`
- `1 <= value of each node <= 10^5`
- `0 <= k <= length of the list`
- `1 <= val <= 10^5`
