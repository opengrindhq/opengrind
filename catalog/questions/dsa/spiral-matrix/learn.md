## Pattern

Simulate a walk over a grid, and keep just enough about what has been taken to know where to turn and when to stop.

## Key insight

Between sides of a lap, the cells not yet taken form a rectangle. Four limits, top, bottom, left and right, describe it, and each side of a lap moves one of them in by one.

## Questions that lead there

1. Show `question`. Where does the walk turn on the first lap? Where on the second?
2. What is the simplest rule that tells the walk when to turn? Show `turn-rule`, then step through it.
3. Why is the edge of the grid not enough? Show `edge-only` and stop at the step where it takes 2 again.
4. What does the walk need the `seen` grid for? Could a few numbers say the same?
5. After the top row is taken, what shape is left? Which number changed?
6. Show `limits`, then step through it. After each side, which limit moves, and why does the next side start inside it?
7. When the second lap has a single row left, what stops the bottom side from walking it again? Show `no-recheck`.
8. How many times is each cell taken, and what is kept besides the answer?

## Traps

- **Turning only at the edge.** Ask: "What should the walk do when the next cell is taken?" Let them run `turn-trap`.
- **Walking the bottom side with no row left.** Ask: "After the top side of a one-row grid, what is left?" Let them run `single-row-trap`.
- **Walking the left side with no column left.** Ask what the left side does on a grid of one column. Let them run `one-column`.

## Prerequisites

- Two-dimensional arrays: row and column indices.
- Loops that count down as well as up, with a changing start and end.
