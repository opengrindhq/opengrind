## Pattern

Gradient descent with a stable softmax: sum every row's error times its values, move all the weights at once, then measure the loss from scores shifted so the largest is 0.

## Key insight

The slope for a weight is the class's error, its share minus 1 or 0, times the row's value. Only differences between scores matter, so taking the largest score off all of them changes no share and keeps every e power at 1 or below.

## Questions that lead there

1. Show `question`. All weights start at 0. What does each class score for row 0? So what share does each class get?
2. Row 0 is class 0. Which class got too little, and which got too much? By how much?
3. If class 0's score for this row should go up, which way should its weight for value 0 move? What if the value were negative?
4. Show `gradient`, then step through it. At each row, ask for the error of the true class before it appears.
5. Why do the weights stay still until the last row is in? What do we divide by at the end?
6. Show `shift` at its start. Work out class 0's score for row 0 together. What happens if we raise e to that power?
7. Take 800 off every score in the row. Which shares change? What is the best amount to take off?
8. Step through `shift`. In row 2, another class scores highest. What does the loss gain?
9. If the true class's share rounds to 0, what would minus its log be? How does the gap avoid that?
10. Show `rounds`, then step through it. Why does the green column grow by less each time?

## Traps

- **Raising e to the raw scores.** Small tests pass. Ask how large e to the power 800 is. Let them run `huge-logits`.
- **Forgetting to divide by the number of rows.** The sums are not averages yet. Let them run `example-1`.
- **Measuring the loss before the move.** The first loss is then the one at zero weights. Let them run `example-2`.
- **Moving the weights after each row.** Later rows are then measured at different weights. Let them run `example-4`.
- **Leaving the largest score out of the loss.** What was taken off has to come back once, or the loss goes below 0. Let them run `single-row`.

## Prerequisites

- Reading a grid of numbers by row and column, and nested loops over it.
- What e to a power and the natural log do.
- A slope: which way to move a number to make another one smaller.
