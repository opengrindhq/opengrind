There is a tree with `n` nodes numbered 0 to `n - 1`. Node `i` holds the lowercase letter `letters[i]`. The tree is given by `edges`: `n - 1` pairs `[u, v]`, each joining two nodes. Every node can reach every other node.

`ops` is a list of operations, applied in order:

- `[1, u, x]` changes the letter on node `u` to the letter with index `x`, where `0` is `a` and `25` is `z`. The new letter may be the same as the old one.
- `[2, u, v]` counts the distinct letters on the path from node `u` to node `v`, both ends included. `u` and `v` may be the same node.

<figure data-figure="question"></figure>

Let `C_1, C_2, ...` be the answers to the queries, in order. Changes are not counted in this numbering. Return the sum of `C_k * 3^k` over all queries, modulo 1000000007. If there are no queries, return 0.

## Constraints

- `2 <= n <= 100000`
- `letters` has exactly `n` lowercase letters
- `edges` has `n - 1` pairs `[u, v]` that form a tree
- `1 <= len(ops) <= 100000`
- Each operation is `[1, u, x]` with `0 <= u < n` and `0 <= x <= 25`, or `[2, u, v]` with `0 <= u, v < n`
