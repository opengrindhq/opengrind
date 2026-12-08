## Pattern

Use the search order of the tree to walk toward a value, and keep the last bigger node you pass.

## Key insight

A bigger value is always to the right, and a smaller one to the left. So a single walk from the root toward `p` visits the candidates in the right order, and the last bigger node you turned left at is the answer.

## Questions that lead there

1. Where in the tree are the values bigger than `p`'s value?
2. When you are at a node bigger than `p`, could it be the answer? Could something smaller and still bigger sit below it?
3. If `p` has a right subtree, does the answer have to be its top node?
4. If `p` has no right subtree, which node above it could be the answer?

## Traps

- **Ignoring p's right subtree.** The answer can sit inside it. Let them run `right-subtree-min`.
- **Taking the right child.** The right child is not always the smallest value above p. Let them run `right-subtree-min` as well.
- **Missing the largest value.** When nothing is bigger, the answer is null, not the last node visited. Let them run `largest-has-none`.

## Prerequisites

- The search order of a binary search tree: left is smaller, right is bigger.
- Walking down a tree with a loop, and keeping a value from the walk.
