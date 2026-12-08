## Walk with a list of pieces

The string is built in preorder: write a node's value, then write each child in parentheses, left child first. Recursion does this neatly, but a chain 10,000 nodes deep can run out of call stack in some languages. So this walk uses an explicit list instead.

The list holds pieces still to write. A piece is either plain text, such as `(`, or a node whose text has not been written yet. Take the last piece off the list. Plain text goes straight to the output. A node writes its value, then pushes its own pieces in reverse order, so they come off in the right sequence.

For a node, the pieces are:

- If it has a left child: `(`, the left child, `)`.
- If it has only a right child: `()`. This is the only time an empty pair is needed.
- If it has a right child: `(`, the right child, `)`.

On the first example, `[5, 3, 8, 1]` is the tree with root 5, left child 3 (which has left child 1), and right child 8:

1. Write `5`. Push the pieces for the root: `(`, node 3, `)`, `(`, node 8, `)`.
2. Take `(` and write it. Take node 3, write `3`, and push `(`, node 1, `)`.
3. Take `(`, node 1 (write `1`), and `)`. Then take the root's `)`.
4. Take `(`, node 8 (write `8`, no pieces), and `)`.

The output is `5(3(1))(8)`.

Each node is visited once and each piece is pushed and taken once, so the time is O(n). The list can hold up to O(n) pieces, so the space is O(n).
