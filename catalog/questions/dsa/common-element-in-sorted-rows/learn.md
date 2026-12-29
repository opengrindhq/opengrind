## Pattern

Counting with a hash map: one tally per value, saying how many rows have it.

## Key insight

If each row adds at most one to a value's tally, a tally equal to the number of rows means every row has that value. One read of the grid settles every value.

## Questions that lead there

1. Show `question`. What has to be true of the value we return?
2. Which values could possibly be the answer, if you look only at the first row?
3. How would you check one of them? Show `each-value`, then step through it.
4. How many times was row 1 searched? What would that cost with 2,000 values in the first row and 100 rows?
5. Suppose you may read each row only once. What could you note down for each value as you go?
6. When does that note tell you a value is in every row?
7. In the fourth example, row 0 holds 5 twice. What should the second 5 do to the tally of 5?
8. Show `tallies`, then step through it. Why is it safe to return as soon as a tally reaches the number of rows?
9. What do you return if no tally ever gets there?
10. How much memory can the tallies need? The rows are sorted: could that help you use less?

## Traps

- **Counting copies instead of rows.** Ask: "What happens when one row holds the same value twice?" Let them run `repeat-then-answer`.
- **Comparing only the first two rows.** Ask: "Does a value that two rows share have to be in the third?" Let them run `third-row-trap`.
- **Treating 0 as no answer.** Ask: "If the shared value is 0, does your check for a missing answer still work?" Let them run `single-cell`.

## Prerequisites

- Reading a grid row by row with two loops.
- Reading and updating a count in a map by its key, and what a lookup costs.
- What a set holds, and how to ask whether a value is in it.
