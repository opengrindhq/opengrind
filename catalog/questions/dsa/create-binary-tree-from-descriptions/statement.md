You are given a list `descriptions` that describes a binary tree. Every node of the tree has a different value.

Each item is `[parent, child, is_left]` and names one link of the tree:

- If `is_left` is `1`, `child` is the left child of `parent`.
- If `is_left` is `0`, `child` is the right child of `parent`.

<figure data-figure="question"></figure>

The items can come in any order. Together they always describe one valid binary tree.

Build the tree and return its root.

## Constraints

- `1 <= descriptions.length <= 10^4`
- `descriptions[i].length == 3`
- `1 <= parent, child <= 10^5`
- `is_left` is `0` or `1`
