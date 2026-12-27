A binary tree is complete when every level is full, except possibly the last. The nodes on the last level sit as far left as they can, with no gaps between them.

Build a class that holds a complete binary tree and adds nodes one at a time, so that the tree is complete after every insert.

<figure data-figure="question"></figure>

Implement the class `CBTInserter`:

- `CBTInserter(root)` takes the root of a complete binary tree.
- `insert(val)` adds a new node with the value `val` in the one spot that keeps the tree complete. It returns the value of the new node's parent.
- `get_root()` returns the root of the tree as it is at that moment. The returned tree is compared by its shape and values.

Values may repeat.

## Constraints

- The starting tree has between `1` and `1000` nodes, and it is complete.
- Every value, in the starting tree or inserted, is an integer from `0` to `5000`.
- `insert` and `get_root` are called at most `10^4` times in total.
