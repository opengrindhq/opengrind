## Pattern

A total over a grid where each cell has a limit set by its row and its column.

## Key insight

A building may rise until it reaches the lower of two heights: the tallest in its row and the tallest in its column. Rising past either one would change the view from one side. Once those two lists are known, every building's limit is one lookup.

## Questions that lead there

1. Pick one building. What stops it from growing? Which buildings decide that?
2. Looking from the north, what sets the outline? Looking from the east?
3. If a building grows to its row's tallest and no further, what can it still do to the view from the north?
4. How many times do you scan a row if you look up its tallest once for every building in it?
5. Does one tall building in the corner limit the buildings in the opposite corner?

## Traps

- **Capping by the row alone.** Ask: "Looking from the north, which building sets the outline in the second column?" Let them run `rows-only-trap`.
- **Capping by the tallest in the city.** Ask: "Can a tower in one corner change the view from the far side?" Let them run `global-cap-trap`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Computing a maximum over a row or a column.
