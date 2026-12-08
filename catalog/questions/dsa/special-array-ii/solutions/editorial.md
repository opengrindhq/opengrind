## Running count of bad neighbour pairs

A neighbouring pair is bad when both numbers have the same parity. A range is special exactly when it contains no bad pair. A pair is inside a range `[left, right]` when it ends at an index from `left + 1` to `right`.

Walk the array once and store, for each index `i`, how many bad pairs end at or before `i`. Call that `badSoFar[i]`. The bad pairs inside a range are the ones that end between `left + 1` and `right`, so their number is `badSoFar[right] - badSoFar[left]`.

So a query is special exactly when `badSoFar[right] == badSoFar[left]`. Each query costs two lookups, however long its range is.

Take `nums = [2, 5, 8, 3, 6, 6, 7]`. The pair `(6, 6)` at indices 4 and 5 is the only bad one. The stored counts are:

| Index | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|---|
| badSoFar | 0 | 0 | 0 | 0 | 0 | 1 | 1 |

The query `[4, 6]` has `1 - 0 = 1` bad pair, so it is not special. The query `[5, 6]` has `1 - 1 = 0`, so it is special.

Building the counts takes one pass: O(n) time. Each query takes O(1), so all queries take O(q). Storing the counts takes O(n) space.

The direct method checks every pair inside each range. That is O(n) per query, so O(n × q) overall. It is correct, but it is too slow when both the array and the query list are large.
