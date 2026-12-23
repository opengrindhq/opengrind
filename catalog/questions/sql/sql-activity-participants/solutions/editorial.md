A library runs reading circles, and each circle has some number of readers. We want the circles whose number of readers is neither the lowest nor the highest.

Take five circles with nine joins between them. Nobody has joined Cedar yet.

<figure data-figure="meet"></figure>

The question is hard at the two ends. We must decide which circles may set them, and what to do when several circles share one.

## Count readers, then compare with the lowest and highest counts

### Step 1: count the readers of each circle

We need one row for each circle, with its number of readers. `JOIN` matches each circle to its joins, `GROUP BY circle_name` gathers them, and `COUNT(*)` counts them as `n`.

<figure data-figure="count-each"></figure>

Cedar has no joins, so it is gone before the counting starts. That is what the question wants: a circle with no readers is not counted. But a count alone doesn't tell us whether it is an end.

### Step 2: find the two ends

The ends are the lowest and the highest of these counts. We name step 1's rows `counts` with `WITH`, so that `MIN(n)` and `MAX(n)` can read them.

<figure data-figure="two-ends"></figure>

Cedar is not in `counts`, so it can't set an end. Now see what happens if we let it in, with a `LEFT JOIN` and `COUNT(j.join_id)`.

<figure data-figure="empty-circle"></figure>

One empty circle is enough to move the lowest count to zero. The circle that really has the fewest readers then slips into the answer. `COUNT(*)` is no cure after a `LEFT JOIN`: it counts Cedar's one row, so Cedar would seem to have a reader. We take both ends from circles with readers only.

### Step 3: keep the counts strictly between

`(SELECT MIN(n) FROM counts)` is a scalar subquery, a query that returns one value. It can stand in `WHERE` as if it were a number. We test every circle's `n` against both ends.

<figure data-figure="strict-tests"></figure>

The signs matter, because the ends are counts of real circles. At least one circle is always level with each end, and only `>` and `<` keep it out.

### Step 4: drop every circle that shares an end

It is tempting to skip the comparison: sort the circles, then drop one from each end. That works until two circles share the highest count.

<figure data-figure="tied-end"></figure>

The same happens at the low end. Comparing with the count handles both, however many circles share it.

### Step 5: allow for an empty answer

Sometimes no circle lies between the ends. The next picture uses other rows, where every circle has the same number of readers.

<figure data-figure="nothing-between"></figure>

An empty result is the right answer here. It is also right when only one or two circles have readers, because each of them is an end.

### The whole query

```sql
WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(*) AS n
  FROM reading_circles c
  JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
)
SELECT circle_name
FROM counts
WHERE n > (SELECT MIN(n) FROM counts)
  AND n < (SELECT MAX(n) FROM counts);
```

Every name in `circle_joins` is also in `reading_circles`, so grouping `circle_joins` alone gives the same counts. The join shows where empty circles are lost, and it would matter if we needed another column of the circle.

### In the interview

Say first that a circle with no readers is not counted, so it can't set the lowest count. Then say that every circle level with an end is left out, ties included.

Test it on small tables:

- a circle with no readers;
- two circles that share the highest count, and two that share the lowest;
- circles that all have the same count;
- only one or two circles with readers, and no joins at all.

No column can be NULL here. If readers could join a circle twice, count `COUNT(DISTINCT j.reader)` instead.

The query reads every join once to build `counts`, which has one row for each circle. An index on `circle_joins(circle_name)` lets the database count each circle from the index, already in order. It still reads every entry.

A mid-level answer takes both ends from the counted circles and uses strict tests. A senior answer also says that `counts` is read three times. A database may keep its rows or work them out again, and the query plan shows which. The next approach reads them once.

### Check yourself

1. In step 1, why does Cedar get no row at all?
2. In step 2, why does counting Cedar as zero let Acorn into the answer?
3. In step 3, how many circles would `>=` and `<=` drop, and why?
4. In step 4, why does dropping one row at each end keep Dune?
5. In step 5, why can two circles with readers never give a row?

## Attach the lowest and highest counts to each row

A window function works something out over many rows but keeps every row. With an empty `OVER ()` it looks at all of them, so each circle gets both ends beside its own count.

<figure data-figure="ends-on-each-row"></figure>

```sql
WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(*) AS n
  FROM reading_circles c
  JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
),
bounds AS (
  SELECT circle_name, n,
         MIN(n) OVER () AS lowest,
         MAX(n) OVER () AS highest
  FROM counts
)
SELECT circle_name
FROM bounds
WHERE n > lowest AND n < highest;
```

`WHERE` runs before window functions, so the ends must be worked out in one query and tested in the next. That is why `bounds` is a step of its own.

Choose it when the joins are many, because it reads `counts` only once. It also makes it easy to show the two ends in the result. The first approach has one idea less to explain.
