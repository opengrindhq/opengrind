## Pattern

Walk the tree one level at a time, and read only the two ends of each level.

## Key insight

Nodes on one level are the same distance from the root. If you keep each level as a list in left-to-right order, the far left and far right nodes are simply its first and last entries.

## Questions that lead there

1. Which nodes count as being on the same level?
2. If you knew the nodes of one level, in order, which ones would you need?
3. How could you get the nodes of the next level from the nodes of this one?
4. In what order do the children come out if you go through the parents from left to right?
5. What should happen when a level has only one node?

## Traps

- **Printing the corner twice.** Ask what a tree with one node should give back, and what a level with one node should give back. Let them run `single-node`.
- **Using the smallest and largest values.** Ask whether a position in the tree is the same thing as a value. Let them run `reversed-pair`.
- **Skipping the second corner when the two values match.** Ask whether two corners with the same number are the same node. Let them run `zero-values`.

## Prerequisites

- Binary trees and their left and right children.
- Keeping a list while walking a structure.
