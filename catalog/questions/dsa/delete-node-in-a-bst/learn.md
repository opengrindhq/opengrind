## Pattern

Search a tree by its ordering, then repair the spot where the removed node was.

## Key insight

A node with one child can be replaced by that child. A node with two children can be replaced by the smallest node on its right. That value is larger than everything on the left and smaller than the rest on the right, so once it is taken out of the right side, the order still holds.

## Questions that lead there

1. Which way do you walk from the root to find the key, and why?
2. When the node you find has no left child, what can take its place?
3. When it has two children, which value sits between its left subtree and the rest of its right subtree?
4. After you move that value up, what must happen to the old copy?
5. What should happen if the key is not in the tree at all?

## Traps

- **Dropping the right side when there are two children.** Ask where the nodes on the right go. Let them run `keeps-right-subtree`.
- **Copying a value up and leaving the copy below.** Ask how many places hold the value now. Let them run `successor-copy`.
- **Assuming the key is always there.** Ask what the function returns when nothing matches. Let them run `skewed-miss`.

## Prerequisites

- Binary search trees and the ordering rule for left and right subtrees.
- Recursion on a tree, returning the new subtree root to the caller.
