A car park keeps one row for each stay. For each car we want its total fee, its fee per parked hour, and the lot where it spent the most time.

Take two cars. HK-7 has three stays and TW-3 has two.

<figure data-figure="stays"></figure>

The hard part is that one output row needs two different groupings. The fee and the hours add up over a car. The busiest lot needs the minutes added up over a car *and* a lot.

## Total minutes per car and lot, then pick the largest

### Step 1: turn each stay into minutes

The rate and the busiest lot both depend on how long each stay lasted. The times are text, so we can't subtract them as they are. SQLite's `julianday` turns a time into a count of days, date included, so a stay past midnight works too.

<figure data-figure="minutes"></figure>

`ROUND` matters more than it looks. Without it, one of TW-3's two stays looks longer by a tiny part of a minute. The two lots would no longer tie, and the wrong one would win.

### Step 2: add up each car

`GROUP BY plate` puts one car's stays in one group. `SUM` adds the fees and the minutes in each group.

<figure data-figure="totals"></figure>

The rate comes from the two totals, never from the rates of single stays. We divide the unrounded fee by the unrounded hours, and round once, at the end, to 2 decimals. The total fee is rounded separately, only for the column that shows it.

### Step 3: keep the parts of an hour

It is tempting to turn each stay into hours straight away. If the minutes are stored as an integer, `minutes / 60` gives an integer too, and the rest is lost.

<figure data-figure="whole-hours"></figure>

So we add the minutes first, then divide by `60.0`. The decimal point keeps the fraction even when the minutes are whole-number values.

### Step 4: add up each car in each lot

The busiest lot is the one where the car spent the most minutes in total. The totals per car have no lot in them, so we go back to the stays and group them a second way.

<figure data-figure="lot-totals"></figure>

The longest single stay would mislead us in the same way as the latest one. Only the total for each lot answers the question.

### Step 5: pick one lot for each car

Now each car has a short list of lots. We take one car at a time, sort its list by minutes, largest first, and keep the first row. When two lots tie on minutes, the name decides.

<figure data-figure="pick"></figure>

In the query this is a correlated subquery: a small query inside the main one that runs once for each car. `WHERE p.plate = t.plate` keeps it to that car's lots, so `LIMIT 1` keeps one row for each car, not one row in all.

### Step 6: put the parts together

The main query reads the totals, one row for each car. The subquery adds that car's lot to the row.

<figure data-figure="answer"></figure>

Here is the whole query.

```sql
WITH mins AS (
  SELECT plate, lot, fee_paid,
         ROUND((julianday(left_at) - julianday(entered_at)) * 1440) AS minutes
  FROM parking_stays
),
per_lot AS (
  SELECT plate, lot, SUM(minutes) AS lot_minutes
  FROM mins
  GROUP BY plate, lot
),
totals AS (
  SELECT plate, SUM(fee_paid) AS total_fee, SUM(minutes) AS total_minutes
  FROM mins
  GROUP BY plate
)
SELECT t.plate AS plate,
       ROUND(t.total_fee, 2) AS total_fee,
       ROUND(t.total_fee / (t.total_minutes / 60.0), 2) AS fee_per_hour,
       (SELECT p.lot FROM per_lot p
        WHERE p.plate = t.plate
        ORDER BY p.lot_minutes DESC, p.lot ASC
        LIMIT 1) AS busiest_lot
FROM totals t
ORDER BY t.plate;
```

`WITH` names a result so that later parts can read it. Both groupings read `mins`, so the minutes are worked out in one place.

### In the interview

Say first that the answer needs two groupings: by car for the fee and the rate, and by car and lot for the busiest lot. Then ask what happens when two lots tie, and whether a stay can be a part of an hour or cross midnight.

Test it on small tables. Try a car with less than an hour in total, a car whose latest stay is not in its busiest lot, and two lots with equal minutes. Add a car that paid nothing: its rate is 0, not an error. No column is `NULL` here. Every stay lasts at least a minute, so the hours are never zero.

The query reads the stays and groups them twice. An index on `plate` and `lot` can give the rows already in group order, which saves a sort. It can't save reading the rows, because every stay counts.

A mid-level answer gets the rate and the tie right. A senior answer also explains why the minutes are rounded before they are compared, and what the subquery costs. It runs once for each car. SQLite builds a temporary index on `plate`, so each run reads only that car's lots. Without one, every run would read the whole list.

### Check yourself

1. In step 1, what goes wrong with TW-3 if we leave out `ROUND`?
2. In step 2, why do we round the rate only at the end?
3. In step 3, how many whole hours does a stay of 45 minutes give, and what does that do to the rate?
4. In step 4, why is Quay HK-7's busiest lot when its longest stay is in Mill?
5. In step 5, which part of the `ORDER BY` decides TW-3's lot?

## Rank each car's lots by minutes

The first four steps stay the same. Only the pick changes: `ROW_NUMBER` numbers each car's lots, most minutes first and then by name. The outer query keeps number 1.

```sql
WITH mins AS (
  SELECT plate, lot, fee_paid,
         ROUND((julianday(left_at) - julianday(entered_at)) * 1440) AS minutes
  FROM parking_stays
),
per_lot AS (
  SELECT plate, lot, SUM(minutes) AS lot_minutes
  FROM mins
  GROUP BY plate, lot
),
ranked AS (
  SELECT plate, lot,
         ROW_NUMBER() OVER (PARTITION BY plate ORDER BY lot_minutes DESC, lot ASC) AS rn
  FROM per_lot
),
totals AS (
  SELECT plate, SUM(fee_paid) AS total_fee, SUM(minutes) AS total_minutes
  FROM mins
  GROUP BY plate
)
SELECT t.plate AS plate,
       ROUND(t.total_fee, 2) AS total_fee,
       ROUND(t.total_fee / (t.total_minutes / 60.0), 2) AS fee_per_hour,
       r.lot AS busiest_lot
FROM totals t
JOIN ranked r ON r.plate = t.plate AND r.rn = 1
ORDER BY t.plate;
```

`PARTITION BY plate` starts the numbers again for each car, as the subquery did by looking at one car at a time. The name must stay in the `ORDER BY`, or a tie could go either way.

Choose this one when you need more than the lot's name, such as its minutes, or the top two lots. The subquery can return only one value for each car. The ranking also numbers all the lots in one pass, so it doesn't depend on that temporary index when there are many cars.
