You are handed the root of a binary search tree, together with two bounds, low and high. Trim the tree so that every value left in it lies between low and high, inclusive.

Trimming removes the nodes that fall outside the range. It must not change how the remaining nodes relate to each other: if a node stays, every node below it that also stays must still be below it. When a node is removed, the part of the tree beneath it that is still in range takes its place.

Return the root of the trimmed tree. The root can change. The answer is unique. If no node is in range, the trimmed tree is empty, and you return an empty tree.

## Constraints

- The number of nodes is in the range [1, 10^4].
- Each value is a whole number from 0 to 10^4, and no two nodes hold the same value.
- The tree is a valid binary search tree.
- 0 <= low <= high <= 10^4
