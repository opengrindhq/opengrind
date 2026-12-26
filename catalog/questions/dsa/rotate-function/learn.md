## Pattern

A recurrence: work out each value from the one before it, instead of adding everything up again.

## Key insight

One rotation gives every element one more index, except the last, which goes back to index 0. So add the sum of the list, then take away n copies of the element that moved.

## Questions that lead there

1. Show `question`. What is the total before any rotation, and after one?
2. How would you find the largest total with no cleverness? Show `every-rotation`, then step through it.
3. How much work is that for 100,000 elements?
4. Compare two neighbouring rows. Which value jumped, and what happened to the index of each other value?
5. Show `one-rotation` with its first row of indices. If every value slid one index right, how much would the total grow? Show the raised row.
6. Which value is now in the wrong place? How many copies of it must go? Show the last row.
7. Which position in the original list does the element that moves in rotation k come from?
8. Step through `carry-total`. Before each step, ask which column will be crossed out and what the new total is.
9. Do you need to keep every total, or only the largest so far?

## Traps

- **Taking away one copy, not n.** Ask how many times the moved element is counted just before it goes to the front. Let them run `two-values`.
- **Taking the moved element from the wrong end.** The k-th one to move is k places from the end, not from the front. Let them run `two-values`.
- **Stopping at the first drop.** Ask: "If one rotation gives a smaller total, can a later one still be larger?" Let them run `dip-then-rise`.
- **Starting the best at zero.** Ask what the answer is when every total is negative. Let them run `negatives-all`.

## Prerequisites

- Indices that count from 0, and what one rotation of a list does.
- Adding up a list in one pass.
