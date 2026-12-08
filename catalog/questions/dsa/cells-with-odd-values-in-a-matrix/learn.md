## Pattern

Each cell's result comes from two independent counts, one for its row and one for its column. Only the parity of each count matters.

## Key insight

A cell's value is its row count plus its column count. The sum is odd only when the two parities differ, so you can count odd rows and odd columns and skip the grid entirely.

## Questions that lead there

1. Pick one cell in a 3 by 3 grid. Which picks change it, and by how much?
2. If the picks were applied in a different order, would any cell end differently?
3. Can you write a cell's final value as one number plus another number?
4. When is a sum of two numbers odd?
5. How many rows and columns do you need to count, and how much work is that?

## Traps

- **Crossings counted twice.** Ask: "How many cells lie in both an odd row and an odd column?" Let them run `single-cross`.
- **Only one pairing counted.** Ask: "Can an even row ever give an odd cell?" Let them run `tall-thin`.
- **Repeated picks.** Ask: "What happens to a cell that is hit by the same pick twice?" Let them run `twice-same-pick`.

## Prerequisites

- Counting how many times each value appears in a list.
- Odd and even numbers, and what adding two of them does.
