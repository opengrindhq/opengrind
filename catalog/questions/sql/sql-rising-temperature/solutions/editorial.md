A greenhouse logs one temperature reading a day, and some days get missed. We want the days that were warmer than the day before.

The tables below are the example we follow to the end. The first is the table as stored. The second lays the same readings out day by day. The third is the answer we want.

<figure data-figure="day-by-day"></figure>

The hard part is saying which row is "the day before". It has to be found, and sometimes it isn't there.

## Join each date to the day before it

### The row above is the wrong day

To compare a reading with another reading, we need both in one row. A self join does that: it reads the same table twice, under two names. We call the copies `today` and `prev`.

The tempting way to pair them is `prev.reading_id = today.reading_id - 1`. That takes the row stored just above. Here it is on our rows.

<figure data-figure="row-above"></figure>

A `reading_id` only names a row. It says nothing about which day the row describes. The pairing has to use the dates.

### Pair the rows by date

SQLite's `date(read_on, '-1 day')` gives the date one day earlier, as text in the same `YYYY-MM-DD` form. So we can look for a row whose `read_on` equals it. That test goes in the `ON` clause.

An arrow in the next picture joins each date to the reading it finds.

<figure data-figure="find-day-before"></figure>

A plain `JOIN` keeps only the rows that found a partner. That is the rule we want: a date with no reading the day before is not reported. No extra test for gaps is needed.

### Keep the strictly warmer days

Each pair now holds two temperatures, one day apart. `WHERE` compares them. The last choice is between `>` and `>=`, so the picture runs both.

<figure data-figure="strictly-warmer"></figure>

"Warmer than" means strictly higher, so we write `>`.

### The whole query

```sql
SELECT today.read_on AS warm_day
FROM greenhouse_readings AS today
JOIN greenhouse_readings AS prev
  ON prev.read_on = date(today.read_on, '-1 day')
WHERE today.degrees > prev.degrees
ORDER BY warm_day;
```

Dates written as `YYYY-MM-DD` sort correctly as text, so `ORDER BY` needs no conversion.

### In the interview

Say first what "the day before" means: the calendar day, found by its date. Then ask what to do when that day has no reading.

Test it on small tables:

- a missing date between two readings;
- two days in a row with the same temperature;
- rows stored out of date order;
- a pair that crosses a month end;
- one reading, and no readings at all.

The query reads every row once and looks up one date for each. `read_on` is `UNIQUE`, so the database already keeps an index on it, a sorted copy it can search quickly. Each lookup goes straight to its row. Without an index, each lookup could scan the whole table.

Which side the date function sits on matters. We compute a date from `today` and look it up in the plain column `prev.read_on`, so the index can be used. Wrapping `prev.read_on` in a function would stop a lookup from using it.

A mid-level answer joins on the date and explains why gaps drop out. A senior answer also covers the index. It adds that date arithmetic is written differently in each database.

### Check yourself

- Why can the row with the `reading_id` one less be the wrong day?
- What date does the query look for when `today` is the first of a month?
- What happens to a date whose day before was never read, and which clause decides it?
- Which rows would `>=` add to the result?

## Compare with the previous date in order

A window function reads other rows without a join. `LAG(read_on) OVER (ORDER BY read_on)` returns the `read_on` of the row before this one in date order. The same call on `degrees` brings that row's temperature. The first reading has no row before it, so it gets NULL, and a comparison with NULL never passes.

Sorting by date fixes the stored order. It does not fix the gap, as the third table shows.

<figure data-figure="previous-reading"></figure>

`LAG` finds the previous reading, which isn't always the previous day. The test `prev_day = date(read_on, '-1 day')` keeps only true neighbours.

```sql
WITH stepped AS (
  SELECT read_on,
         degrees,
         LAG(read_on) OVER (ORDER BY read_on) AS prev_day,
         LAG(degrees) OVER (ORDER BY read_on) AS prev_degrees
  FROM greenhouse_readings
)
SELECT read_on AS warm_day
FROM stepped
WHERE prev_day = date(read_on, '-1 day')
  AND degrees > prev_degrees
ORDER BY warm_day;
```

This reads the table once and puts it in date order, with no lookup for each row. That helps most when `read_on` has no index. It also fits when the question changes to "warmer than the previous reading, however old": drop the date test. For the question as asked, the join is shorter, and it handles gaps without a test you might forget.
