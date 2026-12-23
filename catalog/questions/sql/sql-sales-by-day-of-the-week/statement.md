A shop files each of its items in one category. Each row of `catalog_items` is one item, and several items can share a `category`.

Each row of `shop_orders` is one order line: `quantity` units of the item `item_id`, ordered on the day `ordered_on`. The day is text such as '2026-03-02'. Every `item_id` in `shop_orders` is in `catalog_items`, and no column is ever NULL.

For each category, add up the quantity ordered on each day of the week. Every Monday in the table counts towards Monday, whatever its date, and the other days work the same way.

A weekday with no orders for a category shows 0. A category whose items were never ordered still gets a row, with 0 for every day.

## Output

Eight columns: `category`, `monday`, `tuesday`, `wednesday`, `thursday`, `friday`, `saturday`, `sunday`. One row for each category in `catalog_items`, in ascending alphabetical order of `category`, compared as plain text. Each day column holds an integer.
