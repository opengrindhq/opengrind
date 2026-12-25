## Place each value in the first row without it

Splitting the list is easy: give every element its own row. The hard part is using as few rows as possible.

The simplest way is to search. Take the values in order. For each one, try the rows from the top and put it in the first row that doesn't hold it yet. If every row holds it, open a new row.

The picture below runs this on `[4, 4, 1, 1]`. A cross is a row that already holds the value.

<figure data-figure="search-rows"></figure>

This gives the fewest rows. A new row opens only when every row already holds the value, and copies of one value can never share a row.

The searching is slow, though. Each value may be compared with every element placed before it. With 200 equal values, that is 19,900 comparisons. The time is O(n²), and the rows take O(n) space.

### Why the newest row isn't enough

It is tempting to try only the newest row, and open another when that one holds the value. The picture below runs this on the same list. Watch the last 1.

<figure data-figure="last-row-only"></figure>

The last 1 fits in row 0, but this shortcut never looks there. It returns three rows where two are enough.

## Put each copy one row below the last one

Look back at the crosses in the first picture. Each one was a row holding an earlier copy of the same value. Those copies always fill the rows from the top, with no gaps: the first in row 0, the second in row 1.

So we don't need to search. If two copies of a value are placed, they are in rows 0 and 1, and the next copy goes in row 2. **The number of copies already placed is the row number.**

Keep that number for each value in a hash map, a table that finds a value's entry in one lookup. For each value in the list:

1. Read how many copies are placed, or 0 if there are none.
2. If there is no row with that number yet, open it.
3. Add the value to that row, and add one to its number.

The picture below runs this on the same list. No line of the grid has a cross now.

<figure data-figure="straight-to-row"></figure>

### Why it is correct

Each copy of a value gets a different row number, so no row repeats a value. Every element is placed once, so none is lost.

For the number of rows, the picture below stacks the copies of each value in one column.

<figure data-figure="most-copies"></figure>

A value with `c` copies needs at least `c` rows, because a row takes only one copy. We open exactly as many rows as the tallest column has copies. So no answer has fewer.

A row that is missing is always the very next one, so opening one row is enough. For any copy after the first, the one before it went into the row just above.

Don't drop the repeats and return one row of different values. On `[6, 6, 2, 1, 3, 4]` that loses the second 6, and every element must be used.

### Cost

Each value takes one lookup and one step to add it to a row, so the time is O(n) on average. The rows hold n elements and the map holds at most n entries, so the space is O(n).
