## Pattern

Simulation: follow the path one step at a time, with the rule for each turn written down.

## Key insight

The walk does not need to know where the grid ends. It only has to be followed until every cell has been reached. A step outside the grid is still a step, but it is never kept.

## Questions that lead there

1. Where does the first step go, and where does the next one go after a turn?
2. After two turns, how long is the next leg? And after that?
3. What happens to a step that lands outside the grid? Does it still count as a step?
4. How do you know when the walk is finished?
5. Can the walk ever keep the same cell twice?

## Traps

- **Stopping at the edge.** Ask: "What happens to the walk after its first step outside?" Let them run `one-row-exit-trap`.
- **Lengthening at every turn.** Ask: "How long is the third leg, when the first two are one step each?" Let them run `legs-trap`.
- **Leaving out the start.** Ask: "Is the cell you start on part of the grid?" Let them run `single-cell`.

## Prerequisites

- Row and column coordinates of a two-dimensional grid.
- Following a rule one step at a time, and counting steps.
