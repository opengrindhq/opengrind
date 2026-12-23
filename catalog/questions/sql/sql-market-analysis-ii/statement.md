An online market wants to know which sellers' second sale was of their favorite brand. It keeps three tables:

- `items`: one row for each item, with its `brand`.
- `sellers`: one row for each seller, with a name in `handle`. `favorite_brand` is the brand the seller likes most, or NULL when they named none.
- `sales`: one row for each sale. `seller_id` is who sold it, `item_id` is the item sold, and `sold_on` is the date, as text such as '2026-02-09'. `sale_id` is unique. Every `item_id` has a row in `items`.

For each seller, put their sales in order, earliest `sold_on` first. When two sales of one seller share a day, the one with the smaller `sale_id` comes first. The ids don't always follow the dates.

Take the second sale in that order. The answer is 'yes' when the brand of its item is exactly the seller's `favorite_brand`, and 'no' otherwise. A seller with fewer than two sales, or with no favorite brand, gets 'no'.

Every seller appears in the result, even one with no sales.

## Output

Two columns, in this order: `seller_id` and `answer`, which is the text 'yes' or 'no'. One row for each seller, ordered by `seller_id` ascending.
