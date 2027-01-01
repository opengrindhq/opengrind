## Pattern

One pass that compares neighbours, reading the array as a ring and noting where it falls.

## Key insight

A right shift reads the same ring from another place, and leaves out one pair of neighbours. So it can hide one drop, never two. With a single drop, the values after it must all come round to the front, one for each shift.

## Questions that lead there

1. Show `question`. What does one right shift do to the last value, and to the others?
2. How would you find the answer with no cleverness at all? Show `every-shift`, then step through it.
3. Why is there no need to try `n` shifts or more? How much work is it in all?
4. Join the last value back to the first to make a ring. What does a shift change in that ring?
5. Which pair of neighbours does a shifted row leave out? Show `one-hidden`, then step through it.
6. So how many drops can the ring have if some shift sorts the row?
7. With just one drop, where must the sorted row start?
8. How many values have to come round to the front, and how many does one shift bring? Show `count`, then step through it.
9. Where is the drop when the row is already in order, and how many shifts does that give?
10. Which pair is easiest to forget in the code? Show `second-drop`, then step through it.

## Traps

- **Forgetting the pair from the last value to the first.** Ask: "Is every pair of the ring checked?" Let them run `example-2`.
- **Moving the smallest value to the front and stopping there.** Ask whether the rest of the row is in order too. Let them run `not-a-rotation`.
- **Counting left shifts.** Ask which value one right shift puts at the front. Let them run `example-1`.

## Prerequisites

- Comparing neighbours in one pass over an array.
- The remainder operator, to step from the last position back to 0.
