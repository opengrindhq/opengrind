## Pattern

Intervals on a line. Sort them by start, and carry the furthest end so far.

## Key insight

One line fits or fails on its own, so count the places where a line fits instead of testing pairs. In start order, a line fits just before a block exactly when every earlier block has ended by then. The furthest end so far answers that with one comparison. Two places in one direction make three strips, each with a block.

## Questions that lead there

1. Show `question`. Where could one level line go without cutting a block? Where could a second one go?
2. With no cleverness, which lines would you try? Why is it enough to try the far edges of blocks?
3. Show `every-pair`, then step through it. Before each step, ask: does a line cut a block, or is a strip empty?
4. How many pairs is that for 100,000 blocks? Does the check of one line depend on the other line?
5. For an upright line, which two of a block's four numbers matter?
6. If you meet the blocks in the order they start, what must be true of the earlier ones for a line to fit just before the next?
7. What one number tells you that all of them have ended?
8. Show `walk`, then step through it. At each step, ask whether the blue block starts inside the grey. Why can no later block be cut by a green line?
9. At the end, ask which block is sure to be in the middle strip.
10. Show `one-each-way`, then step through it. Why is one place in each direction not enough?
11. Show `neighbours-only`, then step through it. Which block did this walk forget?

## Traps

- **One place is not two.** Ask: "How many strips does one line make?" Let them run `trap-one-gap`.
- **Looking back one block only.** Ask: "Can a long block you met earlier still be in the way?" Let them run `trap-consecutive`.
- **One direction only.** Ask: "What if the two lines are upright?" Let them run `trap-vertical-only`.
- **Adding the two directions together.** Ask: "Is one upright line and one level line a valid pair?" Let them run `example-3`.
- **Calling a touch a cut.** Ask: "One block ends exactly where the next one starts. Can a line go there?" Let them run `three-stacked`.

## Prerequisites

- Sorting records by one field.
- Keeping the largest value seen so far in one pass.
