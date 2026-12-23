You get `head`, the first node of a singly linked list of integers, and an integer `k`.

Shift the list `k` places to the right. One shift moves the last node to the front, and the other nodes keep their order.

<figure data-figure="question"></figure>

Return the first node of the shifted list. An empty list stays empty.

`k` can be larger than the number of nodes, and values can repeat.

## Constraints

- The number of nodes is in the range `[0, 500]`.
- `-100 <= Node.val <= 100`
- `0 <= k <= 2 * 10^9`
