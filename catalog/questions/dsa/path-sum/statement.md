You are given the `root` of a binary tree with an integer in every node, and an integer `target_sum`.

A path here starts at the root, steps down from a node to one of its children, and ends at a leaf. A leaf is a node with no children.

<figure data-figure="question"></figure>

Return `true` if the values on some path add up to exactly `target_sum`, and `false` otherwise. An empty tree has no paths, so the answer is `false`.

## Constraints

- The tree has `0` to `5000` nodes.
- `-1000 <= node value <= 1000`
- `-1000 <= target_sum <= 1000`
