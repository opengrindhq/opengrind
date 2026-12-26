## Pattern

Simulation: make the rows one at a time, each from its own row number.

## Key insight

The row number is the star count. Row `i` needs `i` stars, so one loop that counts `i` from 1 up to `n` makes every row, in order.

## Questions that lead there

1. How many stars are in each row here? Show `question`.
2. How many stars does row 40 need? How did you know without drawing it?
3. You could add the stars one at a time, with a loop inside a loop. What tells the inner loop when to stop?
4. So what is the only thing you need to know to make a row? Let them answer, then show `row-by-row` and step through the first three rows.
5. Which value of `i` makes the last row? What is lost if the loop stops one earlier? Step to the end.
6. What comes out for `n = 0`? Does the loop need a special case for it?
7. What if we store one string of 20 stars and cut every row from it? Which row fails first? Let them work it out, then show `stored-stars-run-out`.
8. How many stars do we write in all? Show the first stage of `half-of-a-rectangle` and ask what shape the white cells make. Then show the second.

## Traps

- **Stopping one row short.** The last row number has to be included. Let them run `one-row`, which would return an empty list.
- **Starting at 0.** Row 0 would be an empty string at the top of the list. Let them run `one-row` and count the rows.
- **Putting spaces between the stars.** A single star has nothing beside it, so `one-row` still passes. Let them run `two-rows`.
- **Cutting rows from a stored string of 20 stars.** The test `twenty-rows` still passes, so let them run `thirty-one-rows` and count row 21.

## Prerequisites

- A loop that counts from 1 up to `n`.
- Making a string of a given length, and adding to the end of a list.
