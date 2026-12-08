A canteen logs its orders as patterns. Each row of `canteen_tallies` is one pattern of order. `items_in_order` is how many items one order of that pattern held. `times_placed` is how many orders had exactly that pattern. Every order the canteen took is counted in exactly one row. Neither column is ever NULL, and `times_placed` is always at least 1. `items_in_order` can be 0. The table can be empty.

Find the average number of items per order over all orders. Every order counts once in the average. Round the average to two decimal places, with halves rounded away from zero. If the table is empty, the answer is NULL.

## Output

One column, `mean_items`, with exactly one row holding the average. The row order does not matter.
