A workshop says how many steps each job has, and keeps a record each time a step runs. We want the steps that never ran.

Here are the four jobs and five records we follow through the whole story.

<figure data-figure="tables"></figure>

By eye this is easy. In SQL it is not, because a missing step has no row in either table. A query can only filter rows it already has.

## Build the declared steps, then keep the unmatched ones

### Start from the records

The records are the only place that names a step, so it is tempting to start there. From each record, look at the next step. If the job has that step and it never ran, report it.

<figure data-figure="after-record"></figure>

BOX's gap comes back twice, once for each record of step 1. `DISTINCT` would hide that, but it can't bring KITE back. A job with no records gives this query no row to start from.

So we turn the question round. First write down every step that should exist, then ask which of them ran.

### Write down every step

`workshop_jobs` holds only a count. We need one row for each step up to that count. A recursive common table expression (CTE) can make them: a query that keeps adding rows made from its own last rows.

```sql
WITH RECURSIVE slots(job_code, step_number) AS (
  SELECT job_code, 1 FROM workshop_jobs WHERE step_count >= 1
  UNION ALL
  SELECT s.job_code, s.step_number + 1
  FROM slots s
  JOIN workshop_jobs j ON j.job_code = s.job_code
  WHERE s.step_number < j.step_count
)
```

The first `SELECT` runs once and gives round one. The second runs again and again, each time on the rows the last round added.

<figure data-figure="build"></figure>

### A job with no steps

The test `step_count >= 1` in round one is easy to forget. The second `SELECT` already checks the count, so the first one looks safe.

<figure data-figure="no-steps"></figure>

The count is checked only before a step is added to an earlier one. Round one has no earlier step, so it needs its own test.

### How far each list goes

Another shortcut is to build steps up to one fixed number for every job. It works on small examples. Here are two longer jobs, from another set of rows.

<figure data-figure="fixed-top"></figure>

Any fixed number fails once a job is longer. That is why the recursive part joins `workshop_jobs` and reads each job's own count.

### Match the job, not only the number

Back to our four jobs. We have every step, and now we drop those that ran. What makes a record belong to a step?

<figure data-figure="number-only"></figure>

LAMP's record of step 2 says nothing about BOX. A step is named by two columns, so the match needs both.

### Keep the steps with no record

`NOT EXISTS` keeps a row when a second query, run for that row, finds nothing. Here the second query looks for a record with the same job and the same number.

<figure data-figure="match"></figure>

It asks only whether a record is there, not how many. That is why BOX's repeated record changes nothing.

### The whole query

```sql
WITH RECURSIVE slots(job_code, step_number) AS (
  SELECT job_code, 1 FROM workshop_jobs WHERE step_count >= 1
  UNION ALL
  SELECT s.job_code, s.step_number + 1
  FROM slots s
  JOIN workshop_jobs j ON j.job_code = s.job_code
  WHERE s.step_number < j.step_count
)
SELECT s.job_code, s.step_number
FROM slots s
WHERE NOT EXISTS (
  SELECT 1 FROM step_entries e
  WHERE e.job_code = s.job_code AND e.step_number = s.step_number
)
ORDER BY s.job_code, s.step_number;
```

### In the interview

Say first that a missing step has no row, so you will build the full list of steps and then remove those that ran.

Test a job with no records, a job with 0 steps, a repeated record, a missing first step and a missing last step. Then test two jobs where only one ran a given step number. No column is NULL here, so there is no NULL case to handle.

The list has one row for each step of each job. With no index, each of those rows may scan all of `step_entries`. An index on `(job_code, step_number)` makes each check a quick lookup. The table stores no order we can rely on, so the final sort stays.

A mid-level candidate builds the list and matches on both columns. A senior candidate also explains why no query on the records alone can work, and names the index. They may add that some databases limit how many rounds a recursive query can run, which matters for very long jobs.

### Check yourself

1. Why can't a query that reads only the records find KITE's steps?
2. What does round two add, and which rows go on to round three?
3. What happens to MAP if round one takes every job?
4. Which gaps does a list with one fixed end lose?
5. Whose record hides BOX's step 2 when only the numbers are compared?
6. BOX has two records of step 1. Why does that not add a row?

## One number list crossed with the jobs

Instead of growing a list for each job, grow one list of numbers and share it. The join `numbers.n <= j.step_count` gives each job its own steps.

<figure data-figure="one-list"></figure>

```sql
WITH RECURSIVE numbers(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM numbers
  WHERE n < (SELECT MAX(step_count) FROM workshop_jobs)
)
SELECT j.job_code, numbers.n AS step_number
FROM workshop_jobs j
JOIN numbers ON numbers.n <= j.step_count
LEFT JOIN step_entries e
  ON e.job_code = j.job_code AND e.step_number = numbers.n
WHERE e.entry_id IS NULL
ORDER BY j.job_code, numbers.n;
```

Both match conditions sit in the `ON` of the left join. `entry_id` is never NULL in a real record, so a NULL there means that no record matched. Moved to `WHERE`, those conditions would drop every NULL row, which are the ones we want.

This is the better choice when the database already has a table of numbers, since nothing recursive is left to write. The cost is in the join: each job is compared with the numbers up to the longest job's count, even if that job is short.
