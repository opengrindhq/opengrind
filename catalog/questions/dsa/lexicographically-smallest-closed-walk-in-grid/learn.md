## Pattern

Dynamic programming over the steps left, filled from the end of the walk, then a greedy walk that only steps onto marked cells.

## Key insight

Whether a walk can still get home depends only on its cell and the steps left, not on how it got there. Mark that for every cell and every number of steps left. Then the smallest letter that lands on a marked cell is always safe to take.

## Questions that lead there

1. Show `question`. What must be true when the steps run out?
2. Always take the smallest letter whose cell is free. Where does that walk end on this grid?
3. When a walk fails, what would you change first? Show `every-walk`, then step through it.
4. At cell (1, 0) with one step left, what did we learn, and how much work did it take?
5. Does the path that led to a cell change whether it can get home from there? What does?
6. With no steps left, which cells are home? And with one step left? Show `home-cells` and fill in the first grids together.
7. How do you fill in the next grid from the one you have?
8. Which single mark tells you whether any closed walk exists?
9. Now build the string. Which letter do you take at each cell? Show `marked-walk`, then step through it.
10. Why can this walk never get stuck?

## Traps

- **Taking the smallest free letter.** Ask: "After that step, can you still get home in time?" Let them run `greedy-drift`.
- **Marking at most instead of exactly.** A cell that stays marked from fewer steps left breaks `odd-steps-no-answer`. Ask how many steps a closed walk can have.
- **Marking obstacles.** An obstacle next to a marked cell must stay unmarked. Let them run `enclosed-start`.
- **Walking without checking the start's mark.** With no closed walk, the letters collected mean nothing. Let them run `odd-steps-no-answer`.
- **Letters in the wrong order.** Trying D, U, L, R breaks `greedy-drift`. U sorts last.

## Prerequisites

- Moving around a grid with row and column changes, and checking its edges.
- Comparing two strings letter by letter.
- Recursion with backing up, for the first approach.
