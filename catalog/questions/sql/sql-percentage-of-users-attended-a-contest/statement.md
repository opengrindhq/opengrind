A bakery runs a baking contest every month, and each contest has a number. The table `bakers` has one row for each baker, with `baker_id` and `baker_name`. Every baker is a row there, whether or not they ever entered a contest.

The table `contest_entries` has one row each time a baker entered a contest. `baker_id` is the baker and `contest_id` is the contest. A baker can appear more than once for the same contest, and those repeat rows do not make extra entrants. Every `baker_id` in `contest_entries` is a row of `bakers`. Neither table has NULL values.

For each contest that has at least one row in `contest_entries`, work out the percentage of all bakers who entered it. Take the number of different bakers who entered that contest, divide it by the number of rows in `bakers`, and multiply by 100. Round the percentage to two decimals, with halves rounded away from zero. Contests with no entries are not reported.

## Output

Two columns: `contest_id` and `percentage`. One row for each reported contest, ordered by `percentage` from highest to lowest. When two contests have the same percentage, the contest with the lower `contest_id` comes first. Each contest appears once.
