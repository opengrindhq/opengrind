## Pattern

Count one position at a time. Each column's contribution depends only on its digit and the digits around it, so the whole count is a sum over the columns.

## Key insight

For a column, the digit decides which blocks of numbers have a 1 there. A digit above 1 completes a full block, a digit equal to 1 makes a partial block, and a 0 adds nothing from that column itself.

## Questions that lead there

1. Try n = 21 by hand. Which numbers up to 21 have a 1 in the units column?
2. Which numbers have a 1 in the tens column?
3. For a column, what does the digit in it say about the numbers that have a 1 there?
4. When the digit is 1, how many numbers up to n have a 1 in that column?
5. How does the digit above a column change the count for that column?
6. How do you combine the counts for all the columns?

## Traps

- **Leaving out the number itself.** Ask: "When the digit is 1, does the number n count too?" Let them run `one-only`.
- **Dropping the digits above a column.** Ask how many full blocks the digits above create. Let them run `tens-and-the-units`.
- **Stopping one column too early.** Ask whether the top column of n gets counted. Let them run `ten-to-the-ninth`.

## Prerequisites

- Place value, and splitting a number into digits with division and remainder.
- Counting how often a digit appears in a range of numbers.
