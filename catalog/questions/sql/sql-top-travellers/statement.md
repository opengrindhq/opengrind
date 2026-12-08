A transport card scheme keeps two tables. Each row of `pass_holders` is one pass holder, identified by `holder_id`. `holder_name` is the name printed on the pass. Two holders can have the same `holder_name`, and they are still different people. `holder_name` is never NULL.

Each row of `journeys` is one journey. `holder_id` says who travelled, and `km` is the distance of that journey in kilometres. `km` is never NULL. A holder can have many journeys or none at all.

For every pass holder, give the total distance of all their journeys. A holder with no journeys has a total of 0, and must still appear. Do not round the totals.

Sort the rows by total, highest first. Where two holders have the same total, put them in ascending order of `holder_name`, using ordinary text order.

## Output

Two columns: `holder_name`, `total_km`. One row for each pass holder, in descending order of `total_km`, and then ascending order of `holder_name` where totals are equal.
