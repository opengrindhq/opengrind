A dance studio keeps one row for each visit. For each member, we want the longest gap: the most days that pass from one visit day to the next. After the last visit the count goes on, up to 30 June 2026.

<figure data-figure="visits"></figure>

A gap needs two dates, but a row holds only one. The next date is on another row, and for a member's last visit there is no other row. That last gap is the one most people lose.

## Next visit day, then the largest gap

### Keep the visit days that count

First we tidy the rows, so that each one is a visit day we should count.

<figure data-figure="counted-days"></figure>

The dates are text, but written with the year first, then the month, then the day. In that form, text order is date order, so `visited_on <= '2026-06-30'` works.

`DISTINCT` is for clarity here. Two rows on one day would only add a gap of 0 days, which never beats a longer one.

### Put the next day on the same row

Now we bring the next date onto each row. `LEAD` does that. It is a window function: it keeps every row, and it can read a value from another row. `LEAD` reads the row just after.

The part in brackets after `OVER` says what "after" means. `PARTITION BY member_id` keeps each member's days apart, and `ORDER BY visited_on` sorts them by date.

<figure data-figure="next-days"></figure>

`COALESCE` returns the first of its values that isn't `NULL`. So it leaves a real next day alone, and fills in the end date only where there is none.

Text dates can't be subtracted as they are. `julianday` turns a date into a count of days, so one count minus another gives the days between. A month's length needs no special care.

### Keep the longest gap

Each member now has one row per gap, and we want one row per member.

<figure data-figure="longest"></figure>

`julianday` gives a number with a decimal point, so the answer would show as 38.0. `CAST(... AS INTEGER)` makes it a whole number.

### Don't lose the last gap

It is easy to compare only one visit with the next, and forget the days after the last one. Two common queries do that.

<figure data-figure="no-last-gap"></figure>

Neither query fails with an error. A member whose longest gap is between two visits still looks right, so the mistake is easy to miss.

### Drop late visits before looking for the next day

The visits after the end date have to go before `LEAD` runs. If they go after it, `LEAD` has already seen them.

<figure data-figure="late-visit"></figure>

So the date filter sits in the first `WITH` step, and `LEAD` reads that step's rows. `WITH` names a result so that the next part can read it.

Here is the whole query.

```sql
WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
),
steps AS (
  SELECT member_id,
         julianday(visited_on) AS day,
         LEAD(julianday(visited_on)) OVER (PARTITION BY member_id ORDER BY visited_on) AS next_day
  FROM days
),
gaps AS (
  SELECT member_id, COALESCE(next_day, julianday('2026-06-30')) - day AS gap
  FROM steps
)
SELECT member_id, CAST(MAX(gap) AS INTEGER) AS longest_gap_days
FROM gaps
GROUP BY member_id
ORDER BY member_id;
```

### In the interview

Say the rule first: each visit day has one gap, to the member's next visit day, or to 30 June if there is none. Ask whether two visits on one day count once, and what happens to visits after the end date.

Test it on small tables. Try a member with one visit, a member whose last gap is the longest, two visits on one day, a visit on 30 June itself, a visit in July, and an empty table. No date is `NULL` here, but `LEAD` makes one for every last visit, so say what you do with it.

The query reads the table once. Its main cost is sorting the days by member and date. An index on `member_id` and `visited_on` holds the rows already in that order, so `DISTINCT` needs no sort. Some databases, such as SQLite, still sort again for `LEAD` unless you leave `DISTINCT` out, which is safe here.

A mid-level answer finds the next day and keeps the last gap. A senior answer also says why the date filter must come before `LEAD`, and which sorts the index saves.

### Check yourself

- Why does a member's last visit day get `NULL` from `LEAD`, and what should replace it?
- What does a member with only one visit day get, and where does that gap end?
- Which gaps are lost when you join each day to the next one?
- Why does it matter whether the late visits go before or after `LEAD`?
- Would the answer change if two visits on one day stayed as two rows?

## Earliest later visit for each day

We can also find the next day without a window function. For each visit day, a subquery looks through the same member's days and keeps the earliest later one.

<figure data-figure="later-days"></figure>

A subquery that uses a value from the outer row, as this one uses `d.member_id` and `d.visited_on`, is called a correlated subquery.

```sql
WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
)
SELECT d.member_id AS member_id,
       CAST(MAX(julianday(COALESCE(
         (SELECT MIN(e.visited_on)
          FROM days e
          WHERE e.member_id = d.member_id AND e.visited_on > d.visited_on),
         '2026-06-30')) - julianday(d.visited_on)) AS INTEGER) AS longest_gap_days
FROM days d
GROUP BY d.member_id
ORDER BY d.member_id;
```

Use it where window functions are missing. It does more work on a big table, because the subquery runs again for every visit day.
