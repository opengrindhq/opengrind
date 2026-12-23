A library logs how many people visit its reading room each day. A day is busy when it has at least 100 visitors. We want every day that belongs to a stretch of three or more busy days in a row.

<figure data-figure="log"></figure>

The hard part is "in a row". The table holds rows, not days, so a day nobody logged leaves nothing behind but a jump in `day_no`.

## Run key from day number minus row count

### Keep the busy days

Start with the easy half. A `WHERE` keeps the rows with at least 100 visitors.

<figure data-figure="busy-days"></figure>

A `NULL` count needs no rule of its own, because a comparison with `NULL` is never true. The words to watch are "at least": the limit itself is busy.

### Give each stretch a label

Now the quiet days are gone, and the rows on either side of a break look like neighbours. We need a label that is the same for every day of one stretch and different for the next stretch. Then we can group by it.

Two numbers give us that label. One is the day number. The other is a count of the busy rows in day order, from `ROW_NUMBER()`, a window function that numbers the rows and keeps them all.

<figure data-figure="run-key"></figure>

We call the difference the run key. Days in one stretch share it, and it grows at every break, so no later stretch can get the same key again.

The log here starts at day 1. If it started at day 10, every key would be 9 larger. Days would still share a key exactly when they share a stretch.

### Subtract the right two numbers

It is easy to pick a pair of numbers that looks the same and misses a break. On the same busy rows, there are two ways to go wrong.

<figure data-figure="wrong-pairs"></figure>

So each half of the subtraction has a job. The day number notices a day with no row. The count of busy rows notices a row that was not busy. That is why the `WHERE` must run before the count, and it does: the database applies `WHERE` first, then computes window functions.

### Keep the long stretches

With a label on every row, the length of a stretch is a count.

<figure data-figure="long-runs"></figure>

`HAVING` is the filter that runs after grouping, so it can test the count. `WHERE` runs too early for that.

### Get the days back

Grouping turned each stretch into one row, and its days are gone from the result. We join the busy rows back to the keys that stayed.

<figure data-figure="answer"></figure>

Here is the whole query. Each `WITH` part is a named step that the next one reads.

```sql
WITH hot AS (
  SELECT day_no, on_date, visitors,
         day_no - ROW_NUMBER() OVER (ORDER BY day_no) AS run_key
  FROM reading_room_log
  WHERE visitors >= 100
),
long_runs AS (
  SELECT run_key
  FROM hot
  GROUP BY run_key
  HAVING COUNT(*) >= 3
)
SELECT hot.day_no, hot.on_date, hot.visitors
FROM hot
JOIN long_runs USING (run_key)
ORDER BY hot.day_no;
```

### In the interview

Say what ends a stretch before you write anything: a quiet day, a day with no count, and a day with no row. Then say why day number minus busy count changes at all three.

Test it on small tables. Leave one day out in the middle of a busy stretch. Give a day exactly 100 visitors, and another a `NULL` count. Try two pairs with a break between them, which must return nothing.

The query reads the table once, so its cost grows with the rows. `day_no` is the primary key, so the rows can be read in day order without a sort. Grouping and the join back use some extra memory for the busy rows, and the final `ORDER BY` may sort the answer.

A mid-level answer handles the quiet days and the missing days. A senior answer also explains why the key can never repeat, and says what the primary key saves.

### Check yourself

- Which three things end a stretch of busy days?
- Why does a day with a `NULL` count need no extra condition?
- What does the run key count, in words?
- Which break is missed if you use the row's place in the log instead of `day_no`? Which are missed if you count every row instead of the busy ones?
- Why can the test for three days not go in the `WHERE`?
- Why do we join back to the busy rows at the end?

## Three-day windows

A day is in the answer when some block of three consecutive days contains it and all three are busy. The day can be the first, the middle or the last of that block. So we look for a block that starts on the day itself, one day before it or two days before it.

```sql
SELECT r.day_no, r.on_date, r.visitors
FROM reading_room_log AS r
WHERE EXISTS (
  SELECT 1
  FROM reading_room_log AS a
  JOIN reading_room_log AS b ON b.day_no = a.day_no + 1
  JOIN reading_room_log AS c ON c.day_no = a.day_no + 2
  WHERE a.day_no BETWEEN r.day_no - 2 AND r.day_no
    AND a.visitors >= 100
    AND b.visitors >= 100
    AND c.visitors >= 100
)
ORDER BY r.day_no;
```

A missing day breaks a block without any extra rule, because the join finds no row for it. The common slip is to look only at the block that starts on the day. That loses the last two days of every long stretch.

This version needs no window function, and each lookup by `day_no` is direct. It is the better choice when the database has no window functions and the length is small and fixed. A stretch of thirty days would need thirty copies of the table, while the run key changes one number.
