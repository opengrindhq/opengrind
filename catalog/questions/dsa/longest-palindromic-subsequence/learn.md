## Pattern

Interval dynamic programming: a table with a cell for every piece of the string, filled so that each piece comes after the shorter pieces inside it.

## Key insight

Look at the two end letters of a piece. If they match, keep both: the answer is 2 more than the answer for the piece between them. If they differ, no palindrome keeps both, so drop one end or the other and keep the larger answer. Each cell reads only the row below and the cell to its left. So the table fills from the bottom row up, left to right.

## Questions that lead there

1. Show `question`. Which letters would you delete, and what is left? Do the letters left have to be side by side?
2. If you tried every way to keep letters, how many ways are there for 1,000 letters?
3. Show `every-choice`, then step through it. At each step, ask whether the choice reads the same backwards, and whether it beats the best.
4. Look only at the first and last letter. If they match, could keeping both ever cost you? What is left to solve?
5. If they differ, can a palindrome keep both? Which two smaller pieces are left?
6. So what should one cell of a table hold? What are the answers for one letter, and for an empty piece?
7. Show `table`, then step through it. Before each step, ask whether the ends match and which cell the value comes from.
8. Which cell is the whole string? Why must the bottom row be filled first?

## Traps

- **Dropping only the first letter when the ends differ.** Ask what happens if the last letter was the one in the way. Let them run `greedy-trap`.
- **Looking for letters side by side.** Ask whether the palindrome may skip a letter. Let them run `substring-trap`.
- **Giving a single letter 0.** Ask whether one letter reads the same both ways. Let them run `single-letter`.
- **Filling the top row first.** Ask which cells the top right cell needs, and whether they are filled yet. Let them run `example-2` and check each cell against the table.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table built row by row.
- A palindrome: a string that reads the same forwards and backwards.
