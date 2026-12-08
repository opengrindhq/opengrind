You are given a rooted tree of `n` nodes, numbered from 0 to `n - 1`, with node 0 as the root. `parent[i]` is the node directly above node `i`, and `parent[0]` is -1. Every node has an integer label: node `i` has label `labels[i]`.

The subtree of a node `u` is `u` itself together with every node below it, whether directly or through other nodes.

You are also given a list of queries, each naming a node. For each query node `u`, count how many different labels appear among the nodes of `u`'s subtree. Return these counts in the same order as the queries.

## Constraints

- `1 <= n <= 10^5`
- `1 <= len(queries) <= 10^5`
- `parent[0] = -1`, and the parent links form a tree rooted at node 0
- `0 <= labels[i] <= 10^9`
- `0 <= queries[j] < n`
