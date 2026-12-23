A beekeeping co-op values each of its hives once a year. We want the total 2016 value of the hives that pass two tests. The first test is on the 2015 value, and the second is on where the hive stands.

<figure data-figure="six-hives"></figure>

No row can answer either test alone. Each hive must be compared with the other rows of its own table. That is the hard part.

## Check each hive against the others

### Find another hive with the same 2015 value

We read `hive_stock` twice. The hive we are asking about is `h`, and the rows we compare it with are `o`, for other.

`EXISTS` answers yes when the query inside it finds at least one row. The query inside uses a column of `h`, so it is asked again for each hive. That is called a correlated subquery.

<figure data-figure="value-test"></figure>

```sql
EXISTS (
  SELECT 1 FROM hive_stock o
  WHERE o.value_2015 = h.value_2015 AND o.hive_id <> h.hive_id)
```

Three hives with the same value all pass. The rule says at least one other hive, not exactly one.

Cleo and Dov also pass this test, and they should not count. We still have to look at the sites.

### Check that no other hive is on the site

The second test wants the opposite answer: no row found. So we use `NOT EXISTS`, and leave out the hive's own row again. It is easy to compare one coordinate and forget the other.

<figure data-figure="site-test"></figure>

```sql
NOT EXISTS (
  SELECT 1 FROM hive_stock o
  WHERE o.site_lat = h.site_lat AND o.site_lon = h.site_lon
    AND o.hive_id <> h.hive_id)
```

Both comparisons sit inside one subquery, so one row must match on both. With one `NOT EXISTS` for each coordinate, a hive would fail when any other hive shared just one of them.

### Add up the hives that pass

Now put both tests in one `WHERE`.

<figure data-figure="total"></figure>

### Let both tests see every hive

Eve's hive needs a closer look. Its only match on the 2015 value is Dov's hive, and Dov's hive does not count. Here is what happens if the site test runs first and the value test sees only what is left.

<figure data-figure="site-first"></figure>

In our query both subqueries read `hive_stock` itself, so this can't happen.

### Return zero when no hive passes

One case is left. If `WHERE` drops every row, the sum has nothing to add.

<figure data-figure="no-hive"></figure>

The question asks for two decimals, so `ROUND(..., 2)` goes round the outside. Here is the whole query.

```sql
SELECT ROUND(COALESCE(SUM(h.value_2016), 0), 2) AS total_2016
FROM hive_stock h
WHERE EXISTS (
    SELECT 1 FROM hive_stock o
    WHERE o.value_2015 = h.value_2015 AND o.hive_id <> h.hive_id)
  AND NOT EXISTS (
    SELECT 1 FROM hive_stock o
    WHERE o.site_lat = h.site_lat AND o.site_lon = h.site_lon
      AND o.hive_id <> h.hive_id);
```

### In the interview

Say first that each hive is compared with the others in the same table. Then ask what counts as the same site, and what to return when no hive passes.

Test it on small tables:

- two hives that share a latitude but not a longitude;
- a 2015 value shared by three hives;
- a hive whose only match on the value stands on a shared site;
- a table with one hive, which must give 0;
- an empty table, which must also give 0.

No column is `NULL` here. If a coordinate could be, it would equal nothing, so a hive with no known site would pass the second test. Ask whether it should.

With no index, each hive may read the whole table, so the work grows with the square of the number of hives. An index on `value_2015` and one on `(site_lat, site_lon)` let each subquery go straight to the matching rows. `EXISTS` can stop at the first other hive it finds.

A mid-level answer gets both tests right and leaves out the hive's own row. A senior answer also returns 0 for no hives, explains the cost, and offers the next approach.

### Check yourself

- Why does Finn's hive find a row in the first test until we add the condition on `hive_id`?
- Why do Ada's and Bob's hives stand on two sites, although their latitudes are equal?
- Which test does Cleo's hive pass, and which does it fail?
- Dov's hive does not count. Why does Eve's hive still pass because of it?
- What does `SUM` give when `WHERE` keeps no row?

## Count the groups first

Instead of asking about each hive in turn, we can count each value and each site once. `GROUP BY` makes the groups, and `HAVING` keeps the ones with the right count.

<figure data-figure="count-groups"></figure>

The first list wants counts above one. A common slip is to ask for exactly two.

<figure data-figure="exactly-two"></figure>

```sql
SELECT ROUND(COALESCE(SUM(h.value_2016), 0), 2) AS total_2016
FROM hive_stock h
WHERE h.value_2015 IN (
    SELECT value_2015 FROM hive_stock
    GROUP BY value_2015
    HAVING COUNT(*) > 1)
  AND EXISTS (
    SELECT 1 FROM (
      SELECT site_lat, site_lon FROM hive_stock
      GROUP BY site_lat, site_lon
      HAVING COUNT(*) = 1) s
    WHERE s.site_lat = h.site_lat AND s.site_lon = h.site_lon);
```

No condition on `hive_id` is needed, because a hive counts itself in its own group. That is why the counts are above one and exactly one, not above zero and zero.

This beats the first approach on a large table with no index. The groups are counted once, not once for each hive. With both indexes in place, the first approach is usually as fast, and it is easier to read.
