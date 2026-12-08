Write a codec for binary trees of integers. A codec has two methods:

- `serialize(root)` turns a tree into a string.
- `deserialize(data)` turns that string back into the same tree.

Any format works, as long as `deserialize` rebuilds exactly the tree that `serialize` was given, including where its missing children are. The tests use a fresh codec for `deserialize`, so the string must hold everything it needs. An empty tree is a valid input.

## Constraints

- `0 <= number of nodes <= 10^4`
- `-1000 <= Node.val <= 1000`
