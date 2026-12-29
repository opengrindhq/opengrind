## Pattern

Coordinate compression, then union-find links that jump over what is already done.

## Key insight

A painted cell stays painted. Link it onward when it is counted, and every later day jumps over it to the next free cell.

## Questions that lead there

1. Show `question`. How much does day 4 add, and which positions did you leave out?
2. What would you have to remember to work that out with no cleverness? Show `every-position`, then step through it.
3. In that run, how many positions were checked, and how many were new?
4. One range can be a billion long. Between which places on the line can the paint change? Show `cuts` up to the ranges, then the cells.
5. With n days, how many cells can there be at most?
6. Suppose every day covers the same cells. What is still slow?
7. Once a cell is painted, does any later day need to stop at it? What could the cell tell that day instead?
8. Show `jump-painted`, then step through it. On day 2, why does the walk go from cell 0 to cell 3?
9. On day 3, how does the code know there is nothing new?
10. What happens to a long chain of links when a walk goes along it?

## Traps

- **Comparing only with the day before.** Ask who else could have painted there. Let them run `previous-day-trap`.
- **Subtracting the overlap with each earlier day in turn.** Earlier days overlap each other, so shared paint is taken off twice. Let them run `example-1`.
- **Adding 1 for each cell.** A cell can be long. Ask how many positions one cell holds, then let them run `full-range`.
- **Counting a cell but not linking it onward.** The next day stops at it and counts it again. Let them run `example-3`.
- **Painting the cell that starts at the range's end.** The end is not painted. Let them run `touching-chain`.

## Prerequisites

- Sorting, and looking up a value's place in a sorted list.
- Half-open ranges: the start is in, the end is out.
- Following links in an array until one points to itself.
