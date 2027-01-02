## Pattern

Gaussian elimination: clear a matrix one column at a time, and count the pivots.

## Key insight

Taking a multiple of one row off another never changes the rank. So clear the matrix until each row either has a pivot or is all zeros, and count the pivots.

## Questions that lead there

1. Show `question`. Which row could be built from the others, and how?
2. That was hard to spot. What could we do to the rows that keeps the rank but makes it easier to see?
3. Say we take twice row 0 off row 1. Can we get the old row 1 back? What does that tell you about the rank?
4. Show `clear-columns` at the start. How would you use row 0 to get zeros below it in column 0? Then step through that column.
5. In column 1, the next unused row has a zero. What now? Step to the swap.
6. A row has just become all zeros. What does that say about the row it came from?
7. Column 2 has nothing to use. Does the count change? Which row does column 3 start from?
8. Multiplying rows by the pivot can double the length of the numbers at each pivot. What happens with 40 pivots?
9. We only ask whether an entry is zero. What smaller number could stand in for it? Show `remainders`, then step through it.
10. Could a remainder be zero when the entry isn't? Which way would the count be wrong?

## Traps

- **Skipping a column because the next unused row has a zero there.** Ask what the lower rows hold in that column. Let them run `zero-pivot-trap`.
- **Moving down a row when a column had no pivot.** The next column must try the same row again. Let them run `example-4`.
- **Dividing with decimals and testing for an exact zero.** Starting each column from its largest entry, the first example can give 3. Let them run `example-1`.
- **Only looking for rows that are multiples of each other.** A row can be built from two others together. Let them run `corner-limits`.

## Prerequisites

- Reading and changing a 2D array row by row.
- Remainders, and working them out after each multiplication.
- Raising a number to a large power by repeated squaring.
