## Pattern

Visit a tree level by level, carry a column with each node, and let the last node written in a column win.

## Key insight

Level order meets deeper nodes later, and on one level it meets the node further right later. So if every node overwrites its column's slot, the last value left there is the one seen from below.

## Questions that lead there

1. Show `question`. How does a node's column follow from its parent's?
2. Which node do you see in each column? Which column has a tie, and who wins it?
3. Look at column 1. Do its two nodes hang from the same side of the root?
4. Say each column has one slot, and every node overwrites it. What must be true of the order we visit in?
5. Show `depth-first`, then step through it. Which slot ends up wrong, and which node was written too early?
6. In what order would you visit the nodes, so that a deeper one always comes later? What about two on the same level?
7. What do you need to keep in the queue beside each node?
8. Show `level-order`, then step through it. Why is it safe for 60 to overwrite 30, and for 40 to overwrite 70?
9. The map has no order of its own in some languages. What is left to do at the end, and what does it cost?

## Traps

- **Keeping the first node of each column.** Ask: "Which node of a column is furthest from the root?" Let them run `bottom-deep`.
- **Overwriting during a depth-first walk.** Ask: "Can this walk reach a high node after a deep one in the same column?" Let them run `example-4`.
- **Overwriting only when strictly deeper.** Ask: "Two nodes tie on depth. Which one does the question want?" Let them run `tie-later`.
- **Returning the values in the order the columns were met.** Ask which column the walk meets first, and which one the answer starts with. Let them run `left-chain`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- Level-order traversal with a queue.
- A map from an integer to a value.
