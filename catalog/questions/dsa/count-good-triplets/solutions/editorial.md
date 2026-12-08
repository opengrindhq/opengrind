## Check every triple in order

A triple is three positions `i < j < k`. There are at most about 160,000 of them when the list has 100 values, and each check is a couple of subtractions. So the direct approach is fast enough: try every triple, and count it when all three gaps are within their limits.

The loops go in order. For each `i`, look at every `j` after it. If the gap between `arr[i]` and `arr[j]` is already larger than `a`, no `k` can make the triple good, so skip to the next `j`. Otherwise, try every `k` after `j`, and count the triple when the gap between `arr[j]` and `arr[k]` is at most `b` and the gap between `arr[i]` and `arr[k]` is at most `c`.

Take `arr = [2, 4, 6, 8]` with `a = 2`, `b = 2`, `c = 4`. The pair `(i, j) = (0, 1)` passes the first gap, since `|2 - 4| = 2`. Its `k` values are 2 and 3. For `k = 2` the gaps are `|4 - 6| = 2` and `|2 - 6| = 4`, so the triple `(2, 4, 6)` counts. For `k = 3` the gap `|4 - 8| = 4` is over `b`, so it does not count. The pair `(i, j) = (0, 2)` fails the first gap, since `|2 - 6| = 4` is over `a`. The pair `(1, 2)` passes, and `k = 3` gives the triple `(4, 6, 8)`. The total is 2.

The time is O(n³), about 160,000 checks at the limit, and the space is O(1). The early skip on the first gap saves work, but it is not needed for correctness.
