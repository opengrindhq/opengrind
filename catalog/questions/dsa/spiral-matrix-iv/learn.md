## Pattern

Layer-by-layer traversal: walk the edge of the grid as one ring, then do the same to the smaller grid inside it.

## Key insight

Take the outer ring away and what is left is a smaller rectangle, where the spiral starts again in the same way. Four limits describe it, and after each ring all four move in by one. A grid that starts filled with -1 needs no work for the cells the list never reaches.

## Questions that lead there

1. Show `question`. Where does the first value go, and where is the first turn?
2. Why does one inner cell hold -1 and the one beside it 0?
3. Which stretch of the spiral can you take with no turn at all? What if you could turn the grid itself? Show `turned-rest`, then step through it.
4. What does each of those turns cost?
5. Now leave the grid still. After one full lap round the outside, what shape is left?
6. Which numbers describe that shape, and how do they change after a lap? Show `ring-walk` up to the end of the first ring.
7. The next ring is a single row. Which sides does it need? Step on.
8. The list has ended and one cell is left. What has to be done to it?
9. What if the walk turned only at the edge of the grid? Show `edge-only`, then step through it.

## Traps

- **Turning only at the grid's edge.** Ask: "On a 3 by 3 grid, what is in the next cell after the walk goes up the left side?" Let them run `square-ramp`.
- **Leaving unused cells at zero.** Ask what an unused cell must hold, and whether zero can be a real value. Let them run `short-list`.
- **Stopping before a thin last ring.** This happens when the loop needs top to be less than bottom. Ask what the limits are when one row is left. Let them run `one-row-full`.
- **Walking on after the list ends.** Ask what the code reads after the last value. Let them run `short-list`.

## Prerequisites

- A grid stored as a list of rows, read by row and then column.
- Walking a linked list once from its first node.
- Loops that count up and down, and what they do when the range is empty.
