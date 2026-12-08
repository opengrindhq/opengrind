## Sort, then take the numbers two at a time

Each round, Alice removes the smallest number left, and then Bob removes the smallest number left. If you sort the list first, those two picks are always the next two positions in order. The first position is Alice's, the second is Bob's.

So sort `nums`, then walk through it two positions at a time. For each pair, append Bob's number (the second of the pair) and then Alice's number (the first). The list `arr` comes out in exactly the order the question asks for.

The time is O(n log n) for the sort, and the space is O(n) for the sorted copy and the result. With at most 100 numbers, any approach is quick, but the sort keeps the logic plain.

Walk through `nums = [8, 1, 6, 3]` from the example. Sorted, it is `[1, 3, 6, 8]`:

| Round | Alice takes | Bob takes | Added to `arr` (Bob first) |
|---|---|---|---|
| 1 | 1 | 3 | 3, 1 |
| 2 | 6 | 8 | 8, 6 |

The result is `[3, 1, 8, 6]`.
