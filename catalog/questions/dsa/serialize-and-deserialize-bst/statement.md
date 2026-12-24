Write a codec for binary search trees. A `Codec` has two methods:

- `serialize(root)` turns a tree into one string.
- `deserialize(data)` turns that string back into the same tree.

The rebuilt tree must have the same values, with every node in the same place.

In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger. No value appears twice.

The picture below shows the first example.

<figure data-figure="question"></figure>

You choose the string's format. The tests call each method on a new `Codec`, so the string must hold everything needed. The tree can be empty, and an empty tree must come back empty.

## Constraints

- `0 <= number of nodes <= 10^4`
- `0 <= Node.val <= 10^4`
