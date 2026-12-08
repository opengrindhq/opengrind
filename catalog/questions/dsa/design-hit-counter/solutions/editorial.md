## Keep every hit and count on each query

Store each timestamp. On a query, go through them all and count the ones inside the window. A hit at `t` counts for a query at `q` when `q - 300 < t <= q`. This is correct and simple, but every query scans everything stored, so the cost grows with the number of hits.

## Keep the hits in order and drop the expired ones

Timestamps only grow, so the hits are already sorted by arrival. A hit that has left the window at one query will still be outside it at every later query. That means the expired hits always sit at the front of the list. Keep the hits in a line in arrival order. A query first removes hits from the front while they are too old, then returns how many remain. Each hit is removed at most once, so the work over all calls is small.

On the first example, the hits at 1, 2 and 3 are stored. A query at 4 finds nothing expired and returns 3. A hit at 300 is added. A query at 301 removes the hit at 1, since `1 <= 301 - 300`, then returns 3.

The first approach costs O(h) per query. The second costs O(1) amortized per call and O(h) space, where h is the number of stored hits.
