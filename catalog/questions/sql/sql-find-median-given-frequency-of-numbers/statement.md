A ferry line keeps one row for each fare it charges. Each row of `ferry_tallies` gives a `fare_pence`, the fare in pence, and `riders`, how many riders paid that fare. Each fare appears in at most one row. Neither column is ever NULL. `riders` can be 0, and a row with 0 riders means nobody paid that fare.

Picture a list with one entry for every rider, where each entry is the fare that rider paid. A fare with 3 riders gives 3 entries. Sort the list from the lowest fare to the highest. If the list has an odd number of entries, its median is the middle entry. If it has an even number, the median is the average of the two middle entries.

Return the median fare of the whole list, in pence, rounded to one decimal place with ROUND(..., 1). If no rider is counted at all, because the riders add up to 0 or the table is empty, return no rows.

## Output

One column, `median_fare`, with one row holding the median. The result has a single row, so the order does not matter: the rows can come in any order.
