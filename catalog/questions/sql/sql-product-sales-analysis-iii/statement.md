A bakery records each sale line in `bakery_sales`. Each row is one sale line: the `item_id` of the item sold, the `sold_year` it was sold in, the `units` sold on that line, and the `unit_price` in pounds. None of these columns is ever NULL. An item can have several lines in one year, and an item can have no lines at all.

For each item, find its first year: the earliest `sold_year` among its own lines. Then return every line of that item that was sold in its first year. Lines from later years are left out. Lines of other items do not affect an item's first year, so an item whose first year is later than another item's first year still gets its own first-year lines.

Return every such line, even when an item has several lines in its first year, and even when two lines have the same units and price. Each line is its own row.

## Output

Four columns: `item_id`, `first_year`, `quantity`, `price`. `item_id` is the item, `first_year` is the year the item first sold in, `quantity` is the `units` of the line, and `price` is its `unit_price`. One row for each returned line. The rows can come in any order.
