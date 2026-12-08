## Pattern

Distances from many sources at once, on a grid with obstacles. One wave from all sources answers every cell together.

## Key insight

If every gate starts moving at the same speed, the first wave to reach a room has taken the fewest steps. Breadth-first order keeps that true, so each room is filled once, and never changed after.

## Questions that lead there

1. For one empty room and one gate, how would you count steps?
2. With many rooms, how much of the work repeats across them?
3. What if every gate started walking at the same moment? Which room is reached first?
4. Why does a room reached first have the shortest distance?
5. What structure keeps the rooms in the order they were reached?

## Traps

- **Walking through walls.** Ask whether a wall stops a walk. Let them run `wall-column`.
- **Writing a depth-first walk and never revising a room.** Ask whether the first path to a room is the shortest. Let them run `single-gate-open`.
- **Forgetting rooms with no gate.** Ask what an empty room that cannot reach a gate should hold. Let them run `no-gate`.

## Prerequisites

- Grids with four neighbours, and bounds checks at the edges.
- A queue, and breadth-first search from one source.
