## Pattern

One walk from left to right that keeps the furthest cell reachable so far, and spends a jump only when the current block of cells ends. It is a greedy method, and a breadth-first search without a queue.

## Key insight

Cells with the same fewest jumps sit side by side in a block. The next block ends at the furthest cell any cell of this block can jump to, so that one position is all we need to keep.

## Questions that lead there

1. Show `question`. From the start, which cells can one jump land on?
2. How would you find the fewest jumps to one cell, if you knew the counts for every cell before it? Show `every-jump`, then step through it.
3. How many pairs of cells is that for 10,000 cells?
4. Read the finished counts from left to right. What do you notice? Can they ever go down?
5. A long jump passes over some cells. Could you have landed on them instead?
6. So the cells with the same count form a block. What decides where the next block ends?
7. You are partway through a block and find a longer jump. Do you spend it now, or look at the rest of the block first? Show `blocks`, then step through it.
8. When exactly must a new jump be spent?
9. What happens if the walk also visits the last cell?

## Traps

- **Landing on the biggest number.** Ask: "The number tells how far you go. From where?" The picture of landing on the biggest number shows it go wrong. Let them run `big-but-near`.
- **Counting one jump too many at the end.** Ask: "Do you still jump after reaching the last cell?" Let them run `two-cells`.
- **Fearing the zeros.** A zero adds nothing to the reach, but an earlier cell of the block can jump past it. Let them run `repeat-zeros`.
- **Spending a jump whenever the reach grows.** Ask: "Is a later cell of this block any more expensive to stand on?" Let them run `example-1` and watch cell 3.

## Prerequisites

- Arrays and a single pass over them.
- Working with ranges of positions, and what a jump of a given length covers.
