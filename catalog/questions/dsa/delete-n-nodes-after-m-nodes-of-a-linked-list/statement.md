You get the head of a singly linked list, and two whole numbers `m` and `n`.

Change the list in this way. Start at the head. Keep the next `m` nodes, counting the current one. Then remove the next `n` nodes after them. Repeat that pattern, keeping `m` and removing `n`, until the end of the list. If the list runs out part way through a step, stop there.

Return the head of the changed list. The first node is always kept, since the first step starts with keeping.

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `1 <= Node.val <= 10^6`
- `1 <= m, n <= 1000`
