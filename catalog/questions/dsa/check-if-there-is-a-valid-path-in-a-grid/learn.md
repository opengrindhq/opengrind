## Pattern

Search over a grid, where a step is allowed only when both cells agree to it.

## Key insight

An edge between two cells is open only when both pieces open toward it. With that check in place, visit every cell the streets join to the start, each one once.

## Questions that lead there

1. Show `question`. What does each number tell you about its cell?
2. Stand on the first piece of a row. What is the simplest rule for stepping right? Show `one-sided`, then step through it.
3. The walk says it reached the end. Look at the last piece: which sides does it open?
4. So what must be true of the next piece before you step? Show `both-sides`, then step through it.
5. Two streets can leave the start. What do you do with the second one while you follow the first?
6. Show `walk`, and stop at the dead end. Where should the walk go now?
7. Each piece on a street also opens toward the cell you came from. What stops the walk going back and forth?
8. Step on to the turn. Would a walk that only goes right and down get through here?
9. When nothing is waiting and you never stood on the end, how do you know there is no way?
10. How many times is each cell added, and what does that make the cost?

## Traps

- **Checking only the piece you stand on.** Ask: "Does the next piece open back toward you?" Let them run `one-sided-row`.
- **Stepping only right and down.** The end is down and to the right, but the street may turn up or left first. Let them run `route-turns-back`.
- **Following one street out of the start and stopping there.** The first one may be a dead end. Let a walk that tries right first run `two-ways-out`.
- **Never marking cells.** Two joined cells lead to each other, so the walk never ends. Ask what it does on `one-sided-row` once the corner stops it.
- **Looking for the end only when stepping into a cell.** With one cell there is no step to make. Let them run `single-street`.
- **Recursion.** Ask how many calls are open at once when one street winds through all 90,000 cells, and what the call stack allows in their language.

## Prerequisites

- Moving to the four neighbours of a grid cell, and staying inside the grid.
- A stack or a queue, and marking what has been visited.
