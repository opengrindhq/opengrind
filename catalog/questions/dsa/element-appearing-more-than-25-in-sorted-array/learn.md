## Pattern

Sorted order turns a count into a distance. To ask whether a value has enough copies, compare two places that far apart.

## Key insight

In a sorted array, copies of a value sit side by side, in one run. If the two ends of a block are equal, every place between them is equal too. The answer's run always fills a block of `n / 4 + 1` places, with `n / 4` rounded down. So one comparison for each block finds it.

## Questions that lead there

1. Show `question`. How many copies does the answer need among 8 places? Is 2 enough?
2. How would you find it with no cleverness at all? Show `count-each`, then step through it. What does each value cost?
3. Did that ever use the fact that the array is sorted? Where do the copies of one value sit?
4. The answer fills more than a quarter of the array. How many places side by side must it fill, at the least?
5. The two ends of a block hold the same value. What do the places between them hold?
6. Show `blocks`, then step through it. Before each step, ask whether the two ends are equal.
7. The ends differ. Why can't the answer's run begin at this start?
8. The ends are equal. Why is it safe to stop at once?
9. Show `one-short` and step through it. What does the missing place let through?
10. Show `middle`, and take each step. How long must a run be before it can never miss the middle?

## Traps

- **A block of exactly a quarter.** Ask whether 2 copies among 8 places are enough. Let them run `quarter-exact`, where the short block returns 1 and the answer is 4.
- **Taking the middle.** Ask whether the answer's run must cover the middle place. Let them run `middle-trap`, where the middle holds 5 and the answer is 2.
- **Skipping the last block.** Ask where the last block starts. Let them run `single-one` with a loop that stops one start too early: the only block is the last one, so nothing is returned.

## Prerequisites

- Sorted arrays, and what non-decreasing means.
- Reading an array with a loop, two places at a time.
- Division that rounds down.
