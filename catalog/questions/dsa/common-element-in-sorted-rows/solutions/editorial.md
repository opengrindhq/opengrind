## Look for each value in every row

The answer has to be in every row, but one row can't tell us what the others hold.

One thing helps. A value in every row is also in the first row. So take the first row's values one at a time, and look for each in all the other rows. The first value that no row lacks is the answer.

The picture below runs this on the fourth example, with rows numbered from 0. A row turns green when it has the value and red when it doesn't. One red row is enough to cross the value out.

<figure data-figure="each-value"></figure>

It is correct, because every value that could win gets checked until one does. But look at row 1: it is searched for 0, then searched again for 5.

At full size, the first row has 2,000 values and there are 99 other rows. Each search may read 2,000 numbers. That can reach nearly 400 million reads, for a grid that holds only 200,000 numbers. This is O(m × n²) time and O(1) space.

## Count rows per value

We keep rereading a row because each search asks about one value only. Turn the question round: read a row once, and let each number in it report that its value is here.

Keep a tally for each value: how many rows have it so far. A value is in every row exactly when its tally equals the number of rows. So one read of the grid settles every value.

For each row, go through its numbers:

1. If this row has already added to this value's tally, skip the number.
2. Otherwise add one to the tally.
3. If the tally now equals the number of rows, return the value.

If the whole grid is read and no tally gets there, return -1.

The picture below runs this on the same rows. Watch the second 5 in row 0. It is crossed out, and the tally of 5 doesn't move.

<figure data-figure="tallies"></figure>

The tallies live in a hash map, which finds the count for a value in one lookup. The values already met in the current row live in a set, a collection that holds each value once. The set starts empty for every row.

### Why the tally can be trusted

A row adds at most one to any tally. With `m` rows, a tally of `m` therefore needs all `m` rows, so the value we return is in every one. A value in every row gets one from each, so it can't be missed.

Skipping repeats is what makes this true. Take the rows `[5, 5, 6]` and `[6, 7, 8]`. Counting every copy brings 5 to 2, the number of rows, before the second row is read. It returns 5, but the answer is 6.

### Cost

Each of the `m × n` numbers is read at most once, with a few lookups that take constant time on average. That is O(m × n) time. If no two numbers are equal, each gets its own tally, so the space is O(m × n).

### Using less memory

This never uses the fact that the rows are sorted. If memory is tight, keep one position in each row, all starting at the left. Find the largest value among those positions, and move every other position forward until its value is at least that large. Repeat until all the values are equal, or until one row runs out.

No answer is stepped over. The row holding the largest value has nothing smaller left, so no smaller value can be in every row. The time stays O(m × n), since positions only move forward. The space drops to O(m).
