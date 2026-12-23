A restaurant keeps one row for each bill. For a day, we want the takings of the seven days that end on it, and their average.

<figure data-figure="one-run"></figure>

The hard part is that seven days are not seven rows. A day with several bills has several rows, and a quiet day, one with no bills, has none.

## Fill the empty days, then add up seven rows

### Add up each day

We want to add up days, and the table holds bills. So first make one row for each day. `GROUP BY served_on` puts the bills of one day in a group, and `SUM` adds them. We call the result `takings`.

<figure data-figure="daily"></figure>

### See why seven rows are too many days

It is tempting to add up the last seven rows of `takings` right away. A quiet day has no row there, so the seven rows reach too far back.

<figure data-figure="seven-rows"></figure>

Every sum it gives here is too big, and one day that belongs in the answer is missing. The rows must be days before we count them.

### Make a row for every day

No bill names a quiet day, so the table can't give us the missing days. We make them with a recursive common table expression, a named query that reads its own result. It starts from the first day with a bill. Each round adds one day, until the last day with a bill.

<figure data-figure="make-days"></figure>

### Give each day its total

Now join `days` to `takings`. A plain join would lose the quiet days again, so use a `LEFT JOIN`, which keeps every row on its left side. Then `COALESCE` turns the missing totals into 0.

<figure data-figure="attach"></figure>

### Add up seven rows

One row is now one day, so seven rows are seven days. A window function computes a value for each row from the rows around it, and keeps every row. `ROWS BETWEEN 6 PRECEDING AND CURRENT ROW` picks the row itself and the six above it.

<figure data-figure="window"></figure>

The `6` is easy to get wrong. Seven days are the day itself and six before it.

### Keep the right days

Two kinds of rows must go. Some days are too close to the first bill, so their window is not full. A `COUNT(*)` over the same window finds them, since it is below 7. Others are quiet days, which we added only to fill the windows. `day IN (SELECT served_on FROM bistro_bills)` keeps the days that a bill names.

<figure data-figure="keep"></figure>

A `WHERE` runs before the window functions of its own `SELECT`. So the window goes in a named step, `run`, and the filter goes in the query that reads it. If you filtered the quiet days first, the windows would reach too far back again.

### Divide by seven

The last column is the total divided by 7. `AVG` over the days with bills looks close, but it divides by a different number for each day.

<figure data-figure="average"></figure>

Here is the whole query.

```sql
WITH RECURSIVE days(day) AS (
  SELECT MIN(served_on) FROM bistro_bills
  UNION ALL
  SELECT date(day, '+1 day')
  FROM days
  WHERE day < (SELECT MAX(served_on) FROM bistro_bills)
),
takings AS (
  SELECT served_on AS day, SUM(amount_paid) AS total
  FROM bistro_bills
  GROUP BY served_on
),
run AS (
  SELECT days.day,
         SUM(COALESCE(takings.total, 0)) OVER (
           ORDER BY days.day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_total,
         COUNT(*) OVER (
           ORDER BY days.day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_count
  FROM days
  LEFT JOIN takings ON takings.day = days.day
)
SELECT day AS served_day,
       ROUND(seven_total, 2) AS seven_day_total,
       ROUND(seven_total / 7.0, 2) AS seven_day_average
FROM run
WHERE seven_count = 7
  AND day IN (SELECT served_on FROM bistro_bills)
ORDER BY day;
```

The average uses the total before it is rounded, so the rounding happens once.

### In the interview

Say this first: "Seven days means calendar days, so a day with no bills still takes a place." Then ask whether a quiet day should be reported, and what to do with the first six days.

Test it on small tables. Try a quiet day inside a window, two bills on a reported day, a table that covers six days, and one that covers exactly seven. An empty table works too: `MIN` gives `NULL`, so the list holds one `NULL` day, and its count of 1 fails the filter. No column holds `NULL` here. If an amount could be `NULL`, `SUM` would skip it.

The query reads the bills a fixed number of times: for the first and last day, for the totals, and for the days with a bill. After that it handles one row a day, so ten years is under 4,000 rows. An index on `served_on` finds the first and last day at once, and can save the sort for the grouping. A mid-level answer sees the quiet days and fills them. A senior answer also explains why the filter comes after the window, and compares this with a date range.

### Check yourself

- Why do we add up each day before we use the window?
- What goes wrong when seven rows are taken from `takings`?
- Where does the row for a quiet day come from?
- Why is the join from `days` to `takings` a `LEFT JOIN`?
- Why does the window start at `6 PRECEDING` and not `7 PRECEDING`?
- Which test removes a day near the start, and which removes a quiet day?
- Why is the average not `AVG` over the days with bills?

## For each busy day, add up its seven days

We can skip the list of days. Take each day that had a bill, a busy day, and ask for the bills between two dates.

<figure data-figure="ranges"></figure>

The dates set the seven days, so the quiet days need no rows. `DISTINCT` and the start of the range are the two places to slip.

<figure data-figure="slips"></figure>

```sql
SELECT visit.served_day AS served_day,
       ROUND(visit.total, 2) AS seven_day_total,
       ROUND(visit.total / 7.0, 2) AS seven_day_average
FROM (
  SELECT d.served_day AS served_day,
         (SELECT SUM(b.amount_paid)
          FROM bistro_bills b
          WHERE b.served_on BETWEEN date(d.served_day, '-6 day') AND d.served_day) AS total
  FROM (SELECT DISTINCT served_on AS served_day FROM bistro_bills) d
  WHERE d.served_day >= date((SELECT MIN(served_on) FROM bistro_bills), '+6 day')
) visit
ORDER BY visit.served_day;
```

It is shorter, and it beats the main approach when bills are rare, since it makes no rows for quiet days. It needs an index on `served_on`, so that each day goes straight to its own bills. Even then, a bill is read again for each window that holds it, up to seven times. Without the index, the query reads the whole table again for every day it reports.
