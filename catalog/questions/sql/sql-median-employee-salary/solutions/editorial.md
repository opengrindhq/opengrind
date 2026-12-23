A bicycle repair chain runs several shops. For each shop we want the technician whose pay is in the middle, or the two technicians when the shop has an even number.

<figure data-figure="staff"></figure>

The hard part is turning "the middle" into exact places. One rule must give one place for an odd shop and two for an even one. It must also hold when two technicians earn the same.

## Number the places, keep the middle ones

### Put each shop in a line

A place needs a line, so we sort each shop by pay. A window function can do this. It computes a value for each row from a group of related rows, and it keeps every row. `PARTITION BY shop` makes one group for each shop, and `ORDER BY` sorts inside it.

<figure data-figure="lines"></figure>

The statement gives the tie rule, and the query must state it too. With `ORDER BY monthly_pay` alone, the database may put either tied technician first. The `tech_id` is unique, so adding it leaves only one possible order.

### Work out the middle places

Now the places are fixed, and the middle depends only on how many technicians the shop has. Call that number n. A natural first idea is half of n and the next place.

<figure data-figure="middle"></figure>

The pair `(n + 1) / 2` and `(n + 2) / 2` works because the dropped half now falls where we want it. For three, the exact halves are 2 and 2.5, and 2.5 drops to 2: one place. For four, they are 2.5 and 3, and 2.5 drops to 2: both middle places.

A shop with one technician needs no special rule: both sums give its only place. Half of n was harmless there too, because nobody holds place 0.

### Keep the rows in those places

Each row now needs its shop's size beside its place. `COUNT(*) OVER (PARTITION BY shop)` writes it there. The pictures call it n, and the query calls it `headcount`. A `GROUP BY` would give the size too, but it would fold the shop into one row and lose the technicians.

A `WHERE` can't read a window function in the same `SELECT`, because the database applies `WHERE` first. So we compute both columns, the place and the size, in a `WITH`, a named step. Then we filter in the query that reads it.

<figure data-figure="cut"></figure>

### Keep places, not pays

It is tempting to find the middle pay first and then return everyone who earns it. `RANK` ordered by `monthly_pay` alone makes a similar mistake, because it gives equal pays the same place. Both can work until two technicians share a pay.

<figure data-figure="shared-pay"></figure>

The question asks who holds the middle place, and only one technician can hold a place. `ROW_NUMBER` gives every row its own number, and `tech_id` in its order says who gets which.

Here is the whole query.

```sql
WITH ranked AS (
  SELECT shop,
         tech_id,
         monthly_pay,
         ROW_NUMBER() OVER (PARTITION BY shop ORDER BY monthly_pay, tech_id) AS place,
         COUNT(*) OVER (PARTITION BY shop) AS headcount
  FROM technicians
)
SELECT shop, tech_id, monthly_pay
FROM ranked
WHERE place IN ((headcount + 1) / 2, (headcount + 2) / 2)
ORDER BY shop, monthly_pay, tech_id;
```

`IN` keeps a row once, even when both sums give the same place.

### In the interview

Say two rules before you write anything. Tied pays line up by `tech_id`, and an even shop returns two rows. Then say which places those are for a shop of three and a shop of four.

Test it on small tables: an odd shop, an even shop, a shop with one technician, and a tie on the middle pay. No column holds `NULL` here. If a pay could be missing, ask whether that technician counts, because it changes the size and so the middle.

Check how your database divides. In SQLite and PostgreSQL, two whole numbers give a whole number. In MySQL, `/` keeps the half, so use `DIV` there.

The query reads the table once and sorts it by shop, pay and `tech_id`. An index on those three columns can hand the rows over already sorted. A mid-level answer handles the odd and even sizes and the tie. A senior answer also explains why the order needs a unique column, and what the index saves.

### Check yourself

- Why does the `ORDER BY` inside `OVER` need `tech_id`?
- For a shop of five, what do half and the next place give? What do the two sums give?
- Why is `COUNT(*) OVER` used here, and not `GROUP BY`?
- What does `RANK`, ordered by pay alone, do to two technicians who share the middle pay?

## Count the technicians ahead of each one

A place can also be counted. A technician's place is one more than the number of colleagues ahead in the same shop's line. "Ahead" means on lower pay, or on equal pay with a lower `tech_id`.

<figure data-figure="ahead"></figure>

The first inner query counts who is ahead. The other two count the shop and work out its middle places, with the same sums as before.

```sql
SELECT t.shop, t.tech_id, t.monthly_pay
FROM technicians AS t
WHERE 1 + (
        SELECT COUNT(*)
        FROM technicians AS u
        WHERE u.shop = t.shop
          AND (u.monthly_pay < t.monthly_pay
               OR (u.monthly_pay = t.monthly_pay AND u.tech_id < t.tech_id))
      ) IN (
        (SELECT (COUNT(*) + 1) / 2 FROM technicians AS v WHERE v.shop = t.shop),
        (SELECT (COUNT(*) + 2) / 2 FROM technicians AS v WHERE v.shop = t.shop)
      )
ORDER BY t.shop, t.monthly_pay, t.tech_id;
```

It is the one to use where window functions are missing. On a big table it is slower, because it reads the shop again for every technician. An index on `shop`, `monthly_pay` and `tech_id` limits each read to one shop, but a large shop still costs a lot.
