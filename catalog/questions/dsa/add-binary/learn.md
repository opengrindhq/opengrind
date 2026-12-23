## Pattern

Column addition from the right-hand end, with one carry passing from each column to the next.

## Key insight

A column needs only one thing from the column on its right: a carry of 0 or 1. Its total is at most 3, so it writes one digit and carries at most 1.

## Questions that lead there

1. Show `question`. What stops you from turning the strings into integers when they have 10,000 digits?
2. How do you add two decimal numbers on paper? Which column comes first, and why?
3. In base two, what happens in a column where both digits are 1? What does it write, and what does it pass on?
4. What if a carry comes into that column too? What is the largest total a column can have?
5. So how do you get the digit and the carry from the total? Show `columns`, then step through it.
6. In the eights column `b` has no digit. What does the column add now?
7. Both strings are used up. How do you know whether you are done? Show `carry-lost`, then step through it.
8. The digits came out from the ones up. What is left to do before you return them?

## Traps

- **Losing the last carry.** Ask whether the answer can be longer than both inputs. Let them run `carry-chain`.
- **Copying the leftover digits unchanged.** Ask: "What if a carry is waiting when the shorter string ends?" Let them run `carry-into-leftover`.
- **Stopping at the shorter string.** Ask what happens to the digits left in the longer one. Let them run `uneven-lengths`.
- **Forgetting to turn the digits around.** Ask which digit was written first. Let them run `example-4`.

## Prerequisites

- Adding decimal numbers column by column.
- Place value in base two: ones, twos, fours, eights.
- Reading a string by position, from its end.
- The quotient and remainder of dividing by two.
