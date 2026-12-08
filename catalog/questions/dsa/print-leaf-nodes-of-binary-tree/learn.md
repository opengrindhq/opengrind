## Pattern

Walk the tree while carrying a column and a depth for every node, then order the leaves by those numbers.

## Key insight

A leaf's place in the answer depends only on three numbers: its column, its depth and its value. Once every leaf has them, one sort gives the answer, and the walk only has to collect data.

## Questions that lead there

1. If the root sits at column 0, what column is its left child in? Its right child?
2. How does a node's column relate to its parent's column?
3. Two leaves share a column. Which of the three rules decides between them?
4. Does the order in which you visit the leaves matter, once you have their numbers?
5. How would you visit every node so that each one is handled exactly once?

## Traps

- **Ignoring depth.** Ask what happens when two leaves share a column but sit at different depths. Let them run `depth-tie-trap`.
- **Using walk order as the answer.** Ask which leaf is further left and which one the walk meets first. Let them run `deep-left-leaf`.
- **Forgetting the value tie-break.** Ask what decides two leaves at the same spot and depth. Let them run `tie-same-depth`.
- **Reading a one-child node as a leaf.** Ask whether a node with a single child is a leaf. Let them run `one-child-only`.

## Prerequisites

- Binary trees and a walk from the root, one level at a time.
- Sorting by several keys in order.
