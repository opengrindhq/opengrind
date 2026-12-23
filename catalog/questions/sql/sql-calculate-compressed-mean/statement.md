A canteen stores its orders as patterns. Each row of `canteen_tallies` is one pattern: `items_in_order` is how many items one order of that pattern held, and `times_placed` is how many orders had that pattern. Every order is counted in exactly one row.

`items_in_order` can be 0, and `times_placed` is at least 1. Neither column is ever NULL. The table can be empty.

Find the average number of items per order over all orders. Every order counts once, including the ones with no items. Round the average to two decimal places, with halves rounded away from zero. If the table is empty, the average is NULL.

## Output

One column, `mean_items`, and always exactly one row.
