A ferry company has a table of tickets, one row for each ticket sold. It wants the revenue of every day from the first sale to the last. Here are five tickets, and the days it wants to see.

<figure data-figure="span"></figure>

The sums are easy. The hard part is the rows: three days had no sales, so no ticket mentions them, and yet each needs a row.

## Fill every day, then attach the totals

### Step 1: add up each day

Start with the obvious query. Group the tickets by day and add the prices in each group.

<figure data-figure="lost-days"></figure>

The three totals are right, and we will keep them. But a query that reads only the tickets can only return days that are in the tickets. No change to the sum will bring the quiet days back. We need a list of days from somewhere else.

### Step 2: make the list of days

We know the two ends, and every day between them is one day after another. So we can build the list by repeating one small step: take a day, add one.

A recursive common table expression (CTE) does this. It is a named query that feeds its own rows back in. The part above `UNION ALL` runs once and gives the first row. The part below runs again and again, each time on the row it has just added, until it adds nothing.

```sql
WITH RECURSIVE days(sale_day) AS (
  SELECT MIN(sold_on) FROM ferry_tickets
  UNION ALL
  SELECT date(sale_day, '+1 day')
  FROM days
  WHERE sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
)
```

`date(sale_day, '+1 day')` gives the next calendar day, and it handles the ends of months and leap years for us.

<figure data-figure="list-days"></figure>

### Step 3: stop on the right day

The `WHERE` decides when the list ends, and it is easy to be one day out. Ask which day it tests: the one already in the list, or the one about to be added? Here are three versions on the same tickets.

<figure data-figure="last-day"></figure>

We test the day already in the list, with `<`. The dates are text, but year, month, day order means that comparing the text also compares the dates.

### Step 4: attach the totals

Now we have two tables: `days`, with every day, and `takings`, the totals from step 1. We match them on the day. The kind of join decides what happens to a day with no total.

<figure data-figure="attach"></figure>

The left join starts from `days`, so the list decides which rows appear.

### Step 5: show 0, not NULL

A quiet day now has a row, but its total is NULL. `COALESCE(total, 0)` turns that into 0.

<figure data-figure="zero"></figure>

`ROUND(..., 2)` goes around the result. Prices are stored as floating-point numbers, which cannot hold most decimals exactly, so a sum of pence can come out a tiny bit off.

### Step 6: an empty table

One case is left. With no tickets at all, the statement wants no rows.

<figure data-figure="no-tickets"></figure>

A `MIN` with nothing to read still returns one row, holding NULL. The list stays at that one row, because comparing NULL with NULL is never true, so no day is added. The check `WHERE days.sale_day IS NOT NULL` removes it, and changes nothing when there are tickets.

### Step 7: count every ticket

Two passengers can pay the same price on the same day. If you add `DISTINCT` to the sum to be safe, it removes real sales.

<figure data-figure="same-price"></figure>

Nothing here needs `DISTINCT`. Each total is made before the join, so the join cannot repeat a ticket.

### The whole query

```sql
WITH RECURSIVE days(sale_day) AS (
  SELECT MIN(sold_on) FROM ferry_tickets
  UNION ALL
  SELECT date(sale_day, '+1 day')
  FROM days
  WHERE sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
),
takings AS (
  SELECT sold_on AS sale_day, SUM(price) AS total
  FROM ferry_tickets
  GROUP BY sold_on
)
SELECT days.sale_day AS sale_day,
       ROUND(COALESCE(takings.total, 0), 2) AS revenue
FROM days
LEFT JOIN takings ON takings.sale_day = days.sale_day
WHERE days.sale_day IS NOT NULL
ORDER BY days.sale_day;
```

### In the interview

Say first that the tickets cannot name a day with no sales, so the list of days must be made. Then say what a quiet day should show, before you write the join.

Test four small tables by hand: a quiet day between two sales, two tickets at the same price on one day, a single ticket, and no tickets. Check the last row each time. It should be the day of the latest sale.

The totals read the table once. The list has one row for each day of the span, so ten years is only about 3,650 rows, however many tickets there are. An index on `sold_on`, a sorted copy of that column, gives the first and last day at once and lets the tickets be read in day order.

At mid level, build the list, use the left join and show 0. At senior level, also explain the stop test and the empty table. You might add that a company with many such reports keeps a permanent calendar table, with one row a day, and joins to that.

### Check yourself

1. In step 1, why can no change to the sum bring back 2 May?
2. In step 2, where does the row for 2 May come from?
3. In step 3, which day does the test look at, and what does `<=` add?
4. In step 4, which table must the left join start from, and why?
5. In step 5, why is the total of a quiet day NULL and not 0?
6. In step 6, why does an empty table still give the list one row?
7. In step 7, which sales does `SUM(DISTINCT price)` lose?

## For each day, look up its total

The list of days is the same. In place of a table of totals and a join, each day runs its own small query, which adds that day's tickets. A query like this, which uses a value from the row outside it, is a correlated subquery.

<figure data-figure="look-up"></figure>

```sql
WITH RECURSIVE days(sale_day) AS (
  SELECT MIN(sold_on) FROM ferry_tickets
  UNION ALL
  SELECT date(sale_day, '+1 day')
  FROM days
  WHERE sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
)
SELECT days.sale_day AS sale_day,
       ROUND(COALESCE((SELECT SUM(t.price)
                       FROM ferry_tickets t
                       WHERE t.sold_on = days.sale_day), 0), 2) AS revenue
FROM days
WHERE days.sale_day IS NOT NULL
ORDER BY days.sale_day;
```

It is shorter, and there is no join to get wrong. But without an index on `sold_on`, every day reads the whole table again. Choose it when that index exists and you want only a few days out of a long history. For the whole span, grouping once is better.
