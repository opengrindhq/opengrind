## Pattern

Staircase search: walk a grid sorted both ways from its top right corner, dropping a whole row or a whole column at each look.

## Key insight

From the top right corner, values never rise going left and never fall going down. So a value that is too big rules out its column, and one that is too small rules out its row.

## Questions that lead there

1. Show `question`. What do the two rules say about the cells to the right of a cell, and below it?
2. How would you find the target with no cleverness at all? Show `scan`, then step through it.
3. What does one look rule out there?
4. Each row is sorted. How could you search one row faster? Show `each-row`, then step through it.
5. The look at 14 said it was too big. What did that also tell us about the 20, 21 and 30 below it?
6. Now choose where to look first. Show `corners` up to the top left look. The value is too small, so which way should we go?
7. Try the top right instead. It is too big, so what can you say about its column? Show the second look.
8. And if it had been too small, what would be out?
9. What shape is left after dropping a line, and which of its cells comes next? Show `walk`, then step through it.
10. How does the walk know the target is missing? Show `missing`, then step through it.
11. How many looks can there be in a grid with `m` rows and `n` columns?

## Traps

- **Moving the wrong way.** Ask: "The value is too small. Are there bigger ones to the left?" Let them run `middle-hit`.
- **Searching each row, but never the last column.** Ask which cells the search looks at. Let them run `last-column-hit`.
- **Stopping at the first bigger value in a row and calling it found.** Ask: "Is that value the target?" Let them run `gap-miss`.
- **Treating the grid as one sorted list.** Ask whether each row starts above the end of the row before. In the first example 14 is followed by 4.

## Prerequisites

- Binary search on a sorted list.
- Reading a cell of a grid by its row and column.
