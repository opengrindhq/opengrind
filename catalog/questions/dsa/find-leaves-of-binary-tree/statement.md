You are given the root of a binary tree. Take it apart in rounds until nothing is left. A leaf is a node with no children.

<figure data-figure="question"></figure>

In each round, collect the values of all the leaves in the tree, from left to right. Then remove all of those leaves at once. Removing them can turn their parents into leaves, and those go in a later round.

Repeat until the tree is empty. Return one list per round, in the order the rounds happened.

Values may repeat, and the tree is never empty at the start. Trees are written in level order: top to bottom, left to right, with `null` for a missing child.

## Constraints

- `1 <= number of nodes <= 100`
- `-100 <= Node.val <= 100`
