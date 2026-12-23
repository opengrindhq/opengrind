A small press wants its unpopular titles: those that sold fewer than 10 copies in the 365 days up to 30 June 2026. Titles that went on sale in the last month, after 30 May, are left out, because they have had little time to sell.

Take five titles and five sales. Each sale names its title by id. `press_titles` also holds `first_on`, the day a title went on sale; we need it in step 3.

<figure data-figure="meet"></figure>

The least popular titles are the ones with nothing in the log. The question is hard because three steps of the query can each lose them without an error.

## Left join the sales with the window test inside the join

### Step 1: keep the titles with no sales

Matching sales to titles is a join. Here is the same join twice, first plain, then left.

<figure data-figure="kept-or-lost"></figure>

A `LEFT JOIN` keeps every row of the table written before it. We start from `press_titles` and attach the sales, so Salt Choir stays.

### Step 2: put the date test in ON

Only sales inside the window count. The first place most people write that test is `WHERE`, and it undoes step 1.

The picture checks each sale against the window, then puts the test in each place.

<figure data-figure="where-or-on"></figure>

So the date test goes in `ON`, beside the match on `title_id`. A test on the sales belongs there, because a sale outside the window should be ignored while its title stays.

### Step 3: drop new titles, then total the rest

The other date test is about the title itself. A title with a `first_on` after 2026-05-30 is too new and should disappear, so this test does belong in `WHERE`. A title from 2026-05-30 itself stays.

Then `GROUP BY` collects each title's rows, and `SUM` adds the copies.

<figure data-figure="totals"></figure>

One problem is left. Salt Choir and Blue Ferry sold nothing in the window, and their total is NULL instead of 0.

### Step 4: turn NULL into 0 before the cut

The limit is a test on a total, so it goes in `HAVING`, which runs after the groups are made. A comparison with NULL is never true, so the bare total fails it.

<figure data-figure="cut"></figure>

`COALESCE(x, 0)` gives `x`, or 0 when `x` is NULL. We use it in `HAVING` for the test and in `SELECT` for the output.

### Step 5: order the rows

Two titles can share a total, so the total alone does not fix the order.

<figure data-figure="result"></figure>

### The whole query

```sql
SELECT t.title AS title,
       COALESCE(SUM(s.copies), 0) AS copies_sold
FROM press_titles t
LEFT JOIN copy_sales s
  ON s.title_id = t.title_id
 AND s.sold_on BETWEEN '2025-07-01' AND '2026-06-30'
WHERE t.first_on <= '2026-05-30'
GROUP BY t.title_id, t.title
HAVING COALESCE(SUM(s.copies), 0) < 10
ORDER BY copies_sold, title;
```

`BETWEEN` includes both ends, which is what the window needs. The dates are text, but year, month and day are written in that order with fixed widths, so comparing the text compares the dates.

### In the interview

Say first that a title with no sales must appear with 0, and that the titles table therefore decides the rows. Then say where each date test goes, and why the two differ.

Test it on small tables:

- a title with no sales at all;
- a title whose only sale is a day before the window, and one whose only sale is a day after it;
- a sale on the first day and on the last day of the window;
- a total of exactly 10;
- a title that went on sale on the cutoff day, and one a day later.

The query reads the titles once and finds each title's sales by `title_id`. An index on `copy_sales(title_id, sold_on)` takes the database straight to one title's sales inside the window. Adding `copies` to the index lets it answer without opening the table. Without an index, the database may read the whole log for each title, or build a temporary index first.

A mid-level answer keeps the quiet titles and gets both date tests right. A senior answer also explains why a test in `WHERE` turns the left join back into a plain one. It also says how the query runs when the log holds ten years of sales.

### Check yourself

1. In step 1, which table decides the rows, and why does a plain join lose Salt Choir?
2. In step 2, why does Blue Ferry vanish when the date test is in `WHERE`, and what does it get when the test is in `ON`?
3. In step 3, what would happen to Wet Ink if the `first_on` test moved into `ON`?
4. In step 4, why does `HAVING SUM(s.copies) < 10` lose the titles that sold nothing?
5. In step 5, what puts Blue Ferry before Salt Choir?

## Total each title in a subquery

Ask one question for each title: how many copies did it sell inside the window? A subquery in the `SELECT` list answers it. A subquery there never removes a title, so there is no join to get wrong. The outer query then keeps the totals under 10.

```sql
SELECT title, copies_sold
FROM (
  SELECT t.title AS title,
         (SELECT COALESCE(SUM(s.copies), 0)
          FROM copy_sales s
          WHERE s.title_id = t.title_id
            AND s.sold_on BETWEEN '2025-07-01' AND '2026-06-30') AS copies_sold
  FROM press_titles t
  WHERE t.first_on <= '2026-05-30'
) totals
WHERE copies_sold < 10
ORDER BY copies_sold, title;
```

Here the window test sits safely in the subquery's own `WHERE`, because it only filters sales. The total also gets a name, so `COALESCE` is written once.

Choose it when you need a single total: it is easier to get right, and with an index on `copy_sales(title_id, sold_on)` it does about the same work as the join. Without the index, the subquery can read the whole log once for each title. It also needs another subquery for each extra figure, such as the date of the last sale, where the join adds one more column.
