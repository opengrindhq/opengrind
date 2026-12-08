A binary tree is complete when every level is full, except possibly the last one, and the nodes on the last level sit as far to the left as they can.

Build a class that holds a complete binary tree and adds new nodes to it while keeping it complete.

The class is created with the root of a complete tree. Each `insert` call adds a new node with the given value in the first free spot, the one that keeps the tree complete. The call returns the value of the parent the new node was attached to. The `get_root` call returns the root of the tree as it is at that moment; the tree is judged by its shape and values.

Name the class `CBTInserter`, with the constructor taking the root, and the methods `insert(val)` and `get_root()`.

## Constraints

- The starting tree has between `1` and `1000` nodes, and it is complete.
- Every value, both starting values and inserted values, is from `0` to `5000`, both included.
- In total, at most `10^4` calls are made to `insert` and `get_root`.
