## Pattern

One left-to-right pass that keeps the furthest cell reachable so far, and only spends a jump when the current block of reachable cells runs out.

## Key insight

The cells reachable with the same number of jumps form a block, and each block starts where the last one ended. For the next jump, only the furthest cell any cell in the current block can reach matters. Keep that number and the count of blocks is the answer.

## Questions that lead there

1. From cell 0, how far can one jump take you? Which cells does that cover?
2. Could a cell you reach in one jump be a better launch point than the cell you are on?
3. Once you have passed the end of the first block, which cells are reachable with two jumps?
4. Does the exact cell you pick inside a block change how far the next jump reaches?
5. So which single number carries everything you need from the cells you have scanned?
6. When exactly must a new jump be spent?

## Traps

- **Jumping to the biggest number in reach.** Ask: "Is the largest value a safe place to land?" Let them run `falling-steps`.
- **Counting one jump too many at the end.** Ask: "Do you still jump after reaching the last cell?" Let them run `two-cells`.
- **Zeros in the middle.** A cell with zero jumps is a dead end unless some earlier cell reaches past it. Let them run `repeat-zeros`.

## Prerequisites

- Arrays and a single pass over them.
- Reasoning about ranges of indices, and what a jump of a given length covers.
