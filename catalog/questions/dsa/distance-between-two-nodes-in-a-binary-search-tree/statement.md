In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and two different values stored in it, `node1` and `node2`. Return the distance between the two nodes that hold them. To find it, count the nodes strictly between the two on the path that joins them, then add one.

<figure data-figure="question"></figure>

One of the two nodes may be above the other. If they are joined directly, the distance is 1.

## Constraints

- `2 <= number of nodes <= 10^5`
- `-10^9 <= node value <= 10^9`, and no two nodes share a value
- `node1` and `node2` are different, in either order, and both are in the tree
