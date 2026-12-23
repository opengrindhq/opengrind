A studio sells class bookings. For each month we want two counts: the bookings with a fee of more than 15.00, and the different members who made them.

Take five bookings by three members. Each one answers two questions: which month is it in, and does its fee pass the test?

<figure data-figure="two-questions"></figure>

November is the hard part. It has a booking, so it must appear, but nothing in it passes, so both its counts must be 0.

## One pass with a test inside each count

### Step 1: find the month and test the fee

`booked_on` is text such as '2026-10-03'. `strftime('%Y-%m', booked_on)` keeps the year and the month. The year matters: October 2025 and October 2026 are different months.

The test is `fee_paid > 15.00`. Member 702 paid exactly 15.00 in October, so that booking does not count. Writing `>=` would let it in.

### Step 2: see why WHERE loses a month

The first idea is to keep only the passing bookings with `WHERE`, then group them by month.

<figure data-figure="filter-first"></figure>

October comes out right, which makes the mistake easy to miss. November is gone, and no later clause can bring it back.

### Step 3: test the fee inside the count

So we keep every booking and group them all. The test moves into the count: `CASE` turns each booking into 1 or 0, and `SUM` adds them for each month.

<figure data-figure="ones-and-zeros"></figure>

Now the test decides what is counted, and the booking dates alone decide which months appear.

### Step 4: count each member once

The sum counts bookings, and member 701 has two of them. For the members we need the different values of `member_ref`, again only from the passing bookings.

<figure data-figure="who-passed"></figure>

`COUNT(DISTINCT ...)` counts the different values in a group and skips NULL. That is why a failing booking must become NULL here.

### Step 5: leave out the ELSE

In step 3 a failing booking became 0. It is tempting to do the same in the members count.

<figure data-figure="zero-or-blank"></figure>

A 0 adds nothing to a sum, but a distinct count treats it as one more value. A `CASE` with no `ELSE` gives NULL.

### The whole query

The query groups every booking by month and puts the fee test inside both counts.

```sql
SELECT strftime('%Y-%m', booked_on) AS month,
       SUM(CASE WHEN fee_paid > 15.00 THEN 1 ELSE 0 END) AS qualifying_bookings,
       COUNT(DISTINCT CASE WHEN fee_paid > 15.00 THEN member_ref END) AS distinct_members
FROM studio_bookings
GROUP BY strftime('%Y-%m', booked_on)
ORDER BY month;
```

Written as year then month, the text sorts in date order, so `ORDER BY month` is enough.

### In the interview

Say first which months must appear, and what a month with no passing booking shows. Then say whether a fee of exactly 15.00 passes. Both answers come before any SQL.

Test four small tables by hand: a member who books twice in a month, a fee of exactly 15.00, a month where nothing passes, and an empty table. The empty table gives no rows, because there is no booking to make a month from. No column here can be NULL, so the only NULLs are the ones our `CASE` makes.

The query reads every booking once and groups the rows by month. An index on `booked_on` alone does not avoid that, since every booking is needed. To report one year, add a range on `booked_on` in `WHERE`; the index then finds only that year's bookings.

At mid level, keep November and count the members once each. At senior level, also explain why `ELSE 0` is right in one count and wrong in the other, and when a filter in `WHERE` is safe.

### Check yourself

1. In step 1, why does the booking at exactly 15.00 fail?
2. In step 2, at which clause does November disappear, and why can't `GROUP BY` bring it back?
3. In step 3, what does November's only booking add to the sum?
4. In step 4, why does October have more bookings than members?
5. In step 5, what does the distinct count do with a 0, and what does it do with NULL?

## Month list, then a join to the passing bookings

The other way is to build the list of months first, from every booking. The passing bookings are then joined to it.

<figure data-figure="list-then-match"></figure>

The list decides which months appear, so filtering the bookings can no longer lose one. Count `member_ref`, not the rows: the join keeps one row for November, and `COUNT(*)` would count it.

```sql
WITH months AS (
  SELECT DISTINCT strftime('%Y-%m', booked_on) AS month
  FROM studio_bookings
),
passing AS (
  SELECT strftime('%Y-%m', booked_on) AS month, member_ref
  FROM studio_bookings
  WHERE fee_paid > 15.00
)
SELECT m.month AS month,
       COUNT(p.member_ref) AS qualifying_bookings,
       COUNT(DISTINCT p.member_ref) AS distinct_members
FROM months m
LEFT JOIN passing p ON p.month = m.month
GROUP BY m.month
ORDER BY m.month;
```

It reads the bookings twice, so the first query is better here. This one wins when the months come from somewhere else, such as a calendar table that also lists months with no bookings at all.
