A binary tree can be written as a string. A node is written as its value, which may start with a minus sign, followed by up to two groups in parentheses. Each group holds the same kind of description for one child: the left child's group is written first, then the right child's group.

An empty pair of parentheses `()` means that side has no child. So `1()(3)` is a root with value `1`, no left child, and a right child with value `3`.

Given the string `s`, build the tree it describes and return its root. A tree is shown as a list in level order: the root first, then each level from left to right, with `null` for a missing child. Trailing `null` values are left out.

## Constraints

- `0 <= s.length <= 3 * 10^4`
- `s` contains only digits, `(`, `)` and `-`.
- Every number in `s` has an absolute value of at most `2^30`.
- `s` always describes a valid tree.
