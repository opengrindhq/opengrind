You are given the `root` of a binary tree with an integer in each node, and an integer `target_sum`. The tree may be empty, and values may repeat.

A downward path starts at any node and follows links from parent to child. It may stop at any node, so it need not begin at the root or end at a leaf. A single node is a path too.

<figure data-figure="question"></figure>

Return how many downward paths have node values that add up to `target_sum`. Two paths are different if they use different nodes, even when the values are the same.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[1, 2, 3, 4, 5, null, 6]` is the tree in the picture, where 3 has a right child 6 and no left child.

## Constraints

- `0 <= number of nodes <= 1000`
- `-10^9 <= node value <= 10^9`
- `-1000 <= target_sum <= 1000`
