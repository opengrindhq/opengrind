Five riders wait for a bus that can carry 1000 kg. They board in line order until someone doesn't fit.

<figure data-figure="queue"></figure>

The hard part is that a rider's own weight doesn't decide it. What matters is the weight of everyone ahead in line, plus their own.

## Combined weight per row, then keep the last fitting one

### Why a rider's own weight isn't enough

The first idea is often a filter on `weight_kg`, then the last row in line. Here is that query's answer.

<figure data-figure="alone"></figure>

The bus is already carrying Nia, Obi and Pell when Quin steps up. So each row needs a number that `bus_queue` doesn't hold: the weight aboard once that rider is on.

### Put a sum on every row

A plain `SUM` turns the table into one row, and we'd lose the riders. A window function, a function with `OVER`, computes a value from many rows and still keeps each row. What goes inside `OVER` decides which rows it adds.

<figure data-figure="sums"></figure>

This growing sum is called a running total. Let's look at what each one adds.

<figure data-figure="parts"></figure>

The query at the end spells the range out: `ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`. It means "from the first row to this one". With `ORDER BY` alone the sums here are the same, because no two riders share a `queue_no`.

### Keep the riders who board, then take the last

Now a filter on the total can cut the line. Two things need care: where the filter goes, and why it cuts in the right place.

`WHERE` runs before window functions, so it can't use the total in the same query. We compute the total in a `WITH`, a named query that runs first, and filter in the query that reads it.

<figure data-figure="cut"></figure>

The rule says boarding stops at the first rider who doesn't fit, but the query has no "stop" in it. It doesn't need one. Every weight is above zero, so the total rises on every row. Once it passes the limit, every later row is over too.

Rhea would still fit beside the three who boarded. But boarding stopped at Quin, and Rhea's total counts Quin, so the filter drops Rhea as the rule asks.

### Include the limit itself

A total of exactly 1000 kg fits. One character in the filter decides it, so we try a line that fills the bus exactly.

<figure data-figure="edge"></figure>

### When nobody boards

The answer can also be no row at all.

<figure data-figure="nobody"></figure>

An empty table gives no rows for the same reason: nothing passes the filter. And if everyone fits, nothing is dropped, so the last rider in line is the answer.

Here is the whole query.

```sql
WITH boarding AS (
  SELECT rider_name,
         queue_no,
         SUM(weight_kg) OVER (
           ORDER BY queue_no ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS boarded_total_kg
  FROM bus_queue
)
SELECT rider_name, boarded_total_kg
FROM boarding
WHERE boarded_total_kg <= 1000
ORDER BY queue_no DESC
LIMIT 1;
```

### In the interview

Say the rule first: a rider boards when everyone up to and including that rider weighs at most 1000 kg. Then say why a filter is enough. Weights are above zero, so the total never comes back under the limit.

Test four small lines: a total that lands exactly on the limit, a first rider who is too heavy, a line where everyone fits, and an empty table. Then talk about what the table rules out. `SUM` skips a `NULL` weight, so a rider with one would add nothing to the total and could board as if weightless. Two riders with one `queue_no` would leave the order between them undecided.

The query reads the line once, in `queue_no` order. That column is the primary key, so the window can read the rows in order without a sort. The last `ORDER BY` with `LIMIT 1` only has to remember one row. An index on `weight_kg` doesn't help, because every weight up to the cut must be added.

A mid-level answer builds the total in line order and gets the limit right. A senior answer also explains why the filter matches "boarding stops", and what would break it, such as a weight below zero.

### Check yourself

- Why does a filter on `weight_kg` return Rhea?
- What does `SUM(weight_kg) OVER ()` put on each row, and what does `ORDER BY queue_no` change?
- Which weights are in Pell's total?
- Why does the filter sit in a second query?
- Why can no rider after Quin pass the filter?
- In the line of Ana, Ben and Cal, who is lost if the filter uses `<`?
- What does the query return when the first rider is over the limit?

## Combined weight per rider by a correlated subquery

The same total can come from a subquery that runs once for each rider it tests. It adds the weights of every row whose `queue_no` is at most that rider's.

```sql
SELECT b.rider_name AS rider_name,
       (SELECT SUM(w.weight_kg)
        FROM bus_queue w
        WHERE w.queue_no <= b.queue_no) AS boarded_total_kg
FROM bus_queue b
WHERE (SELECT SUM(w.weight_kg)
       FROM bus_queue w
       WHERE w.queue_no <= b.queue_no) <= 1000
ORDER BY b.queue_no DESC
LIMIT 1;
```

The filter needs no second query here, because a subquery can sit inside `WHERE`. It works where window functions are missing.

It costs more on a long line. Each rider's sum starts again from the front, so the same weights are added many times. The window version carries the total from one row to the next.
