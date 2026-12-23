A warehouse stocks two categories of items on one floor.

The table `warehouse` has exactly one row. Its `total_area` is the whole floor area in square metres, and it can be 0.

Each row of `item_types` is one type of item. `category` is 'prime' or 'non-prime', and each category has at least one type. `unit_area` is the floor area one item of that type takes, a whole number of at least 1. No column is ever NULL.

Items are stocked in batches. One batch holds one item of every type in its category, so it takes the sum of their `unit_area` values.

1. First, stock as many whole prime batches as fit in `total_area`.
2. Then stock as many whole non-prime batches as fit in the area that is left.

A batch that does not fit completely is not stocked at all.

For each category, return how many items are stocked. This counts items, not batches. A category with no batch stocked shows 0.

## Output

Two columns: `category` and `items_stocked`. Always two rows: 'prime' first, then 'non-prime'.
