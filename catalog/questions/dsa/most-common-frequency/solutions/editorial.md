## Count each value by scanning

For each distinct value, count its occurrences with a scan of the list. Collect those counts. Then, for each distinct count in increasing order, count how many collected counts equal it. Keep the count with the largest tally, and replace it only on a strictly bigger tally so the smallest count wins ties.

Because the values are at most 10, there are at most 10 distinct values, so rescanning the list for each one is fast. This is O(n × d) time, where d is the number of distinct values, and O(d) space.

## Count the counts

Use two counters. The first maps each value to how often it appears. The second maps each count to how many values have that count. Then scan the second counter in increasing order and keep the count with the largest tally. This is O(n) time and O(n) space.

Walkthrough on `[1, 1, 2, 2, 3]`:

| Value | Appears |
|---|---|
| 1 | 2 |
| 2 | 2 |
| 3 | 1 |

The second counter says count 2 belongs to two values and count 1 to one value. Count 2 has the largest tally, so the answer is 2.

In the scan approach the same numbers come out: the counts list is 2, 2, 1, and the count 2 appears twice.
