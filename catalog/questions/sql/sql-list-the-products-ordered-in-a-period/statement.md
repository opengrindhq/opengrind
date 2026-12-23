A garden centre writes down every sale of its plants.

Each row of `nursery_products` is one product. `product_id` is unique, and each product has its own `product_name`.

Each row of `nursery_sales` is one sale: the product sold (`product_id`), when it was sold (`sold_at`) and how many `units` were sold. `sold_at` is text, written as `YYYY-MM-DD` or `YYYY-MM-DD HH:MM:SS`. No column is ever NULL. A product can have many sales or none.

Return every product that sold at least 100 units in total in February 2020. Exactly 100 counts.

A sale counts when its day is from 1 February 2020 to 29 February 2020, both included, at any time of day.

## Output

Two columns, `product_name` and `total_units`, the product's units sold in February 2020. One row for each product returned, in any order. If no product reaches 100, return no rows.
