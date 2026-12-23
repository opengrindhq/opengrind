A school wants its pupils in a report with one column for each district. Harbour's names go in the first column, hillside's in the second and riverside's in the third, each sorted by name.

<figure data-figure="pupils"></figure>

The names on one row have nothing to do with each other. They share a row only because each has the same place in its own list, and the table doesn't store that place. So we have to work it out first.

## Number names inside each district, then line up positions

### Number the names in each list

We need a number for each name that says how far down its own list it is. A window function computes a value for each row from a group of related rows, and it keeps every row.

`PARTITION BY home_district` makes the groups, one list for each district. `ORDER BY pupil_name` inside `OVER` sorts each list, and `ROW_NUMBER` counts down it. We call the number `pos`. Names are unique, so there are no ties to break.

<figure data-figure="numbering"></figure>

The order inside `OVER` decides everything here. Ordering by `pupil_id` gives numbers too, but they follow the order pupils were added.

### Make one row for each position

The report needs a row for position 1, one for position 2, and so on. We make those rows first, so that none depends on one district's list. We build them with a recursive query, one that keeps adding a row made from the last. It starts at 1 and adds one each time, up to the number of pupils.

That is usually too many rows. The longest list decides how many we keep.

<figure data-figure="positions"></figure>

On an empty table there is no longest list, so the limit is `NULL`. No row passes a comparison with `NULL`, and the report is empty, as it should be.

### Attach the names

Now a `LEFT JOIN` gives each position the names that carry its number. In the query the `WHERE` comes after this join. It tests only `n`, so filtering first, as the pictures do, gives the same rows.

<figure data-figure="match"></figure>

### Turn the districts into columns

The join gives one row for each name, and we want one row for each position. Two steps do it. A `CASE` for each district puts the name in its own column, and gives `NULL` for a name from another district. Then `GROUP BY` folds the rows of one position together, and `ORDER BY` puts the positions in order.

<figure data-figure="pivot"></figure>

`MAX` is not looking for a largest name here. Each district has at most one name at a position, so `MAX` picks the only one there is. `MIN` would do the same.

### Take the limit from the longest list

A common slip is to let one district decide the rows, often harbour because its column comes first. It works whenever harbour happens to be the longest.

<figure data-figure="short-limit"></figure>

Joining the other lists to harbour's list with a `LEFT JOIN` fails in the same way.

### A district with no pupils

The report must keep a column for a district even when nobody lives there.

<figure data-figure="empty-district"></figure>

### The whole query

```sql
WITH RECURSIVE slots(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM slots WHERE n < (SELECT COUNT(*) FROM pupils)
),
ranked AS (
  SELECT home_district AS district,
         pupil_name AS name,
         ROW_NUMBER() OVER (PARTITION BY home_district ORDER BY pupil_name) AS pos
  FROM pupils
)
SELECT slots.n AS position,
       MAX(CASE WHEN ranked.district = 'harbour' THEN ranked.name END) AS harbour,
       MAX(CASE WHEN ranked.district = 'hillside' THEN ranked.name END) AS hillside,
       MAX(CASE WHEN ranked.district = 'riverside' THEN ranked.name END) AS riverside
FROM slots
LEFT JOIN ranked ON ranked.pos = slots.n
WHERE slots.n <= (SELECT MAX(c) FROM (SELECT COUNT(*) AS c FROM pupils GROUP BY home_district))
GROUP BY slots.n
ORDER BY slots.n;
```

### A shorter form

The longest list has a name at every position. So `ranked` already holds every number the report needs, and we can group it directly. Drop `slots`, the join and the `WHERE`, and the rows are the same.

```sql
WITH ranked AS (
  SELECT home_district AS district,
         pupil_name AS name,
         ROW_NUMBER() OVER (PARTITION BY home_district ORDER BY pupil_name) AS pos
  FROM pupils
)
SELECT pos AS position,
       MAX(CASE WHEN district = 'harbour' THEN name END) AS harbour,
       MAX(CASE WHEN district = 'hillside' THEN name END) AS hillside,
       MAX(CASE WHEN district = 'riverside' THEN name END) AS riverside
FROM ranked
GROUP BY pos
ORDER BY pos;
```

This is the one to write in an interview, once you can say why no position is missing. The list of positions is worth its extra lines when the report must have a fixed number of rows, such as ten, even if every list is shorter.

### In the interview

Say two things before you write. A name's row is its place inside its own district, and the longest list decides how many rows there are.

Test it on small tables: ids that are not in name order, harbour as the shortest list, a district with nobody in it, one pupil, and no pupils. No column holds `NULL` and no two names are equal, so neither needs a test.

The numbering reads each pupil once and sorts them by district and name. An index on district and name gives them already in that order, which can remove the sort. The list of positions reads the table twice more to count pupils, and the shorter form avoids that.

A mid-level answer numbers each list and folds the rows with `MAX`. A senior answer also takes the row count from the longest list without being asked, and says when the list of positions can go.

### Check yourself

- What does `PARTITION BY` change about where the count starts?
- Why does ordering by `pupil_id` put names on the wrong rows?
- What decides how many rows the report has?
- After the join, why are there still several rows for one position?
- Why can `MAX` pick a name without losing another?
- Where does the `NULL` in a short list come from?

## Find the name at each position by counting

We can also find a name's place without `ROW_NUMBER`, by counting. If two hillside names sort before a name, that name is third.

<figure data-figure="counting"></figure>

So for each position and each district, look for the name with exactly one fewer names before it than the position. When no name fits, the lookup returns `NULL`, which is what a short list needs. This works because names are unique: two equal names would have the same count.

```sql
WITH RECURSIVE slots(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM slots WHERE n < (SELECT COUNT(*) FROM pupils)
)
SELECT slots.n AS position,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'harbour'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'harbour' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS harbour,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'hillside'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'hillside' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS hillside,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'riverside'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'riverside' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS riverside
FROM slots
WHERE slots.n <= (SELECT MAX(c) FROM (SELECT COUNT(*) AS c FROM pupils GROUP BY home_district))
ORDER BY slots.n;
```

It is useful where window functions are missing. On big tables it is much slower, because it counts a district's names again for every name and every position.
