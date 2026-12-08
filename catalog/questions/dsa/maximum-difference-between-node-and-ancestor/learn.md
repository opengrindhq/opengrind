## Pattern

Carry a small summary of the path from the root down, and answer each node from that summary.

## Key insight

For any node, the ancestor that gives the biggest gap is either the smallest or the largest value above it. So the path above a node only needs two numbers, its smallest and its largest value. Passing those two down the tree answers every node in one walk.

## Questions that lead there

1. Is the gap between a node and an ancestor always the same as the gap to its parent?
2. For one node, which ancestor could be the far end of its widest gap?
3. What is the least you need to know about the path above a node to find that gap?
4. How do the two numbers change when you move from a node to its child?
5. Why is the smallest value in the whole tree not always part of the answer?

## Traps

- **Checking only the parent.** The widest gap may reach up two or more levels. Let them run `grandparent-gap`.
- **Using the whole tree's range.** The smallest and largest values may not be an ancestor pair. Let them run `global-range-trap`.
- **Looking at one side only.** Using just the largest value above a node, or just the smallest, misses half of the gaps. Let them run `short-chain` and `two-nodes-edges`.

## Prerequisites

- Binary trees and their children.
- Depth-first traversal with a stack.
- Keeping a running minimum and maximum.
