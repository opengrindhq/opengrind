A farm stall sells a few products. Each row of `stall_items` is one product, with a unique `item_name` and an `item_code`. Neither column is ever NULL.

Each row of `stall_prices` is one price period for one product: `item_code`, `valid_from`, `valid_to` and `unit_price`. The price applies on every day from `valid_from` to `valid_to`, and both of those days are included. The periods of one product never overlap. Every sale falls on a day covered by a period of its own product. No column in this table is NULL.

Each row of `stall_sales` is one sale: `item_code` is the product, `sold_on` is the day of the sale, and `units` is how many were sold, always at least 1. No column in this table is NULL. Dates in all tables are text in the form 'YYYY-MM-DD'. A product may have no sales at all.

For each product, its average selling price is the total revenue from its sales divided by the total units it sold. The revenue of one sale is its units times the unit price valid on the day of that sale. Round the average to two decimals. A product with no sales has an average of 0. Give every product in `stall_items`, including the ones with no sales.

## Output

Two columns: `item_name` and `average_price`. One row for each product in `stall_items`, in ascending order of `item_name`. Item names are unique, so this order is fixed.
