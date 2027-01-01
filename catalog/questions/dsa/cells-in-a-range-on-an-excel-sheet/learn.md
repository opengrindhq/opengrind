## Pattern

Nested loops, where the order of the answer decides which loop goes outside.

## Key insight

The answer finishes one column before it starts the next. So the outer loop holds the column and the inner loop runs down its rows, and every cell lands in its final place.

## Questions that lead there

1. Show `question`. Which characters of the range tell you where the block starts and ends?
2. How do you get from one column letter to the next in code?
3. How would you read this block aloud, like a page? Show `by-rows`, then step through it up to the fourth cell.
4. Look at the list so far. Which cell is in the wrong place, and why?
5. What could you do to the finished list to put it right? Step to the end.
6. Why does sorting the names as text work here? When would it stop working?
7. In the order the question wants, which changes more often, the column or the row?
8. So which loop goes inside? Show `by-columns`, then step through it.
9. When a column is finished, what row do you go back to?

## Traps

- **Rows on the outside, with no sort.** Ask which cell should come second in `M2:N5`. Let them run `two-columns-four-rows`.
- **Stopping one short.** The last row and last column belong to the block. Let them run `corner-cell`, where the list comes back empty.
- **Not going back to the first row.** If the row is set once, before both loops, only the first column is listed. Let them run `small-block`.
- **Using the row's character code as its number.** In C++ and Java, the character for row 3 has the code 51. Let them run `example-1`, which then starts with B51 instead of B3.

## Prerequisites

- A loop inside another loop.
- Reading one character of a string by its position.
- Turning a character into its code and back.
