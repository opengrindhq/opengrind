A bakery counter keeps one row for each item sold to a customer. Each row of `till_receipts` is one item on one receipt. `customer_id` is the customer who bought it, and `item` is the product name, which is one of `sourdough`, `brioche` or `croissant`. Neither column is ever NULL. A customer can buy the same item many times, and a customer can buy any mix of items. A customer who has never bought anything has no rows, so they do not appear.

Return the `customer_id` of every customer who has bought at least one `sourdough` and at least one `brioche`, and who has never bought a `croissant`. The sourdough and the brioche can be on different receipts. Each customer comes back once.

## Output

One column, `customer_id`, with one row for each qualifying customer, in ascending order of `customer_id`.
