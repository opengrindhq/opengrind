You are given a rooted tree of `n` nodes, numbered from 0 to `n - 1`, with node 0 as the root. `parent[i]` is the node directly above node `i`, and `parent[0]` is -1. Node `i` carries the integer label `labels[i]`, and several nodes may share a label.

The subtree of a node `u` is `u` itself together with every node below it, whether directly or through other nodes.

Each entry of `queries` names a node `u`. Count how many different labels appear in `u`'s subtree.

<figure data-figure="question"></figure>

Return the counts in the same order as the queries. The same node may be asked about more than once.

## Constraints

- `1 <= n <= 10^5`
- `1 <= len(queries) <= 10^5`
- `parent[0] = -1`, and the parent links form a tree rooted at node 0
- `0 <= labels[i] <= 10^9`
- `0 <= queries[j] < n`
