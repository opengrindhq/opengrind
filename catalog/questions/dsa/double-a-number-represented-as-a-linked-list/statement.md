A non-negative whole number is stored in a linked list, one digit per node. The most significant digit comes first. The list is never empty, and it has no leading zeros unless the number is zero itself.

Build the linked list for twice that number, and return its head. The result is written the same way: most significant digit first, one digit per node, no leading zeros. Twice zero is a single node holding `0`.

## Constraints

- The number of nodes is between `1` and `10^4`.
- `0 <= Node.val <= 9`
- The input has no leading zeros, except when the number is `0` itself.
