A farm stall sells a few products and sometimes changes their prices. Find the average price each product sold for.

- `stall_items` has one row for each product. Both `item_code` and `item_name` are unique.
- `stall_prices` has one row for each price period of a product. `unit_price` holds on every day from `valid_from` to `valid_to`, both days included. A product's periods never overlap.
- `stall_sales` has one row for each sale: the product, the day it was sold and how many `units`, at least 1. Every sale falls in a price period of its product.

No column is ever NULL. Dates are text in the form 'YYYY-MM-DD'.

A product's average selling price is the money from all its sales, divided by the units it sold. The money from one sale is its `units` times the `unit_price` on the day of the sale. A product with no sales has an average of 0.

## Output

Two columns: `item_name` and `average_price`, rounded to two decimals. Give one row for each product in `stall_items`, in ascending order of `item_name`.
