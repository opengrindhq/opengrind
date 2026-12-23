## Pattern

Depth-first search with an explicit stack: write a node when it is taken off, and let the stack hold what comes later.

## Key insight

The right child must wait until the whole left side is written. Push it first and the left child on top. Everything below the left child then goes on top of it too, so it can't come out early.

## Questions that lead there

1. Show `question`. Which value does preorder write first, and which comes last?
2. If each child could hand you its own finished list, how would you build the list for a node? Show `join-lists`, then step through it.
3. Look down one column of the grid. How many times is a deep value written?
4. What if we write each value only once? After writing the root and going left, what must we remember?
5. When does the right child's turn come: after the left child, or after everything below it?
6. Which structure gives back the last thing you put in? So which child goes in first? Show `stack-walk`, then step through it.
7. While 2, 1 and 3 are being written, where is 7?
8. What comes out if the two pushes are swapped? Show `left-pushed-first`.
9. How many times does each node go on the stack? How many can wait there at once?

## Traps

- **Pushing the left child first.** Ask which child is on top after both pushes. Let them run `perfect-seven`.
- **Writing the node between its two sides.** That is in-order. Ask where the root's value sits in the answer. Let them run `left-child-root`.
- **Pushing a missing child.** Ask what is pushed when a node has only one child. Let them run `skewed-left`.
- **Starting with a missing root on the stack.** Let them run `empty`.

## Prerequisites

- Binary trees: nodes, left and right children, subtrees.
- Recursion on a tree.
- Stacks: push, pop, and last in, first out.
