You are given `head`, the first node of a singly linked list, and an integer `k`. Move the node that is `k` places from the end to the front of the list. The last node is 1 place from the end.

<figure data-figure="question"></figure>

All the other nodes keep their order. Return the first node of the changed list. If the node to move is already first, the list stays as it is.

Values can repeat, so go by a node's place, not its value.

## Constraints

- `1 <= n <= 200000`, where `n` is the number of nodes
- `1 <= k <= n`
- `-10^9 <= value <= 10^9`
