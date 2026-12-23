A directed graph has `V` nodes, numbered `0` to `V - 1`. Node `i` has an arrow to each node listed in `adj[i]`, and that list may be empty. The graph has no cycles: following arrows never brings you back to a node you left.

Return all `V` nodes in an order that respects every arrow. If an arrow goes from `u` to `v`, then `u` must come before `v`. Each node appears exactly once.

More than one order can be correct, and any of them is accepted.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= V <= 10^4`
- There are at most `10^4` arrows in total.
- `adj[i]` can list the same node more than once.
