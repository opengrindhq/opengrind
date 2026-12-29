## Pattern

Rotating an array: take off the full rounds, then move everything once.

## Key insight

After as many rotations as there are columns, every column is home. So only the remainder of `k` divided by the number of columns matters, and each column can move that far in one go.

## Questions that lead there

1. Show `question`. In one rotation, where does a column in the middle go? Where does the last one go?
2. How would you do it with no cleverness at all? Show `one-rotation`, then step through it up to rotation 4.
3. The grid has 5 columns. What do you think rotation 5 will give? Step once more and check.
4. So with `k = 7` and 5 columns, how many rotations really count? What about `k = 1,000,000,000` and 3 columns?
5. If 2 rotations are left, how far does each column move? Do we need two passes for that?
6. Show `new-places` and step to column 2. Where will column 3 go, when the last place is 4?
7. Finish the picture. Which columns ended up in front, and are they still in order?
8. Can two columns ever land in the same place? Why not?

## Traps

- **Using k without taking off the full rounds.** Ask: "The row has 3 values. What are its last 4?" Let them run `k-past-width`.
- **Rotating to the left.** Ask where the last column goes in one rotation. Let them run `one-row`.
- **Dividing by the number of rows.** Ask: "How many rotations bring a column home?" Let them run `example-1`.
- **Taking off only one full round.** Ask what happens when there have been many rounds. Let them run `huge-k`.
- **Doing every rotation.** The answer is right but it never finishes in time. Let them run `huge-k`.

## Prerequisites

- Grids as lists of rows, and their indices.
- The remainder operator.
