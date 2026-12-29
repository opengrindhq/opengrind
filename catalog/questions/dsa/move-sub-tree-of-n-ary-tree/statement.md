A rooted tree has `n` nodes, numbered from 0 to `n - 1`. It is given as a list: `parent[v]` is the parent of node `v`, and the root has -1.

You are also given two different nodes, `p` and `q`. Move `p`, with everything below it, so that `p` becomes the last child of `q`.

- If `p` is already a child of `q`, nothing changes.
- If `q` is not below `p`, only `p` gets a new parent.
- If `q` is somewhere below `p`, first move `q` to `p`'s old place, under `p`'s old parent. If `p` was the root, `q` becomes the root. Then hang `p` under `q`.

A node that moves keeps its other children. The picture shows the last case, with `p = 1` and `q = 5`.

<figure data-figure="question"></figure>

Return the new parent list. It doesn't show the order of children, so only the parents matter.

## Constraints

- `2 <= parent.length <= 10^5`
- `parent` describes one tree: exactly one entry is -1, and following parents always leads to the root
- `0 <= p, q < parent.length`, and `p != q`
