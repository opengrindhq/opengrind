You are given a tree with `n` nodes, numbered from 0 to `n - 1`. Node `i` holds the value `values[i]`. `parents[i]` is the number of its parent node, not the parent's value. The root is the one node whose parent is `-1`.

Data starts at one node, the start, and passes through the whole tree:

- The start receives the data first.
- From a node, the data moves to a neighbour that does not have it yet. A node's neighbours are its parent and its children.
- When there is a choice, it goes to the neighbour with the smallest value.
- It reaches everything on that neighbour's side of the tree before it comes back for the next neighbour.

Each query is `[start, k]`, where `start` is a node number. Its answer is the value of the `k`-th node to receive the data, counting the start as the 1st.

Return the answers in the order of the queries.

The picture shows the tree and the queries of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`, where `n` is the length of `values`
- `parents` has length `n` and describes one tree, with exactly one `-1`
- `-10^9 <= values[i] <= 10^9`, and all values are different
- `1 <= queries.length <= 1000`
- `0 <= start < n` and `1 <= k <= n` in every query
