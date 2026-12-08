## Rescan the equal values

Run a breadth-first search from index 0. Each step of the search finds every index one jump away: the neighbours `i - 1` and `i + 1`, and every index holding the same value as `i`. Keep a list of indices for each value, and queue the ones not yet seen.

This is correct, and it finds the fewest jumps, because every move costs one jump. But each time an index is expanded it scans its whole value group, including members already seen. If many indices share a value, that scan repeats again and again. With 50,000 equal values the work is O(n²). The space is O(n).

## Breadth-first search that spends each value once

The trick is that the first index to use a value already reaches every index with that value in the fewest jumps. Any later index with the same value can only reach the same group one jump later, which is no better. So once a value group has been used, it can be removed.

Search one level of jumps at a time. When you expand an index, queue its neighbours, then take its whole value group out of the table, and queue the members not yet seen. Each index is queued once and each group is scanned once, so the time is O(n). The space is O(n) for the table and the seen marks.

On the first example, `arr = [6, 1, 9, 6, 2, 9, 6, 4]`, the search goes like this:

| Level | Expanded | New indices queued |
|---|---|---|
| 0 | index 0 (value 6) | 1 (step), 3 and 6 (value group of 6) |
| 1 | index 1, then 3, 6 | 2 and 4 (from index 1 and 3's steps), 5 and 7 |

The last index, 7, is reached at level 2. So the answer is 2 jumps, through index 6.
