## Pattern

A search that expands one step at a time from a set of starting points, where every step costs the same.

## Key insight

Each water cell turned to land costs one. So the cheapest bridge is found by growing outward from the whole first island together, in rings of equal cost. The first ring that touches the other island gives the answer.

## Questions that lead there

1. How does the bridge start? From which cells of the first island could it start?
2. What does each step into water cost?
3. If you searched from one start, could a closer start be missed? How would you avoid repeating the search from every start?
4. If every start is in the first queue at once, what order do cells come out in?
5. When the search first touches the other island, what count do you have, and which cell is it counted on?

## Traps

- **One starting cell.** Ask whether the closest water is always next to the first cell. Let them run `first-cell-trap`.
- **Measuring the first cells only.** Ask whether the first land cell of each island is always the closest pair. Let them run `left-edge-pair`.
- **Counting the landing cell.** Ask which cells the flips are on, and whether the land cell of the other island is one of them. Let them run `tiny-diagonal`.

## Prerequisites

- Walking a grid in four directions, and keeping track of visited cells.
- Using a queue to visit cells in order.
- Collecting a connected region with a search.
