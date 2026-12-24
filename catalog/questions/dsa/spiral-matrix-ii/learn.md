## Pattern

Layer-by-layer traversal: walk the edge of what is still empty, one whole side at a time.

## Key insight

The empty part is always a rectangle, and each side of the spiral is one full edge of it. Once that side is filled, the rectangle loses one row or column there. Four limits describe it at every moment.

## Questions that lead there

1. Show `question`. Where do 1 and 2 go, and where is the first turn?
2. When does the walk have to turn? Is the edge of the grid the only reason?
3. Show `turn-rule`, then step through it. Why does the walk turn after writing 8?
4. That walk checks at every cell. After the top row is full, what shape is the empty part?
5. Which numbers would you need to describe that shape? Show `four-limits` up to its first step.
6. Fill the right column. Where should it start, and what changes afterwards? Step on through the first ring.
7. After four sides, what does the empty part look like?
8. How do you know when to stop? Step to the end, and watch the centre.
9. What if you had counted the rings as half of n? Show `missed-centre`, then step through it.

## Traps

- **Turning only at the edge.** Ask: "Going up from 8 in a 3 by 3 grid, what is in the next cell?" Let them run `filled-start-trap`.
- **Writing a corner twice.** This happens when top moves only after the right column is filled. Ask: "Which side owns each corner?" Let them run `smallest-pair`.
- **Stopping before the centre.** This happens when the loop needs top to be less than bottom, or counts half of n rings. Ask: "For an odd side, what is left after the last full ring?" Let them run `odd-centre-trap`.

## Prerequisites

- A grid stored as a list of rows, read by row and then column.
- Loops that count up and down, and what they do when the range is empty.
