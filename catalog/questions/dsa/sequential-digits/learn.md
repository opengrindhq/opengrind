## Pattern

List every number that could be an answer, then test only those, instead of testing the whole range.

## Key insight

A sequential number is fixed by its first digit and its length. Only 45 exist, so the size of the range doesn't matter.

## Questions that lead there

1. Show `question`. What makes 234 fit, and would 235 fit?
2. How would you find the answers with no cleverness at all? Show `every-number`, then step through it.
3. How many tests is that when the range runs up to a billion? How many of them pass?
4. Take 234. Once you know it starts at 2, how much of the rest can you choose?
5. Write the digits 1 to 9 in a row. Where is 234 in that row? Show `windows` up to the first window.
6. How many windows of length three fit in the row? What stops the next one? Now show the rest of `windows`.
7. How many are there of every length together? Show `by-length`, then step through it.
8. Did the list need sorting at the end? What put it in order?
9. What if the first digit were the outer loop? Show `loop-order`.

## Traps

- **Putting the first digit in the outer loop.** Ask whether a five-digit number can go in before a four-digit one. Let them run `mixed-lengths`.
- **Leaving out high.** Ask whether high itself may be an answer. Let them run `high-is-sequential`.
- **Running past 9.** Ask what the digit after 9 would be. Let them run `wrap-past-nine`.

## Prerequisites

- Building a number digit by digit: ten times the number so far, plus the next digit.
- Two nested loops, and which one moves faster.
