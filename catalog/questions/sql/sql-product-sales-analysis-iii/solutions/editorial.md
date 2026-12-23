A bakery keeps one row for each sale line. For each item, we want every line from the year that item first sold.

<figure data-figure="sales"></figure>

Items start in different years, and an item can have several lines in its first year. So each line must be compared with its own item's first year, and every line that matches must stay a row of its own.

## Compare each sale with its item's earliest year

### Try one row for each item

"For each item" suggests `GROUP BY item_id`, with `MIN(sold_year)` for the first year. Run it on our lines.

<figure data-figure="one-row"></figure>

The years are right, but the rows are not. A group comes out as a single row, so it can't hold two first-year lines. If we add `units` to that query, SQLite takes the value from just one line of the group. Many other databases refuse to run it.

So we keep the lines apart. We only need the first year to test them with.

### Find the first year for one line

`WHERE` looks at one line at a time. For that line, a subquery, a query inside the query, can find the first year of its item.

The table appears twice, so each copy gets a short name. `s` is the line we are testing. `t` is the lines the subquery reads. The condition `t.item_id = s.item_id` ties the two together.

<figure data-figure="one-line"></figure>

A subquery that uses a value from the outer row is called a **correlated subquery**. Its answer can change from line to line, because the item changes.

### Test every line

Now each line asks the same question about its own item.

<figure data-figure="every-line"></figure>

The filter only keeps or drops lines. It never merges them, so an item with several first-year lines keeps them all.

### Don't lose the item

Two shorter tests look right on a table where every item starts in the same year. Both forget to ask which item the year belongs to. The first is a subquery with no condition on the item.

<figure data-figure="one-year"></figure>

The second builds a list of first years, one for each item, and checks `sold_year IN` that list.

<figure data-figure="any-year"></figure>

The first test loses good lines, and the second lets a wrong one in. Tying the subquery to the line's own item fixes both.

### Keep equal lines

The filter is done, and only the output columns are left. It is tempting to add `DISTINCT` to tidy the result.

<figure data-figure="twins"></figure>

Two sales with the same units and price are still two sales, and the statement asks for every line.

Here is the whole query.

```sql
SELECT s.item_id AS item_id,
       s.sold_year AS first_year,
       s.units AS quantity,
       s.unit_price AS price
FROM bakery_sales AS s
WHERE s.sold_year = (
  SELECT MIN(t.sold_year)
  FROM bakery_sales AS t
  WHERE t.item_id = s.item_id
);
```

On the same rows it returns these.

<figure data-figure="answer"></figure>

### In the interview

Say first that the answer has one row per sale line, not one per item. Then say that each line is compared with its own item's first year.

Test it on small tables:

- an item with several lines in its first year, two of them equal
- an item that starts later than the others
- an item that sells again in the year another item starts
- an empty table, which gives no rows

No column can be `NULL` here. If `sold_year` could be, `MIN` would skip the missing years, and a line with no year would never equal anything, so it would be left out.

On a big table, the subquery can run once for each line. Without an index, each run may read the whole table. An index on `item_id` and `sold_year` puts each item's earliest year first, so each run is a short lookup.

A mid-level answer keeps every first-year line and gets a late starter right. A senior answer also says what the subquery costs, and which index makes it cheap.

### Check yourself

- Why does `GROUP BY item_id` find the right years but return too few rows?
- In the subquery, what do `s` and `t` stand for, and what ties them together?
- Why does sale 3 go, when sales 2 and 6 from the same year stay?
- What goes wrong with one earliest year for the whole table? With a list of every item's first year?
- Which two sales would `DISTINCT` turn into one row?

## Join to each item's earliest year

The group from the first try was right about the years. So keep it as a small table of its own, with one row per item. Then join the sale lines back to it.

The join needs both conditions. `item_id` finds the item's row, and `sold_year = first_year` drops its later lines. There is one row per item, so the join never repeats a line.

```sql
WITH first_years AS (
  SELECT item_id, MIN(sold_year) AS first_year
  FROM bakery_sales
  GROUP BY item_id
)
SELECT s.item_id AS item_id,
       f.first_year AS first_year,
       s.units AS quantity,
       s.unit_price AS price
FROM bakery_sales AS s
JOIN first_years AS f
  ON f.item_id = s.item_id AND s.sold_year = f.first_year;
```

It beats the subquery on a big table with no index on item and year. It finds all the first years in one pass, instead of searching again for each line. With that index, the two are close, and the subquery is shorter to read.
