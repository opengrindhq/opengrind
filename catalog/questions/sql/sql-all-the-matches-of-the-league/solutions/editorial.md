A rowing league keeps its crews in one table. Every crew meets every other crew twice, once at home and once away, and we want the full list of fixtures.

<figure data-figure="league"></figure>

The hard part is saying when two rows are different crews. We need every pair of different crews, in both orders, and nothing else.

## Pair every crew with every other crew by id

### Put two crews on one row

A query builds each output row from one row of its input. Our input rows hold one crew each, so we first need rows that hold two. A self-join makes them. It reads the same table twice under two short names, called aliases: `h` for home and `a` for away.

<figure data-figure="every-pair"></figure>

This already holds every fixture, but it holds a few rows too many.

### Cut the crews that meet themselves

The extra rows are the ones where `h` and `a` are the same crew. `crew_id` tells us which, since no two crews share one. A join takes its condition after the word `ON`, so we write `ON a.crew_id <> h.crew_id`.

<figure data-figure="id-test"></figure>

Nothing else is cut, so each pair of crews keeps both its fixtures. Do not add `DISTINCT` to tidy the repeated names. It would delete a real fixture.

### Compare ids, not names

The output shows only names, so it is easy to compare names as well. Here is that query on the same crews.

<figure data-figure="name-test"></figure>

The query gives no error. It fails only in a league where two crews share a name, so test one.

### Keep both orders

Many self-join questions want each pair once, and use `<` on the ids. Here that habit loses half the fixtures.

<figure data-figure="one-way"></figure>

### Sort by the ids

The rows are right, and now they need the right order. `ORDER BY` may use a column that the output does not show.

<figure data-figure="row-order"></figure>

### Check a league with no fixtures

A league can have one crew, or none. The query needs no extra code for either.

<figure data-figure="lone-crew"></figure>

An empty table gives no rows too, since there is no `h` row to start from.

Here is the whole query.

```sql
SELECT h.crew_name AS home_crew, a.crew_name AS away_crew
FROM regatta_crews h
JOIN regatta_crews a ON a.crew_id <> h.crew_id
ORDER BY h.crew_id, a.crew_id;
```

### In the interview

Say first what one row means: one crew at home to one different crew. Then say that different means different ids, and that both orders count. Work out the row count for three crews before you write the join.

Test it on small tables:

- two crews, which must give two rows;
- two crews with the same name;
- ids that are not in name order;
- one crew, and no crews.

Neither column can be `NULL` here. If an id could be, `<>` would never be true for that row, and the crew would have no fixtures.

For n crews the join gives n × (n − 1) rows, so ten times the crews means about a hundred times the rows. An index cannot avoid that work, because the answer itself is that long. The primary key on `crew_id` can still help: read in key order, the rows come out sorted, with no separate sort.

A mid-level answer writes the join and explains the id test. A senior answer also gives the row count and says why no index shrinks it. It also says what `<` would change.

### Check yourself

- Why does the query read the same table twice?
- Which joined rows does `a.crew_id <> h.crew_id` cut, and why no others?
- Why may the same two names appear on two rows of the answer?
- Which fixtures are lost if we compare names?
- With `<` on the ids, which crew is never at home?
- How can the rows be sorted by ids that the answer does not show?
- What does the join give for a league of one crew?

## Cross join, then filter the ids

A `CROSS JOIN` asks for every row with every row, with no condition. The test on the ids then moves to `WHERE`.

<figure data-figure="filter-after"></figure>

```sql
SELECT h.crew_name AS home_crew, a.crew_name AS away_crew
FROM regatta_crews h
CROSS JOIN regatta_crews a
WHERE a.crew_id <> h.crew_id
ORDER BY h.crew_id, a.crew_id;
```

Most databases run the two queries the same way, so choose by how they read. This one says plainly that every pair is wanted, which helps a reader who might take the missing key for a mistake. The first keeps the rule for a pair beside the join, and it is the shorter one to say aloud.
