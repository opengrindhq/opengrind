## Pattern

Work up a tree from the leaves. Each subtree reports two things at once: how deep it reaches, and which node is the root of the smallest piece that holds all of its deepest nodes.

## Key insight

If one side of a node reaches deeper, every deepest node lies on that side, so the answer lies there too. If both sides reach the same depth, the deepest nodes are split across them, and only this node holds them all. So the answer is either the deeper side's answer, or this node when the sides tie.

## Questions that lead there

1. If the deepest nodes are all in one branch, where is the smallest subtree that holds them?
2. If they are split between two branches, which node holds both?
3. How can a node know whether its two sides reach the same depth?
4. Can you get the answer for a node from the answers of its two children, without looking at the whole tree again?
5. What does a missing child report, and why does that matter for a tie?

## Traps

- **Keeping the last deepest node you reach.** Ask: "What if the deepest nodes are in two different branches?" Let them run `two-deep-branches`.
- **Following the side with more nodes.** Ask whether a side with more nodes always reaches deeper. Let them run `size-decoy`.

## Prerequisites

- Binary trees and level order.
- Recursion on a tree, returning a value up to the parent.
