Every node in a binary tree has a lean, called its tilt. The tilt of a node is the absolute difference between the total of all values in its left subtree and the total of all values in its right subtree. A missing child counts as an empty subtree, with total 0.

Take the tree's root and add up the tilts of all its nodes. The total can be larger than a 32-bit integer, so return a 64-bit value.

## Constraints

- The tree has between 0 and 10^4 nodes.
- `-1000 <= Node.val <= 1000`
