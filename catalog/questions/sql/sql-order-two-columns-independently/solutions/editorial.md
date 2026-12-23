An allotment society wants its rain values going up and its sun values going down, side by side. Here are four plots, and the result we want.

<figure data-figure="plots"></figure>

The hard part is that a table sorts whole rows. Here each column needs an order of its own, and values repeat.

## Number each column on its own, then pair by slot

### Why one sort fails

The first idea is one `ORDER BY` with two keys: `rain_mm`, then `sun_hours DESC`. The rain comes out right and the sun does not.

<figure data-figure="one-sort"></figure>

The second key is only used where the first key ties. It never sorts the whole sun column. This query can still pass when the driest plots happen to be the sunniest, so test it on a table where they are not.

### Give each list its own numbers

So we make two lists from the same table, one for each column. Nothing links them yet, because a sorted list has no column that says "I am second". We need to add one.

A window function computes a value for each row by looking at other rows, and it keeps every row. `ORDER BY` inside `OVER` says in what order to count. `RANK` and `ROW_NUMBER` both count this way, and they differ when values are equal.

<figure data-figure="numbering"></figure>

We add `plot_id` as a second sort key, so the numbers are the same on every run. The result would be right without it, because plots that tie hold the same value.

### What goes wrong with shared places

Suppose we number with `RANK`. Two rows can share its number, so we call it a place, not a slot. We join the lists where the places are equal.

<figure data-figure="shared-places"></figure>

A join makes one row for every match. A place held twice matches twice, and a place missing from the other list matches nothing.

### Join on the slot

With `ROW_NUMBER`, each slot is in each list exactly once.

<figure data-figure="pairing"></figure>

A plain `JOIN` is enough, because neither list has a slot the other lacks. An empty table gives two empty lists, so no rows.

### Keep the repeats

If ties cause trouble, it is tempting to remove them before numbering.

<figure data-figure="repeats"></figure>

The statement keeps every value, so each repeat needs its own slot.

### The whole query

Each `WITH` part is a named query, one for each list. The `ORDER BY` inside `OVER` only decides the numbers, so the last `ORDER BY` is still needed to order the result.

```sql
WITH rain AS (
  SELECT rain_mm AS v,
         ROW_NUMBER() OVER (ORDER BY rain_mm, plot_id) AS slot
  FROM allotment_plots
),
sun AS (
  SELECT sun_hours AS v,
         ROW_NUMBER() OVER (ORDER BY sun_hours DESC, plot_id) AS slot
  FROM allotment_plots
)
SELECT rain.slot AS slot,
       rain.v AS smallest_rain_mm,
       sun.v AS largest_sun_hours
FROM rain
JOIN sun ON sun.slot = rain.slot
ORDER BY rain.slot;
```

### In the interview

Say first that the two values in a row need not come from one plot. Then say that each row needs its own number in each list, and why `RANK` can't give it.

Test it on small tables:

- the driest plot is not the sunniest, which breaks a single sort
- two plots share a value in each column
- every plot has the same rain
- one plot, and an empty table

No column can be `NULL` here. If `sun_hours` could be, ask whether such a plot still takes a slot. If it doesn't, the sun list is shorter, and a plain `JOIN` would lose rain values.

The query reads the table twice and sorts it once for each list. An index, a sorted copy of some columns, on `(rain_mm, plot_id)` and another on `(sun_hours DESC, plot_id)` can remove those two sorts. The join then matches one row to one row, so it never grows past the number of plots.

A mid-level answer builds two lists and gets the ties right. A senior answer also says why the join can't lose or double a row, and what the indexes save.

### Check yourself

- Why does `ORDER BY rain_mm, sun_hours DESC` leave the sun column out of order?
- Two plots share the most sun. What does `RANK` give the plot after them, and what does `ROW_NUMBER` give it?
- Joined on `RANK`, which rows are lost, and which come twice?
- Why does an inner join lose nothing when both lists use `ROW_NUMBER`?
- How many rows does the query return if you apply `DISTINCT` first, and every plot has the same rain?
