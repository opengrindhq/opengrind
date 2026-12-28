## Pattern

Find the positions that matter in one pass, then compare the few ways to reach them from the ends.

## Key insight

Each of the two values leaves from the front or from the back. So only three cuts can be the cheapest: both from the front, both from the back, or one from each end.

## Questions that lead there

1. Show `question`. You can only delete at the ends. Which values have to go before 45 can be deleted?
2. Does the order of the deletions matter, or only how many come from each end?
3. How would you find the answer with no cleverness at all? Show `every-cut`, then step through it.
4. How much work is that for 100,000 values?
5. Look at the tinted cells at the last step. In each block of them, where is the lowest number?
6. What do you need to know about the two values to go straight to those cells? Show `find-both`, then step through it.
7. Suppose both values leave from the front. How far must the cut reach? What if both leave from the back?
8. What other way is there? Show `three-cuts`, then step through it.
9. Why does it not help to take the earlier value from the back and the later one from the front?

## Traps

- **Clearing from one end only.** Ask: "Can the two values leave from different ends?" Let them run `trap-mixed-ends`.
- **Assuming the smallest value comes first.** Using its position as the earlier one without comparing goes wrong when the largest is earlier. Let them run `mixed-ends-largest-first`.
- **Sending each value to its own nearer end.** Reaching the farther value may clear the nearer one on the way, so the two choices are not separate. Let them run `front-wins`.
- **Counting one too few from the back.** From index 3 to the end of 6 values is 3 values, not 2. Let them run `example-1`.

## Prerequisites

- Arrays, indexes and a single pass over them.
- Keeping a smallest and a largest value so far.
