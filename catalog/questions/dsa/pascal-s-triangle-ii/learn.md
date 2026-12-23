## Pattern

A row built from the row above, then the same row built from its own first entry.

## Key insight

A row needs only the row above it, so one row updated from the right is enough. Better still, each entry follows from the one before it: multiply by the steps left to pick, then divide by the position.

## Questions that lead there

1. Show `question`. How is the 6 in row 4 made?
2. How would you get row 4 with no cleverness at all? Show `every-row`, then step through it.
3. Which rows does row 4 read? What does that say about the grey ones?
4. Say you keep a single row and update it from left to right. What will entry 2 read on its left? Show `from-left`, then step through it.
5. Which direction leaves the left neighbour untouched until it has been read? Show `from-right`, then step through it.
6. Walk from the top down to an entry, each step straight down or one to the right. How many routes reach it, and why does that match the triangle?
7. For entry 1 of row 4, how many of the four steps go right? And for entry 2?
8. Show `pairs-twice` up to the full grid. After picking one right step, how many are left to pick? Why is each pair there twice? Then show the repeats crossed out.
9. So how do you get entry `k` from entry `k - 1`? Show `across`, then step through it.
10. Why must the multiplication come before the division?

## Traps

- **Updating left to right.** Ask: "When you update an entry, has the one on its left already changed?" Let them run `row-six`.
- **Building the wrong row.** Ask how many rows there are down to row seven, counting from zero. Let them run `row-seven`.
- **Overflowing before the division.** Ask how large the product gets in the last row, not only the entries. Let them run `row-thirty-three`.
- **Dividing first.** Ask for 2 ÷ 3 as an integer, then for entry 3 of row 4. Let them run `example-1`.

## Prerequisites

- Lists, and building a list in a loop.
- Integer division, and when it is exact.
