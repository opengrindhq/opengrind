Each row of `till_receipts` is one item that a bakery sold to a customer. `receipt_id` is unique, `customer_id` is the customer, and `item` is `sourdough`, `brioche` or `croissant`. No column is ever NULL. A customer can buy the same item many times.

Find every customer who has bought at least one `sourdough` and at least one `brioche`, and has never bought a `croissant`.

## Output

One column, `customer_id`, with one row for each of these customers, in ascending order.
