You are given the root of a binary tree and an integer `k`.

A subtree is a node together with every node below it. Its size is the number of nodes it has. A subtree is perfect when both of these hold:

- all its leaves are at the same depth,
- every node above the leaves has two children.

A leaf on its own is a perfect subtree of size 1.

Return the `k`-th largest size among the perfect subtrees. Equal sizes count once for each subtree, so sizes 3, 1 and 1 have 1 as both the second and the third largest. If there are fewer than `k` perfect subtrees, return `-1`.

The tree is given level by level, with `null` for a missing child. The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is in the range `[1, 2000]`.
- `1 <= Node.val <= 2000`. Values can repeat, and they don't affect the answer.
- `1 <= k <= 1024`
