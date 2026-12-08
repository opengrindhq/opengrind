The input is the root node of a binary tree. Report the biggest gap `|a - b|` between two different nodes, where `a` is an ancestor of `b`. Here `a` is an ancestor of `b` when `b` is reached from `a` by going only downward through child links, so a node is never its own ancestor.

Return that biggest gap.

## Constraints

- The tree holds between `2` and `5000` nodes.
- `0 <= Node.val <= 10^5`
