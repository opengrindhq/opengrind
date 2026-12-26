You get the head of a singly linked list, and two integers `m` and `n`. Change the list in rounds, starting at the head:

1. Keep the next `m` nodes.
2. Remove the `n` nodes after them.

The next round starts at the first node you have not reached yet. Stop when the list ends, even if that is in the middle of a round.

Return the head of the changed list. The kept nodes stay in their order, and the first node is always kept.

The picture below shows the first example, with `m = 1` and `n = 2`.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `1 <= Node.val <= 10^6`, and values can repeat.
- `1 <= m, n <= 1000`
