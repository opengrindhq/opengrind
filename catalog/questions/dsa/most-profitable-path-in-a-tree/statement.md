There is a tree with `n` nodes labelled `0` to `n - 1`, rooted at node `0`. `edges[i] = [a, b]` joins nodes `a` and `b`.

Every node has a gate. `amount[i]` is the price to open the gate at node `i` when it is negative, and the reward for opening it when it is positive. Every amount is even, so a split is always an integer.

Alice starts at node `0`. Bob starts at node `bob`. Each second, both walkers move to a neighbouring node.

- Alice walks towards a leaf, which is any node other than `0` with only one neighbour, and stops there.
- Bob walks towards node `0` and stops there.

Each walker also opens the gate at the node where it starts, at second 0. A gate that is still closed when a walker reaches it is opened by that walker, who pays the price or takes the reward. A gate that is already open gives nothing. If both walkers reach a closed gate in the same second, they open it together, and each one gets half of the amount.

Return the largest net income Alice can get by choosing her leaf.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`, `edges[i].length == 2`, and `0 <= a, b < n` with `a != b`
- The edges form a tree
- `1 <= bob < n`
- `amount.length == n`, each `amount[i]` is even, and `-10^4 <= amount[i] <= 10^4`
