## Pattern

The longest increasing subsequence, over whole columns: for each column, the longest chain of columns that can stay and that ends there.

## Key insight

Two columns can both stay when no row falls between them. A kept set works when each column fits after the kept one before it, so keeping the most columns means finding the longest chain.

## Questions that lead there

1. Show `question`. What happens to the other rows when you delete a column to repair one row?
2. How would you find the answer with no cleverness at all? How many sets of columns is that for 100 columns?
3. Take only two columns. How do you tell whether both can stay? Show `fits`, then step through it.
4. In the second pair, the top row is in order. Why can't both columns stay?
5. Suppose column 1 fits before column 2, and column 2 fits before column 4. Do you need to compare 1 with 4? Show `chain`, then step through it.
6. So what are we looking for, if we want to delete as few columns as possible?
7. Fix the last column of a chain. Which columns could come just before it?
8. What would you want to know about each of those earlier columns? Show `longest`, then step through it.
9. At column 4, three earlier columns fit. Which one does it extend, and why not the nearest?
10. Where in that row is the answer? Is it always at the end?

## Traps

- **Keeping every column that fits after the last one kept.** Show the greedy picture. Ask: "What did keeping the first column cost?" Let them run `greedy-trap`.
- **Accepting a pair when any row is in order.** Every row must hold. Let them run `mixed-direction-rows`.
- **Rejecting equal letters.** Equal letters are in order. Let them run `equal-letters`.
- **Reading the answer under the last column.** The longest chain can end earlier. Let them run `example-4`.
- **Returning how many columns stay.** The question asks how many go. Let them run `sorted-rows`.

## Prerequisites

- Reading a list of strings as a grid, by row and by column.
- Nested loops over pairs of positions.
- Building an answer from the saved answers of smaller questions.
