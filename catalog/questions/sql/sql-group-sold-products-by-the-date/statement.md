A farm stall logs every sale in the table `stall_sales`. Each row is one sale. `sold_on` is the day of the sale, as text such as '2026-04-04'. `product` is the name of the item that was sold. Neither column is ever NULL. The same product can sell many times on one day, and a day can have one product or several. The rows are not kept in any particular order.

For each day that has at least one sale, work out two things. `product_count` is the number of different products sold that day. A product that sold five times counts once. Names that differ only in capital letters are different products, and capital letters sort before small ones. `products` is the list of those different product names, sorted alphabetically (plain text order, comparing letter by letter), with a comma and one space, ', ', between neighbouring names. There is no comma before the first name or after the last one, so a day with one product has a list with no comma at all.

Days with no sales are not reported. An empty table reports nothing.

## Output

Three columns: `sold_on`, `product_count`, `products`. One row for each day with at least one sale, in ascending order of `sold_on`. Each day appears once.
