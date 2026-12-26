A binary tree has `n` nodes, numbered from `0` to `n - 1`. You don't get the root. Instead, every node knows only its parent: `parent[i]` is the number of node `i`'s parent, and the root's entry is `-1`.

You are given two different nodes, `p` and `q`. Return the number of their lowest common ancestor: the node farthest from the root that has both `p` and `q` in its subtree. A node counts as part of its own subtree, so if `p` sits above `q`, the answer is `p` itself.

The picture shows the first example, with its parent list drawn as a tree. Node 5 is the root, so its parent is `-1`.

<figure data-figure="question"></figure>

Find the answer by climbing from `p` and `q` along parent links. The tests check only the number you return.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `parent`.
- Exactly one entry of `parent` is `-1`, for the root. Every other entry is a node number from `0` to `n - 1`.
- The parent links form one tree with no cycles, and every node has at most 2 children.
- Node numbers are in no particular order: a parent's number may be larger or smaller than its child's.
- `0 <= p, q < n` and `p != q`.
