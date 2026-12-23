A print shop keeps one row for each line of a print job. We want the jobs whose largest line is above the best average, which is the highest average copies of any job.

Take four jobs with seven lines between them. Job 61 has a single line.

<figure data-figure="meet"></figure>

The question is hard because a job is not judged by its own lines alone. The number it must beat comes from all the jobs together.

## Find the best average, then compare each job with it

### Step 1: one row for each job

The table has a row for each line, and we need two facts about each job. `GROUP BY job_id` gives one row a job, with `MAX(copies)` for its largest line and `AVG(copies)` for its average.

<figure data-figure="one-row-each"></figure>

Job 63 has a line of 8 copies, yet its average is only 4.5, so we need both numbers. But we don't know yet what a largest line must beat. Call that number the bar.

### Step 2: find the bar

It is tempting to finish here, with `HAVING MAX(copies) > AVG(copies)`. That compares each job with its own average. The picture runs that test, then finds the bar the question asks for.

<figure data-figure="bar"></figure>

The best average is an average of one job, picked from all of them. SQLite and most other databases refuse `MAX(AVG(copies))` in one grouped query, because the averages must exist before we can take their highest. So we name step 1's rows with `WITH`, and read them again with `MAX`.

### Step 3: use every job's average

Two shortcuts give a different bar. One takes a single average over the whole table. The other skips jobs with one line, as if they had no average.

<figure data-figure="lower-bars"></figure>

Both bars are too low, so jobs that should stay out get in. We take one average for each job, one-line jobs included, and only then the highest.

### Step 4: compare each job with the bar

The bar sits in a table of its own, with one row. A `CROSS JOIN` pairs every row of one table with every row of the other, so here each job gets the bar beside it. If any line of a job is above the bar, its largest line is too, so one test a job is enough.

<figure data-figure="strict"></figure>

Job 61 shows why the sign matters. A job with one line, or with equal lines, has a largest line equal to its average. If that job also holds the best average, it is level with the bar.

### Step 5: return the rows in order

We keep `job_id` and the largest line, sorted by `job_id`.

<figure data-figure="what-comes-back"></figure>

### The whole query

```sql
WITH per_job AS (
  SELECT job_id, MAX(copies) AS largest_copies, AVG(copies) AS avg_copies
  FROM print_lines
  GROUP BY job_id
),
best AS (
  SELECT MAX(avg_copies) AS best_avg FROM per_job
)
SELECT p.job_id, p.largest_copies
FROM per_job p CROSS JOIN best
WHERE p.largest_copies > best.best_avg
ORDER BY p.job_id;
```

`per_job` is step 1 and `best` is step 2. The average is never rounded: a best average of 4.5 must let a line of 5 through.

### In the interview

Say first that the best average is one number for the whole table, and that every job is tested against it. Then say that a job level with it stays out.

Test it on small tables:

- a job whose largest line equals the best average;
- a job with one line that holds the best average;
- a job that beats its own average but not the best one;
- a best average that is not a whole number;
- jobs that are all alike, and an empty table: both return no rows.

No column can be NULL here. If `copies` could be, `MAX` and `AVG` would skip those lines, so ask whether an unfilled line should count as zero. Some databases, such as SQL Server, give a whole number for `AVG` of a whole-number column. There, cast `copies` to a decimal first.

The query reads every line to build `per_job`, and then works on one row a job. The primary key's index holds the lines in `job_id` order, so grouping needs no sort. An index on `(job_id, copies)` lets the database answer from the index alone, but it still reads every entry.

A mid-level answer finds the one number first and uses the strict test. A senior answer also says that `per_job` is read twice. A database may keep its rows or work them out again, and the query plan shows which. A window function avoids the second read: `MAX(AVG(copies)) OVER ()` puts the best average on every job's row, and an outer query does the test.

### Check yourself

1. In step 1, why do we need both `MAX` and `AVG` for each job?
2. In step 2, why does job 62 pass against its own average, and why is that wrong?
3. In step 3, why does leaving out job 61 lower the bar?
4. In step 4, why does the `CROSS JOIN` add no rows?
5. In step 5, why does nothing come back when every line asks for the same number of copies?

## Best average from a sorted subquery

A subquery that returns one value can stand where a number would. This one sorts the jobs' averages from high to low and keeps the first. `HAVING` then compares each job's largest line with it.

<figure data-figure="sorted-first"></figure>

```sql
SELECT job_id, MAX(copies) AS largest_copies
FROM print_lines
GROUP BY job_id
HAVING MAX(copies) > (
  SELECT AVG(copies)
  FROM print_lines
  GROUP BY job_id
  ORDER BY AVG(copies) DESC
  LIMIT 1
)
ORDER BY job_id;
```

The subquery uses nothing from the outer query, so the database runs it once, not once for each job. If two jobs share the best average, either one gives the same number.

Choose it when you want one short query and no named steps. It groups the lines twice and sorts the averages only to use one of them, so the first approach does less work. It is also harder to extend: showing the best average in the result means writing the subquery again.
