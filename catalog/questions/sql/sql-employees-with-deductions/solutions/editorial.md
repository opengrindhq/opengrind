A bakery wants a list of bakers who worked fewer minutes than they owe. One table holds the bakers and the hours each must work. The other holds one row for each shift, with its start and end.

<figure data-figure="meet"></figure>

Joe has no shifts, so the shift table never mentions Joe, yet Joe belongs on the list. That is one hard part. The other is the rounding: each shift is rounded up on its own, before anything is added.

## Round each shift up, then total per baker

### Step 1: turn each shift into whole minutes

The times are stored as text, so we can't subtract them yet. `strftime('%s', clocked_in)` gives a time as a count of seconds, and `CAST(... AS INTEGER)` makes that count a number. End minus start is then the length of the shift in seconds.

Next we need minutes, rounded up. Dividing one whole number by another in SQLite rounds down, so the leftover seconds need help first.

<figure data-figure="ceiling"></figure>

`(seconds + 59) / 60` is the usual way to round up with whole numbers. One leftover second plus 59 makes a full minute. With no leftover, the extra 59 is not enough to reach the next minute, so nothing changes.

### Step 2: add the minutes for each baker

A baker can have many shifts, and we compare one total. `GROUP BY baker_id` collects each baker's rows, and `SUM(minutes)` adds them.

It is tempting to add the raw seconds and round at the end, since that rounds only once. Watch Amy.

<figure data-figure="totals"></figure>

Amy's two shifts each end in half a minute. Rounded alone, each half counts as a full minute. Added first, the two halves share one minute. Kim's total is the same both ways, so a quick test can miss this bug.

### Step 3: keep the baker with no shifts

The totals have no row for Joe, because there was nothing to add. So we start again from `bakers` and attach the totals to it.

<figure data-figure="keep"></figure>

We use the left join. The bakers table decides who can appear, and the totals only add a number.

### Step 4: compare in one unit, with no NULL

The totals are in minutes and `required_hours` is in hours. Compared as they are, Kim's 66 looks far above 2, and Kim is wrongly left out. Multiply the hours by 60 first.

Joe's total is the second problem. A comparison with NULL never gives true. `COALESCE(total, 0)` fixes that: it gives the total, or 0 when the total is NULL.

<figure data-figure="zero"></figure>

Write `COALESCE` in `WHERE` as well as in `SELECT`. `WHERE` runs before `SELECT`, so a 0 made only in `SELECT` comes too late to save Joe.

### Step 5: less than, not at most

One choice is left: what happens to a baker who worked exactly the time they owe.

<figure data-figure="strict"></figure>

### The whole query

Each step has its place: `per_shift` rounds, `totals` adds, and the last query keeps every baker and compares.

```sql
WITH per_shift AS (
  SELECT baker_id,
         (CAST(strftime('%s', clocked_out) AS INTEGER)
          - CAST(strftime('%s', clocked_in) AS INTEGER) + 59) / 60 AS minutes
  FROM shift_punches
),
totals AS (
  SELECT baker_id, SUM(minutes) AS worked_minutes
  FROM per_shift
  GROUP BY baker_id
)
SELECT b.name AS baker_name,
       COALESCE(t.worked_minutes, 0) AS worked_minutes
FROM bakers b
LEFT JOIN totals t ON t.baker_id = b.baker_id
WHERE COALESCE(t.worked_minutes, 0) < b.required_hours * 60;
```

The output shows only names, so it is easy to group by name. Names can repeat, and then two people share one total.

<figure data-figure="same-name"></figure>

### In the interview

Say first that the bakers table decides who can appear, and that a baker with no shifts has 0 minutes. Then say that each shift is rounded before the sum. Those two sentences settle the shape of the query.

Test small tables by hand: a baker with no shifts, two shifts that each end in half a minute, and a baker who worked exactly the required time. Add a baker who owes 0 hours. That baker is never returned, because no total is below 0.

The query reads every shift once, groups the shifts by baker, and matches the totals to the bakers. An index is a sorted copy of some columns that saves reading the whole table. One on `shift_punches(baker_id, clocked_in, clocked_out)` holds all the query needs, already in baker order, so the grouping needs no sort. The shifts are still all read, because a total needs every one of them.

At mid level, get the rounding, the left join and the 0 right. At senior level, also say why the test on the total can't run before the grouping. Explain too where a date filter would go if the table held many months: inside `per_shift`, so a baker with no shifts that month still stays.

### Check yourself

1. In step 1, what does `(seconds + 59) / 60` give for 60 seconds, and for 61?
2. In step 2, why does adding first give Amy a smaller total, while Kim's stays the same?
3. In step 3, which table decides who can appear, and what does Joe's row hold after the join?
4. In step 4, why is a 0 made only in `SELECT` too late for Joe?
5. In step 5, which baker changes sides when `<` becomes `<=`?

## Work out each total inside the row

We can also ask the question one baker at a time. For each row of `bakers`, a subquery (a query inside the query) adds up that baker's rounded minutes. It runs once for each baker, using that baker's id.

No join can drop Joe here, because every baker gets a subquery. But `SUM` over no rows is NULL, so the 0 is still needed, this time around the `SUM`.

```sql
SELECT x.name AS baker_name,
       x.worked AS worked_minutes
FROM (
  SELECT b.name AS name,
         b.required_hours AS required_hours,
         (SELECT COALESCE(SUM((CAST(strftime('%s', p.clocked_out) AS INTEGER)
                               - CAST(strftime('%s', p.clocked_in) AS INTEGER) + 59) / 60), 0)
          FROM shift_punches p
          WHERE p.baker_id = b.baker_id) AS worked
  FROM bakers b
) x
WHERE x.worked < x.required_hours * 60;
```

The outer query gives the total a name, `worked`, so the test and the output can both use it.

This is a good choice when you need only a few bakers and `shift_punches(baker_id)` has an index: each subquery goes straight to one baker's shifts. For the whole bakery, the first query is better. It reads the shifts once, while this one may read the whole shift table again for every baker when there is no index.
