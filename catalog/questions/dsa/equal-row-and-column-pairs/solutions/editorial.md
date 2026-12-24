## Compare every row with every column

A row can match any column, not only the one with its own number. So nothing tells us where to look.

The simplest way is to try every pair. Put row `r` beside column `c` and compare them number by number. Stop at the first difference. If there is none, count the pair.

The picture below walks the fourth example. The grid on the right has a cell for every pair, and each step settles one of them.

<figure data-figure="compare"></figure>

Look at row 0 and column 1. They hold the same numbers, but in a different order, so the pair is crossed out.

It is correct, because no pair is skipped. Many pairs stop early, but we can't rely on that. In a grid where every number is the same, every comparison runs to the end.

There are `n × n` pairs, with up to `n` comparisons each. That is O(n³) time, or 8 million comparisons at `n = 200`. It needs O(1) space.

That passes at these limits, but it repeats work. Rows 1 and 2 are equal, yet each column is compared with both of them.

## Count the rows, then look up each column

A column doesn't need to meet the rows one by one. It only needs to know how many rows read exactly like it.

So count the rows first. Turn each row into a key: the whole row, in order, used as one value. Keep a table from each key to the number of rows that have it.

Then take each column, top to bottom, and make its key the same way. Look it up:

1. If the table has the key, add its count. Every one of those rows makes a pair with this column.
2. If it doesn't, no row matches this column, so add 0.

The picture below runs this on the same grid. The first three steps count the rows, and the last three look up the columns.

<figure data-figure="lookup"></figure>

Checking every pair took nine comparisons of a row with a column. Here three lookups settle all nine pairs. A table that finds a value by its key like this is called a hash map.

### Why it is correct

Two lines get the same key exactly when they hold the same numbers in the same order. So the count under a column's key is the number of rows equal to that column. Adding it up over all columns counts each equal pair once.

### Traps in the key

The key must keep the order. If we sort each line first, row 0 above gets the same key as column 1, and the answer becomes 3 instead of 2.

It must also hold every number. A key made from only the first and last number treats row 0 and column 2 as equal, and gives 3 again.

In some languages the key has to be text. Then put a separator between the numbers. Without one, the row 1, 11 and the column 11, 1 both become 111.

### Cost

There are `n` rows and `n` columns, each with `n` numbers to read. So this takes O(n²) time. The table can hold every row, so it takes O(n²) space.

The C++ code uses a sorted map, because C++ has no built-in hash for a list of numbers. Each lookup there compares about log n keys, so its time is O(n² log n).
