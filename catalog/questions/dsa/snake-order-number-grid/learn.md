## Pattern

A grid filled one row at a time, where the row's number gives everything in it: the number it starts at and the direction it runs in.

## Key insight

Before row `r`, counted from 0, come `r` full rows of n numbers. So the row starts at `r * n + 1` and holds n numbers that follow each other. Count them up, and reverse the row when `r` is odd.

## Questions that lead there

1. Follow the numbers from 1 to 16. Which way does each row run? Show `question`.
2. If you walked that path cell by cell, what would you have to keep track of, and what could go wrong at the edge?
3. Now look at one row on its own. How are its four numbers related?
4. Count the rows from 0. How many full rows come before row 2, and what number does row 2 start at?
5. Is that enough to write row 1? Show `row-by-row` and stop when row 1 is counted up in white. What is still wrong?
6. Step on. What changed in the row, and what stayed the same? Which rows need this step?
7. What if the rows were counted from the bottom? Let them say, then show `count-from-bottom`. For which n would nobody notice?
8. Would sorting a row from largest to smallest do the same as reversing it? Show `sort-as-text`.

## Traps

- **Leaving every row as counted.** The second row should run right to left. Let them run `two-rows`.
- **Reversing every row.** Row 0 is even and stays as counted. Let them run `three-rows`.
- **Counting rows from the bottom.** It is right for every odd n and wrong for every even one. Let them run `two-rows`.
- **Sorting a row as text to reverse it.** As text, 10 is smaller than 6. Let them run `five-rows`.
- **Starting at `r * n`.** The grid then holds 0 and never reaches n². Let them run `min-size-one`.
- **A space after the last number.** The strings must match exactly. Let them run `min-size-one`.

## Prerequisites

- Loops over rows, and lists.
- Odd and even numbers, with the remainder after dividing by 2.
- Joining numbers into one string with a space between them.
