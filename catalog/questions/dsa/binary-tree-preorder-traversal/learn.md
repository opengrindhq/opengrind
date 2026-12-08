## Pattern

Visit the nodes in a fixed order, writing each value at the moment its turn comes, and use a set of pending nodes to remember what to come back to.

## Key insight

A node's value is written before anything below it. The children must wait, and the right child waits longer than the left one. Whatever is pending can be kept in a last-in, first-out order, so the left child is always the next one taken.

## Questions that lead there

1. In preorder, which value is written first?
2. After a node is written, what remains to be written, and in what order?
3. While the left side is being handled, where does the right child wait?
4. If you push the left child first, which one comes off the stack first?
5. How many times does each node go onto the stack?

## Traps

- **Writing the value after the children.** Ask where the root's value sits in the answer. Let them run `left-child-root`.
- **Visiting the right side first.** Ask which child should be taken next. Let them run `perfect-seven`.
- **Writing values in the wrong sequence.** Ask what the order should look like for a root with only a left child. Let them run `skewed-left`.

## Prerequisites

- Binary trees: nodes, left and right children.
- Stacks: push, pop, and last-in, first-out order.
