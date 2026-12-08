Each node of a rooted tree has a unique number from 0 to `n - 1`. The tree is given as a parent list: `parent[v]` is the parent of node `v`, and -1 marks the root. The order of children is not part of the answer.

You are given two different nodes, `p` and `q`. Re-attach `p` to `q` so that `p` becomes the newest child of `q`, placed after all of `q`'s existing children.

Two situations need care:

- If `p` already hangs directly off `q`, return the list unchanged.
- If `q` is somewhere below `p`, attaching `p` straight to `q` would create a loop. So first `q` takes over `p`'s spot under `p`'s former parent (if `p` was the root, `q` becomes the new root). Then `p` is attached beneath `q`.

Return the resulting parent list, in the same layout, with -1 for the root.

## Constraints

- `2 <= parent.length <= 10^5`
- `parent` describes one tree: exactly one entry is -1, and following parents never loops
- `0 <= p < parent.length`, `0 <= q < parent.length`, and `p != q`
