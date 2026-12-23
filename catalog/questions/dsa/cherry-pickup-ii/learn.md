## Pattern

Two walkers cross one grid a row at a time. Keep the best total for each pair of columns they can stand in, and build each row's totals from the row above. This is dynamic programming over a pair of positions.

## Key insight

How the robots reached their two columns doesn't matter for what comes next. Of all the walks that end in the same pair, only the best total can win.

## Questions that lead there

1. Show `question`. Which cells can each robot step to first, and what happens if both pick the same one?
2. How would you find the best total with no cleverness at all? Show `every-walk`, then step through it.
3. Add a third row in your head. Would two boxes ever ask about the same two columns?
4. How many boxes could one box have under it on a wide field? What does that do over 70 rows?
5. What if each robot just takes the richest cell it can reach? Let them guess, then show `greedy` and step through it.
6. Two teams stand in the same two cells, and one is ahead. Can the other catch up? Show `same-pair`, one stage at a time.
7. So what is the one number to keep for each pair of columns?
8. Which pairs in the row above can a pair come from? Show `pair-table`, then step through it.
9. What does a pair add when both robots stand in the same column?
10. Where in the last table is the answer?

## Traps

- **Taking the richest cell each time.** Ask: "Where does that leave the other robot?" Let them run `greedy-trap`.
- **Counting a shared cell twice.** Ask what both robots take when they stand in one cell. Let them run `shared-cell-trap`.
- **Treating a pair no walk reaches as a total of 0.** Ask whether both robots can be in column 0 after the first move on a wide field. Then ask what a 0 in the table would claim about that pair.
- **Stepping off the field.** Ask which cells a robot in the first or last column can reach. Let them run `small-pair`.

## Prerequisites

- Two-dimensional arrays, walked row by row.
- A table where each entry comes from a few entries in the row before, as in a single walk down a grid.
