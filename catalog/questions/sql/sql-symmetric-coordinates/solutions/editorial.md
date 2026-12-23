A town plot is marked with stakes. We want every pair of spots that mirror each other, listed once.

This is the example we follow to the end. Rows of one colour stand on one spot or on its mirror.

<figure data-figure="stakes"></figure>

The hard part is a spot such as (3,3). It is its own mirror, so finding a stake on the mirror proves nothing.

## Count each spot, then match it with its mirror

### Say what each spot needs

On the plot, swapping x and y is a jump across the diagonal, the line of spots where x equals y. Most spots land somewhere else. A spot on the diagonal lands on itself.

So there are two rules, one for each kind of spot.

<figure data-figure="across"></figure>

Both rules need the stakes on a spot, and the second needs their number.

### Matching raw stakes loses the count

The stakes on the mirror are rows of the same table. So we join `plot_stakes` to itself, which is called a self-join. The condition swaps the columns: `b.grid_x = a.grid_y AND b.grid_y = a.grid_x`.

The first try joins the stakes as they are, and removes the repeats with `DISTINCT`.

<figure data-figure="raw-match"></figure>

The repeats came from joining stakes when the question is about spots. Once `DISTINCT` has removed them, a spot with two stakes looks the same as a spot with one.

### Count the stakes on each spot first

So we fold the stakes into spots before any join. `GROUP BY grid_x, grid_y` makes one row for each spot, and `COUNT(*)` keeps how many stakes it held.

<figure data-figure="count-spots"></figure>

Each spot is now one row, so nothing can multiply. No spot has met its mirror yet.

### Match each spot with its mirror

We name the counted rows with `WITH counted AS (...)`, so the query can use them twice. Then the same swapped join runs on spots.

<figure data-figure="match-spots"></figure>

Both columns must match. (4,4) shares its x with (4,2), but its y differs, so it is no mirror for (2,4).

Four rows pass the join, and two of them should not be listed.

### Keep one order, and test the diagonal

A pair passes the join twice, once from each side. The `WHERE` clause keeps the side whose x is smaller. A spot on the diagonal has only one side, so there we test the count.

<figure data-figure="keep-rows"></figure>

A shorter test, `a.x <= a.y`, also keeps one order. But it lists (4,4), a lone stake paired with itself.

### The whole query

```sql
WITH counted AS (
  SELECT grid_x AS x, grid_y AS y, COUNT(*) AS n
  FROM plot_stakes
  GROUP BY grid_x, grid_y
)
SELECT a.x AS first_x, a.y AS first_y, b.x AS second_x, b.y AS second_y
FROM counted a
JOIN counted b ON b.x = a.y AND b.y = a.x
WHERE a.x < a.y OR (a.x = a.y AND a.n >= 2)
ORDER BY first_x, first_y;
```

### In the interview

Say first that a spot with x equal to y is its own mirror, and ask how many stakes it needs. Then say that you will count each spot before joining, and why.

Test it on small tables:

- a pair with several stakes on each side, which must come back once;
- one stake on a diagonal spot, which must not come back;
- two stakes on a diagonal spot, which must come back once;
- a spot with nothing on its mirror;
- an empty table, which must return no rows.

Neither column is ever NULL here. If one could be, the join would drop those stakes, since NULL equals nothing.

The grouping reads every stake once. An index on `(grid_x, grid_y)` lets it read the stakes already in order, with no sort. The join then works on spots, which may be far fewer than stakes.

The raw join can be repaired. Add `a.stake_id <> b.stake_id`, so that no stake matches itself, then keep `a.grid_x <= a.grid_y` and `DISTINCT`. The rows are right, since a diagonal spot then needs a second stake to match. But the join still builds every repeat before it removes them.

A mid-level answer gets the swapped join and handles the diagonal. A senior answer also says why `DISTINCT` alone comes too late, and what the raw join costs. A thousand stakes on one spot and a thousand on its mirror make a million rows in each order.

### Check yourself

- Why does (2,4) need a stake on (4,2), while (3,3) needs a second stake?
- How many rows does the raw join make for a spot on the diagonal with three stakes?
- What do we know after `GROUP BY` that `DISTINCT` throws away?
- Which spot does the join drop, and why?
- Which part of the `WHERE` clause removes (2,1), and which part removes (4,4)?

## Keep the smaller spot of each pair, check the mirror with a subquery

The two rules can also be two queries. The first takes each stake with x less than y and asks whether any stake sits on its mirror. `EXISTS` answers yes or no, so each stake gives at most one row. The second takes the stakes on the diagonal and counts how many share the spot.

```sql
SELECT grid_x AS first_x, grid_y AS first_y, grid_y AS second_x, grid_x AS second_y
FROM plot_stakes a
WHERE grid_x < grid_y
  AND EXISTS (SELECT 1 FROM plot_stakes b WHERE b.grid_x = a.grid_y AND b.grid_y = a.grid_x)
UNION
SELECT grid_x, grid_y, grid_x, grid_y
FROM plot_stakes a
WHERE grid_x = grid_y
  AND (SELECT COUNT(*) FROM plot_stakes b WHERE b.grid_x = a.grid_x AND b.grid_y = a.grid_y) >= 2
ORDER BY first_x, first_y;
```

Two stakes on (1,2) still give two equal rows. `UNION` removes repeats, and `UNION ALL` would not. Here removing them is safe, because each rule was tested before the rows were merged.

This version reads close to the statement, one rule to a query. It wins when one rule may change without the other. It searches the table again for each stake it tests, so on a big table it needs the index on `(grid_x, grid_y)`. Without that index, prefer the counted version, which reads the stakes once and joins only spots.
