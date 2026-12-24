## Pattern

2D prefix sums: store the total from the grid's top-left corner to every cell once, then answer any rectangle with four lookups.

## Key insight

The total that ends at the rectangle's last cell holds the rectangle, a strip above it and a strip to its left. Both strips are stored totals too, so take them away. They share a corner, which has then been taken away twice, so add it back once.

## Questions that lead there

1. Show `question`. Which cells does the second call add, and are both corners included?
2. What is the plainest way to answer a call? Show `every-cell`, then step through it. Which cells were added for both queries?
3. What does that cost for 10,000 queries over a 200 by 200 grid?
4. The grid never changes. What could you work out once, when the object is made?
5. Suppose each entry holds the total of everything above and to the left of one place. How many entries is that, compared with one for every rectangle?
6. How would you get a new total from the ones already stored? Show `build`, then step through it. Why is the pink part taken away?
7. Why does `sums` have an extra row and an extra column of zeros?
8. For a rectangle in the middle of the grid, which stored total holds all of it? What else does that total hold?
9. Take away the strip above and the strip to the left. Which cells went twice? Show `four-parts` and step through the first query.
10. The second query starts in row 0. What do its two entries from the border hold, and what would you need without them? Step through the rest of `four-parts`.
11. What do building and one query cost now?

## Traps

- **Forgetting the shared corner.** Ask: "Which cells did you take away twice?" Let them run `square-corner-trap`.
- **Mixing up rows and columns.** Ask: "Which index runs down the grid, and which runs across?" Let them run `two-by-three-swap`.
- **Stopping one short.** `sums[row2][col2]` leaves out the last row and column of the rectangle. Ask: "Which entry includes the bottom-right cell?" Let them run `one-cell-grid`.

## Prerequisites

- Grids as lists of rows, and nested loops over them.
- Running totals over one list, and a range as one total minus another.
- Writing a class whose methods share a field.
