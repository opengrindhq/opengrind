A pottery studio keeps one row for each payment. A run is one member's days in a row, with a higher total each day. We want every run of at least three days.

<figure data-figure="by-eye"></figure>

By eye the runs are easy to see. But no column says which run a day belongs to, and that is the hard part. Once every day carries the number of its run, the rest is a group and a count.

## Mark where runs start, then number them

### Add up each day first

The rule is about days, and a member can pay twice on one day. So we start with one row for each member and day.

<figure data-figure="day-totals"></figure>

Every step from here on reads these day totals, not the payments.

### Why joining three days isn't enough

We want runs of at least three days. So a natural first idea is to look for three days in a row.

<figure data-figure="three-days"></figure>

Joining more copies doesn't help, because a run can have any length. We need a number that all the days of one run share. To make it, we first find the day on which each run starts.

### Put the day before on the row

A day continues a run or starts one, and that depends on the day before it. That day is on another row. `LAG` brings it over. It is a window function: it keeps every row, and it can read a value from a row nearby. `LAG` reads the row just above.

The part in brackets after `OVER` says what "above" means. `PARTITION BY member_code` makes one list for each member, and `ORDER BY day` sorts each list.

<figure data-figure="day-before"></figure>

The dates are text, but year, month, day is an order that text sorts correctly.

### Mark the days that start a run

Now one row holds everything the rule needs. A day continues the run only if it passes two tests.

<figure data-figure="run-starts"></figure>

In SQL that is `CASE WHEN prev_day = date(day, '-1 day') AND total > prev_total THEN 0 ELSE 1 END`. A member's first day needs no test of its own. Its comparisons give `NULL`, so the `CASE` goes to `ELSE`. SQLite's `date` also gets the end of a month right: one day before 1 May is 30 April.

### Number the runs

A mark sits only on the first day of a run. We want every day of the run to carry the same number, so we count the marks as we go down.

<figure data-figure="run-numbers"></figure>

This is called gaps and islands: the runs are the islands, and the breaks between them are the gaps. A running count of the starts gives each island its number.

### Turn each run into one row

Now all the days of a run share a number, so `GROUP BY` can do the rest.

<figure data-figure="one-row-each"></figure>

The length test goes in `HAVING`, not `WHERE`. `WHERE` looks at single rows before they are grouped, when no run has a length yet.

### Two tests that go wrong

The query runs without an error even when one test is missing or loose. Here is what each slip does to the marks.

<figure data-figure="wrong-tests"></figure>

### Two ways to compare the wrong rows

The tests can be right and still look at the wrong row. That happens if we skip the day totals, or forget to keep the members apart.

<figure data-figure="wrong-rows"></figure>

Adding `member_code` to the `GROUP BY` alone doesn't fix the second mistake. It gives the right answer on these rows, but not when two members pay on the same days. Then the row above can be the other member's, and a real run is cut. So `LAG` and `SUM` both need `PARTITION BY member_code`.

Here is the whole query.

```sql
WITH daily AS (
  SELECT member_code, paid_on AS day, SUM(amount) AS total
  FROM studio_payments
  GROUP BY member_code, paid_on
),
compared AS (
  SELECT member_code, day, total,
         LAG(day) OVER (PARTITION BY member_code ORDER BY day) AS prev_day,
         LAG(total) OVER (PARTITION BY member_code ORDER BY day) AS prev_total
  FROM daily
),
marked AS (
  SELECT member_code, day,
         CASE WHEN prev_day = date(day, '-1 day') AND total > prev_total THEN 0 ELSE 1 END AS starts_run
  FROM compared
),
numbered AS (
  SELECT member_code, day,
         SUM(starts_run) OVER (PARTITION BY member_code ORDER BY day
                               ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS run_no
  FROM marked
)
SELECT member_code, MIN(day) AS run_start, MAX(day) AS run_end
FROM numbered
GROUP BY member_code, run_no
HAVING COUNT(*) >= 3
ORDER BY member_code, run_start;
```

`WITH` names each step so that the next one can read it. We need the steps because a `SUM` over the marks can't contain the `LAG` that makes them. `ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW` says which rows the count adds: from the member's first day down to this one.

### In the interview

Say the rule first: a day continues a run if it is one calendar day after the day before and its total is higher. Every other day starts a new run. Then ask whether to add up payments on the same day, and whether an equal total counts as a rise.

Test it on small tables. Try two payments on one day, an equal total, a missing day, a run of exactly three days, and a longer run. Then try two members whose days follow on from each other, two who pay on the same days, and an empty table. No column is `NULL` here. If an amount could be, `SUM` would skip it, and a day with only `NULL` amounts would have a `NULL` total. That day and the day after it would both start a run.

The query reads the payments once. Its main cost is sorting them by member and day. An index on `member_code` and `paid_on` gives the rows already in that order, so most of the sorting goes away. After the first step there is only one row for each paid day.

A mid-level answer marks the starts, numbers the runs and gets both tests right. A senior answer also says what the sort costs. It points out that `amount` is `REAL`, so two sums that should be equal can differ in the last digit and look like a rise. Storing whole pence avoids that.

### Check yourself

- Why do we add up each day's payments before we compare anything?
- What goes wrong if you join three days in a row and a run has four?
- What do the two tests give on a member's first day, and what mark does it get?
- Why do all the days of one run get the same `run_no`?
- Which wrong run appears if you leave out the date test?
- Why does the length test go in `HAVING`?
