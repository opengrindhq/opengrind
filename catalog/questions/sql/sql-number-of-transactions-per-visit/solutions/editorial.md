A gym logs each check-in, and its shop logs each purchase. For every number of purchases, we want to know how many visits had exactly that many.

Take four visits by three members: Ana, Ben and Cal. Ana checks in twice on the same day.

<figure data-figure="logs"></figure>

Count each visit's purchases by hand, then write down the rows we want.

<figure data-figure="goal"></figure>

Two different zeros make this hard. Ben's visit had no purchases, but it must be counted. No visit had 2 purchases, but 2 must have a row. The purchase log holds neither fact.

## Count each visit, then fill every count

### Step 1: one tally for each member and day

A visit needs one number: how many purchases its member made that day. Group the purchases by both columns and count each group. From here the pictures shorten the headings: `visit` is `checkin_id`, and `day` leaves out the year.

<figure data-figure="tally"></figure>

Ben's purchase gets a tally too. It does no harm, because no visit will ask for it.

### Step 2: give each visit its tally

Now match visits to tallies, on the member and on the day. The kind of join decides what happens to Ben's visit.

<figure data-figure="keep-visits"></figure>

A `LEFT JOIN` keeps every row of its first table, so the visits go first. In the query, `s` is the tallies. `COALESCE(s.n, 0)` returns `n`, or 0 when `n` is NULL. That gives us the first zero.

Both columns belong in the match. See what happens if you drop the member.

<figure data-figure="day-alone"></figure>

### Step 3: count the visits behind each number

We have one number for each visit. The question asks the reverse: for each number, how many visits? So group again, this time by `n`.

<figure data-figure="buckets"></figure>

This looks finished, but there is no row for 2. `GROUP BY` can only make a bucket for a value that some row holds.

### Step 4: make a row for every count

The missing rows have to come from somewhere else. We build a list of numbers, from 0 to the largest count, with a recursive common table expression (CTE). That is a named query that reads its own rows to make more.

<figure data-figure="count-up"></figure>

The first `SELECT` gives the first row. The second runs again on each new row, until its `WHERE` lets nothing through.

### Step 5: put the buckets on the list

The list now decides which rows appear, as the visits did in step 2. Join the buckets to it in the same way.

<figure data-figure="fill"></figure>

That is the second zero, and the same two tools gave it: a `LEFT JOIN` and `COALESCE`.

### Step 6: two edges to protect

Ana's two check-ins look like a duplicate. The statement says they are two visits.

<figure data-figure="merged"></figure>

The query counts check-in rows, each with its own `checkin_id`, so it never merges them.

The other edge is an empty check-in log. A list that always starts at 0 reports a row that shouldn't be there.

<figure data-figure="nobody-came"></figure>

### The whole query

Each step is one named query, in the order we built them.

```sql
WITH RECURSIVE sale_counts AS (
  SELECT member_code, sale_day, COUNT(*) AS n
  FROM shop_sales
  GROUP BY member_code, sale_day
),
per_visit AS (
  SELECT c.checkin_id, COALESCE(s.n, 0) AS n
  FROM checkins c
  LEFT JOIN sale_counts s
    ON s.member_code = c.member_code AND s.sale_day = c.visit_day
),
histogram AS (
  SELECT n, COUNT(*) AS visits
  FROM per_visit
  GROUP BY n
),
counts(k) AS (
  SELECT 0 WHERE EXISTS (SELECT 1 FROM checkins)
  UNION ALL
  SELECT k + 1 FROM counts
  WHERE k < (SELECT MAX(n) FROM per_visit)
)
SELECT counts.k AS sales_count, COALESCE(histogram.visits, 0) AS visit_count
FROM counts
LEFT JOIN histogram ON histogram.n = counts.k
ORDER BY counts.k;
```

### In the interview

Say the two zeros first: a visit with no purchases, and a count that no visit has. Then name the table that keeps each one: the visits, and a list of numbers.

Test small tables by hand. Try a visit with no purchases, a gap between two counts, two check-ins on one day, and an empty check-in log. Add another member's purchase on the visit's day, to check that you match on both columns.

The query reads the purchases once to tally them, and each visit then looks up one tally. An index on `shop_sales(member_code, sale_day)` hands the purchases over already grouped, so the database needn't sort them.

The visits' counts are used twice, for the buckets and for the largest count, and SQLite works them out each time. Taking `MAX(n)` from `histogram` instead saves the second pass. The list has one row for each number up to the largest count, so it is short unless one visit has a huge count.

At mid level, keep the visits with no purchases and fill the gaps. At senior level, also explain what stops the recursion, and why the tally comes before the join.

### Check yourself

1. In step 1, why does Ben's purchase get a tally that no visit uses?
2. In step 2, what does a plain join do to Ben's visit?
3. In step 2, whose purchases does Ben's visit get when only the day matches?
4. In step 3, why can `GROUP BY` never give a row for 2?
5. In step 4, what makes the list stop?
6. In step 5, which table goes first in the join, and why?
7. In step 6, what does the query return for an empty check-in log without the `EXISTS` test?
