## Pattern

An in-order walk of a search tree, comparing each value with the one read just before it.

## Key insight

The two closest values are always neighbours when the values are listed from smallest to largest. A search tree gives that list by itself: read the left side, then the node, then the right side. So one walk that remembers the previous value finds the smallest gap.

## Questions that lead there

1. Show `question`. Which two values are closest, and where do they sit in the tree?
2. What would checking only parents and children return? Show `links-only`, then step through it.
3. Suppose all the values are written down and sorted. Can two values that are not neighbours be the closest pair? Why not?
4. How many gaps does that leave to measure? Show `neighbours`, then step through it.
5. Sorting costs extra. What does a search tree already tell you about a node's left and right sides?
6. In which order would you read the nodes so that the values come out smallest first?
7. While you read them, how much do you need to remember? Show `walk-in-order`, then step through it.
8. What should happen at the very first value?

## Traps

- **Checking only parents and children.** Ask: "Must the two closest values be joined by a link?" Let them run `parent-trap`.
- **Starting the previous value at 0.** The first value read has nothing before it, so that gap isn't real. Let them run `two-nodes-far`.
- **Not moving the previous value on.** Every gap is then measured from the smallest value. Let them run `deep-closest`.

## Prerequisites

- Binary trees and their left and right children.
- Search tree order: smaller values on the left, larger on the right.
- A stack, or recursion, to come back up a tree.
