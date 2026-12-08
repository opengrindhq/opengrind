## Pattern

Work in layers. The outer edge is a ring of groups of four cells, and the grid inside it is the same problem on a smaller grid.

## Key insight

Each group of four cells moves as a loop. One saved value is enough to turn a group, and the groups do not overlap, so turning them one at a time from the outside in rotates the whole grid without a second grid.

## Questions that lead there

1. After a clockwise quarter turn, which value is in the top-left corner? Which value is in the top-right?
2. Follow the top-left value around. How many moves until it is back at the start?
3. Which cells move together with the top-left corner? Do any two groups share a cell?
4. Once the outer ring is turned, what is left to turn? Is it the same kind of problem?
5. What happens to the centre cell of an odd grid?
6. Which value must you save before a move, and why?

## Traps

- **Turning only one quarter.** Ask: "What happens to the middle row when the grid has an odd size?" Let them run `odd-middle`.

## Prerequisites

- Nested loops over rows and columns.
- Swapping values with a temporary variable.
- Reading a grid by its row and column numbers.
