## Pattern

Count by a shared key with a hash map, then combine the groups in one pass with a running sum.

## Key insight

A row goes with every earlier side in the same way. So multiply its sides once by all the sides on the rows already passed.

## Questions that lead there

1. Show `question`. Which four of these points make a trapezoid? What do the two on each side have in common?
2. How many sides do two points on one row give? And three points? And one?
3. For a row of `count` points, why is it `count × (count - 1)`, and why halve it?
4. Two rows have three points each. Pick one side on the lower row. How many trapezoids use it? Show `two-rows`, then its next stages.
5. So what do two rows give together? Do the x values matter?
6. How would you get the answer for all the rows? Show `every-two-rows`, then step through it.
7. How many products is that with 50,000 rows of two points each?
8. Look at the column for y = 8. What do its products have in common?
9. What one number would let you fill a whole column at once? Show `carry-sides`, then step through it.
10. When you reach a new row, which comes first: multiplying, or adding its sides to the sum?

## Traps

- **Counting each side twice.** Ask how many sides three points give, and have them list them. Let them run `example-1`, where `count × (count - 1)` returns 12 instead of 3.
- **Pairing a row with itself.** Adding the row's sides to the sum before multiplying does this. Let them run `one-row-only`: one row can't make a trapezoid, but this returns 36.
- **Leaving out the remainder.** Ask how large the count can get. Let them run `two-rows-big`.
- **Using 32-bit integers in C++ or Java.** Ask how large `count × (count - 1)` gets for 50,000 points on one row. Let them run `two-rows-big`.

## Prerequisites

- Counting with a hash map.
- The number of pairs in a group: `n × (n - 1) / 2`.
- Taking a remainder as you add.
