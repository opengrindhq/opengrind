## Check each building from the left

For each query, walk the buildings from left to right and stop at the first `j` that both people can stand in. Each of them stands in `j` already, or can step into it from the left. Stepping into `j` means `j` is to the right of their own building and taller than it.

This is correct and simple, but a query may scan every building. With 50,000 buildings and 50,000 queries that is O(n × q) time, which is far too slow.

## Sweep from the right with a stack of taller buildings

First settle the easy queries. Swap the pair if needed so that `a ≤ b`; who is Alice and who is Bob no longer matters. If `a = b`, or if building `a` is shorter than building `b`, the answer is `b`. Otherwise both must reach a building to the right of `b` that is taller than building `a`, and the answer is the leftmost such building.

Answer the hard queries with one sweep from the right. Keep a stack of the buildings that are taller than every building between them and the sweep position. Reading the stack from the top, indexes grow and heights grow. The leftmost building taller than a bar is the topmost stack entry that is taller than the bar, and a binary search finds it.

Take `[5, 6, 6, 2, 8]` with the query `[3, 0]`. In order, the pair is buildings 0 and 3, with heights 5 and 2. Building 0 is taller, so the bar is 5. When the sweep reaches building 3, the stack holds only building 4 (height 8), which is taller than 5, so the answer is 4.

The time is O((n + q) log n) and the space is O(n + q).
