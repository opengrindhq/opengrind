## Pattern

Walk down a search tree from the root, let each comparison pick the side, and attach the new value at the first empty spot.

## Key insight

One comparison with a node tells you which side the new value belongs on, so every empty spot on the other side is ruled out. The walk ends at the only spot left, and the new value goes there as a leaf.

## Questions that lead there

1. Show `question`. Without moving any node, where could a new leaf go at all?
2. How would you find the correct spot with no cleverness? What would checking every spot cost?
3. Compare the new value with the root. Which side does it belong on? What does that say about every spot on the other side?
4. Show `walk-down`, then step through it. At each step, which spots are crossed out, and why is each of them wrong?
5. When does the walk stop, and what do you do there?
6. Why is the new leaf on the correct side of every node above it, not only its parent?
7. What should come back when the tree has no nodes at all?
8. Now write the same walk as recursive calls. What does each caller have to do with the node it gets back? Show `lost-leaf`, then step through it.
9. How many nodes does the walk visit at most? What is that on a balanced tree, and on a chain?

## Traps

- **Not handling an empty tree.** Ask: "What should come back when there is no root?" Let them run `empty-root`.
- **Making the leaf and losing it.** Ask: "After the call returns, does the parent point to the new leaf?" Let them run `single-node-trap`.
- **Returning the node where the walk stopped.** Ask: "Which node does the caller need to reach the whole tree?" Let them run `right-spine`.

## Prerequisites

- Binary trees: nodes, children, leaves and the root.
- Search trees: smaller values on a node's left, larger ones on its right.
