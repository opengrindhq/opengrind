A workshop logs its machines. When a process starts, one row goes into `press_log`, and when it ends, another. We want the average length of each machine's processes, in minutes.

<figure data-figure="log"></figure>

The hard part is that no single row knows how long a process took. We need one length for each process before we can average anything.

## Pair each start with its end, then average per machine

### Decide what to average

Take machine 12 and put its processes on a clock. A shortcut suggests itself: the machine's last end minus its first start.

<figure data-figure="clock"></figure>

That stretch tells us how long the machine was in use, idle time included. We want the average over processes.

### Pair the two rows of a process

The start and the end of a process sit in different rows of the same table. To put them side by side, we join the table to itself, a self-join. The log is read twice under two names, `s` for the start rows and `e` for the end rows.

<figure data-figure="pairing"></figure>

In the query, `WHERE s.phase = 'start'` keeps the starts. The join condition asks for `e.phase = 'end'`, the same `process_ref` and the same `machine_id`. No two processes share a `process_ref`, so it would be enough here. Adding the machine costs nothing, and it keeps the pairs right if two machines ever use the same name.

Every process has exactly one start and one end, so every start finds exactly one end.

P63's end was logged before its start. The join doesn't notice, because it looks at the values and not at the order of the rows.

### Don't trust the next entry

We could also sort a machine's entries by time and take the one after each start. `LEAD`, a window function that reads the next row, does that. It works while a machine runs one process at a time, with a pause before the next.

<figure data-figure="neighbour"></figure>

Two processes that overlap break it. So can two that run back to back: when one starts at the moment another ends, the two entries tie, and either may come first. The `process_ref` is what says which rows belong together, so we match on it.

### Turn the gap into minutes

Now each row has a start and an end, both stored as text. SQLite's `julianday` turns such a text into a number of days, and those can be subtracted.

<figure data-figure="minutes"></figure>

The stamps may carry fractions of a second, and P63's do. `strftime('%s', ...)` also gives a number we can subtract, but it counts whole seconds.

<figure data-figure="fractions"></figure>

The answer keeps three decimals of a minute, and the last one is less than a tenth of a second. So a lost fraction can show in the answer, even on a long process.

### Average, then round

We have one row for each process. `GROUP BY machine_id` collects the rows of one machine, and `AVG` averages their lengths.

<figure data-figure="averages"></figure>

Round once, at the end. Rounding each length first would put small errors into the average.

Here is the whole query. The first part, named `paired`, is a common table expression: a query with a name that the next one reads like a table.

```sql
WITH paired AS (
  SELECT s.machine_id AS machine_id,
         (julianday(e.stamp) - julianday(s.stamp)) * 1440.0 AS minutes
  FROM press_log s
  JOIN press_log e
    ON e.process_ref = s.process_ref
   AND e.machine_id = s.machine_id
   AND e.phase = 'end'
  WHERE s.phase = 'start'
)
SELECT machine_id,
       ROUND(AVG(minutes), 3) AS avg_minutes
FROM paired
GROUP BY machine_id
ORDER BY machine_id;
```

### In the interview

Say first what one row of your middle step means: one process, with its length. Then say how you know which two log rows make it.

Test it on small tables:

- two processes that overlap on one machine
- an idle gap between two processes
- a machine with one process, which must stay in the result
- stamps with fractions of a second
- an end logged before its start
- an empty log, which gives no rows

No column is `NULL` here, and every process has both rows. Ask what should happen if an end were missing. The plain join would drop that process without a word, and a machine with no other process would vanish.

The query reads the log once for the starts and looks up one end for each. An index on `(machine_id, process_ref)` makes each lookup direct. Without one, the database has to build its own lookup for the query or scan the log again for each start.

A mid-level answer pairs on `process_ref`, keeps the fractions and rounds last. A senior answer also explains why neither the machine's whole stretch nor the next entry works. It may add a shortcut: when every process has both rows, the average end minus the average start gives the same number, with no pairing. One missing row breaks that, and it can't give a median or a longest process.

### Check yourself

- Why is a machine's last end minus its first start not the average length?
- Which columns decide that two log rows belong together, and why not their order?
- When does taking the next entry give the right end, and when doesn't it?
- What does `julianday` return, and why do we multiply by 1440?
- What does machine 12's average divide by: its log rows or its processes?

## Collapse each process to one row, then average

The two rows of a process can also be brought together by grouping. `CASE` puts a row's stamp in a start column or an end column, and one group for each process folds the two rows into one. The table is read once, with no join.

<figure data-figure="folded"></figure>

```sql
SELECT machine_id,
       ROUND(AVG(minutes), 3) AS avg_minutes
FROM (
  SELECT machine_id,
         process_ref,
         (julianday(MAX(CASE WHEN phase = 'end' THEN stamp END))
          - julianday(MAX(CASE WHEN phase = 'start' THEN stamp END))) * 1440.0 AS minutes
  FROM press_log
  GROUP BY machine_id, process_ref
) per_process
GROUP BY machine_id
ORDER BY machine_id;
```

The inner query gives one length for each process, and the outer one averages them for each machine. So there are two `GROUP BY` steps, first by process and then by machine.

Prefer this one when the log is large and has no index that helps the join, or when a process has more phases, such as a pause. Each new phase is then one more column, not one more join. For two phases, the join is easier to read.
