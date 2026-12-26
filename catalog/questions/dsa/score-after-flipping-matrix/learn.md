## Pattern

Greedy: settle the most valuable choice first, then make each remaining choice on its own.

## Key insight

In any row, a 1 in the first column is worth more than all the later digits together. So flip every row that starts with 0. After that, no column affects another, and each one takes the side with more 1s.

## Questions that lead there

1. Show `question`. What is a 1 worth in each column?
2. Does flipping the same row twice do anything? So how many choices are there for each row and each column?
3. How would you find the highest score with no cleverness at all? Show `every-set`, then step through it.
4. How many sets of flips is that for a 20 by 20 grid?
5. Take a row of four digits that starts with 0. What is the most it can be worth? What is the least it can be worth once flipped?
6. So which rows should be flipped? Show `rows`, then step through it.
7. Now flip one later column. Does any other column change?
8. Does it matter which rows a column's 1s are in, or only how many there are?
9. So what decides whether to flip a column? Show `columns`, then step through it.
10. We made the first column all 1s by flipping rows. Could flipping the first column itself have led to a better score?

## Traps

- **Flipping the rows and stopping.** Ask: "Could a column with more 0s than 1s still gain from a flip?" Let them run `column-trap`.
- **Rounding half the rows down.** Ask: "With three rows, is one 1 more or less than half?" Let them run `half-column-trap`.
- **Reading the digits from the wrong end.** Giving the first column the smallest worth breaks the count. Ask: "What is a 1 in the first column worth?" Let them run `half-column-trap`.

## Prerequisites

- Reading a binary number, with the leftmost digit worth the most.
- Counting the 1s in a column of a grid.
