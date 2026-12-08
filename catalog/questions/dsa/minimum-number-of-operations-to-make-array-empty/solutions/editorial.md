## Recount the array for every value

For each distinct value, scan the whole array to count its copies. Apply the rule to each count: a count of one makes the answer -1, and any other count `c` costs moves for its copies as described below. This is correct, but every value triggers a fresh scan of the array: O(n * d) time, where `d` is the number of distinct values, and O(n) space.

## Sort, then count runs

Sort the values so copies of each value sit side by side. Walk through the runs, and treat each run's length as that value's count. The sort makes this O(n log n) time and O(n) space.

## Count each value once

Build a table from each value to its count in one pass. A move removes at most three copies, so a count of `c` needs at least `ceil(c / 3)` moves. That bound is reached by using as many triples as possible. A remainder of two adds one pair. A remainder of one is fixed by turning one triple into two pairs (4 copies = two pairs), which still costs one extra move. A count of one can't be reached by any mix of moves, so the answer is -1.

Values don't affect each other, so the total is the sum over all values.

On the first example, `nums = [6, 1, 6, 6, 6, 1, 8, 8]`:

| Value | Copies | How it's removed | Moves |
|---|---|---|---|
| 6 | 4 | two pairs | 2 |
| 1 | 2 | one pair | 1 |
| 8 | 2 | one pair | 1 |

The total is 4. The table takes O(n) time and O(n) space.
