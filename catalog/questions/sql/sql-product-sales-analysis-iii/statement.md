A bakery keeps its sales in `bakery_sales`. Each row is one sale line: `units` of the item `item_id`, sold in the year `sold_year` at `unit_price` pounds each. An item can have several lines in one year, and two lines can match in everything but `sale_id`. No column can be NULL.

An item's first year is the earliest `sold_year` among its own lines. Different items can have different first years.

Return every sale line that was sold in its own item's first year. Each line gives its own row, even when two lines look the same.

## Output

Four columns, in this order: `item_id`, `first_year` (the line's `sold_year`), `quantity` (its `units`) and `price` (its `unit_price`). The rows can come in any order.
