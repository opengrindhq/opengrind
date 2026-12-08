A string `s` of round brackets is balanced and describes exactly one tree. The first bracket opens the root, and its matching closing bracket is the last character. Every matching pair of brackets is one node. A node's children are the pairs written directly inside it, from left to right.

Give each node a value: number the opening brackets from left to right, starting at 1, so the first opening bracket is node 1. Build the tree and return its root. Every node has a value and a list of children.

## Constraints

- `1 <= s.length <= 20000`
- `s` contains only `(` and `)`
- `s` is balanced and describes exactly one tree
