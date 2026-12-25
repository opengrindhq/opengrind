## Check seen values per row and column

A grid has n rows and n columns, so there are 2n rows and columns to check. A row or column is complete when it holds every number from 1 to n. If even one is not complete, the answer is `false`.

### The slow way

Take the rule word for word. For each row, look for 1, then for 2, and so on up to n. Then do the same for each column.

Looking for one number can read all n cells of a row. There are n numbers to look for, in 2n rows and columns. That is at most 2 × n × n × n reads, or O(n³) time. For n = 100 it can reach 2 million reads. The waste is plain: each search reads the same row again.

### Look for a repeat instead

A row has n cells, and every value in it is between 1 and n. If no value repeats, the row holds n different numbers. Only n numbers are allowed, so it holds all of them.

The other way round works too. If one number appears twice, at most n - 1 different numbers fit in the row. At least one must be missing.

So "is every number here?" is the same question as "does any number repeat?". That one takes a single read of the row. Keep a set of the numbers seen so far, and ask it about each new number.

Columns work the same way. Row `i` and column `i` can share a loop, each with a set of its own. In that loop, `matrix[i][j]` walks along the row and `matrix[j][i]` walks down the column.

The picture below runs this on the second example. Watch column 1 in the last step: it reads a 3 that its set already has.

<figure data-figure="seen"></figure>

One repeat is enough to return `false` at once. To return `true`, every row and column has to be read to the end, as in the first example below.

<figure data-figure="complete"></figure>

### Why it never misses

Every row `i` and every column `i` gets its own turn, with two empty sets. Two equal numbers in one row go to the same set, so the later one finds the earlier one there. A number is only found in a set when that same row or column showed it before. So a complete grid is never refused.

### Traps

- **Comparing totals.** A complete row of four adds to 1 + 2 + 3 + 4 = 10. So does 2 + 2 + 3 + 3. The picture below runs this wrong idea on the test `sums-match-values-wrong`.

<figure data-figure="totals"></figure>

- **Checking only the rows.** On `col-duplicates-trap`, every row is 1, 2, 3, 4. Every row is complete, but column 0 is four 1s.
- **Checking a diagonal too.** On `repeated-diagonal-trap`, the diagonal holds 1 twice. The rows and columns are complete, so the answer is `true`.
- **Sharing one set.** Say one set serves both, and the row's number is added before the column's is looked up. Row 0 and column 0 start on the same cell, so that number clashes with itself. Even the 1 by 1 grid in `single-element-valid` fails.

### Cost

Each pass of the inner loop reads two cells and asks two sets, in constant time. There are n × n passes, so the time is O(n²). The two sets hold at most n numbers each and start again for each `i`, so the extra space is O(n).
