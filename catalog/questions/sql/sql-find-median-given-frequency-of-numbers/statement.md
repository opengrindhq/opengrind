A ferry line keeps one row of `ferry_tallies` for each fare. `tally_id` identifies the row. `fare_pence` is the fare in whole pence, and no fare appears twice. `riders` is how many riders paid it, and it can be 0. No column is ever NULL.

Picture a list with one entry for every rider: the fare that rider paid. A fare with 3 riders gives 3 entries. Sort the list from the lowest fare to the highest. The median is the middle entry. When the number of entries is even, it is the average of the two middle entries.

Return the median fare, rounded with `ROUND(..., 1)`. If there are no riders at all, because every `riders` is 0 or the table is empty, return no rows.

## Output

One column, `median_fare`, in one row, or no rows when there are no riders.
