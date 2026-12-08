A maximum tree is a binary tree in which every node holds a value larger than every value in its subtree. All values in a maximum tree are different.

A maximum tree is built from a list `a` of different numbers. The largest number in the list becomes the root. The numbers before it in the list form the left subtree, and the numbers after it form the right subtree. Each side is built the same way.

You are given the root of a maximum tree built from such a list, but not the list itself. You are also given a number `val` that is different from every value in the tree. Imagine adding `val` to the end of the list, and return the root of the maximum tree built from the new list.

## Constraints

- The tree has between 1 and 100 nodes.
- `1 <= Node.val <= 100`
- All values in the tree are different.
- `1 <= val <= 100`
- `val` is not a value in the tree.
