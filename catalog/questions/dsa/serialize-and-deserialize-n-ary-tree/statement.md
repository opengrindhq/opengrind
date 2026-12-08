Design a codec for an N-ary tree of integers. Each node holds one integer and any number of children, and each child can have children of its own.

`serialize` turns a tree into a string. `deserialize` turns that string back into a tree that matches the original exactly: the same values, the same children, in the same order.

The format of the string is up to you. It only has to round-trip.

Create a `Codec` object, call `serialize` with a tree, and then call `deserialize` with the string that `serialize` returned.

## Constraints

- The tree has between 1 and 10,000 nodes.
- The longest path from the root holds at most 1000 nodes.
- Each node value is an integer from -10,000 to 10,000.
- Children keep the order they were given in.
