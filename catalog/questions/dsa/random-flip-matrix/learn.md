## Pattern

Swap and remove on a list of the cells still 0. A hash map stores only the slots that changed, so the list is never built.

## Key insight

One draw is enough if every slot in the range holds a cell still 0. When a cell leaves, the last slot's cell takes its place, so the range stays unbroken and one slot shorter.

## Questions that lead there

1. Show `question`. After the first flip, how many cells may the second flip return? How likely must each one be?
2. What is the simplest way to pick a cell that is still 0? Show `draw-again`, then step through it.
3. Is that fair? Why did the last flip take so many draws?
4. What would you draw from, so that no draw is ever wasted?
5. Show `gap`, one stage at a time. How do you turn a cell's number back into a row and a column?
6. When the drawn cell leaves the list, what goes wrong with the next draw? Which cell could fill the gap with the least work?
7. The grid can have 100 million cells. After three flips, how many slots of the list have changed? What do you need to store?
8. Show `flips` and step to the second flip. Slot 3 is drawn again. Why is the answer not cell 3?
9. Step to the third flip. The last slot is 3. Why does 4 move, and not 3?
10. Step to the fifth flip. The drawn slot is also the last one. What has to move?
11. What must `reset` put back?

## Traps

- **Leaving the drawn slot as it was.** Show the picture of the slot that keeps its old cell, and step to the second flip. Ask what slot 3 should stand for by then. Let them run `big-thin-strip`.
- **Drawing from all the cells every time.** The range must shrink with each flip. Let them run `big-thin-strip`. Once in a while it passes by luck, so run it again if it does.
- **Moving the last slot's number and not its cell.** Go back to the third step of the flips picture. This one can pass by luck, so ask for the reason before any test.
- **Dividing by the number of rows.** A number goes up by one along a row, so divide by the number of columns. Let them run `edge-tall-column-reset`.
- **Forgetting the count in reset.** With one cell, there is nothing left to draw from after a reset. Let them run `edge-single-cell-reset`.
- **Forgetting the map in reset.** Old moves make some cells come up too often. Let them run `stats-one-row-three`.

## Prerequisites

- Hash maps and their constant-time lookups on average.
- Drawing a random whole number below a limit.
- Division with a remainder.
