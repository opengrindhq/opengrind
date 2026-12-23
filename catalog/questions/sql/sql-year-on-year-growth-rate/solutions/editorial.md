A school canteen records each purchase of stock. For each item and year, we want the total spent and its growth on the year before, as a percentage.

Take two items, chalk and pencil.

<figure data-figure="purchases"></figure>

The question is hard because the year before may have no row at all. "The year before" is a date on the calendar, not a place in the table.

## Join each year to the year before

### Step 1: one total for each year

Growth compares one year with another, but a row here is one purchase. So we total first. `strftime('%Y', bought_on)` takes the year out of the date as text, and `CAST` makes it an integer. Then we group by the item and that year.

<figure data-figure="totals"></figure>

We give this result a name, `yearly`, in a `WITH`, a named step the rest of the query can read. It has one row for each item and year. A year with no purchases has no rows to group, so it gets no total.

### Step 2: which year is the year before?

Each total now needs an earlier total beside it. The tempting way is `LAG`, a window function that reads the row above within the same item. Step through it on our rows.

<figure data-figure="row-above"></figure>

The two sides find the same total on most rows, which is why this mistake is easy to miss. They differ only after a gap. So we search by the calendar year, not by position.

### Step 3: match the totals with themselves

To find the earlier total, we join `yearly` to itself. This is a self-join: the same rows are read twice, under two names. We call them `y` for this year and `p` for the previous one.

<figure data-figure="match"></figure>

The match needs both conditions: `p.item_name = y.item_name` and `p.sales_year = y.sales_year - 1`. Without the first, one item's growth would be measured against another item's spend.

### Step 4: keep the years with no partner

Some rows found no partner: each item's first year, and the year after the gap. The statement wants those rows, with a growth of NULL. The kind of join decides whether they stay.

<figure data-figure="kept-or-lost"></figure>

The left join keeps every row of `y`. It can't add rows either, because `yearly` holds each item and year once, so a row finds at most one partner.

### Step 5: work out the growth

The growth is the change divided by the earlier total, times 100. We divide by the earlier total because that is where the change started from.

<figure data-figure="growth"></figure>

Arithmetic with NULL gives NULL, so a row with no earlier total needs no special case.

The output shows each total with two decimals, so it is tempting to round inside `yearly`. The growth would then start from rounded totals. Here is what that does to an item whose purchases each cost well under a pound.

<figure data-figure="round-early"></figure>

So `yearly` keeps the exact sums, and each `ROUND` comes last.

### Step 6: leave NULL and the sign alone

Two small "improvements" break a correct query. One is `COALESCE(..., 0)`, which swaps NULL for 0. The other is `ABS`, which drops the minus.

<figure data-figure="answer"></figure>

Here is the whole query.

```sql
WITH yearly AS (
  SELECT item_name,
         CAST(strftime('%Y', bought_on) AS INTEGER) AS sales_year,
         SUM(pounds_spent) AS yearly_total
  FROM canteen_purchases
  GROUP BY item_name, CAST(strftime('%Y', bought_on) AS INTEGER)
)
SELECT y.item_name,
       y.sales_year,
       ROUND(y.yearly_total, 2) AS yearly_spend,
       ROUND((y.yearly_total - p.yearly_total) * 100.0 / p.yearly_total, 1) AS growth_percent
FROM yearly y
LEFT JOIN yearly p
  ON p.item_name = y.item_name AND p.sales_year = y.sales_year - 1
ORDER BY y.item_name, y.sales_year;
```

### In the interview

Say first what "the previous year" means: the calendar year before, even when the item was not bought in it. Then say what a row with no such year shows. Only then write the totals.

Test small tables by hand: an item with a missing year, an item with one purchase, a year with several purchases, a fall, amounts with three decimals, and an empty table. No amount is NULL or 0, so the division is always safe. If a year's total could be 0, SQLite would give NULL for the growth, and some databases would raise an error.

The query scans the purchases once to total them. The join then works on the totals, one row for each item and year, often far fewer rows. An index on `item_name` and `bought_on` helps when we ask for one item. For the whole table every purchase is still read.

At mid level, total first, match on the year and keep the rows with no match. At senior level, also explain when `LAG` is safe. It is safe if no item skips a year between its first and last, or if the query also reads the year above and checks that it is one less.

### Check yourself

1. In step 1, why does a year with no purchases get no total, rather than a total of 0?
2. In step 2, on which rows do the row above and the year before give different totals?
3. In step 3, what goes wrong if the join matches the year but not the item?
4. In step 4, which rows does a plain join lose?
5. In step 5, why does the growth need no `CASE` for a first year? Why don't we round inside `yearly`?
6. In step 6, what would a growth of 0 tell the reader?

## Look up the year before with a scalar subquery

We can fetch the earlier total without a join. A scalar subquery is a query in brackets that gives one value. For each row of `yearly`, it looks for the same item one year earlier and works out the growth from what it finds. When it finds no row it gives NULL, so again nothing is lost.

```sql
WITH yearly AS (
  SELECT item_name,
         CAST(strftime('%Y', bought_on) AS INTEGER) AS sales_year,
         SUM(pounds_spent) AS yearly_total
  FROM canteen_purchases
  GROUP BY item_name, CAST(strftime('%Y', bought_on) AS INTEGER)
)
SELECT y.item_name,
       y.sales_year,
       ROUND(y.yearly_total, 2) AS yearly_spend,
       ROUND((SELECT (y.yearly_total - q.yearly_total) * 100.0 / q.yearly_total
              FROM yearly q
              WHERE q.item_name = y.item_name AND q.sales_year = y.sales_year - 1), 1) AS growth_percent
FROM yearly y
ORDER BY y.item_name, y.sales_year;
```

It reads well when you need just one value from the earlier year, and it can't drop a row by mistake. The join is better when you need several columns from that year, since each would need its own subquery. The subquery runs once for each item and year, so on a big table it can be slower than the join.
