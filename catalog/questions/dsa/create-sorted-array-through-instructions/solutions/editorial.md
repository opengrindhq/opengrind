## Count by value with a Fenwick tree

Each insert costs the smaller of two counts. `low` is how many numbers already in the container are strictly smaller than the new one, and `high` is how many are strictly larger. Keep a table with one slot per value up to the largest value, holding how many times that value has been inserted. Read `low` as the count up to one less than the new value. Read the count up to and including the new value, and take `high` as the numbers inserted so far minus that count. Pay the smaller of `low` and `high`, then add one to the new value's slot.

Why it is correct: the cost of an insert depends only on those two counts, and the table gives them exactly. Equal numbers fall in the up-to-and-including count, so they are never counted as low, and they are excluded from high too.

The table is a Fenwick tree (a binary indexed tree). A prefix count and a single-slot update each touch about `log m` entries, where `m` is the largest value.

Time: `O(n log m)`. Space: `O(m)`. The raw total can pass `10^9 + 7`, so reduce it modulo only at the end.

Walkthrough on Example 1, instructions `[4, 1, 3, 3, 2]`, expected output 3:

| Insert | Container before | low | high | Cost | Total |
|---|---|---|---|---|---|
| 4 | empty | 0 | 0 | 0 | 0 |
| 1 | 4 | 0 | 1 | 0 | 0 |
| 3 | 1, 4 | 1 | 1 | 1 | 1 |
| 3 | 1, 3, 4 | 1 | 1 | 1 | 2 |
| 2 | 1, 3, 3, 4 | 1 | 3 | 1 | 3 |

The total is 3, which matches the expected output.
