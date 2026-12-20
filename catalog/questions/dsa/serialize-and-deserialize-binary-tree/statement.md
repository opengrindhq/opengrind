Write a codec for binary trees of integers. A codec has two methods:

- `serialize(root)` turns a tree into one string.
- `deserialize(data)` turns that string back into the tree.

The rebuilt tree must be exactly the tree `serialize` was given: the same values, and each node in the same place. A node with only a right child must come back with only a right child.

The picture below shows the first example.

<figure data-figure="question"></figure>

The tests call `deserialize` on a fresh codec, so the string must hold everything needed. You choose the string's format. Values can be negative and can repeat. The tree can be empty, and an empty tree must come back empty.

## Constraints

- `0 <= number of nodes <= 10^4`
- `-1000 <= Node.val <= 1000`
