## Pattern

A fixed-size block slides along a row, and you want the placement that is cheapest to fill.

## Key insight

The block has as many positions as there are 1s. Moving it one step changes what it contains by only two entries, so each placement can be priced from the one before it.

## Questions that lead there

1. If the block sat at one spot, what would it cost to fill, and how would you count that cost?
2. How long must the block be, and does that depend on where it sits?
3. When the block moves one step, which entries leave it and which enter it?
4. How much can the cost of a placement change in a single step?
5. Does the last placement of the block need the same check as the first?

## Traps

- **Stopping one step early.** Ask: "What happens when the best block sits at the far end of the row?" Let them run `block-at-end`.
- **Only the front.** Ask whether the block has to start at the front of the row. Let them run `start-only`.

## Prerequisites

- Counting with a running total.
- Fixed-length windows over an array, and updating a total as the window moves.
