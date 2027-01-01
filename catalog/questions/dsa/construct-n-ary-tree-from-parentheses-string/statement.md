A string `s` of round brackets describes one tree. Every matching pair of brackets is a node. The pairs written directly inside it are its children, from left to right. The outermost pair is the root.

<figure data-figure="question"></figure>

The value of a node comes from its opening bracket. Count the opening brackets from left to right, starting at 1: the first one is node 1, the second is node 2, and so on.

Build the tree and return its root. Each node has a value `val` and a list `children`. A node with no pairs inside it has an empty list.

## Constraints

- `2 <= s.length <= 20000`
- `s` contains only `(` and `)`.
- `s` is balanced and describes exactly one tree: the first bracket is closed by the last one.
