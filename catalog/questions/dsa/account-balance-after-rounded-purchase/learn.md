## Pattern

Round to a multiple with whole-number steps: move the price up by half of ten, then drop the last digit.

## Key insight

Write the prices in rows of ten. Dropping the last digit takes a price back to the start of its row. Adding 5 first keeps a price ending in 0 to 4 in its row, and moves one ending in 5 to 9 to the next row. So every price ends at its nearest multiple of 10, and a tie goes up.

## Questions that lead there

1. Show `question`. The price is 35. Which two multiples of 10 is it between, and which one do we pay?
2. How could you find the rounded price by trying every multiple? How many would you try?
3. Keep the pictures away for now. If you drop the last digit of 22 and multiply by 10, where do you land? Is that right for 22?
4. Do the same with 28. Where do you land, and where should you be?
5. Which last digits should stay in their row, and which should move to the next?
6. What one number, added to every price, moves only the second group? Then show and step through `round-down`, then `halfway`.
7. How far can a price be from the number it ends at? Can another multiple be nearer?
8. What does Python's `round` give for 2.5? Show `built-in`, then step through it.
9. What balance is left for a price of 3? And for 96?

## Traps

- **Python's round on a tie.** Ask: "What does your rounding do with a price that ends in 5?" Let them run `quarter-half`. The three examples don't catch this one.
- **Always rounding down.** Dropping the last digit with nothing added turns 35 into 30. Let them run `example-2`.
- **Subtracting the price itself.** Ask: "Which amount leaves the account?" Let them run `example-1`, where 78 is wrong and 80 is right.

## Prerequisites

- Division that keeps only the whole part, such as `40 // 10` in Python.
- Multiples of 10.
