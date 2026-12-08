A bakery keeps a loyalty list. Each row of `customers` is one customer and the date they joined. Each row of `orders` is one order: the `customer_id` of the customer who placed it, and the date it was placed. Dates are text in the form `2019-07-09`.

Every column in both tables is always filled in. No value is missing.

Return one row for every customer, including customers who have never placed an order. For each customer, give the `customer_id` as stored, the `joined_on` date exactly as stored, and `orders_in_2019`: the number of that customer's orders placed in calendar year 2019. Calendar year 2019 runs from `2019-01-01` through `2019-12-31`, and both of those days count. Orders placed in any other year do not count. A customer with no orders in 2019 gets `0`.

Each order counts once. The counts are whole numbers, so nothing needs rounding.

## Output

Three columns, in this order: `customer_id`, `joined_on`, `orders_in_2019`. Sort the rows by `customer_id`, smallest first. No two customers share a `customer_id`, so there is only one possible order.
