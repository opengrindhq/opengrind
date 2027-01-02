## Read the list once for each value

The same value can sit anywhere in the list, and its positions can be far apart. We don't know in advance which values repeat.

The simplest way is to take one value at a time. First list the different values, smallest first. Then, for each one, read the whole list and note every position that holds it. Two or more positions make a row.

The picture below does this on the fourth example, `[5, -2, 5, 0, -2, 5]`. Each step takes one value and fills one row of the grid, a comparison for every number.

<figure data-figure="scan"></figure>

It is correct, because every value is compared with every position. The rows also come out in the right order, because the values were sorted first.

But look at the finished grid. It took 18 comparisons, and only 6 of them matched. When all 100,000 numbers differ, that becomes 10 billion comparisons. The time is O(n²) in the worst case. The space is O(n), for the different values and the rows.

## Group positions by value

Each column of that grid has one green cell, because a position holds exactly one number. So we never need to ask "where is 5?". The number at a position already says which value's list the position belongs to.

We need a place to find a value's list straight away. A hash map does that: it stores each value as a key, and looking up a key takes about the same time however many keys there are. Here the key is a number from the list, and it leads to that number's positions.

The picture below makes one pass over the same example. Watch the grid: each step fills one cell, and the other cells in its column stay blank.

<figure data-figure="collect"></figure>

Six numbers took six steps. Now every list is complete, and it is time to write the rows.

The map keeps its values in the order they were first seen, which here is 5, -2, 0. The task wants the smallest value first. So we sort the values, then visit them in that order. A value with one position gets no row.

<figure data-figure="rows"></figure>

The C++ and Java code use a map that keeps its keys in order, so there is no separate sort. Each lookup in it costs O(log n) instead.

### Why it's correct

Every position is added to exactly one list, the list of the value it holds. So no position is lost and none is in the wrong row. The pass goes from left to right, so each list is already in increasing order and needs no sorting.

Two mistakes are easy to make:

- **Returning the rows in map order.** On `[6, 2, 6, 2, 9, 9]` the row for 6 would come before the row for 2.
- **Starting a list only when a value comes back.** By then its first position is gone. On `[2, 2]` the row would be `[2, 1]` instead of `[2, 0, 1]`. Keep every position, and drop the single ones at the end.

### Cost

The pass handles each number once. Sorting the different values takes O(n log n) when most of them differ, and that is the largest part. So the time is O(n log n). The map holds one entry per position, so the space is O(n).
