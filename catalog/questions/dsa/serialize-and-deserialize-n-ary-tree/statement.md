Write a codec for N-ary trees of integers. In an N-ary tree, a node can have any number of children, and they are kept in order. A codec has two methods:

- `serialize(root)` turns a tree into one string.
- `deserialize(data)` turns that string back into the tree.

The rebuilt tree must be exactly the tree `serialize` was given: the same values, under the same parents, with children in the same order.

The picture below shows the first example.

<figure data-figure="question"></figure>

The tests call `deserialize` on a fresh codec, so the string must hold everything needed. You choose the string's format. Values can be zero or negative, and they can repeat.

## Constraints

- The tree has between 1 and 10,000 nodes.
- The longest path from the root holds at most 1000 nodes.
- Each node value is an integer from -10,000 to 10,000.
