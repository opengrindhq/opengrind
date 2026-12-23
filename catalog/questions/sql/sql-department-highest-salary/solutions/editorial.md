A clinic wants to know who is paid the most in each ward. Here are its wards, its nurses, and who should come back.

<figure data-figure="tables"></figure>

The hard part is what to compare each pay with. The same pay can be the top in one ward and below the top in another.

## Compare each nurse with the top pay of their ward

### Try one top pay for everyone

The first idea is to find the highest pay in the table and keep the nurses who earn it.

<figure data-figure="whole-table"></figure>

One figure can't stand for every ward. Each ward needs its own top.

### Try a list of tops

So we group the nurses by ward and take the highest pay of each group. Then we keep any nurse whose pay is in that list.

<figure data-figure="any-top"></figure>

This can look right for a long time. It fails only when a lower pay in one ward equals the top of another. The list has the right figures, but the filter doesn't ask which ward each one belongs to.

### Look only at the nurse's own ward

We need the top pay of this nurse's ward, for each nurse in turn. A subquery, a query inside another one, can do that when it uses a value from the outer row. That is called a **correlated subquery**.

The query reads `nurses` twice, so each copy gets a short name. `n` is the nurse we are deciding on. `m` is the whole table read again, inside the subquery. The condition `m.ward_id = n.ward_id` then keeps only the nurses of `n`'s ward.

<figure data-figure="own-ward"></figure>

A nurse who is alone in a ward needs no special rule. The subquery reads that nurse's own row too, so there is always something to compare with.

A test that looks for a colleague on the same pay or less has no such row. It loses the nurse who works alone. In a bigger ward it also keeps a nurse in the middle, who beats someone but not everyone.

<figure data-figure="alone"></figure>

### Keep the equal ones and add the ward's name

Now each nurse has the right figure beside them. We keep the rows where the two are equal, then join `wards` to get the name.

<figure data-figure="filter-and-name"></figure>

### Why not take the first nurse of each ward

It is tempting to sort each ward by pay and take the first row. That answers a different question: one nurse for each ward, not everyone on the top pay.

<figure data-figure="first-in-ward"></figure>

The sort says nothing about which of two equal nurses comes first, so even the one it returns can change.

### Why not start from the wards

The other slip is a `LEFT JOIN` from `wards`, with `OR n.nurse_id IS NULL` added so that no ward is lost.

<figure data-figure="from-wards"></figure>

The question leaves out a ward with no nurses. Starting from `nurses` with a plain `JOIN` does that on its own.

Here is the whole query.

```sql
SELECT w.ward_name AS ward_name,
       n.full_name AS full_name,
       n.weekly_pay AS weekly_pay
FROM nurses n
JOIN wards w ON w.ward_id = n.ward_id
WHERE n.weekly_pay = (
  SELECT MAX(m.weekly_pay)
  FROM nurses m
  WHERE m.ward_id = n.ward_id
);
```

### In the interview

Say the rule first: a nurse stays when their pay equals the top pay of their own ward. Then ask about ties and empty wards, since both change the query.

Test it on small tables:

- two nurses on the top pay of one ward
- a ward with one nurse, and a ward with none
- a pay that is below the top in one ward and the top in another
- wards but no nurses, which gives no rows

No column here holds `NULL`. If a pay could be missing, `MAX` would skip it. That nurse would drop out, because `NULL` equals nothing.

Without an index, the subquery may scan all the nurses for each nurse. That is slow on a big table. An index, a sorted copy of some columns, on `(ward_id, weekly_pay)` lets the database go straight to the last entry of the ward, which is its top pay.

A mid-level answer compares within the ward and keeps ties. A senior answer also says how often the subquery runs, what the index changes, and when a window function is better.

### Check yourself

- Why does one top pay for the whole table lose a ward?
- When does a list of every ward's top let in the wrong nurse?
- What does `m.ward_id = n.ward_id` change about the rows the subquery reads?
- Why does a tie need no extra rule in this query?
- What does sorting a ward and taking one row lose?
- Why does a ward with no nurses never appear when we start from `nurses`?

## Top pay per ward as a window, then filter

A window function computes a value for each row from a group of related rows, and it keeps every row. So `MAX` can put each ward's top pay beside its nurses without a second look at the table for each nurse.

<figure data-figure="window-top"></figure>

`WHERE` runs before window functions, so it can't see `top_pay` in the same `SELECT`. That is why the filter sits in an outer query.

```sql
SELECT ward_name, full_name, weekly_pay
FROM (
  SELECT w.ward_name AS ward_name,
         n.full_name AS full_name,
         n.weekly_pay AS weekly_pay,
         MAX(n.weekly_pay) OVER (PARTITION BY n.ward_id) AS top_pay
  FROM nurses n
  JOIN wards w ON w.ward_id = n.ward_id
) t
WHERE weekly_pay = top_pay;
```

It beats the subquery on a big table with no useful index, because it groups the nurses by ward once. The subquery is shorter, and it also works where window functions are missing.
