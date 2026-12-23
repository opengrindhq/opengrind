A farm stall logs its sales in the table `stall_sales`. Each row is one sale: `sold_on` is the day, as text such as '2026-04-04', and `product` is the name of the item. The same product can sell many times on one day. Neither column is ever NULL, the rows are stored in no particular order, and the table can be empty.

For each day with at least one sale, report:

- `product_count`: the number of different products sold that day. A product that sold five times counts once.
- `products`: the names of those products, each once, in alphabetical order. Put a comma and one space, ', ', between names, and nothing before the first or after the last.

Compare names as plain text. Names that differ only in capital letters are different products, and capital letters sort before small ones.

A day with no sales is not reported.

## Output

Three columns: `sold_on`, `product_count`, `products`. One row for each reported day, in ascending order of `sold_on`.
