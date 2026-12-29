A maximum tree is a binary tree built from a list of different numbers:

- The largest number in the list is the root.
- The numbers before it form the left subtree, built by the same rules.
- The numbers after it form the right subtree, built by the same rules.

You are given `root`, the root of a maximum tree. You are not given the list it was built from. You are also given `val`, a number that is not in the tree.

Imagine adding `val` to the end of that list. Return the root of the maximum tree built from the longer list.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 100 nodes.
- `1 <= Node.val <= 100`
- All values in the tree are different.
- `1 <= val <= 100`
- `val` is not a value in the tree.
