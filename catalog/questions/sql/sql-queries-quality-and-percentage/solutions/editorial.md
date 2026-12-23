A bakery's website keeps the ratings customers give to its search results. For each search phrase we want an average score, and the percentage of its ratings that are poor.

Take two phrases with five ratings between them.

<figure data-figure="meet"></figure>

Baguette has no poor rating, yet it needs a row that shows 0. The question is hard because every row of a phrase must count in both numbers, and because dividing whole numbers quietly loses the fraction.

## Average per phrase, with a share of poor ratings

### Step 1: divide in each row

A row's score is its stars divided by its slot. Written as `stars / slot`, the division gives the wrong scores. The picture shows it beside the fix.

<figure data-figure="divide"></figure>

So we write `1.0 * stars / slot`. `AVG` can't repair this later. It does return a decimal, but by then each row has already lost its fraction.

### Step 2: average the scores of a phrase

The table has a row for each rating, and the answer has a row for each phrase. `GROUP BY phrase` puts the rows of one phrase together, and `AVG` turns their scores into one number.

<figure data-figure="average"></figure>

The order matters. `AVG(1.0 * stars / slot)` divides first and averages after, which is what the question asks.

### Step 3: see why a filter fails

Next comes the percentage: poor rows divided by all rows. To find the poor rows, a `WHERE stars < 3` looks natural.

<figure data-figure="filter-first"></figure>

The filter throws away rows that we still have to count. Counting the good ratings and joining that count back has the same fault. A phrase with only poor ratings then has nothing to match, and it disappears.

### Step 4: mark the poor rows

So we keep every row, and give each one a mark that we can add up. `CASE WHEN stars < 3 THEN 1 ELSE 0 END` is that mark.

<figure data-figure="poor"></figure>

The sum of the marks, times 100, divided by `COUNT(*)` is the percentage. Every phrase in the table has at least one row, so `COUNT(*)` is never 0. The division is always safe.

### Step 5: keep the fraction in the percentage

The percentage is a division of two whole numbers again, so step 1's problem returns. Our two phrases hide it, because their percentages are whole. We need a phrase with three ratings to see it.

<figure data-figure="percent"></figure>

We write `100.0`, not `100`, and round last. Rounding the share before multiplying by 100 would also lose digits: 0.67 becomes 67, not 66.67.

### Step 6: count repeated rows

Several customers can see the same result and give it the same rating. The rows then look the same, apart from `hit_id`. Merging them with `DISTINCT` changes the number of rows we divide by.

<figure data-figure="repeats"></figure>

### The whole query

```sql
SELECT phrase,
       ROUND(AVG(1.0 * stars / slot), 2) AS slot_score,
       ROUND(100.0 * SUM(CASE WHEN stars < 3 THEN 1 ELSE 0 END) / COUNT(*), 2) AS poor_percent
FROM result_ratings
GROUP BY phrase
ORDER BY phrase;
```

There is no `WHERE` and no join. One pass over the table gives both numbers.

<figure data-figure="result"></figure>

### In the interview

Say first that both numbers use every row of a phrase. Then say that a phrase with no poor rating must show 0.

Test it on small tables:

- a phrase with no poor rating, and one with only poor ratings;
- a rating of exactly 3, which is not poor;
- 3 stars in slot 2, where whole-number division loses the half;
- two poor ratings in three, where the percentage has a fraction;
- two rows that match in everything but their id.

No column can be NULL here. If `stars` could be, `AVG` would skip that row, but `COUNT(*)` would still count it. The percentage would come out too low, so divide by `COUNT(stars)` instead.

Databases differ on `/`. SQLite, PostgreSQL and SQL Server cut the fraction when both sides are whole numbers, while MySQL keeps it. Writing `1.0` and `100.0` is safe in all of them.

The query reads every row once. Without an index, the database sorts the rows or builds a hash table to group them. An index on `(phrase, slot, stars)` holds the rows in phrase order and has every column we need, so the database reads only the index and skips the sort. It still reads every entry.

A mid-level answer keeps every phrase and both fractions. A senior answer also explains what a missing rating should mean. If the page is read often, it may suggest a summary table with one row for each phrase, holding the sum of scores, the poor count and the row count.

### Check yourself

1. In step 1, why can't `AVG` or `ROUND` bring back the lost half?
2. In step 2, why does dividing the two averages give baguette 2 and not 2.5?
3. In step 3, why does joining back to the table repair bun but not baguette?
4. In step 4, what does a rating of exactly 3 add to the sum, and what does it add to the count?
5. In step 5, why does our main example not show the lost fraction?
6. In step 6, why does merging two equal rows make the poor percentage larger?

## The share is the average of a 0 or 1 flag

The average of ones and zeros is the number of ones divided by the number of rows. That is exactly our share, so one `AVG` can replace the `SUM`, the `CASE` and the `COUNT`.

<figure data-figure="flag-average"></figure>

```sql
SELECT phrase,
       ROUND(AVG(1.0 * stars / slot), 2) AS slot_score,
       ROUND(100.0 * AVG(stars < 3), 2) AS poor_percent
FROM result_ratings
GROUP BY phrase
ORDER BY phrase;
```

It does the same work and is shorter to write. It runs in SQLite and MySQL, where a comparison is 1 or 0. PostgreSQL can't average true and false, and SQL Server doesn't allow a comparison there. In those, write `AVG(CASE WHEN stars < 3 THEN 1.0 ELSE 0 END)`, which works everywhere.

Choose it when you know the database. Choose the first approach when the poor count is also wanted in the result, or when the reader should see both parts of the division.
