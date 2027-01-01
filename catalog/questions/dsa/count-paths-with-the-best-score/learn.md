## Pattern

Dynamic programming on a grid, with two numbers for each cell: the best score, and how many routes reach it.

## Key insight

What a route can still collect depends only on the cell it is on. So a route that arrives with a lower score can never catch up. Each cell needs only its best score and the number of routes that have it.

## Questions that lead there

1. Show `question`. Which moves are allowed, and what does the tinted route score?
2. How would you find the answer with no cleverness at all? Show `every-route`, then step through it.
3. When a route reaches E, what are the three cases, and what does each do to the count?
4. Look at the two blue boxes at the last step. What is the same about them, and what is different?
5. Can the one that arrived with less ever finish ahead?
6. So what is worth remembering about a cell?
7. Which cells could a route have come from, one move before this one?
8. If two of them tie for the highest score, what happens to the score, and to the count?
9. In what order should we fill the cells? Show `fill`, then step through it.
10. How do we mark a cell that no route reaches, and why not with 0?

## Traps

- **Adding one for each tied cell.** Its whole count of routes must be added. Let them run `example-4`: they get 2 routes, not 3.
- **Adding the routes of a lower cell.** Ask which of the three brought the highest score. Let them run `example-1`.
- **Treating a cell no route reaches as a score of 0.** The digit behind the X then starts to count. Let them run `example-4`.
- **Returning E's score without checking it.** Let them run `example-3`.
- **Forgetting the diagonal move.** Let them run `diagonal-only`.

## Prerequisites

- Walking a grid by row and column.
- Filling a grid where each cell depends on its neighbours.
- Taking a sum modulo a number.
