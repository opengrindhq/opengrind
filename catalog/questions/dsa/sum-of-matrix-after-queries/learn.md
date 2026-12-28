## Pattern

When later writes replace earlier ones, go through the writes from last to first. Then each cell is decided once.

## Key insight

The first query to reach a cell, coming from the end, is the one that decides it. A new row claims every cell except those in columns already fixed. So its share of the sum is its value times the number of columns still free, and the grid is never needed.

## Questions that lead there

1. Show `question`. What does the first query do to the grid? What does the third one do to it?
2. How would you get the sum with no cleverness at all? Show `set-cells`, then step through it.
3. Which values did we write and then lose? Which queries left nothing in the final grid?
4. How many writes is that for 50,000 queries on a grid of 10,000 rows and columns?
5. Pick one cell. Which query decides its final value?
6. Which query can you be sure is never overwritten? What does it add to the sum?
7. Take the query just before that one. Which of its cells does it keep? Show `newest-first` and step through its first two queries.
8. What if a row comes up that a newer query already set? Step to the first crossed-out query.
9. How can you count a row's free cells without looking at them? Finish stepping through `newest-first`.
10. What goes wrong if every line counts all its cells? Show `shared-cell` and step through it.

## Traps

- **Counting the full line,** a whole row or column. Ask: "Which cell do the row and the column share, and who set it last?" Let them run `cross-overwrite`.
- **Adding a line twice.** Ask: "A newer query already set this row. What is left of the older one?" Let them run `same-row-twice`.
- **Counting the wrong kind.** Ask: "Can one column take a cell away from another column?" Let them run `column-fill`.
- **A total that overflows.** Ask: "How big can the sum get, with every cell at its largest value?" In C++ or Java, let them run `large-max-values`.

## Prerequisites

- Walking a grid by row and column number from 0.
- A set, or a list of true and false values, to remember what has been seen.
- Looping over a list from its end.
