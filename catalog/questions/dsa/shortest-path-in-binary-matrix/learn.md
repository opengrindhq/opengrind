## Pattern

Search outward from the start one step at a time, so the first time you reach the goal you have the fewest steps.

## Key insight

Expanding in waves means every square is reached first by its shortest route. Each square needs to be visited only once, because any later route to it is at least as long. The search is linear in the number of squares.

## Questions that lead there

1. From the top-left corner, which squares can you reach in one move? In two?
2. If you follow one route all the way, could a shorter route to the same corner exist?
3. A square can be reached from several neighbours. Does it matter which one reaches it first?
4. What do you need to store, so that no square is handled twice?
5. When do you know the answer, and what is it: moves, or squares?

## Traps

- **Only the four straight moves.** Ask which moves the statement allows. Let them run `diagonal-step`.
- **Returning the first route found.** Ask whether the first route to the corner must be the shortest. Let them run `two-routes`.
- **Counting moves instead of squares.** Ask how many squares a one-square grid has. Let them run `single-open`.

## Prerequisites

- Queues, and adding to one end while removing from the other.
- Grids as a two-dimensional list of rows.
