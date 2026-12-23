You are given a binary tree and a value `x`. Return the values on the path from the root down to the node that holds `x`, as a list that starts with the root's value and ends with `x`. If the root holds `x`, the list is just `[x]`.

The tree comes as a list `levels`:

- The first entry is the root.
- After it comes one pair of entries for each node: its left child, then its right child. The pairs follow the nodes in level order, from the top level down and left to right within a level.
- A missing child is written as `-1`, and it gets no pair of its own.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= value of each node <= 10^5`
- All node values are distinct.
- `x` is the value of a node in the tree.
- `levels.length == 2 * (number of nodes) + 1`
