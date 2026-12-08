## Scan each query

For one query, Kadane's scan answers it in one pass: keep the best sum of a subarray ending at the current value, and the best sum seen so far. Doing that for every query costs up to N steps each, so 100,000 queries over 100,000 values is about 10 billion steps: O(N * Q) time, O(1) space. It is correct, but far too slow.

## Merge summaries in a tree

Describe a stretch of values by four numbers: its total, its best prefix, its best suffix, and its best subarray. Two neighbouring stretches combine into one using only the four numbers from each side. Any subarray in the union either lies inside one side, or crosses the join. A crossing subarray is a suffix of the left side plus a prefix of the right side, so its best value is the left's best suffix plus the right's best prefix.

Build a segment tree over the array, where each node holds the summary of its stretch. A query takes the O(log N) nodes that cover its range, merges them from left to right, and reads the best value. Building costs O(N) and each query O(log N): O(N + Q log N) time, O(N) space.

## Walkthrough

Take `arr = [2, -5, 6, -1, 3]` and the query `[0, 4]`. The right side `[6, -1, 3]` has total 8, best prefix 8, best suffix 8 and best 8. The left side `[2, -5]` has total -3, best prefix 2, best suffix -3 and best 2. Merging gives best = max(2, 8, -3 + 8) = 8, which is the answer.
