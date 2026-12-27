## Cheapest toll for each city at each minute

Two things matter on this trip, and they pull apart. A fast way may pass through dear cities. A cheap way may take too long.

The simplest method tries every trip that fits in `max_time` and keeps the cheapest. It is correct, but trips multiply at every city. With 1,000 minutes there are far too many to follow.

### Why the fastest way is not enough

A shortest-path search is tempting: find the fastest way to each city, then add up its tolls. The picture below does that on the test `trap-fastest-route`. Watch what happens to the second way into the last city.

<figure data-figure="fastest-only"></figure>

The slower trip was in time and cost 3. It was thrown away because the search kept one arrival for each city, the earliest.

Keeping only the cheapest arrival fails too. A cheap trip may reach a city so late that no time is left to go on.

### Keep one total for each minute

What can happen next depends on two things: the city you are in, and the minute it is. **If two trips reach the same city at the same minute, only the cheaper one matters.** Both can take the same roads from there, and pay the same tolls. If they arrive at different minutes, keep both.

So make a table with a row for each minute and a column for each city. A cell holds the least tolls paid to be in that city at exactly that minute. Start with city `0` at minute `0`, holding its own toll.

Then go down the rows. From each filled cell, drive every road out of that city. A road of `t` minutes leads `t` rows down, to the next city's column. Add that city's toll, and keep the total if the cell is empty or holds more. Skip a road that would arrive after `max_time`.

The picture below fills the table for the fourth example, one step for each total written. Watch city 3, which ends up with two totals.

<figure data-figure="table"></figure>

The answer is the smallest total in the last city's column. Any row counts, because arriving early is fine. If the column is empty, return `-1`.

This is dynamic programming: each cell is worked out from cells that are already final.

### Why it's correct

Every road takes at least one minute, so it always leads to a lower row. By the time we read a row, every trip into it has been written. Its totals are final.

Driving back and forth needs no special care. It only moves down the table, so it can't go on forever.

The near-miss is one total for each city, the cheapest. On `example-4` it keeps 3 for city 3 and drops the 7. The 3 arrives at minute 5 and can't go on, so that code returns `-1`. The answer is 13.

### Cost

Write `n` for the cities and `m` for the roads. Each minute looks at every city once, and at every road at most twice, once from each end. That is O(max_time · (n + m)) time, about 3 million steps at the limits. The table takes O(max_time · n) space.
