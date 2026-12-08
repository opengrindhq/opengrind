Given a string `expression` that encodes a ternary expression, build the binary tree it describes and return that tree's level-order list.

The string uses lowercase English letters, `?` and `:`. It is a valid ternary expression, written as `c?t:f`. Here `c` is a single letter, and `t` and `f` are each either a single letter or another ternary expression. A letter may repeat.

Build the tree as follows. Each letter is a node. In `c?t:f`, the letter `c` is the parent of the tree for `t` (its left child) and the tree for `f` (its right child). A letter that is not followed by `?` is a leaf with no children.

Return a list of letters. Start with the root's letter. Then go through the real nodes in level order (the root first, then each level from left to right). For each node, add its left child's letter, then its right child's letter, writing `#` for a missing child. Last, remove every `#` from the end of the list.

## Constraints
- `1 <= expression.length <= 10^4`
- `expression` is a valid ternary expression made only of lowercase letters, `?` and `:`
