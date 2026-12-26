## Pattern

Binary search on a sorted array, once for each query: look at the middle, then rule out a whole side.

## Key insight

If the middle value is below the query, everything before it is no bigger, so none of it can match. If it is above, everything after it is no smaller. So one look rules out the middle and a whole side, and at most half of the cells are left.

## Questions that lead there

1. Show `question`. How would you answer one query with no cleverness at all?
2. Show `scan`, then step through it. How many cells does each miss rule out?
3. How many looks is that for 100,000 values and 10,000 queries?
4. Show `one-look` up to the middle. The middle is too small. What do you know about the values before it?
5. So what can you cross out after that one look? Now show the last part of `one-look`.
6. What if the middle had been too big?
7. What is left, and where would you look next? Show `middle-first`, then step through it.
8. When can you be sure that the answer is 0?
9. The value 5 appears twice. Does it matter which copy you find?
10. What if the search leaves out the last cell? Show `one-short`, then step through it.
11. How many looks does one query need now, for 100,000 values?

## Traps

- **Starting one cell short.** Ask: "Does your search ever look at the last cell?" Let them run `last-element-query`.
- **Keeping the middle.** Ask: "Two cells are left and the middle is the first one. If lo moves to mid, what changes?" Let them run `gap-miss`.
- **Trusting the two ends.** Ask: "Is every value between the smallest and the largest in the array?" Let them run `gap-miss`.

## Prerequisites

- Loops over an array by position.
- Saying what is still true each time a loop starts again.
