A singly linked list has `N` nodes (`N` is the length of `values`), numbered `0` to `N - 1` from the head. Node `i` holds `values[i]` and links to node `i + 1`. The last node links back to node `cycle_start`, so the list ends in a loop.

<figure data-figure="question"></figure>

Start at the head, node `0`, and follow exactly `steps` links. Return the value of the node you stop on.

## Constraints

- `2 <= values.length <= 10^5`
- `0 <= cycle_start < values.length - 1`
- `1 <= steps <= 10^9`
- `1 <= values[i] <= 10^9`, and values may repeat
