## Pattern

A tree is compared with a reflection of one of its halves, and nodes are matched across the centre in pairs.

## Key insight

Each node on the left is paired with a node on the right. The outer children pair with each other, and so do the inner children. A check on a pair becomes two smaller checks on the next pairs down.

## Questions that lead there

1. Which nodes land on top of each other when you fold the tree?
2. For the root's children, which node on the left goes with which node on the right?
3. What should happen when one node of a pair is missing and the other is not?
4. Can the pair check be written in terms of smaller pair checks?
5. Do you need a copy of the tree to answer this?

## Traps

- **Checking each level as a palindrome.** Ask: "Do the gaps have to line up?" Let them run `same-side-children`.
- **Comparing only the root's children.** Ask what must match below the children. Let them run `shallow-match`.
- **Pairing left with left.** Ask whether that checks symmetry or equality. Let them run `all-twos-same-side`.

## Prerequisites

- Binary trees and their children.
- Recursion, or a queue of pairs for a level-by-level walk.
