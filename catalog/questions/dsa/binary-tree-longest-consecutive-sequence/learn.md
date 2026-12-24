## Pattern

A depth-first walk down a tree that carries a count. Each child gets the parent's count plus 1, or starts again at 1.

## Key insight

The run that ends at a node depends only on its parent. If the node is one more than its parent, its number is the parent's plus 1. If not, its number is 1. The largest number in the tree is the answer.

## Questions that lead there

1. Show `question`. Which path is the longest, and where does it start? Why is 5, 6, 7 not a path?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it.
3. How many times was the 4 read, and from which starts? What happens in one long chain?
4. Now look at one node and ask about the run that ends there. How many nodes could come just before it?
5. If you know the parent's number, how do you get the child's? What are the two cases?
6. What is the root's number, with nothing above it?
7. Show `hand-down`, then step through it. Stop before the 2 and before the 7, and ask for the number first.
8. Where can the largest number be? So what must the walk remember?
9. What if a break kept the old number? Show `old-length`, then step through it.

## Traps

- **Starting only at the root.** Ask whether the longest path must include the root. Let them run `start-below-root`.
- **Keeping the old count after a break.** Ask how many nodes are on a path that starts here. Let them run `mismatch-keeps-run`.
- **Counting steps instead of nodes.** Ask for the length of a path with one node. Let them run `lone-node`.
- **Returning the last number, not the best.** Ask where in the tree the longest path can end. Let them run `three-way`.

## Prerequisites

- Walking a binary tree with recursion or a stack.
- Passing a value from a parent to its children, and keeping a best value outside the walk.
