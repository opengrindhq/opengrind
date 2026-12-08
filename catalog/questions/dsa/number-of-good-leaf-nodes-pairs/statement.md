We are given a binary tree starting at `root`, along with an integer threshold `distance`.

A leaf is a node that has no children at all. We consider an unordered pair of two separate leaves. Such a pair qualifies as good whenever the number of edges separating them does not exceed `distance`.

Count and return how many good leaf pairs exist in the tree.

## Constraints

- The number of nodes in the tree is in the range `[1, 2^10]`.
- `1 <= Node.val <= 100`
- `1 <= distance <= 10`
