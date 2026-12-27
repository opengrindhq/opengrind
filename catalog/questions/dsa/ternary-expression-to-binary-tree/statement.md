A ternary expression chooses between two results: `c?t:f` means "if `c` is true, take `t`, otherwise take `f`". You are given one as a string, `expression`. Turn it into a binary tree and return the tree's level-order list.

A valid expression has one of two forms:

- a single lowercase letter
- `c?t:f`, where `c` is a single letter, and `t` and `f` are valid expressions themselves

Every letter becomes a node. In `c?t:f`, the node `c` has the root of `t`'s tree as its left child and the root of `f`'s tree as its right child. Every other letter is a leaf. A letter may appear more than once, and each appearance is its own node.

Return a list of strings, built like this:

1. Start with the root's letter.
2. Go through the nodes from the top level down, left to right. For each node, add its left child's letter, then its right child's. Write `#` for a missing child. A `#` is not a node, so it has no children of its own.
3. Remove every `#` from the end of the list.

The picture shows the third example: its string, its tree and the list to return.

<figure data-figure="question"></figure>

## Constraints
- `1 <= expression.length <= 10^4`
- `expression` is valid and holds only lowercase letters, `?` and `:`
