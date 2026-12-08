## Pattern

Visit every node of a tree once, checking each against one fixed value, and stop at the first mismatch.

## Key insight

A tree is uni-valued only if every node equals the root. So you never need to compare nodes with each other. One target value and one walk through the tree is enough.

## Questions that lead there

1. What single value would every node have to match? Where do you find it?
2. If you look at only the root and its two children, what have you not checked yet?
3. How many nodes can be below the root, and how do you make sure you reach each of them?
4. When you find one node that differs, do you need to look at the rest?
5. What do you do with a missing child?
6. How would you write the walk, using recursion or an explicit list of nodes still to visit?

## Traps

- **Only the root's children.** Ask how far below the root the check reaches. Let them run `right-differs-deep`.
- **Only the left side.** Ask which children the walk ever visits. Let them run `right-only-differs`.

## Prerequisites

- Binary trees: nodes with left and right children.
- Depth-first traversal, with recursion or a stack.
