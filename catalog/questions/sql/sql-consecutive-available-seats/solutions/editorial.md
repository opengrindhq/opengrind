A ferry company numbers the seats along one row. We want every free seat with a free seat right beside it.

This is the example we follow to the end.

<figure data-figure="deck"></figure>

The eye sees which seats touch. A query sees one row at a time, so we must tell it where to find the seat beside, and to look on both sides.

## A free neighbour on either side

### Next to means one number apart

The rows come in seat order, so it is tempting to take the row before and the row after as the neighbours. That works until a number is missing.

<figure data-figure="places"></figure>

So the place in the table tells us nothing. The numbers decide: the seat beside seat 12 is seat 11 or seat 13, if that row exists.

### Look up both numbers

Now a seat can compute its neighbours' numbers. It takes one from its own number, adds one, and looks for those two rows in the same table.

First, though, the seat must be free itself.

<figure data-figure="lookups"></figure>

A lookup can end in three ways: a free seat, a taken seat, or no row at all. Only the first one helps. So the condition on the neighbour has two parts, the number and `is_free = 1`.

In SQL, `EXISTS (...)` does this lookup. It is true when the query inside it finds at least one row.

### Accept a neighbour on either side

Each free seat now has two findings, and one free neighbour is enough. The common slip is to look one way only.

<figure data-figure="either-side"></figure>

A pair of seats shows it best. The first has its neighbour above, and the second has it below. A query that looks one way returns half of the pair.

### Return each seat once

A join could also find the neighbours. But it answers a different question, "which neighbours are there?", and gives a row for each one.

<figure data-figure="once"></figure>

`SELECT DISTINCT` after the join would remove the repeat, and the rows would be right. `EXISTS` never makes it.

### The whole query

```sql
SELECT s.seat_no
FROM ferry_seats s
WHERE s.is_free = 1
  AND (EXISTS (SELECT 1 FROM ferry_seats n WHERE n.seat_no = s.seat_no + 1 AND n.is_free = 1)
    OR EXISTS (SELECT 1 FROM ferry_seats p WHERE p.seat_no = s.seat_no - 1 AND p.is_free = 1))
ORDER BY s.seat_no;
```

The brackets around the `OR` matter. `AND` binds tighter than `OR`, so without them the last test would stand on its own, and a taken seat with a free seat below it would be returned.

### In the interview

Say first what "next to" means: both seats exist, and their numbers differ by exactly one. Then say that you will check both sides, and why one side loses the end of a run.

Test it on small tables:

- a pair, where each seat has its neighbour on a different side;
- two free seats with a missing number between them, which must not come back;
- a taken seat between two free ones, which gives no rows;
- a run of three or more, where each seat must come back once;
- no free seats, or an empty table, which gives no rows.

Neither column is ever `NULL`. If `is_free` could be, `is_free = 1` would not be true for that seat, so it would count as not free.

The query reads the seats once and makes at most two lookups for each free seat. `seat_no` is the primary key, so each lookup goes straight to its row and no other index is needed. The key also gives the rows in seat order, so there is nothing to sort.

A mid-level answer checks both sides by number. A senior answer also says why the join repeats a seat, and what each lookup costs.

### Check yourself

- Seats 13 and 15 are in neighbouring rows of the table. Why are they not next to each other?
- Seat 16 has a free seat on both sides. Which part of the query leaves it out?
- Which seat of a run is lost if we test only the higher side? Which is lost if we test only the lower side?
- How many rows does the join give for a seat with two free neighbours, and why does `EXISTS` give one?

## Neighbours among free seats only

Put only the free seats in line, by number. If any free seat touches this one, it must be the nearest free seat before or after it. So those two are all we need to check.

`LAG` and `LEAD` are window functions: they read a value from another row and keep every row. `LAG` reads the row before, and `LEAD` reads the row after.

<figure data-figure="free-list"></figure>

A missing seat and a taken seat look the same here: both leave a jump of more than one. A `NULL` jump passes no test, so the first and last free seats depend on their other side.

```sql
WITH free AS (
  SELECT seat_no FROM ferry_seats WHERE is_free = 1
),
linked AS (
  SELECT seat_no,
         LAG(seat_no) OVER (ORDER BY seat_no) AS prev_free,
         LEAD(seat_no) OVER (ORDER BY seat_no) AS next_free
  FROM free
)
SELECT seat_no
FROM linked
WHERE seat_no - prev_free = 1 OR next_free - seat_no = 1
ORDER BY seat_no;
```

The taken seats must go before the window functions run. If they stayed, `LAG` could read a taken seat, and a jump of one would no longer mean a free neighbour.

It beats the lookups when `seat_no` has no index. It then needs one sort, where each lookup would read the whole table. With the primary key we have here, both are quick, and the first query is easier to read.
