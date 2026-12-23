A shop wants the shoppers who were not referred by shopper 3. Each row of `shoppers` holds the id of the shopper who referred this one, or `NULL` when nobody did.

<figure data-figure="wanted"></figure>

The hard part is Ada. Nobody referred Ada, so Ada belongs in the result, but the filter most people write first loses that row.

## Different from 3, or missing

There is one table and no grouping, so all the work is in the `WHERE` test. We start with the plain test and watch what it does to each row.

### Compare with 3

"Not referred by shopper 3" reads like `referred_by <> 3`. Here is that test on every row.

<figure data-figure="compare"></figure>

The plain test is right for every shopper who has a referrer. It fails only where the cell is empty, and no error warns you.

### Ask for the empty cell

Ada needs a test of its own. Two come to mind, and they look almost the same.

<figure data-figure="asking"></figure>

Two unknown values are not known to be equal. That is why `= NULL` can't find an empty cell, and why SQL has `IS NULL` as a separate test.

### Join the two tests with OR

A shopper belongs in the result if the referrer is not 3, or if there is no referrer. `OR` says exactly that. Here it is first with the comparison that never works, then with `IS NULL`.

<figure data-figure="either"></figure>

The second table agrees with the results we worked out by hand.

### Return the nicknames

The last clause picks the column to show.

<figure data-figure="answer"></figure>

If two kept shoppers share a nickname, it comes back twice, once for each shopper. The question asks for one row per shopper, so don't add `DISTINCT`.

Here is the whole query.

```sql
SELECT nickname
FROM shoppers
WHERE referred_by <> 3 OR referred_by IS NULL;
```

### Leave the referrer's row alone

It is tempting to look up each shopper's referrer first, with a join from the table to itself. That goes wrong when shopper 3 has no row.

<figure data-figure="lookup"></figure>

An id in `referred_by` may point at no row at all. The join then gives the same `NULL` for "referred by nobody" and for "referred by someone who isn't in the table". The number in `referred_by` still tells them apart.

### In the interview

Say first what should happen to a shopper nobody referred. Then say that `referred_by <> 3` is neither true nor false for that row, so it needs a second test.

Test it on small tables: every `referred_by` is `NULL`, every one is 3, and shopper 3 has no row. The first should return everyone, and the second nobody.

The query reads each row once, with no join. An index on `referred_by` helps little when most shoppers pass the test, because the database still has to visit most rows.

At mid level, keep the empty cells and explain why the plain test drops them. At senior level, also name the comparison that treats `NULL` as an ordinary value. Standard SQL writes `referred_by IS DISTINCT FROM 3`, and SQLite also accepts `referred_by IS NOT 3`. Check what your database supports.

### Check yourself

1. Which shoppers should come back, and why is Ada one of them?
2. What does `referred_by <> 3` give for Ada, and what does `WHERE` do with that?
3. Why does `= NULL` never find an empty cell, and what does `IS NULL` ask instead?
4. Which of the two tests keeps Ada, which keeps Di and Ed, and why does Bo fail both?
5. When two kept shoppers share a nickname, how many rows come back?
6. Why does looking up the referrer's row let Bo in?

## Replace NULL before comparing

We can also remove the `NULL` before the comparison. `COALESCE(referred_by, 0)` gives `referred_by` when there is one, and 0 when the cell is empty.

<figure data-figure="filled"></figure>

```sql
SELECT nickname
FROM shoppers
WHERE COALESCE(referred_by, 0) <> 3;
```

This is a single test, so it is handy when the filter has many other conditions. But the reader has to work out why 0 is there, and a badly chosen number breaks it silently. A plain index on `referred_by` also can't be searched once the column is inside a function. The two tests say what they mean, so we prefer them.
