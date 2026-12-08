You are given a rooted tree with `n` nodes numbered from 0 to `n - 1`. Node `i` holds the value `values[i]`, and `parents[i]` is the index of its parent node (not its value). Exactly one node has parent `-1`; that node is the root.

Data is passed through the tree like this. It starts at a chosen node, called the start, and the start is the first node to receive it. From any node that has the data, it moves to a neighbour that does not have it yet (the node's parent or one of its children). When there is a choice, it goes to the neighbour with the smallest value. Once the data has entered a neighbour, it reaches everything on that side of the tree before it goes back for the next neighbour.

For each query `[start, k]`, return the value of the `k`-th node to receive the data, counting the start as the 1st.

Return the answers in the same order as the queries.

## Constraints

- `1 <= n <= 1000`, where `n` is the length of `values`
- `parents` has length `n`, and its entries form a tree with exactly one `-1`
- `-10^9 <= values[i] <= 10^9`, and all values are distinct
- `1 <= queries.length <= 1000`
- each query is `[start, k]` with `0 <= start < n` and `1 <= k <= n`
