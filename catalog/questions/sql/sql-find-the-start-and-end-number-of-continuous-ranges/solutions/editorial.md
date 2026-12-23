A lab logs each reading under a whole number, its id. Some numbers were never logged. We want the first and last id of every unbroken run.

<figure data-figure="tables"></figure>

You can see the runs by eye, but no column names them. The whole difficulty is to make a value that is the same along one run and different in every other.

## Subtract the place from each id

### Compare each id with its place

A run goes up by one at each step. So does something else: the place of each row when the ids are sorted. Let us put the two side by side.

`ROW_NUMBER() OVER (ORDER BY log_id)` gives every row its place. It is a window function, which means it reads other rows to work out a value but keeps every row.

<figure data-figure="places"></figure>

Inside a run the id and the place climb together, so the distance between them holds still. A missing id makes the id jump while the place takes its usual step. The difference then grows by the number of ids that are missing.

The value itself has no meaning. All that matters is that it is equal inside a run and larger in the next one.

The rise cannot do this job on its own. It is the same small step inside every run, so grouping by it would mix the runs together.

### Make one row for each run

Now each row carries a value that names its run. `GROUP BY` on that value gathers the run into one row, and `MIN` and `MAX` read its two ends.

<figure data-figure="groups"></figure>

The difference has to be worked out in an inner query. A `GROUP BY` runs before window functions do, so it cannot use one from its own `SELECT`.

### Break on every missing id

Another way in is to look at the rise from the previous id, and start a new run where it is too big. The common slip is to set "too big" one step too high.

<figure data-figure="wide-test"></figure>

Subtracting the place needs no such limit. Even one missing id changes the difference.

### Keep the id that stands alone

A run sounds like several ids, so it is tempting to filter out groups of one.

<figure data-figure="alone"></figure>

The statement says a run can be a single id. Its first and last id are then the same number.

### Let a run be any length

Some people walk up each run one id at a time with a recursive query, one that reads its own last result. They often add a limit so that it cannot go on for ever. The next picture uses another table, which holds one long run.

<figure data-figure="limit"></figure>

The walk already stops by itself when the next id is not in the table. A limit only cuts real runs short.

Here is the whole query.

```sql
SELECT MIN(log_id) AS range_start,
       MAX(log_id) AS range_end
FROM (
  SELECT log_id,
         log_id - ROW_NUMBER() OVER (ORDER BY log_id) AS grp
  FROM logged_ids
) t
GROUP BY grp
ORDER BY range_start;
```

### In the interview

Say what a break is first: any missing id, even one. Then say why the id minus its place names a run, before you write the query. This kind of problem is called gaps and islands, and the runs are the islands.

Test it on small tables. Try one missing id between two runs, an id that stands alone, a run that crosses zero, and an empty table. `log_id` is never `NULL` and never repeats. If ids could repeat, the place would go up while the id stood still, so you would number distinct ids instead.

The query reads the table once. The primary key already keeps the ids in order, so numbering them needs no sort. The database still has to gather the groups and order the result. No extra index helps, because every id must be read.

A mid-level answer gets the runs right, with the lone id kept. A senior answer also explains why two runs can never share a difference, and what the query costs on a large table.

### Check yourself

- Why does the id minus its place stay the same along a run?
- Why can two different runs never have the same difference?
- What would you get if you grouped by the rise from the previous id?
- What do `MIN` and `MAX` return for an id that stands alone?
- Why must the difference be worked out in an inner query?

## Pair each start with the nearest end

You can also find the two ends of a run directly. An id starts a run when the number just before it is missing. It ends a run when the number just after it is missing. Then each start needs its own end, which is the nearest one at or after it.

<figure data-figure="pairing"></figure>

```sql
SELECT s.log_id AS range_start,
       MIN(e.log_id) AS range_end
FROM (
  SELECT a.log_id
  FROM logged_ids a
  WHERE NOT EXISTS (SELECT 1 FROM logged_ids b WHERE b.log_id = a.log_id - 1)
) s
JOIN (
  SELECT a.log_id
  FROM logged_ids a
  WHERE NOT EXISTS (SELECT 1 FROM logged_ids b WHERE b.log_id = a.log_id + 1)
) e ON e.log_id >= s.log_id
GROUP BY s.log_id
ORDER BY s.log_id;
```

It beats the numbering when the database has no window functions. It is also easy to explain, since each part finds something you can point at. It costs more when there are many runs, because every start is paired with every later end.
