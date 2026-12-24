You are given a string `s` that describes a binary tree. Build the tree and return its root.

A node is written as its value, then up to two groups in parentheses. The value may start with a minus sign. The first group describes the left child and the second the right child, each written in the same way.

<figure data-figure="question"></figure>

An empty group `()` means there is no child on that side. So `1()(3)` is a root `1` with no left child and a right child `3`. A node with no groups has no children.

If `s` is empty, the tree is empty. Values may repeat.

The answer is shown in level order: the root, then each level from left to right. A missing child is shown as `null`, and trailing `null` values are left out.

## Constraints

- `0 <= s.length <= 3 * 10^4`
- `s` contains only digits, `(`, `)` and `-`.
- Every number in `s` has an absolute value of at most `2^30`.
- `s` always describes a valid tree, or is empty.
