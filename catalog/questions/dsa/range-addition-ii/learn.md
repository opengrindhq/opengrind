## Pattern

Find the cells that every rectangle covers. When all the rectangles start at the same corner, two running minimums are enough.

## Key insight

Every operation covers cell `(0, 0)`, so that cell always holds the largest value. Another cell ties with it only when every operation covers it too. That means its row number is less than the smallest `a` and its column number is less than the smallest `b`.

## Questions that lead there

1. Show `question`. Which cells does the first operation add to? What about the second one?
2. How would you get the answer with no cleverness at all? Show `add-each`, then step through it.
3. How many cells would that grid have at the limits, 40,000 by 40,000?
4. Which cell is in every operation, whatever the operations are? Can any cell hold more than that one?
5. In `add-each`, once a cell loses its green, can it ever get it back? Why not?
6. When does cell `(r, c)` fall inside the operation `[a, b]`? When is it inside all of them?
7. So what do you need to remember as you read the operations? Show `two-limits`, then step through it.
8. In `two-limits`, why does one operation rule out nothing?
9. What should the limits be before the first operation? What does that give when there are none?
10. Could you just take the operation that covers the fewest cells? Show `smallest-area` and step through it.

## Traps

- **Returning the smallest operation's area.** Ask: "Is every cell of that operation also in the others?" Let them run `independent-min-coords`.
- **Lowering the limits only when both a and b are smaller.** Ask: "What if an operation has fewer rows but more columns?" Let them run `independent-min-coords`.
- **Reading the first operation without checking there is one.** Ask: "What does each cell hold if nothing is ever added?" Let them run `empty-ops`.
- **Building the grid.** Ask how much memory 1.6 billion cells take. Let them run `value-limits-max-grid-no-ops`.

## Prerequisites

- Walking a grid by row and column number from 0.
- Keeping the smallest value seen so far in one pass over a list.
