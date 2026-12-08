A shop files each item in one category. Each row of `catalog_items` is one item, and `category` is the name of the category it is filed under. Every item has exactly one category. A category can have items that were never ordered.

Each row of `shop_orders` is one order line: `item_id` is the catalog item ordered, `ordered_on` is the day of the order as text such as '2026-03-02', and `quantity` is the number of units ordered on that line. Every `item_id` in `shop_orders` is a row of `catalog_items`. A day can have many order lines, and a weekday can have no order lines at all for a category. None of the columns is ever empty.

For each category in `catalog_items`, add up the `quantity` of all its order lines, separately for each day of the week, across every date in the table. The Monday column adds up every order line dated on any Monday, and the other day columns work the same way. A category with no order lines in the table still appears, with 0 in every day column. A weekday with no order lines for a category shows 0, not an empty value.

Return one row for each category in `catalog_items`. If `catalog_items` has no rows, return no rows.

## Output

Eight columns: `category`, `monday`, `tuesday`, `wednesday`, `thursday`, `friday`, `saturday`, `sunday`. One row for each category, in ascending alphabetical order of `category`, compared as plain text. Each day column holds an integer total.
