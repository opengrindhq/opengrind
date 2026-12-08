A binary tree has a bit in every node: each value is 0 or 1. Follow any route from the top node down to a bottom node that has no children. The bits you pass along the way form a binary number, with the top bit as the most significant digit. For instance, the bits 1, 0, 1, 1 along a route make 1011, which is 11.

Add up the numbers from all such routes and return the total. The total fits in a 32-bit signed integer.

## Constraints

- The tree has between 1 and 1000 nodes.
- Every node's value is 0 or 1.
