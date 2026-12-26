## Pattern

A fixed-size window, here a 3 by 3 block, tried at every place in a grid, with a small fixed test at each one.

## Key insight

The numbers 1 to 9 add up to 45, and three equal rows share it. So every line of a magic square adds up to 15.

## Questions that lead there

1. Show `question`. What makes the green block a magic square?
2. How would you name one block, so that a loop can go through them all?
3. How many places can the top left corner take in a grid of 4 rows and 4 columns? And in one of 10 by 10?
4. Is it a problem to test every one of them?
5. The lines must share a total, but which one? Show `why-fifteen`, one stage at a time, and ask for the total of all nine numbers before you show it.
6. If the nine numbers add up to 45, what must each row add up to? What about the columns and diagonals?
7. Suppose all eight lines add up to 15. Is that enough? What if every cell holds a 5?
8. How can you test in one go that nine numbers are exactly 1 to 9?
9. Show `each-block`, then step through it. Before each step, ask whether the block will pass, and which test would stop it.

## Traps

- **Checking only the lines.** Ask: "Could every line add up to 15 with repeated numbers?" Let them run `all-fives`.
- **Leaving out the diagonals.** Ask: "Which lines have you added up so far, and are there any more?" Let them run `diagonal-trap`.
- **Checking only that the numbers differ.** Ask: "Which nine different numbers may a magic square use here?" Let them run `range-trap`.
- **Stopping one corner early.** Ask: "How many blocks does a 3 by 3 grid have, and how many does your loop try?" Let them run `block-off-by-one`.

## Prerequisites

- Reading a cell of a grid by its row and column.
- Nested loops, and working out where a loop must stop.
