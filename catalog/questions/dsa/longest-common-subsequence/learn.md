## Pattern

Dynamic programming over two strings: a table with a cell for every pair of beginnings, one from each word, filled from the shortest up.

## Key insight

Look at the last letter of each beginning. If they match, the shared letters can end with that pair, so the answer is one more than the answer without both. If they differ, one of them is not used, so drop it and keep the larger of the two answers left. Every cell rests on cells above it or to its left, so the table fills row by row, and only the row above is needed.

## Questions that lead there

1. Show `question`. Which letters can be read, in order, in both words? Why not c then a?
2. If you tried every way to keep letters of the first word, how many ways are there for 1000 letters?
3. Show `every-choice`, then step through it. At each step, ask whether this choice needs checking, and why `ca` fails while `ct` passes.
4. Look only at the last letters of the two words. If they match, could a longest answer end with them? What is left to solve?
5. If the last letters differ, can both be in the answer as its last pair? Which smaller questions are left?
6. So what should one cell of a table hold, and which cells does it read?
7. Show `table`, then step through it. Before each step, ask which case it is and which cell the value comes from.
8. At the end, which cell holds the answer? Which rows did the code still need to keep?

## Traps

- **Matching greedily from the left.** Ask whether an early match can ever block a longer one. Let them run `greedy-trap`.
- **Counting shared letters.** Ask whether the order of the letters matters. Let them run `reversed-pair`.
- **Looking for a run of letters side by side.** Ask whether the letters of a subsequence must sit next to each other. Let them run `substring-trap`.
- **Reading the diagonal from the wrong row.** Ask which row holds the answer without both last letters. Let them run `example-1` and check each cell against the table.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table built row by row.
