## Pattern

Dynamic programming over pairs of starts in one string: a table with a cell for every two starts, where each cell grows from the cell one row down and one column right.

## Key insight

Two copies of a piece are two starts whose letters match for a while. If the first letters are the same, the count is one more than the count for the two starts one letter later. If they differ, it is 0. Fill from the end of the string, so the later count is always ready. The answer is the largest cell, wherever it is.

## Questions that lead there

1. Show `question`. Which piece appears twice? Do its two copies share any letters?
2. How would you find the longest one with no cleverness at all? Show `every-piece`, then step through it.
3. Why is the first piece met twice enough to stop? How many pieces does a string of 2,000 letters have?
4. Now think of two copies as two starts. What do you count from there, and where does the count stop?
5. If the two first letters are the same, what is left to count? Which other pair of starts is that?
6. If the two first letters differ, what is the count?
7. So what should one cell of a table hold, which one cell does it read, and which row must be filled first?
8. Show `pair-cells`, then step through it. Before each step, ask what the cell will be.
9. In the top row, b meets a with a match of 2 right after it. Why is that cell 0? Which cell holds the answer?
10. Which rows does a new row read? Show `two-rows`, then step through it. Why must the best be kept on its own?

## Traps

- **Looking only at neighbouring starts.** Ask how far apart the two copies may be. Let them run `far-apart-trap`.
- **Forbidding overlap.** Ask where the two copies of aaa start in aaaa. Let them run `all-same-overlap`.
- **Keeping the later count after a mismatch.** Ask whether a copy may skip a letter. Let them run `mississippi`.
- **Pairing a start with itself.** Ask whether one copy can count as two. Let them run `single-letter`.
- **Reading the answer from the last row filled.** Ask whether the longest piece must start at the front of the string. Let them run `example-4`.

## Prerequisites

- Strings, and reading letters by position.
- Two nested loops, and a table filled row by row.
