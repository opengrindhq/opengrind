A second-hand market keeps three tables. Each row of `items` is one item for sale, with its `brand`. Each row of `sellers` is one seller. `favorite_brand` is the brand the seller named as their favorite, or NULL when they named none. Each row of `sales` is one item sold: `seller_id` is the seller who sold it, `item_id` is the item sold, and `sold_on` is the date of the sale as text such as '2026-02-09'. `sale_id` is unique across the table. Every `item_id` in `sales` has a row in `items`. A seller can have no sales at all.

For each seller, order that seller's sales by `sold_on`, earliest first. When two sales of the same seller fall on the same day, the one with the smaller `sale_id` comes first. Take the second sale in that order, and look at the brand of the item sold in it. The answer for the seller is 'yes' if that brand is exactly the same text as the seller's `favorite_brand`, and 'no' otherwise. A seller with fewer than two sales gets 'no'. A seller with a NULL `favorite_brand` gets 'no'. Every seller appears in the result, including sellers with no sales.

## Output

Two columns: `seller_id` and `answer`, where `answer` is the text 'yes' or 'no'. One row for each seller in the `sellers` table, in ascending order of `seller_id`.
