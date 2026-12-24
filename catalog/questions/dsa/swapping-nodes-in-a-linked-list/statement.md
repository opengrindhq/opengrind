You are given `head`, the first node of a singly linked list, and an integer `k`.

Take the node that is `k` places from the start and the node that is `k` places from the end. Swap the values in those two nodes, and return the head of the list. The first node is 1 place from the start, and the last node is 1 place from the end.

<figure data-figure="question"></figure>

The nodes and their links stay where they are. If both counts reach the same node, nothing changes.

## Constraints

- `1 <= list length <= 10^5`
- `1 <= k <= list length`
- `0 <= node value <= 100`
