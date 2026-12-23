A bakery wants to know which of its bakers have never supplied Riverside Cafe.

We follow three bakers, Ada, Ben and Dev, and four runs.

<figure data-figure="meet"></figure>

The word "never" makes this hard. It is about all of a baker's runs at once, while `WHERE` looks at one row at a time.

## Check each baker for a Riverside run

### Step 1: why filtering the runs fails

A common first try joins the bakers to their runs. Then it keeps the runs that did not go to Riverside Cafe: `WHERE r.cafe_name <> 'Riverside Cafe'`.

<figure data-figure="other-cafe"></figure>

That query answers a different question: who made a run to some other cafe? We need to ask about each baker, not about each run.

### Step 2: look for one Riverside run

So we go through the bakers one at a time and look for a run that rules the baker out. It must carry the baker's id and go to Riverside Cafe.

In SQL this is a subquery that uses a column of the outer row, called a correlated subquery:

```sql
SELECT 1
FROM supply_runs r
WHERE r.baker_id = b.baker_id
  AND r.cafe_name = 'Riverside Cafe'
```

Here `b` is the baker being checked. The picture shows the two tests in turn: first the cafe, then the id.

<figure data-figure="compare"></figure>

Only the existence of a row matters, so the subquery selects a plain `1`.

### Step 3: keep the bakers with nothing found

`EXISTS` is true when its subquery finds at least one row. `NOT EXISTS` is the opposite, and it is what "never" means.

<figure data-figure="decide"></figure>

A baker with five Riverside runs is left out just like a baker with one. The check asks whether a run is there, not how many.

### Step 4: be careful with a list of ids

The same idea can be written as a list: keep a baker whose id is `NOT IN` the ids of the Riverside runs. It works until one of those runs has no baker recorded.

<figure data-figure="list-check"></figure>

This bug is easy to miss, because the query is right on every table without such a run. `NOT EXISTS` asks only whether some comparison is true, so a NULL can't hurt it.

### Step 5: one row for each baker

People who start from a join often add `DISTINCT` to remove repeated names. Here no baker repeats, because each row of `bakers` is checked once. Two different bakers can still share a name, and `DISTINCT` would merge them.

<figure data-figure="two-bens"></figure>

### The whole query

```sql
SELECT b.baker_name
FROM bakers b
WHERE NOT EXISTS (
  SELECT 1
  FROM supply_runs r
  WHERE r.baker_id = b.baker_id
    AND r.cafe_name = 'Riverside Cafe'
);
```

Keeping rows that have no match in another table is called an anti-join.

### In the interview

Say first that the answer is decided for each baker, over all of that baker's runs. Add that a baker with no runs stays. Then write the check.

Test it on small tables:

- a baker who supplied Riverside Cafe and another cafe;
- a baker with no runs;
- a Riverside run with a NULL `baker_id`;
- two bakers with the same name;
- a table where every baker supplied Riverside Cafe, which must return nothing.

The query reads each baker once and looks for one matching run. An index on `supply_runs(baker_id, cafe_name)` takes the database straight to that run, and it can stop at the first one. Without an index, the database may scan the runs again for each baker, though many build a temporary lookup table first.

A mid-level answer keeps Dev, leaves Ada out, and says why a filter on the joined rows fails. A senior answer also explains what a NULL does to `NOT IN`, and which index the check needs.

### Check yourself

1. In step 1, which row lets Ada into the wrong answer, and where is Dev lost?
2. In step 2, why does the run with no baker match nobody?
3. In step 3, why does Dev stay, though Dev has no row in `supply_runs`?
4. In step 4, why does Ben get NULL from `NOT IN`, when Ada gets false?
5. In step 5, how many rows should come back for two bakers called Ben Hart, and what does `DISTINCT` do to them?

## Keep bakers whose Riverside match is empty

A join can do the same check. Attach only the Riverside runs to the bakers with a `LEFT JOIN`, which keeps a baker even when nothing attaches. Then keep the bakers whose run is empty.

<figure data-figure="empty-match"></figure>

```sql
SELECT b.baker_name
FROM bakers b
LEFT JOIN supply_runs r
  ON r.baker_id = b.baker_id
 AND r.cafe_name = 'Riverside Cafe'
WHERE r.run_id IS NULL;
```

The cafe test picks which runs attach, so it belongs in `ON`. The test for an empty run picks which bakers stay, so it belongs in `WHERE`.

A baker with several Riverside runs gets several joined rows, and all of them are removed. A baker with none gets exactly one, so no name repeats by mistake.

It returns the same rows, and many databases run both queries the same way. Prefer `NOT EXISTS`: it reads like the question, and no test can land in the wrong clause. The join earns its place when the result must also list the Riverside runs, with their `loaves`, next to the bakers who have none. Then you drop the `WHERE` and keep the same join.
