## Pattern

Search a tree by its order, then fix the one place where the node was. Each call returns the new top of its part of the tree.

## Key insight

A node with one child can be replaced by that child. A node with two children can take the next larger value, the smallest on its right side. That value fits between the left side and the rest of the right side. It has no left child, so deleting it from below is the easy case.

## Questions that lead there

1. Show `question`. Which side of the top is the key on, and how do you know without looking at the other side?
2. Once you find a node with only one child, what can take its place? Show `one-child`, then step through it.
3. In the last step, 14 is now under 16. Is it still on the correct side of every node above it?
4. What does the function return so that 16 gets its new child? What does it return for a leaf?
5. Now remove 10, which has two children. What must be true of the value that takes its place? Show `next-larger` up to the empty place.
6. Which value in the row fits? Show the last stage. How do you find it in the tree?
7. After you copy that value up, how many places hold it? Show `two-children`, then step through it.
8. Why can the second delete never meet a node with two children at the end?
9. What should happen if the key is not in the tree? Show `no-key`, then step through it.
10. How many levels does all of this walk, at most?

## Traps

- **Dropping the right side when there are two children.** Ask where the nodes on the right go. Let them run `keeps-right-subtree`.
- **Copying a value up and leaving the copy below.** Ask how many places hold the value now. Let them run `successor-copy`.
- **Assuming the key is always there.** Ask what the function returns when nothing matches. Let them run `skewed-miss`.
- **Forgetting that the top itself can go.** Ask what is returned when the root has one child. Let them run `root-one-child`.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- Recursion on a tree, where each call returns the new top of its part to the caller.
