A studio logs every check-in with the member and the time. For each day of a 30-day window, we want the number of different members who came.

Take six check-ins by three members. Each one raises the same question: which day is it on, and is that day in the window?

<figure data-figure="day-of-each"></figure>

The query is short, but each edge of it is easy to get slightly wrong. The hard parts are the first day, the last day, and a member who comes twice in one day.

## Count distinct members per day

### Step 1: turn each check-in into its day

`checked_in_at` is text that holds a date and a time, such as '2026-05-02 07:30:00'. Two check-ins on one day have different times, so they can't be grouped as they are. `date(checked_in_at)` keeps the date and drops the time.

We use that day twice: to test the window, and to group the rows.

### Step 2: find the first day

The window is 30 days and ends on 31 May 2026. `date('2026-05-31', '-29 day')` counts back from the last day. The tempting number is 30.

<figure data-figure="first-day"></figure>

31 May is itself one of the 30 days, so only 29 more come before it. You can also write the first day out as '2026-05-02'.

### Step 3: keep the whole last day

`BETWEEN` includes both of its ends, so it looks safe to compare `checked_in_at` with the two dates directly.

<figure data-figure="last-day"></figure>

Text is compared from the left, one character at a time. When one text runs out first, the shorter one sorts first. So every check-in on 31 May, even one at midnight, comes after the bare text '2026-05-31'.

We compare `date(checked_in_at)` instead. Both sides are then a date alone.

### Step 4: count each member once a day

`GROUP BY date(checked_in_at)` makes one group for each day. What we count inside the group decides the answer: `COUNT(*)` counts its rows, and `COUNT(DISTINCT member_id)` counts its different members.

<figure data-figure="each-once"></figure>

Member 7 came twice on 2 May, so `COUNT(*)` is too big there and `COUNT(DISTINCT member_id)` is right. Member 8 came on both days and counts on both, because each group is counted on its own.

The days from 3 May to 30 May have no check-ins here. `GROUP BY` makes groups only from rows that exist, so those days are left out, as the statement asks.

### The whole query

The filter keeps the 30 days, the grouping makes one row a day, and the count takes each member once.

```sql
SELECT date(checked_in_at) AS checkin_day,
       COUNT(DISTINCT member_id) AS active_members
FROM studio_checkins
WHERE date(checked_in_at) BETWEEN date('2026-05-31', '-29 day') AND '2026-05-31'
GROUP BY date(checked_in_at)
ORDER BY checkin_day;
```

Written as year, month, day, the text sorts in date order, so `ORDER BY checkin_day` is enough.

### In the interview

Say first which two dates the window starts and ends on, and that both count. Then say that a member counts once a day, before you write any SQL.

Test small tables by hand: a check-in on 1 May, one at 23:59 on 31 May, and a member who comes three times in one day. A table with every check-in outside the window gives no rows. No column here can be NULL; if `member_id` could be, `COUNT(DISTINCT member_id)` would skip it.

The query reads every check-in once. An index on `checked_in_at` can't help this filter, because `date()` has to run on each row first. For a big table, compare the column itself: `checked_in_at >= '2026-05-02' AND checked_in_at < '2026-06-01'`. The index then finds only the rows of the window, and the last day is still whole.

At mid level, get both edges and the distinct count right. At senior level, also give the range version, and explain why it ends with "before 1 June" and not "up to 31 May".

### Check yourself

1. In step 1, why can't we group by `checked_in_at` itself?
2. In step 2, why does going back 30 days give a window of 31?
3. In step 3, why does a check-in at midnight on 31 May fail against the bare date?
4. In step 4, which member makes the two counts differ, and on which day?
5. Why is there no row for 15 May?

## Distinct day and member pairs, then count

The other way removes the repeat visits first. It lists each pair of day and member once, then counts the pairs.

<figure data-figure="pairs-first"></figure>

```sql
WITH visits AS (
  SELECT DISTINCT date(checked_in_at) AS checkin_day, member_id
  FROM studio_checkins
  WHERE date(checked_in_at) BETWEEN date('2026-05-31', '-29 day') AND '2026-05-31'
)
SELECT checkin_day, COUNT(*) AS active_members
FROM visits
GROUP BY checkin_day
ORDER BY checkin_day;
```

The pairs must hold the day, not the full time. With the time left in, a morning visit and an evening visit by one member are two different rows, and `DISTINCT` keeps both.

For this question the first query is shorter and does the same work. This one is better when a later step needs the list itself, such as finding the members who came on two days in a row.
