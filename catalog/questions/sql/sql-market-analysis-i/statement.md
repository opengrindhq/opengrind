A bakery keeps a loyalty list. Each row of `customers` is one customer, with a unique `customer_id`, a `first_name`, and `joined_on`, the date they joined.

Each row of `orders` is one order, with a unique `order_id`. `customer_id` says who placed it, and `ordered_on` is the date it was placed. A customer can have many orders, several on the same day, or none.

Dates are text such as '2019-07-09'. No column is ever NULL.

For every customer, count the orders they placed in 2019, from '2019-01-01' to '2019-12-31', both days included. A customer with no orders in 2019 gets 0. An order whose `customer_id` is not in `customers` is ignored.

## Output

Three columns: `customer_id`, `joined_on` exactly as stored, and `orders_in_2019`, the count. One row for each customer, ordered by `customer_id` ascending.
