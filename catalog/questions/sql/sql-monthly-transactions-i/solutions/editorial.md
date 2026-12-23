A ferry company records every attempt to pay by card. For each month and card country we want four numbers: how many attempts, how many were approved, the total of all amounts, and the total of the approved ones.

Take seven attempts from two months. GB is Britain and IE is Ireland. Some attempts have no known country, and some were declined.

<figure data-figure="attempts"></figure>

The approved test is the hard part. It must change two of the four numbers and leave the other two alone. Ireland's only attempt was declined, and it still needs a row.

## Group by month and country with conditional counts

### Step 1: cut the month from the time

`charged_at` is text. `strftime('%Y-%m', charged_at)` keeps its year and month.

<figure data-figure="month-cut"></figure>

It is easy to write `'%m'` instead, which keeps only the month number. That works until the table covers a second year.

<figure data-figure="year-kept"></figure>

### Step 2: make one group for each month and country

`GROUP BY` takes both keys, so Britain's March and Britain's April are two groups. In `WHERE`, `NULL = NULL` is never true. `GROUP BY` is different: it puts all the NULLs of a month in one group.

<figure data-figure="pairs"></figure>

That already gives two of the four numbers. A filter on the country would spoil them.

<figure data-figure="known-only"></figure>

### Step 3: see why WHERE can't do the approved test

The other two numbers need only the approved attempts. `WHERE` is the usual way to pick rows, so try it.

<figure data-figure="approved-first"></figure>

Every row we do get has the right approved numbers, which hides the mistake. The count and total of all attempts are too small, and Ireland is missing.

### Step 4: test inside the count and the sum

So we keep every attempt, and move the test into the count and the sum with `CASE`. A `CASE` with no `ELSE` gives NULL when its test fails.

<figure data-figure="test-inside"></figure>

`COUNT` of nothing is already 0, so only the sum needs `COALESCE`.

### Step 5: round and sort

`ROUND(..., 2)` goes around each finished total. Decimals such as 0.1 are not stored exactly, so a long sum can end a tiny bit off. `ORDER BY` then sorts by month, and by country inside each month.

<figure data-figure="answer"></figure>

### The whole query

One pass over the table gives all four numbers.

```sql
SELECT strftime('%Y-%m', charged_at) AS month,
       card_country,
       COUNT(*) AS transactions,
       COUNT(CASE WHEN status = 'approved' THEN 1 END) AS approved_count,
       ROUND(SUM(amount), 2) AS total_amount,
       ROUND(COALESCE(SUM(CASE WHEN status = 'approved' THEN amount END), 0), 2) AS approved_amount
FROM ferry_charges
GROUP BY strftime('%Y-%m', charged_at), card_country
ORDER BY month, card_country;
```

### In the interview

Say first what one result row stands for: a month and a card country with at least one attempt. Then say what an unknown country and a group with nothing approved should show. Both answers come before any SQL.

Test five small tables by hand: an attempt with no country, a group with only declined attempts, attempts on both sides of a month's end, the same month in two years, and an empty table. The empty table gives no rows, because there is nothing to group.

The query reads every attempt once. The database then sorts the attempts into groups, or keeps one running row for each group in memory. An index on `charged_at` doesn't avoid the full read, since every attempt is needed. To report one year, add a range on `charged_at` in `WHERE`. The index then finds only that year's attempts.

NULL sorts first in SQLite and MySQL, but last in PostgreSQL, where you would write `NULLS FIRST`.

At mid level, keep every group and show 0 for Ireland. At senior level, also explain which filters are safe in `WHERE`: a date range is, because it should remove attempts from all four numbers.

### Check yourself

1. In step 1, what goes wrong with `'%m'` when the table covers two years?
2. In step 2, where do the attempts with no country go, and what would `WHERE card_country IS NOT NULL` do to them?
3. In step 3, which of the four numbers does `WHERE status = 'approved'` get wrong, and which group does it lose?
4. In step 4, why is Ireland's approved count 0 while its approved sum is NULL?
5. In step 5, which row comes first in March, and why?

## Stage the month first, then group

This version cuts the month in a CTE, a query with a name, here `staged`. Then it groups the rows of `staged`. It also fills in the missing 0 earlier, with an `ELSE` in each `CASE`.

<figure data-figure="zero-each"></figure>

Adding a 0 for each declined attempt changes no total, and it gives Ireland a 0. So both versions return the same rows.

```sql
WITH staged AS (
  SELECT strftime('%Y-%m', charged_at) AS month, card_country, amount, status
  FROM ferry_charges
)
SELECT month,
       card_country,
       COUNT(*) AS transactions,
       SUM(CASE WHEN status = 'approved' THEN 1 ELSE 0 END) AS approved_count,
       ROUND(SUM(amount), 2) AS total_amount,
       ROUND(SUM(CASE WHEN status = 'approved' THEN amount ELSE 0 END), 2) AS approved_amount
FROM staged
GROUP BY month, card_country
ORDER BY month, card_country;
```

The approved count is a `SUM` here. With an `ELSE 0`, `COUNT` would count the zeros too.

Both versions read the table once. Choose this one when the month takes more work to find, such as a change of time zone, so that work is written in one place.
