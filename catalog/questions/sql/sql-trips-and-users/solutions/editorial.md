A ferry line keeps its crossings in one table and its people in another. For each February day, we want the share of crossings that were cancelled. A crossing counts only when neither its passenger nor its skipper is barred. Here are both tables, with the answer worked out by hand.

<figure data-figure="meet"></figure>

The hard part is deciding which crossings count. The barred flag is in the other table, and each crossing needs it twice, once for each person.

## Join both people, keep unbarred

### Look up both people

A crossing holds two ids, and each one leads to a different person. One join finds one person, so we join `people` twice. The two copies need two names: `p` for the passenger and `s` for the skipper.

<figure data-figure="two-lookups"></figure>

Every id has exactly one row in `people`. So the joins neither lose a crossing nor repeat one.

### Drop a crossing if either person is barred

Now each crossing has both flags in its row. We add one test to each join, so a barred person is never a match. A plain `JOIN` drops a row that has no match.

<figure data-figure="both-flags"></figure>

### Count for each day

We want one row for each day, with two numbers in it: how many crossings were cancelled, and how many counted. First `WHERE` keeps the days from 1 to 28 February. `BETWEEN` includes both ends. Then a `CASE` marks each cancelled crossing with 1 and every other with 0, so adding up the marks counts the cancelled ones.

<figure data-figure="one-row-a-day"></figure>

### Divide as decimals

The share is one count divided by the other. In SQLite, a whole number divided by a whole number gives a whole number.

<figure data-figure="share"></figure>

We write this as `SUM(...) * 1.0 / COUNT(*)`, with `ROUND(..., 4)` around it.

### What goes wrong with one test missing

It is easy to forget the barred people, or to test only the passenger. The next picture runs both mistakes on 5 February, beside the right query.

<figure data-figure="missing-test"></figure>

### Leave out a day with nothing to count

Another tempting query keeps every crossing and puts the tests inside the sums. Its counts are right, but it reports a day too many.

<figure data-figure="empty-day"></figure>

So we drop the rows before `GROUP BY` runs. Then a day with no counted crossing has no row, and we never divide by zero.

### The whole query

```sql
SELECT c.sailed_on AS sailed_on,
       ROUND(SUM(CASE WHEN c.cancelled_by IS NOT NULL THEN 1 ELSE 0 END) * 1.0 / COUNT(*), 4) AS cancelled_share
FROM crossings c
JOIN people p ON p.person_id = c.passenger_id AND p.barred = 0
JOIN people s ON s.person_id = c.skipper_id AND s.barred = 0
WHERE c.sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
GROUP BY c.sailed_on
ORDER BY c.sailed_on;
```

With a plain `JOIN`, the two barred tests could also go in `WHERE`. The result is the same.

### In the interview

Say first which crossings count: both people unbarred, and a day in February. Then say that a day with no such crossing is left out. Only then write a join.

Test it on small tables:

- a day with a barred passenger, and a day with a barred skipper
- a day where every crossing has a barred person
- a day where nothing was cancelled, which shows 0
- crossings on 31 January, 1 February, 28 February and 1 March
- a day with one cancelled crossing out of three
- no crossings at all, which gives no rows

`cancelled_by` is the only column that can be `NULL`. Test it with `IS NOT NULL`, since `= NULL` is never true.

The query reads the crossings and finds two people for each one. Those lookups use the primary key of `people`. An index on `crossings(sailed_on)` lets the database read only the February rows, and in day order, which also helps `GROUP BY`.

A mid-level answer tests both people and gets the decimal division right. A senior answer also explains why the tests come before the grouping, and what the index on `sailed_on` saves.

### Check yourself

- Why does the query join `people` twice?
- Crossing 4 has an unbarred passenger. Which test drops it?
- What does `COUNT(*)` count, once the joins and `WHERE` have run?
- What does one cancelled crossing out of three give without the `1.0`?
- Why is 28 February in the answer with 0, while 6 February is not there at all?

## Exclude barred people by subquery

We can also leave `people` out of the joins. List the ids of the barred people once, then check both ids of each crossing against that list.

<figure data-figure="barred-list"></figure>

```sql
SELECT c.sailed_on AS sailed_on,
       ROUND(SUM(CASE WHEN c.cancelled_by IS NOT NULL THEN 1 ELSE 0 END) * 1.0 / COUNT(*), 4) AS cancelled_share
FROM crossings c
WHERE c.sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
  AND c.passenger_id NOT IN (SELECT person_id FROM people WHERE barred = 1)
  AND c.skipper_id NOT IN (SELECT person_id FROM people WHERE barred = 1)
GROUP BY c.sailed_on
ORDER BY c.sailed_on;
```

This reads much like the task, and it works well when few people are barred, because the list is short. The joins are the better choice when the result also needs something about the people, such as a name.

Take care with `NOT IN` when the list can hold a `NULL`: then it keeps no rows at all. Here the list holds primary keys, and those are never `NULL`.
