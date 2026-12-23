A tutoring centre keeps one row for each mock exam. We want every pupil and subject where the latest score is higher than the first one.

<figure data-figure="results"></figure>

The two scores we need sit in different rows of one table. The hard part is finding the right two rows for each pair, then bringing them side by side.

## Earliest and latest exam per pair, then compare

### Decide what comes first

Each row has a `result_id` and a date. It is tempting to call the lowest `result_id` the first exam. But an exam can be typed in late, so the two orders can disagree. In the pictures, `day` is the month and day of `sat_on`.

<figure data-figure="which-order"></figure>

So "first" and "last" always mean by `sat_on`. The dates are text, but year, month, day text sorts in date order.

### Number each list from both ends

Now we need to find the first and last exam of every pair. A window function helps: it computes a value for each row from a group of related rows, and keeps every row. `PARTITION BY pupil, subject` says which rows belong together, and `ORDER BY sat_on` puts them in date order.

`ROW_NUMBER` then counts along each list. We count twice, once from each end. A pair never has two exams on one day, so no two rows tie.

<figure data-figure="both-ends"></figure>

Both ends are now easy to find. The number one in `from_start` marks the first exam, and the number one in `from_end` marks the last. In the same step, `COUNT(*) OVER` writes the pair's number of exams on each of its rows.

### Bring the two scores into one row

We still can't compare them, because they are in different rows. A `CASE` picks out each score, and a `GROUP BY` folds the list into one row.

<figure data-figure="one-row"></figure>

`MAX` is not looking for the highest score here. Each column holds only one score for each pair, and `MAX` is a way to pull it out of the `NULL`s.

### Compare, and count

The question gives two rules: at least two exams, and a strictly higher last score. The numbering and the grouping each go in a `WITH`, a named step the next query can read. The last query then applies both rules in its `WHERE`.

<figure data-figure="two-tests"></figure>

With a strict `>`, a single exam already fails, since a score is never higher than itself. We still write the count, because the question asks for it. It starts to matter as soon as the test is loosened to `>=`, as the next picture shows.

### Watch the looser tests

Three small changes look harmless. Each one lets a wrong pair in.

<figure data-figure="loose-tests"></figure>

Here is the whole query.

```sql
WITH ranked AS (
  SELECT pupil, subject, score,
         ROW_NUMBER() OVER (PARTITION BY pupil, subject ORDER BY sat_on ASC) AS from_start,
         ROW_NUMBER() OVER (PARTITION BY pupil, subject ORDER BY sat_on DESC) AS from_end,
         COUNT(*) OVER (PARTITION BY pupil, subject) AS exams
  FROM mock_results
),
ends AS (
  SELECT pupil, subject,
         MAX(CASE WHEN from_start = 1 THEN score END) AS first_score,
         MAX(CASE WHEN from_end = 1 THEN score END) AS last_score,
         MAX(exams) AS exams
  FROM ranked
  GROUP BY pupil, subject
)
SELECT pupil, subject
FROM ends
WHERE exams >= 2 AND last_score > first_score
ORDER BY pupil, subject;
```

### In the interview

Say the rule first: the latest exam against the earliest, by date, and strictly higher. Say too that a pair is a pupil and a subject, so one pupil can appear twice.

Test it on small tables. Try a pair with one exam, a pair that ends level, a dip that only partly recovers, and rows typed out of date order. An empty table gives no rows. No column holds `NULL`, but if scores could be missing, ask whether a missing one counts as an exam.

The query reads the table once, with no join. It sorts each pair's exams by date twice, once in each direction. An index on pupil, subject and date already holds the forward order, so the engine can skip that sort. The backward count often still needs its own. A mid-level answer finds both ends by date and compares them strictly. A senior answer also explains why the count is there, and what the index saves.

### Check yourself

- Why is the lowest `result_id` not always the first exam?
- What goes wrong if the list is split by pupil alone?
- What does `MAX` do to a column with one score and several `NULL`s?
- Which pair does the count rule out, and why does the strict test drop it anyway?
- Which wrong pair does a comparison with the lowest score let in?

## Whole-pair frame, then keep distinct pairs

We can skip the `GROUP BY`. `FIRST_VALUE` and `LAST_VALUE` read a score from the first or last row of a window and write it on every row. The catch is the frame, the part of the list each row may look at. With an `ORDER BY` and no frame written, it stops at the current row.

<figure data-figure="frame-end"></figure>

`ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING` means the whole list, from its first row to its last.

```sql
SELECT DISTINCT pupil, subject
FROM (
  SELECT pupil, subject,
         FIRST_VALUE(score) OVER (PARTITION BY pupil, subject ORDER BY sat_on ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS first_score,
         LAST_VALUE(score) OVER (PARTITION BY pupil, subject ORDER BY sat_on ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_score,
         COUNT(*) OVER (PARTITION BY pupil, subject) AS exams
  FROM mock_results
) t
WHERE exams >= 2 AND last_score > first_score
ORDER BY pupil, subject;
```

It is shorter, and it sorts by date in one direction only. It wins when you also want each exam shown beside its pair's first and last score. The cost is a frame you must remember to write, and a `DISTINCT` to clear the repeats.
