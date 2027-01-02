## Pattern

Split the grid into independent groups, then carry the cheapest total for each remainder from group to group.

## Key insight

Cells that mirror each other are set together. After any number of groups, only the number of 1s modulo 4 matters for what comes next, so four running totals are enough.

## Questions that lead there

1. Show `question`. Pick the top left cell. Which other cells must end up equal to it?
2. Which cells have fewer mirrors than that? Show `groups`, then step through it.
3. What does it cost to make a group all 0s? And all 1s?
4. Forget the count of 1s for a moment. How would you pick each group's value?
5. With the count rule back, how would you find the answer with no cleverness at all? Show `tries`, then step through it.
6. How many grids is that when there are 50,000 groups?
7. In `tries`, why do the two green boxes need the same number of flips from there on?
8. So what is the least you must remember about the groups already set?
9. How does setting a group to all 1s change that? Does a group of four change it?
10. Show `remainders`, then step through it. Why can box 2 feed box 0?
11. Which box of the last row is the answer, and why not the cheapest one?

## Traps

- **Taking the cheaper value for every group.** Ask how many 1s the grid then holds. Let them run `single-one`.
- **Counting a middle cell twice.** A cell in a middle row or column is its own mirror there. Ask how many cells `[[1, 0, 1]]` has in each group. Let them run `example-3`.
- **Fixing the count at the end.** Flipping leftover 1s off one by one breaks the mirrors. It can also cost too much: with 0s on a tie it pays 5 on `example-4`, where 3 is enough.
- **Clearing everything to 0.** It is always allowed, but not always cheapest. Let them run `all-ones-2x2`.

## Prerequisites

- Indexes in a grid, and the mirror of an index: `m - 1 - i`.
- Remainders, and how adding to a number changes its remainder.
- Keeping a running minimum.
