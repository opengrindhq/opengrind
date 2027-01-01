## Pattern

Count items by group in a hash map, then work out the pairs inside each group from its size.

## Key insight

Two queens attack only when they share a line, and they can share only one. So count the queens on each row, column, diagonal and anti-diagonal. A line of k queens holds k × (k − 1) ÷ 2 pairs.

## Questions that lead there

1. Show `question`. Which queens does A attack, and why?
2. With only the two squares, how can you tell that two queens share a slanted line?
3. What is the simplest way to count every attacking pair? Show `every-pair`, then step through it.
4. How many pairs is that for 100,000 queens?
5. If one row holds 3 queens, how many attacking pairs are on it? What about k queens?
6. So what would you like to know about every line on the board?
7. A row has a number. What number stays the same as you walk down a diagonal? Show `line-names` up to the diagonal, then ask the same for the other direction.
8. What do you do with each queen as you meet it? Show `tally`, then step through it.
9. How do the counts become the answer? Show `pairs-per-line`, then step through it.
10. Could one pair be counted on two lines? Why not?

## Traps

- **Counting only one slanted direction.** Ask which ways a queen can move. Let them run `anti-diagonal-trap`.
- **Dropping the sign of row − column.** Ask whether (1, 2) and (2, 1) are on the same diagonal, going down to the right. Let them run `staircase`.
- **Adding k − 1 for a line of k queens.** It looks right for 2 queens. Let them run `same-column`, where one column holds 3.
- **Forgetting to halve.** k × (k − 1) sees each pair from both ends. Let them run `two-queens-diagonal`.
- **A total in 32 bits, or no remainder at the end.** Ask how many pairs 100,000 queens on one row make. Let them run `one-row`.

## Prerequisites

- Hash maps: adding one to a count.
- How many pairs k things make.
- What a remainder (modulo) is.
