## Pattern

Cover a row from left to right, always using the best free cell that reaches the first unlit spot.

## Key insight

The first dark cell must be lit by a cell within one step of it. Of those choices, the one furthest right covers everything the others would cover on the right side, and nothing on the left is still open. So that choice never does worse.

## Questions that lead there

1. Which cells does each existing lamp already light? What is left?
2. Take the first dark cell. Which cells could light it?
3. Which of those reaches furthest to the right?
4. Is there anything left of this cell that still needs light?
5. So what can you do at each dark cell?

## Traps

- **Lamp on the dark cell.** Ask: where else could that lamp light cells? Let them run `lamp-on-leftmost-trap`.
- **Always the left neighbour.** Ask whether a lamp further right would reach further. Let them run `three-dots`.
- **Ignoring the lamps already there.** Let them run `middle-lamp`.
- **The ends of the row.** A cell at the end has only one neighbour. Let them run `single-dot`.

## Prerequisites

- Scanning a string once with an index.
- Why a greedy choice is safe, at least informally (an exchange argument).
