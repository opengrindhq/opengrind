A lighthouse logs the oil in its lamp tank, and some checks have no reading. We want each of those checks to show the last reading made before it.

<figure data-figure="log"></figure>

The reading to copy can be any number of rows back. A missing check doesn't say how far, and that is what makes the question hard.

## Group each reading with the checks after it

### Copying from the row above falls short

The first idea is to copy from the row just above. `LAG` can do that. It is a window function: it reads other rows near the current one, and it keeps every row. `COALESCE` then returns the first of its values that isn't `NULL`, so a check with a reading keeps its own.

<figure data-figure="row-above"></figure>

`LAG` always looks one row up, however long the gap is. Adding a 0 at the end only hides the rows it missed, and it fills the start of the log too. In this log 0 has a meaning of its own: an empty tank.

### Count the readings so far

A missing check needs something it shares with its reading and with no other reading. A running count gives us that. For each check, we count the readings from the start of the log down to that check.

<figure data-figure="reading-count"></figure>

`ORDER BY check_no` inside `OVER` sets the order of the log. `ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW` means every row from the first to this one. We count `oil_level`, not `*`. `COUNT(*)` would count the missing checks too, and then every check would get a number of its own.

### Take the one reading in each group

Each missing check now has the same number as the reading it needs. So the rows with one number form a group, and the group holds the value to copy.

<figure data-figure="one-each"></figure>

`MAX` here doesn't look for a large value. It is a way to pick the only value in the group. `MIN` would give the same answer.

### Why the groups matter

It is tempting to drop the groups. A check with a reading keeps it, and a missing check takes the highest of all the earlier readings. That works only while the level never falls.

<figure data-figure="highest"></figure>

Here is the whole query.

```sql
WITH grouped AS (
  SELECT check_no,
         oil_level,
         COUNT(oil_level) OVER (
           ORDER BY check_no
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
         ) AS reading_no
  FROM lamp_checks
)
SELECT check_no,
       MAX(oil_level) OVER (PARTITION BY reading_no) AS filled_level
FROM grouped
ORDER BY check_no;
```

`WITH` names the first result so the second part can read it. We need two parts because one window function can't use another's result in the same `SELECT`.

### In the interview

Say the rule first: a missing check takes the latest reading before it, however far back that is. Then ask what a check shows when nothing comes before it.

Test it on small tables. Try two missing checks in a row, a log that starts with a missing check, a level that falls, a real reading of 0, a log with no readings at all, and an empty table.

The query reads the table once. The running count needs the rows in `check_no` order, and the primary key already gives that order. The second window needs the rows of each group together, and the result must come back in `check_no` order. Each of those can cost a sort.

A mid-level answer handles a gap of any length and leaves the start of the log empty. A senior answer also says why `MAX` is safe inside a group, and what each window costs. Some databases let `LAG` or `LAST_VALUE` skip `NULL` with `IGNORE NULLS`, which does this in one step. SQLite doesn't.

### Check yourself

- Which row does `LAG` read for the second missing check in a row, and what does it find?
- Why does a missing check get the same number as the reading before it?
- What would `COUNT(*)` give in place of `COUNT(oil_level)`?
- Why can `MAX` never pick the wrong reading inside a group?
- Which checks land in the group with no reading, and what do they show?

## Look back for the nearest earlier reading

We can also write the rule almost as we say it. For each missing check, take the earlier checks that have a reading, put the latest first, and keep one.

<figure data-figure="look-back"></figure>

```sql
SELECT c.check_no,
       COALESCE(c.oil_level, (
         SELECT p.oil_level
         FROM lamp_checks AS p
         WHERE p.check_no < c.check_no
           AND p.oil_level IS NOT NULL
         ORDER BY p.check_no DESC
         LIMIT 1
       )) AS filled_level
FROM lamp_checks AS c
ORDER BY c.check_no;
```

It is easier to read, and it works where window functions are missing. With the primary key on `check_no`, each search starts just above the missing check and stops at the first reading. So it is quick when gaps are short. In a long gap, every missing check walks back over the ones before it, and the grouped query wins.
