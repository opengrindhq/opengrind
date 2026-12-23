You are given `head`, the first node of a singly linked list, and two positions, `left` and `right`. Positions count from 1, so the head is at position 1.

Reverse the nodes from position `left` to position `right`, both included. Every other node keeps its place. If `left` equals `right`, nothing changes.

Return the head of the changed list. When `left` is 1, that may be a different node from the one you were given.

<figure data-figure="question"></figure>

## Constraints

- The list has `n` nodes, with `1 <= n <= 500`.
- `-500 <= Node.val <= 500`. Values may repeat.
- `1 <= left <= right <= n`.
