## Pattern

Two structures are compared position by position, and a single mismatch decides the answer.

## Key insight

Each check at a node is the same check on its two children. Matching positions in the two trees form pairs, and every pair must agree.

## Questions that lead there

1. What must be true at a single node for the two trees to match there?
2. What if one tree has a child and the other has nothing in that spot?
3. Do you need the whole tree before you can answer, or can you stop early?
4. Which pairs of nodes do you compare, left with left or left with right?
5. What do you do with the children once the node matches?

## Traps

- **Matching only the values in order.** Ask whether two different shapes can read the same in order. Let them run `same-inorder-different-shape`.
- **Treating an empty side as a match.** Ask: "What if one tree is longer?" Let them run `missing-right-child`.
- **Looking only at the roots.** Ask what happens below the roots. Let them run `large-deep-chain-changed`.

## Prerequisites

- Binary trees and their left and right children.
- Recursion, or a queue for a level-by-level walk.
