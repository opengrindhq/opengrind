A bakery keeps one row for each shift a baker works. For each baker, we want to know how many shifts overlap another shift of that same baker.

<figure data-figure="shifts"></figure>

The word "overlap" sounds simple, but a query needs an exact test for it. The test must catch a short shift inside a long one, and let two shifts that only touch go by. A baker with no overlap must still get a row.

## Flag each shift, then count the flags

### Find the test for one pair

Start with two shifts and forget the rest. It is easier to say when they do **not** share time: one of them is over before the other begins. That can happen in two ways, so we need two tests.

<figure data-figure="time-test"></figure>

Put together, each shift starts before the other one ends:

`o.starts_at < s.ends_at AND s.starts_at < o.ends_at`

The times are text, but `<` still puts them in the right order. The year comes first and the seconds last, and every part has a fixed width. The date is part of the text too, so the same hours on two different days never overlap.

### Search the table for one shift

One shift must be tested against many others. So for each shift `s`, we search the same table again, and call the rows we find there `o`. The time test alone finds too much.

<figure data-figure="search"></figure>

The search needs two more conditions: the same baker, and a different `shift_id`. We compare ids because two different shifts can have the same times. Comparing the times instead would throw away a true overlap.

### Flag each shift once, then add up

We don't need the shifts a search finds, only whether it finds any. `EXISTS` answers that: it gives 1 when the search returns at least one row, and 0 when it returns none. That is the shift's flag.

<figure data-figure="flags"></figure>

Here is the whole query. The `WITH` part is a named query, and the last `SELECT` reads its rows.

```sql
WITH flagged AS (
  SELECT s.baker AS baker,
         s.shift_id AS shift_id,
         EXISTS (
           SELECT 1 FROM bakery_shifts o
           WHERE o.baker = s.baker
             AND o.shift_id <> s.shift_id
             AND o.starts_at < s.ends_at
             AND s.starts_at < o.ends_at
         ) AS is_clash
  FROM bakery_shifts s
)
SELECT baker, SUM(is_clash) AS overlapping_shifts
FROM flagged
GROUP BY baker
ORDER BY baker;
```

### Two time tests that look right

Many first answers write `<=` where the test needs `<`. Others ask only whether another shift starts during this one. Both run without an error, and both give wrong counts.

<figure data-figure="wrong-tests"></figure>

### In the interview

First ask whether two shifts that only touch should count, because it decides between `<` and `<=`. Then say the test in words: each shift starts before the other one ends.

Test it on small tables:

- a shift that starts at the moment another ends
- a short shift inside a long one
- two shifts with exactly the same times
- a baker with one shift, who gets 0
- two bakers who work at the same hours
- an empty table, which gives no rows

No column here can be `NULL`. If `ends_at` could be, any test that reads it would give `NULL`, and a shift still running would overlap nothing. Ask what it should mean.

For each shift, the query may read the whole table again, so the work grows with the square of the rows. An index, a sorted copy of some columns, on `(baker, starts_at)` lets each search read only one baker's shifts that start early enough.

A mid-level answer gets the time test right and keeps the baker with 0. A senior answer also explains the cost for a baker with very many shifts. There, one sort by start can replace the searches: a shift overlaps another if it starts before the latest end above it, or ends after the next start below it.

### Check yourself

- In which two ways can two shifts share no time?
- Tested against shift 3, which shift passes only the first test, and which only the second?
- Why does every shift find itself, and how do we stop that?
- Why does the long shift add only one to the count?
- Why does a baker with no overlap still get a row?
- Which shifts are lost if we test only for a start during this shift?

## Left join, then count distinct shifts

The same conditions can go in a join. Then we see every overlap as a row, so a shift with two partners has two rows. We must count shifts, not rows, and leave out those with no partner.

<figure data-figure="joined"></figure>

The word `LEFT` matters. A plain `JOIN` gives the right count for one baker and no row at all for the other.

<figure data-figure="inner-join"></figure>

```sql
SELECT s.baker AS baker,
       COUNT(DISTINCT CASE WHEN o.shift_id IS NOT NULL THEN s.shift_id END) AS overlapping_shifts
FROM bakery_shifts s
LEFT JOIN bakery_shifts o
  ON o.baker = s.baker
 AND o.shift_id <> s.shift_id
 AND o.starts_at < s.ends_at
 AND s.starts_at < o.ends_at
GROUP BY s.baker
ORDER BY s.baker;
```

Counting distinct `s.shift_id` alone would be wrong: a shift with no partner still has its own id, so it would count. The `CASE` turns that id into `NULL`, and `COUNT` skips `NULL`.

This version is handy when you also want to list who overlaps whom, since the pairs are already there. For the count alone, the first query does less work. `EXISTS` can stop at the first shift it finds, while the join makes a row for every pair.
