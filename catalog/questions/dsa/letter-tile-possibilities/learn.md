## Pattern

Grow every row one letter at a time, giving each letter one turn at each place. Then count the rows in groups, by how many of each letter they use.

## Key insight

Equal letters are the only source of repeats. Give each letter, not each tile, one turn at each place, and every row is reached exactly once. If only the number is wanted, a choice of how many of each letter to use gives the length's factorial, divided by the factorial of each letter's number.

## Questions that lead there

1. Show `question`. Which rows would you count twice if you treated every tile as different?
2. How would you find the answer with no cleverness at all? Show `every-order`, then step through it.
3. Look at the crossed-out boxes. What do they have in common?
4. At the first place, what does the second M start that the first M didn't?
5. So what should get a turn at each place: a tile or a letter? Show `one-turn`, then step through it.
6. Why can't two branches of this tree spell the same row?
7. We only want the number of rows. If a row uses two Ms and one T, how many orders do three tiles have? How often does each row show up among them?
8. How would you list every choice of how many of each letter to use? Show `count-choices`, then step through it.

## Traps

- **Giving each tile a turn, not each letter.** Ask: "Do the two Q tiles start different rows?" Let them run `same-letter-trap`.
- **Dividing by a number instead of its factorial.** Ask: "In how many ways can three equal tiles swap places?" Let them run `triple-letter-trap`.
- **Counting only rows that use every tile.** Ask: "Can you make a row with one tile?" Let them run `full-length-trap`.
- **Counting the empty row.** Ask: "How many rows can one tile make?" Let them run `single-tile`.

## Prerequisites

- Recursion that makes a choice, goes on, and undoes it.
- Counting how often each letter appears.
- Factorials, as the number of ways to order some items.
