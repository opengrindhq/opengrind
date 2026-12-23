You are given the `root` of a binary tree with an integer in every node, and an integer `target_sum`.

A path here starts at the root, steps down from a node to one of its children, and ends at a leaf. A leaf is a node with no children. Find every path whose values add up to exactly `target_sum`.

<figure data-figure="question"></figure>

Return each path as the list of its values, from the root down to the leaf. The paths may come in any order. Two leaves can give the same list of values: return one list for each leaf. If no path matches, or the tree is empty, return an empty list.

## Constraints

- The tree has `0` to `5000` nodes.
- `-1000 <= node value <= 1000`
- `-2000 <= target_sum <= 2000`
