A bakery wants to know how many orders each customer placed in 2019. Every customer must be listed, and one with no orders that year shows 0.

Take four customers and five orders. Each order names its customer by id.

<figure data-figure="meet"></figure>

Only some of these orders count, but all four customers do. The question is hard because the test that drops an order can easily drop its customer too.

## Keep every customer, year test in the join

### Step 1: keep the customer with no orders

Matching orders to customers is a join. Here is the same join twice, first plain, then left.

<figure data-figure="kept-or-lost"></figure>

A `LEFT JOIN` keeps every row of the table written before it. We start from `customers` and attach the orders, so Dev stays.

These rows still hold orders from every year.

### Step 2: put the year test in ON

The year test looks as if it belongs in `WHERE`, but there it undoes step 1. The picture checks each order against 2019, then puts the test in each place.

<figure data-figure="where-or-on"></figure>

So the year test goes in `ON`, beside the match on `customer_id`. An order from another year is then ignored, and its customer stays.

A common patch is to keep `WHERE` and add `OR o.order_id IS NULL`. That saves Dev, whose joined row has NULL for the order. It does not save Ben, whose joined row holds a real order from 2020.

### Step 3: count orders, not rows

Now each customer needs one row. `GROUP BY` collects a customer's rows into one group, and `COUNT` gives a number for the group. We group by `customer_id`, because two customers may share a first name. What we count matters.

<figure data-figure="count-orders"></figure>

`COUNT(o.order_id)` gives 0 on its own, so there is no NULL to repair afterwards.

### Step 4: end the range on the right day

Both 1 January and 31 December belong to 2019. A range is easy to write one day too long, so we try it on orders at the very ends of the year.

<figure data-figure="year-ends"></figure>

The dates are text. They still compare correctly, because the year comes first, then the month, then the day, each with a fixed width.

`BETWEEN` two days is the same test as `>=` the first and `<=` the last. The query below writes it as two comparisons, so both ends are easy to see.

### The whole query

```sql
SELECT c.customer_id, c.joined_on, COUNT(o.order_id) AS orders_in_2019
FROM customers AS c
LEFT JOIN orders AS o
  ON o.customer_id = c.customer_id
 AND o.ordered_on >= '2019-01-01'
 AND o.ordered_on <= '2019-12-31'
GROUP BY c.customer_id, c.joined_on
ORDER BY c.customer_id;
```

`joined_on` is in `GROUP BY` because we also select it. A customer has one join date, so it never splits a group.

On the first example, the query gives this answer.

<figure data-figure="result"></figure>

### In the interview

Say first that every customer must appear, so `customers` decides the rows. Then say that the year test is about orders, so it belongs in `ON`.

Test it on small tables:

- a customer with no orders at all;
- a customer whose orders are all in other years;
- orders on the first and last day of 2019, and on the days just outside it;
- two orders by one customer on the same day, which both count;
- no customers at all, which must return nothing.

The query reads each customer once and finds that customer's orders. An index on `orders(customer_id, ordered_on)` takes the database straight to one customer's orders in 2019. Without it, the database may read the whole orders table for each customer, or first build a temporary index.

Keep `ordered_on` bare in the test. Cutting the year out of each date with a function gives the same rows, but the database can then no longer use the index to jump to the dates.

A mid-level answer keeps every customer and gets the zeros right. A senior answer also explains why a test in `WHERE` turns the left join back into a plain one, and says which index helps.

### Check yourself

1. In step 1, which table decides the rows, and why does a plain join lose Dev?
2. In step 2, why does Ben vanish when the year test is in `WHERE`? What does Ben's row hold when it is in `ON`?
3. In step 3, why does `COUNT(*)` give Dev 1 and `COUNT(o.order_id)` give 0?
4. In step 4, which order is counted by mistake when `BETWEEN` ends on 2020-01-01?

## Count 2019 orders for each customer

Ask one question for each customer: how many orders did this customer place in 2019? A subquery in the `SELECT` list answers it.

```sql
SELECT c.customer_id,
       c.joined_on,
       (SELECT COUNT(*)
        FROM orders AS o
        WHERE o.customer_id = c.customer_id
          AND o.ordered_on BETWEEN '2019-01-01' AND '2019-12-31') AS orders_in_2019
FROM customers AS c
ORDER BY c.customer_id;
```

Here the year test is safe in `WHERE`. It is the subquery's own `WHERE`, so it filters orders and never touches the customers. `COUNT(*)` is safe too: for Ben and Dev the subquery finds no rows at all, and counting no rows gives 0.

Choose it when you need a single count, because it is easier to get right. With an index on `orders(customer_id, ordered_on)` it does about the same work as the join. Without one, it can read the whole orders table once for each customer. A second figure, such as the date of the last order, needs a second subquery, where the join needs only one more column.
