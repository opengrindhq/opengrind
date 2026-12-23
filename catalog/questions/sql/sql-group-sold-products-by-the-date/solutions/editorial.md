A farm stall logs every sale. For each day we want the number of different products sold, and their names in one text.

Take eight sales over three days. Working the answer out by hand shows what the query must do.

<figure data-figure="by-hand"></figure>

The hard part is the repeats. A product that sold twice on a day must appear once in the count and once in the list.

## Remove repeats, then join the sorted names

### Step 1: group the sales by day

We want one row for each day, so the first idea is `GROUP BY sold_on`. Inside each group, `COUNT(*)` counts the rows. `group_concat(product, ', ')` joins the names into one text, with a comma and a space between them.

<figure data-figure="every-sale"></figure>

Both columns are wrong on the days with a repeat. The count for 1 July is right, so a table with no repeats hides the mistake.

The names are not sorted yet either. That is a separate problem, and step 4 fixes it.

### Step 2: see why DISTINCT inside is not enough

`DISTINCT` means "each different value once". The quick fix is to put it inside the count.

<figure data-figure="inside"></figure>

The count and the list are worked out separately, so fixing one does nothing for the other. In SQLite, `group_concat` with `DISTINCT` takes one argument, the name. There is no room for the `', '` we need.

### Step 3: remove the repeats first

So we remove the repeats before we group. Then the count and the list both start from clean rows.

<figure data-figure="once-a-day"></figure>

`SELECT DISTINCT sold_on, product` compares both columns together. The day has to be there: with the product alone, Eggs would stay once for the whole table, not once for each day.

### Step 4: sort the names as they are joined

Now group the pairs by day, count them and join the names. The repeats are already gone, so `group_concat` needs no `DISTINCT` and can take the `', '`.

<figure data-figure="as-they-come"></figure>

A table promises no order for its rows, so the join has to ask for one. The sort goes inside the call: `group_concat(product, ', ' ORDER BY product)`.

<figure data-figure="name-order"></figure>

An `ORDER BY` at the end of the query sorts the days, never the names inside a list.

### Step 5: check the capital letters

The statement asks for plain text order, where small and capital letters differ. SQLite compares text this way unless we tell it otherwise.

<figure data-figure="capitals"></figure>

So `DISTINCT` and `ORDER BY` already do the right thing. Wrapping the name in `lower()` would merge two products into one.

### The whole query

The inner query keeps each day and product pair once. The outer one groups the pairs by day, counts them and joins the sorted names.

```sql
SELECT pairs.sold_on AS sold_on,
       COUNT(*) AS product_count,
       group_concat(pairs.product, ', ' ORDER BY pairs.product) AS products
FROM (SELECT DISTINCT sold_on, product FROM stall_sales) AS pairs
GROUP BY pairs.sold_on
ORDER BY pairs.sold_on;
```

Dates written as year, month, day sort in date order even as text, so the last line puts the days in order.

### In the interview

Say first that the count and the list must agree on what one product is. Then say that the repeats go before the grouping, so both columns read the same rows.

Test four small tables by hand: a product sold several times in one day, a day with one product, names stored out of order, and an empty table. The empty table gives no rows, because there is no day to make a group from. Neither column can be NULL here. If `product` could be, `COUNT(*)` would count the NULL pair while `group_concat` skipped it.

The query reads every sale once, then sorts or hashes the rows to find the repeats. An index on `(sold_on, product)` holds both columns in the order we need. The database can then read the index alone, and equal pairs sit next to each other.

At mid level, remove the repeats first and sort inside the join. At senior level, also explain what the index saves, and how the query changes elsewhere. In PostgreSQL, `STRING_AGG(DISTINCT product, ', ' ORDER BY product)` takes the separator with `DISTINCT`, so the inner query is not needed. Its text order depends on the database's settings, so check that capitals still sort first.

### Check yourself

1. In step 1, why does 2 July show 2 when only Eggs sold?
2. In step 2, why does the list still repeat a name after the count is fixed?
3. In step 3, why do Eggs stay on all three days?
4. In step 4, what does the `ORDER BY` inside `group_concat` sort, and what does the one at the end sort?
5. In step 5, what would `lower(product)` do to the count on 9 June?
