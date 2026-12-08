## Compare each index with its neighbours

An index is a local minimum when its value is strictly less than every neighbour it has, and a local maximum when it is strictly greater than every one. An inner index has two neighbours. A corner has one. So each index needs only a couple of comparisons, and none of them depends on indices further away.

Walk the array once. At index `i`, gather the neighbours that exist, at `i - 1` and `i + 1` when they are in range. If `arr[i]` is less than all of them, add `i` to the minima. If it is greater than all of them, add `i` to the maxima. At the end, put `-1` into any row that is still empty.

On the array `[4, 1, 3, 2, 5]`:

| Index | Value | Neighbours | Result |
|---|---|---|---|
| 0 | 4 | 1 | maximum |
| 1 | 1 | 4, 3 | minimum |
| 2 | 3 | 1, 2 | maximum |
| 3 | 2 | 3, 5 | minimum |
| 4 | 5 | 2 | maximum |

The minima are `[1, 3]` and the maxima are `[0, 2, 4]`, so the answer is `[[1, 3], [0, 2, 4]]`.

Each index does a constant amount of work, so the time is O(n). The extra space is constant, apart from the output lists. Ties matter: when a neighbour equals `arr[i]`, the strict test fails, so equal neighbours disqualify an index.
