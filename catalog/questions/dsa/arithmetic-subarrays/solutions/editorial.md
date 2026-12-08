## Sort each query's values

The order of the values in the range doesn't matter, so put them in order first. Once they are in order, a progression has the same gap between every pair of neighbours. The first gap is the one to compare against, and it has to match every other gap.

For each query:

1. Copy the values from `l[i]` through `r[i]`.
2. Put the copy in order.
3. Take the gap between the first two values.
4. Check that every later neighbouring gap equals it.

A range of two values always passes, since it has only one gap.

The cost is O(m × k log k) time for m queries over ranges of length k, and O(k) space for each copy. With at most 500 values and 500 queries, that is a few million steps at most, so a fresh sort per query is fast enough. The limits are small here, and a plain approach is the right one.

Walk through `[3, 1, 2, 8]` with the queries (0, 2) and (1, 3).

- Query (0, 2) holds 3, 1, 2. In order, that is 1, 2, 3. The gaps are 1 and 1, so the answer is true.
- Query (1, 3) holds 1, 2, 8. In order, that is 1, 2, 8. The gaps are 1 and 6, so the answer is false.

The answer is `[true, false]`.
