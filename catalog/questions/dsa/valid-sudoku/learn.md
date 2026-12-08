## Pattern

Group the items by the units they belong to, then check each group for repeats.

## Key insight

Every filled cell belongs to three units: a row, a column and a box. A digit is only a problem if it is already in one of those units, so remembering the digits per unit answers the question in one pass.

## Questions that lead there

1. How many rules are there, and which units does each one cover?
2. A cell is in one row, one column and one box. What do you need to check before you add its digit?
3. How do you find the box of a cell from its row and column?
4. What should happen to the empty cells?

## Traps

- **Forgetting the boxes.** Ask: "Do the two 3s in this board share a row or a column?" Let them run `box-only-trap`.
- **Counting empty cells.** Ask whether two empty cells break any rule. Let them run `two-blanks-trap`.
- **Two boxes sharing one set.** Ask how the box number changes from one box to the next. Let them run `box-index-collision`.

## Prerequisites

- Nested loops over a grid.
- Integer division to find which block a cell is in.
- Using a set to check whether a value has been seen.
