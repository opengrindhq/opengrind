Design a `Codec` with two methods. `serialize(root)` turns a binary search tree into a string. `deserialize(data)` rebuilds the same tree from that string. The tests create a separate `Codec` for each call, so nothing can be kept between calls except what is in the string.

A binary search tree keeps every value in its left subtree below the node's value, and every value in its right subtree above it, so no value appears twice. An empty tree is a valid input.

There is no required format for the string.

## Constraints

- The number of nodes is between `0` and `10^4`.
- `0 <= Node.val <= 10^4`
- The input tree is always a valid binary search tree.
