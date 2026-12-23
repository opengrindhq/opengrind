A bake-off gives every entry a total of points. We want a place for each different total, with the highest total in place 1.

<figure data-figure="entries"></figure>

A place depends on how many different totals are higher, not on how many entries are. The two counts are the same until there is a tie.

## Number the distinct totals

### Number the entries first

Numbering a sorted list is a job for a window function. It computes a value for each row by looking at other rows, and it keeps every row. `OVER (ORDER BY points DESC)` sets the order it counts in: highest points first.

SQL has three functions that number rows this way. They differ only when rows tie, so we run all three on the same entries.

<figure data-figure="by-entry"></figure>

`DENSE_RANK` follows the rule we were given: a tie shares a place, and the next total takes the next number. One problem is left. The result needs one row for each total, and we have one for each entry.

### See why RANK can't be repaired

`SELECT DISTINCT` drops repeated rows, so it is tempting to add it to `RANK`. The rows shrink to the right number, and on data with no ties the result is right.

<figure data-figure="late-distinct"></figure>

The database computes window functions before it applies `DISTINCT` in the same `SELECT`. The gap is already in the numbers by then.

### Keep each total once

So we remove the repeats first. We do it in a `WITH`, a named step that the main query reads from. We call it `distinct_points`.

<figure data-figure="one-each"></figure>

Every tie is now a single row. The bakers' names are gone, and that is fine, because the result asks only for totals.

### Number what is left

The last step numbers these rows, highest first. Each place should be one more than the number of different totals above it, so we check that too.

<figure data-figure="places"></figure>

No two rows tie any more, so `ROW_NUMBER` or `RANK` would give the same places here. We still write `DENSE_RANK`. It states the rule, and its places stay right if someone later removes the `DISTINCT`.

The `ORDER BY` inside `OVER` only decides the numbers. The one at the end of the query sorts the rows we return. The rows may come out sorted without it, but nothing promises that, so we write both.

```sql
WITH distinct_points AS (
  SELECT DISTINCT points FROM bake_entries
)
SELECT points,
       DENSE_RANK() OVER (ORDER BY points DESC) AS place
FROM distinct_points
ORDER BY points DESC;
```

A shorter form also works: `SELECT DISTINCT points, DENSE_RANK() OVER (ORDER BY points DESC)` straight from the entries. Tied entries get the same place, so their rows are identical and `DISTINCT` merges them.

### In the interview

Say the rule before you write anything: a place counts different totals, and each total gets one row. Then name `DENSE_RANK`, and say what `RANK` and `ROW_NUMBER` would do with a tie.

Test it on small tables. Try a tie at the top, a tie of three, every entry on one total, a single entry and an empty table. No total is `NULL` here. If one could be, `NULL` would get a place of its own, so ask whether to filter it out.

The query reads the table once, removes the repeats and sorts the totals that are left. An index on `points` can hand them over already sorted. A mid-level answer picks the right function and removes the repeats. A senior answer also explains why `DISTINCT` comes too late for `RANK`, and what the index saves.

### Check yourself

- Two entries tie for first. What does each of the three functions give the next total?
- Why does `SELECT DISTINCT` with `RANK` still leave a gap?
- After the repeats are gone, why do all three functions agree?
- What does each `ORDER BY` in the query do?

## Count the distinct totals above each total

A place can also be counted directly. For each total, count the different totals above it and add one. Counting the entries above, with `COUNT(*)`, is the tempting mistake: it counts a tied total more than once. The picture shows both.

<figure data-figure="counting"></figure>

The inner query below runs once for each total `d.points`. The test is `>`, not `>=`, so a total never counts itself.

```sql
SELECT d.points AS points,
       1 + (SELECT COUNT(DISTINCT b.points)
            FROM bake_entries b
            WHERE b.points > d.points) AS place
FROM (SELECT DISTINCT points FROM bake_entries) d
ORDER BY d.points DESC;
```

It is the one to use where window functions are missing. On a big table it is slower, because it reads the entries again for every total. An index on `points` limits each read to the higher entries, but the work still grows with the number of totals.
