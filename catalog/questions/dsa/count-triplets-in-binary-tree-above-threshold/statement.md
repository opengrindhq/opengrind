Given the root of a binary tree whose nodes hold integers, and an integer `x`, count the grandparent-parent-child triplets whose sum is strictly greater than `x`.

A triplet is three nodes where the second is a child of the first, and the third is a child of the second. Each triplet is counted once, by its last node.

Return the number of triplets whose sum is strictly greater than `x`.

## Constraints

- The tree has between 1 and 100,000 nodes.
- Each node value is between -10,000 and 10,000.
- -100,000 <= `x` <= 100,000
