## Pattern

Depth-first search with backtracking: follow one path as far as it goes, then undo its last jump and try the next one.

## Key insight

The number in a cell fixes how far to jump, so the only choice is the direction. A cell is marked only while the current path is using it. Clearing the mark on the way back lets every other path use that cell.

## Questions that lead there

1. Show `question`. How far does each jump go, and which cells does the path land on?
2. From one cell, what is there to choose? When does a jump fail?
3. How would you find every path with no cleverness at all? Show `all-paths`, then step through it.
4. What does each copy carry, and how many paths are held at once? Do we need them all at the same time to count them?
5. Follow one path alone. What do you do when it has no jump left? Show `mark-and-free` and step to the first dead end.
6. Step on until the second corner's path reaches the top left cell. An earlier path used that cell. Should this path be allowed on it?
7. So when should a mark go on, and when should it come off? Step to the end and add up the corners.
8. What would happen if the marks stayed? Ask for a guess, then show `never-freed` and step through it.
9. What happens to a jump from a cell that holds 0? Does the code need a check for it?
10. How long can a path get, and how many ways on does each cell have? What does that say about the time?

## Traps

- **Never clearing a mark.** Ask: "What does a finished path leave behind for the next one?" Let them run `ring-center-nine`.
- **Jumping one cell each time.** Ask: "What does the number in the cell tell you?" Let them run `mixed-three`.
- **Starting from one corner only.** Ask: "Where may a path start?" Let them run `example-1`.
- **Moving only right and down.** Ask: "Which ways may a jump go?" Let them run `example-4`.

## Prerequisites

- Recursion, and how a call adds up what the calls it made return.
- Moving up, down, left and right on a grid, and checking that a cell is inside it.
