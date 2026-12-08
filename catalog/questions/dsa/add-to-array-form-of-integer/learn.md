## Pattern

Add two numbers digit by digit, from the right, passing the leftover one place to the left.

## Key insight

A column's total can be ten or more. The last digit of that total is written, and the rest moves one column left. The leftover is added in the next column, so one pass over the digits does the whole job.

## Questions that lead there

1. Add 7 and 9 by hand. Which digit is written first, and what happens to the other part?
2. When a column adds up to 10 or more, where does the extra go?
3. Does the leftover from the first column change the next column? What if the next column is zero?
4. What should you do with the leftover after the last digit of the array is used?
5. What value could the leftover start at, so that the digits of k join the same steps?

## Traps

- **Losing the top digit.** Ask how many digits the answer can have, compared with the array. Let them run `top-carry-trap`.
- **Cutting k short.** Ask whether the other digits of k matter. Let them run `long-k-trap`.
- **Nines in a row.** Ask what happens when every digit is a 9. Let them run `all-nines`.

## Prerequisites

- Arrays and a single pass over them, from the end.
- Adding two numbers by hand, column by column.
