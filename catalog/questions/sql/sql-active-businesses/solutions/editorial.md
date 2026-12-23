A table keeps counts for venues: how many bookings, complaints and events each one had. We want the venues that are above average on at least two of these kinds.

Take three venues with seven counts between them. Not every venue has a row for every kind.

<figure data-figure="meet"></figure>

The question is hard because 16 bookings and 4 complaints can't be judged by the same number. Each kind has its own average, and each count must be compared with the right one.

## Join each row to its kind average

### Step 1: see why one average fails

It is tempting to take one average over the whole table and test every count against it. The picture runs that test on our seven rows.

<figure data-figure="one-average"></figure>

The answer comes out the wrong way round. An average that mixes kinds tells us which kinds have big numbers, not which venues do well. We need one average for each kind.

### Step 2: one average for each kind

`GROUP BY tally_kind` puts the rows of one kind together, and `AVG(tally_count)` gives one number for each group.

<figure data-figure="kind-averages"></figure>

A missing row is not a zero. Venue 31 has no events row, so it plays no part in the events average.

Now we have the right numbers to compare with. But grouping by kind has lost the venues: the new table has no `venue_id`.

### Step 3: put the average beside each row

We need the rows and the averages together. So we use step 2's query as a table inside `FROM`, and join it back to `venue_tallies` on `tally_kind`. An arrow leads from each average to the rows it belongs to.

<figure data-figure="beside"></figure>

Every row now holds all the comparison needs: a venue, its count and the average of that kind.

### Step 4: test the rows, then count for each venue

`WHERE t.tally_count > a.avg_count` keeps the rows that are above average. Then a second `GROUP BY`, this time on `venue_id`, counts them for each venue.

<figure data-figure="test-and-count"></figure>

Each venue has at most one row for a kind, so counting its kept rows counts its kinds. The condition on that count goes in `HAVING`, because `WHERE` runs before the groups exist. Without `HAVING`, venue 32 would come back with only one kind.

### Step 5: keep the test exact

Two small changes to the test look harmless. The picture runs each on the same seven rows.

<figure data-figure="exact-test"></figure>

With `>=`, venue 32 wrongly joins the answer. With a rounded average, venue 31 drops out and nothing comes back. So we use `>` and leave the average as it is.

### The whole query

```sql
SELECT t.venue_id
FROM venue_tallies t
JOIN (
  SELECT tally_kind, AVG(tally_count) AS avg_count
  FROM venue_tallies
  GROUP BY tally_kind
) a ON a.tally_kind = t.tally_kind
WHERE t.tally_count > a.avg_count
GROUP BY t.venue_id
HAVING COUNT(*) > 1
ORDER BY t.venue_id;
```

The query inside the brackets is step 2, and the join is step 3. `ORDER BY` puts the lowest `venue_id` first when several venues qualify.

### In the interview

Say first that each kind has its own average, so every row needs the average of its kind beside it. Then say that a level count does not pass.

Test it on small tables:

- a venue above average on one kind only;
- a venue above on one kind and level on another;
- a venue with no row for some kind;
- an average that is not a whole number;
- a kind with a single row, whose count is its own average, so it never passes;
- an empty table, which returns no rows.

No column can be NULL here. If `tally_count` could be, `AVG` would skip those rows, so ask whether an unknown count should be zero. Some databases, such as SQL Server, give a whole number for `AVG` of a whole-number column. There, cast `tally_count` to a decimal first.

The query reads the table twice: once for the averages, and once for the join. The averages are one row a kind, so the join stays cheap. An index on `(tally_kind, tally_count)` lets the database work out the averages from the index alone, but every entry is still read.

A mid-level answer finds the averages by kind, joins them back and counts with `HAVING`. A senior answer also knows the window function. `AVG(tally_count) OVER (PARTITION BY tally_kind)` puts the kind's average on every row with no join, and an outer query does the test. Often the table is then read once, but its rows must be sorted by kind.

### Check yourself

1. In step 1, why does venue 33 get in when it has the lowest count of every kind?
2. In step 2, why is the events sum divided by two and not by three?
3. In step 3, why does the join neither lose nor repeat a row?
4. In step 4, why is the test on the average in `WHERE` and the test on the count in `HAVING`?
5. In step 5, which venue does each change to the test get wrong?

## Count qualifying kinds for each venue

This query starts from the list of venues. For each one, it counts the rows that are above the average of their kind. The inner queries use values from the row outside them, which is called a correlated subquery.

<figure data-figure="venue-by-venue"></figure>

```sql
SELECT v.venue_id
FROM (SELECT DISTINCT venue_id FROM venue_tallies) v
WHERE (
  SELECT COUNT(*)
  FROM venue_tallies t
  WHERE t.venue_id = v.venue_id
    AND t.tally_count > (
      SELECT AVG(u.tally_count)
      FROM venue_tallies u
      WHERE u.tally_kind = t.tally_kind
    )
) > 1
ORDER BY v.venue_id;
```

The average must use the kind of the row being tested, `t.tally_kind`. Without that condition it is the single average of step 1.

Choose it when you also want the venues with a count of zero, since every venue stays in view. On a large table it is slower. The database may work out the same average again for every row of a kind, where the join does it once.
