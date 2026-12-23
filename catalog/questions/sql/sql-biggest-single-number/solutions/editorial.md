A bakery weighs its loaves. We want the largest weight that exactly one loaf has. We call a weight that only one loaf has a single weight. Here are four loaves.

<figure data-figure="heaviest"></figure>

Finding a largest value is easy. The hard part is the order of the work: a weight has to pass the "only once" test before it can compete to be the largest.

## Keep the single weights, then take the largest

### Step 1: count the loaves of each weight

A row holds one loaf, so it can't say whether another loaf weighs the same. `GROUP BY weight_grams` puts loaves of equal weight into one group, and `COUNT(*)` gives the size of each group.

<figure data-figure="groups"></figure>

The heaviest weight is still in this list, but now its count stands beside it.

### Step 2: keep the counts of exactly one

`WHERE` can't test a count, because it runs on single rows before the groups exist. `HAVING` runs after `GROUP BY` and tests each group.

<figure data-figure="which-stay"></figure>

Only the single weights are left.

### Step 3: take the largest in an outer query

It is tempting to write `MAX` in the grouped query itself. But there it gives a maximum for each group, not one for the whole list.

<figure data-figure="outer-max"></figure>

A query inside `FROM` is called a subquery. Ours gives a list of the single weights, and the outer query takes `MAX` over that list.

The order matters. If we took the largest of all the loaves first, we would get the repeated weight. Testing it afterwards would leave us with nothing.

### Step 4: when no weight is single

Sometimes every weight repeats. The question then wants one row holding `NULL`, and it is easy to return something else.

<figure data-figure="none-left"></figure>

Sorting looks like a shorter way to get the largest weight, and it works while at least one single weight exists. The outer `MAX` works in both cases, so we need no special case.

An empty table goes the same way. It has no groups, so the list is empty and `MAX` gives `NULL`.

### The whole query

```sql
SELECT MAX(weight_grams) AS weight_grams
FROM (
  SELECT weight_grams
  FROM loaf_weights
  GROUP BY weight_grams
  HAVING COUNT(*) = 1
);
```

Some databases ask for a name after the closing bracket, such as `AS singles`. SQLite doesn't.

### In the interview

Say first that the heaviest weight may repeat, so you will find the single weights before taking the largest. Then say what comes back when there are none: one row holding `NULL`.

Test four small tables by hand: a heaviest weight that repeats, a table where every weight repeats, one loaf alone, and no loaves. The weight is never `NULL` here. If it could be, `GROUP BY` would put all the `NULL` weights in one group. A lone `NULL` could then pass the count, but `MAX` would skip it.

The query reads every loaf once, and it sorts the weights or keeps a count for each different one. An index on `weight_grams` holds the weights in order, so equal weights sit together. The database can then count them one run at a time, without sorting or reading the table itself. It still reads the whole index.

At mid level, get the test for exactly one and the `NULL` row right. At senior level, also explain why `MAX` returns a row when sorting doesn't, and what the index saves.

### Check yourself

1. In the first picture, why is the largest weight in the table not the answer?
2. In step 1, what does one row stand for before `GROUP BY`, and what does it stand for after?
3. In step 2, what goes wrong if `HAVING` allows a count of two?
4. In step 3, how many rows come back if `MAX` stays in the grouped query, and why?
5. In step 4, why does sorting give no row when `MAX` gives one?

## Count each weight with a window, then take the largest single

A window function works out a value over a group of rows but keeps every row. So the count can stand beside each loaf, with no `GROUP BY`.

<figure data-figure="beside"></figure>

```sql
SELECT MAX(CASE WHEN n = 1 THEN weight_grams END) AS weight_grams
FROM (
  SELECT weight_grams, COUNT(*) OVER (PARTITION BY weight_grams) AS n
  FROM loaf_weights
);
```

A `CASE` with no `ELSE` gives `NULL` when its test fails, and `MAX` skips `NULL`. When every weight repeats, `MAX` sees only `NULL` and returns `NULL`, as the question asks.

This way passes every loaf to the outer query, where the first way passes one row for each single weight. For this question the first way is shorter and does less work. The window is better when you also need other columns of the loaf, such as its `loaf_id`.
