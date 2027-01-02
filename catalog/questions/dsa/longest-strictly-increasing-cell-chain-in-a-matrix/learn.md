## Pattern

Dynamic programming over cells in order of value, with one running best for each row and each column.

## Key insight

Going from the largest value down, every cell you could jump to is already finished. All you need from a row or column is its longest finished chain, one number.

## Questions that lead there

1. Show `question`. From the 2 at the right, which cells could you jump to?
2. Pick one cell. If you knew the longest chain from each cell it can jump to, what would its own be?
3. Can the search ever come back to a cell that is still waiting? Show `search`, then step through it.
4. In each step, what did the blue cell use from all the orange ones?
5. How many cells did it look at to get that one number? What does that cost with 100,000 cells in one row?
6. In what order could we visit the cells, so that every jump leads to a finished one?
7. In that order, what is the least we need to remember about a row? About a column?
8. Show `by-value`, then step through it. Stop at the second 4. Why isn't the first 4's length in the column's best yet?
9. When is it safe to put a group's lengths into the bests?

## Traps

- **Letting equal cells build on each other.** Ask whether a 2 can jump to a 2. Let them run `equal-row`: recording each length at once gives 3, not 2.
- **Jumping only to the next cell along.** Ask how far a jump may go. Let them run `mid-matrix`: with neighbours only, the longest walk is too short.
- **Using the row's best and forgetting the column's.** Let them run `example-1`, whose walk needs one jump along a row and one down a column.
- **Returning the last length worked out.** The smallest value needn't start the longest chain. Let them run `example-4`: the last length is 3, the answer 4.

## Prerequisites

- Sorting records by one field.
- Recursion that keeps its answers.
- Keeping a running maximum.
