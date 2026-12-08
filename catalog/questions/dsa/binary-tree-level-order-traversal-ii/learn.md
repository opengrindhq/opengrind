## Pattern

Work through a tree one layer at a time, then present the layers in a different order from the one you visited them.

## Key insight

A tree's layers are found by moving down one step at a time from the nodes you already have. The order you find the layers in is the top-down order, so the bottom-up answer is that same list read backwards.

## Questions that lead there

1. Which nodes can you reach in one step from the root? What about from those nodes?
2. If you save each layer as you go, what is the first layer you save? Which one do you want first in the answer?
3. How do you keep the values in a layer ordered from left to right?
4. What happens to the answer when the walk reaches a layer with no nodes?
5. Can you collect the layers in top-down order first and fix the order afterwards?

## Traps

- **Forgetting the reversal.** Ask which layer comes out first and which one the answer needs first. Let them run `two-levels-left`.
- **Dropping a child.** Ask what happens to a node that has two children. Let them run `balanced-seven`.
- **Right before left.** Ask what order the values in a layer must have. Let them run `negative-values`.
- **Deep trees.** A chain of nodes can be very deep. Let them run `max-size-chain`, where a recursive walk reaches every depth.
- **Empty tree.** There is no root to read, so the answer is an empty list. Let them run `empty-tree`.
- **Single node.** One node is one layer. Let them run `single-node`.

## Prerequisites

- Binary trees: each node has a left and a right child.
- Walking a tree one layer at a time with a list.
- Reversing a list.
