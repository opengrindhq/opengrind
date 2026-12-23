A shop sells ladders and drills by the day. Each row is one sale period: a product, its first day, its last day, and a price for each day. We want the total for each product and calendar year.

Here are the four periods we follow through the whole story.

<figure data-figure="periods"></figure>

The sum itself is easy. The hard part is that one row can hold days of several years, while `GROUP BY` puts a whole row in one group.

## Cut each period at year ends, then add up

### Start with whole periods

The first idea is to give each period to the year it starts in. Count its days, multiply by the price, and group by that year.

<figure data-figure="start-year"></figure>

No later step can fix this, because the days after the year end are already in the wrong group. So we cut first and add second: each period becomes one piece for each year it reaches.

### Make a row for every year

One row has to become several, and a join can do that. It needs a table with one row for each calendar year. Can we collect those years from the dates we have?

<figure data-figure="year-list"></figure>

We can't, so we build the list with a recursive common table expression (CTE), a named query that can read its own rows. Its base case runs once. Its second part then runs again on each new row, until its `WHERE` stops it.

```sql
WITH RECURSIVE years(y) AS (
  SELECT CAST(strftime('%Y', MIN(from_day)) AS INTEGER) FROM day_rate_sales
  UNION ALL
  SELECT y + 1 FROM years
  WHERE y < (SELECT CAST(strftime('%Y', MAX(to_day)) AS INTEGER) FROM day_rate_sales)
)
```

`strftime('%Y', ...)` reads the year out of a date as text, and `CAST` makes it an integer.

### Join each period to its years

A period reaches every year from the year of its first day to the year of its last day. That is the join condition: `y BETWEEN` those two years.

<figure data-figure="reach"></figure>

Each joined row is one piece: one period, in one year. It doesn't have its own dates yet.

### Find where each piece starts and ends

A piece holds the days that are both in the period and in the year.

<figure data-figure="clip"></figure>

In SQLite, `max(a, b)` and `min(a, b)` with two values pick the later and the earlier date. This works on text because the dates are written year first, then month, then day. In that form, alphabetical order is date order.

### Count both end days

`julianday` turns a date into a day number, so two dates can be subtracted. Is the difference the number of days on sale?

<figure data-figure="days"></figure>

The difference counts the steps from the first day to the last. The number of days is always one more. Without the `+ 1`, every piece loses a day.

### Write the year end as a date

There is a trap in the last day of the year. Some queries start from 1 January, add 365 days and go back one.

<figure data-figure="leap-end"></figure>

Every year ends on 31 December, leap year or not. So we write that day after the year, `y || '-12-31'`, and add nothing. `julianday` already knows about 29 February, so sale 3 needs no special case.

### Add the pieces

Now `GROUP BY` is safe, because every row lies in one year.

<figure data-figure="totals"></figure>

### Round once, at the end

The statement asks for two decimals on the total. Rounding each piece first looks harmless.

<figure data-figure="round-last"></figure>

So `ROUND` goes outside `SUM`, never inside it.

### The whole query

```sql
WITH RECURSIVE years(y) AS (
  SELECT CAST(strftime('%Y', MIN(from_day)) AS INTEGER) FROM day_rate_sales
  UNION ALL
  SELECT y + 1 FROM years
  WHERE y < (SELECT CAST(strftime('%Y', MAX(to_day)) AS INTEGER) FROM day_rate_sales)
),
pieces AS (
  SELECT s.product_name,
         y.y AS sale_year,
         julianday(min(s.to_day, y.y || '-12-31'))
           - julianday(max(s.from_day, y.y || '-01-01')) + 1 AS days,
         s.daily_price
  FROM day_rate_sales s
  JOIN years y
    ON y.y BETWEEN CAST(strftime('%Y', s.from_day) AS INTEGER)
               AND CAST(strftime('%Y', s.to_day) AS INTEGER)
)
SELECT product_name, sale_year, ROUND(SUM(days * daily_price), 2) AS total_amount
FROM pieces
GROUP BY product_name, sale_year
ORDER BY product_name, sale_year;
```

If the table is empty, the base case gives one row holding NULL. The join has no periods to match it with, so the result is empty, as it should be.

### In the interview

Say first that a period can cross a year end, so it must be cut before anything is added. Then say how you get the years, and that both end days count.

Test a period of one day, a period over three years, and a period that ends on the last day of a leap year. Also try a product that skips a year, several periods in the same year, and an empty table. No column is NULL, so no NULL test is needed.

The join tests each period against each year in the list, so the work grows with periods times years. The list of years is short, and the number of days never matters. Indexes on `from_day` and `to_day` can find the earliest and latest date without a full scan. The join still reads every period, because every period is in the answer.

At mid level, get the pieces right at both ends, with the `+ 1`. At senior level, also explain why a row for each day would give the same totals at a far higher cost, and why a fixed list of years breaks when new sales arrive.

### Check yourself

1. Which year gets no row when each period goes to the year it starts in?
2. Why can't the list of years come from `from_day` and `to_day` alone?
3. How many rows does sale 1 become after the join, and why does Drill get none for 2027?
4. Which two dates decide where a piece starts, and which one wins?
5. How many days does a period from 9 May to 9 May hold, and what does the subtraction give?
6. Which day is lost when a leap year's end is found by adding 365 days?
7. Why does Drill have no row for 2027, instead of a total of zero?
8. What do three days at 0.333 come to if each day is rounded first?
