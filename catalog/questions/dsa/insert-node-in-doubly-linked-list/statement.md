You are given a doubly linked list of positive integers. Each node has a `val`, a `prev` pointer to the node before it, and a `next` pointer to the node after it. The first node has no previous node, and the last node has no next node.

Insert a new node holding `val` so that it sits at position `k` of the list, counting positions from 0. The new node goes in front of the node that was at position `k`. When `k` equals the length of the list, the new node goes at the end.

Return the head of the resulting list. Every prev and next pointer in the result must agree with the order of the nodes, in both directions.

## Constraints

- `1 <= length of the list <= 10^4`
- Each value in the list is a positive integer.
- `0 <= k <= length of the list`
- `1 <= val <= 10^5`
