## Pattern

Describe a shrinking row by a few values, and update those values on each halving pass.

## Key insight

The numbers left are always evenly spaced, so the first number, the gap and the count describe the whole row. Each pass halves the count and doubles the gap. The first number moves one gap along on every pass from the left, and on a pass from the right only when the count is odd.

## Questions that lead there

1. Show `question`. Which end does each pass start from, and what does it remove first?
2. How would you solve it with no cleverness at all? Show `every-pass`, then step through it.
3. How much work and memory is that for a billion numbers?
4. Look at each row of `every-pass` again. What do you notice about the spacing?
5. If the numbers are evenly spaced, what is the least you need to know to write the row out again?
6. What does one pass do to the count, and to the gap?
7. A pass from the left has just started. What happens to the first number?
8. Now a pass from the right, over 5 numbers. Say "out, stays" along the row. What happens to the first number? Show `first-and-gap`, then step through it.
9. Try the same with 6 numbers. What changes? Show `first-stays`, then step through it.
10. When do you stop, and which value is the answer?

## Traps

- **Always passing from the left.** Ask: "After a pass from the left, which end does the next pass start from?" Let them run `four-numbers-trap`.
- **Moving the first number on every pass.** Ask: "With two numbers left, does a pass from the right remove the first one?" Let them run `four-numbers-trap`.
- **Turning the odd test around.** Ask: "With seven numbers left, what does a pass from the right do on its seventh turn?" Let them run `fourteen-numbers-trap`.
- **Halving the count before testing it.** Ask: "Is the count you test the one before the pass, or after it?" Let them run `four-numbers-trap`.

## Prerequisites

- Halving a count again and again, rounding down.
- Telling odd from even with a remainder.
