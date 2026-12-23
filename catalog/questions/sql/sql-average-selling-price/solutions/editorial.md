A farm stall changes its prices now and then. We want the average price each product really sold for: the money it took, divided by the units it sold.

<figure data-figure="stall"></figure>

A sale doesn't carry its price, so we must find the one that held on its day. And a product that never sold must still show up, with 0.

## Join each sale to its price, then group by product

### Step 1: keep every product

The answer has one row for each row of `stall_items`, so we start there. Then we attach the sales by `item_code`. Compare two ways to do it.

<figure data-figure="every-product"></figure>

A row the plain join drops can't come back later. So we use a left join, and `stall_items` decides who appears.

### Step 2: give each sale its price

The prices are in a third table, one row for each period. We join it to the sales. `item_code` alone is not enough, because a product can have several periods. A product's periods never overlap, so testing the day as well leaves exactly one.

<figure data-figure="which-price"></figure>

Plum jam has a price in `stall_prices`, but we look a price up by a sale's product and day. With no sale there is nothing to look up, so its `unit_price` stays NULL.

The date test goes in the `ON` clause, not in `WHERE`. A left join keeps a row whose `ON` test finds no match. `WHERE` keeps only rows whose test is true, and a comparison with NULL never is.

The dates are text written as year, month, day. Text in that form sorts in date order, so `>=` and `<=` work on it.

### Step 3: count both end days

The statement says a price holds on its first day and on its last day. Goat cheese has a sale on the last day of its old price, which shows what happens with `>` and `<`.

<figure data-figure="period-ends"></figure>

Nothing fails and no row goes missing, so this mistake is easy to overlook. With `>=` and `<=`, every sale finds exactly one price. `BETWEEN` counts both ends too, so it gives the same result.

### Step 4: average over units, not over sales

Each sale now has a price. It is tempting to finish with `AVG(unit_price)`, but that treats a sale of one unit like a sale of fifty.

<figure data-figure="count-units"></figure>

This is a weighted average: each price counts as often as units were sold at it.

### Step 5: one row for each product

We don't need a row for each unit. Multiplying does the same job: `units * unit_price`. Then `GROUP BY` makes one group for each product, and we divide the two sums.

<figure data-figure="one-row-each"></figure>

`COALESCE(x, 0)` gives `x`, or 0 when `x` is NULL. We round last, once, so no early rounding changes the sums.

### The whole query

```sql
SELECT i.item_name AS item_name,
       ROUND(COALESCE(SUM(s.units * p.unit_price) / SUM(s.units), 0), 2) AS average_price
FROM stall_items i
LEFT JOIN stall_sales s ON s.item_code = i.item_code
LEFT JOIN stall_prices p ON p.item_code = s.item_code
                        AND s.sold_on >= p.valid_from
                        AND s.sold_on <= p.valid_to
GROUP BY i.item_code, i.item_name
ORDER BY i.item_name;
```

`unit_price` is a decimal column, so the money is a decimal and the division keeps its fraction. If prices were stored as whole pence, SQLite would divide two whole numbers and drop the fraction. Multiplying by `1.0` first avoids that.

### In the interview

Say first that the average is money over units, and that every product must appear. Then ask whether both end days of a period count, and whether periods can overlap. If they could, a sale would match two prices and be counted twice.

Test these on small tables:

- a product with no sales, and a `stall_sales` with no rows
- a sale on the first day and on the last day of a period
- two sales of different sizes at different prices
- an average that doesn't divide evenly

A sum over nothing but NULLs is NULL, not 0. Every sale has at least one unit, so the division never divides by 0.

The query reads every sale once and looks up one price for each. The primary key of `stall_prices` starts with `item_code` and `valid_from`, so its index lets each lookup go straight to that product's periods. `stall_sales` has no index on `item_code`. Adding one lets the database find a product's sales without scanning them all.

A mid-level answer keeps the unsold products, tests both ends and weights by units. A senior answer also explains why the date test belongs in `ON`. It asks what a sale with no price should do, because here its units would count and its money would not.

### Check yourself

1. In step 1, why can't a later join bring Plum jam back?
2. In step 2, how many rows would Goat cheese have with `item_code` as the only test? What happens to Plum jam if we test the day in `WHERE`?
3. In step 3, why does the average fall, and not just lose a sale?
4. In step 4, when would `AVG(unit_price)` happen to be right?
5. In step 5, why are Plum jam's sums NULL and not 0?

## One total for each product, from its own sales

We can also do without the outer joins. For each product, one subquery adds up the money and another adds up the units. They look only at that product's sales, so they are called correlated subqueries.

```sql
SELECT i.item_name AS item_name,
       ROUND(COALESCE(
         (SELECT SUM(s.units * p.unit_price)
          FROM stall_sales s
          JOIN stall_prices p ON p.item_code = s.item_code
                             AND s.sold_on >= p.valid_from
                             AND s.sold_on <= p.valid_to
          WHERE s.item_code = i.item_code)
         / (SELECT SUM(s2.units) FROM stall_sales s2 WHERE s2.item_code = i.item_code),
       0), 2) AS average_price
FROM stall_items i
ORDER BY i.item_name;
```

`FROM stall_items` alone decides the rows, so no join can drop Plum jam. A plain join is safe inside the subquery. For Plum jam both sums are NULL, and `COALESCE` still turns the result into 0.

It reads each product's sales twice, once for each sum. Without an index on `stall_sales(item_code)`, it may scan all the sales for every product. It is a fair choice when you want only a few products and that index exists. For the whole stall, the join is shorter and does less work.
