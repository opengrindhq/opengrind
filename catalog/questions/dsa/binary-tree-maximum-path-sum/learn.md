## Pattern

A bottom-up pass over a tree, children before parents. Each node scores the best path with itself on top, using both sides, and hands its parent only one side.

## Key insight

Every path has one highest node, the one closest to the root. Only there can it use both sides; everywhere else it passes through and uses one side at most. So each node hands up its value plus its better side, and a side below zero is left out.

## Questions that lead there

1. Show `question`. Which path here has the largest total? Does it touch the root?
2. How would you find the best path with no cleverness at all? How many pairs of ends does a tree of 30,000 nodes have?
3. Show `highest-node` up to the best path. Which of its nodes is closest to the root?
4. Now show its highest node. At that node, how many sides does the path use? And at node 5, which it only passes through?
5. If you knew the best way down each side of a node, how would you score the best path with that node on top?
6. What should a node hand its parent: one side or both? Why?
7. A side whose best way down is below zero: should a path take it?
8. In what order must the nodes be handled, so a node's children are ready first? Show `gains`, then step through it.
9. Where did the answer come from? Could it have come from a node that isn't the root?

## Traps

- **Handing both sides up.** Ask: "When a path goes on to the parent, how many of this node's children can it have used?" Show fork and step through it, then let them run `fork-below-root`.
- **Paths through the root only.** Ask: "Does the best path have to touch the root?" Let them run `subtree-beats-root`.
- **A path that never bends.** Ask: "Can a path go down one side of a node and down the other?" Let them run `bent-at-top`.
- **Starting the best at zero.** Ask what the answer is when every value is negative. Let them run `example-3`.
- **Adding a negative side.** Ask whether a side that hands up −1 helps any path. Point at node −1 in the gains picture.

## Prerequisites

- Walking a tree with a stack or with recursion.
- A value a node works out from its children's values.
- Totals with negative numbers.
