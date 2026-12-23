A choir keeps one row for each check-in at its rehearsals. We want the share of members who came back on the day right after their first day.

<figure data-figure="who-counts"></figure>

The hard part is that the table holds check-ins, and the share is about members. Each member counts once, however many rows they have.

## Count returning members over all members

### Find each member's first day

The first day decides everything else, so find it first. `GROUP BY member_id` makes one group for each member, and `MIN(checkin_on)` takes the earliest date in it. The dates are text written year first, so the smallest text is also the earliest day. We call the result `firsts`.

<figure data-figure="day-wanted"></figure>

`firsts` does two jobs. It gives the day each member must come back on, and it lists every member exactly once. We use the list later, at the bottom of the share.

### Ask about one day only

"Came back" is easy to read too widely. Two looser tests seem close, and both count members they shouldn't.

<figure data-figure="which-return"></figure>

So the test needs both parts: start from the first day, and look at exactly one date after it.

### Look for that day

Now search the check-ins for the day wanted. Join `firsts` to `choir_checkins` with two conditions: the same member, and a date equal to `date(first_day, '+1 day')`. The picture tests them one after the other.

<figure data-figure="find-day"></figure>

We call the members that are left `returners`. The member condition matters as much as the date. Without it, someone else's check-in could count as a return.

### Divide by all the members

The top of the share is the count of `returners`. The bottom must be every member, and `firsts` has them all. Both counts are whole numbers, so `CAST` makes one a decimal before we divide.

<figure data-figure="divide"></figure>

Here is the whole query.

```sql
WITH firsts AS (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
),
returners AS (
  SELECT DISTINCT f.member_id
  FROM firsts f
  JOIN choir_checkins c
    ON c.member_id = f.member_id
   AND c.checkin_on = date(f.first_day, '+1 day')
)
SELECT ROUND(
  CAST((SELECT COUNT(*) FROM returners) AS REAL)
  / (SELECT COUNT(*) FROM firsts), 2) AS next_day_share;
```

### Check the empty cases

Two small tables look alike and need different answers. In one, nobody came back. In the other, there is nobody at all.

<figure data-figure="no-returns"></figure>

The two counts are separate queries, so an empty `returners` can't shrink the bottom. That is why the query is right in both cases. The `NULL` relies on SQLite, where dividing by zero gives `NULL`. Some databases raise an error, and there we would write `NULLIF(COUNT(*), 0)` in the bottom.

### In the interview

Say this first: "One member is one vote, so I'll make one row for each member before I count." Then ask whether a member can check in twice a day, and what an empty table should give.

Test it on small tables. Try a member who came back two days later, and one with two days in a row later on. Try two check-ins on the first day, and two on the next day. Then try a table where nobody came back, a first day at the end of a month, and an empty table. No column holds `NULL` here.

The query reads the table to find the first days. Then it looks up one date for each member. An index on `(member_id, checkin_on)` serves both parts: the rows of a member lie together in date order, and each lookup goes straight to its place. Without the index, the grouping needs a sort or a hash table, and so may the join.

A mid-level answer gets the first day, the exact date and the right bottom. A senior answer also explains why the two counts are separate, and how the test changes for a return within seven days.

### Check yourself

- Why do we make `firsts` before we look for a return?
- Which member does "any two days in a row" count by mistake, and why?
- Why does the join need the member as well as the date?
- What does `DISTINCT` fix?
- Why is the bottom of the share `firsts`, and not `returners` or the check-ins?
- Why does nobody returning give 0, while an empty table gives `NULL`?

## For each member, test the next day

We can also skip the second list. Give each member a flag: 1 if they came back on the day wanted, and 0 if not. The share is then the sum of the flags divided by the number of flags.

<figure data-figure="flags"></figure>

```sql
SELECT ROUND(
  1.0 * SUM(CASE WHEN EXISTS (
        SELECT 1 FROM choir_checkins c
        WHERE c.member_id = f.member_id
          AND c.checkin_on = date(f.first_day, '+1 day'))
      THEN 1 ELSE 0 END)
  / COUNT(*), 2) AS next_day_share
FROM (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
) f;
```

`1.0 *` makes the division use decimals, as `CAST` did before. On an empty table there are no flags, so `SUM` gives `NULL`, and so does the share.

This way is shorter, and `EXISTS` can stop at the first check-in it finds. It works well with the index on `(member_id, checkin_on)`. Without one, some databases scan the whole table again for each member. The first way then has the edge, since a join can match all the members in one pass.
