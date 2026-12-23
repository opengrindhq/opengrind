An allotment society keeps one row in `allotment_plots` for each plot. `rain_mm` is the rain the plot got over the season, in whole millimetres. `sun_hours` is the sunshine it got, in whole hours. No column is ever NULL, and values can repeat.

Sort the two columns separately:

- the `rain_mm` values from smallest to largest
- the `sun_hours` values from largest to smallest

Keep every value, repeats included. Slot 1 holds the first value of each list, slot 2 the second, and so on, up to the number of plots. The two values in a slot can come from different plots.

Return one row for each slot. An empty table gives no rows.

## Output

Three columns, in this order: `slot`, `smallest_rain_mm` (the rain value in that slot) and `largest_sun_hours` (the sun value in that slot). Order the rows by `slot` ascending.
