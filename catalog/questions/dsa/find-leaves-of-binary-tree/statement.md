Take apart a binary tree in rounds until nothing is left. A leaf is a node with no children.

In each round, gather the values of every leaf in the current tree, from left to right, and then remove those leaves from the tree. Repeat until the tree is empty. Return one list per round, in the order the rounds happened.

## Constraints

- `1 <= number of nodes <= 100`
- `-100 <= Node.val <= 100`
