## Pattern

Find the shape that a simple spreading rule makes, then count it with a formula instead of simulating it.

## Key insight

Each cell's minute is its number of steps from the first cell, plus one. So after n minutes the blue cells are exactly the cells within n - 1 steps of the start. Each new minute adds a band that grows by a fixed amount, so the total follows a simple pattern in n.

## Questions that lead there

1. Simulate the first three minutes on paper. Which cells are blue after each one?
2. Which cells are new in minute 3? How far are they from the first cell?
3. How many cells are exactly two steps from the first cell? Exactly three steps?
4. Does the number of new cells per minute grow or stay the same?
5. Add the new cells for minute 2, minute 3 and minute 4. Is there a pattern?
6. Can you write the total for n minutes without adding up n terms?

## Traps

- **Simulating the grid.** Ask: "How many cells does the simulation touch in minute 100,000?" Let them run `max-minutes` against the simulation.
- **Counting each minute's band wrong.** Ask: "Is minute 2 really adding 4 cells?" Let them check `five-minutes` by hand.
- **Using a 32-bit total.** Ask: "How big is the answer for n = 40,000?" Let them run `overflow-past-32-bits`.

## Prerequisites

- Counting cells by distance from a point, and what a sum of an arithmetic pattern looks like.
- Integer width: how big a number a 32-bit or 64-bit integer can hold.
