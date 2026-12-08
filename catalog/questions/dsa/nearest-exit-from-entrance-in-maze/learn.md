## Pattern

Search outward from a start cell one step at a time, and stop at the first target you reach.

## Key insight

Cells that are one step away are reached before cells two steps away. If you visit cells in that order, the first exit you reach is the nearest one, and no cell needs a second visit.

## Questions that lead there

1. From the entrance, which cells can you step to right now?
2. After those, which cells can you reach next, and how many steps did it take?
3. If a far exit is reached before a near one, what order did the search visit cells in?
4. Does the entrance count as an exit? What does that change for a start on the border?
5. How do you make sure a cell is not visited twice?

## Traps

- **The entrance is on the border.** It is not an exit, so it must not be counted. Let them run `border-entrance-trap`.
- **Shortest on foot, not as the crow flies.** Walls make a nearby exit far to reach. Let them run `long-way-round`.
- **Walls cut off an exit.** An exit can be close and still unreachable. Let them run `exit-behind-wall`.
- **Taking the first exit found.** A walk that goes deep first can reach a far exit before a near one. Let them run `dfs-trap`.

## Prerequisites

- Grids as graphs: each cell has up to four neighbours.
- Queues, and why they give cells in order of distance.
- Bounds checks when moving around a grid.
