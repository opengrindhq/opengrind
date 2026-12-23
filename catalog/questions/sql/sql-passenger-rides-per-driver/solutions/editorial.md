A hiking club shares cars. Each lift has one driver and one passenger. For every member who drove, we want the number of lifts they took as the passenger.

Take six lifts and four members, who have the ids 21, 34, 47 and 60.

<figure data-figure="meet"></figure>

The question is hard because one column decides who is listed and the other decides what we count.

## Distinct drivers joined to per-passenger counts

### A tempting start: match lifts to lifts

Both columns are in one table, so many people join the table to itself. They match each lift a member drove to each lift that member took, group by the driver and count.

<figure data-figure="multiplied"></figure>

The query runs without an error, and small tests often pass. The cause is the repeated driver: each extra row for a driver repeats every lift that driver took. So each driver needs one row before we match. We also count the lifts first, so the match only has to look up a finished count.

### Step 1: list the drivers once

The first list says who is in the answer. `SELECT DISTINCT` returns each different value once.

<figure data-figure="who-drove"></figure>

### Step 2: count the lifts each member took

The second list says how many lifts each member took. `GROUP BY passenger_member` puts one passenger's lifts in one group, and `COUNT(*)` counts the rows of each group.

A self-lift is a lift whose driver is also its passenger. The task counts it, so we leave it in.

<figure data-figure="count-seats"></figure>

### Step 3: match the two lists

Now a match can't multiply anything, because each side has at most one row per member. The next choice is the kind of join. We try a plain one first.

<figure data-figure="attach"></figure>

### Step 4: keep every driver and show 0

A `LEFT JOIN` keeps every row of the table written before it, so the drivers go first. A driver with no match gets NULL, and the task asks for 0. `COALESCE(x, 0)` gives `x`, or 0 when `x` is NULL.

<figure data-figure="zeros"></figure>

### The whole query

Each list gets a name in the `WITH` clause, and the last `SELECT` joins them.

```sql
WITH drivers AS (
  SELECT DISTINCT driver_member AS person_id
  FROM club_lifts
),
seat_counts AS (
  SELECT passenger_member AS person_id, COUNT(*) AS lifts_taken
  FROM club_lifts
  GROUP BY passenger_member
)
SELECT d.person_id AS person_id,
       COALESCE(s.lifts_taken, 0) AS passenger_rides
FROM drivers d
LEFT JOIN seat_counts s ON s.person_id = d.person_id;
```

### In the interview

Say first that `driver_member` decides who is listed and `passenger_member` decides the count. Then say that you will list each driver once and count the lifts before you join, and why.

Test it on small tables:

- a driver who was never a passenger, who must show 0;
- a passenger who never drove, who must not appear;
- a member who drove several lifts and also took several;
- a lift with the same member in both seats;
- an empty table, which returns no rows.

No column is NULL here, so the only NULL to handle is the one the left join makes.

The query reads the table twice, once for each list. Without an index, each list needs a sort or a hash table to bring equal ids together. An index on `driver_member` and another on `passenger_member` hold the ids in order already, so both lists can be read straight from them.

A mid-level answer lists the drivers once, keeps them all and shows 0. A senior answer also explains why the self-join multiplies, and how its cost grows for members who drive and ride often.

### Check yourself

1. Why does matching lifts to lifts count too many for 21, and why does 47 still come out right?
2. In step 1, which member is already out, and what decided it?
3. In step 2, what would 47 get if we left out self-lifts?
4. In step 3, which two members have no arrow, and which of them should be in the answer?
5. In step 4, where does the NULL come from, and what turns it into 0?

## Count each driver's passenger lifts in a subquery

Ask one question for each driver: in how many lifts was this member the passenger? A subquery in the `SELECT` list answers it. It never removes a driver, and a count of no rows is already 0.

A left join from the drivers straight to the lifts looks similar, but there the choice of `COUNT` matters.

<figure data-figure="nothing-to-count"></figure>

```sql
SELECT d.person_id AS person_id,
       (SELECT COUNT(*)
        FROM club_lifts p
        WHERE p.passenger_member = d.person_id) AS passenger_rides
FROM (SELECT DISTINCT driver_member AS person_id FROM club_lifts) d;
```

The drivers still have to be listed once, or a member who drove three lifts would get three rows.

It is shorter than the join, and a good choice when `passenger_member` has an index or when there are few drivers. Without an index, the subquery can read the whole table again for each driver.

## One row per role, then group by member

Turn each lift into two rows, one for the driver and one for the passenger. Two marks, `drove` and `sat`, say which seat a row stands for. Then one `GROUP BY` answers both questions: did this member drive, and how many lifts did they take?

<figure data-figure="role-rows"></figure>

`HAVING` filters groups after they are made, so it is where we keep only the members with a driver row.

```sql
WITH roles AS (
  SELECT driver_member AS person_id, 1 AS drove, 0 AS sat
  FROM club_lifts
  UNION ALL
  SELECT passenger_member AS person_id, 0 AS drove, 1 AS sat
  FROM club_lifts
)
SELECT person_id,
       SUM(sat) AS passenger_rides
FROM roles
GROUP BY person_id
HAVING MAX(drove) = 1;
```

`UNION ALL` keeps every row. Plain `UNION` would merge equal rows, so two lifts taken by one member would count as one.

There is no join, so nothing can multiply and no NULL appears. Choose it when you want several numbers for each member, such as lifts driven beside lifts taken: `SUM(drove)` is one more column. The cost is one group over twice as many rows as the table holds.
