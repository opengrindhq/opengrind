A bike-share keeps rider profiles in one table and balances in another. Some riders are in only one of them, and we want those riders' ids.

Here are the tables we follow to the end, with the answer worked out by hand.

<figure data-figure="two-tables"></figure>

The hard part is that a rider can be missing from either table, so one search is not enough.

## Two anti-joins, stacked

### A plain join finds the wrong riders

The tables share `rider_id`, so a join is the first idea. A plain `JOIN` keeps a rider only when both tables have a row with that id.

<figure data-figure="plain-join"></figure>

The riders we want are the ones the join drops. We need a way to notice that no partner was found.

### Start from the profiles

Take one profile at a time and look for its balance row. A query inside another query does the looking, and is called a subquery:

```sql
SELECT 1 FROM rider_balances b WHERE b.rider_id = p.rider_id
```

The `1` is a filler. We only care whether a row comes back. `NOT EXISTS (...)` is true when none does.

Keeping the rows that have no partner is called an anti-join. Here it is on our profiles.

<figure data-figure="first-direction"></figure>

This is half the answer. A query that starts from the profiles can never return a rider without one.

### Start from the balances

The other half is the same test with the tables swapped. Take one balance row at a time and look for its profile.

<figure data-figure="second-direction"></figure>

Now each kind of missing rider is on a list.

### Stack the lists and sort

`UNION ALL` puts the rows of one query under the rows of another. `UNION` would also remove repeats, but these two lists can't share a rider.

<figure data-figure="stack-and-sort"></figure>

Without `ORDER BY`, the database may return the rows in any order. It goes once, at the very end, and sorts both lists together.

### The whole query

`WITH` gives each list a name, so the last lines read as the plan does.

```sql
WITH only_profiles AS (
  SELECT p.rider_id
  FROM rider_profiles p
  WHERE NOT EXISTS (SELECT 1 FROM rider_balances b WHERE b.rider_id = p.rider_id)
),
only_balances AS (
  SELECT b.rider_id
  FROM rider_balances b
  WHERE NOT EXISTS (SELECT 1 FROM rider_profiles p WHERE p.rider_id = b.rider_id)
)
SELECT rider_id FROM only_profiles
UNION ALL
SELECT rider_id FROM only_balances
ORDER BY rider_id;
```

### In the interview

Say first that a rider can be missing from either side, so you will search in both directions. Then ask whether a NULL amount counts as a balance row. It does, so the test must be about the row.

Test it on small tables:

- a rider with only a balance row, whom a query from the profiles never sees;
- a rider in both tables with a NULL amount, who must stay out;
- two tables with the same riders, which must return nothing;
- one empty table, where every rider in the other is returned;
- a rider with only a profile whose id is larger than that of a rider with only a balance row, so a missing sort shows.

The query reads each table once from start to end, and looks up one id in the other table for each row. `rider_id` is the primary key of both tables, the column that identifies each row, so it already has an index. Each lookup is short, and no new index is needed.

A mid-level answer checks both directions and explains why a rider in both tables fails both tests. A senior answer also explains why `UNION ALL` is safe here. It then compares the query with a `FULL JOIN`, which keeps every row of both tables, matched or not. You keep the rows where either id is NULL, and take the id that is there with `COALESCE(p.rider_id, b.rider_id)`. It is shorter, but not every database has it.

### Check yourself

- Why does a plain join return Bo and Cy, and neither of the riders we want?
- Which rider does the search from the profiles miss, and why can't a better `WHERE` bring that rider back?
- What does the search from the balances find for Cy, whose amount is NULL?
- Why can no rider be on both lists?
- In what order do the rows come out if you leave out `ORDER BY`?

## Left join each way, then stack

There is another way to write each search. A `LEFT JOIN` keeps every row of the table named first. Where nothing matches, it fills the other table's columns with NULL. So a NULL can mark a missing row, if you test the right column.

<figure data-figure="blank-amount"></figure>

After the join, a NULL amount can mean two things: no balance row, or a row with no amount yet. A NULL `b.rider_id` means only the first. The same join with the tables swapped finds the other riders.

<figure data-figure="both-left-joins"></figure>

```sql
SELECT rider_id
FROM (
  SELECT p.rider_id AS rider_id
  FROM rider_profiles p
  LEFT JOIN rider_balances b ON b.rider_id = p.rider_id
  WHERE b.rider_id IS NULL
  UNION ALL
  SELECT b.rider_id AS rider_id
  FROM rider_balances b
  LEFT JOIN rider_profiles p ON p.rider_id = b.rider_id
  WHERE p.rider_id IS NULL
) AS missing
ORDER BY rider_id;
```

This form is handy while you explore: run one join without its `WHERE`, and you see each row beside its match. The lookups are the same as before, so the speed is about the same. `NOT EXISTS` says what we mean more directly, and it has no column to get wrong.
