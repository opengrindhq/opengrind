## Pattern

Walk the tree one row at a time. The answer is the first node of the last row.

## Key insight

Rows keep their left-to-right order, so the first node of the deepest row is the one wanted. Each row is built from the row above, so nothing older needs remembering.

## Questions that lead there

1. Which row holds the answer? How can you tell when you have reached the last one?
2. Inside one row, which node do you want? Where does it sit in the order you visit the row?
3. If you start at the root, how do you know when you have reached the bottom?
4. Can a node on a shallower row ever beat one on a deeper row? Why not?
5. Once you have a row's children, do you still need the row itself?
6. How much memory does the widest row take?

## Traps

- **Taking the last node of the walk.** Ask: "Which node is last when the bottom row has two nodes?" Let them run `bottom-row-split`.
- **Preferring the later node on the bottom row.** Ask what `>=` does when two nodes share a depth. Let them run `negative-bottom`.
- **Following the left branch.** Ask what happens when the left branch stops above the bottom row. Let them run `deep-right-leaf`.

## Prerequisites

- Binary trees and their left and right children.
- Visiting every node once, level by level or depth first.
