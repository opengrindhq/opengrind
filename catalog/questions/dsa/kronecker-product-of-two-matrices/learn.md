## Pattern

Build a large grid out of equal blocks: work out where each block starts, then fill it.

## Key insight

The block for `a[i][j]` has `i` blocks above it and `j` blocks to its left. Each is `p` rows tall and `q` columns wide, like `b`. So the block starts at row `i × p`, column `j × q`, and inside it every product sits in the same place as its value in `b`.

## Questions that lead there

1. Show `question`. Which numbers of `c` come from the entry 3 of `a`? What was done to get them?
2. How big is one block? How many blocks are there, and how are they laid out?
3. So how many rows and columns does `c` have?
4. How many cells is that in all? Can any method do less work than one multiplication for each?
5. Take the entry 2. How many blocks are to the left of its block, and how wide is each? At which column does it start?
6. Take the entry 3. How many blocks are above its block, and how tall is each? At which row does it start?
7. Show `blocks`, then step through it. Where does the orange 9 go in each block?
8. Say the rule for any entry `a[i][j]`. At which row and column does its block start?
9. From there, where does the product with `b[k][l]` go?
10. Why do two blocks never overlap, and why is no cell left empty?
11. What if you use the number of rows of `b` in both directions? Show `across-by-rows`, then step through it. Why does a square `b` hide this?
12. What does it cost, in time and in space?

## Traps

- **Spacing the columns by the number of rows of b.** Ask: "How wide is one block?" Let them run `non-square-trap`.
- **Swapping a and b.** The blocks then follow the entries of b. Ask: "Which grid decides where a block goes?" Let them run `example-1`.
- **Swapping the size of c.** It has n × p rows and m × q columns. Ask: "How many rows of blocks are there, and how tall is each?" Let them run `column-first`.

## Prerequisites

- Grids as lists of rows, read and written by row and column.
- Loops inside loops.
