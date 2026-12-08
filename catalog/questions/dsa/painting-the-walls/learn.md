## Pattern

Choose which walls the paid painter takes, and keep the cheapest cost for each number of walls covered.

## Key insight

A paid wall covers itself plus its time, so only the coverage count and the cost matter. The cheapest cost for each count can be built one wall at a time, and counts above the number of walls are the same as the number of walls.

## Questions that lead there

1. Pick three walls and list the sets of paid walls. How many walls does each set cover?
2. Does the order of the walls change what a set covers? Does it change the cost?
3. If two sets cover the same number of walls, which one do you keep?
4. When you add one more wall to a set, how does the count move?
5. In what order should you process the counts so that each wall is used only once?

## Traps

- **Taking the cheapest wall per covered wall.** Let them run `greedy-trap`.
- **Leaving out the paid wall's own slot.** Let them run `own-slot-trap`.

## Prerequisites

- Subset choices and what it means to count them.
- Table-based dynamic programming over a single running quantity.
