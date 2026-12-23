## Pattern

Dynamic programming over two strings: a table with a cell for every pair of letters, one from each string, where each cell grows from the cell one row up and one column left.

## Key insight

Ask how long the shared run is that ends exactly at a pair of letters. If the letters match, it is one longer than the run ending one letter earlier in both strings. If they differ, no shared run ends there, so it is 0. The answer is the largest cell, wherever it is, and only the row above is ever read.

## Questions that lead there

1. Show `question`. Which run of letters is in both strings? Does it start at the same position in each?
2. How would you find the longest one with no cleverness at all? Show `every-start`, then step through it.
3. At the step where both starts are a, what did an earlier scan already compare? How bad does that get for two strings of 2,000 equal letters?
4. Now look at where a run ends. If the two last letters differ, can any shared run end with them?
5. If they match, which shorter run does this one go on from? How much longer is it?
6. So what should one cell of a table hold, and which one cell does it read?
7. Show `run-table`, then step through it. Before each step, ask what the cell will be. At t and r, ask what happens to the run of 2.
8. The last t matches t. Why is that cell 1 and not 3? Which cell holds the answer?
9. Which rows does a new row read? Show `two-rows`, then step through it. Why must the best be kept on its own?

## Traps

- **Confusing substring with subsequence.** Ask whether the shared letters must sit side by side, and what the cell should be when two letters differ. Let them run `lcs-trap`.
- **Lining the strings up.** Ask where the shared piece may start in each string. Let them run `aligned-trap`.
- **Returning the last cell.** Ask whether the longest run must end at the ends of both strings. Let them run `example-4`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table filled row by row.
