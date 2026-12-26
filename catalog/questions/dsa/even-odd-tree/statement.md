You are given the `root` of a binary tree. Its levels are numbered from the top: the root is level 0, its children are level 1, and so on.

The tree is **even-odd** when every level follows its rule:

- On an even-numbered level, every value is odd, and the values strictly increase from left to right.
- On an odd-numbered level, every value is even, and the values strictly decrease from left to right.

Two equal values on one level break its rule. A level may have gaps where nodes are missing; only the nodes that exist count.

Return `true` if the tree is even-odd, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10^5 nodes.
- Each node's value is between 1 and 10^6.
