## Pattern

Visit every cell of a grid, and let each one add its own part of the answer by looking at its four neighbours.

## Key insight

Where two towers touch, the shorter one covers the taller one's wall up to its own height. So each side of a tower adds its height minus the neighbour's height, and never less than 0. An empty cell and the outside of the grid both count as height 0.

## Questions that lead there

1. Show `question`. Which faces of these towers can you see, and which can't you see because of where you stand?
2. Take one tower of four cubes on its own. How many faces does it have on the outside? Which part of that doesn't depend on its height?
3. Now a tower of one stands beside a tower of three. Which faces disappear? Show `shared-wall` up to the hidden face.
4. How many faces of that wall are left, and which tower do they belong to? Show the last step of `shared-wall`.
5. Now stand on the shorter tower and look at the same wall. What does it add?
6. What height would you give a neighbour that is outside the grid?
7. What does an empty cell add? Show `count-walls`, then step through it.
8. Stop where the tower of height 1 looks at its taller neighbours. Why is the answer 0 and not a negative number?
9. Could any face be counted twice, or missed?

## Traps

- **Giving an empty cell a top and a bottom.** Ask: "How many cubes are there?" Let them run `one-empty-cell`.
- **Letting a taller neighbour make a side negative.** Ask: "Can a wall have fewer than no faces?" Let them run `two-by-two-mixed`.
- **Counting the height difference from both towers.** Ask which tower the open faces belong to. Let them run `two-by-two-mixed`.
- **Leaving out the walls at the edge of the grid.** Ask: "What stands beside the last column?" Let them run `one-tower`.
- **Adding a top and a bottom for every cube.** Ask what is between two cubes of the same tower. Let them run `one-tower`.

## Prerequisites

- Going through a grid row by row.
- Checking that a row and column are inside the grid before reading them.
