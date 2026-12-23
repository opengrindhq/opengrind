A ferry line writes down each fare and how many riders paid it. We want the median fare: the one in the middle when all the riders stand in line, cheapest fare first.

<figure data-figure="tally-rows"></figure>

The median belongs to the long list, but we only have the short table. One row can stand for one rider or for a million. So the middle has to be a place among riders, found without writing the riders out.

## Find the fare group holding each middle position

### Count riders, not rows

The first idea is to sort the rows by fare and take the middle one. On our table that goes wrong.

<figure data-figure="middle-row"></figure>

By hand we counted positions in the long list. The rest of the query does the same count, using only the short table.

### Find the middle positions

With an odd number of riders, one position is in the middle. With an even number, two are. Two small sums cover both cases: `(total + 1) / 2` and `(total + 2) / 2`. In SQLite, dividing one whole number by another gives a whole number and drops any half.

<figure data-figure="middle-positions"></figure>

We call them `low_pos` and `high_pos`. They are only positions so far. We still need to know which fare the rider at each one paid.

### Give each fare its positions

Picture the long list again. All the riders who paid one fare stand together, right after everyone who paid less. So if we add up the riders in fare order, the count so far is the last position each fare holds.

A fare nobody paid holds no position, so `WHERE riders > 0` drops it first. Then a window function does the adding. It works out a value for each row from other rows, and keeps every row. `SUM(riders) OVER (ORDER BY fare_pence ...)` adds this row's riders to those of every cheaper fare. This is a running total, and we name it `riders_up_to`.

<figure data-figure="rider-blocks"></figure>

`ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW` says which rows to add: from the first one down to this one.

### Find the first fare to reach each position

A fare holds a position when its count reaches that position and the cheaper fare's count does not. So we want the first fare whose `riders_up_to` is at least the position. The first in fare order is the lowest, which `MIN(fare_pence)` gives.

<figure data-figure="first-to-reach"></figure>

### Average the two fares

Two lookups give two fares, and the median is their average. There are two ways to slip here: stop at the lower fare, or divide by a whole number.

<figure data-figure="average-two"></figure>

So the query divides by `2.0`. Then `ROUND(..., 1)` keeps one decimal place, as the task asks.

### Add in fare order

The positions are right only if the riders are added from the cheapest fare up. The table is not stored that way, so the `ORDER BY` inside `OVER` matters.

<figure data-figure="adding-order"></figure>

### When nobody rode

One case is left. The riders can add up to 0, or the table can be empty, and then the task wants no rows at all.

<figure data-figure="nobody-rode"></figure>

An empty table takes the same path: its total is `NULL` too. Here is the whole query.

```sql
WITH groups AS (
  SELECT fare_pence,
         riders,
         SUM(riders) OVER (ORDER BY fare_pence ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS riders_up_to
  FROM ferry_tallies
  WHERE riders > 0
),
middle AS (
  SELECT (total + 1) / 2 AS low_pos, (total + 2) / 2 AS high_pos
  FROM (SELECT SUM(riders) AS total FROM groups) tt
  WHERE total > 0
)
SELECT ROUND(
  ((SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.low_pos)
 + (SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.high_pos)) / 2.0,
  1) AS median_fare
FROM middle;
```

### In the interview

Say first that a row stands for many riders, so the middle is a position among riders. Then say the plan: find the middle positions, add up riders in fare order, and take the first fare to reach each position.

Test it on small tables. Try an even total whose two middle riders paid different fares, and one where both paid the same. Try two middle fares whose average ends in a half. Then try a table where one fare has most of the riders, rows stored out of order, and a table where nobody rode. No column holds `NULL` here, but the total can.

The query scans the table once to build the groups and sorts them by fare. The two lookups then read those groups. An index on `fare_pence` can remove the sort. The work grows with the number of fares, not the number of riders, so a million riders on one fare cost the same as one rider.

A mid-level answer handles both even and odd totals. A senior answer also says why the list is never written out, and what comes back when the total is `NULL`.

### Check yourself

- Why is the middle row of the table not the median?
- Which two positions share the middle when the total is even? What do the same two sums give when it is odd?
- What does `riders_up_to` say about a fare's place in the long list?
- Every dearer fare reaches the position too. Why is the lowest one right?
- Why divide by `2.0` and not `2`?
- What goes wrong if the riders are added in `tally_id` order?
- Why does a table with no riders give a row of `NULL` unless we check the total?

## Count riders at or below each fare with a subquery

The count so far does not need a window. For each fare, a subquery can add up the riders of every fare at or below it. It is a correlated subquery, one that uses a value from the row outside it, here `t.fare_pence`. The rest of the query is the same.

```sql
WITH groups AS (
  SELECT t.fare_pence AS fare_pence,
         (SELECT SUM(u.riders) FROM ferry_tallies u
          WHERE u.riders > 0 AND u.fare_pence <= t.fare_pence) AS riders_up_to
  FROM ferry_tallies t
  WHERE t.riders > 0
),
middle AS (
  SELECT (total + 1) / 2 AS low_pos, (total + 2) / 2 AS high_pos
  FROM (SELECT SUM(riders) AS total FROM ferry_tallies WHERE riders > 0) tt
  WHERE total > 0
)
SELECT ROUND(
  ((SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.low_pos)
 + (SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.high_pos)) / 2.0,
  1) AS median_fare
FROM middle;
```

It is the better choice on a database that has no window functions. On a long table it is slower, because the subquery reads the fares again for every fare. An index on `fare_pence` lets each one read only the cheaper fares.
