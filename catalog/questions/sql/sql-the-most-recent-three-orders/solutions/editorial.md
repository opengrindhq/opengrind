A ferry company wants each passenger's three most recent bookings. Here are two passengers and all their bookings.

<figure data-figure="desk"></figure>

The hard part is the cut. It must fall inside each passenger's own bookings, and it can land between two bookings made on the same day.

## Number each passenger's bookings newest first

### Why one cut fails

The first idea is to sort the table newest first and take three rows. That answers a different question: the three newest bookings of the whole company.

<figure data-figure="overall"></figure>

Each passenger needs a cut of their own.

### Give each passenger a list

A window function computes a value for each row from a group of related rows, and it keeps every row. `PARTITION BY passenger_id` makes one group for each passenger. `ORDER BY booked_on DESC` inside `OVER` puts the latest day first in each group. Then we can count down each list.

<figure data-figure="lists"></figure>

A `GROUP BY` would not do here, because it leaves one row for each passenger. We sort by `booked_on` and not by `booking_id` alone, because the ids don't follow the days.

### Break the tie on one day

Two bookings on one day need an order. `RANK` gives equal rows the same place. `ROW_NUMBER` gives every row its own number, but it needs to be told which of the two comes first.

<figure data-figure="same-day"></figure>

The statement gives the rule: the higher `booking_id` is the more recent. So `booking_id DESC` goes inside `OVER`, after `booked_on DESC`. Without it, `ROW_NUMBER` may put either booking third, and the result can change from run to run.

### Keep the first three numbers

`WHERE` can't see the number, because the database applies `WHERE` before it computes window functions. So we compute the number in a `WITH`, a named query that comes first. We name it `ranked`, and filter in the query that reads it.

<figure data-figure="cut"></figure>

### Leave short lists alone

It is tempting to first keep only passengers with three bookings or more. That loses rows we need.

<figure data-figure="busy"></figure>

Here is the whole query. The `ORDER BY` inside `OVER` only decides the numbers. The last `ORDER BY` sorts the result, and without it no order is promised.

```sql
WITH ranked AS (
  SELECT passenger_id, booking_id, booked_on,
         ROW_NUMBER() OVER (
           PARTITION BY passenger_id
           ORDER BY booked_on DESC, booking_id DESC) AS newest
  FROM ferry_bookings
)
SELECT passenger_id, booking_id, booked_on
FROM ranked
WHERE newest <= 3
ORDER BY passenger_id, booked_on DESC, booking_id DESC;
```

### In the interview

Say the rule first: three bookings for each passenger, and the higher id wins on a shared day. Then name the function, and say why `RANK` can return a fourth row.

Test it on small tables:

- a passenger whose third and fourth newest bookings share a day
- a passenger with exactly three bookings, and one with a single booking
- a passenger whose newest booking has the lowest id
- an empty table, which gives no rows

No column can be `NULL` here. If `booked_on` could be, ask where such a booking belongs before you write the sort.

The query reads every booking once and sorts them by passenger, day and id. An index, a sorted copy of some columns, on `(passenger_id, booked_on, booking_id)` can remove that sort. The query still reads every booking.

A mid-level answer gets the split and the tie right. A senior answer also says what the index saves. With a long history and few passengers, it suggests reading only three index entries for each passenger.

### Check yourself

- Why does `LIMIT 3` on the sorted table give the wrong rows?
- What does `PARTITION BY` do that `GROUP BY` does not?
- Two bookings share a day at the cut. What does `RANK` give them, and what does `ROW_NUMBER` give them?
- Why does the filter on the number sit outside the `WITH`?
- Why does a passenger with two bookings need no special rule?

## Count the newer bookings of each booking

Instead of numbering, ask each booking a question: how many of the same passenger's bookings are newer? A booking is in the top three when the answer is under three.

<figure data-figure="newer"></figure>

The query in brackets runs for each booking `b` and counts the newer ones. The rule for a shared day moves into its condition.

```sql
SELECT b.passenger_id, b.booking_id, b.booked_on
FROM ferry_bookings b
WHERE (
  SELECT COUNT(*)
  FROM ferry_bookings n
  WHERE n.passenger_id = b.passenger_id
    AND (n.booked_on > b.booked_on
         OR (n.booked_on = b.booked_on AND n.booking_id > b.booking_id))
) < 3
ORDER BY b.passenger_id, b.booked_on DESC, b.booking_id DESC;
```

It helps where window functions are missing. It costs more on long histories, because every booking is compared with the passenger's other bookings. An index on `(passenger_id, booked_on, booking_id)` limits each count to one passenger, but a passenger with many bookings is still slow.
