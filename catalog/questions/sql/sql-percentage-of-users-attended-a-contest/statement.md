A bakery runs baking contests, and each contest has a number. The table `bakers` has one row for each baker, including bakers who never entered a contest.

Each row of `contest_entries` says that the baker `baker_id` entered the contest `contest_id`. The same baker can have several rows for one contest, and still counts as one entrant. Every `baker_id` in `contest_entries` is in `bakers`, and neither table has NULL values.

For each contest with at least one entry, find the percentage of all bakers who entered it: the number of different bakers who entered, divided by the number of rows in `bakers`, times 100. Round it to two decimals, with halves rounded away from zero.

## Output

Two columns: `contest_id` and `percentage`. One row for each contest that has an entry, ordered by `percentage` from highest to lowest. Contests with the same percentage are ordered by `contest_id` from lowest to highest.
