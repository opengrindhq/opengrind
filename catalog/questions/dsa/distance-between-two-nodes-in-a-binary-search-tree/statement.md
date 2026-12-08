A binary search tree is given by its root, plus two values, node1 and node2. Both values are stored in the tree, and they differ.

Return the distance between the two nodes holding those values. Count the nodes strictly between them on the path that joins them, then add one.

## Constraints

- `2 <= number of nodes <= 10^5`
- `-10^9 <= node value <= 10^9`, and no two nodes share a value
- `node1` and `node2` are different, and both appear in the tree