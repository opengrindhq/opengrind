## Pattern

A bottom-up pass over a tree, where each node reports one best side upward and combines two sides for its own score.

## Key insight

Every path has a highest node. At that node the path can use both sides, but a path going up to a parent can use only one side. So each node reports the best one-sided gain to its parent, while the best full path that bends at the node is recorded for the answer. Negative gains are dropped, since a side that lowers the total is never worth taking.

## Questions that lead there

1. In the path that runs from a node valued 4 up to a node valued 5 and down to a node valued 3, which node is closest to the root?
2. A path going up from a node to its parent can use how many sides of that node?
3. What is the best total for a path that bends at the node with value 6, with children 4 and -2?
4. Should a child with a negative gain be added? Why not?
5. Where does the answer come from when the best path does not touch the root?

## Traps

- **Path through the root only.** Ask: "Does the best path have to touch the root?" Let them run `subtree-beats-root`.
- **Path that goes straight down.** Ask: "Can a path go down one side, then up and down another?" Let them run `bent-at-top`.
- **Reporting both sides upward.** Ask: "Can a path use both children of a node and still go on to its parent?" Let them run `fork-below-root`.

## Prerequisites

- Recursion or a stack for walking a tree.
- The idea of a best value that a node passes to its parent.
- Reasoning about negative values.
