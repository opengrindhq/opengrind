An allotment society keeps one row for each plot in `allotment_plots`. `rain_mm` is the rain the plot received over the season, in whole millimetres. `sun_hours` is the sunshine the plot got over the season, in whole hours. Neither column is ever NULL. Values can repeat inside one column, and the same value can appear in both columns.

Take the `rain_mm` values alone and sort them from smallest to largest. Take the `sun_hours` values alone and sort them from largest to smallest. Each column is sorted on its own, so the two lists do not have to come from the same plot. Every value is kept, repeats included, so a value that occurs three times appears three times in its list.

For each slot k, from 1 up to the number of plots, report the k-th value of the rain list and the k-th value of the sun list. If the table has no rows, nothing is reported.

## Output

Three columns: `slot`, `smallest_rain_mm`, `largest_sun_hours`. One row for each slot from 1 up to the number of plots, in ascending order of `slot`. Each slot appears once.
