## Pattern

Find what is forced, then solve what is left as separate grid DPs, one row at a time.

## Key insight

The top-left child must step diagonally every time, so its rooms are fixed. The other two children then stay on opposite sides of the diagonal, share no fruit, and can be planned alone.

## Questions that lead there

1. Show `question`. What happens when two children enter the same room?
2. How many routes would you combine if you tried them all?
3. How many rows and columns must the top-left child cross, and how many steps does it have?
4. So what happens after one straight step? Show `only-route`, then step through it.
5. After `k` steps, which row is the top-right child in? How far left can it be and still finish?
6. If it steps onto a room of the first child's route, what does it collect from there on? Show `own-sides`, then step through it.
7. What about the bottom-left child? Look at the last step of `own-sides`. Can these two ever want the same room?
8. For one room on the right side, which rooms can the child have come from? What must you remember about each?
9. Show `both-sides`, then step through it. Why is the first room marked -1?
10. What changes in the code for the bottom-left child?
11. What goes wrong if the other two may use the first child's rooms? Show `paid-twice`, then step through it.

## Traps

- **Paying for an emptied room.** The other two children may walk over the diagonal in this version, and its fruit is added again. Let them run `shared-diagonal`.
- **Starting unreachable rooms at 0.** A route can then begin in a room the child never reached. Let them run `five-rows`.
- **Running the same side twice.** The bottom-left child needs the grid with rows and columns swapped. Let them run `counting-up`.
- **Adding the last room for every child.** All three finish there, and it pays once. Let them run `min-square`.
- **Stepping to the richest room next.** It can lead away from a better room two rows down. Let them run `large-random`.

## Prerequisites

- Best path through a grid, one row at a time.
- Transposing a square grid.
