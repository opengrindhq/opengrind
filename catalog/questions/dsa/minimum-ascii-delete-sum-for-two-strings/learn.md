## Pattern

Dynamic programming over two strings: a table with a cell for every pair of beginnings, one from each string, filled from the shortest up.

## Key insight

Every letter kept is saved in both strings, so the cost is the total of both minus twice the value kept. The question becomes: what is the most value both strings can keep, in order? If the last letters match, keep the pair and add its value to the best without both. If they differ, at least one is left out, so take the larger of the two answers that leave one out.

## Questions that lead there

1. Show `question`. If both strings end up equal, what can you say about the letters that are left?
2. Both strings could end up as `er` or as `ea`. Which deletes less, and why?
3. Say you delete everything, then take one letter back. How much does the cost drop?
4. Show `every-choice`, then step through it. At each step, ask whether the choice fits, and what its cost is before the picture says it.
5. Why does `ra` fail, when `pear` has both letters? How many choices would 1000 letters make?
6. Look only at the last letters of the two strings. If they differ, can both be kept as a pair? Which shorter questions are left?
7. If they match, could keeping the pair ever lose? What does it add?
8. Show `table`, then step through it. Before each step, ask which case it is and which cell the value comes from.
9. The last cell is the value kept. How do you get the cost from it? Which rows did the code still need?

## Traps

- **Deleting the smaller letter at each mismatch.** Ask: "Could the smaller letter have a match further along?" Let them run `trap-greedy-smaller`.
- **Comparing letter counts only.** Ask: "Do the letters kept have to be in the same order?" Let them run `trap-order-matters`.
- **Keeping the most letters instead of the most value.** Ask: "Is a longer kept sequence always worth more?" Let them run `trap-length-not-value`.
- **Taking the kept value off only once.** Ask: "In how many strings did you save that letter?" Let them run `example-1`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table built row by row.
- Character codes, and adding them up.
