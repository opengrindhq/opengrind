You are given the root of a binary tree. Each node holds an integer, which can be negative, and values may repeat.

Every node sits on a level. The root is on level 1, its children are on level 2, their children on level 3, and so on. The sum of a level is the total of the values on it.

Return the number of the level with the largest sum. If several levels tie for the largest sum, return the smallest of their numbers.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, one level at a time from the top, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `-10^5 <= Node.val <= 10^5`
