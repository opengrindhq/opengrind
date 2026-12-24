## Pattern

Dynamic programming over two lists: a table with a cell for every pair of beginnings, one from each row, filled from the shortest up. The answer is the longest common subsequence of the two rows.

## Key insight

Look at the last number of each beginning. If they are equal, joining them never loses, so the answer is one more than the answer without both. If they differ, a line from each would cross, so at least one has no line. Leave it out, and keep the larger of the two answers left.

## Questions that lead there

1. Show `question`. Which lines could you draw here? Which two of them cross?
2. If you tried every set of top numbers, how many sets are there for 500 numbers?
3. Show `every-choice`, then step through it. When does a set of picked numbers have lines that don't cross?
4. What if each top number just took the first equal number below? Show `first-match`, then step through it. What should have been left out?
5. Look only at the last number of each row. If they differ, can both have a line? Why not?
6. If they are equal, could joining them ever cost you a line? What if one of them already had another line?
7. So what should one cell of a table hold, and which cells does it read?
8. Show `beginnings`, then step through it. Before each step, ask which case it is and where the value will come from.
9. Which cell is the answer? If you keep only one row, which value must you save before you overwrite it?

## Traps

- **Joining the first match.** Ask whether an early line can block three later ones. Let them run `greedy-trap`.
- **Leaving out both numbers when they differ.** Ask whether both really have to go, or just one. Let them run `swapped-pair-trap`.
- **Giving one number two lines.** This comes from adding 1 to the cell above for an equal pair. Ask which cell leaves out both numbers. Let them run `repeat-on-one-side`.
- **Losing the diagonal in a single row.** Ask whether the cell up and left still holds the old row's value when it is read. Let them run `all-equal-rows`.

## Prerequisites

- Lists, and reading them by position.
- Two nested loops, and a table built row by row.
