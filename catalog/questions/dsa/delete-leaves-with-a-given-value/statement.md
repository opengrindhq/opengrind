You are given the `root` of a binary tree and an integer `target`.

<figure data-figure="question"></figure>

Delete every leaf that holds `target`. A leaf is a node with no children.

Deleting a leaf can turn its parent into a leaf. If the parent holds `target` too, delete it as well. Keep going until no leaf holds `target`. The nodes that stay keep their values and their places.

Return the root of the tree that is left. If every node is deleted, return an empty tree.

Trees are written in level order: top to bottom, left to right, with `null` for a missing child.

## Constraints

- The tree has `1` to `3000` nodes.
- `1 <= Node.val, target <= 1000`
