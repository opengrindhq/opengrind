## Pattern

Map a hidden area with moves you can undo, then find the cheapest route on the map you built.

## Key insight

Stepping back is free and reversible, so the whole open area can be recorded. Once every cell has a known entry cost, every cost is positive, and the cheapest cell reached so far can never be beaten later. That settles each cell's answer in a single pass over the cheapest candidates.

## Questions that lead there

1. You can step back the way you came. What could you learn about the whole open area before choosing a route?
2. Once every cell is known, do all steps cost the same? What would a search that counts steps miss?
3. When you take a cell from your list of candidates, can a later route ever give it a lower cost?
4. What does the list of candidates need to give you quickly?

## Traps

- **Taking the first route.** Ask whether the first route the walk reaches is the cheapest. Let them run `down-first-trap`.
- **Counting steps.** Ask what the 9 in the top middle adds to the short route. Let them run `expensive-short-way`.
- **Entering the start.** Ask whether the start cell's value is ever paid. Let them run `one-step`.
- **Walking through walls.** Ask what a cell of value 0 costs to enter, and whether it can be entered at all. Let them run `zero-walls`.

## Prerequisites

- Depth-first walks that undo their own steps.
- Shortest routes on weighted graphs with positive weights.
