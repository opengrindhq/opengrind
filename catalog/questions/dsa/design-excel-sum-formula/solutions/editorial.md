## Work out every formula from scratch on each read

Keep each cell as a number, or as the list of cells its formula names. get and sum work out a value by adding up the cells they name, and any of those cells that holds a formula is worked out the same way. Nothing is saved between reads. This is correct, and it is the obvious first design. But a formula that names the cell above it three times triples the work at each row. Twenty-five rows of that is 3 to the power 25 steps for one read, far too many.

## Keep formulas as named cells, work each cell out once per read (optimal)

Each cell is either a number or a formula. A formula is stored as the list of cells it names, with one entry for each time a cell is named, so that a repeated cell is added repeatedly. A read works out a value by adding up the named cells, and it keeps a memo of the values it has already worked out during that read. A set removes the formula from its cell, so nothing else is left behind.

A sum stores its formula, then reads the cell the same way. Because the memo only lasts for one read, no change can be missed: every read sees the cells as they are at that moment.

Walking the first example, `A1 = 2`, `B1 = 3`:

| Call | What C3 holds | Returns |
|---|---|---|
| sum C3 over A1, A1:B1 | A1, then A1 and B1 | 7 |
| get C3 | (same) | 7 |
| set A1 to 10 | (same) | |
| get C3 | (same) | 23 |

Each read visits every cell at most once, so it costs O(H * W) with H at most 26 and W at most 26. The space is O(H * W) for the cells.
