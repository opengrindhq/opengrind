A bike-share wants to test claims about its stations, such as "Hazel has more bikes than Aspen". Each claim is one check, and the answer says whether it holds.

We follow three stations and five checks to the end.

<figure data-figure="meet"></figure>

Two things make this hard. A check's two counts sit in two different rows of `stations`. And `op` is only text until the query says which test it stands for.

## Join each side, then pick the comparison by operator

### Step 1: find the left count

A check holds names, and we can only compare counts. So we look up the left name first. A `JOIN` puts a row of `stations` beside each check when the name matches.

<figure data-figure="left-count"></figure>

The letter `l` is an alias, a short name for this use of the table. `l.bikes` means the bike count of the left station. Several checks may find the same station, and each gets its own copy of the count.

### Step 2: why one lookup can't serve both names

The right count is still missing. It is tempting to add the right name to the same `ON`:

```sql
JOIN stations s ON s.station_name = c.left_station
               AND s.station_name = c.right_station
```

<figure data-figure="one-row-two-names"></figure>

`ON` is tested against one row of `stations` at a time, and one row has one name. Two different stations need two rows.

### Step 3: join the table a second time

A query may read the same table twice, if each use has its own alias. We keep `l` for the left name and add `r` for the right one.

<figure data-figure="right-count"></figure>

The two joins never drop or repeat a check, for two reasons. Every name in `checks` is in `stations`, so no check is dropped. And `station_name` is unique, so no check comes back twice. In the second check both names are Aspen. Then `l` and `r` both find Aspen's row, and that is fine.

### Step 4: let op choose the test

The rows now hold everything we need. What is left is to turn `op` into a real comparison. `CASE` does this: it reads a value and picks the branch written for it. We write one branch for each sign.

<figure data-figure="choose-test"></figure>

Inside each branch a second `CASE` writes the text `'true'` or `'false'`. The comparison alone would not do: SQLite shows it as 1 or 0.

### Step 5: check the tie and the sides

Two small slips give a query that runs and is wrong on only some rows.

<figure data-figure="slips"></figure>

A tie catches the first slip, and a less-than check between unequal counts catches the second. Test both before you say you are done.

### The whole query

```sql
SELECT c.check_id,
       c.left_station,
       c.op,
       c.right_station,
       CASE c.op
         WHEN '>' THEN CASE WHEN l.bikes > r.bikes THEN 'true' ELSE 'false' END
         WHEN '<' THEN CASE WHEN l.bikes < r.bikes THEN 'true' ELSE 'false' END
         WHEN '=' THEN CASE WHEN l.bikes = r.bikes THEN 'true' ELSE 'false' END
       END AS holds
FROM checks c
JOIN stations l ON l.station_name = c.left_station
JOIN stations r ON r.station_name = c.right_station
ORDER BY c.check_id;
```

### In the interview

Say first that each check needs two rows of `stations`, one for each name. Then say that `op` picks the test. Write the two joins, look at the rows, and only then write the `CASE`.

Test it on small tables:

- two stations with equal counts, asked with each of the three signs;
- a negative count against zero, and against another negative;
- a check that names the same station twice;
- an empty `checks` table, which must return nothing.

NULLs can't cause trouble here, since no column holds one. If a count could be NULL, every comparison with it would be NULL, and the `ELSE` would turn that into `'false'`. Ask whether that is the answer they want.

The query reads each check once and looks up two stations. `station_name` is the primary key, so it already has an index, and each lookup goes straight to its row. The work grows with the number of checks.

A mid-level answer joins the table twice and gets the ties right. A senior answer also explains why the joins can't drop or repeat a check, and says what an unknown sign would return: this `CASE` has no branch for it, so `holds` would be NULL.

### Check yourself

1. In step 1, why can two checks find the same row of `stations`?
2. In step 2, why does only the second check come back?
3. In step 3, what would happen to the checks if two stations could share a name?
4. In step 4, which of the three tests is used for the fourth check, and what would the others have said?
5. In step 5, which check changes when `>` becomes `>=`, and why not the third one?

## One condition per operator in a single test

The two joins stay the same. In place of a branch for each sign, we write one condition with three parts.

<figure data-figure="one-condition"></figure>

`iif` is SQLite's short form of a `CASE` with one test: it returns its second value when the test is true, and its third when it isn't.

```sql
SELECT c.check_id,
       c.left_station,
       c.op,
       c.right_station,
       iif((c.op = '>' AND l.bikes > r.bikes)
        OR (c.op = '<' AND l.bikes < r.bikes)
        OR (c.op = '=' AND l.bikes = r.bikes), 'true', 'false') AS holds
FROM checks c
JOIN stations l ON l.station_name = c.left_station
JOIN stations r ON r.station_name = c.right_station
ORDER BY c.check_id;
```

This is shorter, and it writes `'true'` and `'false'` only once. The same condition also works in a `WHERE`, so it is the better choice when you want only the checks that hold.

It has one weak spot. A sign it doesn't know makes every part false, so a mistyped `op` looks like a check that failed. The `CASE` gives NULL there, which is easier to notice. Prefer the `CASE` when every check must be reported.
