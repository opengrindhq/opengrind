## Pattern

Treat the grid as a set of cells that open over time, and watch when the start and the finish first join.

## Key insight

Every cell opens at its own height, and once two open cells touch they stay touching. So the answer is the height at which the start and the finish first share a group. Opening the cells in order of height finds that moment directly.

## Questions that lead there

1. Walk through the time `t = 0`. Which cells can you enter? How does that change as `t` rises?
2. Imagine all the cells sorted by height, lowest first. What happens to the set of open cells as you go down that list?
3. When two open cells touch, do they ever stop touching? What does that let you do with groups?
4. How would you tell, quickly, whether the start and the finish are already in the same group?
5. What is the answer at the moment the two corners first join? Which cell caused it?

## Traps

- **Taking the shortest route.** Ask whether the route with the fewest moves also has the lowest tallest cell. Let them run `fewest-steps-trap`.
- **Adding up the heights.** Ask what the time to pass a route depends on, its total or its tallest cell. Let them run `lowest-total-trap`.
- **Forgetting the start cell.** Ask whether you can enter the start at time 0 when it is tall. Let them run `reversed-three`.

## Prerequisites

- Grid traversal with four neighbours, and bounds checks.
- Breadth-first search and a priority queue, to compare the approaches.
- Union-find, at least as "join two groups" and "which group is this cell in".
