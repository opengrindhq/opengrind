## Pattern

Count the ways to reach a position by adding the counts of the positions one move before it. This is dynamic programming along a line.

## Key insight

Every route ends with one last move, a single step or a double step. So the routes to a step are the routes to the step below plus the routes to the one below that. Those two counts are all you ever need to keep.

## Questions that lead there

1. Show `question`. Can you list every route to step 3? What about step 4?
2. Look at the end of a route, not the start. What can the last move onto the top be?
3. Show `last-move` with all the routes, then the single group. Take the last move off these routes. What is left?
4. Now show the double group. Can a route be in both groups? Can it be in neither? So how do you get the total?
5. How many routes reach the ground, and how many reach the first step? Why is it one for the ground, not zero?
6. Show `calls`, then step through it. At each step, which last move is being counted, and what does it add? Which step is counted twice?
7. How would that grow for a staircase of 45 steps? What would save the work?
8. Show `two-counts`, then step through it. Which two boxes does each new box read? Why can the older one be crossed out?
9. When `ways` and `before` move up one step, which has to be saved first?

## Traps

- **One route for two steps.** A double step is one route, and two single steps are another. Ask them to list both. Let them run `two-steps`.
- **Taking a remainder.** Ask whether the question asks for one. Let them run `top-of-range`.
- **Plain recursion on a tall staircase.** Ask how often step 2 would be counted. Let them run `top-of-range`, which is too slow for it.
- **One loop pass too many or too few.** Ask which step the first pass fills. Let them run `single-step`, where the loop should not run at all.

## Prerequisites

- A function that calls itself, and where it stops.
- A loop that carries two values from one pass to the next.
