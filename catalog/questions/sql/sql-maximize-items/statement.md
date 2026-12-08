A warehouse has one floor area, and it stocks two categories of items: prime and non-prime.

The table `warehouse` holds one row. `total_area` is the whole floor area in square metres.

The table `item_types` holds one row for each item type. `category` is either 'prime' or 'non-prime'. `unit_area` is the whole floor area that one item of that type takes, always at least 1. No column is ever NULL. Every dataset has at least one item type in each category.

Stock works in batches. One prime batch holds one item of every prime type, so it takes the sum of the prime `unit_area` values. A non-prime batch works the same way for the non-prime types.

First, fit as many whole prime batches as possible into `total_area`. Then use the floor area still free to fit as many whole non-prime batches as possible. A batch that does not fit completely is not stocked, and nothing is stocked in part.

For each category, give the number of individual items stocked: the number of whole batches times the number of item types in that category. A category with no batch that fits shows 0.

## Output

Two columns, `category` and `items_stocked`. One row for each category, with the `prime` row first and the `non-prime` row second. Row order matters: prime first, then non-prime.
