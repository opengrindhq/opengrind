## Pattern

A difference array: record where each range starts and where it has just stopped, then add the changes up from left to right and keep the largest total.

## Key insight

The value at a position is the number of ranges that cover it. From one position to the next, that number changes only where a range starts or has just stopped. So a range needs two writes, however wide it is.

## Questions that lead there

1. Show `question`. What does position 3 hold at the end, and which ranges did you count?
2. How would you do it with no cleverness at all? Show `write-every-position`, then step through it.
3. How many writes does one range make if it covers the whole array? What about 100,000 of those?
4. Walk along one range from left to right. At which positions does the value differ from the one before because of it?
5. So what two numbers would you write down for one range, and in which boxes?
6. Show `two-writes`, then step through it. Before the last step, ask what box 5 will hold.
7. Why does this line have one box more than there are positions?
8. Now you have only the changes. How do you get the value at each position? Work out positions 1 to 3 by hand, then show `keep-largest` to check.
9. The total ends at 1. Why isn't that the answer, and what must you remember on the way?
10. What if we took the 1 away at the last position of the range? Show `stop-too-early`.

## Traps

- **Taking the 1 away at the last position.** Ask whether the range still covers that position. Let them run `closes-early-trap`.
- **Overwriting a box of changes.** Many ranges can start at the same position, so a box is added to. Let them run `six-copies`.
- **Returning the last total.** The largest value can be in the middle, before some ranges stop. Let them run `nested-ranges`.
- **Too few boxes.** Ask where a range that reaches the last position takes its 1 away. Let them run `last-cell-only`.
- **Walking from 0 up to n - 1.** Positions are numbered from 1, so that walk misses the last one. It also shows on `last-cell-only`.

## Prerequisites

- Arrays and a single pass over them.
- A running total, and keeping the largest value seen so far.
