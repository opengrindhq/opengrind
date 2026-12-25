## Pattern

Build a tree in one pass over its preorder list, where a flag on each value says whether its subtree ends there.

## Key insight

Once a left subtree is built, all of its values have been read. So the next unread value is always the right child, and nobody has to search for it.

## Questions that lead there

1. Show `question`. Which value is the root, and what does its flag tell you?
2. If a node has two children, which value is its left child? Why?
3. Where might the right child be? Let them guess, then show `go-back` and step through it.
4. Why does 14 end up on both sides of 20? Which values were never read?
5. What comes between a node and its right child in the list?
6. When you read a leaf, how many more values belong to its subtree?
7. When a left subtree is finished, which values have been read, and which is the first one that hasn't?
8. So do you need to know how long the left subtree is? Show `one-pass`, then step through it.
9. In that picture, which nodes does the leaf 8 complete?
10. How many times is each value read?

## Traps

- **Going back to the value after the parent for the right child.** Ask which values the left subtree has used already. Let them run `shared-index-trap`.
- **Giving each call its own copy of the position.** Ask what the right child reads if the left subtree's progress is lost. Let them run `shared-index-trap`.
- **Cutting the remaining values into two equal halves.** Ask whether the two subtrees must have the same size. Let them run `uneven-split-trap`.
- **Comparing the values, as in a search tree.** Ask what the statement says about the order of the values. Let them run `rising-seven`.

## Prerequisites

- Preorder: a node, then its left subtree, then its right subtree.
- Recursion that builds and returns a subtree.
