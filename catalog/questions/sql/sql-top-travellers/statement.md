A transport card scheme keeps two tables. Each row of `pass_holders` is one person with a travel pass. `holder_id` is different for every person, but two people can have the same `holder_name`.

Each row of `journeys` is one journey. `holder_id` says which pass holder made it, and `km` is its distance in kilometres. A person can have many journeys or none. No column is ever NULL.

For each pass holder, give the total distance of all their journeys. A person with no journeys still gets a row, with a total of 0. Do not round the totals.

## Output

Two columns: `holder_name`, `total_km`. One row for each pass holder, highest `total_km` first. Where totals are equal, sort by `holder_name` in ascending text order.
