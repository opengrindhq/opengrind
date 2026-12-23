A gym wants each member's second most recent check-in. Here are three members and all their check-ins.

<figure data-figure="desk"></figure>

The hard part is the member with one check-in. They have no second one, yet they must still appear in the result.

## Number each member's check-ins, then pick place two

### Why one cutoff fails

The first idea is to find the newest check-in in the table, then take the latest one before it for each member. To stay narrow, the pictures from here show only the day of each `checked_in_at`.

<figure data-figure="one-cutoff"></figure>

The cutoff belongs to one member. For anyone whose own latest is earlier, it cuts off nothing. "Second" has to be counted inside each member's own check-ins.

### Give each member a numbered list

A window function computes a value for each row from a group of related rows, and it keeps every row. `PARTITION BY member_id` makes one group for each member. `ORDER BY checked_in_at DESC` inside `OVER` puts the latest first. `ROW_NUMBER` then counts down each group. A member's times never repeat, so there are no ties to settle.

<figure data-figure="lists"></figure>

The times are text, but in the form 'YYYY-MM-DD HH:MM:SS' text sorts in time order. We don't sort by `checkin_id`, because the ids need not follow the times.

### Keep place two

The database applies `WHERE` before it computes window functions. So we compute the place in a `WITH`, a named query that comes first, and filter in the query that reads it.

<figure data-figure="second-only"></figure>

This is the usual wrong turn. It passes when every member has two check-ins or more, and it silently drops the others.

### Add a rule for a single check-in

To catch those members, each row must know how many check-ins its member has. `COUNT(*)` with the same `PARTITION BY` gives that number, and still keeps every row.

<figure data-figure="list-size"></figure>

A list of one has no place two, and a longer list has exactly one. So no member matches both rules, and each gives one row.

With one check-in, the place is always 1. So `AND place = 1` changes nothing; it only says plainly which row we keep.

### Don't ask for more than two

It can feel safer to trust place two only when a member has more than two check-ins. That breaks the member with exactly two.

<figure data-figure="strict-guard"></figure>

Here is the whole query.

```sql
WITH ranked AS (
  SELECT member_id, checked_in_at, zone,
         ROW_NUMBER() OVER (PARTITION BY member_id ORDER BY checked_in_at DESC) AS place,
         COUNT(*) OVER (PARTITION BY member_id) AS checkins
  FROM gym_checkins
)
SELECT member_id, checked_in_at, zone
FROM ranked
WHERE place = 2 OR (checkins = 1 AND place = 1)
ORDER BY member_id;
```

### In the interview

Say the two rules before you write anything: place two for most members, and the only check-in for a member with one. Then say why no member can match both.

Test it on small tables:

- a member with one check-in, alone and beside a member with three
- a member with exactly two
- two members whose latest check-ins fall on different days
- rows whose ids don't follow the times
- an empty table, which gives no rows

No column can be `NULL`, and a member's times never repeat. If they could repeat, ask which of two equal times counts as later. Then add that rule to the `ORDER BY` inside `OVER`.

The query reads every check-in once and sorts them by member and time. An index, a sorted copy of some columns, on `(member_id, checked_in_at DESC)` can remove that sort. The query still reads every check-in.

A mid-level answer handles the single check-in without a hint. A senior answer also says what the index saves. With few members and long histories, it suggests reading only the first two index entries for each member.

### Check yourself

- Why does the newest check-in of the whole table make a wrong cutoff?
- What does place one mean in a member's list, and what does place two mean?
- Why must the place be computed before the query that filters on it?
- Which members does `WHERE place = 2` lose?
- Why use `COUNT(*) OVER` here and not `GROUP BY`?
- Why does each member give exactly one row?
- What does asking for more than two check-ins do to a member with exactly two?

## Find each latest, then the latest before it

We can also reach the row in two grouped steps, with no numbering.

<figure data-figure="without-places"></figure>

The last join is safe because a member's times never repeat. Each member and time matches one row.

```sql
WITH latest AS (
  SELECT member_id, MAX(checked_in_at) AS last_at
  FROM gym_checkins
  GROUP BY member_id
),
earlier AS (
  SELECT g.member_id, MAX(g.checked_in_at) AS prior_at
  FROM gym_checkins g
  JOIN latest l ON l.member_id = g.member_id
  WHERE g.checked_in_at < l.last_at
  GROUP BY g.member_id
),
pick AS (
  SELECT l.member_id, COALESCE(e.prior_at, l.last_at) AS picked_at
  FROM latest l
  LEFT JOIN earlier e ON e.member_id = l.member_id
)
SELECT p.member_id, c.checked_in_at, c.zone
FROM pick p
JOIN gym_checkins c ON c.member_id = p.member_id AND c.checked_in_at = p.picked_at
ORDER BY p.member_id;
```

It helps where window functions are missing. It reads the table three times, where the numbered query reads it once. It is also harder to change: the third most recent check-in would need another grouped step.
