A choir sits in numbered seats, and the singers swap places in pairs. We want to know who sits in each seat afterwards.

<figure data-figure="seats"></figure>

Each seat needs a name from another row. Which row that is depends on the seat number, and the last seat may have no partner at all.

## Read the neighbouring seats in number order

### Step 1: put the neighbours on each row

A `SELECT` works on one row at a time, so seat 1 can't see who is in seat 2. We first copy the nearby names onto each row.

A window function does this. It computes a value for a row from other rows, and it keeps every row. `LEAD` reads the row after this one, and `LAG` reads the row before it. The `ORDER BY` inside `OVER` decides what "after" and "before" mean.

<figure data-figure="neighbours"></figure>

Each row now holds two names besides its own. At most one of them is the partner.

### Step 2: pick the partner

Seats pair up as 1 and 2, then 3 and 4. The odd seat always comes first in its pair. So an odd seat needs the next singer, and an even seat needs the previous one.

`seat_no % 2` gives the remainder after dividing by two, which tells odd from even. `CASE` then takes one name or the other.

<figure data-figure="choose"></figure>

An even seat always has a seat before it, so it never takes `NULL`. Only an odd seat at the very end can.

### Step 3: keep the last singer

With an odd number of seats, the last singer has no partner and should stay. `COALESCE` takes a list of values and returns the first that is not `NULL`. We give it the next singer, then the seat's own singer. Only the odd side of the `CASE` needs this, because an even seat always has a seat before it.

<figure data-figure="last-seat"></figure>

### Step 4: order by the seat, not by the typing

There is one easy way to spoil this. `row_key` looks like a natural order, since it counts 1, 2, 3. But it only says when a row was typed. Here is the same query with `ORDER BY row_key` in both windows.

<figure data-figure="typing-order"></figure>

One singer now sits in two seats and another in none. The `NULL` is a clue too: in seat order, an even seat never gets one. Wrapping the whole `CASE` in `COALESCE` would hide that `NULL`, but the seats would still be wrong.

When the rows happen to be typed in seat order, both versions agree. So this mistake passes the example and fails on a jumbled table.

Here is the whole query. The `WITH` names the rows from step 1, so the outer query can read them.

```sql
WITH paired AS (
  SELECT seat_no,
         singer,
         LEAD(singer) OVER (ORDER BY seat_no) AS next_singer,
         LAG(singer) OVER (ORDER BY seat_no) AS prev_singer
  FROM choir_seats
)
SELECT seat_no,
       CASE
         WHEN seat_no % 2 = 1 THEN COALESCE(next_singer, singer)
         ELSE prev_singer
       END AS singer
FROM paired
ORDER BY seat_no;
```

The last `ORDER BY` is still needed. The one inside `OVER` only sets who counts as a neighbour, and it doesn't promise the order of the result.

### In the interview

Say the rule first: an odd seat takes the next singer, an even seat takes the previous one, and a last odd seat keeps its own. Then ask whether the seat numbers have gaps. With a gap, the next row is no longer the next number, and this query would pair the wrong seats.

Test it on small tables. Try five seats, one seat, rows typed in a jumbled order, and an empty table. No column holds `NULL`, so a `NULL` from `LEAD` can only mean that there is no next seat.

The query reads the table once and sorts it by `seat_no`. An index on `seat_no` that also holds `singer` gives the rows already in order, so there is nothing to sort. A mid-level answer gets the odd count right. A senior answer also says what a gap would break, and what the index saves.

### Check yourself

- Why does each row need names from other rows before we can choose?
- Why does an odd seat look forward and an even seat look back?
- Which seat gets `NULL` from `LEAD`, and when does that matter?
- Why does only the odd side of the `CASE` need a fallback?
- What goes wrong if the windows are ordered by `row_key`?

## Look up the partner seat for each seat

The partner's number is easy to work out: one more for an odd seat, one less for an even seat. So we can fetch the partner by its number. The tempting way is an inner join, which loses the last seat.

<figure data-figure="partner-number"></figure>

The query below runs a small `SELECT` for each seat. When no partner exists, that `SELECT` gives `NULL`, and `COALESCE` puts the seat's own singer back.

```sql
SELECT s.seat_no AS seat_no,
       COALESCE(
         (SELECT t.singer
          FROM choir_seats t
          WHERE t.seat_no = CASE WHEN s.seat_no % 2 = 1 THEN s.seat_no + 1 ELSE s.seat_no - 1 END),
         s.singer) AS singer
FROM choir_seats s
ORDER BY s.seat_no;
```

A `LEFT JOIN` on the partner's number, with the same `COALESCE`, does the same job. This way beats the windows when seat numbers can have gaps, because it matches the number and not the next row. It also suits a request for a few seats only. It needs an index on `seat_no`; without one, every seat may scan the whole table.
