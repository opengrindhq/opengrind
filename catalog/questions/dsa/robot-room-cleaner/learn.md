## Pattern

Depth-first search on a grid you can't see, with backtracking: the robot has to walk back out of every cell it walks into. Cells are named by counting rows and columns from the start.

## Key insight

The side the robot came in by is always open, so a step can always be undone. Turn round, move once, and the earlier cell goes on with its next side. A record of cleaned cells keeps the robot from entering one anew.

## Questions that lead there

1. Show `question`. What does the robot learn when a move works, and what does it learn when it fails?
2. What is the simplest rule for where to step next? Show `stuck`, then step through it.
3. Which cells did it miss, and what would the robot have to do to reach them?
4. When a cell has no side left to try, which move is sure to work? Why?
5. The robot doesn't know its place in the room. How could it still give each cell a name of its own?
6. Show `walk`, then step through it. After the first step back, which side does the start try next?
7. Which way does the robot face after it steps back? What must the code keep track of?
8. What if two cells can be reached from each other by two ways round? Show `record`, then step through it.
9. When it stops, how can the robot be sure that no open cell is left?

## Traps

- **Never walking back.** The robot goes up one arm of the plus and stops there. Let them run `plus-shape`, then `corridor-wide`.
- **Stepping back without turning round.** The robot moves the wrong way and loses its place. Let them run `plus-shape`.
- **Turning round without updating the facing.** The next side tried is then the wrong one. Let them run `example-3`.
- **No record of cleaned cells.** The robot walks into old cells until its commands run out. Let them run `ring-wide`.

## Prerequisites

- Visiting every cell of a grid from one starting cell, with a set of the cells already seen.
- A stack, and how it replaces recursion.
