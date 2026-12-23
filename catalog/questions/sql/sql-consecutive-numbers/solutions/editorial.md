A ferry company counts the people on board again and again, and numbers the headcounts. We want every number of passengers that stays the same for at least three headcounts in a row.

<figure data-figure="headcounts"></figure>

The hard part is "in a row". No column says where a stretch starts or ends. Two things break one: a headcount with another number of passengers, and a `head_id` with no row.

## Group each unbroken stretch

### See why a plain count fails

The task says "at least three", so counting rows is the natural first try.

<figure data-figure="rows-only"></figure>

A `COUNT(*)` for each number of passengers can't tell a stretch from rows spread over the day. Grouping by passengers alone is too coarse. We need one group for each stretch.

A window over the last three rows of each number has the same blind spot. It finds three rows, but it never asks whether their `head_id` values follow each other.

### Give each stretch its own number

To group by stretch, every row must carry something that names its stretch. We can build it from two numbers. One is `head_id`. The other is the row's place among the rows with the same number of passengers.

`ROW_NUMBER()` gives the place. It is a window function: it reads other rows to work out a value, but it keeps every row. `PARTITION BY` splits the rows into parts, and each part gets its own numbering.

<figure data-figure="stretch-number"></figure>

The place goes up by one on every row, whatever the gap in `head_id`. So the difference holds still inside a stretch and grows at every break. It never comes down again, so two stretches of one number of passengers can't share it.

The headcounts here start at one. If they started at a hundred, every difference would be larger by the same amount, and the groups would not change.

### Keep each number of passengers apart

It is easy to forget `PARTITION BY` and number the whole table once. The result looks almost the same.

<figure data-figure="one-line"></figure>

With `PARTITION BY passengers`, the rows in between take no place in the numbering. The place stands still while `head_id` moves on, and the break shows.

### Make one row for each stretch

Now we can group. Each group is one stretch, and its number of rows is its length.

<figure data-figure="groups"></figure>

The stretch number only means something within one number of passengers. That is why the `GROUP BY` needs both columns.

The number has to be worked out in a step of its own, before the grouping. The database runs `GROUP BY` before window functions, so one query can't group by a window function it computes itself. We put it in a `WITH`, a named step that the next one reads.

### Keep the long ones, once

The last step tests the length. `HAVING` is the filter that runs after grouping, so it can use `COUNT(*)`. `WHERE` runs too early for that.

<figure data-figure="answer"></figure>

`DISTINCT` is easy to leave out, because most small tables have at most one long stretch for each number.

Here is the whole query.

```sql
WITH stretches AS (
  SELECT passengers,
         head_id - ROW_NUMBER() OVER (PARTITION BY passengers ORDER BY head_id) AS stretch
  FROM ferry_headcounts
)
SELECT DISTINCT passengers
FROM stretches
GROUP BY passengers, stretch
HAVING COUNT(*) >= 3;
```

### In the interview

Say what breaks a stretch before you write anything: another number of passengers, or a missing `head_id`. Then say why `head_id` minus the place changes at both. This kind of problem is called gaps and islands, and the stretches are the islands.

Test it on small tables. Try three equal rows with a missing `head_id` between them, and three with another number between them. Try a stretch of four, a number with two long stretches, and an empty table. `passengers` is never `NULL` here. If it could be, you would ask whether equal `NULL`s make a stretch, because `PARTITION BY` puts them together.

The query reads the table once and sorts it by `passengers` and `head_id` for the numbering. An index on those two columns gives the rows in that order, so that sort can go. The database still visits every row, and it may sort or hash the rows again for the `GROUP BY`.

A mid-level answer gets both kinds of break right and returns each number once. A senior answer also explains why two stretches can't share a number, and what the sort costs on a large table.

### Check yourself

- Which two things break a stretch, and why does a plain `COUNT(*)` miss both?
- Why does `head_id` minus the place stay the same inside a stretch?
- What goes wrong without `PARTITION BY passengers`?
- Why must the `GROUP BY` name `passengers` as well as `stretch`?
- Why is `DISTINCT` needed after `HAVING`?

## Check each three-row block directly

A stretch of at least three must contain a block of exactly three. So we can look for the block itself: a row whose next two `head_id` values hold the same number of passengers. The picture uses another small table, with a missing `head_id` and a stretch of four.

<figure data-figure="blocks"></figure>

```sql
SELECT DISTINCT a.passengers
FROM ferry_headcounts a
JOIN ferry_headcounts b ON b.head_id = a.head_id + 1 AND b.passengers = a.passengers
JOIN ferry_headcounts c ON c.head_id = a.head_id + 2 AND c.passengers = a.passengers;
```

The joins use `head_id + 1` and `head_id + 2`, not the next rows. That is what makes a missing `head_id` count as a break.

This version is quicker to write and easy to explain. It needs no window function, and `head_id` is the primary key, so each lookup is direct. It is a good choice when the length is small and fixed. A stretch of ten would need nine joins, while the first query only changes the number in `HAVING`.
