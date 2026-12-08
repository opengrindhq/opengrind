## Try every move, recursively

Look at the last letters of the two words. If they match, drop both and solve the rest. If not, one of three moves fixes the end: add a letter, remove a letter, or swap one. Try all three, keep the cheapest, and recurse on what each one leaves behind. This is correct, but the same pairs of prefixes come back again and again, so the work grows exponentially. It is hopeless once the words are a few dozen letters long.

## Fill a table of prefixes

Each pair of prefixes (one from each word) has one answer. Make a table with a row for each prefix of `word1` and a column for each prefix of `word2`. Fill each cell from the cells above, to its left, and above-left. If the two letters match, copy the above-left cell. Otherwise, add one to the cheapest of the three. The answer is the bottom-right cell. This is O(n · m) time and space.

## Keep two rows

A cell reads only the row above it and the cell to its left, so the older rows are never needed again. Keep two rows, and build each new one from the last. The columns can follow the shorter word, which keeps the space at O(min(n, m)). The time is still O(n · m).

Walk through `flaw` against `lawn`. Rows are prefixes of `flaw`, columns are prefixes of `lawn`:

| | "" | l | la | law | lawn |
|---|---|---|---|---|---|
| "" | 0 | 1 | 2 | 3 | 4 |
| f | 1 | 1 | 2 | 3 | 4 |
| fl | 2 | 1 | 2 | 3 | 4 |
| fla | 3 | 2 | 1 | 2 | 3 |
| flaw | 4 | 3 | 2 | 1 | **2** |

The bottom-right cell is 2: drop the f, then add the n.
