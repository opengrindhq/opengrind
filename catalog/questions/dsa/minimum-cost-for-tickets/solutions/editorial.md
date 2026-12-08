## Best cost for each day, looking back 1, 7 and 30 days

Think about the cheapest way to cover every travel day up to some day `i`. Whichever pass covers day `i` is bought on some day within the last 29 days, or on day `i` itself. The part of the year before that pass is already covered at its own best cost, which is already in a table.

So build the table one day at a time, from day 1 to the last travel day. A day with no travel needs nothing new, so it copies the day before. A travel day takes the cheapest of three options:

- the day before, plus a one-day pass;
- seven days back, plus a seven-day pass;
- thirty days back, plus a thirty-day pass.

Where a look-back goes before day 1, use the cost of day 0, which is 0.

Take the first example, `days = [2, 3, 5, 9, 10]` with costs 3, 11 and 20:

| Day | Travel | Best so far | Options (one-day, seven-day, thirty-day) |
|---|---|---|---|
| 1 | no | 0 | copies day 0 |
| 2 | yes | 3 | 0 + 3, 0 + 11, 0 + 20 |
| 3 | yes | 6 | 3 + 3, 0 + 11, 0 + 20 |
| 5 | yes | 9 | 6 + 3 (day 4 copies 6), 0 + 11, 0 + 20 |
| 9 | yes | 12 | 9 + 3, 3 + 11 (day 2), 0 + 20 |
| 10 | yes | 15 | 12 + 3, 6 + 11 (day 3), 0 + 20 |

The answer is the last row: 15.

Cost: the table has one entry for each day up to the last travel day, which is at most 365. Each day takes a fixed number of steps, so the time is O(n + D) for `n` travel days and last day `D`, and the space is O(D).
