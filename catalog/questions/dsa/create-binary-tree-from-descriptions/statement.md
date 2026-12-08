You are given a list `descriptions`. Each item is `[parent, child, is_left]`. It says that `child` is a child of `parent` in a binary tree whose values are all unique. If `is_left` is `1`, `child` is the left child of `parent`. If `is_left` is `0`, `child` is the right child of `parent`.

Build the tree that the descriptions describe, and return its root. The descriptions always describe a valid binary tree.

## Constraints

- `1 <= descriptions.length <= 10^4`
- `descriptions[i].length == 3`
- `1 <= parent, child <= 10^5`
- `is_left` is `0` or `1`
- The descriptions describe a valid binary tree: every node has at most one left child and one right child, and every node except the root appears as a child in exactly one description.
