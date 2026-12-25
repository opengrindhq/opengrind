You get the head of a singly linked list of whole numbers. The first and last nodes hold 0, and no two zeros sit next to each other.

The numbers between one zero and the next form a group. Every group has at least one number, and the list has at least one group.

Replace each group with a single node holding the sum of its numbers, and drop every zero. Return the head of the resulting list, with the sums in the same order as their groups.

<figure data-figure="question"></figure>

## Constraints

- `3 <= number of nodes <= 2 * 10^5`
- `0 <= Node.val <= 1000`
- No two consecutive nodes hold 0.
- The first and last nodes hold 0.
