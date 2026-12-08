## Walk every route

Every route starts at node `0`, so the search can start there and follow arrows one step at a time. Keep the route so far in one list. When the walk reaches node `n - 1`, save a copy of that list as one answer. Then take the last node off the list and try the next arrow.

The graph has no cycles, so every walk ends: at the last node, or at a node with no arrows left. A walk never meets a node twice, so the list never needs a seen-set.

Walk through `graph = [[1, 2, 3], [2, 3], [3], []]`:

- Start at 0 with route `0`. Try 1: route `0, 1`. Try 2: route `0, 1, 2`. Try 3: route `0, 1, 2, 3`. That ends at node 3, so save it.
- Back at `0, 1`, try 3: save `0, 1, 3`.
- Back at `0`, try 2: route `0, 2`. Try 3: save `0, 2, 3`.
- Back at `0`, try 3: save `0, 3`.

That gives four routes, the four the example expects.

Time is O(2^n × n) in the worst case. A graph of `n` nodes has at most 2^(n-2) routes from node 0 to the last node, and each saved route takes O(n) to copy. Space is O(n) for the route and the walk, not counting the answer.

The limits are small. At 15 nodes a graph can have 8,192 routes, so the answer itself is large, and no method can do much better than listing it.
