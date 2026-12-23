A ferry company keeps one row for each ticket it sells. We want every rider who bought two tickets within seven days of each other.

<figure data-figure="tickets"></figure>

A `WHERE` looks at one row at a time, and the two days we must compare sit on two different rows. The hard part is deciding what counts as a pair: which two tickets, and how far apart.

## Pair each ticket with the rider's other tickets

### Put two tickets on one row

To compare two tickets, we need both days on the same row. A self-join does that: the query reads the same table twice, under the names `a` and `b`, and matches the rows by `rider`.

There is a trap in it. A ticket has the same rider as itself, so it matches itself too. The picture uses two of the riders to keep it small.

<figure data-figure="meet-itself"></figure>

So the join needs a second condition, `b.ticket_id <> a.ticket_id`. The ticket id is the only column sure to tell two tickets apart. Two tickets bought on one day share the rider and the day, and often the fare.

### Count the days between them

The days are stored as text, and subtracting text does not count days. SQLite would read only the year from each one. `julianday` turns a date into a day number, so the subtraction also works across the end of a month or a year.

<figure data-figure="days-between"></figure>

`ABS` gives a number without its sign. The gap is then the same whichever ticket comes first.

### Keep the close pairs, and list each rider once

Now we can apply the limit. One rider can still have several rows, so the list needs one more step.

<figure data-figure="cut"></figure>

### Check both ends of the limit

"At most seven" has two ends that are easy to get wrong: a gap of exactly seven, and a gap of zero. Here are three tempting tests beside the right one, on the same pairs. The last asks for a strictly earlier ticket, to stop a ticket meeting itself.

<figure data-figure="limits"></figure>

Here is the whole query.

```sql
SELECT DISTINCT a.rider AS rider
FROM ferry_tickets AS a
JOIN ferry_tickets AS b
  ON b.rider = a.rider
 AND b.ticket_id <> a.ticket_id
 AND ABS(julianday(b.bought_on) - julianday(a.bought_on)) <= 7;
```

### In the interview

Say what a pair is before you write anything: two different tickets, one rider, at most seven days apart. Ask whether exactly seven days counts, and whether the same day counts.

Test it on small tables. Try gaps of zero, seven and eight days, a rider with one ticket, a pair across the end of a month, and an empty table. No rider or day is `NULL` here. If a day could be, its gap would be `NULL` and the pair would drop out.

The join compares each ticket with every ticket of the same rider. An index on `rider` finds those tickets without scanning the whole table. A rider with many tickets still costs a lot, because the pairs grow with the square of the tickets.

A mid-level answer gets the limits right and keeps a ticket from meeting itself. A senior answer also says how the pairs grow, and offers the next approach.

### Check yourself

- Why does a rider with one ticket get into the answer if we join on `rider` alone?
- What does the subtraction give when the later ticket comes first, and why does that matter?
- Why is each rider in the kept rows at least twice?
- Which rider is lost if we ask for a strictly earlier ticket?

## Gap from the previous ticket

We can also sort each rider's tickets by day and compare each one only with the ticket just before it. `LAG` is a window function that reads a value from the row before. `PARTITION BY rider` keeps each rider's tickets apart, so a first ticket never looks back at another rider.

<figure data-figure="neighbours"></figure>

The days are sorted, so no gap is negative and `ABS` is not needed. No ticket comes before itself, so no id check is needed either.

This looks at fewer pairs than the self-join. The next picture takes a rider with more tickets, to show that no close pair is missed.

<figure data-figure="skipped"></figure>

```sql
WITH gaps AS (
  SELECT rider,
         julianday(bought_on) - julianday(LAG(bought_on) OVER (PARTITION BY rider ORDER BY bought_on, ticket_id)) AS gap_days
  FROM ferry_tickets
)
SELECT DISTINCT rider AS rider
FROM gaps
WHERE gap_days <= 7;
```

It beats the self-join when riders have many tickets. It makes one row for each ticket, not one for each pair, and its main cost is a sort. An index on `rider` and `bought_on` can remove most of that sort.
