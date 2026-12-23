A concert venue has several halls, and some bookings of a hall run into each other. We want the stretches of time each hall is taken, with overlapping bookings merged into one block.

<figure data-figure="bookings"></figure>

Two bookings can belong to one block without ever meeting, because a third one links them. That chain is what makes this question hard.

## Number the blocks, then merge each one

### Try joining the overlaps

Two bookings of a hall overlap when each starts before the other ends. That test fits a join, so a natural first try is to join the table to itself. Then each booking takes the earliest start and the latest end among the bookings it overlaps.

<figure data-figure="pairs"></figure>

Joining again would follow the chain one more link, but a chain can have any length. We need a way that reads a whole chain in one pass.

### Find when everything before is over

Sort each hall's bookings by start and read down the list. At each booking, one fact about the rows above matters: when is the last of them over? A window function can tell us. It computes a value for each row from a set of related rows, and it keeps every row.

The set here is all the rows above in the same hall. `ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING` says so: from the first row of the list to the row just before this one. The times are text, but year first and seconds last, so `MAX` on the text gives the latest time.

<figure data-figure="latest-end"></figure>

Two bookings that start together can come in either order. The second always starts before the first one ends, so they stay in one block. We add `booking_id` to the sort only to keep the order fixed.

### Mark each new block and count the marks

Now compare each start with the latest end above it. Every row above started no later than this one. So if any of them is still running, the two bookings overlap.

If none is running, nothing above meets this booking. Nothing above meets a later booking either, since later ones start no earlier. The old block is finished, and a new one opens here.

<figure data-figure="blocks"></figure>

### Merge each block

A block is now a hall and a number, so an ordinary `GROUP BY` can finish the job.

<figure data-figure="merge"></figure>

Here is the whole query. Each `WITH` step is a named query that the next one reads.

```sql
WITH marked AS (
  SELECT booking_id, hall_code, starts_at, ends_at,
         MAX(ends_at) OVER (
           PARTITION BY hall_code ORDER BY starts_at, booking_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
         ) AS latest_end
  FROM hall_bookings
),
flagged AS (
  SELECT booking_id, hall_code, starts_at, ends_at,
         CASE WHEN latest_end IS NULL OR starts_at >= latest_end THEN 1 ELSE 0 END AS is_new
  FROM marked
),
numbered AS (
  SELECT hall_code, starts_at, ends_at,
         SUM(is_new) OVER (
           PARTITION BY hall_code ORDER BY starts_at, booking_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
         ) AS block
  FROM flagged
)
SELECT hall_code, MIN(starts_at) AS merged_start, MAX(ends_at) AS merged_end
FROM numbered
GROUP BY hall_code, block
ORDER BY hall_code, merged_start;
```

### Two tests that look right

Many first answers use `LAG`, which reads one value from the row just above. That end is not always the latest one. Another slip is `>` where the test needs `>=`.

<figure data-figure="wrong-tests"></figure>

### Keep the halls apart

`PARTITION BY hall_code` stands in both window functions. Leave it out, and times from one hall decide the blocks of another. Grouping by the hall does not repair that, because the block numbers are already wrong.

<figure data-figure="no-hall"></figure>

The grouping needs the hall too. Without it there, bookings of both halls with the same number would share one row.

### In the interview

First ask whether two bookings that only touch should merge, because it decides between `>=` and `>`. Then say the idea: a booking joins the block when it starts before the latest end so far in its hall.

Test it on small tables:

- a short booking inside a long one, then a third that starts before the long one ends
- a booking that starts at the moment another ends
- two bookings with the same start and different ends
- two halls booked at the same times
- an empty table, which gives no rows

No column here can be `NULL`. If `ends_at` could be, ask what it means. A booking still running would keep its block open, but `MAX` skips a `NULL`.

The query reads each booking once and sorts them by hall and start. An index, a sorted copy of some columns, on `(hall_code, starts_at, booking_id)` can remove that sort. The query still reads every booking. The self-join compares many pairs of one hall's bookings, so it slows down much faster as a hall's list grows.

A mid-level answer handles the nested booking and the touching one. A senior answer also says why the latest end is enough, and what the index saves.

### Check yourself

- Two bookings never meet, yet they are in one block. How?
- Why does the self-join give more rows than there are blocks?
- Why must the window leave out the row itself?
- What does a `NULL` latest end mean, and which mark does it get?
- Why do we group by the hall as well as the block number?
- When is the end just above not the latest end?
