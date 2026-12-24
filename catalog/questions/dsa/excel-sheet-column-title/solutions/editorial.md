## Subtract one, then divide by 26

There are 26 letters, so dividing by 26 looks like the way to get them. It works for most columns and fails at `Z`, because letters have no zero.

The simplest way needs no division. Start at `A` and write each next name until you reach the column. That is correct, but the last column is number 2,147,483,647, so it can take about two billion names. We want to jump straight to the letters.

### Rows of one alphabet

Lay the columns out in rows of 26. Every name in a row has the same letters in front, and the last letter runs from `A` to `Z`. Row 0 has nothing in front, row 1 has `A`, and row 2 has `B`.

The first stage below shows the column numbers. Divide them by 26 and each `Z` gives the next row's number, because 26, 52 and 78 are exact multiples. The second stage takes one away from every cell.

<figure data-figure="sheet-rows"></figure>

**Count the columns before this one, which is `n - 1`, and dividing by 26 gives both answers.** The quotient is the row. The remainder is the place in the row, from 0 for `A` to 25 for `Z`, so it gives the last letter.

### The letters in front

The fronts go in the same order as the names themselves. Row 1 has the name of column 1 in front, row 2 the name of column 2, and row 52 the name of column 52. So the front is the same question again, with the row as the column number. Row 0 has no front, so we stop there.

The picture below finds the name of column 1354. Watch the two orange cells: the full rows on one line become the column on the next.

<figure data-figure="last-letter-first"></figure>

The last letter is found first, so the letters come out as B, Z, A. Turn them around at the end to get `AZB`. Column 28 shows why this matters: without the turn it gives `BA` instead of `AB`.

This is writing a number in base 26, with one change. The digits are `A` to `Z`, worth 1 to 26, and there is no digit for zero. Taking one away first moves them to 0 to 25, which is what a remainder can be.

### What goes wrong without it

The next picture runs the version that divides `n` itself. It gets the `B` right, then reaches column 52.

<figure data-figure="no-letter-for-zero"></figure>

Two things break at once: the remainder 0 has no letter, and the row is one too high. So turning 0 into `Z` is only half a fix. On column 26 that gives `AZ` instead of `Z`. Both the remainder and the row must come from `n - 1`.

### Cost

Each step divides the number by 26, so there are about log₂₆ n steps, one for each letter. That is O(log n) time, and O(log n) space for the letters. The largest column needs only seven.
