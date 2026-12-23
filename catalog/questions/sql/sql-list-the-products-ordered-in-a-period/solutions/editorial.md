A garden centre writes down every sale. We want the products that sold at least 100 units in February 2020, with their totals.

Take four products and seven sales. Each product has its own colour. The last table is the answer worked out by hand.

<figure data-figure="shop"></figure>

There are two tests here, and they are about different things. The date test is about one sale. The limit of 100 is about a product's whole total. The hard part is putting each test in the right place, and ending February at the right moment.

## Group the February sales, then keep totals of at least 100

### Step 1: join the names and keep February

The name is in one table and the units are in the other, so we join them on `product_id`. An inner join is enough, because a product with no sales is never in the answer.

Then `WHERE` keeps the sales from February. It has to come before any adding, since a sale from another month must not reach the total.

<figure data-figure="month"></figure>

### Step 2: end the month after its last moment

The tempting end is `sold_at <= '2020-02-29'`, or `BETWEEN` with the same two dates. It looks right, and it works for sales with no time of day. A sale at 15:00 on 29 February breaks it.

<figure data-figure="last-day"></figure>

So we write `sold_at >= '2020-02-01' AND sold_at < '2020-03-01'`. This is a half-open range: the start is included and the end is not. It needs no last day and no last second, so it works for any month.

Comparing text is safe here because the year, month and day come in that order, always with the same number of digits. Text order is then date order.

### Step 3: add up each product

`GROUP BY` puts each product's sales in one group, and `SUM` adds the units. The last table shows what happens if we forget to keep only February.

<figure data-figure="totals"></figure>

Beech Tub is still here with 50. We have not used the limit yet.

### Step 4: test the total, not the sale

It is easy to add `units >= 100` to the `WHERE`, next to the dates. It gives a wrong answer without any error.

<figure data-figure="limit-on-sales"></figure>

Writing `SUM(units) >= 100` in `WHERE` does not help. `WHERE` runs before the groups exist, so the database refuses it. `HAVING` is the filter that runs after the groups are added up.

<figure data-figure="test-total"></figure>

### The whole query

```sql
SELECT p.product_name AS product_name,
       SUM(s.units) AS total_units
FROM nursery_products p
JOIN nursery_sales s ON s.product_id = p.product_id
WHERE s.sold_at >= '2020-02-01'
  AND s.sold_at < '2020-03-01'
GROUP BY p.product_id, p.product_name
HAVING SUM(s.units) >= 100;
```

We group by `product_id` as well as the name. If two products ever shared a name, their sales would still stay apart.

### In the interview

Say first that there are two tests: the date decides which sales count, and the limit decides which totals stay. Then ask whether `sold_at` can hold a time of day, because that decides how the month must end.

Test it on small tables:

- a sale late on 29 February, and one at midnight on 1 March;
- a sale on 1 February with no time;
- a product whose small sales add up to the limit;
- a total of exactly 100, and one of 99;
- a product that sold only in other months, and one with no sales;
- no product over the limit, which must return no rows.

No column is `NULL` here. If `units` could be, `SUM` would skip that sale, and a product with only `NULL` units would have a `NULL` total and be left out. If `sold_at` could be, the date test would not be true and the sale would drop out.

Without an index, the database reads every sale once. An index on `nursery_sales(sold_at)` lets it jump to 1 February and stop at 1 March. Adding `product_id` and `units` to the index means it never opens the table. This works because the query compares `sold_at` itself. A test such as `strftime('%Y-%m', sold_at) = '2020-02'` gives the same rows, but the function hides the column from the index.

A mid-level answer puts the dates in `WHERE` and the limit in `HAVING`. A senior answer also explains why the month ends before 1 March, and keeps the date test in a form the index can use.

### Check yourself

1. In step 1, why does Dill Tray have no row, and why is that fine?
2. In step 2, which comes later as text, `2020-02-29` or `2020-02-29 15:00:00`? What does that do to Aster Pot?
3. In step 3, how does Beech Tub get past the limit if the dates are not tested?
4. In step 4, why is Cedar Box's total wrong when the limit is on single sales?
5. Which product shows the difference between `>` and `>=`?

## Total in a derived table, then filter the totals outside

We can also finish the totals first, and filter them in a second query around the first. A query inside `FROM` is called a derived table: its rows can be read like any table's.

<figure data-figure="named-totals"></figure>

```sql
SELECT t.product_name AS product_name,
       t.total_units AS total_units
FROM (
  SELECT p.product_id, p.product_name, SUM(s.units) AS total_units
  FROM nursery_products p
  JOIN nursery_sales s ON s.product_id = p.product_id
  WHERE s.sold_at >= '2020-02-01'
    AND s.sold_at < '2020-03-01'
  GROUP BY p.product_id, p.product_name
) t
WHERE t.total_units >= 100;
```

It gives the same rows, and the database does about the same work. Choose it when the total is used again, such as to rank the products or to work out each one's share. The sum is then written once and has a name. For one test on one total, `HAVING` is shorter.
