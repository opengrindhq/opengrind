## Pattern

Settle the most valuable choice first, then make each remaining choice on its own.

## Key insight

The first column is worth more than every other column together, so it decides how the rows are flipped. Once every row starts with 1, each later column can be flipped or left alone without changing any other column. Each one takes the side with more ones.

## Questions that lead there

1. How many flip combinations are there for a 20 by 20 grid? Could you check them all?
2. Which column is worth the most in the final score? Why?
3. Which rows should you flip so that column is as valuable as possible?
4. After that, does flipping one later column change what another later column is worth?
5. So for each later column, what is the best choice? Count its ones.

## Traps

- **Flipping the rows and stopping.** Ask: "Could a column with more zeros than ones still gain from a flip?" Let them run `column-trap`.
- **Rounding the half down.** Ask: "With three rows, is one 1 more or less than half?" Let them run `half-column-trap`.
- **Forgetting place values.** Ask: "Which column does a 1 in the second position count for?" Let them run `one-long-row`.

## Prerequisites

- Reading binary numbers, with the leftmost digit worth the most.
- Counting ones in a column.
