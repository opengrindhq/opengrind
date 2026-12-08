You get the head of a singly linked list. Every node holds a whole number from 0 to 1000. The list starts and ends with a node holding 0, and no two zeros sit next to each other, so every pair of neighbouring zeros has at least one number between them.

Each run of numbers between two zeros forms a group. Make a single node for each group, holding the sum of that group's numbers, and drop every zero node. Return the head of the new list, whose nodes hold the group sums in the same order as the groups.

## Constraints

- `3 <= number of nodes <= 2 * 10^5`
- `0 <= Node.val <= 1000`
- No two consecutive nodes hold 0.
- The first and last nodes hold 0.
