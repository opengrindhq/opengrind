A website keeps one row for each click. We want to know how many visits, or sessions, each person made. A session ends when the person clicks nothing for more than 30 minutes.

<figure data-figure="clicks"></figure>

A click alone doesn't say whether it starts a session. That depends on the click before it, which is on another row. The hard part is finding the right click before, and deciding what a first click does when it has none.

## Mark each session start, then count

### Bring the click before onto the row

To measure a wait, we need two times on one row. `LAG` does that. It is a window function: it keeps every row, and it can read a value from another row nearby. `LAG` reads the row just before.

The part in brackets after `OVER` says what "before" means. `PARTITION BY member` keeps each person's clicks apart, and `ORDER BY clicked_at` sorts them by time.

The times are text, so they can't be subtracted as they are. `strftime('%s', clicked_at)` turns one into a count of seconds since a fixed moment in the past. The count includes the date, so it keeps rising past midnight. It comes back as text, and `CAST` makes it a whole number.

<figure data-figure="gaps"></figure>

`click_id` comes second in the `ORDER BY`, only to settle clicks at the same moment. Their gap is zero whichever comes first.

### Mark the starts and add them up

Each session has one first click. So if we mark the clicks that start a session, counting the marks counts the sessions.

<figure data-figure="starts"></figure>

The `CASE` checks both cases: `prev_secs IS NULL OR secs - prev_secs > 1800`. We compare in seconds, so 30 minutes is 1800. Dividing the gap by 60 first would drop the seconds left over, and a gap of 30 minutes and one second would look like 30.

### Compare with the right click

Everything above depends on the click before being the right one. A small slip in the `OVER` picks a wrong one, and the query still runs without an error. Here are both mistakes on the same clicks.

<figure data-figure="wrong-before"></figure>

A person's first click must never look at someone else's click. And an id only names a row; it doesn't promise a time.

### Test the gap the right way

With the right click before, the test can still go wrong. It can include the limit, forget the first click, or leave out the date.

<figure data-figure="wrong-tests"></figure>

Here is the whole query.

```sql
WITH stamped AS (
  SELECT member,
         CAST(strftime('%s', clicked_at) AS INTEGER) AS secs,
         LAG(CAST(strftime('%s', clicked_at) AS INTEGER))
           OVER (PARTITION BY member ORDER BY clicked_at, click_id) AS prev_secs
  FROM page_clicks
),
flagged AS (
  SELECT member,
         CASE WHEN prev_secs IS NULL OR secs - prev_secs > 1800 THEN 1 ELSE 0 END AS starts_session
  FROM stamped
)
SELECT member, SUM(starts_session) AS sessions
FROM flagged
GROUP BY member;
```

`WITH` names a result so that the next part can read it. We need it because a window function can't go inside `SUM` in the same `SELECT`.

### In the interview

Say the rule first: a click starts a session if it is the person's first, or if it comes more than 30 minutes after that person's click before. Ask whether exactly 30 minutes breaks a session, and whether a session can cross midnight.

Test it on small tables. Try one click, a gap of exactly 30 minutes, a gap one second longer, two clicks at the same moment, a gap across midnight, and an empty table. No time is `NULL` here. If one could be, that click would sort first, and `prev_secs IS NULL` would mark both it and the click after it.

The query reads the table once. Its main cost is sorting the clicks by person and time. An index on `member` and `clicked_at` gives the rows already in that order, so most of the sort goes away.

A mid-level answer marks the starts and handles the first click and the limit. A senior answer also says what the sort costs, and that a running sum of the same marks would number the sessions.

### Check yourself

- Why does a person's first click get `NULL`, and what mark should it get?
- Why is the sum of the marks the number of sessions?
- Which person loses a session without `PARTITION BY`, and whose click is to blame?
- Which gap tells "more than 30 minutes" from "at least 30 minutes"?
- What gap does the time of day alone give across midnight?
