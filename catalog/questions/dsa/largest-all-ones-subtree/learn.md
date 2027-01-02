## Pattern

Post-order on a tree: settle both children first, and let each send one report up for its parent to use.

## Key insight

A subtree is an island exactly when its top is land and neither side holds water. One number tells the parent both things it needs: a size when the side is all land, or -1 when it holds water. So no node is read again.

## Questions that lead there

1. Show `question`. Which subtrees here are islands? Why isn't the root's?
2. How would you check one subtree on its own? Which nodes get read again when you check the next one up?
3. What if each land node just counts the land in its subtree? Show `count-land`, then step through it. What did A step over?
4. What two facts does a parent need about each side?
5. Can one number carry both? What could it be when there is water?
6. What should an empty side report, so that it adds nothing and blocks nothing?
7. Show `reports`, then step through it. Predict B, C and A before each step.
8. D's island is under B, and B reports -1. Why is D's size not lost?
9. Why can no island be missed?

## Traps

- **Counting land across water.** Ask whether a subtree with one water node can be an island. Let them run `count-land-trap`.
- **Reporting 0 for water.** Ask how the parent would tell water from an empty side. Let them run `example-1`.
- **Skipping the right side once the left reports -1.** Ask whether an island could still be on the right. Let them run `example-1`.
- **Reporting -1 for an empty side.** Ask what a land node with no children should report. Let them run `single-land`.
- **Returning the root's report.** Ask what happens when the root is water. Let them run `example-2`.

## Prerequisites

- Recursion over a binary tree, with a check for an empty node.
- Using what a recursive call returns.
