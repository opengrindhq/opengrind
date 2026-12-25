## Pattern

Binary search on the answer. Guess a score, then search the grid to check whether some route has it.

## Key insight

For one score, the question is yes or no: can you reach the corner using only cells of that score or more? Lowering the score opens cells and closes none, so a route that works keeps working. One search settles every score on one side of it.

## Questions that lead there

1. Show `question`. What is this route's score, and which cell decides it?
2. Can you find a route in this grid with a higher score? Which two cells can lead into the corner?
3. Suppose I give you a score of 5. Which cells may a route use? How would you find out whether any route fits?
4. Show `one-score`, then step through score 5. How do you know, when the search stops, that no route works?
5. Step through score 4. What changed that let it through?
6. Which scores are worth trying? Why must the answer be a number in the grid?
7. Show `each-score`, then step through it. How many searches could a large grid need?
8. If a score works, what about a lower one? If it fails, what about a higher one? Show `lower-score` one grid at a time.
9. So which score would you try first? Show `halve-scores`, then step through it. Ask what each try crosses out before showing it.
10. When a score works, why does it stay in the range?

## Traps

- **Walking only right and down.** Ask: "Could the best route turn back up or left?" Let them run `needs-backtrack`.
- **Following the largest neighbour.** Ask: "Does the largest next cell always lead to the best route?" Let them run `greedy-walk-trap`.
- **Forgetting the start cell.** Ask: "What if the top-left cell is below the score you are trying?" Let them run `one-column`.
- **Comparing strictly.** Ask: "Is a cell exactly equal to the score allowed?" Let them run `zero-corner`.
- **Rounding the middle down.** Ask: "Two scores are left and the lower one works. What moves?" Let them run `one-column`: the loop never ends.

## Prerequisites

- Grids and neighbouring cells.
- A breadth-first search that visits each cell once.
- Binary search over a sorted list.
