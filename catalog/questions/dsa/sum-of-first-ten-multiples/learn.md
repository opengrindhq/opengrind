## Pattern

Take out what every multiple shares, then total what is left once.

## Key insight

Every multiple is `n` times a count from 1 to 10. So the ten multiples are `n` equal rows of the numbers 1 to 10. Each row totals 55, and the answer is `n * 55`.

## Questions that lead there

1. Show `question`. How would you get the total with a loop? How many additions is that?
2. What is the third multiple of 7, written as threes? How many threes are there?
3. Show `two-ways` at its first step. What does each column add up to? Step once to check.
4. Now look along a row instead. How do the rows differ from each other? Step on to the row totals.
5. If you know the total of one row, how do you get the total of the grid? Step to the end.
6. Show `five-pairs`. Why does the total of a column stay the same when you move one column right?
7. Which part of the answer changes with `n`, and which part never does?
8. Now write it. How long is the function?
9. Show `stops-early`, a loop that stops by size. Before you step, which multiples will it miss?

## Traps

- **Stopping the loop at a size, not a count.** Let them run `n-two-fifty` with a cap of 1000: it gives 2500, not 13750. Ask which multiples were never added.
- **Ending the loop at 9.** In Python, `range(1, 10)` leaves out the tenth multiple. Let them run `n-seven`: it gives 315, not 385.
- **Multiplying by 10 instead of 55.** That gives only the tenth multiple. Let them run `n-one`: it gives 10, not 55.

## Prerequisites

- Loops and running totals.
- What a multiple is.
- Taking a shared factor out of a total.
