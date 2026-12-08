You get the head of a list of top-level nodes. Each top-level node has a `next` pointer to the next top-level node, and a `child` pointer. Every top-level node starts a chain of nodes linked by `child` pointers. Each chain is sorted in non-decreasing order. Only top-level nodes use `next`.

Flatten everything into one sorted list and return the node values in order.

## Constraints

- `1 <= number of top-level nodes <= 100`
- `1 <= number of nodes in each chain <= 100`
- `0 <= node value <= 1000`
- Each chain is sorted in non-decreasing order.
