A workshop pays its yard workers by the week. We want the workers who are on the same pay as somebody else, with a number for each shared pay.

<figure data-figure="workers"></figure>

Two jobs are hidden in one sentence: leave out the workers paid alone, and number the pays that remain. The hard part is doing them in the right order.

## Keep shared pays, then number them

### Count the workers on each pay

One row alone can't tell us whether a pay is shared. We have to look at the other rows with the same pay.

A window function does this. It computes a value for each row from a group of related rows, and it keeps every row. We need that here, because the result lists workers, not pays.

<figure data-figure="holders"></figure>

The filter can't sit in the same `SELECT` as the count, because the database applies `WHERE` before it computes window functions. So the count goes in a `WITH`, a named step that runs first. The next step reads its rows and filters on `same_pay`.

### Number the pays that are left

Now each remaining worker needs a band number. Three functions can number rows by pay, from the lowest up, each with `OVER (ORDER BY weekly_pay)`. They differ only when two rows have the same pay, and here every pay is on at least two rows.

<figure data-figure="three-ways"></figure>

`DENSE_RANK` is the one that numbers pays. The other two number rows, or places among the rows.

### Drop before you number

`DENSE_RANK` leaves no gaps among the rows it sees. So it matters which rows it sees. It is tempting to compute the count and the band side by side in one step, then filter at the end.

<figure data-figure="too-early"></figure>

The filter removes rows, but it never renumbers the rows that stay. So the drop must run before the numbering, and we give it its own `WITH` step to make that order plain. A `WHERE` beside `DENSE_RANK` in the last `SELECT` would also run first, as long as the count comes from an earlier step.

### Sort each band by worker number

The question fixes the order: `band_no` first, then `worker_no`. In the rows so far, the names and the worker numbers happen to run the same way. A sort by name would look right and still be wrong, so here is a table where they run in opposite directions.

<figure data-figure="inside-a-band"></figure>

Here is the whole query.

```sql
WITH sized AS (
  SELECT worker_no, worker_name, weekly_pay,
         COUNT(*) OVER (PARTITION BY weekly_pay) AS same_pay
  FROM yard_workers
),
shared AS (
  SELECT worker_no, worker_name, weekly_pay
  FROM sized
  WHERE same_pay >= 2
)
SELECT worker_no, worker_name, weekly_pay,
       DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
FROM shared
ORDER BY band_no, worker_no;
```

On the first table it returns these rows.

<figure data-figure="answer"></figure>

### In the interview

Say the order of the steps before you write: count, drop, number, sort. Then say why the drop comes before the numbering, with a pay held by one worker as the example.

Test it on small tables:

- a pay held alone below the first shared pay, and another between two shared pays;
- a pay held by three workers, not just two;
- a table where every pay is different, which must return nothing;
- one worker, and an empty table;
- names that sort the other way from the worker numbers.

No column is `NULL` here. If a pay could be missing, `PARTITION BY` would put all the missing pays in one group, so two such workers would look like a shared pay. You would filter them out first.

The query reads the table once. The count needs equal pays together, and the numbering needs pays in order, so one sort by pay can serve both. An index on `weekly_pay`, a sorted list of its values, can replace that sort. The final sort by band and worker number is still there.

A mid-level answer drops the workers paid alone and picks `DENSE_RANK`. A senior answer also explains why numbering first leaves gaps, and what the index saves.

### Check yourself

1. Why does the count use `PARTITION BY` and not `GROUP BY`?
2. Why do Eli, Fay and Gil all get the same count, and what does Dee get?
3. After the drop, which number does `RANK` give the second shared pay, and why?
4. If we number first and drop after, which band numbers are missing, and who took them?
5. Which rows would come out in the wrong order if we sorted a band by name?

## Find shared pays, then join back

We can also start from the pays and add the workers at the end.

<figure data-figure="join-back"></figure>

After the `GROUP BY`, each pay is on one row, so there are no ties left. `ROW_NUMBER` or `RANK` would give the same numbers here. `DENSE_RANK` still says best what we mean.

```sql
WITH shared AS (
  SELECT weekly_pay
  FROM yard_workers
  GROUP BY weekly_pay
  HAVING COUNT(*) >= 2
),
banded AS (
  SELECT weekly_pay, DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
  FROM shared
)
SELECT w.worker_no, w.worker_name, w.weekly_pay, b.band_no
FROM yard_workers w
JOIN banded b ON b.weekly_pay = w.weekly_pay
ORDER BY b.band_no, w.worker_no;
```

It reads the table twice, once to count and once to join. It beats the first query when few pays are shared and `weekly_pay` has an index. The count then reads only the index, and the join looks up only the workers it needs. It is also easier to extend when you want a fact about each pay, such as how many workers are on it.
