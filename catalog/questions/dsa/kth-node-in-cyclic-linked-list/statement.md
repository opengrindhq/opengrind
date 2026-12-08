Imagine a singly linked list of `N` nodes (`N` is the length of `values`), numbered `0` to `N - 1` from the head, where node `i` holds `values[i]`. Node `i` links to node `i + 1` for every `i` before the last. The last node links back to node `cycle_start`, so the list ends in a loop.

Start at the head (node 0) and move to the next node exactly `steps` times. Return the value stored in the node you stop on.

## Constraints

- `2 <= values.length <= 10^5`
- `0 <= cycle_start < values.length - 1`
- `1 <= steps <= 10^9`
- `1 <= values[i] <= 10^9`
- `steps` can be much larger than `values.length`, so the walk can't take one step per move.
