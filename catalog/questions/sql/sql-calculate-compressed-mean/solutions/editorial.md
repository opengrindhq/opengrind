A canteen keeps its orders as patterns. One row says how many items an order of that pattern held, and how many times it was placed. We want the average number of items in an order.

The running example has three patterns. One is common, one is large but rare, and one holds nothing at all.

<figure data-figure="unpack"></figure>

The question is hard for one reason: a row looks like an order, but it stands for several.

## Weighted total over number of orders

### Step 1: see what a plain average counts

The obvious first try is `AVG(items_in_order)`. It averages the rows, but the statement asks about orders.

<figure data-figure="plain"></figure>

A plain average is safe only when every pattern was placed equally often. Here they weren't, so each row has to count `times_placed` times. That is a weighted average: an average where some values count more than others.

### Step 2: weigh each row

We don't need to list the orders one by one. `items_in_order * times_placed` gives all the items of a pattern at once.

<figure data-figure="weigh"></figure>

So the total items is `SUM(items_in_order * times_placed)`, and the number of orders is `SUM(times_placed)`. Dividing by `COUNT(*)` would be wrong again, because it counts the patterns.

### Step 3: keep the empty orders

Pattern 1 puts nothing in the total items. It is tempting to filter it out with `WHERE items_in_order > 0`.

<figure data-figure="no-items"></figure>

The filter changes only the bottom of the division. So the query has no `WHERE` at all.

### Step 4: divide, then round

Both sums are whole numbers, and SQLite keeps only the whole part when it divides one whole number by another. Multiplying the top by `1.0` makes it a decimal.

<figure data-figure="divide"></figure>

`ROUND(..., 2)` goes around the whole division, so it rounds once, at the end.

### Step 5: check the empty table

The table can have no rows. We don't need extra code for that.

<figure data-figure="nothing"></figure>

Don't wrap the result in a default of 0. The statement asks for NULL, because an average over no orders has no value.

### The whole query

```sql
SELECT ROUND(SUM(items_in_order * times_placed) * 1.0 / SUM(times_placed), 2) AS mean_items
FROM canteen_tallies;
```

There is no `GROUP BY`, so the whole table is one group and gives one row.

### In the interview

Say first what one row stands for: several orders, not one. Then say the two totals in words, items and orders, before writing any SQL.

Test four small tables by hand. Try one common pattern beside a rare one, a pattern with no items, a total that doesn't divide evenly, and a table with no rows.

The query reads every row once and keeps two running sums, so the time grows with the number of patterns. An index can't skip any rows, because every row is in the sum. An index that holds both columns could still save some reading, since the database can scan it instead of the wider table.

At mid level, get the weights and the decimal division right. At senior level, also explain why the two sums can be kept up to date as rows arrive, while an average alone can't.

### Check yourself

1. In step 1, which row does the plain average count too much, and which too little?
2. In step 2, what does `items_in_order * times_placed` stand for, and why is `COUNT(*)` the wrong number to divide by?
3. In step 3, which of the two sums changes when the empty orders are dropped?
4. In step 4, what does the division give without `1.0`, and why can't `ROUND` repair it?
5. In step 5, why does an empty table give one row and not none?

## Cast the total to a real before dividing

The totals are the same. Only the way we get a decimal changes: `CAST(... AS REAL)` turns the total items into a decimal number, and it has to happen before the division.

<figure data-figure="cast-place"></figure>

```sql
SELECT ROUND(CAST(SUM(items_in_order * times_placed) AS REAL) / SUM(times_placed), 2) AS mean_items
FROM canteen_tallies;
```

Both queries do the same work and give the same answer. The cast is longer, but it says what it is for, so it reads better in code that others maintain. In an interview, `* 1.0` is quicker to write.
