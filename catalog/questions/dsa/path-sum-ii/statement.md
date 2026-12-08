A binary tree holds an integer in every node. Given the root of such a tree and a target number, find every path that starts at the root, moves from a node to one of its children at each step, and ends at a leaf (a node with no children). Keep the paths whose node values add up to exactly the target.

Return each kept path as the list of its values, from the root down to the leaf. The paths may come back in any order. Two different leaves can give the same list of values; return one entry for each leaf. If no path matches, return an empty list. An empty tree has no paths.

## Constraints

- The number of nodes is between `0` and `5000`.
- Each node value is between `-1000` and `1000`.
- The target is between `-1000` and `1000`.
