Given a binary tree of integers and a number `x`, return `true` if some node of the tree holds `x`, and `false` otherwise.

The tree is given as a list, `tree`, in level order: from the top level down, each level from left to right.

- The first entry is the root.
- Then, in the same order, each node has two entries for its children: first the left child, then the right.
- An entry of `-1` marks an empty spot, where there is no node. Empty spots have no entries for children.
- Entries of `-1` at the end of the list may be left out.

The picture shows the first example.

<figure data-figure="question"></figure>

The same value may appear in several nodes.

## Constraints

- `1 <= tree.length <= 10^5`
- `tree[0]` is a real node, not `-1`
- `0 <= tree[i] <= 10^4` for every real node
- `-1 <= x <= 10^4`
