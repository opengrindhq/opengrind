A bakery has three shops, and its price list keeps one column for each shop. We want one row for each price instead: which loaf, at which shop, for how much. Turning columns into rows like this is called an unpivot.

We follow four loaves to the end. Rye is free at Mill. Two different loaves are both called Plain. Bagel is not sold anywhere.

<figure data-figure="price-list"></figure>

The table has one row for each loaf, but the answer needs one for each filled price. The shop's name is the awkward part. It is only a column heading, and no row holds it.

## Stack one select per shop column

### Step 1: turn one shop into rows

Three columns at once is a lot, so take Harbour alone. We read `price_harbour`, drop the loaf with no price, and write the shop's name on every row left.

<figure data-figure="one-shop"></figure>

A word in quotes in the `SELECT` list, such as `'Harbour'`, is the same on every row. That is how a column heading becomes a value.

```sql
SELECT loaf_name, 'Harbour' AS store_name, price_harbour AS price
FROM loaf_prices
WHERE price_harbour IS NOT NULL;
```

The `WHERE` looks simple here. Harbour has no free loaf, so a careless test would pass too.

### Step 2: drop the empty prices and nothing else

Mill does have a free loaf. The picture tries three ways to deal with Mill's empty prices, on the same four loaves.

<figure data-figure="blank-or-free"></figure>

NULL means that no value is there, and zero is a value. `COALESCE(price_mill, 0)`, which swaps a NULL for zero, wipes out that difference.

`price_mill <> NULL` doesn't work either. Comparing anything with NULL gives NULL, never true, so that `WHERE` drops every row.

### Step 3: add the other two shops

We now have a block that is right for one shop. Hill and Mill need the same block, each with its own column and its own name.

<figure data-figure="stack"></figure>

Each block tests the column it reads. One shared filter on the table, such as "has a price at Harbour", would lose loaves that only another shop sells.

The result takes its column names from the first `SELECT`. So `AS store_name` and `AS price` are needed only there.

### Step 4: keep rows that look the same

`UNION` without `ALL` is shorter, and it also stacks results. Watch the two Plain loaves at Harbour.

<figure data-figure="same-rows"></figure>

Two loaves can share a name and a price, so both rows belong in the answer. `UNION ALL` is right here. It is also cheaper, because the database doesn't look for repeats.

### The whole query

```sql
SELECT loaf_name, 'Harbour' AS store_name, price_harbour AS price
FROM loaf_prices
WHERE price_harbour IS NOT NULL
UNION ALL
SELECT loaf_name, 'Hill', price_hill
FROM loaf_prices
WHERE price_hill IS NOT NULL
UNION ALL
SELECT loaf_name, 'Mill', price_mill
FROM loaf_prices
WHERE price_mill IS NOT NULL;
```

### In the interview

Say first that every filled price becomes a row, and that the shop's name has to be written by the query. Then ask two things: is a price of zero real, and can two loaves share a name?

Test it on small tables:

- a loaf that is free at one shop, which must stay;
- a loaf with no price at any shop, which must give no row;
- two loaves with the same name and the same price at one shop, which must give two rows;
- an empty table, which must return nothing.

The query scans the table three times, once for each shop. The work grows with loaves times shops. An index on a price column helps when few loaves have a price there. Otherwise most rows are read anyway.

A mid-level answer stacks the three blocks with the right filter. A senior answer also says why `UNION` would lose a loaf, and what a fourth shop costs. With this table, a new shop means a new column and a new block. A table with one row for each loaf and shop would need neither.

### Check yourself

1. In step 1, where does the word Harbour in the result come from?
2. In step 2, which loaf does "above zero" lose, and which loaves does `COALESCE` wrongly show as free?
3. In step 3, which two things change from one block to the next?
4. In step 4, why can't `UNION` tell the two Plain loaves apart?

## Pair with a shop list and pick the column

We can also make all the rows first and choose the prices after. The query writes a small list of the three shop names. A `CROSS JOIN`, which pairs every row of one table with every row of another, puts each loaf beside each name.

<figure data-figure="shop-list"></figure>

Each pair now needs its price. A `CASE` returns a different column for each shop name, and the filter is written once.

<figure data-figure="pairs"></figure>

```sql
SELECT loaf_name, store_name, price
FROM (
  SELECT l.loaf_name AS loaf_name,
         s.store_name AS store_name,
         CASE s.store_name
           WHEN 'Harbour' THEN l.price_harbour
           WHEN 'Hill' THEN l.price_hill
           ELSE l.price_mill
         END AS price
  FROM loaf_prices AS l
  CROSS JOIN (SELECT 'Harbour' AS store_name UNION ALL SELECT 'Hill' UNION ALL SELECT 'Mill') AS s
)
WHERE price IS NOT NULL;
```

The filter sits outside because a `WHERE` runs before the `SELECT` beside it. The inner query has to work out `price` before it can be tested. Some databases also want a name after the closing bracket, such as `AS picked`.

This version can read the loaves once, which helps when `loaf_prices` is itself a slow query. But a shop name matched to the wrong column gives wrong prices and no error. For three shops, the stacked blocks are easier to read and check.
