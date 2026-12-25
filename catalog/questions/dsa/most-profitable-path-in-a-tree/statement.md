A tree has `n` nodes, labelled `0` to `n - 1`. `edges[i] = [a, b]` joins nodes `a` and `b`. Node `0` is the root.

Every node has a closed gate. If `amount[i]` is negative, opening the gate at node `i` costs that much. If it is positive, opening the gate pays that much.

Alice starts at node `0` and Bob starts at node `bob`. They set off together, and each moves to a neighbouring node every second.

- Alice picks a leaf, walks straight to it and stops. A leaf is any node other than `0` with exactly one neighbour.
- Bob walks straight to node `0` and stops.

Both open gates as they go, including the one where they start:

- The first to reach a gate opens it, and pays or takes its whole amount.
- If both reach it in the same second, they open it together, and each pays or takes half. Every amount is even.
- A gate that is already open costs nothing and pays nothing.

In the picture below, `bob = 4`. Alice can choose leaf 1, 3 or 4.

<figure data-figure="question"></figure>

Return the largest net income Alice can end with. It can be negative.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`, `edges[i].length == 2`, and `0 <= a, b < n` with `a != b`
- The edges form a tree
- `1 <= bob < n`
- `amount.length == n`, each `amount[i]` is even, and `-10^4 <= amount[i] <= 10^4`
